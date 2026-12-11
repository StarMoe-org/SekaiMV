using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The songs' jackets for the panel. As in the game's song select a jacket is downloaded (music/jacket/…, about 0.2 MB)
	/// the first time its song shows. Only small copies stay in memory; the bundles' 740 px textures are freed at once.
	/// </summary>
	public sealed class MVJackets
	{
		private const int SmallSize = 128, BigSize = 320;

		/// <summary>How long a song has to show before its jacket is fetched, so flying through the list fetches nothing.</summary>
		private const float Delay = 0.2f;
		private const int Batch = 4, KeepSmall = 160, KeepBig = 3;

		private sealed class Jacket
		{
			public string Bundle;
			public string Asset;
			public RenderTexture Small, Big;
			public bool Failed, WantsBig;
			public float Since;
			public int Frame;
		}

		private readonly Dictionary<int, Jacket> jackets = new Dictionary<int, Jacket>();
		private readonly CancellationTokenSource cts = new CancellationTokenSource();
		private bool loading;
		private bool disposed;

		/// <summary>The song's jacket, or null while it is not there yet. Call every frame it shows.</summary>
		public Texture Get(MasterMusicAll music, bool big = false)
		{
			string asset = music?.music?.assetbundleName;
			if (disposed || ReSekaiWeb.Active || string.IsNullOrEmpty(asset)) return null;
			if (!jackets.TryGetValue(music.id, out Jacket j))
			{
				jackets[music.id] = j = new Jacket { Bundle = AssetBundleNames.GetMusicJacketName(asset), Asset = asset, Frame = -10 };
			}
			int frame = Time.frameCount;
			if (frame - j.Frame > 2) j.Since = Time.unscaledTime;
			j.Frame = frame;
			if (big) j.WantsBig = true;
			RenderTexture t = big && Alive(j.Big) ? j.Big : j.Small;
			return Alive(t) ? t : null;
		}

		/// <summary>Every frame: fetches what shows and is missing.</summary>
		public void Tick(bool online)
		{
			if (disposed || loading || jackets.Count == 0) return;
			int frame = Time.frameCount;
			float now = Time.unscaledTime;
			List<Jacket> want = jackets.Values.Where(j => !j.Failed && frame - j.Frame <= 2 && now - j.Since >= Delay && (!Alive(j.Small) || (j.WantsBig && !Alive(j.Big))))
				.OrderByDescending(j => j.WantsBig).Take(Batch).ToList();
			if (want.Count > 0) LoadAsync(want, online).Forget();
		}

		/// <summary>The network is back: what could not be fetched is tried again.</summary>
		public void Retry()
		{
			foreach (Jacket j in jackets.Values) j.Failed = false;
		}

		public void Dispose()
		{
			if (disposed) return;
			disposed = true;
			cts.Cancel();
			foreach (Jacket j in jackets.Values)
			{
				Free(ref j.Small);
				Free(ref j.Big);
			}
			jackets.Clear();
		}

		private async UniTaskVoid LoadAsync(List<Jacket> want, bool online)
		{
			loading = true;
			try
			{
				List<string> missing = MVCdn.GetMissingBundles(want.Select(j => j.Bundle).ToList());
				if (missing.Count > 0)
				{
					if (online) await MVCdn.DownloadBundlesAsync(missing, null, cts.Token);
					else want.Where(j => missing.Contains(j.Bundle)).ToList().ForEach(j => j.Failed = true);
				}
				List<Jacket> have = want.Where(j => !j.Failed).ToList();
				// On Windows the texture is converted once per file, off the main thread.
				await ReSekaiBundlePatcher.PrepareAsync(MVCdn.GetStoragePaths(have.Select(j => j.Bundle).ToList()), null, cts.Token);
				foreach (Jacket j in have)
				{
					if (disposed) return;
					Load(j);
					await UniTask.Yield(PlayerLoopTiming.Update, cts.Token);
				}
				Trim();
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiMV] jackets: {ex.Message}");
				want.ForEach(j => j.Failed = true);
			}
			finally
			{
				loading = false;
			}
		}

		private static void Load(Jacket j)
		{
			AssetManager assets = CP.SingletonMonoBehaviour<AssetManager>.Instance;
			try
			{
				Texture2D full = assets.LoadAssetBundle<Texture2D>(j.Bundle, j.Asset);
				if (full == null)
				{
					j.Failed = true;
					return;
				}
				if (!Alive(j.Small)) j.Small = Shrink(full, SmallSize);
				if (j.WantsBig && !Alive(j.Big)) j.Big = Shrink(full, BigSize);
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiMV] jacket {j.Asset}: {ex.Message}");
				j.Failed = true;
			}
			finally
			{
				assets.Dispose(j.Bundle); // counted: what else uses the bundle keeps it
			}
		}

		/// <summary>A copy of that size, halved step by step so it does not shimmer.</summary>
		private static RenderTexture Shrink(Texture full, int size)
		{
			RenderTexture before = RenderTexture.active;
			Texture at = full;
			RenderTexture step = null;
			while (at.width > size * 2)
			{
				RenderTexture half = RenderTexture.GetTemporary(at.width / 2, at.height / 2, 0, RenderTextureFormat.ARGB32);
				half.filterMode = FilterMode.Bilinear;
				Graphics.Blit(at, half);
				if (step != null) RenderTexture.ReleaseTemporary(step);
				at = step = half;
			}
			var result = new RenderTexture(size, size, 0, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
			Graphics.Blit(at, result);
			if (step != null) RenderTexture.ReleaseTemporary(step);
			RenderTexture.active = before;
			return result;
		}

		/// <summary>Frees the copies that have not shown for the longest time.</summary>
		private void Trim()
		{
			int frame = Time.frameCount;
			foreach (Jacket j in jackets.Values.Where(j => j.Small != null).OrderByDescending(j => j.Frame).Skip(KeepSmall).ToList())
			{
				if (frame - j.Frame > 2) Free(ref j.Small);
			}
			foreach (Jacket j in jackets.Values.Where(j => j.Big != null).OrderByDescending(j => j.Frame).Skip(KeepBig).ToList())
			{
				Free(ref j.Big);
				j.WantsBig = false;
			}
		}

		/// <summary>A render texture loses its picture when the graphics device is lost.</summary>
		private static bool Alive(RenderTexture t) => t != null && t.IsCreated();

		private static void Free(ref RenderTexture t)
		{
			if (t == null) return;
			t.Release();
			UnityEngine.Object.Destroy(t);
			t = null;
		}
	}
}
