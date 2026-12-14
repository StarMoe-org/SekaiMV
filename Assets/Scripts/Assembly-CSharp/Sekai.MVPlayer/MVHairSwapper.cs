using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Core;
using Sekai.Live;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>Diagnostic summary produced by <see cref="MVHairSwapper"/> for UI display and logging.</summary>
	public sealed class MVHairFitMetrics
	{
		public float WidthRatio = 1f;
		public float ForeheadDeltaMm;
		public float EyeDeltaMm;
		public float ClipBeforeMaxMm;
		public int ClipBeforeCount;
		public float ClipAfterMaxMm;
		public int ClipAfterCount;
		public int ClipExtraCount;
		public float ClipExtraMaxMm;
		public int EarSeamSnapped;
		public float EarSeamMaxMm = -1f;
		public bool EarSeamProjected;
		public int VertexCount;
		public int AccContactVerts;
		public string ColorModeLabel = string.Empty;
		public bool UsedSphericalFit;
	}

	/// <summary>
	/// Attached to the assembled <see cref="CharacterModel"/> root:
	/// - Owns all runtime-cloned meshes, materials, and textures created by <see cref="MVHairSwapper"/>.
	/// - Supports 60fps live 3D fit tweaks (FitBlend / Scale X,Y,Z / Offset Y,Z) without rebuilding the character.
	/// - Automatically tracks universal <c>head_optional</c> accessories (a01..a10 / Head) and kept donor <c>Acc</c> meshes
	///   onto the fitted hair surface with zero floating or rigid-ornament distortion (ported from SekaiGachaCostume).
	/// </summary>
	public sealed class MVHairSwapRuntime : MonoBehaviour
	{
		private struct AnchorBinding
		{
			public Quaternion MeshToBoneRot;
			public int[] SampleIndices;
			public float[] SampleWeights;
		}

		private struct OptionalAccEntry
		{
			public Transform Target;
			public Vector3 BaseLocalPos;
			public string BoneName;
		}

		private struct DonorAccMeshEntry
		{
			public Mesh ClonedMesh;
			public Vector3[] BaseVerts;
			public Vector3[] WorkVerts;
			public int[] SampleIndices;   // flat [v * K + k]
			public float[] SampleWeights; // flat [v * K + k]
			public int K;
		}

		private readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
		private readonly Dictionary<string, AnchorBinding> anchorBindings = new Dictionary<string, AnchorBinding>(StringComparer.Ordinal);
		private readonly List<OptionalAccEntry> optionalAccessories = new List<OptionalAccEntry>();
		private readonly List<DonorAccMeshEntry> donorAccMeshes = new List<DonorAccMeshEntry>();

		private Mesh clonedHairMesh;
		private Vector3[] baseVertices;
		private Vector3[] fitDeltas;
		private Vector3[] workVertices;
		private Vector2[] regionWeights;
		private Vector3 skullPivot = new Vector3(0f, 0.088f, 0.004f);

		public MVHairSwapSpec AppliedSpec { get; private set; }
		public MVHairFitMetrics Metrics { get; private set; }
		public bool CanLiveTweak => clonedHairMesh != null && baseVertices != null && workVertices != null;

		public void Track(UnityEngine.Object asset)
		{
			if (asset != null) owned.Add(asset);
		}

		public void Initialize(Mesh mesh, Vector3[] rawVertices, Vector3[] deltas, Vector3 pivot, MVHairSwapSpec spec, MVHairFitMetrics metrics, Transform[] bones = null)
		{
			clonedHairMesh = mesh;
			baseVertices = rawVertices;
			fitDeltas = deltas;
			skullPivot = pivot;
			workVertices = rawVertices != null ? new Vector3[rawVertices.Length] : null;
			regionWeights = null;
			if (rawVertices != null && mesh != null)
			{
				BuildRegionWeights(bones ?? Array.Empty<Transform>());
			}
			AppliedSpec = spec != null ? spec.Clone() : null;
			Metrics = metrics;
		}

		// Compute regional weights once in donor bind pose so 60fps slider drags never query bones or allocate arrays.
		private void BuildRegionWeights(Transform[] bones)
		{
			BoneWeight[] weights = clonedHairMesh.boneWeights;
			var headBone = new bool[bones.Length];
			bool anyHeadBone = false;
			for (int i = 0; i < bones.Length; i++)
			{
				bool isHead = bones[i] != null && (bones[i].name == "Head" || bones[i].name == "Neck");
				headBone[i] = isHead;
				if (isHead) anyHeadBone = true;
			}
			bool hasWeights = weights != null && weights.Length == baseVertices.Length && anyHeadBone;

			regionWeights = new Vector2[baseVertices.Length];
			for (int i = 0; i < baseVertices.Length; i++)
			{
				float head = 0f;
				if (hasWeights)
				{
					BoneWeight bw = weights[i];
					if ((uint)bw.boneIndex0 < (uint)headBone.Length && headBone[bw.boneIndex0]) head += bw.weight0;
					if ((uint)bw.boneIndex1 < (uint)headBone.Length && headBone[bw.boneIndex1]) head += bw.weight1;
					if ((uint)bw.boneIndex2 < (uint)headBone.Length && headBone[bw.boneIndex2]) head += bw.weight2;
					if ((uint)bw.boneIndex3 < (uint)headBone.Length && headBone[bw.boneIndex3]) head += bw.weight3;
				}
				regionWeights[i] = RegionWeights(baseVertices[i], head);
			}
		}

		private static float Ramp(float lo, float hi, float v) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(lo, hi, v));

		// x: tip protection weight, y: front bangs region weight.
		internal static Vector2 RegionWeights(Vector3 p, float headWeight)
		{
			float tip = 1f - Ramp(-0.10f, Mathf.Lerp(0.045f, -0.025f, headWeight), p.y);
			float fringe = Ramp(0.022f, 0.052f, p.z)
				* (1f - Ramp(0.036f, 0.060f, Mathf.Abs(p.x)))
				* Ramp(0.025f, 0.060f, p.y)
				* (1f - Ramp(0.110f, 0.145f, p.y));
			return new Vector2(tip, fringe);
		}

		/// <summary>
		/// Captures nearest-24 hair vertex bindings around <paramref name="donorHead"/> and its <c>a01..a10</c> mount points
		/// while the donor prefab is still in its original bindpose hierarchy (BEFORE <c>ModelCombineSetup</c> moves Head).
		/// </summary>
		public void CaptureBoneAnchors(SkinnedMeshRenderer donorHairSmr, Transform donorHead)
		{
			anchorBindings.Clear();
			if (donorHairSmr == null || donorHead == null || baseVertices == null || baseVertices.Length == 0) return;

			var candidates = new List<Transform> { donorHead };
			Transform[] allChildren = donorHead.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < allChildren.Length; i++)
			{
				Transform tr = allChildren[i];
				if (tr == null || tr == donorHead) continue;
				if (tr.name.Length >= 2 && tr.name[0] == 'a' && char.IsDigit(tr.name[1]))
				{
					candidates.Add(tr);
				}
			}

			Transform hairTr = donorHairSmr.transform;
			for (int c = 0; c < candidates.Count; c++)
			{
				Transform bone = candidates[c];
				if (anchorBindings.ContainsKey(bone.name)) continue;

				Vector3 boneMeshPos = hairTr.InverseTransformPoint(bone.position);
				Quaternion meshToBoneRot = Quaternion.Inverse(bone.rotation) * hairTr.rotation;

				// a01 / Head sits near the neck root (y < 75mm): sample the crown region to avoid drooping hair tips.
				bool isCenterAnchor = boneMeshPos.y < 0.075f;
				Vector3 queryPos = isCenterAnchor ? new Vector3(0f, 0.145f, 0.005f) : boneMeshPos;
				float minY = isCenterAnchor ? 0.095f : 0.065f;
				float sigma = isCenterAnchor ? 0.045f : 0.032f;

				BuildNearestSamples(baseVertices, queryPos, minY, 24, sigma, out int[] idxs, out float[] wts);
				if (idxs != null && idxs.Length > 0)
				{
					anchorBindings[bone.name] = new AnchorBinding
					{
						MeshToBoneRot = meshToBoneRot,
						SampleIndices = idxs,
						SampleWeights = wts
					};
				}
			}
		}

		/// <summary>
		/// Registers a kept donor Acc mesh (e.g., from dedicated <c>head_and_hair</c> headgear or when Acc stripping is off)
		/// so every Acc vertex follows the fitted hair surface via wide Gaussian K=6 weights without distorting rigid ornaments.
		/// </summary>
		public void RegisterDonorAccRenderer(SkinnedMeshRenderer accSmr)
		{
			if (accSmr == null || accSmr.sharedMesh == null || baseVertices == null || baseVertices.Length == 0) return;
			Mesh cloned = UnityEngine.Object.Instantiate(accSmr.sharedMesh);
			cloned.name = accSmr.sharedMesh.name + "_MVSwappedAcc";
			if (!cloned.isReadable)
			{
				UnityEngine.Object.Destroy(cloned);
				return;
			}
			Track(cloned);

			Vector3[] accRaw = cloned.vertices;
			int nAcc = accRaw.Length;
			const int K = 6;
			const float invTwoSigma2 = 1f / (2f * 0.045f * 0.045f);
			var flatIdx = new int[nAcc * K];
			var flatW = new float[nAcc * K];
			var bestIdx = new int[K];
			var bestD2 = new float[K];

			for (int vi = 0; vi < nAcc; vi++)
			{
				Vector3 ap = accRaw[vi];
				for (int k = 0; k < K; k++) { bestIdx[k] = 0; bestD2[k] = float.MaxValue; }

				for (int hi = 0; hi < baseVertices.Length; hi++)
				{
					Vector3 hp = baseVertices[hi];
					float dx = hp.x - ap.x;
					float dy = hp.y - ap.y;
					float dz = hp.z - ap.z;
					float d2 = dx * dx + dy * dy + dz * dz;
					if (d2 >= bestD2[K - 1]) continue;

					int pos = K - 1;
					while (pos > 0 && d2 < bestD2[pos - 1])
					{
						bestD2[pos] = bestD2[pos - 1];
						bestIdx[pos] = bestIdx[pos - 1];
						pos--;
					}
					bestD2[pos] = d2;
					bestIdx[pos] = hi;
				}

				float wSum = 0f;
				int rowOff = vi * K;
				for (int k = 0; k < K; k++)
				{
					float w = Mathf.Exp(-bestD2[k] * invTwoSigma2);
					flatIdx[rowOff + k] = bestIdx[k];
					flatW[rowOff + k] = w;
					wSum += w;
				}
				if (wSum > 1e-6f)
				{
					float inv = 1f / wSum;
					for (int k = 0; k < K; k++) flatW[rowOff + k] *= inv;
				}
				else
				{
					flatW[rowOff] = 1f;
				}
			}

			accSmr.sharedMesh = cloned;
			donorAccMeshes.Add(new DonorAccMeshEntry
			{
				ClonedMesh = cloned,
				BaseVerts = accRaw,
				WorkVerts = new Vector3[nAcc],
				SampleIndices = flatIdx,
				SampleWeights = flatW,
				K = K
			});
		}

		/// <summary>
		/// Registers a mounted universal <c>head_optional</c> accessory (under <c>a01..a10</c> or <c>Head</c>)
		/// and immediately offsets it onto the fitted hair surface.
		/// </summary>
		public void RegisterOptionalAccessory(Transform accTransform, string attachBoneName)
		{
			if (accTransform == null || string.IsNullOrEmpty(attachBoneName)) return;
			optionalAccessories.Add(new OptionalAccEntry
			{
				Target = accTransform,
				BaseLocalPos = accTransform.localPosition,
				BoneName = attachBoneName
			});
			UpdateOptionalAccessories();
		}

		public void ApplyTweaks(MVHairSwapSpec spec)
		{
			if (spec == null) return;
			if (AppliedSpec != null)
			{
				AppliedSpec.fitBlend = spec.fitBlend;
				AppliedSpec.extraWidthScale = spec.extraWidthScale;
				AppliedSpec.extraScaleY = spec.extraScaleY;
				AppliedSpec.extraScaleZ = spec.extraScaleZ;
				AppliedSpec.extraOffsetY = spec.extraOffsetY;
				AppliedSpec.extraOffsetZ = spec.extraOffsetZ;
				AppliedSpec.tipProtect = spec.tipProtect;
				AppliedSpec.bangOffsetY = spec.bangOffsetY;
				AppliedSpec.bangOffsetZ = spec.bangOffsetZ;
			}
			ApplyTweaks(
				spec.autoFitHead ? spec.fitBlend : 0f,
				spec.extraWidthScale,
				spec.extraScaleY,
				spec.extraScaleZ,
				spec.extraOffsetY,
				spec.extraOffsetZ,
				spec.tipProtect,
				spec.bangOffsetY,
				spec.bangOffsetZ);
		}

		public void ApplyTweaks(
			float fitBlend, float scaleX, float scaleY, float scaleZ,
			float offsetYMeters, float offsetZMeters,
			float tipProtect = 1f, float bangOffsetYMeters = 0f, float bangOffsetZMeters = 0f)
		{
			if (clonedHairMesh == null || baseVertices == null || workVertices == null) return;

			float fb = Mathf.Clamp(fitBlend, 0f, 1.5f);
			float sx = Mathf.Clamp(scaleX <= 0f ? 1f : scaleX, 0.72f, 1.38f);
			float sy = Mathf.Clamp(scaleY <= 0f ? 1f : scaleY, 0.72f, 1.38f);
			float sz = Mathf.Clamp(scaleZ <= 0f ? 1f : scaleZ, 0.72f, 1.38f);
			float oy = Mathf.Clamp(offsetYMeters, -0.06f, 0.06f);
			float oz = Mathf.Clamp(offsetZMeters, -0.06f, 0.06f);
			float protect = Mathf.Clamp01(tipProtect);
			float bangY = Mathf.Clamp(bangOffsetYMeters, -0.010f, 0.010f);
			float bangZ = Mathf.Clamp(bangOffsetZMeters, -0.008f, 0.008f);

			bool hasDeltas = fitDeltas != null && fitDeltas.Length == baseVertices.Length;
			bool hasRegions = regionWeights != null && regionWeights.Length == baseVertices.Length;
			float px = skullPivot.x;
			float py = skullPivot.y;
			float pz = skullPivot.z;

			for (int i = 0; i < baseVertices.Length; i++)
			{
				Vector3 p = baseVertices[i];
				if (hasDeltas && fb > 1e-5f)
				{
					Vector3 d = fitDeltas[i];
					p.x += d.x * fb;
					p.y += d.y * fb;
					p.z += d.z * fb;
				}
				// Protection applies only to manual scale/offset, never weakening auto-fit or altering skin weights.
				Vector2 region = hasRegions ? regionWeights[i] : Vector2.zero;
				float follow = 1f - protect * region.x;
				p.x += (p.x - px) * (sx - 1f) * follow;
				p.y += ((p.y - py) * (sy - 1f) + oy) * follow + bangY * region.y;
				p.z += ((p.z - pz) * (sz - 1f) + oz) * follow + bangZ * region.y;
				workVertices[i] = p;
			}

			clonedHairMesh.vertices = workVertices;
			clonedHairMesh.RecalculateBounds();

			UpdateDonorAccMeshes();
			UpdateOptionalAccessories();
		}

		private void UpdateDonorAccMeshes()
		{
			if (donorAccMeshes.Count == 0 || baseVertices == null || workVertices == null) return;
			for (int e = 0; e < donorAccMeshes.Count; e++)
			{
				DonorAccMeshEntry entry = donorAccMeshes[e];
				if (entry.ClonedMesh == null) continue;
				int n = entry.BaseVerts.Length;
				int K = entry.K;
				for (int vi = 0; vi < n; vi++)
				{
					Vector3 accDelta = Vector3.zero;
					int rowOff = vi * K;
					for (int k = 0; k < K; k++)
					{
						int hi = entry.SampleIndices[rowOff + k];
						float w = entry.SampleWeights[rowOff + k];
						accDelta += (workVertices[hi] - baseVertices[hi]) * w;
					}
					entry.WorkVerts[vi] = entry.BaseVerts[vi] + accDelta;
				}
				entry.ClonedMesh.vertices = entry.WorkVerts;
				entry.ClonedMesh.RecalculateBounds();
			}
		}

		private void UpdateOptionalAccessories()
		{
			if (optionalAccessories.Count == 0 || baseVertices == null || workVertices == null) return;
			for (int i = 0; i < optionalAccessories.Count; i++)
			{
				OptionalAccEntry entry = optionalAccessories[i];
				if (entry.Target == null) continue;
				if (!anchorBindings.TryGetValue(entry.BoneName, out AnchorBinding binding))
				{
					if (!anchorBindings.TryGetValue("Head", out binding)) continue;
				}
				Vector3 meanMeshDelta = Vector3.zero;
				for (int s = 0; s < binding.SampleIndices.Length; s++)
				{
					int hi = binding.SampleIndices[s];
					meanMeshDelta += (workVertices[hi] - baseVertices[hi]) * binding.SampleWeights[s];
				}
				Vector3 localDelta = binding.MeshToBoneRot * meanMeshDelta;
				entry.Target.localPosition = entry.BaseLocalPos + localDelta;
			}
		}

		private static void BuildNearestSamples(Vector3[] verts, Vector3 queryPos, float minY, int maxK, float sigma, out int[] outIdx, out float[] outW)
		{
			int kCount = Mathf.Min(maxK, verts.Length);
			var bestIdx = new int[kCount];
			var bestD2 = new float[kCount];
			for (int k = 0; k < kCount; k++) { bestIdx[k] = -1; bestD2[k] = float.MaxValue; }

			int found = 0;
			for (int i = 0; i < verts.Length; i++)
			{
				Vector3 v = verts[i];
				if (v.y < minY) continue;
				float dx = v.x - queryPos.x;
				float dy = v.y - queryPos.y;
				float dz = v.z - queryPos.z;
				float d2 = dx * dx + dy * dy + dz * dz;
				if (d2 >= bestD2[kCount - 1]) continue;

				int pos = kCount - 1;
				while (pos > 0 && d2 < bestD2[pos - 1])
				{
					bestD2[pos] = bestD2[pos - 1];
					bestIdx[pos] = bestIdx[pos - 1];
					pos--;
				}
				bestD2[pos] = d2;
				bestIdx[pos] = i;
				if (found < kCount) found++;
			}

			if (found == 0)
			{
				outIdx = Array.Empty<int>();
				outW = Array.Empty<float>();
				return;
			}

			outIdx = new int[found];
			outW = new float[found];
			float invTwoSigma2 = 1f / (2f * sigma * sigma);
			float wSum = 0f;
			for (int k = 0; k < found; k++)
			{
				outIdx[k] = bestIdx[k];
				float w = Mathf.Exp(-bestD2[k] * invTwoSigma2);
				outW[k] = w;
				wSum += w;
			}
			if (wSum > 1e-6f)
			{
				float inv = 1f / wSum;
				for (int k = 0; k < found; k++) outW[k] *= inv;
			}
			else
			{
				outW[0] = 1f;
			}
		}

		public void ClearAndDestroy()
		{
			for (int i = 0; i < owned.Count; i++)
			{
				if (owned[i] != null) UnityEngine.Object.Destroy(owned[i]);
			}
			owned.Clear();
			anchorBindings.Clear();
			optionalAccessories.Clear();
			donorAccMeshes.Clear();
			clonedHairMesh = null;
			baseVertices = null;
			fitDeltas = null;
			workVertices = null;
			regionWeights = null;
			AppliedSpec = null;
			Metrics = null;
		}

		private void OnDestroy()
		{
			ClearAndDestroy();
		}
	}

	/// <summary>
	/// On-device pure-C# cross-character 3D hairstyle transplant engine (full SekaiGachaCostume v3 port):
	/// 1. 72x36 spherical skull-envelope delta transfer + eye-height bangs alignment + Head/Neck tip protection
	///    + ear-root/ear-top open-border Shepard IDW seam sealing + 2-pass relative-clearance anti-clipping.
	/// 2. Target Face B forehead old bangs shadow cleanup + new fitted donor bangs 3D shadow rebaking.
	/// 3. Spatial-aware 3-zone OKLab hair dyeing (solid, 5-band root->tip vertical gradient, L/R split two-tone dual submesh,
	///    dual-color source normalization, and stripped-Acc contact indentation shadow cleanup).
	/// 4. Donor rig preservation (Neck/Head/SpringBone/Constraints), donor Acc mesh surface tracking, and universal
	///    head_optional accessory bone-anchor tracking with 60fps live tweaks via <see cref="MVHairSwapRuntime"/>.
	/// </summary>
	public static partial class MVHairSwapper
	{
		internal enum MaterialKind
		{
			Face,
			Hair,
			Accessory,
			Eye,
			Eyebrow,
			Eyelash,
			Eyelight
		}

		internal sealed class FaceAnatomy
		{
			public Vector3[] SkinVerts;
			public float HalfWidth;
			public float YMax;
			public float YMin;
			public float ZForehead;
			public float EyeY;
			public float BrowY;
		}

		private const int GridAz = 72;
		private const int GridEl = 36;
		private static readonly Vector3 SkullCenter = new Vector3(0f, 0.084f, 0.002f);
		private static readonly Vector3 DefaultFitAnchor = new Vector3(0f, 0.088f, 0.004f);

		/// <summary>
		/// Replaces <paramref name="faceB"/> with a hybrid face prefab holding Face B + fitted, B-dyed Hair A + A's hair physics rig.
		/// Returns <paramref name="faceB"/> untouched on any missing piece so playback never breaks.
		/// </summary>
		public static GameObject ApplySwap(
			CharacterModel characterModel,
			GameObject faceB,
			CharacterModelPartsGroup partsGroup,
			Color? skinShadowColor = null)
		{
			if (faceB == null || partsGroup?.DonorHair?.Prefab == null || partsGroup.HairSwap == null || !partsGroup.HairSwap.IsActive)
			{
				return faceB;
			}

			MVHairSwapSpec spec = partsGroup.HairSwap;
			MVHairSwapRuntime runtime = null;
			if (characterModel != null)
			{
				runtime = characterModel.GetComponent<MVHairSwapRuntime>();
				if (runtime == null) runtime = characterModel.gameObject.AddComponent<MVHairSwapRuntime>();
				runtime.ClearAndDestroy();
			}

			GameObject faceA = CP.GameObjectUtility.Instantiate(partsGroup.DonorHair.Prefab, faceB.transform.parent);
			if (faceA == null) return faceB;
			faceA.hideFlags = HideFlags.HideAndDontSave;

			try
			{
				SkinnedMeshRenderer[] bRenderers = faceB.GetComponentsInChildren<SkinnedMeshRenderer>(true);
				SkinnedMeshRenderer[] aRenderers = faceA.GetComponentsInChildren<SkinnedMeshRenderer>(true);

				SkinnedMeshRenderer faceBSmr = FindRendererByName(bRenderers, "Face") ?? bRenderers.FirstOrDefault();
				SkinnedMeshRenderer hairBSmr = FindRendererByName(bRenderers, "Hair") ?? FindRendererByPrefix(bRenderers, "Hair");
				SkinnedMeshRenderer faceASmr = FindRendererByName(aRenderers, "Face");
				SkinnedMeshRenderer hairASmr = FindRendererByName(aRenderers, "Hair") ?? FindRendererByPrefix(aRenderers, "Hair");
				SkinnedMeshRenderer accASmr = FindRendererByName(aRenderers, "Acc");

				if (faceBSmr == null || faceASmr == null || hairASmr == null)
				{
					Debug.LogWarning("[MVHairSwapper] missing Face or Hair SkinnedMeshRenderer; keeping native hair.");
					UnityEngine.Object.DestroyImmediate(faceA);
					return faceB;
				}

				Transform donorBoneRoot = hairASmr.rootBone != null ? hairASmr.rootBone : faceA.transform;
				Transform neckA = FindBone(faceASmr, donorBoneRoot, faceA.transform, "Neck");
				Transform headA = FindBone(faceASmr, donorBoneRoot, faceA.transform, "Head");
				if (neckA == null || headA == null)
				{
					Debug.LogWarning("[MVHairSwapper] missing Neck/Head on donor prefab; keeping native hair.");
					UnityEngine.Object.DestroyImmediate(faceA);
					return faceB;
				}

				bool stripAcc = spec.EffectiveStripBuiltInAccessory;
				var metrics = new MVHairFitMetrics();

				// 1. Compute 3D skull-envelope fit deltas (before stripping Acc or destroying Face A).
				Mesh origHairMesh = hairASmr.sharedMesh;
				Mesh clonedHairMesh = null;
				Vector3[] rawHairVerts = null;
				Vector3[] fitDeltas = null;
				Vector3[] fittedHairVerts = null;
				Vector3 skullPivot = DefaultFitAnchor;

				if (origHairMesh != null && origHairMesh.isReadable)
				{
					clonedHairMesh = UnityEngine.Object.Instantiate(origHairMesh);
					clonedHairMesh.name = origHairMesh.name + "_MVHairSwapped";
					runtime?.Track(clonedHairMesh);

					rawHairVerts = clonedHairMesh.vertices;
					metrics.VertexCount = rawHairVerts.Length;

					if (spec.autoFitHead)
					{
						if (faceASmr.sharedMesh != null && faceASmr.sharedMesh.isReadable
							&& faceBSmr.sharedMesh != null && faceBSmr.sharedMesh.isReadable)
						{
							fitDeltas = ComputeSphericalHairFitDeltas(
								hairASmr, clonedHairMesh, rawHairVerts,
								faceASmr, faceBSmr, spec,
								out fittedHairVerts, out skullPivot, metrics);
							metrics.UsedSphericalFit = true;
						}
						else
						{
							// Defensive fallback if a bundle somehow bypassed readability patching.
							fitDeltas = ComputeBoundsFallbackDeltas(rawHairVerts, faceASmr, faceBSmr, out fittedHairVerts, out skullPivot, metrics);
							metrics.UsedSphericalFit = false;
						}
					}
					else
					{
						skullPivot = ComputeDefaultSkullPivot(rawHairVerts);
						fittedHairVerts = rawHairVerts;
					}
				}

				// 2. Spatial-aware 3-zone OKLab hair dyeing + Acc contact shadow cleanup + optional L/R split submesh.
				//    (Runs while donor Acc mesh is still intact so Acc contact shadow cleanup can inspect its vertices.)
				bool hasManualColorTweaks = Mathf.Abs(spec.hueShift) > 0.001f
					|| Mathf.Abs(spec.satScale - 1f) > 0.005f
					|| Mathf.Abs(spec.valOffset) > 0.002f;
				bool needAccContactClean = stripAcc && accASmr != null && accASmr.sharedMesh != null && accASmr.sharedMesh.isReadable;
				if ((spec.matchTargetColor && hairBSmr != null && spec.colorBlend > 0.001f) || hasManualColorTweaks || needAccContactClean)
				{
					DyeHairMaterials(
						hairASmr, clonedHairMesh, rawHairVerts,
						hairBSmr,
						stripAcc ? accASmr : null,
						spec, runtime, metrics);
				}

				// 3. Forehead old bangs shadow cleanup + new donor bangs 3D shadow rebake on Face B textures.
				string foreheadMode = spec.EffectiveForeheadMode;
				if (foreheadMode != MVHairSwapSpec.ForeheadRaw
					&& faceBSmr.sharedMesh != null && faceBSmr.sharedMesh.isReadable
					&& fittedHairVerts != null && clonedHairMesh != null)
				{
					Color shadowTint = skinShadowColor ?? new Color(228f / 255f, 197f / 255f, 204f / 255f, 1f);
					ProcessFaceForeheadTextures(faceBSmr, clonedHairMesh, fittedHairVerts, shadowTint, foreheadMode, runtime);
				}

				// 4. Filter donor renderers: remove donor Face A; strip donor Acc SkinnedMeshRenderers & static MeshRenderers when requested.
				var keptDonorAccs = new List<SkinnedMeshRenderer>();
				for (int i = 0; i < aRenderers.Length; i++)
				{
					SkinnedMeshRenderer r = aRenderers[i];
					if (r == null) continue;
					bool isFace = r == faceASmr || string.Equals(r.name, "Face", StringComparison.OrdinalIgnoreCase);
					bool isHair = r == hairASmr || r.name.StartsWith("Hair", StringComparison.OrdinalIgnoreCase);
					if (isFace)
					{
						continue;
					}
					if (!isHair)
					{
						if (stripAcc)
						{
							RemoveRendererSafely(r);
						}
						else
						{
							keptDonorAccs.Add(r);
						}
					}
				}
				if (stripAcc)
				{
					MeshRenderer[] staticRenderers = faceA.GetComponentsInChildren<MeshRenderer>(true);
					for (int i = 0; i < staticRenderers.Length; i++)
					{
						if (staticRenderers[i] != null) staticRenderers[i].enabled = false;
					}
				}

				// 5. Assign fitted Hair mesh, initialize MVHairSwapRuntime, capture bone anchors BEFORE ModelCombineSetup,
				//    register kept donor Acc meshes, and apply initial tweaks.
				if (clonedHairMesh != null && rawHairVerts != null)
				{
					hairASmr.sharedMesh = clonedHairMesh;
					if (runtime != null)
					{
						runtime.Initialize(clonedHairMesh, rawHairVerts, fitDeltas, skullPivot, spec, metrics, hairASmr.bones);
						runtime.CaptureBoneAnchors(hairASmr, headA);
						for (int i = 0; i < keptDonorAccs.Count; i++)
						{
							runtime.RegisterDonorAccRenderer(keptDonorAccs[i]);
						}
						runtime.ApplyTweaks(spec);
					}
					else if (fittedHairVerts != null)
					{
						clonedHairMesh.vertices = fittedHairVerts;
						clonedHairMesh.RecalculateBounds();
					}
				}
				else if (spec.autoFitHead || Mathf.Abs(spec.extraWidthScale - 1f) > 0.002f || Mathf.Abs(spec.extraOffsetY) > 0.0002f || Mathf.Abs(spec.extraOffsetZ) > 0.0002f)
				{
					// Non-readable Hair mesh fallback: dedicated proxy under Head so Face B remains untouched.
					ApplyNonReadableHairProxy(hairASmr, headA, faceASmr, faceBSmr, spec);
				}

				// 6. Graft Face B (with all 59 BlendShapes & SekaiCharacterEye) onto donor A's intact Neck/Head/Hair rig.
				//    Prefer donor Face A's rootBone (which contains Neck -> Head) for ModelCombineSetup compatibility.
				RebindFaceBones(faceBSmr, faceA.transform, faceASmr, neckA, headA);
				Vector3 refPos = faceASmr.transform.localPosition;
				Quaternion refRot = faceASmr.transform.localRotation;
				Vector3 refScale = faceASmr.transform.localScale;
				faceBSmr.transform.SetParent(faceA.transform, worldPositionStays: false);
				faceBSmr.transform.localPosition = refPos;
				faceBSmr.transform.localRotation = refRot;
				faceBSmr.transform.localScale = refScale;
				faceBSmr.gameObject.name = "Face";

				// Destroy donor Face A immediately so ModelCombineSetup only sees [Face B, Hair A, (optional donor Acc)].
				RemoveRendererSafely(faceASmr);
				UnityEngine.Object.DestroyImmediate(faceB);

				string earGapLabel = metrics.EarSeamMaxMm >= 0f ? $"{metrics.EarSeamMaxMm:F2}mm" : "n/a";
				Debug.Log(
					$"[MVHairSwapper] applied v4 swap: verts={metrics.VertexCount} spherical={metrics.UsedSphericalFit} " +
					$"wRatio={metrics.WidthRatio:F3} clip={metrics.ClipBeforeMaxMm:F1}->{metrics.ClipAfterMaxMm:F1}mm " +
					$"extra={metrics.ClipExtraCount}({metrics.ClipExtraMaxMm:F2}mm) " +
					$"earSeam={metrics.EarSeamSnapped}(gap={earGapLabel},proj={metrics.EarSeamProjected}) " +
					$"accClean={metrics.AccContactVerts} fh={foreheadMode} stripAcc={stripAcc} color='{metrics.ColorModeLabel}'");
				return faceA;
			}
			catch (Exception ex)
			{
				Debug.LogError("[MVHairSwapper] failed to swap hair, falling back to native hair: " + ex);
				if (faceA != null) UnityEngine.Object.DestroyImmediate(faceA);
				runtime?.ClearAndDestroy();
				return faceB;
			}
		}

		// ==================================================================
		// Bone & Renderer Helpers
		// ==================================================================

		internal static MaterialKind ClassifyMaterialKind(string matName, string smrName)
		{
			string lower = (matName ?? string.Empty).ToLowerInvariant();
			if (lower.EndsWith(" (instance)", StringComparison.Ordinal))
			{
				lower = lower.Substring(0, lower.Length - " (instance)".Length);
			}
			string smrLower = (smrName ?? string.Empty).ToLowerInvariant();
			if (lower.Contains("ehl") || lower.Contains("eyelight")) return MaterialKind.Eyelight;
			if (lower.Contains("eyelash")) return MaterialKind.Eyelash;
			if (lower.Contains("eyebrow")) return MaterialKind.Eyebrow;
			if (lower.Contains("eye")) return MaterialKind.Eye;
			if (lower.Contains("hair") || smrLower == "hair") return MaterialKind.Hair;
			if (lower.Contains("acc") || smrLower == "acc") return MaterialKind.Accessory;
			return MaterialKind.Face;
		}

		private static SkinnedMeshRenderer FindRendererByName(SkinnedMeshRenderer[] arr, string targetName)
		{
			for (int i = 0; i < arr.Length; i++)
			{
				if (arr[i] != null && string.Equals(arr[i].name, targetName, StringComparison.OrdinalIgnoreCase))
				{
					return arr[i];
				}
			}
			return null;
		}

		private static SkinnedMeshRenderer FindRendererByPrefix(SkinnedMeshRenderer[] arr, string prefix)
		{
			for (int i = 0; i < arr.Length; i++)
			{
				if (arr[i] != null && arr[i].name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
				{
					return arr[i];
				}
			}
			return null;
		}

		private static Transform FindBone(SkinnedMeshRenderer smr, Transform primaryRoot, Transform fallbackRoot, string boneName)
		{
			if (smr != null && smr.rootBone != null)
			{
				if (smr.rootBone.name == boneName) return smr.rootBone;
				Transform found = Sekai.Extensions.TransformExtensions.FindDeep(smr.rootBone, boneName, includeInactive: true);
				if (found != null) return found;
			}
			if (primaryRoot != null)
			{
				if (primaryRoot.name == boneName) return primaryRoot;
				Transform found = Sekai.Extensions.TransformExtensions.FindDeep(primaryRoot, boneName, includeInactive: true);
				if (found != null) return found;
			}
			if (smr != null && smr.bones != null)
			{
				for (int i = 0; i < smr.bones.Length; i++)
				{
					if (smr.bones[i] != null && smr.bones[i].name == boneName) return smr.bones[i];
				}
			}
			return fallbackRoot != null ? Sekai.Extensions.TransformExtensions.FindDeep(fallbackRoot, boneName, includeInactive: true) : null;
		}

		private static void RebindFaceBones(SkinnedMeshRenderer faceBSmr, Transform donorRoot, SkinnedMeshRenderer faceASmr, Transform neckA, Transform headA)
		{
			var donorBoneMap = new Dictionary<string, Transform>(StringComparer.Ordinal);
			Transform[] allDonorTransforms = donorRoot.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < allDonorTransforms.Length; i++)
			{
				Transform t = allDonorTransforms[i];
				if (t != null && !donorBoneMap.ContainsKey(t.name))
				{
					donorBoneMap[t.name] = t;
				}
			}

			Transform[] oldBones = faceBSmr.bones;
			if (oldBones != null && oldBones.Length > 0)
			{
				var newBones = new Transform[oldBones.Length];
				for (int i = 0; i < oldBones.Length; i++)
				{
					Transform b = oldBones[i];
					if (b != null && donorBoneMap.TryGetValue(b.name, out Transform mapped))
					{
						newBones[i] = mapped;
					}
					else
					{
						newBones[i] = headA;
					}
				}
				faceBSmr.bones = newBones;
			}

			Transform donorRootForFace = (faceASmr != null && faceASmr.rootBone != null
				&& (faceASmr.rootBone.name == "Neck" || Sekai.Extensions.TransformExtensions.FindDeep(faceASmr.rootBone, "Neck", includeInactive: true) != null))
				? faceASmr.rootBone
				: neckA;
			faceBSmr.rootBone = donorRootForFace;
		}

		private static void RemoveRendererSafely(SkinnedMeshRenderer r)
		{
			if (r == null) return;
			if (r.transform.childCount == 0)
			{
				r.gameObject.SetActive(false);
				r.transform.SetParent(null);
				UnityEngine.Object.DestroyImmediate(r.gameObject);
			}
			else
			{
				r.enabled = false;
				UnityEngine.Object.DestroyImmediate(r);
			}
		}

		private static bool IsAccessoryMountPoint(string name)
		{
			return !string.IsNullOrEmpty(name) && name.Length == 3 && name[0] == 'a'
				&& char.IsDigit(name[1]) && char.IsDigit(name[2]);
		}

		// ==================================================================
		// Geometry: 72x36 Spherical Skull Envelope, Eye Alignment,
		//           Ear-Top Open-Border Shepard IDW Seam Sealing & Anti-Clipping
		// ==================================================================

		internal static FaceAnatomy ExtractFaceAnatomy(SkinnedMeshRenderer faceSmr)
		{
			Mesh mesh = faceSmr.sharedMesh;
			Vector3[] verts = mesh.vertices;
			Material[] mats = faceSmr.sharedMaterials;

			var skinIdxSet = new HashSet<int>();
			double eyeYSum = 0.0;
			int eyeCount = 0;
			double browYSum = 0.0;
			int browCount = 0;

			int subCount = mesh.subMeshCount;
			for (int s = 0; s < subCount; s++)
			{
				int[] tris = mesh.GetTriangles(s);
				if (tris == null || tris.Length == 0) continue;
				string matName = (mats != null && s < mats.Length && mats[s] != null) ? mats[s].name : $"mat_{s}";
				MaterialKind kind = ClassifyMaterialKind(matName, faceSmr.name);

				if (kind == MaterialKind.Face)
				{
					for (int i = 0; i < tris.Length; i++) skinIdxSet.Add(tris[i]);
				}
				else if (kind == MaterialKind.Eye)
				{
					var seen = new HashSet<int>();
					for (int i = 0; i < tris.Length; i++)
					{
						int vi = tris[i];
						if (seen.Add(vi)) { eyeYSum += verts[vi].y; eyeCount++; }
					}
				}
				else if (kind == MaterialKind.Eyebrow)
				{
					var seen = new HashSet<int>();
					for (int i = 0; i < tris.Length; i++)
					{
						int vi = tris[i];
						if (seen.Add(vi)) { browYSum += verts[vi].y; browCount++; }
					}
				}
			}

			Vector3[] skinVerts;
			if (skinIdxSet.Count > 0)
			{
				skinVerts = new Vector3[skinIdxSet.Count];
				int p = 0;
				foreach (int vi in skinIdxSet) skinVerts[p++] = verts[vi];
			}
			else
			{
				skinVerts = verts;
			}

			var midAbsX = new List<float>(skinVerts.Length);
			var allY = new float[skinVerts.Length];
			var foreheadZ = new List<float>(skinVerts.Length / 4);
			var allZ = new float[skinVerts.Length];

			for (int i = 0; i < skinVerts.Length; i++)
			{
				Vector3 v = skinVerts[i];
				allY[i] = v.y;
				allZ[i] = v.z;
				if (v.y >= 0.055f && v.y <= 0.125f) midAbsX.Add(Mathf.Abs(v.x));
				if (v.y >= 0.095f && v.y <= 0.145f && Mathf.Abs(v.x) <= 0.045f) foreheadZ.Add(v.z);
			}

			float[] midArr;
			if (midAbsX.Count >= 20)
			{
				midArr = midAbsX.ToArray();
			}
			else
			{
				midArr = new float[skinVerts.Length];
				for (int i = 0; i < skinVerts.Length; i++) midArr[i] = Mathf.Abs(skinVerts[i].x);
			}

			float halfW = Percentile(midArr, 98.5f);
			float yMax = Percentile(allY, 99.5f);
			float yMin = Percentile(allY, 2.0f);
			float zForehead = foreheadZ.Count >= 10 ? Percentile(foreheadZ.ToArray(), 95.0f) : Percentile(allZ, 95.0f);

			return new FaceAnatomy
			{
				SkinVerts = skinVerts,
				HalfWidth = halfW,
				YMax = yMax,
				YMin = yMin,
				ZForehead = zForehead,
				EyeY = eyeCount > 0 ? (float)(eyeYSum / eyeCount) : 0.0785f,
				BrowY = browCount > 0 ? (float)(browYSum / browCount) : 0.0970f
			};
		}

		private static float[] ExtractHeadWeights(SkinnedMeshRenderer hairSmr, Mesh hairMesh, int vertexCount)
		{
			var headWeights = new float[vertexCount];
			var headBoneIndices = new HashSet<int>();
			Transform[] bones = hairSmr.bones;
			if (bones != null)
			{
				for (int bi = 0; bi < bones.Length; bi++)
				{
					if (bones[bi] != null && (bones[bi].name == "Head" || bones[bi].name == "Neck"))
					{
						headBoneIndices.Add(bi);
					}
				}
			}

			BoneWeight[] bws = hairMesh.boneWeights;
			if (bws == null || bws.Length != vertexCount || headBoneIndices.Count == 0)
			{
				for (int i = 0; i < vertexCount; i++) headWeights[i] = 1f;
				return headWeights;
			}

			for (int i = 0; i < vertexCount; i++)
			{
				BoneWeight bw = bws[i];
				float hw = 0f;
				if (headBoneIndices.Contains(bw.boneIndex0)) hw += bw.weight0;
				if (headBoneIndices.Contains(bw.boneIndex1)) hw += bw.weight1;
				if (headBoneIndices.Contains(bw.boneIndex2)) hw += bw.weight2;
				if (headBoneIndices.Contains(bw.boneIndex3)) hw += bw.weight3;
				headWeights[i] = Mathf.Clamp01(hw);
			}
			return headWeights;
		}

		private static void BuildSphericalSkullEnvelope(Vector3[] faceVerts, out float[] grid, out float[] valid)
		{
			const int total = GridEl * GridAz;
			grid = new float[total];
			valid = new float[total];

			const float twoPi = Mathf.PI * 2f;
			const float halfPi = Mathf.PI * 0.5f;

			for (int i = 0; i < faceVerts.Length; i++)
			{
				float rx = faceVerts[i].x - SkullCenter.x;
				float ry = faceVerts[i].y - SkullCenter.y;
				float rz = faceVerts[i].z - SkullCenter.z;
				float r = Mathf.Sqrt(rx * rx + ry * ry + rz * rz);
				float az = Mathf.Atan2(rx, rz);
				float el = Mathf.Asin(Mathf.Clamp(ry / Mathf.Max(r, 1e-7f), -1f, 1f));

				int aIdx = Mathf.Clamp((int)((az + Mathf.PI) / twoPi * GridAz), 0, GridAz - 1);
				int eIdx = Mathf.Clamp((int)((el + halfPi) / Mathf.PI * GridEl), 0, GridEl - 1);
				int cell = eIdx * GridAz + aIdx;
				if (r > grid[cell])
				{
					grid[cell] = r;
					valid[cell] = 1f;
				}
			}

			// 2 iterations of 3x3 max-dilation into invalid cells
			var tmpG = new float[total];
			var tmpV = new float[total];
			for (int iter = 0; iter < 2; iter++)
			{
				Array.Copy(grid, tmpG, total);
				Array.Copy(valid, tmpV, total);
				for (int e = 0; e < GridEl; e++)
				{
					for (int a = 0; a < GridAz; a++)
					{
						int idx = e * GridAz + a;
						if (valid[idx] >= 0.5f) continue;
						float best = grid[idx];
						bool found = false;
						for (int de = -1; de <= 1; de++)
						{
							int ne = Mathf.Clamp(e + de, 0, GridEl - 1);
							for (int da = -1; da <= 1; da++)
							{
								int na = (a + da + GridAz) % GridAz;
								int nIdx = ne * GridAz + na;
								if (valid[nIdx] > 0.5f)
								{
									if (!found || grid[nIdx] > best) best = grid[nIdx];
									found = true;
								}
							}
						}
						if (found)
						{
							tmpG[idx] = best;
							tmpV[idx] = 1f;
						}
					}
				}
				Array.Copy(tmpG, grid, total);
				Array.Copy(tmpV, valid, total);
			}

			// 2 iterations of [0.25, 0.5, 0.25] 2D smoothing with max(smooth, avg)
			float[] kWeights = { 0.25f, 0.5f, 0.25f };
			for (int iter = 0; iter < 2; iter++)
			{
				for (int e = 0; e < GridEl; e++)
				{
					for (int a = 0; a < GridAz; a++)
					{
						int idx = e * GridAz + a;
						float acc = 0f;
						float wAcc = 0f;
						for (int de = -1; de <= 1; de++)
						{
							int ne = Mathf.Clamp(e + de, 0, GridEl - 1);
							float we = kWeights[de + 1];
							for (int da = -1; da <= 1; da++)
							{
								int na = (a + da + GridAz) % GridAz;
								float w = we * kWeights[da + 1];
								int nIdx = ne * GridAz + na;
								float sv = valid[nIdx];
								acc += grid[nIdx] * sv * w;
								wAcc += sv * w;
							}
						}
						tmpG[idx] = wAcc > 1e-6f ? Mathf.Max(grid[idx], acc / wAcc) : grid[idx];
					}
				}
				Array.Copy(tmpG, grid, total);
			}
		}

		private static void SampleSphericalPoint(
			float[] grid, float[] valid, Vector3 pt,
			out float rPt, out float rSurf, out float vSum, out Vector3 unitDir)
		{
			float rx = pt.x - SkullCenter.x;
			float ry = pt.y - SkullCenter.y;
			float rz = pt.z - SkullCenter.z;
			rPt = Mathf.Sqrt(rx * rx + ry * ry + rz * rz);
			float invR = 1f / Mathf.Max(rPt, 1e-7f);
			unitDir = new Vector3(rx * invR, ry * invR, rz * invR);

			float az = Mathf.Atan2(rx, rz);
			float el = Mathf.Asin(Mathf.Clamp(ry * invR, -1f, 1f));

			float fa = (az + Mathf.PI) / (Mathf.PI * 2f) * GridAz - 0.5f;
			float fe = (el + Mathf.PI * 0.5f) / Mathf.PI * GridEl - 0.5f;

			int a0 = Mathf.FloorToInt(fa);
			int e0 = Mathf.FloorToInt(fe);
			float ta = fa - a0;
			float te = fe - e0;

			int a0w = ((a0 % GridAz) + GridAz) % GridAz;
			int a1w = (a0w + 1) % GridAz;
			int e0c = Mathf.Clamp(e0, 0, GridEl - 1);
			int e1c = Mathf.Clamp(e0 + 1, 0, GridEl - 1);

			int i00 = e0c * GridAz + a0w;
			int i01 = e0c * GridAz + a1w;
			int i10 = e1c * GridAz + a0w;
			int i11 = e1c * GridAz + a1w;

			float w00 = (1f - te) * (1f - ta);
			float w01 = (1f - te) * ta;
			float w10 = te * (1f - ta);
			float w11 = te * ta;

			vSum = w00 * valid[i00] + w01 * valid[i01] + w10 * valid[i10] + w11 * valid[i11];
			float gSum = w00 * grid[i00] * valid[i00]
				+ w01 * grid[i01] * valid[i01]
				+ w10 * grid[i10] * valid[i10]
				+ w11 * grid[i11] * valid[i11];
			rSurf = vSum > 0.25f ? gSum / Mathf.Max(vSum, 1e-6f) : 0f;
		}

		private struct BorderSegment
		{
			public Vector3 A;
			public Vector3 B;
		}

		private sealed class EarFitResult
		{
			public int[] Indices;
			public Vector3[] Positions;
			public float GapMm = -1f;
			public Vector3[] Alternative;
			public float AlternativeGapMm = -1f;
		}

		private static void ExtractSkinOpenBorder(
			SkinnedMeshRenderer faceSmr,
			out List<Vector3> borderPts,
			out List<BorderSegment> borderEdges)
		{
			Mesh mesh = faceSmr.sharedMesh;
			Vector3[] verts = mesh.vertices;
			Material[] mats = faceSmr.sharedMaterials;
			var edgeCounts = new Dictionary<long, int>(4096);

			int subCount = mesh.subMeshCount;
			for (int s = 0; s < subCount; s++)
			{
				string matName = (mats != null && s < mats.Length && mats[s] != null) ? mats[s].name : $"mat_{s}";
				if (ClassifyMaterialKind(matName, faceSmr.name) != MaterialKind.Face) continue;
				int[] tris = mesh.GetTriangles(s);
				for (int i = 0; i + 2 < tris.Length; i += 3)
				{
					IncrementEdge(edgeCounts, tris[i], tris[i + 1]);
					IncrementEdge(edgeCounts, tris[i + 1], tris[i + 2]);
					IncrementEdge(edgeCounts, tris[i + 2], tris[i]);
				}
			}

			var borderVertIndices = new HashSet<int>();
			borderEdges = new List<BorderSegment>(512);
			foreach (KeyValuePair<long, int> kv in edgeCounts)
			{
				if (kv.Value == 1)
				{
					int u = (int)(kv.Key >> 32);
					int v = (int)(kv.Key & 0xFFFFFFFFL);
					borderVertIndices.Add(u);
					borderVertIndices.Add(v);
					borderEdges.Add(new BorderSegment { A = verts[u], B = verts[v] });
				}
			}

			var dedup = new HashSet<long>();
			borderPts = new List<Vector3>(borderVertIndices.Count);
			foreach (int vi in borderVertIndices)
			{
				Vector3 p = verts[vi];
				long key = QuantizePosKey(p);
				if (dedup.Add(key)) borderPts.Add(p);
			}
		}

		private static void NearestBorderPoint(
			Vector3 point, List<BorderSegment> edges,
			out Vector3 projected, out float dist)
		{
			projected = point;
			if (edges == null || edges.Count == 0)
			{
				dist = float.MaxValue;
				return;
			}
			float bestD2 = float.MaxValue;
			Vector3 bestPt = point;
			for (int i = 0; i < edges.Count; i++)
			{
				Vector3 a = edges[i].A;
				Vector3 ab = edges[i].B - a;
				float lenSq = ab.sqrMagnitude;
				if (lenSq < 1e-12f) lenSq = 1e-12f;
				float t = Mathf.Clamp01(Vector3.Dot(point - a, ab) / lenSq);
				Vector3 cand = a + ab * t;
				float d2 = (cand - point).sqrMagnitude;
				if (d2 < bestD2)
				{
					bestD2 = d2;
					bestPt = cand;
				}
			}
			projected = bestPt;
			dist = Mathf.Sqrt(bestD2);
		}

		private static EarFitResult FitEarSeam(
			Vector3[] hairRaw,
			Vector3[] basePts,
			float[] hw,
			SkinnedMeshRenderer faceASmr,
			SkinnedMeshRenderer faceBSmr,
			FaceAnatomy anatA,
			FaceAnatomy anatB)
		{
			int n = hairRaw.Length;
			ExtractSkinOpenBorder(faceASmr, out List<Vector3> baAll, out List<BorderSegment> edgesA);
			ExtractSkinOpenBorder(faceBSmr, out List<Vector3> bbAll, out List<BorderSegment> edgesB);

			float yCapA = anatA.BrowY + 0.008f;
			float yCapB = anatB.BrowY + 0.012f;

			var baSide = new List<Vector3>();
			for (int i = 0; i < baAll.Count; i++)
			{
				Vector3 p = baAll[i];
				if (Mathf.Abs(p.x) >= 0.024f && p.y >= anatA.YMin + 0.015f && p.y <= yCapA && p.z <= 0.028f)
				{
					baSide.Add(p);
				}
			}
			var bbSide = new List<Vector3>();
			for (int i = 0; i < bbAll.Count; i++)
			{
				Vector3 p = bbAll[i];
				if (Mathf.Abs(p.x) >= 0.024f && p.y >= anatB.YMin + 0.015f && p.y <= yCapB && p.z <= 0.032f)
				{
					bbSide.Add(p);
				}
			}

			if (baSide.Count < 6 || bbSide.Count < 6)
			{
				return new EarFitResult { Indices = Array.Empty<int>(), Positions = (Vector3[])basePts.Clone() };
			}

			var seamList = new List<int>();
			var seamSrcIdx = new List<int>();
			var seamMinDa = new List<float>();

			for (int i = 0; i < n; i++)
			{
				Vector3 r = hairRaw[i];
				if (hw[i] < 0.5f || Mathf.Abs(r.x) < 0.024f || r.y < anatA.YMin + 0.015f || r.y > yCapA || r.z > 0.026f)
				{
					continue;
				}
				float bestD2 = float.MaxValue;
				int bestJ = -1;
				for (int j = 0; j < baSide.Count; j++)
				{
					float d2 = (r - baSide[j]).sqrMagnitude;
					if (d2 < bestD2) { bestD2 = d2; bestJ = j; }
				}
				if (bestJ >= 0 && bestD2 < 0.0045f * 0.0045f)
				{
					seamList.Add(i);
					seamSrcIdx.Add(bestJ);
					seamMinDa.Add(Mathf.Sqrt(bestD2));
				}
			}

			int seamCount = seamList.Count;
			if (seamCount == 0)
			{
				return new EarFitResult { Indices = Array.Empty<int>(), Positions = (Vector3[])basePts.Clone() };
			}

			int[] seamIndices = seamList.ToArray();

			// Deduplicate seam control points at 0.01mm quantization
			var seenCtrl = new HashSet<long>();
			var ctrlVertIdx = new List<int>(seamCount);
			var ctrlPts = new List<Vector3>(seamCount);
			var ctrlDa = new List<float>(seamCount);
			var srcBp = new List<Vector3>(seamCount);

			for (int k = 0; k < seamCount; k++)
			{
				int vi = seamList[k];
				Vector3 cp = hairRaw[vi];
				if (!seenCtrl.Add(QuantizePosKey(cp))) continue;
				ctrlVertIdx.Add(vi);
				ctrlPts.Add(cp);
				ctrlDa.Add(seamMinDa[k]);
				srcBp.Add(baSide[seamSrcIdx[k]]);
			}

			int ctrlCount = ctrlPts.Count;
			var matched = new Vector3[ctrlCount];
			for (int k = 0; k < ctrlCount; k++)
			{
				Vector3 sp = srcBp[k];
				float spSign = sp.x >= 0f ? 1f : -1f;
				float bestB2 = float.MaxValue;
				Vector3 tb = bbSide[0];
				bool foundSameSide = false;
				for (int j = 0; j < bbSide.Count; j++)
				{
					Vector3 cand = bbSide[j];
					if ((cand.x >= 0f ? 1f : -1f) != spSign) continue;
					Vector3 df = cand - sp;
					float d2 = df.x * df.x + (df.y * 0.85f) * (df.y * 0.85f) + (df.z * 1.25f) * (df.z * 1.25f);
					if (d2 < bestB2) { bestB2 = d2; tb = cand; foundSameSide = true; }
				}
				if (!foundSameSide)
				{
					for (int j = 0; j < bbSide.Count; j++)
					{
						Vector3 df = bbSide[j] - sp;
						float d2 = df.x * df.x + (df.y * 0.85f) * (df.y * 0.85f) + (df.z * 1.25f) * (df.z * 1.25f);
						if (d2 < bestB2) { bestB2 = d2; tb = bbSide[j]; }
					}
				}
				matched[k] = tb;
			}

			// Pre-split left/right control indices so both primary & edge-projected candidates reuse them cleanly.
			var leftCtrl = new List<int>(ctrlCount);
			var rightCtrl = new List<int>(ctrlCount);
			for (int c = 0; c < ctrlCount; c++)
			{
				if (ctrlPts[c].x < 0f) leftCtrl.Add(c);
				else rightCtrl.Add(c);
			}
			float epsPow = Mathf.Pow(0.0020f, 2.5f);

			Vector3[] Warp(Vector3[] targetBorder)
			{
				var ctrlCorr = new Vector3[ctrlCount];
				for (int k = 0; k < ctrlCount; k++)
				{
					int vi = ctrlVertIdx[k];
					Vector3 tpos = targetBorder[k] + (ctrlPts[k] - srcBp[k]);
					float tuckW = 1f - SmoothStep(0.0015f, 0.0045f, ctrlDa[k]);
					Vector3 inw = new Vector3(SkullCenter.x - tpos.x, 0f, SkullCenter.z - tpos.z);
					float inwLen = Mathf.Max(inw.magnitude, 1e-6f);
					tpos += (inw / inwLen) * (0.0010f * tuckW) + new Vector3(0f, -0.0007f * tuckW, 0f);

					Vector3 corr = tpos - basePts[vi];
					float cMag = corr.magnitude;
					if (cMag > 0.011f) corr *= (0.011f / cMag);
					ctrlCorr[k] = corr;
				}

				var outPts = (Vector3[])basePts.Clone();
				for (int side = 0; side < 2; side++)
				{
					float sideSign = side == 0 ? -1f : 1f;
					List<int> sideCtrl = side == 0 ? leftCtrl : rightCtrl;
					if (sideCtrl.Count == 0) continue;

					for (int i = 0; i < n; i++)
					{
						Vector3 hr = hairRaw[i];
						if ((hr.x >= 0f ? 1f : -1f) != sideSign) continue;
						float sideGate = SmoothStep(0.020f, 0.032f, Mathf.Abs(hr.x));
						if (sideGate <= 1e-5f || hw[i] <= 1e-5f) continue;

						float dMin = float.MaxValue;
						double wSum = 0.0;
						double cx = 0.0, cy = 0.0, cz = 0.0;
						for (int sc = 0; sc < sideCtrl.Count; sc++)
						{
							int cIdx = sideCtrl[sc];
							float d = (hr - ctrlPts[cIdx]).magnitude;
							if (d < dMin) dMin = d;
							double w = 1.0 / (Math.Pow(d, 2.5) + epsPow);
							wSum += w;
							Vector3 yv = ctrlCorr[cIdx];
							cx += w * yv.x;
							cy += w * yv.y;
							cz += w * yv.z;
						}
						if (wSum <= 1e-12) continue;

						float dEx = Mathf.Max(0f, dMin - 0.002f) / 0.022f;
						float falloff = Mathf.Exp(-0.5f * dEx * dEx);
						float eff = falloff * Mathf.Clamp01(hw[i]) * sideGate;
						if (eff > 1e-5f)
						{
							float invW = (float)(eff / wSum);
							outPts[i] += new Vector3((float)cx * invW, (float)cy * invW, (float)cz * invW);
						}
					}
				}
				return outPts;
			}

			var result = new EarFitResult
			{
				Indices = seamIndices,
				Positions = Warp(matched)
			};

			// Only evaluate seam gap on vertices natively welded to Face A's open border (< 0.1 mm).
			if (edgesA.Count == 0 || edgesB.Count == 0) return result;
			var welded = new List<int>(seamCount);
			for (int k = 0; k < seamCount; k++)
			{
				int vi = seamIndices[k];
				NearestBorderPoint(hairRaw[vi], edgesA, out _, out float nativeDist);
				if (nativeDist < 0.0001f) welded.Add(vi);
			}
			if (welded.Count == 0) return result;

			float MeasureGapMm(Vector3[] candidatePts)
			{
				float maxD = 0f;
				for (int k = 0; k < welded.Count; k++)
				{
					NearestBorderPoint(candidatePts[welded[k]], edgesB, out _, out float d);
					if (d > maxD) maxD = d;
				}
				return maxD * 1000f;
			}

			result.GapMm = MeasureGapMm(result.Positions);
			if (result.GapMm <= 3.0f) return result;

			var projectedTargets = new Vector3[ctrlCount];
			bool anyReplaced = false;
			for (int k = 0; k < ctrlCount; k++)
			{
				Vector3 sp = srcBp[k];
				NearestBorderPoint(sp, edgesB, out Vector3 proj, out float edgeDist);
				float vertexDist = (matched[k] - sp).magnitude;
				if (ctrlDa[k] < 0.0001f
					&& vertexDist > 0.0045f
					&& edgeDist + 0.001f < vertexDist
					&& sp.x * proj.x > 0f)
				{
					projectedTargets[k] = proj;
					anyReplaced = true;
				}
				else
				{
					projectedTargets[k] = matched[k];
				}
			}

			if (anyReplaced)
			{
				Vector3[] candidate = Warp(projectedTargets);
				float newGap = MeasureGapMm(candidate);
				if (newGap <= result.GapMm - 0.5f)
				{
					result.Alternative = candidate;
					result.AlternativeGapMm = newGap;
				}
			}
			return result;
		}

		private static void IncrementEdge(Dictionary<long, int> counts, int a, int b)
		{
			int lo = a < b ? a : b;
			int hi = a < b ? b : a;
			long key = ((long)lo << 32) | (uint)hi;
			counts.TryGetValue(key, out int c);
			counts[key] = c + 1;
		}

		private static long QuantizePosKey(Vector3 p)
		{
			long qx = (long)Mathf.RoundToInt(p.x * 100000f) + 500000L;
			long qy = (long)Mathf.RoundToInt(p.y * 100000f) + 500000L;
			long qz = (long)Mathf.RoundToInt(p.z * 100000f) + 500000L;
			return (qx << 40) ^ (qy << 20) ^ qz;
		}

		private static float[] MeasureHeadClippingMm(
			Vector3[] hairPts, float[] gridB, float[] validB, FaceAnatomy anatB, float[] origClearA)
		{
			int n = hairPts.Length;
			var penMm = new float[n];
			float yTopLimit = Mathf.Max(anatB.YMax, anatB.BrowY + 0.035f) + 0.025f;
			float yBotLimit = anatB.YMin + 0.010f;

			for (int i = 0; i < n; i++)
			{
				Vector3 p = hairPts[i];
				if (p.y < yBotLimit || p.y > yTopLimit || p.z < -0.045f) continue;
				if (origClearA != null && origClearA[i] <= -0.0015f) continue;
				SampleSphericalPoint(gridB, validB, p, out float rPt, out float rSurf, out float cov, out _);
				if (cov > 0.5f && rSurf > rPt)
				{
					penMm[i] = (rSurf - rPt) * 1000f;
				}
			}
			return penMm;
		}

		private static Vector3[] ComputeSphericalHairFitDeltas(
			SkinnedMeshRenderer hairASmr,
			Mesh hairMesh,
			Vector3[] hairRaw,
			SkinnedMeshRenderer faceASmr,
			SkinnedMeshRenderer faceBSmr,
			MVHairSwapSpec spec,
			out Vector3[] fittedOut,
			out Vector3 skullPivot,
			MVHairFitMetrics metrics)
		{
			int n = hairRaw.Length;
			const float deltaTransferWeight = 0.75f;
			const float pushoutWeight = 1.0f;
			const float tipProtect = 0.85f;
			float marginMm = Mathf.Clamp(spec.marginMm, 0f, 6f);
			float eyeAlignWeight = Mathf.Clamp(spec.eyeAlignWeight, 0f, 1.5f);

			FaceAnatomy anatA = ExtractFaceAnatomy(faceASmr);
			FaceAnatomy anatB = ExtractFaceAnatomy(faceBSmr);
			float[] hw = ExtractHeadWeights(hairASmr, hairMesh, n);

			BuildSphericalSkullEnvelope(anatA.SkinVerts, out float[] gridA, out float[] validA);
			BuildSphericalSkullEnvelope(anatB.SkinVerts, out float[] gridB, out float[] validB);

			// Measure original signed clearance on donor A's own skull so ear-root tucked vertices aren't falsely pushed out.
			var origClearA = new float[n];
			var rAOrigArr = new float[n];
			var covAOrigArr = new float[n];
			for (int i = 0; i < n; i++)
			{
				SampleSphericalPoint(gridA, validA, hairRaw[i], out float rRawA, out float rA, out float covA, out _);
				rAOrigArr[i] = rA;
				covAOrigArr[i] = covA;
				origClearA[i] = covA > 0.35f ? (rRawA - rA) : 0.010f;
			}

			float[] clipBefore = MeasureHeadClippingMm(hairRaw, gridB, validB, anatB, origClearA);

			float sx = Mathf.Clamp(anatB.HalfWidth / Mathf.Max(anatA.HalfWidth, 1e-4f), 0.88f, 1.18f);
			float dyBrow = anatB.BrowY - anatA.BrowY;
			float dyEye = anatB.EyeY - anatA.EyeY;
			float dyUpper = Mathf.Clamp(0.55f * dyBrow + 0.45f * dyEye, -0.008f, 0.010f);
			float dzForehead = Mathf.Clamp(anatB.ZForehead - anatA.ZForehead, -0.008f, 0.012f);
			float eyeDeltaY = Mathf.Clamp(dyEye, -0.006f, 0.008f);

			Vector3 anchor = DefaultFitAnchor;
			skullPivot = anchor;

			var pts = new Vector3[n];
			var skullFollow = new float[n];

			// Stage 1 + 2: Global width, anatomical brow/eye crown alignment, forehead depth, and eye-height bangs alignment.
			bool doEyeAlign = Mathf.Abs(eyeDeltaY) > 0.0005f && eyeAlignWeight > 0.01f;
			for (int i = 0; i < n; i++)
			{
				Vector3 raw = hairRaw[i];
				float y = raw.y;
				float z = raw.z;
				float hwi = hw[i];

				float yRegion = SmoothStep(0.010f, 0.075f, y);
				float sf = yRegion * (1f - tipProtect + tipProtect * Mathf.Clamp(hwi * 1.15f, 0.15f, 1f));
				skullFollow[i] = sf;

				float backSeamSmooth = 0.72f + 0.28f * SmoothStep(-0.070f, -0.010f, z);
				float widthBlend = Mathf.Clamp01((0.35f + 0.65f * sf) * backSeamSmooth);
				float px = anchor.x + (raw.x - anchor.x) * (1f + (sx - 1f) * widthBlend);

				float upperMask = SmoothStep(0.065f, 0.120f, y);
				float py = y + dyUpper * 0.75f * upperMask * Mathf.Clamp01(0.4f + 0.6f * hwi);
				float frontMask = SmoothStep(0.010f, 0.055f, z) * upperMask;
				float pz = z + dzForehead * 0.55f * frontMask;

				if (doEyeAlign)
				{
					float bangZ = SmoothStep(0.022f, 0.052f, z);
					float bangX = 1f - SmoothStep(0.036f, 0.060f, Mathf.Abs(raw.x));
					float bangYLo = SmoothStep(anatA.EyeY - 0.024f, anatA.EyeY - 0.004f, y);
					float bangYHi = 1f - SmoothStep(anatA.BrowY + 0.016f, anatA.BrowY + 0.040f, y);
					float bangMask = bangZ * bangX * bangYLo * bangYHi;
					py += (eyeDeltaY - dyUpper * 0.50f) * eyeAlignWeight * bangMask;
				}

				pts[i] = new Vector3(px, py, pz);
			}

			// Stage 3: Spherical skull delta transfer + rear fade.
			for (int i = 0; i < n; i++)
			{
				Vector3 raw = hairRaw[i];
				if (raw.y < anatB.YMin + 0.008f || raw.z < -0.048f) continue;
				if (covAOrigArr[i] <= 0.5f) continue;

				SampleSphericalPoint(gridB, validB, pts[i], out float rPt, out float rB, out float covB, out Vector3 uDir);
				if (covB <= 0.5f) continue;

				float rearFade = SmoothStep(-0.048f, -0.012f, raw.z);
				float distFromSkullA = Mathf.Max(0f, rPt - rAOrigArr[i]);
				float proxWeight = Mathf.Exp(-((distFromSkullA / 0.028f) * (distFromSkullA / 0.028f)));
				float deltaR = Mathf.Clamp(rB - rAOrigArr[i], -0.006f, 0.016f);
				float shift = deltaR * deltaTransferWeight * proxWeight * skullFollow[i] * rearFade;
				pts[i] += uDir * shift;
			}

			// Stage 3.5: Ear-root / ear-top / temple open-border hairline seam sealing
			//            (convex-hull bounded Shepard IDW + open-border segment projection fallback).
			EarFitResult ear = FitEarSeam(hairRaw, pts, hw, faceASmr, faceBSmr, anatA, anatB);
			var seamFlag = new bool[n];
			for (int k = 0; k < ear.Indices.Length; k++)
			{
				int idx = ear.Indices[k];
				seamFlag[idx] = true;
				clipBefore[idx] = 0f;
			}
			var originalDepth = new float[n];
			for (int i = 0; i < n; i++)
			{
				originalDepth[i] = Mathf.Max(-origClearA[i] * 1000f, 0f);
			}

			// Stage 4: Two-pass relative-clearance-preserving anti-clipping pushout (never pushes seam-snapped or ear-tucked verts).
			float marginM = marginMm * 0.001f;
			float yTopLimit = Mathf.Max(anatB.YMax, anatB.BrowY + 0.035f) + 0.025f;
			float yBotLimit = anatB.YMin + 0.010f;

			Vector3[] PushOut(Vector3[] inputPts, out float[] outClipAfter)
			{
				var cur = (Vector3[])inputPts.Clone();
				float maxNeedPush = 0f;
				var reqClearArr = new float[n];
				var inCheckArr = new bool[n];

				for (int i = 0; i < n; i++)
				{
					if (seamFlag[i] || origClearA[i] <= -0.0015f) continue;
					Vector3 p = cur[i];
					if (p.y < yBotLimit || p.y > yTopLimit || p.z < -0.045f) continue;

					float origPosGate = SmoothStep(-0.0005f, 0.0018f, origClearA[i]);
					float baseReq = origClearA[i] < 0f
						? origClearA[i]
						: Mathf.Min(marginM, Mathf.Max(0.0006f, origClearA[i]));
					float reqClear = baseReq * origPosGate + origClearA[i] * (1f - origPosGate);
					reqClearArr[i] = reqClear;

					SampleSphericalPoint(gridB, validB, p, out float rPt2, out float rB2, out float covB2, out Vector3 uDir2);
					if (covB2 <= 0.5f) continue;
					inCheckArr[i] = true;

					float need = Mathf.Max(0f, (rB2 + reqClear) - rPt2);
					need = Mathf.Min(need, 0.018f) * pushoutWeight;
					if (need > maxNeedPush) maxNeedPush = need;
					if (need > 0f) cur[i] += uDir2 * need;
				}

				if (maxNeedPush > 0.0005f)
				{
					for (int i = 0; i < n; i++)
					{
						if (!inCheckArr[i]) continue;
						SampleSphericalPoint(gridB, validB, cur[i], out float rPt3, out float rB3, out float covB3, out Vector3 uDir3);
						if (covB3 <= 0.5f) continue;
						float fix = Mathf.Max(0f, (rB3 + reqClearArr[i] * 0.85f) - rPt3);
						if (fix > 0f) cur[i] += uDir3 * Mathf.Min(fix, 0.016f);
					}
				}

				outClipAfter = MeasureHeadClippingMm(cur, gridB, validB, anatB, origClearA);
				for (int k = 0; k < ear.Indices.Length; k++)
				{
					outClipAfter[ear.Indices[k]] = 0f;
				}
				return cur;
			}

			pts = PushOut(ear.Positions, out float[] clipAfter);
			bool usedProjection = false;
			if (ear.Alternative != null)
			{
				Vector3[] candidate = PushOut(ear.Alternative, out float[] candClip);
				int curClipCnt = 0, candClipCnt = 0;
				int curExtraCnt = 0, candExtraCnt = 0;
				for (int i = 0; i < n; i++)
				{
					if (clipAfter[i] > 0.25f) curClipCnt++;
					if (candClip[i] > 0.25f) candClipCnt++;
					if (clipAfter[i] - originalDepth[i] > 0.25f) curExtraCnt++;
					if (candClip[i] - originalDepth[i] > 0.25f) candExtraCnt++;
				}
				if (candClipCnt <= curClipCnt && candExtraCnt <= curExtraCnt)
				{
					pts = candidate;
					clipAfter = candClip;
					usedProjection = true;
				}
			}

			float beforeMax = 0f, afterMax = 0f, extraMax = 0f;
			int beforeCnt = 0, afterCnt = 0, extraCnt = 0;
			for (int i = 0; i < n; i++)
			{
				if (clipBefore[i] > beforeMax) beforeMax = clipBefore[i];
				if (clipBefore[i] > 0.25f) beforeCnt++;
				if (clipAfter[i] > afterMax) afterMax = clipAfter[i];
				if (clipAfter[i] > 0.25f) afterCnt++;
				float extra = Mathf.Max(0f, clipAfter[i] - originalDepth[i]);
				if (extra > extraMax) extraMax = extra;
				if (extra > 0.25f) extraCnt++;
			}

			metrics.WidthRatio = sx;
			metrics.ForeheadDeltaMm = dyUpper * 1000f;
			metrics.EyeDeltaMm = dyEye * 1000f;
			metrics.ClipBeforeMaxMm = beforeMax;
			metrics.ClipBeforeCount = beforeCnt;
			metrics.ClipAfterMaxMm = afterMax;
			metrics.ClipAfterCount = afterCnt;
			metrics.ClipExtraCount = extraCnt;
			metrics.ClipExtraMaxMm = extraMax;
			metrics.EarSeamSnapped = ear.Indices.Length;
			metrics.EarSeamMaxMm = usedProjection ? ear.AlternativeGapMm : ear.GapMm;
			metrics.EarSeamProjected = usedProjection;

			var deltas = new Vector3[n];
			for (int i = 0; i < n; i++)
			{
				deltas[i] = pts[i] - hairRaw[i];
			}
			fittedOut = pts;
			return deltas;
		}

		private static Vector3[] ComputeBoundsFallbackDeltas(
			Vector3[] hairRaw,
			SkinnedMeshRenderer faceA,
			SkinnedMeshRenderer faceB,
			out Vector3[] fittedOut,
			out Vector3 skullPivot,
			MVHairFitMetrics metrics)
		{
			skullPivot = ComputeDefaultSkullPivot(hairRaw);
			float autoScaleX = 1f;
			float foreheadPush = 0f;
			float frontPush = 0f;

			if (faceA.sharedMesh != null && faceB.sharedMesh != null)
			{
				Bounds bA = faceA.sharedMesh.bounds;
				Bounds bB = faceB.sharedMesh.bounds;
				if (bA.size.x > 0.02f && bB.size.x > 0.02f)
				{
					autoScaleX = Mathf.Clamp(bB.size.x / bA.size.x, 0.85f, 1.18f);
				}
				float deltaTopY = bB.max.y - bA.max.y;
				if (deltaTopY > 0.003f) foreheadPush = Mathf.Min(0.0045f, deltaTopY * 0.25f);
				float deltaFrontZ = bB.max.z - bA.max.z;
				if (deltaFrontZ > 0.001f) frontPush = Mathf.Min(0.003f, deltaFrontZ * 0.8f);
			}

			metrics.WidthRatio = autoScaleX;
			int n = hairRaw.Length;
			var pts = new Vector3[n];
			var deltas = new Vector3[n];
			float sxDelta = autoScaleX - 1f;

			for (int i = 0; i < n; i++)
			{
				Vector3 v = hairRaw[i];
				float x = v.x;
				if (Mathf.Abs(sxDelta) > 1e-4f) x += SoftClampSigned(v.x, 0.065f, 0.080f) * sxDelta;
				float y = v.y, z = v.z;
				if (foreheadPush > 1e-5f || frontPush > 1e-5f)
				{
					float wY = SmoothStep(0.105f, 0.135f, v.y) * (1f - SmoothStep(0.165f, 0.195f, v.y));
					float wZ = SmoothStep(0.005f, 0.045f, v.z);
					float push = (foreheadPush * wY + frontPush * SmoothStep(0.085f, 0.115f, v.y)) * wZ;
					if (push > 1e-5f)
					{
						Vector3 radial = new Vector3(x, y - 0.090f, z - 0.005f);
						float len = radial.magnitude;
						if (len > 1e-4f)
						{
							radial /= len;
							x += radial.x * push;
							y += radial.y * push;
							z += radial.z * push;
						}
					}
				}
				pts[i] = new Vector3(x, y, z);
				deltas[i] = pts[i] - v;
			}
			fittedOut = pts;
			return deltas;
		}

		private static Vector3 ComputeDefaultSkullPivot(Vector3[] verts)
		{
			if (verts == null || verts.Length == 0) return DefaultFitAnchor;
			float maxY = float.NegativeInfinity;
			for (int i = 0; i < verts.Length; i++)
			{
				if (verts[i].y > maxY) maxY = verts[i].y;
			}
			float yCut = maxY - 0.14f;
			Vector3 sum = Vector3.zero;
			int cnt = 0;
			for (int i = 0; i < verts.Length; i++)
			{
				if (verts[i].y >= yCut) { sum += verts[i]; cnt++; }
			}
			if (cnt == 0) return DefaultFitAnchor;
			Vector3 avg = sum / cnt;
			return new Vector3(0f, avg.y, avg.z);
		}

		private static void ApplyNonReadableHairProxy(
			SkinnedMeshRenderer hairSmr, Transform headA, SkinnedMeshRenderer faceA, SkinnedMeshRenderer faceB, MVHairSwapSpec spec)
		{
			float autoScaleX = 1f;
			if (spec.autoFitHead && faceA.sharedMesh != null && faceB.sharedMesh != null)
			{
				Bounds bA = faceA.sharedMesh.bounds;
				Bounds bB = faceB.sharedMesh.bounds;
				if (bA.size.x > 0.02f && bB.size.x > 0.02f)
				{
					autoScaleX = Mathf.Clamp(bB.size.x / bA.size.x, 0.85f, 1.18f);
				}
			}
			float scaleX = Mathf.Clamp(autoScaleX * Mathf.Clamp(spec.extraWidthScale <= 0f ? 1f : spec.extraWidthScale, 0.80f, 1.25f), 0.78f, 1.30f);

			GameObject proxyGo = new GameObject("HairFitRoot");
			Transform proxy = proxyGo.transform;
			proxy.SetParent(headA, worldPositionStays: false);
			proxy.localPosition = Vector3.zero;
			proxy.localRotation = Quaternion.identity;

			Transform tr = hairSmr.transform;
			Vector3 headAxisForMeshX = headA.InverseTransformDirection(tr.TransformDirection(Vector3.right));
			Vector3 headOffset = headA.InverseTransformVector(tr.TransformVector(new Vector3(0f, spec.extraOffsetY, spec.extraOffsetZ)));

			Vector3 localScale = Vector3.one;
			float ax = Mathf.Abs(headAxisForMeshX.x);
			float ay = Mathf.Abs(headAxisForMeshX.y);
			float az = Mathf.Abs(headAxisForMeshX.z);
			if (ax >= ay && ax >= az) localScale.x = scaleX;
			else if (ay >= ax && ay >= az) localScale.y = scaleX;
			else localScale.z = scaleX;

			proxy.localPosition = headOffset;
			proxy.localScale = localScale;

			var toMove = new List<Transform>();
			for (int i = 0; i < headA.childCount; i++)
			{
				Transform child = headA.GetChild(i);
				if (child == null || child == proxy || IsAccessoryMountPoint(child.name) || child.name.EndsWith("_target", StringComparison.Ordinal))
				{
					continue;
				}
				toMove.Add(child);
			}
			for (int i = 0; i < toMove.Count; i++) toMove[i].SetParent(proxy, worldPositionStays: false);

			Transform[] hBones = hairSmr.bones;
			if (hBones != null)
			{
				for (int i = 0; i < hBones.Length; i++)
				{
					if (hBones[i] == headA) hBones[i] = proxy;
				}
				hairSmr.bones = hBones;
			}
			if (hairSmr.rootBone == headA) hairSmr.rootBone = proxy;
		}

		// ==================================================================
		// Math Helpers
		// ==================================================================

		internal static float SmoothStep(float edge0, float edge1, float x)
		{
			float t = Mathf.Clamp01((x - edge0) / Mathf.Max(1e-5f, edge1 - edge0));
			return t * t * (3f - 2f * t);
		}

		private static float SoftClampSigned(float value, float innerRadius, float maxRadius)
		{
			float abs = Mathf.Abs(value);
			if (abs <= innerRadius) return value;
			float excess = abs - innerRadius;
			float margin = Mathf.Max(1e-4f, maxRadius - innerRadius);
			float clamped = innerRadius + margin * (excess / (excess + margin));
			return value >= 0f ? clamped : -clamped;
		}

		internal static float Percentile(float[] values, float pct)
		{
			if (values == null || values.Length == 0) return 0f;
			var sorted = (float[])values.Clone();
			Array.Sort(sorted);
			float idx = Mathf.Clamp01(pct * 0.01f) * (sorted.Length - 1);
			int lo = Mathf.FloorToInt(idx);
			int hi = Mathf.Min(lo + 1, sorted.Length - 1);
			float frac = idx - lo;
			return sorted[lo] * (1f - frac) + sorted[hi] * frac;
		}

		internal static float Wrap01(float x)
		{
			float r = x - Mathf.Floor(x);
			return r >= 1f ? 0f : r;
		}
	}
}
