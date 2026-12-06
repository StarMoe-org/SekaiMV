using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai
{
	public sealed class ScreenshotController
	{
		private const string SCREEN_SHOT_COPY_SHADER = "Hidden/Sekai/ScreenShotCopy";

		private readonly global::UnityEngine.Camera _camera;

		private readonly global::UnityEngine.Material _screenshotCopyMaterial;

		private bool _isEndFrameRendering;

		public ScreenshotController(global::UnityEngine.Camera camera)
		{
			_camera = camera;
			_screenshotCopyMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial("Hidden/Sekai/ScreenShotCopy");
		}

		public async global::Cysharp.Threading.Tasks.UniTask TakeScreenshotAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.RenderTexture rt = global::UnityEngine.RenderTexture.GetTemporary(global::UnityEngine.Screen.width, global::UnityEngine.Screen.height, 24, global::UnityEngine.RenderTextureFormat.ARGB32);
			_camera.targetTexture = rt;
			_camera.Render();
			_camera.targetTexture = null;
			if (!(await WaitEndFrameRendering(ct)))
			{
				return;
			}
			global::UnityEngine.RenderTexture renderTexture = rt;
			global::UnityEngine.Graphics.Blit(renderTexture, renderTexture, _screenshotCopyMaterial);
			byte[] data = await ScreenShotUtility.EncodeToPNGAsync(await ScreenShotUtility.ReadbackFromRenderTextureAsync(rt, ct), (uint)rt.width, (uint)rt.height);
			bool isSaving = true;
			try
			{
				ScreenShotUtility.SaveToNativeGallery(data, () =>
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
			global::UnityEngine.RenderTexture.ReleaseTemporary(rt);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> WaitEndFrameRendering(global::System.Threading.CancellationToken ct)
		{
			_isEndFrameRendering = false;
			global::UnityEngine.Rendering.RenderPipelineManager.endFrameRendering += OnEndFrameRendering;
			if (global::ReSekai.ReSekaiWeb.Active)
			{
				// ReSekai web: no thread pool on the page, wait frame by frame.
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _isEndFrameRendering || ct.IsCancellationRequested);
				global::UnityEngine.Rendering.RenderPipelineManager.endFrameRendering -= OnEndFrameRendering;
				return _isEndFrameRendering;
			}
			await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool();
			bool result;
			while (true)
			{
				if (!_isEndFrameRendering)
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
			_isEndFrameRendering = true;
		}
	}
}
