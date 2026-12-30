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

		/// <summary>SekaiMV: where another region's costumes go among Japan's when sorted by id, see <see cref="PlaceServerCostumes"/>.</summary>
		private readonly global::System.Collections.Generic.Dictionary<int, int> _places = new global::System.Collections.Generic.Dictionary<int, int>();

		/// <summary>
		/// SekaiMV: the lists are sorted by id, which for Japan's costumes is the order they came out in. The ids of another
		/// region's are the app's own and all higher, so each takes the place of the newest of Japan's that was out by then.
		/// </summary>
		private void PlaceServerCostumes(global::System.Collections.Generic.IEnumerable<global::Sekai.CostumeSelectCell.ViewData> cells)
		{
			_places.Clear();
			global::System.Collections.Generic.List<MasterCostume3D> all = cells.Select((CostumeSelectCell.ViewData x) => _masterCostume3DMap.TryGetValue(IdOf(x), out MasterCostume3D m) ? m : null).Where((MasterCostume3D m) => m != null).ToList();
			if (global::Sekai.MVPlayer.MVServers.Main != global::Sekai.MVPlayer.MVServers.Japan)
			{
				// 主区服 is another one: everything in the order it came out there.
				all = all.OrderBy((MasterCostume3D m) => m.publishedAt).ThenBy((MasterCostume3D m) => m.id).ToList();
				for (int i = 0; i < all.Count; i++) _places[all[i].id] = i;
				return;
			}
			global::System.Collections.Generic.List<MasterCostume3D> others = all.Where((MasterCostume3D m) => m.id >= global::Sekai.MVPlayer.MVServerCostumes.FirstId).OrderBy((MasterCostume3D m) => m.publishedAt).ToList();
			if (others.Count == 0) return;
			global::System.Collections.Generic.List<MasterCostume3D> japan = all.Where((MasterCostume3D m) => m.id < global::Sekai.MVPlayer.MVServerCostumes.FirstId).OrderBy((MasterCostume3D m) => m.publishedAt).ToList();
			int place = 0, next = 0;
			foreach (MasterCostume3D other in others)
			{
				for (; next < japan.Count && japan[next].publishedAt <= other.publishedAt; next++) place = global::System.Math.Max(place, japan[next].id);
				_places[other.id] = place;
			}
		}

		private int IdOf(CostumeSelectCell.ViewData x)
		{
			return x?.DefautCostumeStatus?.costume3dId ?? (x?.DefautCostume != null ? x.DefautCostume.Id : 0);
		}

		public global::System.Collections.Generic.List<global::Sekai.CostumeSelectCell.ViewData> SortCostumes(global::Sekai.UI.CostumeSelectSortDropdown.CostumeSortKey sortKey, global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> maps, CostumePartType partType, SortOrderBy sortOrder, int costume3dId, MasterCostume3DDataModel costume1, MasterCostume3DDataModel costume2)
		{
			PlaceServerCostumes(maps.Values);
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

		private int SafeMasterId(CostumeSelectCell.ViewData x)
		{
			if (x?.DefautCostumeStatus != null && _masterCostume3DMap != null && _masterCostume3DMap.TryGetValue(x.DefautCostumeStatus.costume3dId, out MasterCostume3D m))
			{
				return _places.TryGetValue(m.id, out int place) ? place : m.id;
			}
			return x?.DefautCostume != null ? x.DefautCostume.Id : 0;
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
				}).ThenBy((CostumeSelectCell.ViewData x) => x.IsDonorHair ? x.DonorOrder : 0).ThenBy((CostumeSelectCell.ViewData x) => (_places.Count == 0 || x.IsDonorHair) ? 0 : this.SafeMasterId(x)).ThenBy((CostumeSelectCell.ViewData x) => (_places.Count == 0 || x.IsDonorHair) ? 0 : this.IdOf(x));
				break;
			default:
				global::CP.LogUtility.LogError($"無効なSortOrder : {sortOrder}");
				return maps.Values.ToList();
			case SortOrderBy.Desc:
				source = maps.Values.OrderBy((CostumeSelectCell.ViewData x) =>
				{
					return this.GetTier(x, partType, costume3dId, costume1, costume2);
				}).ThenByDescending((CostumeSelectCell.ViewData x) => this.SafeMasterId(x)).ThenByDescending((CostumeSelectCell.ViewData x) => this.IdOf(x));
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
				}).ThenByDescending((CostumeSelectCell.ViewData x) => x.DefautCostumeStatus.obtainedAt).ThenByDescending((CostumeSelectCell.ViewData x) => this.SafeMasterId(x)).ThenByDescending((CostumeSelectCell.ViewData x) => this.IdOf(x));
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
				}).ThenByDescending((CostumeSelectCell.ViewData x) => x.DefautCostume.Costume3dRarity).ThenByDescending((CostumeSelectCell.ViewData x) => this.SafeMasterId(x)).ThenByDescending((CostumeSelectCell.ViewData x) => this.IdOf(x));
				break;
			}
			return source.ToList();
		}

		/// <summary>
		/// The game's tier (<see cref="GetSortValue"/>), with starred costumes (own feature, see
		/// <see cref="global::Sekai.MVPlayer.CostumeFavorites"/>) moved up right after the worn one and its same-series parts;
		/// donor hairstyles are appended directly after the current character's own hairstyles unless currently worn (設定中).
		/// </summary>
		private int GetTier(CostumeSelectCell.ViewData viewData, CostumePartType partType, int costume3dId, MasterCostume3DDataModel costume1, MasterCostume3DDataModel costume2)
		{
			CostumeSelectCell.SortValue value = GetSortValue(viewData, partType, costume3dId, costume1, costume2);
			if (partType == CostumePartType.hair && viewData.IsDonorHair && value != CostumeSelectCell.SortValue.Setting)
			{
				int donorGroup = value <= CostumeSelectCell.SortValue.BodySameSeriesIncompatible ? 3 : (global::Sekai.MVPlayer.CostumeFavorites.Has(viewData) ? 4 : 5);
				return donorGroup * 100 + (int)value;
			}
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
