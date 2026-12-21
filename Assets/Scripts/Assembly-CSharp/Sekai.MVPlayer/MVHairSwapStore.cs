using System;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using ReSekai;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The borrowed hair of the stage slots, in a file of its own beside the game's deck. The game's own deck screens move
	/// and replace characters without telling this store, so every entry names its wearer: it follows them to another slot
	/// and goes when they leave the stage.
	/// </summary>
	public static class MVHairSwapStore
	{
		private const int SlotCount = MVStage.Everybody;

		private sealed class SaveData
		{
			public MVHairSwapSpec[] slots;
		}

		private static MVHairSwapSpec[] slots;
		private static readonly int[] seenCharacters = new int[SlotCount];
		private static readonly string[] seenUnits = new string[SlotCount];

		private static string SavePath => Path.Combine(ReSekaiPaths.User, "hair_swaps.json");

		private static MVOnlyDeckCharacterLocalData[] Deck => MVOnlyDeckCacheData.LoadFromStorage().MVOnlyDeckCharacterDatas;

		/// <summary>The entries, each in the slot its wearer stands in now.</summary>
		private static MVHairSwapSpec[] Slots
		{
			get
			{
				if (slots == null) slots = Load();
				MVOnlyDeckCharacterLocalData[] deck = Deck;
				var arrived = new bool[SlotCount];
				for (int i = 0; i < SlotCount && i < deck.Length; i++)
				{
					if (seenCharacters[i] == deck[i].characterId && seenUnits[i] == deck[i].unit) continue;
					seenCharacters[i] = deck[i].characterId;
					seenUnits[i] = deck[i].unit;
					arrived[i] = true;
				}
				if (Array.IndexOf(arrived, true) >= 0) FollowWearers(deck, arrived);
				return slots;
			}
		}

		/// <param name="arrived">The slots with somebody new. Whoever already stood in theirs is not the one who moved, even if it is the same character.</param>
		private static void FollowWearers(MVOnlyDeckCharacterLocalData[] deck, bool[] arrived)
		{
			bool Wears(int slot, MVHairSwapSpec spec) => slot < deck.Length && deck[slot].characterId == spec.targetCharacterId && deck[slot].unit == spec.targetUnit;
			var next = new MVHairSwapSpec[SlotCount];
			for (int i = 0; i < SlotCount; i++)
			{
				if (slots[i] != null && Wears(i, slots[i])) next[i] = slots[i];
			}
			foreach (MVHairSwapSpec spec in slots)
			{
				if (spec == null || Array.IndexOf(next, spec) >= 0) continue;
				for (int i = 0; i < SlotCount; i++)
				{
					if (!arrived[i] || next[i] != null || !Wears(i, spec)) continue;
					next[i] = spec;
					break;
				}
			}
			if (next.SequenceEqual(slots)) return;
			slots = next;
			Save();
		}

		private static MVHairSwapSpec[] Load()
		{
			var loaded = new MVHairSwapSpec[SlotCount];
			try
			{
				if (File.Exists(SavePath))
				{
					MVHairSwapSpec[] saved = JsonConvert.DeserializeObject<SaveData>(File.ReadAllText(SavePath, Encoding.UTF8))?.slots;
					if (saved != null) Array.Copy(saved, loaded, Math.Min(saved.Length, SlotCount));
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[MVHairSwapStore] load: " + ex.Message);
			}
			return loaded;
		}

		private static void Save()
		{
			try
			{
				string json = JsonConvert.SerializeObject(new SaveData { slots = slots }, Formatting.Indented);
				ReSekaiCache.WriteAllBytes(SavePath, Encoding.UTF8.GetBytes(json), replace: true);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[MVHairSwapStore] save: " + ex.Message);
			}
		}

		/// <summary>A snapshot without the Slots getter's wearer reconciliation or write-back, even on first load.</summary>
		public static MVHairSwapSpec PeekSlot(int index)
		{
			if (index < 0 || index >= SlotCount) return null;
			if (slots == null) slots = Load();
			MVHairSwapSpec spec = slots[index];
			return spec != null && spec.IsActive ? spec.Clone() : null;
		}

		/// <summary>The hair a slot borrows, or null.</summary>
		public static MVHairSwapSpec GetSlot(int slot)
		{
			MVHairSwapSpec spec = GetSlotRaw(slot);
			return spec != null && spec.IsActive ? spec : null;
		}

		/// <summary>Also an entry with a donor but no hairstyle yet.</summary>
		public static MVHairSwapSpec GetSlotRaw(int slot)
		{
			return slot >= 0 && slot < SlotCount ? Slots[slot] : null;
		}

		/// <summary>For whoever stands in the slot now. Null, or an entry without a donor, clears it.</summary>
		public static void SetSlot(int slot, MVHairSwapSpec spec)
		{
			if (slot < 0 || slot >= SlotCount) return;
			MVHairSwapSpec[] all = Slots;
			if (spec == null || !spec.HasDonorCharacter)
			{
				if (all[slot] == null) return;
				all[slot] = null;
			}
			else
			{
				MVOnlyDeckCharacterLocalData wearer = Deck[slot];
				all[slot] = spec.Clone();
				all[slot].targetCharacterId = wearer.characterId;
				all[slot].targetUnit = wearer.unit;
			}
			Save();
		}

		/// <summary>Another donor: the hairstyle has to be chosen again, the settings stay.</summary>
		public static void SetDonorCharacter(int slot, int donorCharacterId)
		{
			MVHairSwapSpec spec = GetSlotRaw(slot)?.Clone() ?? new MVHairSwapSpec();
			if (spec.donorCharacterId == donorCharacterId) return;
			spec.donorCharacterId = donorCharacterId;
			spec.ClearActiveHair();
			SetSlot(slot, spec);
		}

		public static void ClearSlot(int slot) => SetSlot(slot, null);

		/// <summary>Any in the first slots: the rest belong to another MV.</summary>
		public static bool Any(int count) => Slots.Take(count).Any(s => s != null);

		/// <summary>After the deck changed: to where the wearers stand now (<see cref="PeekSlot"/> does not look).</summary>
		public static void Follow() => GetSlotRaw(0);

		public static void ClearAll()
		{
			if (!Any(SlotCount)) return;
			slots = new MVHairSwapSpec[SlotCount];
			Save();
		}
	}
}
