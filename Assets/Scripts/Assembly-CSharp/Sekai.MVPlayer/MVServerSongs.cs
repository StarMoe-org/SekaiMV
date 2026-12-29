using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ReSekai;
using Sekai.ApiData;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The songs another region has and Japan has not, of those that come with a film (a 2D MV or the original one): no region
	/// has a 3D MV of its own. Which ones these are is worked out from the tables, as for the costumes. A song's number is the
	/// same in every region that has it. Plain data and files, runs off the main thread.
	/// </summary>
	public static class MVServerSongs
	{
		public static readonly string[] Tables = { "musics", "musicVocals", "musicDifficulties", "musicArtists", "outsideCharacters" };

		/// <summary>The kinds of film and where their bundles are; the first one a song has is played.</summary>
		private static readonly (MusicCategory category, string folder)[] Films =
		{
			(MusicCategory.mv_2d, "live/2dmode/sekai_mv/"), (MusicCategory.original, "live/2dmode/original_mv/")
		};

		private const string SoundFolder = "music/long/", JacketFolder = "music/jacket/", PreviewFolder = "music/short/";

		public static bool IsSongBundle(string name) => name.StartsWith(SoundFolder, StringComparison.Ordinal) || name.StartsWith(JacketFolder, StringComparison.Ordinal)
			|| name.StartsWith(PreviewFolder, StringComparison.Ordinal) || Films.Any(f => name.StartsWith(f.folder, StringComparison.Ordinal));

		/// <param name="japan">The numbers of Japan's songs.</param>
		/// <param name="used">Gets the bundles the songs need.</param>
		/// <param name="region">The region's place in <see cref="MVServers.All"/>.</param>
		public static void Build(int region, string folder, HashSet<int> japan, Dictionary<string, MVServerBundle> bundles, ICollection<string> used, out MasterMusicAll[] songs, out MasterMusicCategory[] categories,
			out MasterOutsideCharacter[] singers)
		{
			var found = new List<MasterMusicAll>();
			var kinds = new List<MasterMusicCategory>();
			ILookup<int, JObject> vocals = Read(folder, "musicVocals").ToLookup(r => (int)r["musicId"]);
			ILookup<int, JObject> levels = Read(folder, "musicDifficulties").ToLookup(r => (int)r["musicId"]);
			Dictionary<int, JObject> artists = Read(folder, "musicArtists").GroupBy(r => (int)r["id"]).ToDictionary(g => g.Key, g => g.First());
			// Singers from outside the game are numbered by each region for itself, too.
			Dictionary<int, string> outside = Read(folder, "outsideCharacters").GroupBy(r => (int)r["id"]).ToDictionary(g => g.Key, g => (string)g.First()["name"]);
			var sing = new Dictionary<int, MasterOutsideCharacter>();
			foreach (JObject music in Read(folder, "musics"))
			{
				int id = (int)music["id"];
				if (japan.Contains(id)) continue;
				var films = Films.Where(f => bundles.ContainsKey(f.folder + id.ToString("0000"))).ToList();
				List<JObject> sung = vocals[id].Where(v => bundles.ContainsKey(SoundFolder + (string)v["assetbundleName"])).ToList();
				string jacket = JacketFolder + (string)music["assetbundleName"];
				if (films.Count == 0 || sung.Count == 0 || !bundles.ContainsKey(jacket)) continue;
				for (int i = 0; i < sung.Count; i++)
				{
					// Vocals are numbered by each region for itself.
					sung[i]["id"] = MVServerCostumes.FirstId + id * 100 + i;
					foreach (JToken c in sung[i]["characters"] as JArray ?? new JArray())
					{
						int singer = (int)c["characterId"];
						if ((string)c["characterType"] == "game_character" || !outside.TryGetValue(singer, out string name)) continue;
						int number = MVServerCostumes.FirstId + region * 100_000 + singer;
						c["characterId"] = number;
						sing[number] = new MasterOutsideCharacter { id = number, name = name };
					}
					used.Add(SoundFolder + (string)sung[i]["assetbundleName"]);
					string preview = PreviewFolder + (string)sung[i]["assetbundleName"];
					if (bundles.ContainsKey(preview)) used.Add(preview);
				}
				used.Add(jacket);
				foreach (var film in films)
				{
					used.Add(film.folder + id.ToString("0000"));
					kinds.Add(new MasterMusicCategory { id = MVServerCostumes.FirstId + kinds.Count, musicId = id, musicCategoryName = film.category.ToString() });
				}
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
			songs = found.ToArray();
			categories = kinds.ToArray();
			singers = sing.Values.ToArray();
		}

		private static List<JObject> Read(string folder, string table)
		{
			using (JsonTextReader r = MVServerCostumes.Open(folder, table)) return JArray.Load(r).OfType<JObject>().ToList();
		}
	}
}
