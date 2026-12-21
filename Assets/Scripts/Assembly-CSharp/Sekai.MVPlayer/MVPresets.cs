using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// What the player set up for the MV-only deck, kept between MVs (own feature, no game counterpart: the game has one
	/// deck and resets nothing per song, the panel here starts every MV from its own members):
	/// <list type="bullet">
	/// <item>the costume last picked for a character (per unit version) is what it wears whenever it takes a slot again;</item>
	/// <item>an MV whose members or costumes were changed keeps them and gets them back when it is picked again;</item>
	/// <item>named lineups (members and costumes) can be put on any MV.</item>
	/// </list>
	/// One JSON file in the app's folder, written through a temp file.
	/// </summary>
	public static class MVPresets
	{
		public const int MaxNameLength = 24;

		/// <summary>A costume set as the deck keeps it: parts and the unit version they belong to.</summary>
		public class Costume
		{
			public int head;
			public int hair;
			public int body;
			public string unit;
		}

		/// <summary>One slot: the character, the unit version it stands as (the deck's slot unit) and what it wears.</summary>
		public class Member
		{
			public int character;
			public string unit;
			public Costume costume;
			public MVHairSwapSpec hairSwap;
		}

		public class Lineup
		{
			public string name;
			public List<Member> members = new List<Member>();
		}

		private class Worn
		{
			public int character;
			public string unit;
			public Costume costume;
		}

		private class Song
		{
			/// <summary>The panel's slot key: music id and member table (セカイver. / オリジナルver.).</summary>
			public string key;
			public List<Member> members = new List<Member>();
		}

		private class PlayedVocal
		{
			public int musicId;
			public int vocalId;
		}

		private class Store
		{
			public int version = 1;
			public List<Worn> worn = new List<Worn>();
			public List<Song> songs = new List<Song>();
			public List<Lineup> lineups = new List<Lineup>();
			public List<PlayedVocal> playedVocals = new List<PlayedVocal>();
		}

		private static Store store;

		/// <summary>The MV the panel shows (its slot key); changes made on the panel are kept for it.</summary>
		public static string CurrentSong { get; private set; }

		/// <summary>How many slots that MV plays.</summary>
		public static int CurrentSlots { get; private set; }

		public static void SetCurrent(string key, int slots)
		{
			CurrentSong = key;
			CurrentSlots = slots;
		}

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.AppData, "mv_presets.json");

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
					Debug.LogException(ex);
				}
				store = store ?? new Store();
				store.worn = store.worn ?? new List<Worn>();
				store.songs = store.songs ?? new List<Song>();
				store.lineups = store.lineups ?? new List<Lineup>();
				store.worn.RemoveAll(w => w?.costume == null);
				store.songs.RemoveAll(s => s?.members == null || string.IsNullOrEmpty(s.key));
				store.lineups.RemoveAll(l => l?.members == null || string.IsNullOrEmpty(l.name));
				store.playedVocals = (store.playedVocals ?? new List<PlayedVocal>())
					.Where(v => v != null && v.musicId > 0 && v.vocalId > 0)
					.GroupBy(v => v.musicId).Select(g => g.Last()).ToList();
				return store;
			}
		}

		private static void Save()
		{
			try
			{
				string path = FilePath;
				string temp = path + ".tmp";
				File.WriteAllText(temp, JsonConvert.SerializeObject(Data, Formatting.Indented));
				if (File.Exists(path)) File.Delete(path);
				File.Move(temp, path);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		public static Costume From(MVOnlyDeckCostumeLocalData c)
		{
			return c == null || c.bodyCostume3dId == 0 || c.hairCostume3dId == 0 ? null
				: new Costume { head = c.headCostume3dId, hair = c.hairCostume3dId, body = c.bodyCostume3dId, unit = c.unit };
		}

		public static bool Same(Costume a, Costume b)
		{
			return a != null && b != null && a.head == b.head && a.hair == b.hair && a.body == b.body;
		}

		private static string NormalizeUnit(string unit) => string.IsNullOrEmpty(unit) ? UnitType.none.ToString() : unit;

		public static bool SameCostume(Costume a, Costume b)
		{
			if (a == null || b == null) return a == b;
			return Same(a, b) && NormalizeUnit(a.unit) == NormalizeUnit(b.unit);
		}

		public static bool SameMember(Member a, Member b)
		{
			if (a == null || b == null) return a == b;
			if (a.character != b.character || NormalizeUnit(a.unit) != NormalizeUnit(b.unit) || !SameCostume(a.costume, b.costume)) return false;
			MVHairSwapSpec left = a.hairSwap?.IsActive == true ? a.hairSwap : null;
			MVHairSwapSpec right = b.hairSwap?.IsActive == true ? b.hairSwap : null;
			return left == null ? right == null : left.SameSettings(right);
		}

		public static bool ContainsLineup(IReadOnlyList<Member> current, int count)
		{
			if (current == null || current.Count != count) return false;
			// A six-member lineup also holds what a five-member MV shows.
			return Data.lineups.Any(l => l.members.Count >= count
				&& Enumerable.Range(0, count).All(i => SameMember(l.members[i], current[i])));
		}

		// ---- vocals that actually started playback (not previews)

		public static int? LastPlayedVocal(int musicId) => Data.playedVocals.FirstOrDefault(v => v.musicId == musicId)?.vocalId;

		public static void RememberPlayedVocal(int musicId, int vocalId)
		{
			if (musicId <= 0 || vocalId <= 0 || LastPlayedVocal(musicId) == vocalId) return;
			Data.playedVocals.RemoveAll(v => v.musicId == musicId);
			Data.playedVocals.Add(new PlayedVocal { musicId = musicId, vocalId = vocalId });
			Save();
		}

		// ---- costumes per character

		/// <summary>The costume last picked for this character in this unit version, or null.</summary>
		public static Costume WornBy(int character, string unit)
		{
			return Data.worn.FirstOrDefault(w => w.character == character && w.unit == unit)?.costume;
		}

		public static void RememberWorn(int character, string unit, Costume costume)
		{
			if (character == 0 || costume == null) return;
			Data.worn.RemoveAll(w => w.character == character && w.unit == unit);
			Data.worn.Add(new Worn { character = character, unit = unit, costume = costume });
			Save();
		}

		public static void ForgetWorn(int character, string unit)
		{
			if (Data.worn.RemoveAll(w => w.character == character && w.unit == unit) > 0) Save();
		}

		// ---- members per MV

		/// <summary>The members kept for an MV, or null when it starts from its own.</summary>
		public static List<Member> SongMembers(string key)
		{
			return Data.songs.FirstOrDefault(s => s.key == key)?.members;
		}

		public static bool HasSong(string key) => SongMembers(key) != null;

		/// <summary>Keeps the slots as they are now for the MV the panel shows.</summary>
		public static void KeepSong()
		{
			if (string.IsNullOrEmpty(CurrentSong) || CurrentSlots <= 0) return;
			List<Member> members = MVDeck.Capture(CurrentSlots);
			if (members.Count == 0) return;
			// Members beyond the slots shown (an MV with everybody on stage whose data is not read yet) stay.
			List<Member> kept = SongMembers(CurrentSong);
			if (kept != null) members.AddRange(kept.Skip(members.Count));
			Data.songs.RemoveAll(s => s.key == CurrentSong);
			Data.songs.Add(new Song { key = CurrentSong, members = members });
			Save();
		}

		public static void ForgetSong(string key)
		{
			if (Data.songs.RemoveAll(s => s.key == key) > 0) Save();
		}

		// ---- named lineups

		public static IReadOnlyList<Lineup> Lineups => Data.lineups;

		public static string CleanName(string name)
		{
			string clean = (name ?? string.Empty).Replace('\n', ' ').Replace('\r', ' ').Trim();
			return clean.Length > MaxNameLength ? clean.Substring(0, MaxNameLength) : clean;
		}

		public static string NextName()
		{
			for (int n = Data.lineups.Count + 1; ; n++)
			{
				string name = "阵容 " + n;
				if (Data.lineups.All(l => l.name != name)) return name;
			}
		}

		public static bool HasLineup(string name) => Data.lineups.Any(l => l.name == name);

		/// <summary>Saves the slots under a name (replacing a lineup of that name).</summary>
		public static void SaveLineup(string name, int count)
		{
			List<Member> members = MVDeck.Capture(count);
			if (members.Count == 0) return;
			int at = Data.lineups.FindIndex(l => l.name == name);
			var lineup = new Lineup { name = name, members = members };
			if (at >= 0) Data.lineups[at] = lineup;
			else Data.lineups.Add(lineup);
			Save();
		}

		public static void DeleteLineup(string name)
		{
			if (Data.lineups.RemoveAll(l => l.name == name) > 0) Save();
		}
	}
}
