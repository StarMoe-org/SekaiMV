using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Sekai.MVPlayer;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMusicVideoSelect : ScreenLayer
	{
		public class BootArg : BootArgBase
		{
			public global::UnityEngine.Transform cellPhoneDefaultTransform;
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.MusicViewDataBase, int> _003C_003E9__69_1;

			public static global::System.Func<global::Sekai.MusicViewDataBase, int> _003C_003E9__69_2;

			public static global::System.Func<global::Sekai.MusicViewDataBase, long> _003C_003E9__69_4;

			public static global::System.Func<global::Sekai.MusicViewDataBase, int> _003C_003E9__69_5;

			public static global::System.Func<global::Sekai.MusicViewDataBase, string> _003C_003E9__69_7;

			public static global::System.Func<global::Sekai.MusicViewDataBase, int> _003C_003E9__69_8;

			public static global::System.Func<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase>, bool> _003C_003E9__79_0;

			public static global::System.Func<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase>, int> _003C_003E9__79_1;

			public static global::System.Func<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase>, global::Sekai.MusicViewDataBase> _003C_003E9__79_2;

			internal int _003CSortDisplayDataList_003Eb__69_1(MusicViewDataBase x)
			{
				MasterMusicAllModel masterMusicAll = x.MasterMusicAll;
				if (masterMusicAll != null)
				{
					MasterMusicModel music = masterMusicAll.Music;
					if (music == null)
					{
						return int.MaxValue;
					}
					int seq = music.Seq;
					int? num = null;
					num = seq;
					return num.HasValue ? num.GetValueOrDefault() : int.MaxValue;
				}
				return int.MaxValue;
			}

			internal int _003CSortDisplayDataList_003Eb__69_2(MusicViewDataBase x)
			{
				return x.SelectedId;
			}

			internal long _003CSortDisplayDataList_003Eb__69_4(MusicViewDataBase x)
			{
				return x.PublishedAt;
			}

			internal int _003CSortDisplayDataList_003Eb__69_5(MusicViewDataBase x)
			{
				MasterMusicAllModel masterMusicAll = x.MasterMusicAll;
				if (masterMusicAll != null)
				{
					MasterMusicModel music = masterMusicAll.Music;
					if (music == null)
					{
						return int.MaxValue;
					}
					int seq = music.Seq;
					int? num = null;
					num = seq;
					return num.HasValue ? num.GetValueOrDefault() : int.MaxValue;
				}
				return int.MaxValue;
			}

			internal string _003CSortDisplayDataList_003Eb__69_7(MusicViewDataBase x)
			{
				return x.MasterMusicAll?.Music?.Pronunciation;
			}

			internal int _003CSortDisplayDataList_003Eb__69_8(MusicViewDataBase x)
			{
				MasterMusicAllModel masterMusicAll = x.MasterMusicAll;
				if (masterMusicAll != null)
				{
					MasterMusicModel music = masterMusicAll.Music;
					if (music == null)
					{
						return int.MaxValue;
					}
					int seq = music.Seq;
					int? num = null;
					num = seq;
					return num.HasValue ? num.GetValueOrDefault() : int.MaxValue;
				}
				return int.MaxValue;
			}

			internal bool _003CCreateAllMusicViewDataBases_003Eb__79_0(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> musicAllKeyValuePair)
			{
				return MusicUtility.HasAnyMV(musicAllKeyValuePair.Value.MasterMusicAll);
			}

			internal int _003CCreateAllMusicViewDataBases_003Eb__79_1(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> keyValue)
			{
				return keyValue.Key;
			}

			internal MusicViewDataBase _003CCreateAllMusicViewDataBases_003Eb__79_2(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> keyValue)
			{
				return keyValue.Value;
			}
		}

		private const MusicDifficulty FIXED_MUSIC_DIFFICULTY = MusicDifficulty.easy;

		private const LiveType FIXED_LIVE_TYPE = LiveType.solo;

		private const MusicPlayType FIXED_PLAY_TYPE = MusicPlayType.solo;

		[global::UnityEngine.SerializeField]
		private MusicSelect musicSelect;

		/// <summary>SekaiMV: the song picked in the list (MVLaunch hands it to the start panel on the way back), 0 for none.</summary>
		public int SelectedMusicId => musicSelect != null ? musicSelect.SelectedMusicId : 0;

		[global::UnityEngine.SerializeField]
		private MusicSelectUnitTabList categoryTabList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown sortDropDown;

		[global::UnityEngine.SerializeField]
		private FreeWordFilterContent freeWordFilterContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton filterButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage filterOnImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage filterOffImage;

		private ScreenLayerMusicVideoCellPhone cellPhone;

		private bool isFirstSetting = true;

		private int initMusicId;

		private MusicVideoSortKey sortKey;

		private MusicSelectMVFilterType[] unCheckedFilterMVTypes;

		private LastSelectedMusicConfig lastSelectedMusicSelectLastConfig;

		private MusicVideoFilterDialog mvFilterDialog;

		private CategoryTabType categoryTabType;

		private MusicViewDataBase selectMusicCellData;

		private ChangeVocalSubWindowDialog changeVocalSubWindowDialog;

		private readonly global::System.Collections.Generic.HashSet<int> autoSwitchedVocalMusicIds = new global::System.Collections.Generic.HashSet<int>();

		private CategoryTabType[] categoryTabCellDataList;

		private global::System.Collections.Generic.HashSet<string> cacheLoadAssetBundleJacketNames;

		protected OutGameBGMController bgmController;

		protected DefaultMusicType defaultMusicType;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> musicAllCellDataListMap;

		protected MusicViewDataBase[] MusicDisplayCellDataList;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> allMusicViewDataBases;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> AllMusicViewDataBases
		{
			get
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> dictionary = allMusicViewDataBases;
				if (dictionary == null)
				{
					dictionary = (allMusicViewDataBases = CreateAllMusicViewDataBases());
				}
				return dictionary;
			}
		}

		protected virtual CategoryTabType[] CreateFilteringTabDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.CategoryTabType> list = new global::System.Collections.Generic.List<global::Sekai.CategoryTabType>();
			list.Add(CategoryTabType.ALL);
			list.Add(CategoryTabType.VOCALOID);
			list.Add(CategoryTabType.LIGHT_MUSIC_CLUB);
			list.Add(CategoryTabType.IDOL);
			list.Add(CategoryTabType.STREET);
			list.Add(CategoryTabType.THEME_PARK);
			list.Add(CategoryTabType.SCHOOL_REFUSAL);
			list.Add(CategoryTabType.OTHER);
			int num = 1;
			while (num + -1 < MusicUtility.MAX_MYLIST_COUNT)
			{
				CategoryTabType item = MusicUtility.MyListIndexToCategoryType(num + -1);
				UserMusicMyList myList = MusicUtility.GetMyList(num);
				if (myList != null && myList.musicIds.Any())
				{
					list.Add(item);
				}
				num++;
			}
			return list.ToArray();
		}

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenLayerMusicVideoCellPhone.BootArg bootArg2;
			if (bootArg != null)
			{
				if (!(bootArg is BootArg))
				{
					bootArg2 = null;
				}
				else
				{
					BootArg bootArg3 = bootArg as BootArg;
					if (ScreenInsertDirection != InsertDirection.Forward)
					{
						bootArg2 = null;
					}
					else
					{
						bootArg2 = new ScreenLayerMusicVideoCellPhone.BootArg();
						bootArg2.defaultTransform = bootArg3.cellPhoneDefaultTransform;
					}
				}
			}
			else
			{
				bootArg2 = null;
			}
			ScreenManager.Instance.AddScreen(MenuScreenType.MusicVideoCellPhone);
			cellPhone = ScreenManager.Instance.GetLayerComponent<ScreenLayerMusicVideoCellPhone>(MenuScreenType.MusicVideoCellPhone);
			cellPhone.SetBootData(bootArg2);
			bgmController = OutGameController.Instance.BGMController;
			bgmController.FadeTime = 0.3f;
			LoadSettingFromSaveData();
			allMusicViewDataBases = CreateAllMusicViewDataBases();
			musicAllCellDataListMap = AllMusicViewDataBases;
			CreateData();
			MusicSelectLastSettingData settingDataConfig = lastSelectedMusicSelectLastConfig.SettingDataConfig;
			musicSelect.Initialize(settingDataConfig.MusicSelectViewMode, OnSelectMusic);
			filterButton.RemoveAllAndAddListener(OnClickFilter);
			filterButton.gameObject.SetActive(value: false); // SekaiMV: the filter chooses between 3D, 2D and original MVs; only 3D is here
			UpdateFilterIcon();
			SetSortOptions();
			ScreenBootDone();
		}

		private void CreateData()
		{
			CreateTabData();
			MusicDisplayCellDataList = CreateDisplayMusicData();
			CreateSelectMusicCellData();
			ApplySelectedVocal(null);
		}

		private void CreateSelectMusicCellData()
		{
			if (!MusicDisplayCellDataList.IsNullOrEmpty())
			{
				if (initMusicId <= 0)
				{
					selectMusicCellData = null;
				}
				else if (MusicDisplayCellDataList.FirstOrDefault((MusicViewDataBase x) => x.SelectedId == initMusicId) != null)
				{
					selectMusicCellData = new MusicViewDataBase(initMusicId, MusicPlayType.solo, LiveType.solo);
				}
				else
				{
					selectMusicCellData = MusicDisplayCellDataList.First();
				}
			}
			else
			{
				selectMusicCellData = null;
			}
		}

		protected override void OnInitComponent()
		{
			OutGameController instance = OutGameController.Instance;
			global::System.Delegate obj = global::System.Delegate.Combine(instance.OnApplyOption, new global::System.Action(OnApplyOption));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnApplyOption = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnApplyOption = null;
			}
			SetupCellPhone();
			musicSelect.Setup(MusicDisplayCellDataList, MusicDifficulty.easy, MusicPlayType.solo, LiveType.solo, selectMusicCellData, MusicSelect.CellViewMode.MV);
			SetupFilterContent();
		}

		private void SetupCellPhone()
		{
			MusicViewDataBase musicViewDataBase = selectMusicCellData;
			int musicId;
			int vocalId;
			if (musicViewDataBase?.MasterMusicVocal != null)
			{
				MasterMusicVocalModel masterMusicVocal = musicViewDataBase.MasterMusicVocal;
				musicId = musicViewDataBase.SelectedId;
				vocalId = masterMusicVocal.Id;
			}
			else
			{
				musicId = 0;
				vocalId = 0;
			}
			ScreenLayerMusicVideoCellPhone.MusicSelectData musicSelectData = new ScreenLayerMusicVideoCellPhone.MusicSelectData(musicId, vocalId, MusicDifficulty.easy, LiveType.solo);
			cellPhone.SetupMusicSelect(musicSelectData);
			cellPhone.OnClickDecide = OnClickCellPhoneDecide;
			cellPhone.OnClickChangeVocal = OnClickCellPhoneChangeVocal;
		}

		private void SetupFilterContent()
		{
			freeWordFilterContent.OnFiltered = (string freeWord) =>
			{
				OnUpdateFilterSetting();
			};
		}

		protected virtual void SetSortOptions()
		{
			sortDropDown.ClearOptions();
			global::Sekai.UI.CustomDropdown customDropdown = sortDropDown;
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(WordingManager.Get("WORD_DEFAULT"));
			list.Add(WordingManager.Get("WORD_PUBLISHED_ORDER"));
			list.Add(WordingManager.Get("WORD_ALPHABETICAL_ORDER"));
			customDropdown.AddOptions(list);
			sortDropDown.onValueChanged.RemoveAllListeners();
			sortDropDown.value = (int)sortKey;
			sortDropDown.onValueChanged.AddListener(OnChangeSort);
		}

		private void OnChangeSort(int index)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			sortKey = (MusicVideoSortKey)index;
			SaveSortFilterConfig();
			UpdateMusicListView();
		}

		private void OnSelectMusic(MusicViewDataBase musicData)
		{
			MusicViewDataBase previous = selectMusicCellData;
			selectMusicCellData = musicData;
			ApplySelectedVocal(previous);
			UpdateCellPhoneView();
			PlayBgm(selectMusicCellData);
		}

		private MusicViewDataBase[] CreateDisplayMusicData()
		{
			return SortDisplayDataList(GetFilteredCellDataList(AllMusicViewDataBases, unCheckedFilterMVTypes, categoryTabType), sortKey);
		}

		public void OnClickCellPhoneDecide()
		{
			if (selectMusicCellData?.MasterMusicVocal == null) return;
			MusicItemData itemData = new MusicItemData(selectMusicCellData.SelectedId, selectMusicCellData.MasterMusicVocal.Id);
			if (itemData.VocalData == null) return;
			ScreenManager.Instance.PushUIScreen(MenuScreenType.MusicVideoConfirm);
			ScreenLayerMusicVideoConfirm layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerMusicVideoConfirm>(MenuScreenType.MusicVideoConfirm);
			ApplyAutoSwitchedVocal(itemData);
			layerComponent.ItemData = itemData;
			layerComponent.CategoryTabType = categoryTabType;
		}

		public void OnClickCellPhoneChangeVocal()
		{
			if (selectMusicCellData?.MasterMusicVocal == null) return;
			changeVocalSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<ChangeVocalSubWindowDialog>(null, OnChangeVocal, allowCloseExternal: true, DialogType.ChangeVocalSubWindowDialog);
			MusicViewDataBase musicViewDataBase = selectMusicCellData;
			MasterMusicVocalModel masterMusicVocal = musicViewDataBase.MasterMusicVocal;
			changeVocalSubWindowDialog.Setup(musicViewDataBase.SelectedId, masterMusicVocal.Id, isSelectOnly: false, null, IsWatchableMvVocal);
		}

		private bool IsWatchableMvVocal(MasterMusicVocalModel vocal)
		{
			return MusicUtility.HasAnyWatchableMv(selectMusicCellData.SelectedId, vocal.Id);
		}

		private void ApplySelectedVocal(MusicViewDataBase previous)
		{
			MasterMusicAll music = selectMusicCellData?.MasterMusicAll?.MasterMusicAll;
			if (music == null) return;
			// Filters and list refreshes can replace the view object for the same song. Keep a manual choice then.
			int id = previous?.SelectedId == selectMusicCellData.SelectedId ? (previous.MasterMusicVocal?.Id ?? 0) : 0;
			if (!MVVocalSelection.IsValid(music, id))
			{
				autoSwitchedVocalMusicIds.Remove(selectMusicCellData.SelectedId);
				id = MVVocalSelection.Resolve(music);
			}
			if (id <= 0) return;
			if (selectMusicCellData.MasterMusicVocal?.Id != id) selectMusicCellData.SetMasterMusicVocal(id);
			SwitchToWatchableVocalIfNeeded();
		}

		private void SwitchToWatchableVocalIfNeeded()
		{
			MusicViewDataBase musicViewDataBase = selectMusicCellData;
			if (musicViewDataBase == null)
			{
				return;
			}
			MasterMusicVocalModel masterMusicVocal = musicViewDataBase.MasterMusicVocal;
			int selectedId = musicViewDataBase.SelectedId;
			if (masterMusicVocal == null || !MusicUtility.HasAnyWatchableMv(selectedId, masterMusicVocal.Id))
			{
				int num = MusicUtility.FindFirstWatchableMvVocalId(selectMusicCellData.MasterMusicAll);
				if (num >= 1)
				{
					bool flag = selectMusicCellData.SetMasterMusicVocal(num);
					autoSwitchedVocalMusicIds.Add(selectedId);
				}
			}
		}

		private void ApplyAutoSwitchedVocal(MusicItemData itemData)
		{
			MusicViewDataBase musicViewDataBase = selectMusicCellData;
			if (musicViewDataBase == null)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<int> hashSet = autoSwitchedVocalMusicIds;
			int selectedId = musicViewDataBase.SelectedId;
			if (hashSet.Contains(selectedId))
			{
				int id = selectMusicCellData.MasterMusicVocal.Id;
				MusicSettingDataList musicSettingDataList = MusicSettingDataList.LoadFromStorage();
				MusicSettingData orCreateSettingData = musicSettingDataList.GetOrCreateSettingData(selectedId);
				if (orCreateSettingData.VocalId != id)
				{
					orCreateSettingData.VocalId = id;
					MusicSettingDataList.SaveToStorage(musicSettingDataList);
					itemData.ChangeMusicVocal(id);
					itemData.UpdateVocalName();
				}
				autoSwitchedVocalMusicIds.Remove(selectedId);
			}
		}

		private void OnChangeVocal()
		{
			MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(changeVocalSubWindowDialog.SelectVocalId);
			bool flag = selectMusicCellData.SetMasterMusicVocal(masterMusicVocal.id);
			MusicSettingDataList musicSettingDataList = MusicSettingDataList.LoadFromStorage();
			musicSettingDataList.GetOrCreateSettingData(masterMusicVocal.musicId).VocalId = masterMusicVocal.id;
			MusicSettingDataList.SaveToStorage(musicSettingDataList);
			SetupView();
			MusicSelect musicSelect = this.musicSelect;
			if (musicSelect.ListViewMode == MusicListViewMode.List)
			{
				musicSelect.UpdateCells();
			}
			PlayBgm(selectMusicCellData);
		}

		protected virtual void CreateTabData()
		{
			categoryTabCellDataList = CreateFilteringTabDataList();
			if (!categoryTabCellDataList.Contains(categoryTabType))
			{
				LastSelectedMusicConfig lastSelectedMusicConfig = lastSelectedMusicSelectLastConfig;
				categoryTabType = CategoryTabType.ALL;
				lastSelectedMusicConfig.SettingDataConfig.CategoryTabType = CategoryTabType.ALL;
			}
			categoryTabList.OnSelectCategory = OnSelectCellCategoryTabList;
			categoryTabList.Initialize(categoryTabCellDataList, categoryTabType);
		}

		private void SetupView()
		{
			musicSelect.Setup(MusicDisplayCellDataList, MusicDifficulty.easy, MusicPlayType.solo, LiveType.solo, selectMusicCellData, MusicSelect.CellViewMode.MV);
			UpdateCellPhoneView();
			UpdateFilterIcon();
		}

		protected virtual void OnSelectCellCategoryTabList(CategoryTabType tabType)
		{
			CategoryTabType categoryTabType = ((!categoryTabCellDataList.Contains(tabType)) ? categoryTabCellDataList[0] : tabType);
			LastSelectedMusicConfig lastSelectedMusicConfig = lastSelectedMusicSelectLastConfig;
			this.categoryTabType = categoryTabType;
			lastSelectedMusicConfig.SettingDataConfig.CategoryTabType = categoryTabType;
			UpdateMusicListView(changeCategory: true);
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			bgmController.FadeTime = 1f;
			if (IsNextUIForward())
			{
				MusicViewDataBase musicViewDataBase = selectMusicCellData;
				if (musicViewDataBase == null)
				{
					UnloadMusicAssetBundleAll();
				}
				else if (musicViewDataBase.MasterMusicAll == null)
				{
					UnloadMusicAssetBundleAll();
				}
				else
				{
					UnloadMusicAssetBundlesExceptSelected();
				}
			}
			else
			{
				UnloadMusicAssetBundleAll();
			}
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
			if (!IsNextUIForward() && !IsNextMyList())
			{
				ScreenManager.Instance.RemoveScreen(MenuScreenType.MusicSelectBackground);
			}
			if (ScreenManager.Instance.GetNextUIScreenType() != MenuScreenType.MusicVideoConfirm)
			{
				ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header).EnableButton = true;
			}
			OutGameController instance = OutGameController.Instance;
			global::System.Delegate obj = global::System.Delegate.Remove(instance.OnApplyOption, new global::System.Action(OnApplyOption));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnApplyOption = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnApplyOption = null;
			}
			if (ScreenManager.Instance.GetNextUIScreenType() != MenuScreenType.MusicVideoConfirm && cellPhone != null)
			{
				cellPhone.RemoveScreen();
			}
		}

		protected override void OnExited()
		{
			SaveSelectedConfig();
			freeWordFilterContent.Clear();
			base.OnExited();
		}

		private void SaveSelectedConfig()
		{
			LastSelectedMusicConfig lastSelectedMusicConfig = new LastSelectedMusicConfig();
			MusicSelect musicSelect = this.musicSelect;
			lastSelectedMusicConfig.SettingDataConfig.MusicId = musicSelect.SelectedMusicId;
			MusicSelect musicSelect2 = this.musicSelect;
			lastSelectedMusicConfig.SettingDataConfig.MusicSelectViewMode = musicSelect2.MusicSelectViewMode;
			lastSelectedMusicConfig.Save();
		}

		private void PlayBgm(MusicViewDataBase viewData)
		{
			if (viewData?.MasterMusicVocal != null)
			{
				string assetBundleName = viewData.MasterMusicVocal.AssetBundleName;
				bgmController.LoadAndPlayAsync(AssetBundleNames.GetMusicShortName(assetBundleName), AssetBundleNames.GetMusicShortFileName(assetBundleName));
			}
		}

		private void UnloadMusicAssetBundles(bool isExcludeSelectCellData)
		{
			if (isExcludeSelectCellData)
			{
				UnloadMusicAssetBundlesExceptSelected();
			}
			else
			{
				UnloadMusicAssetBundleAll();
			}
		}

		private void UnloadMusicAssetBundlesExceptSelected()
		{
			OutGameBGMController outGameBGMController = bgmController;
			outGameBGMController.UnloadAll(outGameBGMController.GetCurrentBGMAssetBundleName());
		}

		private void UnloadMusicAssetBundleAll()
		{
			bgmController.UnloadAll(AssetBundleNames.GetAreaBGMName("normal_area"));
			OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.Area);
		}

		private void LoadSettingFromSaveData()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			sortKey = applicationLocalSettings.MusicVideoSort;
			unCheckedFilterMVTypes = applicationLocalSettings.UnCheckedFilterMVTypes;
			defaultMusicType = applicationLocalSettings.DefaultMusicType;
			lastSelectedMusicSelectLastConfig = new LastSelectedMusicConfig();
			if (isFirstSetting)
			{
				MusicSelectLastSettingData settingDataConfig = lastSelectedMusicSelectLastConfig.SettingDataConfig;
				categoryTabType = settingDataConfig.CategoryTabType;
				initMusicId = settingDataConfig.MusicId;
				return;
			}
			MusicViewDataBase musicViewDataBase = selectMusicCellData;
			if (musicViewDataBase != null)
			{
				initMusicId = musicViewDataBase.SelectedId;
			}
			isFirstSetting = false;
		}

		private bool IsNextUIForward()
		{
			return ScreenManager.Instance.GetNextUIScreenType() == MenuScreenType.MusicVideoConfirm;
		}

		protected MusicSelect.CellViewMode GetMusicSelectCellViewMode()
		{
			return MusicSelect.CellViewMode.MV;
		}

		protected void SaveSortFilterConfig()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.MusicVideoSort = sortKey;
			applicationLocalSettings.UnCheckedFilterMVTypes = unCheckedFilterMVTypes;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}

		protected MenuScreenType GetNextUIForward()
		{
			return MenuScreenType.MusicVideoConfirm;
		}

		private void UpdateCellPhoneView()
		{
			if (!(cellPhone == null))
			{
				if (selectMusicCellData?.MasterMusicVocal != null)
				{
					MusicViewDataBase musicViewDataBase = selectMusicCellData;
					ScreenLayerMusicVideoCellPhone.MusicSelectData musicData = new ScreenLayerMusicVideoCellPhone.MusicSelectData(vocalId: musicViewDataBase.MasterMusicVocal.Id, musicId: musicViewDataBase.SelectedId, difficulty: MusicDifficulty.easy, liveType: LiveType.solo);
					cellPhone.SetMusicData(musicData);
				}
				else
				{
					cellPhone.SetupEmpty();
				}
			}
		}

		private bool IsNextMyList()
		{
			return ScreenManager.Instance.GetNextUIScreenType() == MenuScreenType.MyList;
		}

		protected override void OnExitScene()
		{
		}

		protected MusicViewDataBase[] SortDisplayDataList(MusicViewDataBase[] cellDatas, MusicVideoSortKey musicSelectSortType)
		{
			global::System.Collections.Generic.Dictionary<int, bool> viewableCache = new global::System.Collections.Generic.Dictionary<int, bool>(cellDatas.Length);
			if (cellDatas.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MusicViewDataBase musicViewDataBase = cellDatas[(nint)num];
					MasterMusicAllModel masterMusicAll = musicViewDataBase.MasterMusicAll;
					viewableCache[musicViewDataBase.SelectedId] = masterMusicAll != null && musicViewDataBase.IsReleased(MusicDifficulty.easy) && !MusicUtility.RequiresAnotherVocalPurchaseForMv(musicViewDataBase.MasterMusicAll);
					if (num2 + 1 >= cellDatas.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			object source;
			global::System.Linq.IOrderedEnumerable<global::Sekai.MusicViewDataBase> source2;
			global::System.Func<global::Sekai.MusicViewDataBase, int> func;
			if (musicSelectSortType != MusicVideoSortKey.AlphabeticalOrder)
			{
				if (musicSelectSortType != MusicVideoSortKey.DeliveryOrder)
				{
					source = ((musicSelectSortType == MusicVideoSortKey.Default) ? ((global::System.Collections.Generic.IEnumerable<global::Sekai.MusicViewDataBase>)cellDatas.OrderByDescending((MusicViewDataBase x) => viewableCache[x.SelectedId]).ThenBy((MusicViewDataBase x) =>
					{
						MasterMusicAllModel masterMusicAll2 = x.MasterMusicAll;
						if (masterMusicAll2 != null)
						{
							MasterMusicModel music = masterMusicAll2.Music;
							if (music == null)
							{
								return int.MaxValue;
							}
							int seq = music.Seq;
							int? num3 = null;
							num3 = seq;
							return num3.HasValue ? num3.GetValueOrDefault() : int.MaxValue;
						}
						return int.MaxValue;
					}).ThenBy((MusicViewDataBase x) => x.SelectedId)) : ((global::System.Collections.Generic.IEnumerable<global::Sekai.MusicViewDataBase>)cellDatas));
				}
				else
				{
					source2 = from x in cellDatas
						orderby viewableCache[x.SelectedId] descending, x.PublishedAt
						select x;
					func = (MusicViewDataBase x) =>
					{
						MasterMusicAllModel masterMusicAll2 = x.MasterMusicAll;
						if (masterMusicAll2 != null)
						{
							MasterMusicModel music = masterMusicAll2.Music;
							if (music == null)
							{
								return int.MaxValue;
							}
							int seq = music.Seq;
							int? num3 = null;
							num3 = seq;
							return num3.HasValue ? num3.GetValueOrDefault() : int.MaxValue;
						}
						return int.MaxValue;
					};
					goto IL_0501;
				}
			}
			else
			{
				source2 = from x in cellDatas
					orderby viewableCache[x.SelectedId] descending, x.MasterMusicAll?.Music?.Pronunciation
					select x;
				func = (MusicViewDataBase x) =>
				{
					MasterMusicAllModel masterMusicAll2 = x.MasterMusicAll;
					if (masterMusicAll2 != null)
					{
						MasterMusicModel music = masterMusicAll2.Music;
						if (music == null)
						{
							return int.MaxValue;
						}
						int seq = music.Seq;
						int? num3 = null;
						num3 = seq;
						return num3.HasValue ? num3.GetValueOrDefault() : int.MaxValue;
					}
					return int.MaxValue;
				};
				source = source2.ThenBy(func);
			}
			return ((global::System.Collections.Generic.IEnumerable<global::Sekai.MusicViewDataBase>)source).ToArray();
			IL_0501:
			source = source2.ThenBy(func);
			return ((global::System.Collections.Generic.IEnumerable<global::Sekai.MusicViewDataBase>)source).ToArray();
		}

		protected void OnClickFilter()
		{
			mvFilterDialog = ScreenManager.Instance.Show2ButtonDialog<MusicVideoFilterDialog>(DialogType.MusicVideoFilterDialog, OnClickMVFilterOK, OnClickMVFilterCancel);
			if (!(mvFilterDialog == null))
			{
				mvFilterDialog.Setup(unCheckedFilterMVTypes);
			}
		}

		protected void OnClickMVFilterOK()
		{
			if (!(mvFilterDialog == null))
			{
				unCheckedFilterMVTypes = mvFilterDialog.GetUnCheckedMVTypes();
				mvFilterDialog = null;
				OnUpdateFilterSetting();
			}
		}

		private void OnUpdateFilterSetting()
		{
			SaveSortFilterConfig();
			UpdateMusicListView();
			UpdateFilterIcon();
		}

		private void UpdateFilterIcon()
		{
			if (filterOnImage != null && filterOffImage != null)
			{
				bool flag = unCheckedFilterMVTypes.Any();
				filterOnImage.enabled = flag;
				filterOffImage.enabled = !flag;
			}
		}

		private void UpdateMusicListView(bool changeCategory = false)
		{
			MusicDisplayCellDataList = CreateDisplayMusicData();
			MusicViewDataBase previous = selectMusicCellData;
			UpdateHighlightedCellData(changeCategory);
			ApplySelectedVocal(previous);
			musicSelect.UpdateMusicDataList(MusicDisplayCellDataList, MusicDifficulty.easy, selectMusicCellData);
			UpdateCellPhoneView();
		}

		private void UpdateHighlightedCellData(bool changeCategory = false)
		{
			MusicViewDataBase musicViewDataBase = selectMusicCellData;
			if (musicViewDataBase != null)
			{
				if (musicViewDataBase.MasterMusicAll == null)
				{
					selectMusicCellData = null;
					return;
				}
				MusicViewDataBase musicViewDataBase2 = global::System.Array.Find(MusicDisplayCellDataList, (MusicViewDataBase t) =>
				{
					MasterMusicAllModel masterMusicAll = t.MasterMusicAll;
					if (masterMusicAll == null)
					{
						return false;
					}
					return t.MasterMusicVocal != null && masterMusicAll.Id == selectMusicCellData.MasterMusicAll.Id;
				});
				if (musicViewDataBase2 == null && !changeCategory)
				{
					MusicViewDataBase[] array = SortDisplayDataList(musicAllCellDataListMap.Values.ToArray(), sortKey);
					int num = global::System.Array.FindIndex(array.ToArray(), (MusicViewDataBase t) => t == selectMusicCellData);
					if (num == -1)
					{
						selectMusicCellData = null;
						return;
					}
					MusicViewDataBase musicViewDataBase3;
					if (num + 1 < array.Length)
					{
						long num2 = (uint)(num + 1);
						int num3 = num + 1;
						musicViewDataBase3 = null;
						while (true)
						{
							MusicViewDataBase musicViewDataBase4 = array[(nint)num2];
							if (musicViewDataBase4 != null && musicViewDataBase4.MasterMusicAll != null)
							{
								MusicViewDataBase[] musicDisplayCellDataList = MusicDisplayCellDataList;
								int num4 = 0;
								long num5 = 0L;
								while (num4 < musicDisplayCellDataList.Length)
								{
									MusicViewDataBase musicViewDataBase5 = musicDisplayCellDataList[(nint)num5];
									if (musicViewDataBase5.MasterMusicAll != null && musicViewDataBase5.MasterMusicVocal != null)
									{
										int id = musicViewDataBase4.MasterMusicAll.Id;
										int id2 = musicViewDataBase5.MasterMusicAll.Id;
										musicDisplayCellDataList = MusicDisplayCellDataList;
										if (id == id2)
										{
											musicViewDataBase3 = musicDisplayCellDataList[(nint)num5];
											num3 = array.Length;
											break;
										}
									}
									num5 = (uint)(num4 + 1);
									num4++;
								}
							}
							if (num3 + 1 >= array.Length)
							{
								break;
							}
							num2 = (uint)(num3 + 1);
							num3++;
						}
					}
					else
					{
						musicViewDataBase3 = null;
					}
					selectMusicCellData = musicViewDataBase3;
				}
				else
				{
					selectMusicCellData = musicViewDataBase2;
				}
			}
			else
			{
				selectMusicCellData = null;
			}
		}

		protected void OnClickMVFilterCancel()
		{
		}

		protected bool ExistsMusicDisplayCellData()
		{
			return MusicDisplayCellDataList.Length != 0;
		}

		protected MusicViewDataBase[] GetFilteredCellDataList(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> allMusicViewDataBases, MusicSelectMVFilterType[] unCheckedFilterMVTypes, CategoryTabType categoryTabType)
		{
			int[] musicVideoIds = MusicUtility.GetMusicVideoIds(allMusicViewDataBases, categoryTabType);
			global::System.Collections.Generic.List<global::Sekai.MusicViewDataBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicViewDataBase>();
			int num = musicVideoIds.Length;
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
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> dictionary = musicAllCellDataListMap;
					if (dictionary == null)
					{
						throw new global::System.NullReferenceException();
					}
					int key = musicVideoIds[(nint)num2];
					if (dictionary.ContainsKey(key))
					{
						MusicViewDataBase musicViewDataBase = musicAllCellDataListMap[key];
						if (this.freeWordFilterContent.IsFiltered)
						{
							FreeWordFilterContent freeWordFilterContent = this.freeWordFilterContent;
							if (!musicViewDataBase.MasterMusicAll.ContainsWord(freeWordFilterContent.FreeWord))
							{
								goto IL_01be;
							}
						}
						if (MusicUtility.IsTargetMVFilterType(musicViewDataBase.MasterMusicAll, unCheckedFilterMVTypes))
						{
							list.Add(musicViewDataBase);
						}
					}
					IL_01be:
					int num4 = musicVideoIds.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> CreateAllMusicViewDataBases()
		{
			OutGameController.Instance.MusicViewData.WaitForCacheComplete();
			OutGameController.Instance.MusicViewData.UpdateTypes(MusicPlayType.solo, LiveType.solo, defaultMusicType);
			// SekaiMV plays 3D MVs only: the game lists every song with any MV here (3D, 2D or the original video).
			return OutGameController.Instance.MusicViewData.CacheData.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> musicAllKeyValuePair) => MusicUtility.HasMusicCategoryOf(musicAllKeyValuePair.Value.MasterMusicAll, MusicCategory.mv)).ToDictionary((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> keyValue) => keyValue.Key, (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicViewDataBase> keyValue) => keyValue.Value);
		}

		private void OnApplyOption()
		{
			if (CheckChangedDefaultMusic())
			{
				defaultMusicType = ApplicationLocalSettings.LoadFromStorage().DefaultMusicType;
				ApplySelectedVocal(selectMusicCellData);
				SetupView();
			}
		}

		private bool CheckChangedDefaultMusic()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			return defaultMusicType != applicationLocalSettings.DefaultMusicType;
		}
	}
}
