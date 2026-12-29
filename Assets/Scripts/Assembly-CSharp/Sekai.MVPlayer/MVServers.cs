using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;
using Debug = UnityEngine.Debug;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Another region's game: its short name in the addresses of its tables, and where its bundles and thumbnails are. {0} is
	/// its asset version (6.4.0), {1} android or ios.
	/// </summary>
	public sealed class MVServer
	{
		public string Key, Name, BuildUrl, BundleUrl;

		/// <summary>
		/// The global version is built like Japan's: tables with Japan's columns, a list at <see cref="ListUrl"/>, and hosts
		/// that carry a name asked for at <see cref="BuildUrl"/>. {0} host name, {1} asset version, {2} asset hash, {3} system;
		/// for BuildUrl {0} app version, {1} app hash.
		/// </summary>
		public bool IsGlobal;
		public string ListUrl;

		/// <summary>What its lists are encrypted with (base64); null: as Japan's.</summary>
		public string ListKey, ListIv;

		public string[] Tables => (IsGlobal ? MVServerCostumes.GlobalTables : MVServerCostumes.Tables).Concat(MVServerSongs.Tables).ToArray();

		/// <summary>One picture a costume, at the same places for every region.</summary>
		public string[] ThumbnailUrls => new[] { $"https://storage.exmeaning.com/sekai-{Key}-assets/thumbnail/costume/", $"https://storage.pjsk.moe/sekai-{Key}-assets/thumbnail/costume/" };

		/// <summary>The name in a badge with several regions.</summary>
		public string Short => Key.ToUpperInvariant();

		/// <summary>Its tables are published next to Japan's, at the same places.</summary>
		public IEnumerable<string> TableSources => EnvironmentConfig.MasterDataSourceUrls.Select(u => u.Replace("/jp/", "/" + Key + "/").Replace("-masterdata-jp/", "-masterdata-" + Key + "/"));
	}

	/// <summary>
	/// The costumes other regions have and Japan has not, next to Japan's. Nothing about which ones these are is in the
	/// app: they are worked out from both regions' current tables whenever one of them changes
	/// (<see cref="MVServerCostumes"/>), so an update of the other region comes in as one of Japan's does. Whatever goes
	/// wrong here leaves Japan's data as it is.
	/// </summary>
	public static class MVServers
	{
		public static readonly MVServer[] All =
		{
			new MVServer
			{
				Key = "cn", Name = "国服",
				BuildUrl = "https://lf3-mkcncdn-tos.dailygn.com/obj/rt-game-lf/gdl_app_5236/Mainland/{0}/Release/cn_online/{1}/version",
				BundleUrl = "https://lf3-mkcncdn-tos.dailygn.com/obj/sf-game-lf/gdl_app_5236/AssetBundle/{0}/Release/cn_online/"
			},
			new MVServer
			{
				Key = "tw", Name = "台服",
				BuildUrl = "https://lf16-mkovscdn-sg.bytedgame.com/obj/rt-game-alisg/gdl_app_5245/Oversea/{0}/Release/online/{1}/version",
				BundleUrl = "https://lf16-mkovscdn-sg.bytedgame.com/obj/sf-game-alisg/gdl_app_5245/AssetBundle/{0}/Release/online/"
			},
			new MVServer
			{
				Key = "en", Name = "国际服", IsGlobal = true,
				BuildUrl = "https://game-version.sekai-en.com/{0}/{1}",
				ListUrl = "https://n-production-{0}-assetbundle-info.sekai-en.com/api/version/{1}/{2}/os/{3}",
				BundleUrl = "https://n-production-{0}-assetbundle.sekai-en.com/{1}/{2}/{3}/",
				ListKey = "3zhCFLKaOt+/G9nuWxb4hA==", ListIv = "foVskHmH+K7Gr8DFRzj8fg=="
			},
			new MVServer
			{
				Key = "kr", Name = "韩服",
				BuildUrl = "https://lf19-mkkr.bytedgame.com/obj/rt-game-alisg/gdl_app_292248/Oversea/{0}/Release/kr_online/{1}/version",
				BundleUrl = "https://lf19-mkkr.bytedgame.com/obj/sf-game-alisg/gdl_app_292248/AssetBundle/{0}/Release/kr_online/"
			}
		};

		private const string PrefOn = "SekaiMV.OtherServers";
		private const int VersionTimeout = 10, TableTimeout = 180, ManifestTimeout = 180, PictureTimeout = 30;
		private const float SlowTable = 6f, SlowPicture = 3f;

		private static readonly MVServer[] None = new MVServer[0];

		/// <summary>What each region's last sync left, for the regions that are on.</summary>
		private static readonly Dictionary<MVServer, MVServerCostumes> sets = new Dictionary<MVServer, MVServerCostumes>();

		/// <summary>The regions a costume is out in, in the order of <see cref="All"/>: many are in several.</summary>
		private static readonly Dictionary<int, MVServer[]> costumes = new Dictionary<int, MVServer[]>();

		/// <summary>The same for songs.</summary>
		private static readonly Dictionary<int, MVServer[]> songs = new Dictionary<int, MVServer[]>();
		private static readonly Dictionary<string, string> urls = new Dictionary<string, string>(StringComparer.Ordinal);
		private static bool fontsAdded;

		/// <summary>The settings' switch of a region. China's is on unless switched off, the others are off until switched on.</summary>
		public static bool IsOn(MVServer server) => PlayerPrefs.GetInt(PrefOf(server), server.Key == "cn" ? 1 : 0) != 0;

		private static string PrefOf(MVServer server) => server.Key == "cn" ? PrefOn : PrefOn + "." + server.Key;

		/// <summary>
		/// Off: the region's costumes go at once and nothing is asked of its servers; who wears one is in the default until it
		/// is on again, what is saved stays. On: they come back from the disk and are updated.
		/// </summary>
		public static void Switch(MVServer server, bool on, bool online)
		{
			PlayerPrefs.SetInt(PrefOf(server), on ? 1 : 0);
			PlayerPrefs.Save();
			if (on)
			{
				updated = true;
				if (online) Update();
				return;
			}
			sets.Remove(server);
			AddAll();
			MVWardrobe.Apply();
		}

		/// <summary>The regions that have costumes on the page now.</summary>
		public static IEnumerable<MVServer> Loaded => All.Where(s => sets.ContainsKey(s));

		/// <summary>The first region a costume was taken from, null for Japan's.</summary>
		public static MVServer Of(int costume3dId) => costumes.TryGetValue(costume3dId, out MVServer[] owners) ? owners[0] : null;

		/// <summary>All regions a costume is out in; none for Japan's.</summary>
		public static MVServer[] OwnersOf(int costume3dId) => costumes.TryGetValue(costume3dId, out MVServer[] owners) ? owners : None;

		/// <summary>The regions a song is out in; none for Japan's.</summary>
		public static MVServer[] OwnersOfSong(int musicId) => songs.TryGetValue(musicId, out MVServer[] owners) ? owners : None;

		/// <summary>A song Japan has not: a film with its song, no stage and no members.</summary>
		public static bool IsSong(int musicId) => songs.ContainsKey(musicId);

		public static bool HasSongs => songs.Count > 0;

		/// <summary>The full address of another region's bundle (no signature needed), null for Japan's.</summary>
		public static string UrlOf(string bundleName) => bundleName != null && urls.TryGetValue(bundleName, out string url) ? url : null;

		/// <summary>The region a costume picture's name belongs to, null for Japan's.</summary>
		public static MVServer ThumbnailOf(string name)
		{
			int end = name == null ? -1 : name.IndexOf(MVServerCostumes.PictureMark);
			return end <= 0 ? null : Array.Find(All, s => s.Key.Length == end && name.StartsWith(s.Key, StringComparison.Ordinal));
		}

		/// <summary>
		/// Another region's model may bring its own copy of the shader Japan keeps in shader/live. The live one is used
		/// instead, as for every other model: its variants are warmed up and what the app corrects in it holds here too.
		/// A shader shader/live does not have (a costume's own) stays.
		/// </summary>
		public static void UseLiveShaders(string bundleName, GameObject prefab)
		{
			if (prefab == null || UrlOf(bundleName) == null) return;
			AssetManager assets = CP.SingletonMonoBehaviour<AssetManager>.Instance;
			try
			{
				AssetBundle bundle = assets.LoadAssetBundle(MVServerCostumes.LiveShaders).AB;
				if (bundle == null) return;
				var shaders = new Dictionary<string, Shader>();
				foreach (Shader s in bundle.LoadAllAssets<Shader>()) shaders[s.name] = s;
				foreach (Material m in prefab.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Where(m => m != null && m.shader != null).Distinct())
				{
					if (!shaders.TryGetValue(m.shader.name, out Shader shader) || shader == m.shader) continue;
					int queue = m.renderQueue;
					m.shader = shader;
					m.renderQueue = queue;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[MVServers] shaders of {bundleName}: {ex.Message}");
			}
			finally
			{
				assets.Dispose(MVServerCostumes.LiveShaders); // counted: the model's bundle holds it too (MVServerCostumes makes it depend on it)
			}
		}

		private static string Folder(MVServer server) => Path.Combine(ReSekaiPaths.Cache, "servers", server.Key);

		// ---------------------------------------------------------------- pictures

		private static readonly Dictionary<string, WeakReference<Texture2D>> pictures = new Dictionary<string, WeakReference<Texture2D>>(StringComparer.Ordinal);
		private static readonly SemaphoreSlim pictureGate = new SemaphoreSlim(6);

		/// <summary>
		/// A costume's picture, downloaded once and then read from the disk; null when it cannot be had. Nothing holds the
		/// textures here: Unity frees those no cell shows when it clears unused assets, as with a bundle's.
		/// </summary>
		public static async UniTask<Texture2D> LoadThumbnailAsync(string name)
		{
			MVServer server = ThumbnailOf(name);
			if (server == null) return null;
			if (pictures.TryGetValue(name, out WeakReference<Texture2D> kept) && kept.TryGetTarget(out Texture2D have) && have != null) return have;
			string own = name.Substring(server.Key.Length + 1), file = Path.Combine(Folder(server), "thumbnail", own + ".png");
			try
			{
				byte[] data = File.Exists(file) ? File.ReadAllBytes(file) : null;
				if (data == null)
				{
					await pictureGate.WaitAsync();
					try
					{
						data = await GetAnyAsync(server.ThumbnailUrls, own + ".png", SlowPicture, PictureTimeout, b => b.Length > 8 && b[0] == 0x89 && b[1] == 'P', CancellationToken.None);
					}
					finally
					{
						pictureGate.Release();
					}
					ReSekaiCache.WriteAllBytes(file, data);
				}
				var picture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = name, wrapMode = TextureWrapMode.Clamp };
				if (!picture.LoadImage(data, true))
				{
					UnityEngine.Object.Destroy(picture);
					ReSekaiCache.TryDelete(file);
					return null;
				}
				pictures[name] = new WeakReference<Texture2D>(picture);
				return picture;
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[MVServers] picture {name}: {ex.Message}");
				return null;
			}
		}

		// ---------------------------------------------------------------- sync

		private static bool updating;
		private static bool updated;

		/// <summary>
		/// After Japan's sync, before the mock user is made: adds the other regions' costumes to the loaded master data and
		/// bundle list as their last sync left them. The start never waits for another region's servers: what is new there
		/// is downloaded behind the page and added when it is complete (<see cref="Tick"/>).
		/// </summary>
		public static async UniTask ApplyAsync(bool online, Action<string> onStatus, CancellationToken ct)
		{
			sets.Clear();
			costumes.Clear();
			songs.Clear();
			urls.Clear();
			if (ReSekaiWeb.Active) return;
			foreach (MVServer server in All)
			{
				if (IsOn(server)) await LoadSetAsync(server, onStatus, ct);
				else SweepOldBundles(server, new List<MVServerBundle>());
			}
			if (sets.Count > 0) AddAll();
			if (online) Update();
		}

		/// <summary>Every frame of the start page while it is idle: adds what the update behind it brought.</summary>
		public static void Tick(Func<bool> stillIdle, Action<string> onAdded)
		{
			if (!updated || !All.Any(IsOn)) return;
			updated = false;
			AddUpdatesAsync(stillIdle, onAdded).Forget();
		}

		private static async UniTaskVoid AddUpdatesAsync(Func<bool> stillIdle, Action<string> onAdded)
		{
			var added = new List<MVServer>();
			foreach (MVServer server in All)
			{
				if (IsOn(server) && await LoadSetAsync(server, null, CancellationToken.None)) added.Add(server);
			}
			waiting.UnionWith(added);
			if (waiting.Count == 0) return;
			if (!stillIdle())
			{
				updated = true;   // the page was left meanwhile, and the game's screens may be going through the costumes: next time it is back
				return;
			}
			string names = string.Join("、", All.Where(s => waiting.Contains(s) && sets.ContainsKey(s)).Select(s => s.Name));
			waiting.Clear();
			AddAll();
			MVWardrobe.Apply();   // a saved costume may have become wearable
			if (names.Length > 0) onAdded?.Invoke(names);
		}

		/// <summary>Regions whose set was read again but is not on the page yet.</summary>
		private static readonly HashSet<MVServer> waiting = new HashSet<MVServer>();

		private static bool again;

		/// <summary>One round at a time; a region switched on during one gets the next.</summary>
		private static void Update()
		{
			if (updating) again = true;
			else UpdateAsync().Forget();
		}

		private static async UniTaskVoid UpdateAsync()
		{
			updating = true;
			do
			{
				again = false;
				foreach (MVServer server in All.Where(IsOn).ToList())
				{
					try
					{
						updated |= await DownloadAsync(server, CancellationToken.None);
					}
					catch (Exception ex)
					{
						Debug.LogWarning($"[MVServers] {server.Key}: not updated: {ex.Message}");
					}
				}
			}
			while (again);
			updating = false;
		}

		/// <summary>True when something new is on the disk.</summary>
		private static async UniTask<bool> DownloadAsync(MVServer server, CancellationToken ct)
		{
			string folder = Folder(server);
			Directory.CreateDirectory(folder);
			string stamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
			List<TableSet> tableSets = await FindTablesAsync(server, stamp, ct);
			(bool tables, bool bundles) = await UniTask.WhenAll(DownloadTablesAsync(server, tableSets, folder, ct), DownloadBundleListAsync(server, folder, tableSets[0], stamp, ct));
			return tables || bundles;
		}

		/// <summary>A version of the tables and the sources that have it, the quickest first.</summary>
		private sealed class TableSet
		{
			public string Data, App, AppHash, Assets, AssetHash;
			public List<string> Sources;
		}

		/// <summary>
		/// The versions the sources have, the newest first. All are asked at once: the answer is tiny, and which of them works
		/// well differs from network to network.
		/// </summary>
		private static async UniTask<List<TableSet>> FindTablesAsync(MVServer server, string stamp, CancellationToken ct)
		{
			var answers = new List<(string source, TableSet set)>();
			Exception last = null;
			int asking = 0;
			using (var all = CancellationTokenSource.CreateLinkedTokenSource(ct))
			{
				async UniTaskVoid Ask(string source)
				{
					asking++;
					try
					{
						byte[] got = await ReSekaiSync.GetBytesAsync($"{source}versions/current_version.json?t={stamp}", all.Token, VersionTimeout);
						var version = Newtonsoft.Json.Linq.JObject.Parse(System.Text.Encoding.UTF8.GetString(got));
						string data = (string)version["dataVersion"], app = (string)version["appVersion"];
						if (string.IsNullOrEmpty(data) || string.IsNullOrEmpty(app)) return;
						answers.Add((source, new TableSet { Data = data, App = app, AppHash = (string)version["appHash"], Assets = (string)version["assetVersion"], AssetHash = (string)version["assetHash"] }));
					}
					catch (Exception ex)
					{
						if (!(ex is OperationCanceledException)) last = ex;
					}
					finally
					{
						asking--;
					}
				}
				foreach (string source in server.TableSources) Ask(source).Forget();
				await UniTask.WaitUntil(() => asking == 0 || answers.Count > 0, cancellationToken: ct);
				float since = Time.realtimeSinceStartup;
				await UniTask.WaitUntil(() => asking == 0 || Time.realtimeSinceStartup - since > 1.5f, cancellationToken: ct);
				all.Cancel();
			}
			if (answers.Count == 0) throw last ?? new InvalidDataException("no version");
			List<TableSet> found = answers.GroupBy(a => a.set.Data).Select(g =>
			{
				TableSet set = g.First().set;
				set.Sources = g.Select(a => a.source).ToList();
				return set;
			}).ToList();
			found.Sort((a, b) => ReSekaiUpdate.Compare(b.Data, a.Data));
			return found;
		}

		/// <summary>
		/// A file from the first source; one that takes long gets the next as company, and the first to finish counts. A mirror
		/// may answer with a page of its own instead of the file (<paramref name="isRight"/>).
		/// </summary>
		private static async UniTask<byte[]> GetAnyAsync(IReadOnlyList<string> sources, string path, float slow, int timeout, Func<byte[], bool> isRight, CancellationToken ct)
		{
			byte[] file = null;
			Exception last = null;
			int asking = 0;
			using (var all = CancellationTokenSource.CreateLinkedTokenSource(ct))
			{
				async UniTaskVoid Ask(string source)
				{
					asking++;
					try
					{
						byte[] got = await ReSekaiSync.GetBytesAsync(source + path, all.Token, timeout);
						if (!isRight(got)) throw new InvalidDataException($"{source}{path} is something else");
						file = file ?? got;
					}
					catch (Exception ex)
					{
						if (!(ex is OperationCanceledException)) last = ex;
					}
					finally
					{
						asking--;
					}
				}
				foreach (string source in sources)
				{
					Ask(source).Forget();
					float since = Time.realtimeSinceStartup;
					await UniTask.WaitUntil(() => file != null || asking == 0 || Time.realtimeSinceStartup - since > slow, cancellationToken: ct);
					if (file != null) break;
				}
				await UniTask.WaitUntil(() => file != null || asking == 0, cancellationToken: ct);
				all.Cancel();
			}
			return file ?? throw last ?? new InvalidDataException(path);
		}

		/// <summary>A list, or an object of columns for the compact ones, from its first to its last sign.</summary>
		private static bool IsTable(string name, byte[] json)
		{
			bool columns = name.StartsWith("compact", StringComparison.Ordinal);
			int first = 0, last = json.Length - 1;
			while (first < last && (json[first] <= ' ' || json[first] == 0xEF || json[first] == 0xBB || json[first] == 0xBF)) first++;
			while (last > first && json[last] <= ' ') last--;
			return last > first && json[first] == (columns ? '{' : '[') && json[last] == (columns ? '}' : ']');
		}

		/// <summary>One at a time on the files of the tables and lists: a file that is being read cannot be replaced on Windows.</summary>
		private static readonly SemaphoreSlim fileGate = new SemaphoreSlim(1);

		private static async UniTask<T> WithFiles<T>(Func<T> work)
		{
			await fileGate.WaitAsync();
			try
			{
				return await ReSekaiWeb.Run(work);
			}
			finally
			{
				fileGate.Release();
			}
		}

		/// <summary>Writes a file or throws: the marker that a set is complete may not follow a file that stayed the old one.</summary>
		private static void Put(string file, byte[] data)
		{
			ReSekaiCache.WriteAllBytes(file, data, replace: true);
			var written = new FileInfo(file);
			if (!written.Exists || written.Length != data.Length) throw new IOException("not written: " + file);
		}

		private static async UniTask<bool> DownloadTablesAsync(MVServer server, List<TableSet> found, string folder, CancellationToken ct)
		{
			string dataFile = Path.Combine(folder, "data.txt"), have = Read(dataFile), data = null;
			byte[][] got = null;
			foreach (TableSet set in found)
			{
				// Newer only: the sources that answered may be the ones that are behind.
				if (have != null && ReSekaiUpdate.Compare(set.Data, have) <= 0 && server.Tables.All(t => File.Exists(MVServerCostumes.TableFile(folder, t)))) return false;
				try
				{
					got = await UniTask.WhenAll(server.Tables.Select(t => GetAnyAsync(set.Sources, $"master/{t}.json", SlowTable, TableTimeout, b => IsTable(t, b), ct)));
					data = set.Data;
					break;
				}
				catch (Exception ex) when (!(ex is OperationCanceledException) && set != found[found.Count - 1])
				{
					Debug.LogWarning($"[MVServers] {server.Key}: tables {set.Data}: {ex.Message}");
				}
			}
			await WithFiles(() =>
			{
				// The marker goes first and comes back last: a set that was cut off is fetched again.
				ReSekaiCache.TryDelete(dataFile);
				for (int i = 0; i < got.Length; i++)
				{
					using (var packed = new MemoryStream())
					{
						using (var zip = new GZipStream(packed, System.IO.Compression.CompressionLevel.Fastest, true)) zip.Write(got[i], 0, got[i].Length);
						Put(MVServerCostumes.TableFile(folder, server.Tables[i]), packed.ToArray());
					}
				}
				Put(dataFile, System.Text.Encoding.UTF8.GetBytes(data));
				return true;
			});
			Debug.Log($"[MVServers] {server.Key}: tables {data}");
			return true;
		}

		/// <summary>Counted up when more is kept of the lists.</summary>
		private const string ListRules = "/2";

		private static async UniTask<bool> DownloadBundleListAsync(MVServer server, string folder, TableSet version, string stamp, CancellationToken ct)
		{
			// The global version's comes with the tables' version; the host is only asked for when the list is.
			(string assets, string build) = server.IsGlobal ? (version.Assets, version.AssetHash) : await FindBuildAsync(server, version.App, stamp, ct);
			string file = MVServerCostumes.BundleFile(folder), stampFile = file + ".txt";
			string current = $"{assets}.{build}" + ListRules;
			if (Read(stampFile) == current && File.Exists(file)) return false;
			CP.FastAESCrypt crypt = server.ListKey != null
				? new CP.FastAESCrypt(Convert.FromBase64String(server.ListKey), Convert.FromBase64String(server.ListIv))
				: CP.SingletonMonoBehaviour<APIManager>.Instance.Crypt;
			string root, address;
			if (server.IsGlobal)
			{
				byte[] answer = await ReSekaiSync.GetBytesAsync(string.Format(server.BuildUrl, version.App, version.AppHash), ct, VersionTimeout);
				string host = MVServerCostumes.ReadHost(crypt.DecryptBytes(answer));
				root = string.Format(server.BundleUrl, host, assets, build, ReSekaiSourcePlatform.Os);
				address = string.Format(server.ListUrl, host, assets, build, ReSekaiSourcePlatform.Os);
			}
			else
			{
				root = string.Format(server.BundleUrl, assets);
				address = $"{root}{ReSekaiSourcePlatform.Os}{build}/AssetBundleInfoNew.json";
			}
			byte[] encrypted = await ReSekaiSync.GetBytesAsync(address, ct, ManifestTimeout);
			int count = await WithFiles(() =>
			{
				ReSekaiCache.TryDelete(stampFile);
				List<MVServerBundle> list = MVServerCostumes.ReadManifest(crypt.DecryptBytes(encrypted), server.Key, root);
				Put(file, MVServerCostumes.WriteBundles(list));
				Put(stampFile, System.Text.Encoding.UTF8.GetBytes(current));
				return list.Count;
			});
			Debug.Log($"[MVServers] {server.Key}: bundle list {current}, {count} of characters");
			return true;
		}

		/// <summary>
		/// The asset version belongs to an app version and stays when only the app is updated (app 6.4.1 uses 6.4.0): the
		/// newest one its download server knows, going back from the app's.
		/// </summary>
		private static async UniTask<(string, string)> FindBuildAsync(MVServer server, string app, string stamp, CancellationToken ct)
		{
			string[] parts = app.Split('.');
			Exception last = null;
			for (int patch = parts.Length > 2 && int.TryParse(parts[2], out int p) ? p : 0; patch >= 0; patch--)
			{
				string assets = $"{parts[0]}.{parts[1]}.{patch}";
				try
				{
					string url = string.Format(server.BuildUrl, assets, ReSekaiSourcePlatform.Os) + "?t=" + stamp;
					string build = System.Text.Encoding.UTF8.GetString(await ReSekaiSync.GetBytesAsync(url, ct, VersionTimeout)).Trim();
					if (int.TryParse(build, out _)) return (assets, build);
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					last = ex;
				}
			}
			throw new InvalidDataException($"no assets for {app} ({last?.Message})");
		}

		/// <summary>As ReSekaiCache does for Japan's: bundle files the region's list no longer has go after some days.</summary>
		private static void SweepOldBundles(MVServer server, List<MVServerBundle> current)
		{
			var keep = new HashSet<string>(current.Select(b => ReSekaiPaths.BundleFile(b.Element.cacheDirectoryName, b.Element.cacheFileName, b.Element.hash, b.Element.crc)).Select(Path.GetFullPath), StringComparer.OrdinalIgnoreCase);
			string folder = Path.Combine(ReSekaiPaths.Bundles, ReSekaiCache.ServerPrefix + server.Key);
			ReSekaiWeb.Run(() =>
			{
				if (!Directory.Exists(folder)) return;
				DateTime old = DateTime.UtcNow.AddDays(-ReSekaiCache.KeepDays);
				foreach (FileInfo f in new DirectoryInfo(folder).EnumerateFiles("*", SearchOption.AllDirectories))
				{
					if (!keep.Contains(f.FullName) && f.LastWriteTimeUtc < old) ReSekaiCache.TryDelete(f.FullName);
				}
			}).Forget();
		}

		private static string Read(string file) => File.Exists(file) ? File.ReadAllText(file).Trim() : null;

		// ---------------------------------------------------------------- merge

		/// <summary>Reads what the region's last sync left, true when that is new. Trouble with a region leaves the others and Japan's data as they are.</summary>
		private static async UniTask<bool> LoadSetAsync(MVServer server, Action<string> onStatus, CancellationToken ct)
		{
			try
			{
				return await LoadSetCoreAsync(server, onStatus, ct);
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				Debug.LogException(ex);
				DropFiles(server);
				return false;
			}
		}

		/// <summary>
		/// Puts the loaded sets into the master data and the bundle list, in place of what was there. A costume several regions
		/// have is taken from the first one it is out in, so that its name and its bundles belong together.
		/// </summary>
		private static void AddAll()
		{
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			if (costumes.Count > 0) master.RemoveServerCostumes(new HashSet<int>(costumes.Keys));
			if (songs.Count > 0) master.RemoveServerSongs(new HashSet<int>(songs.Keys));
			costumes.Clear();
			songs.Clear();
			urls.Clear();
			// Not TimeUtility: at the start the game's clock is set (MVMock) only after this.
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			var from = new Dictionary<int, (MVServer server, MasterCostume3D costume)>();
			var owners = new Dictionary<int, List<MVServer>>();
			foreach (MVServer server in All)
			{
				if (!sets.TryGetValue(server, out MVServerCostumes set)) continue;
				foreach (MasterCostume3D c in set.Costumes)
				{
					bool isOut = c.publishedAt <= now;
					if (isOut)
					{
						if (!owners.TryGetValue(c.id, out List<MVServer> list)) owners[c.id] = list = new List<MVServer>();
						list.Add(server);
					}
					if (!from.TryGetValue(c.id, out var have) || have.costume.publishedAt > now && c.publishedAt < have.costume.publishedAt) from[c.id] = (server, c);
				}
			}
			foreach (var pair in from) costumes[pair.Key] = owners.TryGetValue(pair.Key, out List<MVServer> list) ? list.ToArray() : new[] { pair.Value.server };
			// A song that is not out in any of them yet is not there at all.
			var songOwners = new Dictionary<int, List<MVServer>>();
			foreach (MVServer server in All)
			{
				if (!sets.TryGetValue(server, out MVServerCostumes set)) continue;
				MasterMusicAll[] isOut = set.Songs.Where(m => m.music.publishedAt <= now).ToArray();
				MasterMusicAll[] added = isOut.Where(m => !songOwners.ContainsKey(m.id)).ToArray();
				var ids = new HashSet<int>(added.Select(m => m.id));
				master.AddServerSongs(added, set.SongCategories.Where(c => ids.Contains(c.musicId)).ToArray(), set.Singers);
				foreach (MasterMusicAll m in isOut)
				{
					if (!songOwners.TryGetValue(m.id, out List<MVServer> list)) songOwners[m.id] = list = new List<MVServer>();
					list.Add(server);
				}
			}
			foreach (var pair in songOwners) songs[pair.Key] = pair.Value.ToArray();
			AssetBundleManager manager = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			foreach (MVServer server in All)
			{
				if (!sets.TryGetValue(server, out MVServerCostumes set)) continue;
				bool IsFrom(int id) => from.TryGetValue(id, out var x) && x.server == server;
				// A row about a headgear and a hair belongs to the region of the one that is not Japan's.
				bool IsPairFrom(int head, int hair) => IsFrom(head >= MVServerCostumes.FirstId ? head : hair);
				MasterCostume3D[] own = set.Costumes.Where(c => IsFrom(c.id)).ToArray();
				master.AddServerCostumes(own, set.Models.Where(m => IsFrom(m.costume3dId)).ToArray(),
					set.DefaultHairs.Where(h => IsPairFrom(h.headCostume3dId, h.hairCostume3dId)).ToArray(), set.NotAvailable.Where(h => IsPairFrom(h.headCostume3dId, h.hairCostume3dId)).ToArray());
				CP.SingletonMonoBehaviour<UserDataManager>.Instance.AddCostume3DStatuses(own.Select(c => c.id));
				foreach (MVServerBundle b in set.Bundles)
				{
					if (!urls.ContainsKey(b.Element.bundleName) && manager.AddServerBundle(b.Element)) urls[b.Element.bundleName] = b.Url;
				}
				Debug.Log($"[MVServers] {server.Key}: {own.Length} of {set.Costumes.Length} costumes, {set.Songs.Length} songs ({songs.Count} in all), {urls.Count} bundles so far");
			}
			if (sets.Count > 0) AddFonts();
		}

		/// <summary>
		/// What is on the disk cannot be read: the next update fetches it again, but only once for the same versions, in case
		/// it is the region's data itself this app cannot read.
		/// </summary>
		private static void DropFiles(MVServer server)
		{
			try
			{
				string folder = Folder(server), dataFile = Path.Combine(folder, "data.txt"), listFile = MVServerCostumes.BundleFile(folder) + ".txt", badFile = Path.Combine(folder, "bad.txt");
				string versions = string.Join("|", Application.version, MVServerCostumes.Rules, Read(dataFile), Read(listFile));
				if (Read(badFile) == versions) return;
				ReSekaiCache.WriteAllBytes(badFile, System.Text.Encoding.UTF8.GetBytes(versions), replace: true);
				ReSekaiCache.TryDelete(dataFile);
				ReSekaiCache.TryDelete(listFile);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				Debug.LogWarning($"[MVServers] {server.Key}: {ex.Message}");
			}
		}

		/// <summary>
		/// The game's fonts lack part of the names of the other regions: the app's own come after them, one for Chinese and
		/// one with the whole of Hangul.
		/// </summary>
		private static void AddFonts()
		{
			if (fontsAdded) return;
			fontsAdded = true;
			AddFont("ReSekaiCJK-Bold");
			AddFont("ReSekaiKR-Bold");
		}

		private static void AddFont(string name)
		{
			Font font = Resources.Load<Font>("resekai/" + name);
			TMP_FontAsset asset = font != null ? TMP_FontAsset.CreateFontAsset(font, 48, 5, GlyphRenderMode.SDFAA, 1024, 1024) : null;
			if (asset == null)
			{
				Debug.LogWarning($"[MVServers] no font {name} for costume names");
				return;
			}
			asset.name = name + " SDF";
			// The line of the game's font, whose names would otherwise shrink to fit a higher one, and as heavy as it.
			TMP_FontAsset game = Resources.Load<TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Base");
			if (game != null)
			{
				FaceInfo line = asset.faceInfo;
				float scale = (float)line.pointSize / game.faceInfo.pointSize;
				line.ascentLine = game.faceInfo.ascentLine * scale;
				line.descentLine = game.faceInfo.descentLine * scale;
				line.lineHeight = game.faceInfo.lineHeight * scale;
				asset.faceInfo = line;
			}
			asset.material.SetFloat(ShaderUtilities.ID_WeightNormal, 0.76f);
			asset.hideFlags = asset.material.hideFlags = HideFlags.DontUnloadUnusedAsset;
			TMP_Settings.fallbackFontAssets.Add(asset);
		}

		private static async UniTask<bool> LoadSetCoreAsync(MVServer server, Action<string> onStatus, CancellationToken ct)
		{
			string folder = Folder(server);
			string data = Read(Path.Combine(folder, "data.txt")), build = Read(MVServerCostumes.BundleFile(folder) + ".txt");
			if (data == null || build == null) return false;
			if (!server.Tables.All(t => File.Exists(MVServerCostumes.TableFile(folder, t)))) return false;   // left by an older version of the app: the update brings the rest
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			string key = string.Join("|", MVServerCostumes.Rules, data, build, EnvironmentConfig.VersionData.DataVersion);
			if (sets.TryGetValue(server, out MVServerCostumes loaded) && loaded.Key == key) return false;
			string file = Path.Combine(folder, "costumes" + ReSekaiSourcePlatform.CacheTag + ".bin");
			var watch = Stopwatch.StartNew();
			MVServerCostumes set = await WithFiles(() => MVServerCostumes.Load(file, key));
			bool made = set == null;
			if (made)
			{
				onStatus?.Invoke($"整理{server.Name}服装…");
				var bodies = master.GetMasterGameCharacterList().ToDictionary(c => c.id, c => c.breastSize == "none" ? c.figure : c.figure + "_" + c.breastSize);
				// Copies: the page may add another region's while this one is compared.
				var costume3ds = new Dictionary<int, MasterCostume3D>(master.GetMasterCostume3DMap());
				var models = new Dictionary<int, MasterCostume3DModel[]>(master.GetMasterCostume3DModelMap());
				var japanSongs = new HashSet<int>(master.GetMasterMusicAllMap().Keys.Where(id => !IsSong(id)));
				set = await WithFiles(() =>
				{
					MVServerCostumes result = MVServerCostumes.Build(server, folder, japanSongs, costume3ds, models, bodies);
					ReSekaiCache.WriteAllBytes(file, result.Save(key), replace: true);
					return result;
				});
			}
			ct.ThrowIfCancellationRequested();
			if (!IsOn(server)) return false;   // switched off meanwhile
			set.Key = key;
			sets[server] = set;
			SweepOldBundles(server, set.Bundles);
			Debug.Log($"[MVServers] {server.Key} {data} / {build}: {set.Costumes.Length} costumes, {set.Bundles.Count} bundles "
				+ $"{(made ? "worked out" : "loaded")} in {watch.ElapsedMilliseconds} ms");
			return true;
		}
	}
}
