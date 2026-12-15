using System;
using System.Text;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCardInfoView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CardFrameView cardFrameView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rarityParent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform costumeParent;

		[global::UnityEngine.SerializeField]
		private DeckCostumeCell deckCostumeCell;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] rarityImages;

		[global::UnityEngine.SerializeField]
		private UIPartsCardAttributeView attributeView;

		[global::UnityEngine.SerializeField]
		private UIPartsMasterLevel masterLvView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform paramTextParent;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh paramText;

		public global::UnityEngine.RectTransform RarityParent => rarityParent;

		public UIPartsMasterLevel MasterLvView => masterLvView;

		public void SetActiveFrame(bool active)
		{
			if (cardFrameView != null)
			{
				cardFrameView.SetActiveFrame(active);
			}
		}

		public void SetActiveMasterLv(bool active)
		{
			if (!(masterLvView == null) && masterLvView.gameObject.activeSelf != active)
			{
				masterLvView.gameObject.SetActive(active);
			}
		}

		public void SetActiveAttribute(bool active)
		{
			if (!(attributeView == null) && attributeView.ActiveSelf != active)
			{
				UIPartsCardAttributeView uIPartsCardAttributeView = attributeView;
				if (active)
				{
					uIPartsCardAttributeView.Show();
				}
				else
				{
					uIPartsCardAttributeView.Hide();
				}
			}
		}

		public void SetActiveRarity(bool active)
		{
			if (!(rarityParent == null) && rarityParent.gameObject.activeSelf != active)
			{
				rarityParent.gameObject.SetActive(active);
			}
		}

		public void SetActiveCostume(bool active)
		{
			if (!(costumeParent == null) && costumeParent.gameObject.activeSelf != active)
			{
				costumeParent.gameObject.SetActive(active);
			}
		}

		public void SetActiveParamText(bool active)
		{
			if (!(paramTextParent == null) && paramTextParent.gameObject.activeSelf != active)
			{
				paramTextParent.gameObject.SetActive(active);
			}
		}

		public void Refresh(int cardId, bool isSpecialTraining, UIPartsMasterLevel.Size masterLvViewSize, int masterLvValue, int cardLv)
		{
			Refresh(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId), isSpecialTraining, masterLvViewSize, masterLvValue, WordingManager.Get("WORD_LV") + (int)cardLv);
		}

		public void Refresh(MasterCard masterCardInfo, bool isSpecialTraining)
		{
			if (cardFrameView != null)
			{
				cardFrameView.RefreshFrame(masterCardInfo.RarityType);
			}
			RefreshRarity(masterCardInfo.RarityType, isSpecialTraining);
			if (attributeView != null)
			{
				attributeView.Setup(masterCardInfo.AttributeType);
			}
			SetActiveMasterLv(active: false);
			SetActiveParamText(active: false);
		}

		public void Refresh(MasterCard masterCardInfo, bool isSpecialTraining, UIPartsMasterLevel.Size masterLvViewSize, int masterLvValue)
		{
			Refresh(masterCardInfo, isSpecialTraining);
			SetActiveMasterLv(active: true);
			RefreshMasterLv(masterLvViewSize, masterLvValue);
		}

		public void Refresh(MasterCard masterCardInfo, bool isSpecialTraining, UIPartsMasterLevel.Size masterLvViewSize, int masterLvValue, string paramText)
		{
			Refresh(masterCardInfo, isSpecialTraining, masterLvViewSize, masterLvValue);
			SetActiveParamText(active: true);
			RefreshParamText(paramText);
		}

		public void RefreshRarity(CardRarityType rarity, bool isSpecialTrainig)
		{
			if (rarityImages.Length == 0)
			{
				return;
			}
			if (rarity != CardRarityType.undefined)
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("rarity");
				global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(GetRaritySuffixName(rarity, isSpecialTrainig));
				int activeRarityIconCount = CardUtility.GetActiveRarityIconCount(rarity);
				global::Sekai.UI.CustomImage[] array = rarityImages;
				int num = 4;
				long num2 = 4L;
				while (true)
				{
					int num3 = array.Length;
					if (num + -4 >= num3)
					{
						return;
					}
					if ((uint)(num + -4) >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)(num2 + -4L)].gameObject.SetActive(num + -4 < activeRarityIconCount);
					global::Sekai.UI.CustomImage[] array2 = rarityImages;
					if ((uint)(num + -4) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array2[(nint)(num2 + -4L)].gameObject.activeSelf)
					{
						global::Sekai.UI.CustomImage[] array3 = rarityImages;
						if ((uint)(num + -4) >= (uint)array3.Length)
						{
							break;
						}
						array3[(nint)(num2 + -4L)].SpriteName = stringBuilder.ToString();
					}
					array = rarityImages;
					num++;
					num2++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			global::CP.LogUtility.LogError($"無効なレアリティです レアリティアイコン画像を取得できません [{CardRarityType.undefined}] [SpecialTrainig: {isSpecialTrainig}]");
		}

		public void RefreshMasterLv(UIPartsMasterLevel.Size size, int lv)
		{
			if (!(masterLvView == null))
			{
				masterLvView.Setup(size, lv);
			}
		}

		public void RefreshParamText(string value)
		{
			if (!(paramText == null))
			{
				paramText.text = value;
			}
		}

		public void SetThumbnails(DeckCostumeCell.CellData cellData)
		{
			deckCostumeCell.Setup(cellData);
		}

		private static string GetRaritySuffixName(CardRarityType rarityType, bool isSpecialTraining)
		{
			if ((uint)(rarityType + -1) >= 4u)
			{
				if (rarityType == CardRarityType.rarity_birthday)
				{
					return "_birthday";
				}
				return string.Empty;
			}
			return (!isSpecialTraining) ? "_star_normal" : "_star_afterTraining";
		}
	}
}
