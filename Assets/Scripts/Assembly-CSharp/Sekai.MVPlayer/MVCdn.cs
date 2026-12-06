using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Account-free start, same route as SekaiVL:
	/// 1. versions/current_version.json from the master data repo (mirrors as fallback),
	/// 2. CloudFront cookie from issue.sekai.colorfulpalette.org/api/signature,
	/// 3. AppInfo from game-version.sekai.colorfulpalette.org,
	/// 4. the asset bundle manifest from the official CDN,
	/// 5. every master table SuiteMaster knows, as JSON, turned into msgpack and read by the game's own formatters.
	/// With the mirror as the source (ReSekaiSource, the default; always in the browser) steps 2-4 are one: the bundle
	/// index of the mirror the files come from.
	/// </summary>
	public static class MVCdn
	{
		private const string PrefCookie = "CDN_COOKIE";
		private const string PrefCookieUtc = "CDN_COOKIE_UTC";
		private const double CookieTtlHours = 3.0;

		[Serializable]
		public class VersionInfo
		{
			public string appVersion;
			public string appHash;
			public string dataVersion;
			public string assetVersion;
			public string assetHash;
			public string systemProfile;
		}

		/// <summary>
		/// Large tables the MV player never reads; they stay empty to keep the first sync small.
		/// (SekaiCP's list minus the costume tables: costume3ds, costume3dModels, costume3dModelDefaultHairs and
		/// costume3dModelNotAvailablePatterns are read by the costume screen and the MV-only deck.)
		/// </summary>
		public static readonly HashSet<string> SkipTables = new HashSet<string>
		{
			"gachas", "resourceBoxes", "costume3dShopItems", "virtualLives", "bondsRewards",
			"ingameCutinCharacters", "liveMissions", "characterArchiveVoices",
			"systemLive2ds", "mysekaiCharacterTalks", "materialExchangeSummaries",
			"gachaCeilExchangeSummaries", "eventExchangeSummaries", "mysekaiCharacterTalkTweets", "shopItems",
			"panelMissionCampaigns", "mysekaiCharacterTalkPreActions", "characterArchiveMysekaiCharacterTalkGroups",
			"mysekaiBlueprintMysekaiMaterialCosts", "materialExchanges"
		};

		public static bool IsReady { get; private set; }

		/// <summary>Master data version in memory, so a second sync does not parse again.</summary>
		public static string LoadedDataVersion { get; private set; }

		public static VersionInfo Last { get; private set; }

		public static string MasterDir(string dataVersion)
		{
			return Path.Combine(ReSekai.ReSekaiPaths.Master, string.IsNullOrEmpty(dataVersion) ? "local" : dataVersion);
		}

		/// <summary>Master table names: the msgpack keys of SuiteMaster's fields.</summary>
		public static List<string> MasterTables()
		{
			var names = new List<string>();
			foreach (FieldInfo f in typeof(SuiteMaster).GetFields(BindingFlags.Public | BindingFlags.Instance))
			{
				var key = f.GetCustomAttribute<MessagePack.KeyAttribute>();
				string n = key?.StringKey ?? f.Name;
				if (!string.IsNullOrEmpty(n) && f.FieldType.IsArray) names.Add(n);
			}
			return names;
		}

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static AssetBundleManager Bundles => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;

		/// <summary>What the last sync left on disk; no network.</summary>
		public static async UniTask<bool> LoadCachedAsync(Action<string> onStatus = null)
		{
			ApplicationLocalVersionData ver = EnvironmentConfig.VersionData;
			if (ver == null || string.IsNullOrEmpty(ver.DataVersion) || string.IsNullOrEmpty(ver.AssetVersion))
			{
				return false;
			}
			onStatus?.Invoke("读取本地数据…");
			try
			{
				string dir = MasterDir(ver.DataVersion);
				if (!File.Exists(Path.Combine(dir, "cards.json")) && !File.Exists(Path.Combine(dir, PackedMaster)))
				{
					return false;
				}
				if (LoadedDataVersion != ver.DataVersion)
				{
					SuiteMaster suite = await LoadMasterAsync(dir, onStatus, CancellationToken.None);
					Master.UpdateMasterData(suite, ver.DataVersion);
					LoadedDataVersion = ver.DataVersion;
				}
				if (ReSekai.ReSekaiSource.Mirror)
				{
					// The page keeps no manifest (the browser revalidates the index); elsewhere the last sync left a copy.
					onStatus?.Invoke("获取资源清单…");
					global::Sekai.AssetBundleInfo index = ReSekai.ReSekaiWeb.Active
						? await ReSekai.ReSekaiSource.LoadMirrorIndexAsync(CancellationToken.None)
						: await ReSekai.ReSekaiSource.LoadCachedMirrorIndexAsync();
					if (index != null)
					{
						InitMirror(index);
						IsReady = true;
						return true;
					}
					// No copy of the mirror's index yet: the official manifest from an earlier sync, if there is one.
					if (!ReSekai.ReSekaiSource.FallBack("no saved index")) return false;
				}
				InitBundles(localOnly: true);
				IsReady = await Bundles.LoadCachedResourceListAsync(ver.AssetVersion);
				return IsReady;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return false;
			}
		}

		public static async UniTask<bool> SyncAsync(bool forceCookie, Action<string> onStatus, CancellationToken ct)
		{
			ApplicationLocalVersionData version = EnvironmentConfig.VersionData;
			string oldData = version.DataVersion, oldAsset = version.AssetVersion, oldHash = version.AssetHash;
			try
			{
				onStatus?.Invoke("1/5 获取版本信息…");
				(VersionInfo info, string baseUrl) = await FetchVersionInfoAsync(onStatus, ct);
				EnvironmentConfig.ClientVersionAPI = info.appVersion;
				EnvironmentConfig.ClientAppHash = info.appHash;
				if (!string.IsNullOrEmpty(info.systemProfile))
				{
					EnvironmentConfig.EnvironmentProfile = info.systemProfile;
				}
				version.DataVersion = info.dataVersion;
				version.AssetVersion = info.assetVersion;
				version.AssetHash = info.assetHash;

				ReSekai.ReSekaiSource.ResetFallBack();
				global::Sekai.AssetBundleInfo mirrorIndex = null;
				if (ReSekai.ReSekaiSource.Mirror)
				{
					onStatus?.Invoke("2/5 获取镜像资源清单…");
					try
					{
						// The start's sync keeps the saved index while the asset version is the same; the sync button fetches it again.
						mirrorIndex = await ReSekai.ReSekaiSource.LoadMirrorIndexAsync(ct, forceCookie ? null : info.assetVersion);
					}
					catch (Exception ex) when (!(ex is OperationCanceledException) && ReSekai.ReSekaiSource.FallBack(ex.Message))
					{
						onStatus?.Invoke("镜像资源清单获取失败，改用官方…");
					}
				}
				if (mirrorIndex != null)
				{
					if (mirrorIndex.version != info.assetVersion)
					{
						Debug.LogWarning($"[MVCdn] mirror has assets {mirrorIndex.version}, master data says {info.assetVersion}");
					}
					InitMirror(mirrorIndex);
				}
				else
				{
					onStatus?.Invoke("2/5 获取下载签名…");
					await EnsureCookieAsync(forceCookie, ct);

					onStatus?.Invoke($"3/5 获取应用信息 {info.appVersion}…");
					await FetchAppInfoAsync(info.appVersion, info.appHash, ct);

					onStatus?.Invoke($"4/5 获取资源清单 {info.assetVersion}…");
					try
					{
						await RefreshManifestAsync(ct);
					}
					catch (Exception) when (!forceCookie && !ct.IsCancellationRequested)
					{
						await EnsureCookieAsync(true, ct);
						await RefreshManifestAsync(ct);
					}
				}

				string dir = MasterDir(info.dataVersion);
				await DownloadMasterAsync(baseUrl, dir, onStatus, ct);
				onStatus?.Invoke("5/5 解析主数据…");
				if (ReSekai.ReSekaiWeb.Active && LoadedDataVersion != info.dataVersion && !File.Exists(Path.Combine(dir, PackedMaster)))
				{
					// First visit for this data version: packing takes the page's heap about 1 GB up, and it never shrinks
					// (past 2 GB WebGL drawing breaks). Pack, then start the page again: it reads the packed tables like any later visit.
					await PackMasterAsync(dir, onStatus, ct);
					ApplicationLocalVersionData.SaveToStorage(version);
					onStatus?.Invoke("5/5 主数据整理好了，重新载入页面…");
					ReSekai.ReSekaiWeb.ReloadPage();
					await UniTask.Never(ct);
				}
				if (LoadedDataVersion != info.dataVersion)
				{
					SuiteMaster suite = await LoadMasterAsync(dir, onStatus, ct);
					var update = System.Diagnostics.Stopwatch.StartNew();
					Master.UpdateMasterData(suite, info.dataVersion);
					Debug.Log($"[MVCdn] master data set up in {update.ElapsedMilliseconds} ms");
					LoadedDataVersion = info.dataVersion;
				}

				ApplicationLocalVersionData.SaveToStorage(version);
				DeleteOtherVersions(dir);
				ReSekai.ReSekaiWeb.SyncFiles();
				Last = info;
				IsReady = true;
				onStatus?.Invoke($"已同步  游戏 {info.appVersion}  数据 {info.dataVersion}");
				return true;
			}
			catch (Exception ex)
			{
				version.DataVersion = oldData;
				version.AssetVersion = oldAsset;
				version.AssetHash = oldHash;
				if (ex is OperationCanceledException)
				{
					onStatus?.Invoke("已取消");
				}
				else
				{
					Debug.LogException(ex);
					onStatus?.Invoke("同步失败：" + ex.Message);
				}
				return false;
			}
		}

		/// <summary>In the browser the master folder keeps the packed tables instead of the JSON files.</summary>
		private const string PackedMaster = "_master.msgpack";

		/// <summary>
		/// All table files as one msgpack map, read with the game's formatters. Converted one table at a time: the JSON
		/// of all tables joined into one string would need several hundred MB at once (too much for the page).
		/// </summary>
		public static SuiteMaster ReadMasterDirectory(string dir)
		{
			var watch = System.Diagnostics.Stopwatch.StartNew();
			string cachePath = Path.Combine(dir, NativePack);
			byte[] bytes = ReadNativePack(dir, cachePath);
			bool cached = bytes != null;
			if (!cached)
			{
				List<string> tables = MasterTables();
				MemoryStream packed = BeginPack(tables.Count);
				foreach (string table in tables)
				{
					PackTable(packed, dir, table);
				}
				bytes = packed.ToArray();
			}
			long packMs = watch.ElapsedMilliseconds;
			SuiteMaster suite;
			try
			{
				suite = CP.BinarySerializer.Deserialize<SuiteMaster>(bytes);
			}
			catch (Exception ex) when (cached)
			{
				Debug.LogWarning("[MVCdn] packed master unreadable, reading the JSON again: " + ex.Message);
				ReSekai.ReSekaiCache.TryDelete(cachePath);
				return ReadMasterDirectory(dir);
			}
			if (!cached)
			{
				try
				{
					ReSekai.ReSekaiCache.WriteAllBytes(cachePath, bytes, replace: true);
				}
				catch (IOException ex)
				{
					Debug.LogWarning("[MVCdn] packed master not saved: " + ex.Message);
				}
			}
			Debug.Log($"[MVCdn] master data: {(cached ? "packed copy read" : "JSON converted")} in {packMs} ms ({bytes.Length >> 10} KB), deserialized in {watch.ElapsedMilliseconds - packMs} ms");
			return suite;
		}

		/// <summary>
		/// Outside the page: this app's tables of a version, converted once (the JSON stays, the other apps read it).
		/// Converting all JSON took most of the start; the copy is used while no table file is newer than it.
		/// </summary>
		private const string NativePack = "_master-mv.msgpack";

		private static byte[] ReadNativePack(string dir, string path)
		{
			try
			{
				if (!File.Exists(path)) return null;
				DateTime packedAt = File.GetLastWriteTimeUtc(path);
				foreach (string table in MasterTables())
				{
					string json = Path.Combine(dir, table + ".json");
					if (File.Exists(json) && File.GetLastWriteTimeUtc(json) > packedAt) return null;
				}
				return File.ReadAllBytes(path);
			}
			catch (IOException)
			{
				return null;
			}
		}

		/// <summary>
		/// The master data as the game's SuiteMaster: elsewhere on the thread pool. The page has one thread and collects
		/// garbage only between frames, so there one table per frame (with progress); the packed result replaces the JSON
		/// files (IndexedDB holds the whole folder in memory) and later visits only deserialize it.
		/// </summary>
		private static async UniTask<SuiteMaster> LoadMasterAsync(string dir, Action<string> onStatus, CancellationToken ct)
		{
			if (!ReSekai.ReSekaiWeb.Active)
			{
				return await UniTask.RunOnThreadPool(() => ReadMasterDirectory(dir), cancellationToken: ct);
			}
			string packedPath = Path.Combine(dir, PackedMaster);
			if (!File.Exists(packedPath))
			{
				await PackMasterAsync(dir, onStatus, ct);
			}
			byte[] packed = File.ReadAllBytes(packedPath);
			onStatus?.Invoke("5/5 读取主数据…");
			await UniTask.Yield(ct);
			var watch = System.Diagnostics.Stopwatch.StartNew();
			SuiteMaster suite = CP.BinarySerializer.Deserialize<SuiteMaster>(packed);
			Debug.Log($"[MVCdn] master data read: {watch.ElapsedMilliseconds} ms");
			return suite;
		}

		/// <summary>In the browser: the JSON tables of a version into one packed file (the JSON files go, but character3ds).</summary>
		private static async UniTask PackMasterAsync(string dir, Action<string> onStatus, CancellationToken ct)
		{
			var watch = System.Diagnostics.Stopwatch.StartNew();
			List<string> tables = MasterTables();
			MemoryStream stream = BeginPack(tables.Count);
			for (int i = 0; i < tables.Count; i++)
			{
				// One table per frame: the page collects garbage only between frames.
				PackTable(stream, dir, tables[i]);
				onStatus?.Invoke($"5/5 解析主数据 {i + 1}/{tables.Count}");
				await UniTask.Yield(ct);
			}
			ReSekai.ReSekaiCache.WriteAllBytes(Path.Combine(dir, PackedMaster), stream.ToArray(), replace: true);
			foreach (string table in tables)
			{
				// MVMock reads character3ds.json itself (the default costumes).
				if (table != "character3ds")
				{
					ReSekai.ReSekaiCache.TryDelete(Path.Combine(dir, table + ".json"));
				}
			}
			Debug.Log($"[MVCdn] master data packed: {stream.Length >> 10} KB, {watch.ElapsedMilliseconds} ms");
		}

		private static MemoryStream BeginPack(int tableCount)
		{
			var packed = new MemoryStream(32 << 20);
			packed.WriteByte(0xde);
			packed.WriteByte((byte)(tableCount >> 8));
			packed.WriteByte((byte)tableCount);
			return packed;
		}

		/// <summary>One map entry: the table name, then its rows. Skipped or absent tables are empty arrays (the cache builder expects every table).</summary>
		private static void PackTable(MemoryStream packed, string dir, string table)
		{
			string path = Path.Combine(dir, table + ".json");
			string body = File.Exists(path) ? File.ReadAllText(path).Trim() : "[]";
			if (body.Length == 0 || body[0] != '[')
			{
				body = "[]";
			}
			byte[] key = Encoding.UTF8.GetBytes(table);
			if (key.Length < 32)
			{
				packed.WriteByte((byte)(0xa0 | key.Length));
			}
			else
			{
				packed.WriteByte(0xd9);
				packed.WriteByte((byte)key.Length);
			}
			packed.Write(key, 0, key.Length);
			byte[] value = MVJson.JsonToMsgpack(body);
			packed.Write(value, 0, value.Length);
		}

		private static async UniTask<(VersionInfo, string)> FetchVersionInfoAsync(Action<string> onStatus, CancellationToken ct)
		{
			string configured = EnvironmentConfig.MasterDataBaseUrl;
			var candidates = new List<string> { configured };
			string[] known = { EnvironmentConfig.DEFAULT_MASTER_DATA_BASE_URL, EnvironmentConfig.MIRROR_GHFAST_MASTER_DATA_BASE_URL, EnvironmentConfig.MIRROR_GHPROXY_MASTER_DATA_BASE_URL };
			if (known.Contains(configured))
			{
				candidates.AddRange(known.Where(k => k != configured));
			}
			Exception last = null;
			for (int i = 0; i < candidates.Count; i++)
			{
				try
				{
					if (i > 0)
					{
						onStatus?.Invoke($"1/5 换用镜像 {i}/{candidates.Count - 1}…");
					}
					string json = Encoding.UTF8.GetString(await GetBytesAsync(candidates[i] + "versions/current_version.json", ct, 12));
					VersionInfo info = JsonConvert.DeserializeObject<VersionInfo>(json);
					if (info == null || string.IsNullOrEmpty(info.appVersion) || string.IsNullOrEmpty(info.assetVersion) || string.IsNullOrEmpty(info.dataVersion))
					{
						throw new Exception("版本信息格式不对");
					}
					return (info, candidates[i]);
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					last = ex;
				}
			}
			throw last ?? new Exception("没有可用的主数据源");
		}

		private static async UniTask DownloadMasterAsync(string baseUrl, string dir, Action<string> onStatus, CancellationToken ct)
		{
			Directory.CreateDirectory(dir);
			// The page packs this version's tables and removes their JSON files, all but character3ds (MVMock reads it).
			bool packed = File.Exists(Path.Combine(dir, PackedMaster));
			string missingList = Path.Combine(dir, "_absent.txt");
			var absent = new HashSet<string>(File.Exists(missingList) ? File.ReadAllLines(missingList) : new string[0]);
			var todo = MasterTables().Where(t => !SkipTables.Contains(t) && !absent.Contains(t) && !File.Exists(Path.Combine(dir, t + ".json"))
				&& (!packed || t == "character3ds")).ToList();
			int done = 0;
			var queue = new Queue<string>(todo);
			async UniTask Worker()
			{
				while (queue.Count > 0)
				{
					ct.ThrowIfCancellationRequested();
					string table = queue.Dequeue();
					byte[] data = null;
					for (int attempt = 1; data == null; attempt++)
					{
						try
						{
							data = await GetBytesAsync(baseUrl + "master/" + table + ".json", ct, 60);
						}
						catch (HttpStatusException e) when (e.Code == 404)
						{
							lock (absent)
							{
								absent.Add(table);
							}
							break;
						}
						catch (Exception) when (!ct.IsCancellationRequested && attempt < 3)
						{
							await UniTask.Delay(1000 * attempt, DelayType.Realtime, cancellationToken: ct);
						}
					}
					if (data != null)
					{
						// Shared by all apps; another one may store the same table meanwhile.
						ReSekai.ReSekaiCache.WriteAllBytes(Path.Combine(dir, table + ".json"), data);
					}
					done++;
					onStatus?.Invoke($"5/5 下载主数据 {done}/{todo.Count}");
				}
			}
			await UniTask.WhenAll(Worker(), Worker(), Worker(), Worker(), Worker(), Worker());
			ReSekai.ReSekaiCache.WriteAllBytes(missingList, System.Text.Encoding.UTF8.GetBytes(string.Join("\n", absent)), replace: true);
		}

		/// <summary>Other apps may still be on an older version of the shared master data: keep the newest two.</summary>
		private static void DeleteOtherVersions(string keep)
		{
			ReSekai.ReSekaiCache.KeepNewest(Path.GetDirectoryName(keep), 2, keep, folders: true);
		}

		public static async UniTask EnsureCookieAsync(bool force, CancellationToken ct)
		{
			UserAccountManager account = CP.SingletonMonoBehaviour<UserAccountManager>.Instance;
			if (!force)
			{
				string cached = PlayerPrefs.GetString(PrefCookie, string.Empty);
				if (!string.IsNullOrEmpty(cached) && long.TryParse(PlayerPrefs.GetString(PrefCookieUtc, string.Empty), out long ticks)
					&& (DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc)).TotalHours < CookieTtlHours)
				{
					account.SignedCookieSignature = cached;
					return;
				}
			}
			using (var req = new UnityWebRequest(EnvironmentConfig.SIGNED_COOKIE_URL_BASE + "api/signature", UnityWebRequest.kHttpVerbPOST))
			{
				req.uploadHandler = new UploadHandlerRaw(Array.Empty<byte>());
				req.downloadHandler = new DownloadHandlerBuffer();
				req.SetRequestHeader("Accept", "application/octet-stream");
				req.SetRequestHeader("Content-Type", "application/octet-stream");
				req.SetRequestHeader("X-App-Version", EnvironmentConfig.ClientVersionAPI);
				req.SetRequestHeader("X-App-Hash", EnvironmentConfig.ClientAppHash);
				req.SetRequestHeader("X-OS", "android");
				req.SetRequestHeader("X-Platform", "Android");
				req.SetRequestHeader("User-Agent", "UnityPlayer/2022.3.62f2 (UnityWebRequest/1.0, libcurl/8.5.0-DEV)");
				req.timeout = 20;
				await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new Exception($"下载签名失败 {req.responseCode} {req.error}" + ReSekai.ReSekaiSource.OfficialHint(req.url, req.responseCode));
				}
				string setCookie = req.GetResponseHeader("Set-Cookie") ?? req.GetResponseHeader("set-cookie");
				if (string.IsNullOrEmpty(setCookie))
				{
					throw new Exception("下载签名没有返回 Cookie");
				}
				var pairs = setCookie.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim())
					.Where(s => s.StartsWith("CloudFront-", StringComparison.OrdinalIgnoreCase)).ToList();
				string cookie = pairs.Count > 0 ? string.Join("; ", pairs) : setCookie;
				account.SignedCookieSignature = cookie;
				PlayerPrefs.SetString(PrefCookie, cookie);
				PlayerPrefs.SetString(PrefCookieUtc, DateTime.UtcNow.Ticks.ToString());
				PlayerPrefs.Save();
			}
		}

		private static async UniTask FetchAppInfoAsync(string appVersion, string appHash, CancellationToken ct)
		{
			using (UnityWebRequest req = UnityWebRequest.Get(string.Format(EnvironmentConfig.VERSION_API_URL_BASE_FORMAT, appVersion, appHash)))
			{
				req.SetRequestHeader("Accept", "application/octet-stream");
				req.SetRequestHeader("X-App-Version", appVersion);
				req.SetRequestHeader("X-App-Hash", appHash);
				req.SetRequestHeader("X-OS", "android");
				req.SetRequestHeader("X-Platform", "Android");
				req.timeout = 20;
				await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new Exception($"应用信息获取失败 {req.responseCode} {req.error}" + ReSekai.ReSekaiSource.OfficialHint(req.url, req.responseCode));
				}
				byte[] plain = APIManager.CreateCrypt().DecryptBytes(req.downloadHandler.data);
				AppInfoResponse appInfo = CP.BinarySerializer.Deserialize<AppInfoResponse>(plain);
				if (appInfo == null || string.IsNullOrEmpty(appInfo.assetbundleHostHash))
				{
					throw new Exception("应用信息解析失败");
				}
				EnvironmentConfig.SetAppInfo(appInfo);
			}
		}

		private static void InitBundles(bool localOnly)
		{
			AssetBundleMetaManager meta = CP.SingletonMonoBehaviour<AssetBundleMetaManager>.Instance;
			meta.Initialize();
			meta.SetAssetBundleMeta();
			if (localOnly)
			{
				Bundles.InitializeForLocalCache();
			}
			else
			{
				Bundles.Initialize();
			}
		}

		/// <summary>The mirror's index as the manifest (the page has no bundle meta to set up).</summary>
		private static void InitMirror(global::Sekai.AssetBundleInfo index)
		{
			if (!ReSekai.ReSekaiWeb.Active)
			{
				AssetBundleMetaManager meta = CP.SingletonMonoBehaviour<AssetBundleMetaManager>.Instance;
				meta.Initialize();
				meta.SetAssetBundleMeta();
			}
			Bundles.InitializeWeb(index);
		}

		private static async UniTask RefreshManifestAsync(CancellationToken ct)
		{
			InitBundles(localOnly: false);
			bool finished = false, ok = false;
			string error = string.Empty;
			Bundles.DownloadResourceList(r =>
			{
				finished = true;
				ok = r != null && r.HttpStatus == CP.HttpResult.Status.Success;
				if (!ok)
				{
					error = r != null ? $"HTTP {r.StatusCode} ({r.HttpStatus})" : "没有结果";
				}
			});
			await UniTask.WaitUntil(() => finished, PlayerLoopTiming.Update, ct);
			if (!ok)
			{
				throw new Exception("资源清单下载失败：" + error);
			}
		}

		/// <summary>Names from the list that still have to be downloaded.</summary>
		public static List<string> GetMissingBundles(List<string> bundleNames)
		{
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			var wanted = bundleNames.Where(b => !string.IsNullOrEmpty(b)).Distinct().ToList();
			var unknown = wanted.Where(b => !abm.ExistsBundleFile(b)).ToList();
			if (unknown.Count > 0)
			{
				Debug.LogWarning($"[MVCdn] not in the manifest: {string.Join(", ", unknown)}");
			}
			// Dependencies count too: they are what the models actually load their materials from.
			var all = new HashSet<string>(wanted.Where(abm.ExistsBundleFile));
			foreach (string name in all.ToList())
			{
				foreach (string dependency in abm.GetDependencies(name) ?? Array.Empty<string>()) all.Add(dependency);
			}
			foreach (string name in all) abm.ForgetMissingBundle(name);
			return all.Where(b => abm.ExistsBundleFile(b) && abm.CheckNeedsDownload(b)).ToList();
		}

		public static async UniTask DownloadBundlesAsync(List<string> needed, Action<string, float> onProgress, CancellationToken ct)
		{
			if (needed.Count == 0) return;
			const int maxFailuresInARow = 6;
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			bool done = false;
			int failures = 0, lastCompleted = 0;
			string error = null;

			async UniTaskVoid HandleError(global::Sekai.AssetBundleManager.DownloadInfo info)
			{
				if (info.CompletedNumber > lastCompleted)
				{
					lastCompleted = info.CompletedNumber;
					failures = 0;
				}
				failures++;
				int code = info.HttpResult != null ? info.HttpResult.StatusCode : 0;
				error = code > 0 ? $"HTTP {code}" : info.ResultCode.ToString();
				if (ct.IsCancellationRequested || failures > maxFailuresInARow)
				{
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
					return;
				}
				try
				{
					onProgress?.Invoke($"{error}，第 {failures} 次重试…", info.AllProgress);
					if (code == 403 && !ReSekai.ReSekaiSource.Mirror)
					{
						await EnsureCookieAsync(true, ct);
						abm.RefreshSignedCookie();
					}
					await UniTask.Delay(Math.Min(8000, 500 * failures * failures), DelayType.Realtime, cancellationToken: ct);
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Retry;
				}
				catch (OperationCanceledException)
				{
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Retry;
				}
			}

			abm.StartBundleListDownload(
				needed,
				info =>
				{
					if (ct.IsCancellationRequested)
					{
						// Finishes the files in flight, so nothing half-written is left behind.
						info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
						onProgress?.Invoke("正在取消…", info.AllProgress);
						return;
					}
					double total = info.TotalFileSize / (1024.0 * 1024.0);
					onProgress?.Invoke($"下载 {info.CompletedNumber}/{info.FileNumber}（{total * info.AllProgress:F0}/{total:F0} MB）", Mathf.Clamp01(info.AllProgress));
				},
				info => done = true,
				info => HandleError(info).Forget(),
				parallelDLSize: 4);

			await UniTask.WaitUntil(() => done);
			ct.ThrowIfCancellationRequested();
			int left = needed.Count(abm.CheckNeedsDownload);
			if (left > 0)
			{
				throw new Exception($"还有 {left} 个文件没下载完（{error ?? "未知错误"}），再点一次会接着下");
			}
		}

		/// <summary>Files of the given bundles and their dependencies that are on disk.</summary>
		public static List<string> GetStoragePaths(List<string> bundleNames)
		{
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			var all = new HashSet<string>(bundleNames.Where(b => !string.IsNullOrEmpty(b) && abm.ExistsBundleFile(b)));
			foreach (string name in all.ToList())
			{
				foreach (string dependency in abm.GetDependencies(name) ?? Array.Empty<string>()) all.Add(dependency);
			}
			return all.Select(abm.GetDownloadedBundlePath).Where(p => p != null).Distinct().ToList();
		}

		public class HttpStatusException : Exception
		{
			public long Code { get; }

			public HttpStatusException(long code, string message) : base(message)
			{
				Code = code;
			}
		}

		public static async UniTask<byte[]> GetBytesAsync(string url, CancellationToken ct, int timeoutSec)
		{
			using (UnityWebRequest req = UnityWebRequest.Get(url))
			{
				req.timeout = timeoutSec;
				try
				{
					await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				}
				catch (UnityWebRequestException)
				{
				}
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new HttpStatusException(req.responseCode, $"{new Uri(url).Host} 返回 {req.responseCode} {req.error}" + ReSekai.ReSekaiSource.OfficialHint(url, req.responseCode));
				}
				return req.downloadHandler.data;
			}
		}
	}
}
