using System;
using System.IO;
using System.Threading;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Sekai.Core.Live;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// An MV that is a film, in place of the game's Background2DView (which lets the film run by itself). The film follows the
	/// player's clock: pause, seek, speed and the fixed steps of a video rendering all come from there. CRI's timer is stepped by
	/// hand, a frame at a time, until the frame of that time is there (its user timer ends up some frames behind after a jump).
	/// On macOS, whose CRI library here is for sound only, the frames come from MVMpegFilm.
	/// </summary>
	public sealed class MVMovieView : LiveViewBase
	{
		/// <summary>Farther off than this the film is started again at the place instead of catching up.</summary>
		private const double SeekSec = 1.0;

		/// <summary>While a video is rendered: how long a frame may take to be decoded.</summary>
		private const int FrameWaitMs = 4000;

		/// <summary>So long a frame of the player may go on with a film that is behind.</summary>
		private const int CatchUpMs = 8;

		private BaseLiveController controller;
		private Player player;

		/// <summary>No CRI films on macOS; elsewhere for tests.</summary>
		private static readonly bool OwnDecoder = Application.platform == RuntimePlatform.OSXPlayer || Environment.GetEnvironmentVariable("RESEKAI_FILM_DECODER") == "own";

		private MVMpegFilm film;
		private readonly Texture2D[] planes = new Texture2D[3];
		private int planesFrame = -1;
		private Material material;
		private Transform screen;
		private string bundle, file;
		private bool loading = true, closed;
		private double baseSec, sinceSec;
		private int waits;

		public static MVMovieView Current { get; private set; }

		public Camera Camera { get; private set; }

		/// <summary>The film cannot be shown; the song still plays.</summary>
		public string Error { get; private set; }

		/// <summary>The film's frame on the picture, -1 for none (remote control, tests).</summary>
		public int FrameNo => OwnDecoder ? planesFrame : player != null && player.isFrameAvailable ? player.frameInfo.frameNo : -1;

		public float Fps { get; private set; }

		public static MVMovieView Create(Transform root)
		{
			var go = new GameObject("MVMovieView");
			go.transform.SetParent(root, false);
			go.transform.position = new Vector3(0f, -2000f, 0f);   // nothing else is there to come into the picture
			return go.AddComponent<MVMovieView>();
		}

		public override void Setup(BaseLiveController baseController)
		{
			Current = this;
			controller = baseController;
			var cameraObject = new GameObject("MovieCamera");
			cameraObject.transform.SetParent(transform, false);
			cameraObject.transform.localPosition = new Vector3(0f, 0f, -10f);
			Camera = cameraObject.AddComponent<Camera>();
			Camera.orthographic = true;
			Camera.orthographicSize = 0.5f;
			Camera.nearClipPlane = 1f;
			Camera.farClipPlane = 20f;
			Camera.clearFlags = CameraClearFlags.SolidColor;
			Camera.backgroundColor = Color.black;
			Camera.cullingMask = 1 << LayerID.LiveMV;
			Camera.targetTexture = baseController.BackgroundTexture;

			var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
			quad.name = "Screen";
			quad.layer = LayerID.LiveMV;
			DestroyImmediate(quad.GetComponent<Collider>());
			screen = quad.transform;
			screen.SetParent(transform, false);
			Shader shader = Shader.Find(Application.platform == RuntimePlatform.Android ? "Sekai/Movie/Grid/AndroidSofdecPrimeYuv" : "Sekai/Movie/Grid/SofdecPrimeYuv");
			material = new Material(shader) { name = "MVMovie" };
			material.SetFloat("_Filter", 1f);   // the game's grid over the film: none
			var picture = quad.GetComponent<MeshRenderer>();
			picture.sharedMaterial = material;
			picture.enabled = false;
			if (OwnDecoder) return;
			player = new Player();
			player.SetShaderDispatchCallback((info, additive) => shader);
			player.SetMasterTimerType(Player.TimerType.Manual);
			player.maxFrameDrop = 0;   // one frame after the other, Follow counts them
		}

		public override void OnLoad()
		{
			LiveBootDataBase boot = controller.BootData;
			bundle = boot.MusicCategory == MusicCategory.mv_2d
				? AssetBundleNames.Get2DModeSekaiMVAssetBundleNameByMusicData(boot.MusicData)
				: AssetBundleNames.Get2DModeOriginalMVAssetBundleName(boot.MusicData.Music.id.ToString("0000"));
			LoadAsync().Forget();
		}

		private async UniTaskVoid LoadAsync()
		{
			try
			{
				file = await CP.SingletonMonoBehaviour<Sekai.Movie.MovieManager>.Instance.ExtractAsync(bundle);
				if (closed) return;
				if (file == null) throw new InvalidDataException(bundle + " has no film");
				if (OwnDecoder)
				{
					await OpenOwn();
					return;
				}
				if (!player.SetFile(null, file)) throw new IOException("cannot open " + file);
				StartAt(0.0);   // Fps is not known yet: from the first frame
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				Error = ex.Message;
				Debug.LogException(ex);
			}
			finally
			{
				loading = false;
			}
		}

		/// <summary>How far before the wanted place the film is started: CRI goes on from the next key frame, never from one before.</summary>
		private double leadSec = 0.5;

		private const double MaxLeadSec = 16.0;

		/// <summary>The film is to run at this time; CRI counts its time from the frame it is started at.</summary>
		private void StartAt(double sec)
		{
			int frame = Fps > 0f ? Math.Max(0, (int)Math.Floor((sec - leadSec) * Fps)) : 0;
			baseSec = Fps > 0f ? frame / (double)Fps : 0.0;
			sinceSec = Math.Max(0.0, sec - baseSec);
			player.SetSeekPosition(frame);
			player.Start();
			landing = true;
			clockFrame = frame;
			movedAt = Environment.TickCount;
		}

		/// <summary>Started, and no frame has come yet.</summary>
		private bool landing;

		private bool stopping;

		/// <summary>The film has no frame before this one, where that is later than the wanted one.</summary>
		private int earliest;

		private void LateUpdate()
		{
			var mv = controller as MusicVideoController;
			if (mv == null) return;
			if (mv.IsExternalClockDriven) Follow(mv.Player.Clock.CurrentTimeSec, mv.Player.Clock.IsFixedStep, mv.Player.Clock.IsPaused);
			else Follow(mv.IsSongPlaying ? mv.CurrentMusicTimeMs / 1000.0 : 0.0, false, false);
		}

		/// <summary>Puts the film on the time; <paramref name="exact"/> waits until its frame is decoded.</summary>
		private void Follow(double sec, bool exact, bool paused)
		{
			if (loading || closed || file == null || Error != null) return;
			sec = Math.Max(0.0, sec);
			if (OwnDecoder)
			{
				ShowOwn(sec, exact);
				return;
			}
			int begun = Environment.TickCount;
			int until = begun + (exact ? FrameWaitMs : 0);
			if (!stopping && !landing)
			{
				// Ahead by a little while it plays is the clock settling on the sound.
				bool ahead = FrameNo > Math.Max(earliest, Wanted(sec + (paused || exact ? 0.0 : 0.1)));
				if (ahead || sec > baseSec + sinceSec + SeekSec) Restart();
			}
			while (true)
			{
				if (stopping)
				{
					Step(false);
					if (player.status == Player.Status.Stop)
					{
						stopping = false;
						StartAt(sec);
					}
				}
				if (!stopping)
				{
					sinceSec = Math.Max(0.0, sec - baseSec);
					int before = FrameNo;
					bool step = false;
					if (landing || before < Wanted(sec))
					{
						// Far ahead of its frames CRI's decoder leaves some out: its time goes no farther than the next frame needs.
						bool waited = Environment.TickCount - movedAt > PatienceMs;
						if (waited && !landing) slack = Math.Min(slack + 1, 4);
						step = waited || !landing && clockFrame <= before + slack;
						Step(step);
						if (step || FrameNo != before) movedAt = Environment.TickCount;
					}
					ReadInfo();
					if (landing && FrameNo >= 0)
					{
						landing = false;
						if (FrameNo <= Wanted(sec)) earliest = 0;
						else if (baseSec <= 0.0 || leadSec >= MaxLeadSec) earliest = FrameNo;
						else
						{
							if (sec >= baseSec) leadSec *= 2.0;   // the key frames are farther apart
							Restart();
						}
					}
					// Behind, and frames are decoded: on to the next one at once.
					if (!stopping && !landing && (FrameNo > before || step) && FrameNo < Wanted(sec) && Environment.TickCount - begun < CatchUpMs) continue;
				}
				if (!stopping && (player.status == Player.Status.PlayEnd || !landing && FrameNo >= Wanted(sec)) || Environment.TickCount - until >= 0) break;
				waits++;
				Thread.Sleep(1);
			}
			Show();
		}

		private const int PatienceMs = 300;

		/// <summary>CRI's time as a frame of the film: it counts from the frame the film was started at, not from the key frame it began with.</summary>
		private int clockFrame;

		/// <summary>How far that has to be past a frame for the next one to come: it starts up to a frame late.</summary>
		private int slack = 1;

		private int movedAt, restarts;

		private void Step(bool frame)
		{
			if (frame)
			{
				clockFrame++;
				player.UpdateWithManualTimeAdvanced();
			}
			else player.UpdateWithManualTimeKept();
		}

		private void Restart()
		{
			restarts++;
			stopping = true;
			player.Stop();
		}

		private int Wanted(double sec) => Fps > 0f ? Math.Min((int)Math.Floor(sec * Fps + 1e-3), Total - 1) : 0;

		private int Total { get; set; } = int.MaxValue;

		private void ReadInfo()
		{
			if (Fps > 0f || player.movieInfo == null) return;
			MovieInfo info = player.movieInfo;
			Fps = info.framerateN / 1000f;
			Total = (int)info.totalFrames;
			player.SetManualTimerUnit(1000ul, info.framerateN);
			aspect = (float)info.dispWidth / Mathf.Max(1u, info.dispHeight);
			Debug.Log($"[MVMovie] {bundle}: {info.dispWidth}x{info.dispHeight}, {Fps:0.###} fps, {info.totalFrames} frames, codec {info.codecType}, alpha {info.hasAlpha}");
		}

		private float aspect = 16f / 9f;

		private void Show()
		{
			var picture = screen.GetComponent<MeshRenderer>();
			// While it starts again the last picture stays; Android's textures are gone by then.
			if (player.isFrameAvailable && player.UpdateMaterial(material)) picture.enabled = true;
			else if (Application.platform == RuntimePlatform.Android && !player.isFrameAvailable) picture.enabled = false;
			player.OnWillRenderObject(null);
			Fit();
		}

		/// <summary>The whole film, with bars where the picture has another shape.</summary>
		private void Fit()
		{
			float shape = Camera.targetTexture != null ? (float)Camera.targetTexture.width / Camera.targetTexture.height : aspect;
			float height = Mathf.Min(1f, shape / aspect);
			screen.localScale = new Vector3(height * aspect, height, 1f);
		}

		// ------------------------------------------------------------------ without CRI

		private async UniTask OpenOwn()
		{
			MVMpegFilm opened = await UniTask.RunOnThreadPool(() => new MVMpegFilm(file));
			if (closed)
			{
				opened.Dispose();
				return;
			}
			film = opened;
			Fps = film.Fps;
			Total = film.Frames;
			aspect = (float)film.DisplayWidth / film.DisplayHeight;
			for (int i = 0; i < 3; i++)
			{
				planes[i] = new Texture2D(i == 0 ? film.Width : film.Width / 2, i == 0 ? film.Height : film.Height / 2, TextureFormat.Alpha8, false)
				{
					name = "film", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave
				};
				material.SetTexture(i == 0 ? "_TextureY" : i == 1 ? "_TextureU" : "_TextureV", planes[i]);
			}
			// What CRI sets on a material for a film without transparency.
			material.SetInt("_SrcBlendMode", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
			material.SetInt("_DstBlendMode", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
			if (QualitySettings.activeColorSpace == ColorSpace.Linear) material.EnableKeyword("CRI_LINEAR_COLORSPACE");
			// The first row is the top one; the rows and columns that only fill up the last blocks stay out, as CRI does it.
			material.SetVector("_MovieTexture_ST", Part(film.DisplayWidth, film.Width, film.DisplayHeight, film.Height));
			material.SetVector("_MovieChromaTexture_ST", Part(film.DisplayWidth / 2, film.Width / 2, film.DisplayHeight / 2, film.Height / 2));
			Debug.Log($"[MVMovie] {bundle}: {film.DisplayWidth}x{film.DisplayHeight}, {Fps:0.###} fps, {film.Frames} frames, own decoder");
		}

		private static Vector4 Part(int width, int wholeWidth, int height, int wholeHeight)
		{
			float u = width == wholeWidth ? 1f : (width - 1f) / wholeWidth, v = height == wholeHeight ? 1f : (height - 1f) / wholeHeight;
			return new Vector4(u, -v, 0f, v);
		}

		private void ShowOwn(double sec, bool exact)
		{
			sinceSec = sec;
			if (film.Go(Wanted(sec), exact ? -1 : CatchUpMs) && film.FrameNo != planesFrame)
			{
				int luma = film.Width * film.Height;
				planes[0].LoadRawTextureData(film.Y, luma);
				planes[1].LoadRawTextureData(film.U, luma / 4);
				planes[2].LoadRawTextureData(film.V, luma / 4);
				foreach (Texture2D plane in planes) plane.Apply(false);
				planesFrame = film.FrameNo;
				screen.GetComponent<MeshRenderer>().enabled = true;
			}
			Fit();
		}

		/// <summary>For the remote control and tests.</summary>
		public string Describe() => $"film {bundle}: status {(film != null ? "own decoder" : player?.status.ToString())}, frame {FrameNo}, time {baseSec + sinceSec:0.000} (from {baseSec:0.000}), {Fps:0.###} fps, waits {waits}, restarts {restarts}, slack {slack}, error {Error ?? "none"}, shown {screen.GetComponent<MeshRenderer>().enabled}, texture {Texture()}, shader {material.shader.name}, keywords {string.Join(" ", material.shaderKeywords)}, lead {leadSec}, stopping {stopping}, landing {landing}";

		private string Texture()
		{
			Texture y = material.GetTexture("_TextureY");
			return y == null ? "none" : $"{y.name} {y.width}x{y.height} {y.graphicsFormat}";
		}

		public override void OnUnload()
		{
			Close();
		}

		private void Close()
		{
			if (closed) return;
			closed = true;
			if (Current == this) Current = null;
			player?.Dispose();
			player = null;
			film?.Dispose();
			film = null;
			foreach (Texture2D plane in planes)
			{
				if (plane != null) Destroy(plane);
			}
			if (material != null) Destroy(material);
			if (file == null) return;
			try
			{
				File.Delete(file);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				Debug.LogWarning("[MVMovie] " + ex.Message);   // the folder is a temporary one
			}
		}

		private void OnDestroy()
		{
			Close();
		}
	}
}
