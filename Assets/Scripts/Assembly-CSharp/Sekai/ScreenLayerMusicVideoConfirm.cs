using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Constants;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMusicVideoConfirm : ScreenLayerDeckEditBase
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003Cget_ExcludePlayAreaBgmScreenTypes_003Ed__18 : global::System.Collections.Generic.IEnumerable<global::Sekai.MenuScreenType>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Sekai.MenuScreenType>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal MenuScreenType _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			MenuScreenType global::System.Collections.Generic.IEnumerator<global::Sekai.MenuScreenType>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003Cget_ExcludePlayAreaBgmScreenTypes_003Ed__18(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				bool result;
				if ((uint)num > 3u)
				{
					result = false;
				}
				else
				{
					MenuScreenType menuScreenType;
					int num2;
					switch (num)
					{
					default:
						menuScreenType = MenuScreenType.MusicVideoSelect;
						num2 = 1;
						goto IL_00ce;
					case 0:
						menuScreenType = MenuScreenType.MusicVideoSelect;
						num2 = 1;
						goto IL_00ce;
					case 3:
						num2 = -1;
						result = false;
						break;
					case 2:
						menuScreenType = MenuScreenType.MyList;
						num2 = 3;
						goto IL_00ce;
					case 1:
						{
							menuScreenType = MenuScreenType.EventStorySelect;
							num2 = 2;
							goto IL_00ce;
						}
						IL_00ce:
						_003C_003E2__current = menuScreenType;
						result = true;
						break;
					}
					_003C_003E1__state = num2;
				}
				return result;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::Sekai.MenuScreenType> global::System.Collections.Generic.IEnumerable<global::Sekai.MenuScreenType>.GetEnumerator()
			{
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						return new _003Cget_ExcludePlayAreaBgmScreenTypes_003Ed__18(0);
					}
					_003C_003E1__state = 0;
					return this;
				}
				return new _003Cget_ExcludePlayAreaBgmScreenTypes_003Ed__18(0);
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::Sekai.MenuScreenType>)this).GetEnumerator();
			}
		}

		[global::UnityEngine.SerializeField]
		private MusicVideoConfirmContent content;

		[global::UnityEngine.SerializeField]
		private UIPartsToggle _deckChangeToggle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _deckChangeToggleCover;

		[global::UnityEngine.SerializeField]
		private DeckListEditController _mvOnlyDeckListEditController;

		private MusicItemData itemData;

		private CategoryTabType categoryTabType;

		private ScreenLayerMusicVideoCellPhone cellPhone;

		private ChangeVocalSubWindowDialog _changeVocalSubWindowDialog;

		private bool _useMVOnlyDeck;

		private DeckView.DeckData CurrentMVOnlyDeckData => _mvOnlyDeckListEditController.CurrentDeckData;

		public MusicItemData ItemData
		{
			get
			{
				return itemData;
			}
			set
			{
				itemData = value;
			}
		}

		public CategoryTabType CategoryTabType
		{
			get
			{
				return categoryTabType;
			}
			set
			{
				categoryTabType = value;
			}
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.MenuScreenType> ExcludePlayAreaBgmScreenTypes
		{
			[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003Cget_ExcludePlayAreaBgmScreenTypes_003Ed__18))]
			get
			{
				//yield-return decompiler failed: Unable to find new state assignment for yield return
				return new _003Cget_ExcludePlayAreaBgmScreenTypes_003Ed__18(-2);
			}
		}

		protected override bool IsAvailableCostumeSelection { get; } = true;

		protected override LivePlayMode? LivePlayMode
		{
			get
			{
				LivePlayMode? livePlayMode = null;
				return Sekai.LivePlayMode.MusicVideo;
			}
		}

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
			content.ScreenWillExitDone = ScreenWillExitDone;
		}

		protected override void OnInitComponent()
		{
			if (ScreenInsertDirection != InsertDirection.Forward)
			{
				if (cardSelector != null)
				{
					cardSelector.Initialize();
				}
			}
			else
			{
				switch (ScreenManager.Instance.GetPrevUIScreenType())
				{
				case MenuScreenType.MusicVideoSelect:
					content.ComeFrom = MusicVideoConfirmContent.ScreenComeFrom.MusicVideoSelect;
					break;
				default:
					content.ComeFrom = MusicVideoConfirmContent.ScreenComeFrom.None;
					break;
				case MenuScreenType.EventStorySelect:
					content.ComeFrom = MusicVideoConfirmContent.ScreenComeFrom.ArchiveEventStory;
					break;
				}
				if (cardSelector != null)
				{
					cardSelector.Initialize();
					cardSelector.CloseImmediate();
				}
			}
			base.OnInitComponent();
			if (!(cellPhone == null))
			{
				if (!cellPhone.isActiveAndEnabled)
				{
					ScreenManager.Instance.AddScreen(MenuScreenType.MusicVideoCellPhone);
				}
			}
			else
			{
				ScreenManager.Instance.AddScreen(MenuScreenType.MusicVideoCellPhone);
			}
			cellPhone = ScreenManager.Instance.GetLayerComponent<ScreenLayerMusicVideoCellPhone>(MenuScreenType.MusicVideoCellPhone);
			MusicItemData musicItemData = itemData;
			MasterMusicVocalModel vocalData = musicItemData.VocalData;
			cellPhone.SetupFinalConfirm(musicItemData.MusicId, vocalData.Id, MusicDifficulty.none, LiveType.none);
			cellPhone.OnClickChangeVocal = OnClickChangeVocal;
			cellPhone.OnClickStart = OnClickDecide;
			cellPhone.PlayButtonEffect();
			string assetBundleName = itemData.VocalData.AssetBundleName;
			OutGameController.Instance.BGMController.LoadAndPlayAsync(AssetBundleNames.GetMusicShortName(assetBundleName), AssetBundleNames.GetMusicShortFileName(assetBundleName));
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

		protected override TotalPowerDataModel CreateTotalPowerDataModel()
		{
			return new TotalPowerDataModel(0);
		}

		private void OnClickChangeVocal()
		{
			_changeVocalSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<ChangeVocalSubWindowDialog>(null, OnChangeVocal, allowCloseExternal: true, DialogType.ChangeVocalSubWindowDialog);
			MusicItemData musicItemData = itemData;
			MasterMusicVocalModel vocalData = musicItemData.VocalData;
			_changeVocalSubWindowDialog.Setup(musicItemData.MusicId, vocalData.Id, isSelectOnly: false, null, IsWatchableMvVocal);
		}

		private bool IsWatchableMvVocal(MasterMusicVocalModel vocal)
		{
			return MusicUtility.HasAnyWatchableMv(itemData.MusicId, vocal.Id);
		}

		private void OnChangeVocal()
		{
			MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(_changeVocalSubWindowDialog.SelectVocalId);
			itemData.ChangeMusicVocal(masterMusicVocal.id);
			MusicSettingDataList musicSettingDataList = MusicSettingDataList.LoadFromStorage();
			musicSettingDataList.GetOrCreateSettingData(masterMusicVocal.musicId).VocalId = masterMusicVocal.id;
			MusicSettingDataList.SaveToStorage(musicSettingDataList);
			UpdateSelectedDataDisplay();
			content.RefreshLiveMode();
		}

		protected virtual void UpdateSelectedDataDisplay()
		{
			SetupVocalBgm();
			MusicItemData musicItemData = itemData;
			MasterMusicVocalModel vocalData = musicItemData.VocalData;
			cellPhone.SetupFinalConfirm(musicItemData.MusicId, vocalData.Id, MusicDifficulty.none, LiveType.solo);
		}

		private void SetupVocalBgm()
		{
			string assetBundleName = itemData.VocalData.AssetBundleName;
			OutGameController.Instance.BGMController.LoadAndPlayAsync(AssetBundleNames.GetMusicShortName(assetBundleName), AssetBundleNames.GetMusicShortFileName(assetBundleName));
		}

		protected override void SetupView()
		{
			MusicVideoConfirmContent.ContentData contentData = new MusicVideoConfirmContent.ContentData();
			contentData.ItemData = itemData;
			contentData.Difficulty = MusicDifficulty.easy;
			contentData.CategoryTabType = categoryTabType;
			contentData.OnClickDecide = OnClickDecide;
			content.Initialize(contentData);
			deckListEditController.RegisterCallback(OnSwitchMemberSwapCheckBox);
			MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
			_deckChangeToggle.Setup((!mVOnlyDeckCacheData.IsMusicVideoUseOnlyDeck) ? UIPartsToggleBase.State.Off : UIPartsToggleBase.State.On);
			_deckChangeToggle.OnToggleOn = OnToggleOn;
			_deckChangeToggle.OnToggleOff = OnToggleOff;
			base.SetupView();
			deckListEditController.DeckListView.SetMainDeck(DeckView.DeckData.ConvertDeckIdToDeckIndex(DeckUtility.GetMainDeckId()));
			SetupMVOnlyDeckView();
			_useMVOnlyDeck = mVOnlyDeckCacheData.IsMusicVideoUseOnlyDeck;
			ChangeView();
		}

		private void OnToggleOn()
		{
			_useMVOnlyDeck = true;
			ChangeView();
		}

		private void OnToggleOff()
		{
			_useMVOnlyDeck = false;
			ChangeView();
		}

		private void ChangeView()
		{
			bool useMVOnlyDeck = _useMVOnlyDeck;
			DeckListEditController deckListEditController = base.deckListEditController;
			DeckListView deckListView;
			bool deckSelectorCellButtonEnable;
			if (useMVOnlyDeck)
			{
				deckListEditController.Hide();
				MusicVideoConfirmContent musicVideoConfirmContent = content;
				_mvOnlyDeckListEditController.Show(global::Sekai.Constants.DeckType.MainDeck, musicVideoConfirmContent.IsActiveMvDeck);
				gestureListener.gameObject.SetActive(value: false);
				base.deckListEditController.SetInteractive(interactive: false);
				deckListView = base.deckListEditController.DeckListView;
				deckSelectorCellButtonEnable = false;
			}
			else
			{
				deckListEditController.Show(global::Sekai.Constants.DeckType.MainDeck, content.IsActiveMvDeck);
				_mvOnlyDeckListEditController.Hide();
				gestureListener.gameObject.SetActive(value: true);
				base.deckListEditController.SetInteractive(interactive: true);
				deckListView = base.deckListEditController.DeckListView;
				deckSelectorCellButtonEnable = true;
			}
			deckListView.SetDeckSelectorCellButtonEnable(deckSelectorCellButtonEnable);
		}

		protected override void OnSwitchMemberSwapCheckBox(bool isOn)
		{
			_deckChangeToggleCover.SetActive(isOn);
			gestureListener.gameObject.SetActive(!isOn);
			if (content.IsActiveMvDeck)
			{
				DeckListView.MvDeckCardView.SetActiveExpandClick(isOn);
			}
		}

		protected override void CreateData()
		{
			content.CreateData(DeckListData);
			MasterEvent displayableMasterEvent = EventUtility.GetDisplayableMasterEvent();
			if (displayableMasterEvent != null && displayableMasterEvent.IsWorldBloomEvent())
			{
				deckListEditController.CreateSupportDeckData();
			}
		}

		protected override void UpdateView()
		{
			base.UpdateView();
			_mvOnlyDeckListEditController.UpdateView();
			ChangeView();
			content.UpdateView(itemData);
		}

		protected override void OnEventSetDeck()
		{
			DeckView.DeckData currentDeckData = ((!_useMVOnlyDeck) ? CurrentDeckData : _mvOnlyDeckListEditController.CurrentDeckData);
			content.OnEventSetDeck(currentDeckData);
		}

		protected override IDeckEditCardSelectViewModel GetCardSelectDataShip(CardDeckCutOutViewDataBase data)
		{
			IDeckEditCardSelectViewModel cardSelectDataShip = base.GetCardSelectDataShip(data);
			cardSelectDataShip.IsMusicVideo = true;
			cardSelectDataShip.IsActiveMvDeck = content.IsActiveMvDeck;
			return cardSelectDataShip;
		}

		private void OnClickDecide()
		{
			if (_useMVOnlyDeck)
			{
				CheckLiveForMVOnlyDeck();
			}
			else
			{
				CheckLive();
			}
		}

		private void CheckLive()
		{
			MusicVideoConfirmContent musicVideoConfirmContent = content;
			if (musicVideoConfirmContent.CheckedTransitionLive)
			{
				return;
			}
			musicVideoConfirmContent.SetCheckedTransitionLive(checkedTransitionLive: true);
			if (CurrentDeckData.IsEnoughMemberDeck())
			{
				if (DeckListData.DisabledSaveDeck())
				{
					DeckUtility.ShowNotSavedDeckDialog(() =>
					{
						StartLive();
					}, () =>
					{
						content.SetCheckedTransitionLive(checkedTransitionLive: false);
					});
				}
				else
				{
					StartLive();
				}
			}
			else
			{
				Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "MSG_MEMBER_NOT_ENOUGH", "MSG_MEMBER_NOT_ENOUGH_CAUTION", "WORD_OK", null);
				content.SetCheckedTransitionLive(checkedTransitionLive: false);
			}
		}

		private async void StartLive()
		{
			cellPhone.PlayTapEffect();
			bool deckRet = await ExecuteEditAPI(checkChangedMainDeck: false);
			ScreenManager.Instance.DisableTapScreen(this);
			await cellPhone.PlayTransitionEffect(this.GetCancellationTokenOnDestroy());
			ScreenManager.Instance.EnableTapScreen(this);
			content.StartLive(deckRet, DeckListView.CurrentDeckIndex, CurrentDeckData.GetConvertedDeckId());
		}

		private void SetupMVOnlyDeckView()
		{
			DeckListEditController mvOnlyDeckListEditController = _mvOnlyDeckListEditController;
			_useMVOnlyDeck = true;
			mvOnlyDeckListEditController.CreateData(isOnlyMV: true);
			_mvOnlyDeckListEditController.OnEventSetDeck = OnEventSetDeck;
			_mvOnlyDeckListEditController.OnSelectedMemberDefault = OnSelectedMVOnlyDeckMember;
			_mvOnlyDeckListEditController.SetCallback();
			_mvOnlyDeckListEditController.Initialize(IsAvailableCostumeSelection, LivePlayMode, _totalPowerDataModel, null, isMVOnlyDeck: true);
			if (cardSelector != null)
			{
				DeckEditCardSelector deckEditCardSelector = cardSelector;
				if (!deckEditCardSelector.IsInitialized)
				{
					deckEditCardSelector.Initialize();
					cardSelector.CloseImmediate();
				}
			}
			_mvOnlyDeckListEditController.RegisterCallback(OnSwitchMVOnlyMemberSwapCheckBox);
			_useMVOnlyDeck = false;
		}

		private void OnSwitchMVOnlyMemberSwapCheckBox(bool isOn)
		{
			gestureListener.gameObject.SetActive(value: false);
			deckListEditController.DeckListView.SetDeckSelectorCellButtonEnable(enable: false);
			_deckChangeToggleCover.SetActive(isOn);
			if (content.IsActiveMvDeck)
			{
				_mvOnlyDeckListEditController.DeckListView.MvDeckCardView.SetActiveExpandClick(isOn);
			}
		}

		private void OnSelectedMVOnlyDeckMember(CardDeckCutOutViewDataBase data)
		{
			if (!(cardSelector == null))
			{
				IDeckEditCardSelectViewModel mVOnlyDeckCardSelectDataShip = GetMVOnlyDeckCardSelectDataShip(data);
				cardSelector.Open(mVOnlyDeckCardSelectDataShip);
			}
		}

		private IDeckEditCardSelectViewModel GetMVOnlyDeckCardSelectDataShip(CardDeckCutOutViewDataBase data)
		{
			DeckEditCardSelectViewModel deckEditCardSelectViewModel = new DeckEditCardSelectViewModel(data, _mvOnlyDeckListEditController.CurrentDeckData, _mvOnlyDeckListEditController.SupportDeckDataArray);
			deckEditCardSelectViewModel.IsMusicVideoOnlyDeck = true;
			deckEditCardSelectViewModel.EnabledResetButton = true;
			deckEditCardSelectViewModel.OnClickCell = _mvOnlyDeckListEditController.OnClickDeckEditCardSelectCell;
			deckEditCardSelectViewModel.OnClickDecide = OnClickMVOnlyDeckEditCardSelectDecide;
			deckEditCardSelectViewModel.OnResetCallback = OnResetMVOnlyData;
			deckEditCardSelectViewModel.IsMusicVideo = true;
			deckEditCardSelectViewModel.IsActiveMvDeck = content.IsActiveMvDeck;
			return deckEditCardSelectViewModel;
		}

		private void OnClickMVOnlyDeckEditCardSelectDecide(CardDeckCutOutViewDataBase data)
		{
			if (_mvOnlyDeckListEditController.IsValidDeckEditCardSelect(data))
			{
				SetMVOnlyDeckEditCardSelect(data);
				return;
			}
			DeckUtility.ShowConfirmRemoveSupportDeckMemberDialog(() =>
			{
				SetMVOnlyDeckEditCardSelect(data);
				_mvOnlyDeckListEditController.UpdateSupportDeck();
			}, null);
		}

		private void SetMVOnlyDeckEditCardSelect(CardDeckCutOutViewDataBase data)
		{
			cardSelector.Close();
			_mvOnlyDeckListEditController.OnClickMVOnlyDeckEditCardSelectDecide(data);
		}

		private void OnResetMVOnlyData(CardDeckCutOutViewDataBase memberData)
		{
			_mvOnlyDeckListEditController.CurrentDeckData.ResetDeckData(memberData.MemberIndex);
			MVOnlyDeckCacheData.ResetMVOnlyDeckCostumeForMember(memberData.MemberIndex);
			UpdateView();
		}

		private void CheckLiveForMVOnlyDeck()
		{
			MusicVideoConfirmContent musicVideoConfirmContent = content;
			if (!musicVideoConfirmContent.CheckedTransitionLive)
			{
				musicVideoConfirmContent.SetCheckedTransitionLive(checkedTransitionLive: true);
				if (_mvOnlyDeckListEditController.CurrentDeckData.IsEnoughMemberDeck())
				{
					StartLiveForMVOnlyDeck();
					return;
				}
				Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "MSG_MEMBER_NOT_ENOUGH", "MSG_MEMBER_NOT_ENOUGH_CAUTION", "WORD_OK", null);
				content.SetCheckedTransitionLive(checkedTransitionLive: false);
			}
		}

		private async void StartLiveForMVOnlyDeck()
		{
			cellPhone.PlayTapEffect();
			MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
			mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas = global::Sekai.MVPlayer.MVDeck.WithOthers(_mvOnlyDeckListEditController.CurrentDeckData.ConvertMVOnlyDeckCharacterLocalData(), mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas); // SekaiMV: the slots after the six stay
			MVOnlyDeckCacheData.SaveToStorage(mVOnlyDeckCacheData);
			ScreenManager.Instance.DisableTapScreen(this);
			await cellPhone.PlayTransitionEffect(this.GetCancellationTokenOnDestroy());
			ScreenManager.Instance.EnableTapScreen(this);
			content.StartLiveForMVOnlyDeck();
		}

		protected override ScreenLayerHeader.MenuStateType OnClickMenu()
		{
			if (!DeckListData.DisabledSaveDeck() && _mvOnlyDeckListEditController.CurrentDeckData.EnabledSaveDeck())
			{
				PreOpenHeader();
				return ScreenLayerHeader.MenuStateType.Open;
			}
			DeckUtility.ShowNotSavedDeckDialog(() =>
			{
				screenLayerHeader.MenuState = ScreenLayerHeader.MenuStateType.Open;
				PreOpenHeader();
				MVOnlyDeckCacheData.DeleteCache();
			}, () =>
			{
				screenLayerHeader.MenuState = ScreenLayerHeader.MenuStateType.Cancel;
			});
			return ScreenLayerHeader.MenuStateType.Wait;
		}

		protected override void OnScreenStart()
		{
			ScreenManager.Instance.GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background).ChangeBackground(ScreenLayerBackground.BackgroundType.MusicSelect);
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			base.OnWillExit();
			ChangeView();
			_mvOnlyDeckListEditController.ResetState();
			MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
			MenuScreenType nextUIScreenType = ScreenManager.Instance.GetNextUIScreenType();
			if ((uint)(nextUIScreenType + -89) > 12u || (((1 << (int)(nextUIScreenType + -89)) & 1) | (int)((((uint)(1 << (int)(nextUIScreenType + -89)) >> 8) & 1) << 8) | (int)((((uint)(1 << (int)(nextUIScreenType + -89)) >> 12) & 1) << 12)) == 0)
			{
				return;
			}
			ScreenWillExitDone(WillExitBehaviourStatus.None);
			if (!DeckListData.DisabledSaveDeck() && _mvOnlyDeckListEditController.CurrentDeckData.EnabledSaveDeck())
			{
				StartChangeUIScreen().Forget();
				mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas = global::Sekai.MVPlayer.MVDeck.WithOthers(_mvOnlyDeckListEditController.CurrentDeckData.ConvertMVOnlyDeckCharacterLocalData(), mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas); // SekaiMV: the slots after the six stay
				MVOnlyDeckCacheData.SaveToStorage(mVOnlyDeckCacheData);
			}
			else
			{
				DeckUtility.ShowNotSavedDeckDialog(() =>
				{
					StartChangeUIScreen().Forget();
					MVOnlyDeckCacheData.DeleteCache();
				}, () =>
				{
					ScreenWillExitDone(WillExitBehaviourStatus.Cancel);
				});
			}
			MVOnlyDeckCacheData.SaveIsMusicVideoUseOnlyDeck(_useMVOnlyDeck);
		}

		private async global::Cysharp.Threading.Tasks.UniTask StartChangeUIScreen()
		{
			ScreenWillExitDone((await ExecuteEditAPI(checkChangedMainDeck: false)) ? WillExitBehaviourStatus.OK : WillExitBehaviourStatus.Cancel);
		}

		private void OnApplyOption()
		{
			// An option change is not a new selection. Refresh the phone from the actual confirm-page vocal.
			if (itemData?.VocalData != null) UpdateSelectedDataDisplay();
		}

		protected override void OnExitStart()
		{
			base.OnExitStart();
			content.ExitStart();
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
			if (ScreenManager.Instance.GetNextUIScreenType() != MenuScreenType.MusicVideoSelect)
			{
				cellPhone.RemoveScreen();
			}
		}

		protected override void OnExited()
		{
			if (cellPhone != null)
			{
				cellPhone.StopAllEffect();
			}
			if (content != null)
			{
				content.ComeFrom = MusicVideoConfirmContent.ScreenComeFrom.None;
			}
			MenuScreenType nextScreen = ScreenManager.Instance.GetNextUIScreenType();
			if (ExcludePlayAreaBgmScreenTypes.All((MenuScreenType i) => nextScreen != i))
			{
				OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.Area);
			}
			if (nextScreen == MenuScreenType.Home)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.SetMusicVideoWatchedDataFromMemorial(null);
			}
		}

		protected override void OnExitScene()
		{
			MVOnlyDeckCacheData.SaveIsMusicVideoUseOnlyDeck(_useMVOnlyDeck);
		}
	}
}
