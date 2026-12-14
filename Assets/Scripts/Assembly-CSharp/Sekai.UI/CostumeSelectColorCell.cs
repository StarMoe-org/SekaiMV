using System;
using CP;
using Sekai.Constants;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class CostumeSelectColorCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public global::Sekai.MasterCostume3DDataModel MasterData { get; set; }

			public global::Sekai.UserCostume3DStatus UserData { get; set; }

			public bool IsSelected { get; set; }

			public bool IsLocked { get; set; }

			public global::System.Action<global::Sekai.UI.CostumeSelectColorCell.ViewData> OnClick { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject unreleasedObject;

		[global::UnityEngine.SerializeField]
		private CustomButton button;

		[global::UnityEngine.SerializeField]
		private UIPartsReleaseConditionsBalloon releaseConditionsBalloon;

		private ViewData viewData;

		public void Setup(ViewData viewData, global::Sekai.UnitType selectUnitType, global::Sekai.ScreenLayerLiveCostumeSelect.SelectMode mode)
		{
			this.viewData = viewData;
			global::Sekai.UserCostume3DStatus userData = viewData.UserData;
			if (userData != null)
			{
				global::Sekai.CostumeStatus status = userData.Status;
				if (mode == global::Sekai.ScreenLayerLiveCostumeSelect.SelectMode.TryOn || status == global::Sekai.CostumeStatus.available)
				{
					goto IL_0093;
				}
			}
			else if (mode == global::Sekai.ScreenLayerLiveCostumeSelect.SelectMode.TryOn)
			{
				goto IL_0093;
			}
			lockObject.SetActive(value: true);
			this.viewData.IsLocked = true;
			unreleasedObject.SetActive(value: false);
			IL_016a:
			selectedObject.SetActive(viewData.IsSelected);
			global::Sekai.UserResource resource = new global::Sekai.UserResource(viewData.MasterData.Id, global::Sekai.Constants.ResourceType.costume_3d, 1, 1);
			global::Sekai.UnitType? unitType = selectUnitType != global::Sekai.UnitType.none ? (global::Sekai.UnitType?)selectUnitType : null;
			global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoot, global::Sekai.UIPartsThumbnail.Size.L, new global::Sekai.UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = unitType
			}).Stretch();
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickInnerCell);
			releaseConditionsBalloon.Initialize();
			return;
			IL_0093:
			lockObject.SetActive(value: false);
			button.enabled = true;
			global::Sekai.UserCostume3DStatus userData2 = viewData.UserData;
			unreleasedObject.SetActive(userData2.Status != global::Sekai.CostumeStatus.available);
			this.viewData.IsLocked = false;
			goto IL_016a;
		}

		public void Refresh()
		{
			ViewData viewData = this.viewData;
			selectedObject.SetActive(viewData.IsSelected);
		}

		private void OnClickInnerCell()
		{
			ViewData viewData = this.viewData;
			if (viewData.IsLocked)
			{
				(global::Sekai.CostumeReleaseConditionType, string) releaseCondition = global::Sekai.CostumeUtility.GetReleaseCondition(viewData.MasterData, viewData.UserData);
				UIPartsReleaseConditionsBalloon.ViewData viewData2 = new UIPartsReleaseConditionsBalloon.ViewData(onTransition: (releaseCondition.Item1 == global::Sekai.CostumeReleaseConditionType.CostumeShop) ? new global::System.Action(global::Sekai.Utility.ScreenUtility.ToCostumeShop) : null, description: releaseCondition.Item2);
				releaseConditionsBalloon.Setup(viewData2);
				viewData = this.viewData;
			}
			global::CP.SystemUtility.SafeCallback(viewData.OnClick, viewData);
		}
	}
}
