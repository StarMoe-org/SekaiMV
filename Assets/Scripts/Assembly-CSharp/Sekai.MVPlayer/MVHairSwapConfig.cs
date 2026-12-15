using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using ReSekai;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Cross-character hairstyle transplant specification for one stage slot (SekaiGachaCostume v3 port):
	/// borrows Character A's hairstyle mesh + hair physics rig (and optional dedicated head_and_hair headgear),
	/// fits A's hair to Character B's 3D spherical skull envelope with eye-height bangs alignment & ear-top hairline seam sealing,
	/// cleans/rebakes B's forehead bangs shadow, and dyes A's hair via spatial-aware 3-zone OKLab (solid, 5-band gradient, or L/R split).
	/// </summary>
	[Serializable]
	public class MVHairSwapSpec
	{
		public const string ForeheadRebake = "rebake";
		public const string ForeheadClean = "clean";
		public const string ForeheadRaw = "raw";

		public int donorCharacterId;
		public string donorUnit = string.Empty;
		public int donorHairCostume3dId;
		public string donorAssetbundleName = string.Empty;
		public string donorDisplayName = string.Empty;

		/// <summary>Optional dedicated head_and_hair headgear costume3dId belonging to the donor hairstyle.</summary>
		public int donorHeadCostume3dId;
		public string donorHeadAssetbundleName = string.Empty;
		public string donorHeadDisplayName = string.Empty;

		/// <summary>Transfer Character B's own hair color onto Character A's hairstyle textures (default on).</summary>
		public bool matchTargetColor = true;

		/// <summary>Strip built-in Acc mesh (hair ties, ribbons, clips baked into face.prefab) from donor A and clean contact shadow (default on).</summary>
		public bool stripBuiltInAccessory = true;

		/// <summary>Automatically adapt donor hair from Face A's 3D spherical skull envelope onto Face B's (default on).</summary>
		public bool autoFitHead = true;

		/// <summary>Target Face B forehead bangs shadow mode: "rebake" (default) | "clean" | "raw".</summary>
		public string foreheadMode = ForeheadRebake;

		/// <summary>Live 60fps multiplier for computed 3D skull fit deltas (0.0..1.3, 1 = full fit).</summary>
		public float fitBlend = 1f;

		/// <summary>Anti-clipping safety clearance margin in millimeters (0..5, default 1.8).</summary>
		public float marginMm = 1.8f;

		/// <summary>Front bangs vertical eye-height alignment weight (0..1.5, default 0.75).</summary>
		public float eyeAlignWeight = 0.75f;

		/// <summary>Spatial hair color transfer weight for 5-band vertical gradients and L/R split hair (0..1.5, default 1.0).</summary>
		public float spatialWeight = 1.0f;

		/// <summary>Extra manual X (width) multiplier around skull pivot (0.85..1.20, 1 = neutral).</summary>
		public float extraWidthScale = 1f;

		/// <summary>Extra manual Y (height) multiplier around skull pivot (0.85..1.20, 1 = neutral).</summary>
		public float extraScaleY = 1f;

		/// <summary>Extra manual Z (depth) multiplier around skull pivot (0.85..1.20, 1 = neutral).</summary>
		public float extraScaleZ = 1f;

		/// <summary>Extra manual vertical offset in meters (-0.02..+0.02).</summary>
		public float extraOffsetY;

		/// <summary>Extra manual forward/back offset in meters (-0.02..+0.02).</summary>
		public float extraOffsetZ;

		/// <summary>Long-hair tip protection for manual scale/offset tweaks (0..1, default 1).</summary>
		public float tipProtect = 1f;

		/// <summary>Front bangs regional vertical offset in meters (-0.010..+0.010).</summary>
		public float bangOffsetY;

		/// <summary>Front bangs regional forward/back offset in meters (-0.008..+0.008).</summary>
		public float bangOffsetZ;

		/// <summary>Blend factor between A's original color (0) and B's transferred hair color (1).</summary>
		public float colorBlend = 1f;

		/// <summary>Manual hue fine-tuning in turns (-0.5..+0.5, 0 = none).</summary>
		public float hueShift;

		/// <summary>Manual chroma/saturation scale (0.5..1.5, 1 = neutral).</summary>
		public float satScale = 1f;

		/// <summary>Manual OKLab lightness offset (-0.25..+0.25, 0 = neutral).</summary>
		public float valOffset;

		[JsonIgnore]
		public bool HasDonorCharacter => donorCharacterId > 0;

		[JsonIgnore]
		public bool IsActive => donorCharacterId > 0 && (donorHairCostume3dId > 0 || !string.IsNullOrEmpty(donorAssetbundleName));

		[JsonIgnore]
		public bool HasManualGeometryTweaks =>
			Mathf.Abs(fitBlend - 1f) > 0.005f
			|| Mathf.Abs(extraWidthScale - 1f) > 0.005f
			|| Mathf.Abs(extraScaleY - 1f) > 0.005f
			|| Mathf.Abs(extraScaleZ - 1f) > 0.005f
			|| Mathf.Abs(extraOffsetY) > 0.0001f
			|| Mathf.Abs(extraOffsetZ) > 0.0001f
			|| Mathf.Abs(bangOffsetY) > 0.0001f
			|| Mathf.Abs(bangOffsetZ) > 0.0001f;

		[JsonIgnore]
		public bool HasDedicatedHead => donorHeadCostume3dId > 0 && !string.IsNullOrEmpty(donorHeadAssetbundleName);

		/// <summary>When a dedicated head_and_hair headgear is explicitly selected, its built-in Acc mesh must be preserved.</summary>
		[JsonIgnore]
		public bool EffectiveStripBuiltInAccessory => HasDedicatedHead ? false : stripBuiltInAccessory;

		[JsonIgnore]
		public string EffectiveForeheadMode
		{
			get
			{
				if (string.Equals(foreheadMode, ForeheadClean, StringComparison.OrdinalIgnoreCase)) return ForeheadClean;
				if (string.Equals(foreheadMode, ForeheadRaw, StringComparison.OrdinalIgnoreCase)) return ForeheadRaw;
				return ForeheadRebake;
			}
		}

		[JsonIgnore]
		public UnitType DonorUnitType => string.IsNullOrEmpty(donorUnit)
			? UnitType.none
			: CP.TextUtility.StringToEnum(donorUnit, UnitType.none);

		public MVHairSwapSpec Clone()
		{
			return new MVHairSwapSpec
			{
				donorCharacterId = donorCharacterId,
				donorUnit = donorUnit ?? string.Empty,
				donorHairCostume3dId = donorHairCostume3dId,
				donorAssetbundleName = donorAssetbundleName ?? string.Empty,
				donorDisplayName = donorDisplayName ?? string.Empty,
				donorHeadCostume3dId = donorHeadCostume3dId,
				donorHeadAssetbundleName = donorHeadAssetbundleName ?? string.Empty,
				donorHeadDisplayName = donorHeadDisplayName ?? string.Empty,
				matchTargetColor = matchTargetColor,
				stripBuiltInAccessory = stripBuiltInAccessory,
				autoFitHead = autoFitHead,
				foreheadMode = EffectiveForeheadMode,
				fitBlend = fitBlend,
				marginMm = marginMm,
				eyeAlignWeight = eyeAlignWeight,
				spatialWeight = spatialWeight,
				extraWidthScale = extraWidthScale,
				extraScaleY = extraScaleY,
				extraScaleZ = extraScaleZ,
				extraOffsetY = extraOffsetY,
				extraOffsetZ = extraOffsetZ,
				tipProtect = tipProtect,
				bangOffsetY = bangOffsetY,
				bangOffsetZ = bangOffsetZ,
				colorBlend = colorBlend,
				hueShift = hueShift,
				satScale = satScale,
				valOffset = valOffset
			};
		}

		public void ClearDedicatedHead()
		{
			donorHeadCostume3dId = 0;
			donorHeadAssetbundleName = string.Empty;
			donorHeadDisplayName = string.Empty;
		}

		/// <summary>Clears the active transplanted hairstyle while keeping the chosen donor character and fit preferences.</summary>
		public void ClearActiveHair()
		{
			donorHairCostume3dId = 0;
			donorAssetbundleName = string.Empty;
			donorDisplayName = string.Empty;
			donorUnit = string.Empty;
			ClearDedicatedHead();
		}

		public void ResetLiveTweaks()
		{
			fitBlend = 1f;
			extraWidthScale = 1f;
			extraScaleY = 1f;
			extraScaleZ = 1f;
			extraOffsetY = 0f;
			extraOffsetZ = 0f;
			tipProtect = 1f;
			bangOffsetY = 0f;
			bangOffsetZ = 0f;
		}

		public void ResetTweaks()
		{
			ResetLiveTweaks();
			marginMm = 1.8f;
			eyeAlignWeight = 0.75f;
			spatialWeight = 1.0f;
			colorBlend = 1f;
			hueShift = 0f;
			satScale = 1f;
			valOffset = 0f;
		}

		/// <summary>
		/// Resolves the donor's face AssetBundle path (either accessory-free hair or dedicated head_and_hair bundle).
		/// </summary>
		public string ResolveDonorFaceBundleName()
		{
			if (!IsActive) return string.Empty;
			if (HasDedicatedHead)
			{
				string rawHead = ResolveRawDedicatedHeadAssetbundleName();
				if (!string.IsNullOrEmpty(rawHead))
				{
					string headPath = AssetBundleNames.GetLiveCharacterFaceModelName(rawHead, HeadCostume3dAssetbundleType.head_and_hair);
					AssetBundleManager abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
					if (abm == null || abm.ExistsBundleFile(headPath))
					{
						return headPath;
					}
				}
			}
			string rawBundle = ResolveRawAssetbundleName();
			if (string.IsNullOrEmpty(rawBundle)) return string.Empty;
			return AssetBundleNames.GetLiveCharacterFaceModelName(rawBundle, HeadCostume3dAssetbundleType.none);
		}

		public string ResolveRawDedicatedHeadAssetbundleName()
		{
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			if (master != null && donorHeadCostume3dId > 0)
			{
				UnitType unit = DonorUnitType;
				MasterCostume3DModel model = null;
				if (unit != UnitType.none)
				{
					model = master.GetMasterCostume3DModel(donorHeadCostume3dId, unit);
				}
				if (model == null)
				{
					MasterCostume3DModel[] all = master.GetMasterCostume3DModels(donorHeadCostume3dId);
					if (all != null && all.Length > 0)
					{
						if (!string.IsNullOrEmpty(donorHeadAssetbundleName))
						{
							model = all.FirstOrDefault(m => m != null && m.assetbundleName == donorHeadAssetbundleName);
						}
						if (model == null)
						{
							model = all.FirstOrDefault(m => m != null && m.HeadCostume3dAssetbundleType == HeadCostume3dAssetbundleType.head_and_hair && !string.IsNullOrEmpty(m.assetbundleName));
						}
					}
				}
				if (model != null && !string.IsNullOrEmpty(model.assetbundleName))
				{
					return model.assetbundleName;
				}
			}
			return donorHeadAssetbundleName ?? string.Empty;
		}

		public string ResolveRawAssetbundleName()
		{
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			if (master != null && donorHairCostume3dId > 0)
			{
				UnitType unit = DonorUnitType;
				MasterCostume3DModel model = null;
				if (unit != UnitType.none)
				{
					model = master.GetMasterCostume3DModel(donorHairCostume3dId, unit);
				}
				if (model == null)
				{
					MasterCostume3DModel[] all = master.GetMasterCostume3DModels(donorHairCostume3dId);
					if (all != null && all.Length > 0)
					{
						if (!string.IsNullOrEmpty(donorAssetbundleName))
						{
							model = all.FirstOrDefault(m => m != null && m.assetbundleName == donorAssetbundleName);
						}
						if (model == null)
						{
							model = all.FirstOrDefault(m => m != null && !string.IsNullOrEmpty(m.assetbundleName));
						}
					}
				}
				if (model != null && !string.IsNullOrEmpty(model.assetbundleName))
				{
					return model.assetbundleName;
				}
			}
			return donorAssetbundleName ?? string.Empty;
		}
	}

	/// <summary>One selectable hairstyle of a donor character from MasterData.</summary>
	public sealed class MVDonorHairOption
	{
		public int CharacterId;
		public int Costume3dId;
		public int GroupId;
		public UnitType Unit;
		public string AssetbundleName;
		public string CostumeName;
		public string DisplayLabel;
		public bool IsDefault;
		public int Seq;
	}

	/// <summary>One selectable dedicated head_and_hair headgear belonging to a donor hairstyle.</summary>
	public sealed class MVDonorHeadOption
	{
		public int CharacterId;
		public int Costume3dId;
		public int GroupId;
		public int ColorId;
		public UnitType Unit;
		public string AssetbundleName;
		public string CostumeName;
		public string ColorName;
		public string DisplayLabel;
		public int Seq;
	}

	/// <summary>
	/// Persistent per-slot cross-character hair swap store (6 slots matching MVOnlyDeckCacheData),
	/// saved under <c>ReSekaiPaths.User/hair_swaps.json</c> so MessagePack deck formats remain untouched.
	/// </summary>
	public static class MVHairSwapStore
	{
		public const int SlotCount = 6;

		[Serializable]
		private sealed class SaveData
		{
			public MVHairSwapSpec[] slots = new MVHairSwapSpec[SlotCount];
		}

		private static MVHairSwapSpec[] cached;

		private static string SavePath => Path.Combine(ReSekaiPaths.User, "hair_swaps.json");

		private static MVHairSwapSpec[] Slots
		{
			get
			{
				if (cached == null) Load();
				return cached;
			}
		}

		/// <summary>Same body figure group check (female: ladies vs male: mens/boys), matching SekaiGachaCostume.</summary>
		public static bool IsSameFigureGroup(MasterGameCharacter a, MasterGameCharacter b)
		{
			if (a == null || b == null) return true;
			return a.IsFigureMan == b.IsFigureMan;
		}

		public static void Load()
		{
			cached = new MVHairSwapSpec[SlotCount];
			try
			{
				string path = SavePath;
				if (File.Exists(path))
				{
					SaveData data = JsonConvert.DeserializeObject<SaveData>(File.ReadAllText(path, Encoding.UTF8));
					if (data?.slots != null)
					{
						for (int i = 0; i < SlotCount && i < data.slots.Length; i++)
						{
							MVHairSwapSpec s = data.slots[i];
							if (s != null)
							{
								// Migrate old saves where new scale/blend/weight fields deserialized to 0.
								if (s.extraScaleY <= 0f) s.extraScaleY = 1f;
								if (s.extraScaleZ <= 0f) s.extraScaleZ = 1f;
								if (s.extraWidthScale <= 0f) s.extraWidthScale = 1f;
								if (string.IsNullOrEmpty(s.foreheadMode)) s.foreheadMode = MVHairSwapSpec.ForeheadRebake;
							}
							cached[i] = s;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[MVHairSwapStore] load failed: " + ex.Message);
			}
		}

		public static void Save()
		{
			try
			{
				var data = new SaveData { slots = Slots };
				string json = JsonConvert.SerializeObject(data, Formatting.Indented);
				ReSekaiCache.WriteAllBytes(SavePath, Encoding.UTF8.GetBytes(json), replace: true);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[MVHairSwapStore] save failed: " + ex.Message);
			}
		}

		public static MVHairSwapSpec GetSlot(int slot)
		{
			if (slot < 0 || slot >= SlotCount) return null;
			MVHairSwapSpec s = Slots[slot];
			return s != null && s.IsActive ? s : null;
		}

		/// <summary>Returns the stored spec even when only a donor source character is chosen (before picking a hairstyle in 换装).</summary>
		public static MVHairSwapSpec GetSlotRaw(int slot)
		{
			if (slot < 0 || slot >= SlotCount) return null;
			MVHairSwapSpec s = Slots[slot];
			return s != null && s.HasDonorCharacter ? s : null;
		}

		public static void SetSlot(int slot, MVHairSwapSpec spec)
		{
			if (slot < 0 || slot >= SlotCount) return;
			Slots[slot] = spec != null && (spec.IsActive || spec.HasDonorCharacter) ? spec.Clone() : null;
			Save();
		}

		/// <summary>Sets or changes only the donor source character for a slot; user then picks the hairstyle in 换装.</summary>
		public static void SetDonorCharacter(int slot, int donorCharacterId)
		{
			if (slot < 0 || slot >= SlotCount) return;
			if (donorCharacterId <= 0)
			{
				ClearSlot(slot);
				return;
			}
			MVHairSwapSpec prev = Slots[slot];
			if (prev != null && prev.donorCharacterId == donorCharacterId) return;
			var next = prev != null ? prev.Clone() : new MVHairSwapSpec();
			next.donorCharacterId = donorCharacterId;
			next.ClearActiveHair();
			Slots[slot] = next;
			Save();
		}

		public static void ClearSlot(int slot)
		{
			if (slot < 0 || slot >= SlotCount) return;
			if (Slots[slot] == null) return;
			Slots[slot] = null;
			Save();
		}

		public static bool Any => Slots.Any(s => s != null);

		public static void ClearAll()
		{
			bool changed = false;
			for (int i = 0; i < SlotCount; i++)
			{
				if (Slots[i] != null)
				{
					Slots[i] = null;
					changed = true;
				}
			}
			if (changed) Save();
		}

		public static string GetCharacterDisplayName(int characterId)
		{
			if (characterId <= 0) return string.Empty;
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			if (master != null)
			{
				MasterGameCharacter c = master.GetMasterGameCharacter(characterId);
				if (c != null)
				{
					string name = (c.firstName ?? string.Empty) + (c.givenName ?? string.Empty);
					if (!string.IsNullOrEmpty(name)) return name;
				}
			}
			return $"#{characterId}";
		}

		/// <summary>Builds a human-readable short summary of the active hair swap for UI rows.</summary>
		public static string Describe(MVHairSwapSpec spec)
		{
			if (spec == null || !spec.IsActive) return string.Empty;
			string charName = GetCharacterDisplayName(spec.donorCharacterId);
			string hairName = !string.IsNullOrEmpty(spec.donorDisplayName) ? spec.donorDisplayName : spec.donorAssetbundleName;
			string headSuffix = spec.HasDedicatedHead
				? "+" + (!string.IsNullOrEmpty(spec.donorHeadDisplayName) ? spec.donorHeadDisplayName : "专有头饰")
				: string.Empty;
			string mode = spec.matchTargetColor ? "B发色" : "原发色";
			return $"{charName}·{hairName}{headSuffix} ({mode})";
		}

		/// <summary>Builds a short summary covering both active hair swaps and source-character-only slots.</summary>
		public static string DescribeRaw(MVHairSwapSpec spec)
		{
			if (spec == null || !spec.HasDonorCharacter) return string.Empty;
			if (spec.IsActive) return Describe(spec);
			return $"来源 {GetCharacterDisplayName(spec.donorCharacterId)} · 进「换装」选发型";
		}

		/// <summary>
		/// Lists all hairstyles (partType == "hair") belonging to <paramref name="characterId"/>.
		/// For Virtual Singers, expands distinct unit models (e.g., N25 Miku / WxS Miku default hairstyles).
		/// </summary>
		public static List<MVDonorHairOption> ListHairOptions(int characterId, Func<UnitType, string> unitNameFormatter = null)
		{
			var result = new List<MVDonorHairOption>();
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			if (master == null || characterId <= 0) return result;
			Dictionary<int, MasterCostume3D> map = master.GetMasterCostume3DMap();
			if (map == null) return result;

			AssetBundleManager abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			MasterGameCharacter character = master.GetMasterGameCharacter(characterId);
			bool isVirtualSinger = character != null && character.SupportUnitType == SupportUnitType.full;
			var seenBundles = new HashSet<string>(StringComparer.Ordinal);

			IEnumerable<MasterCostume3D> hairs = map.Values
				.Where(c => c != null && c.characterId == characterId && c.CostumePartType == CostumePartType.hair)
				.OrderBy(c => c.costume3dType == "default" ? 0 : 1)
				.ThenBy(c => c.seq)
				.ThenBy(c => c.id);

			foreach (MasterCostume3D c in hairs)
			{
				MasterCostume3DModel[] models = master.GetMasterCostume3DModels(c.id);
				if (models == null || models.Length == 0) continue;
				bool isDef = string.Equals(c.costume3dType, "default", StringComparison.OrdinalIgnoreCase);
				foreach (MasterCostume3DModel m in models)
				{
					if (m == null || string.IsNullOrEmpty(m.assetbundleName)) continue;
					if (!seenBundles.Add(m.assetbundleName)) continue;
					if (abm != null)
					{
						string resolved = AssetBundleNames.GetLiveCharacterFaceModelName(m.assetbundleName, HeadCostume3dAssetbundleType.none);
						if (!abm.ExistsBundleFile(resolved)) continue;
					}
					string baseName = string.IsNullOrEmpty(c.name) ? m.assetbundleName : c.name;
					string label = baseName;
					if (isVirtualSinger && m.Unit != UnitType.none)
					{
						string uLabel = unitNameFormatter != null ? unitNameFormatter(m.Unit) : m.Unit.ToString();
						if (isDef || models.Length > 1)
						{
							label = $"{baseName} [{uLabel}]";
						}
					}
					result.Add(new MVDonorHairOption
					{
						CharacterId = characterId,
						Costume3dId = c.id,
						GroupId = c.costume3dGroupId,
						Unit = m.Unit,
						AssetbundleName = m.assetbundleName,
						CostumeName = baseName,
						DisplayLabel = label,
						IsDefault = isDef,
						Seq = c.seq
					});
				}
			}
			return result;
		}

		/// <summary>
		/// Lists dedicated head_and_hair headgear options paired with a donor hairstyle (matching SekaiGachaCostume's rebuildDonorDedicatedHeads).
		/// </summary>
		public static List<MVDonorHeadOption> ListDedicatedHeadOptions(int donorCharacterId, int donorHairCostume3dId, UnitType donorUnit)
		{
			var result = new List<MVDonorHeadOption>();
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			if (master == null || donorCharacterId <= 0 || donorHairCostume3dId <= 0) return result;
			Dictionary<int, MasterCostume3D> map = master.GetMasterCostume3DMap();
			if (map == null) return result;

			MasterCostume3D donorHair = master.GetMasterCostume3D(donorHairCostume3dId);
			int hairGroupId = donorHair != null ? donorHair.costume3dGroupId : 0;

			// Build lookup headCostume3dId -> defaultHairCostume3dId from MasterCostume3dModelDefaultHair.
			var headToHair = new Dictionary<int, HashSet<int>>();
			var defaultHairs = master.GetMasterCostume3dModelDefaultHairs();
			if (defaultHairs != null)
			{
				for (int i = 0; i < defaultHairs.Length; i++)
				{
					var dh = defaultHairs[i];
					if (dh == null || dh.headCostume3dId <= 0 || dh.hairCostume3dId <= 0) continue;
					if (donorUnit != UnitType.none && dh.Unit != UnitType.none && dh.Unit != donorUnit) continue;
					if (!headToHair.TryGetValue(dh.headCostume3dId, out var set))
					{
						set = new HashSet<int>();
						headToHair[dh.headCostume3dId] = set;
					}
					set.Add(dh.hairCostume3dId);
				}
			}

			AssetBundleManager abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			var seenBundles = new HashSet<string>(StringComparer.Ordinal);

			IEnumerable<MasterCostume3D> heads = map.Values
				.Where(c => c != null && c.characterId == donorCharacterId && c.CostumePartType == CostumePartType.head)
				.OrderBy(c => c.seq)
				.ThenBy(c => c.colorId)
				.ThenBy(c => c.id);

			foreach (MasterCostume3D c in heads)
			{
				bool byDefault = headToHair.TryGetValue(c.id, out var linkedHairs) && linkedHairs.Contains(donorHairCostume3dId);
				bool byGroup = hairGroupId > 0 && c.costume3dGroupId == hairGroupId;
				if (!byDefault && !byGroup) continue;

				MasterCostume3DModel[] models = master.GetMasterCostume3DModels(c.id);
				if (models == null || models.Length == 0) continue;

				MasterCostume3DModel chosen = null;
				if (donorUnit != UnitType.none)
				{
					chosen = models.FirstOrDefault(m => m != null && m.Unit == donorUnit && m.HeadCostume3dAssetbundleType == HeadCostume3dAssetbundleType.head_and_hair && !string.IsNullOrEmpty(m.assetbundleName));
				}
				if (chosen == null)
				{
					chosen = models.FirstOrDefault(m => m != null && m.HeadCostume3dAssetbundleType == HeadCostume3dAssetbundleType.head_and_hair && !string.IsNullOrEmpty(m.assetbundleName));
				}
				if (chosen == null) continue;
				if (!seenBundles.Add(chosen.assetbundleName)) continue;

				if (abm != null)
				{
					string resolved = AssetBundleNames.GetLiveCharacterFaceModelName(chosen.assetbundleName, HeadCostume3dAssetbundleType.head_and_hair);
					if (!abm.ExistsBundleFile(resolved)) continue;
				}

				string baseName = string.IsNullOrEmpty(c.name) ? chosen.assetbundleName : c.name;
				string colorSuffix = !string.IsNullOrEmpty(c.colorName) ? $" ({c.colorName})" : string.Empty;
				result.Add(new MVDonorHeadOption
				{
					CharacterId = donorCharacterId,
					Costume3dId = c.id,
					GroupId = c.costume3dGroupId,
					ColorId = c.colorId,
					Unit = chosen.Unit,
					AssetbundleName = chosen.assetbundleName,
					CostumeName = baseName,
					ColorName = c.colorName ?? string.Empty,
					DisplayLabel = baseName + colorSuffix,
					Seq = c.seq
				});
			}

			return result;
		}
	}
}
