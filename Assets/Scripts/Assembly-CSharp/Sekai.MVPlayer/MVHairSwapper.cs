using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cysharp.Threading.Tasks;
using ReSekai;
using Sekai.Core;
using Sekai.Live;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>One hair swap on one character: what is worn, and the two face bundles it is made from.</summary>
	public sealed class MVHairSwapRequest
	{
		public readonly MVHairSwapSpec Spec;
		public readonly string FaceBundle;
		public readonly string DonorBundle;
		/// <summary>Same for two requests that need the same computation; the adjustments that only move the hair are left out.</summary>
		public readonly string Key;
		internal readonly Color ShadowTint;

		public GameObject DonorPrefab { get; internal set; }

		private MVHairSwapRequest(MVHairSwapSpec spec, string faceBundle, string donorBundle, Color shadowTint)
		{
			Spec = spec;
			FaceBundle = faceBundle;
			DonorBundle = donorBundle;
			ShadowTint = shadowTint;
			Key = string.Join("|", faceBundle, donorBundle, spec.matchTargetColor, spec.EffectiveStripBuiltInAccessory, spec.autoFitHead, spec.EffectiveForeheadMode,
				string.Join(",", new[] { spec.marginMm, spec.eyeAlignWeight, spec.spatialWeight, spec.colorBlend, spec.hueShift, spec.satScale, spec.valOffset }
					.Select(v => v.ToString("R", CultureInfo.InvariantCulture))));
		}

		/// <summary>Null when the character keeps its own hair.</summary>
		public static MVHairSwapRequest For(LiveCharacterModelData model, string faceBundle = null)
		{
			MVHairSwapSpec spec = model?.HairSwap;
			if (spec == null || !spec.IsActive) return null;
			faceBundle ??= FaceBundleOf(model);
			string donorBundle = spec.ResolveDonorFaceBundleName();
			if (string.IsNullOrEmpty(donorBundle) || donorBundle == faceBundle
				|| !CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(donorBundle)) return null;
			MasterGameCharacterUnit unit = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterGameCharacterUnit(model.Character.id, model.Character.UnitType);
			return new MVHairSwapRequest(spec.Clone(), faceBundle, donorBundle, unit != null ? unit.SkinShadowColor1 : new Color(228f / 255f, 197f / 255f, 204f / 255f, 1f));
		}

		/// <summary>The game's meshes cannot be read; these two bundles' can, from the next time they are loaded.</summary>
		public void KeepReadable()
		{
			KeepReadable(FaceBundle);
			KeepReadable(DonorBundle);
		}

		private static void KeepReadable(string faceBundle)
		{
			ReSekaiBundlePatcher.KeepMeshesReadable(CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.GetDownloadedBundlePath(faceBundle));
		}

		/// <summary>The same, and converts the downloaded file on a worker thread: loading it afterwards only opens the copy.</summary>
		public static System.Threading.Tasks.Task PrepareReadable(string faceBundle)
		{
			KeepReadable(faceBundle);
			return ReSekaiBundlePatcher.PrepareInBackground(CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.GetDownloadedBundlePath(faceBundle));
		}

		/// <summary>The bundle with the character's own face and hair.</summary>
		public static string FaceBundleOf(LiveCharacterModelData model)
		{
			MasterCostume3DModel head = model.AccessoryCostumeModel;
			bool whole = head != null && head.HeadCostume3dAssetbundleType == HeadCostume3dAssetbundleType.head_and_hair && !string.IsNullOrEmpty(head.assetbundleName);
			return AssetBundleNames.GetLiveCharacterFaceModelName(whole ? head.assetbundleName : model.HairCostumeModel.assetbundleName,
				head != null ? head.HeadCostume3dAssetbundleType : HeadCostume3dAssetbundleType.none);
		}
	}

	/// <summary>
	/// Puts one character's hair, with its bones and physics, on another's head. <see cref="PrepareAsync"/> does the long
	/// part ahead, on a worker thread; <see cref="Apply"/> joins the two when the model is built. Whatever goes wrong, the
	/// character keeps its own hair.
	/// </summary>
	public static class MVHairSwapper
	{
		/// <summary>Computed and waiting for their models, by <see cref="MVHairSwapRequest.Key"/>; null for one that failed.</summary>
		private static readonly Dictionary<string, MVHairSwapResult> prepared = new Dictionary<string, MVHairSwapResult>(StringComparer.Ordinal);

		private static int preparation;
		private static int finished;

		public static bool IsPreparing => finished != preparation;

		private static AssetManager Assets => CP.SingletonMonoBehaviour<AssetManager>.Instance;

		// ------------------------------------------------------------------ ahead of time

		/// <summary>
		/// Computes the swaps of these characters, whose bundles must be downloaded. A newer call takes over from one still
		/// running. Never throws: a swap that fails is left out, with the reason in the log.
		/// </summary>
		public static async UniTask PrepareAsync(IEnumerable<LiveCharacterModelData> models)
		{
			int mine = ++preparation;
			ReleasePrepared();
			try
			{
				await PrepareAsync(models, mine);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			finally
			{
				if (mine == preparation) finished = mine;
			}
		}

		private static async UniTask PrepareAsync(IEnumerable<LiveCharacterModelData> models, int mine)
		{
			List<MVHairSwapRequest> requests = models.Select(m => MVHairSwapRequest.For(m)).Where(r => r != null).GroupBy(r => r.Key).Select(g => g.First()).ToList();
			if (requests.Count == 0) return;
			foreach (MVHairSwapRequest request in requests) request.KeepReadable();
			var watch = System.Diagnostics.Stopwatch.StartNew();
			// The next character's textures are read while one is being computed. No more at a time: the pixels of each take some 25 MB.
			var running = new Queue<(MVHairSwapRequest, UniTask<MVHairSwapResult>)>();
			foreach (MVHairSwapRequest request in requests)
			{
				if (running.Count >= 2) await FinishAsync(running.Dequeue(), mine);
				if (mine != preparation) break;
				MVHairSwapJob job = await ReadAsync(request);
				if (job == null) prepared[request.Key] = null;
				else running.Enqueue((request, ReSekaiWeb.Run(job.Compute)));
			}
			while (running.Count > 0) await FinishAsync(running.Dequeue(), mine);
			if (mine == preparation) Debug.Log($"[MVHairSwapper] {requests.Count} prepared in {watch.ElapsedMilliseconds} ms");
		}

		private static async UniTask<MVHairSwapJob> ReadAsync(MVHairSwapRequest request)
		{
			var loaded = new List<string>();
			try
			{
				GameObject face = await LoadFaceAsync(request.FaceBundle, loaded);
				GameObject donor = await LoadFaceAsync(request.DonorBundle, loaded);
				var job = new MVHairSwapJob { Key = request.Key, Spec = request.Spec, ShadowTint = request.ShadowTint };
				foreach (bool _ in Read(job, face, donor)) await UniTask.Yield();
				return job;
			}
			catch (Exception ex)
			{
				Failed(request, ex);
				return null;
			}
			finally
			{
				foreach (string bundle in loaded) Assets.DisposeImmediate(bundle, unloadLoadedAssets: true);
			}
		}

		private static async UniTask<GameObject> LoadFaceAsync(string bundle, List<string> loaded)
		{
			await MVHairSwapRequest.PrepareReadable(bundle).AsUniTask();
			GameObject prefab = AssetBundleUtility.LoadGameObject(bundle, "face");
			loaded.Add(bundle);
			return prefab;
		}

		private static async UniTask FinishAsync((MVHairSwapRequest request, UniTask<MVHairSwapResult> result) job, int mine)
		{
			MVHairSwapResult result = null;
			try
			{
				result = await job.result;
				foreach (bool _ in result.Upload())
				{
					if (mine != preparation) break;
					await UniTask.Yield();
				}
			}
			catch (Exception ex)
			{
				Failed(job.request, ex);
				result?.Release();
				result = null;
			}
			if (mine == preparation) prepared[job.request.Key] = result;
			else result?.Release();
		}

		/// <summary>Models already built keep what they wear.</summary>
		public static void ReleasePrepared()
		{
			foreach (MVHairSwapResult result in prepared.Values) result?.Release();
			prepared.Clear();
		}

		private static void Failed(MVHairSwapRequest request, Exception ex)
		{
			Debug.LogError($"[MVHairSwapper] {request.DonorBundle} on {request.FaceBundle}: {ex}");
		}

		// ------------------------------------------------------------------ reading

		/// <summary>The skinned renderers of a face prefab.</summary>
		private readonly struct Parts
		{
			public readonly SkinnedMeshRenderer[] All;
			public readonly SkinnedMeshRenderer Face;
			public readonly SkinnedMeshRenderer Hair;
			public readonly SkinnedMeshRenderer Accessory;

			public Parts(GameObject root)
			{
				All = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
				Face = Named(All, "Face");
				Hair = Named(All, "Hair") ?? All.FirstOrDefault(IsHair);
				Accessory = Named(All, "Acc");
			}

			private static SkinnedMeshRenderer Named(SkinnedMeshRenderer[] all, string name) => all.FirstOrDefault(r => string.Equals(r.name, name, StringComparison.OrdinalIgnoreCase));

			public static bool IsHair(SkinnedMeshRenderer r) => r.name.StartsWith("Hair", StringComparison.OrdinalIgnoreCase);

			/// <summary>Neither face nor hair: ribbons, clips, headgear.</summary>
			public bool IsAccessory(SkinnedMeshRenderer r) => r != Face && r != Hair && !IsHair(r);
		}

		/// <summary>Copies the meshes and textures a swap needs, one texture per step: reading one back waits for the graphics card.</summary>
		private static IEnumerable<bool> Read(MVHairSwapJob job, GameObject facePrefab, GameObject donorPrefab)
		{
			if (facePrefab == null || donorPrefab == null) throw new InvalidOperationException("a face model could not be loaded");
			var target = new Parts(facePrefab);
			var donor = new Parts(donorPrefab);
			job.Hair = MVHairMesh.Read(donor.Hair) ?? throw new InvalidOperationException("the donor's hair cannot be read");
			job.DonorFace = MVHairMesh.Read(donor.Face) ?? throw new InvalidOperationException("the donor's face cannot be read");
			job.TargetFace = MVHairMesh.Read(target.Face) ?? throw new InvalidOperationException("the character's face cannot be read");
			job.TargetHair = MVHairMesh.Read(target.Hair);
			if (job.Spec.EffectiveStripBuiltInAccessory)
			{
				job.StrippedAccessory = MVHairMesh.Read(donor.Accessory);
			}
			else
			{
				for (int i = 0; i < donor.All.Length; i++)
				{
					MVHairMesh mesh = donor.IsAccessory(donor.All[i]) ? MVHairMesh.Read(donor.All[i]) : null;
					if (mesh != null) job.Accessories.Add(new MVHairAccessory { Renderer = i, Mesh = mesh });
				}
			}
			yield return true;

			if (MVHairSwapDye.IsNeeded(job.Spec, job.TargetHair != null, job.StrippedAccessory != null))
			{
				Material[] materials = donor.Hair.sharedMaterials;
				job.HairMaterials = new MVHairMaterial[materials.Length];
				for (int i = 0; i < materials.Length; i++)
				{
					foreach (bool _ in ReadMaterial(materials[i], m => job.HairMaterials[i] = m)) yield return true;
				}
				if (job.TargetHair != null && job.Spec.matchTargetColor)
				{
					foreach (bool _ in ReadMaterial(target.Hair.sharedMaterial, m => job.TargetHairMaterial = m)) yield return true;
				}
			}
			if (job.Spec.EffectiveForeheadMode != MVHairSwapSpec.ForeheadRaw)
			{
				Material[] materials = target.Face.sharedMaterials;
				job.FaceMaterials = new MVHairMaterial[materials.Length];
				for (int i = 0; i < materials.Length; i++)
				{
					if (materials[i] == null || MVHairSwapFit.Classify(materials[i].name, target.Face.name) != MVHairSwapFit.MaterialKind.Face) continue;
					foreach (bool _ in ReadMaterial(materials[i], m => job.FaceMaterials[i] = m)) yield return true;
				}
			}
		}

		private static IEnumerable<bool> ReadMaterial(Material material, Action<MVHairMaterial> store)
		{
			if (material == null) yield break;
			var pixels = new MVHairMaterial();
			store(pixels);
			pixels.Main = MVHairPixels.Read(material.GetTexture(ShaderPropertyID.MAIN_TEX_ID));
			yield return true;
			pixels.Shadow = MVHairPixels.Read(material.GetTexture(ShaderPropertyID.SHADOW_TEX_ID));
			yield return true;
		}

		// ------------------------------------------------------------------ building the model

		/// <summary>
		/// The face to build the model with: <paramref name="face"/> itself, or the donor's head with this face in it.
		/// Afterwards <see cref="CharacterModelPartsGroup.HairSwap"/> is null when the character kept its own hair.
		/// </summary>
		public static GameObject Apply(CharacterModel model, GameObject face, CharacterModelPartsGroup parts)
		{
			MVHairSwapRuntime runtime = model.GetComponent<MVHairSwapRuntime>();
			if (runtime != null) runtime.Clear();
			MVHairSwapRequest request = parts.HairSwap;
			parts.HairSwap = null;
			if (request == null) return face;

			MVHairSwapResult result = null;
			var made = new List<UnityEngine.Object>();
			GameObject donor = null;
			FacePlace place = null;
			try
			{
				result = Result(request, parts.Face.Prefab);
				if (result == null) return face;
				donor = CP.GameObjectUtility.Instantiate(request.DonorPrefab, face.transform.parent);
				donor.hideFlags = HideFlags.HideAndDontSave;
				var from = new Parts(donor);
				var to = new Parts(face);
				Transform neck = Bone(from, donor.transform, "Neck");
				Transform head = Bone(from, donor.transform, "Head");
				if (neck == null || head == null || to.Face == null) throw new InvalidOperationException("the head's bones are missing");

				// Everything new is made first; the character's own face is only touched once nothing can fail any more.
				Mesh hair = Copy(from.Hair.sharedMesh, made);
				Material[] hairMaterials = Dress(from.Hair.sharedMaterials, result.Hair, made, cloneAll: true);
				if (result.HairSplit != null) hairMaterials = Split(hair, hairMaterials, result, made);
				from.Hair.sharedMesh = hair;
				from.Hair.sharedMaterials = hairMaterials;
				Material[] faceMaterials = Dress(to.Face.sharedMaterials, result.Face, made, cloneAll: false);

				bool strip = request.Spec.EffectiveStripBuiltInAccessory;
				var accessories = new List<(Mesh, MVHairAccessory)>();
				for (int i = 0; i < from.All.Length; i++)
				{
					SkinnedMeshRenderer renderer = from.All[i];
					if (!from.IsAccessory(renderer)) continue;
					if (strip)
					{
						Remove(renderer);
						continue;
					}
					renderer.sharedMaterials = Dress(renderer.sharedMaterials, null, made, cloneAll: true);
					MVHairAccessory accessory = result.Accessories.Find(a => a.Renderer == i);
					if (accessory == null) continue;
					renderer.sharedMesh = Copy(renderer.sharedMesh, made);
					accessories.Add((renderer.sharedMesh, accessory));
				}
				if (strip)
				{
					foreach (MeshRenderer ornament in donor.GetComponentsInChildren<MeshRenderer>(true)) ornament.enabled = false;
				}
				if (runtime == null) runtime = model.gameObject.AddComponent<MVHairSwapRuntime>();
				runtime.Attach(result.Share(), made, from.Hair, head, accessories);
				runtime.ApplyTweaks(request.Spec);

				place = new FacePlace(to.Face);
				place.MoveInto(donor.transform, from.Face, neck, head);
				to.Face.sharedMaterials = faceMaterials;
				Remove(from.Face);
			}
			catch (Exception ex)
			{
				Failed(request, ex);
				place?.Restore();
				if (donor != null) UnityEngine.Object.DestroyImmediate(donor);
				if (runtime != null) runtime.Clear();
				foreach (UnityEngine.Object item in made)
				{
					if (item != null) UnityEngine.Object.Destroy(item);
				}
				return face;
			}
			finally
			{
				result?.Release();
			}
			UnityEngine.Object.DestroyImmediate(face);
			parts.HairSwap = request;
			return donor;
		}

		/// <summary>An ornament of the character's own, so that it stays on the new hair.</summary>
		public static void Follow(CharacterModel model, Transform ornament, string bone)
		{
			MVHairSwapRuntime runtime = model.GetComponent<MVHairSwapRuntime>();
			if (runtime != null) runtime.AddOrnament(ornament, bone);
		}

		private static MVHairSwapResult Result(MVHairSwapRequest request, GameObject facePrefab)
		{
			if (prepared.TryGetValue(request.Key, out MVHairSwapResult ready)) return ready?.Share();
			// Nobody prepared this one: the picture stands still meanwhile.
			Debug.LogWarning($"[MVHairSwapper] {request.DonorBundle} was not prepared");
			var job = new MVHairSwapJob { Key = request.Key, Spec = request.Spec, ShadowTint = request.ShadowTint };
			foreach (bool _ in Read(job, facePrefab, request.DonorPrefab)) { }
			MVHairSwapResult result = job.Compute();
			foreach (bool _ in result.Upload()) { }
			return result;
		}

		private static Transform Bone(Parts donor, Transform root, string name)
		{
			return Below(donor.Face != null ? donor.Face.rootBone : null, name) ?? Below(donor.Hair.rootBone, name) ?? Below(root, name);
		}

		private static Transform Below(Transform root, string name)
		{
			if (root == null) return null;
			if (root.name == name) return root;
			Transform found = Sekai.Extensions.TransformExtensions.FindDeep(root, name, includeInactive: true);
			return found != null ? found : null;
		}

		private static T Copy<T>(T source, List<UnityEngine.Object> made) where T : UnityEngine.Object
		{
			T copy = UnityEngine.Object.Instantiate(source);
			made.Add(copy);
			return copy;
		}

		/// <summary>
		/// The materials with their new textures. The donor's are all copied, changed or not: the donor may be on the same
		/// stage, and the game writes each character's stencil number into its materials. The name stays: the game tells
		/// face, hair and accessories apart by it.
		/// </summary>
		private static Material[] Dress(Material[] materials, MVHairMaterial[] textures, List<UnityEngine.Object> made, bool cloneAll)
		{
			var result = new Material[materials.Length];
			for (int i = 0; i < materials.Length; i++)
			{
				MVHairMaterial painted = textures != null && i < textures.Length ? textures[i] : null;
				result[i] = materials[i] == null || (painted == null && !cloneAll) ? materials[i] : Paint(materials[i], painted, made);
			}
			return result;
		}

		private static Material Paint(Material source, MVHairMaterial painted, List<UnityEngine.Object> made)
		{
			var material = new Material(source) { name = source.name };
			made.Add(material);
			if (painted?.MainTexture != null) material.SetTexture(ShaderPropertyID.MAIN_TEX_ID, painted.MainTexture);
			if (painted?.ShadowTexture != null) material.SetTexture(ShaderPropertyID.SHADOW_TEX_ID, painted.ShadowTexture);
			return material;
		}

		private static Material[] Split(Mesh hair, Material[] materials, MVHairSwapResult result, List<UnityEngine.Object> made)
		{
			MVHairSubmesh[] parts = result.HairSplit;
			hair.subMeshCount = parts.Length;
			var split = new Material[parts.Length];
			for (int i = 0; i < parts.Length; i++)
			{
				hair.SetTriangles(parts[i].Triangles, i, calculateBounds: false);
				Material material = materials[Mathf.Min(parts[i].Material, materials.Length - 1)];
				split[i] = parts[i].Right ? Paint(material, result.HairRight, made) : material;
			}
			return split;
		}

		private static void Remove(SkinnedMeshRenderer renderer)
		{
			if (renderer.transform.childCount > 0)
			{
				UnityEngine.Object.DestroyImmediate(renderer);
				return;
			}
			renderer.transform.SetParent(null);
			UnityEngine.Object.DestroyImmediate(renderer.gameObject);
		}

		/// <summary>Where the character's own face was, so that it can go back there.</summary>
		private sealed class FacePlace
		{
			private readonly SkinnedMeshRenderer face;
			private readonly Transform parent;
			private readonly Vector3 position;
			private readonly Quaternion rotation;
			private readonly Vector3 scale;
			private readonly string name;
			private readonly Transform[] bones;
			private readonly Transform rootBone;
			private readonly Material[] materials;

			public FacePlace(SkinnedMeshRenderer face)
			{
				this.face = face;
				Transform at = face.transform;
				parent = at.parent;
				position = at.localPosition;
				rotation = at.localRotation;
				scale = at.localScale;
				name = face.gameObject.name;
				bones = face.bones;
				rootBone = face.rootBone;
				materials = face.sharedMaterials;
			}

			/// <summary>Into the donor's head, in its face's place and on its bones of the same names.</summary>
			public void MoveInto(Transform donor, SkinnedMeshRenderer donorFace, Transform neck, Transform head)
			{
				var byName = new Dictionary<string, Transform>(StringComparer.Ordinal);
				foreach (Transform bone in donor.GetComponentsInChildren<Transform>(true))
				{
					if (!byName.ContainsKey(bone.name)) byName[bone.name] = bone;
				}
				face.bones = bones.Select(b => b != null && byName.TryGetValue(b.name, out Transform same) ? same : head).ToArray();
				face.rootBone = Below(donorFace.rootBone, "Neck") != null ? donorFace.rootBone : neck;
				Place(donor, donorFace.transform.localPosition, donorFace.transform.localRotation, donorFace.transform.localScale);
				face.gameObject.name = "Face";
			}

			private void Place(Transform under, Vector3 at, Quaternion turned, Vector3 scaled)
			{
				face.transform.SetParent(under, worldPositionStays: false);
				face.transform.localPosition = at;
				face.transform.localRotation = turned;
				face.transform.localScale = scaled;
			}

			public void Restore()
			{
				if (face == null) return;
				Place(parent, position, rotation, scale);
				face.gameObject.name = name;
				face.bones = bones;
				face.rootBone = rootBone;
				face.sharedMaterials = materials;
			}
		}
	}
}
