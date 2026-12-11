using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// 试听: the picked song's short version in the song list, as the game's song select plays it
	/// (BaseMusicSelectLayer.OnBGMCallBack: music/short/…, the cue …_short, looped with OutGameBGMController's fades).
	/// A song's file (about 0.4 MB) is downloaded the first time it is heard.
	/// </summary>
	public sealed class MVPreview
	{
		private const string PrefOn = "MV_PREVIEW";

		/// <summary>How long a song stays picked before it plays, so going through the list does not download every song.</summary>
		private const float Delay = 0.35f;

		// OutGameBGMController's times.
		private const float FadeTime = 0.25f;
		private const float LoopFadeTime = 1f;

		private string wanted;
		private float wantedSince;
		private string playing;
		private string failed;
		private string loadedBundle;
		private bool loading;
		private bool disposed;
		private CancellationTokenSource cts;

		public static bool On
		{
			get => PlayerPrefs.GetInt(PrefOn, 1) != 0;
			set
			{
				PlayerPrefs.SetInt(PrefOn, value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		/// <summary>The vocal (its assetbundleName) heard now, or null.</summary>
		public string Playing => playing;

		/// <summary>Every frame: the vocal (its assetbundleName) to be heard, or null for silence.</summary>
		public void Tick(string vocal, bool online)
		{
			if (disposed) return;
			// The page (WebGL) cannot load a sound file while the game waits for it.
			if (string.IsNullOrEmpty(vocal) || ReSekai.ReSekaiWeb.Active) vocal = null;
			if (vocal != wanted)
			{
				wanted = vocal;
				wantedSince = Time.unscaledTime;
				failed = null;
				cts?.Cancel();
				Stop();
			}
			if (wanted == null || loading || playing == wanted || failed == wanted || Time.unscaledTime - wantedSince < Delay) return;
			PlayAsync(wanted, online).Forget();
		}

		/// <summary>Stops and frees the sound; the dashboard is going away.</summary>
		public void Dispose()
		{
			if (disposed) return;
			wanted = null;
			cts?.Cancel();
			Stop();
			disposed = true;
			// A load still running frees its own when it ends.
			if (!loading) Unload();
		}

		private void Stop()
		{
			if (playing == null) return;
			playing = null;
			// Not at the end of the app, when reading Instance would make a new one.
			if (CP.SingletonMonoBehaviour<SoundManager>.ExistsInstance) CP.SingletonMonoBehaviour<SoundManager>.Instance.StopBGM(FadeTime);
		}

		private void Unload()
		{
			if (loadedBundle == null) return;
			if (CP.SingletonMonoBehaviour<SoundManager>.ExistsInstance) CP.SingletonMonoBehaviour<SoundManager>.Instance.UnloadSoundBundle(loadedBundle);
			loadedBundle = null;
		}

		/// <summary>After an MV the player has the live's volume; the out-game one is set as in OutGameController.Start.</summary>
		private static void SetVolume(SoundManager sound)
		{
			ApplicationLocalSettings local = ApplicationLocalSettings.LoadFromStorage();
			VolumeSettingData volume = local.SystemVolume ?? local.SetupSystemVolume();
			sound.SetupVolume(1f, volume.Bgm, volume.Se, volume.Voice);
		}

		private async UniTaskVoid PlayAsync(string vocal, bool online)
		{
			loading = true;
			cts?.Dispose();
			cts = new CancellationTokenSource();
			CancellationToken ct = cts.Token;
			try
			{
				string bundle = "music/short/" + vocal;
				if (!CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(bundle))
				{
					failed = vocal; // the game plays a stand-in here
					return;
				}
				List<string> missing = MVCdn.GetMissingBundles(new List<string> { bundle });
				if (missing.Count > 0)
				{
					if (!online)
					{
						failed = vocal;
						return;
					}
					await MVCdn.DownloadBundlesAsync(missing, null, ct);
				}
				if (wanted != vocal || disposed) return;

				SoundManager sound = CP.SingletonMonoBehaviour<SoundManager>.Instance;
				bool done = false, loaded = false;
				Unload(); // the song before
				loadedBundle = bundle;
				sound.LoadSoundBundleAsync(bundle, ok =>
				{
					loaded = ok;
					done = true;
				});
				await UniTask.WaitUntil(() => done);
				if (wanted != vocal || disposed) return;
				string cue = vocal + "_short";
				if (!loaded || !sound.ExistsCueName(cue))
				{
					Debug.LogWarning($"[SekaiMV] preview {vocal}: no sound in {bundle}");
					failed = vocal;
					return;
				}
				SetVolume(sound);
				sound.PlayBGMFadeLoop(cue, LoopFadeTime, FadeTime);
				playing = vocal;
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiMV] preview {vocal}: {ex.Message}");
				failed = vocal;
			}
			finally
			{
				loading = false;
				if (disposed) Unload();
			}
		}
	}
}
