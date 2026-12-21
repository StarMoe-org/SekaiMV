using System;
using System.Collections.Generic;
using System.Linq;

namespace Sekai.MVPlayer
{
	/// <summary>A hairstyle that can be borrowed.</summary>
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

	/// <summary>Headgear that comes with a borrowed hairstyle.</summary>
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

	/// <summary>What the game's data offers to borrow.</summary>
	public static class MVHairCatalog
	{
		/// <summary>Heads of one build fit each other best.</summary>
		public static bool IsSameFigureGroup(MasterGameCharacter a, MasterGameCharacter b)
		{
			if (a == null || b == null) return true;
			return a.IsFigureMan == b.IsFigureMan;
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

		/// <summary>One line for a slot: the hair, or that one still has to be chosen. Empty without a donor.</summary>
		public static string Describe(MVHairSwapSpec spec)
		{
			if (spec == null || !spec.HasDonorCharacter) return string.Empty;
			string donor = GetCharacterDisplayName(spec.donorCharacterId);
			if (!spec.IsActive) return $"{donor}的发型，待选择";
			string hair = string.IsNullOrEmpty(spec.donorDisplayName) ? spec.donorAssetbundleName : spec.donorDisplayName;
			return $"{donor}的「{hair}」" + (spec.HasDedicatedHead ? "，带专用头饰" : string.Empty);
		}

		/// <summary>
		/// A character's hairstyles, the default ones first. A virtual singer's differ by unit: each unit's is listed.
		/// <paramref name="wornId"/>, the one already in use, is listed even before its release.
		/// </summary>
		public static List<MVDonorHairOption> ListHairOptions(int characterId, int wornId = 0)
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

			long currentAt = TimeUtility.GetCurrentTimestamp();
			IEnumerable<MasterCostume3D> hairs = map.Values
				.Where(c => c != null && c.characterId == characterId && c.CostumePartType == CostumePartType.hair
					&& (c.id == wornId || MVSelectionSettings.IsCostumePublished(c, currentAt)))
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
						if (isDef || models.Length > 1) label = $"{baseName}（{MVBootDashboard.UnitName(m.Unit)}）";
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
		/// The headgear made for a hairstyle: the game's head_and_hair costumes that name this hair or are of its set.
		/// <paramref name="wornId"/>, the one already in use, is listed even before its release.
		/// </summary>
		public static List<MVDonorHeadOption> ListDedicatedHeadOptions(int donorCharacterId, int donorHairCostume3dId, UnitType donorUnit, int wornId = 0)
		{
			var result = new List<MVDonorHeadOption>();
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			if (master == null || donorCharacterId <= 0 || donorHairCostume3dId <= 0) return result;
			Dictionary<int, MasterCostume3D> map = master.GetMasterCostume3DMap();
			if (map == null) return result;

			MasterCostume3D donorHair = master.GetMasterCostume3D(donorHairCostume3dId);
			int hairGroupId = donorHair != null ? donorHair.costume3dGroupId : 0;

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

			long currentAt = TimeUtility.GetCurrentTimestamp();
			IEnumerable<MasterCostume3D> heads = map.Values
				.Where(c => c != null && c.characterId == donorCharacterId && c.CostumePartType == CostumePartType.head
					&& (c.id == wornId || MVSelectionSettings.IsCostumePublished(c, currentAt)))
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
				string colorSuffix = !string.IsNullOrEmpty(c.colorName) ? $"（{c.colorName}）" : string.Empty;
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
