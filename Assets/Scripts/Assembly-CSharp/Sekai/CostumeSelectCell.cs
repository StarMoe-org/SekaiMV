using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Constants;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CostumeSelectCell : global::UnityEngine.MonoBehaviour
	{
		public enum SortValue
		{
			None,
			Setting,
			AllSameSeries,
			BodySameSeries,
			HeadSameSeries,
			HairSameSeries,
			BodySameSeriesIncompatible,
			LockedAllSameSeries,
			LockedBodySameSeries,
			LockedHeadSameSeries,
			LockedHairSameSeries,
			LockedBodySameSeriesIncompatible,
			Compatible,
			Unlocked,
			LockedCompatible,
			Locked
		}

		private enum CanvasGroupIndex
		{
			Icons,
			LabelHairStyle,
			LabelAccessoryStyle
		}

		public class ViewData
		{
			internal SortValue _iconType;

			private int[] _accessoryIncompatibleHairIds;

			private int[] _hairIncompatibleAccessoryIds;

			internal bool _isCompatibleHairId = true;

			private bool _isCompatibleAccessoryId = true;

			public global::System.Collections.Generic.List<global::Sekai.MasterCostume3DDataModel> Costumes { get; set; }

			public MasterCostume3DDataModel DefautCostume { get; set; }

			public MasterCostume3DDataModel SelectCostume { get; set; }

			public UserCostume3DStatus DefautCostumeStatus { get; set; }

			public UserResource UserResource { get; set; }

			public bool IsLock { get; private set; }

			public bool IsSelected { get; set; }

			public bool IsNew { get; set; }

			public bool DisableHairStyle => !_isCompatibleHairId;

			public bool DisableAccessoryStyle => !_isCompatibleAccessoryId;

			public bool IsSettingUp { get; set; }

			public bool IsSelectable
			{
				get
				{
					if (IsLock)
					{
						return IsTryOn;
					}
					return true;
				}
			}

			public bool IsUnrelease
			{
				get
				{
					if (IsLock)
					{
						return IsTryOn;
					}
					return false;
				}
			}

			public bool IsTryOn { get; set; }

			// Cross-character hair transplant metadata (false/default for native costumes).
			public bool IsDonorHair { get; set; }

			public bool IsDonorDedicatedHead { get; set; }

			public bool IsDonorEntry => IsDonorHair || IsDonorDedicatedHead;

			public int DonorCharacterId { get; set; }

			public UnitType DonorUnit { get; set; }

			public string DonorAssetbundleName { get; set; }

			public string DonorDisplayLabel { get; set; }

			public int DonorLinkedHairCostume3dId { get; set; }

			public int DonorOrder { get; set; }

			public bool? SettingUpSortOverride { get; set; }

			public bool IsEnabledCallback => !DefautCostume.IsUnset;

			public global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell.ViewData> Colors { get; set; }

			public CostumeSelectCellIcon.IconType[] Icons { get; set; }

			public int SelectedColorIndex
			{
				get
				{
					global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell.ViewData> list = Colors;
					int num = 0;
					while (true)
					{
						if (num < list.Count)
						{
							if (list[num].IsSelected)
							{
								break;
							}
							list = Colors;
							num++;
							continue;
						}
						num = 0;
						break;
					}
					return num;
				}
			}

			public global::Sekai.UI.CostumeSelectColorCell.ViewData SelectedColor => Colors[SelectedColorIndex];

			public ViewData()
			{
				Costumes = new global::System.Collections.Generic.List<global::Sekai.MasterCostume3DDataModel>();
				Colors = new global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell.ViewData>();
				SelectCostume = null;
				IsLock = true;
			}

			public void SelectColors(int index)
			{
				foreach (global::Sekai.UI.CostumeSelectColorCell.ViewData item in Colors)
				{
					item.IsSelected = false;
				}
				Colors[index].IsSelected = true;
			}

			public global::Sekai.UI.CostumeSelectColorCell.ViewData GetColors(int index)
			{
				return Colors?[index];
			}

			public void AddLiveCostume(MasterCostume3DDataModel costume)
			{
				Costumes.Add(costume);
				if (Costumes.Count == 1)
				{
					DefautCostume = costume;
					DefautCostumeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(DefautCostume.Id);
				}
				UserCostume3DStatus costume3DStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(costume.Id);
				if (costume3DStatus.Status == CostumeStatus.available)
				{
					IsLock = false;
				}
				if (SelectCostume != null || costume3DStatus.Status != CostumeStatus.available)
				{
					if (costume.CostumePartType == CostumePartType.hair)
					{
						SelectCostume = costume;
					}
				}
				else
				{
					SelectCostume = costume;
				}
			}

			public void AddLiveCostumeTryOn(MasterCostume3DDataModel costume)
			{
				Costumes.Add(costume);
				MasterCostume3DDataModel masterCostume3DDataModel = SelectCostume;
				IsLock = false;
				if (masterCostume3DDataModel == null)
				{
					SelectCostume = costume;
				}
			}

			public void UpdateData()
			{
				DefautCostumeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(DefautCostume.Id);
			}

			public MasterCostume3DDataModel FindAndSelect(int costume3DId)
			{
				MasterCostume3DDataModel masterCostume3DDataModel = Costumes.FirstOrDefault((MasterCostume3DDataModel x) => x.Id == costume3DId);
				if (masterCostume3DDataModel != null)
				{
					SelectCostume = masterCostume3DDataModel;
				}
				return masterCostume3DDataModel;
			}

			public SortValue GetBodySortValue(int costume3DId, MasterCostume3DDataModel head, MasterCostume3DDataModel hair)
			{
				bool flag = IsSettingCostume(costume3DId);
				SortValue sortValue = (_iconType = GetSeriesSortValueBody(head, hair));
				return flag ? SortValue.Setting : sortValue;
			}

			public SortValue GetHeadSortValue(int costume3DId, MasterCostume3DDataModel body, MasterCostume3DDataModel hair)
			{
				SortValue sortValue;
				SortValue result;
				if (CostumeUtility.CheckNoneCostume(DefautCostumeStatus.costume3dId))
				{
					sortValue = SortValue.None;
					result = SortValue.None;
				}
				else
				{
					bool flag = IsSettingCostume(costume3DId);
					sortValue = GetSeriesSortValueHead(body, hair);
					result = (flag ? SortValue.Setting : sortValue);
				}
				_iconType = sortValue;
				return result;
			}

			public SortValue GetHairSortValue(int costume3DId, MasterCostume3DDataModel body, MasterCostume3DDataModel head)
			{
				bool flag = IsSettingCostume(costume3DId);
				SortValue sortValue = (_iconType = GetSeriesSortValueHair(body, head));
				return flag ? SortValue.Setting : sortValue;
			}

			public CostumeSelectCellIcon.IconType[] GetBodyIcons()
			{
				SortValue iconType = _iconType;
				CostumeSelectCellIcon.IconType[] array;
				if ((uint)iconType > 10u)
				{
					array = null;
				}
				else if ((((((uint)(1 << (int)iconType) >> 2) & 1) << 2) | ((((uint)(1 << (int)iconType) >> 7) & 1) << 7)) == 0)
				{
					array = (((((((uint)(1 << (int)iconType) >> 4) & 1) << 4) | ((((uint)(1 << (int)iconType) >> 9) & 1) << 9)) == 0) ? (((((((uint)(1 << (int)iconType) >> 5) & 1) << 5) | ((((uint)(1 << (int)iconType) >> 10) & 1) << 10)) != 0) ? new CostumeSelectCellIcon.IconType[1] { CostumeSelectCellIcon.IconType.Hair } : null) : new CostumeSelectCellIcon.IconType[1] { CostumeSelectCellIcon.IconType.Accessory });
				}
				else
				{
					array = new CostumeSelectCellIcon.IconType[2];
					int num = array.Length;
					array[0] = CostumeSelectCellIcon.IconType.Accessory;
					if (num == 1)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[1] = CostumeSelectCellIcon.IconType.Hair;
				}
				return array;
			}

			public CostumeSelectCellIcon.IconType[] GetHeadIcons()
			{
				SortValue iconType = _iconType;
				CostumeSelectCellIcon.IconType[] result;
				if ((uint)iconType > 11u)
				{
					result = null;
				}
				else
				{
					if ((((((uint)(1 << (int)iconType) >> 3) & 1) << 3) | ((((uint)(1 << (int)iconType) >> 6) & 1) << 6) | ((((uint)(1 << (int)iconType) >> 8) & 1) << 8) | ((((uint)(1 << (int)iconType) >> 11) & 1) << 11)) != 0)
					{
						return new CostumeSelectCellIcon.IconType[1];
					}
					result = (((((((uint)(1 << (int)iconType) >> 2) & 1) << 2) | ((((uint)(1 << (int)iconType) >> 7) & 1) << 7)) == 0) ? (((((((uint)(1 << (int)iconType) >> 5) & 1) << 5) | ((((uint)(1 << (int)iconType) >> 10) & 1) << 10)) != 0) ? new CostumeSelectCellIcon.IconType[1] { CostumeSelectCellIcon.IconType.Hair } : null) : new CostumeSelectCellIcon.IconType[2]
					{
						CostumeSelectCellIcon.IconType.Clothes,
						CostumeSelectCellIcon.IconType.Hair
					});
				}
				return result;
			}

			public CostumeSelectCellIcon.IconType[] GetHairIcons()
			{
				SortValue iconType = _iconType;
				CostumeSelectCellIcon.IconType[] result;
				if ((uint)iconType > 11u)
				{
					result = null;
				}
				else
				{
					if ((((((uint)(1 << (int)iconType) >> 3) & 1) << 3) | ((((uint)(1 << (int)iconType) >> 6) & 1) << 6) | ((((uint)(1 << (int)iconType) >> 8) & 1) << 8) | ((((uint)(1 << (int)iconType) >> 11) & 1) << 11)) != 0)
					{
						return new CostumeSelectCellIcon.IconType[1];
					}
					result = (((((((uint)(1 << (int)iconType) >> 2) & 1) << 2) | ((((uint)(1 << (int)iconType) >> 7) & 1) << 7)) == 0) ? (((((((uint)(1 << (int)iconType) >> 4) & 1) << 4) | ((((uint)(1 << (int)iconType) >> 9) & 1) << 9)) != 0) ? new CostumeSelectCellIcon.IconType[1] { CostumeSelectCellIcon.IconType.Accessory } : null) : new CostumeSelectCellIcon.IconType[2]
					{
						CostumeSelectCellIcon.IconType.Clothes,
						CostumeSelectCellIcon.IconType.Accessory
					});
				}
				return result;
			}

			public void SetAccessoryIncompatibleHairIds(int[] hairIds)
			{
				_accessoryIncompatibleHairIds = hairIds;
			}

			public void SetHairIncompatibleAccessoryIds(int[] accessoryIds)
			{
				_hairIncompatibleAccessoryIds = accessoryIds;
			}

			internal bool IsSettingCostume(int costume3DId)
			{
				if (SettingUpSortOverride.HasValue)
				{
					return SettingUpSortOverride.Value;
				}
				return Costumes.Any((MasterCostume3DDataModel x) => x.Id == costume3DId);
			}

			internal SortValue GetSeriesSortValueBody(MasterCostume3DDataModel head, MasterCostume3DDataModel hair)
			{
				bool flag = IsSameGroup(head);
				bool flag2 = IsSameGroup(hair);
				bool flag3 = IsLock;
				SortValue sortValue;
				SortValue sortValue2;
				if (flag && flag2)
				{
					sortValue = SortValue.AllSameSeries;
					sortValue2 = SortValue.LockedAllSameSeries;
				}
				else if (flag)
				{
					sortValue = SortValue.HeadSameSeries;
					sortValue2 = SortValue.LockedHeadSameSeries;
				}
				else if (flag2)
				{
					sortValue = SortValue.HairSameSeries;
					sortValue2 = SortValue.LockedHairSameSeries;
				}
				else
				{
					sortValue = SortValue.Unlocked;
					sortValue2 = SortValue.Locked;
				}
				return flag3 ? sortValue2 : sortValue;
			}

			private SortValue GetSeriesSortValueHead(MasterCostume3DDataModel body, MasterCostume3DDataModel hair)
			{
				bool flag = IsSameGroup(body);
				bool flag2 = IsSameGroup(hair);
				int[] accessoryIncompatibleHairIds = _accessoryIncompatibleHairIds;
				int num;
				bool isCompatibleHairId;
				if (accessoryIncompatibleHairIds != null)
				{
					bool flag3 = accessoryIncompatibleHairIds.Contains(hair.Id);
					bool flag4 = !flag3;
					num = ((!flag3) ? 1 : 0) & 1;
					isCompatibleHairId = flag4;
				}
				else
				{
					isCompatibleHairId = true;
					num = 1;
				}
				_isCompatibleHairId = isCompatibleHairId;
				if (flag && flag2)
				{
					return IsLock ? SortValue.LockedAllSameSeries : SortValue.AllSameSeries;
				}
				if (flag)
				{
					bool flag5 = IsLock;
					int num2;
					int num3;
					if (num != 0)
					{
						bool flag6 = !flag5;
						num2 = 8;
						num3 = 3;
						return (SortValue)((!flag6) ? num2 : num3);
					}
					bool flag7 = !flag5;
					num2 = 11;
					num3 = 6;
					return (SortValue)((!flag7) ? num2 : num3);
				}
				bool flag8 = IsLock;
				if (flag2)
				{
					bool flag9 = !flag8;
					int num2 = 10;
					int num3 = 5;
					return (SortValue)((!flag9) ? num2 : num3);
				}
				int num4 = ((!flag8) ? 12 : 14);
				return (SortValue)((num == 0) ? (num4 + 1) : num4);
			}

			internal SortValue GetSeriesSortValueHair(MasterCostume3DDataModel body, MasterCostume3DDataModel head)
			{
				bool flag = IsSameGroup(body);
				bool flag2 = IsSameGroup(head);
				int[] hairIncompatibleAccessoryIds = _hairIncompatibleAccessoryIds;
				int num;
				bool isCompatibleAccessoryId;
				if (hairIncompatibleAccessoryIds != null)
				{
					bool flag3 = hairIncompatibleAccessoryIds.Contains(head.Id);
					bool flag4 = !flag3;
					num = ((!flag3) ? 1 : 0) & 1;
					isCompatibleAccessoryId = flag4;
				}
				else
				{
					isCompatibleAccessoryId = true;
					num = 1;
				}
				_isCompatibleAccessoryId = isCompatibleAccessoryId;
				if (flag && flag2)
				{
					return IsLock ? SortValue.LockedAllSameSeries : SortValue.AllSameSeries;
				}
				if (flag)
				{
					bool flag5 = IsLock;
					int num2;
					int num3;
					if (num != 0)
					{
						bool flag6 = !flag5;
						num2 = 8;
						num3 = 3;
						return (SortValue)((!flag6) ? num2 : num3);
					}
					bool flag7 = !flag5;
					num2 = 11;
					num3 = 6;
					return (SortValue)((!flag7) ? num2 : num3);
				}
				bool flag8 = IsLock;
				if (flag2)
				{
					bool flag9 = !flag8;
					int num2 = 9;
					int num3 = 4;
					return (SortValue)((!flag9) ? num2 : num3);
				}
				int num4 = ((!flag8) ? 12 : 14);
				return (SortValue)((num == 0) ? (num4 + 1) : num4);
			}

			private bool IsSameGroup(MasterCostume3DDataModel costume)
			{
				MasterCostume3DDataModel masterCostume3DDataModel = DefautCostume;
				if (masterCostume3DDataModel == null || costume == null)
				{
					return false;
				}
				if (IsDonorDedicatedHead && DonorLinkedHairCostume3dId > 0 && costume.Id == DonorLinkedHairCostume3dId)
				{
					return true;
				}
				if (masterCostume3DDataModel.GroupIdDigit == costume.GroupIdDigit)
				{
					return masterCostume3DDataModel.GroupId == costume.GroupId;
				}
				return false;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject newObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsIconInfoView infoView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject labelHairStyle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject labelAccessoryStyle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage unreleaseObject;

		[global::UnityEngine.SerializeField]
		private CostumeSelectCellIcon icon;

		private ViewData viewData;

		private UnitType selectUnitType;

		private global::UnityEngine.UI.Image favoriteBadge;

		private global::TMPro.TMP_Text serverBadge;

		[global::UnityEngine.SerializeField]
		private UIPartsSwitchFadeController uiPartsSwitchFadeController;

		public ViewData Data => viewData;

		public global::System.Action<global::Sekai.CostumeSelectCell.ViewData> OnClick { get; set; }

		private bool _isActiveFade
		{
			get
			{
				bool result;
				if (icon.IsVisible)
				{
					ViewData viewData = this.viewData;
					bool isCompatibleHairId = viewData._isCompatibleHairId;
					result = viewData.DisableAccessoryStyle;
					if (!isCompatibleHairId)
					{
						result = true;
					}
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		public void Setup(ViewData data, TweenRotation newIconMaster, UnitType selectUnitType)
		{
			viewData = data;
			this.selectUnitType = selectUnitType;
			SetThumbnail();
			SetActiveView();
			SetCallback();
		}

		// ReSekai: the thumbnail this cell made, kept for the next costume it shows.
		private UIPartsItemThumbnail reusedThumbnail;

		private void SetThumbnail()
		{
			ViewData viewData = this.viewData;
			viewData.UserResource = new UserResource(viewData.DefautCostume.Id, global::Sekai.Constants.ResourceType.costume_3d, 1, 1);
			UnitType value = viewData.IsDonorEntry ? viewData.DonorUnit : selectUnitType;
			UnitType? unitType = viewData.IsDonorEntry && value == UnitType.none ? null : (UnitType?)value;
			// ReSekai: the game destroys the cell's thumbnail and instantiates a new one every time the list brings the cell
			// in. A flick over the list made 40-170 objects a frame that way (14-56 ms of a frame on a desktop, the list at
			// 16-27 fps). The thumbnail's loader takes a new picture while it holds one, so the cell keeps its thumbnail and
			// only gives it the next costume, the way UserResourceFactory.CreateThumbnail sets up a costume's.
			if (reusedThumbnail != null)
			{
				MasterCostume3DModel model = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(viewData.UserResource.resourceId, value);
				if (model != null && !string.IsNullOrEmpty(model.thumbnailAssetbundleName))
				{
					reusedThumbnail.Setup(model);
				}
				else
				{
					reusedThumbnail.Setup(viewData.UserResource);
				}
				reusedThumbnail.Interactable = false;
				return;
			}
			global::CP.GameObjectUtility.DestroyInTransform(thumbnailRoot);
			UIPartsThumbnail made = UserResourceFactory.CreateThumbnail(this.viewData.UserResource, thumbnailRoot, UIPartsThumbnail.Size.Manual, new UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = unitType
			});
			made.Stretch();
			reusedThumbnail = made as UIPartsItemThumbnail;
		}

		private void SetActiveView()
		{
			SetActiveInfoView();
			ViewData viewData = this.viewData;
			newObject.SetActive(viewData.IsNew);
			ViewData viewData2 = this.viewData;
			bool isLock = viewData2.IsLock;
			lockObject.SetActive(isLock && !viewData2.IsTryOn);
			ViewData viewData3 = this.viewData;
			bool isLock2 = viewData3.IsLock;
			unreleaseObject.SetActive(isLock2 && viewData3.IsTryOn);
			ViewData viewData4 = this.viewData;
			selectedObject.SetActive(viewData4.IsSelected);
			ViewData viewData5 = this.viewData;
			labelHairStyle.SetActive(!(!viewData5.DisableHairStyle));
			ViewData viewData6 = this.viewData;
			labelAccessoryStyle.SetActive(!(!viewData6.DisableAccessoryStyle));
			ViewData viewData7 = this.viewData;
			icon.SetUp(viewData7.Icons);
			SetupFade();
			SetFavoriteBadge();
			SetServerBadge();
		}

		/// <summary>The region's name on a costume Japan has not (own feature, see <see cref="global::Sekai.MVPlayer.MVServerFilter"/>).</summary>
		private void SetServerBadge()
		{
			global::Sekai.MVPlayer.MVServer server = viewData.DefautCostume != null ? global::Sekai.MVPlayer.MVServers.Of(viewData.DefautCostume.Id) : null;
			if (serverBadge == null)
			{
				if (server == null)
				{
					return;
				}
				global::UnityEngine.UI.Image capsule = GetComponentsInChildren<global::UnityEngine.UI.Image>(true).FirstOrDefault((global::UnityEngine.UI.Image x) => x.sprite != null && x.sprite.name == "bg_base_round_h28_wh");
				serverBadge = global::Sekai.MVPlayer.MVServerFilter.CreateBadge(thumbnailRoot.parent, capsule != null ? capsule.sprite : null, infoView.GetComponentInChildren<global::TMPro.TMP_Text>(true));
			}
			if (server != null)
			{
				serverBadge.text = server.Name;
			}
			serverBadge.transform.parent.SetAsLastSibling();
			serverBadge.transform.parent.gameObject.SetActive(server != null);
		}

		/// <summary>Star on a starred cell (own feature, see <see cref="global::Sekai.MVPlayer.CostumeFavorites"/>).</summary>
		private void SetFavoriteBadge()
		{
			bool on = global::Sekai.MVPlayer.CostumeFavorites.Has(viewData);
			if (favoriteBadge == null)
			{
				if (!on)
				{
					return;
				}
				favoriteBadge = global::Sekai.MVPlayer.CostumeFavorites.CreateBadge(thumbnailRoot.parent);
			}
			favoriteBadge.transform.SetAsLastSibling();
			favoriteBadge.gameObject.SetActive(on);
		}

		private void SetActiveInfoView()
		{
			ViewData viewData = this.viewData;
			global::Sekai.UI.UIPartsIconInfoView uIPartsIconInfoView = infoView;
			if (viewData.IsSettingUp)
			{
				uIPartsIconInfoView.Show();
			}
			else
			{
				uIPartsIconInfoView.Hide();
			}
		}

		private void SetupFade()
		{
			if (_isActiveFade)
			{
				ViewData viewData = this.viewData;
				uiPartsSwitchFadeController.SetupFade(0, (!(!viewData.DisableHairStyle)) ? 1 : 2, isCheckActive: true);
			}
			else
			{
				uiPartsSwitchFadeController.Reset();
			}
		}

		private void SetCallback()
		{
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickCell);
			ViewData viewData = this.viewData;
			bool isLock = viewData.IsLock;
			global::Sekai.UI.CustomButton customButton = button;
			if (isLock && !viewData.IsTryOn)
			{
				customButton.EnableLongPress = false;
				customButton.OnLongPressEvent = null;
			}
			else
			{
				customButton.EnableLongPress = true;
				customButton.OnLongPressEvent = OnLongPress;
			}
		}

		private void OnLongPress()
		{
			if (!this.viewData.IsEnabledCallback)
			{
				return;
			}
			ViewData viewData = this.viewData;
			int num = (viewData.IsLock ? ((viewData.IsTryOn ? 1 : 0) & 1) : 0);
			ScreenManager instance = ScreenManager.Instance;
			if (num != 0)
			{
				CostumeSelectReleaseConditionsSubWindowDialog costumeSelectReleaseConditionsSubWindowDialog = instance.ShowSubWindowDialog<CostumeSelectReleaseConditionsSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.CostumeSelectReleaseConditionsSubWindowDialog);
				if (costumeSelectReleaseConditionsSubWindowDialog != null)
				{
					ViewData viewData2 = this.viewData;
					costumeSelectReleaseConditionsSubWindowDialog.Setup(selectUnitType: selectUnitType, userResource: viewData2.UserResource, viewData: viewData2);
				}
			}
			else
			{
				LiveCostumeInfoDialog liveCostumeInfoDialog = instance.Show1ButtonDialog<LiveCostumeInfoDialog>(DialogType.LiveCostumeInfoDialog, null);
				ViewData viewData3 = this.viewData;
				UnitType infoUnit = viewData3.IsDonorEntry ? viewData3.DonorUnit : selectUnitType;
				liveCostumeInfoDialog.Setup(selectUnitType: infoUnit, costume3D: viewData3.DefautCostume);
			}
		}

		private void OnClickCell()
		{
			OnClick?.Invoke(viewData);
		}
	}
}
