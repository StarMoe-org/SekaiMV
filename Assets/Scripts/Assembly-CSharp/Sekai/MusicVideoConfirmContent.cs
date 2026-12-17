using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.MVPlayer;
using Sekai.Core;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicVideoConfirmContent : global::UnityEngine.MonoBehaviour
	{
		public class ContentData
		{
			public MusicItemData ItemData;

			public MusicDifficulty Difficulty;

			public CategoryTabType CategoryTabType;

			public global::System.Action OnClickDecide;
		}

		public enum ScreenComeFrom
		{
			None,
			MusicVideoSelect,
			ArchiveEventStory
		}

		private enum NotSavedDialogTiming
		{
			BackUIScreen,
			Live
		}

		[global::UnityEngine.SerializeField]
		private OriginalMemberButton originalMemberButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton changeFormationButton;

		[global::UnityEngine.SerializeField]
		private DeckDanceFormationCell[] deckDanceFormationCells;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText consumedLiveBoostText;

		[global::UnityEngine.SerializeField]
		private LiveModeButton liveModeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton decideButton;

		public ScreenComeFrom ComeFrom;

		private ContentData contentData;

		private DanceFormationDialog danceFormationDialog;

		private global::System.Collections.Generic.Dictionary<int, int[]> deckFormatinPointIndexDatas;

		private bool checkedTransitionLive;

		private bool isOriginalMember;

		private DefaultMusicType defaultMusicType;

		public global::System.Action<global::Sekai.ScreenLayer.WillExitBehaviourStatus> ScreenWillExitDone;

		public LiveSettingData.LiveModeType LiveMode => liveModeButton.Get();

		public bool CheckedTransitionLive => checkedTransitionLive;

		public bool IsActiveMvDeck { get; private set; }

		private MusicItemData ItemData => contentData.ItemData;

		public void Initialize(ContentData contentData)
		{
			this.contentData = contentData;
			checkedTransitionLive = false;
			InitializeFormation();
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(this.contentData.ItemData.MusicId);
			MasterMusicVocalModel vocalData = this.contentData.ItemData.VocalData;
			liveModeButton.Setup(masterMusicAll, isMVOnly: true, vocalData.Id);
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
			SetupVocalView();
		}

		private void SetupVocalView()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			defaultMusicType = applicationLocalSettings.DefaultMusicType;
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(contentData.ItemData.MusicId);
			OriginalMemberButton originalMemberButton = this.originalMemberButton;
			IsActiveMvDeck = false;
			originalMemberButton.RemoveIcon();
			this.originalMemberButton.OnChangeCheck = OnChangeOriginalMv;
			this.originalMemberButton.gameObject.SetActive(value: true);
			if (masterMusicAll != null)
			{
				if (!MusicUtility.TryGetMusicVideoCharactersFrom(masterMusicAll, applicationLocalSettings.DefaultMusicType, out var videoCharacters))
				{
					this.originalMemberButton.gameObject.SetActive(value: false);
				}
				else
				{
					this.originalMemberButton.SetIcon(videoCharacters);
					IsActiveMvDeck = videoCharacters.Count > 5;
				}
			}
			else
			{
				this.originalMemberButton.gameObject.SetActive(value: false);
			}
			if (this.originalMemberButton.gameObject.activeSelf)
			{
				ScreenComeFrom comeFrom = ComeFrom;
				OriginalMemberButton originalMemberButton2 = this.originalMemberButton;
				bool flag;
				if (comeFrom == ScreenComeFrom.ArchiveEventStory)
				{
					originalMemberButton2.IsCheckOn = true;
					flag = true;
				}
				else
				{
					originalMemberButton2.IsCheckOn = applicationLocalSettings.IsOriginalMember;
					flag = applicationLocalSettings.IsOriginalMember;
				}
				isOriginalMember = flag;
			}
		}

		public void UpdateView(MusicItemData data)
		{
			contentData.ItemData = data;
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
		}

		public void CreateData(DeckListView.DeckListData deckListData)
		{
			deckFormatinPointIndexDatas = new global::System.Collections.Generic.Dictionary<int, int[]>();
			DeckView.DeckData[] deckDatas = deckListData.DeckDatas;
			int num = 0;
			long num2 = 0L;
			while (num < deckDatas.Length)
			{
				int[] array = new int[deckDatas[(nint)num2].MemberDatas.Length];
				DeckView.DeckData[] deckDatas2 = deckListData.DeckDatas;
				int num3 = deckDatas2.Length;
				DeckView.DeckData deckData = deckDatas2[(nint)num2];
				long num4 = 0L;
				int num5 = 0;
				while (num4 < deckData.MemberDatas.Length)
				{
					array[(nint)num4] = num5;
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num4++;
					num5++;
				}
				deckFormatinPointIndexDatas.Add(deckData.GetConvertedDeckId(), array);
				deckDatas = deckListData.DeckDatas;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private void InitializeFormation()
		{
			DeckDanceFormationCell[] array = deckDanceFormationCells;
			int num = array.Length;
			if (num == 6)
			{
				MasterMusic musicData = contentData.ItemData.MusicData;
				if (musicData == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (num < 1)
				{
					return;
				}
				int dancerCount = musicData.dancerCount;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num3].SetDancerCount(dancerCount);
					deckDanceFormationCells[(nint)num3].SetJoin(num2 < dancerCount);
					if (num2 < dancerCount)
					{
						deckDanceFormationCells[(nint)num3].SetFormationPoint(num2);
					}
					array = deckDanceFormationCells;
					num = array.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				object[] array2 = new object[2] { deckDanceFormationCells.Length, null };
				object obj = 6;
				if (obj != null)
				{
					array2[1] = obj;
					global::CP.LogUtility.LogError("メンバー数と合わない(フォーメーション). {0} {1}", array2);
				}
				else
				{
					array2[1] = obj;
					global::CP.LogUtility.LogError("メンバー数と合わない(フォーメーション). {0} {1}", array2);
				}
			}
		}

		private void UpdateFormation(DeckView.DeckData currentDeckData)
		{
			if (deckDanceFormationCells.Length == 6)
			{
				changeFormationButton.enabled = !currentDeckData.IsEmptyDeck();
				UpdateFormationPoint(currentDeckData);
				return;
			}
			object[] array = new object[2] { deckDanceFormationCells.Length, null };
			object obj = 6;
			if (obj != null)
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("メンバー数と合わない. {0} {1}", array);
			}
			else
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("メンバー数と合わない. {0} {1}", array);
			}
		}

		private void UpdateFormationPoint(DeckView.DeckData currentDeckData)
		{
			MasterMusic musicData = contentData.ItemData.MusicData;
			DeckDanceFormationCell[] array = deckDanceFormationCells;
			int dancerCount = musicData.dancerCount;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= array.Length)
				{
					return;
				}
				int deckIndex = currentDeckData.DeckIndex;
				int[] array2 = deckFormatinPointIndexDatas[DeckView.DeckData.ConvertDeckIndexToDeckId(deckIndex)];
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				DeckDanceFormationCell deckDanceFormationCell = deckDanceFormationCells[(nint)num2];
				if (deckDanceFormationCell is null)
				{
					break;
				}
				int num3 = array2[(nint)num2];
				deckDanceFormationCell.SetJoin(num3 < dancerCount);
				if (num3 < dancerCount)
				{
					deckDanceFormationCells[(nint)num2].SetFormationPoint(num3);
				}
				array = deckDanceFormationCells;
				num2 = (uint)(num + 1);
				num++;
			}
			throw new global::System.NullReferenceException();
		}

		public void ExitStart()
		{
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
		}

		public void OnEventSetDeck(DeckView.DeckData currentDeckData)
		{
			UpdateFormation(currentDeckData);
		}

		private void OnChangeVocal()
		{
			MusicSettingDataList musicSettingDataList = MusicSettingDataList.LoadFromStorage();
			MusicSettingData orCreateSettingData = musicSettingDataList.GetOrCreateSettingData(contentData.ItemData.MusicId);
			MusicSettingDataList.SaveToStorage(musicSettingDataList);
		}

		private void SetupVocalBgm()
		{
			string assetBundleName = contentData.ItemData.VocalData.AssetBundleName;
			OutGameController.Instance.BGMController.LoadAndPlayAsync(AssetBundleNames.GetMusicShortName(assetBundleName), AssetBundleNames.GetMusicShortFileName(assetBundleName));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		private void OnApplyOption()
		{
			MasterMusicAllModel masterMusicAllModel = new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(contentData.ItemData.MusicId));
			if (MusicUtility.CheckDifferentDefaultMusic(defaultMusicType))
			{
				if (!MVVocalSelection.IsValid(masterMusicAllModel.MasterMusicAll, ItemData.VocalData?.Id ?? 0))
				{
					int id = MVVocalSelection.Resolve(masterMusicAllModel.MasterMusicAll);
					MasterMusicVocalModel masterMusicVocal = id > 0 ? masterMusicAllModel.GetMusicVocalModel(id) : null;
					if (masterMusicVocal != null)
					{
						ItemData.ChangeMusicVocal(masterMusicVocal.Id);
						SetupVocalBgm();
					}
				}
				SetupVocalView();
			}
			MasterMusicVocalModel vocalData = contentData.ItemData.VocalData;
			if (vocalData != null) liveModeButton.Setup(masterMusicAllModel.MasterMusicAll, isMVOnly: true, vocalData.Id);
		}

		public void RefreshLiveMode()
		{
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(contentData.ItemData.MusicId);
			MasterMusicVocalModel vocalData = contentData.ItemData.VocalData;
			liveModeButton.Setup(masterMusicAll, isMVOnly: true, vocalData.Id, shouldKeepDisplayMode: true);
		}

		private void OnChangeOriginalMv(bool isOn)
		{
			isOriginalMember = isOn;
			if (ComeFrom != ScreenComeFrom.ArchiveEventStory) MVSelectionSettings.SetOriginalMember(isOn);
		}

		public void SetCheckedTransitionLive(bool checkedTransitionLive)
		{
			this.checkedTransitionLive = checkedTransitionLive;
		}

		public async void StartLive(bool deckRet, int currentDeckIndex, int currentDeckId)
		{
			bool flag = deckRet;
			MusicVideoConfirmContent musicVideoConfirmContent = this;
			if (flag)
			{
				musicVideoConfirmContent.TransitionLive(currentDeckIndex, currentDeckId);
			}
			else
			{
				musicVideoConfirmContent.checkedTransitionLive = false;
			}
		}

		private void TransitionLive(int currentDeckIndex, int currentDeckId)
		{
			UserDeck userDeck = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks.FirstOrDefault((UserDeck deck) => deck.deckId == currentDeckId);
			if (userDeck != null)
			{
				UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				ContentData contentData = this.contentData;
				int id = contentData.ItemData.MusicData.id;
				string difficulty = contentData.Difficulty.ToString().ToLower();
				int id2 = this.contentData.ItemData.VocalData.Id;
				global::System.Collections.Generic.Dictionary<int, int[]> dictionary = deckFormatinPointIndexDatas;
				int deckId = userDeck.deckId;
				instance.MusicVideoLiveBootData = new MusicVideoLiveBootData(id, difficulty, id2, deckId, dictionary[deckId], MusicVideoFromEnter.MusicVideoSelect, isOriginalMember, IsActiveMvDeck);
				UserDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				LiveModeButton liveModeButton = this.liveModeButton;
				instance2.MusicVideoLiveBootData.SetLiveMode(liveModeButton.Get());
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.LiveEventData = new LiveEventData();
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.LivePlayMode = LivePlayMode.MusicVideo;
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				applicationLocalSettings.LastSelectedMVDeckIndex = currentDeckIndex;
				applicationLocalSettings.SaveToStorage();
				global::Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.MusicVideo;
				if (originalMemberButton.gameObject.activeSelf)
				{
					ApplicationLocalSettings applicationLocalSettings2 = ApplicationLocalSettings.LoadFromStorage();
					if (ComeFrom != ScreenComeFrom.ArchiveEventStory)
					{
						applicationLocalSettings2.IsOriginalMember = isOriginalMember;
					}
					ApplicationLocalSettings.SaveToStorage(applicationLocalSettings2);
				}
				ScreenManager.Instance.AddScreen(MenuScreenType.LiveLoading);
				ScreenManager.Instance.GetLayerComponent<ScreenLayerLiveLoading>(MenuScreenType.LiveLoading).OnFinishedDownloadError = () =>
				{
					checkedTransitionLive = false;
				};
				LastSelectedMusicConfig lastSelectedMusicConfig = new LastSelectedMusicConfig();
				ContentData contentData2 = this.contentData;
				MasterMusic musicData = contentData2.ItemData.MusicData;
				MusicSelectLastSettingData settingDataConfig = lastSelectedMusicConfig.SettingDataConfig;
				settingDataConfig.MusicId = musicData.id;
				settingDataConfig.CategoryTabType = contentData2.CategoryTabType;
				lastSelectedMusicConfig.Save();
				// SekaiMV: back to this list after the MV; the start panel takes the song (an ordinary deck played).
				global::Sekai.MVPlayer.MVLaunch.NoteNativeLaunch(musicData.id, this.contentData.ItemData.VocalData.Id, originalMemberButton.gameObject.activeSelf, isOriginalMember, mvOnlyDeck: false);
				global::System.Collections.Generic.Dictionary<string, string> dictionary2 = new global::System.Collections.Generic.Dictionary<string, string>();
				dictionary2.Add("music_id", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.MusicData.Music.id.ToString());
				dictionary2.Add("vocal_id", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.MusicData.Vocal.id.ToString());
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoWatchedData = new MusicVideoWatchedData();
				UserDataManager instance3 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				MusicItemData itemData = this.contentData.ItemData;
				instance3.MusicVideoWatchedData.musicId = itemData.MusicId;
				UserDataManager instance4 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				MasterMusicVocalModel vocalData = this.contentData.ItemData.VocalData;
				instance4.MusicVideoWatchedData.musicVocalId = vocalData.Id;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoWatchedData.musicCategory = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.MusicCategory;
			}
			else
			{
				global::CP.LogUtility.LogError($"引数のデッキIDに一致するデッキが見つかりませんでした currentDeckId:{currentDeckId}");
			}
		}

		public async void StartLiveForMVOnlyDeck()
		{
			TransitionLiveForMVOnlyDeck();
		}

		private void TransitionLiveForMVOnlyDeck()
		{
			UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			ContentData contentData = this.contentData;
			instance.MusicVideoLiveBootData = new MusicVideoLiveBootData(contentData.ItemData.MusicData.id, contentData.Difficulty.ToString().ToLower(), this.contentData.ItemData.VocalData.Id, isOriginalMember, IsActiveMvDeck);
			UserDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			LiveModeButton liveModeButton = this.liveModeButton;
			instance2.MusicVideoLiveBootData.SetLiveMode(liveModeButton.Get());
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.LiveEventData = new LiveEventData();
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.LivePlayMode = LivePlayMode.MusicVideo;
			ApplicationLocalSettings.LoadFromStorage().SaveToStorage();
			global::Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.MusicVideo;
			if (originalMemberButton.gameObject.activeSelf)
			{
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				if (ComeFrom != ScreenComeFrom.ArchiveEventStory)
				{
					applicationLocalSettings.IsOriginalMember = isOriginalMember;
				}
				ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			}
			ScreenManager.Instance.AddScreen(MenuScreenType.LiveLoading);
			ScreenManager.Instance.GetLayerComponent<ScreenLayerLiveLoading>(MenuScreenType.LiveLoading).OnFinishedDownloadError = () =>
			{
				checkedTransitionLive = false;
			};
			LastSelectedMusicConfig lastSelectedMusicConfig = new LastSelectedMusicConfig();
			ContentData contentData2 = this.contentData;
			MasterMusic musicData = contentData2.ItemData.MusicData;
			MusicSelectLastSettingData settingDataConfig = lastSelectedMusicConfig.SettingDataConfig;
			settingDataConfig.MusicId = musicData.id;
			settingDataConfig.CategoryTabType = contentData2.CategoryTabType;
			lastSelectedMusicConfig.Save();
			// SekaiMV: back to this list after the MV; the start panel takes the song and the MV-only deck as its slots.
			global::Sekai.MVPlayer.MVLaunch.NoteNativeLaunch(musicData.id, this.contentData.ItemData.VocalData.Id, originalMemberButton.gameObject.activeSelf, isOriginalMember, mvOnlyDeck: true);
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
			dictionary.Add("music_id", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.MusicData.Music.id.ToString());
			dictionary.Add("vocal_id", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.MusicData.Vocal.id.ToString());
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoWatchedData = new MusicVideoWatchedData();
			UserDataManager instance3 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			MusicItemData itemData = this.contentData.ItemData;
			instance3.MusicVideoWatchedData.musicId = itemData.MusicId;
			UserDataManager instance4 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			MasterMusicVocalModel vocalData = this.contentData.ItemData.VocalData;
			instance4.MusicVideoWatchedData.musicVocalId = vocalData.Id;
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoWatchedData.musicCategory = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.MusicCategory;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickDecide()
		{
			contentData.OnClickDecide?.Invoke();
		}
	}
}
