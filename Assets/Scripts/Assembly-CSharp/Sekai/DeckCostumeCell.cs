using System;
using CP;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeckCostumeCell : global::UnityEngine.MonoBehaviour
	{
		public class CellData
		{
			public MasterGameCharacter MasterGameCharacter;

			public MasterCard MasterCard;

			public global::System.Action<global::Sekai.MasterGameCharacter, global::Sekai.CostumePartType> OnClick;

			public MVOnlyDeckCostumeLocalData mvOnlyDeckCostumeLocalData;

			public void InvokeOnClick(CostumePartType costumePartType)
			{
				OnClick?.Invoke(MasterGameCharacter, costumePartType);
			}

			public bool IsCostumeLock()
			{
				MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = mvOnlyDeckCostumeLocalData;
				if (mVOnlyDeckCostumeLocalData.bodyCostume3dId != 0)
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(mvOnlyDeckCostumeLocalData.bodyCostume3dId)?.Status == CostumeStatus.forbidden)
					{
						return true;
					}
					mVOnlyDeckCostumeLocalData = mvOnlyDeckCostumeLocalData;
				}
				if (mVOnlyDeckCostumeLocalData.hairCostume3dId != 0)
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(mvOnlyDeckCostumeLocalData.hairCostume3dId)?.Status == CostumeStatus.forbidden)
					{
						return true;
					}
					mVOnlyDeckCostumeLocalData = mvOnlyDeckCostumeLocalData;
				}
				if (mVOnlyDeckCostumeLocalData.headCostume3dId != 0)
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DStatus(mvOnlyDeckCostumeLocalData.headCostume3dId)?.Status == CostumeStatus.forbidden)
					{
						return true;
					}
					return false;
				}
				return false;
			}

			public bool IsCostumeAndCharacterValid()
			{
				MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = mvOnlyDeckCostumeLocalData;
				if (mVOnlyDeckCostumeLocalData.bodyCostume3dId != 0)
				{
					MasterCostume3D masterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(mvOnlyDeckCostumeLocalData.bodyCostume3dId);
					if (masterCostume3D == null)
					{
						return false;
					}
					if (MasterGameCharacter.id == masterCostume3D.characterId)
					{
						return false;
					}
					mVOnlyDeckCostumeLocalData = mvOnlyDeckCostumeLocalData;
				}
				if (mVOnlyDeckCostumeLocalData.hairCostume3dId != 0)
				{
					MasterCostume3D masterCostume3D2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(mvOnlyDeckCostumeLocalData.hairCostume3dId);
					if (masterCostume3D2 == null)
					{
						return false;
					}
					if (MasterGameCharacter.id == masterCostume3D2.characterId)
					{
						return false;
					}
					mVOnlyDeckCostumeLocalData = mvOnlyDeckCostumeLocalData;
				}
				if (mVOnlyDeckCostumeLocalData.headCostume3dId != 0)
				{
					MasterCostume3D masterCostume3D3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(mvOnlyDeckCostumeLocalData.headCostume3dId);
					if (masterCostume3D3 == null)
					{
						return false;
					}
					if (MasterGameCharacter.id == masterCostume3D3.characterId)
					{
						return false;
					}
					return true;
				}
				return true;
			}

			public bool ExistsCharacter()
			{
				return MasterGameCharacter != null;
			}

			public bool ExistsMvOnlyDeckCostumeLocalData()
			{
				MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = mvOnlyDeckCostumeLocalData;
				if (mVOnlyDeckCostumeLocalData != null)
				{
					if (mVOnlyDeckCostumeLocalData.hairCostume3dId == 0)
					{
						return false;
					}
					return mVOnlyDeckCostumeLocalData.bodyCostume3dId != 0;
				}
				return false;
			}
		}

		[global::System.SerializableAttribute]
		public class CostumeCell
		{
			public CostumePartType Type;

			public UIPartsItemThumbnail Thumbnail;

			public global::Sekai.UI.CustomButton Button;

			public global::CP.ClickDetector ClickDetector;

			public global::UnityEngine.GameObject LockObject;
		}

		[global::UnityEngine.SerializeField]
		private CostumeCell[] costumeCells;

		private CellData cellData;

		private bool isCostumeLock;

		public void Setup(CellData cellData)
		{
			this.cellData = cellData;
			if (cellData.MasterGameCharacter == null)
			{
				return;
			}
			UserCharacterCostume3D userCharacterLiveCostume = GetUserCharacterLiveCostume();
			if (userCharacterLiveCostume != null)
			{
				isCostumeLock = cellData.MasterCard == null;
				SetupThumbnail(userCharacterLiveCostume);
				SetupLockObject();
				SetupCostumeButton();
				return;
			}
			object[] array = new object[1];
			object obj = cellData.MasterGameCharacter.id;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("userCharacterLiveCostumeが見つかりません. id.{0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("userCharacterLiveCostumeが見つかりません. id.{0}", array);
			}
		}

		private UserCharacterCostume3D GetUserCharacterLiveCostume()
		{
			CellData cellData = this.cellData;
			UnitType mVOnlyDeckFixCostumeUnitType;
			CellData cellData3;
			if (cellData.MasterGameCharacter != null)
			{
				MVOnlyDeckCostumeLocalData mvOnlyDeckCostumeLocalData = cellData.mvOnlyDeckCostumeLocalData;
				if (mvOnlyDeckCostumeLocalData != null && mvOnlyDeckCostumeLocalData.hairCostume3dId != 0 && mvOnlyDeckCostumeLocalData.bodyCostume3dId != 0)
				{
					MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
					CellData cellData2 = this.cellData;
					mVOnlyDeckFixCostumeUnitType = mVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(cellData2.MasterGameCharacter, cellData2.MasterCard);
					if (this.cellData.IsCostumeLock() || this.cellData.IsCostumeAndCharacterValid())
					{
						return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(this.cellData.MasterGameCharacter.id, mVOnlyDeckFixCostumeUnitType);
					}
					if (mVOnlyDeckCacheData.MVOnlyDeckFixCostume.IsValid)
					{
						MVOnlyDeckFixCostumeLocalData mVOnlyDeckFixCostume = mVOnlyDeckCacheData.MVOnlyDeckFixCostume;
						cellData3 = this.cellData;
						MasterGameCharacter masterGameCharacter = cellData3.MasterGameCharacter;
						if (mVOnlyDeckFixCostume.characterId == masterGameCharacter.id)
						{
							if (mVOnlyDeckFixCostume.IsValid)
							{
								MVOnlyDeckFixCostumeLocalData mVOnlyDeckFixCostume2 = mVOnlyDeckCacheData.MVOnlyDeckFixCostume;
								cellData3 = this.cellData;
								MVOnlyDeckCostumeLocalData mvOnlyDeckCostumeLocalData2 = cellData3.mvOnlyDeckCostumeLocalData;
								if (mVOnlyDeckFixCostume2.UnitType == mvOnlyDeckCostumeLocalData2.UnitType)
								{
									goto IL_0268;
								}
							}
							return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(this.cellData.MasterGameCharacter.id, mVOnlyDeckFixCostumeUnitType);
						}
					}
					else
					{
						cellData3 = this.cellData;
					}
					goto IL_0268;
				}
				bool ignoreFixCostumeAPI = ScreenManager.Instance.IsInstantiatedScreen(MenuScreenType.LiveCostumeSelect) && ScreenManager.Instance.GetLayerComponent<ScreenLayerLiveCostumeSelect>(MenuScreenType.LiveCostumeSelect).GetIgnoreFixCostumeAPI();
				CellData cellData4 = this.cellData;
				return CostumeUtility.GetWearingCostumeFromCard(cellData4.MasterGameCharacter, cellData4.MasterCard, ignoreFixCostumeAPI);
			}
			return null;
			IL_0268:
			int id = cellData3.MasterGameCharacter.id;
			string unit = mVOnlyDeckFixCostumeUnitType.ToString();
			MVOnlyDeckCostumeLocalData mvOnlyDeckCostumeLocalData3 = this.cellData.mvOnlyDeckCostumeLocalData;
			return global::Sekai.MVPlayer.MVWardrobe.Wearable(id, unit, mvOnlyDeckCostumeLocalData3.headCostume3dId, mvOnlyDeckCostumeLocalData3.hairCostume3dId, mvOnlyDeckCostumeLocalData3.bodyCostume3dId);
		}

		private void SetupThumbnail(UserCharacterCostume3D userCharacterLiveCostume)
		{
			if (isCostumeLock)
			{
				UserResource lockUserResource = new UserResource(7, global::Sekai.Constants.ResourceType.costume_3d, 1, 1);
				costumeCells.ForEach((CostumeCell x, int _) =>
				{
					x.Thumbnail.Setup(lockUserResource);
				});
				return;
			}
			CostumeCell[] array = costumeCells;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				CostumeCell costumeCell = array[(nint)num];
				SetupThumbnail(costume3dId: costumeCell.Type switch
				{
					CostumePartType.head => userCharacterLiveCostume.headCostume3dId, 
					CostumePartType.body => userCharacterLiveCostume.bodyCostume3dId, 
					CostumePartType.hair => userCharacterLiveCostume.hairCostume3dId, 
					_ => 0, 
				}, uiPartsItemThumbnail: costumeCell.Thumbnail, unitType: userCharacterLiveCostume.UnitType);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupThumbnail(UIPartsItemThumbnail uiPartsItemThumbnail, int costume3dId, UnitType unitType)
		{
			UserResource userResource = new UserResource(costume3dId, global::Sekai.Constants.ResourceType.costume_3d, 1, 1);
			if ((uint)(unitType + -1) < 6u)
			{
				MasterCostume3DModel masterCostume3DModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(userResource.resourceId, unitType);
				if (masterCostume3DModel != null)
				{
					if (string.IsNullOrEmpty(masterCostume3DModel.thumbnailAssetbundleName))
					{
						uiPartsItemThumbnail.Setup(userResource);
					}
					else
					{
						uiPartsItemThumbnail.Setup(masterCostume3DModel);
					}
				}
				else
				{
					uiPartsItemThumbnail.Setup(userResource);
				}
				return;
			}
			switch (unitType)
			{
			case UnitType.none:
				uiPartsItemThumbnail.Setup(userResource);
				break;
			case UnitType.any:
				uiPartsItemThumbnail.Setup(userResource);
				break;
			default:
				global::CP.LogUtility.LogError($"無効な値：{unitType}");
				break;
			}
		}

		private void SetupLockObject()
		{
			costumeCells.ForEach((CostumeCell x, int _) =>
			{
				x.LockObject.SetActive(isCostumeLock);
			});
		}

		private void SetupCostumeButton()
		{
			if (cellData.OnClick != null && !isCostumeLock)
			{
				CostumeCell[] array = costumeCells;
				if (array.Length < 1)
				{
					return;
				}
				long num = 0L;
				while (true)
				{
					CostumeCell costumeCell = array[(nint)num];
					costumeCell.Button.RemoveAllAndAddListener(() =>
					{
						DeckCostumeCell deckCostumeCell = this;
						CostumeCell costumeCell2 = costumeCell;
						if (costumeCell2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						CellData cellData = deckCostumeCell.cellData;
						global::System.Action<global::Sekai.MasterGameCharacter, global::Sekai.CostumePartType> onClick = cellData.OnClick;
						if (onClick != null)
						{
							onClick(arg1: cellData.MasterGameCharacter, arg2: costumeCell2.Type);
						}
					});
					costumeCell.ClickDetector.enabled = true;
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				costumeCells.ForEach((CostumeCell x, int _) =>
				{
					x.ClickDetector.enabled = false;
				});
			}
		}
	}
}
