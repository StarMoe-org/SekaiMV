using System;
using System.Collections.Generic;
using System.Linq;
using ReSekai;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Other names of the songs, for people who do not read Japanese: the Chinese titles (shown) and the English titles
	/// and the community's aliases (only searched), out of <see cref="ReSekaiSongNames"/>; without its lists the search works
	/// on the master data alone.
	/// </summary>
	public static class MVNames
	{
		/// <summary>How a song matched a search, best first.</summary>
		public enum Match
		{
			/// <summary>Its number, or a whole name or alias.</summary>
			Exact,
			/// <summary>A part of a title or a translation.</summary>
			Name,
			/// <summary>Who wrote it.</summary>
			Credits,
			/// <summary>A part of an alias: many are jokes that mention other songs.</summary>
			Alias,
			/// <summary>Who sings it.</summary>
			Singer,
			None
		}

		/// <summary>A search hit; <see cref="Why"/> says what matched when the list does not show it ("别名 …").</summary>
		public struct Hit
		{
			public Match Match;
			public string Why;
		}

		/// <summary>The names of one song, folded for comparing.</summary>
		private sealed class Entry
		{
			public string Id;
			/// <summary>Text, folded text, what it is (null = the list shows it).</summary>
			public readonly List<(string text, string folded, string what)> Names = new List<(string, string, string)>();
			public readonly List<(string text, string folded)> Aliases = new List<(string, string)>();
			public readonly List<(string text, string folded, string what)> Credits = new List<(string, string, string)>();
			public readonly List<(string text, string folded)> Singers = new List<(string, string)>();
		}

		private static readonly Dictionary<int, Entry> entries = new Dictionary<int, Entry>();
		private static int entriesVersion;

		/// <summary>Bumped whenever names change, for lists filtered by them.</summary>
		public static int Version => ReSekaiSongNames.Version;

		// ------------------------------------------------------------------ names

		/// <summary>The song's Chinese title, or null when there is none or it is the title shown; under another region's title without a Chinese one, the Japanese.</summary>
		public static string Chinese(MasterMusicAll m)
		{
			string title = m?.music == null ? null : MVCatalog.JapanTitle(m);
			if (string.IsNullOrEmpty(title)) return null;
			// The title shown can be another region's: then the Japanese one is under it.
			string name = ReSekaiSongNames.Chinese(title) ?? title;
			return string.Equals(name, m.music.title, StringComparison.OrdinalIgnoreCase) ? title == m.music.title ? null : title : name;
		}

		/// <summary>The English server's title, or null when there is none or it is the Japanese one.</summary>
		public static string English(MasterMusicAll m)
		{
			string title = m?.music == null ? null : ReSekaiSongNames.English(m.id).title;
			return title == null || string.Equals(title, m.music.title, StringComparison.OrdinalIgnoreCase) ? null : title;
		}

		// ------------------------------------------------------------------ search

		/// <summary>
		/// Whether the song answers the search: its number, title, reading, Chinese or English title, an alias, who wrote
		/// it or who sings it. Words separated by spaces must all be found, each anywhere ("deco 初音").
		/// </summary>
		public static Hit Find(MasterMusicAll m, string query, Func<MasterMusicAll, IEnumerable<string>> singers)
		{
			Entry e = Get(m, singers);
			query = (query ?? string.Empty).Trim();
			Hit whole = FindWord(m, e, query);
			if (whole.Match != Match.None) return whole;
			string[] words = query.Split(new[] { ' ', '　' }, StringSplitOptions.RemoveEmptyEntries);
			if (words.Length < 2) return whole;
			var hit = new Hit { Match = Match.Exact };
			foreach (string word in words)
			{
				Hit one = FindWord(m, e, word);
				if (one.Match == Match.None) return one;
				if (one.Match > hit.Match) hit.Match = one.Match;
				if (one.Why != null) hit.Why = one.Why;
			}
			return hit;
		}

		private static Hit FindWord(MasterMusicAll m, Entry e, string word)
		{
			if (e.Id == word) return new Hit { Match = Match.Exact };
			string q = ReSekaiSongNames.Fold(word);
			if (q.Length == 0)
			{
				// Only signs ("!!"): as they are written.
				bool same = word.Length > 0 && (m.music.title ?? string.Empty).IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0;
				return new Hit { Match = same ? Match.Name : Match.None };
			}
			// Bare numbers are in too many aliases ("??1"): those must be the alias as it is written.
			bool number = q.All(char.IsDigit);
			Hit best = new Hit { Match = Match.None };
			foreach ((string text, string folded, string what) n in e.Names)
			{
				if (n.folded == q || best.Match == Match.None && n.folded.Contains(q))
				{
					best = new Hit { Match = n.folded == q ? Match.Exact : Match.Name, Why = n.what == null ? null : n.what + " " + n.text };
				}
				if (best.Match == Match.Exact) return best;
			}
			foreach ((string text, string folded) a in e.Aliases)
			{
				if (number ? a.text == word : a.folded == q) return new Hit { Match = Match.Exact, Why = best.Match == Match.Name ? best.Why : "别名 " + a.text };
			}
			if (best.Match != Match.None) return best;
			foreach ((string text, string folded, string what) c in e.Credits)
			{
				if (c.folded.Contains(q)) return new Hit { Match = Match.Credits, Why = c.what + " " + c.text };
			}
			if (!number && q.Length >= 2)
			{
				foreach ((string text, string folded) a in e.Aliases)
				{
					if (a.folded.Contains(q)) return new Hit { Match = Match.Alias, Why = "别名 " + a.text };
				}
			}
			foreach ((string text, string folded) s in e.Singers)
			{
				if (s.folded.Contains(q)) return new Hit { Match = Match.Singer, Why = "演唱 " + s.text };
			}
			return new Hit { Match = Match.None };
		}

		/// <summary>After a sync: the songs are other objects now.</summary>
		public static void Clear()
		{
			entries.Clear();
		}

		private static Entry Get(MasterMusicAll m, Func<MasterMusicAll, IEnumerable<string>> singers)
		{
			if (entriesVersion != Version)
			{
				entriesVersion = Version;
				entries.Clear();
			}
			if (entries.TryGetValue(m.id, out Entry e)) return e;
			e = new Entry { Id = m.id.ToString() };
			entries[m.id] = e;
			string zh = Chinese(m);
			AddName(e, m.music.title, null);
			AddName(e, MVCatalog.JapanTitle(m), "日文");
			AddName(e, zh, null);
			AddName(e, m.music.pronunciation, null);
			AddName(e, English(m), "英文");
			foreach (string a in ReSekaiSongNames.Aliases(m.id))
			{
				string folded = ReSekaiSongNames.Fold(a);
				if (folded.Length > 0) e.Aliases.Add((a, folded));
			}
			AddCredit(e, m.music.lyricist, "作词");
			AddCredit(e, m.music.composer, "作曲");
			AddCredit(e, m.music.arranger, "编曲");
			AddCredit(e, m.musicArtist?.name, "作者");
			AddCredit(e, m.musicArtist?.pronunciation, "作者");
			foreach (string p in ReSekaiSongNames.English(m.id).people) AddCredit(e, p, "作者");
			foreach (string s in singers(m).Distinct())
			{
				string folded = ReSekaiSongNames.Fold(s);
				if (folded.Length > 0) e.Singers.Add((s, folded));
			}
			return e;
		}

		private static void AddName(Entry e, string text, string what)
		{
			string folded = ReSekaiSongNames.Fold(text);
			if (folded.Length > 0 && e.Names.All(n => n.folded != folded)) e.Names.Add((text, folded, what));
		}

		private static void AddCredit(Entry e, string text, string what)
		{
			string folded = ReSekaiSongNames.Fold(text);
			if (folded.Length > 0 && e.Credits.All(c => c.folded != folded)) e.Credits.Add((text, folded, what));
		}
	}
}
