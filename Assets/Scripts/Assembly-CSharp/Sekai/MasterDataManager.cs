using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using CP.Extensions;
using Cysharp.Text;
using JetBrains.Annotations;
using Sekai.ApiData;

using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.Live;

using Sekai.Mysekai;
using UnityEngine;

namespace Sekai
{
	public class MasterDataManager : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>
	{
		[global::System.SerializableAttribute]
		public struct VersionData
		{
			public string DataVersion;

			public VersionData(string version)
			{
				DataVersion = version;
			}
		}

		private const string sizeoffs = "p6FeKw3CVfhD2S5E";

		private const string snippetPath = "snippets";

		private const string VERSION_DATA_NAME = "version";

		private const string temp = "YUHXZyDBFcwbeeFD";

		private static readonly byte[] loaddummy = new byte[16]
		{
			109, 103, 102, 115, 105, 50, 75, 88, 78, 80,
			106, 76, 105, 87, 101, 86
		};

		private static readonly byte[] utildata = new byte[16]
		{
			50, 120, 107, 50, 105, 87, 78, 112, 106, 101,
			119, 68, 99, 105, 72, 115
		};

		private string storageCachePath;

		private string snippetMasterCachePath;

		private VersionData versionData;

		private global::CP.FastAESCrypt crypt;

		private CachedMaserDataAll cachedMaster;

		private global::System.Action<bool> onFinishedLoadMaster;

		private string requestVersion;

		private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMusicCategory>> _musicCategoryMap;

		private global::Sekai.ApiData.MasterMusicCategory[] _musicCategoryMapSource;

		private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTerm>> _mysekaiBlueprintTermMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm> _mysekaiBlueprintTermMapSource;

		private readonly global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteLevel> _tempGetMysekaiSiteLevels = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteLevel>();

		private readonly global::System.Collections.Generic.List<int> _tempGetMysekaiRankReleaseIds = new global::System.Collections.Generic.List<int>();

		public long LastGotServerDate { get; private set; }

		public long LastGotServerDateForNews { get; private set; }

		public long? BaseUtcOffset { get; private set; }

		public float ApplicationTimeAtLastGotServerDate { get; private set; }

		public long LoginServerDate { get; private set; }

		public string DataVersion
		{
			get
			{
				VersionData versionData = this.versionData;
				return versionData.DataVersion;
			}
		}

		public bool IsValid => cachedMaster != null;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterTextColor> CustomProfileTextColors => cachedMaster.customProfileTextColors;

		public global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> CustomProfileResourcesTable => cachedMaster.customProfileResourcesTable;

		public global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> CustomProfileCharacterIconResources => cachedMaster.customProfileCharacterIconResources;

		public global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource> CustomProfileMaterialResources => cachedMaster.customProfileMaterialResources;

		public global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource> CustomProfileUserInterfaceIconResources => cachedMaster.customProfileUserInterfaceIconResources;

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard> CustomProfileMemberResourceExcludeCards => cachedMaster.customProfileMemberResourceExcludeCards;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont> CustomProfileFont => cachedMaster.customProfileTextFonts;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha> CustomProfileCollectionGacha => cachedMaster.customProfileGachas;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>> GetMasterBondAll => cachedMaster.bonds;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward> GetMasterBondRewardAll => cachedMaster.bondRewards;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>> VirtualBoothShops => cachedMaster.virtualBoothShops;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord> BondsHonorWords => cachedMaster.bondsHonorWords;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground> HonorBackgrounds => cachedMaster.honorBackgrounds;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord> HonorWords => cachedMaster.honorWords;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor> bondsHonors => cachedMaster.bondsHonors;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty> GetMasterRankMatchPenaltyAll => cachedMaster.rankMatchPenalty;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement> GetMasterRankMatchPlacementAll => cachedMaster.rankMatchPlacement;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition> GetMasterRankMatchBonusPointConditionAll => cachedMaster.rankMatchBonusPointCondition;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier> GetMasterRankMatchTierAll => cachedMaster.rankMatchTier;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade> GetMasterRankMatchGradeAll => cachedMaster.rankMatchGrade;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass> GetMasterRankMatchClassAll => cachedMaster.rankMatchClass;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason> GetMasterRankMatchSeasonAll => cachedMaster.rankMatchSeason;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint> MasterRankMatchTierBonusPoints => cachedMaster.rankMatchTierBonusPoints;

		public global::Sekai.ApiData.MasterMusicSoundTrack[] MasterMusicSoundTracks => cachedMaster.musicSoundTracks;

		public global::Sekai.ApiData.MasterMusicSoundTrackCategory[] MasterMusicSoundTrackCategories => cachedMaster.musicSoundTrackCategories;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureTag[] GetMysekaiFixtureTags => cachedMaster.mysekaiFixtureTags?.Values.ToArray();

		public global::Sekai.ApiData.MasterMysekaiPhotoDecoration[] MasterMysekaiPhotoDecorationAll
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiPhotoDecorations.Values.ToArray();
			}
		}

		public global::Sekai.ApiData.MasterMysekaiRank[] MasterMysekaiRanks
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiRanks?.Values.ToArray();
			}
		}

		public global::Sekai.ApiData.MasterMysekaiRankRelease[] MasterMysekaiRankReleases
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiRankReleases;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiMusicRecord[] MasterMysekaiMusicRecords
		{
			[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
			get
			{
				return cachedMaster.mysekaiMusicRecords?.Values.ToArray();
			}
		}

		public global::Sekai.ApiData.MasterMysekaiConvertItem[] MasterMysekaiConvertItems
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiConvertItems;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiConvertItemTab[] MasterMysekaiConvertItemTabs
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiConvertItemTabs;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[] MasterMysekaiConvertItemObtainMysekaiBlueprints
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiConvertItemObtainMysekaiBlueprints;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[] MasterMysekaiConvertItemObtainMysekaiMusicRecords
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiConvertItemObtainMysekaiMusicRecords;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[] MasterMysekaiConvertItemObtainMysekaiBlueprintChoices
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiConvertItemObtainMysekaiBlueprintChoices;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[] MasterMysekaiMusicRecordCategories
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiMusicRecordCategories;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[] MasterMysekaiConvertFixtureLevelReleases
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiConvertFixtureLevelReleases;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot MasterMysekaiConvertFixtureSlot
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiConvertFixtureSlot;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiFixturePossession[] MasterMysekaiFixturePossessions
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiFixturePossessions;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiMaterialPossession[] MasterMysekaiMaterialPossessions
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiMaterialPossessions;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiPhotoEffect[] MasterMysekaiPhotoEffectAll
		{
			[return: System.Diagnostics.CodeAnalysis.NotNull]
			get
			{
				return cachedMaster.mysekaiPhotoEffects.Values.ToArray();
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiBlueprintShop[] MysekaiBlueprintShop => cachedMaster?.mysekaiBlueprintShops;

		public bool IsResourceBoxDeletedForStreamingLive { get; private set; }

		public override void OnInitialize()
		{
			Initialize();
		}

		private void Initialize()
		{
			byte[] key = loaddummy;
			byte[] iv = utildata;
			try
			{
				crypt = new global::CP.FastAESCrypt(key, iv);
				CreateCacheDirectory();
				LoadVersionData();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public static string GetSnippetMasterCachePath()
		{
			string text = string.Format("{0}/{1}", global::UnityEngine.Application.temporaryCachePath, "p6FeKw3CVfhD2S5E");
			if (!global::System.IO.Directory.Exists(text))
			{
				global::System.IO.DirectoryInfo directoryInfo = global::System.IO.Directory.CreateDirectory(text);
			}
			return global::System.IO.Path.Combine(text, "snippets");
		}

		/// <summary>ReSekai: the snippet files are rebuilt from the JSON master data every start, so they go to temporary storage.</summary>
		private void CreateCacheDirectory()
		{
			storageCachePath = string.Format("{0}/{1}", global::UnityEngine.Application.temporaryCachePath, "p6FeKw3CVfhD2S5E");
			if (!global::System.IO.Directory.Exists(storageCachePath))
			{
				global::System.IO.DirectoryInfo directoryInfo = global::System.IO.Directory.CreateDirectory(storageCachePath);
			}
			snippetMasterCachePath = global::System.IO.Path.Combine(storageCachePath, "snippets");
			if (!global::System.IO.Directory.Exists(snippetMasterCachePath))
			{
				global::System.IO.Directory.CreateDirectory(snippetMasterCachePath);
			}
		}

		public void LoadVersionData()
		{
			string arg = storageCachePath;
			try
			{
				string path = string.Format("{0}/{1}", arg, "version");
				if (global::System.IO.File.Exists(path))
				{
					byte[] cipherTextBytes = global::CP.FileUtility.ReadAllBytes(path);
					versionData = global::CP.JsonSerializer.FromJsonUseJsonUtility<VersionData>(global::CP.TextUtility.ByteArrayToString(crypt.DecryptBytes(cipherTextBytes)));
				}
				else
				{
					string empty = string.Empty;
					versionData.DataVersion = empty;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				string empty2 = string.Empty;
				versionData.DataVersion = empty2;
			}
		}

		public void SaveVersionData(string version)
		{
			try
			{
				CreateCacheDirectory();
				string path = string.Format("{0}/{1}", storageCachePath, "version");
				versionData.DataVersion = version;
				byte[] plainBytes = global::CP.TextUtility.StringToByteArray(global::CP.JsonSerializer.ToJsonUseJsonUtility(versionData));
				global::CP.FileUtility.WriteAllBytes(path, crypt.Encrypt(plainBytes));
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				string empty = string.Empty;
				versionData.DataVersion = empty;
			}
		}

		public void SaveSystemData(SystemResponse systemResponse)
		{
			LastGotServerDateForNews = (LastGotServerDate = systemResponse.serverDate);
			ApplicationTimeAtLastGotServerDate = global::UnityEngine.Time.realtimeSinceStartup;
			long? num = null;
			BaseUtcOffset = 32400000L;
		}

		public void ResetServerTime()
		{
			LastGotServerDate = 0L;
			ApplicationTimeAtLastGotServerDate = 0f;
		}

		public void SaveLoginDate(SystemResponse systemResponse)
		{
			LoginServerDate = systemResponse.serverDate;
		}

		public void LoadMaster(string version, string snapshot, string[] suiteMasterSplitPath, global::System.Action<bool> onFinished)
		{
			onFinishedLoadMaster = onFinished;
			if (string.IsNullOrEmpty(snapshot))
			{
				VersionData versionData = this.versionData;
				if (versionData.DataVersion == version && LoadCachedMasterData())
				{
					global::CP.SystemUtility.SafeCallback(onFinishedLoadMaster, true);
					return;
				}
			}
			requestVersion = version;
			cachedMaster = new CachedMaserDataAll();
			ExecuteGetSuiteMasterAPI(maserDataAll: new SuiteMaster(), suiteMasterSplitPath: ((suiteMasterSplitPath == null) ? new string[1] { "suite/master" } : suiteMasterSplitPath).ToList());
		}

		private void ExecuteGetSuiteMasterAPI(global::System.Collections.Generic.List<string> suiteMasterSplitPath, SuiteMaster maserDataAll)
		{
			if (suiteMasterSplitPath.IsNullOrEmpty())
			{
				OnAllFinishedGetSuiteMasterAPI(maserDataAll);
				return;
			}
			
			
		}

		public void LoadMasterDevelopTool(global::System.Action<bool> onFinished)
		{
			onFinishedLoadMaster = onFinished;
			
			
		}

		private void OnAllFinishedGetSuiteMasterAPI(SuiteMaster maserDataAll)
		{
			try
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.UpdateMasterData(maserDataAll);
				global::CP.SystemUtility.SafeCallback(onFinishedLoadMaster, true);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_CREATE_MASTER_ERROR", "WORD_OK", () =>
				{
					global::CP.SystemUtility.SafeCallback(onFinishedLoadMaster, false);
				});
			}
		}

		private SuiteMaster OnFinishedGetSuiteMasterAPI(APICore<EmptyRequest, SuiteMaster> apiCore)
		{
			try
			{
				if (apiCore.CurrentState != APIState.SuccessComplete)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "SuiteMasterがnullです");
					return null;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_CREATE_MASTER_ERROR", "WORD_OK", () =>
				{
					global::CP.SystemUtility.SafeCallback(onFinishedLoadMaster, false);
				});
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "SuiteMasterがnullです");
				return null;
			}
			return apiCore.Response;
		}

		/// <summary>SekaiCP: master data from the master data repo instead of suite/master.</summary>
		public void UpdateMasterData(SuiteMaster masterDataAll, string version)
		{
			// The JSON files are the cache; the encrypted CachedMaserDataAll copy is not written.
			requestVersion = version;
			cachedMaster = new CachedMaserDataAll(masterDataAll, snippetMasterCachePath);
			global::CP.SystemUtility.GCCollect();
		}

		/// <summary>SekaiCP: the data version of the cached master data, or empty.</summary>
		public string CachedDataVersion
		{
			get
			{
				LoadVersionData();
				return versionData.DataVersion ?? string.Empty;
			}
		}

		public void UpdateMasterData(SuiteMaster masterDataAll)
		{
			try
			{
				float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
				cachedMaster = new CachedMaserDataAll(masterDataAll, snippetMasterCachePath);
				bool flag = SaveCachedMasterData();
				SaveVersionData(requestVersion);
				float realtimeSinceStartup2 = global::UnityEngine.Time.realtimeSinceStartup;
				global::CP.SystemUtility.GCCollect();
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogException(ex);
				throw ex;
			}
		}

		public bool SaveCachedMasterData()
		{
			try
			{
				CreateCacheDirectory();
				string path = string.Format("{0}/{1}", storageCachePath, "YUHXZyDBFcwbeeFD");
				byte[] buffer = new byte[136314880];
				int length = global::CP.BinarySerializer.Serialize(ref buffer, cachedMaster);
				global::CP.FileUtility.WriteAllBytes(path, crypt.Encrypt(buffer, 0, length));
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
			return true;
		}

		public bool LoadCachedMasterData()
		{
			string arg = storageCachePath;
			bool flag;
			try
			{
				string path = string.Format("{0}/{1}", arg, "YUHXZyDBFcwbeeFD");
				flag = global::System.IO.File.Exists(path);
				if (flag)
				{
					byte[] cipherTextBytes = global::CP.FileUtility.ReadAllBytes(path);
					cachedMaster = global::CP.BinarySerializer.Deserialize<CachedMaserDataAll>(crypt.DecryptBytes(cipherTextBytes));
					cachedMaster.SetSnippetCachePath(snippetMasterCachePath);
				}
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
			return flag;
		}

		public void DeleteMasterCache()
		{
			if (global::System.IO.Directory.Exists(storageCachePath))
			{
				global::CP.FileUtility.DeleteDirectory(storageCachePath, sw: true);
				Initialize();
			}
		}

		public void DisposeSnippetCache()
		{
			cachedMaster?.DisposeSnippetCache();
		}

		public MasterArea GetMasterArea(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea> areas = cachedMaster.areas;
			if (areas != null && areas.ContainsKey(id))
			{
				return cachedMaster.areas[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAreaがnullです id: {id}");
			return null;
		}

		public MasterArea GetMasterArea(UnitType unitType)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea> areas = cachedMaster.areas;
			if (areas != null)
			{
				return areas.Values.FirstOrDefault((MasterArea x) => x.UnitType == unitType);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterAreaがnullです");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterArea> GetMasterAreas()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea> areas = cachedMaster.areas;
			if (areas != null)
			{
				return areas.Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterArea>がnullです");
			return null;
		}

		public MasterArea GetMasterShopArea()
		{
			if (cachedMaster == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterAreaがnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea> GetMasterAreaMap()
		{
			return cachedMaster?.areas;
		}

		public MasterCharacter2D GetMasterCharacter2D(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D> character2ds = cachedMaster.character2ds;
			if (character2ds != null && character2ds.ContainsKey(id))
			{
				return cachedMaster.character2ds[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCharacter2Dがnullです id: {id}");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D> GetAllMasterCharacter2D()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D> character2ds = cachedMaster.character2ds;
			if (character2ds != null)
			{
				return character2ds.Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterCharacter2D>がnullです");
			return null;
		}

		public MasterCharacter2D GetMasterCharacter2D(string characterType, int characterId)
		{
			int characterId2 = characterId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D> character2ds = cachedMaster.character2ds;
			if (character2ds != null)
			{
				return character2ds.Values.Where((MasterCharacter2D x) => x.characterType == characterType && x.characterId == characterId2).FirstOrDefault();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCharacter2Dがnullです characterId: {characterId}");
			return null;
		}

		public MasterCharacter2D GetMasterCharacter2D(string characterType, int characterId, string unit, bool isNextGrade = true)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D> character2ds = cachedMaster.character2ds;
			if (character2ds != null)
			{
				return character2ds.Values.FirstOrDefault((MasterCharacter2D x) =>
				{
					if (x.characterType == characterType)
					{
						if (x.characterId != characterId)
						{
							return false;
						}
						if (!(x.unit == unit))
						{
							return false;
						}
						return x.isNextGrade == isNextGrade;
					}
					return false;
				});
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCharacter2Dがnullです characterId: {characterId}");
			return null;
		}

		public global::Sekai.ApiData.MasterCostume2d GetMasterCostume2d(int character2dId, int groupId, long time)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]> costume2ds = cachedMaster.costume2ds;
			global::Sekai.ApiData.MasterCostume2d masterCostume2d;
			if (costume2ds != null && costume2ds.ContainsKey(character2dId))
			{
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				global::Sekai.ApiData.MasterCostume2d[] array = cachedMaster.costume2ds[character2dId];
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						masterCostume2d = array[(nint)num];
						if (masterCostume2d.costume2dGroupId == groupId && TimeUtility.IsWithinTime(currentTimestamp, masterCostume2d.fromMmddhh, masterCostume2d.toMmddhh))
						{
							break;
						}
						if (num2 + 1 < array.Length)
						{
							num = (uint)(num2 + 1);
							num2++;
							continue;
						}
						masterCostume2d = null;
						break;
					}
				}
				else
				{
					masterCostume2d = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCostume2dがnullです character2dId: {character2dId}");
				masterCostume2d = null;
			}
			return masterCostume2d;
		}

		public global::Sekai.ApiData.MasterCostume2d GetMasterCostume2d(int id)
		{
			return cachedMaster.costume2ds?.SelectMany((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterCostume2d[]> x) => x.Value).FirstOrDefault((global::Sekai.ApiData.MasterCostume2d x) => x.id == id);
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> GetMasterGameCharacterMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> gameCharacters = cachedMaster.gameCharacters;
			if (gameCharacters == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterGameCharacter>がnullです");
			}
			return gameCharacters;
		}

		public MasterGameCharacter GetMasterGameCharacter(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> gameCharacters = cachedMaster.gameCharacters;
			if (gameCharacters != null && gameCharacters.ContainsKey(id))
			{
				return cachedMaster.gameCharacters[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGameCharacterがnullです id: {id}");
			return null;
		}

		/// <summary>ReSekai: whether a unit has motions of a type, without the error GetRandomMasterGameCharacterUnit3DMotion logs.</summary>
		public bool HasMasterGameCharacterUnit3DMotion(int unitId, CharacterMotionType motionType)
		{
			return cachedMaster.gameCharacterUnit3dMotions?.Any((MasterGameCharacterUnit3DMotion x) => x.MotionType == motionType && x.gameCharacterUnitId == unitId) ?? false;
		}

		/// <summary>All versions for this unit only, without picking a random motion or falling back to another unit.</summary>
		public List<MasterGameCharacterUnit3DMotion> GetMasterGameCharacterUnit3DMotions(int gameCharacterUnitId, CharacterMotionType motionType)
		{
			return cachedMaster?.gameCharacterUnit3dMotions?.Where(x => x.gameCharacterUnitId == gameCharacterUnitId && x.MotionType == motionType)
				.OrderBy(x => x.id).ToList() ?? new List<MasterGameCharacterUnit3DMotion>();
		}

		public MasterGameCharacterUnit3DMotion GetRandomMasterGameCharacterUnit3DMotion(int unitId, CharacterMotionType motionType)
		{
			int unitId2 = unitId;
			global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion> gameCharacterUnit3dMotions = cachedMaster.gameCharacterUnit3dMotions;
			if (gameCharacterUnit3dMotions != null)
			{
				MasterGameCharacterUnit3DMotion[] array = gameCharacterUnit3dMotions.Where((MasterGameCharacterUnit3DMotion x) => x.MotionType == motionType && x.gameCharacterUnitId == unitId2).ToArray();
				int num = array.Length;
				if (num != 0)
				{
					return array[UnityEngine.Random.Range(0, num)];
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGameCharacterUnit3DMotionがnullです unitId: {unitId2}");
				return null;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGameCharacterUnit3DMotionがnullです unitId: {unitId}");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> GetMasterGameCharacterList()
		{
			return GetMasterGameCharacterMap().Values.Where((MasterGameCharacter x) => x.unit != "none").ToList();
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> GetMasterGameCharacterListBy(MasterStamp stamp)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> list;
			if (cachedMaster.gameCharacters != null)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter>();
				int[] characterIds = stamp.CharacterIds;
				int num = characterIds.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> gameCharacters = cachedMaster.gameCharacters;
						if (gameCharacters == null)
						{
							throw new global::System.NullReferenceException();
						}
						int key = characterIds[(nint)num2];
						if (gameCharacters.ContainsKey(key))
						{
							list.Add(cachedMaster.gameCharacters[key]);
						}
						int num4 = characterIds.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterGameCharacter>がnullです");
				list = null;
			}
			return list;
		}

		public MasterOutsideCharacter GetMasterOutsideCharacter(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter> outsideCharacters = cachedMaster.outsideCharacters;
			if (outsideCharacters != null && outsideCharacters.ContainsKey(id))
			{
				return cachedMaster.outsideCharacters[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterOutsideCharacterがnullです id: {id}");
			return null;
		}

		public MasterActionSet GetMasterActionSet(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet> actionSets = cachedMaster.actionSets;
			if (actionSets != null && actionSets.ContainsKey(id))
			{
				return cachedMaster.actionSets[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterActionSetがnullです id: {id}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet> GetMasterActionSetMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet> actionSets = cachedMaster.actionSets;
			if (actionSets == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterActionSet>がnullです");
			}
			return actionSets;
		}

		public MasterCard GetMasterCard(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard> cards = cachedMaster.cards;
			object arg;
			string format;
			if (cards != null)
			{
				if (cards.ContainsKey(id))
				{
					return cachedMaster.cards[id];
				}
				arg = id;
				format = "Cached MasterCard -> ID:{0} is null";
			}
			else
			{
				arg = id;
				format = "MasterCardがnullです id: {0}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format(format, arg));
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard> GetMasterCardMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard> cards = cachedMaster.cards;
			if (cards == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterCard>がnullです");
			}
			return cards;
		}

		public MasterSkill GetMasterSkill(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill> skills = cachedMaster.skills;
			string formatMessage;
			if (skills != null)
			{
				if (skills.Values == null)
				{
					formatMessage = $"MasterSkillがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.skills.ContainsKey(id))
					{
						return cachedMaster.skills[id];
					}
					formatMessage = $"MasterSkillがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterSkillがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill> GetMasterSkillMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill> skills = cachedMaster.skills;
			if (skills == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterSkill>がnullです");
			}
			return skills;
		}

		public MasterCardEpisode GetMasterCardEpisode(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode> cardEpisodes = cachedMaster.cardEpisodes;
			string formatMessage;
			if (cardEpisodes != null)
			{
				if (cardEpisodes.Values == null)
				{
					formatMessage = $"MasterCardEpisodeがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.cardEpisodes.ContainsKey(id))
					{
						return cachedMaster.cardEpisodes[id];
					}
					formatMessage = $"MasterCardEpisodeがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterCardEpisodeがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCardEpisode> GetMasterCardEpisodeByCardId(int cardId)
		{
			int cardId2 = cardId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode> cardEpisodes = cachedMaster.cardEpisodes;
			int num;
			if (cardEpisodes == null)
			{
				num = cardId;
			}
			else
			{
				if (cardEpisodes.Values != null)
				{
					if (cachedMaster.cardEpisodes.Values.All((MasterCardEpisode x) => x.cardId != cardId2))
					{
						return null;
					}
					global::System.Collections.Generic.List<global::Sekai.MasterCardEpisode> list = new global::System.Collections.Generic.List<global::Sekai.MasterCardEpisode>();
					return cachedMaster.cardEpisodes.Values.Where((MasterCardEpisode x) => x.cardId == cardId2).ToList();
				}
				num = cardId2;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterCardEpisode>がnullです cardId: {num}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode> GetMasterCardEpisodeMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode> cardEpisodes = cachedMaster.cardEpisodes;
			if (cardEpisodes == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterCardEpisode>がnullです");
			}
			return cardEpisodes;
		}

		public MasterCardRarity GetMasterCardRarity(CardRarityType rarity)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity> cardRarities = cachedMaster.cardRarities;
			if (cardRarities != null)
			{
				bool flag = cardRarities.TryGetValue(rarity, out var value);
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterCardRarityがnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity> GetMasterCardRarityMap()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity> cardRarities = cachedMaster.cardRarities;
			if (cardRarities == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<CardRarityType, MasterCardRarity>がnullです");
			}
			return cardRarities;
		}

		public global::Sekai.ApiData.MasterCardSupply GetMasterCardSupply(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply> cardSupplies = cachedMaster.cardSupplies;
			if (cardSupplies != null)
			{
				bool flag = cardSupplies.TryGetValue(id, out var value);
				return value;
			}
			global::CP.LogUtility.LogError($"MasterCardSupplyがnullです id: {id}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply> GetMasterCardSupplyMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply> cardSupplies = cachedMaster.cardSupplies;
			if (cardSupplies == null)
			{
				global::CP.LogUtility.LogError("System.Collections.Generic.Dictionary<int, MasterCardSupply>がnullです");
			}
			return cardSupplies;
		}

		public global::Sekai.ApiData.MasterCardSupplyGroup GetMasterCardSupplyGroup(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup> cardSupplyGroups = cachedMaster.cardSupplyGroups;
			if (cardSupplyGroups != null)
			{
				bool flag = cardSupplyGroups.TryGetValue(id, out var value);
				return value;
			}
			global::CP.LogUtility.LogError($"MasterCardSupplyGroupがnullです id: {id}");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCardSupplyGroup> GetMasterCardSupplyGroupByGroupId(int groupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup> cardSupplyGroups = cachedMaster.cardSupplyGroups;
			if (cardSupplyGroups != null)
			{
				if (cardSupplyGroups.Values == null)
				{
					global::CP.LogUtility.LogError("MasterCardSupplyGroupがnullです");
					return null;
				}
				return cachedMaster.cardSupplyGroups.Values.Where((global::Sekai.ApiData.MasterCardSupplyGroup x) => x.groupId == groupId).ToList();
			}
			global::CP.LogUtility.LogError("MasterCardSupplyGroupがnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup> GetMasterCardSupplyGroupMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup> cardSupplyGroups = cachedMaster.cardSupplyGroups;
			if (cardSupplyGroups == null)
			{
				global::CP.LogUtility.LogError("System.Collections.Generic.Dictionary<int, MasterCardSupplyGroup>がnullです");
			}
			return cardSupplyGroups;
		}

		public global::System.Collections.Generic.IReadOnlyDictionary<int, global::Sekai.MasterMusicAll> GetMasterMusicAlls()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> musicAlls = cachedMaster.musicAlls;
			if (musicAlls != null)
			{
				if (musicAlls.Values == null)
				{
					global::CP.LogUtility.LogError("MasterMusicAllがnullです");
					return null;
				}
				return cachedMaster.musicAlls;
			}
			global::CP.LogUtility.LogError("MasterMusicAllがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MasterMusicAll GetMasterMusicAll(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> musicAlls = cachedMaster.musicAlls;
			string formatMessage;
			if (musicAlls != null)
			{
				if (musicAlls.Values == null)
				{
					formatMessage = $"MasterMusicAllがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.musicAlls.ContainsKey(id))
					{
						return cachedMaster.musicAlls[id];
					}
					formatMessage = $"MasterMusicAllがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterMusicAllがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterMusicCollaboration GetMasterMusicCollaboration(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration> musicCollaborations = cachedMaster.musicCollaborations;
			if (musicCollaborations != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration>.ValueCollection values = musicCollaborations.Values;
				if (id == 0)
				{
					return null;
				}
				if (values == null)
				{
					return null;
				}
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration> musicCollaborations2 = cachedMaster.musicCollaborations;
				string formatMessage;
				if (musicCollaborations2 != null)
				{
					if (musicCollaborations2.Values == null)
					{
						formatMessage = $"MasterMusicCollaborationがnullです id: {id}";
					}
					else
					{
						if (cachedMaster.musicCollaborations.ContainsKey(id))
						{
							return cachedMaster.musicCollaborations[id];
						}
						formatMessage = $"MasterMusicCollaborationがnullです id: {id}";
					}
				}
				else
				{
					formatMessage = $"MasterMusicCollaborationがnullです id: {id}";
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> GetMasterMusicAllMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> musicAlls = cachedMaster.musicAlls;
			if (musicAlls == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterMusicAll>がnullです");
			}
			return musicAlls;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty> GetMasterMusicDifficultyAll()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty> musicDifficulties = cachedMaster.musicDifficulties;
			if (musicDifficulties == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterMusicDifficulty>がnullです");
			}
			return musicDifficulties;
		}

		public MasterMusicDifficulty GetMasterMusicDifficulty(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty> musicDifficulties = cachedMaster.musicDifficulties;
			string formatMessage;
			if (musicDifficulties != null)
			{
				if (musicDifficulties.Values == null)
				{
					formatMessage = $"MasterMusicDifficultyがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.musicDifficulties.ContainsKey(id))
					{
						return cachedMaster.musicDifficulties[id];
					}
					formatMessage = $"MasterMusicDifficultyがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterMusicDifficultyがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterMusicTag[] GetMasterMusicTags(MusicTag tag)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]> musicTags = cachedMaster.musicTags;
			if (musicTags != null)
			{
				if (musicTags.Values == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMusicTag[]がnullです");
					return null;
				}
				if (!cachedMaster.musicTags.ContainsKey(tag))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMusicTag[]がnullです");
					return null;
				}
				return cachedMaster.musicTags[tag];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMusicTag[]がnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]> GetMasterMusicTagsMap()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]> musicTags = cachedMaster.musicTags;
			if (musicTags == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<MusicTag, MasterMusicTag[]>がnullです");
			}
			return musicTags;
		}

		public MasterMusicOriginal GetMasterMusicOriginalByMusicId(int musicId)
		{
			return cachedMaster.musicOriginals?.FirstOrDefault((MasterMusicOriginal data) => data.musicId == musicId);
		}

		public MasterReleaseCondition GetMasterReleaseCondition(int id)
		{
			if (id != 0)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition> releaseConditions = cachedMaster.releaseConditions;
				string formatMessage;
				if (releaseConditions != null)
				{
					if (releaseConditions.Values == null)
					{
						formatMessage = $"MasterReleaseConditionがnullです id: {id}";
					}
					else
					{
						if (cachedMaster.releaseConditions.ContainsKey(id))
						{
							return cachedMaster.releaseConditions[id];
						}
						formatMessage = $"MasterReleaseConditionがnullです id: {id}";
					}
				}
				else
				{
					formatMessage = $"MasterReleaseConditionがnullです id: {id}";
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition> GetMasterReleaseConditionMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition> releaseConditions = cachedMaster.releaseConditions;
			if (releaseConditions == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterReleaseCondition>がnullです");
			}
			return releaseConditions;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MasterOneTimeBehavior GetMasterOneTimeBehavior(OneTimeBehaviorType oneTimeBehaviorType)
		{
			if (cachedMaster.oneTimeBehaviors.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterOneTimeBehaviorがnullです。OneTimeBehaviorType: {oneTimeBehaviorType}");
				return null;
			}
			return cachedMaster.oneTimeBehaviors.FirstOrDefault((MasterOneTimeBehavior x) => x.OneTimeBehaviorType == oneTimeBehaviorType);
		}

		public MasterPlayLevelScore GetMasterPlayLevelScore(int playLevel, string liveType)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>> playLevelScores = cachedMaster.playLevelScores;
			if (playLevelScores != null && playLevelScores.Values != null && cachedMaster.playLevelScores.ContainsKey(playLevel))
			{
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore> dictionary = cachedMaster.playLevelScores[playLevel];
				if (dictionary != null && dictionary.Values != null)
				{
					if (dictionary.ContainsKey(liveType))
					{
						return dictionary[liveType];
					}
					LiveType liveType2 = global::CP.TextUtility.StringToEnum(liveType, LiveType.solo);
					LiveType liveType3;
					if (liveType2 != LiveType.multi_private)
					{
						if (liveType2 != LiveType.multi_open)
						{
							goto IL_0203;
						}
						liveType3 = LiveType.multi_private;
					}
					else
					{
						liveType3 = LiveType.multi_open;
					}
					string key = liveType3.ToString();
					if (dictionary.ContainsKey(key))
					{
						return dictionary[key];
					}
				}
			}
			IL_0203:
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayLevelScoreがnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>> GetMasterPlayLevelScoreMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>> playLevelScores = cachedMaster.playLevelScores;
			if (playLevelScores == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, System.Collections.Generic.Dictionary<string, MasterPlayLevelScore>>がnullです");
			}
			return playLevelScores;
		}

		public MasterShop GetMasterShop(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> shops = cachedMaster.shops;
			if (shops != null && shops.ContainsKey(id))
			{
				return cachedMaster.shops[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterShopがnullです id: {id}");
			return null;
		}

		public int GetMasterMusicShopId()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> shops = cachedMaster.shops;
			if (shops != null)
			{
				return shops.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterShop> x) => x.Value.shopType.Equals("music")).Value.id;
			}
			global::UnityEngine.Debug.LogError("MasterShopがnullです");
			return 0;
		}

		public int[] GetMasterMusicShopIds()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> shops = cachedMaster.shops;
			if (shops != null)
			{
				return (from x in shops.Values
					where x.shopType == "music" || x.shopType == "music_vocal"
					select x.id).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterShopがnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> GetMasterShopMap()
		{
			return cachedMaster.shops;
		}

		public MasterShopItem[] GetMasterShopItems(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShopItem[]> shopItems = cachedMaster.shopItems;
			if (shopItems != null && shopItems.ContainsKey(id))
			{
				return cachedMaster.shopItems[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterShopItem[]がnullです id: {id}");
			return null;
		}

		public MasterBillingShopItemExchangeCost GetMasterBillingShopItemExchangeCost(int billingShopItemId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemExchangeCost> billingShopItemExchangeCosts = cachedMaster.billingShopItemExchangeCosts;
			if (billingShopItemExchangeCosts != null)
			{
				if (!billingShopItemExchangeCosts.ContainsKey(billingShopItemId))
				{
					return null;
				}
				return cachedMaster.billingShopItemExchangeCosts[billingShopItemId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterBillingShopItemExchangeCostがnullです billingShopItemId: {billingShopItemId}");
			return null;
		}

		public MasterShopItem GetMasterShopItem(int shopId, int shopItemId)
		{
			MasterShopItem[] masterShopItems = GetMasterShopItems(shopId);
			if (masterShopItems != null)
			{
				return masterShopItems.Where((MasterShopItem x) => x.id == shopItemId).FirstOrDefault();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterShopItemがnullです shopId: {shopId}");
			return null;
		}

		public MasterCostume3DShopItem GetMasterCostume3DShopItem(int id)
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCostume3DShopItemがnullです id: {id}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DShopItem> GetMasterCostume3DShopItemMap()
		{
			
		 return default; }

		public MasterUnitStoryEpisodeGroup GetMasterUnitStoryEpisodeGroup(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup> unitStoryEpisodeGroups = cachedMaster.unitStoryEpisodeGroups;
			if (unitStoryEpisodeGroups != null && unitStoryEpisodeGroups.ContainsKey(id))
			{
				return cachedMaster.unitStoryEpisodeGroups[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterUnitStoryEpisodeGroupがnullです id: {id}");
			return null;
		}

		public MasterUnitStoryEpisodeGroup[] GetMasterUnitStoryEpisodeGroupAll()
		{
			return cachedMaster.unitStoryEpisodeGroups.Values.ToArray();
		}

		

		public MasterCardCostume3D GetMasterCardCostume3D(int costume3dId)
		{
			MasterCardCostume3D[] cardCostume3ds = cachedMaster.cardCostume3ds;
			MasterCardCostume3D masterCardCostume3D;
			if (cardCostume3ds != null)
			{
				int num = cardCostume3ds.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						masterCardCostume3D = cardCostume3ds[(nint)num2];
						if (masterCardCostume3D.costume3dId == costume3dId)
						{
							break;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCardCostume3Dがnullです costume3dId: {costume3dId}");
						masterCardCostume3D = null;
						break;
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCardCostume3Dがnullです costume3dId: {costume3dId}");
					masterCardCostume3D = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCardCostume3Dがnullです costume3dId: {costume3dId}");
				masterCardCostume3D = null;
			}
			return masterCardCostume3D;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCardCostume3D> GetMasterCardCostume3DList()
		{
			if (cachedMaster.cardCostume3ds.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterCardCostume3D>がnullです");
				return null;
			}
			return cachedMaster.cardCostume3ds.ToList();
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCardCostume3D> GetMasterCardCostume3DList(int cardId)
		{
			return GetMasterCardCostume3DList().FindAll((MasterCardCostume3D x) => x.cardId == cardId);
		}

		public MasterShopItem GetMasterShopItem(int shopItemId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShopItem[]> shopItems = cachedMaster.shopItems;
			MasterShopItem masterShopItem;
			if (shopItems != null)
			{
				foreach (MasterShopItem[] value in shopItems.Values)
				{
					int num = value.Length;
					if (num < 1)
					{
						continue;
					}
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						masterShopItem = value[(nint)num3];
						if (masterShopItem.id == shopItemId)
						{
							break;
						}
						if (num == num2 + 1)
						{
							goto IL_0055;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					return masterShopItem;
					IL_0055:;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterShopItemがnullです shopItemId: {shopItemId}");
			masterShopItem = null;
			return masterShopItem;
		}

		public MasterAreaItem GetMasterAreaItem(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem> areaItems = cachedMaster.areaItems;
			if (areaItems != null && areaItems.ContainsKey(id))
			{
				return cachedMaster.areaItems[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAreaItemがnullです id: {id}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem> GetMasterAreaItemMap()
		{
			return cachedMaster.areaItems;
		}

		public MasterAreaItem[] GetMasterAreaItemAll()
		{
			return cachedMaster?.areaItems?.Values.ToArray();
		}

		public MasterAreaItemLevel[] GetMasterAreaItemLevel(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]> areaItemLevels = cachedMaster.areaItemLevels;
			if (areaItemLevels != null && areaItemLevels.ContainsKey(id))
			{
				return cachedMaster.areaItemLevels[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAreaItemLevel[]がnullです id: {id}");
			return null;
		}

		public MasterAreaItemLevel GetMasterAreaItemLevel(int id, int targetLevel)
		{
			MasterAreaItemLevel[] masterAreaItemLevel = GetMasterAreaItemLevel(id);
			if (masterAreaItemLevel != null)
			{
				MasterAreaItemLevel masterAreaItemLevel2 = masterAreaItemLevel.FirstOrDefault((MasterAreaItemLevel x) => x.level == targetLevel && x.targetUnit != "multi_unit");
				if (masterAreaItemLevel2 != null)
				{
					return masterAreaItemLevel2;
				}
				return masterAreaItemLevel.FirstOrDefault((MasterAreaItemLevel x) => x.level == targetLevel);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAreaItemLevelがnullです id: {id}");
			return null;
		}

		public MasterAreaItemLevel[] GetMasterAreaItemLevels(int id, int targetLevel)
		{
			MasterAreaItemLevel[] masterAreaItemLevel = GetMasterAreaItemLevel(id);
			if (masterAreaItemLevel != null)
			{
				return masterAreaItemLevel.Where((MasterAreaItemLevel x) => x.level == targetLevel).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAreaItemLevelがnullです id: {id}, targetLevel: {targetLevel}");
			return global::System.Array.Empty<MasterAreaItemLevel>();
		}

		public MasterMaterial[] GetMasterMaterialFromType(string matType)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial> materials = cachedMaster.materials;
			if (materials != null)
			{
				return materials.Values.Where((MasterMaterial x) => x.materialType == matType).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMaterial[]がnullです");
			return null;
		}

		public MasterMaterial GetMasterMaterial(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial> materials = cachedMaster.materials;
			if (materials != null && materials.ContainsKey(id))
			{
				return cachedMaster.materials[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMaterialがnullです id: {id}");
			return null;
		}

		public MasterMaterial[] GetMasterMaterialAll()
		{
			return cachedMaster?.materials?.Values.ToArray();
		}

		public MasterUnitStory GetMasterUnitStory(string unit)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> unitStories = cachedMaster.unitStories;
			if (unitStories != null)
			{
				if (!unitStories.ContainsKey(unit))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterUnitStoryがnullです");
					return null;
				}
				return cachedMaster.unitStories[unit];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterUnitStoryがnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> GetMasterUnitStoryMap()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> unitStories = cachedMaster.unitStories;
			if (unitStories == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<string, MasterUnitStory>がnullです");
			}
			return unitStories;
		}

		public MasterUnitStoryChapter[] GetMasterUnitStoryEpisodeAll()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> unitStories = cachedMaster.unitStories;
			if (unitStories != null)
			{
				return unitStories.SelectMany((global::System.Collections.Generic.KeyValuePair<string, global::Sekai.MasterUnitStory> unitStory) => unitStory.Value.chapters).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterUnitStoryChapter[]がnullです");
			return null;
		}

		public MasterUnitStoryEpisode GetMasterUnitStoryEpisode(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> unitStories = cachedMaster.unitStories;
			MasterUnitStoryEpisode masterUnitStoryEpisode;
			if (unitStories != null)
			{
				foreach (MasterUnitStory value in unitStories.Values)
				{
					MasterUnitStoryChapter[] chapters = value.chapters;
					if (chapters == null)
					{
						continue;
					}
					int num = chapters.Length;
					if (num < 1)
					{
						continue;
					}
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						MasterUnitStoryEpisode[] episodes = chapters[(nint)num2].episodes;
						if (episodes != null)
						{
							int num4 = episodes.Length;
							if (num4 >= 1)
							{
								long num5 = 0L;
								int num6 = 0;
								while (true)
								{
									masterUnitStoryEpisode = episodes[(nint)num5];
									if (masterUnitStoryEpisode.id == episodeId)
									{
										break;
									}
									if (num6 + 1 >= num4)
									{
										goto IL_01eb;
									}
									num5++;
									num6++;
								}
								break;
							}
						}
						IL_01eb:
						if (num3 + 1 >= num)
						{
							goto IL_0055;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					return masterUnitStoryEpisode;
					IL_0055:;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterUnitStoryEpisodeがnullです episodeId: {episodeId}");
			masterUnitStoryEpisode = null;
			return masterUnitStoryEpisode;
		}

		

		public MasterSpecialStory GetMasterSpecialStoryByCurrentTime()
		{
			if (cachedMaster.specialStories != null)
			{
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>.Enumerator enumerator = cachedMaster.specialStories.GetEnumerator();
				while (true)
				{
					bool flag;
					try
					{
						if (!enumerator.MoveNext())
						{
							break;
						}
						flag = TimeUtility.IsWithinTime(currentTimestamp, enumerator.Current.Value.startAt, enumerator.Current.Value.endAt);
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							return null;
						}
						throw;
					}
					if (!flag)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>.Enumerator)enumerator).Dispose();
					return enumerator.Current.Value;
				}
				enumerator.Dispose();
				return null;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterSpecialStoryがnullです");
			return null;
		}

		public MasterSpecialStory[] GetPublishingMasterSpecialStories()
		{
			if (cachedMaster.specialStories != null)
			{
				long currentTime = TimeUtility.GetCurrentTimestamp();
				return cachedMaster.specialStories.Values.Where((MasterSpecialStory story) => TimeUtility.IsWithinTime(currentTime, story.startAt, story.endAt)).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterSpecialStoryがnullです");
			return null;
		}

		public MasterSpecialStoryEpisode GetMasterSpecialStoryEpisode(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory> specialStories = cachedMaster.specialStories;
			MasterSpecialStoryEpisode masterSpecialStoryEpisode;
			if (specialStories != null)
			{
				foreach (MasterSpecialStory value in specialStories.Values)
				{
					MasterSpecialStoryEpisode[] episodes = value.episodes;
					int num = episodes.Length;
					if (num < 1)
					{
						continue;
					}
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						masterSpecialStoryEpisode = episodes[(nint)num3];
						if (masterSpecialStoryEpisode.id == episodeId)
						{
							break;
						}
						if (num == num2 + 1)
						{
							goto IL_0055;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					return masterSpecialStoryEpisode;
					IL_0055:;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterSpecialStoryEpisodeがnullです episodeId: {episodeId}");
			masterSpecialStoryEpisode = null;
			return masterSpecialStoryEpisode;
		}

		public MasterSpecialStoryEpisode GetMasterSpecialStoryEpisodeBySpecialStory(int specialStpryId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory> specialStories = cachedMaster.specialStories;
			MasterSpecialStoryEpisode masterSpecialStoryEpisode;
			if (specialStories != null)
			{
				foreach (MasterSpecialStory value in specialStories.Values)
				{
					MasterSpecialStoryEpisode[] episodes = value.episodes;
					int num = episodes.Length;
					if (num < 1)
					{
						continue;
					}
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						masterSpecialStoryEpisode = episodes[(nint)num3];
						if (masterSpecialStoryEpisode.specialStoryId == specialStpryId)
						{
							break;
						}
						if (num == num2 + 1)
						{
							goto IL_0055;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					return masterSpecialStoryEpisode;
					IL_0055:;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterSpecialStoryEpisodeがnullです specialStpryId: {specialStpryId}");
			masterSpecialStoryEpisode = null;
			return masterSpecialStoryEpisode;
		}

		public MasterSpecialStoryEpisode GetPublishingMasterSpecialStoryEpisode(int specialStoryId)
		{
			MasterSpecialStory[] publishingMasterSpecialStories = GetPublishingMasterSpecialStories();
			string formatMessage;
			object[] args;
			if (publishingMasterSpecialStories != null)
			{
				MasterSpecialStory masterSpecialStory = publishingMasterSpecialStories.FirstOrDefault((MasterSpecialStory specialStory) => specialStory.id == specialStoryId);
				if (masterSpecialStory != null)
				{
					return GetReleasedMasterSpecialStoryEpisode(masterSpecialStory);
				}
				formatMessage = $"指定されたMasterSpecialStoryが存在しません > specialStoryId : {specialStoryId}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterSpecialStoryが存在しません";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage, args);
			return null;
		}

		public MasterSpecialStoryEpisode GetReleasedMasterSpecialStoryEpisode(MasterSpecialStory specialStory)
		{
			MasterSpecialStoryEpisode masterSpecialStoryEpisode = GetMasterSpecialStoryEpisodeBySpecialStory(specialStory.id);
			if (masterSpecialStoryEpisode != null)
			{
				if (!ReleaseConditionUtility.IsClear(masterSpecialStoryEpisode.releaseConditionId))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"解放条件を満たしていないストーリーです > specialStoryId : {specialStory.id}, episodeId : {masterSpecialStoryEpisode.id}, releaseConditionId : {masterSpecialStoryEpisode.releaseConditionId}");
					masterSpecialStoryEpisode = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"IDに対応するエピソードが見つかりませんでした > specialStoryId : {specialStory.id}");
				masterSpecialStoryEpisode = null;
			}
			return masterSpecialStoryEpisode;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory> GetMasterSpecialStoryMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory> specialStories = cachedMaster.specialStories;
			if (specialStories == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterSpecialStory>がnullです");
			}
			return specialStories;
		}

		public MasterCostume3D GetMasterCostume3D(int costume3dId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> costume3ds = cachedMaster.costume3ds;
			if (costume3ds != null && costume3ds.ContainsKey(costume3dId))
			{
				return cachedMaster.costume3ds[costume3dId];
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != SceneManager.Scene.Mysekai)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCostume3Dがnullです costume3dId: {costume3dId}");
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> GetMasterCostume3DDictionary()
		{
			return cachedMaster.costume3ds;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCostume3D> GetMasterCostume3DList(int costume3dGroupId, int characterId, string partType = "body")
		{
			return (from x in cachedMaster.costume3ds
				select x.Value into y
				where y.characterId == characterId && y.costume3dGroupId == costume3dGroupId && y.partType == partType
				select y).ToList();
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCostume3D> GetMasterCostume3DList(int costume3dGroupId, int colorId)
		{
			return (from x in cachedMaster.costume3ds
				select x.Value into y
				where y.colorId == colorId && y.costume3dGroupId == costume3dGroupId
				select y).ToList();
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> GetMasterCostume3DMap()
		{
			return cachedMaster.costume3ds;
		}

		/// <summary>SekaiMV: every costume's models, for comparing the regions (MVServerCostumes).</summary>
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]> GetMasterCostume3DModelMap()
		{
			return cachedMaster.costume3dModels;
		}

		/// <summary>SekaiMV: another region's costumes next to Japan's, in the loaded data only (MVServers).</summary>
		public void AddServerCostumes(MasterCostume3D[] costumes, MasterCostume3DModel[] models, global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] defaultHairs, global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] notAvailable)
		{
			global::System.Collections.Generic.HashSet<int> added = new global::System.Collections.Generic.HashSet<int>(costumes.Select((MasterCostume3D c) => c.id));
			foreach (MasterCostume3D costume in costumes)
			{
				cachedMaster.costume3ds[costume.id] = costume;
			}
			foreach (IGrouping<int, MasterCostume3DModel> group in models.GroupBy((MasterCostume3DModel m) => m.costume3dId))
			{
				cachedMaster.costume3dModels[group.Key] = group.ToArray();
			}
			SnippetMasterCostume3dModelDefaultHairCacheData hairs = cachedMaster.Costume3dModelDefaultHairsData;
			hairs.costume3dModelDefaultHairs = hairs.costume3dModelDefaultHairs.Where((global::Sekai.ApiData.MasterCostume3dModelDefaultHair x) => !added.Contains(x.headCostume3dId) && !added.Contains(x.hairCostume3dId)).Concat(defaultHairs).ToArray();
			cachedMaster.costume3dModelNotAvailablePatterns = cachedMaster.costume3dModelNotAvailablePatterns?.Where((global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern x) => !added.Contains(x.headCostume3dId) && !added.Contains(x.hairCostume3dId)).Concat(notAvailable).ToArray();
		}

		/// <summary>SekaiMV: another region's songs next to Japan's, in the loaded data only (MVServers).</summary>
		public void AddServerSongs(MasterMusicAll[] songs, global::Sekai.ApiData.MasterMusicCategory[] categories, MasterOutsideCharacter[] singers)
		{
			foreach (MasterOutsideCharacter singer in singers)
			{
				cachedMaster.outsideCharacters[singer.id] = singer;
			}
			foreach (MasterMusicAll song in songs)
			{
				cachedMaster.musicAlls[song.id] = song;
				foreach (MasterMusicVocal vocal in song.musicVocals)
				{
					cachedMaster.musicVocals[vocal.id] = vocal;
				}
			}
			cachedMaster.musicCategories = cachedMaster.musicCategories.Concat(categories).ToArray();
		}

		/// <summary>SekaiMV: versions of Japan's songs only another region has (MVCatalog).</summary>
		public void AddServerVocals(global::System.Collections.Generic.IEnumerable<MasterMusicVocal> vocals)
		{
			foreach (MasterMusicVocal vocal in vocals)
			{
				MasterMusicAll song = cachedMaster.musicAlls[vocal.musicId];
				song.musicVocals = (song.musicVocals ?? new MasterMusicVocal[0]).Concat(new MasterMusicVocal[] { vocal }).ToArray();
				cachedMaster.musicVocals[vocal.id] = vocal;
			}
		}

		public void RemoveServerVocals(global::System.Collections.Generic.IEnumerable<MasterMusicVocal> vocals)
		{
			foreach (MasterMusicVocal vocal in vocals)
			{
				cachedMaster.musicVocals.Remove(vocal.id);
				if (cachedMaster.musicAlls.TryGetValue(vocal.musicId, out MasterMusicAll song))
				{
					song.musicVocals = song.musicVocals.Where((MasterMusicVocal v) => v != vocal).ToArray();
				}
			}
		}

		/// <summary>Takes out those songs, and what other regions added to Japan's.</summary>
		public void RemoveServerSongs(global::System.Collections.Generic.ICollection<int> ids)
		{
			foreach (int id in ids)
			{
				if (!cachedMaster.musicAlls.TryGetValue(id, out MasterMusicAll song)) continue;
				foreach (MasterMusicVocal vocal in song.musicVocals)
				{
					cachedMaster.musicVocals.Remove(vocal.id);
				}
				cachedMaster.musicAlls.Remove(id);
			}
			cachedMaster.musicCategories = cachedMaster.musicCategories.Where((global::Sekai.ApiData.MasterMusicCategory c) => c.id < global::Sekai.MVPlayer.MVServerCostumes.FirstId).ToArray();
		}

		/// <summary>SekaiMV: takes them out again (the settings' switch).</summary>
		public void RemoveServerCostumes(global::System.Collections.Generic.ICollection<int> ids)
		{
			foreach (int id in ids)
			{
				cachedMaster.costume3ds.Remove(id);
				cachedMaster.costume3dModels.Remove(id);
			}
			SnippetMasterCostume3dModelDefaultHairCacheData hairs = cachedMaster.Costume3dModelDefaultHairsData;
			hairs.costume3dModelDefaultHairs = hairs.costume3dModelDefaultHairs.Where((global::Sekai.ApiData.MasterCostume3dModelDefaultHair x) => !ids.Contains(x.headCostume3dId) && !ids.Contains(x.hairCostume3dId)).ToArray();
			cachedMaster.costume3dModelNotAvailablePatterns = cachedMaster.costume3dModelNotAvailablePatterns?.Where((global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern x) => !ids.Contains(x.headCostume3dId) && !ids.Contains(x.hairCostume3dId)).ToArray();
		}

		public MasterCostume3DModel GetMasterCostume3DModel(int costume3dId, UnitType unit)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]> costume3dModels = cachedMaster.costume3dModels;
			if (costume3dModels != null && costume3dModels.ContainsKey(costume3dId))
			{
				return cachedMaster.costume3dModels[costume3dId].FirstOrDefault((MasterCostume3DModel x) => x.Unit == unit);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCostume3DModelがnullです costume3dId: {costume3dId}");
			return null;
		}

		public MasterCostume3DModel[] GetMasterCostume3DModels(int costume3dId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]> costume3dModels = cachedMaster.costume3dModels;
			if (costume3dModels != null && costume3dModels.ContainsKey(costume3dId))
			{
				return cachedMaster.costume3dModels[costume3dId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCostume3DModel[]がnullです costume3dId: {costume3dId}");
			return null;
		}

		public global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] GetMasterCostume3dModelDefaultHairs()
		{
			if (cachedMaster.Costume3dModelDefaultHairsData.costume3dModelDefaultHairs != null)
			{
				return cachedMaster.Costume3dModelDefaultHairsData.costume3dModelDefaultHairs;
			}
			global::CP.LogUtility.LogError("MasterCostume3dModelDefaultHairがnullです");
			return null;
		}

		public global::Sekai.ApiData.MasterCostume3dModelDefaultHair GetMasterCostume3dModelDefaultHair(int accessoryId, UnitType selectUnitType)
		{
			global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] costume3dModelDefaultHairs = cachedMaster.Costume3dModelDefaultHairsData.costume3dModelDefaultHairs;
			if (costume3dModelDefaultHairs != null && costume3dModelDefaultHairs.Length != 0)
			{
				return costume3dModelDefaultHairs.FirstOrDefault((global::Sekai.ApiData.MasterCostume3dModelDefaultHair x) => x.headCostume3dId == accessoryId && x.Unit == selectUnitType);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCostume3dModelDefaultHairがnullです accessoryId: {accessoryId}");
			return null;
		}

		public global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] GetMasterCostume3dModelNotAvailablePatterns()
		{
			return cachedMaster.costume3dModelNotAvailablePatterns;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern> GetMasterCostume3dModelNotAvailablePatternsByHairId(int hairId)
		{
			return cachedMaster.costume3dModelNotAvailablePatterns?.Where((global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern x) => x.hairCostume3dId == hairId).ToList();
		}

		public bool AnyMasterCostume3dModelAvailablePatterns(int hairId, int accessoryId, UnitType selectUnitType)
		{
			if (cachedMaster.costume3dModelNotAvailablePatterns != null)
			{
				string unit = selectUnitType.ToString();
				return !cachedMaster.costume3dModelNotAvailablePatterns.Any((global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern x) => x.hairCostume3dId == hairId && x.headCostume3dId == accessoryId && x.unit == unit);
			}
			return true;
		}

		public MasterCostume3DModel GetDefaultAccessory3dCostumeModel(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModels = cachedMaster.defaultAccessoryCostume3dModels;
			if (defaultAccessoryCostume3dModels != null && defaultAccessoryCostume3dModels.ContainsKey(characterId))
			{
				return cachedMaster.defaultAccessoryCostume3dModels[characterId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCostume3DModelがnullです characterId: {characterId}");
			return null;
		}

		public MasterCostume3DModel GetDefaultAccessory3dCostumeModel(int characterId, UnitType unitType)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair = default;
			keyValuePair = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(characterId, unitType);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModelsByIdAndUnitType = cachedMaster.defaultAccessoryCostume3dModelsByIdAndUnitType;
			if (defaultAccessoryCostume3dModelsByIdAndUnitType != null && defaultAccessoryCostume3dModelsByIdAndUnitType.ContainsKey(keyValuePair))
			{
				return cachedMaster.defaultAccessoryCostume3dModelsByIdAndUnitType[keyValuePair];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCostume3DModelがnullです characterId: {characterId}");
			return null;
		}

		public int GetMasterConfigToInt(string key)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs = cachedMaster.configs;
			if (configs != null)
			{
				if (!configs.ContainsKey(key))
				{
					global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
					return 0;
				}
				bool flag = int.TryParse(cachedMaster.configs[key].value, out var result);
				return result;
			}
			global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
			return 0;
		}

		public int GetMasterConfigToInt(string key, int defaultValue)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs = cachedMaster.configs;
			if (configs != null)
			{
				if (!configs.ContainsKey(key))
				{
					global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
					return defaultValue;
				}
				bool flag = int.TryParse(cachedMaster.configs[key].value, out var result);
				return result;
			}
			global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
			return defaultValue;
		}

		public double GetMasterConfigToDouble(string key)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs = cachedMaster.configs;
			if (configs != null)
			{
				if (!configs.ContainsKey(key))
				{
					global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
					return 0.0;
				}
				bool flag = double.TryParse(cachedMaster.configs[key].value, out var result);
				return result;
			}
			global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
			return 0.0;
		}

		public string GetMasterConfigToString(string key)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs = cachedMaster.configs;
			if (configs != null)
			{
				if (!configs.ContainsKey(key))
				{
					global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
					return string.Empty;
				}
				return cachedMaster.configs[key].value;
			}
			global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
			return string.Empty;
		}

		public string[] GetMasterConfigToStrings(string key)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs = cachedMaster.configs;
			if (configs != null)
			{
				if (!configs.ContainsKey(key))
				{
					global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
					return null;
				}
				return cachedMaster.configs[key].value.Split(',');
			}
			global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
			return null;
		}

		public float GetMasterConfigToFloat(string key)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs = cachedMaster.configs;
			if (configs != null)
			{
				if (!configs.ContainsKey(key))
				{
					global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
					return 0f;
				}
				bool flag = float.TryParse(cachedMaster.configs[key].value, out var result);
				return result;
			}
			global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
			return 0f;
		}

		public float GetMasterConfigToFloat(string key, float defaultValue)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs = cachedMaster.configs;
			if (configs != null)
			{
				if (!configs.ContainsKey(key))
				{
					global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
					return defaultValue;
				}
				float result;
				return (!float.TryParse(cachedMaster.configs[key].value, out result)) ? defaultValue : result;
			}
			global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
			return defaultValue;
		}

		public bool GetMasterConfigToBoolean(string key)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs = cachedMaster.configs;
			if (configs != null)
			{
				if (!configs.ContainsKey(key))
				{
					global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
					return false;
				}
				bool flag = bool.TryParse(cachedMaster.configs[key].value, out var result);
				return result;
			}
			global::UnityEngine.Debug.LogError("ConfigMasterがnull, またはkeyが含まれていません: " + key);
			return false;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels> GetMasterIngamePlayLevelMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels> ingamePlayLevels = cachedMaster.ingamePlayLevels;
			if (ingamePlayLevels == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterIngamePlayLevels>がnullです");
			}
			return ingamePlayLevels;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNotes> GetMasterIngameNoteMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNotes> ingameNotes = cachedMaster.ingameNotes;
			if (ingameNotes == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterIngameNotes>がnullです");
			}
			return ingameNotes;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNoteJudges> GetMasterIngameNoteJudgeMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNoteJudges> ingameNoteJudges = cachedMaster.ingameNoteJudges;
			if (ingameNoteJudges == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterIngameNoteJudges>がnullです");
			}
			return ingameNoteJudges;
		}

		public global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> GetMasterIngameComboScoreFactors()
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> ingameComboScoreFactors = cachedMaster.ingameComboScoreFactors;
			if (ingameComboScoreFactors == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int, float>>がnullです");
			}
			return ingameComboScoreFactors;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameCutinCharacters> GetMasterIngameCutinCharacterMap()
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterIngameCutinCharacters>がnullです");
			return null;
		}

		public MasterIngameCutinCharacters GetMasterIngameCutinCharacter(int id)
		{
			if (id != 0)
			{
				CachedMaserDataAll cachedMaserDataAll = cachedMaster;
				
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterIngameCutinCharactersがnullです id: {id}");
			}
			return null;
		}

		public MasterIngameJudgeFrame GetMasterIngameJudgeFrame(JudgeFrameType judgeFrameType)
		{
			return cachedMaster?.ingameJudgeFrames?.Find((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame> x) => x.Value.NoteType == judgeFrameType).Value;
		}

		public MasterGacha GetMasterGacha(int id)
		{
			string formatMessage;
			{
				formatMessage = $"MasterGachaがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterGachaBonus GetMasterGachaBonus(int id)
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGachaBonusがnullです id: {id}");
			return null;
		}

		public MasterGachaBonusPoint GetMasterGachaBonusPoint(int id)
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGachaBonusPointがnullです id: {id}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup> GetMasterGachaBonusItemReceivableRewardGroupMap()
		{
			
			global::CP.LogUtility.LogError("MasterGachaBonusItemReceivableRewardGroupがnullです");
			return null;
		}

		public global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup[] GetMasterGachaBonusItemReceivableRewardGroups(int groupId)
		{
			
			global::CP.LogUtility.LogError("MasterGachaBonusItemReceivableRewardGroupがnullです");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup> GetMasterGachaBonusItemReceivableRewardGroupsByGroupId(int groupId)
		{
			
			global::CP.LogUtility.LogError("MasterGachaBonusItemReceivableRewardGroupがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterRateChoiceGachaWish[] GetMasterRateChoiceGachaWishesByGroupId(int groupId)
		{
			
			global::CP.LogUtility.LogError("MasterRateChoiceGachaWishがnullです");
			return null;
		}

		public MasterGachaFreebieGroup[] GetMasterGachaFreebieGroups(int groupId)
		{
			string formatMessage;
			object[] args;
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterGachaFreebieGroupsがnullです。";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		public global::Sekai.ApiData.MasterGachaBonusRewardItemGroup[] GetMasterGachaBonusRewardItemGroupsByGroupId(int groupId)
		{
			
			global::CP.LogUtility.LogError("MasterGachaBonusRewardItemGroupがnullです");
			return null;
		}

		public global::Sekai.ApiData.MasterGachaBonusRewardItemGroup GetMasterGachaBonusRewardItemGroup(int id)
		{
			
			global::CP.LogUtility.LogError($"MasterGachaBonusRewardItemGroupがnullです id: {id}");
			return null;
		}

		public MasterGachaExtra GetMasterGachaExtra(int id)
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGachaExtraがnullです id: {id}");
			return null;
		}

		public MasterGachaCharacterBonus[] GetMasterGachaCharacterBonusesByGroupId(int groupId)
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGachaCharacterBonusがnullです groupId: {groupId}");
			return null;
		}

		

		public global::System.Collections.Generic.List<global::Sekai.MasterGiftGachaExchange> GetMasterGiftGachaExchangesByGachaId(int gachaId)
		{
			
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterGiftGachaExchange>がnullです gachaId: {gachaId}");
			return null;
		}

		public MasterGiftGachaExchange GetMasterGiftGachaExchange(int id)
		{
			string formatMessage;
			{
				formatMessage = $"MasterGiftGachaExchangeがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGacha> GetMasterGachaMap()
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterGacha>がnullです");
			return null;
		}

		public MasterPracticeTicket GetMasterPracticeTicket(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket> practiceTickets = cachedMaster.practiceTickets;
			string formatMessage;
			if (practiceTickets != null)
			{
				if (practiceTickets.Values == null)
				{
					formatMessage = $"MasterPracticeTicketがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.practiceTickets.ContainsKey(id))
					{
						return cachedMaster.practiceTickets[id];
					}
					formatMessage = $"MasterPracticeTicketがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterPracticeTicketがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket> GetMasterPracticeTicketMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket> practiceTickets = cachedMaster.practiceTickets;
			if (practiceTickets == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterPracticeTicket>がnullです");
			}
			return practiceTickets;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet> GetMasterVirtualLivePamphletMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet> virtualLivePamphlets = cachedMaster.virtualLivePamphlets;
			if (virtualLivePamphlets == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterVirtualLivePamphlet>がnullです");
			}
			return virtualLivePamphlets;
		}

		public MasterSkillPracticeTicket GetMasterSkillPracticeTicket(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket> skillPracticeTickets = cachedMaster.skillPracticeTickets;
			string formatMessage;
			if (skillPracticeTickets != null)
			{
				if (skillPracticeTickets.Values == null)
				{
					formatMessage = $"MasterSkillPracticeTicketがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.skillPracticeTickets.ContainsKey(id))
					{
						return cachedMaster.skillPracticeTickets[id];
					}
					formatMessage = $"MasterSkillPracticeTicketがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterSkillPracticeTicketがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket> GetMasterSkillPracticeTicketMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket> skillPracticeTickets = cachedMaster.skillPracticeTickets;
			if (skillPracticeTickets == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterSkillPracticeTicket>がnullです");
			}
			return skillPracticeTickets;
		}

		public MasterLevel GetMasterLevel(string levelType, int level)
		{
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> levels = cachedMaster.levels;
			if (levels != null)
			{
				if (levels.Values == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLevelがnullです");
					return null;
				}
				if (!cachedMaster.levels.ContainsKey(levelType))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLevelがnullです");
					return null;
				}
				if (!cachedMaster.levels[levelType].ContainsKey(level))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLevelがnullです");
					return null;
				}
				return cachedMaster.levels[levelType][level];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLevelがnullです");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterLevel> GetMasterLevel(string levelType)
		{
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> levels = cachedMaster.levels;
			if (levels != null)
			{
				if (levels.Values == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterLevel>がnullです");
					return null;
				}
				if (!cachedMaster.levels.ContainsKey(levelType))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterLevel>がnullです");
					return null;
				}
				return cachedMaster.levels[levelType].Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterLevel>がnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> GetMasterLevelMap()
		{
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> levels = cachedMaster.levels;
			if (levels == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<int, MasterLevel>>がnullです");
			}
			return levels;
		}

		public MasterUnitProfile GetMasterUnitProfile(string unit)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile> unitProfiles = cachedMaster.unitProfiles;
			if (unitProfiles != null)
			{
				if (unitProfiles.Values == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterUnitProfileがnullです");
					return null;
				}
				if (!cachedMaster.unitProfiles.ContainsKey(unit))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterUnitProfileがnullです");
					return null;
				}
				return cachedMaster.unitProfiles[unit];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterUnitProfileがnullです");
			return null;
		}

		public MasterUnitProfile GetMasterUnitProfile(UnitType unitType)
		{
			return GetMasterUnitProfile(unitType.ToString());
		}

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile> GetMasterUnitProfileMap()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile> unitProfiles = cachedMaster.unitProfiles;
			if (unitProfiles == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<string, MasterUnitProfile>がnullです");
			}
			return unitProfiles;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage> GetMasterLiveStageMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage> liveStages = cachedMaster.liveStages;
			if (liveStages == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterLiveStage>がnullです");
			}
			return liveStages;
		}

		public MasterLiveStage GetMasterLiveStage(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage> liveStages = cachedMaster.liveStages;
			string formatMessage;
			if (liveStages != null)
			{
				if (liveStages.ContainsKey(id))
				{
					return cachedMaster.liveStages[id];
				}
				formatMessage = $"MasterLiveStageがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterLiveStageがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterTopic GetMasterTopic(int topicId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic> topics = cachedMaster.topics;
			if (topics != null && topics.ContainsKey(topicId))
			{
				return cachedMaster.topics[topicId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterTopicがnullです topicId: {topicId}");
			return null;
		}

		public MasterTopic GetMasterMusicDifficultyReleaseTopic(int musicDifficultyId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic> topics = cachedMaster.topics;
			if (topics != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>.Enumerator enumerator = topics.GetEnumerator();
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							flag = enumerator.Current.Value.topicType == "music_difficulty";
							goto IL_00cc;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00cc:
					if (!flag || enumerator.Current.Value.topicTypeId != musicDifficultyId)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>.Enumerator)enumerator).Dispose();
					return enumerator.Current.Value;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterTopicがnullです musicDifficultyId: {musicDifficultyId}");
			return null;
		}

		public MasterRuleSlide GetMasterRuleSlide(int slideId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide> ruleSlides = cachedMaster.ruleSlides;
			if (ruleSlides != null && ruleSlides.ContainsKey(slideId))
			{
				return cachedMaster.ruleSlides[slideId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterRuleSlideがnullです slideId: {slideId}");
			return null;
		}

		public MasterRuleSlide GetMasterRuleSlideByType(string type)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide> ruleSlides = cachedMaster.ruleSlides;
			if (ruleSlides != null)
			{
				return ruleSlides.Values.FirstOrDefault((MasterRuleSlide x) => x.ruleSlideType == type);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterRuleSlideがnullです");
			return null;
		}

		public MasterMultiLiveLobby GetMasterMultiLiveLobby(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMultiLiveLobby> multiLiveLobbies = cachedMaster.multiLiveLobbies;
			string formatMessage;
			if (multiLiveLobbies != null)
			{
				if (multiLiveLobbies.ContainsKey(id))
				{
					return cachedMaster.multiLiveLobbies[id];
				}
				formatMessage = $"MasterMultiLiveLobbyがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterMultiLiveLobbyがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMultiLiveLobby> GetMasterMultiLiveLobbyMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMultiLiveLobby> multiLiveLobbies = cachedMaster.multiLiveLobbies;
			if (multiLiveLobbies == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterMultiLiveLobby>がnullです");
			}
			return multiLiveLobbies;
		}

		public MasterMasterLesson[] GetMasterMasterLesson()
		{
			MasterMasterLesson[] masterLessons = cachedMaster.masterLessons;
			if (masterLessons == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMasterLesson[]がnullです");
			}
			return masterLessons;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson> GetMasterMasterLessonsOf(CardRarityType rarity)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>> masterLessonTableByRarity = cachedMaster.masterLessonTableByRarity;
			if (masterLessonTableByRarity != null)
			{
				if (!masterLessonTableByRarity.TryGetValue(rarity, out var value))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"レアリティ: {rarity}に対応する特訓情報がありません");
				}
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMasterLessonがありません");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward> GetMasterMasterLessonReward(int cardId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>> masterLessonRewards = cachedMaster.masterLessonRewards;
			if (masterLessonRewards != null && masterLessonRewards.ContainsKey(cardId))
			{
				return cachedMaster.masterLessonRewards[cardId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterMasterLessonReward>がnullです cardId: {cardId}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost> GetMasterCardSkillCostMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost> cardSkillCosts = cachedMaster.cardSkillCosts;
			if (cardSkillCosts == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterCardSkillCost>がnullです");
			}
			return cardSkillCosts;
		}

		public MasterCardExchangeResource[] GetMasterCardExchangeResources()
		{
			MasterCardExchangeResource[] cardExchangeResources = cachedMaster.cardExchangeResources;
			if (cardExchangeResources == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterCardExchangeResource[]がnullです");
			}
			return cardExchangeResources;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange> GetMasterMaterialExchangeMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange> materialExchanges = cachedMaster.materialExchanges;
			if (materialExchanges == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterMaterialExchange>がnullです");
			}
			return materialExchanges;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchange> GetMasterMaterialExchangeList()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange> materialExchanges = cachedMaster.materialExchanges;
			if (materialExchanges != null)
			{
				return materialExchanges.Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterMaterialExchange>がnullです");
			return null;
		}

		public global::Sekai.ApiData.MasterMaterialExchange GetMasterMaterialExchange(int materialExchangeCostResourceId)
		{
			return cachedMaster.materialExchanges.Values.FirstOrDefault((global::Sekai.ApiData.MasterMaterialExchange materialExchange) => materialExchange.costs.Any((global::Sekai.ApiData.MasterMaterialExchangeCost cost) => cost.resourceId == materialExchangeCostResourceId));
		}

		public MasterMaterialExchangeSummary GetMasterMaterialExchangeSummary(int summaryId)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> materialExchangeSummaries = cachedMaster.materialExchangeSummaries;
			if (materialExchangeSummaries != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>.Enumerator enumerator = materialExchangeSummaries.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00b3;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00b3:
					if (enumerator.Current.Id != summaryId)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMaterialExchangeSummaryがnullです summaryId: {summaryId}");
			return null;
		}

		public MasterMaterialExchangeSummary[] GetMasterMaterialExchangeSummaries(MasterMaterialExchangeSummary.Category category)
		{
			
			
			
		 return default; }

		public MasterMaterialExchangeSummary[] GetMasterMaterialExchangeSummaries(MasterMaterialExchangeSummary.Category[] categories)
		{
			return cachedMaster.materialExchangeSummaries?.Where((MasterMaterialExchangeSummary x) =>
			{
				long startAt = x.StartAt;
				long endAt = x.EndAt;
				if (endAt > 0L)
				{
					if (!TimeUtility.IsWithinCurrentTime(startAt, endAt))
					{
						return false;
					}
				}
				else if (!TimeUtility.IsPassedCurrentTime(startAt))
				{
					return false;
				}
				return categories.Contains(x.ExchangeCategoryType);
			})?.ToArray();
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterialExchangeSummary> GetMasterMaterialExchangeSummariesDict(MasterMaterialExchangeSummary.Category category)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterialExchangeSummary> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterialExchangeSummary>();
			MasterMaterialExchangeSummary[] masterMaterialExchangeSummaries = GetMasterMaterialExchangeSummaries(category);
			if (masterMaterialExchangeSummaries.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MasterMaterialExchangeSummary masterMaterialExchangeSummary = masterMaterialExchangeSummaries[(nint)num];
					dictionary.Add(masterMaterialExchangeSummary.Id, masterMaterialExchangeSummary);
					if (num2 + 1 >= masterMaterialExchangeSummaries.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> GetMasterMaterialExchangeSummaryAll()
		{
			return cachedMaster?.materialExchangeSummaries;
		}

		public global::Sekai.ApiData.MasterHomeExchangeButton[] GetMasterHomeExchangeButtonAll()
		{
			global::Sekai.ApiData.MasterHomeExchangeButton[] array = cachedMaster?.homeExchangeButtons;
			if (array == null)
			{
				global::CP.LogUtility.LogError("MasterHomeExchangeButtonがnullです");
				array = null;
			}
			return array;
		}

		public MasterJewelBehavior GetMasterJewelBehavior(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior> jewelBehaviors = cachedMaster.jewelBehaviors;
			if (jewelBehaviors != null && jewelBehaviors.ContainsKey(id))
			{
				return cachedMaster.jewelBehaviors[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterJewelBehaviorがnullです id: {id}");
			return null;
		}

		public MasterJewelBehavior GetMasterJewelBehavior(string type)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior> jewelBehaviors = cachedMaster.jewelBehaviors;
			if (jewelBehaviors != null)
			{
				return jewelBehaviors.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterJewelBehavior> x) => x.Value.jewelBehaviorType == type).Value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterJewelBehaviorがnullです");
			return null;
		}

		public MasterBoostItem[] GetMasterBoostItems()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostItem> boostItems = cachedMaster.boostItems;
			if (boostItems != null)
			{
				return boostItems.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterBoostItem[]がnullです");
			return null;
		}

		public global::Sekai.ApiData.MasterGoogleAchievement[] GetMasterGoogleAchievements()
		{
			return cachedMaster.googleAchievements;
		}

		public MasterBoostItem GetMasterBoostItem(int id)
		{
			return cachedMaster.boostItems[id];
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp> GetMasterStampMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp> stamps = cachedMaster.stamps;
			if (stamps == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterStamp>がnullです");
			}
			return stamps;
		}

		public MasterStamp GetMasterStamp(int id)
		{
			return cachedMaster.stamps[id];
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterStamp> GetMasterStampCheerfulCarnival()
		{
			if (cachedMaster.stamps != null)
			{
				string type = MasterStampModel.Type.cheerful_carnival_message.ToString();
				return cachedMaster.stamps.Values.Where((MasterStamp x) => x.stampType == type).ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterStamp>がnullです");
			return null;
		}

		public MasterCharacterRank GetMasterCharacterRank(int id)
		{
			return cachedMaster.characterRanks[id];
		}

		public MasterCharacterRank GetMasterCharacterRank(int charaId, int rank)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll.characterRanks != null)
			{
				if (!cachedMaserDataAll.characterRankTableByCharacterId.TryGetValue(charaId, out var value))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"キャラID: {charaId}に対応するキャラクターランク情報がありません");
				}
				global::System.Predicate<global::Sekai.MasterCharacterRank> match = (MasterCharacterRank x) => x.characterRank == rank;
				return value.Find(match);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCharacterRankがnullです charaId: {charaId}");
			return null;
		}

		public MasterCharacterRank[] GetMasterCharacterRanks()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank> characterRanks = cachedMaster.characterRanks;
			if (characterRanks != null)
			{
				return characterRanks.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterCharacterRank[]がnullです");
			return null;
		}

		

		public MasterNormalMission GetMasterNormalMission(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission> normalMissions = cachedMaster.normalMissions;
			if (normalMissions != null && normalMissions.ContainsKey(id))
			{
				return cachedMaster.normalMissions[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterNormalMissionがnullです id: {id}");
			return null;
		}

		public MasterBeginnerMission GetMasterBeginnerMission(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission> beginnerMissions = cachedMaster.beginnerMissions;
			if (beginnerMissions != null && beginnerMissions.ContainsKey(id))
			{
				return cachedMaster.beginnerMissions[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterBeginnerMissionがnullです id: {id}");
			return null;
		}

		public MasterBeginnerMissionV2 GetMasterBeginnerMissionV2(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMissionV2> beginnerMissionV2s = cachedMaster.beginnerMissionV2s;
			if (beginnerMissionV2s != null && beginnerMissionV2s.ContainsKey(id))
			{
				return cachedMaster.beginnerMissionV2s[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterBeginnerMissionV2がnullです id: {id}");
			return null;
		}

		public MasterHonorMission GetMasterHonorMission(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorMission> honorMissions = cachedMaster.honorMissions;
			if (honorMissions != null && honorMissions.ContainsKey(id))
			{
				return cachedMaster.honorMissions[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterHonorMissionがnullです id: {id}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission> GetMasterNormalMissions()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission> normalMissions = cachedMaster.normalMissions;
			if (normalMissions == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterNormalMission>がnullです");
			}
			return normalMissions;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission> GetMasterBeginnerMissions()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission> beginnerMissions = cachedMaster.beginnerMissions;
			if (beginnerMissions == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterBeginnerMission>がnullです");
			}
			return beginnerMissions;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMissionV2> GetMasterBeginnerMissionV2s()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMissionV2> beginnerMissionV2s = cachedMaster.beginnerMissionV2s;
			if (beginnerMissionV2s == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterBeginnerMissionV2>がnullです");
			}
			return beginnerMissionV2s;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorMission> GetMasterHonorMissions()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorMission> honorMissions = cachedMaster.honorMissions;
			if (honorMissions == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterHonorMission>がnullです");
			}
			return honorMissions;
		}

		

		public MasterEventMission[] GetMasterEventMissions()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMission> eventMissions = cachedMaster.eventMissions;
			if (eventMissions != null)
			{
				return eventMissions.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventMission[]がnullです");
			return null;
		}

		public MasterEventMission[] GetMasterEventMissionsByEventId(int eventId)
		{
			int eventId2 = eventId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMission> eventMissions = cachedMaster.eventMissions;
			if (eventMissions != null)
			{
				return eventMissions.Values.Where((MasterEventMission master) => master.eventId == eventId2).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventMission[]がnullです eventId: {eventId}");
			return null;
		}

		public MasterEventMission GetMasterEventMission(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMission> eventMissions = cachedMaster.eventMissions;
			if (eventMissions != null)
			{
				return eventMissions[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventMissionがnullです id: {id}");
			return null;
		}

		public MasterEventMissionSelectableReward GetMasterEventMissionSelectableReward(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMissionSelectableReward> eventMissionSelectableRewards = cachedMaster.EventMissionSelectableRewards;
			if (eventMissionSelectableRewards != null && eventMissionSelectableRewards.ContainsKey(id))
			{
				return cachedMaster.EventMissionSelectableRewards[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventMissionSelectableRewardがnullです id: {id}");
			return null;
		}

		public MasterEventMissionSelectableReward[] GetMasterEventMissionSelectableRewards(int groupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMissionSelectableReward> eventMissionSelectableRewards = cachedMaster.EventMissionSelectableRewards;
			if (eventMissionSelectableRewards != null)
			{
				return eventMissionSelectableRewards.Values.Where((MasterEventMissionSelectableReward x) => x.GroupId == groupId).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventMissionSelectableRewardがnullです");
			return null;
		}

		public MasterLiveMission[] GetMasterLiveMissionsFromPeriodId(int periodId)
		{
			int periodId2 = periodId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMission> liveMissions = cachedMaster.liveMissions;
			if (liveMissions != null)
			{
				return liveMissions.Values.Where((MasterLiveMission x) => x.liveMissionPeriodId == periodId2).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterLiveMission[]がnullです periodId: {periodId}");
			return null;
		}

		public MasterLiveMissionPeriod GetMasterLiveMissionPeriods(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPeriod> liveMissionPeriods = cachedMaster.liveMissionPeriods;
			if (liveMissionPeriods != null && liveMissionPeriods.ContainsKey(id))
			{
				return cachedMaster.liveMissionPeriods[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterLiveMissionPeriodがnullです id: {id}");
			return null;
		}

		public MasterLiveMissionPeriod GetMasterLiveMissionPeriodNow()
		{
			return GetMasterLiveMissionPeriod(TimeUtility.GetCurrentTimestamp());
		}

		public MasterLiveMissionPeriod GetMasterLiveMissionPeriod(long pointAt)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPeriod> liveMissionPeriods = cachedMaster.liveMissionPeriods;
			if (liveMissionPeriods != null)
			{
				foreach (MasterLiveMissionPeriod value in liveMissionPeriods.Values)
				{
					if (value.startAt <= pointAt && value.endAt > pointAt)
					{
						return value;
					}
				}
				return null;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLiveMissionPeriodがnullです");
			return null;
		}

		public MasterLiveMission GetNextLiveMission(int periodId, int progress, MasterLiveMissionModel.LiveMissionType targetType)
		{
			MasterLiveMission[] masterLiveMissionsFromPeriodId = GetMasterLiveMissionsFromPeriodId(periodId);
			string targetTypeString = targetType.ToString();
			MasterLiveMission[] missions = (from data in masterLiveMissionsFromPeriodId
				where data.liveMissionType == targetTypeString
				orderby data.requirement
				select data).ToArray();
			return missions.FirstOrDefault((MasterLiveMission master) => progress < master.requirement || missions.Last() == master);
		}

		public MasterLiveMission GetPrevLiveMission(int periodId, int progress, MasterLiveMissionModel.LiveMissionType missionType)
		{
			MasterLiveMission[] masterLiveMissionsFromPeriodId = GetMasterLiveMissionsFromPeriodId(periodId);
			string missionTypeString = missionType.ToString();
			global::System.Collections.Generic.List<global::Sekai.MasterLiveMission> missions = (from data in masterLiveMissionsFromPeriodId
				where data.liveMissionType == missionTypeString
				orderby data.requirement
				select data).ToList();
			MasterLiveMission item = missions.FirstOrDefault((MasterLiveMission master) => progress < master.requirement || missions.Last() == master);
			int num = missions.IndexOf(item);
			if (num + -1 >= 0)
			{
				return missions.ElementAt(num + -1);
			}
			return null;
		}

		public MasterPenlight GetMasterPenlight(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight> penlights = cachedMaster.penlights;
			string formatMessage;
			if (penlights != null)
			{
				if (penlights.Values == null)
				{
					formatMessage = $"MasterPenlightがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.penlights.ContainsKey(id))
					{
						return cachedMaster.penlights[id];
					}
					formatMessage = $"MasterPenlightがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterPenlightがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight> GetMasterPenlightMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight> penlights = cachedMaster.penlights;
			if (penlights == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterPenlight>がnullです");
			}
			return penlights;
		}

		public MasterPenlightColor GetMasterPenlightColor(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> penlightColors = cachedMaster.penlightColors;
			string formatMessage;
			if (penlightColors != null)
			{
				if (penlightColors.Values == null)
				{
					formatMessage = $"MasterPenlightColorがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.penlightColors.ContainsKey(id))
					{
						return cachedMaster.penlightColors[id];
					}
					formatMessage = $"MasterPenlightColorがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterPenlightColorがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::Sekai.ApiData.MasterSubGameCharacterPenlightColor GetSubGameCharacterPenlightColor(int id)
		{
			global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] subGameCharacterPenlightColors = cachedMaster.subGameCharacterPenlightColors;
			if (subGameCharacterPenlightColors != null)
			{
				return subGameCharacterPenlightColors.FirstOrDefault((global::Sekai.ApiData.MasterSubGameCharacterPenlightColor color) => color.id == id);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterSubGameCharacterPenlightColorsがnullです");
			return null;
		}

		public global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] GetSubGameCharacterPenlightColors()
		{
			global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] subGameCharacterPenlightColors = cachedMaster.subGameCharacterPenlightColors;
			if (subGameCharacterPenlightColors == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterSubGameCharacterPenlightColorがnullです");
			}
			return subGameCharacterPenlightColors;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> GetMasterPenlightColorMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> penlightColors = cachedMaster.penlightColors;
			if (penlightColors == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterPenlightColor>がnullです");
			}
			return penlightColors;
		}

		public global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] GetMasterSubGameCharacterPenlightColors()
		{
			global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] subGameCharacterPenlightColors = cachedMaster.subGameCharacterPenlightColors;
			if (subGameCharacterPenlightColors == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterSubGameCharacterPenlightColorがnullです");
			}
			return subGameCharacterPenlightColors;
		}

		public MasterPenlightColor GetRandomMasterPenlightColor(UnitType unitType = UnitType.any)
		{
			UnitType unitType2 = unitType;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> penlightColors = cachedMaster.penlightColors;
			if (penlightColors != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor>.ValueCollection values = penlightColors.Values;
				global::System.Collections.Generic.List<global::Sekai.MasterPenlightColor> list = ((unitType != UnitType.any) ? values.Where((MasterPenlightColor x) => x.UnitType == unitType2) : values).ToList();
				int count = list.Count;
				if (count == 0)
				{
					return null;
				}
				return list[UnityEngine.Random.Range(0, count)];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPenlightColorがnullです");
			return null;
		}

		public MasterMusicVocal GetMasterMusicVocal(int vocalId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal> musicVocals = cachedMaster.musicVocals;
			if (musicVocals != null && musicVocals.ContainsKey(vocalId))
			{
				return cachedMaster.musicVocals[vocalId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMusicVocalがnullです vocalId: {vocalId}");
			return null;
		}

		public MasterMusicVocal[] GetMasterMusicVocalAll()
		{
			return cachedMaster?.musicVocals?.Values.ToArray();
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicVocal> GetSpecialSeasonMusicVocals(MasterSpecialSeason specialSeason)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal> list = ((specialSeason != null) ? global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocalAll()?.Where((MasterMusicVocal x) =>
			{
				MasterSpecialSeason masterSpecialSeason = specialSeason;
				return x.specialSeasonId == masterSpecialSeason.id;
			}).ToList() : null);
			if (list == null)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
			}
			return list;
		}

		public MasterMaterialAutoExchangeMusicVocals[] GetMasterMaterialAutoExchangeMusicVocals(int materialId)
		{
			if (cachedMaster.materialAutoExchangeMusicVocals.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMaterialAutoExchangeMusicVocalsがnullです materialId: {materialId}");
				return global::System.Array.Empty<MasterMaterialAutoExchangeMusicVocals>();
			}
			return cachedMaster.materialAutoExchangeMusicVocals.Where((MasterMaterialAutoExchangeMusicVocals master) => master.materialId == materialId).ToArray();
		}

		public MasterResourceBox GetMasterResourceBox(string purpose, int id)
		{
			MasterResourceBox masterResourceBox;
			if (cachedMaster.ResourceBoxData.resourceBoxes != null)
			{
				if (cachedMaster.ResourceBoxData.resourceBoxes.ContainsKey(purpose))
				{
					if (cachedMaster.ResourceBoxData.resourceBoxes[purpose].ContainsKey(id))
					{
						masterResourceBox = cachedMaster.ResourceBoxData.resourceBoxes[purpose][id];
						if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != SceneManager.Scene.Mysekai)
						{
							ResourceBoxDetail[] details = masterResourceBox.details;
							if (details.Length < 1)
							{
								return masterResourceBox;
							}
							long num = 0L;
							int num2 = 0;
							while (true)
							{
								details[(nint)num].CostumeSetup();
								if (num2 + 1 >= details.Length)
								{
									break;
								}
								num = (uint)(num2 + 1);
								num2++;
							}
						}
					}
					else
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterResourceBoxがnullです id: {id} purpose: {purpose}");
						masterResourceBox = null;
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterResourceBoxがnullです id: {id} purpose: {purpose}");
					masterResourceBox = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterResourceBoxがnullです id: {id} purpose: {purpose}");
				masterResourceBox = null;
			}
			return masterResourceBox;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox> GetMasterResourceBoxes(string purpose)
		{
			if (cachedMaster.ResourceBoxData.resourceBoxes != null)
			{
				if (!cachedMaster.ResourceBoxData.resourceBoxes.ContainsKey(purpose))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterResourceBox>がnullです purpose: " + purpose);
					return null;
				}
				return cachedMaster.ResourceBoxData.resourceBoxes[purpose];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterResourceBox>がnullです purpose: " + purpose);
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D> GetMasterSystemLive2D(int characterId, UnitType unitType)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair = default;
			keyValuePair = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(characterId, unitType);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>> systemLive2ds = cachedMaster.systemLive2ds;
			if (systemLive2ds != null && systemLive2ds.ContainsKey(keyValuePair))
			{
				return cachedMaster.systemLive2ds[keyValuePair];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterSystemLive2D>がnullです characterId: {characterId}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSystemLive2D> GetAllSystemLive2Ds()
		{
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>> systemLive2ds = cachedMaster.systemLive2ds;
			if (systemLive2ds != null)
			{
				return systemLive2ds.Values.SelectMany((global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D> systemLive2Ds) => systemLive2Ds.ToDictionary((MasterSystemLive2D master) => master.id, (MasterSystemLive2D master) => master)).ToDictionary((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSystemLive2D> systemLive2DMap) => systemLive2DMap.Key, (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSystemLive2D> systemLive2DMap) => systemLive2DMap.Value);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "systemLive2dsがnullです");
			return null;
		}

		public MasterAreaPlaylist GetMasterAreaPlaylist(int playlistId)
		{
			return cachedMaster.areaPlaylists[playlistId];
		}

		public MasterAreaPlaylist GetMasterAreaPlaylistByAreaId(int areaId)
		{
			int areaId2 = areaId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist> areaPlaylists = cachedMaster.areaPlaylists;
			if (areaPlaylists != null)
			{
				return areaPlaylists.Values.FirstOrDefault((MasterAreaPlaylist x) => x.areaId == areaId2);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAreaPlaylistがnullです areaId: {areaId}");
			return null;
		}

		public MasterAreaPlaylist[] GetMasterAreaPlaylists()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist> areaPlaylists = cachedMaster.areaPlaylists;
			if (areaPlaylists != null)
			{
				return areaPlaylists.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterAreaPlaylist[]がnullです");
			return null;
		}

		public MasterTip[] GetMaterTips()
		{
			MasterTip[] tips = cachedMaster.tips;
			if (tips == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterTip[]がnullです");
			}
			return tips;
		}

		public MasterTip[] GetMaterTips(MasterTip.ViewType type)
		{
			MasterTip[] tips = cachedMaster.tips;
			if (tips != null)
			{
				return tips.Where((MasterTip x) => x.GetViewType() == type)?.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterTip[]がnullです");
			return null;
		}

		public MasterTip[] GetMaterTips(MasterTip.ViewType type, int currentRank)
		{
			MasterTip[] tips = cachedMaster.tips;
			if (tips != null)
			{
				return tips.Where((MasterTip x) =>
				{
					if (x.GetViewType() == type)
					{
						int fromUserRank = x.fromUserRank;
						int num = currentRank;
						if (fromUserRank > num)
						{
							return false;
						}
						return num <= x.toUserRank;
					}
					return false;
				})?.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterTip[]がnullです");
			return null;
		}

		public MasterGachaCeilItem GetMasterGachaCeilItem(int gachaCeilItemId)
		{
			if (gachaCeilItemId != 0)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilItem> gachaCeilItems = cachedMaster.gachaCeilItems;
				if (gachaCeilItems != null && gachaCeilItems.ContainsKey(gachaCeilItemId))
				{
					return cachedMaster.gachaCeilItems[gachaCeilItemId];
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGachaCeilItemがnullです gachaCeilItemId: {gachaCeilItemId}");
			}
			return null;
		}

		public MasterGachaCeilItem[] GetMasterGachaCeilItemAll()
		{
			return cachedMaster?.gachaCeilItems?.Values.ToArray();
		}

		public MasterGachaCeilExchangeSummary GetMasterGachaCeilExchangeSummary(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary> gachaCeilExchangeSummaries = cachedMaster.gachaCeilExchangeSummaries;
			if (gachaCeilExchangeSummaries != null && gachaCeilExchangeSummaries.ContainsKey(id))
			{
				return cachedMaster.gachaCeilExchangeSummaries[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGachaCeilExchangeSummaryがnullです id: {id}");
			return null;
		}

		public MasterGachaCeilExchangeSummary GetMasterGachaCeilExchangeSummaryByGachaCeilExchangeId(int gachaCeilItemId)
		{
			int gachaCeilItemId2 = gachaCeilItemId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary> gachaCeilExchangeSummaries = cachedMaster.gachaCeilExchangeSummaries;
			if (gachaCeilExchangeSummaries != null)
			{
				return gachaCeilExchangeSummaries.Values.FirstOrDefault((MasterGachaCeilExchangeSummary x) => x.gachaCeilItemId == gachaCeilItemId2);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGachaCeilExchangeSummaryがnullです gachaCeilItemId: {gachaCeilItemId}");
			return null;
		}

		public MasterCharacterProfile GetMasterCharacterProfile(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile> characterProfiles = cachedMaster.characterProfiles;
			if (characterProfiles != null && characterProfiles.ContainsKey(characterId))
			{
				return cachedMaster.characterProfiles[characterId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCharacterProfileがnullです characterId: {characterId}");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCharacterProfile> GetMasterCharacterProfileList()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile> characterProfiles = cachedMaster.characterProfiles;
			if (characterProfiles != null)
			{
				return characterProfiles.Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterCharacterProfile>がnullです");
			return null;
		}

		public MasterHonor GetMasterHonor(int honorId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> honors = cachedMaster.honors;
			if (honors != null && honors.ContainsKey(honorId))
			{
				return cachedMaster.honors[honorId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterHonorがnullです honorId: {honorId}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> GetMasterHonorMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> honors = cachedMaster.honors;
			if (honors == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterHonor>がnullです");
			}
			return honors;
		}

		public MasterHonorGroup GetMasterHonorGroup(int honorGroupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup> honorGroups = cachedMaster.honorGroups;
			if (honorGroups != null && honorGroups.ContainsKey(honorGroupId))
			{
				return cachedMaster.honorGroups[honorGroupId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterHonorGroupがnullです honorGroupId: {honorGroupId}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup> GetMasterHonorGroupAll()
		{
			return cachedMaster.honorGroups;
		}

		public MasterBondsHonorWord GetMasterBondsHonorWord(int bondsHonorWordId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord> bondsHonorWords = cachedMaster.bondsHonorWords;
			if (bondsHonorWords != null && bondsHonorWords.TryGetValue(bondsHonorWordId, out var value))
			{
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterBondsHonorWordがnullです bondsHonorWordId: {bondsHonorWordId}");
			return null;
		}

		public global::Sekai.ApiData.MasterHonorBackground GetMasterHonorBackground(int honorBackgroundId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground> honorBackgrounds = cachedMaster.honorBackgrounds;
			if (honorBackgrounds != null && honorBackgrounds.TryGetValue(honorBackgroundId, out var value))
			{
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterHonorBackgroundがnullです honorBackgroundId: {honorBackgroundId}");
			return null;
		}

		public global::Sekai.ApiData.MasterHonorWord GetMasterHonorWord(int honorWordId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord> honorWords = cachedMaster.honorWords;
			if (honorWords != null && honorWords.TryGetValue(honorWordId, out var value))
			{
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterHonorWordがnullです honorWordId: {honorWordId}");
			return null;
		}

		public MasterBondsHonor GetMasterBondsHonor(int bondsHonorId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor> dictionary = cachedMaster.bondsHonors;
			if (dictionary != null && dictionary.TryGetValue(bondsHonorId, out var value))
			{
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterBondsHonorがnullです bondsHonorId: {bondsHonorId}");
			return null;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.MasterBondsHonor> GetMasterBondsHonors()
		{
			return cachedMaster.bondsHonors?.Values;
		}

		public MasterSpecialSeason[] GetMasterSpecialSeasons()
		{
			return cachedMaster.specialSeasons;
		}

		public MasterSpecialSeason GetMasterSpecialSeason(int specialSeasonId)
		{
			return cachedMaster.specialSeasons.FirstOrDefault((MasterSpecialSeason x) => x.id == specialSeasonId);
		}

		public MasterSpecialSeasonArea GetMasterSpecialSeasonArea(int areaId, int specialSeasonId, SpecialSeasonAreaUseType type)
		{
			if (cachedMaster.specialSeasonAreas.ContainsKey(areaId))
			{
				return cachedMaster.specialSeasonAreas[areaId].FirstOrDefault((MasterSpecialSeasonArea x) => x.specialSeasonId == specialSeasonId && x.Type == type);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterSpecialSeasonAreaがnullです areaId: {areaId}");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary> GetMasterGachaCeilExchangeSummaryMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary> gachaCeilExchangeSummaries = cachedMaster.gachaCeilExchangeSummaries;
			if (gachaCeilExchangeSummaries == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterGachaCeilExchangeSummary>がnullです");
			}
			return gachaCeilExchangeSummaries;
		}

		public MasterChallengeLive GetMasterChallengeLive(int challengeLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive> challengeLives = cachedMaster.challengeLives;
			string formatMessage;
			if (challengeLives != null)
			{
				if (challengeLives.ContainsKey(challengeLiveId))
				{
					return cachedMaster.challengeLives[challengeLiveId];
				}
				formatMessage = $"MasterChallengeLiveがnullです challengeLiveId: {challengeLiveId}";
			}
			else
			{
				formatMessage = $"MasterChallengeLiveがnullです challengeLiveId: {challengeLiveId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive> GetMasterChallengeLiveMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive> challengeLives = cachedMaster.challengeLives;
			if (challengeLives == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterChallengeLive>がnullです");
			}
			return challengeLives;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck> GetMasterChallengeLiveDecks(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>> challengeLiveDecks = cachedMaster.challengeLiveDecks;
			string formatMessage;
			if (challengeLiveDecks != null)
			{
				if (challengeLiveDecks.ContainsKey(characterId))
				{
					return cachedMaster.challengeLiveDecks[characterId];
				}
				formatMessage = $"System.Collections.Generic.List<MasterChallengeLiveDeck>がnullです characterId: {characterId}";
			}
			else
			{
				formatMessage = $"System.Collections.Generic.List<MasterChallengeLiveDeck>がnullです characterId: {characterId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.List<int> GetMasterChallengeLiveSlotReleaseLevels(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>> challengeLiveDecks = cachedMaster.challengeLiveDecks;
			global::System.Collections.Generic.List<int> list;
			if (challengeLiveDecks != null && challengeLiveDecks.ContainsKey(characterId))
			{
				list = new global::System.Collections.Generic.List<int>();
				foreach (MasterChallengeLiveDeck item in cachedMaster.challengeLiveDecks[characterId])
				{
					list.Add(GetMasterReleaseCondition(item.releaseConditionId).releaseConditionTypeLevel);
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<int>がnullです characterId: {characterId}");
				list = null;
			}
			return list;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage> GetMasterChallengeLiveStages(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>> challengeLiveDecks = cachedMaster.challengeLiveDecks;
			string formatMessage;
			if (challengeLiveDecks != null)
			{
				if (challengeLiveDecks.ContainsKey(characterId))
				{
					return cachedMaster.challengeLiveStages[characterId];
				}
				formatMessage = $"System.Collections.Generic.List<MasterChallengeLiveStage>がnullです characterId: {characterId}";
			}
			else
			{
				formatMessage = $"System.Collections.Generic.List<MasterChallengeLiveStage>がnullです characterId: {characterId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterChallengeLiveStage GetMasterChallengeLiveStage(int characterId, int rank)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>> challengeLiveStages = cachedMaster.challengeLiveStages;
			string formatMessage;
			if (challengeLiveStages != null)
			{
				if (challengeLiveStages.ContainsKey(characterId))
				{
					return cachedMaster.challengeLiveStages[characterId].Where((MasterChallengeLiveStage x) => x.rank == rank).FirstOrDefault();
				}
				formatMessage = $"MasterChallengeLiveStageがnullです characterId: {characterId}";
			}
			else
			{
				formatMessage = $"MasterChallengeLiveStageがnullです characterId: {characterId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx> GetMasterChallengeLiveStageExs(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>> challengeLiveStageExs = cachedMaster.challengeLiveStageExs;
			string formatMessage;
			if (challengeLiveStageExs != null)
			{
				if (challengeLiveStageExs.ContainsKey(characterId))
				{
					return cachedMaster.challengeLiveStageExs[characterId];
				}
				formatMessage = $"System.Collections.Generic.List<MasterChallengeLiveStageEx>がnullです characterId: {characterId}";
			}
			else
			{
				formatMessage = $"System.Collections.Generic.List<MasterChallengeLiveStageEx>がnullです characterId: {characterId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterChallengeLiveStageEx GetMasterChallengeLiveStageEx(int characterId, int rank)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>> challengeLiveStageExs = cachedMaster.challengeLiveStageExs;
			string formatMessage;
			if (challengeLiveStageExs != null)
			{
				if (challengeLiveStageExs.ContainsKey(characterId))
				{
					return cachedMaster.challengeLiveStageExs[characterId].Where((MasterChallengeLiveStageEx x) =>
					{
						int num = rank;
						return num >= x.fromRank && num <= x.toRank;
					}).FirstOrDefault();
				}
				formatMessage = $"MasterChallengeLiveStageExがnullです characterId: {characterId}";
			}
			else
			{
				formatMessage = $"MasterChallengeLiveStageExがnullです characterId: {characterId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward> GetMasterChallengeLiveHighScoreRewards(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>> challengeLiveHighScoreRewards = cachedMaster.challengeLiveHighScoreRewards;
			string formatMessage;
			if (challengeLiveHighScoreRewards != null)
			{
				if (challengeLiveHighScoreRewards.ContainsKey(characterId))
				{
					return cachedMaster.challengeLiveHighScoreRewards[characterId];
				}
				formatMessage = $"System.Collections.Generic.List<MasterChallengeLiveHighScoreReward>がnullです characterId: {characterId}";
			}
			else
			{
				formatMessage = $"System.Collections.Generic.List<MasterChallengeLiveHighScoreReward>がnullです characterId: {characterId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveHighScoreReward> GetMasterChallengeLiveHighScoreRewardsMap(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>> challengeLiveHighScoreRewards = cachedMaster.challengeLiveHighScoreRewards;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveHighScoreReward> dictionary;
			if (challengeLiveHighScoreRewards != null && challengeLiveHighScoreRewards.ContainsKey(characterId))
			{
				global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward> list = cachedMaster.challengeLiveHighScoreRewards[characterId];
				dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveHighScoreReward>();
				foreach (MasterChallengeLiveHighScoreReward item in list)
				{
					dictionary.Add(item.id, item);
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.Dictionary<int, MasterChallengeLiveHighScoreReward>がnullです characterId: {characterId}");
				dictionary = null;
			}
			return dictionary;
		}

		public MasterChallengeLiveCharacter GetMasterChallengeLiveCharacter(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter> challengeLiveCharacters = cachedMaster.challengeLiveCharacters;
			string formatMessage;
			if (challengeLiveCharacters != null)
			{
				if (challengeLiveCharacters.ContainsKey(characterId))
				{
					return cachedMaster.challengeLiveCharacters[characterId];
				}
				formatMessage = $"MasterChallengeLiveCharacterがnullです characterId: {characterId}";
			}
			else
			{
				formatMessage = $"MasterChallengeLiveCharacterがnullです characterId: {characterId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter> GetMasterChallengeLiveCharacterMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter> challengeLiveCharacters = cachedMaster.challengeLiveCharacters;
			if (challengeLiveCharacters == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterChallengeLiveCharacter>がnullです");
			}
			return challengeLiveCharacters;
		}

		public MasterChallengeLivePlayDayRewardPeriod GetCurrentMasterChallengeLivePlayDayRewardPeriod(long current = 0L)
		{
			long current2 = current;
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll.challengeLivePlayDayRewardPeriods != null)
			{
				if (current == 0L)
				{
					current2 = TimeUtility.GetCurrentTimestamp();
					cachedMaserDataAll = cachedMaster;
				}
				return (from x in cachedMaserDataAll.challengeLivePlayDayRewardPeriods.Values.Where((MasterChallengeLivePlayDayRewardPeriod x) =>
					{
						long startAt = x.startAt;
						long num = current2;
						return startAt < num && num < x.endAt;
					})
					orderby x.priority
					select x).FirstOrDefault();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterChallengeLivePlayDayRewardPeriodがnullです");
			return null;
		}

		public MasterVirtualLive GetMasterVirtualLive(int id)
		{
			string formatMessage;
			{
				formatMessage = $"MasterVirtualLiveがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterVirtualLive GetMasterVirtualLiveByScheduleId(int scheduleId)
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterVirtualLiveがnullです scheduleId: {scheduleId}");
			return null;
		}

		public MasterVirtualLive GetMasterVirtualLiveByBeginnerScheduleId(int beginnerScheduleId)
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterVirtualLiveがnullです beginnerScheduleId: {beginnerScheduleId}");
			return null;
		}

		public MasterVirtualLiveSchedule GetMasterVirtualLiveSchedule(int id)
		{
			string formatMessage;
			{
				formatMessage = $"MasterVirtualLiveScheduleがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.MasterVirtualLiveSchedule> GetMasterVirtualLiveSchedules(int virtualLiveId)
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.IEnumerable<MasterVirtualLiveSchedule>がnullです virtualLiveId: {virtualLiveId}");
			return null;
		}

		public MasterVirtualLiveBeginnerSchedule GetMasterVirtualLiveBeginnerSchedule(int id)
		{
			string formatMessage;
			{
				formatMessage = $"MasterVirtualLiveBeginnerScheduleがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLive> GetMasterVirtualLiveMap()
		{
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterVirtualLive>がnullです");
			return null;
		}

		public MasterVirtualLiveCheerMessage[] GetMasterVirtualLiveCheerMessageAll()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage> virtualLiveCheerMessages = cachedMaster.virtualLiveCheerMessages;
			if (virtualLiveCheerMessages != null)
			{
				return virtualLiveCheerMessages.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterVirtualLiveCheerMessage[]がnullです");
			return null;
		}

		

		public MasterVirtualLiveCheerMessageDisplayLimit GetMasterVirtualLiveCheerMessageDisplayLimit(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit> virtualLiveCheerMessageDisplayLimits = cachedMaster.virtualLiveCheerMessageDisplayLimits;
			if (virtualLiveCheerMessageDisplayLimits != null && virtualLiveCheerMessageDisplayLimits.TryGetValue(id, out var value))
			{
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterVirtualLiveCheerMessageDisplayLimitがnullです id: {id}");
			return null;
		}

		public MasterAvatarCostume GetMasterAvatarCostume(int avatarCostumeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume> avatarCostumes = cachedMaster.avatarCostumes;
			string formatMessage;
			if (avatarCostumes != null)
			{
				if (avatarCostumes.ContainsKey(avatarCostumeId))
				{
					return cachedMaster.avatarCostumes[avatarCostumeId];
				}
				formatMessage = $"MasterAvatarCostumeがnullです avatarCostumeId: {avatarCostumeId}";
			}
			else
			{
				formatMessage = $"MasterAvatarCostumeがnullです avatarCostumeId: {avatarCostumeId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterAvatarCostume[] GetMasterAvatarCostumeAll()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume> avatarCostumes = cachedMaster.avatarCostumes;
			if (avatarCostumes != null)
			{
				return avatarCostumes.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterAvatarCostume[]がnullです");
			return null;
		}

		public MasterAvatarAccessory GetMasterAvatarAccessory(int avatarAccessoryId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory> avatarAccessories = cachedMaster.avatarAccessories;
			string formatMessage;
			if (avatarAccessories != null)
			{
				if (avatarAccessories.ContainsKey(avatarAccessoryId))
				{
					return cachedMaster.avatarAccessories[avatarAccessoryId];
				}
				formatMessage = $"MasterAvatarAccessoryがnullです avatarAccessoryId: {avatarAccessoryId}";
			}
			else
			{
				formatMessage = $"MasterAvatarAccessoryがnullです avatarAccessoryId: {avatarAccessoryId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterAvatarAccessory[] GetMasterAvatarAccessoryAll()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory> avatarAccessories = cachedMaster.avatarAccessories;
			if (avatarAccessories != null)
			{
				return avatarAccessories.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterAvatarAccessory[]がnullです");
			return null;
		}

		public MasterAvatarSkinColor GetMasterAvatarSkinColor(int avatarSkinColorId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor> avatarSkinColors = cachedMaster.avatarSkinColors;
			string formatMessage;
			if (avatarSkinColors != null)
			{
				if (avatarSkinColors.ContainsKey(avatarSkinColorId))
				{
					return cachedMaster.avatarSkinColors[avatarSkinColorId];
				}
				formatMessage = $"MasterAvatarSkinColorがnullです avatarSkinColorId: {avatarSkinColorId}";
			}
			else
			{
				formatMessage = $"MasterAvatarSkinColorがnullです avatarSkinColorId: {avatarSkinColorId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterAvatarSkinColor[] GetMasterAvatarSkinColorAll()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor> avatarSkinColors = cachedMaster.avatarSkinColors;
			if (avatarSkinColors != null)
			{
				return avatarSkinColors.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterAvatarSkinColor[]がnullです");
			return null;
		}

		public MasterAvatarCoordinate GetMasterAvatarCoordinate(int avatarCoordinateId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate> avatarCoordinates = cachedMaster.avatarCoordinates;
			string formatMessage;
			if (avatarCoordinates != null)
			{
				if (avatarCoordinates.ContainsKey(avatarCoordinateId))
				{
					return cachedMaster.avatarCoordinates[avatarCoordinateId];
				}
				formatMessage = $"MasterAvatarCoordinateがnullです avatarCoordinateId: {avatarCoordinateId}";
			}
			else
			{
				formatMessage = $"MasterAvatarCoordinateがnullです avatarCoordinateId: {avatarCoordinateId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterAvatarCoordinate[] GetMasterAvatarCoordinateAll()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate> avatarCoordinates = cachedMaster.avatarCoordinates;
			if (avatarCoordinates != null)
			{
				return avatarCoordinates.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterAvatarCoordinate[]がnullです");
			return null;
		}

		public MasterAvatarMotion GetMasterAvatarMotion(int avatarMotionId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion> avatarMotions = cachedMaster.avatarMotions;
			string formatMessage;
			if (avatarMotions != null)
			{
				if (avatarMotions.ContainsKey(avatarMotionId))
				{
					return cachedMaster.avatarMotions[avatarMotionId];
				}
				formatMessage = $"MasterAvatarMotionがnullです avatarMotionId: {avatarMotionId}";
			}
			else
			{
				formatMessage = $"MasterAvatarMotionがnullです avatarMotionId: {avatarMotionId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterAvatarMotion> GetMasterAvatarMotionList()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion> avatarMotions = cachedMaster.avatarMotions;
			if (avatarMotions != null)
			{
				return avatarMotions.Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterAvatarMotion>がnullです");
			return null;
		}

		public MasterVirtualShop GetMasterVirtualShop(int virtualShopId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop> virtualShops = cachedMaster.virtualShops;
			string formatMessage;
			if (virtualShops != null)
			{
				if (virtualShops.ContainsKey(virtualShopId))
				{
					return cachedMaster.virtualShops[virtualShopId];
				}
				formatMessage = $"MasterVirtualShopがnullです virtualShopId: {virtualShopId}";
			}
			else
			{
				formatMessage = $"MasterVirtualShopがnullです virtualShopId: {virtualShopId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MasterVirtualShop GetMasterVirtualShop(int virtualLiveId, MasterVirtualShop.VirtualShopType shopType)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop> virtualShops = cachedMaster.virtualShops;
			if (virtualShops != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>.ValueCollection.Enumerator enumerator = virtualShops.Values.GetEnumerator();
				while (true)
				{
					MasterVirtualShop.VirtualShopType shopType2;
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current.virtualLiveId != virtualLiveId)
							{
								continue;
							}
							shopType2 = enumerator.Current.ShopType;
							goto IL_00ea;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00ea:
					if (shopType2 != shopType)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>.ValueCollection.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterVirtualShopがnullです virtualLiveId: {virtualLiveId}");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterVirtualShop> GetMasterVirtualShopList()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop> virtualShops = cachedMaster.virtualShops;
			if (virtualShops != null)
			{
				return virtualShops.Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterVirtualShop>がnullです");
			return null;
		}

		public MasterVirtualShopItem GetMasterVirtualShopItem(int virtualShopItemId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShopItem> virtualShopItems = cachedMaster.virtualShopItems;
			string formatMessage;
			if (virtualShopItems != null)
			{
				if (virtualShopItems.ContainsKey(virtualShopItemId))
				{
					return cachedMaster.virtualShopItems[virtualShopItemId];
				}
				formatMessage = $"MasterVirtualShopItemがnullです virtualShopItemId: {virtualShopItemId}";
			}
			else
			{
				formatMessage = $"MasterVirtualShopItemがnullです virtualShopItemId: {virtualShopItemId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterVirtualShopItem> GetMasterVirtualShopItems(int virtualShopId)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterVirtualShopItem> list;
			if (cachedMaster.virtualShopItems != null)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.MasterVirtualShopItem>();
				foreach (MasterVirtualShopItem value in cachedMaster.virtualShopItems.Values)
				{
					if (value.virtualShopId == virtualShopId)
					{
						list.Add(value);
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterVirtualShopItem>がnullです virtualShopId: {virtualShopId}");
				list = null;
			}
			return list;
		}

		public MasterVirtualItem GetMasterVirtualItem(int virtualItemId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem> virtualItems = cachedMaster.virtualItems;
			string formatMessage;
			if (virtualItems != null)
			{
				if (virtualItems.ContainsKey(virtualItemId))
				{
					return cachedMaster.virtualItems[virtualItemId];
				}
				formatMessage = $"MasterVirtualItemがnullです virtualItemId: {virtualItemId}";
			}
			else
			{
				formatMessage = $"MasterVirtualItemがnullです virtualItemId: {virtualItemId}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterVirtualItem> GetMasterVirtualItemList()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem> virtualItems = cachedMaster.virtualItems;
			if (virtualItems != null)
			{
				return virtualItems.Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterVirtualItem>がnullです");
			return null;
		}

		public MasterGameCharacterUnit GetMasterGameCharacterUnit(int id, UnitType type)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>> gameCharacterUnits = cachedMaster.gameCharacterUnits;
			if (gameCharacterUnits != null && gameCharacterUnits.TryGetValue(id, out var value) && value.TryGetValue(type, out var value2))
			{
				return value2;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGameCharacterUnitがnullです id: {id} type: {type}");
			return null;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.MasterGameCharacterUnit> GetAllMasterGameCharacterUnit()
		{
			return cachedMaster.gameCharacterUnits?.Values.SelectMany((global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit> x) => x.Values);
		}

		public MasterGameCharacterUnit GetMasterGameCharacterUnit(int gameCharacterUnitId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit> gameCharacterUnitById = cachedMaster.gameCharacterUnitById;
			if (gameCharacterUnitById != null && gameCharacterUnitById.TryGetValue(gameCharacterUnitId, out var value))
			{
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterGameCharacterUnitがnullです gameCharacterUnitId: {gameCharacterUnitId}");
			return null;
		}

		public int GameCharacterUnitId2GameCharacterId(int gameCharacterUnitId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				if (!cachedMaserDataAll.gameCharacterUnitsCorrespondenceTableForGameCharacterId.TryGetValue(gameCharacterUnitId, out var value))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"GameCharacterUnitId: {gameCharacterUnitId}に対応するGameCharacterIdが存在しません");
				}
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "マスターデータが存在しません");
			return 0;
		}

		public UnitType GameCharacterUnitId2UnitType(int gameCharacterUnitId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				if (!cachedMaserDataAll.gameCharacterUnitsCorrespondenceTableForUnitType.TryGetValue(gameCharacterUnitId, out var value))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"GameCharacterUnitId: {gameCharacterUnitId}に対応するGameCharacterIdが存在しません");
				}
				return value.TryGetEnum(UnitType.none);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "マスターデータが存在しません");
			return UnitType.none;
		}

		public bool ExistsGameCharacterUnit(int gameCharacterUnitId)
		{
			return cachedMaster.gameCharacterUnitById?.ContainsKey(gameCharacterUnitId) ?? false;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterWording> GetWordings()
		{
			global::System.Collections.Generic.List<global::Sekai.MasterWording> wordings = cachedMaster.wordings;
			if (wordings == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterWording>がnullです");
			}
			return wordings;
		}

		public string[] GetNGWordsArray()
		{
			return cachedMaster.ngWordsArray;
		}

		public MasterCharacter3D GetCharacter3D(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D> character3ds = cachedMaster.character3ds;
			string formatMessage;
			if (character3ds != null)
			{
				if (character3ds.ContainsKey(id))
				{
					return cachedMaster.character3ds[id];
				}
				formatMessage = $"MasterCharacter3Dがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterCharacter3Dがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterLoginBonus GetLoginBonus(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus> loginBonuses = cachedMaster.loginBonuses;
			string formatMessage;
			if (loginBonuses != null)
			{
				if (loginBonuses.ContainsKey(id))
				{
					return cachedMaster.loginBonuses[id];
				}
				formatMessage = $"MasterLoginBonusがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterLoginBonusがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterLoginBonus GetLoginBonusFromDay(int day)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus> loginBonuses = cachedMaster.loginBonuses;
			if (loginBonuses != null)
			{
				if (loginBonuses.Count < day)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLoginBonusがnullです");
					return null;
				}
				return cachedMaster.loginBonuses[day];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLoginBonusがnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus> GetLoginBonusMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus> loginBonuses = cachedMaster.loginBonuses;
			if (loginBonuses == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterLoginBonus>がnullです");
			}
			return loginBonuses;
		}

		public MasterBeginnerLoginBonus GetBeginnerLoginBonusFromDay(int loginBonusId, int day)
		{
			int loginBonusId2 = loginBonusId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonus> beginnerLoginBonuses = cachedMaster.beginnerLoginBonuses;
			if (beginnerLoginBonuses != null)
			{
				return beginnerLoginBonuses.Values.FirstOrDefault((MasterBeginnerLoginBonus x) => x.loginBonusId == loginBonusId2 && day == x.day);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterBeginnerLoginBonusがnullです loginBonusId: {loginBonusId}");
			return null;
		}

		public MasterLimitedLoginBonus GetLimitedLoginBonus(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLimitedLoginBonus> limitedLoginBonuses = cachedMaster.limitedLoginBonuses;
			string formatMessage;
			if (limitedLoginBonuses != null)
			{
				if (limitedLoginBonuses.ContainsKey(id))
				{
					return cachedMaster.limitedLoginBonuses[id];
				}
				formatMessage = $"MasterLimitedLoginBonusがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterLimitedLoginBonusがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterLimitedLoginBonus[] GetLimitedLoginBonusInSession()
		{
			MasterLimitedLoginBonus[] array;
			if (cachedMaster.limitedLoginBonuses != null)
			{
				long current = TimeUtility.GetCurrentTimestamp();
				array = cachedMaster.limitedLoginBonuses.Values.Where((MasterLimitedLoginBonus x) =>
				{
					long startAt = x.startAt;
					long num = current;
					return startAt < num && num < x.endAt;
				}).ToArray();
				if (array.Length == 0)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLimitedLoginBonus[]がnullです");
					array = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLimitedLoginBonus[]がnullです");
				array = null;
			}
			return array;
		}

		public MasterGachaTicket GetGachaTicket(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTicket> gachaTickets = cachedMaster.gachaTickets;
			string formatMessage;
			if (gachaTickets != null)
			{
				if (gachaTickets.ContainsKey(id))
				{
					return cachedMaster.gachaTickets[id];
				}
				formatMessage = $"MasterGachaTicketがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterGachaTicketがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterGachaTicket[] GetGachaTicketAll()
		{
			return cachedMaster?.gachaTickets?.Values.ToArray();
		}

		public MasterLoginBonusLive2D GetLoginBonusSystemLive2D(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonusLive2D> loginBonusLive2ds = cachedMaster.loginBonusLive2ds;
			string formatMessage;
			if (loginBonusLive2ds != null)
			{
				if (loginBonusLive2ds.ContainsKey(id))
				{
					return cachedMaster.loginBonusLive2ds[id];
				}
				formatMessage = $"MasterLoginBonusLive2Dがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterLoginBonusLive2Dがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterLoginBonusLive2D> GetLoginBonusSystemLive2Ds(int characterId, UnitType unitType)
		{
			int characterId2 = characterId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonusLive2D> loginBonusLive2ds = cachedMaster.loginBonusLive2ds;
			global::System.Collections.Generic.List<global::Sekai.MasterLoginBonusLive2D> list;
			if (loginBonusLive2ds != null)
			{
				list = loginBonusLive2ds.Values.Where((MasterLoginBonusLive2D x) => x.characterId == characterId2 && x.UnitType == unitType).ToList();
				if (list != null)
				{
					if (!list.Any())
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterLoginBonusLive2D>がnullです characterId: {characterId2}");
						list = null;
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterLoginBonusLive2D>がnullです characterId: {characterId2}");
					list = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterLoginBonusLive2D>がnullです characterId: {characterId}");
				list = null;
			}
			return list;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterEventMusic> GetMasterEventMusics(int eventId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>> eventMusics = cachedMaserDataAll.eventMusics;
				if (eventMusics == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterEventMusic>がnullです");
					return null;
				}
				global::System.Collections.Generic.List<global::Sekai.MasterEventMusic> value;
				return (!eventMusics.TryGetValue(eventId, out value)) ? null : value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterEventMusic>がnullです");
			return null;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.MasterEventCard> GetEventCardListByEventId(int eventId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>> eventCards = cachedMaserDataAll.eventCards;
				if (eventCards != null)
				{
					if (!eventCards.TryGetValue(eventId, out var value))
					{
						return global::System.Array.Empty<MasterEventCard>();
					}
					return value;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.IEnumerable<MasterEventCard>がnullです eventId: {eventId}");
			return global::System.Array.Empty<MasterEventCard>();
		}

		public float GetEventBonusRate(int eventId, int masterCardId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>> eventCards = cachedMaserDataAll.eventCards;
				if (eventCards == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "EventCards is not found.");
					return 0f;
				}
				if (!eventCards.ContainsKey(eventId))
				{
					return 0f;
				}
				{
					foreach (MasterEventCard item in cachedMaster.eventCards[eventId])
					{
						if (item.cardId != masterCardId)
						{
							continue;
						}
						return item.bonusRate;
					}
					return 0f;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "EventCards is not found.");
			return 0f;
		}

		public float GetEventLeaderBonusRate(int eventId, int masterCardId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>> eventCards = cachedMaserDataAll.eventCards;
				if (eventCards == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "EventCards is not found.");
					return 0f;
				}
				if (!eventCards.ContainsKey(eventId))
				{
					return 0f;
				}
				{
					foreach (MasterEventCard item in cachedMaster.eventCards[eventId])
					{
						if (item.cardId != masterCardId)
						{
							continue;
						}
						return item.leaderBonusRate;
					}
					return 0f;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "EventCards is not found.");
			return 0f;
		}

		public MasterBillingShopItem GetMasterBillingShopItem(int id)
		{
			return cachedMaster?.billingShopItems?[id];
		}

		

		public MasterBillingShopItem[] GetMasterBillingShopItemsByProductGroupId(int productGroupId)
		{
			int productGroupId2 = productGroupId;
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			int num;
			if (cachedMaserDataAll == null)
			{
				num = productGroupId;
			}
			else
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItem> billingShopItems = cachedMaserDataAll.billingShopItems;
				if (billingShopItems == null)
				{
					num = productGroupId;
				}
				else
				{
					bool flag = billingShopItems.Values.Any((MasterBillingShopItem billingShopItem) => billingShopItem.billingProductGroupId == productGroupId2);
					bool? flag2 = null;
					flag2 = !flag;
					if ((uint)((flag2.HasValue ? 1 : 0) | (int)(((flag2 == true) ? 1u : 0u) << 8)) <= 255u && flag2.HasValue)
					{
						return cachedMaster.billingShopItems.Values.Where((MasterBillingShopItem x) => x.billingProductGroupId == productGroupId2).ToArray();
					}
					num = productGroupId2;
				}
			}
			global::CP.LogUtility.LogError($"紐付くMasterBillingShopItemが存在しません : {num}");
			return null;
		}

		public MasterBillingShopItemGroup[] GetMasterBillingShopItemGroup()
		{
			return cachedMaster?.billingShopItemGroups.Values.ToArray();
		}

		public MasterBillingShopItemGroup GetMasterBillingShopItemGroup(int id)
		{
			return cachedMaster?.billingShopItemGroups?[id];
		}

		public MasterBiilingProduct GetMasterBillingProduct(int id)
		{
			if (id != 0)
			{
				CachedMaserDataAll cachedMaserDataAll = cachedMaster;
				if (cachedMaserDataAll != null)
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct> billingProducts = cachedMaserDataAll.billingProducts;
					if (billingProducts != null && billingProducts.ContainsKey(id))
					{
						return cachedMaster?.billingProducts?[id];
					}
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterBiilingProductがnullです id: {id}");
			}
			return null;
		}

		

		

		public global::System.Collections.Generic.List<string> GetMasterBillingProductList()
		{
			
			
		 return default; }

		public MasterLiveMissionPath GetMasterLiveMissionPath(int id)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			MasterLiveMissionPath masterLiveMissionPath;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPath> liveMissionPasses = cachedMaserDataAll.liveMissionPasses;
				if (liveMissionPasses == null)
				{
					masterLiveMissionPath = null;
				}
				else
				{
					masterLiveMissionPath = liveMissionPasses[id];
					if (masterLiveMissionPath == null)
					{
						masterLiveMissionPath = null;
					}
					else
					{
						masterLiveMissionPath.ExtensionSetup();
					}
				}
			}
			else
			{
				masterLiveMissionPath = null;
			}
			return masterLiveMissionPath;
		}

		public MasterLiveMissionPath GetMasterLiveMissionPath(long pointAt)
		{
			MasterLiveMissionPeriod period = GetMasterLiveMissionPeriod(pointAt);
			if (period != null)
			{
				CachedMaserDataAll cachedMaserDataAll = cachedMaster;
				int id;
				if (cachedMaserDataAll != null)
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPath> liveMissionPasses = cachedMaserDataAll.liveMissionPasses;
					if (liveMissionPasses == null)
					{
						id = 0;
					}
					else
					{
						int id2 = liveMissionPasses.Values.First((MasterLiveMissionPath x) =>
						{
							MasterLiveMissionPeriod masterLiveMissionPeriod = period;
							return x.liveMissionPeriodId == masterLiveMissionPeriod.id;
						}).id;
						int? num = null;
						id = new int?(id2).GetValueOrDefault();
					}
				}
				else
				{
					id = 0;
				}
				return GetMasterLiveMissionPath(id);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLiveMissionPathがnullです");
			return null;
		}

		public MasterLiveMissionPath GetPeriodToMasterLiveMissionPath(MasterLiveMissionPeriod period)
		{
			if (period != null)
			{
				CachedMaserDataAll cachedMaserDataAll = cachedMaster;
				if (cachedMaserDataAll == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLiveMissionPathがnullです");
					return null;
				}
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPath> liveMissionPasses = cachedMaserDataAll.liveMissionPasses;
				if (liveMissionPasses == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLiveMissionPathがnullです");
					return null;
				}
				bool value = liveMissionPasses.Values.Any((MasterLiveMissionPath x) =>
				{
					MasterLiveMissionPeriod masterLiveMissionPeriod = period;
					return x.liveMissionPeriodId == masterLiveMissionPeriod.id;
				});
				bool? flag = null;
				flag = value;
				if ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) < 256u)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLiveMissionPathがnullです");
					return null;
				}
				return GetMasterLiveMissionPath(cachedMaster.liveMissionPasses.Values.First((MasterLiveMissionPath x) =>
				{
					MasterLiveMissionPeriod masterLiveMissionPeriod = period;
					return x.liveMissionPeriodId == masterLiveMissionPeriod.id;
				}).id);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLiveMissionPathがnullです");
			return null;
		}

		public MasterColorfulPass GetMasterColorfulPass(int id)
		{
			return cachedMaster?.colorfulPasses?[id];
		}

		public MasterColorfulPass[] GetMasterColorfulPassAll()
		{
			return cachedMaster?.colorfulPasses?.Values.ToArray();
		}

		public MasterColorfulPassV2 GetMasterColorfulPassV2(int id)
		{
			return cachedMaster?.colorfulPassV2s?[id];
		}

		public MasterColorfulPassV2[] GetAllMasterColorfulPassV2()
		{
			return cachedMaster?.colorfulPassV2s?.Values.ToArray();
		}

		public MasterPlayerRankReward[] GetMasterPlayerRankRewards()
		{
			return cachedMaster.playerRankRewards?.Values.ToArray();
		}

		public MasterFacility GetMasterFacility(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility> facilities = cachedMaster.facilities;
			string formatMessage;
			if (facilities != null)
			{
				if (facilities.ContainsKey(id))
				{
					return cachedMaster.facilities[id];
				}
				formatMessage = $"MasterFacilityがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterFacilityがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterFacility GetMasterFacilityByType(string type)
		{
			MasterFacility masterFacility = cachedMaster.facilities?.Values.FirstOrDefault((MasterFacility x) => x.facilityType == type);
			if (masterFacility == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterFacilityがnullです");
				masterFacility = null;
			}
			return masterFacility;
		}

		public MasterBoost GetMasterBoost(int costBoost)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoost> boosts = cachedMaster.boosts;
			if (boosts != null)
			{
				if (!boosts.ContainsKey(costBoost))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterBoostがnullです");
					return null;
				}
				return cachedMaster.boosts[costBoost];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterBoostがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter> GetMasterEpisodeCharacters(StoryType storyType, int episodeId)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>> episodeCharacters = cachedMaster.episodeCharacters;
			if (episodeCharacters != null)
			{
				if (!episodeCharacters.ContainsKey((storyType != StoryType.archive_event_story) ? storyType : StoryType.event_story))
				{
					return null;
				}
				if (!cachedMaster.episodeCharacters[(storyType != StoryType.archive_event_story) ? storyType : StoryType.event_story].ContainsKey(episodeId))
				{
					return null;
				}
				return cachedMaster.episodeCharacters[(storyType != StoryType.archive_event_story) ? storyType : StoryType.event_story][episodeId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterEpisodeCharacter>がnullです episodeId: {episodeId}");
			return null;
		}

		public MasterEpisodeBackgroundMusic[] GetMasterEpisodeBackgroundMusics(int episodeId, StoryType storyType)
		{
			if (cachedMaster.episodeBackgroundMusics != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterEpisodeBackgroundMusic> list = new global::System.Collections.Generic.List<global::Sekai.MasterEpisodeBackgroundMusic>();
				foreach (MasterEpisodeBackgroundMusic value in cachedMaster.episodeBackgroundMusics.Values)
				{
					if (value.storyType == ((storyType != StoryType.archive_event_story) ? storyType : StoryType.event_story).ToString() && value.episodeId == episodeId)
					{
						list.Add(value);
					}
				}
				return list.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEpisodeBackgroundMusic[]がnullです episodeId: {episodeId}");
			return null;
		}

		public MasterVirtualLiveBackgroundMusic GetMasterVirtualLiveBackgroundMusic(int virtualLiveId)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterVirtualLiveBackgroundMusic> enumerator;
			MasterVirtualLiveBackgroundMusic masterVirtualLiveBackgroundMusic;
			global::System.Exception ex2;
			
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterVirtualLiveBackgroundMusicがnullです virtualLiveId: {virtualLiveId}");
			return null;
			IL_014d:
			if (enumerator != null)
			{
				ex2 = null;
				enumerator.Dispose();
				goto IL_01b4;
			}
			ex2 = null;
			goto IL_01b4;
			IL_0183:
			if (enumerator != null)
			{
				masterVirtualLiveBackgroundMusic = null;
				enumerator.Dispose();
			}
			else
			{
				masterVirtualLiveBackgroundMusic = null;
			}
			IL_01b4:
			if (ex2 == null)
			{
				return masterVirtualLiveBackgroundMusic;
			}
			throw ex2;
		}

		public MasterEpisodeMusicVideoCostume GetMasterEpisodeMusicVideoCostume(string id)
		{
			int id2;
			if (int.TryParse(id, out var result))
			{
				id2 = result;
			}
			else
			{
				global::UnityEngine.Debug.LogError("シナリオ内MV用マスタデータIDの変換に失敗しました");
				id2 = 0;
			}
			return GetMasterEpisodeMusicVideoCostume(id2);
		}

		public MasterEpisodeMusicVideoCostume GetMasterEpisodeMusicVideoCostume(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume> episodeMusicVideoCostumes = cachedMaster.episodeMusicVideoCostumes;
			string formatMessage;
			if (episodeMusicVideoCostumes != null)
			{
				if (episodeMusicVideoCostumes.ContainsKey(id))
				{
					return cachedMaster.episodeMusicVideoCostumes[id];
				}
				formatMessage = $"MasterEpisodeMusicVideoCostumeがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterEpisodeMusicVideoCostumeがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D> GetGameCharacters2dInSpecifiedEpisode(StoryType storyType, int episodeId)
		{
			return (from c in GetMasterEpisodeCharacters(storyType, episodeId)
				select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(c.character2dId) into c2d
				where c2d != null
				select c2d).ToList();
		}

		public int[] GetEpisodeMusicVideoCostumeCharacter3DIdList(MasterEpisodeMusicVideoCostume episodeMaster)
		{
			int[] array = new int[6];
			int num = array.Length;
			array[0] = episodeMaster.character3dId1;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = episodeMaster.character3dId2;
			array[2] = episodeMaster.character3dId3;
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = episodeMaster.character3dId4;
			array[4] = episodeMaster.character3dId5;
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = episodeMaster.character3dId6;
			return array.Where((int id) => id != 0).ToArray();
		}

		public MasterEvent GetMasterEvent(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent> events = cachedMaster.events;
			string formatMessage;
			if (events != null)
			{
				if (events.Count == 0)
				{
					formatMessage = $"MasterEventがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.events.ContainsKey(id))
					{
						return cachedMaster.events[id];
					}
					formatMessage = $"MasterEventがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterEventがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		

		

		

		

		

		

		

		public global::System.Collections.Generic.IEnumerable<global::Sekai.MasterEvent> GetMasterEvents()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent> events = cachedMaster.events;
			if (events != null)
			{
				if (events.Count == 0)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.IEnumerable<MasterEvent>がnullです");
					return null;
				}
				return cachedMaster.events.Values;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.IEnumerable<MasterEvent>がnullです");
			return null;
		}

		public MasterEvent[] GetFinishedMasterEvents()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent> events = cachedMaster.events;
			if (events != null)
			{
				if (events.Count == 0)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEvent[]がnullです");
					return null;
				}
				return cachedMaster.events.Values.Where((MasterEvent e) => TimeUtility.IsPassedCurrentTime(TimeUtility.DateTimeToTimestamp(e.EndTime))).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEvent[]がnullです");
			return null;
		}

		public MasterEvent[] GetFinishedAndCurrentMasterEvents()
		{
			if (cachedMaster.events.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEvent[]がnullです");
				return null;
			}
			return cachedMaster.events.Values.Where((MasterEvent x) =>
			{
				if (!TimeUtility.IsPassedCurrentTime(x.EndTime))
				{
					if (TimeUtility.IsWithinCurrentTime(x.StartTime, x.EndTime))
					{
						return true;
					}
					long standbyScreenDisplayStartAt = x.standbyScreenDisplayStartAt;
					if (standbyScreenDisplayStartAt != 0L)
					{
						return TimeUtility.IsWithinCurrentTime(standbyScreenDisplayStartAt, x.closedAt);
					}
					return false;
				}
				return true;
			}).ToArray();
		}

		public MasterEventDeckBonus GetMasterEventDeckBonus(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus> eventDeckBonuses = cachedMaster.eventDeckBonuses;
			if (eventDeckBonuses != null)
			{
				if (eventDeckBonuses.Count != 0)
				{
					if (cachedMaster.eventDeckBonuses.ContainsKey(id))
					{
						return cachedMaster?.eventDeckBonuses?[id];
					}
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventDeckBonusがnullです id: {id}");
					return null;
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventDeckBonusがnullです id: {id}");
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventDeckBonusがnullです id: {id}");
			}
			return null;
		}

		public MasterEventDeckBonus[] GetMasterEventDeckBonuses(int eventId, bool isNarrowDown = true)
		{
			return GetMasterEventDeckBonusList(eventId, isNarrowDown).ToArray();
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus> GetMasterEventDeckBonusList(int eventId, bool isNarrowDown = true)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>> dictionary = cachedMaster?.eventCorrespondenceTableForEventDeckBonuses;
			if (dictionary.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterEventDeckBonus>がnullです eventId: {eventId}");
				return null;
			}
			if (!dictionary.TryGetValue(eventId, out var value))
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"EventId: {eventId}に対応するデータが存在しません");
			}
			if (!isNarrowDown)
			{
				return value;
			}
			global::System.Predicate<global::Sekai.MasterEventDeckBonus> match = (MasterEventDeckBonus x) => x.gameCharacterUnitId >= 1 && x.AttributeType != CardAttributeType.undefined;
			return value.FindAll(match);
		}

		public CardAttributeType GetMasterEventDeckBonusAttributeType(int eventId, bool isNarrowDown = true)
		{
			return (from x in GetMasterEventDeckBonusList(eventId, isNarrowDown)
				select x.AttributeType).Distinct().First();
		}

		public global::Sekai.ApiData.MasterEventShuffleUnitBonus GetMasterEventShuffleUnitBonus(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus> eventShuffleUnitBonuses = cachedMaster.eventShuffleUnitBonuses;
			if (eventShuffleUnitBonuses != null)
			{
				if (eventShuffleUnitBonuses.Count != 0)
				{
					if (cachedMaster.eventShuffleUnitBonuses.ContainsKey(id))
					{
						return cachedMaster?.eventShuffleUnitBonuses?[id];
					}
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventShuffleUnitBonusがnullです id: {id}");
					return null;
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventShuffleUnitBonusがnullです id: {id}");
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventShuffleUnitBonusがnullです id: {id}");
			}
			return null;
		}

		public global::Sekai.ApiData.MasterEventShuffleUnitBonus[] GetMasterEventShuffleUnitBonuses(int eventId)
		{
			return GetMasterEventShuffleUnitBonusList(eventId)?.ToArray();
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus> GetMasterEventShuffleUnitBonusList(int eventId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>> dictionary = cachedMaster?.eventCorrespondenceTableForEventShuffleUnitBonuses;
			if (dictionary.IsNullOrEmpty())
			{
				return null;
			}
			bool flag = dictionary.TryGetValue(eventId, out var value);
			return value;
		}

		public MasterEventRarityBonusRate GetMasterEventRarityBonusRate(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate> eventRarityBonusRates = cachedMaster.eventRarityBonusRates;
			if (eventRarityBonusRates != null && eventRarityBonusRates.ContainsKey(id))
			{
				return cachedMaster.eventRarityBonusRates[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventRarityBonusRateがnullです id: {id}");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate> GetMasterEventRarityBonusRate(CardRarityType rarityType)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>> eventRarityBonusRateCorrespondenceTableForBonusRates = cachedMaster.eventRarityBonusRateCorrespondenceTableForBonusRates;
			if (eventRarityBonusRateCorrespondenceTableForBonusRates != null)
			{
				if (!eventRarityBonusRateCorrespondenceTableForBonusRates.TryGetValue(rarityType, out var value))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"レアリティ: {rarityType}に対応するレアリティボーナスが存在しません");
				}
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterEventRarityBonusRate>がnullです");
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> GetMasterEventExchangeSummaryMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> eventExchangeSummaries = cachedMaster.eventExchangeSummaries;
			if (eventExchangeSummaries != null)
			{
				if (eventExchangeSummaries.Count == 0)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterEventExchangeSummary>がnullです");
					return null;
				}
				return cachedMaster.eventExchangeSummaries;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterEventExchangeSummary>がnullです");
			return null;
		}

		public MasterEventExchangeSummary GetMasterEventExchangeSummary(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> eventExchangeSummaries = cachedMaster.eventExchangeSummaries;
			string formatMessage;
			if (eventExchangeSummaries != null)
			{
				if (eventExchangeSummaries.Count == 0)
				{
					formatMessage = $"MasterEventExchangeSummaryがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.eventExchangeSummaries.ContainsKey(id))
					{
						return cachedMaster.eventExchangeSummaries[id];
					}
					formatMessage = $"MasterEventExchangeSummaryがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterEventExchangeSummaryがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterEventExchangeSummary GetMasterEventExchangeSummaryFromEventId(int eventId)
		{
			int eventId2 = eventId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> eventExchangeSummaries = cachedMaster.eventExchangeSummaries;
			int num;
			if (eventExchangeSummaries == null)
			{
				num = eventId;
			}
			else
			{
				if (eventExchangeSummaries.Count != 0)
				{
					return cachedMaster.eventExchangeSummaries.Values.FirstOrDefault((MasterEventExchangeSummary x) => x.eventId == eventId2);
				}
				num = eventId2;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventExchangeSummaryがnullです eventId: {num}");
			return null;
		}

		public MasterEventItem GetMasterEventItem(int id)
		{
			if (cachedMaster.eventItems.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventItemがnullです id: {id}");
				return null;
			}
			return cachedMaster.eventItems.Values.FirstOrDefault((MasterEventItem x) => x.id == id);
		}

		public MasterEventItem GetMasterEventItemByEventIdAndCharacterId(int eventId, int? characterId)
		{
			if (cachedMaster.eventItems.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventItemがnullです eventId: {eventId}");
				return null;
			}
			return cachedMaster.eventItems.Values.Where((MasterEventItem x) => x.eventId == eventId).FirstOrDefault((MasterEventItem x) =>
			{
				bool hasValue = ((int?)x.gameCharacterId).HasValue;
				int valueOrDefault = ((int?)x.gameCharacterId).GetValueOrDefault();
				bool hasValue2 = ((int?)characterId).HasValue;
				return valueOrDefault == ((int?)characterId).GetValueOrDefault() && !hasValue != hasValue2;
			});
		}

		public MasterEventItem[] GetMasterEventItemAll()
		{
			return cachedMaster?.eventItems?.Values.ToArray();
		}

		public MasterEventItem GetMasterEventItemFromEventId(int eventId)
		{
			int eventId2 = eventId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem> eventItems = cachedMaster.eventItems;
			int num;
			if (eventItems == null)
			{
				num = eventId;
			}
			else
			{
				if (eventItems.Count != 0)
				{
					return cachedMaster.eventItems.Values.FirstOrDefault((MasterEventItem x) => x.eventId == eventId2);
				}
				num = eventId2;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventItemがnullです eventId: {num}");
			return null;
		}

		public MasterEventStory GetMasterEventStory(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory> eventStories = cachedMaster.eventStories;
			string formatMessage;
			if (eventStories != null)
			{
				if (eventStories.Count == 0)
				{
					formatMessage = $"MasterEventStoryがnullです id: {id}";
				}
				else
				{
					if (cachedMaster.eventStories.ContainsKey(id))
					{
						return cachedMaster.eventStories[id];
					}
					formatMessage = $"MasterEventStoryがnullです id: {id}";
				}
			}
			else
			{
				formatMessage = $"MasterEventStoryがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterEventStory[] GetMasterEventStories()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory> eventStories = cachedMaster.eventStories;
			if (eventStories != null)
			{
				if (eventStories.Count == 0)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventStory[]がnullです");
					return null;
				}
				return cachedMaster.eventStories.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventStory[]がnullです");
			return null;
		}

		public MasterEventStory GetMasterEventStoryFromEventId(int eventId)
		{
			int eventId2 = eventId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory> eventStories = cachedMaster.eventStories;
			int num;
			if (eventStories == null)
			{
				num = eventId;
			}
			else
			{
				if (eventStories.Count != 0)
				{
					return cachedMaster.eventStories.Values.FirstOrDefault((MasterEventStory x) => x.eventId == eventId2);
				}
				num = eventId2;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterEventStoryがnullです eventId: {num}");
			return null;
		}

		

		

		

		public bool ExistsMasterEventStoryFromEventId(int eventId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory> eventStories = cachedMaster.eventStories;
			if (eventStories != null)
			{
				if (eventStories.Count == 0)
				{
					return false;
				}
				return cachedMaster.eventStories.Values.Any((MasterEventStory x) => x.eventId == eventId);
			}
			return false;
		}

		public MasterPreliminaryTournament[] GetMasterPreliminaryTournaments()
		{
			return cachedMaster.preliminaryTournaments;
		}

		public MasterPreliminaryTournament GetActivePreliminaryTournament()
		{
			MasterPreliminaryTournament[] preliminaryTournaments = cachedMaster.preliminaryTournaments;
			MasterPreliminaryTournament masterPreliminaryTournament;
			if (preliminaryTournaments != null)
			{
				if (preliminaryTournaments.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						masterPreliminaryTournament = preliminaryTournaments[(nint)num];
						if (TimeUtility.IsWithinCurrentTime(masterPreliminaryTournament.startAt, masterPreliminaryTournament.endAt))
						{
							break;
						}
						if (num2 + 1 < preliminaryTournaments.Length)
						{
							num++;
							num2++;
							continue;
						}
						masterPreliminaryTournament = null;
						break;
					}
				}
				else
				{
					masterPreliminaryTournament = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPreliminaryTournamentがnullです");
				masterPreliminaryTournament = null;
			}
			return masterPreliminaryTournament;
		}

		

		

		public MasterEventStoryUnit[] GetMasterEventStoryUnits()
		{
			MasterEventStoryUnit[] eventStoryUnits = cachedMaster.eventStoryUnits;
			if (eventStoryUnits == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventStoryUnit[]がnullです");
			}
			return eventStoryUnits;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterEventStoryUnit> GetMasterEventStoryUnitByStoryId(int eventStoryId)
		{
			int eventStoryId2 = eventStoryId;
			MasterEventStoryUnit[] eventStoryUnits = cachedMaster.eventStoryUnits;
			if (eventStoryUnits != null)
			{
				return eventStoryUnits.Where((MasterEventStoryUnit storyUnit) => storyUnit.eventStoryId == eventStoryId2).ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterEventStoryUnit>がnullです eventStoryId: {eventStoryId}");
			return null;
		}

		public global::System.Collections.Generic.List<int> GetMasterEventStoryIdsByUnitRelation(UnitType unit, EventStoryUnitRelation eventStoryUnitRelation)
		{
			MasterEventStoryUnit[] eventStoryUnits = cachedMaster.eventStoryUnits;
			if (eventStoryUnits != null)
			{
				return (from x in eventStoryUnits
					where x.UnitType == unit && x.EventStoryUnitRelation == eventStoryUnitRelation
					select x.eventStoryId).ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "eventStoryUnitsがnullです");
			return new global::System.Collections.Generic.List<int>();
		}

		public global::System.Collections.Generic.List<int> GetMasterEventStoryIdsByUnit(UnitType unit)
		{
			global::System.Collections.Generic.List<int> list;
			if (cachedMaster.eventStoryUnits != null)
			{
				list = new global::System.Collections.Generic.List<int>();
				
				foreach (MasterEventStory value in cachedMaster.eventStories.Values)
				{
					if (unit != UnitType.none)
					{
						if (((int?)value.bannerGameCharacterUnitId).HasValue)
						{
							MasterGameCharacterUnit masterGameCharacterUnit = GetMasterGameCharacterUnit(value.bannerGameCharacterUnitId.Value);
							MasterGameCharacter masterGameCharacter = GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId);
							UnitType unitType = masterGameCharacterUnit.UnitType;
							UnitType unitType2 = unit;
							if (unitType == unitType2 || masterGameCharacter.UnitType == unitType2)
							{
								list.Add(value.id);
							}
							continue;
						}
						
						
						
						
					}
					else
					{
						list.Add(value.id);
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<int>がnullです");
				list = null;
			}
			return list;
		}

		public global::System.Collections.Generic.List<int> GetMasterUnitStoryIdsByUnit(string unit)
		{
			global::System.Collections.Generic.List<int> list;
			if (cachedMaster.unitStoryEpisodeGroups != null)
			{
				list = new global::System.Collections.Generic.List<int>();
				foreach (MasterUnitStoryEpisodeGroup value in cachedMaster.unitStoryEpisodeGroups.Values)
				{
					if (unit == UnitType.none.ToString() || value.unit == unit || value.unitEpisodeCategory == unit)
					{
						list.Add(value.id);
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<int>がnullです");
				list = null;
			}
			return list;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterBoostPresent> GetMasterBoostPresentsAll()
		{
			return cachedMaster.boostPresents.Values.ToList();
		}

		public MasterBoostPresent GetMasterBoostPresent(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresent> boostPresents = cachedMaster.boostPresents;
			if (boostPresents != null && boostPresents.ContainsKey(id))
			{
				return cachedMaster.boostPresents[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterBoostPresentがnullです id: {id}");
			return null;
		}

		public MasterBoostPresentCost GetMasterBoostPresentCost(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresentCost> boostPresentCosts = cachedMaster.boostPresentCosts;
			if (boostPresentCosts != null)
			{
				if (!boostPresentCosts.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.boostPresentCosts[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterBoostPresentCostがnullです");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterAppeal> GetMasterAppealsAll()
		{
			return cachedMaster.appeals.Values.ToList();
		}

		public MasterAppeal GetMasterAppeal(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal> appeals = cachedMaster.appeals;
			if (appeals != null && appeals.ContainsKey(id))
			{
				return cachedMaster.appeals[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAppealがnullです id: {id}");
			return null;
		}

		public MasterStreamingLiveTicket GetStreamingLiveTicket(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket> streamingLiveTickets = cachedMaster.streamingLiveTickets;
			if (streamingLiveTickets != null && streamingLiveTickets.ContainsKey(id))
			{
				return cachedMaster.streamingLiveTickets[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterStreamingLiveTicketがnullです id: {id}");
			return null;
		}

		public MasterStreamingLiveTicket GetStreamingLiveTicketByVirtualLiveId(int virtualLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket> streamingLiveTickets = cachedMaster.streamingLiveTickets;
			if (streamingLiveTickets != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>.ValueCollection.Enumerator enumerator = streamingLiveTickets.Values.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00c0;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00c0:
					if (enumerator.Current.virtualLiveId != virtualLiveId)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>.ValueCollection.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterStreamingLiveTicketがnullです virtualLiveId: {virtualLiveId}");
			return null;
		}

		public MasterStreamingLiveTicket GetStreamingLiveTicketByScheduleId(int scheduleId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket> streamingLiveTickets = cachedMaster.streamingLiveTickets;
			string formatMessage;
			object[] args;
			if (streamingLiveTickets != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>.ValueCollection.Enumerator enumerator = streamingLiveTickets.Values.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00c0;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00c0:
					if (!((int?)enumerator.Current.virtualLiveScheduleId).HasValue || ((int?)enumerator.Current.virtualLiveScheduleId).GetValueOrDefault() != scheduleId)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>.ValueCollection.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
				formatMessage = $"MasterStreamingLiveTicketがnullです scheduleId: {scheduleId}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterStreamingLiveTicketがnullです";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage, args);
			return null;
		}

		public MasterStreamingLiveBGM[] GetMasterStreamingLiveBGM(int virtualLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>> streamingLiveBGMs = cachedMaster.streamingLiveBGMs;
			if (streamingLiveBGMs != null && streamingLiveBGMs.ContainsKey(virtualLiveId))
			{
				return cachedMaster.streamingLiveBGMs[virtualLiveId].ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterStreamingLiveBGM[]がnullです virtualLiveId: {virtualLiveId}");
			return null;
		}

		public MasterPanelMissionCampaign GetMasterPanelMissionInSession()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPanelMissionCampaign> panelMissionCampaigns = cachedMaster.panelMissionCampaigns;
			if (panelMissionCampaigns != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPanelMissionCampaign>.Enumerator enumerator = panelMissionCampaigns.GetEnumerator();
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							flag = TimeUtility.IsWithinCurrentTime(enumerator.Current.Value.startAt, enumerator.Current.Value.closedAt);
							goto IL_00ea;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00ea:
					if (!flag)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPanelMissionCampaign>.Enumerator)enumerator).Dispose();
					return enumerator.Current.Value;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPanelMissionCampaignがnullです");
			}
			return null;
		}

		public MasterPanelMissionCampaign GetMasterPanelMission(int campaignId)
		{
			if (cachedMaster.panelMissionCampaigns.TryGetValue(campaignId, out var value))
			{
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionCampaignがnullです campaignId: {campaignId}");
			return null;
		}

		public MasterPanelMissionSheetGroup GetMasterPanelMissionSheetGroup(int campaignId, int panelMissionSheetGroupId)
		{
			MasterPanelMissionCampaign masterPanelMission = GetMasterPanelMission(campaignId);
			MasterPanelMissionSheetGroup masterPanelMissionSheetGroup;
			if (masterPanelMission != null)
			{
				MasterPanelMissionSheetGroup[] panelMissionSheetGroups = masterPanelMission.panelMissionSheetGroups;
				int num = panelMissionSheetGroups.Length;
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						masterPanelMissionSheetGroup = panelMissionSheetGroups[(nint)num3];
						if (masterPanelMissionSheetGroup.id == panelMissionSheetGroupId)
						{
							break;
						}
						if (num != num2 + 1)
						{
							num3 = (uint)(num2 + 1);
							num2++;
							continue;
						}
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionSheetGroupがnullです campaignId: {campaignId}");
						masterPanelMissionSheetGroup = null;
						break;
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionSheetGroupがnullです campaignId: {campaignId}");
					masterPanelMissionSheetGroup = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionSheetGroupがnullです campaignId: {campaignId}");
				masterPanelMissionSheetGroup = null;
			}
			return masterPanelMissionSheetGroup;
		}

		public MasterPanelMissionSheet GetMasterPanelMissionSheetInSession(int panelMissionSheetId)
		{
			MasterPanelMissionCampaign masterPanelMissionInSession = GetMasterPanelMissionInSession();
			MasterPanelMissionSheet masterPanelMissionSheet;
			if (masterPanelMissionInSession != null)
			{
				MasterPanelMissionSheetGroup[] panelMissionSheetGroups = masterPanelMissionInSession.panelMissionSheetGroups;
				int num = panelMissionSheetGroups.Length;
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num2 == num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						MasterPanelMissionSheet[] panelMissionSheets = panelMissionSheetGroups[(nint)num3].panelMissionSheets;
						int num4 = panelMissionSheets.Length;
						if (!(num4 < 1))
						{
							int num5 = 0;
							long num6 = 0L;
							while (true)
							{
								if (num4 == num5)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								masterPanelMissionSheet = panelMissionSheets[(nint)num6];
								if (masterPanelMissionSheet.id == panelMissionSheetId)
								{
									break;
								}
								if (num4 == num5 + 1)
								{
									goto IL_0183;
								}
								num6 = (uint)(num5 + 1);
								num5++;
							}
							break;
						}
						IL_0183:
						if (num2 + 1 != num)
						{
							num3 = (uint)(num2 + 1);
							num2++;
							continue;
						}
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionSheetがnullです panelMissionSheetId: {panelMissionSheetId}");
						masterPanelMissionSheet = null;
						break;
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionSheetがnullです panelMissionSheetId: {panelMissionSheetId}");
					masterPanelMissionSheet = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionSheetがnullです panelMissionSheetId: {panelMissionSheetId}");
				masterPanelMissionSheet = null;
			}
			return masterPanelMissionSheet;
		}

		public MasterPanelMissionSheet GetMasterPanelMissionSheet(int campaignId, int panelMissionSheetId)
		{
			MasterPanelMissionCampaign masterPanelMission = GetMasterPanelMission(campaignId);
			MasterPanelMissionSheet masterPanelMissionSheet;
			if (masterPanelMission != null)
			{
				MasterPanelMissionSheetGroup[] panelMissionSheetGroups = masterPanelMission.panelMissionSheetGroups;
				int num = panelMissionSheetGroups.Length;
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num2 == num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						MasterPanelMissionSheet[] panelMissionSheets = panelMissionSheetGroups[(nint)num3].panelMissionSheets;
						int num4 = panelMissionSheets.Length;
						if (!(num4 < 1))
						{
							int num5 = 0;
							long num6 = 0L;
							while (true)
							{
								if (num4 == num5)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								masterPanelMissionSheet = panelMissionSheets[(nint)num6];
								if (masterPanelMissionSheet.id == panelMissionSheetId)
								{
									break;
								}
								if (num4 == num5 + 1)
								{
									goto IL_0187;
								}
								num6 = (uint)(num5 + 1);
								num5++;
							}
							break;
						}
						IL_0187:
						if (num2 + 1 != num)
						{
							num3 = (uint)(num2 + 1);
							num2++;
							continue;
						}
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionSheetがnullです campaignId: {campaignId}");
						masterPanelMissionSheet = null;
						break;
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionSheetがnullです campaignId: {campaignId}");
					masterPanelMissionSheet = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPanelMissionSheetがnullです campaignId: {campaignId}");
				masterPanelMissionSheet = null;
			}
			return masterPanelMissionSheet;
		}

		public bool IsStampMissionProgressInSession()
		{
			MasterPanelMissionCampaign masterPanelMissionInSession = GetMasterPanelMissionInSession();
			if (masterPanelMissionInSession != null)
			{
				return TimeUtility.IsWithinCurrentTime(masterPanelMissionInSession.startAt, masterPanelMissionInSession.progressEndAt);
			}
			return false;
		}

		public MasterFriendInvitationCampaign GetMasterFriendInvitationCampaignInSession()
		{
			if (cachedMaster.friendInvitationCampaigns.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterFriendInvitationCampaignがnullです");
				return null;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFriendInvitationCampaign>.Enumerator enumerator = cachedMaster.friendInvitationCampaigns.GetEnumerator();
			MasterFriendInvitationCampaign masterFriendInvitationCampaign = null;
			MasterFriendInvitationCampaign masterFriendInvitationCampaign2 = null;
			while (true)
			{
				bool flag;
				try
				{
					if (enumerator.MoveNext())
					{
						if (TimeUtility.IsWithinCurrentTime(enumerator.Current.Value.startAt, enumerator.Current.Value.progressEndAt))
						{
							goto IL_01ac;
						}
						flag = TimeUtility.IsWithinCurrentTime(enumerator.Current.Value.startAt, enumerator.Current.Value.closedAt);
						goto IL_0235;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						break;
					}
					throw;
				}
				enumerator.Dispose();
				break;
				IL_01ac:
				while (true)
				{
					if (masterFriendInvitationCampaign != null)
					{
						if (enumerator.Current.Value.startAt <= masterFriendInvitationCampaign.startAt)
						{
							break;
						}
						masterFriendInvitationCampaign = null;
						continue;
					}
					masterFriendInvitationCampaign = enumerator.Current.Value;
					break;
				}
				continue;
				IL_0235:
				if (!flag)
				{
					continue;
				}
				while (true)
				{
					if (masterFriendInvitationCampaign2 != null)
					{
						if (enumerator.Current.Value.startAt <= masterFriendInvitationCampaign2.startAt)
						{
							break;
						}
						masterFriendInvitationCampaign2 = null;
						continue;
					}
					masterFriendInvitationCampaign2 = enumerator.Current.Value;
					break;
				}
			}
			return (masterFriendInvitationCampaign != null) ? masterFriendInvitationCampaign : masterFriendInvitationCampaign2;
		}

		public MasterFriendInvitationCampaign[] GetMasterFriendInvitationCampaigns()
		{
			if (cachedMaster.friendInvitationCampaigns.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterFriendInvitationCampaign[]がnullです");
				return null;
			}
			return cachedMaster.friendInvitationCampaigns.Values.ToArray();
		}

		

		

		public bool IsFriendInvitationCampaignProgressInSession()
		{
			MasterFriendInvitationCampaign masterFriendInvitationCampaignInSession = GetMasterFriendInvitationCampaignInSession();
			if (masterFriendInvitationCampaignInSession != null)
			{
				return TimeUtility.IsWithinCurrentTime(masterFriendInvitationCampaignInSession.startAt, masterFriendInvitationCampaignInSession.progressEndAt);
			}
			return false;
		}

		

		

		

		

		

		public (MasterVirtualShopItem, MasterVirtualShopItem) GetAvailableStreamingLiveTicketShopItemByVirtualLiveId(int virtualLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShopItem> virtualShopItems = cachedMaster.virtualShopItems;
			MasterVirtualShopItem item;
			MasterVirtualShopItem item2;
			if (virtualShopItems != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShopItem>.ValueCollection.Enumerator enumerator = virtualShopItems.Values.GetEnumerator();
				item = null;
				item2 = null;
				try
				{
					while (enumerator.MoveNext())
					{
						MasterVirtualShopItem current = enumerator.Current;
						
						bool hasValue = ((long?)current.endAt).HasValue;
						long valueOrDefault = ((long?)current.endAt).GetValueOrDefault();
						if (!TimeUtility.IsWithinCurrentTime(current.startAt, hasValue ? valueOrDefault : long.MaxValue))
						{
							continue;
						}
						MasterVirtualShop masterVirtualShop = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualShop(current.virtualShopId);
						if (masterVirtualShop != null && masterVirtualShop.virtualLiveId == virtualLiveId)
						{
							
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			else
			{
				item = null;
				item2 = null;
			}
			return new global::System.ValueTuple<MasterVirtualShopItem, MasterVirtualShopItem>
			{
				Item1 = item,
				Item2 = item2
			};
		}

		public MasterBond GetMasterBonds(int characterId1, int characterId2)
		{
			if (cachedMaster.bonds[characterId1].ContainsKey(characterId2))
			{
				return cachedMaster.bonds[characterId1][characterId2];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterBondがnullです characterId1: {characterId1}");
			return null;
		}

		public MasterBondsReward GetMasterBondReward(int id)
		{
			return cachedMaster.bondRewards[id];
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d> GetMasterBondLive2D(int characterId, UnitType unitType)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair = default;
			keyValuePair = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(characterId, unitType);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>> bondLive2ds = cachedMaster.bondLive2ds;
			if (bondLive2ds != null && bondLive2ds.ContainsKey(keyValuePair))
			{
				return cachedMaster.bondLive2ds[keyValuePair];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterBondLive2d>がnullです characterId: {characterId}");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d> GetMasterBondRankUpLive2D(int characterId, UnitType unitType)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair = default;
			keyValuePair = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(characterId, unitType);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>> bondRankUpLive2ds = cachedMaster.bondRankUpLive2ds;
			if (bondRankUpLive2ds != null && bondRankUpLive2ds.ContainsKey(keyValuePair))
			{
				return cachedMaster.bondRankUpLive2ds[keyValuePair];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterBondRankUpLive2d>がnullです characterId: {characterId}");
			return null;
		}

		public MasterIngameNoteJudgeTechnicalScore GetTechnicalScore(global::Sekai.Live.NoteResult result)
		{
			string key = result.ToString().ToLower();
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameNoteJudgeTechnicalScore> ingameNoteJudgeTechnicalScores = cachedMaster.ingameNoteJudgeTechnicalScores;
			if (ingameNoteJudgeTechnicalScores != null)
			{
				if (!ingameNoteJudgeTechnicalScores.ContainsKey(key))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterIngameNoteJudgeTechnicalScoreがnullです");
					return null;
				}
				return cachedMaster.ingameNoteJudgeTechnicalScores[key];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterIngameNoteJudgeTechnicalScoreがnullです");
			return null;
		}

		public MasterRankMatchPenalty GetMasterRankMatchPenalty(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty> rankMatchPenalty = cachedMaster.rankMatchPenalty;
			if (rankMatchPenalty != null && rankMatchPenalty.ContainsKey(id))
			{
				return cachedMaster.rankMatchPenalty[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterRankMatchPenaltyがnullです id: {id}");
			return null;
		}

		public MasterRankMatchPlacement GetMasterRankMatchPlacement(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement> rankMatchPlacement = cachedMaster.rankMatchPlacement;
			if (rankMatchPlacement != null && rankMatchPlacement.ContainsKey(id))
			{
				return cachedMaster.rankMatchPlacement[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterRankMatchPlacementがnullです id: {id}");
			return null;
		}

		public MasterRankMatchBonusPointCondition GetMasterRankMatchBonusPointCondition(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition> rankMatchBonusPointCondition = cachedMaster.rankMatchBonusPointCondition;
			if (rankMatchBonusPointCondition != null && rankMatchBonusPointCondition.ContainsKey(id))
			{
				return cachedMaster.rankMatchBonusPointCondition[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterRankMatchBonusPointConditionがnullです id: {id}");
			return null;
		}

		public MasterRankMatchTier GetMasterRankMatchTier(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier> rankMatchTier = cachedMaster.rankMatchTier;
			if (rankMatchTier != null && rankMatchTier.ContainsKey(id))
			{
				return cachedMaster.rankMatchTier[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterRankMatchTierがnullです id: {id}");
			return null;
		}

		public MasterRankMatchTier GetMasterRankMatchTierByTier(int tier)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier> rankMatchTier = cachedMaster.rankMatchTier;
			if (rankMatchTier != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>.ValueCollection.Enumerator enumerator = rankMatchTier.Values.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00c0;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00c0:
					if (enumerator.Current.tier != tier)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>.ValueCollection.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterRankMatchTierがnullです");
			return null;
		}

		public MasterRankMatchTier[] GetMasterRankMatchTiersByGradeId(int gradeId)
		{
			int gradeId2 = gradeId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier> rankMatchTier = cachedMaster.rankMatchTier;
			if (rankMatchTier != null)
			{
				return rankMatchTier.Values.Where((MasterRankMatchTier x) => x.rankMatchGradeId == gradeId2).ToArray();
			}
			global::CP.LogUtility.LogError($"MasterRankMatchTierがnullです: gradeId: {gradeId}");
			return null;
		}

		public MasterRankMatchSeasonTierMusicPlayLevels GetMasterRankMatchSeasonTierPlayLevel(int seasonId, int tierId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels> rankMatchSeasonTierMusicPlayLevels = cachedMaster.rankMatchSeasonTierMusicPlayLevels;
			if (rankMatchSeasonTierMusicPlayLevels != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>.ValueCollection.Enumerator enumerator = rankMatchSeasonTierMusicPlayLevels.Values.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00c0;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00c0:
					if (enumerator.Current.rankMatchSeasonId != seasonId || enumerator.Current.rankMatchTierId != tierId)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>.ValueCollection.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterRankMatchSeasonTierMusicPlayLevelsがnullです seasonId: {seasonId}");
			return null;
		}

		public MasterRankMatchGrade GetMasterRankMatchGrade(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade> rankMatchGrade = cachedMaster.rankMatchGrade;
			if (rankMatchGrade != null && rankMatchGrade.ContainsKey(id))
			{
				return cachedMaster.rankMatchGrade[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterRankMatchGradeがnullです id: {id}");
			return null;
		}

		public MasterRankMatchClass GetMasterRankMatchClass(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass> rankMatchClass = cachedMaster.rankMatchClass;
			if (rankMatchClass != null && rankMatchClass.ContainsKey(id))
			{
				return cachedMaster.rankMatchClass[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterRankMatchClassがnullです id: {id}");
			return null;
		}

		public MasterRankMatchSeason GetMasterRankMatchSeason(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason> rankMatchSeason = cachedMaster.rankMatchSeason;
			if (rankMatchSeason != null)
			{
				if (!rankMatchSeason.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.rankMatchSeason[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterRankMatchSeasonがnullです id: {id}");
			return null;
		}

		public MasterVirtualLivePamphlet GetMasterVirtualLivePamphlet(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet> virtualLivePamphlets = cachedMaster.virtualLivePamphlets;
			if (virtualLivePamphlets != null && virtualLivePamphlets.ContainsKey(id))
			{
				return cachedMaster.virtualLivePamphlets[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterVirtualLivePamphletがnullです id: {id}");
			return null;
		}

		public MasterCharacterMissionV2 GetCharacterMissionV2(int missionId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2> characterMissionV2Map = cachedMaster.characterMissionV2Map;
			if (characterMissionV2Map != null && characterMissionV2Map.ContainsKey(missionId))
			{
				return cachedMaster.characterMissionV2Map[missionId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCharacterMissionV2がnullです missionId: {missionId}");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2> GetCharacterMissionV2Map()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2> characterMissionV2Map = cachedMaster.characterMissionV2Map;
			if (characterMissionV2Map == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.Dictionary<int, MasterCharacterMissionV2>がnullです");
			}
			return characterMissionV2Map;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2Ex> GetMasterCharacterMissionV2ExAll()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2Ex> characterMissionV2ExMap = cachedMaster.characterMissionV2ExMap;
			if (characterMissionV2ExMap != null)
			{
				return characterMissionV2ExMap.Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "System.Collections.Generic.List<MasterCharacterMissionV2Ex>がnullです");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup> GetCharacterMissionV2ParameterGroup(int missionParameterGroupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>> characterMissionV2ParameterGroupMap = cachedMaster.characterMissionV2ParameterGroupMap;
			if (characterMissionV2ParameterGroupMap != null && characterMissionV2ParameterGroupMap.ContainsKey(missionParameterGroupId))
			{
				return cachedMaster.characterMissionV2ParameterGroupMap[missionParameterGroupId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"System.Collections.Generic.List<MasterCharacterMissionV2ParameterGroup>がnullです missionParameterGroupId: {missionParameterGroupId}");
			return null;
		}

		public MasterCharacterMissionV2AreaItem GetCharacterMissionV2AreaItem(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2AreaItem> characterMissionV2AreaItemMap = cachedMaster.characterMissionV2AreaItemMap;
			if (characterMissionV2AreaItemMap != null && characterMissionV2AreaItemMap.ContainsKey(id))
			{
				return cachedMaster.characterMissionV2AreaItemMap[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterCharacterMissionV2AreaItemがnullです id: {id}");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public MasterMusicAssetVariant GetMasterMusicAssetVariant(int vocalId, MusicAssetType type)
		{
			return cachedMaster.musicAssetVariants?.FirstOrDefault((MasterMusicAssetVariant x) => x.musicVocalId == vocalId && x.MusicAssetType == type);
		}

		public MasterMusicAssetVariant GetMasterMusicAssetVariant(int? musicAssetVariantId)
		{
			int? musicAssetVariantId2 = musicAssetVariantId;
			if (musicAssetVariantId.HasValue)
			{
				return cachedMaster.musicAssetVariants?.FirstOrDefault((MasterMusicAssetVariant x) =>
				{
					if (x == null)
					{
						throw new global::System.NullReferenceException();
					}
					bool hasValue = ((int?)musicAssetVariantId2).HasValue;
					int valueOrDefault = ((int?)musicAssetVariantId2).GetValueOrDefault();
					int id = x.id;
					return hasValue && id == valueOrDefault;
				});
			}
			return null;
		}

		public bool IsMusicCategoriesMasterAvailable()
		{
			return cachedMaster.musicCategories != null;
		}

		public global::Sekai.ApiData.MasterMusicCategory[] GetPublishedMusicCategories(int musicId)
		{
			if (cachedMaster.musicCategories != null)
			{
				BuildMusicCategoryMapIfNeeded();
				if (!_musicCategoryMap.TryGetValue(musicId, out var value))
				{
					return global::System.Array.Empty<global::Sekai.ApiData.MasterMusicCategory>();
				}
				long currentTime = TimeUtility.GetCurrentTimestamp();
				return global::System.Linq.Enumerable.Where(value, (global::Sekai.ApiData.MasterMusicCategory x) =>
				{
					return global::Sekai.MVPlayer.MVSelectionSettings.IsPublished(x.publishedAt, currentTime);
				}).ToArray();
			}
			return global::System.Array.Empty<global::Sekai.ApiData.MasterMusicCategory>();
		}

		internal global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMusicCategory> GetMusicCategoryEntries(int musicId)
		{
			if (cachedMaster.musicCategories != null)
			{
				BuildMusicCategoryMapIfNeeded();
				if (!_musicCategoryMap.TryGetValue(musicId, out var value))
				{
					return global::System.Array.Empty<global::Sekai.ApiData.MasterMusicCategory>();
				}
				return value;
			}
			return global::System.Array.Empty<global::Sekai.ApiData.MasterMusicCategory>();
		}

		public global::System.Collections.Generic.List<global::Sekai.MusicCategory> GetPublishedMusicCategoryNames(int musicId)
		{
			global::Sekai.ApiData.MasterMusicCategory[] publishedMusicCategories = GetPublishedMusicCategories(musicId);
			global::System.Collections.Generic.List<global::Sekai.MusicCategory> list = new global::System.Collections.Generic.List<global::Sekai.MusicCategory>();
			if (publishedMusicCategories.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					if (global::System.Enum.TryParse<MusicCategory>(publishedMusicCategories[(nint)num].musicCategoryName, out var result) && !list.Contains(result))
					{
						list.Add(result);
					}
					if (num2 + 1 >= publishedMusicCategories.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				list.Sort();
				return list;
			}
			list.Sort();
			return list;
		}

		private void BuildMusicCategoryMapIfNeeded()
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMusicCategory>> musicCategoryMap = _musicCategoryMap;
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (musicCategoryMap != null && _musicCategoryMapSource == cachedMaserDataAll.musicCategories)
			{
				return;
			}
			_musicCategoryMapSource = cachedMaserDataAll.musicCategories;
			_musicCategoryMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMusicCategory>>(_musicCategoryMapSource.Length);
			global::Sekai.ApiData.MasterMusicCategory[] musicCategoryMapSource = _musicCategoryMapSource;
			if (musicCategoryMapSource.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.MasterMusicCategory masterMusicCategory = musicCategoryMapSource[(nint)num];
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMusicCategory> list;
				if (_musicCategoryMap.TryGetValue(masterMusicCategory.musicId, out var value))
				{
					list = value;
				}
				else
				{
					list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMusicCategory>();
					_musicCategoryMap[masterMusicCategory.musicId] = list;
				}
				list.Add(masterMusicCategory);
				if (num2 + 1 >= musicCategoryMapSource.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public bool CheckExistMasterMusicAssetVariant(MasterMusicAll musicAll, MusicAssetType type)
		{
			bool flag;
			if (cachedMaster.musicAssetVariants != null)
			{
				MasterMusicVocal[] musicVocals = musicAll.musicVocals;
				if (musicVocals.Length < 1)
				{
					flag = false;
				}
				else
				{
					long num = 0L;
					while (true)
					{
						MasterMusicVocal vocal = musicVocals[(nint)num];
						flag = cachedMaster.musicAssetVariants.Any((MasterMusicAssetVariant x) =>
						{
							MasterMusicVocal masterMusicVocal = vocal;
							return x.musicVocalId == masterMusicVocal.id && x.MusicAssetType == type;
						});
						if (flag || num + 1L >= musicVocals.Length)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		public MasterLimitedTitleScreen[] GetMasterLimitedTitles()
		{
			return cachedMaster.limitedTitleScreens;
		}

		public MasterGachaTabParent[] GetMasterGachaTabParents()
		{
			
		 return default; }

		public bool ExistsMasterGachaTabChild(int id)
		{
			
			
		 return default; }

		public MasterCustomProfileGachaTabParent[] GetMasterCustomProfileGachaTabParents()
		{
			return cachedMaster.customProfileGachaTabs.Values.ToArray();
		}

		public MasterPaidVirtualLive[] GetMasterPaidVirtualLives()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive> paidVirtualLiveMap = cachedMaster.paidVirtualLiveMap;
			if (paidVirtualLiveMap != null)
			{
				return paidVirtualLiveMap.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPaidVirtualLive[]がnullです");
			return null;
		}

		public MasterPaidVirtualLive[] GetMasterPaidVirtualLivesByVirtualLiveId(int virtualLiveId)
		{
			int virtualLiveId2 = virtualLiveId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive> paidVirtualLiveMap = cachedMaster.paidVirtualLiveMap;
			if (paidVirtualLiveMap != null)
			{
				return paidVirtualLiveMap.Values.Where((MasterPaidVirtualLive live) => live.virtualLiveId == virtualLiveId2).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPaidVirtualLive[]がnullです virtualLiveId: {virtualLiveId}");
			return null;
		}

		public MasterPaidVirtualLive GetMasterPaidVirtualLive(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive> paidVirtualLiveMap = cachedMaster.paidVirtualLiveMap;
			string formatMessage;
			if (paidVirtualLiveMap != null)
			{
				if (paidVirtualLiveMap.ContainsKey(id))
				{
					return cachedMaster.paidVirtualLiveMap[id];
				}
				formatMessage = $"MasterPaidVirtualLiveがnullです id: {id}";
			}
			else
			{
				formatMessage = $"MasterPaidVirtualLiveがnullです id: {id}";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			return null;
		}

		public MasterStreamingLiveArchive[] GetMasterStreamingLiveArchives()
		{
			return cachedMaster.streamingLiveArchives;
		}

		public MasterStreamingLiveArchive GetMasterStreamingLiveArchiveByVirtualLiveIdAndPart(int virtualLiveId, int virtualLivePart)
		{
			if (cachedMaster.streamingLiveArchives.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterStreamingLiveArchiveがnullです virtualLiveId: {virtualLiveId}");
				return null;
			}
			return cachedMaster.streamingLiveArchives.FirstOrDefault((MasterStreamingLiveArchive master) => master.virtualLiveId == virtualLiveId && master.virtualLivePart == virtualLivePart);
		}

		public MasterStreamingLiveArchive GetMasterStreamingLiveArchive(int id)
		{
			if (cachedMaster.streamingLiveArchives.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterStreamingLiveArchiveがnullです id: {id}");
				return null;
			}
			return cachedMaster.streamingLiveArchives.FirstOrDefault((MasterStreamingLiveArchive master) => master.id == id);
		}

		public MasterPaidVirtualLiveShopItem GetMasterPaidVirtualLiveShopItem(int id)
		{
			return cachedMaster.paidVirtualLiveShopItems.FirstOrDefault((MasterPaidVirtualLiveShopItem master) => master.id == id);
		}

		public MasterPaidVirtualLiveShopItem[] GetMasterPaidVirtualLiveShopItems()
		{
			return cachedMaster.paidVirtualLiveShopItems;
		}

		public MasterStreamingLiveCategory GetMasterStreamingLiveCategory(int id)
		{
			return cachedMaster.streamingLiveCategory.FirstOrDefault((MasterStreamingLiveCategory master) => master.id == id);
		}

		public MasterPaidVirtualLiveShopItemGroup[] GetMasterPaidVirtualLiveShopItemGroups()
		{
			return cachedMaster.paidVirtualLiveShopItemGroups;
		}

		public MasterPaidVirtualLiveShopItemGroup GetMasterPaidVirtualLiveShopItemGroup(int id)
		{
			return cachedMaster.paidVirtualLiveShopItemGroups.FirstOrDefault((MasterPaidVirtualLiveShopItemGroup item) => item.id == id);
		}

		public MasterUnitProfile[] GetUnitProfileTabs()
		{
			return cachedMaster.unitProfiles.Values.ToArray();
		}

		public global::Sekai.ApiData.MasterWorldBloom GetMasterWorldBloom(int id)
		{
			return cachedMaster.worldBlooms.FirstOrDefault((global::Sekai.ApiData.MasterWorldBloom x) => x.id == id);
		}

		public global::Sekai.ApiData.MasterWorldBloom GetMasterWorldBloomByEventIdAndCharacterId(int eventId, int gameCharacterId)
		{
			return cachedMaster.worldBlooms.FirstOrDefault((global::Sekai.ApiData.MasterWorldBloom x) => x.eventId == eventId && x.gameCharacterId == gameCharacterId);
		}

		public global::Sekai.ApiData.MasterWorldBloom GetMasterWorldBloomByEventIdAndChapterNo(int eventId, int chapterNo)
		{
			return cachedMaster.worldBlooms.FirstOrDefault((global::Sekai.ApiData.MasterWorldBloom x) => x.eventId == eventId && x.chapterNo == chapterNo);
		}

		public global::Sekai.ApiData.MasterWorldBloom[] GetMasterWorldBloomAll()
		{
			return cachedMaster.worldBlooms;
		}

		public global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] GetMasterWorldBloomSupportDeckBonusAll()
		{
			return cachedMaster.worldBloomSupportDeckBonuses;
		}

		public global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus GetMasterWorldBloomSupportDeckBonus(CardRarityType cardRarityType)
		{
			return cachedMaster.worldBloomSupportDeckBonuses.FirstOrDefault((global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus x) => x.CardRarityType == cardRarityType);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus GetMasterWorldBloomSupportDeckUnitEventLimitedBonus(int eventId, int gameCharacterId, int cardId)
		{
			return cachedMaster.worldBloomSupportDeckUnitEventLimitedBonuses.FirstOrDefault((global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus x) => x.eventId == eventId && x.gameCharacterId == gameCharacterId && x.cardId == cardId);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterLimitedTimeMusic[] GetAllMasterLimitedTimeMusics()
		{
			return cachedMaster.limitedTimeMusics;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterLimitedTimeMusic GetMasterLimitedTimeMusic(int musicId)
		{
			global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics = cachedMaster.limitedTimeMusics;
			global::Sekai.ApiData.MasterLimitedTimeMusic masterLimitedTimeMusic;
			if (limitedTimeMusics != null)
			{
				if (limitedTimeMusics.Length == 0)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLimitedTimeMusicが存在しません");
					masterLimitedTimeMusic = null;
				}
				else
				{
					masterLimitedTimeMusic = limitedTimeMusics.FirstOrDefault((global::Sekai.ApiData.MasterLimitedTimeMusic limitedTimeMusic) => limitedTimeMusic.musicId == musicId);
					if (masterLimitedTimeMusic == null)
					{
						global::CP.LogUtility.LogError($"指定されたMasterLimitedTimeMusicが存在しません > {musicId}");
						masterLimitedTimeMusic = null;
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterLimitedTimeMusicが存在しません");
				masterLimitedTimeMusic = null;
			}
			return masterLimitedTimeMusic;
		}

		public global::Sekai.ApiData.MasterMusicSoundTrack GetMasterMusicSoundTrack(int musicSoundTrackId)
		{
			int musicSoundTrackId2 = musicSoundTrackId;
			global::Sekai.ApiData.MasterMusicSoundTrack[] musicSoundTracks = cachedMaster.musicSoundTracks;
			int num;
			global::Sekai.ApiData.MasterMusicSoundTrack masterMusicSoundTrack;
			if (musicSoundTracks == null)
			{
				num = musicSoundTrackId;
			}
			else
			{
				masterMusicSoundTrack = musicSoundTracks.FirstOrDefault((global::Sekai.ApiData.MasterMusicSoundTrack x) => x.id == musicSoundTrackId2);
				if (masterMusicSoundTrack != null)
				{
					return masterMusicSoundTrack;
				}
				num = musicSoundTrackId2;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMusicSoundTrackが見つかりません musicSoundTrackId: {num}");
			masterMusicSoundTrack = null;
			return masterMusicSoundTrack;
		}

		public global::Sekai.ApiData.MasterMusicSoundTrackCategory GetMasterMusicSoundTrackCategory(int categoryId)
		{
			return cachedMaster.musicSoundTrackCategories?.FirstOrDefault((global::Sekai.ApiData.MasterMusicSoundTrackCategory x) => x.id == categoryId);
		}

		public MasterVirtualLiveCheerMessageRelation[] GetVirtualLiveCheerMessageRelationByGroupId(int id)
		{
			int id2 = id;
			MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations = cachedMaster.virtualLiveCheerMessageRelations;
			if (virtualLiveCheerMessageRelations != null)
			{
				return virtualLiveCheerMessageRelations.Where((MasterVirtualLiveCheerMessageRelation master) => master.groupId == id2).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterVirtualLiveCheerMessageRelation[]がnullです id: {id}");
			return null;
		}

		public bool ExistsVirtualLiveCheerMessageRelationByVirtualLiveCheerMessageId(int id)
		{
			return cachedMaster.virtualLiveCheerMessageRelations?.Any((MasterVirtualLiveCheerMessageRelation master) => master.virtualLiveCheerMessageId == id) ?? false;
		}

		public bool ExistsVirtualLiveCheerMessageRelation(int virtualLiveCheerMessageId, MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations)
		{
			if (virtualLiveCheerMessageRelations.IsNullOrEmpty())
			{
				return false;
			}
			return virtualLiveCheerMessageRelations.Any((MasterVirtualLiveCheerMessageRelation master) => master.virtualLiveCheerMessageId == virtualLiveCheerMessageId);
		}

		public bool ExistsVirtualItemRelation(int virtualLiveItemId, MasterVirtualItemRelation[] virtualItemRelations)
		{
			if (virtualItemRelations.IsNullOrEmpty())
			{
				return false;
			}
			return virtualItemRelations.Any((MasterVirtualItemRelation master) => master.virtualItemId == virtualLiveItemId);
		}

		public MasterVirtualItemRelation[] GetVirtualItemRelationsByGroupId(int id)
		{
			int id2 = id;
			MasterVirtualItemRelation[] virtualItemRelations = cachedMaster.virtualItemRelations;
			if (virtualItemRelations != null)
			{
				return virtualItemRelations.Where((MasterVirtualItemRelation master) => master.groupId == id2).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterVirtualItemRelation[]がnullです id: {id}");
			return null;
		}

		public MasterAnother3dmvCutIn GetAnother3DMVCutIn(int id)
		{
			MasterAnother3dmvCutIn[] another3dmvCutIns = cachedMaster.another3dmvCutIns;
			MasterAnother3dmvCutIn masterAnother3dmvCutIn;
			if (another3dmvCutIns != null)
			{
				int num = another3dmvCutIns.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						masterAnother3dmvCutIn = another3dmvCutIns[(nint)num2];
						if (masterAnother3dmvCutIn.id == id)
						{
							break;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAnother3dmvCutInがnullです id: {id}");
						masterAnother3dmvCutIn = null;
						break;
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAnother3dmvCutInがnullです id: {id}");
					masterAnother3dmvCutIn = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAnother3dmvCutInがnullです id: {id}");
				masterAnother3dmvCutIn = null;
			}
			return masterAnother3dmvCutIn;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.MasterAnother3dmvCutIn> GetAnother3DMVCutInsByCardId(int cardId)
		{
			return cachedMaster?.another3dmvCutIns?.Where((MasterAnother3dmvCutIn x) => x.cardId == cardId);
		}

		/// <summary>ReSekai: all of one song (MVSpecialCuts).</summary>
		public global::System.Collections.Generic.IEnumerable<global::Sekai.MasterAnother3dmvCutIn> GetAnother3DMVCutInsByMusicId(int musicId)
		{
			return (cachedMaster?.another3dmvCutIns ?? new MasterAnother3dmvCutIn[0]).Where((MasterAnother3dmvCutIn x) => x.musicId == musicId);
		}

		public MasterAnother3dmvCutIn GetAnother3DMVCutInByCardIdAndMusicId(int cardId, int musicId)
		{
			MasterAnother3dmvCutIn[] another3dmvCutIns = cachedMaster.another3dmvCutIns;
			MasterAnother3dmvCutIn masterAnother3dmvCutIn;
			if (another3dmvCutIns != null)
			{
				int num = another3dmvCutIns.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						masterAnother3dmvCutIn = another3dmvCutIns[(nint)num2];
						if (masterAnother3dmvCutIn.cardId == cardId && masterAnother3dmvCutIn.musicId == musicId)
						{
							break;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						masterAnother3dmvCutIn = null;
						break;
					}
				}
				else
				{
					masterAnother3dmvCutIn = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterAnother3dmvCutInがnullです cardId: {cardId}");
				masterAnother3dmvCutIn = null;
			}
			return masterAnother3dmvCutIn;
		}

		public global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[] GetWorldBloomChapterRankingRewardRangesByGameCharacterIdAndEventId(int eventId, int gameCharacterId)
		{
			int eventId2 = eventId;
			global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[] worldBloomChapterRankingRewardRanges = cachedMaster.worldBloomChapterRankingRewardRanges;
			if (worldBloomChapterRankingRewardRanges != null)
			{
				return worldBloomChapterRankingRewardRanges.Where((global::Sekai.ApiData.MasterWorldBloomRankingRewardRange master) => master.eventId == eventId2 && master.gameCharacterId == gameCharacterId).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterWorldBloomRankingRewardRange[]がnullです eventId: {eventId}");
			return null;
		}

		public MasterSubGameCharacter GetMasterSubGameCharacter(int subGameCharacterId)
		{
			return cachedMaster.subGameCharacters?.FirstOrDefault((MasterSubGameCharacter subGameCharacter) => subGameCharacter.id == subGameCharacterId);
		}

		public bool ExistsSubGameCharacter(int subGameCharacterId)
		{
			return cachedMaster.subGameCharacters?.Any((MasterSubGameCharacter subGameCharacter) => subGameCharacter.id == subGameCharacterId) ?? false;
		}

		public MasterCardExtra[] GetAllCardExtras()
		{
			return cachedMaster.cardExtras?.ToArray();
		}

		public MasterCardExtra GetCardExtraByCardId(int cardId)
		{
			return cachedMaster.cardExtras?.Where((MasterCardExtra extra) => extra.cardId == cardId).ToList()?.FirstOrDefault();
		}

		public MasterCardExtra GetCardExtra(int id)
		{
			return cachedMaster.cardExtras?.FirstOrDefault((MasterCardExtra extra) => extra.id == id);
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterCharacterArchiveVoice> GetMasterCharacterArchiveVoices()
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice> characterArchiveVoices = cachedMaserDataAll.characterArchiveVoices;
				if (characterArchiveVoices == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterCharacterArchiveVoiceがnullです");
					return null;
				}
				return characterArchiveVoices.Values.ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterCharacterArchiveVoiceがnullです");
			return null;
		}

		public global::Sekai.ApiData.MasterCharacterArchiveVoice GetMasterCharacterArchiveVoice(int characterArchiveVoiceId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			object[] args;
			string formatMessage;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice> characterArchiveVoices = cachedMaserDataAll.characterArchiveVoices;
				if (characterArchiveVoices == null)
				{
					args = global::System.Array.Empty<object>();
					formatMessage = "characterArchiveVoicesがnullです";
				}
				else
				{
					if (characterArchiveVoices.ContainsKey(characterArchiveVoiceId))
					{
						return cachedMaster.characterArchiveVoices[characterArchiveVoiceId];
					}
					formatMessage = $"指定されたMasterCharacterArchiveVoiceが存在しません > id : {characterArchiveVoiceId}";
					args = global::System.Array.Empty<object>();
				}
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "characterArchiveVoicesがnullです";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage, args);
			return null;
		}

		

		public global::Sekai.ApiData.MasterCharacterArchiveVoiceTag GetMasterCharacterArchiveVoiceTag(int characterArchiveVoiceTagId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			object[] args;
			string formatMessage;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag> characterArchiveVoiceTags = cachedMaserDataAll.characterArchiveVoiceTags;
				if (characterArchiveVoiceTags == null)
				{
					args = global::System.Array.Empty<object>();
					formatMessage = "characterArchiveVoiceTagsがnullです";
				}
				else
				{
					if (characterArchiveVoiceTags.ContainsKey(characterArchiveVoiceTagId))
					{
						return cachedMaster.characterArchiveVoiceTags[characterArchiveVoiceTagId];
					}
					formatMessage = $"指定されたMasterCharacterArchiveVoiceTagが存在しません > id : {characterArchiveVoiceTagId}";
					args = global::System.Array.Empty<object>();
				}
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "characterArchiveVoiceTagsがnullです";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage, args);
			return null;
		}

		public global::Sekai.ApiData.MasterLiveClearVoice GetMasterLiveClearVoice(int liveClearVoiceId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			object[] args;
			string formatMessage;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice> liveClearVoices = cachedMaserDataAll.liveClearVoices;
				if (liveClearVoices == null)
				{
					args = global::System.Array.Empty<object>();
					formatMessage = "liveClearVoicesがnullです";
				}
				else
				{
					if (liveClearVoices.ContainsKey(liveClearVoiceId))
					{
						return cachedMaster.liveClearVoices[liveClearVoiceId];
					}
					formatMessage = $"指定されたMasterLiveClearVoiceが存在しません > id : {liveClearVoiceId}";
					args = global::System.Array.Empty<object>();
				}
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "liveClearVoicesがnullです";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage, args);
			return null;
		}

		public global::Sekai.ApiData.MasterLiveClearVoice[] GetMasterLiveClearVoice(int gameCharacterUnitId, LiveClearVoiceType liveClearVoiceType, bool isNextGrade)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice> liveClearVoices = cachedMaserDataAll.liveClearVoices;
				if (liveClearVoices == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "liveClearVoicesがnullです");
					return null;
				}
				return liveClearVoices.Values.Where((global::Sekai.ApiData.MasterLiveClearVoice voice) => voice.gameCharacterUnitId == gameCharacterUnitId && voice.liveClearVoiceType == liveClearVoiceType.ToString() && voice.isNextGrade == isNextGrade).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "liveClearVoicesがnullです");
			return null;
		}

		public MasterAreaSpiritWorldTree[] GetMasterAreaSpiritWorldTrees()
		{
			return cachedMaster.areaSpiritWorldTrees;
		}

		public MasterAreaSpiritWorldTree[] GetMasterAreaSpiritWorldTreesInArea(int areaId)
		{
			return (from x in cachedMaster.areaSpiritWorldTrees
				where x.areaId == areaId
				orderby x.seq descending
				select x).ToArray();
		}

		public MasterAreaSpiritWorldTree GetMasterAreaSpiritWorldTree(int id)
		{
			return cachedMaster.areaSpiritWorldTrees.FirstOrDefault((MasterAreaSpiritWorldTree x) => x.id == id);
		}

		public global::Sekai.ApiData.MasterAreaDecoration[] GetMasterAreaDecorationsInArea(int areaId)
		{
			return cachedMaster.areaDecorations?.Where((global::Sekai.ApiData.MasterAreaDecoration x) => x.areaId == areaId).ToArray();
		}

		public global::Sekai.ApiData.MasterAreaDecoration GetMasterAreaDecoration(int id)
		{
			return cachedMaster.areaDecorations?.FirstOrDefault((global::Sekai.ApiData.MasterAreaDecoration x) => x.id == id);
		}

		public MasterStoryMission[] GetMasterStoryMissions()
		{
			return cachedMaster.storyMissions;
		}

		public MasterAdReward GetMasterAdReward(string type)
		{
			if (!cachedMaster.adRewards.IsNullOrEmpty())
			{
				return cachedMaster.adRewards?.FirstOrDefault((MasterAdReward master) => master.adRewardPlayType.Equals(type) && master.CheckPeriod);
			}
			return null;
		}

		public MasterBillingShopTabParents[] GetBillingShopTabParents()
		{
			MasterBillingShopTabParents[] billingShopTabParents = cachedMaster.billingShopTabParents;
			if (billingShopTabParents == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterBillingShopTabParentsがnullです");
			}
			return billingShopTabParents;
		}

		public MasterBillingShopTabChildren[] GetBillingShopTabChildren()
		{
			MasterBillingShopTabChildren[] billingShopTabChildren = cachedMaster.billingShopTabChildren;
			if (billingShopTabChildren == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterBillingShopTabChildrenがnullです");
			}
			return billingShopTabChildren;
		}

		public global::Sekai.ApiData.MasterSerialCodeCampaign GetSerialCodeCampaign(int serialCodeCampaignId)
		{
			global::Sekai.ApiData.MasterSerialCodeCampaign[] serialCodeCampaigns = cachedMaster.serialCodeCampaigns;
			string formatMessage;
			object[] args;
			if (serialCodeCampaigns != null)
			{
				if (!serialCodeCampaigns.All((global::Sekai.ApiData.MasterSerialCodeCampaign serialCodeCampaign) => serialCodeCampaign.id != serialCodeCampaignId))
				{
					return cachedMaster.serialCodeCampaigns.First((global::Sekai.ApiData.MasterSerialCodeCampaign serialCodeCampaign) => serialCodeCampaign.id == serialCodeCampaignId);
				}
				formatMessage = $"指定されたMasterSerialCodeCampaignが存在しません > serialCodeCampaignId : {serialCodeCampaignId}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterSerialCodeCampaignがnullです";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		public global::Sekai.ApiData.MasterSerialCodeItem[] GetSerialCodeItems()
		{
			global::Sekai.ApiData.MasterSerialCodeItem[] serialCodeItems = cachedMaster.serialCodeItems;
			if (serialCodeItems == null)
			{
				global::CP.LogUtility.LogError("MasterSerialCodeItemがnullです");
			}
			return serialCodeItems;
		}

		public global::Sekai.ApiData.MasterSerialCodeItem GetSerialCodeItem(int serialCodeItemId)
		{
			global::Sekai.ApiData.MasterSerialCodeItem[] serialCodeItems = cachedMaster.serialCodeItems;
			string formatMessage;
			object[] args;
			if (serialCodeItems != null)
			{
				if (!serialCodeItems.All((global::Sekai.ApiData.MasterSerialCodeItem serialCodeItem) => serialCodeItem.id != serialCodeItemId))
				{
					return cachedMaster.serialCodeItems.First((global::Sekai.ApiData.MasterSerialCodeItem serialCodeItem) => serialCodeItem.id == serialCodeItemId);
				}
				formatMessage = $"指定されたMasterSerialCodeItemが存在しません > serialCodeItemId : {serialCodeItemId}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterSerialCodeItemがnullです";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		public MasterVirtualShopItemFirstPurchaseBonus GetVirtualShopItemFirstPurchaseBonus(int id)
		{
			int id2 = id;
			MasterVirtualShopItemFirstPurchaseBonus[] virtualShopItemFirstPurchaseBonuses = cachedMaster.virtualShopItemFirstPurchaseBonuses;
			int num;
			MasterVirtualShopItemFirstPurchaseBonus masterVirtualShopItemFirstPurchaseBonus;
			if (virtualShopItemFirstPurchaseBonuses == null)
			{
				num = id;
			}
			else
			{
				masterVirtualShopItemFirstPurchaseBonus = virtualShopItemFirstPurchaseBonuses.FirstOrDefault((MasterVirtualShopItemFirstPurchaseBonus bonus) => bonus.id == id2);
				if (masterVirtualShopItemFirstPurchaseBonus != null)
				{
					return masterVirtualShopItemFirstPurchaseBonus;
				}
				num = id2;
			}
			global::CP.LogUtility.LogError($"MasterVirtualShopItemFirstPurchaseBonusが見つかりません id: {num}");
			masterVirtualShopItemFirstPurchaseBonus = null;
			return masterVirtualShopItemFirstPurchaseBonus;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCustomProfileGachaShop[] GetMasterCustomProfileGachaShops()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileGachaShop> customProfileGachaShops = cachedMaster.customProfileGachaShops;
			if (customProfileGachaShops != null)
			{
				return customProfileGachaShops.Values.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterCustomProfileGachaShopがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCustomProfileGachaShop GetMasterCustomProfileGachaShop(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileGachaShop> customProfileGachaShops = cachedMaster.customProfileGachaShops;
			string formatMessage;
			object[] args;
			if (customProfileGachaShops != null)
			{
				if (customProfileGachaShops.ContainsKey(id))
				{
					return cachedMaster.customProfileGachaShops[id];
				}
				formatMessage = $"指定されたMasterCustomProfileGachaShopが存在しません > id : {id}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterCustomProfileGachaShopがnullです";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage, args);
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCollectionShopTab[] GetMasterCollectionShopTabs()
		{
			global::Sekai.ApiData.MasterCollectionShopTab[] collectionShopTabs = cachedMaster.collectionShopTabs;
			if (collectionShopTabs == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterCollectionShopTabがnullです");
			}
			return collectionShopTabs;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[] GetMasterCharacterArchiveMysekaiCharacterTalkGroups()
		{
			global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[] array = cachedMaster?.characterArchiveMysekaiCharacterTalkGroups;
			if (array == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "characterArchiveMysekaiCharacterTalkGroupsが存在しません");
				array = null;
			}
			return array;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag GetMasterCharacterArchiveMysekaiCharacterTalkGroupTag(int id)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[] characterArchiveMysekaiCharacterTalkGroupTags = cachedMaserDataAll.characterArchiveMysekaiCharacterTalkGroupTags;
				if (characterArchiveMysekaiCharacterTalkGroupTags == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "characterArchiveMysekaiCharacterTalkGroupTagが存在しません");
					return null;
				}
				return characterArchiveMysekaiCharacterTalkGroupTags.FirstOrDefault((global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag tag) => tag.id == id);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "characterArchiveMysekaiCharacterTalkGroupTagが存在しません");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterPlayerFrame GetMasterPlayerFrame(int id)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterPlayerFrame[] playerFrames = cachedMaserDataAll.playerFrames;
				if (playerFrames == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFrameがnullです");
					return null;
				}
				return playerFrames.FirstOrDefault((global::Sekai.ApiData.MasterPlayerFrame x) => x.id == id);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFrameがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterPlayerFrame[] GetMasterPlayerFrames()
		{
			global::Sekai.ApiData.MasterPlayerFrame[] array = cachedMaster?.playerFrames;
			if (array == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFrameがnullです");
				array = null;
			}
			return array;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterPlayerFrameGroup[] GetMasterPlayerFrameGroups()
		{
			global::Sekai.ApiData.MasterPlayerFrameGroup[] array = cachedMaster?.playerFrameGroups;
			if (array == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFrameGroupがnullです");
				array = null;
			}
			return array;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterPlayerFrameGroup GetMasterPlayerFrameGroup(int id)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterPlayerFrameGroup[] playerFrameGroups = cachedMaserDataAll.playerFrameGroups;
				if (playerFrameGroups == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFrameGroupがnullです");
					return null;
				}
				return playerFrameGroups.FirstOrDefault((global::Sekai.ApiData.MasterPlayerFrameGroup group) => group.id == id);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFrameGroupがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterPlayerFramePart[] GetMasterPlayerFrameParts()
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterPlayerFramePart[] playerFrameParts = cachedMaserDataAll.playerFrameParts;
				if (playerFrameParts == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFramePartがnullです");
					return null;
				}
				return playerFrameParts.ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFramePartがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterPlayerFramePart GetMasterPlayerFramePart(int id)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterPlayerFramePart[] playerFrameParts = cachedMaserDataAll.playerFrameParts;
				if (playerFrameParts == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFramePartがnullです");
					return null;
				}
				return playerFrameParts.FirstOrDefault((global::Sekai.ApiData.MasterPlayerFramePart part) => part.id == id);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFramePartがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterPlayerFramePart[] GetMasterPlayerFramePartsByGroupId(int playerFrameGroupId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterPlayerFramePart[] playerFrameParts = cachedMaserDataAll.playerFrameParts;
				if (playerFrameParts == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFramePartがnullです");
					return null;
				}
				return playerFrameParts.Where((global::Sekai.ApiData.MasterPlayerFramePart part) => part.playerFrameGroupId == playerFrameGroupId).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFramePartがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterPlayerFramePart GetTargetCharacterMasterPlayerFramePart(int playerFrameGroupId, int gameCharacterId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			global::Sekai.ApiData.MasterPlayerFramePart masterPlayerFramePart;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterPlayerFramePart[] playerFrameParts = cachedMaserDataAll.playerFrameParts;
				if (playerFrameParts != null)
				{
					masterPlayerFramePart = playerFrameParts.FirstOrDefault((global::Sekai.ApiData.MasterPlayerFramePart part) => part.playerFrameGroupId == playerFrameGroupId && part.gameCharacterId == gameCharacterId);
					if (masterPlayerFramePart == null)
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterPlayerFramePartが見つかりません playerFrameGroupId: {playerFrameGroupId}, gameCharacterId: {gameCharacterId}");
						masterPlayerFramePart = null;
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFramePartがnullです");
					masterPlayerFramePart = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterPlayerFramePartがnullです");
				masterPlayerFramePart = null;
			}
			return masterPlayerFramePart;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterWorldBloomCostume2d GetMasterWorldBloomCostume2D(int eventId, int gameCharacterId)
		{
			global::Sekai.ApiData.MasterWorldBloomCostume2d[] worldBloomCostume2ds = cachedMaster.worldBloomCostume2ds;
			if (worldBloomCostume2ds != null)
			{
				return worldBloomCostume2ds.FirstOrDefault((global::Sekai.ApiData.MasterWorldBloomCostume2d master) => master.eventId == eventId && master.gameCharacterId == gameCharacterId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterWorldBloomCostume2dsがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterEventSkillScoreUpLimit GetMasterEventSkillScoreUpLimit(int eventId)
		{
			global::Sekai.ApiData.MasterEventSkillScoreUpLimit[] eventSkillScoreUpLimits = cachedMaster.eventSkillScoreUpLimits;
			if (eventSkillScoreUpLimits != null)
			{
				return eventSkillScoreUpLimits.FirstOrDefault((global::Sekai.ApiData.MasterEventSkillScoreUpLimit master) => master.eventId == eventId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventSkillScoreUpLimitがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterEventCardBonusLimit GetMasterEventCardBonusLimit(int eventId)
		{
			global::Sekai.ApiData.MasterEventCardBonusLimit[] eventCardBonusLimits = cachedMaster.eventCardBonusLimits;
			if (eventCardBonusLimits != null)
			{
				return eventCardBonusLimits.FirstOrDefault((global::Sekai.ApiData.MasterEventCardBonusLimit master) => master.eventId == eventId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventCardBonusLimitがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterEventTotalPowerLimit GetMasterEventTotalPowerLimit(int eventId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit> eventTotalPowerLimits = cachedMaster.eventTotalPowerLimits;
			if (eventTotalPowerLimits != null)
			{
				if (eventTotalPowerLimits.TryGetValue(eventId, out var value))
				{
					return value;
				}
				global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, $"指定されたeventIdのMasterEventTotalPowerLimitが存在しません eventId: {eventId}");
				return null;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventTotalPowerLimitがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterEventHonorBonus GetMasterEventHonorBonus(int eventId, int honorId, int leaderGameCharacterId)
		{
			global::Sekai.ApiData.MasterEventHonorBonus[] eventHonorBonuses = cachedMaster.eventHonorBonuses;
			if (eventHonorBonuses != null)
			{
				return eventHonorBonuses.FirstOrDefault((global::Sekai.ApiData.MasterEventHonorBonus master) => master.eventId == eventId && master.leaderGameCharacterId == leaderGameCharacterId && master.honorId == honorId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventHonorBonusがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterEventBreakTime GetMasterEventBreakTime(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime> eventBreakTimes = cachedMaster.eventBreakTimes;
			object[] args;
			string formatMessage;
			if (eventBreakTimes != null)
			{
				if (eventBreakTimes.ContainsKey(id))
				{
					return cachedMaster.eventBreakTimes[id];
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterEventBreakTimeが見つかりません id: {id}";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterEventBreakTimeがnullです";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage, args);
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina> GetMasterEventBreakTimeMysekaiStaminas(int eventBreakTimeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>> eventBreakTimeMysekaiStaminas = cachedMaster.eventBreakTimeMysekaiStaminas;
			if (eventBreakTimeMysekaiStaminas != null)
			{
				if (!eventBreakTimeMysekaiStaminas.ContainsKey(eventBreakTimeId))
				{
					return new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>();
				}
				return cachedMaster.eventBreakTimeMysekaiStaminas[eventBreakTimeId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventBreakTimeMysekaiStaminaがnullです");
			return new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>();
		}

		public global::Sekai.ApiData.MasterWorldBloomCostume2d GetMasterWorldBloomCostume2D(int gameCharacterId)
		{
			global::Sekai.ApiData.MasterWorldBloomCostume2d[] worldBloomCostume2ds = cachedMaster.worldBloomCostume2ds;
			if (worldBloomCostume2ds != null)
			{
				return worldBloomCostume2ds.FirstOrDefault((global::Sekai.ApiData.MasterWorldBloomCostume2d master) => master.gameCharacterId == gameCharacterId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterWorldBloomCostume2dsがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayParty[] GetMasterBirthdayParties()
		{
			global::Sekai.ApiData.MasterBirthdayParty[] array = cachedMaster?.birthdayParties;
			if (array == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartiesが存在しません");
				array = null;
			}
			return array;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayPartyScenario GetMasterBirthdayScenario(int masterBirthdayPartyId, int seq)
		{
			return cachedMaster.birthdayPartyScenarios.FirstOrDefault((global::Sekai.ApiData.MasterBirthdayPartyScenario masterBirthdayPartyScenario) => masterBirthdayPartyScenario.birthdayPartyId == masterBirthdayPartyId && masterBirthdayPartyScenario.seq == seq);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayParty GetMasterBirthdayParty(int id)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayParty[] birthdayParties = cachedMaserDataAll.birthdayParties;
				if (birthdayParties != null)
				{
					masterBirthdayParty = birthdayParties.FirstOrDefault((global::Sekai.ApiData.MasterBirthdayParty birthdayParty) => birthdayParty.id == id);
					if (masterBirthdayParty == null)
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"指定されたMasterBirthdayPartyが存在しません > id : {id}");
						masterBirthdayParty = null;
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartiesが存在しません");
					masterBirthdayParty = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartiesが存在しません");
				masterBirthdayParty = null;
			}
			return masterBirthdayParty;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayParty[] GetMasterBirthdayPartiesInSession()
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayParty[] birthdayParties = cachedMaserDataAll.birthdayParties;
				if (birthdayParties == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartiesが存在しません");
					return null;
				}
				return birthdayParties.Where((global::Sekai.ApiData.MasterBirthdayParty master) => TimeUtility.IsWithinCurrentTime(master.startAt, master.closedAt)).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartiesが存在しません");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayParty[] GetMasterBirthdayPartiesInMysekaiJoinTime()
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayParty[] birthdayParties = cachedMaserDataAll.birthdayParties;
				if (birthdayParties == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartiesが存在しません");
					return null;
				}
				
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartiesが存在しません");
			return null;
		}

		public global::Sekai.ApiData.MasterBirthdayParty[] GetMasterBirthdayPartyWithinTime(long targetTime)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayParty[] birthdayParties = cachedMaserDataAll.birthdayParties;
				if (birthdayParties == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartiesが存在しません");
					return null;
				}
				return birthdayParties.Where((global::Sekai.ApiData.MasterBirthdayParty birthdayParty) => TimeUtility.IsWithinTime(targetTime, birthdayParty.startAt, birthdayParty.closedAt)).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartiesが存在しません");
			return null;
		}

		public global::Sekai.ApiData.MasterBirthdayParty[] GetCurrentMasterBirthdayPartyByMysekaiLoginTime()
		{
			long mysekaiLoginTime;
			if ((mysekaiLoginTime = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentJoinSceneTimeStamp) != 0L)
			{
				return cachedMaster.birthdayParties.Where((global::Sekai.ApiData.MasterBirthdayParty birthdayParty) => TimeUtility.IsWithinTime(mysekaiLoginTime, birthdayParty.startAt, birthdayParty.closedAt)).ToArray();
			}
			return global::System.Array.Empty<global::Sekai.ApiData.MasterBirthdayParty>();
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] GetMasterBirthdayPartyDeliveryRewards()
		{
			global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] array = cachedMaster?.birthdayPartyDeliveryRewards;
			if (array == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyDeliveryRewardsが存在しません");
				array = null;
			}
			return array;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] GetMasterBirthdayPartyDeliveryRewardsByPartyId(int birthdayPartyId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] birthdayPartyDeliveryRewards = cachedMaserDataAll.birthdayPartyDeliveryRewards;
				if (birthdayPartyDeliveryRewards == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyDeliveryRewardsが存在しません");
					return null;
				}
				return birthdayPartyDeliveryRewards.Where((global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward master) => master.birthdayPartyId == birthdayPartyId).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyDeliveryRewardsが存在しません");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] GetMasterBirthdayPartyDeliveryTotalRewardsByPartyId(int birthdayPartyId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] birthdayPartyDeliveryTotalRewards = cachedMaserDataAll.birthdayPartyDeliveryTotalRewards;
				if (birthdayPartyDeliveryTotalRewards == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyDeliveryTotalRewardsが存在しません");
					return null;
				}
				return birthdayPartyDeliveryTotalRewards.Where((global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward master) => master.birthdayPartyId == birthdayPartyId).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyDeliveryTotalRewardsが存在しません");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[] GetMasterBirthdayPartyDeliveryPointBonusesByPartyId(int birthdayPartyId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[] birthdayPartyDeliveryPointBonuses = cachedMaserDataAll.birthdayPartyDeliveryPointBonuses;
				if (birthdayPartyDeliveryPointBonuses == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyDeliveryPointBonusesが存在しません");
					return null;
				}
				return birthdayPartyDeliveryPointBonuses.Where((global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus master) => master.birthdayPartyId == birthdayPartyId).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyDeliveryPointBonusesが存在しません");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] GetMasterBirthdayPartyMysekaiFixturesByPartyId(int birthdayPartyId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] birthdayPartyMysekaiFixtures = cachedMaserDataAll.birthdayPartyMysekaiFixtures;
				if (birthdayPartyMysekaiFixtures == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyMysekaiFixturesが存在しません");
					return null;
				}
				return birthdayPartyMysekaiFixtures.Where((global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture master) => master.birthdayPartyId == birthdayPartyId).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyMysekaiFixturesが存在しません");
			return null;
		}

		public global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture GetMasterBirthdayPartyMysekaiFixtureByFixtureId(int fixtureId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] birthdayPartyMysekaiFixtures = cachedMaserDataAll.birthdayPartyMysekaiFixtures;
				if (birthdayPartyMysekaiFixtures == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyMysekaiFixturesが存在しません");
					return null;
				}
				return birthdayPartyMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture master) => master.mysekaiFixtureId == fixtureId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyMysekaiFixturesが存在しません");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterBirthdayPartyScenario[] GetMasterBirthdayPartyScenariosByPartyId(int birthdayPartyId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll != null)
			{
				global::Sekai.ApiData.MasterBirthdayPartyScenario[] birthdayPartyScenarios = cachedMaserDataAll.birthdayPartyScenarios;
				if (birthdayPartyScenarios == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyScenariosが存在しません");
					return null;
				}
				return birthdayPartyScenarios.Where((global::Sekai.ApiData.MasterBirthdayPartyScenario master) => master.birthdayPartyId == birthdayPartyId).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "birthdayPartyScenariosが存在しません");
			return null;
		}

		public global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit GetMasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit(int eventId)
		{
			global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[] eventMysekaiFixtureGameCharacterPerformanceBonusLimits = cachedMaster.eventMysekaiFixtureGameCharacterPerformanceBonusLimits;
			if (eventMysekaiFixtureGameCharacterPerformanceBonusLimits != null)
			{
				return eventMysekaiFixtureGameCharacterPerformanceBonusLimits.FirstOrDefault((global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit master) => master.eventId == eventId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimitがnullです");
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterVirtualLiveGroup GetMasterVirtualLiveGroup(int virtualLiveGroupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup> virtualLiveGroups = cachedMaster.virtualLiveGroups;
			string formatMessage;
			object[] args;
			if (virtualLiveGroups != null)
			{
				if (virtualLiveGroups.ContainsKey(virtualLiveGroupId))
				{
					return cachedMaster.virtualLiveGroups[virtualLiveGroupId];
				}
				formatMessage = $"指定されたMasterVirtualLiveGroupが存在しません > {virtualLiveGroupId}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterVirtualLiveGroupがnullです";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem> GetMasterVirtualLiveTransitionItems()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems = cachedMaster.virtualLiveTransitionItems;
			if (virtualLiveTransitionItems == null)
			{
				global::CP.LogUtility.LogError("MasterVirtualLiveTransitionItemがnullです");
			}
			return virtualLiveTransitionItems;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterVirtualLiveTransitionItem GetMasterVirtualLiveTransitionItem(int virtualLiveTransitionItemId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems = cachedMaster.virtualLiveTransitionItems;
			string formatMessage;
			object[] args;
			if (virtualLiveTransitionItems != null)
			{
				if (virtualLiveTransitionItems.ContainsKey(virtualLiveTransitionItemId))
				{
					return cachedMaster.virtualLiveTransitionItems[virtualLiveTransitionItemId];
				}
				formatMessage = $"指定されたMasterVirtualLiveTransitionItemが存在しません > {virtualLiveTransitionItemId}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterVirtualLiveTransitionItemがnullです";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCollaborationMode GetMasterCollaborationMode(int collaborationModeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode> collaborationModes = cachedMaster.collaborationModes;
			object[] args;
			string formatMessage;
			if (collaborationModes != null)
			{
				if (collaborationModes.Count == 0)
				{
					args = global::System.Array.Empty<object>();
					formatMessage = "MasterCollaborationModeが存在しません";
				}
				else
				{
					if (cachedMaster.collaborationModes.ContainsKey(collaborationModeId))
					{
						return cachedMaster.collaborationModes[collaborationModeId];
					}
					formatMessage = $"指定されたMasterCollaborationModeが存在しません > {collaborationModeId}";
					args = global::System.Array.Empty<object>();
				}
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterCollaborationModeが存在しません";
			}
			if (formatMessage == "MasterCollaborationModeが存在しません")
			{
				// SekaiMV: this master data has no collaboration modes at all. Each song in the music cache asked and logged an
				// error with a stack trace (several per opening of the MV list); say it once instead.
				if (!collaborationModesMissingSaid)
				{
					collaborationModesMissingSaid = true;
					global::UnityEngine.Debug.LogWarning("[SekaiMV] " + formatMessage + " (said once)");
				}
				return null;
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		private static bool collaborationModesMissingSaid;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreTag> GetMasterCustomMusicScoreTags()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreTag> customMusicScoreTags = cachedMaster.customMusicScoreTags;
			if (customMusicScoreTags == null)
			{
				global::CP.LogUtility.LogError("MasterCustomMusicScoreTagがnullです");
			}
			return customMusicScoreTags;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCustomMusicScoreTag GetMasterCustomMusicScoreTag(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreTag> customMusicScoreTags = cachedMaster.customMusicScoreTags;
			string formatMessage;
			object[] args;
			if (customMusicScoreTags != null)
			{
				if (customMusicScoreTags.ContainsKey(id))
				{
					return cachedMaster.customMusicScoreTags[id];
				}
				formatMessage = $"指定されたMasterCustomMusicScoreTagが存在しません > id : {id}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterCustomMusicScoreTagがnullです";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel> GetMasterCustomMusicScoreDifficultyPlayLevels()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel> customMusicScoreDifficultyPlayLevels = cachedMaster.customMusicScoreDifficultyPlayLevels;
			if (customMusicScoreDifficultyPlayLevels == null)
			{
				global::CP.LogUtility.LogError("MasterCustomMusicScoreDifficultyPlayLevelがnullです");
			}
			return customMusicScoreDifficultyPlayLevels;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile> GetMasterCustomMusicScoreOfficialCreatorProfiles()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile> customMusicScoreOfficialCreatorProfiles = cachedMaster.customMusicScoreOfficialCreatorProfiles;
			if (customMusicScoreOfficialCreatorProfiles == null)
			{
				global::CP.LogUtility.LogError("MasterCustomMusicScoreOfficialCreatorProfileがnullです");
			}
			return customMusicScoreOfficialCreatorProfiles;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile GetMasterCustomMusicScoreOfficialCreatorProfile(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile> customMusicScoreOfficialCreatorProfiles = cachedMaster.customMusicScoreOfficialCreatorProfiles;
			string formatMessage;
			object[] args;
			if (customMusicScoreOfficialCreatorProfiles != null)
			{
				if (customMusicScoreOfficialCreatorProfiles.ContainsKey(id))
				{
					return cachedMaster.customMusicScoreOfficialCreatorProfiles[id];
				}
				formatMessage = $"指定されたMasterCustomMusicScoreOfficialCreatorProfileが存在しません > id : {id}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterCustomMusicScoreOfficialCreatorProfileがnullです";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator> GetMasterCustomMusicScoreOfficialCreators()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator> customMusicScoreOfficialCreators = cachedMaster.customMusicScoreOfficialCreators;
			if (customMusicScoreOfficialCreators == null)
			{
				global::CP.LogUtility.LogError("MasterCustomMusicScoreOfficialCreatorがnullです");
			}
			return customMusicScoreOfficialCreators;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator GetMasterCustomMusicScoreOfficialCreator(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator> customMusicScoreOfficialCreators = cachedMaster.customMusicScoreOfficialCreators;
			string formatMessage;
			object[] args;
			if (customMusicScoreOfficialCreators != null)
			{
				if (customMusicScoreOfficialCreators.ContainsKey(id))
				{
					return cachedMaster.customMusicScoreOfficialCreators[id];
				}
				formatMessage = $"指定されたMasterCustomMusicScoreOfficialCreatorが存在しません > id : {id}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "MasterCustomMusicScoreOfficialCreatorがnullです";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator GetMasterCustomMusicScoreOfficialCreatorByScoreId(string scoreId)
		{
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll.customMusicScoreOfficialCreators != null)
			{
				if (cachedMaserDataAll.customMusicScoreOfficialCreatorsByScoreId == null)
				{
					cachedMaserDataAll.customMusicScoreOfficialCreatorsByScoreId = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>();
					foreach (global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator value2 in cachedMaster.customMusicScoreOfficialCreators.Values)
					{
						cachedMaster.customMusicScoreOfficialCreatorsByScoreId[value2.scoreId] = value2;
					}
				}
				bool flag = cachedMaster.customMusicScoreOfficialCreatorsByScoreId.TryGetValue(scoreId, out var value);
				return value;
			}
			global::CP.LogUtility.LogError("MasterCustomMusicScoreOfficialCreatorがnullです");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSystemFixture GetMasterSystemFixture(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixture> mysekaiSystemFixtures = cachedMaster.mysekaiSystemFixtures;
			if (mysekaiSystemFixtures != null)
			{
				if (!mysekaiSystemFixtures.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.mysekaiSystemFixtures[id];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSystemFixture GetMasterSystemFixtureByFixtureId(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = GetMasterFixture(fixtureId);
			if (masterFixture != null)
			{
				return GetMasterSystemFixture(masterFixture);
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSystemFixture GetMasterSystemFixture([System.Diagnostics.CodeAnalysis.NotNull] global::Sekai.ApiData.MasterMysekaiFixture mysekaiFixture)
		{
			foreach (global::Sekai.ApiData.MasterMysekaiSystemFixture value in cachedMaster.mysekaiSystemFixtures.Values)
			{
				if (value.mysekaiFixtureId != mysekaiFixture.id)
				{
					continue;
				}
				return value;
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon GetMasterSystemFixtureTypeIcon(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon> mysekaiSystemFixtureTypeIcons = cachedMaster.mysekaiSystemFixtureTypeIcons;
			if (mysekaiSystemFixtureTypeIcons != null)
			{
				if (!mysekaiSystemFixtureTypeIcons.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.mysekaiSystemFixtureTypeIcons[id];
			}
			return null;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiSite[] GetMasterMysekaiSites()
		{
			return cachedMaster.mysekaiSites.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSiteLevel GetMasterMysekaiSiteLevel(int id)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels = cachedMaster.mysekaiSiteLevels;
			int num = mysekaiSiteLevels.Length;
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					masterMysekaiSiteLevel = mysekaiSiteLevels[(nint)num3];
					if (masterMysekaiSiteLevel.id == id)
					{
						break;
					}
					if (num != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					masterMysekaiSiteLevel = null;
					break;
				}
			}
			else
			{
				masterMysekaiSiteLevel = null;
			}
			return masterMysekaiSiteLevel;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiSiteLevel[] GetMysekaiSiteLevels(int mysekaiSiteId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteLevel> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteLevel>();
			global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels = cachedMaster.mysekaiSiteLevels;
			if (mysekaiSiteLevels.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = mysekaiSiteLevels[(nint)num];
					if (masterMysekaiSiteLevel.mysekaiSiteId == mysekaiSiteId)
					{
						list.Add(masterMysekaiSiteLevel);
					}
					if (num2 + 1 >= mysekaiSiteLevels.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		public void GetMysekaiSiteLevels(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteLevel> result, int mysekaiSiteId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels = cachedMaster.mysekaiSiteLevels;
			if (mysekaiSiteLevels.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = mysekaiSiteLevels[(nint)num];
				if (masterMysekaiSiteLevel.mysekaiSiteId == mysekaiSiteId)
				{
					result.Add(masterMysekaiSiteLevel);
				}
				if (num2 + 1 >= mysekaiSiteLevels.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[] GetMasterMysekaiRefreshTimePeriods()
		{
			return cachedMaster.mysekaiRefreshTimePeriods;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiSiteGroup[] GetMasterMysekaiSiteGroup(int id)
		{
			return cachedMaster.mysekaiSiteGroups.Where((global::Sekai.ApiData.MasterMysekaiSiteGroup data) => data.groupId == id).ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiSiteLayout[] GetMasterMysekaiSiteLayouts(int siteLevelId)
		{
			return cachedMaster.mysekaiSiteLayouts.Where((global::Sekai.ApiData.MasterMysekaiSiteLayout data) => data.mysekaiSiteLevelId == siteLevelId).ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixture GetMasterFixture(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixture> mysekaiFixtures = cachedMaster.mysekaiFixtures;
			if (mysekaiFixtures != null && mysekaiFixtures.ContainsKey(id))
			{
				return cachedMaster.mysekaiFixtures[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiFixtureマスタのid:{id}がありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixture> GetMasterFixtures()
		{
			return cachedMaster.mysekaiFixtures?.Values;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor GetMasterFixtureAnotherColor(int fixtureId, int textureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = GetMasterFixture(fixtureId);
			if (masterFixture != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor>.Enumerator enumerator = masterFixture.AnotherColors.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00b7;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00b7:
					if (enumerator.Current.textureId != textureId)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCustomFixture GetMasterCustomFixture(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCustomFixture> mysekaiCustomFixtures = cachedMaster.mysekaiCustomFixtures;
			if (mysekaiCustomFixtures != null)
			{
				if (!mysekaiCustomFixtures.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.mysekaiCustomFixtures[id];
			}
			return null;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiCustomFixture[] GetMasterCustomFixtureList(int fixtureId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCustomFixture> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCustomFixture>();
			foreach (global::Sekai.ApiData.MasterMysekaiCustomFixture value in cachedMaster.mysekaiCustomFixtures.Values)
			{
				if (value.mysekaiFixtureId == fixtureId)
				{
					list.Add(value);
				}
			}
			return list.ToArray();
		}

		

		

		

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSite GetMasterMysekaiSite(int siteId)
		{
			global::Sekai.ApiData.MasterMysekaiSite[] masterMysekaiSites = GetMasterMysekaiSites();
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite;
			if (masterMysekaiSites.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError("サイトマスタの一覧を取得しようとしましたが、中身が空です");
				masterMysekaiSite = null;
			}
			else
			{
				masterMysekaiSite = masterMysekaiSites.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSite a) => a.id == siteId);
				if (masterMysekaiSite == null)
				{
					global::CP.LogUtility.LogError($"サイトマスタが取得できませんでした。SiteType={siteId}");
					masterMysekaiSite = null;
				}
			}
			return masterMysekaiSite;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSite GetMasterMysekaiSite(int id, bool outputErrorLog = true)
		{
			global::Sekai.ApiData.MasterMysekaiSite[] masterMysekaiSites = GetMasterMysekaiSites();
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite;
			if (masterMysekaiSites != null)
			{
				masterMysekaiSite = masterMysekaiSites.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite2) => masterMysekaiSite2.id == id);
				if (masterMysekaiSite == null)
				{
					if (outputErrorLog)
					{
						goto IL_00af;
					}
					masterMysekaiSite = null;
				}
			}
			else
			{
				if (outputErrorLog)
				{
					goto IL_00af;
				}
				masterMysekaiSite = null;
			}
			return masterMysekaiSite;
			IL_00af:
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMysekaiSiteマスタがありません。マスタを確認してください id:{id}");
			masterMysekaiSite = null;
			return masterMysekaiSite;
		}

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiRankRelease GetMasterMysekaiRankRelease(int mysekaiRank)
		{
			return cachedMaster.mysekaiRankReleases.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiRankRelease data) => data.mysekaiRank == mysekaiRank);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiRankRelease GetMasterMysekaiRankReleaseByMysekaiLvId(int mysekaiLvId)
		{
			
		 return default; }

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiRankRelease[] GetMasterMysekaiRankReleases()
		{
			return cachedMaster.mysekaiRankReleases;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiRankRelease[] GetMasterMysekaiRankReleases(int mysekaiRank)
		{
			return cachedMaster.mysekaiRankReleases.Where((global::Sekai.ApiData.MasterMysekaiRankRelease data) => data.mysekaiRank == mysekaiRank).ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiRankRelease[] GetMasterMysekaiRankReleases(int fromMysekaiRank, int toMysekaiRank)
		{
			return cachedMaster.mysekaiRankReleases.Where((global::Sekai.ApiData.MasterMysekaiRankRelease data) =>
			{
				int num = fromMysekaiRank;
				int mysekaiRank = data.mysekaiRank;
				return num < mysekaiRank && mysekaiRank <= toMysekaiRank;
			}).ToArray();
		}

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSiteLevel GetMasterMysekaiSiteLevel(int siteId, int mysekaiRank)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteLevel> tempGetMysekaiSiteLevels = _tempGetMysekaiSiteLevels;
			int count = tempGetMysekaiSiteLevels.Count;
			tempGetMysekaiSiteLevels.Clear();
			if (count > 0)
			{
				tempGetMysekaiSiteLevels = _tempGetMysekaiSiteLevels;
			}
			GetMysekaiSiteLevels(tempGetMysekaiSiteLevels, siteId);
			global::System.Collections.Generic.List<int> tempGetMysekaiRankReleaseIds = _tempGetMysekaiRankReleaseIds;
			tempGetMysekaiRankReleaseIds.Clear();
			
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteLevel>.Enumerator enumerator = _tempGetMysekaiSiteLevels.GetEnumerator();
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = null;
			int num = -1;
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.MasterMysekaiSiteLevel current = enumerator.Current;
					if (_tempGetMysekaiRankReleaseIds.Contains(current.id))
					{
						int level = current.level;
						global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel2 = ((num >= level) ? masterMysekaiSiteLevel : current);
						num = ((num >= level) ? num : level);
						masterMysekaiSiteLevel = masterMysekaiSiteLevel2;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			_tempGetMysekaiRankReleaseIds.Clear();
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteLevel> tempGetMysekaiSiteLevels2 = _tempGetMysekaiSiteLevels;
			int count2 = tempGetMysekaiSiteLevels2.Count;
			tempGetMysekaiSiteLevels2.Clear();
			return masterMysekaiSiteLevel;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSiteLevel GetPrevMasterMysekaiSiteLevel(int siteLevelId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = GetMasterMysekaiSiteLevel(siteLevelId);
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel2;
			if (masterMysekaiSiteLevel != null)
			{
				global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels = GetMysekaiSiteLevels(masterMysekaiSiteLevel.mysekaiSiteId);
				int num = mysekaiSiteLevels.Length;
				if (num < 1)
				{
					masterMysekaiSiteLevel2 = null;
				}
				else
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						masterMysekaiSiteLevel2 = mysekaiSiteLevels[(nint)num3];
						int level = masterMysekaiSiteLevel.level;
						if (masterMysekaiSiteLevel2.level == level + -1)
						{
							break;
						}
						if (num != num2 + 1)
						{
							num3 = (uint)(num2 + 1);
							num2++;
							continue;
						}
						masterMysekaiSiteLevel2 = null;
						break;
					}
				}
			}
			else
			{
				masterMysekaiSiteLevel2 = null;
			}
			return masterMysekaiSiteLevel2;
		}

		

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalk GetMasterMysekaiCharacterTalk(int id, bool showLog = true)
		{
			if (id >= 1)
			{
				bool flag = cachedMaster.mysekaiCharacterTalks.TryGetValue(id, out var value);
				if (value != null)
				{
					return value;
				}
				if (!showLog)
				{
					return null;
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkマスタのid:{id}がありません。マスタを確認してください");
				return value;
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiTutorialTalk GetMasterMysekaiTutorialCharacterTalk(int id, bool showLog = true)
		{
			bool flag = cachedMaster.mysekaiTutorialTalks.TryGetValue(id, out var value);
			if (value != null)
			{
				return value;
			}
			if (!showLog)
			{
				return null;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMysekaiTutorialTalkマスタのid:{id}がありません。マスタを確認してください");
			return value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiTutorialCutScene GetMasterMysekaiTutorialCutScene(int id)
		{
			bool flag = cachedMaster.mysekaiTutorialCutScenes.TryGetValue(id, out var value);
			if (value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMysekaiTutorialCutSceneマスタのid:" + (int)id + "がありません。マスタを確認してください");
			}
			return value;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique> GetMasterMysekaiTutorialFixtureCharacterTalks()
		{
			return cachedMaster.mysekaiTutorialMysekaiCharacterTalkFixtureUniques.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique> talk) => talk.Value);
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalk> GetMasterMysekaiCharacterTalks([System.Diagnostics.CodeAnalysis.NotNull] global::System.Collections.Generic.ICollection<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> talkDataList)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalk> enumerable = from talk in cachedMaster.mysekaiCharacterTalks
				where talkDataList.Any((global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory talkData) =>
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalk value = ((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk>)talk).Value;
					return talkData.mysekaiCharacterTalkId == value.id;
				})
				select talk.Value;
			if (!enumerable.Any())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "指定されたIDに対応するMysekaiCharacterTalkマスタがありません。マスタを確認してください" + string.Join(" ID:", talkDataList));
			}
			return enumerable;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCutScene GetMasterMysekaiCutScene(int id)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCutScene> keyValuePair = cachedMaster.mysekaiCutScenes.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCutScene> cutScene) => cutScene.Value.id == id);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCutSceneマスタのid:{id}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCutScene GetMasterMysekaiBirthdayCutSceneByExternalId(int externalId)
		{
			
			
			
		 return default; }

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSiteFootstep GetMasterMysekaiSiteFootStep(int r, int g, int b)
		{
			return cachedMaster.mysekaiSiteFootsteps.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteFootstep x) => x.red == r && x.green == g && x.blue == b);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSiteFootstep[] GetMasterMysekaiSiteFootSteps()
		{
			return cachedMaster.mysekaiSiteFootsteps;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureFootstep GetMasterMysekaiFixtureFootStep(int fixtureId)
		{
			return cachedMaster.mysekaiFixtureFootsteps.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixtureFootstep x) => x.id == fixtureId);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication GetMasterMysekaiCharacterTalkTogetherCommunication(int characterUnitId)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication> keyValuePair = cachedMaster.mysekaiCharacterTalkTogetherCommunications.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication> communication) => communication.Value.gameCharacterUnitId == characterUnitId);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkTogetherCommunicationマスタのcharacterUnitId:{characterUnitId}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion GetMasterMysekaiCharacterTalkMotion(int characterId)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion> keyValuePair = cachedMaster.mysekaiCharacterTalkMotions.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion> talkMotion) => talkMotion.Value.gameCharacterUnitId == characterId);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkMotionマスタのcharacterId:{characterId}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction[] GetMysekaiCharacterTalkNoTalkMysekaiFixtureActions()
		{
			return cachedMaster.mysekaiCharacterTalkNoTalkMysekaiFixtureActions.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction> pair) => pair.Value).ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint GetMysekaiCharacterTalkActionPoint(int id)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint> keyValuePair = cachedMaster.mysekaiCharacterTalkActionPoints.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint> pair) => pair.Value.id == id);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkActionPointマスタのid:{id}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction GetMysekaiCharacterTalkNoTalkMysekaiFixtureAction(int talkMotionWithoutRelatedTalkId)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction> keyValuePair = cachedMaster.mysekaiCharacterTalkNoTalkMysekaiFixtureActions.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction> pair) => pair.Value.id == talkMotionWithoutRelatedTalkId);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkNoTalkMysekaiFixtureActionマスタのtalkMotionWithoutRelatedTalkId:{talkMotionWithoutRelatedTalkId}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet GetMasterMysekaiCharacterTalkTweet(int id)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet> keyValuePair = cachedMaster.mysekaiCharacterTalkTweets.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet> talk) => talk.Value.id == id);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkTweetマスタのid:{id}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet> GetMasterMysekaiCharacterTalkTweets(global::System.Collections.Generic.IEnumerable<int> ids)
		{
			return from talkTweet in cachedMaster.mysekaiCharacterTalkTweets
				where ids.Contains(talkTweet.Value.id)
				select talkTweet.Value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting GetMysekaiTalkTweetGreeting(int id)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting> keyValuePair = cachedMaster.mysekaiCharacterTalkTweetGreetings.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting> greeting) => greeting.Value.id == id);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkTweetGreetingマスタのid:{id}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[] GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalkByCharacterUnitId(int characterUnitId)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[] array = (from talk in cachedMaster.mysekaiCharacterTalkTweetWithoutRelatedTalks
				where talk.Value.gameCharacterUnitId == characterUnitId
				select talk.Value).ToArray();
			if (!array.Any())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"指定されたcharacterUnitId:{characterUnitId}に対応するMysekaiCharacterTalkTweetWithoutRelatedTalkマスタがありません。マスタを確認してください");
			}
			return array;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(int id)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk> keyValuePair = cachedMaster.mysekaiCharacterTalkTweetWithoutRelatedTalks.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk> withoutRelatedTalk) => withoutRelatedTalk.Value.id == id);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkTweetWithoutRelatedTalkマスタのid:{id}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry[] GetAllMasterMysekaiCharacterTalkTweetHousingRoomSiteEntry()
		{
			return cachedMaster.mysekaiCharacterTalkTweetHousingRoomSiteEntries.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry> pair) => pair.Value).ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalk> GetAllMasterMysekaiCharacterTalk()
		{
			return cachedMaster.mysekaiCharacterTalks.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk> pair) => pair.Value);
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting> GetAllMysekaiGreeting()
		{
			return cachedMaster.mysekaiCharacterTalkTweetGreetings.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting> pair) => pair.Value);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition GetMasterMysekaiGreetingConditon(int id)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition> keyValuePair = cachedMaster.mysekaiCharacterTalkTweetGreetingConditions.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition> condition) => condition.Value.id == id);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkTweetGreetingConditionマスタのid:{id}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue GetMasterMysekaiPhenomenaTimePeriodTypeIntValue(int id)
		{
			return cachedMaster.mysekaiPhenomenaTimePeriodTypeIntValues.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue> phenomena) => phenomena.Value.id == id).Value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline GetMysekaiFixtureTimeline(int id)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> keyValuePair = cachedMaster.mysekaiCharacterTalkFixtureTimeline.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> pair) => pair.Value.id == id);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkFixtureTimelineマスタのid:{id}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk GetMysekaiCharacterTalkSomeCharacterTalk(int id)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk> keyValuePair = cachedMaster.mysekaiCharacterTalkSomeCharacterTalks.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk> timeline) => timeline.Value.id == id);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMysekaiCharacterTalkSomeCharacterTalkマスタのid:{id}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk GetMysekaiTalkSomeCharacterTimelineByTalkId(int talkId)
		{
			global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk> keyValuePair = cachedMaster.mysekaiCharacterTalkSomeCharacterTalks.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk> timeline) => timeline.Value.mysekaiCharacterTalkId == talkId);
			if (keyValuePair.Value == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkSomeCharacterTimelineマスタのtalkId:{talkId}がありません。マスタを確認してください");
			}
			return keyValuePair.Value;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk> GetAllMysekaiTalkSomeCharacterTimeline()
		{
			return cachedMaster.mysekaiCharacterTalkSomeCharacterTalks.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk> pair) => pair.Value);
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction> GetAllMasterMysekaiCharacterTalkPreActions()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction> mysekaiCharacterTalkPreActions = cachedMaster.mysekaiCharacterTalkPreActions;
			if (mysekaiCharacterTalkPreActions != null)
			{
				return mysekaiCharacterTalkPreActions.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction> pair) => pair.Value);
			}
			return (global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction[])global::System.Linq.Enumerable.Empty<global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction>();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureTag GetMysekaiFixtureTag(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag> mysekaiFixtureTags = cachedMaster.mysekaiFixtureTags;
			if (mysekaiFixtureTags != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag>.ValueCollection.Enumerator enumerator = mysekaiFixtureTags.Values.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00c0;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00c0:
					if (enumerator.Current.id != id)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag>.ValueCollection.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureTagGroup GetMysekaiFixtureTagGroup(int groupId)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup> mysekaiFixtureTagGroup in cachedMaster.mysekaiFixtureTagGroups)
			{
				if (mysekaiFixtureTagGroup.Key != groupId)
				{
					continue;
				}
				return mysekaiFixtureTagGroup.Value;
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiPhotoDecoration GetMasterMysekaiPhotoFilm(int decorationId)
		{
			if (cachedMaster.mysekaiPhotoDecorations.ContainsKey(decorationId))
			{
				return cachedMaster.mysekaiPhotoDecorations[decorationId];
			}
			return null;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[] GetMasterMysekaiSiteHarvestFixtures()
		{
			return cachedMaster.mysekaiSiteHarvestFixtures;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture GetMasterMysekaiSiteHarvestFixture(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[] mysekaiSiteHarvestFixtures = cachedMaster.mysekaiSiteHarvestFixtures;
			if (mysekaiSiteHarvestFixtures != null)
			{
				return mysekaiSiteHarvestFixtures.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture fixture) => fixture.id == fixtureId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMysekaiSiteHarvestFixtureマスタがありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[] GetMasterMysekaiSiteBulkHarvests()
		{
			global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[] mysekaiSiteBulkHarvests = cachedMaster.mysekaiSiteBulkHarvests;
			if (mysekaiSiteBulkHarvests == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiSiteBulkHarvestマスタがありません。マスタを確認してください");
			}
			return mysekaiSiteBulkHarvests;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[] GetMasterMysekaiSiteBulkHarvestTargets()
		{
			global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[] mysekaiSiteBulkHarvestTargets = cachedMaster.mysekaiSiteBulkHarvestTargets;
			if (mysekaiSiteBulkHarvestTargets == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiSiteBulkHarvestTargetマスタがありません。マスタを確認してください");
			}
			return mysekaiSiteBulkHarvestTargets;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[] GetMasterMysekaiSiteBulkHarvestTargetGroups()
		{
			global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[] mysekaiSiteBulkHarvestTargetGroups = cachedMaster.mysekaiSiteBulkHarvestTargetGroups;
			if (mysekaiSiteBulkHarvestTargetGroups == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiSiteBulkHarvestTargetGroupマスタがありません。マスタを確認してください");
			}
			return mysekaiSiteBulkHarvestTargetGroups;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiShop GetMasterMysekaiShop(int mysekaiShopId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiShop> mysekaiShops = cachedMaster.mysekaiShops;
			if (mysekaiShops != null && mysekaiShops.TryGetValue(mysekaiShopId, out var value))
			{
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiShopマスタのid:{mysekaiShopId}がありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiShop[] GetMasterMysekaiShops()
		{
			return cachedMaster.mysekaiShops?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost> GetMasterMysekaiShopCosts(int mysekaiShopId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>> mysekaiShopCosts = cachedMaster.mysekaiShopCosts;
			if (mysekaiShopCosts != null)
			{
				if (!mysekaiShopCosts.ContainsKey(mysekaiShopId))
				{
					return null;
				}
				return cachedMaster.mysekaiShopCosts[mysekaiShopId].ToList();
			}
			return null;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiStamina[] GetMasterMysekaiStaminas()
		{
			return cachedMaster.mysekaiStaminas;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiStaminaRecovery GetMasterMysekaiStaminaRecovery()
		{
			return cachedMaster.mysekaiStaminaRecovery;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiMaterial GetMasterMysekaiMaterial(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterial> mysekaiMaterials = cachedMaster.mysekaiMaterials;
			if (mysekaiMaterials != null)
			{
				if (!mysekaiMaterials.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.mysekaiMaterials[id];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiMaterial[] GetMasterMysekaiMaterials()
		{
			return cachedMaster.mysekaiMaterials?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction GetMysekaiTalkPreAction(int groupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk> mysekaiCharacterTalks = cachedMaster.mysekaiCharacterTalks;
			if (mysekaiCharacterTalks != null)
			{
				if (!mysekaiCharacterTalks.ContainsKey(groupId))
				{
					return null;
				}
				return cachedMaster.mysekaiCharacterTalkPreActions[groupId];
			}
			return null;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[] GetMysekaiTalkFixtureTimelineByFixtureCondition(int fixtureId)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> list2 = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline>();
			foreach (global::Sekai.ApiData.MasterMysekaiCharacterTalk value in cachedMaster.mysekaiCharacterTalks.Values)
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = value.GetMysekaiCharacterTalkConditions();
				
			}
			foreach (global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction value2 in cachedMaster.mysekaiCharacterTalkPreActions.Values)
			{
				if (!list.Contains(value2.mysekaiCharacterTalkId))
				{
					continue;
				}
				foreach (global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline value3 in cachedMaster.mysekaiCharacterTalkFixtureTimeline.Values)
				{
					if (value3.groupId != value2.mysekaiCharacterTalkFixtureTimelineGroupId)
					{
						continue;
					}
					list2.Add(value3);
					break;
				}
			}
			return list2.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixture GetMysekaiTalkFixtureByFixtureTimelineName(string timelineAssetbundleName)
		{
			global::System.Collections.Generic.IEnumerable<int> groupIds = from timelineFixture in cachedMaster.mysekaiCharacterTalkFixtureTimeline.Values
				where timelineFixture.assetbundleName == timelineAssetbundleName
				select timelineFixture.groupId;
			
			
		 return default; }

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition GetMysekaiCharacterTalkCondition(int conditionId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = cachedMaster.mysekaiCharacterTalkConditions;
			if (mysekaiCharacterTalkConditions != null && mysekaiCharacterTalkConditions.ContainsKey(conditionId))
			{
				return cachedMaster.mysekaiCharacterTalkConditions[conditionId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkConditionマスタのconditionId:{conditionId}がありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> GetMysekaiCharacterTalkConditionGroup(int groupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> mysekaiCharacterTalkConditionGroups = cachedMaster.mysekaiCharacterTalkConditionGroups;
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> list;
			if (mysekaiCharacterTalkConditionGroups != null && mysekaiCharacterTalkConditionGroups.ContainsKey(groupId))
			{
				list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup>();
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> mysekaiCharacterTalkConditionGroup in cachedMaster.mysekaiCharacterTalkConditionGroups)
				{
					if (mysekaiCharacterTalkConditionGroup.Value.groupId == groupId)
					{
						list.Add(mysekaiCharacterTalkConditionGroup.Value);
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkConditionGroupマスタのgroupId:{groupId}がありません。マスタを確認してください");
				list = null;
			}
			return list;
		}

		public int GetFixtureIdByMasterMysekaiCharacterTalk(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiTalk)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> mysekaiCharacterTalkConditionGroup = GetMysekaiCharacterTalkConditionGroup(masterMysekaiTalk.mysekaiCharacterTalkConditionGroupId);
			if (mysekaiCharacterTalkConditionGroup.IsNullOrEmpty())
			{
				return -1;
			}
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> enumerator = mysekaiCharacterTalkConditionGroup.GetEnumerator();
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition mysekaiCharacterTalkCondition;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					mysekaiCharacterTalkCondition = GetMysekaiCharacterTalkCondition(enumerator.Current.mysekaiCharacterTalkConditionId);
					
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0146;
			}
			ex2 = null;
			IL_0146:
			int result;
			if (enumerator != null)
			{
				result = -1;
			}
			else
			{
				result = -1;
				goto IL_017f;
			}
			IL_0170:
			enumerator.Dispose();
			goto IL_017f;
			IL_0103:
			result = mysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue;
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0170;
			}
			ex2 = null;
			IL_017f:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup> GetMysekaiCharacterTalkFixtureCommonTweetGroup(int groupId)
		{
			int groupId2 = groupId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup> mysekaiCharacterTalkFixtureCommonTweetGroups = cachedMaster.mysekaiCharacterTalkFixtureCommonTweetGroups;
			int num;
			if (mysekaiCharacterTalkFixtureCommonTweetGroups == null)
			{
				num = groupId;
			}
			else
			{
				if (mysekaiCharacterTalkFixtureCommonTweetGroups.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup> group) => group.Value.groupId == groupId2))
				{
					return from @group in cachedMaster.mysekaiCharacterTalkFixtureCommonTweetGroups
						where @group.Value.groupId == groupId2
						select @group.Value;
				}
				num = groupId2;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkFixtureCommonTweetGroupマスタのgroupId:{num}がありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup> GetMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup(int groupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup> mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = cachedMaster.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
			if (mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups != null)
			{
				return from @group in mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups
					where @group.Value.groupId == groupId
					select @group.Value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupマスタがありません。マスタを確認してください");
			return null;
		}

		public void GetMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup(global::System.Collections.Generic.HashSet<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup> result, int groupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup> mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = cachedMaster.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
			if (mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups != null)
			{
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup> item in mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups)
				{
					if (item.Value.groupId == groupId)
					{
						bool flag = result.Add(item.Value);
					}
				}
				return;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupマスタがありません。マスタを確認してください");
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon GetMysekaiCharacterTalkFixtureCommon(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> mysekaiCharacterTalkFixtureCommons = cachedMaster.mysekaiCharacterTalkFixtureCommons;
			if (mysekaiCharacterTalkFixtureCommons != null && mysekaiCharacterTalkFixtureCommons.ContainsKey(id))
			{
				return cachedMaster.mysekaiCharacterTalkFixtureCommons[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkFixtureCommonマスタのid:{id}がありません。マスタを確認してください");
			return null;
		}

		public void GetMysekaiCharacterTalkFixtureCommonByCharacterUnitId(global::System.Collections.Generic.HashSet<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> result, int characterUnitId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> mysekaiCharacterTalkFixtureCommons = cachedMaster.mysekaiCharacterTalkFixtureCommons;
			if (mysekaiCharacterTalkFixtureCommons != null)
			{
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> item in mysekaiCharacterTalkFixtureCommons)
				{
					if (item.Value.gameCharacterUnitId == characterUnitId)
					{
						bool flag = result.Add(item.Value);
					}
				}
				return;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiCharacterTalkFixtureCommonマスタがありません。マスタを確認してください");
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> GetMysekaiCharacterTalkFixtureCommonByCharacterUnitId(int characterUnitId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> mysekaiCharacterTalkFixtureCommons = cachedMaster.mysekaiCharacterTalkFixtureCommons;
			if (mysekaiCharacterTalkFixtureCommons != null)
			{
				return from common in mysekaiCharacterTalkFixtureCommons
					where common.Value.gameCharacterUnitId == characterUnitId
					select common.Value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiCharacterTalkFixtureCommonマスタがありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm GetMasterMysekaiCharacterTalkTerm(int termId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm> mysekaiCharacterTalkTerms = cachedMaster.mysekaiCharacterTalkTerms;
			if (mysekaiCharacterTalkTerms != null && mysekaiCharacterTalkTerms.ContainsKey(termId))
			{
				return cachedMaster.mysekaiCharacterTalkTerms[termId];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiCharacterTalkTermマスタのtermId:{termId}がありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall> GetMasterMysekaiPhotoGameCharacterUnitCall(int characterUnitId)
		{
			int characterUnitId2 = characterUnitId;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall> mysekaiPhotoGameCharacterUnitCalls = cachedMaster.mysekaiPhotoGameCharacterUnitCalls;
			if (mysekaiPhotoGameCharacterUnitCalls != null)
			{
				return (from kv in mysekaiPhotoGameCharacterUnitCalls
					where kv.Value.gameCharacterUnitId == characterUnitId2
					select kv.Value).ToList();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"mysekaiCharacterTalkTermsマスタのcharacterUnitId:{characterUnitId}がありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiBlueprint GetMysekaiBlueprint(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprint> mysekaiBlueprints = cachedMaster.mysekaiBlueprints;
			if (mysekaiBlueprints != null)
			{
				if (!mysekaiBlueprints.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.mysekaiBlueprints[id];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiBlueprint GetMysekaiBlueprintByFixtureId(int fixtureId)
		{
			return cachedMaster.mysekaiBlueprints?.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiBlueprint> x) => x.Value.craftTargetId == fixtureId && x.Value.IsFixtureType()).Value;
		}

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiBlueprint[] GetMysekaiBlueprints()
		{
			return cachedMaster.mysekaiBlueprints?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiBlueprintTerm GetMysekaiBlueprintTerm(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm> mysekaiBlueprintTerms = cachedMaster.mysekaiBlueprintTerms;
			if (mysekaiBlueprintTerms != null && mysekaiBlueprintTerms.TryGetValue(id, out var value))
			{
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiBlueprintTermマスタのid:{id}がありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiBlueprintTerm GetMysekaiBlueprintTermByBlueprintId(int blueprintId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm> mysekaiBlueprintTerms = cachedMaster.mysekaiBlueprintTerms;
			if (mysekaiBlueprintTerms != null)
			{
				return mysekaiBlueprintTerms.Values.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprintTerm term) => term.mysekaiBlueprintId == blueprintId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiBlueprintTermマスタがありません。マスタを確認してください");
			return null;
		}

		private void BuildMysekaiBlueprintTermMapIfNeeded()
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTerm>> mysekaiBlueprintTermMap = _mysekaiBlueprintTermMap;
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (mysekaiBlueprintTermMap != null && _mysekaiBlueprintTermMapSource == cachedMaserDataAll.mysekaiBlueprintTerms)
			{
				return;
			}
			_mysekaiBlueprintTermMapSource = cachedMaserDataAll.mysekaiBlueprintTerms;
			_mysekaiBlueprintTermMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTerm>>();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm> mysekaiBlueprintTermMapSource = _mysekaiBlueprintTermMapSource;
			if (mysekaiBlueprintTermMapSource == null)
			{
				return;
			}
			foreach (global::Sekai.ApiData.MasterMysekaiBlueprintTerm value2 in mysekaiBlueprintTermMapSource.Values)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTerm> list;
				if (_mysekaiBlueprintTermMap.TryGetValue(value2.mysekaiBlueprintId, out var value))
				{
					list = value;
				}
				else
				{
					list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTerm>();
					_mysekaiBlueprintTermMap[value2.mysekaiBlueprintId] = list;
				}
				list.Add(value2);
			}
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiBlueprintTerm> GetMysekaiBlueprintTermsByBlueprintId(int blueprintId)
		{
			if (cachedMaster.mysekaiBlueprintTerms != null)
			{
				BuildMysekaiBlueprintTermMapIfNeeded();
				if (!_mysekaiBlueprintTermMap.TryGetValue(blueprintId, out var value))
				{
					return global::System.Array.Empty<global::Sekai.ApiData.MasterMysekaiBlueprintTerm>();
				}
				return value;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiBlueprintTermマスタがありません。マスタを確認してください");
			return global::System.Array.Empty<global::Sekai.ApiData.MasterMysekaiBlueprintTerm>();
		}

		

		public bool HasMysekaiBlueprintTerm(int blueprintId)
		{
			if (cachedMaster.mysekaiBlueprintTerms != null)
			{
				BuildMysekaiBlueprintTermMapIfNeeded();
				return _mysekaiBlueprintTermMap.ContainsKey(blueprintId);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiBlueprintTermマスタがありません。マスタを確認してください");
			return false;
		}

		public global::Sekai.ApiData.MasterMysekaiBlueprintTerm[] GetMysekaiBlueprintsTermInSession()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm> mysekaiBlueprintTerms = cachedMaster.mysekaiBlueprintTerms;
			if (mysekaiBlueprintTerms != null)
			{
				return (from pair in mysekaiBlueprintTerms
					where TimeUtility.IsWithinCurrentTime(pair.Value.startAt, pair.Value.endAt)
					select pair.Value).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiBlueprintTermマスタがありません。マスタを確認してください");
			return null;
		}

		

		public global::Sekai.ApiData.MasterMysekaiBlueprintTerm[] GetMysekaiBlueprintTermsInSessionByBlueprintId(int blueprintId)
		{
			if (cachedMaster.mysekaiBlueprintTerms != null)
			{
				return (from term in GetMysekaiBlueprintTermsByBlueprintId(blueprintId)
					where TimeUtility.IsWithinCurrentTime(term.startAt, term.endAt)
					select term).ToArray();
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiBlueprintTermマスタがありません。マスタを確認してください");
			return global::System.Array.Empty<global::Sekai.ApiData.MasterMysekaiBlueprintTerm>();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixture[] GetMysekaiFixtures()
		{
			return cachedMaster.mysekaiFixtures?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost> GetMysekaiBlueprintMysekaiMaterialCost(int blueprintId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>> mysekaiBlueprintMysekaiMaterialCosts = cachedMaster.mysekaiBlueprintMysekaiMaterialCosts;
			if (mysekaiBlueprintMysekaiMaterialCosts != null)
			{
				if (!mysekaiBlueprintMysekaiMaterialCosts.ContainsKey(blueprintId))
				{
					return null;
				}
				return cachedMaster.mysekaiBlueprintMysekaiMaterialCosts[blueprintId].ToList();
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost> GetMysekaiBlueprintMysekaiMaterialTermCost(int groupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>> mysekaiBlueprintTermMysekaiMaterialCosts = cachedMaster.mysekaiBlueprintTermMysekaiMaterialCosts;
			if (mysekaiBlueprintTermMysekaiMaterialCosts != null)
			{
				if (!mysekaiBlueprintTermMysekaiMaterialCosts.ContainsKey(groupId))
				{
					return null;
				}
				return cachedMaster.mysekaiBlueprintTermMysekaiMaterialCosts[groupId].ToList();
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiMusicRecord[] GetMysekaiMusicRecords()
		{
			return cachedMaster.mysekaiMusicRecords?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit GetMysekaiCustomProfileCollectionResourceUnit(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit> customProfileCollectionResourceUnits = cachedMaster.customProfileCollectionResourceUnits;
			if (customProfileCollectionResourceUnits != null)
			{
				if (!customProfileCollectionResourceUnits.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.customProfileCollectionResourceUnits[id];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit GetCustomProfileCollectionResourceUnitByResourceId(int customProfileCollectionResourceId)
		{
			foreach (global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit value in cachedMaster.customProfileCollectionResourceUnits.Values)
			{
				if (value.customProfileCollectionResourceId != customProfileCollectionResourceId)
				{
					continue;
				}
				return value;
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterPenlightUnit GetMysekaiPenlightUnit(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit> penlightUnits = cachedMaster.penlightUnits;
			if (penlightUnits != null)
			{
				if (!penlightUnits.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.penlightUnits[id];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterPenlightUnit GetPenlightUnitByPenlightId(int penlightId)
		{
			foreach (global::Sekai.ApiData.MasterPenlightUnit value in cachedMaster.penlightUnits.Values)
			{
				if (value.penlightId != penlightId)
				{
					continue;
				}
				return value;
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup GetMysekaiGameCharacterUnitGroup(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup> mysekaiGameCharacterUnitGroups = cachedMaster.mysekaiGameCharacterUnitGroups;
			if (mysekaiGameCharacterUnitGroups != null)
			{
				if (!mysekaiGameCharacterUnitGroups.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.mysekaiGameCharacterUnitGroups[id];
			}
			return null;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup> GetMysekaiGameCharacterUnitGroups()
		{
			return cachedMaster.mysekaiGameCharacterUnitGroups.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup> group) => group.Value);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiTool GetMysekaiTool(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTool> mysekaiTools = cachedMaster.mysekaiTools;
			if (mysekaiTools != null && mysekaiTools.ContainsKey(id))
			{
				return cachedMaster.mysekaiTools[id];
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiToolマスタのid:{id}がありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiTool[] GetMysekaiTools()
		{
			return cachedMaster.mysekaiTools?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiItem GetMysekaiItem(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItem> mysekaiItems = cachedMaster.mysekaiItems;
			if (mysekaiItems != null)
			{
				if (!mysekaiItems.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.mysekaiItems[id];
			}
			return null;
		}

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiItem[] GetMysekaiItems()
		{
			return cachedMaster.mysekaiItems?.Values.ToArray();
		}

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction GetMasterMysekaiCharacterTalkPreAction(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction> mysekaiCharacterTalkPreActions = cachedMaster.mysekaiCharacterTalkPreActions;
			if (mysekaiCharacterTalkPreActions != null)
			{
				return mysekaiCharacterTalkPreActions.Values.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction master) => master.id == id);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiCharacterTalkPreActionマスタがありません。マスタを確認してください");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction GetMasterMysekaiCharacterTalkPreActionByTalkId(int talkId)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreAction = cachedMaster.mysekaiCharacterTalkPreActions.Values.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction master) => master.mysekaiCharacterTalkId == talkId);
			if (masterMysekaiCharacterTalkPreAction == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"指定されたtalkId:{talkId}に対応するMysekaiCharacterTalkPreActionマスタがありません。マスタを確認してください");
			}
			return masterMysekaiCharacterTalkPreAction;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication GetMasterMysekaiCharacterTalkFixtureTogetherCommunication(int id)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication masterMysekaiCharacterTalkFixtureTogetherCommunication = cachedMaster.mysekaiFixtureTogetherCommunications.Values.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication master) => master.id == id);
			if (masterMysekaiCharacterTalkFixtureTogetherCommunication == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"指定されたMasterMysekaiCharacterTalkFixtureTogetherCommunicationId:{id}に対応するMasterMysekaiCharacterTalkFixtureTogetherCommunicationマスタがありません。マスタを確認してください");
			}
			return masterMysekaiCharacterTalkFixtureTogetherCommunication;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGate[] GetMysekaiGates()
		{
			return cachedMaster.mysekaiGates?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGate GetMysekaiGateById(int id)
		{
			return GetMysekaiGates()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGate x) => x.id == id);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGate GetMysekaiGateByUnitType(UnitType unitType)
		{
			return GetMysekaiGates()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGate x) => x.UnitType == unitType);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateLevel[] GetMysekaiGateLevels()
		{
			return cachedMaster.mysekaiGateLevels?.Values.ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiGateLevel[] GetMysekaiGateLevels(int mysekaiGateId)
		{
			return GetMysekaiGateLevels()?.Where((global::Sekai.ApiData.MasterMysekaiGateLevel x) => x.mysekaiGateId == mysekaiGateId).ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateLevel GetMysekaiGateLevel(int mysekaiGateId, int gateLevel)
		{
			return GetMysekaiGateLevels(mysekaiGateId)?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGateLevel x) => x.level == gateLevel);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateLevel GetMysekaiGateLevel(int mysekaiGateId)
		{
			return GetMysekaiGateLevels()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGateLevel x) => x.mysekaiGateId == mysekaiGateId);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateMaterialGroup[] GetMasterMysekaiGateMaterialGroups()
		{
			return cachedMaster.mysekaiGateMaterialGroups?.Values.ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiGateMaterialGroup[] GetMasterMysekaiGateMaterialGroups(int groupId)
		{
			return GetMasterMysekaiGateMaterialGroups()?.Where((global::Sekai.ApiData.MasterMysekaiGateMaterialGroup x) => x.groupId == groupId).ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateMaterialGroup GetMasterMysekaiGateMaterialGroup(int id)
		{
			return GetMasterMysekaiGateMaterialGroups()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGateMaterialGroup x) => x.id == id);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate[] GetMasterMysekaiGateCharacterVisitCountRates()
		{
			return cachedMaster.mysekaiGateCharacterVisitCountRates?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate GetMasterMysekaiGateCharacterVisitCountRate(int id)
		{
			return GetMasterMysekaiGateCharacterVisitCountRates()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate x) => x.id == id);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[] GetMasterMysekaiGateCharacterLotteries()
		{
			return cachedMaster.mysekaiGateCharacterLotteries?.Values.ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[] GetMasterMysekaiGateCharacterLottery(int mysekaiGateId)
		{
			return GetMasterMysekaiGateCharacterLotteries()?.Where((global::Sekai.ApiData.MasterMysekaiGateCharacterLottery x) => x.mysekaiGateId == mysekaiGateId).ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateSkin[] GetMysekaiGateSkins()
		{
			return cachedMaster.mysekaiGateSkins?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateSkin GetMysekaiGateSkin(int id)
		{
			return GetMysekaiGateSkins()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGateSkin x) => x.id == id);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateCommonSkin[] GetMysekaiGateCommonSkins()
		{
			return cachedMaster.mysekaiGateCommonSkins?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateCommonSkin GetMysekaiGateCommonSkin(int id)
		{
			return GetMysekaiGateCommonSkins()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGateCommonSkin x) => x.id == id);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateUnitSkin[] GetMysekaiGateUnitSkins()
		{
			return cachedMaster.mysekaiGateUnitSkins?.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[] GetMasterMysekaiGateRefreshSchedules()
		{
			return cachedMaster.mysekaiGateRefreshSchedules?.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiGateUnitSkin GetMysekaiGateUnitSkin(int id)
		{
			return GetMysekaiGateUnitSkins()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGateUnitSkin x) => x.id == id);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiRank GetMasterMysekaiRank(int mysekaiRank)
		{
			return MasterMysekaiRanks?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiRank x) => x.mysekaiRank == mysekaiRank);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel GetMasterMysekaiFixturePutLimitLevel(int id)
		{
			global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[] mysekaiFixturePutLimitLevels = cachedMaster.mysekaiFixturePutLimitLevels;
			global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel masterMysekaiFixturePutLimitLevel;
			if (mysekaiFixturePutLimitLevels != null)
			{
				int num = mysekaiFixturePutLimitLevels.Length;
				if (num < 1)
				{
					masterMysekaiFixturePutLimitLevel = null;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						masterMysekaiFixturePutLimitLevel = mysekaiFixturePutLimitLevels[(nint)num2];
						if (masterMysekaiFixturePutLimitLevel.id == id)
						{
							break;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						masterMysekaiFixturePutLimitLevel = null;
						break;
					}
				}
			}
			else
			{
				masterMysekaiFixturePutLimitLevel = null;
			}
			return masterMysekaiFixturePutLimitLevel;
		}

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiMusicRecord GetMasterMysekaiMusicRecord(int mysekaiMusicRecordId)
		{
			global::Sekai.ApiData.MasterMysekaiMusicRecord[] masterMysekaiMusicRecords = MasterMysekaiMusicRecords;
			global::Sekai.ApiData.MasterMysekaiMusicRecord masterMysekaiMusicRecord;
			if (masterMysekaiMusicRecords != null)
			{
				masterMysekaiMusicRecord = masterMysekaiMusicRecords.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiMusicRecord x) => x.id == mysekaiMusicRecordId);
				if (masterMysekaiMusicRecord != null)
				{
					return masterMysekaiMusicRecord;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMysekaiMusicRecordマスタのmysekaiMusicRecordId:{mysekaiMusicRecordId}がありません。マスタを確認してください");
			masterMysekaiMusicRecord = null;
			return masterMysekaiMusicRecord;
		}

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiConvertItem GetMasterMysekaiConvertItem(int convertItemId)
		{
			global::Sekai.ApiData.MasterMysekaiConvertItem[] mysekaiConvertItems = cachedMaster.mysekaiConvertItems;
			int num = mysekaiConvertItems.Length;
			global::Sekai.ApiData.MasterMysekaiConvertItem masterMysekaiConvertItem;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					masterMysekaiConvertItem = mysekaiConvertItems[(nint)num3];
					if (masterMysekaiConvertItem.id == convertItemId)
					{
						break;
					}
					if (num != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					masterMysekaiConvertItem = null;
					break;
				}
			}
			else
			{
				masterMysekaiConvertItem = null;
			}
			return masterMysekaiConvertItem;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint GetMasterMysekaiConvertItemObtainMysekaiBlueprint(int id)
		{
			return cachedMaster.mysekaiConvertItemObtainMysekaiBlueprints?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint x) => x.id == id);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord GetMasterMysekaiConvertItemObtainMysekaiMusicRecord(int id)
		{
			return cachedMaster.mysekaiConvertItemObtainMysekaiMusicRecords?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord x) => x.id == id);
		}

		

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation[] GetMasterMysekaiMaterialGameCharacterRelation()
		{
			return cachedMaster.mysekaiMaterialGameCharacterRelations.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation GetMasterMysekaiMaterialGameCharacterRelationByMaterialId(int charaID)
		{
			return GetMasterMysekaiMaterialGameCharacterRelation().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation x) => x.gameCharacterId == charaID);
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation[] GetMasterMysekaiBlueprintMysekaiCanvasRelation()
		{
			return cachedMaster.mysekaiBlueprintMysekaiCanvasRelations.Values.ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[] GetMasterCardMysekaiCanvasBonus()
		{
			return cachedMaster.cardMysekaiCanvasBonuses.Values.ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial[] GetMasterMysekaiFixtureOnlyDisassembleMaterials()
		{
			return cachedMaster.mysekaiFixtureOnlyDisassembleMaterials.Values.ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiRecycleResource[] GetMasterMysekaiRecycleResources()
		{
			return cachedMaster.mysekaiRecycleResources.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiRecycleResource GetMasterMysekaiRecycleResource(int resourceId, string resourceType)
		{
			foreach (global::Sekai.ApiData.MasterMysekaiRecycleResource value in cachedMaster.mysekaiRecycleResources.Values)
			{
				if (value.resourceId != resourceId || !(value.resourceType == resourceType))
				{
					continue;
				}
				return value;
			}
			return null;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiSiteHousingPreset GetMasterMysekaiSiteHousingPreset()
		{
			return cachedMaster.mysekaiSiteHousingPreset;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiNormalMissionSheet GetMasterMysekaiNormalMissionSheet(int missionSheetId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionSheet> mysekaiNormalMissionSheets = cachedMaster.mysekaiNormalMissionSheets;
			if (mysekaiNormalMissionSheets != null)
			{
				if (!mysekaiNormalMissionSheets.ContainsKey(missionSheetId))
				{
					return null;
				}
				return cachedMaster.mysekaiNormalMissionSheets[missionSheetId];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiNormalMissionSheet> GetMasterMysekaiNormalMissionSheets()
		{
			return cachedMaster.mysekaiNormalMissionSheets?.Values;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission> GetMasterMysekaiNormalMissions(int missionSheetId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>> mysekaiNormalMissions = cachedMaster.mysekaiNormalMissions;
			if (mysekaiNormalMissions != null)
			{
				if (!mysekaiNormalMissions.ContainsKey(missionSheetId))
				{
					return null;
				}
				return cachedMaster.mysekaiNormalMissions[missionSheetId];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiNormalMission GetMasterMysekaiNormalMissions(int missionSheetId, int normalMissionId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>> mysekaiNormalMissions = cachedMaster.mysekaiNormalMissions;
			if (mysekaiNormalMissions != null)
			{
				if (!mysekaiNormalMissions.ContainsKey(missionSheetId))
				{
					return null;
				}
				return cachedMaster.mysekaiNormalMissions[missionSheetId].FirstOrDefault((global::Sekai.ApiData.MasterMysekaiNormalMission x) => x.id == normalMissionId);
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward> GetMasterMysekaiNormalMissionRewards(int normalMissionId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>> mysekaiNormalMissionRewards = cachedMaster.mysekaiNormalMissionRewards;
			if (mysekaiNormalMissionRewards != null)
			{
				if (!mysekaiNormalMissionRewards.ContainsKey(normalMissionId))
				{
					return null;
				}
				return cachedMaster.mysekaiNormalMissionRewards[normalMissionId];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp GetMasterMysekaiNormalMissionRewardMysekaiRankObtainedExp(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp> mysekaiNormalMissionRewardMysekaiRankObtainedExps = cachedMaster.mysekaiNormalMissionRewardMysekaiRankObtainedExps;
			if (mysekaiNormalMissionRewardMysekaiRankObtainedExps != null)
			{
				if (!mysekaiNormalMissionRewardMysekaiRankObtainedExps.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.mysekaiNormalMissionRewardMysekaiRankObtainedExps[id];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup> GetMasterMysekaiMissionMysekaiFixtureGroup(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>> mysekaiMissionMysekaiFixtureGroups = cachedMaster.mysekaiMissionMysekaiFixtureGroups;
			if (mysekaiMissionMysekaiFixtureGroups != null)
			{
				if (!mysekaiMissionMysekaiFixtureGroups.ContainsKey(id))
				{
					return null;
				}
				return cachedMaster.mysekaiMissionMysekaiFixtureGroups[id];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiPhenomena GetMysekaiPhenomena(int phenomenaId, bool outputErrorLog = true)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomena> mysekaiPhenomenas = cachedMaster.mysekaiPhenomenas;
			global::Sekai.ApiData.MasterMysekaiPhenomena masterMysekaiPhenomena;
			string formatMessage;
			if (mysekaiPhenomenas != null)
			{
				if (mysekaiPhenomenas.ContainsKey(phenomenaId))
				{
					masterMysekaiPhenomena = cachedMaster.mysekaiPhenomenas[phenomenaId];
					if (masterMysekaiPhenomena == null)
					{
						if (outputErrorLog)
						{
							formatMessage = $"MasterMysekaiPhenomenaが見つかりません {phenomenaId}";
							goto IL_0125;
						}
						masterMysekaiPhenomena = null;
					}
				}
				else
				{
					if (outputErrorLog)
					{
						formatMessage = $"MasterMysekaiPhenomenaが見つかりません {phenomenaId}";
						goto IL_0125;
					}
					masterMysekaiPhenomena = null;
				}
			}
			else if (!outputErrorLog)
			{
				masterMysekaiPhenomena = null;
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMysekaiPhenomenaがないです");
				masterMysekaiPhenomena = null;
			}
			return masterMysekaiPhenomena;
			IL_0125:
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			masterMysekaiPhenomena = null;
			return masterMysekaiPhenomena;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup> GetMysekaiPhenomenaGroup(int phenomenaGroupId)
		{
			if (!cachedMaster.mysekaiPhenomenaGroups.IsNullOrEmpty())
			{
				if (!cachedMaster.mysekaiPhenomenaGroups.ContainsKey(phenomenaGroupId))
				{
					return null;
				}
				return cachedMaster.mysekaiPhenomenaGroups[phenomenaGroupId];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor GetMysekaiPhenomenaBackgroundColor(int phenomenaId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor> mysekaiPhenomenaBackgroundColors = cachedMaster.mysekaiPhenomenaBackgroundColors;
			if (mysekaiPhenomenaBackgroundColors != null)
			{
				if (!mysekaiPhenomenaBackgroundColors.ContainsKey(phenomenaId))
				{
					return null;
				}
				return cachedMaster.mysekaiPhenomenaBackgroundColors[phenomenaId];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiPhenomenaBgm GetMysekaiPhenomenaBgm(int phenomenaId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBgm> mysekaiPhenomenaBgms = cachedMaster.mysekaiPhenomenaBgms;
			global::Sekai.ApiData.MasterMysekaiPhenomenaBgm masterMysekaiPhenomenaBgm;
			if (mysekaiPhenomenaBgms != null)
			{
				string formatMessage;
				if (mysekaiPhenomenaBgms.ContainsKey(phenomenaId))
				{
					masterMysekaiPhenomenaBgm = cachedMaster.mysekaiPhenomenaBgms[phenomenaId];
					if (masterMysekaiPhenomenaBgm != null)
					{
						return masterMysekaiPhenomenaBgm;
					}
					formatMessage = $"MasterMysekaiPhenomenaBgmが見つかりません phenomenaId:{phenomenaId}";
				}
				else
				{
					formatMessage = $"MasterMysekaiPhenomenaBgmが見つかりません phenomenaId:{phenomenaId}";
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
				masterMysekaiPhenomenaBgm = null;
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterMysekaiPhenomenaBgmがないです");
				masterMysekaiPhenomenaBgm = null;
			}
			return masterMysekaiPhenomenaBgm;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixturePutSound GetMysekaiFixturePutSound(int fixturePutSoundId)
		{
			return cachedMaster.mysekaiFixturePutSounds?[fixturePutSoundId];
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiPhotoEffect GetMasterMysekaiPhotoEffect(int effectId)
		{
			if (cachedMaster.mysekaiPhotoEffects.ContainsKey(effectId))
			{
				return cachedMaster.mysekaiPhotoEffects[effectId];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> GetMysekaiFixtureTimelines()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> mysekaiCharacterTalkFixtureTimeline = cachedMaster.mysekaiCharacterTalkFixtureTimeline;
			if (mysekaiCharacterTalkFixtureTimeline != null)
			{
				return mysekaiCharacterTalkFixtureTimeline.Values;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MysekaiCharacterTalkFixtureTimelineマスタがありません。マスタを確認してください");
			return null;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> GetMysekaiFixtureTimelinesByGroupId(int groupId)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> enumerable = cachedMaster.mysekaiCharacterTalkFixtureTimeline.Values.Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline fixtureTimeline) => fixtureTimeline.groupId == groupId);
			if (!enumerable.Any())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"指定されたgroupId:{groupId}に対応するMysekaiCharacterTalkFixtureTimelineマスタがありません。マスタを確認してください");
			}
			return enumerable;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon GetMasterSystemFixtureTypeIcon(global::Sekai.ApiData.MasterMysekaiFixture mysekaiFixture)
		{
			foreach (global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon value in cachedMaster.mysekaiSystemFixtureTypeIcons.Values)
			{
				if (!(value.mysekaiSystemFixtureType == mysekaiFixture.mysekaiFixtureType))
				{
					continue;
				}
				return value;
			}
			return null;
		}

		

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiCustomFixture[] GetMasterCustomFixtures()
		{
			return cachedMaster.mysekaiCustomFixtures.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixturePlant[] GetMysekaiFixturePlants()
		{
			if (cachedMaster.mysekaiFixturePlants.IsNullOrEmpty())
			{
				return null;
			}
			return cachedMaster.mysekaiFixturePlants.Values.ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixtureTabView> GetMysekaiFixtureTabViews()
		{
			return cachedMaster.mysekaiFixtureTabViews.Values;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureTabView GetMysekaiFixtureTabView(int id)
		{
			return cachedMaster.mysekaiFixtureTabViews[id];
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureMainGenre GetMysekaiFixtureMainGenre(int id)
		{
			return cachedMaster.mysekaiFixtureMainGenres[id];
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixtureMainGenre> GetMysekaiFixtureMainGenreList(int groupId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureMainGenre> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureMainGenre>();
			foreach (global::Sekai.ApiData.MasterMysekaiFixtureMainGenre value in cachedMaster.mysekaiFixtureMainGenres.Values)
			{
				if (value.groupId == groupId)
				{
					list.Add(value);
				}
			}
			return list;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiFixtureSubGenre[] GetMysekaiFixtureSubGenres()
		{
			return cachedMaster.mysekaiFixtureSubGenres.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureSubGenre GetMysekaiFixtureSubGenre(int id)
		{
			if (id >= 1)
			{
				if (cachedMaster.mysekaiFixtureSubGenres.ContainsKey(id))
				{
					return cachedMaster.mysekaiFixtureSubGenres[id];
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMysekaiFixtureSubGenreマスタのid:{id}がありません。マスタを確認してください");
			}
			return null;
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiItemTab[] GetMysekaiItemTabs()
		{
			return cachedMaster.mysekaiItemTabs.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiItemTab GetMysekaiItemTab(int id)
		{
			return cachedMaster.mysekaiItemTabs[id];
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiMaterialTab[] GetMysekaiMaterialTabs()
		{
			return cachedMaster.mysekaiMaterialTabs.Values.ToArray();
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiColorfulPass GetMysekaiColorfulPass()
		{
			return cachedMaster.mysekaiColorfulpass;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiMaterialTab GetMysekaiMaterialTab(int id)
		{
			return cachedMaster.mysekaiMaterialTabs[id];
		}

		[return: System.Diagnostics.CodeAnalysis.NotNull]
		public global::Sekai.ApiData.MasterMysekaiToolTab[] GetMysekaiToolTabs()
		{
			return cachedMaster.mysekaiToolTabs.Values.ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiToolTab GetMysekaiToolTab(int id)
		{
			return cachedMaster.mysekaiToolTabs[id];
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline GetMasterMysekaiFixturePlayerTimeline(int mysekaiFixturePlayerTimelineId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline> mysekaiFixturePlayerTimelines = cachedMaster.mysekaiFixturePlayerTimelines;
			if (mysekaiFixturePlayerTimelines != null)
			{
				if (!mysekaiFixturePlayerTimelines.ContainsKey(mysekaiFixturePlayerTimelineId))
				{
					return null;
				}
				return cachedMaster.mysekaiFixturePlayerTimelines[mysekaiFixturePlayerTimelineId];
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[] GetMasterMysekaiFixtureNPCTimelines(int groupId)
		{
			return (from pair in cachedMaster.mysekaiCharacterTalkFixtureTimeline
				where pair.Value.groupId == groupId
				select pair.Value).ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound> GetMysekaiSiteMysekaiPhenomenaSound(int siteId)
		{
			return cachedMaster.mysekaiSiteMysekaiPhenomenaSounds?.Where((global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound x) => x.mysekaiSiteId == siteId).ToList();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline> GetMasterMysekaiFixturePlayerTimelines(int fixtureId)
		{
			return cachedMaster.mysekaiFixturePlayerTimelines?.Values.Where((global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline x) => x.mysekaiFixtureId == fixtureId).ToList();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout> GetAfterEditLayoutTalks()
		{
			return cachedMaster.mysekaiCharacterTalkTweetAfterEditHousingLayouts?.Values;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiTutorialUseResource GetMasterMysekaiTutorialUseResourceByResourceId(Sekai.Constants.ResourceType type, int resourceId)
		{
			if (!cachedMaster.mysekaiTutorialUseResources.IsNullOrEmpty())
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialUseResource> masterMysekaiTutorialUseResource = GetMasterMysekaiTutorialUseResource(type);
				if (!masterMysekaiTutorialUseResource.IsNullOrEmpty())
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialUseResource>.Enumerator enumerator = masterMysekaiTutorialUseResource.GetEnumerator();
					while (true)
					{
						try
						{
							if (enumerator.MoveNext())
							{
								if (enumerator.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_00ed;
							}
						}
						catch (global::System.Exception ex)
						{
							enumerator.Dispose();
							if (ex == null)
							{
								break;
							}
							throw;
						}
						enumerator.Dispose();
						break;
						IL_00ed:
						if (enumerator.Current.resourceId != resourceId)
						{
							continue;
						}
						((global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialUseResource>.Enumerator)enumerator).Dispose();
						return enumerator.Current;
					}
				}
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialUseResource> GetMasterMysekaiTutorialUseResource(Sekai.Constants.ResourceType type)
		{
			if (cachedMaster.mysekaiTutorialUseResources.IsNullOrEmpty())
			{
				return null;
			}
			return cachedMaster.mysekaiTutorialUseResources.Where((global::Sekai.ApiData.MasterMysekaiTutorialUseResource x) => x.ResourceType == type).ToList();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiReleaseElement[] GetMasterMysekaiReleaseElements()
		{
			return cachedMaster.mysekaiReleaseElements;
		}

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction GetMasterMysekaiNPCAloneAction(int characterUnitId)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction masterMysekaiCharacterTalkSoloAction = cachedMaster.mysekaiCharacterTalkSoloActions.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction action) => action.gameCharacterUnitId == characterUnitId);
			if (masterMysekaiCharacterTalkSoloAction == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"一人行動用のマスタを取得しようとしましたが、{characterUnitId}のマスタは存在しませんでした");
			}
			return masterMysekaiCharacterTalkSoloAction;
		}

		public global::Sekai.ApiData.MasterMysekaiMissionPass GetMasterMysekaiMissionPass(int periodId)
		{
			global::Sekai.ApiData.MasterMysekaiMissionPass[] mysekaiMissionPasses = cachedMaster.mysekaiMissionPasses;
			if (mysekaiMissionPasses != null)
			{
				return mysekaiMissionPasses.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiMissionPass x) => x.liveMissionPeriodId == periodId);
			}
			global::CP.LogUtility.LogError("MasterMysekaiMissionPassがnullです");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter> GetMasterMysekaiLiveMissionRewardGameCharacter(int groupId)
		{
			global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[] mysekaiLiveMissionRewardGameCharacters = cachedMaster.mysekaiLiveMissionRewardGameCharacters;
			if (mysekaiLiveMissionRewardGameCharacters != null)
			{
				return mysekaiLiveMissionRewardGameCharacters.Where((global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter x) => x.groupId == groupId).ToList();
			}
			global::CP.LogUtility.LogError("mysekaiLiveMissionRewardGameCharactersがnullです");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture> GetMasterMysekaiLiveMissionRewardMysekaiFixture(int groupId)
		{
			global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[] mysekaiLiveMissionRewardMysekaiFixtures = cachedMaster.mysekaiLiveMissionRewardMysekaiFixtures;
			if (mysekaiLiveMissionRewardMysekaiFixtures != null)
			{
				return mysekaiLiveMissionRewardMysekaiFixtures.Where((global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture x) => x.groupId == groupId).ToList();
			}
			global::CP.LogUtility.LogError("mysekaiLiveMissionRewardMysekaiFixturesがnullです");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture> GetMasterMysekaiLiveMissionRewardMysekaiFixtureAll()
		{
			global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[] mysekaiLiveMissionRewardMysekaiFixtures = cachedMaster.mysekaiLiveMissionRewardMysekaiFixtures;
			if (mysekaiLiveMissionRewardMysekaiFixtures != null)
			{
				return mysekaiLiveMissionRewardMysekaiFixtures.ToList();
			}
			global::CP.LogUtility.LogError("mysekaiLiveMissionRewardMysekaiFixturesがnullです");
			return null;
		}

		public global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit GetMasterMysekaiTutorialMysekaiStaminaLimit(int staminaLimitId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit> mysekaiTutorialMysekaiStaminaLimits = cachedMaster.mysekaiTutorialMysekaiStaminaLimits;
			if (mysekaiTutorialMysekaiStaminaLimits != null && mysekaiTutorialMysekaiStaminaLimits.ContainsKey(staminaLimitId))
			{
				return cachedMaster.mysekaiTutorialMysekaiStaminaLimits[staminaLimitId];
			}
			global::CP.LogUtility.LogError($"GetMasterMysekaiTutorialMysekaiStaminaLimitに対象のデータがありません staminaLimitId:{staminaLimitId}");
			return null;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit> GetMasterMysekaiTutorialMysekaiStaminaLimits()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit> mysekaiTutorialMysekaiStaminaLimits = cachedMaster.mysekaiTutorialMysekaiStaminaLimits;
			if (mysekaiTutorialMysekaiStaminaLimits != null)
			{
				return mysekaiTutorialMysekaiStaminaLimits.Values;
			}
			global::CP.LogUtility.LogError("MasterMysekaiTutorialMysekaiStaminaLimitsがnullです");
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup> GetMysekaiTutorialMysekaiSiteHarvestFixtureGroups(int groupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>> mysekaiTutorialMysekaiSiteHarvestFixtureGroups = cachedMaster.mysekaiTutorialMysekaiSiteHarvestFixtureGroups;
			if (mysekaiTutorialMysekaiSiteHarvestFixtureGroups != null)
			{
				if (!mysekaiTutorialMysekaiSiteHarvestFixtureGroups.ContainsKey(groupId))
				{
					global::CP.LogUtility.LogError("mysekaiTutorialMysekaiSiteHarvestFixtureGroupがnullです");
					return null;
				}
				return cachedMaster.mysekaiTutorialMysekaiSiteHarvestFixtureGroups[groupId];
			}
			global::CP.LogUtility.LogError("mysekaiTutorialMysekaiSiteHarvestFixtureGroupがnullです");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IList<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone> GetMasterMysekaiSiteHousingLayoutUnavailableZones(int siteLayoutId)
		{
			if (cachedMaster.mysekaiSiteHousingLayoutUnavailableZones.IsNullOrEmpty())
			{
				return null;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone>();
			global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[] mysekaiSiteHousingLayoutUnavailableZones = cachedMaster.mysekaiSiteHousingLayoutUnavailableZones;
			if (mysekaiSiteHousingLayoutUnavailableZones.Length < 1)
			{
				return list;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone masterMysekaiSiteHousingLayoutUnavailableZone = mysekaiSiteHousingLayoutUnavailableZones[(nint)num];
				if (masterMysekaiSiteHousingLayoutUnavailableZone.mysekaiSiteLayoutId == siteLayoutId)
				{
					list.Add(masterMysekaiSiteHousingLayoutUnavailableZone);
				}
				if (num2 + 1 >= mysekaiSiteHousingLayoutUnavailableZones.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
			return list;
		}

		

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(int fixtureId)
		{
			string formatMessage;
			object[] args;
			if (cachedMaster.mysekaiFixtureGameCharacterGroupPerformanceBonuses != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture fixture = GetMysekaiFixtures()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixture x) => x.id == fixtureId);
				if (fixture != null)
				{
					return cachedMaster.mysekaiFixtureGameCharacterGroupPerformanceBonuses.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus x) =>
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture = fixture;
						return x.mysekaiFixtureGameCharacterGroupId == masterMysekaiFixture.mysekaiFixtureGameCharacterGroupPerformanceBonusId;
					});
				}
				formatMessage = $"家具が見つかりません id: {fixtureId}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "mysekaiFixtureGameCharacterGroupPerformanceBonusesがnull";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[] GetMysekaiFixtureGameCharacterGroupPerformanceBonuses()
		{
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[] mysekaiFixtureGameCharacterGroupPerformanceBonuses = cachedMaster.mysekaiFixtureGameCharacterGroupPerformanceBonuses;
			if (mysekaiFixtureGameCharacterGroupPerformanceBonuses == null)
			{
				global::CP.LogUtility.LogError("mysekaiFixtureGameCharacterGroupPerformanceBonusesがnull");
			}
			return mysekaiFixtureGameCharacterGroupPerformanceBonuses;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[] GetMysekaiFixtureGameCharacterGroupsById(int groupId)
		{
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[] mysekaiFixtureGameCharacterGroups = cachedMaster.mysekaiFixtureGameCharacterGroups;
			if (mysekaiFixtureGameCharacterGroups != null)
			{
				return mysekaiFixtureGameCharacterGroups.Where((global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup x) => x.groupId == groupId).ToArray();
			}
			global::CP.LogUtility.LogError("mysekaiFixtureGameCharacterGroupsがnull");
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit GetMysekaiFixtureGameCharacterPerformanceBonusLimit()
		{
			return cachedMaster.mysekaiFixtureGameCharacterPerformanceBonusLimit;
		}

		public global::Sekai.ApiData.MasterMysekaiHousingExhibition[] GetMasterMysekaiHousingExhibitionInSeason()
		{
			return cachedMaster.mysekaiHousingExhibitions.Where((global::Sekai.ApiData.MasterMysekaiHousingExhibition x) => TimeUtility.IsWithinCurrentTime(x.startAt, x.endAt)).ToArray();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiHousingCompetition[] GetMysekaiHousingCompetitionList()
		{
			return cachedMaster.mysekaiHousingCompetitions;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[] GetMysekaiHousingCompetitionLotteryHourList()
		{
			return cachedMaster.mysekaiHousingCompetitionLotteryHours;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[] GetMysekaiHousingCompetitionReviewRankList()
		{
			return cachedMaster.mysekaiHousingCompetitionReviewRanks;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[] GetMysekaiFixtureDisassembleResources()
		{
			if (cachedMaster.mysekaiFixtureDisassembleResources.IsNullOrEmpty())
			{
				return null;
			}
			return cachedMaster.mysekaiFixtureDisassembleResources;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource GetMysekaiFixtureDisassembleResource(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource masterMysekaiFixtureDisassembleResource;
			if (!cachedMaster.mysekaiFixtureDisassembleResources.IsNullOrEmpty())
			{
				global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[] mysekaiFixtureDisassembleResources = cachedMaster.mysekaiFixtureDisassembleResources;
				int num = mysekaiFixtureDisassembleResources.Length;
				if (num < 1)
				{
					masterMysekaiFixtureDisassembleResource = null;
				}
				else
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						masterMysekaiFixtureDisassembleResource = mysekaiFixtureDisassembleResources[(nint)num3];
						if (masterMysekaiFixtureDisassembleResource.mysekaiFixtureId == fixtureId)
						{
							break;
						}
						if (num != num2 + 1)
						{
							num3 = (uint)(num2 + 1);
							num2++;
							continue;
						}
						masterMysekaiFixtureDisassembleResource = null;
						break;
					}
				}
			}
			else
			{
				masterMysekaiFixtureDisassembleResource = null;
			}
			return masterMysekaiFixtureDisassembleResource;
		}

		public void DeleteMasterResourceBoxExceptMysekai()
		{
			global::Cysharp.Text.Utf8ValueStringBuilder utf8ValueStringBuilder = default;
			if (cachedMaster.ResourceBoxData.resourceBoxes != null)
			{
				utf8ValueStringBuilder = global::Cysharp.Text.ZString.CreateUtf8StringBuilder();
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
				try
				{
					utf8ValueStringBuilder.AppendLine("ResourceBoxの一覧");
					global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>>.Enumerator enumerator = cachedMaster.ResourceBoxData.resourceBoxes.GetEnumerator();
					int num = 0;
					try
					{
						while (enumerator.MoveNext())
						{
							num = enumerator.Current.Value.Count + num;
						}
					}
					finally
					{
						enumerator.Dispose();
					}
					global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
					global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>>.Enumerator enumerator2 = cachedMaster.ResourceBoxData.resourceBoxes.GetEnumerator();
					int num2 = 0;
					try
					{
						while (enumerator2.MoveNext())
						{
							global::System.Collections.Generic.KeyValuePair<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>> current = enumerator2.Current;
							int count = current.Value.Count;
							int count2 = current.Value.Count;
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
							utf8ValueStringBuilder.AppendFormat("{0} データ件数: {1} ({2:F1}％)", current.Key, count, (float)count2 * 100f / (float)num);
							utf8ValueStringBuilder.AppendLine();
							uint num3 = _003CPrivateImplementationDetails_003E.ComputeStringHash(current.Key);
							bool flag;
							if (num3 < 1923263715)
							{
								if (num3 <= 657511551)
								{
									if (num3 <= 393314237)
									{
										switch (num3)
										{
										default:
											continue;
										case 393314237u:
											flag = current.Key == "event_exchange";
											break;
										case 26742573u:
											flag = current.Key == "virtual_shop_item";
											break;
										}
									}
									else
									{
										switch (num3)
										{
										default:
											continue;
										case 657511551u:
											flag = current.Key == "paid_virtual_live_shop_item";
											break;
										case 608241642u:
											flag = current.Key == "master_lesson_reward";
											break;
										}
									}
								}
								else if (num3 <= 1141414955)
								{
									switch (num3)
									{
									default:
										continue;
									case 1141414955u:
										flag = current.Key == "virtual_live_reward";
										break;
									case 993312176u:
										flag = current.Key == "event_ranking_reward";
										break;
									}
								}
								else
								{
									switch (num3)
									{
									default:
										continue;
									case 1923263714u:
										flag = current.Key == "cheerful_carnival_reward";
										break;
									case 1695696410u:
										flag = current.Key == "login_bonus";
										break;
									}
								}
							}
							else if (num3 <= 2920910362u)
							{
								if (num3 <= 2318737233u)
								{
									switch (num3)
									{
									default:
										continue;
									case 2318737233u:
										flag = current.Key == "gift_detail";
										break;
									case 2254699510u:
										flag = current.Key == "rank_match_season_tier_reward";
										break;
									}
								}
								else
								{
									switch (num3)
									{
									default:
										continue;
									case 2920910362u:
										flag = current.Key == "world_bloom_chapter_ranking_reward";
										break;
									case 2640667545u:
										flag = current.Key == "gacha_ceil_exchange";
										break;
									}
								}
							}
							else if (num3 <= 3691100201u)
							{
								switch (num3)
								{
								default:
									continue;
								case 3691100201u:
									flag = current.Key == "bonds_reward";
									break;
								case 2962027993u:
									flag = current.Key == "shop_item";
									break;
								}
							}
							else
							{
								switch (num3)
								{
								default:
									continue;
								case 4117941542u:
									flag = current.Key == "cheerful_carnival_result_reward";
									break;
								case 3904612535u:
									flag = current.Key == "character_rank_reward";
									break;
								}
							}
							if (flag)
							{
								bool flag2 = hashSet.Add(current.Key);
								num2 = current.Value.Count + num2;
							}
						}
					}
					finally
					{
						enumerator2.Dispose();
					}
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
					utf8ValueStringBuilder.AppendFormat("合計データ件数: {0}", num);
					utf8ValueStringBuilder.AppendLine();
					global::UnityEngine.Debug.Log(utf8ValueStringBuilder.ToString());
					if (hashSet.Count < 1)
					{
						return;
					}
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
					utf8ValueStringBuilder.Clear();
					utf8ValueStringBuilder.AppendLine("MasterResourceBoxを削除します");
					utf8ValueStringBuilder.AppendFormat("削除したデータ件数: {0} ({1:F1}％)", num2, (float)num2 * 100f / (float)num);
					utf8ValueStringBuilder.AppendLine();
					foreach (string item in hashSet)
					{
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
						utf8ValueStringBuilder.AppendLine(item);
						bool flag3 = cachedMaster.ResourceBoxData.resourceBoxes.Remove(item);
					}
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
					global::UnityEngine.Debug.Log(utf8ValueStringBuilder.ToString());
					return;
				}
				finally
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
					utf8ValueStringBuilder.Dispose();
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterResourceBoxがnullです");
		}

		public void DeleteCostumeMastersForMysekai()
		{
			{
				return;
			}
			CachedMaserDataAll cachedMaserDataAll = cachedMaster;
			if (cachedMaserDataAll.billingShopTabChildren != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterBillingShopTabChildren> list = new global::System.Collections.Generic.List<global::Sekai.MasterBillingShopTabChildren>();
				MasterBillingShopTabChildren[] billingShopTabChildren = cachedMaster.billingShopTabChildren;
				if (billingShopTabChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						MasterBillingShopTabChildren masterBillingShopTabChildren = billingShopTabChildren[(nint)num];
						
						if (num2 + 1 >= billingShopTabChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				cachedMaster.billingShopTabChildren = list.ToArray();
				cachedMaserDataAll = cachedMaster;
			}
			if (cachedMaserDataAll.costume3ds != null)
			{
				cachedMaserDataAll.costume3ds = null;
				cachedMaserDataAll = cachedMaster;
			}
			if (cachedMaserDataAll.episodeMusicVideoCostumes != null)
			{
				cachedMaserDataAll.episodeMusicVideoCostumes = null;
				cachedMaserDataAll = cachedMaster;
			}
			if (cachedMaserDataAll.worldBloomCostume2ds != null)
			{
				cachedMaserDataAll.worldBloomCostume2ds = null;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[] GetMasterMysekaiFixtureIdleTimelines(int fixtureId)
		{
			if (cachedMaster.mysekaiFixtureIdleTimelines != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline>();
				global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[] mysekaiFixtureIdleTimelines = cachedMaster.mysekaiFixtureIdleTimelines;
				if (mysekaiFixtureIdleTimelines.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline masterMysekaiFixtureIdleTimeline = mysekaiFixtureIdleTimelines[(nint)num];
						if (masterMysekaiFixtureIdleTimeline.mysekaiFixtureId == fixtureId)
						{
							list.Add(masterMysekaiFixtureIdleTimeline);
						}
						if (num2 + 1 >= mysekaiFixtureIdleTimelines.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return list.ToArray();
				}
				return list.ToArray();
			}
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d> GetMasterMysekaiFixtureCharacter2ds(int fixtureId)
		{
			if (cachedMaster.mysekaiFixtureCharacter2ds.IsNullOrEmpty())
			{
				return new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d>();
			}
			return cachedMaster.mysekaiFixtureCharacter2ds.Where((global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d x) => x.mysekaiFixtureId == fixtureId).ToList();
		}

		public void ResetResourceBoxDeletedForStreamingLive()
		{
			IsResourceBoxDeletedForStreamingLive = false;
		}

		public bool DeleteMasterResourceBoxExceptStreamingLive()
		{
			global::Cysharp.Text.Utf8ValueStringBuilder utf8ValueStringBuilder = default;
			SnippetMasterResourceBoxCacheData resourceBoxData = cachedMaster.ResourceBoxData;
			if (resourceBoxData != null)
			{
				if (resourceBoxData.resourceBoxes == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "StreamingLive入場時削除: ResourceBoxData または resourceBoxes が null です");
				}
				else
				{
					try
					{
						utf8ValueStringBuilder = global::Cysharp.Text.ZString.CreateUtf8StringBuilder();
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
						try
						{
							utf8ValueStringBuilder.AppendLine("=== StreamingLive: ResourceBox削除開始 ===");
							global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
							global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>>.Enumerator enumerator = cachedMaster.ResourceBoxData.resourceBoxes.GetEnumerator();
							int num = 0;
							int num2 = 0;
							int num3;
							try
							{
								while (true)
								{
									num3 = num2;
									if (!enumerator.MoveNext())
									{
										break;
									}
									global::System.Collections.Generic.KeyValuePair<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>> current = enumerator.Current;
									num3 = num2;
									num3 = num2;
									int count = current.Value.Count;
									num3 = count + num2;
									uint num4 = _003CPrivateImplementationDetails_003E.ComputeStringHash(current.Key);
									bool flag;
									if (num4 < 1923263715)
									{
										if (num4 <= 657511551)
										{
											if (num4 <= 393314237)
											{
												switch (num4)
												{
												default:
													num2 = count + num2;
													continue;
												case 393314237u:
													num3 = count + num2;
													flag = current.Key == "event_exchange";
													break;
												case 26742573u:
													num3 = count + num2;
													flag = current.Key == "virtual_shop_item";
													break;
												}
											}
											else
											{
												switch (num4)
												{
												default:
													num2 = count + num2;
													continue;
												case 657511551u:
													num3 = count + num2;
													flag = current.Key == "paid_virtual_live_shop_item";
													break;
												case 608241642u:
													num3 = count + num2;
													flag = current.Key == "master_lesson_reward";
													break;
												}
											}
										}
										else if (num4 <= 1141414955)
										{
											switch (num4)
											{
											default:
												num2 = count + num2;
												continue;
											case 1141414955u:
												num3 = count + num2;
												flag = current.Key == "virtual_live_reward";
												break;
											case 993312176u:
												num3 = count + num2;
												flag = current.Key == "event_ranking_reward";
												break;
											}
										}
										else
										{
											switch (num4)
											{
											default:
												num2 = count + num2;
												continue;
											case 1923263714u:
												num3 = count + num2;
												flag = current.Key == "cheerful_carnival_reward";
												break;
											case 1695696410u:
												num3 = count + num2;
												flag = current.Key == "login_bonus";
												break;
											}
										}
									}
									else if (num4 <= 2920910362u)
									{
										if (num4 <= 2318737233u)
										{
											switch (num4)
											{
											default:
												num2 = count + num2;
												continue;
											case 2318737233u:
												num3 = count + num2;
												flag = current.Key == "gift_detail";
												break;
											case 2254699510u:
												num3 = count + num2;
												flag = current.Key == "rank_match_season_tier_reward";
												break;
											}
										}
										else
										{
											switch (num4)
											{
											default:
												num2 = count + num2;
												continue;
											case 2920910362u:
												num3 = count + num2;
												flag = current.Key == "world_bloom_chapter_ranking_reward";
												break;
											case 2640667545u:
												num3 = count + num2;
												flag = current.Key == "gacha_ceil_exchange";
												break;
											}
										}
									}
									else if (num4 <= 3691100201u)
									{
										switch (num4)
										{
										default:
											num2 = count + num2;
											continue;
										case 3691100201u:
											num3 = count + num2;
											flag = current.Key == "bonds_reward";
											break;
										case 2962027993u:
											num3 = count + num2;
											flag = current.Key == "shop_item";
											break;
										}
									}
									else
									{
										switch (num4)
										{
										default:
											num2 = count + num2;
											continue;
										case 4117941542u:
											num3 = count + num2;
											flag = current.Key == "cheerful_carnival_result_reward";
											break;
										case 3904612535u:
											num3 = count + num2;
											flag = current.Key == "character_rank_reward";
											break;
										}
									}
									if (!flag)
									{
										num2 = count + num2;
										continue;
									}
									num3 = count + num2;
									num3 = count + num2;
									bool flag2 = hashSet.Add(current.Key);
									num3 = count + num2;
									num = current.Value.Count + num;
									num2 = count + num2;
								}
								num3 = num2;
							}
							finally
							{
								enumerator.Dispose();
							}
							if (hashSet.Count >= 1)
							{
								foreach (string item in hashSet)
								{
									bool flag3 = cachedMaster.ResourceBoxData.resourceBoxes.Remove(item);
								}
								IsResourceBoxDeletedForStreamingLive = true;
								float arg = ((num3 <= 0) ? 0f : ((float)num * 100f / (float)num3));
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
								utf8ValueStringBuilder.AppendFormat("削除したResourceBox件数: {0} / {1} ({2:F1}％)", num, num3, arg);
								utf8ValueStringBuilder.AppendLine();
								return true;
							}
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
							utf8ValueStringBuilder.AppendLine("削除対象のResourceBoxなし");
							return false;
						}
						finally
						{
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf8ValueStringBuilder).TypeHandle);
							utf8ValueStringBuilder.Dispose();
						}
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "StreamingLive入場時削除: ResourceBoxData または resourceBoxes が null です");
			}
			return false;
		}
	}
}
