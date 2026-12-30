using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using Debug = UnityEngine.Debug;

namespace ReSekai
{
	/// <summary>
	/// A game server's tables: their files on the disk, which version the sources have, and the download. The same for every
	/// server (<see cref="ReSekaiServer"/>).
	/// </summary>
	public static class ReSekaiTables
	{
		/// <summary>ETags of the tables of a version ("table\tETag" lines), for the next version's download.</summary>
		private const string EtagFile = "_etag.txt";

		/// <summary>The same for sources without ETags: "table\tsource\tLast-Modified" lines (a date only holds at its own source).</summary>
		private const string ModifiedFile = "_modified.txt";

		private const string AbsentFile = "_absent.txt";

		/// <summary>Requests at once.</summary>
		private const int Workers = 16;

		/// <summary>Time limit of one table, seconds.</summary>
		private const int TableTimeout = 60;

		/// <summary>A source of the versions that takes longer, seconds, has the others asked as well.</summary>
		private const float SlowAnswer = 2.5f;

		/// <summary>A source of the tables is slow when in this many seconds it gave neither this many KB a second nor this many tables.</summary>
		private const int SpeedWindow = 10, SlowKBytes = 150, SlowTables = 30;

		// ------------------------------------------------------------------ files

		/// <summary>The file of a table. Packed (the tables are a tenth of their size then), but not on the page, where they are only on their way into one packed file.</summary>
		public static string FileOf(string folder, string table) => Path.Combine(folder, table + (ReSekaiWeb.Active ? ".json" : ".json.gz"));

		public static bool Exists(string folder, string table) => File.Exists(FileOf(folder, table));

		public static Stream Open(string folder, string table)
		{
			Stream file = new FileStream(FileOf(folder, table), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1 << 16);
			return ReSekaiWeb.Active ? file : new GZipStream(file, CompressionMode.Decompress);
		}

		/// <summary>The table's JSON; null when the version has no such table.</summary>
		public static string Read(string folder, string table)
		{
			if (!Exists(folder, table)) return null;
			using (var reader = new StreamReader(Open(folder, table), Encoding.UTF8, true, 1 << 16)) return reader.ReadToEnd();
		}

		private static void Write(string folder, string table, byte[] json)
		{
			byte[] data = json;
			if (!ReSekaiWeb.Active)
			{
				using (var packed = new MemoryStream(json.Length / 6 + 64))
				{
					using (var zip = new GZipStream(packed, System.IO.Compression.CompressionLevel.Fastest, true)) zip.Write(json, 0, json.Length);
					data = packed.ToArray();
				}
			}
			// Shared by all apps; another one may store the same table meanwhile.
			string file = FileOf(folder, table);
			ReSekaiCache.WriteAllBytes(file, data);
			if (!File.Exists(file)) throw new IOException("not written: " + file);
		}

		/// <summary>Rows in a list, or an object: from its first to its last sign. A mirror may answer with a page of its own instead.</summary>
		private static bool IsTable(byte[] json)
		{
			int first = 0, last = (json?.Length ?? 0) - 1;
			while (first < last && (json[first] <= ' ' || json[first] == 0xEF || json[first] == 0xBB || json[first] == 0xBF)) first++;
			while (last > first && json[last] <= ' ') last--;
			return last > first && (json[first] == '[' && json[last] == ']' || json[first] == '{' && json[last] == '}');
		}

		// ------------------------------------------------------------------ what a source has

		/// <summary>
		/// Sources with the version in versions.json and the tables beside it (sekai-master-db-diff); the others have
		/// versions/current_version.json and the tables in master/. Learned when a source is asked for its version.
		/// </summary>
		private static readonly HashSet<string> flat = new HashSet<string>();

		private static readonly string[] VersionFiles = { "versions/current_version.json", "versions.json" };

		public static string UrlOf(string source, string table) => source + PathOf(source, table);

		private static string PathOf(string source, string table) => (flat.Contains(source) ? string.Empty : "master/") + table + ".json";

		public static async UniTask<ReSekaiSync.VersionInfo> GetVersionAsync(string source, CancellationToken ct)
		{
			// Asked past the caches in between; the presets are asked as before, their addresses are in the browsers' and CDNs' caches.
			ReSekaiSync.HttpStatusException none = null;
			for (int i = 0; i < 2; i++)
			{
				string file = VersionFiles[flat.Contains(source) ? 1 - i : i];
				byte[] answer;
				try
				{
					answer = await ReSekaiSync.GetBytesAsync(source + file, ct, 12);
				}
				catch (ReSekaiSync.HttpStatusException ex) when (ex.Code == 404 || ex.Code == 403)
				{
					none = none ?? ex;
					continue;
				}
				ReSekaiSync.VersionInfo info = null;
				try
				{
					info = JsonConvert.DeserializeObject<ReSekaiSync.VersionInfo>(Encoding.UTF8.GetString(answer).TrimStart('\uFEFF'));
				}
				catch (JsonException)
				{
				}
				if (info == null || !ReSekaiPaths.IsVersion(info.appVersion) || !ReSekaiPaths.IsVersion(info.assetVersion) || !ReSekaiPaths.IsVersion(info.dataVersion) || !string.IsNullOrEmpty(info.assetHash) && !ReSekaiPaths.IsVersion(info.assetHash))
				{
					throw new ReSekaiSync.HttpStatusException(200, $"{HostOf(source)} 的版本文件 {file} 格式不正确", true);
				}
				if (file == VersionFiles[1]) flat.Add(source);
				else flat.Remove(source);
				return info;
			}
			throw new ReSekaiSync.HttpStatusException(none.Code, $"{HostOf(source)} 没有版本文件 {VersionFiles[0]}（{none.Code}）", true);
		}

		public static string HostOf(string url)
		{
			// A mirror in front of another address (ghfast.top/https://…): the mirror is what is talked to.
			try { return new Uri(url).Host; }
			catch (UriFormatException) { return url; }
		}

		/// <summary>
		/// The version to take, and the sources to take its tables from: the one that answered, then the ones not tried yet.
		/// The chosen source first; one that does not answer soon, fails or is behind what is already here
		/// (<paramref name="here"/>) leaves the choice to whichever of the others answers. An address of the user's own is
		/// never replaced: <paramref name="known"/> does not have it.
		/// </summary>
		public static async UniTask<(ReSekaiSync.VersionInfo info, List<string> sources)> FindAsync(string chosen, string[] known, string here, Action onOthers, CancellationToken ct)
		{
			if (!known.Contains(chosen)) return (await GetVersionAsync(chosen, ct), new List<string> { chosen });
			var answers = new List<(string url, ReSekaiSync.VersionInfo info)>();
			Exception last = null;
			int asking = 0;
			using (var all = CancellationTokenSource.CreateLinkedTokenSource(ct))
			{
				async UniTaskVoid Ask(string url)
				{
					asking++;
					try
					{
						answers.Add((url, await GetVersionAsync(url, all.Token)));
					}
					catch (Exception ex)
					{
						if (!(ex is OperationCanceledException) && (last == null || url == chosen)) last = ex;
					}
					finally
					{
						asking--;
					}
				}

				bool Good() => answers.Any(a => ReSekaiUpdate.Compare(a.info.dataVersion, here) >= 0);
				float since = Time.realtimeSinceStartup;
				Ask(chosen).Forget();
				await UniTask.WaitUntil(() => asking == 0 || answers.Count > 0 || Time.realtimeSinceStartup - since > SlowAnswer, cancellationToken: ct);
				if (!Good())
				{
					onOthers?.Invoke();
					foreach (string url in known.Where(k => k != chosen)) Ask(url).Forget();
					await UniTask.WaitUntil(() => asking == 0 || Good(), cancellationToken: ct);
				}
				all.Cancel();
			}
			if (answers.Count == 0) throw last ?? new Exception("没有可用的主数据源");
			(string url, ReSekaiSync.VersionInfo info) best = answers[0];
			foreach ((string url, ReSekaiSync.VersionInfo info) a in answers)
			{
				if (ReSekaiUpdate.Compare(a.info.dataVersion, best.info.dataVersion) > 0) best = a;
			}
			if (best.url != chosen) Debug.LogWarning($"[ReSekaiTables] master data from {best.url}, not {chosen}");
			var sources = new List<string> { best.url };
			sources.AddRange(answers.Where(a => a.url != best.url).Select(a => a.url));
			sources.AddRange(known.Where(k => !sources.Contains(k)));
			return (best.info, sources);
		}

		// ------------------------------------------------------------------ trying a source

		/// <summary>
		/// Whether a source has what is needed: the version file, then the first byte of each table. The answer for the user:
		/// what is there, or what is missing.
		/// </summary>
		public static async UniTask<(bool ok, string text)> TestAsync(string source, IReadOnlyCollection<string> tables, CancellationToken ct)
		{
			ReSekaiSync.VersionInfo info = await GetVersionAsync(source, ct);
			var missing = new List<string>();
			var queue = new Queue<string>(tables);
			async UniTask Worker()
			{
				while (queue.Count > 0)
				{
					string table = queue.Dequeue();
					if (!await ExistsAsync(UrlOf(source, table), ct)) missing.Add(PathOf(source, table));
				}
			}
			await UniTask.WhenAll(Enumerable.Range(0, 6).Select(_ => Worker()));
			if (missing.Count == 0) return (true, $"测试通过：主数据 {info.dataVersion}，所需的数据表齐全。");
			missing.Sort(StringComparer.Ordinal);
			return (false, $"测试未通过：{HostOf(source)} 缺少文件 {missing[0]}{(missing.Count > 1 ? $" 等 {missing.Count} 个" : string.Empty)}。");
		}

		/// <summary>Whether there is a file: its first byte is asked for, and a server that sends all of it is not listened to.</summary>
		public static async UniTask<bool> ExistsAsync(string url, CancellationToken ct)
		{
			using (UnityWebRequest req = UnityWebRequest.Get(url))
			{
				req.timeout = 15;
				req.SetRequestHeader("Range", "bytes=0-0");
				UnityWebRequestAsyncOperation asked = req.SendWebRequest();
				while (!asked.isDone && !(req.responseCode == 200 && req.downloadedBytes > 0)) await UniTask.Yield(ct);
				long code = req.responseCode;
				string error = req.error;
				if (!asked.isDone) req.Abort();
				if (code == 200 || code == 206 || code == 416) return true;
				if (code == 404 || code == 403) return false;
				throw new ReSekaiSync.HttpStatusException(code, $"{HostOf(url)} 返回 {code} {error}");
			}
		}

		// ------------------------------------------------------------------ download

		public sealed class Job
		{
			/// <summary>Log prefix.</summary>
			public string Tag;

			public string Version, Folder;

			/// <summary>All tables that are wanted; a version may lack some of them, but not those in <see cref="Needed"/>.</summary>
			public List<string> Tables;
			public ICollection<string> Needed = Array.Empty<string>();

			/// <summary>In the order they are tried.</summary>
			public List<string> Sources;

			/// <summary>Counts the tables that are here and what was received.</summary>
			public ReSekaiSyncState.Part State;

			public Action<string> OnStatus;
		}

		/// <summary>
		/// The tables of a version that are not in its folder yet. Each download sends the ETag (or date) the same table had
		/// in the newest other version folder; unchanged tables (304) are copied from there. The tables come from the first
		/// of the sources; when one fails three times there, or takes the whole time limit, or they come too slowly, the rest
		/// come from the next source (round twice at most). Returns a line for the log.
		/// </summary>
		public static async UniTask<string> DownloadAsync(Job job, CancellationToken ct)
		{
			var watch = Stopwatch.StartNew();
			string dir = job.Folder, dataVersion = job.Version;
			List<string> sources = job.Sources;
			Action<string> onStatus = job.OnStatus ?? (_ => { });
			ReSekaiSyncState.Part state = job.State ?? new ReSekaiSyncState.Part();
			Directory.CreateDirectory(dir);
			string absentList = Path.Combine(dir, AbsentFile);
			var absent = new HashSet<string>(File.Exists(absentList) ? File.ReadAllLines(absentList) : new string[0]);
			absent.ExceptWith(job.Needed);
			List<string> todo = job.Tables.Where(t => !absent.Contains(t) && !Exists(dir, t)).ToList();
			if (todo.Count == 0)
			{
				onStatus("主数据已是最新");
				return "0 tables to fetch";
			}
			string previous = Previous(dir);
			Dictionary<string, string> oldTags = previous != null ? ReadTags(previous, EtagFile) : new Dictionary<string, string>();
			Dictionary<string, string> oldDates = previous != null ? ReadTags(previous, ModifiedFile) : new Dictionary<string, string>();
			var newTags = new Dictionary<string, string>();
			var newDates = new Dictionary<string, string>();
			string baseUrl = sources[0];
			int nextSource = 1;
			bool switching = false;
			int done = 0, reused = 0, fetched = 0;
			long fetchedBytes = 0;
			var queue = new Queue<string>(todo);
			var meter = new Meter();
			// The first table that cannot be had ends the others on their way too.
			CancellationToken outer = ct;
			CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(outer);
			Exception failure = null;
			ct = stop.Token;
			// Cancelled when the tables on their way are better asked for at another source.
			CancellationTokenSource atSource = CancellationTokenSource.CreateLinkedTokenSource(ct);
			int before = job.Tables.Count - todo.Count;
			void Show()
			{
				state.Done = before + done;
				state.Total = job.Tables.Count;
				state.Host = HostOf(baseUrl);
				onStatus($"主数据 {done}/{todo.Count}");
			}
			Show();

			// All workers go on together at the next source; it must have this data version. False when there is none left.
			async UniTask<bool> NextSource(string failed, int rounds)
			{
				await UniTask.WaitWhile(() => switching, cancellationToken: ct);
				if (baseUrl != failed) return true;
				switching = true;
				try
				{
					while (nextSource < sources.Count * rounds)
					{
						string candidate = sources[nextSource++ % sources.Count];
						if (candidate == failed) continue;
						onStatus($"主数据换用 {HostOf(candidate)}…");
						try
						{
							if ((await GetVersionAsync(candidate, ct)).dataVersion != dataVersion) continue;
						}
						catch (Exception) when (!ct.IsCancellationRequested)
						{
							continue;
						}
						Debug.LogWarning($"[{job.Tag}] master data: {failed} failed, going on with {candidate}");
						baseUrl = candidate;
						return true;
					}
					return false;
				}
				finally
				{
					switching = false;
				}
			}

			// Looks at the speed; a slow source is left for the next one, and after the last for the one that was fastest.
			async UniTaskVoid WatchSpeed(CancellationToken end)
			{
				var speeds = new Dictionary<string, double>();
				string at = null;
				long bytes = 0;
				int tables = 0;
				while (!await UniTask.Delay(SpeedWindow * 1000, DelayType.Realtime, cancellationToken: end).SuppressCancellationThrow())
				{
					long gotBytes = meter.Bytes - bytes;
					int gotTables = done - tables;
					bool whole = at == baseUrl; // the window was all this source's
					at = baseUrl;
					bytes = meter.Bytes;
					tables = done;
					// The last few may well be one big table: those are only given up when nothing comes at all.
					bool slow = gotBytes < SlowKBytes * 1024L * SpeedWindow && gotTables < SlowTables && (todo.Count - done > 3 || gotBytes == 0);
					if ((!whole && speeds.Count > 0) || !slow) continue;
					speeds[baseUrl] = gotBytes;
					string left = baseUrl;
					bool more = await NextSource(left, 1);
					if (end.IsCancellationRequested) return;
					if (!more) baseUrl = speeds.OrderByDescending(s => s.Value).First().Key;
					if (baseUrl != left)
					{
						Debug.LogWarning($"[{job.Tag}] master data: {left} is slow ({gotBytes / 1024 / SpeedWindow} KB/s)");
						CancellationTokenSource old = atSource;
						atSource = CancellationTokenSource.CreateLinkedTokenSource(ct);
						old.Cancel();
						old.Dispose();
					}
					if (!more) return;
					at = null;
				}
			}

			async UniTask Worker()
			{
				while (queue.Count > 0)
				{
					ct.ThrowIfCancellationRequested();
					string table = queue.Dequeue();
					string oldFile = previous != null ? FileOf(previous, table) : null;
					if (oldFile != null && !File.Exists(oldFile)) oldFile = null;
					for (int attempt = 1; ; attempt++)
					{
						string from = baseUrl;
						string etag = null, date = null, since = null;
						if (oldFile != null)
						{
							oldTags.TryGetValue(table, out etag);
							if (oldDates.TryGetValue(table, out date) && date.StartsWith(from + "\t", StringComparison.Ordinal)) since = date.Substring(from.Length + 1);
						}
						var asked = Stopwatch.StartNew();
						try
						{
							(long code, byte[] data, string tag, string modified) = await GetAsync(UrlOf(from, table), etag, since, meter, atSource.Token);
							if (code == 304)
							{
								try
								{
									CopyInto(oldFile, FileOf(dir, table));
								}
								catch (IOException)
								{
									// The old folder went meanwhile (another app's cleanup): download it after all.
									oldFile = null;
									continue;
								}
								if (etag != null) newTags[table] = etag;
								if (date != null) newDates[table] = date;
								reused++;
							}
							else if (code == 404)
							{
								if (job.Needed.Contains(table)) throw new MissingException($"{HostOf(from)} 缺少文件 {PathOf(from, table)}");
								absent.Add(table);
							}
							else
							{
								if (!IsTable(data)) throw new ReSekaiSync.HttpStatusException(code, $"{HostOf(from)} 返回的 {PathOf(from, table)} 不是数据表", true);
								await ReSekaiWeb.Run(() => Write(dir, table, data), ct);
								if (!string.IsNullOrEmpty(tag)) newTags[table] = tag;
								else if (!string.IsNullOrEmpty(modified)) newDates[table] = from + "\t" + modified;
								fetched++;
								fetchedBytes += data.Length;
							}
							break;
						}
						catch (OperationCanceledException) when (!ct.IsCancellationRequested)
						{
							attempt = 0; // another source now
						}
						catch (Exception ex) when (!ct.IsCancellationRequested)
						{
							bool slow = asked.Elapsed.TotalSeconds > TableTimeout - 5;
							if (ex is ReSekaiSync.HttpStatusException && (slow || attempt >= 3 || ex is MissingException) && await NextSource(from, 2)) attempt = 0;
							else if (attempt >= (slow ? 3 : 5) || ex is MissingException)
							{
								failure = failure ?? ex;
								stop.Cancel();
								throw;
							}
							else await UniTask.Delay(1000 * attempt, DelayType.Realtime, cancellationToken: ct);
						}
					}
					done++;
					Show();
				}
			}

			var watching = new CancellationTokenSource();
			try
			{
				if (sources.Count > 1) WatchSpeed(watching.Token).Forget();
				// Most answers of a new version are a few hundred bytes (304): the round trips are what takes time.
				await UniTask.WhenAll(Enumerable.Range(0, Workers).Select(_ => Worker()));
			}
			catch (Exception) when (failure != null && !outer.IsCancellationRequested)
			{
				// The others' cancelling may have been heard first.
				throw failure;
			}
			finally
			{
				watching.Cancel();
				watching.Dispose();
				// What finished stays useful even when the rest failed.
				SaveTags(dir, EtagFile, newTags);
				SaveTags(dir, ModifiedFile, newDates);
			}
			// Another app's 清理缓存 may have been at the folder: it must not be taken for complete.
			if (job.Tables.Any(t => !absent.Contains(t) && !Exists(dir, t))) throw new IOException("下载期间主数据被清理，请重新同步");
			ReSekaiCache.WriteAllBytes(absentList, Encoding.UTF8.GetBytes(string.Join("\n", absent)), replace: true);
			return $"{fetched} tables fetched ({fetchedBytes >> 20} MB), {reused} unchanged copied from {(previous != null ? Path.GetFileName(previous) : "-")}, {watch.ElapsedMilliseconds} ms";
		}

		/// <summary>The source answers but lacks a table that is needed.</summary>
		private sealed class MissingException : ReSekaiSync.HttpStatusException
		{
			public MissingException(string message) : base(404, message)
			{
			}
		}

		/// <summary>The newest other version folder that has ETags or dates (null if none).</summary>
		private static string Previous(string dir)
		{
			try
			{
				string parent = Path.GetDirectoryName(dir);
				string full = Path.GetFullPath(dir).TrimEnd('/', '\\');
				return new DirectoryInfo(parent).GetDirectories()
					.Where(d => !string.Equals(d.FullName.TrimEnd('/', '\\'), full, StringComparison.OrdinalIgnoreCase)
						&& (File.Exists(Path.Combine(d.FullName, EtagFile)) || File.Exists(Path.Combine(d.FullName, ModifiedFile))))
					.OrderByDescending(d => d.LastWriteTimeUtc)
					.Select(d => d.FullName)
					.FirstOrDefault();
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				return null;
			}
		}

		private static Dictionary<string, string> ReadTags(string dir, string file)
		{
			var tags = new Dictionary<string, string>();
			try
			{
				string path = Path.Combine(dir, file);
				if (!File.Exists(path)) return tags;
				foreach (string line in File.ReadAllLines(path))
				{
					int tab = line.IndexOf('\t');
					if (tab > 0) tags[line.Substring(0, tab)] = line.Substring(tab + 1);
				}
			}
			catch (IOException)
			{
			}
			return tags;
		}

		/// <summary>Adds to the folder's ETags or dates (the other apps write theirs too; a lost line only costs one download).</summary>
		private static void SaveTags(string dir, string file, Dictionary<string, string> tags)
		{
			if (tags.Count == 0) return;
			try
			{
				Dictionary<string, string> all = ReadTags(dir, file);
				foreach (KeyValuePair<string, string> pair in tags) all[pair.Key] = pair.Value;
				string text = string.Join("\n", all.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => p.Key + "\t" + p.Value));
				ReSekaiCache.WriteAllBytes(Path.Combine(dir, file), Encoding.UTF8.GetBytes(text), replace: true);
			}
			catch (IOException ex)
			{
				Debug.LogWarning("[ReSekaiTables] " + file + " not saved: " + ex.Message);
			}
		}

		private static void CopyInto(string source, string target)
		{
			string temp = ReSekaiCache.TempFor(target);
			try
			{
				File.Copy(source, temp, true);
			}
			catch
			{
				ReSekaiCache.TryDelete(temp);
				throw;
			}
			ReSekaiCache.Commit(temp, target);
		}

		/// <summary>Counts what the tables' downloads have received.</summary>
		private sealed class Meter
		{
			private readonly List<UnityWebRequest> live = new List<UnityWebRequest>();
			private long finished;

			public long Bytes => finished + live.Sum(r => (long)r.downloadedBytes);

			public void Add(UnityWebRequest r) => live.Add(r);

			public void Remove(UnityWebRequest r)
			{
				if (live.Remove(r)) finished += (long)r.downloadedBytes;
			}
		}

		/// <summary>
		/// One table: 200 with the data, its ETag and its Last-Modified, 304 when <paramref name="etag"/> still matches or
		/// it has not changed <paramref name="since"/>, or 404. The date is left out on the page: sending it makes the
		/// browser ask first (CORS), and MoeSekai does not allow that header.
		/// </summary>
		private static async UniTask<(long, byte[], string, string)> GetAsync(string url, string etag, string since, Meter meter, CancellationToken ct)
		{
			ct.ThrowIfCancellationRequested();
			using (UnityWebRequest req = UnityWebRequest.Get(url))
			{
				req.timeout = TableTimeout;
				meter.Add(req);
				if (!string.IsNullOrEmpty(etag))
				{
					req.SetRequestHeader("If-None-Match", etag);
				}
				if (!string.IsNullOrEmpty(since))
				{
					req.SetRequestHeader("If-Modified-Since", since);
				}
				try
				{
					await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				}
				catch (UnityWebRequestException)
				{
				}
				finally
				{
					meter.Remove(req);
				}
				if (req.responseCode == 304 && !(string.IsNullOrEmpty(etag) && string.IsNullOrEmpty(since)))
				{
					return (304, null, null, null);
				}
				if (req.responseCode == 404)
				{
					return (404, null, null, null);
				}
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new ReSekaiSync.HttpStatusException(req.responseCode, $"{HostOf(url)} 返回 {req.responseCode} {req.error}");
				}
				return (req.responseCode, req.downloadHandler.data, req.GetResponseHeader("ETag"), ReSekaiWeb.Active ? null : req.GetResponseHeader("Last-Modified"));
			}
		}
	}
}
