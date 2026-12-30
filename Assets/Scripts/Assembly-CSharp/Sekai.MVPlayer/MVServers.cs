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
	/// Another region's game: what its own bundle server needs to be asked. {0} is its asset version (6.4.0), {1} android or
	/// ios. Where its tables come from, and the mirrors of its bundles, are as for every server (<see cref="ReSekaiServer"/>).
	/// </summary>
	public sealed class MVServer : ReSekaiServer
	{
		public string BuildUrl, BundleUrl;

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
	}

	/// <summary>
	/// The five servers, all alike: the songs, MVs and costumes of those that are switched on are shown together, and what
	/// not all of them have says which do. Japan's tables are always loaded, the game's code runs on them; the others' are
	/// compared with them whenever one side changes (<see cref="MVServerCostumes"/>, <see cref="MVServerSongs"/>), what only
	/// they have is added, and Japan switched off hides what only Japan has. Which costumes and songs these are is nowhere
	/// in the app. Whatever goes wrong with another server leaves the rest as it is.
	/// </summary>
	public static class MVServers
	{
		/// <summary>The servers besides Japan.</summary>
		public static readonly MVServer[] Others =
		{
			new MVServer
			{
				Key = "cn", Name = "国服", Official = "https://lf3-mkcncdn-tos.dailygn.com/",
				BuildUrl = "https://lf3-mkcncdn-tos.dailygn.com/obj/rt-game-lf/gdl_app_5236/Mainland/{0}/Release/cn_online/{1}/version",
				BundleUrl = "https://lf3-mkcncdn-tos.dailygn.com/obj/sf-game-lf/gdl_app_5236/AssetBundle/{0}/Release/cn_online/"
			},
			new MVServer
			{
				Key = "tw", Name = "台服", Repository = "Team-Haruki/haruki-sekai-tc-master", Official = "https://lf16-mkovscdn-sg.bytedgame.com/",
				BuildUrl = "https://lf16-mkovscdn-sg.bytedgame.com/obj/rt-game-alisg/gdl_app_5245/Oversea/{0}/Release/online/{1}/version",
				BundleUrl = "https://lf16-mkovscdn-sg.bytedgame.com/obj/sf-game-alisg/gdl_app_5245/AssetBundle/{0}/Release/online/"
			},
			new MVServer
			{
				Key = "en", Name = "国际服", IsGlobal = true, Official = "https://assetbundle.sekai-en.com/",
				BuildUrl = "https://game-version.sekai-en.com/{0}/{1}",
				ListUrl = "https://n-production-{0}-assetbundle-info.sekai-en.com/api/version/{1}/{2}/os/{3}",
				BundleUrl = "https://n-production-{0}-assetbundle.sekai-en.com/{1}/{2}/{3}/",
				ListKey = "3zhCFLKaOt+/G9nuWxb4hA==", ListIv = "foVskHmH+K7Gr8DFRzj8fg=="
			},
			new MVServer
			{
				Key = "kr", Name = "韩服", Repository = "Team-Haruki/haruki-sekai-kr-master", Official = "https://lf19-mkkr.bytedgame.com/",
				BuildUrl = "https://lf19-mkkr.bytedgame.com/obj/rt-game-alisg/gdl_app_292248/Oversea/{0}/Release/kr_online/{1}/version",
				BundleUrl = "https://lf19-mkkr.bytedgame.com/obj/sf-game-alisg/gdl_app_292248/AssetBundle/{0}/Release/kr_online/"
			}
		};

		/// <summary>All of them, in the order they are shown.</summary>
		public static readonly ReSekaiServer[] All = new[] { ReSekaiServer.Japan }.Concat(Others).ToArray();

		public static ReSekaiServer Japan => ReSekaiServer.Japan;

		private const string PrefOn = "SekaiMV.Server.", PrefClosed = "SekaiMV.ServerClosed.", PrefMain = "SekaiMV.MainServer";
		private const int VersionTimeout = 10, ListTimeout = 180, PictureTimeout = 30;
		private const float SlowPicture = 3f;

		static MVServers()
		{
			foreach (ReSekaiServer server in All) server.IsOn = () => IsOn(server);
			foreach (MVServer server in Others)
			{
				server.NeededTables = () => server.Tables;
				server.AskOfficial = async ct => (await AskOfficialAsync(server, ct)).version;
			}
		}

		/// <summary>What each region's last sync left, for the regions that are on.</summary>
		private static readonly Dictionary<MVServer, MVServerCostumes> sets = new Dictionary<MVServer, MVServerCostumes>();

		private static readonly Dictionary<string, string> urls = new Dictionary<string, string>(StringComparer.Ordinal);
		private static bool fontsAdded;

		/// <summary>The settings' switch of a server. Japan's is on unless switched off, the others are off until switched on.</summary>
		public static bool IsOn(ReSekaiServer server) => PlayerPrefs.GetInt(PrefOn + server.Key, server == Japan ? 1 : 0) != 0;

		/// <summary>At least one stays on.</summary>
		public static bool CanSwitchOff(ReSekaiServer server) => All.Any(s => s != server && IsOn(s));

		/// <summary>
		/// Off: what only this server has goes at once and nothing is asked of it; who wears one of its costumes is in the
		/// default until it is on again, what is saved stays. On: it comes back from the disk and is updated.
		/// </summary>
		public static void Switch(ReSekaiServer server, bool on, bool online)
		{
			if (!on && !CanSwitchOff(server)) return;
			PlayerPrefs.SetInt(PrefOn + server.Key, on ? 1 : 0);
			PlayerPrefs.SetString(PrefClosed + server.Key, on ? string.Empty : DateTime.UtcNow.Ticks.ToString());
			PlayerPrefs.Save();
			if (server is MVServer other)
			{
				if (on)
				{
					updated = true;
					if (online) Update(other);
				}
				else
				{
					sets.Remove(other);
					if (running != null && queue.Count > 0 && queue[0] == other) running.Cancel();
				}
			}
			AddAll();
			MVWardrobe.Apply();
		}

		/// <summary>The servers whose content is on the page now: switched on, and their data is here.</summary>
		public static ReSekaiServer[] Open { get; private set; } = { ReSekaiServer.Japan };

		/// <summary>Counted up whenever <see cref="Open"/> or what they have changes.</summary>
		public static int Version { get; private set; }

		/// <summary>主区服: names and dates are this one's where it has a thing. The first open one while the chosen one is not open.</summary>
		public static ReSekaiServer Main
		{
			get
			{
				string key = PlayerPrefs.GetString(PrefMain, Japan.Key);
				return Open.FirstOrDefault(s => s.Key == key) ?? Open.FirstOrDefault() ?? Japan;
			}
			set
			{
				PlayerPrefs.SetString(PrefMain, value.Key);
				PlayerPrefs.Save();
				AddAll();
			}
		}

		/// <summary>显示未上线内容 was switched: which songs are there depends on it.</summary>
		public static void Refresh() => AddAll();

		/// <summary>The set of an open server besides Japan, null for Japan.</summary>
		internal static MVServerCostumes SetOf(ReSekaiServer server) => server is MVServer other && sets.TryGetValue(other, out MVServerCostumes set) ? set : null;

		private static readonly ReSekaiServer[] None = new ReSekaiServer[0];

		private static readonly Dictionary<int, ReSekaiServer[]> costumes = new Dictionary<int, ReSekaiServer[]>();

		/// <summary>The open servers a costume is out in.</summary>
		public static ReSekaiServer[] OwnersOf(int costume3dId) => costumes.TryGetValue(costume3dId, out ReSekaiServer[] owners) ? owners : None;

		/// <summary>What a badge says: the servers that have it, when not all open ones do; null when there is nothing to say.</summary>
		public static string BadgeOf(ReSekaiServer[] owners) => owners.Length == 0 || owners.Length >= Open.Length ? null : string.Join(" ", owners.Select(o => o.Code));

		/// <summary>The full address of another region's bundle (no signature needed), null for Japan's.</summary>
		public static string UrlOf(string bundleName) => bundleName != null && urls.TryGetValue(bundleName, out string url) ? url : null;

		/// <summary>The region a costume picture's name belongs to, null for Japan's.</summary>
		public static MVServer ThumbnailOf(string name)
		{
			int end = name == null ? -1 : name.IndexOf(MVServerCostumes.PictureMark);
			return end <= 0 ? null : Array.Find(Others, s => s.Key.Length == end && name.StartsWith(s.Key, StringComparison.Ordinal));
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

		/// <summary>What the last sync of a server left: the folder of its tables and the file of its list, under the server's folder.</summary>
		private static string CurrentFile(MVServer server) => Path.Combine(ReSekaiPaths.Folder(server.Key, "cache"), "current.txt");

		private static bool Current(MVServer server, out string tables, out string list)
		{
			tables = list = null;
			string file = CurrentFile(server);
			if (!File.Exists(file)) return false;
			string[] lines = File.ReadAllLines(file);
			string root = Path.Combine(ReSekaiPaths.Servers, server.Key);
			if (lines.Length > 0 && lines[0].Length > 0) tables = Path.Combine(root, lines[0]);
			if (lines.Length > 1 && lines[1].Length > 0) list = Path.Combine(root, lines[1]);
			if (tables != null && !ReSekaiCache.IsDone(tables, ReSekaiApp.Product)) tables = null;
			if (list != null && !File.Exists(list)) list = null;
			return tables != null && list != null;
		}

		private static void SetCurrent(MVServer server, string tables, string list)
		{
			string root = Path.Combine(ReSekaiPaths.Servers, server.Key);
			string Short(string path) => path == null ? string.Empty : path.Substring(root.Length + 1).Replace('\\', '/');
			Put(CurrentFile(server), System.Text.Encoding.UTF8.GetBytes(Short(tables) + "\n" + Short(list)));
			here.Clear();
		}

		private static readonly Dictionary<MVServer, bool> here = new Dictionary<MVServer, bool>();

		/// <summary>Its data is on the disk, whether it is on or not.</summary>
		public static bool IsHere(ReSekaiServer server)
		{
			if (!(server is MVServer other)) return true;
			if (!here.TryGetValue(other, out bool is_)) here[other] = is_ = Current(other, out _, out _);
			return is_;
		}

		/// <summary>The cache was cleaned.</summary>
		public static void LookAgain() => here.Clear();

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
			string own = name.Substring(server.Key.Length + 1);
			if (!ReSekaiPaths.IsSafe(own)) return null;
			string file = Path.Combine(ReSekaiPaths.Folder(server.Key, "thumbnail"), own + ".png");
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

		/// <summary>The master data was read anew (not by every sync): nothing of the others is in it, and Japan's names and dates are its own.</summary>
		internal static void Forget()
		{
			sets.Clear();
			costumes.Clear();
			urls.Clear();
			added.Clear();
			japanCostumes.Clear();
			MVCatalog.Forget();
		}

		/// <summary>
		/// After Japan's sync, before the mock user is made: adds the other regions' songs and costumes to the loaded master
		/// data and bundle list as their last sync left them. The start never waits for another region's servers: what is new
		/// there is downloaded behind the page and added when it is complete (<see cref="Tick"/>).
		/// </summary>
		public static async UniTask ApplyAsync(bool online, Action<string> onStatus, CancellationToken ct)
		{
			if (!ReSekaiWeb.Active)
			{
				foreach (MVServer server in Others)
				{
					if (IsOn(server)) await LoadSetAsync(server, onStatus, ct);
					else DropClosed(server);
				}
			}
			AddAll();
			if (online && !ReSekaiWeb.Active) Update();
		}

		/// <summary>A region that has been off for some days: its files go.</summary>
		private static void DropClosed(MVServer server)
		{
			if (!long.TryParse(PlayerPrefs.GetString(PrefClosed + server.Key, string.Empty), out long ticks) || new DateTime(ticks, DateTimeKind.Utc) > DateTime.UtcNow.AddDays(-ReSekaiCache.KeepDays)) return;
			string folder = Path.Combine(ReSekaiPaths.Servers, server.Key);
			PlayerPrefs.DeleteKey(PrefClosed + server.Key);
			ReSekaiWeb.Run(() => ReSekaiCache.DeleteTree(folder)).ContinueWith(LookAgain).Forget();
		}

		/// <summary>Every frame of the start page while it is idle: adds what the update behind it brought.</summary>
		public static void Tick(Func<bool> stillIdle, Action<string> onAdded)
		{
			if (!updated || !Others.Any(IsOn)) return;
			updated = false;
			AddUpdatesAsync(stillIdle, onAdded).Forget();
		}

		/// <summary>What a sync brought is being read, for the page to get.</summary>
		private static bool reading;

		private static async UniTaskVoid AddUpdatesAsync(Func<bool> stillIdle, Action<string> onAdded)
		{
			var read = new List<MVServer>();
			reading = true;
			try
			{
				foreach (MVServer server in Others)
				{
					if (IsOn(server) && await LoadSetAsync(server, null, CancellationToken.None)) read.Add(server);
				}
			}
			finally
			{
				reading = false;
			}
			waiting.UnionWith(read);
			if (waiting.Count == 0) return;
			if (!stillIdle())
			{
				updated = true;   // the page was left meanwhile, and the game's screens may be going through the costumes: next time it is back
				return;
			}
			string names = string.Join("、", Others.Where(s => waiting.Contains(s) && sets.ContainsKey(s)).Select(s => s.Name));
			waiting.Clear();
			AddAll();
			MVWardrobe.Apply();   // a saved costume may have become wearable
			if (names.Length > 0) onAdded?.Invoke(names);
		}

		/// <summary>Regions whose set was read again but is not on the page yet.</summary>
		private static readonly HashSet<MVServer> waiting = new HashSet<MVServer>();

		private static readonly List<MVServer> queue = new List<MVServer>();

		/// <summary>Asked for by the user, by itself.</summary>
		private static readonly HashSet<MVServer> asked = new HashSet<MVServer>();

		/// <summary>The sync that runs, and whether it is to begin anew when it has stopped.</summary>
		private static CancellationTokenSource running;
		private static bool again;

		/// <summary>Syncs one region (it was switched on, 重试, another source), or all that are on. One that is being synced begins anew when it is asked for by itself.</summary>
		public static void Update(MVServer only = null)
		{
			if (only != null) asked.Add(only);
			if (only != null && running != null && queue.Count > 0 && queue[0] == only && IsOn(only))
			{
				again = true;
				running.Cancel();
				return;
			}
			foreach (MVServer server in Others)
			{
				if (IsOn(server) && (only == null || server == only) && !queue.Contains(server)) queue.Add(server);
			}
			if (!updating) UpdateAsync().Forget();
		}

		/// <summary>In line for a sync that has not begun.</summary>
		public static bool IsQueued(ReSekaiServer server) => server is MVServer other && queue.Contains(other) && !server.State.Running;

		/// <summary>How the others' syncs go, for the header.</summary>
		public static (bool running, float progress, bool failed) Progress
		{
			get
			{
				MVServer now = Others.FirstOrDefault(s => IsOn(s) && s.State.Running);
				if (now != null || queue.Count > 0) return (true, now?.State.Current?.Fraction ?? -1f, false);
				if (reading || updated && Others.Any(IsOn)) return (true, -1f, false);
				return (false, 0f, Others.Any(s => IsOn(s) && s.State.Failed));
			}
		}

		private static async UniTaskVoid UpdateAsync()
		{
			updating = true;
			while (queue.Count > 0)
			{
				MVServer server = queue[0];
				again = false;
				running = new CancellationTokenSource();
				try
				{
					if (IsOn(server) && await DownloadAsync(server, asked.Remove(server), running.Token)) updated = true;
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex)
				{
					Debug.LogWarning($"[MVServers] {server.Key}: not updated: {ex.Message}");
				}
				running.Dispose();
				running = null;
				if (!again) queue.Remove(server);
			}
			updating = false;
		}

		/// <summary>
		/// The tables, then the list (its version is in the tables' version). True when something new is on the disk.
		/// <paramref name="isAsked"/>: a mirror's list is fetched again also when the one of its version is here, it may have
		/// been incomplete then.
		/// </summary>
		private static async UniTask<bool> DownloadAsync(MVServer server, bool isAsked, CancellationToken ct)
		{
			ReSekaiSyncState.Part tables = server.State.Tables, list = server.State.List;
			Current(server, out string oldTables, out string oldList);
			string url = server.TableUrl, own = server.OwnTableUrl, folder;
			ReSekaiSync.VersionInfo info;
			list.Error = null;
			tables.Start(ReSekaiTables.HostOf(url));
			try
			{
				string parent = ReSekaiPaths.Folder(server.Key, "master", own);
				// Not older than what is here, unless that came from another place.
				string here = oldTables != null && Path.GetFullPath(Path.GetDirectoryName(oldTables)) == Path.GetFullPath(parent) ? Path.GetFileName(oldTables) : null;
				List<string> sources;
				(info, sources) = await ReSekaiTables.FindAsync(url, server.TableStandIns, here, null, ct);
				folder = here != null && ReSekaiUpdate.Compare(info.dataVersion, here) < 0 ? oldTables : Path.Combine(parent, info.dataVersion);
				if (folder != oldTables || !ReSekaiCache.IsDone(folder, ReSekaiApp.Product))
				{
					string line = await ReSekaiTables.DownloadAsync(new ReSekaiTables.Job
					{
						Tag = "MVServers " + server.Key, Version = info.dataVersion, Folder = folder, Sources = sources, Tables = server.Tables.ToList(), Needed = server.Tables, State = tables
					}, ct);
					ReSekaiCache.SetDone(folder, ReSekaiApp.Product);
					Debug.Log($"[MVServers] {server.Key}: tables {info.dataVersion}: {line}");
				}
				tables.End(Path.GetFileName(folder));
			}
			catch (Exception ex)
			{
				tables.Fail(ex, url);
				throw;
			}
			string files = server.FileUrl(server.FileSource), file;
			DateTime before = oldList != null ? File.GetLastWriteTimeUtc(oldList) : default;
			list.Start(ReSekaiTables.HostOf(files));
			try
			{
				(string version, string made) = await DownloadListAsync(server, info, list, isAsked, ct);
				file = made;
				list.End(version);
			}
			catch (Exception ex)
			{
				list.Fail(ex, files);
				throw;
			}
			bool isNew = folder != oldTables || file != oldList || File.GetLastWriteTimeUtc(file) != before;
			if (isNew) SetCurrent(server, folder, file);
			ReSekaiCache.KeepTables(folder);   // only now: until here the older ones were in use
			ReSekaiCache.SetUsed(Path.GetDirectoryName(file));
			return isNew;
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

		/// <summary>The list of a region's bundles, from the chosen source: the version and the file; fetched when that version's is not here.</summary>
		private static async UniTask<(string version, string file)> DownloadListAsync(MVServer server, ReSekaiSync.VersionInfo info, ReSekaiSyncState.Part state, bool isAsked, CancellationToken ct)
		{
			int source = server.FileSource;
			if (source == ReSekaiServer.OfficialFiles) return await DownloadOfficialListAsync(server, info, state, ct);
			try
			{
				return await DownloadMirrorListAsync(server, server.FileUrl(source), source == ReSekaiServer.CustomFiles, state, isAsked, ct);
			}
			catch (Exception ex) when (source == ReSekaiServer.MirrorFiles && !(ex is OperationCanceledException))
			{
				Debug.LogWarning($"[MVServers] {server.Key}: mirror: {ex.Message}; the official servers instead");
				state.Host = ReSekaiTables.HostOf(server.Official);
				return await DownloadOfficialListAsync(server, info, state, ct);
			}
		}

		private static async UniTask<(string, string)> DownloadMirrorListAsync(MVServer server, string url, bool isOwn, ReSekaiSyncState.Part state, bool isAsked, CancellationToken ct)
		{
			string index = url + ReSekaiSource.IndexPath, version = (await ReSekaiSource.PeekAsync(index, ct)).version;
			if (string.IsNullOrEmpty(version)) throw new ReSekaiSync.HttpStatusException(200, $"{ReSekaiTables.HostOf(url)} 的 {ReSekaiSource.IndexPath} 不是资源清单", true);
			string file = ListFile(server, isOwn ? url : null, version + "-mirror");
			if (!isAsked && File.Exists(file)) return (version, file);
			string json = await ReSekaiWeb.GetIndexText(index, ct, state.Progress);
			int count = await WithFiles(() =>
			{
				List<MVServerBundle> list = MVServerCostumes.Choose(ReSekaiWeb.ParseBundleIndex(json, index), server.Key, url + ReSekaiSource.BundlePath, server.IsGlobal);
				PutList(file, list);
				return list.Count;
			});
			Debug.Log($"[MVServers] {server.Key}: bundle list {version} of {ReSekaiTables.HostOf(url)}, {count} of characters and songs");
			return (version, file);
		}

		/// <summary>Counted up when more is kept of the lists.</summary>
		private const string ListRules = "-4";

		private static string ListFile(MVServer server, string ownUrl, string version)
		{
			return Path.Combine(ReSekaiPaths.Folder(server.Key, "manifest", ownUrl), version + ListRules + ReSekaiSourcePlatform.CacheTag + ".bin");
		}

		/// <summary>The global version's assets can change under the same number, at another address.</summary>
		private static string GlobalVersion(ReSekaiSync.VersionInfo info) => string.IsNullOrEmpty(info.assetHash) ? info.assetVersion : info.assetVersion + "-" + info.assetHash;

		private static void PutList(string file, List<MVServerBundle> list)
		{
			if (list.Count == 0) throw new InvalidDataException("empty bundle list");
			byte[] data = MVServerCostumes.WriteBundles(list);
			if (!File.Exists(file) || !File.ReadAllBytes(file).SequenceEqual(data)) Put(file, data);
			ReSekaiCache.KeepNewest(Path.GetDirectoryName(file), ReSekaiCache.KeepVersions, file, pattern: "*.bin");
		}

		private static CP.FastAESCrypt CryptOf(MVServer server) => server.ListKey != null
			? new CP.FastAESCrypt(Convert.FromBase64String(server.ListKey), Convert.FromBase64String(server.ListIv))
			: CP.SingletonMonoBehaviour<APIManager>.Instance.Crypt;

		/// <summary>Where the region's own servers have the list and the bundles of its present version.</summary>
		private static async UniTask<(string version, string root, string address)> FindOfficialAsync(MVServer server, ReSekaiSync.VersionInfo info, CancellationToken ct)
		{
			// The global version's comes with the tables' version, and the host of an app version has to be asked for.
			(string assets, string build) = server.IsGlobal ? (info.assetVersion, info.assetHash) : await FindBuildAsync(server, info.appVersion, DateTime.UtcNow.ToString("yyyyMMddHHmmss"), ct);
			if (!server.IsGlobal)
			{
				string at = string.Format(server.BundleUrl, assets);
				return ($"{assets}.{build}", at, $"{at}{ReSekaiSourcePlatform.Os}{build}/AssetBundleInfoNew.json");
			}
			byte[] answer = await ReSekaiSync.GetBytesAsync(string.Format(server.BuildUrl, info.appVersion, info.appHash), ct, VersionTimeout);
			string host = MVServerCostumes.ReadHost(CryptOf(server).DecryptBytes(answer));
			return (assets, string.Format(server.BundleUrl, host, assets, build, ReSekaiSourcePlatform.Os), string.Format(server.ListUrl, host, assets, build, ReSekaiSourcePlatform.Os));
		}

		/// <summary>测试.</summary>
		private static async UniTask<(string version, string root, string address)> AskOfficialAsync(MVServer server, CancellationToken ct)
		{
			(ReSekaiSync.VersionInfo info, _) = await ReSekaiTables.FindAsync(server.TableUrl, server.TableStandIns, null, null, ct);
			(string version, string root, string address) found = await FindOfficialAsync(server, info, ct);
			if (!await ReSekaiTables.ExistsAsync(found.address, ct)) throw new ReSekaiSync.HttpStatusException(404, $"{ReSekaiTables.HostOf(found.address)} 没有资源清单 {found.version}", true);
			return found;
		}

		private static async UniTask<(string, string)> DownloadOfficialListAsync(MVServer server, ReSekaiSync.VersionInfo info, ReSekaiSyncState.Part state, CancellationToken ct)
		{
			if (server.IsGlobal)
			{
				string have = ListFile(server, null, GlobalVersion(info));
				if (File.Exists(have)) return (info.assetVersion, have);
			}
			(string version, string root, string address) = await FindOfficialAsync(server, info, ct);
			state.Host = ReSekaiTables.HostOf(address);
			string file = ListFile(server, null, server.IsGlobal ? GlobalVersion(info) : version);
			if (File.Exists(file)) return (version, file);
			CP.FastAESCrypt crypt = CryptOf(server);
			byte[] encrypted = await ReSekaiSync.GetBytesAsync(address, ct, ListTimeout, state.Progress);
			int count = await WithFiles(() =>
			{
				List<MVServerBundle> list = MVServerCostumes.ReadManifest(crypt.DecryptBytes(encrypted), server.Key, root);
				PutList(file, list);
				return list.Count;
			});
			Debug.Log($"[MVServers] {server.Key}: bundle list {version}, {count} of characters and songs");
			return (version, file);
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

		/// <summary>The costumes that are in the master data and not Japan's.</summary>
		private static readonly HashSet<int> added = new HashSet<int>();

		/// <summary>Japan's own names and dates of the costumes that show another region's now.</summary>
		private static readonly Dictionary<int, (string name, long published)> japanCostumes = new Dictionary<int, (string, long)>();

		/// <summary>Later than anything that comes out, and more than 显示未上线内容 shows.</summary>
		internal const long Never = 4102412399000L;

		/// <summary>
		/// Puts the loaded sets into the master data and the bundle list, in place of what was there. A costume several regions
		/// have is taken from the first one it is out in, so that its bundles belong together; its name and its date are those
		/// of 主区服 where that has it, else the first open server's.
		/// </summary>
		private static void AddAll()
		{
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			Dictionary<int, MasterCostume3D> all = master.GetMasterCostume3DMap();
			if (all == null) return;   // before the first sync
			if (added.Count > 0) master.RemoveServerCostumes(added);
			foreach (var pair in japanCostumes)
			{
				if (!all.TryGetValue(pair.Key, out MasterCostume3D c)) continue;
				c.name = pair.Value.name;
				c.publishedAt = pair.Value.published;
			}
			added.Clear();
			japanCostumes.Clear();
			costumes.Clear();
			urls.Clear();
			Open = All.Where(s => IsOn(s) && (s == Japan || s is MVServer other && sets.ContainsKey(other))).ToArray();
			ReSekaiServer main = Main;
			// Not TimeUtility: at the start the game's clock is set (MVMock) only after this.
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			List<MVServer> others = Others.Where(s => IsOn(s) && sets.ContainsKey(s)).ToList();

			// Japan's costumes: who else has them.
			bool japan = Open.Contains(Japan);
			var owners = new List<ReSekaiServer>(All.Length);
			foreach (MasterCostume3D c in all.Values)
			{
				owners.Clear();
				string name = null;
				long first = Never;
				bool isMain = false;
				void Own(ReSekaiServer server, string called, long published)
				{
					owners.Add(server);
					if (server == main)
					{
						isMain = true;
						name = string.IsNullOrEmpty(called) ? c.name : called;
						first = published;
					}
					else if (!isMain)
					{
						name = name ?? called;
						first = Math.Min(first, published);
					}
				}
				if (japan && c.publishedAt <= now) Own(Japan, c.name, c.publishedAt);
				foreach (MVServer server in others)
				{
					if (sets[server].Shared.TryGetValue(c.id, out MVServerCostumes.SharedCostume there) && there.Published <= now) Own(server, there.Name, there.Published);
				}
				if (owners.Count == 0 && japan) Own(Japan, c.name, c.publishedAt);   // not out yet: 显示未上线内容
				if (string.IsNullOrEmpty(name)) name = c.name;
				costumes[c.id] = owners.ToArray();
				if (first == c.publishedAt && name == c.name) continue;
				japanCostumes[c.id] = (c.name, c.publishedAt);
				c.name = name;
				c.publishedAt = first;
			}

			// The others' own.
			var from = new Dictionary<int, (MVServer server, MasterCostume3D costume)>();
			var having = new Dictionary<int, List<ReSekaiServer>>();
			foreach (MVServer server in others)
			{
				foreach (MasterCostume3D c in sets[server].Costumes)
				{
					bool isOut = c.publishedAt <= now;
					if (isOut)
					{
						if (!having.TryGetValue(c.id, out List<ReSekaiServer> list)) having[c.id] = list = new List<ReSekaiServer>();
						list.Add(server);
					}
					if (!from.TryGetValue(c.id, out var have) || isOut && (have.costume.publishedAt > now || server == main)) from[c.id] = (server, c);
				}
			}
			foreach (var pair in from) costumes[pair.Key] = having.TryGetValue(pair.Key, out List<ReSekaiServer> list) ? list.ToArray() : new ReSekaiServer[] { pair.Value.server };
			AssetBundleManager manager = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			foreach (MVServer server in others)
			{
				MVServerCostumes set = sets[server];
				bool IsFrom(int id) => from.TryGetValue(id, out var x) && x.server == server;
				// A row about a headgear and a hair belongs to the region of the one that is not Japan's.
				bool IsPairFrom(int head, int hair) => IsFrom(head >= MVServerCostumes.FirstId ? head : hair);
				MasterCostume3D[] own = set.Costumes.Where(c => IsFrom(c.id)).ToArray();
				master.AddServerCostumes(own, set.Models.Where(m => IsFrom(m.costume3dId)).ToArray(),
					set.DefaultHairs.Where(h => IsPairFrom(h.headCostume3dId, h.hairCostume3dId)).ToArray(), set.NotAvailable.Where(h => IsPairFrom(h.headCostume3dId, h.hairCostume3dId)).ToArray());
				added.UnionWith(own.Select(c => c.id));
				CP.SingletonMonoBehaviour<UserDataManager>.Instance.AddCostume3DStatuses(own.Select(c => c.id));
				foreach (MVServerBundle b in set.Bundles)
				{
					if (!urls.ContainsKey(b.Element.bundleName) && manager.AddServerBundle(b.Element)) urls[b.Element.bundleName] = b.Url;
				}
				Debug.Log($"[MVServers] {server.Key}: {own.Length} of {set.Costumes.Length} costumes, {set.Songs.Length} songs, {urls.Count} bundles so far");
			}
			MVCatalog.Build(others, main, now);
			Version++;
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
				Current(server, out string tables, out string list);
				string badFile = Path.Combine(ReSekaiPaths.Folder(server.Key, "cache"), "bad.txt");
				string versions = string.Join("|", Application.version, MVServerCostumes.Rules, tables, list);
				if (File.Exists(badFile) && File.ReadAllText(badFile) == versions) return;
				ReSekaiCache.WriteAllBytes(badFile, System.Text.Encoding.UTF8.GetBytes(versions), replace: true);
				if (tables != null) ReSekaiCache.DeleteTree(tables);
				if (list != null) ReSekaiCache.TryDelete(list);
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
			if (!Current(server, out string folder, out string listFile)) return false;
			string data = Path.GetFileName(folder), build = Path.GetFileNameWithoutExtension(listFile);
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			string key = string.Join("|", MVServerCostumes.Rules, folder, listFile, File.GetLastWriteTimeUtc(listFile).Ticks, ReSekaiSync.MasterDir(EnvironmentConfig.VersionData.DataVersion));
			if (sets.TryGetValue(server, out MVServerCostumes loaded) && loaded.Key == key) return false;
			string file = Path.Combine(ReSekaiPaths.Folder(server.Key, "cache"), "content" + ReSekaiSourcePlatform.CacheTag + ".bin");
			var watch = Stopwatch.StartNew();
			MVServerCostumes set = await WithFiles(() => MVServerCostumes.Load(file, key));
			bool made = set == null;
			if (made)
			{
				onStatus?.Invoke($"整理{server.Name}的歌曲和服装…");
				var bodies = master.GetMasterGameCharacterList().ToDictionary(c => c.id, c => c.breastSize == "none" ? c.figure : c.figure + "_" + c.breastSize);
				// Copies: the page may add another region's while this one is compared.
				var costume3ds = new Dictionary<int, MasterCostume3D>(master.GetMasterCostume3DMap());
				var models = new Dictionary<int, MasterCostume3DModel[]>(master.GetMasterCostume3DModelMap());
				Dictionary<int, MVServerSongs.JapanSong> japanSongs = MVCatalog.JapanSongs();
				set = await WithFiles(() =>
				{
					MVServerCostumes result = MVServerCostumes.Build(server, folder, listFile, japanSongs, costume3ds, models, bodies);
					try
					{
						ReSekaiCache.WriteAllBytes(file, result.Save(key), replace: true);
					}
					catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
					{
						Debug.LogWarning($"[MVServers] {server.Key}: not kept: {ex.Message}");   // a full disk: worked out again at the next start
					}
					return result;
				});
			}
			ct.ThrowIfCancellationRequested();
			if (!IsOn(server)) return false;   // switched off meanwhile
			ReSekaiCache.SetUsed(Path.GetDirectoryName(folder));
			ReSekaiCache.SetUsed(Path.GetDirectoryName(listFile));
			set.Key = key;
			sets[server] = set;
			ReSekaiCache.SweepOldVersions(set.Bundles.Select(b => ReSekaiPaths.BundleFile(b.Element.cacheDirectoryName, b.Element.cacheFileName, b.Element.hash, b.Element.crc)).ToList(), server.Key);
			if (!server.State.Running)
			{
				server.State.Tables.Version = data;
				server.State.List.Version = build.Substring(0, build.IndexOf('-'));
			}
			Debug.Log($"[MVServers] {server.Key} {data} / {build}: {set.Costumes.Length} costumes, {set.Bundles.Count} bundles "
				+ $"{(made ? "worked out" : "loaded")} in {watch.ElapsedMilliseconds} ms");
			return true;
		}
	}
}
