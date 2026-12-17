using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Sekai.Core;
using Sekai.Core.Live;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// 特殊镜头 (アナザーカット) decoupled from fixed cards and characters:
	/// each song with another3dmvCutIns exposes its cut-in slots (4 or 6 for WL1, 1 for WL2); every slot can be toggled
	/// independently and assigned to any member of the current stage lineup (the same stage member may occupy multiple
	/// slots), or left on Auto to follow the slot's original character when present on stage.
	/// </summary>
	public static class MVSpecialCuts
	{
		private const string Pref = "SPECIAL_CUTS";

		/// <summary>Sentinel value for <see cref="SlotSetting.memberSlot"/>: follow the slot's original character if present on stage.</summary>
		public const int AutoMemberSlot = -1;

		public readonly struct CutInSlotInfo
		{
			public readonly int Index;
			public readonly int CutInNo;
			public readonly MasterCard OriginalCard;
			public readonly int OriginalCharacterId;
			public readonly UnitType OriginalUnit;

			public CutInSlotInfo(int index, int cutInNo, MasterCard originalCard, int originalCharacterId, UnitType originalUnit)
			{
				Index = index;
				CutInNo = cutInNo;
				OriginalCard = originalCard;
				OriginalCharacterId = originalCharacterId;
				OriginalUnit = originalUnit;
			}
		}

		public readonly struct StageMemberInfo
		{
			public readonly int StageIndex;
			public readonly int CharacterId;
			public readonly UnitType Unit;
			public readonly bool HasMember;

			public StageMemberInfo(int stageIndex, int characterId, UnitType unit, bool hasMember)
			{
				StageIndex = stageIndex;
				CharacterId = characterId;
				Unit = unit;
				HasMember = hasMember;
			}
		}

		public readonly struct SlotResolution
		{
			public readonly CutInSlotInfo Slot;
			public readonly bool SlotEnabled;
			public readonly int MemberSlotSetting;
			public readonly int ResolvedStageIndex;
			public readonly StageMemberInfo Target;

			public bool IsAuto => MemberSlotSetting < 0;
			public bool IsExplicit => MemberSlotSetting >= 0;
			public bool Triggers => Enabled && SlotEnabled && ResolvedStageIndex >= 0 && Target.HasMember;
			public bool WouldTriggerIfGlobalOn => SlotEnabled && ResolvedStageIndex >= 0 && Target.HasMember;

			public SlotResolution(CutInSlotInfo slot, bool slotEnabled, int memberSlotSetting, int resolvedStageIndex, StageMemberInfo target)
			{
				Slot = slot;
				SlotEnabled = slotEnabled;
				MemberSlotSetting = memberSlotSetting;
				ResolvedStageIndex = resolvedStageIndex;
				Target = target;
			}
		}

		private sealed class SlotSetting
		{
			public int cutInNo;
			public bool enabled = true;
			public int memberSlot = AutoMemberSlot;
		}

		private sealed class SongPlan
		{
			public int musicId;
			public List<SlotSetting> slots = new List<SlotSetting>();
		}

		private sealed class Store
		{
			public int version = 1;
			public List<SongPlan> songs = new List<SongPlan>();
		}

		private static Store store;

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.AppData, "mv_special_cuts.json");

		private static Store Data
		{
			get
			{
				if (store != null) return store;
				try
				{
					if (File.Exists(FilePath)) store = JsonConvert.DeserializeObject<Store>(File.ReadAllText(FilePath));
				}
				catch (Exception ex)
				{
					Debug.LogWarning($"[MVSpecialCuts] could not read {FilePath}: {ex.Message}");
				}
				if (store == null) store = new Store();
				store.songs ??= new List<SongPlan>();
				foreach (SongPlan song in store.songs)
				{
					if (song != null) song.slots ??= new List<SlotSetting>();
				}
				return store;
			}
		}

		private static void Save()
		{
			try
			{
				string path = FilePath;
				string dir = Path.GetDirectoryName(path);
				if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
				string temp = path + ".tmp";
				File.WriteAllText(temp, JsonConvert.SerializeObject(Data, Formatting.Indented));
				if (File.Exists(path)) File.Delete(path);
				File.Move(temp, path);
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[MVSpecialCuts] could not write {FilePath}: {ex.Message}");
			}
		}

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

		/// <summary>The cards that define each special cut slot of this song, in cutInNo order (also used by MVRemoteTools).</summary>
		public static List<MasterCard> Cards(int musicId)
		{
			return M.GetAnother3DMVCutInsByMusicId(musicId).OrderBy(x => x.cutInNo).Select(x => M.GetMasterCard(x.cardId)).Where(c => c != null).ToList();
		}

		/// <summary>All special cut slots of a song (4 or 6 for WL1, 1 for WL2, empty otherwise), ordered by cutInNo.</summary>
		public static List<CutInSlotInfo> GetSlots(int musicId)
		{
			var result = new List<CutInSlotInfo>();
			if (M == null) return result;
			int idx = 0;
			foreach (MasterAnother3dmvCutIn cut in M.GetAnother3DMVCutInsByMusicId(musicId).OrderBy(x => x.cutInNo))
			{
				MasterCard card = M.GetMasterCard(cut.cardId);
				if (card == null) continue;
				MasterGameCharacter ch = M.GetMasterGameCharacter(card.characterId);
				UnitType unit = ch != null ? MVDeck.DeckUnit(ch, card) : UnitType.none;
				result.Add(new CutInSlotInfo(idx++, cut.cutInNo, card, card.characterId, unit));
			}
			return result;
		}

		/// <summary>Current stage lineup members in UI display order (#1 .. #5 or #6).</summary>
		public static List<StageMemberInfo> GetStageMembers(int musicId, bool originalMember)
		{
			var list = new List<StageMemberInfo>();
			if (originalMember)
			{
				// Numbered as 填入原版成员 puts them into the slots, so a position means the same member either way.
				List<MasterMusicVideoCharacter> orig = MVDeck.OriginalMembers(musicId).OrderBy(m => m.seq).ToList();
				for (int i = 0; i < orig.Count; i++)
				{
					int cid = M.GameCharacterUnitId2GameCharacterId(orig[i].gameCharacterUnitId);
					UnitType unit = M.GameCharacterUnitId2UnitType(orig[i].gameCharacterUnitId);
					list.Add(new StageMemberInfo(i, cid, unit, cid > 0));
				}
				return list;
			}
			int count = MVDeck.SlotCount(musicId);
			MVOnlyDeckCharacterLocalData[] slots = MVDeck.Slots;
			for (int i = 0; i < count; i++)
			{
				if (i < slots.Length && slots[i] != null && slots[i].cardId != 0 && slots[i].characterId != 0)
				{
					UnitType unit = CP.TextUtility.StringToEnum(slots[i].unit, UnitType.none);
					list.Add(new StageMemberInfo(i, slots[i].characterId, unit, true));
				}
				else
				{
					list.Add(new StageMemberInfo(i, 0, UnitType.none, false));
				}
			}
			return list;
		}

		private static SlotSetting FindSetting(int musicId, int cutInNo)
		{
			SongPlan plan = Data.songs.FirstOrDefault(s => s != null && s.musicId == musicId);
			return plan?.slots?.FirstOrDefault(x => x != null && x.cutInNo == cutInNo);
		}

		public static void GetSlotConfig(int musicId, int cutInNo, out bool enabled, out int memberSlot)
		{
			SlotSetting s = FindSetting(musicId, cutInNo);
			if (s == null)
			{
				enabled = true;
				memberSlot = AutoMemberSlot;
				return;
			}
			enabled = s.enabled;
			memberSlot = s.memberSlot;
		}

		public static bool HasCustomSong(int musicId)
		{
			SongPlan plan = Data.songs.FirstOrDefault(s => s != null && s.musicId == musicId);
			return plan != null && plan.slots != null && plan.slots.Any(s => s != null && (!s.enabled || s.memberSlot >= 0));
		}

		public static void SetSlotConfig(int musicId, int cutInNo, bool enabled, int memberSlot)
		{
			if (memberSlot < 0) memberSlot = AutoMemberSlot;
			SongPlan plan = Data.songs.FirstOrDefault(s => s != null && s.musicId == musicId);
			if (enabled && memberSlot == AutoMemberSlot)
			{
				if (plan == null) return;
				int removed = plan.slots.RemoveAll(x => x == null || x.cutInNo == cutInNo);
				if (plan.slots.Count == 0) Data.songs.Remove(plan);
				if (removed > 0) Save();
				return;
			}
			if (plan == null)
			{
				plan = new SongPlan { musicId = musicId };
				Data.songs.Add(plan);
			}
			SlotSetting s = plan.slots.FirstOrDefault(x => x != null && x.cutInNo == cutInNo);
			if (s == null)
			{
				s = new SlotSetting { cutInNo = cutInNo };
				plan.slots.Add(s);
			}
			if (s.enabled == enabled && s.memberSlot == memberSlot) return;
			s.enabled = enabled;
			s.memberSlot = memberSlot;
			Save();
		}

		public static void SetSlotEnabled(int musicId, int cutInNo, bool enabled)
		{
			GetSlotConfig(musicId, cutInNo, out _, out int memberSlot);
			SetSlotConfig(musicId, cutInNo, enabled, memberSlot);
		}

		public static void SetSlotMember(int musicId, int cutInNo, int memberSlot)
		{
			GetSlotConfig(musicId, cutInNo, out bool enabled, out _);
			SetSlotConfig(musicId, cutInNo, enabled, memberSlot);
		}

		public static void SetAllSlotsEnabled(int musicId, bool enabled)
		{
			List<CutInSlotInfo> slots = GetSlots(musicId);
			if (slots.Count == 0) return;
			bool changed = false;
			SongPlan plan = Data.songs.FirstOrDefault(s => s != null && s.musicId == musicId);
			foreach (CutInSlotInfo slot in slots)
			{
				SlotSetting existing = plan?.slots?.FirstOrDefault(x => x != null && x.cutInNo == slot.CutInNo);
				int memberSlot = existing != null ? existing.memberSlot : AutoMemberSlot;
				bool wasEnabled = existing == null || existing.enabled;
				if (wasEnabled == enabled) continue;
				changed = true;
				if (enabled && memberSlot == AutoMemberSlot)
				{
					plan?.slots.RemoveAll(x => x == null || x.cutInNo == slot.CutInNo);
				}
				else
				{
					if (plan == null)
					{
						plan = new SongPlan { musicId = musicId };
						Data.songs.Add(plan);
					}
					if (existing == null)
					{
						existing = new SlotSetting { cutInNo = slot.CutInNo, memberSlot = memberSlot };
						plan.slots.Add(existing);
					}
					existing.enabled = enabled;
				}
			}
			if (plan != null && plan.slots.Count == 0) Data.songs.Remove(plan);
			if (changed) Save();
		}

		public static void ResetSong(int musicId)
		{
			int removed = Data.songs.RemoveAll(s => s == null || s.musicId == musicId);
			if (removed > 0) Save();
		}

		private static int NormalizeCharacterId(int characterId)
		{
			return characterId >= 27 && characterId <= 31 ? 21 : characterId;
		}

		/// <summary>Matches the original character of a slot in the given stage lineup (exact unit match first, then same characterId).</summary>
		private static int FindAutoStageIndex(CutInSlotInfo slot, IReadOnlyList<StageMemberInfo> stageMembers)
		{
			if (stageMembers == null || stageMembers.Count == 0) return -1;
			MasterGameCharacter origChar = M?.GetMasterGameCharacter(slot.OriginalCharacterId);
			bool isVs = origChar != null && origChar.SupportUnitType == SupportUnitType.full;
			int fallback = -1;
			for (int i = 0; i < stageMembers.Count; i++)
			{
				StageMemberInfo m = stageMembers[i];
				if (!m.HasMember || m.CharacterId != slot.OriginalCharacterId) continue;
				if (!isVs || m.Unit == slot.OriginalUnit) return i;
				if (fallback < 0) fallback = i;
			}
			return fallback;
		}

		public static SlotResolution ResolveSlot(int musicId, CutInSlotInfo slot, IReadOnlyList<StageMemberInfo> stageMembers)
		{
			GetSlotConfig(musicId, slot.CutInNo, out bool slotEnabled, out int memberSlot);
			int resolved = -1;
			StageMemberInfo target = default;
			if (slotEnabled && stageMembers != null && stageMembers.Count > 0)
			{
				int idx = memberSlot >= 0 ? memberSlot : FindAutoStageIndex(slot, stageMembers);
				if (idx >= 0 && idx < stageMembers.Count && stageMembers[idx].HasMember)
				{
					resolved = idx;
					target = stageMembers[idx];
				}
			}
			return new SlotResolution(slot, slotEnabled, memberSlot, resolved, target);
		}

		public static List<SlotResolution> ResolveAll(int musicId, bool originalMember)
		{
			List<CutInSlotInfo> slots = GetSlots(musicId);
			List<StageMemberInfo> stage = GetStageMembers(musicId, originalMember);
			var result = new List<SlotResolution>(slots.Count);
			for (int i = 0; i < slots.Count; i++)
			{
				result.Add(ResolveSlot(musicId, slots[i], stage));
			}
			return result;
		}

		// ------------------------------------------------------------------ runtime (3DMV engine)

		/// <summary>Maps a 0-based child MV index (cutInOrder) to its CutInSlotInfo, handling cutInNo order and characterId fallback.</summary>
		private static bool TryFindSlotForCutInOrder(List<CutInSlotInfo> slots, MusicVideoData[] cutInMvDatas, int cutInOrder, out CutInSlotInfo slot)
		{
			slot = default;
			if (slots == null || slots.Count == 0) return false;
			int childCharId = -1;
			if (cutInMvDatas != null && cutInOrder >= 0 && cutInOrder < cutInMvDatas.Length)
			{
				MusicVideoData mv = cutInMvDatas[cutInOrder];
				if (mv != null && mv.CharacterInfos != null && mv.CharacterInfos.Length > 0)
				{
					childCharId = NormalizeCharacterId(mv.CharacterInfos[0].Id);
				}
			}
			// Primary: cutInNo == cutInOrder + 1 (verified 1-to-1 across all 32 songs / 52 slots).
			for (int i = 0; i < slots.Count; i++)
			{
				if (slots[i].CutInNo == cutInOrder + 1)
				{
					if (childCharId < 0 || slots[i].OriginalCharacterId == childCharId)
					{
						slot = slots[i];
						return true;
					}
				}
			}
			// Fallback: match by child MV's original character id if a future song orders ChildIds differently from cutInNo.
			if (childCharId >= 0)
			{
				for (int i = 0; i < slots.Count; i++)
				{
					if (slots[i].OriginalCharacterId == childCharId)
					{
						slot = slots[i];
						return true;
					}
				}
			}
			if (cutInOrder >= 0 && cutInOrder < slots.Count)
			{
				slot = slots[cutInOrder];
				return true;
			}
			return false;
		}

		/// <summary>Builds the runtime stage member list matching the indices shown in the UI.</summary>
		private static List<StageMemberInfo> BuildRuntimeStageMembers(LiveBootDataBase liveBootData, int musicId, LiveCharacterModelData[] liveMembers)
		{
			if (liveBootData?.LiveModelData != null && liveBootData.LiveModelData.OriginalMember)
			{
				return GetStageMembers(musicId, originalMember: true);
			}
			if (liveMembers != null && liveMembers.Length > 0)
			{
				var list = new List<StageMemberInfo>(liveMembers.Length);
				for (int i = 0; i < liveMembers.Length; i++)
				{
					LiveCharacterModelData m = liveMembers[i];
					if (m != null && m.Character != null)
					{
						UnitType unit = m.BodyCostumeModel != null ? m.BodyCostumeModel.Unit : m.Character.UnitType;
						list.Add(new StageMemberInfo(i, m.Character.id, unit, true));
					}
					else
					{
						list.Add(new StageMemberInfo(i, 0, UnitType.none, false));
					}
				}
				return list;
			}
			if (liveBootData?.DeckData?.Members != null && liveBootData.DeckData.Members.Length > 0)
			{
				LiveDeckMember[] deck = liveBootData.DeckData.Members;
				var list = new List<StageMemberInfo>(deck.Length);
				for (int i = 0; i < deck.Length; i++)
				{
					LiveDeckMember dm = deck[i];
					if (dm != null && dm.MasterCharacter != null)
					{
						MasterCard card = M?.GetMasterCard(dm.CardId);
						UnitType unit = card != null ? MVDeck.DeckUnit(dm.MasterCharacter, card) : dm.MasterCharacter.UnitType;
						list.Add(new StageMemberInfo(i, dm.MasterCharacter.id, unit, true));
					}
					else
					{
						list.Add(new StageMemberInfo(i, 0, UnitType.none, false));
					}
				}
				return list;
			}
			return GetStageMembers(musicId, originalMember: false);
		}

		/// <summary>
		/// Computes the CutInFlags bool array for AnotherCutInUtility.SetupCutInFlag.
		/// Works identically for MVBootDashboard, native MV screens, and remote play, in both 原版成员 on and off modes.
		/// </summary>
		public static bool[] BuildCutInFlags(LiveBootDataBase liveBootData)
		{
			bool[] flags = new bool[10];
			if (!Enabled || liveBootData?.MusicData?.Music == null) return flags;
			int musicId = liveBootData.MusicData.Music.id;
			List<CutInSlotInfo> slots = GetSlots(musicId);
			if (slots.Count == 0) return flags;

			MusicVideoData mainMv = AssetBundleUtility.LoadAsset<MusicVideoData>(AssetBundleNames.GetMusicVideoDataBundleName(musicId), "data", disposeAssetBundle: true);
			int[] childIds = mainMv != null ? mainMv.CutinInfo.ChildIds : null;
			int cutInCount = childIds != null && childIds.Length > 0 ? childIds.Length : slots.Count;
			if (cutInCount > flags.Length) flags = new bool[cutInCount];

			MusicVideoData[] cutInMvDatas = null;
			if (childIds != null && childIds.Length > 0)
			{
				cutInMvDatas = new MusicVideoData[childIds.Length];
				for (int i = 0; i < childIds.Length; i++)
				{
					cutInMvDatas[i] = AssetBundleUtility.LoadAsset<MusicVideoData>(AssetBundleNames.GetMusicVideoDataBundleName(childIds[i]), "data");
				}
			}

			List<StageMemberInfo> stageMembers = BuildRuntimeStageMembers(liveBootData, musicId, liveBootData.LiveModelData?.Members);
			for (int cutInOrder = 0; cutInOrder < cutInCount; cutInOrder++)
			{
				if (!TryFindSlotForCutInOrder(slots, cutInMvDatas, cutInOrder, out CutInSlotInfo slot)) continue;
				SlotResolution res = ResolveSlot(musicId, slot, stageMembers);
				flags[cutInOrder] = res.Triggers;
			}
			return flags;
		}

		/// <summary>
		/// Populates <paramref name="cutInMembers"/> for CutInMemberFactory.CreateAnotherCutInMembers.
		/// Maps each active cut-in slot to the chosen stage member (including custom costume and grafted hair).
		/// </summary>
		public static void FillAnotherCutInMembers(LiveBootDataBase liveBootData, MusicVideoData[] cutInMusicVideoDataArray, LiveCharacterModelData[] cutInMembers, LiveCharacterModelData[] mainMembers)
		{
			if (!Enabled || liveBootData?.MusicData?.Music == null || cutInMusicVideoDataArray == null || cutInMembers == null || mainMembers == null || mainMembers.Length == 0)
			{
				return;
			}
			int musicId = liveBootData.MusicData.Music.id;
			List<CutInSlotInfo> slots = GetSlots(musicId);
			if (slots.Count == 0) return;

			bool isOriginal = liveBootData.LiveModelData != null && liveBootData.LiveModelData.OriginalMember;
			List<StageMemberInfo> stageMembers = BuildRuntimeStageMembers(liveBootData, musicId, isOriginal ? null : mainMembers);

			int count = Math.Min(cutInMusicVideoDataArray.Length, cutInMembers.Length);
			for (int cutInOrder = 0; cutInOrder < count; cutInOrder++)
			{
				if (!CutInFlags.IsCutInActive(cutInOrder)) continue;
				if (!TryFindSlotForCutInOrder(slots, cutInMusicVideoDataArray, cutInOrder, out CutInSlotInfo slot)) continue;
				SlotResolution res = ResolveSlot(musicId, slot, stageMembers);
				if (!res.Triggers) continue;

				LiveCharacterModelData chosen = ResolveMainMember(mainMembers, res.ResolvedStageIndex, res.Target, isOriginal);
				if (chosen != null)
				{
					cutInMembers[cutInOrder] = chosen;
				}
			}
		}

		/// <summary>
		/// Resolves a UI stage index into <paramref name="mainMembers"/>.
		/// For custom lineups, index matches directly; for 原版成员, maps by character (and unit) because some MVs
		/// (e.g. music 368) store mv_data.CharacterInfos in a different order than dancePriority.
		/// </summary>
		private static LiveCharacterModelData ResolveMainMember(LiveCharacterModelData[] mainMembers, int stageIndex, StageMemberInfo target, bool isOriginal)
		{
			if (!isOriginal)
			{
				return stageIndex >= 0 && stageIndex < mainMembers.Length ? mainMembers[stageIndex] : null;
			}
			LiveCharacterModelData fallback = null;
			for (int i = 0; i < mainMembers.Length; i++)
			{
				LiveCharacterModelData m = mainMembers[i];
				if (m == null || m.Character == null || m.Character.id != target.CharacterId) continue;
				if (m.BodyCostumeModel != null && m.BodyCostumeModel.Unit == target.Unit) return m;
				if (fallback == null) fallback = m;
			}
			if (fallback != null) return fallback;
			return stageIndex >= 0 && stageIndex < mainMembers.Length ? mainMembers[stageIndex] : null;
		}
	}
}
