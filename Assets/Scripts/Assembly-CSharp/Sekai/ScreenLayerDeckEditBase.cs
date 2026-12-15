using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public abstract class ScreenLayerDeckEditBase : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		protected DeckListEditController deckListEditController;

		[global::UnityEngine.SerializeField]
		protected EventSystemGestureListener gestureListener;

		[global::UnityEngine.SerializeField]
		protected DeckEditCardSelector cardSelector;

		protected ScreenLayerHeader screenLayerHeader;

		protected CardDeckCutOutViewDataBase selectDataCache;

		protected TotalPowerDataModel _totalPowerDataModel;

		protected DeckListView DeckListView => deckListEditController.DeckListView;

		protected DeckListView.DeckListData DeckListData => deckListEditController.DeckListData;

		protected bool IsMemberSwapMode => deckListEditController.IsMemberSwapMode;

		protected DeckView.DeckData CurrentDeckData => deckListEditController.CurrentDeckData;

		protected virtual bool IsAvailableCostumeSelection { get; }

		protected virtual LivePlayMode? LivePlayMode => null;

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			_totalPowerDataModel = CreateTotalPowerDataModel();
			if (ScreenInsertDirection != InsertDirection.Forward)
			{
				UpdateView();
			}
			else
			{
				SetupView();
			}
		}

		protected abstract TotalPowerDataModel CreateTotalPowerDataModel();

		protected virtual void SetupView()
		{
			Setup();
			deckListEditController.RegisterCallback(OnSwitchMemberSwapCheckBox);
		}

		private void Setup()
		{
			deckListEditController.CreateData();
			CreateData();
			SetCallback();
			deckListEditController.SetCallback();
			deckListEditController.Initialize(IsAvailableCostumeSelection, LivePlayMode, _totalPowerDataModel, OnSelectDeck);
			if (cardSelector != null)
			{
				cardSelector.Initialize();
				cardSelector.CloseImmediate();
			}
		}

		private void OnSelectDeck(int deckIndex)
		{
			DeckListEditController deckListEditController = this.deckListEditController;
			_totalPowerDataModel.UpdateDeckData(deckListEditController.CurrentDeckData);
			this.deckListEditController.DeckListView.SetTotalPower(_totalPowerDataModel);
		}

		protected virtual void OnSwitchMemberSwapCheckBox(bool isOn)
		{
			gestureListener.gameObject.SetActive(!isOn);
		}

		protected virtual void UpdateView()
		{
			deckListEditController.UpdateView();
			if (cardSelector != null)
			{
				cardSelector.Initialize();
			}
		}

		protected virtual void SetCallback()
		{
			deckListEditController.OnEventSetDeck = OnEventSetDeck;
			deckListEditController.OnSelectedMemberDefault = OnSelectedMemberDefault;
			deckListEditController.OnLongPressCard = OnLongPressCard;
			deckListEditController.OnSwapMember = SwapMember;
			if (gestureListener != null)
			{
				gestureListener.OnFlick.RemoveAllListeners();
				gestureListener.OnFlick.AddListener(OnFlick);
			}
			screenLayerHeader = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			screenLayerHeader.OnClickMenu = OnClickMenu;
		}

		protected abstract void CreateData();

		protected abstract void OnEventSetDeck();

		private void OnLongPressCard(CardDeckCutOutViewDataBase data)
		{
		}

		private void OnSelectedMemberDefault(CardDeckCutOutViewDataBase data)
		{
			if (!(cardSelector == null))
			{
				selectDataCache = data;
				IDeckEditCardSelectViewModel cardSelectDataShip = GetCardSelectDataShip(data);
				cardSelector.Open(cardSelectDataShip);
			}
		}

		protected virtual IDeckEditCardSelectViewModel GetCardSelectDataShip(CardDeckCutOutViewDataBase data)
		{
			DeckEditCardSelectViewModel deckEditCardSelectViewModel = new DeckEditCardSelectViewModel(data, this.deckListEditController.CurrentDeckData, this.deckListEditController.SupportDeckDataArray);
			DeckView.DeckData currentDeckData = this.deckListEditController.CurrentDeckData;
			DeckListEditController deckListEditController = this.deckListEditController;
			DeckListView.DeckListData deckListData = deckListEditController.DeckListData;
			deckEditCardSelectViewModel.EnabledResetButton = currentDeckData.DeckIndex != deckListData.MainDeckIndex || data.MemberIndex == 5;
			deckEditCardSelectViewModel.OnClickCell = deckListEditController.OnClickDeckEditCardSelectCell;
			deckEditCardSelectViewModel.OnClickDecide = OnClickDeckEditCardSelectDecide;
			deckEditCardSelectViewModel.OnResetCallback = OnResetData;
			return deckEditCardSelectViewModel;
		}

		private void OnClickDeckEditCardSelectDecide(CardDeckCutOutViewDataBase data)
		{
			// SekaiMV: no events here, so the World Bloom final-chapter branch (leader change clears the support deck) never applies.
			bool finalChapterEvent = false;
			if (finalChapterEvent && deckListEditController.IsMainDeckLeaderChange(data))
			{
				if (deckListEditController.CurrentSupportDeckData.IsEmptyDeck())
				{
					SetDeckEditCardSelect(data);
					deckListEditController.ResetSupportDeckData();
					deckListEditController.UpdateSupportDeckView();
					deckListEditController.UpdateView();
					return;
				}
				DeckUtility.ShowConfirmChangeLeaderDialog(() =>
				{
					SetDeckEditCardSelect(data);
					deckListEditController.ResetSupportDeckData();
					deckListEditController.UpdateSupportDeckView();
					deckListEditController.UpdateView();
				}, null);
			}
			else if (deckListEditController.IsValidDeckEditCardSelect(data))
			{
				SetDeckEditCardSelect(data);
			}
			else
			{
				DeckUtility.ShowConfirmRemoveSupportDeckMemberDialog(() =>
				{
					SetDeckEditCardSelect(data);
					deckListEditController.UpdateSupportDeck();
				}, null);
			}
		}

		private void SetDeckEditCardSelect(CardDeckCutOutViewDataBase data)
		{
			cardSelector.Close();
			deckListEditController.OnClickDeckEditCardSelectDecide(data);
		}

		protected void OnResetData(CardDeckCutOutViewDataBase memberData)
		{
			deckListEditController.CurrentDeckData.ResetDeckData(memberData.MemberIndex);
			UpdateView();
		}

		protected void DisposeCacheLoadAssetBundleMasterCard()
		{
			deckListEditController.DisposeCacheLoadAssetBundleMasterCard();
		}

		protected virtual void OnFlick(PointerGestureData gestureData)
		{
			if (gestureData.IsFlickLeft)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SWIPE");
				deckListEditController.ChangeDeckNext();
			}
			else if (gestureData.IsFlickRight)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SWIPE");
				deckListEditController.ChangeDeckBack();
			}
		}

		protected virtual void SwapMember(DeckView.DeckData deckData, CardDeckCutOutViewDataBase data, int editMemberIndex)
		{
		}

		public override void OnWillExit()
		{
			deckListEditController.ResetState();
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
			screenLayerHeader.OnClickMenu = null;
		}

		protected virtual ScreenLayerHeader.MenuStateType OnClickMenu()
		{
			if (deckListEditController.DeckListData.DisabledSaveDeck())
			{
				DeckUtility.ShowNotSavedDeckDialog(() =>
				{
					screenLayerHeader.MenuState = ScreenLayerHeader.MenuStateType.Open;
					PreOpenHeader();
				}, () =>
				{
					screenLayerHeader.MenuState = ScreenLayerHeader.MenuStateType.Cancel;
				});
				return ScreenLayerHeader.MenuStateType.Wait;
			}
			PreOpenHeader();
			return ScreenLayerHeader.MenuStateType.Open;
		}

		protected virtual void PreOpenHeader()
		{
			ExecuteEditAPI().Forget();
		}

		protected virtual void SetInteractive(bool interactive)
		{
			deckListEditController.SetInteractive(interactive);
		}

		protected async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteEditAPI(bool checkChangedMainDeck = true)
		{
			return await deckListEditController.ExecuteEditAPI(checkChangedMainDeck);
		}
	}
}
