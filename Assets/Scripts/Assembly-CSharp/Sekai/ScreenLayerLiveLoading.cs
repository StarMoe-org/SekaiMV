using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Core;


using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerLiveLoading : ScreenLayerLiveLoadingBase
	{
		public enum Status
		{
			None,
			Downloading,
			Success,
			Error
		}

		public enum Mode
		{
			Download,
			OnlyTransition
		}

		private static readonly int RetryCountMax = 2;

		private static readonly float RetryWaitTime = 2f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage progressBar;

		[global::UnityEngine.SerializeField]
		private LoadingIndicatorAnimation gaugeAnimation;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage whiteOutImage;

		private int retryCount;

		private float currentProgress;

		private BootDataBase bootData;

		public global::System.Action OnFinished;

		private Mode mode;

		private Status status;

		public global::System.Action OnProgress;

		private global::DG.Tweening.Tweener fadeTween;

		private global::UnityEngine.RenderMode? originalGaugeCanvasRenderMode;

		public global::System.Action OnFinishedDownloadError { get; set; }

		protected override void OnBoot(BootArgBase bootArg)
		{
			mode = Mode.Download;
			ScreenBootDone();
		}

		public void SetupMode(Mode mode)
		{
			this.mode = mode;
		}

		protected override void OnInitComponent()
		{
			status = Status.None;
			base.OnInitComponent();
			Sekai.Core.PlayMode playMode = global::Sekai.Core.EntryPoint.PlayMode;
			BootDataBase bootDataBase;
			if ((uint)(playMode + -2) > 7u)
			{
				bootDataBase = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData;
			}
			else
			{
				switch (playMode + -2)
				{
				case Sekai.Core.PlayMode.SuperVirtualLive:
					bootDataBase = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ChallengeLiveBootData;
					goto IL_01a5;
				default:
					bootDataBase = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData;
					goto IL_01a5;
				case Sekai.Core.PlayMode.TutorialLive:
					bootDataBase = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData;
					goto IL_01a5;
				}
			}
			IL_01a5:
			bootData = bootDataBase;
			UpdateProgress(0f);
			switch (mode)
			{
			case Mode.Download:
				StartDownload();
				break;
			case Mode.OnlyTransition:
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask = Finish();
				break;
			}
			}
			InvitationUtility.CancelNoticeView();
			whiteOutImage.Alpha = 1f;
			background.gameObject.SetActive(value: false);
			global::UnityEngine.Canvas component = gaugeAnimation.GetComponent<global::UnityEngine.Canvas>();
			if (component != null)
			{
				global::UnityEngine.RenderMode renderMode = component.renderMode;
				global::UnityEngine.RenderMode? renderMode2 = null;
				originalGaugeCanvasRenderMode = renderMode;
				component.renderMode = global::UnityEngine.RenderMode.ScreenSpaceOverlay;
			}
		}

		private void SetupView()
		{
			UpdateProgress(0f);
		}

		private void HandleAction(CrossFader.FinishedStatus obj)
		{
		}

		private void UpdateProgress(float progress)
		{
			global::Sekai.UI.CustomImage customImage = progressBar;
			float num4;
			if (!(progress < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(progress);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num4 = ((progress == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(progress < num)) ? num : progress))))));
			}
			else
			{
				num4 = 0f;
			}
			currentProgress = num4;
			float fillAmount;
			if (!(progress < 0f))
			{
				float num5 = 1f;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(progress);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				fillAmount = ((progress == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(progress < num5)) ? num5 : progress))))));
			}
			else
			{
				fillAmount = 0f;
			}
			customImage.fillAmount = fillAmount;
			OnProgress?.Invoke();
			gaugeAnimation.PlayAnimation(progress);
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
			background.gameObject.SetActive(value: true);
			global::DG.Tweening.DOVirtual.DelayedCall(0.2f, () =>
			{
				whiteOutImage.DOFade(0f, 0.8f);
			});
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		private void StartDownload()
		{
			status = Status.Downloading;
			currentProgress = 0f;
			UpdateProgress(0f);
			MusicVocalAssetCacheInfoUpdater musicVocalAssetCacheInfoUpdater = new MusicVocalAssetCacheInfoUpdater();
			musicVocalAssetCacheInfoUpdater.AddCacheTargetMusicVocalId(bootData);
			musicVocalAssetCacheInfoUpdater.Save();
			MVSaveSettingUtility.AddMVCache(bootData);
			StartDownloadAsync(gameObject.GetCancellationTokenOnDestroy()).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid StartDownloadAsync(global::System.Threading.CancellationToken ct)
		{
			bool isDownloadFinish = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(BootAssetUtility.GetPrePreDownloadAssetBundleNameList(bootData), OnPreDownloadProgress, (AssetBundleManager.DownloadInfo x) =>
			{
				isDownloadFinish = true;
			}, OnDownloadError, 4);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isDownloadFinish, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			ct.ThrowIfCancellationRequested();
			isDownloadFinish = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(BootAssetUtility.GetPreDownloadAssetBundleNameList(bootData), OnPreDownloadProgress, (AssetBundleManager.DownloadInfo x) =>
			{
				isDownloadFinish = true;
			}, OnDownloadError, 4);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isDownloadFinish, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			ct.ThrowIfCancellationRequested();
			BootDataBase bootDataBase = bootData;
			LiveBootDataBase liveBootData;
			if (bootDataBase != null)
			{
				liveBootData = bootDataBase as LiveBootDataBase;
				if (bootDataBase is LiveBootDataBase)
				{
				}
			}
			else
			{
				liveBootData = null;
			}
			if (liveBootData != null)
			{
				BootDataBase bootDataBase2 = bootData;
				if (bootDataBase2 != null && bootDataBase2 is FreeLiveBootData)
				{
					FreeLiveBootData freeLiveBootData = bootDataBase2 as FreeLiveBootData;
					if (!string.IsNullOrEmpty(freeLiveBootData.CustomMusicScorePath) && !(await DownloadCustomMusicScoreAsync(freeLiveBootData, ct)))
					{
						FinishCustomMusicScoreDownloadCancel();
						return;
					}
				}
				int[] childIds = new int[0];
				LiveBootDataBase liveBootDataBase = liveBootData;
				if (liveBootDataBase.MusicCategory == MusicCategory.mv)
				{
					childIds = AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(AssetBundleNames.GetMusicVideoDataBundleName(liveBootDataBase.MusicData.Music.id), "data", disposeAssetBundle: true).CutinInfo.ChildIds;
					liveBootDataBase = liveBootData;
				}
				CutInControlUtility.SetupCutInFlag(liveBootDataBase, childIds);
			}
			StartMainDownload();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> DownloadCustomMusicScoreAsync(FreeLiveBootData freeLiveBootData, global::System.Threading.CancellationToken ct)
		{
			bool result;
			while (true)
			{
				ct.ThrowIfCancellationRequested();
				
				global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter;
				try
				{
					
				}
				catch (global::System.Exception ex)
				{
					while (true)
					{
						global::System.Exception ex2 = ex;
						if (ex2 is global::System.ArgumentException)
						{
							if (ex2 != null)
							{
								bool flag = ex2 is global::System.ArgumentException;
								if (!flag)
								{
									throw new global::System.InvalidCastException();
								}
								if (!flag)
								{
									throw new global::System.InvalidCastException();
								}
							}
							global::CP.LogUtility.LogException(ex2 as global::System.ArgumentException);
							global::CP.LogUtility.LogError("カスタム譜面のダウンローダー初期化に失敗しました");
							awaiter = ShowCustomMusicScoreRetryDialogAsync(ct).GetAwaiter();
							if (awaiter.IsCompleted)
							{
								break;
							}
							await awaiter;
							continue;
						}
						throw ex2;
					}
					goto IL_00e6;
				}
				
				ct.ThrowIfCancellationRequested();
				
				
				result = true;
				break;
				IL_04a5:
				result = false;
				break;
				IL_00e6:
				if (!awaiter.GetResult())
				{
					goto IL_04a5;
				}
			}
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ShowCustomMusicScoreRetryDialogAsync(global::System.Threading.CancellationToken ct)
		{
			global::Cysharp.Threading.Tasks.UniTaskCompletionSource<bool> tcs = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<bool>();
			Common2ButtonDialog dialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_ERROR", "MSG_DOWNLOAD_ERROR", "WORD_RETRY", "WORD_CANCEL", () =>
			{
				tcs.TrySetResult(result: true);
			}, () =>
			{
				tcs.TrySetResult(result: false);
			}, DisplayLayerType.Layer_Overlay);
			try
			{
				return await tcs.Task.AttachExternalCancellation(ct);
			}
			finally
			{
				if (dialog != null)
				{
					Common2ButtonDialog common2ButtonDialog = dialog;
					if ((uint)common2ButtonDialog.CurrentState >> 1 << 1 != 4)
					{
						common2ButtonDialog.Close();
					}
				}
			}
		}

		private void FinishCustomMusicScoreDownloadCancel()
		{
			status = Status.Error;
			
			RevertLoadingViewChanges();
			ReturnScreen(null);
			OnFinishedDownloadError?.Invoke();
		}

		private void RevertLoadingViewChanges()
		{
			if (((global::UnityEngine.RenderMode?)originalGaugeCanvasRenderMode).HasValue)
			{
				global::UnityEngine.Canvas component = gaugeAnimation.GetComponent<global::UnityEngine.Canvas>();
				if (component != null)
				{
					component.renderMode = originalGaugeCanvasRenderMode.Value;
				}
				originalGaugeCanvasRenderMode = null;
			}
			background.gameObject.SetActive(value: true);
			int num = global::DG.Tweening.DOTween.Kill(whiteOutImage);
			whiteOutImage.Alpha = 0f;
		}

		/// <summary>SekaiMV: what the stage is built from.</summary>
		private global::System.Collections.Generic.List<string> stageBundles;

		private void StartMainDownload()
		{
			currentProgress = 0f;
			UpdateProgress(0f);
			MusicVocalAssetCacheInfoUpdater musicVocalAssetCacheInfoUpdater = new MusicVocalAssetCacheInfoUpdater();
			musicVocalAssetCacheInfoUpdater.AddCacheTargetMusicVocalId(bootData);
			musicVocalAssetCacheInfoUpdater.Save();
			global::System.Collections.Generic.List<string> downloadAssetBundleNameList = BootAssetUtility.GetDownloadAssetBundleNameList(bootData);
			stageBundles = downloadAssetBundleNameList;
			MVSaveSettingUtility.AddMVCache(bootData);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(downloadAssetBundleNameList) >= 1)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(downloadAssetBundleNameList, OnMainDownloadProgress, OnMainDownloadFinished, OnDownloadError, 4);
			}
			else
			{
				Finish();
			}
		}

		private void OnPreDownloadProgress(AssetBundleManager.DownloadInfo info)
		{
		}

		private void OnPreDownloadFinished(AssetBundleManager.DownloadInfo info)
		{
			StartMainDownload();
		}

		private void OnMainDownloadProgress(AssetBundleManager.DownloadInfo info)
		{
			float num = currentProgress;
			float allProgress = info.AllProgress;
			if (num < allProgress)
			{
				UpdateProgress(allProgress);
				retryCount = 0;
			}
		}

		private void OnMainDownloadFinished(AssetBundleManager.DownloadInfo info)
		{
			Finish();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Finish()
		{
			status = Status.Success;
			UpdateProgress(1f);
			if (bootData is LiveBootDataBase liveBootData && liveBootData.LiveModelData?.Members != null)
			{
				// SekaiMV: borrowed hair is fitted and dyed behind the loading screen, not when the stage is built.
				await global::Sekai.MVPlayer.MVHairSwapper.PrepareAsync(liveBootData.LiveModelData.Members);
			}
			if (stageBundles != null)
			{
				// SekaiMV: likewise the desktop conversion a first play needs; left to the stage, the picture stands still for it.
				await global::ReSekai.ReSekaiBundlePatcher.PrepareAsync(global::Sekai.MVPlayer.MVCdn.GetStoragePaths(stageBundles),
					(done, total) => UpdateProgress((float)done / total), this.GetCancellationTokenOnDestroy());
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => background.CurrentStatus == SekaiBG.Status.Show);
			if ((uint)(global::Sekai.Core.EntryPoint.PlayMode + -5) < 2u)
			{
				global::CP.SystemUtility.SafeCallback(OnFinished);
			}
			else
			{
				NextScene();
			}
		}

		private void NextScene()
		{
			{
				StartTransition(OnFinishTransitionFadeOut);
			}
		}

		private global::System.Collections.IEnumerator WaitTutorialTransition()
		{
			float t = 0f;
			while (LiveTransitioner.Exists)
			{
				float num = t;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				t = num + deltaTime;
				if (num + deltaTime > 5f)
				{
					break;
				}
				yield return null;
			}
			ScreenManager.Instance.FadeOut(0f, 1f, OnFinishTransitionFadeOut);
		}

		private void OnFinishTransitionFadeOut()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Core);
			global::CP.SystemUtility.SafeCallback(OnFinished);
		}

		private void OnDownloadError(AssetBundleManager.DownloadInfo info)
		{
			if (status == Status.Error)
			{
				return;
			}
			int num = retryCount;
			retryCount = num + 1;
			AssetBundleManager.DownloadInfo downloadInfo = info;
			if (num + 1 > RetryCountMax)
			{
				UIUtility.ShowDownloadErrorDialog(downloadInfo, () =>
				{
					FinishDownloadError(info);
				});
			}
			else
			{
				StartCoroutine(OnDownloadRetry(downloadInfo));
			}
		}

		private void FinishDownloadError(AssetBundleManager.DownloadInfo info)
		{
			status = Status.Error;
			info.ErrorAction = AssetBundleManager.DownloadErrorAction.Cancel;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StopDownloadCoroutine();
			
			if ((uint)(global::Sekai.Core.EntryPoint.PlayMode + -5) <= 1u)
			{
				
			}
			else
			{
				ReturnScreen(null);
			}
			OnFinishedDownloadError?.Invoke();
		}

		private global::System.Collections.IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo info)
		{
			yield return StartCoroutine(global::CP.SystemUtility.WaitForSeconds(RetryWaitTime));
			info.ErrorAction = AssetBundleManager.DownloadErrorAction.Retry;
		}
	}
}
