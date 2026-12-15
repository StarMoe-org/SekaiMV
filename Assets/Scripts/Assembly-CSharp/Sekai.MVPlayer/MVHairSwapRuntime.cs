using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// On the root of a character that wears another's hair: owns the meshes and materials made for it, moves the hair
	/// when the adjustments change, and keeps ornaments on the hair they are fixed to.
	/// </summary>
	public sealed class MVHairSwapRuntime : MonoBehaviour
	{
		/// <summary>A bone ornaments hang from, and the hair around it whose movement they take.</summary>
		private struct Anchor
		{
			public Quaternion MeshToBone;
			public int[] Samples;
			public float[] Weights;
		}

		private struct Ornament
		{
			public Transform Target;
			public Vector3 Position;
			public string Bone;
		}

		private struct AccessoryMesh
		{
			public Mesh Mesh;
			public MVHairAccessory Source;
			public Vector3[] Vertices;
		}

		private readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
		private readonly Dictionary<string, Anchor> anchors = new Dictionary<string, Anchor>(StringComparer.Ordinal);
		private readonly List<Ornament> ornaments = new List<Ornament>();
		private readonly List<AccessoryMesh> accessories = new List<AccessoryMesh>();
		private MVHairSwapResult result;
		private Mesh hair;
		private Vector3[] moved;

		public MVHairFitMetrics Metrics => result?.Metrics;

		public bool IsActive => hair != null;

		/// <summary>The one dressed last; on the costume screen there is only one.</summary>
		public static MVHairSwapRuntime Latest { get; private set; }

		/// <summary>Counts up whenever other hair is put on.</summary>
		public int Version { get; private set; }

		/// <summary>
		/// Takes over the result and everything in <paramref name="made"/>. While the donor's bones still stand as they
		/// were modelled: joining the body moves the head.
		/// </summary>
		internal void Attach(MVHairSwapResult swap, List<UnityEngine.Object> made, SkinnedMeshRenderer hairRenderer, Transform head,
			List<(Mesh mesh, MVHairAccessory source)> worn)
		{
			Clear();
			Latest = this;
			Version++;
			result = swap;
			owned.AddRange(made);
			hair = hairRenderer.sharedMesh;
			moved = new Vector3[swap.Vertices.Length];
			foreach ((Mesh mesh, MVHairAccessory source) in worn)
			{
				accessories.Add(new AccessoryMesh { Mesh = mesh, Source = source, Vertices = new Vector3[source.Mesh.Vertices.Length] });
			}
			FindAnchors(hairRenderer.transform, head);
		}

		/// <summary>An ornament of the target character, hung on one of the head's bones.</summary>
		public void AddOrnament(Transform target, string bone)
		{
			if (!IsActive || target == null || string.IsNullOrEmpty(bone)) return;
			ornaments.Add(new Ornament { Target = target, Position = target.localPosition, Bone = bone });
			MoveOrnaments();
		}

		public void Clear()
		{
			foreach (UnityEngine.Object item in owned)
			{
				if (item != null) Destroy(item);
			}
			owned.Clear();
			anchors.Clear();
			ornaments.Clear();
			accessories.Clear();
			result?.Release();
			result = null;
			hair = null;
			moved = null;
			if (Latest == this) Latest = null;
		}

		private void OnDestroy()
		{
			Clear();
		}

		/// <summary>The head and its a01, a02 … mounts.</summary>
		private void FindAnchors(Transform hairSpace, Transform head)
		{
			foreach (Transform bone in head.GetComponentsInChildren<Transform>(true))
			{
				bool mount = bone.name.Length >= 2 && bone.name[0] == 'a' && char.IsDigit(bone.name[1]);
				if ((bone != head && !mount) || anchors.ContainsKey(bone.name)) continue;
				Vector3 at = hairSpace.InverseTransformPoint(bone.position);
				// The head's own bone sits at the neck, where only the tips of long hair are: take the crown instead.
				bool atNeck = at.y < 0.075f;
				MVHairSwapFit.NearestSamples(result.Vertices, atNeck ? new Vector3(0f, 0.145f, 0.005f) : at, atNeck ? 0.095f : 0.065f, 24,
					atNeck ? 0.045f : 0.032f, out int[] samples, out float[] weights);
				if (samples.Length == 0) continue;
				anchors[bone.name] = new Anchor { MeshToBone = Quaternion.Inverse(bone.rotation) * hairSpace.rotation, Samples = samples, Weights = weights };
			}
		}

		/// <summary>The fit and the player's own adjustments, from the hair as it was modelled. Cheap enough for every frame of a slider.</summary>
		public void ApplyTweaks(MVHairSwapSpec spec)
		{
			if (!IsActive || spec == null) return;
			float fit = result.Deltas == null ? 0f : Mathf.Clamp(spec.fitBlend, 0f, 1.5f);
			Vector3 scale = new Vector3(Scale(spec.extraWidthScale), Scale(spec.extraScaleY), Scale(spec.extraScaleZ)) - Vector3.one;
			float up = Mathf.Clamp(spec.extraOffsetY, -0.06f, 0.06f);
			float forward = Mathf.Clamp(spec.extraOffsetZ, -0.06f, 0.06f);
			float protect = Mathf.Clamp01(spec.tipProtect);
			float bangsUp = Mathf.Clamp(spec.bangOffsetY, -0.010f, 0.010f);
			float bangsForward = Mathf.Clamp(spec.bangOffsetZ, -0.008f, 0.008f);
			Vector3 pivot = result.Pivot;
			for (int i = 0; i < moved.Length; i++)
			{
				Vector3 p = result.Vertices[i];
				if (fit > 1e-5f) p += result.Deltas[i] * fit;
				// The tips are held back from the manual scale and offset only, never from the fit.
				Vector2 region = result.Regions[i];
				float follow = 1f - protect * region.x;
				p.x += (p.x - pivot.x) * scale.x * follow;
				p.y += ((p.y - pivot.y) * scale.y + up) * follow + bangsUp * region.y;
				p.z += ((p.z - pivot.z) * scale.z + forward) * follow + bangsForward * region.y;
				moved[i] = p;
			}
			hair.vertices = moved;
			hair.RecalculateBounds();
			MoveAccessories();
			MoveOrnaments();
		}

		private static float Scale(float value) => value <= 0f ? 1f : Mathf.Clamp(value, 0.72f, 1.38f);

		private Vector3 Movement(int[] samples, float[] weights, int from, int count)
		{
			Vector3 sum = Vector3.zero;
			for (int i = from; i < from + count; i++) sum += (moved[samples[i]] - result.Vertices[samples[i]]) * weights[i];
			return sum;
		}

		private void MoveAccessories()
		{
			const int k = MVHairSwapFit.AccessorySamples;
			foreach (AccessoryMesh accessory in accessories)
			{
				Vector3[] from = accessory.Source.Mesh.Vertices;
				for (int i = 0; i < from.Length; i++) accessory.Vertices[i] = from[i] + Movement(accessory.Source.Samples, accessory.Source.Weights, i * k, k);
				accessory.Mesh.vertices = accessory.Vertices;
				accessory.Mesh.RecalculateBounds();
			}
		}

		private void MoveOrnaments()
		{
			foreach (Ornament ornament in ornaments)
			{
				if (ornament.Target == null) continue;
				if (!anchors.TryGetValue(ornament.Bone, out Anchor anchor) && !anchors.TryGetValue("Head", out anchor)) continue;
				ornament.Target.localPosition = ornament.Position + anchor.MeshToBone * Movement(anchor.Samples, anchor.Weights, 0, anchor.Samples.Length);
			}
		}
	}
}
