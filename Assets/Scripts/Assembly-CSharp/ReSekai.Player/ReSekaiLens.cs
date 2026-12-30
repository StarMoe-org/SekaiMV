using System;
using System.Collections.Generic;
using Sekai.Core;
using Sekai.Core.Graphics;
using Sekai.Rendering.Components;
using UnityEngine;
using UnityEngine.Rendering;

namespace ReSekai
{
	/// <summary>The free camera's depth of field: how much is blurred, and what is in focus. The default is off, focusing by itself.</summary>
	public struct ReSekaiLens
	{
		public const int Auto = 0;
		public const int Manual = -1;
		public const float DefaultDistance = 5f;
		public const float MinDistance = 0.5f;
		public const float MaxDistance = 50f;

		/// <summary>0 (off) to 1.</summary>
		public float Blur;
		/// <summary><see cref="Auto"/>, <see cref="Manual"/> (at <see cref="Distance"/>), or performer n, counted from 1.</summary>
		public int Focus;
		/// <summary>Metres along the view, for <see cref="Manual"/>.</summary>
		public float Distance;

		public bool SameFocus(ReSekaiLens other) => Focus == other.Focus && (Focus != Manual || Mathf.Approximately(Distance, other.Distance));
	}

	/// <summary>A lens on its way from one keyframe's to the next one's: the focus is pulled between two things that both may move.</summary>
	public struct ReSekaiLensPull
	{
		/// <summary>From.Blur is already the blur at this point.</summary>
		public ReSekaiLens From;
		public ReSekaiLens To;
		/// <summary>0 at From, 1 at To.</summary>
		public float Weight;

		public ReSekaiLensPull(ReSekaiLens lens)
		{
			From = To = lens;
			Weight = 0f;
		}
	}

	/// <summary>
	/// Draws the free camera's depth of field with the game's own effect (SekaiDof). Every material writes how far out of
	/// focus it is, (1 - focus / depth) * strength within -1..1, and the effect mixes the sharp picture with a blurred one by it.
	/// The game works the strength out from an aperture and a focal length; here it is set as it is, so that the same setting
	/// looks alike near and far. A volume of its own above the content's: SekaiVL's camera switches the content's off for every render.
	/// </summary>
	public sealed class ReSekaiDepthOfField : IDisposable
	{
		/// <summary>The strength at full blur: something twice as far away as the focus is then as blurred as it gets.</summary>
		private const float FullStrength = 2f;
		/// <summary>Below ReSekaiFlatEffectsOff's, which takes the effect out of panoramas and VR.</summary>
		private const float VolumePriority = 500000f;
		private const float SwitchRate = 8f;

		private GameObject holder;
		private VolumeProfile profile;
		private Volume volume;
		private SekaiDof dof;

		private int target = -1;
		private float shift;
		private bool settled;
		private float lastTargetDistance;
		private Vector3 lastPosition;
		private Quaternion lastRotation = Quaternion.identity;

		public bool Active => volume != null && volume.enabled;

		/// <summary>After the camera has its pose for this frame; <paramref name="blur"/> 0 switches the effect off.</summary>
		public void Apply(Camera camera, float blur, float distance)
		{
			if (blur <= 0f || camera == null)
			{
				Release();
				return;
			}
			if (volume == null) Create(camera.gameObject.layer);
			holder.layer = camera.gameObject.layer;
			volume.enabled = true;
			dof.focusDistance.value = distance;
			Shader.SetGlobalVector(Sekai.ShaderPropertyID.CoCParams, new Vector4(distance, Mathf.Clamp01(blur) * FullStrength, 0f, 0f));
		}

		/// <summary>Switches the effect off and gives the content's own depth of field its values back, which it only writes when they change.</summary>
		private void Release()
		{
			if (!Active) return;
			volume.enabled = false;
			foreach (PostEffectV2 post in UnityEngine.Object.FindObjectsOfType<PostEffectV2>())
			{
				if (post.TryGetComponent(out Volume own) && own.HasInstantiatedProfile() && own.profile.TryGet(out SekaiDof content) && content.IsActive()) post.ApplySekaiDoF();
			}
		}

		private void Create(int layer)
		{
			profile = ScriptableObject.CreateInstance<VolumeProfile>();
			profile.hideFlags = HideFlags.HideAndDontSave;
			dof = profile.Add<SekaiDof>();
			// Only says that the effect is on; the strength goes to the materials.
			dof.focalLength.Override(100f);
			dof.aperture.Override(1f);
			dof.focusDistance.Override(ReSekaiLens.DefaultDistance);
			dof.disableForeBokeh.Override(false);
			holder = new GameObject("ReSekaiDepthOfField") { layer = layer, hideFlags = HideFlags.DontSave };
			volume = holder.AddComponent<Volume>();
			volume.isGlobal = true;
			volume.priority = VolumePriority;
			volume.weight = 1f;
			volume.sharedProfile = profile;
		}

		public void Dispose()
		{
			if (holder != null) UnityEngine.Object.Destroy(holder);
			if (profile != null)
			{
				foreach (VolumeComponent component in profile.components) UnityEngine.Object.Destroy(component);
				UnityEngine.Object.Destroy(profile);
			}
			holder = null;
			profile = null;
			volume = null;
		}

		// ------------------------------------------------------------------ focus

		/// <summary>The distance a pull is at now, in metres along the view.</summary>
		public float FocusOf(IReSekaiPlayer player, ReSekaiFreeCamera free, Camera camera, ReSekaiLensPull pull, Predicate<int> leftOut)
		{
			Transform view = camera.transform;
			// A cut, a seek or a paused show: nothing to ease from.
			bool jumped = !settled || Time.deltaTime <= 0f || (view.position - lastPosition).sqrMagnitude > 2f || Quaternion.Angle(view.rotation, lastRotation) > 25f;
			lastPosition = view.position;
			lastRotation = view.rotation;
			settled = true;
			float from = DistanceOf(player, free, view, pull.From, leftOut, jumped);
			if (pull.Weight <= 0f || pull.From.SameFocus(pull.To)) return from;
			return Mathf.Lerp(from, DistanceOf(player, free, view, pull.To, leftOut, jumped), pull.Weight);
		}

		private float DistanceOf(IReSekaiPlayer player, ReSekaiFreeCamera free, Transform view, ReSekaiLens lens, Predicate<int> leftOut, bool jumped)
		{
			if (lens.Focus == ReSekaiLens.Manual) return Clamp(lens.Distance);
			if (lens.Focus > 0) return DepthOf(player, view, lens.Focus - 1, out float depth, out _) ? depth : LastDistance;
			return AutoDistance(player, free, view, leftOut, jumped);
		}

		private float LastDistance => lastTargetDistance > 0f ? lastTargetDistance : ReSekaiLens.DefaultDistance;

		/// <summary>
		/// Whoever the camera follows or looks at, else whoever is nearest to the middle of the picture. The one in focus
		/// keeps it until somebody else is clearly nearer to the middle, and the change takes a moment (on engine time, so a
		/// recording has it like the playback).
		/// </summary>
		private float AutoDistance(IReSekaiPlayer player, ReSekaiFreeCamera free, Transform view, Predicate<int> leftOut, bool jumped)
		{
			int followed = free.TrackCharacterIndex >= 0 ? free.TrackCharacterIndex : free.LockOnCharacterIndex;
			int best = -1;
			float bestDepth = 0f;
			if (followed >= 0 && DepthOf(player, view, followed, out float followedDepth, out _))
			{
				best = followed;
				bestDepth = followedDepth;
			}
			else
			{
				float bestAngle = float.MaxValue;
				for (int i = 0; i < player.CharacterCount; i++)
				{
					if (leftOut != null && leftOut(i) || !ReSekaiStageMap.IsShown(player.ModelToFollow(i)) || !DepthOf(player, view, i, out float depth, out float angle)) continue;
					if (i == target && !jumped) angle *= 0.7f;
					if (angle >= bestAngle) continue;
					bestAngle = angle;
					best = i;
					bestDepth = depth;
				}
			}
			if (best < 0)
			{
				// Nobody there: the focus stays where it was.
				target = -1;
				shift = 0f;
				return LastDistance;
			}
			shift = jumped ? 0f : best != target && target >= 0 ? LastDistance - bestDepth : shift * Mathf.Exp(-SwitchRate * Time.deltaTime);
			target = best;
			lastTargetDistance = Clamp(bestDepth + shift);
			return lastTargetDistance;
		}

		/// <summary>How far along the view a performer's head is, and how far it is from the middle of the picture; false when not on the stage or behind the camera.</summary>
		private static bool DepthOf(IReSekaiPlayer player, Transform view, int index, out float depth, out float angle)
		{
			depth = angle = 0f;
			if (index < 0 || index >= player.CharacterCount) return false;
			CharacterModel model = player.ModelToFollow(index);
			if (model == null || !model.gameObject.activeInHierarchy) return false;
			Vector3 head = model.HeadJoint != null ? model.HeadJoint.transform.position : model.transform.position + Vector3.up * 1.4f;
			Vector3 local = Quaternion.Inverse(view.rotation) * (head - view.position);
			if (local.z < 0.2f) return false;
			depth = Clamp(local.z);
			angle = Mathf.Atan2(new Vector2(local.x, local.y).magnitude, local.z);
			return true;
		}

		private static float Clamp(float distance) => Mathf.Clamp(distance, ReSekaiLens.MinDistance, ReSekaiLens.MaxDistance);
	}
}
