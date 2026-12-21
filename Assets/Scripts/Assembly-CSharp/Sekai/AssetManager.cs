using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai
{
	public class AssetManager : global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>
	{
		public enum BundleElementLoadStatus
		{
			Ready,
			Downloading,
			Downloded,
			AssetLoading,
			AssetLoaded,
			ResourceLoading,
			ResourceLoaded,
			Abort,
			Success,
			Error
		}

		public enum QueuePriority
		{
			Last,
			First
		}

		public enum BundleElementLoadMode
		{
			AllLoad,
			OnlyDownload
		}

		public class BundleElementLoadDevice
		{
			public BundleElement CurrentLoadElement { get; set; }

			public global::System.Collections.Generic.List<global::Sekai.AssetManager.BundleElement> LoadQueue { get; set; }

			public global::System.Collections.IEnumerator LoadCoroutune { get; set; }

			public BundleElementLoadDevice()
			{
				CurrentLoadElement = null;
				LoadQueue = new global::System.Collections.Generic.List<global::Sekai.AssetManager.BundleElement>();
				LoadCoroutune = null;
			}
		}

		public class BundleElement
		{
			public string BundleName { get; set; }

			public string FileName { get; set; }

			public UnityEngine.Object LoadedResource { get; set; }

			public bool DoCache { get; set; }

			public bool ShowDLIndicator { get; set; }

			public BundleElementLoadStatus LoadStatus { get; set; }

			public BundleElementLoadMode Mode { get; set; }

			public global::System.Action<global::Sekai.AssetManager.BundleElement> OnLoadFinished { get; set; }

			public BundleElement(BundleElementLoadMode mode, string bundleName, string fileName, bool doCache, bool showDLIndicator, global::System.Action<global::Sekai.AssetManager.BundleElement> onLoadFinished)
			{
				Mode = mode;
				BundleName = bundleName;
				FileName = fileName;
				OnLoadFinished = onLoadFinished;
				DoCache = doCache;
				ShowDLIndicator = showDLIndicator;
				LoadStatus = BundleElementLoadStatus.Ready;
			}

			public T GetLoadedResource<T>() where T : UnityEngine.Object
			{
				UnityEngine.Object obj = LoadedResource;
				T val;
				if (obj is not null)
				{
					val = obj as T;
					if (val is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val = null;
				}
				return val;
			}

			public void UnloadBundle(bool unloadLoadedAssetBundle)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(BundleName, unloadLoadedAssetBundle);
			}
		}

		private const int DOWNLOAD_RETRY_MAX = 3;

		private const int PARALLEL_LOAD_BUFFER_SIZE = 4;

		private static global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject> cachedGameObjectMap;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader> loadAssets;

		private BundleElement currentDownloadElement;

		private global::System.Collections.Generic.List<global::Sekai.AssetManager.BundleElement> downloadQueue;

		private BundleElementLoadDevice[] loadDecices;

		private int loadDeviceIndex;

		private int loadDeviceMax;

		private global::System.Collections.IEnumerator downloadCoroutune;

		private global::System.Collections.Generic.List<string> downloadBundleNames;

		private int retryCount;

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetManager.BundleElement>> cacheMap;

		private ScreenLayerNetworkIndicator indicator;

		private global::System.Collections.Generic.Dictionary<string, int> referenceCountTable = new global::System.Collections.Generic.Dictionary<string, int>(global::System.Collections.Generic.EqualityComparer<string>.Default);

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<bool>> callDisposseHistoryTable = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<bool>>();

		private readonly global::System.Collections.Generic.HashSet<string> _loadedAtlasAssetBundleNames = new global::System.Collections.Generic.HashSet<string>();

		private readonly global::System.Collections.Generic.HashSet<string> _protectedAssetBundleNames = new global::System.Collections.Generic.HashSet<string>();

		public int BundleElementAllLoadingCount
		{
			get
			{
				BundleElementLoadDevice[] array = loadDecices;
				long num = 0L;
				int num2 = 0;
				int count;
				while (true)
				{
					count = array[(nint)num].LoadQueue.Count;
					if (num + 1L == 4L)
					{
						break;
					}
					num++;
					num2 = count + num2;
				}
				return downloadQueue.Count + (count + num2);
			}
		}

		public int BundleElementLoadingCount
		{
			get
			{
				BundleElementLoadDevice[] array = loadDecices;
				long num = 0L;
				int num2 = 0;
				int count;
				while (true)
				{
					count = array[(nint)num].LoadQueue.Count;
					if (num + 1L == 4L)
					{
						break;
					}
					num++;
					num2 = count + num2;
				}
				return count + num2;
			}
		}

		public int BundleElementDownloadingCount => downloadQueue.Count;

		public int BundleElementParallelLoadSize
		{
			get
			{
				return loadDeviceMax;
			}
			set
			{
				loadDeviceMax = ((((value >= 4) ? 4 : value) <= 1) ? 1 : ((value >= 4) ? 4 : value));
			}
		}

		public bool IsDownloading => downloadCoroutune != null;

		public bool IsResourceLoading
		{
			get
			{
				BundleElementLoadDevice[] array = loadDecices;
				long num = 0L;
				bool result = true;
				while (array[(nint)num].LoadCoroutune == null)
				{
					if (num + 1L == 4L)
					{
						return (ulong)num < 3uL;
					}
					long num2 = num + 1L;
					result = (ulong)num < 3uL;
					num = num2;
				}
				return result;
			}
		}

		public bool IsActive
		{
			get
			{
				if (BundleElementAllLoadingCount <= 0)
				{
					if (downloadCoroutune != null)
					{
						return true;
					}
					return IsResourceLoading;
				}
				return true;
			}
		}

		public AssetLoader this[string assetName]
		{
			get
			{
				if (loadAssets.ContainsKey(assetName))
				{
					return loadAssets[assetName];
				}
				return null;
			}
		}

		public AssetLoader LoadAssets(string assetName)
		{
			if (loadAssets.ContainsKey(assetName))
			{
				return loadAssets[assetName];
			}
			return null;
		}

		public override void OnInitialize()
		{
			loadAssets = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader>();
			cachedGameObjectMap = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject>();
			downloadQueue = new global::System.Collections.Generic.List<global::Sekai.AssetManager.BundleElement>();
			currentDownloadElement = null;
			loadDecices = new BundleElementLoadDevice[4];
			BundleElementLoadDevice[] array = loadDecices;
			for (long num = 0L; num < array.Length; num++)
			{
				BundleElementLoadDevice bundleElementLoadDevice = new BundleElementLoadDevice();
				if (bundleElementLoadDevice != null)
				{
					object obj = bundleElementLoadDevice;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num] = bundleElementLoadDevice;
				array = loadDecices;
			}
			loadDeviceIndex = 0;
			loadDeviceMax = 4;
			downloadCoroutune = null;
			global::System.Collections.Generic.List<string> list = (downloadBundleNames = new global::System.Collections.Generic.List<string>());
			global::System.Collections.Generic.List<string> list2 = downloadBundleNames;
			list.Add(string.Empty);
			retryCount = 0;
			cacheMap = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetManager.BundleElement>>();
			indicator = null;
		}

		private readonly global::System.Collections.Generic.Dictionary<string, (AssetBundleLoader loader, global::System.Collections.Generic.List<global::System.Action<global::Sekai.AssetBundleLoader>> waiting)> loadingBundles = new global::System.Collections.Generic.Dictionary<string, (AssetBundleLoader loader, global::System.Collections.Generic.List<global::System.Action<global::Sekai.AssetBundleLoader>> waiting)>();

		public AssetBundleLoader LoadAssetBundleAsync(string bundleName, global::System.Action<global::Sekai.AssetBundleLoader> onFinish, uint readBufferSize = 65536u)
		{
			SafeIncrementReferenceCountOf(bundleName);
			AssetBundleLoader assetBundleLoader2;
			if (loadAssets.ContainsKey(bundleName))
			{
				AssetLoader assetLoader = loadAssets[bundleName];
				if (assetLoader != null)
				{
					bool flag = assetLoader is AssetBundleLoader;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					AssetBundleLoader assetBundleLoader = assetLoader as AssetBundleLoader;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				assetBundleLoader2 = assetLoader as AssetBundleLoader;
				onFinish?.Invoke(assetBundleLoader2);
			}
			else
			{
				AssetBundleLoader loader;
				try
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(bundleName))
					{
						CheckCircularReferenceAssetBundleDependencies(bundleName);
						string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(bundleName);
						if (dependencies.Length >= 1)
						{
							long num = 0L;
							while (true)
							{
								AssetBundleLoader assetBundleLoader3 = LoadAssetBundle(dependencies[(nint)num]);
								if (num + 1L >= dependencies.Length)
								{
									break;
								}
								num++;
							}
						}
					}
					if (loadingBundles.TryGetValue(bundleName, out (AssetBundleLoader loader, global::System.Collections.Generic.List<global::System.Action<global::Sekai.AssetBundleLoader>> waiting) pending))
					{
						// SekaiCP: a first load can now span frames (download on demand, desktop texture conversion).
						// Share it, as later requests share the finished one through loadAssets; loading the same
						// bundle twice fails, and that failure path deletes the downloaded file.
						if (onFinish != null)
						{
							pending.waiting.Add(onFinish);
						}
						return pending.loader;
					}
					loader = CreateLoader(null);
					global::System.Collections.Generic.List<global::System.Action<global::Sekai.AssetBundleLoader>> waiters = new global::System.Collections.Generic.List<global::System.Action<global::Sekai.AssetBundleLoader>>();
					loadingBundles[bundleName] = (loader, waiters);
					loader.LoadAssetBundleAsync(bundleName, this, (AssetBundleLoader ret) =>
					{
						loadingBundles.Remove(bundleName);
						if (ret.AssetBundleLoadState == AssetLoader.LoadState.Done)
						{
							loadAssets.Add(key: bundleName, value: loader);
						}
						onFinish?.Invoke(ret);
						foreach (global::System.Action<global::Sekai.AssetBundleLoader> waiter in waiters)
						{
							waiter(ret);
						}
					}, readBufferSize);
				}
				catch (global::System.Exception exception)
				{
					loadingBundles.Remove(bundleName);
					global::CP.LogUtility.LogException(exception);
					assetBundleLoader2 = null;
					return assetBundleLoader2;
				}
				assetBundleLoader2 = loader;
			}
			return assetBundleLoader2;
		}

		public AssetBundleLoader LoadAssetBundle(string bundleName, bool loadDependencies = true)
		{
			SafeIncrementReferenceCountOf(bundleName);
			AssetBundleLoader assetBundleLoader;
			if (loadAssets.ContainsKey(bundleName))
			{
				AssetLoader assetLoader = loadAssets[bundleName];
				if (assetLoader == null)
				{
					assetBundleLoader = null;
				}
				else
				{
					bool flag = assetLoader is AssetBundleLoader;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					assetBundleLoader = assetLoader as AssetBundleLoader;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
			}
			else
			{
				try
				{
					if (loadDependencies && global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(bundleName))
					{
						CheckCircularReferenceAssetBundleDependencies(bundleName);
						string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(bundleName);
						if (dependencies.Length >= 1)
						{
							long num = 0L;
							while (true)
							{
								AssetBundleLoader assetBundleLoader2 = LoadAssetBundle(dependencies[(nint)num]);
								if (num + 1L >= dependencies.Length)
								{
									break;
								}
								num++;
							}
						}
					}
					assetBundleLoader = CreateLoader(null);
					assetBundleLoader.LoadAssetBundle(bundleName);
					if (assetBundleLoader.AssetBundleLoadState == AssetLoader.LoadState.Done)
					{
						loadAssets.Add(bundleName, assetBundleLoader);
					}
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					assetBundleLoader = null;
				}
			}
			return assetBundleLoader;
		}

		public T LoadAssetBundle<T>(string bundleName, string fileName) where T : UnityEngine.Object
		{
			SafeIncrementReferenceCountOf(bundleName);
			if (loadAssets.ContainsKey(bundleName))
			{
				AssetLoader assetLoader = loadAssets[bundleName];
				if (assetLoader != null && assetLoader is AssetBundleLoader)
				{
					return (assetLoader as AssetBundleLoader).LoadResource<T>(fileName);
				}
			}
			T result;
			try
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(bundleName))
				{
					CheckCircularReferenceAssetBundleDependencies(bundleName);
					string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(bundleName);
					if (dependencies.Length >= 1)
					{
						long num = 0L;
						while (true)
						{
							AssetBundleLoader assetBundleLoader = LoadAssetBundle(dependencies[(nint)num]);
							if (num + 1L >= dependencies.Length)
							{
								break;
							}
							num++;
						}
					}
				}
				AssetBundleLoader assetBundleLoader2 = CreateLoader(bundleName);
				result = assetBundleLoader2.LoadAssetBundle<T>(bundleName, fileName);
				if (assetBundleLoader2.AssetBundleLoadState == AssetLoader.LoadState.Done)
				{
					loadAssets.Add(bundleName, assetBundleLoader2);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result = null;
			}
			return result;
		}

		[global::System.ObsoleteAttribute]
		public global::System.Collections.IEnumerator LoadAssetBundleAsync<T>(string bundleName, string fileName, global::System.Action<T> onFinish) where T : UnityEngine.Object
		{
			SafeIncrementReferenceCountOf(bundleName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(bundleName))
			{
				string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(bundleName);
				if (dependencies.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						LoadAssetBundle(dependencies[(nint)num]);
						if (num + 1L >= dependencies.Length)
						{
							break;
						}
						num++;
					}
				}
			}
			AssetBundleLoader loader;
			if (loadAssets.ContainsKey(bundleName))
			{
				AssetLoader assetLoader = loadAssets[bundleName];
				if (assetLoader != null)
				{
					if (!(assetLoader is AssetBundleLoader))
					{
						throw new global::System.InvalidCastException();
					}
					loader = assetLoader as AssetBundleLoader;
				}
				else
				{
					loader = null;
				}
			}
			else if (loadingBundles.TryGetValue(bundleName, out (AssetBundleLoader loader, global::System.Collections.Generic.List<global::System.Action<global::Sekai.AssetBundleLoader>> waiting) pending))
			{
				// SekaiCP: already loading through LoadAssetBundleAsync, which adds it to loadAssets when done.
				loader = pending.loader;
			}
			else
			{
				loader = CreateLoader(bundleName);
				loadAssets.Add(bundleName, loader);
				loader.LoadAssetBundleAsync(bundleName, this, null);
			}
			yield return StartCoroutine(loader.WaitForLoadedAssetBundle());
			AssetBundleLoader assetBundleLoader = loader;
			if (assetBundleLoader.AssetBundleLoadState == AssetLoader.LoadState.Done)
			{
				assetBundleLoader.LoadResourceAsync<T>(fileName, this, null);
				yield return StartCoroutine(loader.WaitForLoadedResource());
				if (loader.ResourceLoadState == AssetLoader.LoadState.Done)
				{
					onFinish?.Invoke(loader.GetAsyncLoadedResource<T>());
				}
			}
		}

		public T LoadResource<T>(string resourceName) where T : UnityEngine.Object
		{
			if (loadAssets.ContainsKey(resourceName))
			{
				UnityEngine.Object resource = ((ResourceLoader)loadAssets[resourceName]).Resource;
				T val;
				if (resource is not null)
				{
					val = resource as T;
					if (val is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val = null;
				}
				return val;
			}
			ResourceLoader resourceLoader = new ResourceLoader();
			loadAssets.Add(resourceName, resourceLoader);
			return resourceLoader.LoadResource<T>(resourceName);
		}

		public ResourceLoader LoadResourceAsync<T>(string resourceName, global::System.Action<T> onFinish) where T : UnityEngine.Object
		{
			ResourceLoader resourceLoader;
			if (loadAssets.ContainsKey(resourceName))
			{
				UnityEngine.Object resource = ((ResourceLoader)loadAssets[resourceName]).Resource;
				T val;
				if (resource is not null)
				{
					val = resource as T;
					if (val is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val = null;
				}
				global::CP.SystemUtility.SafeCallback(onFinish, val);
				AssetLoader assetLoader = loadAssets[resourceName];
				if (assetLoader == null)
				{
					resourceLoader = null;
				}
				else
				{
					bool flag = assetLoader is ResourceLoader;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					resourceLoader = assetLoader as ResourceLoader;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
			}
			else
			{
				resourceLoader = new ResourceLoader();
				loadAssets.Add(resourceName, resourceLoader);
				int num = resourceLoader.LoadResourceAsync(resourceName, this, onFinish);
			}
			return resourceLoader;
		}

		public bool Exists(string assetName)
		{
			return loadAssets.ContainsKey(assetName);
		}

		public int GetAssetBundleReferenceCount(string assetBundle)
		{
			int value;
			return referenceCountTable.TryGetValue(assetBundle, out value) ? value : 0;
		}

		public void DisposeWaitOfFrame(string assetName, bool unloadLoadedAssets = false)
		{
			global::CP.SystemUtility.DelayInboke(1, () =>
			{
				Dispose(assetName, unloadLoadedAssets);
			});
		}

		public void DisposeWaitOfFrame(AssetBundleLoader loader, bool unloadLoadedAssets = false)
		{
			global::CP.SystemUtility.DelayInboke(1, () =>
			{
				AssetManager assetManager = this;
				if (assetManager is null)
				{
					throw new global::System.NullReferenceException();
				}
				AssetBundleLoader assetBundleLoader = loader;
				if (assetBundleLoader != null)
				{
					assetManager.Dispose(assetBundleLoader.AssetName, unloadLoadedAssets);
				}
			});
		}

		public void Dispose(string assetName, bool unloadLoadedAssets = true)
		{
			if (assetName.IsNullOrEmpty() || IsProtectedAssetBundle(assetName))
			{
				return;
			}
			bool flag = SafeDecrementReferenceCountOf(assetName);
			bool flag2 = loadAssets.ContainsKey(assetName);
			if (!flag || !flag2)
			{
				return;
			}
			AssetLoader assetLoader = loadAssets[assetName];
			bool unloadLoadedAssets2;
			if (!_loadedAtlasAssetBundleNames.Contains(assetName))
			{
				unloadLoadedAssets2 = unloadLoadedAssets;
			}
			else
			{
				bool flag3 = _loadedAtlasAssetBundleNames.Remove(assetName);
				unloadLoadedAssets2 = false;
			}
			assetLoader.UnloadImmediate(unloadLoadedAssets2);
			bool flag4 = loadAssets.Remove(assetName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(assetName))
			{
				CheckCircularReferenceAssetBundleDependencies(assetName);
				string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(assetName);
				if (dependencies.Length < 1)
				{
					ClearBundleElementCache(assetName);
					return;
				}
				long num = 0L;
				while (true)
				{
					DisposeImmediate(dependencies[(nint)num], unloadLoadedAssets2);
					if (num + 1L >= dependencies.Length)
					{
						break;
					}
					num++;
				}
				ClearBundleElementCache(assetName);
			}
			else
			{
				ClearBundleElementCache(assetName);
			}
		}

		public void Dispose(AssetLoader al, bool unloadLoadedAssets = true)
		{
			if (al != null)
			{
				Dispose(al.AssetName, unloadLoadedAssets);
			}
		}

		public void AddProtectedAssetBundle(string assetName)
		{
			_protectedAssetBundleNames.Add(assetName);
		}

		public void RemoveProtectedAssetBundle(string assetName)
		{
			_protectedAssetBundleNames.Remove(assetName);
		}

		public bool IsProtectedAssetBundle(string assetName)
		{
			return _protectedAssetBundleNames.Contains(assetName);
		}

		public void DisposeImmediate(string assetName, bool unloadLoadedAssets = false)
		{
			if (IsProtectedAssetBundle(assetName))
			{
				return;
			}
			bool flag = SafeDecrementReferenceCountOf(assetName);
			bool flag2 = loadAssets.ContainsKey(assetName);
			if (!flag || !flag2)
			{
				return;
			}
			AssetLoader assetLoader = loadAssets[assetName];
			bool unloadLoadedAssets2;
			if (!_loadedAtlasAssetBundleNames.Contains(assetName))
			{
				unloadLoadedAssets2 = unloadLoadedAssets;
			}
			else
			{
				bool flag3 = _loadedAtlasAssetBundleNames.Remove(assetName);
				unloadLoadedAssets2 = false;
			}
			assetLoader.UnloadImmediate(unloadLoadedAssets2);
			bool flag4 = loadAssets.Remove(assetName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(assetName))
			{
				CheckCircularReferenceAssetBundleDependencies(assetName);
				string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(assetName);
				if (dependencies.Length < 1)
				{
					ClearBundleElementCache(assetName);
					return;
				}
				long num = 0L;
				while (true)
				{
					DisposeImmediate(dependencies[(nint)num], unloadLoadedAssets2);
					if (num + 1L >= dependencies.Length)
					{
						break;
					}
					num++;
				}
				ClearBundleElementCache(assetName);
			}
			else
			{
				ClearBundleElementCache(assetName);
			}
		}

		public void DisposeAll()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (string key in loadAssets.Keys)
			{
				list.Add(key);
			}
			foreach (string item in list)
			{
				DisposeImmediate(item);
			}
			_loadedAtlasAssetBundleNames.Clear();
		}

		public void ForceDispose(string assetName, bool unloadLoadedAssets = false)
		{
			SafeClearReferenceCountOf(assetName);
			if (!loadAssets.ContainsKey(assetName))
			{
				return;
			}
			AssetLoader assetLoader = loadAssets[assetName];
			bool unloadLoadedAssets2;
			if (!_loadedAtlasAssetBundleNames.Contains(assetName))
			{
				unloadLoadedAssets2 = unloadLoadedAssets;
			}
			else
			{
				bool flag = _loadedAtlasAssetBundleNames.Remove(assetName);
				unloadLoadedAssets2 = false;
			}
			assetLoader.UnloadImmediate(unloadLoadedAssets2);
			bool flag2 = loadAssets.Remove(assetName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(assetName))
			{
				CheckCircularReferenceAssetBundleDependencies(assetName);
				string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(assetName);
				if (dependencies.Length < 1)
				{
					ClearBundleElementCache(assetName);
					return;
				}
				long num = 0L;
				while (true)
				{
					ForceDispose(dependencies[(nint)num], unloadLoadedAssets2);
					if (num + 1L >= dependencies.Length)
					{
						break;
					}
					num++;
				}
				ClearBundleElementCache(assetName);
			}
			else
			{
				ClearBundleElementCache(assetName);
			}
		}

		public void ForceDisposeImmediate(string assetName, bool unloadLoadedAssets = false)
		{
			SafeClearReferenceCountOf(assetName);
			if (!loadAssets.ContainsKey(assetName))
			{
				return;
			}
			AssetLoader assetLoader = loadAssets[assetName];
			bool unloadLoadedAssets2;
			if (!_loadedAtlasAssetBundleNames.Contains(assetName))
			{
				unloadLoadedAssets2 = unloadLoadedAssets;
			}
			else
			{
				bool flag = _loadedAtlasAssetBundleNames.Remove(assetName);
				unloadLoadedAssets2 = false;
			}
			assetLoader.UnloadImmediate(unloadLoadedAssets2);
			bool flag2 = loadAssets.Remove(assetName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(assetName))
			{
				CheckCircularReferenceAssetBundleDependencies(assetName);
				string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(assetName);
				if (dependencies.Length < 1)
				{
					ClearBundleElementCache(assetName);
					return;
				}
				long num = 0L;
				while (true)
				{
					ForceDisposeImmediate(dependencies[(nint)num], unloadLoadedAssets2);
					if (num + 1L >= dependencies.Length)
					{
						break;
					}
					num++;
				}
				ClearBundleElementCache(assetName);
			}
			else
			{
				ClearBundleElementCache(assetName);
			}
		}

		public void ForceDisposeMysekaiAll(string[] ignoreAsserBundleNames = null)
		{
			LruAssetCache.InitializeAll();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (string key in loadAssets.Keys)
			{
				if (key.Contains("mysekai", global::System.StringComparison.OrdinalIgnoreCase) && (ignoreAsserBundleNames == null || !ignoreAsserBundleNames.Contains(key)))
				{
					list.Add(key);
				}
			}
			foreach (string item in list)
			{
				ForceDisposeImmediate(item, unloadLoadedAssets: true);
			}
			_loadedAtlasAssetBundleNames.Clear();
		}

		public void ForceDisposeAll(string[] ignoreAsserBundleNames = null)
		{
			LruAssetCache.InitializeAll();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (string key in loadAssets.Keys)
			{
				if (ignoreAsserBundleNames == null || !ignoreAsserBundleNames.Contains(key))
				{
					list.Add(key);
				}
			}
			foreach (string item in list)
			{
				ForceDisposeImmediate(item, unloadLoadedAssets: true);
			}
			_loadedAtlasAssetBundleNames.Clear();
		}

		public void OnDestroyUnload(string assetName)
		{
			if (referenceCountTable.ContainsKey(assetName))
			{
				bool flag = referenceCountTable.Remove(assetName);
			}
			if (!loadAssets.ContainsKey(assetName))
			{
				return;
			}
			loadAssets[assetName].OnDestroyUnload();
			bool flag2 = loadAssets.Remove(assetName);
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.ExistsInstance || !global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(assetName))
			{
				return;
			}
			CheckCircularReferenceAssetBundleDependencies(assetName);
			string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(assetName);
			if (dependencies.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				OnDestroyUnload(dependencies[(nint)num]);
				if (num + 1L >= dependencies.Length)
				{
					break;
				}
				num++;
			}
		}

		public new void OnDestroy()
		{
			if (loadAssets == null)
			{
				return;
			}
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (string key in loadAssets.Keys)
			{
				list.Add(key);
			}
			foreach (string item in list)
			{
				OnDestroyUnload(item);
			}
		}

		public void OnApplicationQuit()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (string key in loadAssets.Keys)
			{
				list.Add(key);
			}
			foreach (string item in list)
			{
				OnDestroyUnload(item);
			}
		}

		private void SafeIncrementReferenceCountOf(string assetName)
		{
			if (!referenceCountTable.ContainsKey(assetName))
			{
				referenceCountTable.Add(assetName, 0);
			}
			global::System.Collections.Generic.Dictionary<string, int> dictionary = referenceCountTable;
			dictionary[assetName] += 1;
		}

		private bool SafeDecrementReferenceCountOf(string assetName)
		{
			if (!referenceCountTable.ContainsKey(assetName))
			{
				referenceCountTable.Add(assetName, 0);
			}
			global::System.Collections.Generic.Dictionary<string, int> dictionary = referenceCountTable;
			dictionary[assetName] += -1;
			global::System.Collections.Generic.Dictionary<string, int> dictionary2 = referenceCountTable;
			int num = dictionary2[assetName];
			dictionary2[assetName] = num & ~((int)((uint)num >> 31 << 31) >> 31);
			return referenceCountTable[assetName] == 0;
		}

		private void SafeClearReferenceCountOf(string assetName)
		{
			if (referenceCountTable.ContainsKey(assetName))
			{
				referenceCountTable[assetName] = 0;
			}
		}

		public BundleElement LoadAssetBundleAndDownload(string bundleName, string fileName, bool doCache, bool showDLIndicator, global::System.Action<global::Sekai.AssetManager.BundleElement> onFinished, QueuePriority queuePriority = QueuePriority.Last)
		{
			SafeIncrementReferenceCountOf(bundleName);
			BundleElement bundleElement = GetBundleElementCache(bundleName, fileName);
			if (bundleElement != null)
			{
				global::CP.SystemUtility.SafeCallback(onFinished, bundleElement);
			}
			else
			{
				bundleElement = new BundleElement(BundleElementLoadMode.AllLoad, bundleName, fileName, doCache, showDLIndicator, onFinished);
				bundleElement.LoadStatus = BundleElementLoadStatus.Downloading;
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(bundleElement.BundleName))
				{
					if (bundleElement.ShowDLIndicator && indicator == null)
					{
						indicator = ScreenManager.Instance.ShowNetworkIndicatorScreen(this);
					}
					downloadQueue.Add(bundleElement);
					if (downloadCoroutune == null)
					{
						downloadCoroutune = DownloadMain();
						global::UnityEngine.Coroutine coroutine = StartCoroutine(downloadCoroutune);
					}
				}
				else
				{
					bundleElement.LoadStatus = BundleElementLoadStatus.Downloded;
				}
				BundleElementLoadDevice bundleElementLoadDevice = loadDecices[loadDeviceIndex];
				global::System.Collections.Generic.List<global::Sekai.AssetManager.BundleElement> loadQueue = bundleElementLoadDevice.LoadQueue;
				if (queuePriority == QueuePriority.First)
				{
					loadQueue.Insert(0, bundleElement);
				}
				else
				{
					loadQueue.Add(bundleElement);
				}
				if (bundleElementLoadDevice.LoadCoroutune == null)
				{
					bundleElementLoadDevice.LoadCoroutune = LoadMain(bundleElementLoadDevice);
					global::UnityEngine.Coroutine coroutine2 = StartCoroutine(bundleElementLoadDevice.LoadCoroutune);
				}
				bool flag = SafeDecrementReferenceCountOf(bundleName);
				int num = loadDeviceIndex;
				int num2 = loadDeviceMax;
				int num3 = num + 1;
				int num4 = num + 1;
				int num5 = num2;
				int num6 = num4;
				loadDeviceIndex = num3 - num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				} * num2;
			}
			return bundleElement;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetManager.BundleElement> DownloadAssetBundleAsync(string bundleName, bool showDLIndicator, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			BundleElement bundleElement = null;
			bool isFinished = false;
			DownloadAssetBundle(bundleName, showDLIndicator, (BundleElement x) =>
			{
				bundleElement = x;
				isFinished = true;
			});
			BundleElement result;
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					global::CP.LogUtility.LogException(ex);
					result = null;
					return result;
				}
				throw ex;
			}
			result = bundleElement;
			return result;
		}

		public void DownloadAssetBundle(string bundleName, bool showDLIndicator, global::System.Action<global::Sekai.AssetManager.BundleElement> onFinished)
		{
			BundleElement bundleElement = new BundleElement(BundleElementLoadMode.OnlyDownload, bundleName, string.Empty, doCache: false, showDLIndicator, onFinished);
			bundleElement.LoadStatus = BundleElementLoadStatus.Downloading;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(bundleElement.BundleName))
			{
				if (bundleElement.ShowDLIndicator && indicator == null)
				{
					indicator = ScreenManager.Instance.ShowNetworkIndicatorScreen(this);
				}
				downloadQueue.Add(bundleElement);
				if (downloadCoroutune == null)
				{
					downloadCoroutune = DownloadMain();
					StartCoroutine(downloadCoroutune);
				}
			}
			else
			{
				bundleElement.LoadStatus = BundleElementLoadStatus.Success;
				global::CP.SystemUtility.SafeCallback(onFinished, bundleElement);
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleMetaManager>.Instance.SaveClientAssetBundleMetaMapCore();
			}
		}

		public void AbortDownload(string bundleName)
		{
			global::System.Collections.Generic.List<global::Sekai.AssetManager.BundleElement> list = downloadQueue;
			if (list.Count < 1)
			{
				return;
			}
			foreach (BundleElement item in list)
			{
				if (!(item.BundleName == bundleName))
				{
					continue;
				}
				bool flag = downloadQueue.Remove(item);
				break;
			}
		}

		public void AbortDownloadAll()
		{
			global::System.Collections.Generic.List<global::Sekai.AssetManager.BundleElement> list = downloadQueue;
			if (list.Count >= 1)
			{
				list.Clear();
			}
		}

		public void AbortLoadAll()
		{
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				BundleElementLoadDevice[] array = loadDecices;
				global::System.Collections.IEnumerator loadCoroutune = array[(nint)num].LoadCoroutune;
				if (loadCoroutune != null)
				{
					StopCoroutine(loadCoroutune);
					loadDecices[(nint)num].LoadCoroutune = null;
					array = loadDecices;
				}
				global::System.Collections.Generic.List<global::Sekai.AssetManager.BundleElement> loadQueue = array[(nint)num].LoadQueue;
				if (loadQueue.Count >= 1)
				{
					loadQueue.Clear();
				}
				if (num2 == 3)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void AbortAll()
		{
			AbortDownloadAll();
			AbortLoadAll();
		}

		private global::System.Collections.IEnumerator DownloadMain()
		{
			if (downloadQueue.Count >= 1)
			{
				DequeueDownloadElement();
			}
			while (true)
			{
				BundleElement bundleElement = currentDownloadElement;
				if (bundleElement == null)
				{
					break;
				}
				bundleElement.LoadStatus = BundleElementLoadStatus.Downloading;
				downloadBundleNames[0] = bundleElement.BundleName;
				retryCount = 0;
				if (indicator != null)
				{
					indicator.UpdateDownloadProgress(0f);
				}
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(currentDownloadElement.BundleName))
				{
					if (currentDownloadElement.Mode == BundleElementLoadMode.OnlyDownload)
					{
						currentDownloadElement.LoadStatus = BundleElementLoadStatus.Success;
						CallOnDownloadFinished();
					}
					else
					{
						// ReSekai: somebody waits for a picture out of a bundle an earlier request of this queue just fetched
						// (38 costume thumbnails, one bundle). The game reports success here, without the picture: the
						// cells were white until LoadMain had it, minutes when the bundle is converted for desktop GPUs first.
						// LoadMain makes the one call, as for the request that did the download.
						currentDownloadElement.LoadStatus = BundleElementLoadStatus.Downloded;
					}
					if (!UpdateDownloadQueue())
					{
						break;
					}
					continue;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(downloadBundleNames, OnDownloadProgress, OnDownloadFinished, OnDownloadError) == 0 && !global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.IsDownloading)
				{
					AssetBundleManager.DownloadInfo downloadInfo = new AssetBundleManager.DownloadInfo();
					downloadInfo.ResultCode = AssetBundleManager.DownloadResultCode.Success;
					OnDownloadFinished(downloadInfo);
				}
				while (true)
				{
					BundleElement bundleElement2 = currentDownloadElement;
					BundleElementLoadStatus loadStatus = bundleElement2.LoadStatus;
					if (loadStatus != BundleElementLoadStatus.Abort)
					{
						if (loadStatus != BundleElementLoadStatus.Error)
						{
							if (loadStatus == BundleElementLoadStatus.Downloading)
							{
								yield return null;
								continue;
							}
							if (bundleElement2.Mode != BundleElementLoadMode.OnlyDownload)
							{
								break;
							}
							bundleElement2.LoadStatus = BundleElementLoadStatus.Success;
						}
						else
						{
							global::CP.LogUtility.LogError("[DownloadMain]DownloadError  bundleName:{0}", currentDownloadElement.BundleName);
						}
					}
					else
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ReplaceEventHandler(null, null);
					}
					CallOnDownloadFinished();
					break;
				}
				if (!UpdateDownloadQueue())
				{
					break;
				}
			}
			if (indicator != null)
			{
				ScreenManager.Instance.ReleaseNetworkIndicatorScreen(this);
				indicator = null;
			}
			downloadCoroutune = null;
		}

		private void CallOnDownloadFinished()
		{
			try
			{
				BundleElement bundleElement = currentDownloadElement;
				UnityEngine.Object loadedResource = bundleElement.LoadedResource;
				if (loadedResource is not null && loadedResource is global::UnityEngine.U2D.SpriteAtlas)
				{
					global::UnityEngine.U2D.SpriteAtlas spriteAtlas = loadedResource as global::UnityEngine.U2D.SpriteAtlas;
					bool flag = _loadedAtlasAssetBundleNames.Add(bundleElement.BundleName);
					bundleElement = currentDownloadElement;
				}
				global::CP.SystemUtility.SafeCallback(bundleElement.OnLoadFinished, bundleElement);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private global::System.Collections.IEnumerator LoadMain(BundleElementLoadDevice device)
		{
			if (device.LoadQueue.Count >= 1)
			{
				DequeueLoadElement(device);
			}
			BundleElementLoadDevice bundleElementLoadDevice;
			do
			{
				IL_0603:
				BundleElement currentLoadElement = device.CurrentLoadElement;
				if (currentLoadElement == null)
				{
					break;
				}
				BundleElement currentElement = currentLoadElement;
				while (true)
				{
					bundleElementLoadDevice = device;
					if (bundleElementLoadDevice.CurrentLoadElement.LoadStatus != BundleElementLoadStatus.Downloading)
					{
						break;
					}
					yield return null;
				}
				BundleElement bundleElement = currentElement;
				BundleElementLoadStatus loadStatus = bundleElement.LoadStatus;
				if (loadStatus != BundleElementLoadStatus.Error && loadStatus != BundleElementLoadStatus.Abort)
				{
					bundleElement.LoadStatus = BundleElementLoadStatus.AssetLoading;
					AssetBundleLoader loader = LoadAssetBundleAsync(bundleElement.BundleName, null);
					yield return StartCoroutine(loader.WaitForLoadedAssetBundle());
					if (!IsResourceLoading)
					{
						yield break;
					}
					AssetBundleLoader assetBundleLoader = loader;
					BundleElement bundleElement5;
					if (assetBundleLoader.AssetBundleLoadState == AssetLoader.LoadState.Done)
					{
						BundleElement bundleElement2 = currentElement;
						bundleElement2.LoadStatus = BundleElementLoadStatus.ResourceLoading;
						yield return StartCoroutine(loader.WaitForLoadedResource(assetBundleLoader.LoadResourceAsync<UnityEngine.Object>(bundleElement2.FileName, this, null)));
						BundleElement bundleElement3 = currentElement;
						bundleElement3.LoadedResource = loader.GetAsyncLoadedResource<UnityEngine.Object>(bundleElement3.FileName);
						if (currentElement.LoadedResource != null)
						{
							BundleElement bundleElement4 = currentElement;
							bool doCache = bundleElement4.DoCache;
							bundleElement4.LoadStatus = BundleElementLoadStatus.Success;
							if (doCache)
							{
								RegisterBundleElementCache(bundleElement4);
							}
							CallOnLoadFinished(currentElement);
							if (this.UpdateLoadQueue(device))
							{
								goto IL_0603;
							}
							break;
						}
						global::CP.LogUtility.LogError("[LoadMain]Assetbundle ResourceLoadError Error: {0},{1}", currentElement.BundleName, currentElement.FileName);
						bundleElement5 = currentElement;
					}
					else
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "[LoadMain]Assetbundle Load Error: {0},{1}", currentElement.BundleName, currentElement.FileName);
						bundleElement5 = currentElement;
					}
					bundleElement5.LoadStatus = BundleElementLoadStatus.Error;
					CallOnLoadFinished(bundleElement5);
					bundleElementLoadDevice = device;
				}
				else if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			while (this.UpdateLoadQueue(bundleElementLoadDevice));
			device.LoadCoroutune = null;
		}

		private void CallOnLoadFinished(BundleElement element)
		{
			try
			{
				UnityEngine.Object loadedResource = element.LoadedResource;
				if (loadedResource is not null && loadedResource is global::UnityEngine.U2D.SpriteAtlas)
				{
					global::UnityEngine.U2D.SpriteAtlas spriteAtlas = loadedResource as global::UnityEngine.U2D.SpriteAtlas;
					bool flag = _loadedAtlasAssetBundleNames.Add(element.BundleName);
				}
				global::CP.SystemUtility.SafeCallback(element.OnLoadFinished, element);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnDownloadProgress(AssetBundleManager.DownloadInfo downloadInfo)
		{
			if (indicator != null)
			{
				indicator.UpdateDownloadProgress(downloadInfo.SingleProgress);
			}
		}

		private void OnDownloadFinished(AssetBundleManager.DownloadInfo downloadInfo)
		{
			currentDownloadElement.LoadStatus = ((downloadInfo.ResultCode != AssetBundleManager.DownloadResultCode.Success) ? BundleElementLoadStatus.Error : BundleElementLoadStatus.Downloded);
		}

		private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
		{
			retryCount++;
			global::CP.LogUtility.LogError("OnDownloadError  retry:" + retryCount);
			if (retryCount > 3)
			{
				downloadInfo.ErrorAction = AssetBundleManager.DownloadErrorAction.Cancel;
			}
			else
			{
				StartCoroutine(OnDownloadRetry(downloadInfo));
			}
		}

		private global::System.Collections.IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo downloadInfo)
		{
			yield return StartCoroutine(global::CP.SystemUtility.WaitForSeconds(0.5f));
			downloadInfo.ErrorAction = AssetBundleManager.DownloadErrorAction.Retry;
		}

		private void DequeueLoadElement(BundleElementLoadDevice device)
		{
			device.CurrentLoadElement = device.LoadQueue[0];
			device.LoadQueue.Remove(device.CurrentLoadElement);
		}

		private void DequeueDownloadElement()
		{
			currentDownloadElement = downloadQueue[0];
			downloadQueue.Remove(currentDownloadElement);
		}

		private bool UpdateLoadQueue(BundleElementLoadDevice device)
		{
			int count = device.LoadQueue.Count;
			if (count > 0)
			{
				DequeueLoadElement(device);
			}
			else
			{
				device.CurrentLoadElement = null;
			}
			return count > 0;
		}

		private bool UpdateDownloadQueue()
		{
			int count = downloadQueue.Count;
			if (count > 0)
			{
				DequeueDownloadElement();
			}
			else
			{
				currentDownloadElement = null;
			}
			return count > 0;
		}

		private AssetBundleLoader CreateLoader(string bundleName)
		{
			return new AssetBundleLoader();
		}

		private void CheckCircularReferenceAssetBundleDependencies(string bundleName, string[] parents = null)
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDependencies(bundleName))
			{
				return;
			}
			string[] array;
			long num2;
			if (parents != null)
			{
				array = new string[parents.Length + 1];
				global::System.Array.Copy(parents, array, parents.Length);
				int num = parents.Length;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num2 = num;
			}
			else
			{
				array = new string[1];
				if (array.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num2 = 0L;
			}
			array[(nint)num2] = bundleName;
			string[] dependencies = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetDependencies(bundleName);
			int num3 = dependencies.Length;
			if (num3 < 1)
			{
				return;
			}
			long num4 = 0L;
			uint num5 = (uint)num3;
			while (true)
			{
				if ((uint)num4 >= num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num6 = array.Length;
				string text = dependencies[(nint)num4];
				if (num6 >= 1)
				{
					long num7 = 0L;
					while (true)
					{
						string text2 = array[(nint)num7];
						if (!(text2 == text))
						{
							if (num7 + 1L >= array.Length)
							{
								break;
							}
							num7++;
							continue;
						}
						throw new global::System.Exception($"AssetBundleの依存関係に循環参照があります:{text2},{bundleName}");
					}
				}
				CheckCircularReferenceAssetBundleDependencies(text, array);
				int num8 = dependencies.Length;
				if (num4 + 1L >= num8)
				{
					break;
				}
				num4++;
				num5 = (uint)num8;
			}
		}

		private void RegisterBundleElementCache(BundleElement elem)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetManager.BundleElement> dictionary;
			if (cacheMap.ContainsKey(elem.BundleName))
			{
				dictionary = cacheMap[elem.BundleName];
			}
			else
			{
				dictionary = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetManager.BundleElement>();
				cacheMap.Add(elem.BundleName, dictionary);
			}
			if (!dictionary.ContainsKey(elem.FileName))
			{
				dictionary.Add(elem.FileName, elem);
			}
		}

		public void RegisterCacheLoadedResource(string bundleName, string fileName, UnityEngine.Object loadedResource)
		{
			BundleElement bundleElement = new BundleElement(BundleElementLoadMode.AllLoad, bundleName, fileName, doCache: true, showDLIndicator: false, null);
			bundleElement.LoadedResource = loadedResource;
			bundleElement.LoadStatus = BundleElementLoadStatus.Success;
			RegisterBundleElementCache(bundleElement);
		}

		public BundleElement GetBundleElementCache(string bundleName, string fileName)
		{
			if (cacheMap.ContainsKey(bundleName))
			{
				if (!cacheMap[bundleName].ContainsKey(fileName))
				{
					return null;
				}
				return cacheMap[bundleName][fileName];
			}
			return null;
		}

		public void ClearBundleElementCache(string bundleName)
		{
			if (cacheMap.ContainsKey(bundleName))
			{
				cacheMap[bundleName].Clear();
				cacheMap.Remove(bundleName);
			}
		}

		public void ClearBundleElementCache(string bundleName, string fileName)
		{
			if (cacheMap.ContainsKey(bundleName))
			{
				global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetManager.BundleElement> dictionary = cacheMap[bundleName];
				if (dictionary.ContainsKey(fileName))
				{
					dictionary.Remove(fileName);
				}
			}
		}

		public void ClearBundleElementCacheAll()
		{
			cacheMap.Clear();
		}

		public global::System.Collections.IEnumerator WaitForAllLoadBundleElementFinished()
		{
			while (BundleElementAllLoadingCount > 0)
			{
				yield return null;
			}
			while (downloadCoroutune != null)
			{
				yield return null;
			}
			int i = 0;
			int num = 0;
			while (num < 4)
			{
				int num2;
				while (true)
				{
					BundleElementLoadDevice[] array = loadDecices;
					num2 = i;
					if (array[num2].LoadCoroutune == null)
					{
						break;
					}
					yield return null;
				}
				i = num2 + 1;
				num = num2 + 1;
			}
		}

		public void AddCacheGameObject(string key, global::UnityEngine.GameObject modelObject, bool duplicateModel)
		{
			global::UnityEngine.GameObject gameObject = (duplicateModel ? UnityEngine.Object.Instantiate(modelObject) : modelObject);
			gameObject.SetActive(value: false);
			gameObject.transform.parent = transform;
			bool flag = cachedGameObjectMap.ContainsKey(key);
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject> dictionary = cachedGameObjectMap;
			if (flag)
			{
				UnityEngine.Object.Destroy(dictionary[key]);
				cachedGameObjectMap[key] = gameObject;
			}
			else
			{
				dictionary.Add(key, gameObject);
			}
		}

		public global::UnityEngine.GameObject GetCacheGameObject(string key)
		{
			if (cachedGameObjectMap.ContainsKey(key))
			{
				return cachedGameObjectMap[key];
			}
			return null;
		}

		public void DeleteCacheGameObject(string key)
		{
			if (cachedGameObjectMap.ContainsKey(key))
			{
				global::UnityEngine.GameObject gameObject = cachedGameObjectMap[key];
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
				cachedGameObjectMap.Remove(key);
			}
		}

		public void DeleteCacheGameObjectAll()
		{
			foreach (global::UnityEngine.GameObject value in cachedGameObjectMap.Values)
			{
				if (!(value == null))
				{
					UnityEngine.Object.Destroy(value);
				}
			}
			cachedGameObjectMap.Clear();
		}
	}
}
