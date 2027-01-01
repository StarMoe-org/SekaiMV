using System;
using System.Collections.Generic;
using System.Linq;
using ReSekai;
using Sekai.ApiData;

namespace Sekai.MVPlayer
{
	/// <summary>The kinds of MV: on the stage, the game's 2D one, and the original film.</summary>
	[Flags]
	public enum MVKind : byte
	{
		None = 0,
		Stage = 1,
		Film = 2,
		Original = 4,
		All = Stage | Film | Original
	}

	/// <summary>
	/// The songs of all open servers (<see cref="MVServers.Open"/>) as one list. An MV is a song and a kind; which servers
	/// have it is known for each. Titles and dates are those of 主区服 where it has the song, else the first open server's.
	/// </summary>
	public static class MVCatalog
	{
		public static readonly MVKind[] Kinds = { MVKind.Stage, MVKind.Film, MVKind.Original };

		public static readonly string[] KindNames = { "3D MV", "2D MV", "原版 MV" };

		/// <summary>In a badge.</summary>
		public static readonly string[] KindShort = { "3D", "2D", "原版" };

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static AssetBundleManager Bundles => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;

		/// <summary>The open servers that have a kind of a song, in the order of <see cref="Kinds"/>.</summary>
		private static readonly Dictionary<int, ReSekaiServer[][]> owners = new Dictionary<int, ReSekaiServer[][]>();

		/// <summary>Japan's own title, reading and date of the songs that show another region's now.</summary>
		private static readonly Dictionary<int, (string title, long published)> japanSongs = new Dictionary<int, (string, long)>();

		/// <summary>Songs that are in the master data and not Japan's.</summary>
		private static readonly HashSet<int> added = new HashSet<int>();

		private static readonly List<MasterMusicVocal> addedVocals = new List<MasterMusicVocal>();

		private static readonly ReSekaiServer[] None = new ReSekaiServer[0];

		public static int IndexOf(MVKind kind) => Array.IndexOf(Kinds, kind);

		public static string NameOf(MVKind kind) => KindNames[IndexOf(kind)];

		public static ReSekaiServer[] OwnersOf(int musicId, MVKind kind) => owners.TryGetValue(musicId, out ReSekaiServer[][] all) ? all[IndexOf(kind)] : None;

		/// <summary>The kinds of MV any open server has of a song.</summary>
		public static MVKind KindsOf(int musicId)
		{
			MVKind kinds = MVKind.None;
			foreach (MVKind kind in Kinds)
			{
				if (OwnersOf(musicId, kind).Length > 0) kinds |= kind;
			}
			return kinds;
		}

		public static bool Has(int musicId, MVKind kind) => OwnersOf(musicId, kind).Length > 0;

		/// <summary>The kind to begin with: the stage where there is one.</summary>
		public static MVKind FirstOf(int musicId)
		{
			MVKind has = KindsOf(musicId);
			return Kinds.FirstOrDefault(k => (has & k) != 0);
		}

		public static bool HasFilms => owners.Values.Any(o => o[1].Length + o[2].Length > 0);

		/// <summary>In Japan's tables, whether Japan is open or not.</summary>
		public static bool IsJapans(int musicId) => !added.Contains(musicId);

		/// <summary>A song's title in Japan, which the lists of translations go by.</summary>
		public static string JapanTitle(MasterMusicAll m) => japanSongs.TryGetValue(m.id, out var own) ? own.title : m.music?.title;

		/// <summary>The open servers that have a version of a song.</summary>
		public static ReSekaiServer[] OwnersOf(MasterMusicVocal vocal)
		{
			return MVServers.Open.Where(s => s == MVServers.Japan ? vocal.id < MVServerCostumes.FirstId : MVServers.SetOf(s)?.VocalNames.Contains(vocal.assetbundleName) == true).ToArray();
		}

		/// <summary>The versions of a song the open servers have.</summary>
		public static MasterMusicVocal[] VocalsOf(MasterMusicAll music)
		{
			MasterMusicVocal[] all = (music?.musicVocals ?? new MasterMusicVocal[0]).Where(v => v != null).ToArray();
			if (MVServers.Open.Contains(MVServers.Japan)) return all;
			MasterMusicVocal[] there = all.Where(v => OwnersOf(v).Length > 0).ToArray();
			return there.Length > 0 ? there : all;
		}

		/// <summary>The bundle of a film; a 2D MV can have another one, or none, for a version of the song.</summary>
		public static string FilmBundle(int musicId, int vocalId, MVKind kind)
		{
			return kind == MVKind.Original ? AssetBundleNames.Get2DModeOriginalMVAssetBundleName(musicId.ToString("0000"))
				: AssetBundleNames.Get2DModeSekaiMVAssetBundleName(musicId, MusicUtility.ResolveMv2dVariant(musicId, vocalId));
		}

		/// <summary>Whether this version of the song goes with this kind of MV.</summary>
		public static bool Fits(int musicId, int vocalId, MVKind kind) => kind == MVKind.Stage || Bundles.ExistsBundleFile(FilmBundle(musicId, vocalId, kind));

		public static LiveSettingData.LiveModeType ModeOf(MVKind kind) => kind == MVKind.Film ? LiveSettingData.LiveModeType.Mode2D : kind == MVKind.Original ? LiveSettingData.LiveModeType.OriginalMV : LiveSettingData.LiveModeType.High3D;

		// ---------------------------------------------------------------- what Japan has

		private static MVKind KindOf(MasterMusicCategory c)
		{
			switch (c.musicCategoryName)
			{
			case nameof(MusicCategory.mv): return MVKind.Stage;
			case nameof(MusicCategory.mv_2d): return MVKind.Film;
			case nameof(MusicCategory.original): return MVKind.Original;
			default: return MVKind.None;
			}
		}

		private static bool IsJapans(MasterMusicCategory c) => c.id < MVServerCostumes.FirstId;

		/// <summary>The film of a row is in the bundle list. Not <see cref="Fits"/>: the game's clock, which that goes by, is not set yet at the start.</summary>
		private static bool IsThere(MasterMusicCategory c, MVKind kind)
		{
			if (kind == MVKind.Original) return Bundles.ExistsBundleFile(AssetBundleNames.Get2DModeOriginalMVAssetBundleName(c.musicId.ToString("0000")));
			if (kind != MVKind.Film) return kind == MVKind.Stage;
			MasterMusicAssetVariant own = c.musicAssetVariantId == 0 ? null : Master.GetMasterMusicAssetVariant((int?)c.musicAssetVariantId);
			return (own != null || c.musicAssetVariantId == 0) && Bundles.ExistsBundleFile(AssetBundleNames.Get2DModeSekaiMVAssetBundleName(c.musicId, own));
		}

		/// <summary>For comparing another region's songs with: everything in Japan's tables, out or not.</summary>
		internal static Dictionary<int, MVServerSongs.JapanSong> JapanSongs()
		{
			var songs = new Dictionary<int, MVServerSongs.JapanSong>();
			foreach (KeyValuePair<int, MasterMusicAll> pair in Master.GetMasterMusicAllMap())
			{
				if (added.Contains(pair.Key)) continue;
				MVKind kinds = MVKind.None;
				foreach (MasterMusicCategory c in Master.GetMusicCategoryEntries(pair.Key).Where(IsJapans)) kinds |= KindOf(c);
				songs[pair.Key] = new MVServerSongs.JapanSong
				{
					Kinds = kinds,
					Vocals = new HashSet<string>((pair.Value.musicVocals ?? new MasterMusicVocal[0]).Where(v => v != null && v.id < MVServerCostumes.FirstId).Select(v => v.assetbundleName), StringComparer.Ordinal)
				};
			}
			return songs;
		}

		// ---------------------------------------------------------------- merge

		/// <summary>The master data was read anew.</summary>
		internal static void Forget()
		{
			owners.Clear();
			japanSongs.Clear();
			added.Clear();
			addedVocals.Clear();
		}

		/// <summary>From MVServers, whenever what is open or what it has changes: takes out what was added and puts in what is there now.</summary>
		internal static void Build(List<ReSekaiOtherServer> others, ReSekaiServer main, long now)
		{
			MasterDataManager master = Master;
			Dictionary<int, MasterMusicAll> all = master.GetMasterMusicAllMap();
			master.RemoveServerVocals(addedVocals);
			master.RemoveServerSongs(added);
			foreach (var pair in japanSongs)
			{
				if (!all.TryGetValue(pair.Key, out MasterMusicAll m)) continue;
				m.music.title = pair.Value.title;
				m.music.publishedAt = pair.Value.published;
			}
			owners.Clear();
			japanSongs.Clear();
			added.Clear();
			addedVocals.Clear();
			bool japan = MVServers.Open.Contains(MVServers.Japan);
			int[] japans = all.Keys.ToArray();

			// What only the others have. A song that is out in none of them yet is not there at all. Its rows are the first
			// server's, 主区服 before the others.
			var vocalIds = new HashSet<int>();
			foreach (ReSekaiOtherServer server in others.OrderBy(s => s == main ? 0 : 1))
			{
				MVServerCostumes set = MVServers.SetOf(server);
				MasterMusicAll[] songs = set.Songs.Where(m => !all.ContainsKey(m.id) && set.AllSongs[m.id].Published <= now).ToArray();
				var ids = new HashSet<int>(songs.Select(m => m.id));
				// Films of Japan's songs that Japan has not.
				MasterMusicCategory[] films = set.SongCategories.Where(c => ids.Contains(c.musicId)
					|| !added.Contains(c.musicId) && all.ContainsKey(c.musicId) && set.AllSongs[c.musicId].Published <= now && !master.GetMusicCategoryEntries(c.musicId).Any(x => x.musicCategoryName == c.musicCategoryName)).ToArray();
				master.AddServerSongs(songs, films, set.Singers);
				added.UnionWith(ids);
				MasterMusicVocal[] vocals = set.Vocals.Where(v => all.ContainsKey(v.musicId) && set.AllSongs[v.musicId].Published <= now && vocalIds.Add(v.id)).ToArray();
				master.AddServerVocals(vocals);
				addedVocals.AddRange(vocals);
			}

			// Who has what.
			foreach (int id in japans.Concat(added).ToList())
			{
				MasterMusicAll m = all[id];
				if (m.music == null) continue;
				var kinds = new List<ReSekaiServer>[Kinds.Length];
				for (int i = 0; i < kinds.Length; i++) kinds[i] = new List<ReSekaiServer>();
				string title = null;
				long date = MVServers.Never;
				bool isMain = false;
				void Own(ReSekaiServer server, MVKind has, string called, long published)
				{
					if (has == MVKind.None) return;
					for (int i = 0; i < Kinds.Length; i++)
					{
						if ((has & Kinds[i]) != 0) kinds[i].Add(server);
					}
					if (server == main)
					{
						isMain = true;
						title = called;
						date = published;
					}
					else if (!isMain)
					{
						title = title ?? called;
						date = Math.Min(date, published);
					}
				}
				if (!added.Contains(id))
				{
					MVKind has = MVKind.None;
					if (japan && MVSelectionSettings.IsPublished(m.music.publishedAt, now))
					{
						foreach (MasterMusicCategory c in master.GetMusicCategoryEntries(id))
						{
							if (!IsJapans(c) || !MVSelectionSettings.IsPublished(c.publishedAt, now)) continue;
							MVKind kind = KindOf(c);
							if ((has & kind) == 0 && IsThere(c, kind)) has |= kind;
						}
					}
					Own(MVServers.Japan, has, m.music.title, m.music.publishedAt);
				}
				foreach (ReSekaiOtherServer server in others)
				{
					if (MVServers.SetOf(server).AllSongs.TryGetValue(id, out MVServerSongs.Song s) && s.Published <= now) Own(server, s.Kinds, s.Title, s.Published);
				}
				owners[id] = kinds.Select(k => k.ToArray()).ToArray();
				// A song nobody open has keeps its title: another list may still name it.
				if (string.IsNullOrEmpty(title)) title = m.music.title;
				if (kinds.All(k => k.Count == 0) && japan) date = m.music.publishedAt;
				if (title == m.music.title && date == m.music.publishedAt) continue;
				japanSongs[id] = (m.music.title, m.music.publishedAt);
				m.music.title = title;
				m.music.publishedAt = date;
			}
		}
	}
}
