using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;

namespace Sekai
{
	public class CostumeUtility
	{
		private static int[] None3dIds = new int[31]
		{
			1, 3, 5, 7, 9, 11, 13, 15, 17, 19,
			21, 23, 25, 27, 29, 31, 33, 35, 37, 39,
			41, 43, 45, 47, 49, 51, 53, 55, 57, 59,
			61
		};

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public static global::System.Collections.Generic.List<int> GetWearableCharacters(int cardId, bool includeSelf = true)
		{
			return GetWearableCharacters(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId), includeSelf);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public static global::System.Collections.Generic.List<int> GetWearableCharacters(MasterCard card, bool includeSelf = true)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>.ValueCollection.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseConditionMap().Values.GetEnumerator();
			global::System.Collections.Generic.List<int> list;
			while (true)
			{
				try
				{
					if (enumerator.MoveNext())
					{
						if (!(enumerator.Current.releaseConditionType == ReleaseConditionType.master_rank.ToString()))
						{
							continue;
						}
						if (card == null)
						{
							throw new global::System.NullReferenceException();
						}
						goto IL_00fd;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						list = null;
						break;
					}
					throw;
				}
				enumerator.Dispose();
				list = null;
				break;
				IL_00fd:
				if (enumerator.Current.releaseConditionTypeId != card.id)
				{
					continue;
				}
				((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>.ValueCollection.Enumerator)enumerator).Dispose();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DShopItem> masterCostume3DShopItemMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DShopItemMap();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> masterCostume3DDictionary = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DDictionary();
				global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
				foreach (MasterCostume3DShopItem value2 in masterCostume3DShopItemMap.Values)
				{
					if (value2.releaseConditionId == enumerator.Current.id)
					{
						int bodyCostume3dId = value2.bodyCostume3dId;
						if (bodyCostume3dId >= 1 && masterCostume3DDictionary.TryGetValue(bodyCostume3dId, out var value))
						{
							bool flag = hashSet.Add(value.characterId);
						}
					}
				}
				if (includeSelf)
				{
					bool flag2 = hashSet.Add(card.characterId);
				}
				list = new global::System.Collections.Generic.List<int>(hashSet.Count);
				foreach (int item in hashSet)
				{
					list.Add(item);
				}
				list.Sort();
				break;
			}
			return list;
		}

		public static string GetReleaseConditionText(MasterCostume3DDataModel targetCostume, UserCostume3DStatus status)
		{
			return GetReleaseCondition(targetCostume, status).Item2;
		}

		public static (CostumeReleaseConditionType, string) GetReleaseCondition(MasterCostume3DDataModel targetCostume, UserCostume3DStatus status)
		{
			(CostumeReleaseConditionType, string) releaseCondition;
			(CostumeReleaseConditionType, string) tuple;
			try
			{
				if (string.IsNullOrEmpty(targetCostume.HowToObtain))
				{
					switch (status.Status)
					{
					default:
						throw new global::System.ArgumentOutOfRangeException($"unknown CostumeStatus : {status.Status}");
					case CostumeStatus.sale:
					{
						string item = WordingManager.Get("MSG_SALE_COSTUME_SHOP");
						tuple = default;
						tuple = (CostumeReleaseConditionType.None, item);
						goto end_IL_0006;
					}
					case CostumeStatus.forbidden:
						releaseCondition = GetReleaseCondition(targetCostume);
						goto IL_0170;
					case CostumeStatus.available:
						break;
					}
					goto IL_0190;
				}
				string howToObtain = targetCostume.HowToObtain;
				tuple = default;
				tuple = (CostumeReleaseConditionType.None, howToObtain);
				end_IL_0006:;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				goto IL_0190;
			}
			CostumeReleaseConditionType item2 = tuple.Item1;
			string item3 = tuple.Item2;
			CostumeReleaseConditionType item4 = item2;
			return new global::System.ValueTuple<CostumeReleaseConditionType, string>
			{
				Item1 = item4,
				Item2 = item3
			};
			IL_0170:
			CostumeReleaseConditionType item5 = releaseCondition.Item1;
			item3 = releaseCondition.Item2;
			item4 = item5;
			return new global::System.ValueTuple<CostumeReleaseConditionType, string>
			{
				Item1 = item4,
				Item2 = item3
			};
			IL_0190:
			string empty = string.Empty;
			(CostumeReleaseConditionType, string) tuple2 = default;
			tuple2 = (CostumeReleaseConditionType.None, empty);
			CostumeReleaseConditionType item6 = tuple2.Item1;
			item3 = tuple2.Item2;
			item4 = item6;
			return new global::System.ValueTuple<CostumeReleaseConditionType, string>
			{
				Item1 = item4,
				Item2 = item3
			};
		}

		public static (CostumeReleaseConditionType, string) GetReleaseCondition(MasterCostume3DDataModel targetCostume)
		{
			MasterCardCostume3D masterCardCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardCostume3D(targetCostume.Id);
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			string item;
			CostumeReleaseConditionType item2;
			if (masterCardCostume3D != null)
			{
				MasterCard masterCard = instance.GetMasterCard(masterCardCostume3D.cardId);
				item = string.Format(WordingManager.Get("MSG_CONDITION_GET_CARD"), masterCard.prefix, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId).FullName);
				item2 = CostumeReleaseConditionType.Card;
			}
			else
			{
				MasterCostume3DShopItem masterCostume3DShopItem = instance.GetMasterCostume3DShopItemMap().Values.FirstOrDefault((MasterCostume3DShopItem x) =>
				{
					MasterCostume3DDataModel masterCostume3DDataModel = targetCostume;
					if (x.headCostume3dId == masterCostume3DDataModel.Id)
					{
						return true;
					}
					MasterCostume3DDataModel masterCostume3DDataModel2 = targetCostume;
					return x.bodyCostume3dId == masterCostume3DDataModel2.Id;
				});
				if (masterCostume3DShopItem != null)
				{
					item = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterCostume3DShopItem.releaseConditionId).sentence;
					item2 = CostumeReleaseConditionType.CostumeShop;
				}
				else
				{
					item = string.Empty;
					item2 = CostumeReleaseConditionType.None;
				}
			}
			(CostumeReleaseConditionType, string) tuple = default;
			return (item2, item);
		}

		public static string GetReleaseConditionText(ref MasterReleaseCondition retMasterReleaseCondition, MasterCostume3DDataModel targetCostume, UserCostume3DStatus status)
		{
			retMasterReleaseCondition = null;
			string result;
			try
			{
				if (string.IsNullOrEmpty(targetCostume.HowToObtain))
				{
					switch (status.Status)
					{
					case CostumeStatus.sale:
						result = WordingManager.Get("MSG_SALE_COSTUME_SHOP");
						goto end_IL_0010;
					case CostumeStatus.forbidden:
						{
							MasterCardCostume3D masterCardCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardCostume3D(targetCostume.Id);
							if (masterCardCostume3D == null)
							{
								using (global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DShopItem>.ValueCollection.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DShopItemMap().Values.GetEnumerator())
								{
									while (true)
									{
										if (!enumerator.MoveNext())
										{
											result = null;
											goto end_IL_005b;
										}
										MasterCostume3DShopItem current = enumerator.Current;
										if (current.headCostume3dId != targetCostume.Id && current.bodyCostume3dId != targetCostume.Id)
										{
											continue;
										}
										result = (retMasterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(current.releaseConditionId)).sentence;
										break;
									}
									goto end_IL_0010;
								}
							}
							MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(masterCardCostume3D.cardId);
							result = string.Format(WordingManager.Get("MSG_CONDITION_GET_CARD"), masterCard.prefix, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId).FullName);
							goto end_IL_0010;
						}
						end_IL_005b:
						break;
					}
					goto IL_02f7;
				}
				result = targetCostume.HowToObtain;
				end_IL_0010:;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result = string.Empty;
				return result;
			}
			return result;
			IL_02f7:
			result = string.Empty;
			return result;
		}

		public static bool IsChangeableUnit(MasterGameCharacter masterGameCharacter)
		{
			return masterGameCharacter.SupportUnitType == SupportUnitType.full;
		}

		public static UserCharacterCostume3D GetWearingCostumeFromCard(MasterGameCharacter character, MasterCard card = null, bool ignoreFixCostumeAPI = false)
		{
			try
			{
				if (character == null)
				{
					throw new global::System.Exception("MasterGameCharacter is null.");
				}
				UserCharacterCostume3D userCharacterCostume3D = ((card == null) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(character.id, character.UnitType) : null);
				switch (character.SupportUnitType)
				{
				case SupportUnitType.full:
				{
					UnitType costumeFixUnit = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostumeFixUnit(character.id);
					userCharacterCostume3D = ((costumeFixUnit != UnitType.none && !ignoreFixCostumeAPI) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(character.id, costumeFixUnit) : ((card == null || card.SupportUnitType == UnitType.none) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(character.id, character.UnitType) : global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(character.id, card.SupportUnitType)));
					break;
				}
				case SupportUnitType.none:
				case SupportUnitType.unit:
					userCharacterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(character.id, character.UnitType);
					break;
				}
				if (userCharacterCostume3D == null)
				{
					throw new global::System.Exception("GetCharacterCostume3D return is null.");
				}
				return userCharacterCostume3D;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(21, UnitType.piapro);
			}
		}

		public static UserCharacterCostume3D GetWearingCostumeFromCard(MasterGameCharacter character, UnitType unitType)
		{
			try
			{
				UserCharacterCostume3D characterCostume3D;
				if (character != null)
				{
					SupportUnitType supportUnitType = character.SupportUnitType;
					if (supportUnitType != SupportUnitType.none)
					{
						if (supportUnitType == SupportUnitType.full)
						{
							characterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(character.id, unitType);
							goto IL_00f1;
						}
						if (supportUnitType != SupportUnitType.unit)
						{
							throw new global::System.Exception("GetCharacterCostume3D return is null.");
						}
					}
					characterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(character.id, character.UnitType);
				}
				else
				{
					throw new global::System.Exception("MasterGameCharacter is null.");
				}
				IL_00f1:
				if (characterCostume3D == null)
				{
					throw new global::System.Exception("GetCharacterCostume3D return is null.");
				}
				return characterCostume3D;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(21, UnitType.piapro);
			}
		}

		public static MasterCostume3D GetCostumeShopMainItem(MasterCostume3DShopItem shopItem)
		{
			MasterCostume3D masterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(shopItem.bodyCostume3dId);
			if (masterCostume3D != null)
			{
				return masterCostume3D;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(shopItem.headCostume3dId);
		}

		public static int GetDefaultCostumeId(int gameCharacterId, CostumePartType partType, UnitType unit)
		{
			foreach (MasterCostume3D value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DMap().Values)
			{
				if (!value.CostumePartType.Equals(partType) || !value.costume3dType.Equals(MasterCostume3DDataModel.CostumeType.DEFAULT.ToString(), global::System.StringComparison.OrdinalIgnoreCase) || value.characterId != gameCharacterId || global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(value.id, unit) == null)
				{
					continue;
				}
				return value.id;
			}
			return 0;
		}

		public static bool CheckNoneCostume(int costume3dId)
		{
			return None3dIds.Contains(costume3dId);
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterCostume3D> GetEnableCostume3DList(int gameCharacterId, UnitType partType)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCostume3D> list = new global::System.Collections.Generic.List<global::Sekai.MasterCostume3D>();
			long currentAt = TimeUtility.GetCurrentTimestamp();
			foreach (MasterCostume3D item in from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DMap().Values
				where global::Sekai.MVPlayer.MVSelectionSettings.IsCostumePublished(x, currentAt)
				orderby x.costume3dGroupId, x.seq
				select x)
			{
				if (item.characterId == gameCharacterId && item.CostumePartType == CostumePartType.head && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(item.id, partType) != null)
				{
					list.Add(item);
				}
			}
			return list;
		}

		public static void SafeGetBodyCostume(UserCharacterCostume3D userCostume3D, out MasterCostume3D costume3D, out MasterCostume3DModel costume3DModel)
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DDictionary().TryGetValue(userCostume3D.bodyCostume3dId, out costume3D))
			{
				costume3D = new MasterCostume3D();
			}
			costume3DModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(userCostume3D.bodyCostume3dId, userCostume3D.UnitType);
			if (costume3DModel == null)
			{
				costume3DModel = new MasterCostume3DModel();
				costume3DModel.assetbundleName = userCostume3D.characterId.ToString("00") + "/0001";
			}
		}

		public static void SafeGetHairCostume(UserCharacterCostume3D userCostume3D, out MasterCostume3D costume3D, out MasterCostume3DModel costume3DModel)
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DDictionary().TryGetValue(userCostume3D.hairCostume3dId, out costume3D))
			{
				costume3D = new MasterCostume3D();
			}
			costume3DModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(userCostume3D.hairCostume3dId, userCostume3D.UnitType);
			if (costume3DModel == null)
			{
				costume3DModel = new MasterCostume3DModel();
				costume3DModel.assetbundleName = userCostume3D.characterId.ToString("00") + "/0001";
			}
		}

		public static void SafeGetAccessoryCostume(UserCharacterCostume3D userCostume3D, out MasterCostume3D costume3D, out MasterCostume3DModel costume3DModel)
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DDictionary().TryGetValue(userCostume3D.headCostume3dId, out costume3D))
			{
				costume3D = new MasterCostume3D();
			}
			costume3DModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(userCostume3D.headCostume3dId, userCostume3D.UnitType);
			if (costume3DModel == null)
			{
				costume3DModel = new MasterCostume3DModel();
			}
		}

		public static string GetCostumeName(int resourceId)
		{
			string text = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(resourceId)?.name;
			if (text == null)
			{
				text = string.Empty;
			}
			return text;
		}

		public static string GetCostumeNameAndColor(int resourceId)
		{
			MasterCostume3D masterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(resourceId);
			return masterCostume3D.name + " " + masterCostume3D.colorName;
		}

		public static UserResource[] SortCostumeReward(UserResource[] costumes)
		{
			return (from x in costumes
				orderby global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(x.resourceId).partType == "head" descending, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(x.resourceId).id
				select x).ToArray();
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterCardCostume3D> SortCostumeReward(global::System.Collections.Generic.List<global::Sekai.MasterCardCostume3D> costumes)
		{
			return (from x in costumes
				orderby global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(x.costume3dId).partType == "head" descending, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(x.costume3dId).id
				select x).ToList();
		}

		public static string GetDesigner(MasterCostume3DShopItem item)
		{
			int num = item.headCostume3dId;
			if (num == 0)
			{
				num = item.bodyCostume3dId;
				if (num == 0)
				{
					return string.Empty;
				}
			}
			MasterCostume3DDataModel masterCostume3DDataModel = new MasterCostume3DDataModel(num);
			if (masterCostume3DDataModel == null)
			{
				return string.Empty;
			}
			if (!masterCostume3DDataModel.ExistsDesigner)
			{
				return string.Empty;
			}
			return masterCostume3DDataModel.Designer;
		}

		public static MasterCostume3D GetAvailableHeadCostume3D(int characterId, UnitType partType, int hairCostume3dId)
		{
			global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] notAvailablePatterns = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3dModelNotAvailablePatterns();
			return (from x in GetEnableCostume3DList(characterId, partType)
				where x.CostumePartType == CostumePartType.head && !notAvailablePatterns.Any((global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern xParameter) =>
				{
					MasterCostume3D masterCostume3D = x;
					if (xParameter.headCostume3dId == masterCostume3D.id)
					{
						return xParameter.hairCostume3dId == hairCostume3dId;
					}
					return false;
				})
				orderby x.id
				select x).FirstOrDefault();
		}
	}
}
