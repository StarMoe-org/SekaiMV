using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;

namespace Sekai
{
	public class CostumeSelectSortOrder
	{
		private readonly global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> _masterCostume3DMap;

		public CostumeSelectSortOrder()
		{
			_masterCostume3DMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DDictionary();
		}

		public global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> SortCostumes(global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey sortKey, global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> maps, CostumePartType partType, SortOrderBy sortOrder, int costume3dId, MasterCostume3DDataModel costume1, MasterCostume3DDataModel costume2)
		{
			switch (sortKey)
			{
			case global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey.Default:
				return SortCostumeById(maps, partType, sortOrder, costume3dId, costume1, costume2);
			default:
				global::CP.LogUtility.LogError($"無効なSortKey : {sortKey}");
				return SortCostumeById(maps, partType, sortOrder, costume3dId, costume1, costume2);
			case global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey.Get:
				return SortCostumeByObtainedAt(maps, partType, sortOrder, costume3dId, costume1, costume2);
			case global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey.Rarity:
				return SortCostumeByRarity(maps, partType, sortOrder, costume3dId, costume1, costume2);
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> SortCostumeById(global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> maps, CostumePartType partType, SortOrderBy sortOrder, int costume3dId, MasterCostume3DDataModel costume1, MasterCostume3DDataModel costume2)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.CostumeSelectCell.ViewData> source;
			switch (sortOrder)
			{
			case SortOrderBy.Asc:
				source = maps.Values.OrderBy((CostumeSelectCell.ViewData x) =>
				{
					return this.GetTier(x, partType, costume3dId, costume1, costume2);
				});
				break;
			default:
				global::CP.LogUtility.LogError($"無効なSortOrder : {sortOrder}");
				return maps.Values.ToList();
			case SortOrderBy.Desc:
				source = maps.Values.OrderBy((CostumeSelectCell.ViewData x) =>
				{
					return this.GetTier(x, partType, costume3dId, costume1, costume2);
				}).ThenByDescending((CostumeSelectCell.ViewData x) =>
				{
					CostumeSelectSortOrder costumeSelectSortOrder = this;
					UserCostume3DStatus defautCostumeStatus = x.DefautCostumeStatus;
					return costumeSelectSortOrder._masterCostume3DMap[defautCostumeStatus.costume3dId].id;
				});
				break;
			}
			return source.ToList();
		}

		private global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> SortCostumeByObtainedAt(global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> maps, CostumePartType partType, SortOrderBy sortOrder, int costume3dId, MasterCostume3DDataModel costume1, MasterCostume3DDataModel costume2)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.CostumeSelectCell.ViewData> source;
			switch (sortOrder)
			{
			case SortOrderBy.Asc:
				source = maps.Values.OrderBy((CostumeSelectCell.ViewData x) =>
				{
					return this.GetTier(x, partType, costume3dId, costume1, costume2);
				}).ThenBy((CostumeSelectCell.ViewData x) => x.DefautCostumeStatus.obtainedAt);
				break;
			default:
				global::CP.LogUtility.LogError($"無効なSortOrder : {sortOrder}");
				return maps.Values.ToList();
			case SortOrderBy.Desc:
				source = maps.Values.OrderBy((CostumeSelectCell.ViewData x) =>
				{
					return this.GetTier(x, partType, costume3dId, costume1, costume2);
				}).ThenByDescending((CostumeSelectCell.ViewData x) => x.DefautCostumeStatus.obtainedAt).ThenByDescending((CostumeSelectCell.ViewData x) =>
				{
					CostumeSelectSortOrder costumeSelectSortOrder = this;
					UserCostume3DStatus defautCostumeStatus = x.DefautCostumeStatus;
					return costumeSelectSortOrder._masterCostume3DMap[defautCostumeStatus.costume3dId].id;
				});
				break;
			}
			return source.ToList();
		}

		private global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> SortCostumeByRarity(global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> maps, CostumePartType partType, SortOrderBy sortOrder, int costume3dId, MasterCostume3DDataModel costume1, MasterCostume3DDataModel costume2)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.CostumeSelectCell.ViewData> source;
			switch (sortOrder)
			{
			case SortOrderBy.Asc:
				source = maps.Values.OrderBy((CostumeSelectCell.ViewData x) =>
				{
					return this.GetTier(x, partType, costume3dId, costume1, costume2);
				}).ThenBy((CostumeSelectCell.ViewData x) => x.DefautCostume.Costume3dRarity);
				break;
			default:
				global::CP.LogUtility.LogError($"無効なSortOrder : {sortOrder}");
				return maps.Values.ToList();
			case SortOrderBy.Desc:
				source = maps.Values.OrderBy((CostumeSelectCell.ViewData x) =>
				{
					return this.GetTier(x, partType, costume3dId, costume1, costume2);
				}).ThenByDescending((CostumeSelectCell.ViewData x) => x.DefautCostume.Costume3dRarity).ThenByDescending((CostumeSelectCell.ViewData x) =>
				{
					CostumeSelectSortOrder costumeSelectSortOrder = this;
					UserCostume3DStatus defautCostumeStatus = x.DefautCostumeStatus;
					return costumeSelectSortOrder._masterCostume3DMap[defautCostumeStatus.costume3dId].id;
				});
				break;
			}
			return source.ToList();
		}

		/// <summary>
		/// The game's tier (<see cref="GetSortValue"/>), with starred costumes (own feature, see
		/// <see cref="global::Sekai.MVPlayer.CostumeFavorites"/>) moved up right after the worn one and its same-series parts;
		/// among themselves they keep the game's tiers and then the chosen sort.
		/// </summary>
		private int GetTier(CostumeSelectCell.ViewData viewData, CostumePartType partType, int costume3dId, MasterCostume3DDataModel costume1, MasterCostume3DDataModel costume2)
		{
			CostumeSelectCell.SortValue value = GetSortValue(viewData, partType, costume3dId, costume1, costume2);
			int group = value <= CostumeSelectCell.SortValue.BodySameSeriesIncompatible ? 0 : (global::Sekai.MVPlayer.CostumeFavorites.Has(viewData) ? 1 : 2);
			return group * 100 + (int)value;
		}

		private CostumeSelectCell.SortValue GetSortValue(CostumeSelectCell.ViewData viewData, CostumePartType partType, int costume3dId, MasterCostume3DDataModel costume1, MasterCostume3DDataModel costume2)
		{
			switch (partType)
			{
			case CostumePartType.body:
			{
				bool flag = viewData.IsSettingCostume(costume3dId);
				CostumeSelectCell.SortValue sortValue = (viewData._iconType = viewData.GetSeriesSortValueBody(costume1, costume2));
				return flag ? CostumeSelectCell.SortValue.Setting : sortValue;
			}
			default:
				global::CP.LogUtility.LogError($"無効なCostumePartType : {partType}");
				return CostumeSelectCell.SortValue.None;
			case CostumePartType.hair:
			{
				bool flag = viewData.IsSettingCostume(costume3dId);
				CostumeSelectCell.SortValue sortValue = (viewData._iconType = viewData.GetSeriesSortValueHair(costume1, costume2));
				return flag ? CostumeSelectCell.SortValue.Setting : sortValue;
			}
			case CostumePartType.head:
				return viewData.GetHeadSortValue(costume3dId, costume1, costume2);
			}
		}
	}
}
