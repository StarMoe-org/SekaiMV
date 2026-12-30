using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Other names of the songs, for people who do not read Japanese: the Chinese titles (shown) and the English titles
	/// and the community's aliases (only searched). The public lists are fetched in the background
	/// once a day and kept in the app's folder; without them the search works on the master data alone.
	/// </summary>
	public static class MVNames
	{
		/// <summary>One public list: where it is, its file, and how the text becomes names.</summary>
		private sealed class Source
		{
			public string Url;
			public string File;
			public Action<JToken> Read;
		}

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

		private const double RefreshHours = 24;

		private static readonly Source[] Sources =
		{
			// Moesekai's translations of the game's Japanese texts (pjsk.moe).
			new Source { Url = "https://translation.exmeaning.com/files/translation/music.json", File = "zh.json", Read = ReadChinese },
			// The English server's master data, from the same mirror as the MoeSekai 源.
			new Source { Url = "https://metadata.pjsk.moe/en/master/musics.json", File = "en.json", Read = ReadEnglish },
			// The aliases players gave the songs (the Haruki bot's list, published by Moesekai).
			new Source { Url = "https://moe.exmeaning.com/data/music_alias/music_aliases.json", File = "aliases.json", Read = ReadAliases }
		};

		private static Dictionary<string, string> chinese = new Dictionary<string, string>();
		private static Dictionary<int, (string title, string[] people)> english = new Dictionary<int, (string, string[])>();
		private static Dictionary<int, string[]> aliases = new Dictionary<int, string[]>();
		private static readonly Dictionary<int, Entry> entries = new Dictionary<int, Entry>();
		private static int entriesVersion;
		private static bool loaded;
		private static bool refreshing;

		/// <summary>Bumped whenever names change, for lists filtered by them.</summary>
		public static int Version { get; private set; }

		private static string Folder => Path.Combine(ReSekai.ReSekaiPaths.AppData, "names");

		// ------------------------------------------------------------------ the public lists

		/// <summary>Reads the lists on disk (first call), then fetches the ones older than a day. Never fails.</summary>
		public static async UniTaskVoid RefreshAsync(bool online)
		{
			if (refreshing) return;
			refreshing = true;
			try
			{
				string folder = Folder;
				if (!loaded)
				{
					foreach (Source s in Sources)
					{
						string file = Path.Combine(folder, s.File);
						if (File.Exists(file)) await ReadAsync(s, () => File.ReadAllText(file));
					}
					loaded = true;
				}
				if (!online) return;
				foreach (Source s in Sources)
				{
					string file = Path.Combine(folder, s.File);
					if (File.Exists(file) && (DateTime.UtcNow - File.GetLastWriteTimeUtc(file)).TotalHours < RefreshHours) continue;
					try
					{
						byte[] bytes = await ReSekai.ReSekaiSync.GetBytesAsync(s.Url, CancellationToken.None, 30);
						string text = new UTF8Encoding(false).GetString(bytes).TrimStart('﻿');
						// Kept only when it reads as names.
						if (await ReadAsync(s, () => text)) MVSafeFile.Write(file, text);
					}
					catch (Exception ex)
					{
						Debug.LogWarning($"[SekaiMV] song names {s.File}: {ex.Message}");
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			finally
			{
				refreshing = false;
			}
		}

		private static async UniTask<bool> ReadAsync(Source s, Func<string> text)
		{
			try
			{
				JToken parsed = await UniTask.RunOnThreadPool(() => JToken.Parse(text()));
				s.Read(parsed);
				Version++;
				return true;
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiMV] song names {s.File}: {ex.Message}");
				return false;
			}
		}

		private static void ReadChinese(JToken t)
		{
			var map = new Dictionary<string, string>();
			foreach (JProperty p in ((JObject)t["title"]).Properties())
			{
				string name = ((string)p.Value)?.Trim();
				if (!string.IsNullOrEmpty(name)) map[p.Name] = name;
			}
			if (map.Count == 0) throw new InvalidDataException("no titles");
			chinese = map;
		}

		private static void ReadEnglish(JToken t)
		{
			var map = new Dictionary<int, (string, string[])>();
			foreach (JToken m in (JArray)t)
			{
				string title = (string)m["title"];
				if (string.IsNullOrEmpty(title)) continue;
				string[] people = new[] { (string)m["lyricist"], (string)m["composer"], (string)m["arranger"] }
					.Where(x => !string.IsNullOrEmpty(x) && x != "-").Distinct().ToArray();
				map[(int)m["id"]] = (title, people);
			}
			if (map.Count == 0) throw new InvalidDataException("no songs");
			english = map;
		}

		private static void ReadAliases(JToken t)
		{
			var map = new Dictionary<int, string[]>();
			foreach (JToken m in (JArray)t["musics"])
			{
				map[(int)m["music_id"]] = ((JArray)m["aliases"]).Select(a => (string)a).Where(a => !string.IsNullOrWhiteSpace(a)).ToArray();
			}
			if (map.Count == 0) throw new InvalidDataException("no songs");
			aliases = map;
		}

		// ------------------------------------------------------------------ names

		/// <summary>The song's Chinese title, or null when there is none or it is the title shown; under another region's title without a Chinese one, the Japanese.</summary>
		public static string Chinese(MasterMusicAll m)
		{
			string title = m?.music == null ? null : MVCatalog.JapanTitle(m);
			if (string.IsNullOrEmpty(title)) return null;
			// The title shown can be another region's: then the Japanese one is under it.
			if (!chinese.TryGetValue(title, out string name)) name = title;
			return string.Equals(name, m.music.title, StringComparison.OrdinalIgnoreCase) ? title == m.music.title ? null : title : name;
		}

		/// <summary>The English server's title, or null when there is none or it is the Japanese one.</summary>
		public static string English(MasterMusicAll m)
		{
			if (m?.music == null || !english.TryGetValue(m.id, out (string title, string[] people) e)) return null;
			return string.Equals(e.title, m.music.title, StringComparison.OrdinalIgnoreCase) ? null : e.title;
		}

		// ------------------------------------------------------------------ search

		/// <summary>
		/// Text reduced to what people type alike: lower case, full-width letters as half-width, katakana as hiragana, only
		/// letters and digits (no spaces, punctuation or stars).
		/// </summary>
		public static string Fold(string text)
		{
			if (string.IsNullOrEmpty(text)) return string.Empty;
			var sb = new StringBuilder(text.Length);
			foreach (char raw in text)
			{
				char c = raw;
				if (c >= '！' && c <= '～') c = (char)(c - 0xFEE0);
				if (c >= 'ァ' && c <= 'ヶ') c = (char)(c - 0x60);
				if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
			}
			return sb.ToString();
		}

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
			string q = Fold(word);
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
			foreach (string a in aliases.TryGetValue(m.id, out string[] list) ? list : new string[0])
			{
				string folded = Fold(a);
				if (folded.Length > 0) e.Aliases.Add((a, folded));
			}
			AddCredit(e, m.music.lyricist, "作词");
			AddCredit(e, m.music.composer, "作曲");
			AddCredit(e, m.music.arranger, "编曲");
			AddCredit(e, m.musicArtist?.name, "作者");
			AddCredit(e, m.musicArtist?.pronunciation, "作者");
			if (english.TryGetValue(m.id, out (string title, string[] people) en))
			{
				foreach (string p in en.people) AddCredit(e, p, "作者");
			}
			foreach (string s in singers(m).Distinct())
			{
				string folded = Fold(s);
				if (folded.Length > 0) e.Singers.Add((s, folded));
			}
			return e;
		}

		private static void AddName(Entry e, string text, string what)
		{
			string folded = Fold(text);
			if (folded.Length > 0 && e.Names.All(n => n.folded != folded)) e.Names.Add((text, folded, what));
		}

		private static void AddCredit(Entry e, string text, string what)
		{
			string folded = Fold(text);
			if (folded.Length > 0 && e.Credits.All(c => c.folded != folded)) e.Credits.Add((text, folded, what));
		}
	}
}
