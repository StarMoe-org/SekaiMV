using System;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class MVOnlyDeckCacheData
	{
		private static MVOnlyDeckCacheData cache;

		[global::MessagePack.KeyAttribute("IsMusicVideoUseOnlyDeck")]
		public bool IsMusicVideoUseOnlyDeck { get; set; }

		[global::MessagePack.KeyAttribute("MVOnlyDeckCharacterDatas")]
		public MVOnlyDeckCharacterLocalData[] MVOnlyDeckCharacterDatas { get; set; }

		[global::MessagePack.KeyAttribute("MVOnlyDeckCostumeDatas")]
		public MVOnlyDeckCostumeLocalData[] MVOnlyDeckCostumeDatas { get; set; }

		[global::MessagePack.KeyAttribute("MVOnlyDeckFixCostume")]
		public MVOnlyDeckFixCostumeLocalData MVOnlyDeckFixCostume { get; set; }

		public MVOnlyDeckCacheData()
		{
			IsMusicVideoUseOnlyDeck = false;
			MVOnlyDeckCharacterDatas = SetupMVOnlyDeckCharacterDatas();
			MVOnlyDeckCostumeDatas = SetupMVOnlyDeckCostumeDatas();
			MVOnlyDeckFixCostume = new MVOnlyDeckFixCostumeLocalData(UnitType.none);
		}

		private void SetDefaultValueIfNeeded()
		{
			if (MVOnlyDeckCharacterDatas == null)
			{
				MVOnlyDeckCharacterDatas = SetupMVOnlyDeckCharacterDatas();
			}
			if (MVOnlyDeckCostumeDatas == null)
			{
				MVOnlyDeckCostumeDatas = SetupMVOnlyDeckCostumeDatas();
			}
			if (MVOnlyDeckFixCostume == null)
			{
				MVOnlyDeckFixCostume = new MVOnlyDeckFixCostumeLocalData(UnitType.none);
			}
			global::Sekai.MVPlayer.MVDeck.Widen(this); // SekaiMV: slots for the MVs with everybody on stage
		}

		public static MVOnlyDeckCharacterLocalData[] SetupMVOnlyDeckCharacterDatas()
		{
			MVOnlyDeckCharacterLocalData[] array = new MVOnlyDeckCharacterLocalData[6];
			if (array.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					MVOnlyDeckCharacterLocalData mVOnlyDeckCharacterLocalData = new MVOnlyDeckCharacterLocalData(num);
					if (mVOnlyDeckCharacterLocalData != null && !(mVOnlyDeckCharacterLocalData is MVOnlyDeckCharacterLocalData))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num2] = mVOnlyDeckCharacterLocalData;
					if (num2 + 1L >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}

		public static MVOnlyDeckCostumeLocalData[] SetupMVOnlyDeckCostumeDatas()
		{
			MVOnlyDeckCostumeLocalData[] array = new MVOnlyDeckCostumeLocalData[6];
			if (array.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = new MVOnlyDeckCostumeLocalData(num, UnitType.none);
					if (mVOnlyDeckCostumeLocalData != null && !(mVOnlyDeckCostumeLocalData is MVOnlyDeckCostumeLocalData))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num2] = mVOnlyDeckCostumeLocalData;
					if (num2 + 1L >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}

		public static void InitMVOnlyDeckCache()
		{
			MVOnlyDeckCacheData mVOnlyDeckCacheData = LoadFromStorage();
			mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas = SetupMVOnlyDeckCharacterDatas();
			mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas = SetupMVOnlyDeckCostumeDatas();
			mVOnlyDeckCacheData.IsMusicVideoUseOnlyDeck = false;
			mVOnlyDeckCacheData.MVOnlyDeckFixCostume = new MVOnlyDeckFixCostumeLocalData(UnitType.none);
			SaveToStorage(mVOnlyDeckCacheData);
		}

		public static void ResetMVOnlyDeckCostumeForMember(int memberIndex)
		{
			MVOnlyDeckCacheData mVOnlyDeckCacheData = LoadFromStorage();
			MVOnlyDeckCostumeLocalData[] array = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if (array[(nint)num2].memberIndex != memberIndex)
					{
						if (num3 + 1 >= num)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
						continue;
					}
					MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = new MVOnlyDeckCostumeLocalData(memberIndex, UnitType.none);
					if (mVOnlyDeckCostumeLocalData != null)
					{
						object obj = mVOnlyDeckCostumeLocalData;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
						{
							array[(nint)num2] = mVOnlyDeckCostumeLocalData;
							break;
						}
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num2] = mVOnlyDeckCostumeLocalData;
					break;
				}
			}
			SaveToStorage(mVOnlyDeckCacheData);
		}

		public UnitType GetMVOnlyDeckFixCostumeUnitType(MasterGameCharacter character, MasterCard card)
		{
			MVOnlyDeckCacheData mVOnlyDeckCacheData = LoadFromStorage();
			if (mVOnlyDeckCacheData.MVOnlyDeckFixCostume.IsValid)
			{
				MVOnlyDeckFixCostumeLocalData mVOnlyDeckFixCostumeLocalData = mVOnlyDeckCacheData.MVOnlyDeckFixCostume;
				if (mVOnlyDeckFixCostumeLocalData.characterId != character.id)
				{
					return GetUnitType(character, card);
				}
				return mVOnlyDeckFixCostumeLocalData.UnitType;
			}
			return GetUnitType(character, card);
		}

		public UnitType GetUnitType(MasterGameCharacter character, MasterCard card)
		{
			UnitType unitType;
			switch (character.SupportUnitType)
			{
			case SupportUnitType.unit:
				unitType = character.UnitType;
				break;
			case SupportUnitType.full:
				if (card == null)
				{
					unitType = character.UnitType;
					break;
				}
				unitType = card.SupportUnitType;
				if (unitType == UnitType.none)
				{
					unitType = character.UnitType;
				}
				break;
			default:
				unitType = UnitType.none;
				break;
			case SupportUnitType.none:
				unitType = character.UnitType;
				break;
			}
			return unitType;
		}

		public static MVOnlyDeckCacheData LoadFromStorage()
		{
			MVOnlyDeckCacheData mVOnlyDeckCacheData = cache;
			if (mVOnlyDeckCacheData == null)
			{
				MVOnlyDeckCacheData mVOnlyDeckCacheData2 = PersistentDataUtility.Load<MVOnlyDeckCacheData>();
				if (mVOnlyDeckCacheData2 == null)
				{
					mVOnlyDeckCacheData2 = new MVOnlyDeckCacheData();
				}
				mVOnlyDeckCacheData2.SetDefaultValueIfNeeded();
				cache = mVOnlyDeckCacheData2;
				mVOnlyDeckCacheData = cache;
			}
			return mVOnlyDeckCacheData;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		public static void DeleteSettings()
		{
			DeleteCache();
			SaveToStorage(null);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(MVOnlyDeckCacheData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static MVOnlyDeckCacheData SaveIsMusicVideoUseOnlyDeck(bool isMusicVideoUseOnlyDeck)
		{
			MVOnlyDeckCacheData mVOnlyDeckCacheData = LoadFromStorage();
			MVOnlyDeckCharacterLocalData[] array = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas;
			MVOnlyDeckCostumeLocalData[] array2 = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
			DeleteCache();
			MVOnlyDeckCacheData mVOnlyDeckCacheData2 = LoadFromStorage();
			mVOnlyDeckCacheData2.IsMusicVideoUseOnlyDeck = isMusicVideoUseOnlyDeck;
			bool flag = PersistentDataUtility.Save(mVOnlyDeckCacheData2);
			MVOnlyDeckCacheData mVOnlyDeckCacheData3 = LoadFromStorage();
			mVOnlyDeckCacheData3.MVOnlyDeckCharacterDatas = array;
			mVOnlyDeckCacheData3.MVOnlyDeckCostumeDatas = array2;
			return mVOnlyDeckCacheData3;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static MVOnlyDeckCacheData SaveMVOnlyDeckCacheData(MVOnlyDeckFixCostumeLocalData mvOnlyDeckFixCostume)
		{
			MVOnlyDeckCacheData mVOnlyDeckCacheData = LoadFromStorage();
			MVOnlyDeckCharacterLocalData[] array = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas;
			MVOnlyDeckCostumeLocalData[] array2 = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
			DeleteCache();
			MVOnlyDeckCacheData mVOnlyDeckCacheData2 = LoadFromStorage();
			mVOnlyDeckCacheData2.MVOnlyDeckFixCostume = mvOnlyDeckFixCostume;
			bool flag = PersistentDataUtility.Save(mVOnlyDeckCacheData2);
			MVOnlyDeckCacheData mVOnlyDeckCacheData3 = LoadFromStorage();
			mVOnlyDeckCacheData3.MVOnlyDeckCharacterDatas = array;
			mVOnlyDeckCacheData3.MVOnlyDeckCostumeDatas = array2;
			return mVOnlyDeckCacheData3;
		}
	}
}
