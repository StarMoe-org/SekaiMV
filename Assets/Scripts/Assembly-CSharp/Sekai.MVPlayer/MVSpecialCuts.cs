using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// 特殊镜头, the game's アナザーカット: a shot of one member in a song, shown when that member stands on the stage with the
	/// card of another3dmvCutIns at full master rank (DeckUtility.CollectValidAnotherCutInSettingsDeck). Every card here has
	/// that rank, so all that is left is the card: the live gets it, the saved slots keep theirs.
	/// </summary>
	public static class MVSpecialCuts
	{
		private const string Pref = "SPECIAL_CUTS";

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		public static bool Enabled
		{
			get => PlayerPrefs.GetInt(Pref, 1) == 1;
			set
			{
				if (value == Enabled) return;
				PlayerPrefs.SetInt(Pref, value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		/// <summary>The cards that bring a special cut in this song, in the game's order.</summary>
		public static List<MasterCard> Cards(int musicId)
		{
			return M.GetAnother3DMVCutInsByMusicId(musicId).OrderBy(x => x.cutInNo).Select(x => M.GetMasterCard(x.cardId)).Where(c => c != null).ToList();
		}

		/// <summary>The member a card stands for: a virtual singer in the card's unit version.</summary>
		private static bool IsFor(MasterCard card, int characterId, UnitType unit)
		{
			if (card.characterId != characterId) return false;
			MasterGameCharacter character = M.GetMasterGameCharacter(characterId);
			return character != null && (character.SupportUnitType != SupportUnitType.full || MVDeck.DeckUnit(character, card) == unit);
		}

		/// <summary>The card a slot plays this song with.</summary>
		public static int CardFor(int musicId, MVOnlyDeckCharacterLocalData slot)
		{
			if (!Enabled) return slot.cardId;
			UnitType unit = CP.TextUtility.StringToEnum(slot.unit, UnitType.none);
			MasterCard card = Cards(musicId).FirstOrDefault(c => IsFor(c, slot.characterId, unit));
			return card != null ? card.id : slot.cardId;
		}

		/// <summary>The cards of the MV's own members.</summary>
		public static List<MasterCard> OriginalCards(int musicId)
		{
			List<MasterMusicVideoCharacter> members = MVDeck.OriginalMembers(musicId);
			return Cards(musicId).Where(card => members.Any(m => IsFor(card, M.GameCharacterUnitId2GameCharacterId(m.gameCharacterUnitId), M.GameCharacterUnitId2UnitType(m.gameCharacterUnitId)))).ToList();
		}

		/// <summary>Puts them into the deck the live checks; with the MV's own members the slots are not who stands on the stage.</summary>
		public static void AddOriginalCards(int musicId, List<int> deck)
		{
			if (!Enabled) return;
			List<MasterCard> cards = OriginalCards(musicId);
			for (int i = 0; i < cards.Count; i++)
			{
				if (i < deck.Count) deck[i] = cards[i].id;
				else deck.Add(cards[i].id);
			}
		}

		/// <summary>The cards whose shots the lineup will show.</summary>
		public static List<MasterCard> Shown(int musicId, bool originalMember)
		{
			if (originalMember) return OriginalCards(musicId);
			MVOnlyDeckCharacterLocalData[] slots = MVDeck.Slots;
			return Cards(musicId).Where(card => slots.Take(MVDeck.SlotCount(musicId)).Any(s => s.cardId != 0 && IsFor(card, s.characterId, CP.TextUtility.StringToEnum(s.unit, UnitType.none)))).ToList();
		}
	}
}
