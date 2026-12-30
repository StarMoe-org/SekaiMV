using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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

		/// <summary>The game's deck has six slots; here it has one for everybody (<see cref="MVStage"/>). The game's own screens show the first six.</summary>
		private const int GameSlots = 6;

		/// <summary>As many slots as the MV has people on stage: one to six, or all 26 characters (the deck of the game's own screens always has five or six).</summary>
		public static int SlotCount(int musicId) => LineupCount(musicId) + MVStage.Of(musicId).Others.Length;

		/// <summary>Those of them the master data names.</summary>
		public static int LineupCount(int musicId)
		{
			if (!MVCatalog.Has(musicId, MVKind.Stage)) return 0;   // only films
			int members = OriginalMembers(musicId).Count;
			return members == 0 ? 5 : System.Math.Min(members, GameSlots);
		}

		/// <summary>Nobody is in the deck: before the first 3D MV was chosen.</summary>
		public static bool IsEmpty => Slots.All(s => s == null || s.cardId == 0);

		/// <summary>人数 of a 3D MV; one with six in the line-up counts as six until its data is read (MVStage).</summary>
		public static int Headcount(int musicId) => MVStage.Of(musicId).Others.Length > 0 ? MVStage.Everybody : LineupCount(musicId);

		/// <summary>The deck as loaded: slots for everybody (MVOnlyDeckCacheData.SetDefaultValueIfNeeded).</summary>
		public static void Widen(MVOnlyDeckCacheData deck)
		{
			deck.MVOnlyDeckCharacterDatas = WithOthers(deck.MVOnlyDeckCharacterDatas, null);
			MVOnlyDeckCostumeLocalData[] costumes = deck.MVOnlyDeckCostumeDatas;
			if (costumes.Length >= MVStage.Everybody) return;
			deck.MVOnlyDeckCostumeDatas = costumes.Concat(Enumerable.Range(costumes.Length, MVStage.Everybody - costumes.Length).Select(i => new MVOnlyDeckCostumeLocalData(i, UnitType.none))).ToArray();
		}

		/// <summary>The six slots a screen of the game hands back, with the others as they were.</summary>
		public static MVOnlyDeckCharacterLocalData[] WithOthers(MVOnlyDeckCharacterLocalData[] six, MVOnlyDeckCharacterLocalData[] before)
		{
			return six.Concat(Enumerable.Range(six.Length, System.Math.Max(0, MVStage.Everybody - six.Length))
				.Select(i => before != null && i < before.Length ? before[i] : new MVOnlyDeckCharacterLocalData(i))).ToArray();
		}

		/// <summary>Who stands in the MV's slots, 0 for nobody.</summary>
		public static int[] Characters(int musicId)
		{
			return Slots.Take(SlotCount(musicId)).Select(s => s.cardId != 0 ? s.characterId : 0).ToArray();
		}

		/// <summary>What the player set up on an MV is kept by its number and member table.</summary>
		public static string SongKey(int musicId) => $"{musicId}:{(int)ApplicationLocalSettings.LoadFromStorage().DefaultMusicType}";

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

		/// <summary>Characters into slots, each as they come: own unit version, the costume picked for them before or else their default.</summary>
		public static void Fill(IReadOnlyDictionary<int, int> characters)
		{
			if (characters.Count == 0) return;
			ApplyMembers(characters.ToDictionary(p => p.Key, p => new MVPresets.Member { character = p.Value }));
		}

		/// <summary>Two change places, each dressed as they are; borrowed hair follows its wearer.</summary>
		public static void Swap(int a, int b)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			MVOnlyDeckCharacterLocalData[] slots = deck.MVOnlyDeckCharacterDatas;
			MVOnlyDeckCostumeLocalData[] costumes = deck.MVOnlyDeckCostumeDatas;
			(slots[a], slots[b]) = (slots[b], slots[a]);
			(costumes[a], costumes[b]) = (costumes[b], costumes[a]);
			slots[a].memberIndex = costumes[a].memberIndex = a;
			slots[b].memberIndex = costumes[b].memberIndex = b;
			MVOnlyDeckCacheData.SaveToStorage(deck);
			MVHairSwapStore.Follow();
		}

		/// <summary>DeckView.ConvertMVOnlyDeckCharacterLocalData: card.SupportUnitType for a virtual singer, else the character's unit.</summary>
		internal static UnitType DeckUnit(MasterGameCharacter character, MasterCard card)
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
				if (FillCostume(deck, slot, costume)) dirty = true;
			}
			if (dirty)
			{
				MVOnlyDeckCacheData.SaveToStorage(deck);
			}
		}

		// The preview and the actual fill must agree, including the fixed costume unit for virtual singers.
		private static bool FillCostume(MVOnlyDeckCacheData deck, MVOnlyDeckCharacterLocalData slot, MVOnlyDeckCostumeLocalData costume)
		{
			MVPresets.Costume kept = MVPresets.WornBy(slot.characterId, slot.unit);
			if (kept != null)
			{
				Put(costume, kept);
				return true;
			}
			UserCharacterCostume3D worn = DefaultWorn(deck, slot);
			if (worn == null) return false;
			costume.bodyCostume3dId = worn.bodyCostume3dId;
			costume.headCostume3dId = worn.headCostume3dId;
			costume.hairCostume3dId = worn.hairCostume3dId;
			costume.SetUnitType(worn.UnitType);
			return true;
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

		/// <summary>Back to the character's own costume for this slot.</summary>
		public static void ResetCostume(int index)
		{
			// Only this slot: it gets the character's own costume again. That costume itself is not touched (MV slots never write back).
			MVOnlyDeckCacheData.ResetMVOnlyDeckCostumeForMember(index);
			FillCostumes();
		}

		/// <summary>The first <paramref name="count"/> slots with a card, as preset members.</summary>
		public static List<MVPresets.Member> Capture(int count)
		{
			return CaptureAll(count).TakeWhile(m => m != null).ToList();
		}

		/// <summary>Read-only snapshot: a gap must not hide differences in later slots.</summary>
		private static List<MVPresets.Member> CaptureAll(int count)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			var members = new List<MVPresets.Member>();
			for (int i = 0; i < count; i++)
			{
				MVOnlyDeckCharacterLocalData slot = i < deck.MVOnlyDeckCharacterDatas.Length ? deck.MVOnlyDeckCharacterDatas[i] : null;
				if (slot == null || slot.cardId == 0)
				{
					members.Add(null);
					continue;
				}
				MVOnlyDeckCostumeLocalData costume = i < deck.MVOnlyDeckCostumeDatas.Length ? deck.MVOnlyDeckCostumeDatas[i] : null;
				members.Add(new MVPresets.Member
				{
					character = slot.characterId, unit = slot.unit, costume = MVPresets.From(costume), hairSwap = MVHairSwapStore.PeekSlot(i)
				});
			}
			return members;
		}

		/// <summary>
		/// Puts preset members into the first slots (as many as both have; the other slots stay) with their costumes.
		/// Null when done, else why not (the slots before the failing one are already changed).
		/// </summary>
		public static string ApplyMembers(IList<MVPresets.Member> members, int count)
		{
			return ApplyMembers(Enumerable.Range(0, System.Math.Min(count, members.Count)).ToDictionary(i => i, i => members[i]));
		}

		/// <summary>The deck is written once for all of them, not once for each of 26.</summary>
		private static string ApplyMembers(Dictionary<int, MVPresets.Member> members)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			var done = new List<int>();
			string error = null;
			foreach (int i in members.Keys.OrderBy(i => i))
			{
				MVPresets.Member m = members[i];
				MasterGameCharacter character = M.GetMasterGameCharacter(m.character);
				UnitType unit = CP.TextUtility.StringToEnum(m.unit, UnitType.none);
				if (character != null && !Units(character).Contains(unit)) unit = character.UnitType;
				MasterCard card = character == null ? null : PickCard(character, unit);
				if (card == null)
				{
					error = character == null ? $"没有编号为 {m.character} 的角色" : "没有可用的卡";
					break;
				}
				var slot = new MVOnlyDeckCharacterLocalData(i) { characterId = character.id, cardId = card.id, unit = DeckUnit(character, card).ToString() };
				var costume = new MVOnlyDeckCostumeLocalData(i, UnitType.none);
				if (m.costume != null) Put(costume, m.costume);
				else FillCostume(deck, slot, costume);
				deck.MVOnlyDeckCharacterDatas[i] = slot;
				deck.MVOnlyDeckCostumeDatas[i] = costume;
				done.Add(i);
			}
			MVOnlyDeckCacheData.SaveToStorage(deck);
			foreach (int i in done) MVHairSwapStore.SetSlot(i, members[i].hairSwap);
			return error;
		}

		/// <summary>
		/// What 填入原版成员 puts into the first slots: the MV's own members, each in the costume picked for that character
		/// before or else its default. Null where a member has no card: that slot stays as it is.
		/// </summary>
		private static List<(MVOnlyDeckCharacterLocalData slot, MVPresets.Member member)> OriginalPlan(int musicId, MVOnlyDeckCacheData deck)
		{
			var plan = new List<(MVOnlyDeckCharacterLocalData, MVPresets.Member)>();
			IEnumerable<int> lineup = OriginalMembers(musicId).OrderBy(m => m.seq).Take(LineupCount(musicId)).Select(m => m.gameCharacterUnitId);
			foreach (int id in lineup.Concat(MVStage.Of(musicId).Others))
			{
				int i = plan.Count;
				MasterGameCharacter character = M.GetMasterGameCharacter(M.GameCharacterUnitId2GameCharacterId(id));
				MasterCard card = character == null ? null : PickCard(character, M.GameCharacterUnitId2UnitType(id));
				if (card == null)
				{
					plan.Add((null, null));
					continue;
				}
				var slot = new MVOnlyDeckCharacterLocalData(i)
				{
					characterId = character.id, cardId = card.id, unit = DeckUnit(character, card).ToString()
				};
				var costume = new MVOnlyDeckCostumeLocalData(i, UnitType.none);
				FillCostume(deck, slot, costume);
				plan.Add((slot, new MVPresets.Member { character = slot.characterId, unit = slot.unit, costume = MVPresets.From(costume) }));
			}
			return plan;
		}

		/// <summary>True when 填入原版成员 would change a slot (another member, costume or hair).</summary>
		public static bool WouldOriginalFillChange(int musicId)
		{
			var plan = OriginalPlan(musicId, MVOnlyDeckCacheData.LoadFromStorage());
			List<MVPresets.Member> current = CaptureAll(plan.Count);
			return plan.Where((p, i) => p.member != null && !MVPresets.SameMember(current[i], p.member)).Any();
		}

		/// <summary>
		/// Fills the slots with the MV's own members (the starting point before the player changes anyone): a character
		/// that stood in the same slot keeps nothing from the MV before.
		/// </summary>
		public static void SetOriginalMembers(int musicId)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			var plan = OriginalPlan(musicId, deck);
			// Clear while everyone still occupies the old slots, so hair cannot follow a partially applied deck.
			for (int i = 0; i < plan.Count; i++)
			{
				if (plan[i].slot != null) MVHairSwapStore.ClearSlot(i);
			}
			for (int i = 0; i < plan.Count; i++)
			{
				if (plan[i].slot == null) continue;
				deck.MVOnlyDeckCharacterDatas[i] = plan[i].slot;
				var costume = new MVOnlyDeckCostumeLocalData(i, UnitType.none);
				if (plan[i].member.costume != null) Put(costume, plan[i].member.costume);
				deck.MVOnlyDeckCostumeDatas[i] = costume;
			}
			MVOnlyDeckCacheData.SaveToStorage(deck);
		}

		/// <summary>The slots hold what the player has for this MV, not for another one.</summary>
		public static bool IsFor(int musicId) => PlayerPrefs.GetString(MVLaunch.PrefSlotsMusic, string.Empty) == SongKey(musicId);

		/// <summary>
		/// A new MV (or member table) gets the members and costumes the player left on it before (MVPresets), else starts
		/// from its own members; the slots stay as the player left them otherwise.
		/// </summary>
		public static void LoadSlots(int musicId)
		{
			int count = SlotCount(musicId);
			if (!IsFor(musicId) || !IsComplete(musicId))
			{
				List<MVPresets.Member> kept = MVPresets.SongMembers(SongKey(musicId));
				if (kept != null && kept.Count < LineupCount(musicId)) kept = null;
				// Kept before the others had slots of their own: those start from the MV's.
				if (kept == null || kept.Count < count) SetOriginalMembers(musicId);
				if (kept != null && ApplyMembers(kept, count) != null) SetOriginalMembers(musicId);
				// Not yet known who else is on stage: the slots are laid again then.
				if (MVStage.Knows(musicId))
				{
					PlayerPrefs.SetString(MVLaunch.PrefSlotsMusic, SongKey(musicId));
					PlayerPrefs.Save();
				}
			}
			MVStage.Settle(musicId);
			MVPresets.SetCurrent(SongKey(musicId), count);
			FillCostumes();
		}

		/// <summary>What a slot puts on stage, as MusicVideoLiveBootData makes it for the first six.</summary>
		public static LiveCharacterModelData Model(int index)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			MVOnlyDeckCharacterLocalData slot = deck.MVOnlyDeckCharacterDatas[index];
			MVOnlyDeckCostumeLocalData costume = deck.MVOnlyDeckCostumeDatas[index];
			UnitType unit = deck.GetMVOnlyDeckFixCostumeUnitType(M.GetMasterGameCharacter(slot.characterId), M.GetMasterCard(slot.cardId));
			return new LiveCharacterModelData(slot.characterId, unit, costume.bodyCostume3dId, costume.hairCostume3dId, costume.headCostume3dId, cardId: slot.cardId)
			{
				HairSwap = MVHairSwapStore.GetSlot(index)?.Clone()
			};
		}

		/// <summary>
		/// Whom an MV would put on stage if it were picked now, line-up only and without touching the slots: the slots when
		/// they are this song's, else what the player left on it (MVPresets), else its own members (see <see cref="LoadSlots"/>).
		/// </summary>
		public static LiveCharacterModelData[] ModelsFor(int musicId)
		{
			int count = LineupCount(musicId);
			if (IsFor(musicId) && IsComplete(musicId)) return Enumerable.Range(0, count).Select(Model).ToArray();
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			List<MVPresets.Member> kept = MVPresets.SongMembers(SongKey(musicId));
			if (kept == null || kept.Count < count) kept = OriginalPlan(musicId, deck).Select(p => p.member).ToList();
			return kept.Take(count).Select(m => m == null ? null : ModelOf(m, deck)).ToArray();
		}

		private static LiveCharacterModelData ModelOf(MVPresets.Member member, MVOnlyDeckCacheData deck)
		{
			MasterGameCharacter character = M.GetMasterGameCharacter(member.character);
			if (character == null) return null;
			UnitType unit = CP.TextUtility.StringToEnum(member.unit, UnitType.none);
			if (!Units(character).Contains(unit)) unit = character.UnitType;
			MasterCard card = PickCard(character, unit);
			if (card == null) return null;
			var costume = new MVOnlyDeckCostumeLocalData(0, UnitType.none);
			if (member.costume != null && member.costume.hair != 0 && member.costume.body != 0) Put(costume, member.costume);
			else FillCostume(deck, new MVOnlyDeckCharacterLocalData(0) { characterId = character.id, cardId = card.id, unit = DeckUnit(character, card).ToString() }, costume);
			return new LiveCharacterModelData(character.id, deck.GetMVOnlyDeckFixCostumeUnitType(character, card), costume.bodyCostume3dId, costume.hairCostume3dId, costume.headCostume3dId, cardId: card.id)
			{
				HairSwap = member.hairSwap?.Clone()
			};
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
