using System.Collections.Generic;
using CP;
using Sekai.Core;

namespace Sekai
{
	public class LiveCharacterModelData
	{
		private static readonly string FACE_COMMON_BUNDLE = "live_pv/model/characterv2/face/common";

		private static readonly string SHADER_BUNDLE = "shader/live";

		public MasterCharacter3D Character3D { get; set; }

		public MasterGameCharacter Character { get; set; }

		public MasterCard Card { get; set; }

		public MasterCostume3DDataModel HairCostume { get; set; }

		public MasterCostume3DModel HairCostumeModel { get; set; }

		public MasterCostume3DDataModel BodyCostume { get; set; }

		public MasterCostume3DModel BodyCostumeModel { get; set; }

		public MasterCostume3DDataModel AccessoryCostume { get; set; }

		public MasterCostume3DModel AccessoryCostumeModel { get; set; }

		public bool IsSameHeight { get; set; }

		/// <summary>SekaiMV: another character's hair to wear; null for the own.</summary>
		public global::Sekai.MVPlayer.MVHairSwapSpec HairSwap { get; set; }

		public LiveCharacterModelData(int characterId, int cardId = 0)
		{
			Character = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(characterId);
			MasterCard card;
			MasterGameCharacter character;
			if (cardId != 0)
			{
				card = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
				character = Character;
			}
			else
			{
				character = Character;
				card = null;
			}
			SetCostumeParts(CostumeUtility.GetWearingCostumeFromCard(character, card));
		}

		public LiveCharacterModelData(int characterId, UnitType unitType)
		{
			Character = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(characterId);
			SetCostumeParts(CostumeUtility.GetWearingCostumeFromCard(Character, unitType));
		}

		private void SetCostumeParts(UserCharacterCostume3D userCharacterLiveCostume)
		{
			if (userCharacterLiveCostume != null && Character != null)
			{
				CostumeUtility.SafeGetBodyCostume(userCharacterLiveCostume, out var costume3D, out var costume3DModel);
				BodyCostume = new MasterCostume3DDataModel(costume3D);
				BodyCostumeModel = costume3DModel;
				CostumeUtility.SafeGetHairCostume(userCharacterLiveCostume, out var costume3D2, out var costume3DModel2);
				HairCostume = new MasterCostume3DDataModel(costume3D2);
				HairCostumeModel = costume3DModel2;
				CostumeUtility.SafeGetAccessoryCostume(userCharacterLiveCostume, out var costume3D3, out var costume3DModel3);
				AccessoryCostume = new MasterCostume3DDataModel(costume3D3);
				AccessoryCostumeModel = costume3DModel3;
			}
			else
			{
				global::CP.LogUtility.LogError("キャラクター情報か、コスチューム情報がないためデフォルト設定で初期化を行います。");
				HairCostume = new MasterCostume3DDataModel();
				HairCostumeModel = new MasterCostume3DModel();
				HairCostumeModel.assetbundleName = "0001";
				BodyCostume = new MasterCostume3DDataModel();
				BodyCostumeModel = new MasterCostume3DModel();
				BodyCostumeModel.assetbundleName = "0001";
				AccessoryCostume = null;
				AccessoryCostumeModel = null;
			}
		}

		public LiveCharacterModelData(int characterId, UnitType unitType, int bodyCostume3DId, int hairCostume3DId, int accessoryCostume3DId, bool isSameHeight = false, int cardId = 0)
		{
			Character = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(characterId);
			// SekaiMV: a saved costume of another region may not be there now.
			UserCharacterCostume3D wearable = global::Sekai.MVPlayer.MVWardrobe.Wearable(characterId, unitType.ToString(), accessoryCostume3DId, hairCostume3DId, bodyCostume3DId);
			bodyCostume3DId = wearable.bodyCostume3dId;
			hairCostume3DId = wearable.hairCostume3dId;
			accessoryCostume3DId = wearable.headCostume3dId;
			BodyCostume = new MasterCostume3DDataModel(bodyCostume3DId);
			BodyCostumeModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(BodyCostume.Id, unitType);
			HairCostume = new MasterCostume3DDataModel(hairCostume3DId);
			HairCostumeModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(HairCostume.Id, unitType);
			AccessoryCostume = new MasterCostume3DDataModel(accessoryCostume3DId);
			AccessoryCostumeModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(AccessoryCostume.Id, unitType);
			IsSameHeight = isSameHeight;
			if (cardId != 0)
			{
				Card = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
			}
		}

		public LiveCharacterModelData(int characterId, int bodyCostume3DId, UnitType bodyModelUnit, int hairCostume3DId, UnitType hairModelUnit, int accessoryCostume3DId, UnitType accessoryModelUnit, bool isSameHeight = false)
		{
			Character = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(characterId);
			BodyCostume = new MasterCostume3DDataModel(bodyCostume3DId);
			BodyCostumeModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(BodyCostume.Id, bodyModelUnit);
			HairCostume = new MasterCostume3DDataModel(hairCostume3DId);
			HairCostumeModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(HairCostume.Id, hairModelUnit);
			AccessoryCostume = new MasterCostume3DDataModel(accessoryCostume3DId);
			AccessoryCostumeModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(AccessoryCostume.Id, accessoryModelUnit);
			IsSameHeight = isSameHeight;
		}

		public LiveCharacterModelData(MasterCharacter3D masterCharacter3D, bool isSameHeight = false)
		{
			Character3D = masterCharacter3D;
			UnitType unitType = masterCharacter3D.GetUnitType();
			Character = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCharacter3D.characterId);
			BodyCostume = new MasterCostume3DDataModel(masterCharacter3D.bodyCostume3dId);
			BodyCostumeModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(BodyCostume.Id, unitType);
			HairCostume = new MasterCostume3DDataModel(masterCharacter3D.hairCostume3dId);
			HairCostumeModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(HairCostume.Id, unitType);
			AccessoryCostume = new MasterCostume3DDataModel(masterCharacter3D.headCostume3dId);
			AccessoryCostumeModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(AccessoryCostume.Id, unitType);
			IsSameHeight = isSameHeight;
		}

		public LiveCharacterModelData(global::Sekai.Core.CharacterInfo characterInfo)
		{
			int num;
			if (characterInfo.Id < 27)
			{
				num = characterInfo.Id;
			}
			else
			{
				if (characterInfo.Id >= 32)
				{
					global::CP.LogUtility.LogError($"範囲外のキャラクターIDを検出しました. {characterInfo.Id}");
				}
				num = 21;
			}
			Character = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(num);
			UserCharacterCostume3D costumeParts;
			if (num == 21)
			{
				MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(characterInfo.Id);
				costumeParts = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(21, masterGameCharacterUnit.UnitType);
			}
			else
			{
				costumeParts = CostumeUtility.GetWearingCostumeFromCard(Character);
			}
			SetCostumeParts(costumeParts);
		}

		public LiveCharacterModelData(MasterGameCharacter character, string hairAssetbundleName, string bodyAssetbundleName, string accessoryAssetbundleName, string colorAssetbundleName = null)
		{
			Character = character;
			HairCostume = new MasterCostume3DDataModel();
			HairCostumeModel = new MasterCostume3DModel();
			HairCostumeModel.assetbundleName = hairAssetbundleName;
			HairCostumeModel.colorAssetbundleName = colorAssetbundleName;
			BodyCostume = new MasterCostume3DDataModel();
			BodyCostumeModel = new MasterCostume3DModel();
			BodyCostumeModel.assetbundleName = bodyAssetbundleName;
			if (!string.IsNullOrEmpty(colorAssetbundleName))
			{
				string liveCharacterColorTextureName = AssetBundleNames.GetLiveCharacterColorTextureName(Character, bodyAssetbundleName, colorAssetbundleName);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(liveCharacterColorTextureName))
				{
					BodyCostumeModel.colorAssetbundleName = colorAssetbundleName;
				}
			}
			AccessoryCostume = new MasterCostume3DDataModel();
			AccessoryCostumeModel = new MasterCostume3DModel();
			AccessoryCostumeModel.assetbundleName = accessoryAssetbundleName;
			if (!string.IsNullOrEmpty(accessoryAssetbundleName))
			{
				int length = accessoryAssetbundleName.Length;
				AccessoryCostumeModel.part = accessoryAssetbundleName.Substring(length + -3);
			}
			if (!string.IsNullOrEmpty(colorAssetbundleName))
			{
				string liveHeadOptionalColorTextureName = AssetBundleNames.GetLiveHeadOptionalColorTextureName(accessoryAssetbundleName, colorAssetbundleName);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(liveHeadOptionalColorTextureName))
				{
					AccessoryCostumeModel.colorAssetbundleName = colorAssetbundleName;
				}
			}
		}

		public LiveCharacterModelData DeepCopy()
		{
			MasterGameCharacter masterGameCharacter = Character;
			MasterCostume3DDataModel masterCostume3DDataModel = BodyCostume;
			int id = masterGameCharacter.id;
			int id2 = masterCostume3DDataModel.Id;
			MasterCostume3DModel masterCostume3DModel = BodyCostumeModel;
			MasterCostume3DDataModel masterCostume3DDataModel2 = HairCostume;
			UnitType unit = masterCostume3DModel.Unit;
			int id3 = masterCostume3DDataModel2.Id;
			MasterCostume3DModel masterCostume3DModel2 = HairCostumeModel;
			return new LiveCharacterModelData(accessoryCostume3DId: AccessoryCostume.Id, characterId: id, bodyCostume3DId: id2, bodyModelUnit: unit, hairCostume3DId: id3, hairModelUnit: masterCostume3DModel2.Unit, accessoryModelUnit: AccessoryCostumeModel.Unit, isSameHeight: IsSameHeight)
			{
				HairSwap = HairSwap?.Clone()
			};
		}

		public global::System.Collections.Generic.List<string> GetAssetBundleNames()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			MasterCostume3DModel masterCostume3DModel = AccessoryCostumeModel;
			if (masterCostume3DModel.HeadCostume3dAssetbundleType == HeadCostume3dAssetbundleType.head_and_hair)
			{
				bool flag = string.IsNullOrEmpty(masterCostume3DModel.assetbundleName);
				masterCostume3DModel = AccessoryCostumeModel;
				if (!flag)
				{
					string liveCharacterFaceModelName = AssetBundleNames.GetLiveCharacterFaceModelName(masterCostume3DModel.assetbundleName, masterCostume3DModel.HeadCostume3dAssetbundleType);
					string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(liveCharacterFaceModelName);
					if (dependencies.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							string text = dependencies[(nint)num];
							if (!text.Equals(FACE_COMMON_BUNDLE) && !text.Equals(SHADER_BUNDLE))
							{
								list.Add(text);
							}
							if (num2 + 1 >= dependencies.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
						list.Add(liveCharacterFaceModelName);
					}
					else
					{
						list.Add(liveCharacterFaceModelName);
					}
					goto IL_0336;
				}
			}
			if (!string.IsNullOrEmpty(masterCostume3DModel.assetbundleName))
			{
				list.Add(AssetBundleNames.GetLiveHeadOptionalModelName(AccessoryCostumeModel.assetbundleName));
				if (!string.IsNullOrEmpty(AccessoryCostumeModel.colorAssetbundleName))
				{
					MasterCostume3DModel masterCostume3DModel2 = AccessoryCostumeModel;
					list.Add(AssetBundleNames.GetLiveHeadOptionalColorTextureName(masterCostume3DModel2.assetbundleName, masterCostume3DModel2.colorAssetbundleName));
				}
			}
			MasterCostume3DModel masterCostume3DModel3 = HairCostumeModel;
			list.Add(AssetBundleNames.GetLiveCharacterFaceModelName(masterCostume3DModel3.assetbundleName, AccessoryCostumeModel.HeadCostume3dAssetbundleType));
			IL_0336:
			list.Add(AssetBundleNames.GetLiveCharacterBodyModelName(Character, BodyCostumeModel.assetbundleName));
			if (!string.IsNullOrEmpty(BodyCostumeModel.colorAssetbundleName))
			{
				MasterCostume3DModel masterCostume3DModel4 = BodyCostumeModel;
				list.Add(AssetBundleNames.GetLiveCharacterColorTextureName(Character, masterCostume3DModel4.assetbundleName, masterCostume3DModel4.colorAssetbundleName));
			}
			if (HairSwap != null && HairSwap.IsActive)
			{
				string donorFaceBundle = HairSwap.ResolveDonorFaceBundleName();
				if (!string.IsNullOrEmpty(donorFaceBundle))
				{
					string[] donorDeps = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(donorFaceBundle);
					if (donorDeps != null)
					{
						for (int i = 0; i < donorDeps.Length; i++)
						{
							string dep = donorDeps[i];
							if (!string.IsNullOrEmpty(dep) && !dep.Equals(FACE_COMMON_BUNDLE) && !dep.Equals(SHADER_BUNDLE) && !list.Contains(dep))
							{
								list.Add(dep);
							}
						}
					}
					if (!list.Contains(donorFaceBundle))
					{
						list.Add(donorFaceBundle);
					}
				}
			}
			return list;
		}
	}
}
