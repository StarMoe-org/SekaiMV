using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ReSekai
{
	/// <summary>
	/// Another region's game: what its own bundle server needs to be asked. {0} is its asset version (6.4.0), {1} android or
	/// ios. Where its tables come from, and the mirrors of its bundles, are as for every server (<see cref="ReSekaiServer"/>).
	/// </summary>
	public sealed class ReSekaiOtherServer : ReSekaiServer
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

		/// <summary>The tables the app reads of it.</summary>
		public string[] Tables => ReSekaiServers.TablesOf(this);
	}

	/// <summary>
	/// The five servers for an app that uses more than Japan's (SekaiMV, SekaiVL): which are switched on, 主区服, and the sync
	/// of the four besides Japan (<see cref="ReSekaiSync"/> does Japan's): their tables and their lists of bundles, one server
	/// after the other behind the page. What an app makes of them is its own. The files are shared by the apps; which version
	/// an app is on is kept for each by itself.
	/// </summary>
	public static class ReSekaiServers
	{
		/// <summary>The servers besides Japan.</summary>
		public static readonly ReSekaiOtherServer[] Others =
		{
			new ReSekaiOtherServer
			{
				Key = "cn", Name = "国服", Official = "https://lf3-mkcncdn-tos.dailygn.com/",
				BuildUrl = "https://lf3-mkcncdn-tos.dailygn.com/obj/rt-game-lf/gdl_app_5236/Mainland/{0}/Release/cn_online/{1}/version",
				BundleUrl = "https://lf3-mkcncdn-tos.dailygn.com/obj/sf-game-lf/gdl_app_5236/AssetBundle/{0}/Release/cn_online/"
			},
			new ReSekaiOtherServer
			{
				Key = "tw", Name = "台服", Repository = "Team-Haruki/haruki-sekai-tc-master", Official = "https://lf16-mkovscdn-sg.bytedgame.com/",
				BuildUrl = "https://lf16-mkovscdn-sg.bytedgame.com/obj/rt-game-alisg/gdl_app_5245/Oversea/{0}/Release/online/{1}/version",
				BundleUrl = "https://lf16-mkovscdn-sg.bytedgame.com/obj/sf-game-alisg/gdl_app_5245/AssetBundle/{0}/Release/online/"
			},
			new ReSekaiOtherServer
			{
				Key = "en", Name = "国际服", IsGlobal = true, Official = "https://assetbundle.sekai-en.com/",
				BuildUrl = "https://game-version.sekai-en.com/{0}/{1}",
				ListUrl = "https://n-production-{0}-assetbundle-info.sekai-en.com/api/version/{1}/{2}/os/{3}",
				BundleUrl = "https://n-production-{0}-assetbundle.sekai-en.com/{1}/{2}/{3}/",
				ListKey = "3zhCFLKaOt+/G9nuWxb4hA==", ListIv = "foVskHmH+K7Gr8DFRzj8fg=="
			},
			new ReSekaiOtherServer
			{
				Key = "kr", Name = "韩服", Repository = "Team-Haruki/haruki-sekai-kr-master", Official = "https://lf19-mkkr.bytedgame.com/",
				BuildUrl = "https://lf19-mkkr.bytedgame.com/obj/rt-game-alisg/gdl_app_292248/Oversea/{0}/Release/kr_online/{1}/version",
				BundleUrl = "https://lf19-mkkr.bytedgame.com/obj/sf-game-alisg/gdl_app_292248/AssetBundle/{0}/Release/kr_online/"
			}
		};

		/// <summary>All of them, in the order they are shown.</summary>
		public static readonly ReSekaiServer[] All = new[] { ReSekaiServer.Japan }.Concat(Others).ToArray();

		public static ReSekaiServer Japan => ReSekaiServer.Japan;

		private const int VersionTimeout = 10, ListTimeout = 180;

		// ---------------------------------------------------------------- what the app says

		/// <summary>The tables the app reads of a server.</summary>
		internal static Func<ReSekaiOtherServer, string[]> TablesOf = _ => Array.Empty<string>();

		/// <summary>On the main thread, when a sync has put something new on the disk.</summary>
		private static Action<ReSekaiOtherServer> onNew;

		/// <summary>Once, before anything else here: this app has the switches.</summary>
		public static void Use(Func<ReSekaiOtherServer, string[]> tables, Action<ReSekaiOtherServer> onNewFiles)
		{
			TablesOf = tables;
			onNew = onNewFiles;
			foreach (ReSekaiServer server in All) server.IsOn = () => IsOn(server);
			foreach (ReSekaiOtherServer server in Others)
			{
				server.NeededTables = () => server.Tables;
				server.AskOfficial = async ct => (await AskOfficialAsync(server, ct)).version;
			}
		}

		// ---------------------------------------------------------------- the switches

		private static string PrefOn => ReSekaiApp.Product + ".Server.";

		private static string PrefClosed => ReSekaiApp.Product + ".ServerClosed.";

		private static string PrefMain => ReSekaiApp.Product + ".MainServer";

		/// <summary>The settings' switch of a server. Japan's is on unless switched off, the others are off until switched on.</summary>
		public static bool IsOn(ReSekaiServer server) => PlayerPrefs.GetInt(PrefOn + server.Key, server == Japan ? 1 : 0) != 0;

		/// <summary>At least one stays on.</summary>
		public static bool CanSwitchOff(ReSekaiServer server) => All.Any(s => s != server && IsOn(s));

		/// <summary>The switch alone: what is shown of the server is the app's. False when nothing was changed.</summary>
		public static bool Set(ReSekaiServer server, bool on)
		{
			if (on == IsOn(server) || !on && !CanSwitchOff(server)) return false;
			PlayerPrefs.SetInt(PrefOn + server.Key, on ? 1 : 0);
			PlayerPrefs.SetString(PrefClosed + server.Key, on ? string.Empty : DateTime.UtcNow.Ticks.ToString());
			PlayerPrefs.Save();
			if (!on && running != null && queue.Count > 0 && queue[0] == server) running.Cancel();
			return true;
		}

		/// <summary>The key of 主区服 as the user chose it; it may not be open.</summary>
		public static string MainKey
		{
			get => PlayerPrefs.GetString(PrefMain, Japan.Key);
			set
			{
				PlayerPrefs.SetString(PrefMain, value);
				PlayerPrefs.Save();
			}
		}

		// ---------------------------------------------------------------- what is on the disk

		/// <summary>
		/// What the last sync of this app left: the folder of the tables and the file of the list, under the server's folder.
		/// One file for each app: they read other tables, and one that is not updated stays on its version.
		/// </summary>
		private static string CurrentFile(string server, string app) => Path.Combine(ReSekaiPaths.Folder(server, "cache"), CurrentPrefix + app + ".txt");

		private const string CurrentPrefix = "current-";

		/// <summary>The tables' folder and the list's file of this app, false when it has not both.</summary>
		public static bool Current(ReSekaiOtherServer server, out string tables, out string list)
		{
			tables = list = null;
			string file = CurrentFile(server.Key, ReSekaiApp.Product);
			if (!File.Exists(file)) return false;
			string[] lines = File.ReadAllLines(file);
			string root = Path.Combine(ReSekaiPaths.Servers, server.Key);
			if (lines.Length > 0 && lines[0].Length > 0) tables = Path.Combine(root, lines[0]);
			if (lines.Length > 1 && lines[1].Length > 0) list = Path.Combine(root, lines[1]);
			if (tables != null && !ReSekaiCache.IsDone(tables, ReSekaiApp.Product)) tables = null;
			if (list != null && !File.Exists(list)) list = null;
			return tables != null && list != null;
		}

		private static void SetCurrent(ReSekaiOtherServer server, string tables, string list)
		{
			string root = Path.Combine(ReSekaiPaths.Servers, server.Key);
			string Short(string path) => path == null ? string.Empty : path.Substring(root.Length + 1).Replace('\\', '/');
			Put(CurrentFile(server.Key, ReSekaiApp.Product), Encoding.UTF8.GetBytes(Short(tables) + "\n" + Short(list)));
			here.Clear();
		}

		private static readonly Dictionary<ReSekaiServer, bool> here = new Dictionary<ReSekaiServer, bool>();

		/// <summary>Its data is on the disk, whether it is on or not.</summary>
		public static bool IsHere(ReSekaiServer server)
		{
			if (!(server is ReSekaiOtherServer other)) return ReSekaiSync.HasSaved;
			if (!here.TryGetValue(other, out bool is_)) here[other] = is_ = Current(other, out _, out _);
			return is_;
		}

		/// <summary>The cache was cleaned.</summary>
		public static void LookAgain() => here.Clear();

		/// <summary>
		/// At the start: the files of a server this app has had off for some days. They are the other apps' too, so they go
		/// only when no other app is on that server.
		/// </summary>
		public static void DropClosed(ReSekaiOtherServer server)
		{
			if (IsOn(server) || !long.TryParse(PlayerPrefs.GetString(PrefClosed + server.Key, string.Empty), out long ticks) || new DateTime(ticks, DateTimeKind.Utc) > DateTime.UtcNow.AddDays(-ReSekaiCache.KeepDays)) return;
			string folder = Path.Combine(ReSekaiPaths.Servers, server.Key), cache = ReSekaiPaths.Folder(server.Key, "cache"), own = CurrentFile(server.Key, ReSekaiApp.Product);
			PlayerPrefs.DeleteKey(PrefClosed + server.Key);
			ReSekaiWeb.Run(() =>
			{
				ReSekaiCache.TryDelete(own);
				if (Directory.Exists(cache) && Directory.EnumerateFiles(cache, CurrentPrefix + "*.txt").Any()) return;
				ReSekaiCache.DeleteTree(folder);
			}).ContinueWith(LookAgain).Forget();
		}

		/// <summary>
		/// What is on the disk cannot be read: the next update fetches it again, but only once for the same versions, in case
		/// it is the region's data itself this app cannot read. <paramref name="rules"/>: the app's, counted up when they change.
		/// </summary>
		public static void DropFiles(ReSekaiOtherServer server, string rules)
		{
			try
			{
				Current(server, out string tables, out string list);
				string badFile = Path.Combine(ReSekaiPaths.Folder(server.Key, "cache"), "bad-" + ReSekaiApp.Product + ".txt");
				string versions = string.Join("|", Application.version, rules, tables, list);
				if (File.Exists(badFile) && File.ReadAllText(badFile) == versions) return;
				ReSekaiCache.WriteAllBytes(badFile, Encoding.UTF8.GetBytes(versions), replace: true);
				if (tables != null) ReSekaiCache.DeleteTree(tables);
				if (list != null) ReSekaiCache.TryDelete(list);
				here.Clear();
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				Debug.LogWarning($"[ReSekaiServers] {server.Key}: {ex.Message}");
			}
		}

		/// <summary>One at a time on the files of the tables and lists: a file that is being read cannot be replaced on Windows.</summary>
		private static readonly SemaphoreSlim fileGate = new SemaphoreSlim(1);

		public static async UniTask<T> WithFiles<T>(Func<T> work)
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

		private static readonly HashSet<string> swept = new HashSet<string>();

		/// <summary>
		/// Once per run and server: bundles that are no longer in the list, and old, go. By the whole list and not by what
		/// this app needs of it: the others keep theirs in the same folder.
		/// </summary>
		public static void Sweep(ReSekaiOtherServer server, string list)
		{
			if (ReSekaiWeb.Active || !swept.Add(server.Key)) return;
			WithFiles(() => ReSekaiServerList.Read(list).Select(b => ReSekaiPaths.BundleFile(b.Element.cacheDirectoryName, b.Element.cacheFileName, b.Element.hash, b.Element.crc)).ToList())
				.ContinueWith(files => ReSekaiCache.SweepOldVersions(files, server.Key)).Forget();
		}

		// ---------------------------------------------------------------- sync

		private static bool updating;

		private static readonly List<ReSekaiOtherServer> queue = new List<ReSekaiOtherServer>();

		/// <summary>Asked for by the user, by itself.</summary>
		private static readonly HashSet<ReSekaiOtherServer> asked = new HashSet<ReSekaiOtherServer>();

		/// <summary>The sync that runs, and whether it is to begin anew when it has stopped.</summary>
		private static CancellationTokenSource running;
		private static bool again;

		/// <summary>Syncs one region (it was switched on, 重试, another source), or all that are on. One that is being synced begins anew when it is asked for by itself.</summary>
		public static void Update(ReSekaiOtherServer only = null)
		{
			if (ReSekaiWeb.Active) return;
			if (only != null) asked.Add(only);
			if (only != null && running != null && queue.Count > 0 && queue[0] == only && IsOn(only))
			{
				again = true;
				running.Cancel();
				return;
			}
			foreach (ReSekaiOtherServer server in Others)
			{
				if (IsOn(server) && (only == null || server == only) && !queue.Contains(server)) queue.Add(server);
			}
			if (!updating) UpdateAsync().Forget();
		}

		/// <summary>In line for a sync that has not begun.</summary>
		public static bool IsQueued(ReSekaiServer server) => server is ReSekaiOtherServer other && queue.Contains(other) && !server.State.Running;

		/// <summary>How the others' syncs go, for the header.</summary>
		public static (bool running, float progress, bool failed) Progress
		{
			get
			{
				ReSekaiOtherServer now = Others.FirstOrDefault(s => IsOn(s) && s.State.Running);
				if (now != null || queue.Count > 0) return (true, now?.State.Current?.Fraction ?? -1f, false);
				return (false, 0f, Others.Any(s => IsOn(s) && s.State.Failed));
			}
		}

		private static async UniTaskVoid UpdateAsync()
		{
			updating = true;
			while (queue.Count > 0)
			{
				ReSekaiOtherServer server = queue[0];
				again = false;
				running = new CancellationTokenSource();
				bool isNew = false;
				try
				{
					isNew = IsOn(server) && await DownloadAsync(server, asked.Remove(server), running.Token);
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex)
				{
					Debug.LogWarning($"[ReSekaiServers] {server.Key}: not updated: {ex.Message}");
				}
				running.Dispose();
				running = null;
				if (!again) queue.Remove(server);
				if (isNew) onNew?.Invoke(server);
			}
			updating = false;
		}

		/// <summary>
		/// The tables, then the list (its version is in the tables' version). True when something new is on the disk.
		/// <paramref name="isAsked"/>: a mirror's list is fetched again also when the one of its version is here, it may have
		/// been incomplete then.
		/// </summary>
		private static async UniTask<bool> DownloadAsync(ReSekaiOtherServer server, bool isAsked, CancellationToken ct)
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
				string have = oldTables != null && Path.GetFullPath(Path.GetDirectoryName(oldTables)) == Path.GetFullPath(parent) ? Path.GetFileName(oldTables) : null;
				List<string> sources;
				(info, sources) = await ReSekaiTables.FindAsync(url, server.TableStandIns, have, null, ct);
				folder = have != null && ReSekaiUpdate.Compare(info.dataVersion, have) < 0 ? oldTables : Path.Combine(parent, info.dataVersion);
				if (folder != oldTables || !ReSekaiCache.IsDone(folder, ReSekaiApp.Product))
				{
					string line = await ReSekaiTables.DownloadAsync(new ReSekaiTables.Job
					{
						Tag = "ReSekaiServers " + server.Key, Version = info.dataVersion, Folder = folder, Sources = sources, Tables = server.Tables.ToList(), Needed = server.Tables, State = tables
					}, ct);
					ReSekaiCache.SetDone(folder, ReSekaiApp.Product);
					Debug.Log($"[ReSekaiServers] {server.Key}: tables {info.dataVersion}: {line}");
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
		public static async UniTask<byte[]> GetAnyAsync(IReadOnlyList<string> sources, string path, float slow, int timeout, Func<byte[], bool> isRight, CancellationToken ct)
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

		// ---------------------------------------------------------------- the list of bundles

		/// <summary>The list of a region's bundles, from the chosen source: the version and the file; fetched when that version's is not here.</summary>
		private static async UniTask<(string version, string file)> DownloadListAsync(ReSekaiOtherServer server, ReSekaiSync.VersionInfo info, ReSekaiSyncState.Part state, bool isAsked, CancellationToken ct)
		{
			int source = server.FileSource;
			if (source == ReSekaiServer.OfficialFiles) return await DownloadOfficialListAsync(server, info, state, ct);
			try
			{
				return await DownloadMirrorListAsync(server, server.FileUrl(source), source == ReSekaiServer.CustomFiles, state, isAsked, ct);
			}
			catch (Exception ex) when (source == ReSekaiServer.MirrorFiles && !(ex is OperationCanceledException))
			{
				Debug.LogWarning($"[ReSekaiServers] {server.Key}: mirror: {ex.Message}; the official servers instead");
				state.Host = ReSekaiTables.HostOf(server.Official);
				return await DownloadOfficialListAsync(server, info, state, ct);
			}
		}

		private static async UniTask<(string, string)> DownloadMirrorListAsync(ReSekaiOtherServer server, string url, bool isOwn, ReSekaiSyncState.Part state, bool isAsked, CancellationToken ct)
		{
			string index = url + ReSekaiSource.IndexPath, version = (await ReSekaiSource.PeekAsync(index, ct)).version;
			if (string.IsNullOrEmpty(version)) throw new ReSekaiSync.HttpStatusException(200, $"{ReSekaiTables.HostOf(url)} 的 {ReSekaiSource.IndexPath} 不是资源清单", true);
			string file = ListFile(server, isOwn ? url : null, version + "-mirror");
			if (!isAsked && File.Exists(file)) return (version, file);
			string json = await ReSekaiWeb.GetIndexText(index, ct, state.Progress);
			int count = await WithFiles(() => PutList(file, ReSekaiServerList.OfIndex(ReSekaiWeb.ParseBundleIndex(json, index), server.Key, url + ReSekaiSource.BundlePath, server.IsGlobal)));
			Debug.Log($"[ReSekaiServers] {server.Key}: bundle list {version} of {ReSekaiTables.HostOf(url)}, {count} kept");
			return (version, file);
		}

		/// <summary>Version numbers of the list's file begin with the asset version (<see cref="VersionOfList"/>).</summary>
		private static string ListFile(ReSekaiOtherServer server, string ownUrl, string version)
		{
			return Path.Combine(ReSekaiPaths.Folder(server.Key, "manifest", ownUrl), version + ReSekaiServerList.Rules + ReSekaiSourcePlatform.CacheTag + ".bin");
		}

		public static string VersionOfList(string file)
		{
			string name = Path.GetFileNameWithoutExtension(file);
			int end = name.IndexOf('-');
			return end < 0 ? name : name.Substring(0, end);
		}

		/// <summary>The global version's assets can change under the same number, at another address.</summary>
		private static string GlobalVersion(ReSekaiSync.VersionInfo info) => string.IsNullOrEmpty(info.assetHash) ? info.assetVersion : info.assetVersion + "-" + info.assetHash;

		private static int PutList(string file, List<ReSekaiServerBundle> list)
		{
			if (list.Count == 0) throw new InvalidDataException("empty bundle list");
			byte[] data = ReSekaiServerList.Write(list);
			if (!File.Exists(file) || !File.ReadAllBytes(file).SequenceEqual(data)) Put(file, data);
			ReSekaiCache.KeepNewest(Path.GetDirectoryName(file), ReSekaiCache.KeepVersions, file, pattern: "*.bin");
			return list.Count;
		}

		private static CP.FastAESCrypt CryptOf(ReSekaiOtherServer server) => server.ListKey != null
			? new CP.FastAESCrypt(Convert.FromBase64String(server.ListKey), Convert.FromBase64String(server.ListIv))
			: global::Sekai.APIManager.CreateCrypt();

		/// <summary>Where the region's own servers have the list and the bundles of its present version.</summary>
		private static async UniTask<(string version, string root, string address)> FindOfficialAsync(ReSekaiOtherServer server, ReSekaiSync.VersionInfo info, CancellationToken ct)
		{
			// The global version's comes with the tables' version, and the host of an app version has to be asked for.
			(string assets, string build) = server.IsGlobal ? (info.assetVersion, info.assetHash) : await FindBuildAsync(server, info.appVersion, DateTime.UtcNow.ToString("yyyyMMddHHmmss"), ct);
			if (!server.IsGlobal)
			{
				string at = string.Format(server.BundleUrl, assets);
				return ($"{assets}.{build}", at, $"{at}{ReSekaiSourcePlatform.Os}{build}/AssetBundleInfoNew.json");
			}
			byte[] answer = await ReSekaiSync.GetBytesAsync(string.Format(server.BuildUrl, info.appVersion, info.appHash), ct, VersionTimeout);
			string host = ReSekaiServerList.ReadHost(CryptOf(server).DecryptBytes(answer));
			return (assets, string.Format(server.BundleUrl, host, assets, build, ReSekaiSourcePlatform.Os), string.Format(server.ListUrl, host, assets, build, ReSekaiSourcePlatform.Os));
		}

		/// <summary>测试.</summary>
		private static async UniTask<(string version, string root, string address)> AskOfficialAsync(ReSekaiOtherServer server, CancellationToken ct)
		{
			(ReSekaiSync.VersionInfo info, _) = await ReSekaiTables.FindAsync(server.TableUrl, server.TableStandIns, null, null, ct);
			(string version, string root, string address) found = await FindOfficialAsync(server, info, ct);
			if (!await ReSekaiTables.ExistsAsync(found.address, ct)) throw new ReSekaiSync.HttpStatusException(404, $"{ReSekaiTables.HostOf(found.address)} 没有资源清单 {found.version}", true);
			return found;
		}

		private static async UniTask<(string, string)> DownloadOfficialListAsync(ReSekaiOtherServer server, ReSekaiSync.VersionInfo info, ReSekaiSyncState.Part state, CancellationToken ct)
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
			int count = await WithFiles(() => PutList(file, ReSekaiServerList.OfManifest(crypt.DecryptBytes(encrypted), server.Key, root)));
			Debug.Log($"[ReSekaiServers] {server.Key}: bundle list {version}, {count} kept");
			return (version, file);
		}

		/// <summary>
		/// The asset version belongs to an app version and stays when only the app is updated (app 6.4.1 uses 6.4.0): the
		/// newest one its download server knows, going back from the app's.
		/// </summary>
		private static async UniTask<(string, string)> FindBuildAsync(ReSekaiOtherServer server, string app, string stamp, CancellationToken ct)
		{
			string[] parts = app.Split('.');
			Exception last = null;
			for (int patch = parts.Length > 2 && int.TryParse(parts[2], out int p) ? p : 0; patch >= 0; patch--)
			{
				string assets = $"{parts[0]}.{parts[1]}.{patch}";
				try
				{
					string url = string.Format(server.BuildUrl, assets, ReSekaiSourcePlatform.Os) + "?t=" + stamp;
					string build = Encoding.UTF8.GetString(await ReSekaiSync.GetBytesAsync(url, ct, VersionTimeout)).Trim();
					if (int.TryParse(build, out _)) return (assets, build);
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					last = ex;
				}
			}
			throw new InvalidDataException($"no assets for {app} ({last?.Message})");
		}
	}
}
