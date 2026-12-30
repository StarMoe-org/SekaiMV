using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ReSekai
{
	/// <summary>
	/// The browser build (WebGL).
	/// - Bundles come from a mirror of the game's Android files that needs no signature and allows any origin
	///   (<see cref="DefaultBundleBase"/>); the bundle list with dependencies is a JSON index (<see cref="DefaultBundleIndex"/>).
	///   The page's query can point elsewhere: <c>?bundles=…&amp;bundleIndex=…</c>.
	/// - Downloaded bundles stay in memory for the session (<see cref="SessionFolder"/>); between visits the browser's HTTP
	///   cache keeps them, and the URL carries the bundle's hash, so a new version is a new URL.
	/// - Settings, the user's data and master data live under persistentDataPath, which the page keeps in IndexedDB.
	/// - Browsers give Unity no system fonts: the CJK font is an asset bundle in StreamingAssets (<see cref="UiFont"/>).
	/// - There are no threads: work that runs on the thread pool elsewhere runs on the main thread (<see cref="Run{T}"/>).
	/// </summary>
	public static class ReSekaiWeb
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		public static bool Active => true;
#else
		public static bool Active => false;
#endif

		public const string DefaultBundleBase = "https://storage-2.pjsk.moe/sekai-jp-assetbundle/android/";

		public const string DefaultBundleIndex = "https://storage-2.pjsk.moe/sekai-jp-assetbundle/index/android.json";

		/// <summary>A copy the site may keep next to the page, used when the mirror has none (or cannot be reached).</summary>
		public const string LocalBundleIndex = "index/android.json";

		/// <summary>Folder for files that only live as long as the page (Emscripten MEMFS, not IndexedDB).</summary>
		public const string SessionFolder = "/tmp/resekai";

		public const string FontBundle = "ReSekaiFonts/resekai-cjk";

		public const string FontAsset = "ReSekaiCJK-Regular";

		private static Dictionary<string, string> query;

		/// <summary>A parameter of the page's address (?name=value), or null.</summary>
		public static string Query(string name)
		{
			if (query == null)
			{
				query = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				string url = Application.absoluteURL ?? string.Empty;
				int start = url.IndexOf('?');
				if (start >= 0)
				{
					int hash = url.IndexOf('#', start);
					string q = hash >= 0 ? url.Substring(start + 1, hash - start - 1) : url.Substring(start + 1);
					foreach (string part in q.Split('&'))
					{
						if (part.Length == 0) continue;
						int eq = part.IndexOf('=');
						string key = Uri.UnescapeDataString((eq >= 0 ? part.Substring(0, eq) : part).Replace('+', ' '));
						query[key] = eq >= 0 ? Uri.UnescapeDataString(part.Substring(eq + 1).Replace('+', ' ')) : string.Empty;
					}
				}
			}
			return query.TryGetValue(name, out string value) ? value : null;
		}

		/// <summary>Where a mirror's bundles are (on the page from its query, else what <see cref="ReSekaiSource"/> says).</summary>
		public static string BundleBase
		{
			get
			{
				if (!Active) return ReSekaiSource.BundleBase;
				string url = Resolve(Query("bundles"));
				if (string.IsNullOrEmpty(url)) return DefaultBundleBase;
				return url.EndsWith("/") ? url : url + "/";
			}
		}

		public static string BundleIndex
		{
			get
			{
				string url = Resolve(Query("bundleIndex"));
				return string.IsNullOrEmpty(url) ? DefaultBundleIndex : url;
			}
		}

		/// <summary>The index at <paramref name="url"/>, with a ten-minute slot in the query (any cached copy is that fresh).</summary>
		internal static async UniTask<string> GetIndexText(string url, CancellationToken ct, Action<long, long> onProgress = null)
		{
			string slot = (DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 600).ToString();
			byte[] json = await ReSekaiSync.GetBytesAsync(url + (url.Contains("?") ? "&" : "?") + "t=" + slot, ct, 180, onProgress);
			return System.Text.Encoding.UTF8.GetString(json);
		}

		/// <summary>An address relative to the page (UnityWebRequest needs absolute ones).</summary>
		private static string Resolve(string url)
		{
			if (string.IsNullOrEmpty(url) || url.Contains("://")) return url;
			try
			{
				return new Uri(new Uri(Application.absoluteURL), url).ToString();
			}
			catch (UriFormatException)
			{
				return url;
			}
		}

		/// <summary>URL of one bundle version; the hash makes it a new address when the bundle changes.</summary>
		public static string BundleUrl(string bundleName, string hash)
		{
			return BundleBase + bundleName + (string.IsNullOrEmpty(hash) ? string.Empty : "?h=" + hash);
		}

		// ------------------------------------------------------------------ bundle index

		/// <summary>
		/// The index file: parallel arrays, dependencies as one flat list (bundle i owns deps[depOffsets[i]..depOffsets[i+1]]),
		/// so Unity's native JsonUtility can read it (much faster in the page than a managed JSON parser).
		/// </summary>
		[Serializable]
		private sealed class IndexFile
		{
			public string format;
			public int version;
			public string assetVersion;
			public string os;
			public string[] names;
			public string[] hashes;
			public long[] sizes;
			public int[] depOffsets;
			public int[] deps;
			// Newer indexes: the official manifest's crc, category and cache names ("" = derived from the bundle name).
			public long[] crcs;
			public string[] categoryNames;
			public int[] categories;
			public string[] cacheDirs;
			public string[] cacheFiles;
		}

		/// <summary>Entry <paramref name="i"/> of an optional column of the index; empty when the index has none.</summary>
		private static string IndexText(string[] column, int i, int count) => column != null && column.Length == count ? column[i] ?? string.Empty : string.Empty;

		/// <summary>
		/// Reads the mirror's bundle index into the game's manifest type. The index is fetched with a time slot in the
		/// query, so a browser or CDN copy is at most ten minutes old.
		/// </summary>
		public static async UniTask<global::Sekai.AssetBundleInfo> LoadBundleIndexAsync(CancellationToken ct)
		{
			string url = BundleIndex;
			string json;
			try
			{
				json = await GetIndexText(url, ct);
			}
			catch (Exception ex) when (!(ex is OperationCanceledException) && string.IsNullOrEmpty(Query("bundleIndex")))
			{
				// Without an explicit address, a copy next to the page will do.
				Debug.LogWarning($"[ReSekaiWeb] {ex.Message}; trying the page's own {LocalBundleIndex}");
				url = Resolve(LocalBundleIndex);
				json = await GetIndexText(url, ct);
			}
			return ParseBundleIndex(json, url);
		}

		/// <summary>The index text as the game's manifest type (<paramref name="source"/> only names it in the log).</summary>
		internal static global::Sekai.AssetBundleInfo ParseBundleIndex(string json, string source)
		{
			string url = source;
			var watch = System.Diagnostics.Stopwatch.StartNew();
			IndexFile index = JsonUtility.FromJson<IndexFile>(json);
			int count = index?.names?.Length ?? 0;
			if (count == 0 || index.hashes == null || index.hashes.Length != count || index.depOffsets == null
				|| index.depOffsets.Length != count + 1 || index.deps == null)
			{
				throw new Exception("资源清单格式不对");
			}
			var info = new global::Sekai.AssetBundleInfo { version = index.assetVersion };
			for (int i = 0; i < index.names.Length; i++)
			{
				string name = index.names[i];
				int slash = name.LastIndexOf('/');
				int first = index.depOffsets[i];
				string[] dependencies = new string[index.depOffsets[i + 1] - first];
				for (int d = 0; d < dependencies.Length; d++) dependencies[d] = index.names[index.deps[first + d]];
				string cacheDir = IndexText(index.cacheDirs, i, count);
				string cacheFile = IndexText(index.cacheFiles, i, count);
				if (!ReSekaiPaths.IsSafe(name) || !ReSekaiPaths.IsSafe(cacheDir) || !ReSekaiPaths.IsSafe(cacheFile) || !ReSekaiPaths.IsSafe(index.hashes[i])) throw new Exception("资源清单中的文件名不正确");
				int category = index.categories != null && index.categories.Length == count ? index.categories[i] : -1;
				info.bundles[name] = new global::Sekai.AssetBundleElement
				{
					bundleName = name,
					cacheDirectoryName = cacheDir.Length > 0 ? cacheDir : slash > 0 ? name.Substring(0, slash) : string.Empty,
					cacheFileName = cacheFile.Length > 0 ? cacheFile : slash >= 0 ? name.Substring(slash + 1) : name,
					hash = index.hashes[i],
					crc = index.crcs != null && index.crcs.Length == count ? (uint)index.crcs[i] : 0u,
					category = category >= 0 && index.categoryNames != null && category < index.categoryNames.Length ? index.categoryNames[category] : "OnDemand",
					fileSize = index.sizes != null && i < index.sizes.Length ? index.sizes[i] : 0L,
					dependencies = dependencies,
					isBuiltin = false,
					isRelocate = false
				};
			}
			Debug.Log($"[ReSekaiWeb] bundle index {index.assetVersion}: {info.bundles.Count} bundles from {url}, read in {watch.ElapsedMilliseconds} ms");
			return info;
		}

		// ------------------------------------------------------------------ main-thread stand-ins for the thread pool

		/// <summary>Thread pool elsewhere; on the page the work runs on the main thread after one frame.</summary>
		public static async UniTask<T> Run<T>(Func<T> work, CancellationToken ct = default)
		{
			if (!Active) return await UniTask.RunOnThreadPool(work, cancellationToken: ct);
			await UniTask.Yield(ct);
			return work();
		}

		public static async UniTask Run(Action work, CancellationToken ct = default)
		{
			if (!Active)
			{
				await UniTask.RunOnThreadPool(work, cancellationToken: ct);
				return;
			}
			await UniTask.Yield(ct);
			work();
		}

		/// <summary>GarbageCollector.GCMode, which WebGL cannot switch (it throws there, and the game sets it in Awake).</summary>
		public static void SetGCMode(UnityEngine.Scripting.GarbageCollector.Mode mode)
		{
			if (!Active) UnityEngine.Scripting.GarbageCollector.GCMode = mode;
		}

		/// <summary>Task.Run elsewhere; on the page the work runs right away and the task is already finished.</summary>
		public static System.Threading.Tasks.Task<T> Task<T>(Func<T> work)
		{
			if (!Active) return System.Threading.Tasks.Task.Run(work);
			try
			{
				return System.Threading.Tasks.Task.FromResult(work());
			}
			catch (Exception ex)
			{
				return System.Threading.Tasks.Task.FromException<T>(ex);
			}
		}

		// ------------------------------------------------------------------ font

		private static Font uiFont;
		private static bool fontRequested;

		/// <summary>The CJK font once it is loaded; null before (and always outside the page).</summary>
		public static Font UiFont => uiFont;

		public static bool FontPending => Active && uiFont == null && fontRequested && !fontFailed;

		private static bool fontFailed;

		/// <summary>Raised once the font is there, so the GUI can build its styles again.</summary>
		public static event Action FontLoaded;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Init()
		{
			if (!Active) return;
			Directory.CreateDirectory(SessionFolder);
			var go = new GameObject("ReSekaiWeb") { hideFlags = HideFlags.HideAndDontSave };
			UnityEngine.Object.DontDestroyOnLoad(go);
			Host host = go.AddComponent<Host>();
			host.StartCoroutine(LoadFont());
			// ?memlog=<seconds>: where the page's memory goes (the heap never shrinks, and past 2 GB WebGL drawing breaks).
			if (float.TryParse(Query("memlog"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float every) && every > 0)
			{
				host.StartCoroutine(LogMemory(every));
			}
		}

		private static IEnumerator LogMemory(float seconds)
		{
			var wait = new WaitForSecondsRealtime(seconds);
			while (true)
			{
				yield return wait;
				Debug.Log($"[ReSekaiWeb] memory: Unity {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 20} MB"
					+ $" (reserved {UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() >> 20} MB),"
					+ $" managed {UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() >> 20}/{UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong() >> 20} MB");
			}
		}

		private static IEnumerator LoadFont()
		{
			fontRequested = true;
			string url = Application.streamingAssetsPath + "/" + FontBundle;
			using (UnityWebRequest req = UnityWebRequestAssetBundle.GetAssetBundle(url))
			{
				yield return req.SendWebRequest();
				if (req.result != UnityWebRequest.Result.Success)
				{
					fontFailed = true;
					Debug.LogError($"[ReSekaiWeb] font bundle: {req.responseCode} {req.error} ({url})");
					yield break;
				}
				AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(req);
				AssetBundleRequest load = bundle != null ? bundle.LoadAssetAsync<Font>(FontAsset) : null;
				if (load != null) yield return load;
				uiFont = load?.asset as Font;
				if (uiFont == null)
				{
					fontFailed = true;
					Debug.LogError("[ReSekaiWeb] font bundle has no " + FontAsset);
					yield break;
				}
				Debug.Log("[ReSekaiWeb] font ready");
				FontLoaded?.Invoke();
			}
		}

		private sealed class Host : MonoBehaviour
		{
		}

		// ------------------------------------------------------------------ files in and out of the page

#if UNITY_WEBGL && !UNITY_EDITOR
		[DllImport("__Internal")] private static extern void ReSekaiWeb_Download(string name, string mime, byte[] data, int length);
		[DllImport("__Internal")] private static extern void ReSekaiWeb_Pick(string accept);
		[DllImport("__Internal")] private static extern int ReSekaiWeb_PickState();
		[DllImport("__Internal")] private static extern string ReSekaiWeb_PickName();
		[DllImport("__Internal")] private static extern void ReSekaiWeb_PickTake(byte[] destination);
		[DllImport("__Internal")] private static extern void ReSekaiWeb_SyncFs();
		[DllImport("__Internal")] private static extern void ReSekaiWeb_SyncAndReload();
#else
		private static void ReSekaiWeb_Download(string name, string mime, byte[] data, int length) => throw new PlatformNotSupportedException();
		private static void ReSekaiWeb_Pick(string accept) => throw new PlatformNotSupportedException();
		private static int ReSekaiWeb_PickState() => 0;
		private static string ReSekaiWeb_PickName() => string.Empty;
		private static void ReSekaiWeb_PickTake(byte[] destination) { }
		private static void ReSekaiWeb_SyncFs() { }
		private static void ReSekaiWeb_SyncAndReload() { }
#endif

		/// <summary>Hands a file to the browser as a download.</summary>
		public static void Download(string fileName, byte[] data, string mime)
		{
			ReSekaiWeb_Download(fileName, string.IsNullOrEmpty(mime) ? "application/octet-stream" : mime, data, data.Length);
		}

		/// <summary>Opens the browser's file chooser (call it from a click). <see cref="TakePicked"/> brings the answer.</summary>
		public static void Pick(string accept)
		{
			ReSekaiWeb_Pick(accept ?? string.Empty);
		}

		/// <summary>The chooser's answer once: null while it is open, (null, null) when cancelled, else name and bytes.</summary>
		public static (string name, byte[] data)? TakePicked()
		{
			int state = ReSekaiWeb_PickState();
			if (state < 0) return null;
			if (state == 0) return (null, null);
			string name = ReSekaiWeb_PickName();
			var data = new byte[state - 1];
			ReSekaiWeb_PickTake(data);
			return (name, data);
		}

		/// <summary>Writes persistentDataPath to IndexedDB now (the page also does it after writes by itself).</summary>
		public static void SyncFiles()
		{
			if (Active) ReSekaiWeb_SyncFs();
		}

		/// <summary>
		/// Saves the files to IndexedDB, then loads the page again: the only way to give back heap that a one-off job
		/// took (the wasm heap never shrinks).
		/// </summary>
		public static void ReloadPage()
		{
			if (Active) ReSekaiWeb_SyncAndReload();
		}
	}
}
