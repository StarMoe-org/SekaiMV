using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace ReSekai
{
	/// <summary>
	/// Other names of the songs, for people who do not read Japanese: Chinese titles, English titles and the community's
	/// aliases, for the searches of SekaiMV and SekaiVL. The public lists are fetched in the background once a day and kept
	/// in the app's folder.
	/// </summary>
	public static class ReSekaiSongNames
	{
		/// <summary>One public list: where it is, its file, and how the text becomes names.</summary>
		private sealed class Source
		{
			public string Url;
			public string File;
			public Action<JToken> Read;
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
		private static bool loaded;
		private static bool refreshing;

		/// <summary>Bumped whenever names change, for lists filtered by them.</summary>
		public static int Version { get; private set; }

		private static string Folder => Path.Combine(ReSekaiPaths.AppData, "names");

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
						byte[] bytes = await ReSekaiSync.GetBytesAsync(s.Url, CancellationToken.None, 30);
						string text = new UTF8Encoding(false).GetString(bytes).TrimStart('﻿');
						// Kept only when it reads as names.
						if (await ReadAsync(s, () => text)) ReSekaiCache.WriteAllBytes(file, new UTF8Encoding(false).GetBytes(text), replace: true);
					}
					catch (Exception ex)
					{
						Debug.LogWarning($"[ReSekaiSongNames] song names {s.File}: {ex.Message}");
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
				Debug.LogWarning($"[ReSekaiSongNames] song names {s.File}: {ex.Message}");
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

		// ------------------------------------------------------------------ what they say

		/// <summary>The Chinese title of a song by its title in Japan; null when there is none.</summary>
		public static string Chinese(string japanTitle) => japanTitle != null && chinese.TryGetValue(japanTitle, out string name) ? name : null;

		/// <summary>The global version's title (null when it has none) and who wrote the song.</summary>
		public static (string title, string[] people) English(int musicId) => english.TryGetValue(musicId, out (string title, string[] people) e) ? e : (null, Array.Empty<string>());

		public static string[] Aliases(int musicId) => aliases.TryGetValue(musicId, out string[] list) ? list : Array.Empty<string>();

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
	}
}
