using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ReSekai;
using Sekai.ApiData;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The songs of another region: which it has, with its titles and dates and the kinds of MV they have there; whole, those
	/// Japan has not and that come with a film (a 2D MV or the original one; no region has a 3D MV of its own); and what
	/// Japan's songs have only there, a film or a version sung by others. All of it is worked out from the tables. A song's
	/// number is the same in every region that has it. Plain data and files, runs off the main thread.
	/// </summary>
	public static class MVServerSongs
	{
		public static readonly string[] Tables = { "musics", "musicVocals", "musicDifficulties", "musicArtists", "outsideCharacters" };

		public struct Song
		{
			public string Title;
			public long Published;
			public MVKind Kinds;
		}

		/// <summary>What is needed of a song of Japan's to compare with.</summary>
		public sealed class JapanSong
		{
			public MVKind Kinds;
			public HashSet<string> Vocals;
		}

		/// <summary>The kinds of film and where their bundles are.</summary>
		private static readonly (MVKind kind, MusicCategory category, string folder)[] Films =
		{
			(MVKind.Film, MusicCategory.mv_2d, "live/2dmode/sekai_mv/"), (MVKind.Original, MusicCategory.original, "live/2dmode/original_mv/")
		};

		private const string SoundFolder = "music/long/", JacketFolder = "music/jacket/", PreviewFolder = "music/short/";

		public static bool IsSongBundle(string name) => name.StartsWith(SoundFolder, StringComparison.Ordinal) || name.StartsWith(JacketFolder, StringComparison.Ordinal)
			|| name.StartsWith(PreviewFolder, StringComparison.Ordinal) || Films.Any(f => name.StartsWith(f.folder, StringComparison.Ordinal));

		/// <summary>A version of a song Japan has, named after its sound file: the same number whichever region it is found in, and in every run.</summary>
		private static int VocalId(int musicId, string name)
		{
			uint hash = 2166136261u;
			foreach (char c in name) hash = (hash ^ c) * 16777619u;
			return MVServerCostumes.FirstId + musicId * 100 + 40 + (int)(hash % 60u);
		}

		/// <param name="region">The region's place in <see cref="MVServers.Others"/>.</param>
		/// <param name="used">Gets the bundles the songs need.</param>
		/// <param name="result">Gets the songs.</param>
		public static void Build(int region, string folder, Dictionary<int, JapanSong> japan, Dictionary<string, MVServerBundle> bundles, ICollection<string> used, MVServerCostumes result)
		{
			var found = new List<MasterMusicAll>();
			var categories = new List<MasterMusicCategory>();
			var versions = new List<MasterMusicVocal>();
			result.AllSongs = new Dictionary<int, Song>();
			result.VocalNames = new HashSet<string>(StringComparer.Ordinal);
			ILookup<int, JObject> vocals = Read(folder, "musicVocals").ToLookup(r => (int)r["musicId"]);
			ILookup<int, JObject> levels = Read(folder, "musicDifficulties").ToLookup(r => (int)r["musicId"]);
			Dictionary<int, JObject> artists = Read(folder, "musicArtists").GroupBy(r => (int)r["id"]).ToDictionary(g => g.Key, g => g.First());
			// Singers from outside the game are numbered by each region for itself, too.
			Dictionary<int, string> outside = Read(folder, "outsideCharacters").GroupBy(r => (int)r["id"]).ToDictionary(g => g.Key, g => (string)g.First()["name"]);
			var sing = new Dictionary<int, MasterOutsideCharacter>();

			// A vocal's row, taken over: its number is made here, those of the singers from outside too, its sound comes from the region.
			void Take(JObject vocal, int id)
			{
				vocal["id"] = id;
				foreach (JToken c in vocal["characters"] as JArray ?? new JArray())
				{
					int singer = (int)c["characterId"];
					if ((string)c["characterType"] == "game_character" || !outside.TryGetValue(singer, out string name)) continue;
					int number = MVServerCostumes.FirstId + region * 100_000 + singer;
					c["characterId"] = number;
					sing[number] = new MasterOutsideCharacter { id = number, name = name };
				}
				string sound = (string)vocal["assetbundleName"];
				used.Add(SoundFolder + sound);
				if (bundles.ContainsKey(PreviewFolder + sound)) used.Add(PreviewFolder + sound);
			}
			void AddFilm((MVKind kind, MusicCategory category, string folder) film, int id)
			{
				used.Add(film.folder + id.ToString("0000"));
				categories.Add(new MasterMusicCategory { id = MVServerCostumes.FirstId + categories.Count, musicId = id, musicCategoryName = film.category.ToString() });
			}

			foreach (JObject music in Read(folder, "musics"))
			{
				int id = (int)music["id"];
				string title = (string)music["title"], jacket = JacketFolder + (string)music["assetbundleName"];
				var films = Films.Where(f => bundles.ContainsKey(f.folder + id.ToString("0000"))).ToList();
				List<JObject> sung = vocals[id].Where(v => bundles.ContainsKey(SoundFolder + (string)v["assetbundleName"])).ToList();
				var song = new Song { Title = title, Published = (long?)music["publishedAt"] ?? 0L };
				foreach (JObject v in sung) result.VocalNames.Add((string)v["assetbundleName"]);

				if (japan.TryGetValue(id, out JapanSong there))
				{
					// The region's own list of kinds; a film only one of the versions has is in its list as one of the song.
					var named = new HashSet<string>((music["categories"] as JArray ?? new JArray()).Select(c => c.Type == JTokenType.String ? (string)c : (string)c["musicCategoryName"]));
					if (named.Contains(nameof(MusicCategory.mv)) && (there.Kinds & MVKind.Stage) != 0) song.Kinds |= MVKind.Stage;
					foreach (var film in Films)
					{
						if (!named.Contains(film.category.ToString())) continue;
						bool isHere = films.Contains(film);
						if ((there.Kinds & film.kind) == 0 && isHere) AddFilm(film, id);
						if ((there.Kinds & film.kind) != 0 || isHere) song.Kinds |= film.kind;
					}
					foreach (JObject v in sung)
					{
						string sound = (string)v["assetbundleName"];
						if (song.Kinds == MVKind.None || there.Vocals.Contains(sound)) continue;
						Take(v, VocalId(id, sound));
						versions.Add(CP.BinarySerializer.Deserialize<MasterMusicVocal>(ReSekaiJson.JsonToMsgpack(v.ToString(Formatting.None))));
					}
					result.AllSongs[id] = song;
					continue;
				}

				if (films.Count == 0 || sung.Count == 0 || !bundles.ContainsKey(jacket)) continue;
				for (int i = 0; i < sung.Count; i++) Take(sung[i], MVServerCostumes.FirstId + id * 100 + i);
				used.Add(jacket);
				foreach (var film in films)
				{
					AddFilm(film, id);
					song.Kinds |= film.kind;
				}
				result.AllSongs[id] = song;
				music.Remove("categories");
				music.Remove("infos");
				music.Remove("musicCollaborationId");   // the region's own numbers
				var all = new JObject
				{
					["id"] = id, ["music"] = music, ["musicDifficulties"] = new JArray(levels[id]), ["musicVocals"] = new JArray(sung),
					["musicAchievements"] = new JArray(), ["musicVideoCharacters"] = new JArray()
				};
				if (artists.TryGetValue((int?)music["creatorArtistId"] ?? 0, out JObject artist)) all["musicArtist"] = artist;
				found.Add(CP.BinarySerializer.Deserialize<MasterMusicAll>(ReSekaiJson.JsonToMsgpack(all.ToString(Formatting.None))));
			}
			result.Songs = found.ToArray();
			result.SongCategories = categories.ToArray();
			result.Singers = sing.Values.ToArray();
			result.Vocals = versions.ToArray();
		}

		private static List<JObject> Read(string folder, string table)
		{
			using (JsonTextReader r = MVServerCostumes.Open(folder, table)) return JArray.Load(r).OfType<JObject>().ToList();
		}
	}
}
