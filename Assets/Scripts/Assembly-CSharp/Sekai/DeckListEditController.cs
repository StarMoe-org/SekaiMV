using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Service;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeckListEditController : global::UnityEngine.MonoBehaviour
	{
		private enum StateEnum
		{
			Default,
			MemberSwap
		}

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox memberSwapCheckBox;

		[global::UnityEngine.SerializeField]
		private DeckListView deckListView;

		[global::UnityEngine.SerializeField]
		private SupportDeckEditView _supportDeckEditView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton autoEditButton;

		private StateEnum currentState;

		private DeckListView.DeckListData deckListData;

		private global::System.Collections.Generic.HashSet<global::Sekai.MasterCard> cacheLoadAssetBundleMasterCard;

		public global::System.Action OnEventSetDeck;

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnSelectedMemberDefault;

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnLongPressCard;

		public global::System.Action<global::Sekai.DeckView.DeckData, global::Sekai.CardDeckCutOutViewDataBase, int> OnSwapMember;

		private int? selectedMemberIndex;

		private global::System.Action<bool> _onSwitchMemberSwapCheckBox;

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnSelectedSupportMember;

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnLongPressSupportMember;

		private global::Sekai.Service.DeckEditDataService deckEditDataService;

		public global::System.Func<global::Sekai.PutUserDeckRequest, global::System.Action, global::Cysharp.Threading.Tasks.UniTask<bool>> OverridePutDeckAPI;

		private global::System.Collections.Generic.List<global::Sekai.UserDeckUpdate> _userDeckUpdates = new global::System.Collections.Generic.List<global::Sekai.UserDeckUpdate>();

		private UserMvDeckData _userMvDeckData;

		private bool _isMVOnlyDeck;

		public bool IsMemberSwapMode => currentState == StateEnum.MemberSwap;

		public DeckListView DeckListView => deckListView;

		public DeckListView.DeckListData DeckListData => deckListData;

		public DeckView.DeckData CurrentDeckData
		{
			get
			{
				DeckListView.DeckListData deckListData = this.deckListData;
				DeckListView deckListView = this.deckListView;
				return deckListData.DeckDatas[deckListView.CurrentDeckIndex];
			}
		}

		public SupportDeckData[] SupportDeckDataArray { get; private set; }

		public SupportDeckData CurrentChapterSupportDeckData
		{
			get
			{
				if (SupportDeckDataArray.IsNullOrEmpty())
				{
					return null;
				}
				
				
				
				return SupportDeckDataArray.First();
			}
		}

		public int CurrentSupportDeckIndex { get; private set; }

		public SupportDeckData CurrentSupportDeckData
		{
			get
			{
				SupportDeckData[] array = SupportDeckDataArray;
				if (array != null)
				{
					return array[CurrentSupportDeckIndex];
				}
				return null;
			}
		}

		public global::Sekai.Constants.DeckType ViewType { get; private set; }

		public void Initialize(bool isAvailableCostumeSelection, LivePlayMode? livePlayMode, TotalPowerDataModel totalPowerData, global::System.Action<int> onSelectDeck, bool isMVOnlyDeck = false)
		{
			_isMVOnlyDeck = isMVOnlyDeck;
			deckEditDataService = new global::Sekai.Service.DeckEditDataService();
			deckListView.Initialize(deckListData, livePlayMode, totalPowerData, onSelectDeck, isAvailableCostumeSelection, isMVOnlyDeck);
			if (_supportDeckEditView != null)
			{
				_supportDeckEditView.Hide();
			}
		}

		public void SetupView(global::Sekai.Constants.DeckType viewType, bool has6thMember = false)
		{
			ViewType = viewType;
			switch (viewType)
			{
			case global::Sekai.Constants.DeckType.MainDeck:
				deckListView.Show(has6thMember);
				if (_supportDeckEditView != null)
				{
					_supportDeckEditView.Hide();
				}
				break;
			case global::Sekai.Constants.DeckType.SupportDeck:
				deckListView.Hide();
				if (_supportDeckEditView != null)
				{
					_supportDeckEditView.Show();
					_supportDeckEditView.ResetListAnchorAll();
				}
				break;
			}
		}

		public void UpdateView()
		{
			deckListData.UpdateData();
			DeckListView deckListView = this.deckListView;
			deckListView.SetDeck(deckListView.CurrentDeckIndex);
		}

		public void Show(global::Sekai.Constants.DeckType viewType = global::Sekai.Constants.DeckType.MainDeck, bool has6thMember = false)
		{
			SetupView(viewType, has6thMember);
			OnEventSetDeck?.Invoke();
		}

		public void Hide()
		{
			deckListView.Hide();
			if (_supportDeckEditView != null)
			{
				_supportDeckEditView.Hide();
			}
		}

		public void CreateData(bool isOnlyMV = false)
		{
			this.deckListData = new DeckListView.DeckListData(isOnlyMV);
			global::System.Collections.Generic.HashSet<global::Sekai.MasterCard> hashSet = cacheLoadAssetBundleMasterCard;
			if (hashSet == null)
			{
				cacheLoadAssetBundleMasterCard = new global::System.Collections.Generic.HashSet<global::Sekai.MasterCard>();
				hashSet = cacheLoadAssetBundleMasterCard;
			}
			hashSet.Clear();
			DeckListView.DeckListData deckListData = this.deckListData;
			DeckView.DeckData[] deckDatas = deckListData.DeckDatas;
			int num = 0;
			long num2 = 0L;
			while (num < deckDatas.Length)
			{
				int num3 = 0;
				long num4 = 0L;
				while (true)
				{
					CardDeckCutOutViewDataBase[] memberDatas = deckDatas[(nint)num2].MemberDatas;
					if (num3 >= memberDatas.Length)
					{
						break;
					}
					AddCacheLoadAssetBundleMasterCard(memberDatas[(nint)num4].MasterCard);
					deckListData = this.deckListData;
					deckDatas = deckListData.DeckDatas;
					num4 = (uint)(num3 + 1);
					num3++;
				}
				deckDatas = deckListData.DeckDatas;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		public void CreateSupportDeckData()
		{
			MasterEvent displayableWorldBloomEvent = EventUtility.DisplayableWorldBloomEvent;
			
		}

		public void UpdateSupportDeckData()
		{
			SupportDeckData[] array = SupportDeckDataArray;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].UpdateMembers();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ResetSupportDeckData()
		{
			MasterEvent displayableWorldBloomEvent = EventUtility.DisplayableWorldBloomEvent;
			DeckListView.DeckListData deckListData = this.deckListData;
			int mainDeckLeaderCardId;
			if (deckListData != null)
			{
				DeckView.DeckData mainDeck = deckListData.MainDeck;
				if (mainDeck == null)
				{
					mainDeckLeaderCardId = DeckUtility.GetMainDeck().leader;
				}
				else
				{
					int leaderCardId = mainDeck.LeaderCardId;
					int? num = null;
					num = leaderCardId;
					mainDeckLeaderCardId = (num.HasValue ? num.GetValueOrDefault() : DeckUtility.GetMainDeck().leader);
				}
			}
			else
			{
				mainDeckLeaderCardId = DeckUtility.GetMainDeck().leader;
			}
			
		}

		public void ClearSupportDeckData()
		{
			SupportDeckDataArray = null;
		}

		public void SetupSupportDeckIndex(int supportDeckIndex)
		{
			CurrentSupportDeckIndex = supportDeckIndex;
		}

		public void UpdateSupportDeckView()
		{
			if (!(_supportDeckEditView == null) && !SupportDeckDataArray.IsNullOrEmpty())
			{
				_supportDeckEditView.UpdateView(SupportDeckDataArray);
			}
		}

		public void SetupSupportDeck(MasterEvent masterEvent, global::System.Action<int> onChangedDeck)
		{
			if (_supportDeckEditView == null)
			{
				return;
			}
			if (masterEvent.IsWorldBloomEvent())
			{
				SupportDeckEditView.ViewData viewData = new SupportDeckEditView.ViewData(masterEvent, SupportDeckDataArray, OnSelectedSupportMember, OnLongPressSupportMember, CurrentSupportDeckIndex, (int index) =>
				{
					CurrentSupportDeckIndex = index;
					onChangedDeck?.Invoke(index);
				});
				_supportDeckEditView.Initialize(viewData);
			}
			else
			{
				_supportDeckEditView.Hide();
			}
		}

		public void OnClickMVOnlyDeckEditCardSelectDecide(CardDeckCutOutViewDataBase data)
		{
			DeckView.DeckData deckData = deckListData.DeckDatas[data.DeckIndex];
			CardDeckCutOutViewDataBase[] memberDatas = deckData.MemberDatas;
			int num = memberDatas.Length;
			int num5;
			int num6;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterCard masterCard = data.MasterCard;
					if (masterCard != null)
					{
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = memberDatas[(nint)num2];
						MasterCard masterCard2 = cardDeckCutOutViewDataBase.MasterCard;
						if (masterCard2 != null && masterCard.id == masterCard2.id)
						{
							int memberIndex = data.MemberIndex;
							uint num4 = ((cardDeckCutOutViewDataBase.CardId == data.CardId) ? 1u : 0u) & 1u;
							num5 = ((memberIndex == num3) ? 1 : 0) & 1;
							num6 = (int)num4;
							break;
						}
					}
					if (num2 + 1L < num)
					{
						num2++;
						num3++;
						continue;
					}
					int memberIndex2 = data.MemberIndex;
					num5 = ((memberIndex2 == -1) ? 1 : 0) & 1;
					num6 = 0;
					break;
				}
			}
			else
			{
				int memberIndex2 = data.MemberIndex;
				num5 = ((memberIndex2 == -1) ? 1 : 0) & 1;
				num6 = 0;
			}
			if ((num6 & num5) == 0)
			{
				MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
				MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
				int memberIndex3 = data.MemberIndex;
				if ((uint)memberIndex3 >= (uint)mVOnlyDeckCostumeDatas.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MVOnlyDeckCharacterLocalData[] mVOnlyDeckCharacterDatas = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas;
				if ((uint)memberIndex3 >= (uint)mVOnlyDeckCharacterDatas.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MasterGameCharacter masterCharacter = data.MasterCharacter;
				MasterCard masterCard3 = data.MasterCard;
				MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = mVOnlyDeckCostumeDatas[memberIndex3];
				MVOnlyDeckCharacterLocalData mVOnlyDeckCharacterLocalData = mVOnlyDeckCharacterDatas[memberIndex3];
				UnitType mVOnlyDeckFixCostumeUnitType = mVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(masterCharacter, masterCard3);
				UnitType unitType = mVOnlyDeckCacheData.GetUnitType(data.MasterCharacter, data.MasterCard);
				if (data.MasterCharacter.id != mVOnlyDeckCharacterLocalData.characterId || unitType.ToString() != mVOnlyDeckCharacterLocalData.unit)
				{
					UserCharacterCostume3D characterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(data.MasterCharacter.id, mVOnlyDeckFixCostumeUnitType);
					mVOnlyDeckCostumeLocalData.bodyCostume3dId = characterCostume3D.bodyCostume3dId;
					int headCostume3dId = characterCostume3D.headCostume3dId;
					int hairCostume3dId = characterCostume3D.hairCostume3dId;
					mVOnlyDeckCostumeLocalData.headCostume3dId = headCostume3dId;
					mVOnlyDeckCostumeLocalData.hairCostume3dId = hairCostume3dId;
					mVOnlyDeckCostumeLocalData.SetUnitType(mVOnlyDeckFixCostumeUnitType);
					mVOnlyDeckCharacterLocalData.characterId = data.MasterCharacter.id;
					mVOnlyDeckCharacterLocalData.unit = unitType.ToString();
					mVOnlyDeckCharacterLocalData.cardId = data.CardId;
				}
				SwapMember(deckData, data, -1, isSameMemberIndex: false);
			}
		}

		public void SetCallback()
		{
			deckListView.OnEventSetDeck = () =>
			{
				OnEventSetDeck?.Invoke();
			};
			deckListView.OnClickCard = OnClickCard;
			deckListView.OnLongPressCard = OnLongPressCard;
			SetCallbackAutoEditButton();
			memberSwapCheckBox.OnCheckValueChanged = OnSwapModeChanged;
		}

		public void RegisterCallback(global::System.Action<bool> onSwitchMemberSwapCheckBox)
		{
			_onSwitchMemberSwapCheckBox = onSwitchMemberSwapCheckBox;
		}

		private void OnSwapModeChanged(bool onCheck)
		{
			currentState = (onCheck ? StateEnum.MemberSwap : StateEnum.Default);
			SetInteractive(!onCheck);
			deckListView.SetDeckSelectorCellButtonEnable(!onCheck);
			_onSwitchMemberSwapCheckBox?.Invoke(onCheck);
			if (!onCheck)
			{
				ResetState();
			}
		}

		private void SetCallbackAutoEditButton()
		{
			if (!(autoEditButton == null))
			{
				// SekaiMV: the recommended deck goes by power and event bonus, which mean nothing for watching MVs, and its
				// dialog is not part of this app: the button is off.
				autoEditButton.gameObject.SetActive(value: false);
				autoEditButton.onClick.RemoveAllListeners();
				autoEditButton.onClick.AddListener(OnClickAutoEdit);
			}
		}

		private void AddCacheLoadAssetBundleMasterCard(MasterCard masterCard)
		{
			if (masterCard != null && !cacheLoadAssetBundleMasterCard.Contains(masterCard))
			{
				cacheLoadAssetBundleMasterCard.Add(masterCard);
			}
		}

		public void DisposeCacheLoadAssetBundleMasterCard()
		{
			foreach (MasterCard item in cacheLoadAssetBundleMasterCard)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(AssetBundleNames.GetMemberCutOutName(item.assetbundleName));
			}
		}

		private void OnClickCard(CardDeckCutOutViewDataBase data)
		{
			switch (currentState)
			{
			case StateEnum.Default:
				OnSelectedMemberDefault?.Invoke(data);
				break;
			case StateEnum.MemberSwap:
				OnSelectedMemberSwap(data).Forget();
				break;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnSelectedMemberSwap(CardDeckCutOutViewDataBase data)
		{
			bool hasValue = ((int?)selectedMemberIndex).HasValue;
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = data;
			CardDeckCutOutViewDataBase source;
			int num;
			if (hasValue)
			{
				if (cardDeckCutOutViewDataBase.MemberIndex == selectedMemberIndex.Value)
				{
					selectedMemberIndex = null;
					data.IsSelected = false;
					this.deckListView.SetDeckView();
					return;
				}
				data.IsSelected = true;
				DeckListView deckListView = this.deckListView;
				deckListView.SetDeck(deckListView.CurrentDeckIndex);
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2 = data;
				source = this.deckListData.GetMemberData(cardDeckCutOutViewDataBase2.DeckIndex, selectedMemberIndex.Value);
				if (_isMVOnlyDeck)
				{
					MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
					MVOnlyDeckCharacterLocalData mVOnlyDeckCharacterLocalData = new MVOnlyDeckCharacterLocalData();
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase3 = data;
					MVOnlyDeckCharacterLocalData mVOnlyDeckCharacterLocalData2 = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas[cardDeckCutOutViewDataBase3.MemberIndex];
					mVOnlyDeckCharacterLocalData.characterId = mVOnlyDeckCharacterLocalData2.characterId;
					mVOnlyDeckCharacterLocalData.unit = mVOnlyDeckCharacterLocalData2.unit;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase4 = data;
					mVOnlyDeckCharacterLocalData.cardId = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas[cardDeckCutOutViewDataBase4.MemberIndex].cardId;
					mVOnlyDeckCharacterLocalData.memberIndex = selectedMemberIndex.Value;
					int value = selectedMemberIndex.Value;
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase5 = data;
					MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = new MVOnlyDeckCostumeLocalData(value, mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas[cardDeckCutOutViewDataBase5.MemberIndex].UnitType);
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase6 = data;
					MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
					int memberIndex = cardDeckCutOutViewDataBase6.MemberIndex;
					MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData2 = mVOnlyDeckCostumeDatas[memberIndex];
					mVOnlyDeckCostumeLocalData.bodyCostume3dId = mVOnlyDeckCostumeLocalData2.bodyCostume3dId;
					int headCostume3dId = mVOnlyDeckCostumeLocalData2.headCostume3dId;
					int hairCostume3dId = mVOnlyDeckCostumeLocalData2.hairCostume3dId;
					mVOnlyDeckCostumeLocalData.headCostume3dId = headCostume3dId;
					mVOnlyDeckCostumeLocalData.hairCostume3dId = hairCostume3dId;
					MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData3 = new MVOnlyDeckCostumeLocalData(memberIndex, mVOnlyDeckCostumeDatas[selectedMemberIndex.Value].UnitType);
					mVOnlyDeckCostumeLocalData3.bodyCostume3dId = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas[selectedMemberIndex.Value].bodyCostume3dId;
					mVOnlyDeckCostumeLocalData3.headCostume3dId = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas[selectedMemberIndex.Value].headCostume3dId;
					mVOnlyDeckCostumeLocalData3.hairCostume3dId = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas[selectedMemberIndex.Value].hairCostume3dId;
					object obj = mVOnlyDeckCostumeLocalData3;
					if (((!mVOnlyDeckCostumeDatas.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
					{
						mVOnlyDeckCostumeDatas[memberIndex] = mVOnlyDeckCostumeLocalData3;
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase7 = data;
						MVOnlyDeckCharacterLocalData[] mVOnlyDeckCharacterDatas = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas;
						int memberIndex2 = cardDeckCutOutViewDataBase7.MemberIndex;
						int value2 = selectedMemberIndex.Value;
						MVOnlyDeckCharacterLocalData mVOnlyDeckCharacterLocalData3 = new MVOnlyDeckCharacterLocalData();
						mVOnlyDeckCharacterLocalData3.memberIndex = value2;
						mVOnlyDeckCharacterLocalData3.characterId = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas[selectedMemberIndex.Value].characterId;
						mVOnlyDeckCharacterLocalData3.unit = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas[selectedMemberIndex.Value].unit;
						mVOnlyDeckCharacterLocalData3.cardId = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas[selectedMemberIndex.Value].cardId;
						mVOnlyDeckCharacterLocalData3.memberIndex = data.MemberIndex;
						object obj2 = mVOnlyDeckCharacterLocalData3;
						if (((!mVOnlyDeckCharacterDatas.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) != null)
						{
							mVOnlyDeckCharacterDatas[memberIndex2] = mVOnlyDeckCharacterLocalData3;
							MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas2 = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
							int value3 = selectedMemberIndex.Value;
							object obj3 = mVOnlyDeckCostumeLocalData;
							if (((!mVOnlyDeckCostumeDatas2.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) != null)
							{
								mVOnlyDeckCostumeDatas2[value3] = mVOnlyDeckCostumeLocalData;
								MVOnlyDeckCharacterLocalData[] mVOnlyDeckCharacterDatas2 = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas;
								int value4 = selectedMemberIndex.Value;
								object obj4 = mVOnlyDeckCharacterLocalData;
								if (((!mVOnlyDeckCharacterDatas2.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) != null)
								{
									mVOnlyDeckCharacterDatas2[value4] = mVOnlyDeckCharacterLocalData;
									goto IL_0aed;
								}
								throw new global::System.ArrayTypeMismatchException();
							}
							throw new global::System.ArrayTypeMismatchException();
						}
						throw new global::System.ArrayTypeMismatchException();
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase8 = data;
				if (cardDeckCutOutViewDataBase8.MemberIndex == 0 || source.MemberIndex == 0)
				{
					DeckListView.DeckListData deckListData = this.deckListData;
					if (cardDeckCutOutViewDataBase8.DeckIndex == deckListData.MainDeckIndex)
					{
						MasterGameCharacter masterCharacter = cardDeckCutOutViewDataBase8.MasterCharacter;
						MasterGameCharacter masterCharacter2 = source.MasterCharacter;
						num = ((masterCharacter.id != masterCharacter2.id) ? 1 : 0) & 1;
						
					}
				}
				num = 0;
				
			}
			selectedMemberIndex = cardDeckCutOutViewDataBase.MemberIndex;
			data.IsSelected = true;
			this.deckListView.SetDeckView();
			return;
			IL_0aed:
			HandleDeckMemberSwap(shouldSwap: true, data, source).Forget();
			return;
			
			if (SupportDeckDataArray[CurrentSupportDeckIndex].IsEmptyDeck())
			{
				HandleDeckMemberSwap(shouldSwap: true, data, source).Forget();
				ResetSupportDeckData();
				UpdateSupportDeckView();
				return;
			}
			DeckUtility.ShowConfirmChangeLeaderDialog(() =>
			{
				HandleDeckMemberSwap(shouldSwap: true, data, source).Forget();
				ResetSupportDeckData();
				UpdateSupportDeckView();
			}, () =>
			{
				HandleDeckMemberSwap(shouldSwap: false, data, source).Forget();
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask HandleDeckMemberSwap(bool shouldSwap, CardDeckCutOutViewDataBase targetMember, CardDeckCutOutViewDataBase sourceMember)
		{
			if (shouldSwap)
			{
				int deckIndex = targetMember.DeckIndex;
				this.deckListData.SwapMember(deckIndex, selectedMemberIndex.Value, targetMember.MemberIndex);
				MasterEvent displayableWorldBloomEvent = EventUtility.DisplayableWorldBloomEvent;
				DeckCardOrderLocalSettings deckCardOrderLocalSettings = DeckCardOrderLocalSettings.LoadFromStorage();
				DeckListView.DeckListData deckListData = this.deckListData;
				DeckListView deckListView = this.deckListView;
				DeckView.DeckData deckData = deckListData.DeckDatas[deckListView.CurrentDeckIndex];
				deckCardOrderLocalSettings.SetDeckCardOrderFromMemberData(deckData.UserDeck?.deckId ?? 0, eventId: displayableWorldBloomEvent?.id ?? 0, memberData: deckData.MemberDatas);
			}
			selectedMemberIndex = null;
			ScreenManager.Instance.DisableTapScreen(this);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(100);
			ScreenManager.Instance.EnableTapScreen(this);
			sourceMember.IsSelected = false;
			targetMember.IsSelected = false;
			DeckListView deckListView2 = this.deckListView;
			deckListView2.SetDeck(deckListView2.CurrentDeckIndex);
		}

		public void OnClickDeckEditCardSelectCell(CardDeckCutOutViewDataBase data)
		{
			AddCacheLoadAssetBundleMasterCard(data.MasterCard);
		}

		public bool IsValidDeckEditCardSelect(CardDeckCutOutViewDataBase data)
		{
			DeckListView.DeckListData deckListData = this.deckListData;
			if (data.DeckIndex == deckListData.MainDeckIndex)
			{
				if (data.MemberIndex == 5)
				{
					return true;
				}
				global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
				bool flag = hashSet.Add(data.CardId);
				return !ContainsCardIdInSupportDeck(hashSet);
			}
			return true;
		}

		public bool IsMainDeckLeaderChange(CardDeckCutOutViewDataBase data)
		{
			DeckListView.DeckListData deckListData = this.deckListData;
			if (data.DeckIndex == deckListData.MainDeckIndex)
			{
				if (data.MemberIndex == 5)
				{
					return false;
				}
				if (CurrentDeckData.MemberDatas.Length == 0)
				{
					return false;
				}
				if (!CurrentDeckData.MemberDatas[0].ExistsCard())
				{
					return false;
				}
				CardDeckCutOutViewDataBase[] memberDatas = CurrentDeckData.MemberDatas;
				int memberIndex = data.MemberIndex;
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = memberDatas[0];
				if (memberIndex == 0)
				{
					MasterGameCharacter masterCharacter = cardDeckCutOutViewDataBase.MasterCharacter;
					MasterGameCharacter masterCharacter2 = data.MasterCharacter;
					if (masterCharacter.id != masterCharacter2.id)
					{
						return true;
					}
				}
				MasterGameCharacter masterCharacter3 = cardDeckCutOutViewDataBase.MasterCharacter;
				MasterGameCharacter masterCharacter4 = data.MasterCharacter;
				int id = masterCharacter3.id;
				int id2 = masterCharacter4.id;
				return memberIndex != 0 && id == id2;
			}
			return false;
		}

		public bool IsDifferentLeader()
		{
			if (CurrentDeckData.MemberDatas.Length != 0)
			{
				MasterGameCharacter masterCharacter = CurrentDeckData.MemberDatas[0].MasterCharacter;
				DeckListView.DeckListData deckListData = this.deckListData;
				return masterCharacter.id != deckListData.MainDeck.MemberDatas[0].MasterCharacter.id;
			}
			return false;
		}

		public bool IsValidCurrentDeck()
		{
			return !ContainsCardIdInSupportDeck((from x in CurrentDeckData.MemberDatas
				where x.IsNot6thMember
				select x.CardId).ToHashSet());
		}

		public bool ContainsCardIdInSupportDeck(global::System.Collections.Generic.HashSet<int> cardIds)
		{
			if (SupportDeckDataArray.IsNullOrEmpty())
			{
				return false;
			}
			return SupportDeckDataArray.SelectMany((SupportDeckData x) => x.MemberDatas).Any((CardDeckCutOutViewDataBase x) => cardIds.Contains(x.CardId));
		}

		public void OnClickDeckEditCardSelectDecide(CardDeckCutOutViewDataBase data)
		{
			DeckView.DeckData deckData = deckListData.DeckDatas[data.DeckIndex];
			CardDeckCutOutViewDataBase[] memberDatas = deckData.MemberDatas;
			int num = memberDatas.Length;
			int num5;
			bool isSameMemberIndex;
			int num10;
			int num11;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterGameCharacter masterCharacter = data.MasterCharacter;
					int memberIndex;
					if (masterCharacter != null)
					{
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = memberDatas[(nint)num2];
						MasterGameCharacter masterCharacter2 = cardDeckCutOutViewDataBase.MasterCharacter;
						if (masterCharacter2 != null && masterCharacter.id == masterCharacter2.id)
						{
							int cardId = data.CardId;
							int cardId2 = cardDeckCutOutViewDataBase.CardId;
							CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2;
							bool flag2;
							bool flag3;
							if (num > 0)
							{
								int num4 = num3;
								bool flag = cardId == cardId2;
								num5 = num3;
								cardDeckCutOutViewDataBase2 = cardDeckCutOutViewDataBase;
								flag2 = false;
								flag3 = flag;
								int num6 = num4;
								long num7 = 0L;
								int num8 = 0;
								while (true)
								{
									if ((uint)num8 >= (uint)num)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase3 = memberDatas[(nint)num7];
									MasterGameCharacter masterCharacter3 = cardDeckCutOutViewDataBase3.MasterCharacter;
									if (masterCharacter3 != null)
									{
										MasterGameCharacter masterCharacter4 = data.MasterCharacter;
										if (masterCharacter4 == null)
										{
											throw new global::System.NullReferenceException();
										}
										if (num6 != 0 && masterCharacter4.id == masterCharacter3.id)
										{
											global::CP.LogUtility.LogError("デッキ内に同一キャラクターIDのカードが複数枚ある. characterId.{0} cardId1.{1} deckIndex1.{2} cardId2.{3} deckIndex.{4}", data.MasterCharacter.id, cardDeckCutOutViewDataBase.CardId, num3, cardDeckCutOutViewDataBase3.CardId, num8);
											cardId = data.CardId;
											if (cardId == cardDeckCutOutViewDataBase3.CardId)
											{
												flag3 = true;
												flag2 = true;
												cardDeckCutOutViewDataBase2 = cardDeckCutOutViewDataBase3;
												num5 = num8;
											}
											else
											{
												flag2 = true;
											}
										}
									}
									memberDatas = deckData.MemberDatas;
									num = memberDatas.Length;
									if (num8 + 1 >= num)
									{
										break;
									}
									num7 = (uint)(num8 + 1);
									num8++;
									num6 += -1;
								}
							}
							else
							{
								bool flag4 = cardId == cardId2;
								num5 = num3;
								cardDeckCutOutViewDataBase2 = cardDeckCutOutViewDataBase;
								flag2 = false;
								flag3 = flag4;
							}
							if (!flag3 && flag2)
							{
								memberIndex = data.MemberIndex;
								uint num9 = ((memberIndex == -1) ? 1u : 0u) & 1u;
								isSameMemberIndex = memberIndex == -1;
								num5 = -1;
								num10 = (int)num9;
								num11 = 0;
								break;
							}
							int memberIndex2 = data.MemberIndex;
							if (cardDeckCutOutViewDataBase2 != null)
							{
								uint num12 = ((cardDeckCutOutViewDataBase2.CardId == cardId) ? 1u : 0u) & 1u;
								uint num13 = ((num5 == memberIndex2) ? 1u : 0u) & 1u;
								isSameMemberIndex = num5 == memberIndex2;
								num10 = (int)num13;
								num11 = (int)num12;
							}
							else
							{
								uint num14 = ((num5 == memberIndex2) ? 1u : 0u) & 1u;
								isSameMemberIndex = num5 == memberIndex2;
								num10 = (int)num14;
								num11 = 0;
							}
							break;
						}
					}
					if (num2 + 1L < num)
					{
						num2++;
						num3++;
						continue;
					}
					memberIndex = data.MemberIndex;
					uint num15 = ((memberIndex == -1) ? 1u : 0u) & 1u;
					isSameMemberIndex = memberIndex == -1;
					num5 = -1;
					num10 = (int)num15;
					num11 = 0;
					break;
				}
			}
			else
			{
				int memberIndex = data.MemberIndex;
				uint num16 = ((memberIndex == -1) ? 1u : 0u) & 1u;
				isSameMemberIndex = memberIndex == -1;
				num5 = -1;
				num10 = (int)num16;
				num11 = 0;
			}
			if ((num11 & num10) == 0)
			{
				DeckCardOrderLocalSettings deckCardOrderLocalSettings = DeckCardOrderLocalSettings.LoadFromStorage();
				SwapMember(deckData, data, num5, isSameMemberIndex);
				int deckIndex = deckData.DeckIndex;
				deckCardOrderLocalSettings.SetDeckCardOrderFromMemberData(eventId: EventUtility.DisplayableWorldBloomEvent?.id ?? 0, deckId: deckIndex + 1, memberData: deckData.MemberDatas);
			}
		}

		private void SwapMember(DeckView.DeckData deckData, CardDeckCutOutViewDataBase data, int editMemberIndex, bool isSameMemberIndex)
		{
			CardDeckCutOutViewDataBase[] memberDatas = deckData.MemberDatas;
			if (memberDatas == null)
			{
				throw new global::System.NullReferenceException();
			}
			int memberIndex = data.MemberIndex;
			if (editMemberIndex == -1 || isSameMemberIndex)
			{
				if (((!memberDatas.GetType().GetElementType().IsInstanceOfType(data)) ? null : data) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				memberDatas[memberIndex] = data;
			}
			else
			{
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = memberDatas[memberIndex];
				cardDeckCutOutViewDataBase.MemberIndex = editMemberIndex & 0xFF;
				int memberIndex2 = data.MemberIndex;
				if (((!memberDatas.GetType().GetElementType().IsInstanceOfType(data)) ? null : data) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				memberDatas[memberIndex2] = data;
				CardDeckCutOutViewDataBase[] memberDatas2 = deckData.MemberDatas;
				object obj = cardDeckCutOutViewDataBase;
				if (((!memberDatas2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				memberDatas2[editMemberIndex] = cardDeckCutOutViewDataBase;
				OnSwapMember?.Invoke(deckData, data, editMemberIndex);
			}
			DeckListView deckListView = this.deckListView;
			deckListView.SetDeck(deckListView.CurrentDeckIndex);
		}

		public void OnSelectSupportDeckEditCard(CardDeckCutOutViewDataBase data)
		{
			SupportDeckDataArray[data.DeckIndex].SetMember(data);
			UpdateSupportDeck();
		}

		public void UpdateSupportDeck()
		{
			RemoveSupportDeckMemberIfNeeded(deckListData.MainDeck);
			UpdateSupportDeckView();
			OnEventSetDeck?.Invoke();
		}

		public void RemoveSupportDeckMemberIfNeeded(DeckView.DeckData deckData)
		{
			if (SupportDeckDataArray.IsNullOrEmpty())
			{
				return;
			}
			SupportDeckData[] array = SupportDeckDataArray;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CardDeckCutOutViewDataBase[] memberDatas = deckData.MemberDatas;
				if (memberDatas.Length >= 1)
				{
					SupportDeckData supportDeckData = array[(nint)num2];
					long num4 = 0L;
					int num5 = 0;
					while (true)
					{
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = memberDatas[(nint)num4];
						if (cardDeckCutOutViewDataBase.MemberIndex != 5)
						{
							supportDeckData.RemoveCardIfContains(cardDeckCutOutViewDataBase.CardId);
						}
						if (num5 + 1 >= memberDatas.Length)
						{
							break;
						}
						num4 = (uint)(num5 + 1);
						num5++;
					}
				}
				int num6 = array.Length;
				if (num2 + 1L >= num6)
				{
					break;
				}
				num2++;
				num3 = (uint)num6;
			}
		}

		public void SetInteractive(bool interactive)
		{
			deckListView.SetInteractive(interactive, DeckUtility.GetMainDeckId());
			SetEnabledAutoEditButton(interactive);
		}

		private void SetEnabledAutoEditButton(bool enabled)
		{
			if (!(autoEditButton == null))
			{
				autoEditButton.enabled = enabled;
			}
		}

		public void ChangeDeckNext()
		{
			deckListView.ChangeDeck(1);
		}

		public void ChangeDeckBack()
		{
			deckListView.ChangeDeck(-1);
		}

		public void MovePrevSupportDeck()
		{
			_supportDeckEditView.MovePrevDeck();
		}

		public void MoveNextSupportDeck()
		{
			_supportDeckEditView.MoveNextDeck();
		}

		public void ResetSupportDeckListAnchorAll()
		{
			_supportDeckEditView.ResetListAnchorAll();
		}

		private void OnClickAutoEdit()
		{
			switch (ViewType)
			{
			case global::Sekai.Constants.DeckType.MainDeck:
				AutoEditMainDeck();
				break;
			case global::Sekai.Constants.DeckType.SupportDeck:
				ShowSupportDeckRecommendedOrganizationDialog();
				break;
			}
		}

		private void AutoEditMainDeck()
		{
			MasterEvent displayableWorldBloomEvent = EventUtility.DisplayableWorldBloomEvent;
			ScreenManager instance = ScreenManager.Instance;
			if (displayableWorldBloomEvent != null)
			{
				
			}
			else
			{
				instance.Show2ButtonDialog<RecommendedDeckOrganizationDialog>(DialogType.RecommendedDeckOrganizationDialog, null, null).Setup(CurrentDeckData.LeaderCardId, OnCardRecommendedCallBack);
			}
		}

		private void ShowSupportDeckRecommendedOrganizationDialog()
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "MSG_RECOMMEND_SUPPORT_DECK", "WORD_OK", "WORD_CANCEL", OrganizeSupportDeckRecommend, null);
		}

		private void OrganizeSupportDeckRecommend()
		{
			SupportDeckData[] array = SupportDeckDataArray;
			if (array == null)
			{
				return;
			}
			SupportDeckData supportDeckData = array[CurrentSupportDeckIndex];
			if (supportDeckData != null)
			{
				
				supportDeckData.ResetDeckDataAll();
				
				_supportDeckEditView.ResetListAnchorAll();
				UpdateSupportDeck();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteEditAPI(bool checkChangedMainDeck = true)
		{
			bool result;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList != null && global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks != null)
			{
				global::System.Collections.Generic.List<int> list = deckListData.DeckDatas.Select((DeckView.DeckData deckData3) => deckData3.DeckIndex).ToList();
				if (list.Remove(deckListData.MainDeckIndex))
				{
					list.Insert(0, deckListData.MainDeckIndex);
				}
				global::System.Collections.Generic.List<global::Sekai.UserDeckUpdate> userDeckUpdates = _userDeckUpdates;
				_ = userDeckUpdates.Count;
				userDeckUpdates.Clear();
				_userMvDeckData = UserMvDeckData.LoadFromStorage();
				foreach (int item in list)
				{
					DeckView.DeckData[] deckDatas = deckListData.DeckDatas;
					_ = deckDatas.Length;
					DeckView.DeckData deckData = deckDatas[item];
					UserDeck userDeck = global::System.Array.Find(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks, (UserDeck t) =>
					{
						int deckIndex = deckData.DeckIndex;
						return t.deckId == deckIndex + 1;
					});
					DeckView.DeckData deckData2 = deckData;
					if (userDeck != null)
					{
						SaveDeckForEdit(deckData2, item, userDeck);
					}
					else
					{
						SaveDeckForEmpty(deckData2, item);
					}
				}
				PutUserDeckRequest putUserDeckRequest = new PutUserDeckRequest();
				putUserDeckRequest.userDeckUpdates = _userDeckUpdates.ToArray();
				
				putUserDeckRequest.mainDeckId = GetChangeMainDeckId(checkChangedMainDeck);
				if (deckEditDataService.IsValidRequest(putUserDeckRequest))
				{
					result = await PutDeckAPI(putUserDeckRequest);
				}
				else
				{
					OnSuccessSaveDeck();
					result = true;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("プレイヤーのデッキリストが見つからない.userId{0}", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId);
				result = false;
			}
			return result;
		}

		private void SaveDeckForEmpty(DeckView.DeckData deckData, int deckIndex)
		{
			if (deckData.IsEmptyDeck() || !deckData.EnabledSaveDeck())
			{
				return;
			}
			UserDeckUpdate item = new UserDeckUpdate(deckData.GetConvertedUserDeck());
			_userDeckUpdates.Add(item);
			UserMvDeck[] userMvDecks = _userMvDeckData.UserMvDecks;
			UserMvDeck convertedUserMvDeck = deckData.GetConvertedUserMvDeck();
			if (userMvDecks == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (convertedUserMvDeck != null)
			{
				object obj = convertedUserMvDeck;
				if (((!userMvDecks.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				userMvDecks[deckIndex] = convertedUserMvDeck;
			}
			else
			{
				userMvDecks[deckIndex] = convertedUserMvDeck;
			}
		}

		private void SaveDeckForEdit(DeckView.DeckData deckData, int deckIndex, UserDeck userDeck)
		{
			DeckListView.DeckListData deckListData = this.deckListData;
			if (deckData.DeckIndex == deckListData.MainDeckIndex)
			{
				if (!deckData.EnabledSaveMainDeck())
				{
					return;
				}
			}
			else if (!deckData.EnabledSaveDeck())
			{
				return;
			}
			if (!deckData.IsSameUserDeck(userDeck))
			{
				UserDeckUpdate item = new UserDeckUpdate(deckData.GetConvertedUserDeck(), deckData.IsEmptyDeck());
				_userDeckUpdates.Add(item);
			}
			deckData.CheckAndClearSameCharacterInUserMvDeck();
			if (deckData.IsSameUserMvDeck(_userMvDeckData.UserMvDecks[deckIndex]))
			{
				return;
			}
			UserMvDeck[] userMvDecks = _userMvDeckData.UserMvDecks;
			UserMvDeck convertedUserMvDeck = deckData.GetConvertedUserMvDeck();
			if (userMvDecks == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (convertedUserMvDeck != null)
			{
				object obj = convertedUserMvDeck;
				if (((!userMvDecks.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				userMvDecks[deckIndex] = convertedUserMvDeck;
			}
			else
			{
				userMvDecks[deckIndex] = convertedUserMvDeck;
			}
		}

		private int? GetChangeMainDeckId(bool isChanged)
		{
			int? result;
			if (isChanged)
			{
				int mainDeckIndex = deckListData.MainDeckIndex;
				if (mainDeckIndex + 1 == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck)
				{
					result = null;
				}
				else
				{
					result = null;
					result = mainDeckIndex + 1;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		private global::Cysharp.Threading.Tasks.UniTask<bool> PutDeckAPI(PutUserDeckRequest putUserDeckRequest)
		{
			return OverridePutDeckAPI?.Invoke(putUserDeckRequest, OnSuccessSaveDeck) ?? deckEditDataService.PutDeckAPI(putUserDeckRequest, OnSuccessSaveDeck);
		}

		

		private void OnCardRecommendedCallBack(global::System.Collections.Generic.HashSet<int> cardIds)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = cardIds;
			if (hashSet == null || hashSet.Count == 0)
			{
				return;
			}
			DeckListView deckListView = this.deckListView;
			DeckListView.DeckListData deckListData = this.deckListData;
			int currentDeckIndex = deckListView.CurrentDeckIndex;
			int mainDeckIndex = deckListData.MainDeckIndex;
			MasterEvent displayableWorldBloomEvent = EventUtility.DisplayableWorldBloomEvent;
			int[] array = cardIds.ToArray();
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(array[0]);
			MasterCard masterCard2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(CurrentDeckData.LeaderCardId);
			if (currentDeckIndex == mainDeckIndex)
			{
				if (!ContainsCardIdInSupportDeck(cardIds))
				{
					SetRecommendedCardToCurrentDeck(cardIds);
				}
				else
				{
					DeckUtility.ShowConfirmRemoveSupportDeckMemberDialog(() =>
					{
						SetRecommendedCardToCurrentDeck(cardIds);
						UpdateSupportDeck();
					}, null);
				}
			}
			else
			{
				SetRecommendedCardToCurrentDeck(cardIds);
			}
		}

		private void SetRecommendedCardToCurrentDeck(global::System.Collections.Generic.HashSet<int> cardIds)
		{
			global::System.Collections.Generic.HashSet<int>.Enumerator enumerator = cardIds.GetEnumerator();
			int num = 0;
			long num2 = 0L;
			try
			{
				while (enumerator.MoveNext())
				{
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = new CardDeckCutOutViewDataBase(enumerator.Current, this.deckListView.CurrentDeckIndex, num);
					DeckListView.DeckListData deckListData = this.deckListData;
					DeckListView deckListView = this.deckListView;
					CardDeckCutOutViewDataBase[] memberDatas = deckListData.DeckDatas[deckListView.CurrentDeckIndex].MemberDatas;
					if (memberDatas == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (cardDeckCutOutViewDataBase != null)
					{
						object obj = cardDeckCutOutViewDataBase;
						if (((!memberDatas.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					memberDatas[(nint)num2] = cardDeckCutOutViewDataBase;
					num2 = (uint)(num + 1);
					num++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			DeckListView deckListView2 = this.deckListView;
			deckListView2.SetDeck(deckListView2.CurrentDeckIndex);
			OnEventSetDeck?.Invoke();
			DeckCardOrderLocalSettings deckCardOrderLocalSettings = DeckCardOrderLocalSettings.LoadFromStorage();
			DeckListView.DeckListData deckListData2 = this.deckListData;
			DeckListView deckListView3 = this.deckListView;
			DeckView.DeckData deckData = deckListData2.DeckDatas[deckListView3.CurrentDeckIndex];
			int deckIndex = deckData.DeckIndex;
			deckCardOrderLocalSettings.SetDeckCardOrderFromMemberData(eventId: EventUtility.DisplayableWorldBloomEvent?.id ?? 0, deckId: deckIndex + 1, memberData: deckData.MemberDatas);
		}

		public void ResetState()
		{
			bool isMVOnlyDeck = _isMVOnlyDeck;
			currentState = StateEnum.Default;
			selectedMemberIndex = null;
			SetInteractive(!isMVOnlyDeck);
			memberSwapCheckBox.Check = false;
			DeckListView.DeckListData deckListData = this.deckListData;
			DeckListView deckListView = this.deckListView;
			deckListData.DeckDatas[deckListView.CurrentDeckIndex].ResetSelected();
			this.deckListView.SetDeckView();
		}

		private void OnSuccessSaveDeck()
		{
			if (_userMvDeckData != null)
			{
				DeckCardOrderLocalSettings.SaveToStorage(DeckCardOrderLocalSettings.LoadFromStorage());
				UserMvDeckData.SaveToStorage(_userMvDeckData);
			}
		}
	}
}
