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
		public string[] ThumbnailUrls;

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
				BundleUrl = "https://lf3-mkcncdn-tos.dailygn.com/obj/sf-game-lf/gdl_app_5236/AssetBundle/{0}/Release/cn_online/",
				ThumbnailUrls = new[] { "https://storage.exmeaning.com/sekai-cn-assets/thumbnail/costume/", "https://storage.pjsk.moe/sekai-cn-assets/thumbnail/costume/" }
			}
		};

		private const string PrefOn = "SekaiMV.OtherServers";
		private const int VersionTimeout = 10, TableTimeout = 180, ManifestTimeout = 180, PictureTimeout = 30;
		private const float SlowTable = 6f, SlowPicture = 3f;

		private static readonly Dictionary<int, MVServer> costumes = new Dictionary<int, MVServer>();
		private static readonly Dictionary<string, string> urls = new Dictionary<string, string>(StringComparer.Ordinal);
		private static readonly Dictionary<string, MVServer> thumbnails = new Dictionary<string, MVServer>(StringComparer.Ordinal);
		private static TMP_FontAsset chineseFont;

		/// <summary>The settings' master switch.</summary>
		public static bool Enabled => PlayerPrefs.GetInt(PrefOn, 1) != 0;

		/// <summary>
		/// Off: the other regions' costumes go at once and nothing is asked of their servers; who wears one is in the default
		/// until it is on again, what is saved stays. On: they come back from the disk and are updated.
		/// </summary>
		public static void Switch(bool on, bool online)
		{
			PlayerPrefs.SetInt(PrefOn, on ? 1 : 0);
			PlayerPrefs.Save();
			if (on)
			{
				updated = true;
				if (online && !updating) UpdateAsync().Forget();
				return;
			}
			CP.SingletonMonoBehaviour<MasterDataManager>.Instance.RemoveServerCostumes(new HashSet<int>(costumes.Keys));
			Clear();
			MVWardrobe.Apply();
		}

		private static void Clear()
		{
			costumes.Clear();
			urls.Clear();
			thumbnails.Clear();
		}

		/// <summary>The regions whose costumes are there now.</summary>
		public static IEnumerable<MVServer> Loaded => All.Where(s => costumes.ContainsValue(s));

		/// <summary>The region a costume was taken from, null for Japan's.</summary>
		public static MVServer Of(int costume3dId) => costumes.TryGetValue(costume3dId, out MVServer server) ? server : null;

		/// <summary>The full address of another region's bundle (no signature needed), null for Japan's.</summary>
		public static string UrlOf(string bundleName) => bundleName != null && urls.TryGetValue(bundleName, out string url) ? url : null;

		/// <summary>The region a costume picture's name belongs to, null for Japan's.</summary>
		public static MVServer ThumbnailOf(string name) => name != null && thumbnails.TryGetValue(name, out MVServer server) ? server : null;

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
			if (!thumbnails.TryGetValue(name, out MVServer server)) return null;
			if (pictures.TryGetValue(name, out WeakReference<Texture2D> kept) && kept.TryGetTarget(out Texture2D have) && have != null) return have;
			string file = Path.Combine(Folder(server), "thumbnail", name + ".png");
			try
			{
				byte[] data = File.Exists(file) ? File.ReadAllBytes(file) : null;
				if (data == null)
				{
					await pictureGate.WaitAsync();
					try
					{
						data = await GetAnyAsync(server.ThumbnailUrls, name + ".png", SlowPicture, PictureTimeout, b => b.Length > 8 && b[0] == 0x89 && b[1] == 'P', CancellationToken.None);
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
			Clear();
			if (ReSekaiWeb.Active) return;
			if (!Enabled)
			{
				foreach (MVServer server in All) SweepOldBundles(server, new List<MVServerBundle>());
				return;
			}
			foreach (MVServer server in All) await MergeAsync(server, onStatus, () => true, ct);
			if (online && !updating) UpdateAsync().Forget();
		}

		/// <summary>Every frame of the start page while it is idle: adds what the update behind it brought.</summary>
		public static void Tick(Func<bool> stillIdle, Action onAdded)
		{
			if (!updated || !Enabled) return;
			updated = false;
			AddUpdatesAsync(stillIdle, onAdded).Forget();
		}

		private static async UniTaskVoid AddUpdatesAsync(Func<bool> stillIdle, Action onAdded)
		{
			bool added = false;
			foreach (MVServer server in All)
			{
				Merged result = await MergeAsync(server, null, stillIdle, CancellationToken.None);
				added |= result == Merged.Added;
				// The page was left meanwhile, and the game's screens may be going through the costumes: next time it is back.
				updated |= result == Merged.NotNow;
			}
			if (!added) return;
			MVWardrobe.Apply();   // a saved costume may have become wearable
			onAdded?.Invoke();
		}

		private static async UniTaskVoid UpdateAsync()
		{
			updating = true;
			bool any = false;
			foreach (MVServer server in All)
			{
				try
				{
					any |= await DownloadAsync(server, CancellationToken.None);
				}
				catch (Exception ex)
				{
					Debug.LogWarning($"[MVServers] {server.Key}: not updated: {ex.Message}");
				}
			}
			updating = false;
			updated |= any;
		}

		/// <summary>True when something new is on the disk.</summary>
		private static async UniTask<bool> DownloadAsync(MVServer server, CancellationToken ct)
		{
			string folder = Folder(server);
			Directory.CreateDirectory(folder);
			string stamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
			List<TableSet> sets = await FindTablesAsync(server, stamp, ct);
			(bool tables, bool bundles) = await UniTask.WhenAll(DownloadTablesAsync(server, sets, folder, ct), DownloadBundleListAsync(server, folder, sets[0].App, stamp, ct));
			return tables || bundles;
		}

		/// <summary>A version of the tables and the sources that have it, the quickest first.</summary>
		private sealed class TableSet
		{
			public string Data, App;
			public List<string> Sources;
		}

		/// <summary>
		/// The versions the sources have, the newest first. All are asked at once: the answer is tiny, and which of them works
		/// well differs from network to network.
		/// </summary>
		private static async UniTask<List<TableSet>> FindTablesAsync(MVServer server, string stamp, CancellationToken ct)
		{
			var answers = new List<(string source, string data, string app)>();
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
						if (!string.IsNullOrEmpty(data) && !string.IsNullOrEmpty(app)) answers.Add((source, data, app));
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
			List<TableSet> sets = answers.GroupBy(a => a.data).Select(g => new TableSet { Data = g.Key, App = g.First().app, Sources = g.Select(a => a.source).ToList() }).ToList();
			sets.Sort((a, b) => ReSekaiUpdate.Compare(b.Data, a.Data));
			return sets;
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

		private static async UniTask<bool> DownloadTablesAsync(MVServer server, List<TableSet> sets, string folder, CancellationToken ct)
		{
			string dataFile = Path.Combine(folder, "data.txt"), have = Read(dataFile), data = null;
			byte[][] got = null;
			foreach (TableSet set in sets)
			{
				// Newer only: the sources that answered may be the ones that are behind.
				if (have != null && ReSekaiUpdate.Compare(set.Data, have) <= 0) return false;
				try
				{
					got = await UniTask.WhenAll(MVServerCostumes.Tables.Select(t => GetAnyAsync(set.Sources, $"master/{t}.json", SlowTable, TableTimeout, b => IsTable(t, b), ct)));
					data = set.Data;
					break;
				}
				catch (Exception ex) when (!(ex is OperationCanceledException) && set != sets[sets.Count - 1])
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
						Put(MVServerCostumes.TableFile(folder, MVServerCostumes.Tables[i]), packed.ToArray());
					}
				}
				Put(dataFile, System.Text.Encoding.UTF8.GetBytes(data));
				return true;
			});
			Debug.Log($"[MVServers] {server.Key}: tables {data}");
			return true;
		}

		private static async UniTask<bool> DownloadBundleListAsync(MVServer server, string folder, string app, string stamp, CancellationToken ct)
		{
			(string assets, string build) = await FindBuildAsync(server, app, stamp, ct);
			string file = MVServerCostumes.BundleFile(folder), stampFile = file + ".txt";
			string current = $"{assets}.{build}";
			if (Read(stampFile) == current && File.Exists(file)) return false;
			string root = string.Format(server.BundleUrl, assets);
			byte[] encrypted = await ReSekaiSync.GetBytesAsync($"{root}{ReSekaiSourcePlatform.Os}{build}/AssetBundleInfoNew.json", ct, ManifestTimeout);
			CP.FastAESCrypt crypt = CP.SingletonMonoBehaviour<APIManager>.Instance.Crypt;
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

		private enum Merged
		{
			Nothing,
			Added,
			NotNow   // the caller's mayAdd said no at the end
		}

		/// <summary>Trouble with a region leaves Japan's data as it is.</summary>
		private static async UniTask<Merged> MergeAsync(MVServer server, Action<string> onStatus, Func<bool> mayAdd, CancellationToken ct)
		{
			try
			{
				return await MergeCoreAsync(server, onStatus, mayAdd, ct);
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				Debug.LogException(ex);
				DropFiles(server);
				return Merged.Nothing;
			}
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
		/// The game's font has no simplified Chinese (风, 园, 乐 come out as boxes): what no other font has is taken from the
		/// app's own Chinese one, drawn into its atlas when first needed.
		/// </summary>
		private static void AddChineseFont()
		{
			if (chineseFont != null) return;
			Font font = Resources.Load<Font>("resekai/ReSekaiCJK-Bold");
			chineseFont = font != null ? TMP_FontAsset.CreateFontAsset(font, 48, 5, GlyphRenderMode.SDFAA, 1024, 1024) : null;
			if (chineseFont == null)
			{
				Debug.LogWarning("[MVServers] no font for Chinese costume names");
				return;
			}
			chineseFont.name = "ReSekaiCJK-Bold SDF";
			// The line of the game's font, whose names would otherwise shrink to fit a higher one, and as heavy as it.
			TMP_FontAsset game = Resources.Load<TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Base");
			if (game != null)
			{
				FaceInfo line = chineseFont.faceInfo;
				float scale = (float)line.pointSize / game.faceInfo.pointSize;
				line.ascentLine = game.faceInfo.ascentLine * scale;
				line.descentLine = game.faceInfo.descentLine * scale;
				line.lineHeight = game.faceInfo.lineHeight * scale;
				chineseFont.faceInfo = line;
			}
			chineseFont.material.SetFloat(ShaderUtilities.ID_WeightNormal, 0.76f);
			chineseFont.hideFlags = chineseFont.material.hideFlags = HideFlags.DontUnloadUnusedAsset;
			TMP_Settings.fallbackFontAssets.Add(chineseFont);
		}

		private static async UniTask<Merged> MergeCoreAsync(MVServer server, Action<string> onStatus, Func<bool> mayAdd, CancellationToken ct)
		{
			string folder = Folder(server);
			string data = Read(Path.Combine(folder, "data.txt")), build = Read(MVServerCostumes.BundleFile(folder) + ".txt");
			if (data == null || build == null) return Merged.Nothing;
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			string key = string.Join("|", MVServerCostumes.Rules, data, build, EnvironmentConfig.VersionData.DataVersion);
			string file = Path.Combine(folder, "costumes" + ReSekaiSourcePlatform.CacheTag + ".bin");
			var watch = Stopwatch.StartNew();
			MVServerCostumes set = await WithFiles(() => MVServerCostumes.Load(file, key));
			bool made = set == null;
			if (made)
			{
				onStatus?.Invoke($"整理{server.Name}服装…");
				var bodies = master.GetMasterGameCharacterList().ToDictionary(c => c.id, c => c.breastSize == "none" ? c.figure : c.figure + "_" + c.breastSize);
				var costume3ds = master.GetMasterCostume3DMap();
				var models = master.GetMasterCostume3DModelMap();
				set = await WithFiles(() =>
				{
					MVServerCostumes result = MVServerCostumes.Build(folder, costume3ds, models, bodies);
					ReSekaiCache.WriteAllBytes(file, result.Save(key), replace: true);
					return result;
				});
			}
			ct.ThrowIfCancellationRequested();
			if (!Enabled) return Merged.Nothing;   // switched off meanwhile
			if (!mayAdd()) return Merged.NotNow;
			master.AddServerCostumes(set.Costumes, set.Models, set.DefaultHairs, set.NotAvailable);
			CP.SingletonMonoBehaviour<UserDataManager>.Instance.AddCostume3DStatuses(set.Costumes.Select(c => c.id));
			AssetBundleManager manager = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			foreach (MasterCostume3D c in set.Costumes) costumes[c.id] = server;
			foreach (MVServerBundle b in set.Bundles)
			{
				if (manager.AddServerBundle(b.Element)) urls[b.Element.bundleName] = b.Url;
			}
			foreach (MasterCostume3DModel m in set.Models) thumbnails[m.thumbnailAssetbundleName] = server;
			SweepOldBundles(server, set.Bundles);
			AddChineseFont();
			Debug.Log($"[MVServers] {server.Key} {data} / {build}: {set.Costumes.Length} costumes, {urls.Count} bundles "
				+ $"{(made ? "worked out" : "loaded")} in {watch.ElapsedMilliseconds} ms");
			return Merged.Added;
		}
	}
}
