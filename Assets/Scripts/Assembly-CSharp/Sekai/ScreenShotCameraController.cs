using System;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Core.Rendering;
using Sekai.Core.VirtualLive;
using Sekai.Extensions;
using Sekai.Live;
using Sekai.UI;

using Unity.Collections;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.Rendering;

namespace Sekai
{
	public class ScreenShotCameraController : global::UnityEngine.MonoBehaviour
	{
		public enum Type
		{
			OutGame,
			Lobby,
			VirtualLive,
			MV,
			StreamingLive
		}

		private const string SCREEN_SHOT_COPY_SHADER = "Hidden/Sekai/ScreenShotCopy";

		private const int RENDER_TEXTURE_ANTI_ALIASING = 1;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera _screenShotCamera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _screenShotButtonUI;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _screenShotButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		private global::UnityEngine.Transform _orbitLive3dCameraTr;

		private global::UnityEngine.Camera _orbitLive3dCamera;

		private global::UnityEngine.Transform _screenShotCamTr;

		private global::UnityEngine.RenderTexture _screenShotRenderTexture;

		private global::Sekai.Live.ScreenConfig.ScreenSize _screenShotRenderSize;

		private ScreenShotUxGenerator _screenShotUx;

		private bool _endFrameRendering;

		private bool _isDisableButton;

		private bool _isPlayingEffect;

		private global::UnityEngine.Material _screenShotCopyMaterial;

		private Type _type;

		private global::System.Action _onStartScreenShot;

		private global::System.Action _onEndScreenShot;

		private global::System.Action _onAskPermission;

		private global::System.Action _onDeniedPermission;

		private global::System.Action _onCloseDialog;

		private bool _isReduceBGMVolume;

		private byte[] _rawPixelBytes;

		public bool EnableScreenShot
		{
			get
			{
				return _screenShotButton.enabled;
			}
			set
			{
				_screenShotButton.enabled = value;
			}
		}

		public global::Sekai.UI.CustomButton ScreenShotButton => _screenShotButton;

		private bool _isExistCanvasGroup => _canvasGroup != null;

		public void Setup(Type type, ScreenShotUxGenerator screenShotUx, bool isReduceBGMVolume = false, global::System.Action onStartScreenShot = null, global::System.Action onEndScreenShot = null)
		{
			_screenShotUx = screenShotUx;
			_type = type;
			global::Sekai.UI.CustomButton screenShotButton = _screenShotButton;
			_isReduceBGMVolume = isReduceBGMVolume;
			screenShotButton.onClick.RemoveAllListeners();
			_screenShotButton.onClick.AddListener(OnClickScreenShotButton);
			global::System.Action onStartScreenShot2 = _onStartScreenShot;
			_isDisableButton = true;
			global::System.Delegate obj = global::System.Delegate.Combine(onStartScreenShot2, onStartScreenShot);
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				_onStartScreenShot = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				_onStartScreenShot = null;
			}
			global::System.Delegate obj2 = global::System.Delegate.Combine(_onEndScreenShot, onEndScreenShot);
			if (obj2 is not null)
			{
				if (!(obj2 is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				_onEndScreenShot = obj2 as global::System.Action;
				if (!(obj2 is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				_onEndScreenShot = null;
			}
		}

		public void Setup(Type type, global::UnityEngine.Camera screenShotCamera, ScreenShotUxGenerator screenShotUx)
		{
			_type = type;
			_screenShotCamera = screenShotCamera;
			_screenShotUx = screenShotUx;
			_screenShotCopyMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial("Hidden/Sekai/ScreenShotCopy");
			_screenShotButton.onClick.RemoveAllListeners();
			_screenShotButton.onClick.AddListener(OnClickScreenShotButton);
		}

		public void SetupVirtualLive(global::UnityEngine.Transform orbitCamTr, global::UnityEngine.Camera orbitCamera, ScreenShotUxGenerator screenShotUx)
		{
			_orbitLive3dCameraTr = orbitCamTr;
			_type = Type.VirtualLive;
			_screenShotCamera.enabled = false;
			_screenShotCamTr = _screenShotCamera.transform;
			_orbitLive3dCamera = orbitCamera;
			_screenShotUx = screenShotUx;
			global::Sekai.Live.ScreenConfig.ScreenSize screenSize = (_screenShotRenderSize = GetVirtualLiveScreenShotRenderSize());
			_screenShotRenderTexture = new global::UnityEngine.RenderTexture(screenSize.width, screenSize.height, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
			_screenShotRenderTexture.antiAliasing = 1;
			
			_screenShotCopyMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial("Hidden/Sekai/ScreenShotCopy");
			_screenShotButton.onClick.RemoveAllListeners();
			_screenShotButton.onClick.AddListener(OnClickScreenShotButton);
		}

		public void SetupStreamingLive(global::UnityEngine.Transform orbitCamTr, global::UnityEngine.Camera orbitCamera, ScreenShotUxGenerator screenShotUx)
		{
			_orbitLive3dCameraTr = orbitCamTr;
			_type = Type.StreamingLive;
			_screenShotCamera.enabled = false;
			_screenShotCamTr = _screenShotCamera.transform;
			_orbitLive3dCamera = orbitCamera;
			_screenShotUx = screenShotUx;
			global::Sekai.Live.ScreenConfig.ScreenSize screenSize = (_screenShotRenderSize = global::Sekai.Live.ScreenConfig.DefaultSize);
			_screenShotRenderTexture = new global::UnityEngine.RenderTexture(screenSize.width, screenSize.height, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
			_screenShotRenderTexture.antiAliasing = 1;
			_rawPixelBytes = new byte[(((_screenShotRenderSize.width & 0x3FFFFFFF) * (_screenShotRenderSize.height & 0x3FFFFFFF)) & 0x3FFFFFFF) << 2];
			_screenShotCopyMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial("Hidden/Sekai/ScreenShotCopy");
			_screenShotButton.onClick.RemoveAllListeners();
			_screenShotButton.onClick.AddListener(OnClickScreenShotButton);
		}

		public void SetupForMusicVideo(global::UnityEngine.Camera orbitCamera, ScreenShotUxGenerator screenShotUx, global::System.Action onAskPermission, global::System.Action onDeniedPermission, global::System.Action onCloseDialog)
		{
			_type = Type.MV;
			_orbitLive3dCameraTr = orbitCamera.transform;
			_screenShotCamTr = _screenShotCamera.transform;
			_screenShotCamera.enabled = false;
			_orbitLive3dCamera = orbitCamera;
			_screenShotUx = screenShotUx;
			_onAskPermission = onAskPermission;
			_onDeniedPermission = onDeniedPermission;
			_onCloseDialog = onCloseDialog;
			_screenShotRenderTexture = new global::UnityEngine.RenderTexture(UnityEngine.Device.Screen.width, UnityEngine.Device.Screen.height, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
			_screenShotRenderTexture.antiAliasing = 1;
			
			_screenShotCopyMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial("Hidden/Sekai/ScreenShotCopy");
			_screenShotButton.RemoveAllAndAddListener(OnClickScreenShotButton);
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}

		public void SetPosition(global::UnityEngine.Vector2 vector)
		{
			if (_rectTransform != null)
			{
				_rectTransform.anchoredPosition = vector;
			}
		}

		public void SetActiveScreenShotButton(bool isActive)
		{
			if (_isExistCanvasGroup)
			{
				if (isActive)
				{
					SetActive(active: true);
					_canvasGroup.alpha = 0f;
					_canvasGroup.DOFade(1f, 0.1f);
				}
				else
				{
					_canvasGroup.alpha = 1f;
					_canvasGroup.DOFade(0f, 0.1f).OnComplete(() =>
					{
						SetActive(active: false);
					});
				}
			}
			else
			{
				SetActive(isActive);
			}
		}

		private global::Sekai.Live.ScreenConfig.ScreenSize GetVirtualLiveScreenShotRenderSize()
		{
			
		 return default; }

		private global::Sekai.Live.ScreenConfig.ScreenSize GetStreamingLiveScreenShotRenderSize()
		{
			return global::Sekai.Live.ScreenConfig.DefaultSize;
		}

		private global::Sekai.Live.ScreenConfig.ScreenSize GetMusicVideoScreenShotRenderSize(MVQualityType mvQualityType)
		{
			return global::Sekai.Live.LiveConfig.GetRenderTextureSize(mvQualityType);
		}

		private void OnClickScreenShotButton()
		{
			
		}

		private void OnCloseDialog()
		{
			_onCloseDialog?.Invoke();
		}

		private async void TakeScreenShot()
		{
			_screenShotButton.interactable = false;
			_screenShotButtonUI.SetActive(!_isDisableButton);
			_onStartScreenShot?.Invoke();
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			UpdateBGMVolume(0f);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_PHOTO");
			if (_screenShotUx != null)
			{
				_isPlayingEffect = true;
				_screenShotUx.PlayUx(() =>
				{
					_isPlayingEffect = false;
				});
			}
			Type type = _type;
			if ((uint)type <= 4u)
			{
				switch (type)
				{
				case Type.StreamingLive:
					TakeScreenShotAsyncStreamingLive().Forget();
					break;
				case Type.MV:
					TakeScreenShotAsyncMusicVideo().Forget();
					break;
				case Type.VirtualLive:
					TakeScreenShotAsyncVirtualLive().Forget();
					break;
				case Type.Lobby:
					TakeScreenShotAsyncLobby().Forget();
					break;
				default:
					TakeScreenShotOutGame();
					break;
				}
			}
			else
			{
				global::System.Action onEndScreenShot = _onEndScreenShot;
				if (onEndScreenShot != null)
				{
					onEndScreenShot();
					type = _type;
				}
				global::CP.LogUtility.LogError($"ScreenShotCameraController > 無効なタイプ：{type}");
			}
		}

		private void TakeScreenShotOutGame()
		{
			global::System.Threading.CancellationToken cancellationTokenOnDestroy = gameObject.GetCancellationTokenOnDestroy();
			global::UnityEngine.Texture2D texture = global::UnityEngine.ScreenCapture.CaptureScreenshotAsTexture();
			SaveProcess(texture.EncodeToPNG(), OnFinished, cancellationTokenOnDestroy);
			void OnFinished()
			{
				UnityEngine.Object.Destroy(texture);
				_screenShotButtonUI.SetActive(value: true);
				_onEndScreenShot?.Invoke();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid TakeScreenShotAsyncLobby()
		{
			global::System.Threading.CancellationToken ct = gameObject.GetCancellationTokenOnDestroy();
			global::UnityEngine.RenderTexture rt = global::UnityEngine.RenderTexture.GetTemporary(UnityEngine.Screen.width, UnityEngine.Screen.height, 24, global::UnityEngine.RenderTextureFormat.ARGB32);
			global::UnityEngine.RenderTexture targetTexture = _screenShotCamera.targetTexture;
			_screenShotCamera.targetTexture = rt;
			_screenShotCamera.Render();
			_screenShotCamera.targetTexture = targetTexture;
			if (await WaitEndFrameRendering(ct))
			{
				global::UnityEngine.RenderTexture renderTexture = rt;
				global::UnityEngine.Graphics.Blit(renderTexture, renderTexture, _screenShotCopyMaterial);
				SaveProcess(await ScreenShotUtility.EncodeToPNGAsync(await ScreenShotUtility.ReadbackFromRenderTextureAsync(rt, ct), (uint)rt.width, (uint)rt.height), OnFinished, ct);
			}
			else
			{
				OnFinished();
			}
			void OnFinished()
			{
				global::UnityEngine.RenderTexture.ReleaseTemporary(rt);
				_screenShotButton.SetActive(isActive: true);
				_onEndScreenShot?.Invoke();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid TakeScreenShotAsyncVirtualLive()
		{
			global::System.Threading.CancellationToken ct = gameObject.GetCancellationTokenOnDestroy();
			_screenShotCamera.enabled = true;
			global::UnityEngine.Camera orbitLive3dCamera = _orbitLive3dCamera;
			_screenShotCamera.fieldOfView = orbitLive3dCamera.fieldOfView;
			global::UnityEngine.Transform orbitLive3dCameraTr = _orbitLive3dCameraTr;
			_screenShotCamTr.position = orbitLive3dCameraTr.position;
			global::UnityEngine.Transform orbitLive3dCameraTr2 = _orbitLive3dCameraTr;
			_screenShotCamTr.rotation = orbitLive3dCameraTr2.rotation;
			global::UnityEngine.Transform orbitLive3dCameraTr3 = _orbitLive3dCameraTr;
			_screenShotCamTr.localScale = orbitLive3dCameraTr3.localScale;
			if (await WaitEndFrameRendering(ct))
			{
				global::UnityEngine.RenderTexture screenShotRenderTexture = _screenShotRenderTexture;
				global::UnityEngine.Graphics.Blit(screenShotRenderTexture, screenShotRenderTexture, _screenShotCopyMaterial);
				uint width = (uint)_screenShotRenderTexture.width;
				uint height = (uint)_screenShotRenderTexture.height;
				byte[] bytes = await ScreenShotUtility.ReadbackFromRenderTextureAsync(_screenShotRenderTexture, ct);
				_screenShotCamera.enabled = false;
				_screenShotRenderTexture.Release();
				SaveProcess(await ScreenShotUtility.EncodeToPNGAsync(bytes, width, height), OnFinished, ct).Forget();
			}
			else
			{
				OnFinished();
			}
			void OnFinished()
			{
				_screenShotRenderTexture.Release();
				_screenShotButton.SetActive(isActive: true);
				_onEndScreenShot?.Invoke();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid TakeScreenShotAsyncStreamingLive()
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.Core.Rendering.RenderConfig).TypeHandle);
			if (global::Sekai.Core.Rendering.RenderConfig.UseSekaiRP)
			{
				global::System.Threading.CancellationToken ct = gameObject.GetCancellationTokenOnDestroy();
				global::UnityEngine.Rendering.RenderPipeline currentPipeline = global::UnityEngine.Rendering.RenderPipelineManager.currentPipeline;
				if (currentPipeline != null && currentPipeline is global::Sekai.Core.Rendering.SekaiRenderPipelineInstance)
				{
					global::Sekai.Core.Rendering.SekaiRenderPipelineInstance sekaiRenderPipelineInstance = currentPipeline as global::Sekai.Core.Rendering.SekaiRenderPipelineInstance;
					if (!sekaiRenderPipelineInstance.disposed)
					{
						sekaiRenderPipelineInstance.TakeScreenShot(_screenShotRenderTexture);
						if (await WaitEndFrameRendering(ct))
						{
							global::Unity.Collections.NativeArray<byte> nativeArray = await ScreenShotUtility.ReadbackFromRenderTextureNativeAsync(_screenShotRenderTexture, ct);
							int length = nativeArray.Length;
							byte[] rawPixelBytes = _rawPixelBytes;
							if (length == rawPixelBytes.Length)
							{
								nativeArray.CopyTo(rawPixelBytes);
								_screenShotCamera.enabled = false;
								_screenShotRenderTexture.Release();
								SaveProcess(await ScreenShotUtility.EncodeToPNGAsync(_rawPixelBytes, (uint)_screenShotRenderTexture.width, (uint)_screenShotRenderTexture.height), OnFinished, ct).Forget();
							}
							else
							{
								global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"nativeArray.Length: {length} != _bytes.Length: {_rawPixelBytes.Length}");
								OnFinished();
							}
						}
						else
						{
							OnFinished();
						}
						return;
					}
				}
				OnFinished();
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "SekaiRPが有効でない場合、StreamingLiveのスクリーンショット撮影はサポートされていません。");
				_onEndScreenShot?.Invoke();
			}
			void OnFinished()
			{
				_screenShotCamera.enabled = false;
				_screenShotRenderTexture.Release();
				_screenShotButton.SetActive(isActive: true);
				_onEndScreenShot?.Invoke();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid TakeScreenShotAsyncMusicVideo()
		{
			global::System.Threading.CancellationToken ct = gameObject.GetCancellationTokenOnDestroy();
			_screenShotCamera.enabled = true;
			global::UnityEngine.Camera orbitLive3dCamera = _orbitLive3dCamera;
			_screenShotCamera.fieldOfView = orbitLive3dCamera.fieldOfView;
			global::UnityEngine.Camera orbitLive3dCamera2 = _orbitLive3dCamera;
			_screenShotCamera.orthographicSize = orbitLive3dCamera2.orthographicSize;
			global::UnityEngine.Transform orbitLive3dCameraTr = _orbitLive3dCameraTr;
			_screenShotCamTr.position = orbitLive3dCameraTr.position;
			global::UnityEngine.Transform orbitLive3dCameraTr2 = _orbitLive3dCameraTr;
			_screenShotCamTr.rotation = orbitLive3dCameraTr2.rotation;
			global::UnityEngine.Transform orbitLive3dCameraTr3 = _orbitLive3dCameraTr;
			_screenShotCamTr.localScale = orbitLive3dCameraTr3.localScale;
			if (await WaitEndFrameRendering(ct))
			{
				try
				{
					uint width = (uint)_screenShotRenderTexture.width;
					uint height = (uint)_screenShotRenderTexture.height;
					byte[] bytes = await ScreenShotUtility.ReadbackFromRenderTextureAsync(_screenShotRenderTexture, ct);
					_screenShotRenderTexture.Release();
					_screenShotCamera.enabled = false;
					SaveProcess(await ScreenShotUtility.EncodeToPNGAsync(bytes, width, height), OnFinishedScreenShotMusicVideo, ct).Forget();
				}
				catch (global::System.Exception exception)
				{
					OnFinishedScreenShotMusicVideo();
					global::CP.LogUtility.LogException(exception);
				}
			}
			else
			{
				OnFinishedScreenShotMusicVideo();
			}
		}

		private void OnFinishedScreenShot(global::UnityEngine.RenderTexture rt)
		{
			rt.Release();
			_screenShotCamera.enabled = false;
			_screenShotButton.SetActive(isActive: true);
			_onEndScreenShot?.Invoke();
		}

		private void OnFinishedScreenShotMusicVideo()
		{
			_screenShotRenderTexture.Release();
			_screenShotCamera.enabled = false;
			_screenShotButton.SetActive(isActive: true);
			_onEndScreenShot?.Invoke();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> WaitEndFrameRendering(global::System.Threading.CancellationToken ct)
		{
			_endFrameRendering = false;
			global::UnityEngine.Rendering.RenderPipelineManager.endFrameRendering += OnEndFrameRendering;
			if (global::ReSekai.ReSekaiWeb.Active)
			{
				// ReSekai web: no thread pool on the page, wait frame by frame.
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _endFrameRendering || ct.IsCancellationRequested);
				global::UnityEngine.Rendering.RenderPipelineManager.endFrameRendering -= OnEndFrameRendering;
				return _endFrameRendering;
			}
			await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool();
			bool result;
			while (true)
			{
				if (!_endFrameRendering)
				{
					if (!ct.IsCancellationRequested)
					{
						continue;
					}
					await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
					global::UnityEngine.Rendering.RenderPipelineManager.endFrameRendering -= OnEndFrameRendering;
					result = false;
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
				global::UnityEngine.Rendering.RenderPipelineManager.endFrameRendering -= OnEndFrameRendering;
				result = true;
				break;
			}
			return result;
		}

		private void OnEndFrameRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera[] cameras)
		{
			_endFrameRendering = true;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SaveProcess(byte[] encodeBytes, global::System.Action onFinished, global::System.Threading.CancellationToken ct)
		{
			bool isSaving = true;
			try
			{
				ScreenShotUtility.SaveToNativeGallery(encodeBytes, () =>
				{
					isSaving = false;
				}, () =>
				{
					isSaving = false;
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => isSaving, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
			catch (global::System.Exception)
			{
			}
			onFinished?.Invoke();
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _isPlayingEffect, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			_screenShotButton.interactable = true;
			UpdateBGMVolume(1f);
		}

		private void UpdateBGMVolume(float volume)
		{
			if (_isReduceBGMVolume)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetAisacVolumeBGM(volume);
			}
		}

		private void OnDestroy()
		{
			if (_screenShotRenderTexture != null)
			{
				_screenShotRenderTexture.Release();
			}
			if (_screenShotCopyMaterial != null)
			{
				UnityEngine.Object.Destroy(_screenShotCopyMaterial);
			}
		}
	}
}
