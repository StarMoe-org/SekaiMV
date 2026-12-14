using System.Collections.Generic;
using System.Linq;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The game's MV-only deck (MVOnlyDeckCacheData, saved on this machine) as the player's character slots.
	/// Each slot is a character, the unit version it wears and a card; the costume per slot is edited in the game's costume screen.
	/// </summary>
	public static class MVDeck
	{
		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		/// <summary>
		/// The MV's own members, in the game's order for the current default music type.
		/// Source: MusicVideoConfirmContent.SetupVocalView (MusicUtility.TryGetMusicVideoCharactersFrom with ApplicationLocalSettings.DefaultMusicType).
		/// </summary>
		public static List<MasterMusicVideoCharacter> OriginalMembers(int musicId)
		{
			MasterMusicAll music = M.GetMasterMusicAll(musicId);
			if (music == null || !MusicUtility.TryGetMusicVideoCharactersFrom(music, ApplicationLocalSettings.LoadFromStorage().DefaultMusicType, out List<MasterMusicVideoCharacter> list))
			{
				return new List<MasterMusicVideoCharacter>();
			}
			return list;
		}

		/// <summary>Six members when the MV has more than five (MusicVideoConfirmContent.SetupVocalView: IsActiveMvDeck = videoCharacters.Count > 5).</summary>
		public static bool Is6MemberMv(int musicId)
		{
			return OriginalMembers(musicId).Count > 5;
		}

		public static int SlotCount(int musicId)
		{
			return Is6MemberMv(musicId) ? 6 : 5;
		}

		public static MVOnlyDeckCharacterLocalData[] Slots => MVOnlyDeckCacheData.LoadFromStorage().MVOnlyDeckCharacterDatas;

		public static MVOnlyDeckCostumeLocalData[] Costumes => MVOnlyDeckCacheData.LoadFromStorage().MVOnlyDeckCostumeDatas;

		/// <summary>Units a character can appear as: its own unit, or every unit for a virtual singer (SupportUnitType.full).</summary>
		public static List<UnitType> Units(MasterGameCharacter character)
		{
			if (character.SupportUnitType != SupportUnitType.full)
			{
				return new List<UnitType> { character.UnitType };
			}
			var units = new List<UnitType> { character.UnitType };
			foreach (MasterGameCharacterUnit u in M.GetAllMasterGameCharacterUnit().Where(u => u.gameCharacterId == character.id))
			{
				UnitType t = CP.TextUtility.StringToEnum(u.unit, UnitType.none);
				if (t != UnitType.none && !units.Contains(t))
				{
					units.Add(t);
				}
			}
			return units;
		}

		/// <summary>
		/// A card for the slot. The game takes the unit version from the card (MVOnlyDeckCacheData.GetUnitType: SupportUnitType.full -> card.SupportUnitType),
		/// so for a virtual singer the card must belong to the chosen unit; the newest such card is used.
		/// </summary>
		public static MasterCard PickCard(MasterGameCharacter character, UnitType unit)
		{
			IEnumerable<MasterCard> own = M.GetMasterCardMap().Values.Where(c => c.characterId == character.id);
			if (character.SupportUnitType == SupportUnitType.full)
			{
				MasterCard match = own.Where(c => c.SupportUnitType == unit).OrderByDescending(c => c.releaseAt).ThenByDescending(c => c.id).FirstOrDefault();
				if (match != null || unit != character.UnitType)
				{
					return match;
				}
				return own.Where(c => c.SupportUnitType == UnitType.none).OrderByDescending(c => c.releaseAt).ThenByDescending(c => c.id).FirstOrDefault();
			}
			return own.OrderByDescending(c => c.releaseAt).ThenByDescending(c => c.id).FirstOrDefault();
		}

		/// <summary>
		/// Puts a character into a slot. The slot's unit comes from the card the way DeckView.ConvertMVOnlyDeckCharacterLocalData does it,
		/// and the slot's costume is reset (DeckListEditController calls MVOnlyDeckCacheData.ResetMVOnlyDeckCostumeForMember on a change),
		/// then filled with the costume the character wears (DeckView.SetDeckView, MV-only branch).
		/// </summary>
		public static bool SetSlot(int index, int characterId, UnitType unit)
		{
			MasterGameCharacter character = M.GetMasterGameCharacter(characterId);
			if (character == null)
			{
				return false;
			}
			MasterCard card = PickCard(character, unit);
			if (card == null)
			{
				return false;
			}
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			MVOnlyDeckCharacterLocalData slot = deck.MVOnlyDeckCharacterDatas[index];
			bool changed = slot.characterId != characterId || slot.cardId != card.id;
			slot.memberIndex = index;
			slot.characterId = characterId;
			slot.cardId = card.id;
			slot.unit = DeckUnit(character, card).ToString();
			MVOnlyDeckCacheData.SaveToStorage(deck);
			if (changed)
			{
				MVOnlyDeckCacheData.ResetMVOnlyDeckCostumeForMember(index);
				MVHairSwapStore.ClearSlot(index);
			}
			FillCostumes();
			return true;
		}

		/// <summary>DeckView.ConvertMVOnlyDeckCharacterLocalData: card.SupportUnitType for a virtual singer, else the character's unit.</summary>
		private static UnitType DeckUnit(MasterGameCharacter character, MasterCard card)
		{
			if (character.SupportUnitType == SupportUnitType.full && card.SupportUnitType != UnitType.none)
			{
				return card.SupportUnitType;
			}
			return character.UnitType;
		}

		/// <summary>
		/// Port of DeckView.SetDeckView (MV-only branch): a slot with a card but no hair or body costume gets the costume
		/// the character wears in the unit version GetMVOnlyDeckFixCostumeUnitType picks. Own addition: a costume the
		/// player picked for that character before (MVPresets) comes first.
		/// </summary>
		public static void FillCostumes()
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			bool dirty = false;
			for (int i = 0; i < deck.MVOnlyDeckCharacterDatas.Length && i < deck.MVOnlyDeckCostumeDatas.Length; i++)
			{
				MVOnlyDeckCharacterLocalData slot = deck.MVOnlyDeckCharacterDatas[i];
				if (slot.cardId == 0)
				{
					continue;
				}
				MVOnlyDeckCostumeLocalData costume = deck.MVOnlyDeckCostumeDatas[i];
				if (costume.hairCostume3dId != 0 && costume.bodyCostume3dId != 0)
				{
					continue;
				}
				MVPresets.Costume kept = MVPresets.WornBy(slot.characterId, slot.unit);
				if (kept != null)
				{
					Put(costume, kept);
					dirty = true;
					continue;
				}
				UserCharacterCostume3D worn = DefaultWorn(deck, slot);
				if (worn == null)
				{
					continue;
				}
				costume.bodyCostume3dId = worn.bodyCostume3dId;
				costume.headCostume3dId = worn.headCostume3dId;
				costume.hairCostume3dId = worn.hairCostume3dId;
				costume.SetUnitType(worn.UnitType);
				dirty = true;
			}
			if (dirty)
			{
				MVOnlyDeckCacheData.SaveToStorage(deck);
			}
		}

		/// <summary>The costume the character wears in the game's own setup for the slot's costume unit version.</summary>
		private static UserCharacterCostume3D DefaultWorn(MVOnlyDeckCacheData deck, MVOnlyDeckCharacterLocalData slot)
		{
			UnitType unit = deck.GetMVOnlyDeckFixCostumeUnitType(M.GetMasterGameCharacter(slot.characterId), M.GetMasterCard(slot.cardId));
			return Users.GetCharacterCostume3D(slot.characterId, unit);
		}

		private static void Put(MVOnlyDeckCostumeLocalData costume, MVPresets.Costume kept)
		{
			costume.bodyCostume3dId = kept.body;
			costume.headCostume3dId = kept.head;
			costume.hairCostume3dId = kept.hair;
			costume.SetUnitType(CP.TextUtility.StringToEnum(kept.unit, UnitType.none));
		}

		/// <summary>True when the slot wears something other than the character's own default.</summary>
		public static bool HasOwnCostume(int index)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			if (index >= deck.MVOnlyDeckCharacterDatas.Length || index >= deck.MVOnlyDeckCostumeDatas.Length) return false;
			MVOnlyDeckCharacterLocalData slot = deck.MVOnlyDeckCharacterDatas[index];
			MVOnlyDeckCostumeLocalData costume = deck.MVOnlyDeckCostumeDatas[index];
			if (slot.cardId == 0 || costume.bodyCostume3dId == 0) return false;
			UserCharacterCostume3D worn = DefaultWorn(deck, slot);
			return worn != null && (worn.bodyCostume3dId != costume.bodyCostume3dId || worn.headCostume3dId != costume.headCostume3dId
				|| worn.hairCostume3dId != costume.hairCostume3dId);
		}

		/// <summary>Back to the character's default costume, and forgets the one picked for it.</summary>
		public static void ResetCostume(int index)
		{
			MVOnlyDeckCharacterLocalData slot = Slots[index];
			MVPresets.ForgetWorn(slot.characterId, slot.unit);
			MVOnlyDeckCacheData.ResetMVOnlyDeckCostumeForMember(index);
			FillCostumes();
		}

		/// <summary>The first <paramref name="count"/> slots with a card, as preset members.</summary>
		public static List<MVPresets.Member> Capture(int count)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			var members = new List<MVPresets.Member>();
			for (int i = 0; i < count && i < deck.MVOnlyDeckCharacterDatas.Length; i++)
			{
				MVOnlyDeckCharacterLocalData slot = deck.MVOnlyDeckCharacterDatas[i];
				if (slot.cardId == 0) break;
				MVOnlyDeckCostumeLocalData costume = i < deck.MVOnlyDeckCostumeDatas.Length ? deck.MVOnlyDeckCostumeDatas[i] : null;
				MVHairSwapSpec swap = MVHairSwapStore.GetSlot(i);
				members.Add(new MVPresets.Member { character = slot.characterId, unit = slot.unit, costume = MVPresets.From(costume), hairSwap = swap?.Clone() });
			}
			return members;
		}

		/// <summary>
		/// Puts preset members into the first slots (as many as both have; the other slots stay) with their costumes.
		/// Null when done, else why not (the slots before the failing one are already changed).
		/// </summary>
		public static string ApplyMembers(IList<MVPresets.Member> members, int count)
		{
			for (int i = 0; i < count && i < members.Count; i++)
			{
				MVPresets.Member m = members[i];
				MasterGameCharacter character = M.GetMasterGameCharacter(m.character);
				if (character == null) return $"没有编号为 {m.character} 的角色";
				UnitType unit = CP.TextUtility.StringToEnum(m.unit, UnitType.none);
				if (!Units(character).Contains(unit)) unit = character.UnitType;
				if (!SetSlot(i, character.id, unit)) return "没有可用的卡";
				MVHairSwapStore.SetSlot(i, m.hairSwap);
				if (m.costume == null) continue;
				MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
				Put(deck.MVOnlyDeckCostumeDatas[i], m.costume);
				MVOnlyDeckCacheData.SaveToStorage(deck);
			}
			return null;
		}

		/// <summary>
		/// Fills the slots with the MV's own members (the starting point before the player changes anyone), each in the
		/// costume picked for that character before or else its default: a character that stood in the same slot keeps
		/// nothing from the MV before.
		/// </summary>
		public static void SetOriginalMembers(int musicId)
		{
			List<MasterMusicVideoCharacter> members = OriginalMembers(musicId).OrderBy(m => m.seq).ToList();
			int count = SlotCount(musicId);
			for (int i = 0; i < count && i < members.Count; i++)
			{
				int characterId = M.GameCharacterUnitId2GameCharacterId(members[i].gameCharacterUnitId);
				UnitType unit = M.GameCharacterUnitId2UnitType(members[i].gameCharacterUnitId);
				SetSlot(i, characterId, unit);
				MVOnlyDeckCacheData.ResetMVOnlyDeckCostumeForMember(i);
				MVHairSwapStore.ClearSlot(i);
			}
			FillCostumes();
		}

		/// <summary>True when every slot the MV plays has a card (MusicVideoLiveBootData only builds LiveModelData from slots with a card).</summary>
		public static bool IsComplete(int musicId)
		{
			MVOnlyDeckCharacterLocalData[] slots = Slots;
			int count = SlotCount(musicId);
			for (int i = 0; i < count; i++)
			{
				if (i >= slots.Length || slots[i].cardId == 0)
				{
					return false;
				}
			}
			return true;
		}
	}
}
