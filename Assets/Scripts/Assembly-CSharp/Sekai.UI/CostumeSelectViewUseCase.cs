using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai.UI
{
	public class CostumeSelectViewUseCase
	{
		public global::Sekai.CostumeSelectCell.ViewData SelectedBodyCostume { get; private set; }

		public global::Sekai.CostumeSelectCell.ViewData SelectedAccessoryCostume { get; private set; }

		public global::Sekai.CostumeSelectCell.ViewData SelectedHairCostume { get; private set; }

		public CostumeSelectColorCell.ViewData SelectedBodyColor { get; private set; }

		public CostumeSelectColorCell.ViewData SelectedAccessoryColor { get; private set; }

		public global::Sekai.CostumeSelectCell.ViewData SelectedCostumeData { get; private set; }

		public void SetSelectedBodyCostume(global::Sekai.CostumeSelectCell.ViewData viewData)
		{
			SelectedBodyCostume = viewData;
		}

		public void SetSelectedAccessoryCostume(global::Sekai.CostumeSelectCell.ViewData viewData)
		{
			SelectedAccessoryCostume = viewData;
		}

		public void SetSelectedHairCostume(global::Sekai.CostumeSelectCell.ViewData viewData)
		{
			SelectedHairCostume = viewData;
		}

		public void SetSelectedBodyColor(CostumeSelectColorCell.ViewData viewData)
		{
			SelectedBodyColor = viewData;
		}

		public void SetSelectedBodyColor()
		{
			SelectedBodyColor = SelectedCostumeData.SelectedColor;
		}

		public void SetSelectedAccessoryColor(CostumeSelectColorCell.ViewData viewData)
		{
			SelectedAccessoryColor = viewData;
		}

		public void SetSelectedAccessoryColor()
		{
			SelectedAccessoryColor = SelectedCostumeData.SelectedColor;
		}

		public void SetSelectedCostume(global::Sekai.CostumeSelectCell.ViewData viewData)
		{
			SelectedCostumeData = viewData;
		}

		public void SetSelectedCostume(global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage page)
		{
			global::Sekai.CostumeSelectCell.ViewData viewData;
			switch (page)
			{
			default:
				return;
			case global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage.Body:
				viewData = SelectedBodyCostume;
				break;
			case global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage.Accessory:
				viewData = SelectedAccessoryCostume;
				break;
			case global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage.Hair:
				viewData = SelectedHairCostume;
				break;
			}
			SelectedCostumeData = viewData;
		}

		public int GetSelectedCostumeHeadId()
		{
			global::Sekai.CostumeSelectCell.ViewData viewData = SelectedHairCostume;
			global::Sekai.MasterCostume3DDataModel masterCostume3DDataModel = viewData.SelectCostume;
			if (masterCostume3DDataModel == null)
			{
				masterCostume3DDataModel = viewData.DefautCostume;
			}
			return masterCostume3DDataModel.Id;
		}

		public int GetSelectedCostumeBodyId()
		{
			CostumeSelectColorCell.ViewData viewData = SelectedBodyColor;
			global::Sekai.MasterCostume3DDataModel masterCostume3DDataModel;
			if (viewData != null)
			{
				masterCostume3DDataModel = viewData.MasterData;
			}
			else
			{
				global::Sekai.CostumeSelectCell.ViewData viewData2 = SelectedBodyCostume;
				masterCostume3DDataModel = viewData2.SelectCostume;
				if (masterCostume3DDataModel == null)
				{
					masterCostume3DDataModel = viewData2.DefautCostume;
				}
			}
			return masterCostume3DDataModel.Id;
		}

		public int GetSelectedCostumeAccessoryId()
		{
			CostumeSelectColorCell.ViewData viewData = SelectedAccessoryColor;
			global::Sekai.MasterCostume3DDataModel masterCostume3DDataModel;
			if (viewData != null)
			{
				masterCostume3DDataModel = viewData.MasterData;
			}
			else
			{
				global::Sekai.CostumeSelectCell.ViewData viewData2 = SelectedAccessoryCostume;
				masterCostume3DDataModel = viewData2.SelectCostume;
				if (masterCostume3DDataModel == null)
				{
					masterCostume3DDataModel = viewData2.DefautCostume;
				}
			}
			return masterCostume3DDataModel.Id;
		}

		public void SelectColors()
		{
			global::Sekai.CostumeSelectCell.ViewData viewData = SelectedCostumeData;
			viewData.SelectColors(viewData.SelectedColorIndex);
		}

		public void ResetSelectedColor(global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage page)
		{
			switch (page)
			{
			case global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage.Body:
				SelectedBodyColor = null;
				break;
			case global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage.Accessory:
				SelectedAccessoryColor = null;
				break;
			}
		}

		public void SetAvailable(global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage page)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(SelectedCostumeData.SelectedColor.MasterData.Id).Status == global::Sekai.CostumeStatus.available)
			{
				return;
			}
			int num = SelectedCostumeData.Colors.FindIndex((CostumeSelectColorCell.ViewData x) => x.MasterData.ColorId == SelectedCostumeData.DefautCostume.ColorId);
			if ((uint)num >> 31 << 31 == 0)
			{
				SelectedCostumeData.SelectColors(num);
				switch (page)
				{
				case global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage.Body:
					SelectedBodyColor = SelectedCostumeData.Colors[num];
					break;
				case global::Sekai.ScreenLayerLiveCostumeSelect.CostumePage.Accessory:
					SelectedAccessoryColor = SelectedCostumeData.Colors[num];
					break;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("デフォルト設定の衣装カラーが見つからない");
			}
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.MasterCostume3D> GetFilteredMasterCostume3D(int characterId, global::Sekai.UnitType availableUnit, global::System.Collections.Generic.HashSet<int> worn)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> masterCostume3DMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DMap();
			long currentAt = global::Sekai.TimeUtility.GetCurrentTimestamp();
			return from x in global::System.Linq.Enumerable.Where(masterCostume3DMap.Values, (global::Sekai.MasterCostume3D x) => (worn.Contains(x.id) || global::Sekai.MVPlayer.MVSelectionSettings.IsCostumePublished(x, currentAt)) && x.characterId == characterId && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(x.id, availableUnit) != null)
				orderby x.costume3dGroupId, x.seq
				select x;
		}

		public void ResetAll()
		{
			SelectedBodyCostume = null;
			SelectedAccessoryCostume = null;
			SelectedHairCostume = null;
			SelectedBodyColor = null;
			SelectedAccessoryColor = null;
			SelectedCostumeData = null;
		}
	}
}
