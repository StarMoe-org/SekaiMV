using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class UITextureLoader : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.Graphic targetGraphic;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject loadingObject;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject notFoundObject;

		[global::UnityEngine.SerializeField]
		protected bool doCache = true;

		[global::UnityEngine.SerializeField]
		protected bool showIndicator = true;

		[global::UnityEngine.SerializeField]
		protected bool onDisableUnload;

		private string bundleName;

		private bool serverLoading;

		private int serverLoad;

		private string fileName;

		private global::Sekai.AssetManager.BundleElementLoadStatus loadStatus;

		private bool reserved;

		private string reserveBundleName;

		private string reserveFileName;

		private global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> reserveLruCache;

		private global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object> lruCacheHandle;

		public bool DoCache
		{
			get
			{
				return doCache;
			}
			set
			{
				doCache = value;
			}
		}

		public bool ShowIndicator
		{
			get
			{
				return showIndicator;
			}
			set
			{
				showIndicator = value;
			}
		}

		public string BundleName => bundleName;

		public string FileName => fileName;

		public global::UnityEngine.UI.Graphic TargetGraphic => targetGraphic;

		public global::UnityEngine.UI.RawImage RawImage
		{
			get
			{
				global::UnityEngine.UI.Graphic graphic = targetGraphic;
				if (graphic is not null)
				{
					if (!(graphic is global::UnityEngine.UI.RawImage))
					{
						return null;
					}
					return graphic as global::UnityEngine.UI.RawImage;
				}
				return null;
			}
		}

		public global::Sekai.AssetManager.BundleElementLoadStatus LoadStatus => loadStatus;

		public global::System.Action<global::Sekai.AssetManager.BundleElement> OnSuccess { get; set; }

		public global::System.Action<global::Sekai.AssetManager.BundleElement> OnError { get; set; }

		public global::System.Func<global::Sekai.AssetManager.BundleElement, bool> OnPreUpdate { get; set; }

		public global::Sekai.LruAssetCacheLoadingState LruCacheState => lruCacheHandle.State;

		public void SetLoadOption(bool doCache, bool showIndicator)
		{
			this.doCache = doCache;
			this.showIndicator = showIndicator;
		}

		private void OnDisable()
		{
			if (onDisableUnload)
			{
				Unload();
			}
		}

		public void Load(string assetBundleName, string fileName, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null, global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> lruCache = null)
		{
			if (targetGraphic == null)
			{
				targetGraphic = GetComponent<global::UnityEngine.UI.RawImage>();
				if (targetGraphic == null)
				{
					targetGraphic = GetComponent<global::UnityEngine.UI.Image>();
				}
				if (targetGraphic == null)
				{
					global::Sekai.AssetManager.BundleElement bundleElement = new global::Sekai.AssetManager.BundleElement(global::Sekai.AssetManager.BundleElementLoadMode.AllLoad, assetBundleName, fileName, doCache, showIndicator, OnLoadFinished);
					bundleElement.LoadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Error;
					loadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Error;
					onError?.Invoke(bundleElement);
					return;
				}
			}
			OnSuccess = onSuccess;
			OnError = onError;
			if (serverLoading)
			{
				// Another region's picture may take long to download: what the cell shows next does not wait for it.
				serverLoading = false;
				loadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Ready;
			}
			global::Sekai.AssetManager.BundleElementLoadStatus bundleElementLoadStatus = loadStatus;
			reserved = bundleElementLoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.ResourceLoading;
			if (bundleElementLoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.ResourceLoading)
			{
				reserveBundleName = assetBundleName;
				reserveFileName = fileName;
				reserveLruCache = lruCache;
			}
			else
			{
				Load(assetBundleName, fileName, lruCache);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<(bool isSuccess, global::Sekai.AssetManager.BundleElement element)> LoadAsync(string assetBundleName, string targetFile, global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> lruCache = null, global::System.Threading.CancellationToken ctx = default(global::System.Threading.CancellationToken))
		{
			ctx.ThrowIfCancellationRequested();
			if (targetGraphic != null)
			{
				targetGraphic.enabled = false;
			}
			if (loadingObject != null)
			{
				loadingObject.SetActive(value: true);
			}
			if (notFoundObject != null)
			{
				notFoundObject.SetActive(value: false);
			}
			global::Sekai.AssetManager.BundleElement asset = null;
			bool isFinished = false;
			bool isSuccess = false;
			Load(assetBundleName, targetFile, (global::Sekai.AssetManager.BundleElement elem) =>
			{
				if (!ctx.IsCancellationRequested)
				{
					asset = elem;
					isFinished = true;
					isSuccess = true;
				}
			}, (global::Sekai.AssetManager.BundleElement elem) =>
			{
				if (!ctx.IsCancellationRequested)
				{
					asset = elem;
					isFinished = true;
				}
			}, lruCache);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ctx);
			ResetLoadingObject();
			if (targetGraphic != null)
			{
				targetGraphic.enabled = true;
			}
			return (!ctx.IsCancellationRequested) ? (isSuccess, asset) : (false, null);
		}

		private void Load(string assetBundleName, string fileName, global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> lruCache = null)
		{
			bundleName = assetBundleName;
			this.fileName = fileName;
			if (targetGraphic != null)
			{
				targetGraphic.enabled = false;
			}
			if (loadingObject != null)
			{
				loadingObject.SetActive(value: true);
			}
			if (notFoundObject != null)
			{
				notFoundObject.SetActive(value: false);
			}
			global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object> lruAssetCacheHandle = lruCacheHandle;
			loadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.ResourceLoading;
			if (global::Sekai.MVPlayer.MVServers.ThumbnailOf(fileName) != null)
			{
				LoadServerThumbnail(assetBundleName, fileName).Forget();
			}
			else if (lruCache != null)
			{
				LoadWithLruCache(assetBundleName, fileName, lruCache).Forget();
			}
			else
			{
				global::Sekai.AssetManager.BundleElement bundleElement = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAndDownload(assetBundleName, fileName, doCache, showIndicator, OnLoadFinished);
			}
			lruAssetCacheHandle.Dispose();
		}

		/// <summary>SekaiMV: another region's costume picture is a file of its own, Japan's bundle does not have it (MVServers).</summary>
		private async global::Cysharp.Threading.Tasks.UniTaskVoid LoadServerThumbnail(string assetBundleName, string fileName)
		{
			global::Sekai.AssetManager.BundleElement element = new global::Sekai.AssetManager.BundleElement(global::Sekai.AssetManager.BundleElementLoadMode.AllLoad, assetBundleName, fileName, doCache, showIndicator, null);
			int load = ++serverLoad;
			serverLoading = true;
			bundleName = string.Empty;   // no bundle to give back in Unload
			element.LoadedResource = await global::Sekai.MVPlayer.MVServers.LoadThumbnailAsync(fileName);
			element.LoadStatus = ((element.LoadedResource != null) ? global::Sekai.AssetManager.BundleElementLoadStatus.Success : global::Sekai.AssetManager.BundleElementLoadStatus.Error);
			if (this != null && serverLoading && load == serverLoad)
			{
				serverLoading = false;
				OnLoadFinished(element);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid LoadWithLruCache(string assetBundleName, string fileName, global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> lruCache)
		{
			lruCacheHandle = lruCache.GetHandle((assetBundleName, fileName));
			global::Sekai.AssetManager.BundleElement resultElement = new global::Sekai.AssetManager.BundleElement(global::Sekai.AssetManager.BundleElementLoadMode.AllLoad, assetBundleName, fileName, doCache, showIndicator, null);
			global::System.Action<global::Sekai.AssetManager.BundleElement> onLoadFinished = OnLoadFinished;
			global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object>.Result result = await lruCacheHandle.GetResultAsync();
			bool isError = result.isError;
			UnityEngine.Object loadedObjectWhenSucceeded = result.loadedObjectWhenSucceeded;
			bool flag = isError;
			global::Sekai.AssetManager.BundleElement bundleElement = resultElement;
			if (!flag)
			{
				bundleElement.LoadedResource = loadedObjectWhenSucceeded;
				bundleElement.LoadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Success;
				bundleElement = resultElement;
			}
			else
			{
				bundleElement.LoadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Error;
			}
			global::CP.SystemUtility.SafeCallback(onLoadFinished, bundleElement);
		}

		public void LoadSync(string assetBundleName, string fileName, global::System.Action onSuccess = null, global::System.Action onError = null)
		{
			if (targetGraphic == null)
			{
				targetGraphic = GetComponent<global::UnityEngine.UI.RawImage>();
				if (targetGraphic == null)
				{
					targetGraphic = GetComponent<global::UnityEngine.UI.Image>();
				}
				if (targetGraphic == null)
				{
					goto IL_03a5;
				}
			}
			bundleName = assetBundleName;
			this.fileName = fileName;
			lruCacheHandle.Dispose();
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
			if (!(assetBundleLoader == null || assetBundleLoader.AssetBundleLoadState == global::Sekai.AssetLoader.LoadState.Error))
			{
				global::UnityEngine.UI.Graphic graphic = targetGraphic;
				UnityEngine.Object obj;
				if (graphic is not null)
				{
					if (graphic is global::UnityEngine.UI.RawImage)
					{
						global::UnityEngine.UI.RawImage rawImage = graphic as global::UnityEngine.UI.RawImage;
						if (rawImage != null)
						{
							rawImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(fileName);
							obj = rawImage.texture;
							goto IL_0299;
						}
					}
					else if (graphic is global::UnityEngine.UI.Image)
					{
						global::UnityEngine.UI.Image image = graphic as global::UnityEngine.UI.Image;
						if (image != null)
						{
							image.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>(fileName);
							obj = image.sprite;
							goto IL_0299;
						}
					}
				}
				goto IL_030d;
				IL_0299:
				if (obj != null)
				{
					onSuccess?.Invoke();
				}
				else
				{
					onError?.Invoke();
				}
				goto IL_030d;
			}
			IL_03a5:
			onError?.Invoke();
			return;
			IL_030d:
			if (loadingObject != null)
			{
				loadingObject.SetActive(value: false);
			}
			if (notFoundObject != null)
			{
				notFoundObject.SetActive(value: false);
			}
		}

		public void Unload()
		{
			if (lruCacheHandle.IsValid())
			{
				lruCacheHandle.Dispose();
				bundleName = string.Empty;
			}
			else if (!string.IsNullOrEmpty(bundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(bundleName);
				bundleName = string.Empty;
			}
		}

		public void ClearTexture()
		{
			global::UnityEngine.UI.Graphic graphic = targetGraphic;
			if (graphic is not null)
			{
				if (graphic is global::UnityEngine.UI.RawImage)
				{
					(graphic as global::UnityEngine.UI.RawImage).texture = null;
				}
				else
				{
					if (!(graphic is global::UnityEngine.UI.Image))
					{
						lruCacheHandle.Dispose();
						loadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Error;
						return;
					}
					(graphic as global::UnityEngine.UI.Image).sprite = null;
				}
			}
			lruCacheHandle.Dispose();
			loadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Error;
		}

		private void OnLoadFinished(global::Sekai.AssetManager.BundleElement element)
		{
			if (reserved)
			{
				reserved = false;
				Load(reserveBundleName, reserveFileName, reserveLruCache);
				reserveLruCache = null;
				return;
			}
			loadStatus = element.LoadStatus;
			if (loadingObject != null)
			{
				loadingObject.SetActive(value: false);
			}
			if (element.LoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.Success)
			{
				if (targetGraphic != null)
				{
					targetGraphic.enabled = true;
				}
				global::System.Func<global::Sekai.AssetManager.BundleElement, bool> func = OnPreUpdate;
				if (func == null || func(element))
				{
					global::UnityEngine.UI.Graphic graphic = targetGraphic;
					if (graphic is not null)
					{
						if (graphic is global::UnityEngine.UI.RawImage)
						{
							global::UnityEngine.UI.RawImage rawImage = graphic as global::UnityEngine.UI.RawImage;
							if (rawImage != null)
							{
								UnityEngine.Object loadedResource = element.LoadedResource;
								rawImage.texture = ((loadedResource is null) ? null : (loadedResource as global::UnityEngine.Texture2D));
							}
						}
						else if (graphic is global::UnityEngine.UI.Image)
						{
							global::UnityEngine.UI.Image image = graphic as global::UnityEngine.UI.Image;
							if (image != null)
							{
								UnityEngine.Object loadedResource2 = element.LoadedResource;
								image.sprite = ((loadedResource2 is null) ? null : (loadedResource2 as global::UnityEngine.Sprite));
							}
						}
					}
				}
				if (notFoundObject != null)
				{
					notFoundObject.SetActive(value: false);
				}
				global::CP.SystemUtility.SafeCallback(OnSuccess, element);
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(OnError, element);
				if (notFoundObject != null)
				{
					notFoundObject.SetActive(value: true);
				}
			}
		}

		public void ResetLoadingObject()
		{
			if (loadingObject != null)
			{
				loadingObject.SetActive(value: false);
			}
			if (notFoundObject != null)
			{
				notFoundObject.SetActive(value: false);
			}
		}

		public void SetupSize(global::UnityEngine.Vector2 size)
		{
			targetGraphic.rectTransform.sizeDelta = size;
		}

		public void HideTargetGraphic()
		{
			if (!global::CP.GameObjectUtility.IsNull(targetGraphic))
			{
				targetGraphic.gameObject.SetActive(value: false);
			}
		}
	}
}
