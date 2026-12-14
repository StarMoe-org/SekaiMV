using System;
using System.Collections;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace ReSekai
{
	/// <summary>Captures the MV camera, never the HUD. Only rendering borrows the live camera and engine time.</summary>
	public class ReSekaiScreenshot : MonoBehaviour
	{
		public enum ImageFormat { Png = 0, Jpg = 1 }
		public enum ResolutionPreset { MatchRecord = 0, MatchPreview = 1, P1080 = 2, P1440 = 3, Uhd4K = 4, Uhd8K = 5 }

		public static readonly string[] ResolutionLabels = { "同录制", "同观看", "1080p", "1440p", "4K", "8K" };
		public static readonly string[] FormatLabels = { "PNG", "JPG" };
		public static readonly string[] QualitySourceLabels = { "录制画质", "观看画质" };
		private const string PrefFormat = "SCREENSHOT_FORMAT";
		private const string PrefPng16 = "SCREENSHOT_PNG16";
		private const string PrefUseRecordQuality = "SCREENSHOT_USE_RECORD_QUALITY";
		private const string PrefResolution = "SCREENSHOT_RESOLUTION";

		private IReSekaiPlayer player;
		private RenderTexture captureTarget;
		private AsyncGPUReadbackRequest request;
		private bool reading;

		public bool IsBusy { get; private set; }
		public bool IsCapturingRenderTarget { get; private set; }
		public string LastResult { get; private set; } = string.Empty;
		public string LastOutputPath { get; private set; } = string.Empty;
		public bool LastSucceeded { get; private set; }
		public event Action<bool, string> Completed;
		public static string OutputRoot => ReSekaiPaths.Pictures;

		public ImageFormat Format
		{
			get => (ImageFormat)Mathf.Clamp(PlayerPrefs.GetInt(PrefFormat, 0), 0, FormatLabels.Length - 1);
			set { if (Format != value) SavePref(PrefFormat, (int)value); }
		}

		public bool Png16
		{
			get => PlayerPrefs.GetInt(PrefPng16, 0) != 0;
			set { if (Png16 != value) SavePref(PrefPng16, value ? 1 : 0); }
		}

		public bool UseRecordQuality
		{
			get => PlayerPrefs.GetInt(PrefUseRecordQuality, 1) != 0;
			set { if (UseRecordQuality != value) SavePref(PrefUseRecordQuality, value ? 1 : 0); }
		}

		public ResolutionPreset Resolution
		{
			get => (ResolutionPreset)Mathf.Clamp(PlayerPrefs.GetInt(PrefResolution, 0), 0, ResolutionLabels.Length - 1);
			set { if (Resolution != value) SavePref(PrefResolution, (int)value); }
		}

		private static void SavePref(string key, int value)
		{
			PlayerPrefs.SetInt(key, value);
			PlayerPrefs.Save();
		}

		public void Setup(IReSekaiPlayer owner) => player = owner;

		public Vector2Int ResolveTargetSize()
		{
			Vector2Int size = Vector2Int.zero;
			switch (Resolution)
			{
				case ResolutionPreset.MatchRecord:
					ReSekaiOfflineRecorder rec = player?.Recorder;
					if (rec != null) size = new Vector2Int(rec.Width, rec.Height);
					break;
				case ResolutionPreset.MatchPreview: size = player?.CurrentOutputSize ?? Vector2Int.zero; break;
				case ResolutionPreset.P1080: return new Vector2Int(1920, 1080);
				case ResolutionPreset.P1440: return new Vector2Int(2560, 1440);
				case ResolutionPreset.Uhd4K: return new Vector2Int(3840, 2160);
				case ResolutionPreset.Uhd8K: return new Vector2Int(7680, 4320);
			}
			return size.x >= 16 && size.y >= 16 ? new Vector2Int(size.x & ~1, size.y & ~1) : new Vector2Int(1920, 1080);
		}

		public ReSekaiQualityProfile ResolveWantedQuality() => UseRecordQuality ? ReSekaiRenderQuality.Record : ReSekaiRenderQuality.Preview;

		public bool Capture(Action<bool, string> onDone = null)
		{
			if (IsBusy || !isActiveAndEnabled || player == null || player.Phase != ReSekaiPlayerPhase.Ready || player.IsRecorderBusy) return false;
			IsBusy = true;
			StartCoroutine(CaptureRoutine(onDone));
			return true;
		}

		// As in the recorder, drive the iterator explicitly so failures on either side of a yield are reported.
		private IEnumerator CaptureRoutine(Action<bool, string> onDone)
		{
			var job = new SaveJob();
			var run = Run(job);
			try
			{
				while (true)
				{
					try
					{
						if (!run.MoveNext()) break;
					}
					catch (Exception ex)
					{
						job.Error = ex;
						break;
					}
					yield return run.Current;
				}
			}
			finally
			{
				try { ReleaseCaptureTarget(); }
				catch (Exception ex) { job.Error = ex; }
				finally { IsBusy = false; }
			}

			LastSucceeded = job.Error == null;
			LastOutputPath = LastSucceeded ? job.SavedPath : string.Empty;
			string format = job.Png ? (job.Png16 ? "16位 PNG" : "PNG") : "JPG";
			LastResult = LastSucceeded ? $"已保存 {job.Width}×{job.Height} {format}" : "截屏失败：" + job.Error.Message;
			if (!LastSucceeded) Debug.LogException(job.Error);
			string info = LastSucceeded ? LastOutputPath : LastResult;
			try { onDone?.Invoke(LastSucceeded, info); }
			finally { Completed?.Invoke(LastSucceeded, info); }
		}

		private IEnumerator Run(SaveJob job)
		{
			Vector2Int size = ResolveTargetSize();
			job.Width = size.x & ~1;
			job.Height = size.y & ~1;
			job.Png = Format == ImageFormat.Png;
			job.Png16 = job.Png && Png16 && SystemInfo.supportsAsyncGPUReadback;
			ReSekaiQualityProfile wanted = ResolveWantedQuality();
			ReSekaiQualityProfile fit = ReSekaiRenderQuality.Fit(wanted, job.Width, job.Height);
			int grid = ReSekaiRenderQuality.JitterGrid(wanted, job.Width, job.Height, out float renderScale);
			if (grid > 1) fit.superSample = renderScale;
			bool useRecord = UseRecordQuality;

			// Let the frame (including any armed single step) finish. No yield while borrowing the live target.
			yield return new WaitForEndOfFrame();
			if (player.Phase != ReSekaiPlayerPhase.Ready || player.IsRecorderBusy) throw new InvalidOperationException("播放器未就绪");
			long relMs = Math.Max(0L, player.Clock.CurrentTimeMs - player.Clock.StartMs);
			string ext = job.Png ? "png" : "jpg";
			job.FileName = $"{ReSekaiApp.Current.Code}{player.ContentId}_{ReSekaiClock.FormatClock(relMs).Replace(':', '-')}_{job.Width}x{job.Height}_{DateTime.Now:yyyyMMdd_HHmmss}.{ext}";
			RenderFrame(job, fit, grid, useRecord || size != player.CurrentOutputSize || grid > 1);
			if (reading)
			{
				while (!request.done) yield return null;
				reading = false;
				if (request.hasError) throw new IOException("GPU 读取截屏画面失败");
				var pixels = request.GetData<byte>();
				job.Raw = new byte[pixels.Length];
				pixels.CopyTo(job.Raw);
			}
			ReleaseCaptureTarget();
			job.Start();
			while (!job.Done) yield return null;
		}

		private void RenderFrame(SaveJob job, ReSekaiQualityProfile fit, int grid, bool switchQuality)
		{
			int width = job.Width, height = job.Height;
			if (Math.Max(width, height) > SystemInfo.maxTextureSize) throw new InvalidOperationException("截屏分辨率超过设备上限");
			if (job.Png16 && !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB64))
				throw new InvalidOperationException("这台设备不支持 16 位截屏");
			var shader = Resources.Load<Shader>("resekai/capture");
			if (shader == null || !shader.isSupported) throw new InvalidOperationException("截屏着色器不可用");
			Material captureMaterial = null, accumMaterial = null;
			RenderTexture accumTarget = null;
			RenderTexture previous = RenderTexture.active;
			// Do not toggle Clock.IsPaused or audio: restore the exact engine values, even during a paused step.
			float savedTimeScale = Time.timeScale, savedCaptureDt = Time.captureDeltaTime;
			IsCapturingRenderTarget = true;
			try
			{
				Time.timeScale = 0f;
				Time.captureDeltaTime = 0f;
				if (switchQuality)
				{
					player.ApplyQuality(fit);
					player.SetOutputSize(width, height);
				}
				Camera cam = player.MainCamera;
				RenderTexture source = player.RenderTexture;
				if (cam == null || source == null || !source.IsCreated()) throw new InvalidOperationException("画面纹理丢失");
				if (grid > 1)
				{
					source = ReSekaiOfflineRecorder.RenderJittered(cam, source, width, height, grid, ref accumTarget, ref accumMaterial);
				}
				else cam.Render();

				captureMaterial = new Material(shader);
				captureTarget = new RenderTexture(width, height, 0, job.Png16 ? RenderTextureFormat.ARGB64 : RenderTextureFormat.ARGB32,
					RenderTextureReadWrite.Linear) { filterMode = FilterMode.Point };
				if (!captureTarget.Create()) throw new InvalidOperationException("无法创建截屏纹理");
				float dither = fit.dither && !job.Png16 ? 1f / 255f : 0f;
				Color fade = player.FrontView != null ? player.FrontView.VisibleFade : Color.clear;
				ReSekaiRenderQuality.Configure(captureMaterial, source, width, height, fade, dither, false);
				Graphics.Blit(source, captureTarget, captureMaterial, job.Png16 ? 2 : 0);
				if (SystemInfo.supportsAsyncGPUReadback)
				{
					request = job.Png16 ? AsyncGPUReadback.Request(captureTarget, 0)
						: AsyncGPUReadback.Request(captureTarget, 0, TextureFormat.RGBA32);
					reading = true;
				}
				else
				{
					var texture = new Texture2D(width, height, TextureFormat.RGBA32, false, true);
					try
					{
						RenderTexture.active = captureTarget;
						texture.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
						job.Raw = texture.GetRawTextureData();
					}
					finally { Destroy(texture); }
				}
			}
			finally
			{
				Time.timeScale = savedTimeScale;
				Time.captureDeltaTime = savedCaptureDt;
				try
				{
					RenderTexture.active = previous;
					if (accumTarget != null) { accumTarget.Release(); Destroy(accumTarget); }
					if (accumMaterial != null) Destroy(accumMaterial);
					if (captureMaterial != null) Destroy(captureMaterial);
				}
				finally
				{
					// ApplyQuality restores the display size, so lift the resize guard first.
					IsCapturingRenderTarget = false;
					if (switchQuality) player.ApplyQuality(ReSekaiRenderQuality.Preview);
				}
			}
		}

		private void ReleaseCaptureTarget()
		{
			if (captureTarget == null) return;
			try
			{
				if (reading && !request.done) request.WaitForCompletion();
			}
			finally
			{
				reading = false;
				captureTarget.Release();
				Destroy(captureTarget);
				captureTarget = null;
			}
		}

		private void OnDestroy() => ReleaseCaptureTarget();

		/// <summary>Only managed buffers, file names and (on Android) global Java references cross threads.</summary>
		private sealed class SaveJob
		{
			public int Width, Height;
			public bool Png, Png16;
			public string FileName;
			public byte[] Raw;
			public string SavedPath;
			public Exception Error;
			public volatile bool Done;
			private string folder;
#if UNITY_ANDROID && !UNITY_EDITOR
			private string tempPath;
			private AndroidJavaObject activity;
			private AndroidJavaClass saver;
			private IntPtr saveMethod;
#endif

			public void Start()
			{
#if UNITY_ANDROID && !UNITY_EDITOR
				folder = ReSekaiPaths.AndroidPictures;
				tempPath = Path.Combine(Application.temporaryCachePath, Guid.NewGuid().ToString("N") + ".tmp");
				try
				{
					// The worker's class loader cannot look up the app's own Java classes.
					saver = new AndroidJavaClass("com.resekai.player.ReSekaiImageSaver");
					using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
						activity = unity.GetStatic<AndroidJavaObject>("currentActivity");
					if (activity == null) throw new IOException("找不到 Android 当前窗口");
					const string signature = "(Landroid/content/Context;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;";
					saveMethod = AndroidJNI.GetStaticMethodID(saver.GetRawClass(), "saveFile", signature);
					ReSekaiAndroidVideoSink.ThrowJavaException();
					if (saveMethod == IntPtr.Zero) throw new IOException("找不到相册保存方法");
					new Thread(Save) { IsBackground = true }.Start();
				}
				catch
				{
					activity?.Dispose();
					saver?.Dispose();
					throw;
				}
#else
				folder = OutputRoot;
				new Thread(Save) { IsBackground = true }.Start();
#endif
			}

			private void Save()
			{
				try
				{
#if UNITY_ANDROID && !UNITY_EDITOR
					if (AndroidJNI.AttachCurrentThread() != 0) throw new IOException("无法连接 Android 相册");
					try
					{
						using (activity)
						using (saver)
						{
							File.WriteAllBytes(tempPath, Encode());
							SavedPath = Publish();
						}
					}
					finally
					{
						try { File.Delete(tempPath); }
						catch (IOException) { }
						catch (UnauthorizedAccessException) { }
						finally { AndroidJNI.DetachCurrentThread(); }
					}
#else
					Directory.CreateDirectory(folder);
					string path = Path.Combine(folder, FileName);
					// Multiple captures of a paused frame can have the same second in their names.
					for (int i = 2; File.Exists(path); i++)
						path = Path.Combine(folder, Path.GetFileNameWithoutExtension(FileName) + "_" + i + Path.GetExtension(FileName));
					File.WriteAllBytes(path, Encode());
					SavedPath = path;
#endif
				}
				catch (Exception ex) { Error = ex; }
				finally { Raw = null; Done = true; }
			}

			private byte[] Encode()
			{
				byte[] encoded = Png
					? ImageConversion.EncodeArrayToPNG(Raw, Png16 ? GraphicsFormat.R16G16B16A16_UNorm : GraphicsFormat.R8G8B8A8_UNorm, (uint)Width, (uint)Height)
					: ImageConversion.EncodeArrayToJPG(Raw, GraphicsFormat.R8G8B8A8_UNorm, (uint)Width, (uint)Height, 0, 95);
				Raw = null;
				if (encoded == null || encoded.Length == 0) throw new IOException("图片编码失败");
				return encoded;
			}

#if UNITY_ANDROID && !UNITY_EDITOR
			private string Publish()
			{
				var args = new jvalue[5];
				try
				{
					args[0].l = activity.GetRawObject();
					args[1].l = AndroidJNI.NewStringUTF(folder);
					args[2].l = AndroidJNI.NewStringUTF(FileName);
					args[3].l = AndroidJNI.NewStringUTF(Png ? "image/png" : "image/jpeg");
					args[4].l = AndroidJNI.NewStringUTF(tempPath);
					string path = AndroidJNI.CallStaticStringMethod(saver.GetRawClass(), saveMethod, args);
					ReSekaiAndroidVideoSink.ThrowJavaException();
					if (string.IsNullOrEmpty(path)) throw new IOException("相册未返回截屏路径");
					return path;
				}
				finally
				{
					for (int i = 1; i < args.Length; i++)
						if (args[i].l != IntPtr.Zero) AndroidJNI.DeleteLocalRef(args[i].l);
				}
			}
#endif
		}
	}
}
