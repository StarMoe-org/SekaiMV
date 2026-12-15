using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerDeckEdit : ScreenLayerDeckEditBase
	{
		public sealed class BootData : BootArgBase
		{
			public global::Sekai.Constants.DeckType DeckType { get; set; }

			public int? StartChapterNo { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton mainDeckSettingButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton resetButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh nameEditInputField;

		[global::UnityEngine.SerializeField]
		private UIPartsDeckEventBonus deckEventBonus;

		private string[] initDeckNames;

		private MasterEvent _masterEvent;

		private DeckEditWorldBloomInitialModel worldBloomInitialModel;

		private global::Sekai.Constants.DeckType _deckViewType;

		private bool IsDisplayableEvent => _masterEvent != null;

		private bool IsDisplayableWorldBloomEvent => _masterEvent?.IsWorldBloomEvent() ?? false;

		protected override void OnBoot(BootArgBase bootArg)
		{
			if (bootArg != null && bootArg is BootData)
			{
				BootData bootData = bootArg as BootData;
				_deckViewType = bootData.DeckType;
				worldBloomInitialModel = new DeckEditWorldBloomInitialModel(bootData);
			}
			else
			{
				DeckEditWorldBloomInitialModel deckEditWorldBloomInitialModel = worldBloomInitialModel;
				if (deckEditWorldBloomInitialModel == null)
				{
					worldBloomInitialModel = new DeckEditWorldBloomInitialModel(null);
					deckEditWorldBloomInitialModel = worldBloomInitialModel;
				}
				deckEditWorldBloomInitialModel.SetInitialChapterType(DeckEditWorldBloomInitialModel.InitialChapterType.None);
			}
			_masterEvent = EventUtility.GetDisplayableMasterEvent();
			MasterEvent masterEvent = _masterEvent;
			if (masterEvent != null)
			{
				if (!masterEvent.IsWorldBloomEvent())
				{
					deckListEditController.ClearSupportDeckData();
				}
				else
				{
					SetupSupportDeckData();
				}
			}
			else
			{
				deckListEditController.ClearSupportDeckData();
			}
			base.OnBoot(bootArg);
		}

		private void SetupSupportDeckData()
		{
			DeckEditWorldBloomInitialModel deckEditWorldBloomInitialModel = worldBloomInitialModel;
			DeckListEditController deckListEditController = base.deckListEditController;
			if (deckEditWorldBloomInitialModel.ShouldCreateSupportDeck)
			{
				deckListEditController.CreateSupportDeckData();
			}
			else
			{
				deckListEditController.UpdateSupportDeckData();
			}
			DeckEditWorldBloomInitialModel deckEditWorldBloomInitialModel2 = worldBloomInitialModel;
			if (deckEditWorldBloomInitialModel2.ChapterType != DeckEditWorldBloomInitialModel.InitialChapterType.None)
			{
				base.deckListEditController.SetupSupportDeckIndex(deckEditWorldBloomInitialModel2.SupportDeckIndex);
			}
		}

		protected override void OnInitComponent()
		{
			base.OnInitComponent();
			SetupSupportDeck();
			SetupDeckView();
		}

		protected override TotalPowerDataModel CreateTotalPowerDataModel()
		{
			return new TotalPowerDataModel(TotalPowerDataModel.IsTotalPowerLimitEnabled(_masterEvent, TimeUtility.GetCurrentTimestamp()) ? _masterEvent.id : 0);
		}

		private void SetupSupportDeck()
		{
			MasterEvent masterEvent = _masterEvent;
			if (masterEvent != null && masterEvent.IsWorldBloomEvent())
			{
				deckListEditController.OnSelectedSupportMember = OnSelectedSupportMember;
				deckListEditController.SetupSupportDeck(_masterEvent, (int _) =>
				{
					OnEventSetDeck();
				});
			}
		}

		private void SetupEventBonusView()
		{
			UIPartsDeckEventBonus uIPartsDeckEventBonus2;
			bool active;
			if (_masterEvent != null)
			{
				SupportDeckData supportDeckData = _deckViewType switch
				{
					global::Sekai.Constants.DeckType.MainDeck => deckListEditController.CurrentChapterSupportDeckData, 
					global::Sekai.Constants.DeckType.SupportDeck => deckListEditController.CurrentSupportDeckData, 
					_ => null, 
				};
				UIPartsDeckEventBonus uIPartsDeckEventBonus = deckEventBonus;
				UIPartsDeckEventBonus.ViewData viewData = new UIPartsDeckEventBonus.ViewData();
				viewData.MasterEvent = _masterEvent;
				viewData.DeckType = _deckViewType;
				viewData.DeckData = deckListEditController.CurrentDeckData;
				viewData.SupportDeckData = supportDeckData;
				uIPartsDeckEventBonus.Setup(viewData);
				deckEventBonus.SetOnClickInfoButton(() =>
				{
					OnEventInfoCallBack(_masterEvent);
				});
				deckEventBonus.SetOnClickBonusInfoButton(() =>
				{
					ShowTotalDeckEditBonusDetailDialog(_masterEvent, deckListEditController.CurrentDeckData, deckListEditController.CurrentChapterSupportDeckData);
				});
				deckEventBonus.SetOnClickChangeDeckTypeButton(OnClickChangeDeckTypeButton);
				deckEventBonus.Visible = true;
				uIPartsDeckEventBonus2 = deckEventBonus;
				active = true;
			}
			else
			{
				deckEventBonus.Visible = false;
				uIPartsDeckEventBonus2 = deckEventBonus;
				active = false;
			}
			uIPartsDeckEventBonus2.SetActive(active);
		}

		private void OnClickChangeDeckTypeButton()
		{
			_deckViewType = (global::Sekai.Constants.DeckType)(((_deckViewType == global::Sekai.Constants.DeckType.MainDeck) ? 1 : 0) & 1);
			SetupDeckView();
		}

		protected override void SetupView()
		{
			base.SetupView();
			deckListEditController.RegisterCallback(OnSwitchMemberSwapCheckBox);
			UpdateNameEditInputFieldText();
		}

		private new void OnSwitchMemberSwapCheckBox(bool onCheck)
		{
			UIPartsDeckEventBonus uIPartsDeckEventBonus = deckEventBonus;
			if (onCheck)
			{
				uIPartsDeckEventBonus.DisableDeckTypeSwitchButton();
			}
			else
			{
				uIPartsDeckEventBonus.EnableDeckTypeSwitchButton();
			}
		}

		private void SetupDeckView()
		{
			switch (_deckViewType)
			{
			case global::Sekai.Constants.DeckType.MainDeck:
				SetupDefaultDeckEditView();
				break;
			default:
				throw new global::System.ArgumentOutOfRangeException();
			case global::Sekai.Constants.DeckType.SupportDeck:
				SetupSupportDeckEditView();
				break;
			}
		}

		private void SetupDefaultDeckEditView()
		{
			if (gestureListener != null)
			{
				gestureListener.gameObject.SetActive(value: true);
			}
			deckListEditController.SetupView(global::Sekai.Constants.DeckType.MainDeck);
			UpdateMainDeckSettingButton();
			UpdateResetButton();
			SetupEventBonusView();
			UpdateTotalPowerView();
		}

		private void SetupSupportDeckEditView()
		{
			if (IsValidSupportDeckEdit())
			{
				if (gestureListener != null)
				{
					MasterEvent displayableWorldBloomEvent = EventUtility.DisplayableWorldBloomEvent;
					gestureListener.gameObject.SetActive(value: true); // SekaiMV: no events here, so never a World Bloom final chapter
				}
				deckListEditController.SetupView(global::Sekai.Constants.DeckType.SupportDeck);
				UpdateMainDeckSettingButton();
				UpdateResetButton();
				SetupEventBonusView();
			}
			else
			{
				SetupDefaultDeckEditView();
				ShowExpiredSupportDeckEditDialog();
			}
		}

		private void UpdateTotalPowerView()
		{
			DeckListEditController deckListEditController = base.deckListEditController;
			if (deckListEditController.ViewType == global::Sekai.Constants.DeckType.MainDeck)
			{
				_totalPowerDataModel.UpdateDeckData(deckListEditController.CurrentDeckData);
				DeckListView.SetTotalPower(_totalPowerDataModel);
			}
		}

		protected override void CreateData()
		{
			initDeckNames = new string[DeckListData.DeckDatas.Length];
			DeckView.DeckData[] deckDatas = DeckListData.DeckDatas;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= deckDatas.Length)
				{
					return;
				}
				string[] array = initDeckNames;
				DeckView.DeckData[] deckDatas2 = DeckListData.DeckDatas;
				if ((uint)num >= (uint)deckDatas2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				DeckView.DeckData deckData = deckDatas2[(nint)num2];
				if (deckData == null)
				{
					throw new global::System.NullReferenceException();
				}
				if ((uint)num >= (uint)array.Length)
				{
					break;
				}
				array[(nint)num2] = deckData.Name;
				deckDatas = DeckListData.DeckDatas;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		protected override void SetCallback()
		{
			base.SetCallback();
			nameEditInputField.onEndEdit.RemoveAllListeners();
			global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = nameEditInputField;
			customInputFieldTextMesh.onEndEdit.AddListener(customInputFieldTextMesh.OnEndEdit);
			nameEditInputField.OnEndEditSuccess = OnEndEditSuccessNameEdit;
			nameEditInputField.OnEndEditErrorDialogOnClickOK = OnEndEditErrorDialogOnClickOKNameEdit;
			resetButton.RemoveAllAndAddListener(OnClickReset);
			mainDeckSettingButton.RemoveAllAndAddListener(OnClickMainDeckSetting);
		}

		private void OnSelectedSupportMember(CardDeckCutOutViewDataBase data)
		{
			if (!(cardSelector == null))
			{
				selectDataCache = data;
				IDeckEditCardSelectViewModel supportCardSelectViewModel = GetSupportCardSelectViewModel(data);
				cardSelector.Open(supportCardSelectViewModel);
			}
		}

		protected virtual IDeckEditCardSelectViewModel GetSupportCardSelectViewModel(CardDeckCutOutViewDataBase data)
		{
			SupportDeckEditCardSelectViewModel supportDeckEditCardSelectViewModel = new SupportDeckEditCardSelectViewModel(supportDeckData: deckListEditController.SupportDeckDataArray.FirstOrDefault((SupportDeckData x) =>
			{
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = data;
				return x.DeckIndex == cardDeckCutOutViewDataBase.DeckIndex;
			}), masterEvent: _masterEvent, data: data, mainDeckData: DeckListData.DeckDatas[DeckListData.MainDeckIndex]);
			supportDeckEditCardSelectViewModel.OnClickCell = deckListEditController.OnClickDeckEditCardSelectCell;
			supportDeckEditCardSelectViewModel.OnClickDecide = SetSupportDeckEditCardSelect;
			supportDeckEditCardSelectViewModel.EnabledResetButton = true;
			supportDeckEditCardSelectViewModel.OnResetCallback = OnResetSupportDeckMember;
			return supportDeckEditCardSelectViewModel;
		}

		private void SetSupportDeckEditCardSelect(CardDeckCutOutViewDataBase data)
		{
			cardSelector.Close();
			deckListEditController.OnSelectSupportDeckEditCard(data);
		}

		private void OnResetSupportDeckMember(CardDeckCutOutViewDataBase memberData)
		{
			SupportDeckData supportDeckData = deckListEditController.SupportDeckDataArray.FirstOrDefault((SupportDeckData x) =>
			{
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = memberData;
				return x.DeckIndex == cardDeckCutOutViewDataBase.DeckIndex;
			});
			if (supportDeckData != null)
			{
				supportDeckData.ResetDeckData(memberData.MemberIndex);
				UpdateView();
			}
		}

		protected override void OnEventSetDeck()
		{
			UpdateMainDeckSettingButton();
			UpdateResetButton();
			UpdateNameEditInputFieldText();
			UpdateTotalPowerView();
			if (_masterEvent != null)
			{
				SetupEventBonusView();
			}
		}

		private void UpdateNameEditInputFieldText()
		{
			nameEditInputField.text = DeckListData.DeckDatas[DeckListView.CurrentDeckIndex].Name;
		}

		private void OnEndEditSuccessNameEdit(string str)
		{
			if (NGWordChecker.CheckNGWords(str))
			{
				NGWordChecker.ShowNGWordSubWindow(UpdateNameEditInputFieldText);
				return;
			}
			DeckListData.DeckDatas[DeckListView.CurrentDeckIndex].Name = str;
			UpdateNameEditInputFieldText();
		}

		private void OnEndEditErrorDialogOnClickOKNameEdit()
		{
			UpdateNameEditInputFieldText();
		}

		private void UpdateButton()
		{
			UpdateMainDeckSettingButton();
			UpdateResetButton();
		}

		private void UpdateMainDeckSettingButton()
		{
			bool flag = DeckListView.CurrentDeckIndex != DeckListData.MainDeckIndex && DeckListData.DeckDatas[DeckListView.CurrentDeckIndex].IsEnoughMemberDeck();
			if (flag != mainDeckSettingButton.enabled)
			{
				mainDeckSettingButton.enabled = flag;
			}
		}

		private void UpdateResetButton()
		{
			switch (_deckViewType)
			{
			case global::Sekai.Constants.DeckType.MainDeck:
				UpdateMainDeckResetButton();
				break;
			case global::Sekai.Constants.DeckType.SupportDeck:
				UpdateSupportDeckResetButton();
				break;
			}
		}

		private void UpdateMainDeckResetButton()
		{
			bool flag = DeckListView.CurrentDeckIndex != DeckListData.MainDeckIndex && !DeckListData.DeckDatas[DeckListView.CurrentDeckIndex].IsEmptyDeck() && !IsMemberSwapMode;
			if (flag != resetButton.enabled)
			{
				resetButton.enabled = flag;
			}
		}

		private void UpdateSupportDeckResetButton()
		{
			DeckListEditController deckListEditController = base.deckListEditController;
			global::Sekai.UI.CustomButton customButton = resetButton;
			SupportDeckData currentSupportDeckData = deckListEditController.CurrentSupportDeckData;
			customButton.enabled = currentSupportDeckData != null && !currentSupportDeckData.IsEmptyDeck();
		}

		protected override void SetInteractive(bool interactive)
		{
			base.SetInteractive(interactive);
			UpdateMainDeckSettingButton();
			UpdateResetButton();
		}

		public override void OnWillExit()
		{
			if (ScreenManager.Instance.GetNextUIScreenType() == MenuScreenType.CardDetail)
			{
				worldBloomInitialModel.SetShouldSupportDeckCreateFlag(shouldCreateSupportDeck: false);
				base.OnWillExit();
			}
			else if (DeckListData.DisabledSaveDeck())
			{
				DeckUtility.ShowNotSavedDeckDialog(() =>
				{
					SaveDeckWithExit().Forget();
				}, () =>
				{
					ScreenWillExitDone(WillExitBehaviourStatus.Cancel);
				});
			}
			else
			{
				SaveDeckWithExit().Forget();
			}
		}

		private bool NeedsSaveDeckByNextScreen(MenuScreenType nextScreen)
		{
			return nextScreen != MenuScreenType.CardDetail;
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid SaveDeckWithExit()
		{
			worldBloomInitialModel.SetShouldSupportDeckCreateFlag(shouldCreateSupportDeck: true);
			await ExecuteEditAPI();
			base.OnWillExit();
		}

		protected override void OnExited()
		{
			base.OnExited();
			if (ScreenManager.Instance.GetNextUIScreenType() == MenuScreenType.MemberTop)
			{
				DisposeCacheLoadAssetBundleMasterCard();
			}
		}

		private void OnClickMainDeckSetting()
		{
			if (false) // SekaiMV: no events here, so never a World Bloom final chapter
			{
				if (deckListEditController.CurrentSupportDeckData.IsEmptyDeck())
				{
					OnMainDeckSetting();
					deckListEditController.ResetSupportDeckData();
					deckListEditController.UpdateSupportDeckView();
					deckListEditController.UpdateSupportDeck();
					SetupEventBonusView();
					return;
				}
				DeckUtility.ShowConfirmChangeLeaderDialog(() =>
				{
					OnMainDeckSetting();
					deckListEditController.ResetSupportDeckData();
					deckListEditController.UpdateSupportDeckView();
					deckListEditController.UpdateSupportDeck();
					SetupEventBonusView();
				}, null);
			}
			else if (deckListEditController.IsValidCurrentDeck())
			{
				OnMainDeckSetting();
			}
			else
			{
				DeckUtility.ShowAttentionContainsSupportDeckDialog(() =>
				{
					OnMainDeckSetting();
					deckListEditController.UpdateSupportDeck();
				}, null);
			}
		}

		private void OnMainDeckSetting()
		{
			DeckListData.MainDeckIndex = DeckListView.CurrentDeckIndex;
			DeckListView.SetMainDeck(DeckListData.MainDeckIndex);
			UpdateMainDeckSettingButton();
			UpdateResetButton();
		}

		protected override void OnFlick(PointerGestureData gestureData)
		{
			switch (_deckViewType)
			{
			case global::Sekai.Constants.DeckType.MainDeck:
				if (!IsMemberSwapMode)
				{
					base.OnFlick(gestureData);
				}
				break;
			case global::Sekai.Constants.DeckType.SupportDeck:
				MoveSupportDeck(gestureData);
				break;
			}
		}

		private void MoveMainDeck(PointerGestureData gestureData)
		{
			if (!IsMemberSwapMode)
			{
				base.OnFlick(gestureData);
			}
		}

		private void MoveSupportDeck(PointerGestureData gestureData)
		{
			if (gestureData.IsFlickLeft)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SWIPE");
				deckListEditController.MoveNextSupportDeck();
			}
			else if (gestureData.IsFlickRight)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SWIPE");
				deckListEditController.MovePrevSupportDeck();
			}
		}

		private void OnClickReset()
		{
			ShowDeckResetConfirmDialog();
		}

		private void ShowDeckResetConfirmDialog()
		{
			switch (_deckViewType)
			{
			case global::Sekai.Constants.DeckType.MainDeck:
				ShowMainDeckResetConfirmDialog();
				break;
			case global::Sekai.Constants.DeckType.SupportDeck:
				ShowSupportDeckResetConfirmDialog();
				break;
			}
		}

		private void ShowMainDeckResetConfirmDialog()
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_RESET", "MSG_DECK_RESET", "WORD_OK", "WORD_CANCEL", OnResetMainDeck, null);
		}

		private void ShowSupportDeckResetConfirmDialog()
		{
			ScreenManager instance = ScreenManager.Instance;
			int num = deckListEditController.SupportDeckDataArray.Length;
			Common2ButtonDialog common2ButtonDialog = instance.Show2ButtonDialog<Common2ButtonDialog>(onClickOK: OnResetSupportDeck, dialogType: DialogType.Common2ButtonDialog, titleKey: "WORD_RESET", messageBodyKey: (num != 1) ? "MSG_SUPPORT_DECK_RESET" : "MSG_FINALE_SUPPORT_DECK_RESET", okButtonLabelKey: "WORD_OK", cancelButtonLabelKey: "WORD_CANCEL", onClickCancel: null);
		}

		protected override void UpdateView()
		{
			base.UpdateView();
			deckListEditController.UpdateSupportDeckView();
			UpdateMainDeckSettingButton();
			UpdateResetButton();
			UpdateNameEditInputFieldText();
		}

		private void OnResetMainDeck()
		{
			DeckView.DeckData[] deckDatas = DeckListData.DeckDatas;
			int currentDeckIndex = DeckListView.CurrentDeckIndex;
			DeckView.DeckData deckData = DeckView.DeckData.CreateEmptyDeckData(DeckListView.CurrentDeckIndex);
			if (deckDatas == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (deckData != null)
			{
				object obj = deckData;
				if (((!deckDatas.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			deckDatas[currentDeckIndex] = deckData;
			DeckCardOrderLocalSettings.LoadFromStorage().RemoveDeckCardOrder(DeckListView.CurrentDeckIndex + 1);
			UpdateView();
		}

		private void OnResetSupportDeck()
		{
			deckListEditController.CurrentSupportDeckData?.ResetDeckDataAll();
			deckListEditController.ResetSupportDeckListAnchorAll();
			UpdateView();
		}

		private bool IsValidSupportDeckEdit()
		{
			_masterEvent = EventUtility.GetDisplayableMasterEvent();
			return _masterEvent?.IsWorldBloomEvent() ?? false;
		}

		private void ShowExpiredSupportDeckEditDialog()
		{
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_EXPIRED_SUPPORT_UNIT_EDIT"), () =>
			{
				ScreenManager.Instance.ChangeUIScreen(MenuScreenType.Home);
			});
		}

		private void OnEventInfoCallBack(MasterEvent master)
		{
			EventUtility.ShowTutorialSlide(master, "EVENT_DECK", null);
		}

		private void ShowTotalDeckEditBonusDetailDialog(MasterEvent master, DeckView.DeckData deckData, SupportDeckData supportDeckData)
		{
			ScreenManager.Instance.Show1ButtonDialog<DeckEditBonusDetailDialog>(DialogType.DeckEditBonusDetailDialog, null).Setup(new DeckEditBonusDetailDialog.ViewData(master, deckData, supportDeckData));
		}
	}
}
