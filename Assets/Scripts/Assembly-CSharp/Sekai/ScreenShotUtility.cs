using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace Sekai
{
	public static class ScreenShotUtility
	{
		

		public static void ShowPermissionDeniedDialog(global::System.Action onCloseDialog = null)
		{
			
		}

		private static void ShowPermissionDeniedDialogWithOpenSetting(global::System.Action onCloseDialog = null)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "TITLE_PERMISSION_NOT_GRANTED", "MSG_ALBUM_PERMISSION_NOT_GRANTED", "WORD_OPEN_WINDOW", "WORD_CANCEL", () =>
			{
				
				onCloseDialog?.Invoke();
			}, onCloseDialog);
		}

		private static void ShowPermissionDeniedDialogWithOpenSettingAndReason(global::System.Action onCloseDialog = null)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "TITLE_PERMISSION_NOT_GRANTED", "MSG_ALBUM_PERMISSION_NOT_GRANTED_WITH_REASON_ANDROID", "WORD_OK", onCloseDialog);
		}

		private static void ShowPermissionDeniedDialogWithoutOpenSetting(global::System.Action onCloseDialog = null)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "TITLE_PERMISSION_NOT_GRANTED", "MSG_ALBUM_PERMISSION_NOT_GRANTED", "WORD_CANCEL", onCloseDialog);
		}

		public static void ShowPermissionAskDialog(global::System.Action onGranted, global::System.Action onDenied)
		{
			ApplicationLocalSettings localData = ApplicationLocalSettings.LoadFromStorage();
			if (localData.ScreenShotReadedDesc)
			{
				global::System.Action action;
				{
					action = onDenied;
					if (action == null)
					{
						return;
					}
				}
				action();
				return;
			}
			ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_VIRTUAL_LIVE_SCREEN_SHOT_REQUIRED_RESON_TITLE", "MSG_VIRTUAL_LIVE_SCREEN_SHOT_REQUIRED_RESON", "WORD_OK", null).OnClose += () =>
			{
				global::System.Action action2;
				{
					action2 = onDenied;
					if (action2 != null)
					{
						goto IL_007a;
					}
				}
				IL_0089:
				ApplicationLocalSettings applicationLocalSettings = localData;
				applicationLocalSettings.ScreenShotReadedDesc = true;
				ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
				return;
				IL_007a:
				action2();
				goto IL_0089;
			};
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> ConvertToTexture2DFromRenderTexture(global::UnityEngine.RenderTexture source)
		{
			global::UnityEngine.Texture2D result = new global::UnityEngine.Texture2D(source.width, source.height, global::UnityEngine.TextureFormat.RGBA32, mipChain: false);
			global::UnityEngine.Texture2D result2;
			if (!global::UnityEngine.SystemInfo.supportsAsyncGPUReadback)
			{
				global::UnityEngine.RenderTexture.active = source;
				result.ReadPixels(new global::UnityEngine.Rect(0f, 0f, source.width, source.height), 0, 0);
				global::UnityEngine.RenderTexture.active = null;
			}
			else
			{
				global::UnityEngine.Rendering.AsyncGPUReadbackRequest asyncGPUReadbackRequest = await global::UnityEngine.Rendering.AsyncGPUReadback.Request(source, 0, global::UnityEngine.TextureFormat.RGBA32);
				if (asyncGPUReadbackRequest.hasError)
				{
					global::CP.LogUtility.LogError("AsyncGPUReadback has error");
					result2 = null;
					return result2;
				}
				result.LoadRawTextureData(asyncGPUReadbackRequest.GetData<global::UnityEngine.Color32>());
			}
			result.Apply();
			result2 = result;
			return result2;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<byte[]> ReadbackFromRenderTextureAsync(global::UnityEngine.RenderTexture renderTexture, global::System.Threading.CancellationToken ct)
		{
			byte[] result;
			if (global::UnityEngine.SystemInfo.supportsAsyncGPUReadback)
			{
				global::UnityEngine.Rendering.AsyncGPUReadbackRequest request = global::UnityEngine.Rendering.AsyncGPUReadback.Request(renderTexture);
				if (!global::ReSekai.ReSekaiWeb.Active) await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool(); // ReSekai web: no thread pool on the page
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => request.done, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
				if (!request.hasError)
				{
					using (global::Unity.Collections.NativeArray<byte> nativeArray = request.GetData<byte>())
					{
						result = nativeArray.ToArray();
					}
					return result;
				}
			}
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(renderTexture.width, renderTexture.height, global::UnityEngine.TextureFormat.RGBA32, mipChain: false);
			global::UnityEngine.RenderTexture.active = renderTexture;
			texture2D.ReadPixels(new global::UnityEngine.Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
			global::UnityEngine.RenderTexture.active = null;
			result = texture2D.GetRawTextureData();
			UnityEngine.Object.Destroy(texture2D);
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Unity.Collections.NativeArray<byte>> ReadbackFromRenderTextureNativeAsync(global::UnityEngine.RenderTexture renderTexture, global::System.Threading.CancellationToken ct)
		{
			global::Unity.Collections.NativeArray<byte> result;
			if (global::UnityEngine.SystemInfo.supportsAsyncGPUReadback)
			{
				global::UnityEngine.Rendering.AsyncGPUReadbackRequest request = global::UnityEngine.Rendering.AsyncGPUReadback.Request(renderTexture);
				if (!global::ReSekai.ReSekaiWeb.Active) await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool(); // ReSekai web: no thread pool on the page
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => request.done, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
				if (!request.hasError)
				{
					result = request.GetData<byte>();
					return result;
				}
			}
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(renderTexture.width, renderTexture.height, global::UnityEngine.TextureFormat.RGBA32, mipChain: false);
			global::UnityEngine.RenderTexture.active = renderTexture;
			texture2D.ReadPixels(new global::UnityEngine.Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
			global::UnityEngine.RenderTexture.active = null;
			result = texture2D.GetRawTextureData<byte>();
			UnityEngine.Object.Destroy(texture2D);
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<byte[]> EncodeToPNGAsync(byte[] bytes, uint width, uint height)
		{
			if (!global::ReSekai.ReSekaiWeb.Active) await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool(); // ReSekai web: no thread pool on the page
			byte[] encodeBytes = global::UnityEngine.ImageConversion.EncodeArrayToPNG(bytes, global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(global::UnityEngine.TextureFormat.RGBA32, false), width, height);
			await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
			return encodeBytes;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Unity.Collections.NativeArray<byte>> EncodeToPNGAsync(global::Unity.Collections.NativeArray<byte> bytes, uint width, uint height, bool runOnThreadPool = true)
		{
			if (runOnThreadPool)
			{
				if (!global::ReSekai.ReSekaiWeb.Active) await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool(); // ReSekai web: no thread pool on the page
			}
			global::Unity.Collections.NativeArray<byte> nativeArray;
			object obj;
			try
			{
				nativeArray = global::UnityEngine.ImageConversion.EncodeNativeArrayToPNG(bytes, global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(global::UnityEngine.TextureFormat.RGBA32, false), width, height);
				bool flag = runOnThreadPool;
				global::Unity.Collections.NativeArray<byte> encodeBytes = nativeArray;
				if (flag)
				{
					await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
					nativeArray = encodeBytes;
					return nativeArray;
				}
			}
			catch (global::System.Exception ex)
			{
				while (true)
				{
					obj = ex;
					if (!runOnThreadPool)
					{
						break;
					}
					global::Cysharp.Threading.Tasks.SwitchToMainThreadAwaitable.Awaiter awaiter = global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						await awaiter;
						continue;
					}
					awaiter.GetResult();
					goto IL_03bc;
				}
				goto IL_03bc;
			}
			return nativeArray;
			IL_03bc:
			object obj2 = obj;
			if (obj2 != null && obj2 is global::System.Exception)
			{
				global::System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(obj2 as global::System.Exception).Throw();
				/*Error near IL_0433: leave MoveNext - await not detected correctly*/;
			}
			throw (global::System.Exception)obj2;
		}

		public static void SaveToNativeGallery(byte[] data, global::System.Action onSuccess, global::System.Action onError)
		{
			
		}

		public static void SaveToNativeGallery(global::Unity.Collections.NativeArray<byte> data, global::System.Action onSuccess, global::System.Action onError, int bufferSize = 1)
		{
			try
			{
				
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError("Failed to save image to gallery: " + ex.Message + "\n" + ex.StackTrace);
				onError?.Invoke();
			}
		}

		public static global::UnityEngine.Texture2D Resize(global::UnityEngine.Texture2D source, int newWidth, int newHeight)
		{
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(newWidth, newHeight, source.format, mipChain: false);
			int width = source.width;
			int height = source.height;
			if (newHeight >= 1)
			{
				int num = 0;
				while (true)
				{
					if (newWidth >= 1)
					{
						int num2 = 0;
						while (true)
						{
							int width2 = source.width;
							int height2 = source.height;
							int num3;
							if ((float)width / (float)newWidth * (float)num2 == float.PositiveInfinity)
							{
								num3 = int.MinValue;
							}
							else
							{
								float num4 = (float)width / (float)newWidth * (float)num2;
								num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
							}
							int x;
							if (num3 < 0)
							{
								x = 0;
							}
							else
							{
								int num5;
								if ((float)width / (float)newWidth * (float)num2 == float.PositiveInfinity)
								{
									num5 = int.MinValue;
								}
								else
								{
									float num6 = (float)width / (float)newWidth * (float)num2;
									num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
								}
								if (num5 > width2 + -1)
								{
									x = width2 + -1;
								}
								else if ((float)width / (float)newWidth * (float)num2 == float.PositiveInfinity)
								{
									x = int.MinValue;
								}
								else
								{
									float num7 = (float)width / (float)newWidth * (float)num2;
									x = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
								}
							}
							int num8;
							if ((float)height / (float)newHeight * (float)num == float.PositiveInfinity)
							{
								num8 = int.MinValue;
							}
							else
							{
								float num9 = (float)height / (float)newHeight * (float)num;
								num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
							}
							int y;
							if (num8 < 0)
							{
								y = 0;
							}
							else
							{
								int num10;
								if ((float)height / (float)newHeight * (float)num == float.PositiveInfinity)
								{
									num10 = int.MinValue;
								}
								else
								{
									float num11 = (float)height / (float)newHeight * (float)num;
									num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
								}
								if (num10 > height2 + -1)
								{
									y = height2 + -1;
								}
								else if ((float)height / (float)newHeight * (float)num == float.PositiveInfinity)
								{
									y = int.MinValue;
								}
								else
								{
									float num12 = (float)height / (float)newHeight * (float)num;
									y = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
								}
							}
							texture2D.SetPixel(num2, num, source.GetPixel(x, y));
							if (newWidth == num2 + 1)
							{
								break;
							}
							num2++;
						}
					}
					if (num + 1 == newHeight)
					{
						break;
					}
					num++;
				}
				texture2D.Apply();
				return texture2D;
			}
			texture2D.Apply();
			return texture2D;
		}

		public static global::UnityEngine.Texture2D CropTexture([global::JetBrains.Annotations.NotNullAttribute] global::UnityEngine.Texture2D originalTexture, int offsetX, int offsetY, int width, int height)
		{
			global::UnityEngine.RenderTexture renderTexture = (global::UnityEngine.RenderTexture.active = global::UnityEngine.RenderTexture.GetTemporary(originalTexture.width, originalTexture.height, 24, global::UnityEngine.RenderTextureFormat.ARGB32));
			global::UnityEngine.Graphics.Blit(originalTexture, renderTexture);
			int width2 = originalTexture.width;
			int height2 = originalTexture.height;
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(width, height, global::UnityEngine.TextureFormat.RGBA32, mipChain: false);
			texture2D.ReadPixels(new global::UnityEngine.Rect((offsetX >= 0) ? ((width2 - width >= offsetX) ? offsetX : (width2 - width)) : 0, ((height + offsetY >= 0) ? ((height + offsetY <= height2) ? (height + offsetY) : height2) : 0) - height, width, height), 0, 0);
			texture2D.Apply();
			global::UnityEngine.RenderTexture.active = null;
			global::UnityEngine.RenderTexture.ReleaseTemporary(renderTexture);
			UnityEngine.Object.Destroy(originalTexture);
			return texture2D;
		}

		public static void SaveToDesktop(byte[] data, global::System.Action onSuccess, global::System.Action onError)
		{
			onError?.Invoke();
		}

		public static void SaveToDesktop(global::Unity.Collections.NativeArray<byte> data, global::System.Action onSuccess, global::System.Action onError, int bufferSize = 1)
		{
			onError?.Invoke();
		}
	}
}
