using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeckEditCardSelectDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private CardList cardList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.DeckEditCardSelectCardView cardBefore;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.DeckEditCardSelectCardView cardAfter;

		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger totalPowerChanger;

		[global::UnityEngine.SerializeField]
		private DeckTotalPowerView _totalPowerInfoViewBefore;

		[global::UnityEngine.SerializeField]
		private DeckTotalPowerView _totalPowerInfoViewAfter;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton decideButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton resetButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton totalPowerInfoButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _mainDeckEditCardSelectView;

		[global::UnityEngine.SerializeField]
		private SupportDeckEditCardSelectView _supportDeckEditCardSelectView;

		private CardDeckCutOutViewDataBase cardDataBefore;

		private CardDeckCutOutViewDataBase cardDataAfter;

		private global::Sekai.UI.CardListCell.ViewData selectViewData;

		private CardList.CellData[] cellDatas;

		private IDeckEditCardSelectViewModel dataShip;

		private DeckView.DeckData afterDeckData;

		private TotalPowerDataModel _totalPowerDataModelBefore;

		private TotalPowerDataModel _totalPowerDataModelAfter;

		private TotalPowerDataModel _detailDialogTotalPowerDataModelBefore;

		private TotalPowerDataModel _detailDialogTotalPowerDataModelAfter;

		private bool _isChangeFromMvDeck
		{
			get
			{
				if (dataShip.Deck.IsExistMv6thMember)
				{
					if (cardDataBefore.CardId == 0)
					{
						return false;
					}
					int mv6thMemberCardId = dataShip.Deck.Mv6thMemberCardId;
					if (mv6thMemberCardId == 0)
					{
						return (byte)(mv6thMemberCardId & 0xFF) != 0;
					}
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = cardDataBefore;
					IDeckEditCardSelectViewModel deckEditCardSelectViewModel = dataShip;
					return cardDeckCutOutViewDataBase.CardId == deckEditCardSelectViewModel.Deck.Mv6thMemberCardId;
				}
				return false;
			}
		}

		private bool _isChangeToMvDeck
		{
			get
			{
				if (dataShip.Deck.IsExistMv6thMember)
				{
					if (cardDataAfter.CardId == 0)
					{
						return false;
					}
					int mv6thMemberCardId = dataShip.Deck.Mv6thMemberCardId;
					if (mv6thMemberCardId == 0)
					{
						return (byte)(mv6thMemberCardId & 0xFF) != 0;
					}
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = cardDataAfter;
					IDeckEditCardSelectViewModel deckEditCardSelectViewModel = dataShip;
					return cardDeckCutOutViewDataBase.CardId == deckEditCardSelectViewModel.Deck.Mv6thMemberCardId;
				}
				return false;
			}
		}

		private bool _isChangeMvDeck
		{
			get
			{
				if (_isChangeFromMvDeck)
				{
					return true;
				}
				return _isChangeToMvDeck;
			}
		}

		private int _mvCardId => ((!_isChangeFromMvDeck) ? cardDataBefore : cardDataAfter).CardId;

		public void SetData(IDeckEditCardSelectViewModel dataShip)
		{
			this.dataShip = dataShip;
		}

		public void Setup()
		{
			selectViewData = null;
			SetCallback();
			SetupTotalPowerDataModels();
			TotalPowerDataModel totalPowerDataModelBefore = _totalPowerDataModelBefore;
			_totalPowerInfoViewBefore.Setup(totalPowerDataModelBefore.CreateTotalPowerViewData());
			SetBeforeData();
			UpdateView();
			CreateCellData();
			InitializeData(EventUtility.GetDisplayableMasterEvent());
			cardList.OnChangeSortOrderBy = OnChangeSortOrderBy;
			cardList.OnFilterOKEvent = OnFilterOK;
			cardList.OnClickCell = OnClickCell;
			cardList.OnLongPressCell = OnLongPressCell;
			InitializeCardList();
		}

		private void InitializeCardList()
		{
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel = dataShip;
			CardList cardList = this.cardList;
			CardList.CellData[] data = cellDatas;
			SortFilterSettingData settingDataConfig = deckEditCardSelectViewModel.SettingDataConfig;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel2 = dataShip;
			CardList.FilterUnit filterUnit = settingDataConfig.FilterUnit;
			SortFilterSettingData settingDataConfig2 = deckEditCardSelectViewModel2.SettingDataConfig;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel3 = dataShip;
			CardList.FilterAttribute filterAttribute = settingDataConfig2.FilterAttribute;
			SortFilterSettingData settingDataConfig3 = deckEditCardSelectViewModel3.SettingDataConfig;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel4 = dataShip;
			CardList.FilterEpisode filterEpisode = settingDataConfig3.FilterEpisode;
			SortFilterSettingData settingDataConfig4 = deckEditCardSelectViewModel4.SettingDataConfig;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel5 = dataShip;
			CardList.FilterAnotherCutIn filterAnotherCutIn = settingDataConfig4.FilterAnotherCutIn;
			SortFilterSettingData settingDataConfig5 = deckEditCardSelectViewModel5.SettingDataConfig;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel6 = dataShip;
			CardRarityFilterType[] unCheckedFilterRarityTypes = settingDataConfig5.UnCheckedFilterRarityTypes;
			SortFilterSettingData settingDataConfig6 = deckEditCardSelectViewModel6.SettingDataConfig;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel7 = dataShip;
			SkillFilterType[] unCheckedFilterSkillTypes = settingDataConfig6.unCheckedFilterSkillTypes;
			SortFilterSettingData settingDataConfig7 = deckEditCardSelectViewModel7.SettingDataConfig;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel8 = dataShip;
			CardList.SortKey sortKey = settingDataConfig7.SortKey;
			SortOrderBy sortOrderBy = deckEditCardSelectViewModel8.SettingDataConfig.SortOrderBy;
			SortFilterSettingData settingDataConfig8 = dataShip.SettingDataConfig;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel9 = dataShip;
			int[] unCheckedCharacterIds = settingDataConfig8.UnCheckedCharacterIds;
			CardListFilterDialog.ViewData filterDialogViewData = deckEditCardSelectViewModel9.FilterDialogViewData;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel10 = dataShip;
			int? supportDeckCharacterId;
			if (deckEditCardSelectViewModel10 == null)
			{
				supportDeckCharacterId = null;
			}
			else if (deckEditCardSelectViewModel10 is SupportDeckEditCardSelectViewModel)
			{
				int characterID = (deckEditCardSelectViewModel10 as SupportDeckEditCardSelectViewModel).SupportDeckData.CharacterID;
				supportDeckCharacterId = null;
				supportDeckCharacterId = characterID;
			}
			else
			{
				supportDeckCharacterId = null;
			}
			cardList.Initialize(data, filterUnit, filterAttribute, filterEpisode, filterAnotherCutIn, unCheckedFilterRarityTypes, unCheckedFilterSkillTypes, sortKey, sortOrderBy, unCheckedCharacterIds, null, isUseFilterCostume: false, filterDialogViewData, supportDeckCharacterId);
		}

		public void Refresh()
		{
			SetBeforeData();
			UpdateView();
			SetupTotalPowerDataModels();
			TotalPowerDataModel totalPowerDataModelBefore = _totalPowerDataModelBefore;
			_totalPowerInfoViewBefore.Setup(totalPowerDataModelBefore.CreateTotalPowerViewData());
			CreateCellData();
			InitializeData(EventUtility.GetDisplayableMasterEvent());
			RestoreSelectedCardView();
			InitializeCardList();
		}

		public void SetupContinue()
		{
			selectViewData = null;
			SetCallback();
			SetupTotalPowerDataModels();
			TotalPowerDataModel totalPowerDataModelBefore = _totalPowerDataModelBefore;
			_totalPowerInfoViewBefore.Setup(totalPowerDataModelBefore.CreateTotalPowerViewData());
			SetBeforeData();
			UpdateView();
			MasterEvent displayableMasterEvent = EventUtility.GetDisplayableMasterEvent();
			CardDeckCutOutViewDataBase data = dataShip.Data;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel = dataShip;
			int memberIndex = data.MemberIndex;
			global::System.Collections.Generic.List<global::Sekai.MasterCard> masterCardsFromUserDeckAllowNull = DeckUtility.GetMasterCardsFromUserDeckAllowNull(deckEditCardSelectViewModel.Deck?.GetConvertedUserDeck());
			CardList.CellData[] array = cellDatas;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				global::Sekai.UI.CardListCell.ViewData viewData = array[(nint)num2].ViewData as global::Sekai.UI.CardListCell.ViewData;
				viewData.IsSelect = false;
				viewData.Type = dataShip.GetEditType(viewData.CardId);
				viewData.IsNotShowLeaderLabel = dataShip.IsMusicVideoOnlyDeck;
				if (dataShip.Deck != null && dataShip.Data.IsNot6thMember)
				{
					masterCardsFromUserDeckAllowNull[memberIndex] = cellDatas[(nint)num2].ViewData.MasterCard;
				}
				DeckView.DeckData deck = dataShip.Deck;
				bool eventCardBonusLimit = EventUtility.IsDeckEventBonusOverMemberCountLimit(deckId: (deck != null) ? (deck.DeckIndex + 1) : 0, masterEvent: displayableMasterEvent, masterCards: masterCardsFromUserDeckAllowNull, cardId: viewData.CardId);
				CardList.CellData cellData = cellDatas[(nint)num2];
				IDeckEditCardSelectViewModel deckEditCardSelectViewModel2 = dataShip;
				cellData.ViewData.SetEventBonus(deckEditCardSelectViewModel2.Data.MemberIndex == 0, eventCardBonusLimit);
				array = cellDatas;
				num2 = (uint)(num + 1);
				num++;
			}
			InitializeCardList();
			cardList.UpdateListView();
			cardList.ResetListViewContentPosition();
		}

		private void SetBeforeData()
		{
			cardDataBefore = dataShip.Data;
			UserCard userCard = cardDataBefore.UserCard;
			global::Sekai.UI.CardListCell.ViewData viewData;
			if (userCard == null)
			{
				viewData = null;
			}
			else
			{
				viewData = GetCellData(new CardThumbnailViewDataBase(userCard));
				if (viewData.Type == global::Sekai.UI.CardListCell.ViewData.EditType.NoLeaderMember)
				{
					bool isMusicVideo = dataShip.IsMusicVideo;
					global::Sekai.UI.CardListCell.ViewData.EditType type;
					global::Sekai.UI.CardListCell.ViewData viewData2;
					if (isMusicVideo)
					{
						bool isExistMv6thMember = dataShip.Deck.IsExistMv6thMember;
						if (isExistMv6thMember)
						{
							int mv6thMemberCardId = dataShip.Deck.Mv6thMemberCardId;
							int cardId = cardDataBefore.UserCard.cardId;
							global::Sekai.UI.CardListCell.ViewData obj = ((!isExistMv6thMember) ? null : viewData);
							type = (global::Sekai.UI.CardListCell.ViewData.EditType)((((mv6thMemberCardId == cardId) ? 1 : 0) & 1) << 3);
							viewData2 = obj;
						}
						else
						{
							global::Sekai.UI.CardListCell.ViewData obj2 = ((!isMusicVideo) ? null : viewData);
							type = global::Sekai.UI.CardListCell.ViewData.EditType.Nothing;
							viewData2 = obj2;
						}
					}
					else
					{
						viewData2 = viewData;
						type = global::Sekai.UI.CardListCell.ViewData.EditType.Nothing;
					}
					viewData2.Type = type;
				}
			}
			cardBefore.Setup(viewData, null, OnLongPressCell);
		}

		private void SetAfterData(bool initialize = true)
		{
			if (initialize)
			{
				CardDeckCutOutViewDataBase data = dataShip.Data;
				cardDataAfter = CardDeckCutOutViewDataBase.CreateEmptyCardData(data.DeckIndex, dataShip.Data.MemberIndex);
			}
			UserCard userCard = cardDataAfter.UserCard;
			global::Sekai.UI.CardListCell.ViewData viewData;
			if (userCard == null)
			{
				viewData = null;
			}
			else
			{
				viewData = GetCellData(new CardThumbnailViewDataBase(userCard));
				viewData.Type = global::Sekai.UI.CardListCell.ViewData.EditType.Nothing;
			}
			cardAfter.Setup(viewData, null, OnLongPressCell);
		}

		private void SetCallback()
		{
			decideButton.RemoveAllAndAddListener(OnClickDecide);
			resetButton.RemoveAllAndAddListener(Reset);
			totalPowerInfoButton.RemoveAllAndAddListener(OnClickTotalPowerInfo);
			// SekaiMV: the power total is not worked out here, so the before/after details have nothing to show: the button is off.
			totalPowerInfoButton.gameObject.SetActive(value: false);
		}

		private void SetupTotalPowerDataModels()
		{
			MasterEvent masterEventInSession = EventUtility.GetMasterEventInSession();
			int eventId = (EventUtility.IsPlayableEvent(masterEventInSession) ? masterEventInSession.id : 0);
			_totalPowerDataModelBefore = new TotalPowerDataModel(eventId);
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel = dataShip;
			_totalPowerDataModelBefore.UpdateDeckData(deckEditCardSelectViewModel.Deck);
			_totalPowerDataModelAfter = new TotalPowerDataModel(eventId);
			_detailDialogTotalPowerDataModelBefore = EventUtility.CreateCurrentEventTotalPowerDataModel(EventUtility.TotalPowerLimitApplyStartType.StandbyScreenDisplayStart);
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel2 = dataShip;
			_detailDialogTotalPowerDataModelBefore.UpdateDeckData(deckEditCardSelectViewModel2.Deck);
			_detailDialogTotalPowerDataModelAfter = EventUtility.CreateCurrentEventTotalPowerDataModel(EventUtility.TotalPowerLimitApplyStartType.StandbyScreenDisplayStart);
		}

		private void CreateCellData()
		{
			UserCardList userCardList = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel = dataShip;
			UserCard[] array = userCardList.userCards;
			if (deckEditCardSelectViewModel.IsChallengeLive)
			{
				array = array.Where((UserCard x) =>
				{
					MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(x.cardId);
					IDeckEditCardSelectViewModel deckEditCardSelectViewModel4 = dataShip;
					return masterCard.characterId == deckEditCardSelectViewModel4.ChallengeLiveCharacterId;
				}).ToArray();
			}
			MasterEvent displayableMasterEvent = EventUtility.GetDisplayableMasterEvent();
			CardDeckCutOutViewDataBase data = dataShip.Data;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel2 = dataShip;
			int memberIndex = data.MemberIndex;
			global::System.Collections.Generic.List<global::Sekai.MasterCard> masterCardsFromUserDeckAllowNull = DeckUtility.GetMasterCardsFromUserDeckAllowNull(deckEditCardSelectViewModel2.Deck?.GetConvertedUserDeck());
			cellDatas = new CardList.CellData[array.Length];
			CardList.CellData[] array2 = cellDatas;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= array2.Length)
				{
					return;
				}
				CardList.CellData cellData = new CardList.CellData(array[(nint)num2]);
				if (cellData != null)
				{
					object obj = cellData;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				array2[(nint)num2] = cellData;
				if (dataShip.Deck != null && dataShip.Data.IsNot6thMember)
				{
					masterCardsFromUserDeckAllowNull[memberIndex] = cellDatas[(nint)num2].ViewData.MasterCard;
				}
				DeckView.DeckData deck = dataShip.Deck;
				bool eventCardBonusLimit = EventUtility.IsDeckEventBonusOverMemberCountLimit(deckId: (deck != null) ? (deck.DeckIndex + 1) : 0, masterEvent: displayableMasterEvent, masterCards: masterCardsFromUserDeckAllowNull, cardId: array[(nint)num2].cardId);
				CardList.CellData cellData2 = cellDatas[(nint)num2];
				IDeckEditCardSelectViewModel deckEditCardSelectViewModel3 = dataShip;
				cellData2.ViewData.SetEventBonus(deckEditCardSelectViewModel3.Data.MemberIndex == 0, eventCardBonusLimit);
				array2 = cellDatas;
				num2 = (uint)(num + 1);
				num++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private void InitializeData(MasterEvent masterEvent)
		{
			CardDeckCutOutViewDataBase data = dataShip.Data;
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel = dataShip;
			int memberIndex = data.MemberIndex;
			global::System.Collections.Generic.List<global::Sekai.MasterCard> masterCardsFromUserDeckAllowNull = DeckUtility.GetMasterCardsFromUserDeckAllowNull(deckEditCardSelectViewModel.Deck?.GetConvertedUserDeck());
			CardList.CellData[] array = cellDatas;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= array.Length)
				{
					return;
				}
				CardList.CellData cellData = array[(nint)num2];
				global::Sekai.UI.CardListCell.ViewData cellData2 = GetCellData(cellData.ViewData);
				CardList.CellData[] array2 = cellDatas;
				CardList.CellData cellData3 = new CardList.CellData(cellData2, cellData.EpisodeReadState, cellData.RarityFilterType, cellData.SkillFilterTypes, cellData.CreatedAtDate, cellData.IsSkipped);
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (cellData3 != null)
				{
					object obj = cellData3;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				array2[(nint)num2] = cellData3;
				if (dataShip.Deck != null && dataShip.Data.IsNot6thMember)
				{
					masterCardsFromUserDeckAllowNull[memberIndex] = cellDatas[(nint)num2].ViewData.MasterCard;
				}
				DeckView.DeckData deck = dataShip.Deck;
				bool eventCardBonusLimit = EventUtility.IsDeckEventBonusOverMemberCountLimit(deckId: (deck != null) ? (deck.DeckIndex + 1) : 0, masterEvent: masterEvent, masterCards: masterCardsFromUserDeckAllowNull, cardId: cellData.ViewData.CardId);
				CardList.CellData cellData4 = cellDatas[(nint)num2];
				IDeckEditCardSelectViewModel deckEditCardSelectViewModel2 = dataShip;
				cellData4.ViewData.SetEventBonus(deckEditCardSelectViewModel2.Data.MemberIndex == 0, eventCardBonusLimit);
				array = cellDatas;
				num2 = (uint)(num + 1);
				num++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private global::Sekai.UI.CardListCell.ViewData GetCellData(CardThumbnailViewDataBase dummyViewData)
		{
			global::Sekai.UI.CardListCell.ViewData viewData = new global::Sekai.UI.CardListCell.ViewData(dummyViewData, dataShip.GetEditType(dummyViewData.CardId), isSelect: false);
			viewData.IsNotShowLeaderLabel = dataShip.IsMusicVideoOnlyDeck;
			return viewData;
		}

		private void OnChangeSortOrderBy(SortOrderBy sortOrderBy)
		{
			dataShip.SettingDataConfig.SetSortOrderBy(sortOrderBy);
		}

		private void OnFilterOK(global::Sekai.UI.CardListFilterSortSettingData settingData)
		{
			OnFilterOK(settingData.FilterUnit, settingData.FilterAttribute, settingData.FilterEpisode, settingData.FilterAnotherCutIn, settingData.UnCheckedFilterRarityTypes, settingData.UnCheckedFilterSkillTypes, settingData.SortKey, settingData.UnCheckedCharacterIds);
		}

		private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, int[] unCheckedCharacterIds)
		{
			dataShip.SettingDataConfig.FilterUnit = unit;
			dataShip.SettingDataConfig.FilterAttribute = attribute;
			dataShip.SettingDataConfig.FilterEpisode = episode;
			dataShip.SettingDataConfig.FilterAnotherCutIn = anotherCutIn;
			dataShip.SettingDataConfig.UnCheckedFilterRarityTypes = rarities;
			dataShip.SettingDataConfig.unCheckedFilterSkillTypes = skills;
			dataShip.SettingDataConfig.SortKey = key;
			dataShip.SettingDataConfig.UnCheckedCharacterIds = unCheckedCharacterIds;
			dataShip.SortFilterConfig.Save();
			cardList.UpdateDialogSetting(unit, attribute, episode, anotherCutIn, rarities, skills, key, unCheckedCharacterIds);
			dataShip.SortFilterConfig.Load();
		}

		private void OnClickCell(CardThumbnailViewDataBase data)
		{
			if (data != null)
			{
				if (!(data is global::Sekai.UI.CardListCell.ViewData))
				{
					global::CP.LogUtility.LogError("Not DeckEditCardSelectCardListCell.VeiwData");
				}
				else
				{
					global::Sekai.UI.CardListCell.ViewData viewData = data as global::Sekai.UI.CardListCell.ViewData;
					global::Sekai.UI.CardListCell.ViewData viewData2 = selectViewData;
					if (viewData2 != null)
					{
						viewData2.IsSelect = false;
					}
					bool flag = data is global::Sekai.UI.CardListCell.ViewData;
					global::Sekai.UI.CardListCell.ViewData viewData3;
					if (!flag)
					{
						viewData3 = null;
					}
					else
					{
						global::Sekai.UI.CardListCell.ViewData viewData4 = data as global::Sekai.UI.CardListCell.ViewData;
						viewData3 = ((!flag) ? null : viewData);
					}
					selectViewData = viewData3;
					if (data is global::Sekai.UI.CardListCell.ViewData)
					{
						global::Sekai.UI.CardListCell.ViewData viewData5 = data as global::Sekai.UI.CardListCell.ViewData;
					}
					selectViewData.IsSelect = true;
					cardList.UpdateListView();
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Not DeckEditCardSelectCardListCell.VeiwData");
			}
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = cardDataAfter;
			cardDataAfter = new CardDeckCutOutViewDataBase(data.UserCard, cardDeckCutOutViewDataBase.DeckIndex, cardDeckCutOutViewDataBase.MemberIndex);
			global::CP.SystemUtility.SafeCallback(dataShip.OnClickCell, cardDataAfter);
			UpdateView(initialize: false);
		}

		public void RestoreSelectedCardView()
		{
			global::Sekai.UI.CardListCell.ViewData viewData = selectViewData;
			if (viewData == null)
			{
				return;
			}
			CardList.CellData[] array = cellDatas;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if (num == num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CardThumbnailViewDataBase viewData2 = array[(nint)num3].ViewData;
				if (viewData2 != null && viewData2 is global::Sekai.UI.CardListCell.ViewData)
				{
					global::Sekai.UI.CardListCell.ViewData viewData3 = viewData2 as global::Sekai.UI.CardListCell.ViewData;
					if (viewData3.CardId == viewData.CardId)
					{
						viewData3.IsSelect = true;
						selectViewData = viewData3;
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = cardDataAfter;
						cardDataAfter = new CardDeckCutOutViewDataBase(deckIndex: cardDeckCutOutViewDataBase.DeckIndex, memberIndex: cardDeckCutOutViewDataBase.MemberIndex, userCard: viewData3.UserCard);
						UpdateView(initialize: false);
						break;
					}
				}
				if (num == num2 + 1)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		private void OnLongPressCell(CardThumbnailViewDataBase data)
		{
			cardList.BackupScrollPosition();
		}

		private void UpdateDeckTotalChanged()
		{
			IDeckEditCardSelectViewModel deckEditCardSelectViewModel = dataShip;
			if (deckEditCardSelectViewModel != null && deckEditCardSelectViewModel is SupportDeckEditCardSelectViewModel)
			{
				SupportDeckEditCardSelectViewModel supportDeckEditCardSelectViewModel = deckEditCardSelectViewModel as SupportDeckEditCardSelectViewModel;
				_mainDeckEditCardSelectView.gameObject.SetActive(value: false);
				_supportDeckEditCardSelectView.Setup(currentData: cardDataBefore, changedData: cardDataAfter, supportDeckData: supportDeckEditCardSelectViewModel.SupportDeckData, masterEvent: supportDeckEditCardSelectViewModel.MasterEvent);
				_supportDeckEditCardSelectView.Show();
			}
			else
			{
				_supportDeckEditCardSelectView.Hide();
				_mainDeckEditCardSelectView.gameObject.SetActive(!dataShip.IsMusicVideoOnlyDeck);
				UpdateTotalPowerChanger();
			}
		}

		private void UpdateTotalPowerChanger()
		{
			int totalPowerIncludeBuff = dataShip.Deck.GetTotalPowerIncludeBuff();
			afterDeckData = new DeckView.DeckData(dataShip.Deck);
			if (dataShip.Deck.ContainsCard(cardDataAfter.CardId))
			{
				int num = ((_isChangeFromMvDeck || _isChangeToMvDeck) ? dataShip.Deck.GetTotalPowerIncludeBuff(_mvCardId) : totalPowerIncludeBuff);
				UpdateAfterTotalPower(num);
				totalPowerChanger.SetUpChangeAfterColorFormat(totalPowerIncludeBuff, num, activeEmptyFormat: true);
				return;
			}
			int totalPowerIncludeBuff2;
			UIPartsNumberChanger uIPartsNumberChanger;
			bool isEmptyAfter;
			if (!dataShip.IsChallengeLive)
			{
				CardDeckCutOutViewDataBase sameCharacterMember = dataShip.Deck.GetSameCharacterMember(cardDataAfter);
				if (sameCharacterMember != null)
				{
					afterDeckData.RemoveCharacter(sameCharacterMember, isUpdate: false);
					afterDeckData.Add(cardDataAfter, isUpdate: false);
					afterDeckData.RefreshMemberInfo();
					int mvCardId = (_isChangeFromMvDeck ? _mvCardId : ((!_isChangeToMvDeck) ? ((sameCharacterMember.MemberIndex == 5) ? _mvCardId : 0) : _mvCardId));
					totalPowerIncludeBuff2 = afterDeckData.GetTotalPowerIncludeBuff(mvCardId);
					UpdateAfterTotalPower(totalPowerIncludeBuff2);
					uIPartsNumberChanger = totalPowerChanger;
					isEmptyAfter = false;
					goto IL_0433;
				}
			}
			bool isChallengeLive = dataShip.IsChallengeLive;
			DeckView.DeckData deckData = afterDeckData;
			CardDeckCutOutViewDataBase data = cardDataBefore;
			if (isChallengeLive)
			{
				deckData.RemoveCard(data, isUpdate: false);
			}
			else
			{
				deckData.RemoveCharacter(data, isUpdate: false);
			}
			afterDeckData.Add(cardDataAfter, isUpdate: false);
			afterDeckData.RefreshMemberInfo();
			totalPowerIncludeBuff2 = afterDeckData.GetTotalPowerIncludeBuff();
			UpdateAfterTotalPower(totalPowerIncludeBuff2);
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = cardDataAfter;
			uIPartsNumberChanger = totalPowerChanger;
			isEmptyAfter = !cardDeckCutOutViewDataBase.ExistsCard();
			IL_0433:
			uIPartsNumberChanger.SetUpChangeAfterColorFormat(totalPowerIncludeBuff, totalPowerIncludeBuff2, activeEmptyFormat: true, isEmptyBefore: false, isEmptyAfter);
			DeckView.DeckData deckData2 = afterDeckData;
			cardDataAfter.DeckInfo = deckData2.GetMembersInfo();
		}

		private void UpdateAfterTotalPower(int afterTotalPower)
		{
			_totalPowerDataModelAfter.UpdateTotalPower(afterTotalPower);
			DeckTotalPowerView.ViewData viewData = ((!cardDataAfter.ExistsCard()) ? new DeckTotalPowerView.ViewData(isTotalPowerLimited: false, WordingManager.Get("WORD_CARD_SELECT_DIALOG_CARD_EMPTY")) : _totalPowerDataModelAfter.CreateTotalPowerViewData());
			_totalPowerInfoViewAfter.Setup(viewData);
		}

		private void UpdateView(bool initialize = true)
		{
			SetAfterData(initialize);
			UpdateDeckTotalChanged();
			UpdateDecideButton();
			UpdateResetButton();
		}

		private void UpdateButton()
		{
			UpdateDecideButton();
			UpdateResetButton();
		}

		private void UpdateDecideButton()
		{
			bool flag = cardDataAfter.ExistsCard();
			if (flag != decideButton.enabled)
			{
				decideButton.enabled = flag;
			}
		}

		private void UpdateResetButton()
		{
			global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onResetCallback = dataShip.OnResetCallback;
			global::Sekai.UI.CustomButton customButton = resetButton;
			if (onResetCallback != null)
			{
				customButton.SetActive(isActive: true);
				bool flag;
				global::Sekai.UI.CustomButton customButton2;
				if (dataShip.EnabledResetButton)
				{
					flag = dataShip.ExistsCard;
					if (flag == resetButton.enabled)
					{
						return;
					}
					customButton2 = resetButton;
				}
				else
				{
					customButton2 = resetButton;
					flag = false;
				}
				customButton2.enabled = flag;
			}
			else
			{
				customButton.SetActive(isActive: false);
			}
		}

		private void OnClickTotalPowerInfo()
		{
			TotalPowerChangeDetailDialog totalPowerChangeDetailDialog = ScreenManager.Instance.Show1ButtonDialog<TotalPowerChangeDetailDialog>(DialogType.TotalPowerChangeDetailDialog, string.Empty, "WORD_CLOSE", null);
			int totalPower = dataShip.Deck.GetTotalPower();
			int areaItemPower = dataShip.Deck.GetAreaItemPower();
			int characterRankBonusPower = dataShip.Deck.GetCharacterRankBonusPower();
			
			int fixtureBonusPower = dataShip.Deck.GetFixtureBonusPower();
			int gateBonusPower = dataShip.Deck.GetGateBonusPower();
			
			bool flag = dataShip.Deck.ContainsCard(cardDataAfter.CardId);
			TotalPowerChangeDetailDialog.TotalPowerData dataAfter;
			if (flag)
			{
				if (_isChangeFromMvDeck || _isChangeToMvDeck)
				{
					totalPower = dataShip.Deck.GetTotalPower(_mvCardId);
				}
				if (_isChangeFromMvDeck || _isChangeToMvDeck)
				{
					areaItemPower = dataShip.Deck.GetAreaItemPower(_mvCardId);
				}
				if (_isChangeFromMvDeck || _isChangeToMvDeck)
				{
					characterRankBonusPower = dataShip.Deck.GetCharacterRankBonusPower(_mvCardId);
				}
				if (_isChangeFromMvDeck || _isChangeToMvDeck)
				{
					fixtureBonusPower = dataShip.Deck.GetFixtureBonusPower(_mvCardId);
				}
				if (_isChangeFromMvDeck || _isChangeToMvDeck)
				{
					gateBonusPower = dataShip.Deck.GetGateBonusPower(_mvCardId);
				}
				
			}
			else
			{
				CardDeckCutOutViewDataBase sameCharacterMember = dataShip.Deck.GetSameCharacterMember(cardDataAfter);
				int totalPower2;
				int areaItemPower2;
				int characterRankBonusPower2;
				int fixtureBonusPower2;
				int gateBonusPower2;
				TotalPowerDataModel detailDialogTotalPowerDataModelAfter;
				bool isEmpty;
				if (!dataShip.IsChallengeLive && sameCharacterMember != null)
				{
					int mvCardId = (_isChangeFromMvDeck ? _mvCardId : ((!_isChangeToMvDeck) ? ((sameCharacterMember.MemberIndex == 5) ? _mvCardId : 0) : _mvCardId));
					totalPower2 = afterDeckData.GetTotalPower(mvCardId);
					areaItemPower2 = afterDeckData.GetAreaItemPower(mvCardId);
					characterRankBonusPower2 = afterDeckData.GetCharacterRankBonusPower(mvCardId);
					fixtureBonusPower2 = afterDeckData.GetFixtureBonusPower(mvCardId);
					gateBonusPower2 = afterDeckData.GetGateBonusPower(mvCardId);
					detailDialogTotalPowerDataModelAfter = _detailDialogTotalPowerDataModelAfter;
					isEmpty = false;
				}
				else
				{
					totalPower2 = afterDeckData.GetTotalPower();
					areaItemPower2 = afterDeckData.GetAreaItemPower();
					characterRankBonusPower2 = afterDeckData.GetCharacterRankBonusPower();
					fixtureBonusPower2 = afterDeckData.GetFixtureBonusPower();
					gateBonusPower2 = afterDeckData.GetGateBonusPower();
					bool flag2 = cardDataAfter.ExistsCard();
					detailDialogTotalPowerDataModelAfter = _detailDialogTotalPowerDataModelAfter;
					isEmpty = !flag2;
				}
				
				totalPowerChangeDetailDialog = ((!flag) ? totalPowerChangeDetailDialog : null);
			}
			
		}

		private void OnClickDecide()
		{
			DeckView.DeckData deckData = afterDeckData;
			cardDataAfter.DeckInfo = deckData?.GetMembersInfo();
			global::CP.SystemUtility.SafeCallback(dataShip.OnClickDecide, cardDataAfter);
		}

		private void Reset()
		{
			dataShip.Reset();
			Close();
		}

		public override void Close()
		{
			dataShip.SortFilterConfig.Save();
			base.Close();
		}
	}
}
