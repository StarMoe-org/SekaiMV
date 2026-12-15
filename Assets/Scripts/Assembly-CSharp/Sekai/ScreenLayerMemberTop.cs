using Cysharp.Threading.Tasks;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Extensions.Mixin;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMemberTop : ScreenLayerMemberTopBase, global::Sekai.Extensions.Mixin.CharacterRankMixin
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton deckEditButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton growthButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton liveCostumeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton characterRankButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton cardListButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage badge;

		private ReadHistoryData historyData;

		protected override void OnInitComponent()
		{
			// SekaiMV: the member page keeps the costumes. Card training, the character rank pages and the card list are not
			// part of this app, so their buttons and the rank badge are off; the deck entry is off too (2026-12-13, the user:
			// decks are edited on the MV confirm screen only).
			badge.enabled = false;
			SetCallback();
			deckEditButton.gameObject.SetActive(value: false);
			growthButton.gameObject.SetActive(value: false);
			characterRankButton.gameObject.SetActive(value: false);
			cardListButton.gameObject.SetActive(value: false);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupBadge()
		{
			badge.enabled = false;
			historyData = this.LoadReadHistory();
			global::Sekai.Extensions.Mixin.CharacterRankExtentions.Setting setting = new global::Sekai.Extensions.Mixin.CharacterRankExtentions.Setting
			{
				Number = await this.CharacterRankBadgeSumAsync(),
				IsCheckDisplay = false
			};
			if (this.CheckHistory(historyData, setting))
			{
				this.SaveHistory(historyData, setting);
				historyData = this.LoadReadHistory();
			}
			CharacterRankBadgeSetting characterRankBadge = historyData.CharacterRankBadge;
			badge.enabled = characterRankBadge.IsDisplay;
		}

		private void SetCallback()
		{
			deckEditButton.RemoveAllAndAddListener(OnClickDeckEdit);
			growthButton.RemoveAllAndAddListener(OnClickGrowth);
			liveCostumeButton.RemoveAllAndAddListener(OnClickLiveCostume);
			characterRankButton.RemoveAllAndAddListener(OnClickCharacterRank);
			cardListButton.RemoveAllAndAddListener(OnClickCardList);
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		private void OnClickDeckEdit()
		{
			ScreenLayerDeckEdit.BootData bootData = new ScreenLayerDeckEdit.BootData();
			bootData.DeckType = global::Sekai.Constants.DeckType.MainDeck;
			bootData.StartChapterNo = null;
			ScreenManager.Instance.PushUIScreen(MenuScreenType.DeckEdit, bootData);
		}

		private void OnClickCardList()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.CardList);
		}

		private void OnClickGrowth()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.PracticeCardSelect);
		}

		private void OnClickLiveCostume()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.LiveCostumeCharacterSelect);
		}

		private void OnClickCharacterRank()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.CharacterContentsSelect);
			historyData = this.AlreadyReadHistory(historyData);
		}

		private void OnClickCharacterProfile()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.CharacterProfileCharacterSelect);
		}
	}
}
