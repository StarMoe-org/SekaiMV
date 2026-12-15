using System;
using System.Text;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai
{
	public class DeckCardView : DeckCardViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage cardImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameMaskImage;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("cardView")]
		private UIPartsCardInfoView cardInfoView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject parentDeckObject;

		private MasterGameCharacter masterGameCharacter;

		public bool IgnoreUserCardOnInitializeImage { get; set; }

		public global::UnityEngine.GameObject DeckObject => parentDeckObject;

		public override void Setup(CardDeckCutOutViewDataBase data, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onClick = null, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onLongPress = null)
		{
			base.Setup(data, onClick, onLongPress);
			if (!viewData.ExistsCard())
			{
				return;
			}
			if (viewData.MasterCard != null)
			{
				SetupCardImage();
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = viewData;
				cardInfoView.Refresh(masterLvValue: cardDeckCutOutViewDataBase.MasterLv, isSpecialTraining: cardDeckCutOutViewDataBase.IsTraining, masterCardInfo: cardDeckCutOutViewDataBase.MasterCard, masterLvViewSize: UIPartsMasterLevel.Size.L);
				UpdateLvDisplay();
				SetActiveRarity(active: true);
				masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(viewData.MasterCard.characterId);
				return;
			}
			object[] array = new object[1];
			object obj = viewData.CardId;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("Not found Master Card. cardId{0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("Not found Master Card. cardId{0}", array);
			}
		}

		public void UpdateLvDisplay()
		{
			if (viewData != null)
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				int lv = viewData.Lv;
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(WordingManager.Get("WORD_LV"));
				if (lv <= 9)
				{
					global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append("  ");
				}
				global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append(lv);
				cardInfoView.RefreshParamText(stringBuilder.ToString());
				cardInfoView.SetActiveParamText(active: true);
			}
		}

		public void SetActiveFrame(bool active)
		{
			SetActiveFrameMask(active);
			cardInfoView.SetActiveFrame(active);
		}

		public void SetActiveFrameMask(bool active)
		{
			if (frameMaskImage != null)
			{
				frameMaskImage.enabled = active;
			}
		}

		public void SetActiveSelectFrame(bool active)
		{
			cardInfoView.SetActiveFrame(active);
		}

		public void SetActiveRarity(bool active)
		{
			cardInfoView.SetActiveRarity(active);
			if (active)
			{
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = viewData;
				MasterCard masterCard = cardDeckCutOutViewDataBase.MasterCard;
				cardInfoView.RefreshRarity(isSpecialTrainig: cardDeckCutOutViewDataBase.IsTraining, rarity: masterCard.RarityType);
			}
		}

		public void SetActiveAttribute(bool active)
		{
			cardInfoView.SetActiveAttribute(active);
		}

		public void SetActiveMasterLv(bool active)
		{
			cardInfoView.SetActiveMasterLv(active);
		}

		public void SetActiveLv(bool active)
		{
			cardInfoView.SetActiveParamText(active);
		}

		public void SetActiveCostume(bool active)
		{
			cardInfoView.SetActiveCostume(active);
		}

		public void SetActive(bool isActive)
		{
			((!(parentDeckObject != null)) ? gameObject : parentDeckObject).SetActive(isActive);
		}

		public void SetDisplayThumbnailType(bool isCostume)
		{
			cardInfoView.SetActiveParamText(!isCostume);
			cardInfoView.SetActiveMasterLv(!isCostume);
			bool flag = viewData.ExistsCard();
			UIPartsCardInfoView uIPartsCardInfoView = cardInfoView;
			if (uIPartsCardInfoView is null)
			{
				throw new global::System.NullReferenceException();
			}
			uIPartsCardInfoView.SetActiveCostume(flag && isCostume);
		}

		public void SetupCostumeInfo(bool isMVOnlyDeck)
		{
			MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
			DeckCostumeCell.CellData cellData = new DeckCostumeCell.CellData();
			MVOnlyDeckCostumeLocalData mvOnlyDeckCostumeLocalData;
			if (isMVOnlyDeck)
			{
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = viewData;
				mvOnlyDeckCostumeLocalData = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas[cardDeckCutOutViewDataBase.MemberIndex];
			}
			else
			{
				mvOnlyDeckCostumeLocalData = null;
			}
			cellData.mvOnlyDeckCostumeLocalData = mvOnlyDeckCostumeLocalData;
			cellData.MasterGameCharacter = masterGameCharacter;
			cellData.MasterCard = viewData.MasterCard;
			cellData.OnClick = (MasterGameCharacter gameCharacter, CostumePartType partType) =>
			{
				OnClickCostumeSelect(gameCharacter, partType, isMVOnlyDeck);
			};
			cardInfoView.SetThumbnails(cellData);
		}

		private void OnClickCostumeSelect(MasterGameCharacter masterGameCharacter, CostumePartType partType, bool isMVOnlyDeck)
		{
			ScreenLayerLiveCostumeSelect.BootData bootData = new ScreenLayerLiveCostumeSelect.BootData();
			bootData.CharacterId = masterGameCharacter.id;
			MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
			MasterCard masterCard = viewData.MasterCard;
			bootData.UnitType = ((!isMVOnlyDeck) ? CostumeUtility.GetWearingCostumeFromCard(masterGameCharacter, masterCard).UnitType : mVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(masterGameCharacter, masterCard));
			bootData.CostumePartType = partType;
			bootData.IsMVOnlyDeckEdit = isMVOnlyDeck;
			bootData.MVOnlyDeckMemberIndex = viewData.MemberIndex;
			ScreenManager.Instance.BootArgObject = bootData;
			ScreenManager.Instance.PushUIScreen(MenuScreenType.LiveCostumeSelect);
		}

		private void SetupCardImage()
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(AssetBundleNames.GetMemberCutOutName(viewData.MasterCard.assetbundleName));
			if (assetBundleLoader == null)
			{
				return;
			}
			UserCard userCard = viewData.UserCard;
			global::Sekai.UI.CustomImage customImage;
			string memberCutoutFileName;
			if (userCard != null)
			{
				if (IgnoreUserCardOnInitializeImage)
				{
					customImage = cardImage;
					memberCutoutFileName = AssetBundleNames.GetMemberCutoutFileName(viewData.IsIllustNormal ? "original" : "special_training");
				}
				else
				{
					customImage = cardImage;
					memberCutoutFileName = AssetBundleNames.GetMemberCutoutFileName(userCard);
				}
			}
			else
			{
				customImage = cardImage;
				memberCutoutFileName = AssetBundleNames.GetMemberCutoutFileName(viewData.IsIllustNormal ? "original" : "special_training");
			}
			customImage.sprite = assetBundleLoader.LoadResourceMultipleSprite(memberCutoutFileName, "deck");
		}
	}
}
