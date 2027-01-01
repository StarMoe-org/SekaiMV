using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ReSekai;
using Sekai.Core.Live;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The MV player on top of the game's MusicVideoController (ported from SekaiVL's VLPlayerController).
	/// The game loads and starts the MV as it always does; once the song runs this takes over time (pause, seek, speed,
	/// fixed-step video rendering), the camera (the MV's own, free, or a keyframe path), picture quality and the end.
	/// The on-screen controls live in <see cref="ReSekaiPlayerHud"/>, video output in <see cref="ReSekaiOfflineRecorder"/>.
	/// </summary>
	public class MVPlayerController : MonoBehaviour, IReSekaiPlayer, IReSekaiCast, IReSekaiFilm
	{
		/// <summary>Who places the camera.</summary>
		public enum CameraMode { Original, Free }

		private const double AudioRestartThresholdSec = 0.25;
		private const double AudioIgnoreThresholdSec = 0.012;
		private const float AudioRestartCooldownSec = 3f;
		private const long LiveScrubIntervalMs = 120L;

		private MusicVideoController mv;
		private ReSekaiFrontView frontView;
		private ReSekaiFreeCamera freeCamera;
		private ReSekaiOfflineRecorder recorder;
		private ReSekaiPlayerHud hud;
		private Camera mainCamera;
		/// <summary>The stage camera and those of the MV's cut-ins (484's, 特殊镜头), which draw in its place: one is on at a time.</summary>
		private readonly List<ShotCamera> shots = new List<ShotCamera>();
		private RenderTexture gameTarget;
		private RenderTexture ownTarget;

		private sealed class ShotCamera
		{
			public Camera Camera;
			public Sekai.Core.Graphics.PostEffectV2 PostEffect;
			/// <summary>The camera's renderPostProcessing before TAA turned it on.</summary>
			public bool PostProcessingBeforeTaa;
		}

		private bool songAudioStale;
		private bool audioPlaying;
		private float nextAudioRestartTime;
		private float lastScrubTime;
		private bool released;
		private Vector2Int requestedResolution;
		private long pathAppliedMs = long.MinValue;
		private int pathAppliedRevision = -1;
		private CameraMode cameraMode = CameraMode.Original;
		private Vector3 cameraLocalPosition;
		private Quaternion cameraLocalRotation;
		private float mvFieldOfView;

		public ReSekaiPlayerPhase Phase { get; private set; } = ReSekaiPlayerPhase.Loading;
		public string LoadingText { get; private set; } = "加载 MV";
		public float LoadingProgress { get; private set; }
		public string FailureText { get; private set; } = string.Empty;

		public ReSekaiClock Clock { get; private set; }
		public ReSekaiReplayTimeline ReplayTimeline { get; private set; }
		public ReSekaiFreeCamera FreeCamera => freeCamera;
		public ReSekaiOfflineRecorder Recorder => recorder;
		public ReSekaiScreenshot Screenshot { get; private set; }
		public ReSekaiFrontView FrontView => frontView;
		public MusicVideoController Mv => mv;

		/// <summary>The MV is a film (another region's, MVMovieView): no stage, nobody on it, one picture.</summary>
		public bool IsFilm { get; private set; }

		/// <summary>True once the song runs and this player drives the time (MusicVideoController.IsExternalClockDriven).</summary>
		public bool OwnsTime { get; private set; }

		public long TimeMs => Clock != null ? Clock.CurrentTimeMs : 0L;

		public int MusicId => mv?.BootData?.MusicData?.Music?.id ?? 0;
		public string MusicTitle => mv?.BootData?.MusicData?.Music?.title ?? string.Empty;
		public int ContentId => MusicId;
		public string ContentTitle => MusicTitle;
		public string Subtitle => VocalLabel;

		/// <summary>The vocal version playing (caption and singers, as the start panel lists them).</summary>
		public string VocalLabel
		{
			get
			{
				MasterMusicVocal vocal = mv?.BootData?.MusicData?.Vocal;
				return vocal != null ? MVBootDashboard.DescribeVocal(vocal) : string.Empty;
			}
		}

		/// <summary>The camera the MV is rendered with: the stage's, or a cut-in's while that shows.</summary>
		public Camera MainCamera => CutIn > 0 ? shots[CutIn].Camera : mainCamera;

		/// <summary>The cut-in on the picture, from 1; 0 for the stage.</summary>
		public int CutIn
		{
			get
			{
				for (int i = 1; i < shots.Count; i++)
				{
					if (shots[i].Camera != null && shots[i].Camera.isActiveAndEnabled) return i;
				}
				return 0;
			}
		}

		/// <summary>Cut-ins are shots of the MV's own camera: with the free camera the stage goes on instead (CutInMixerBehaviour asks).</summary>
		public static bool HoldsCutIns => ReSekaiPlayer.Current is MVPlayerController player && player.cameraMode == CameraMode.Free;

		/// <summary>What the MV camera renders into right now.</summary>
		public RenderTexture RenderTexture => mainCamera != null ? mainCamera.targetTexture : null;

		public bool IsVideoRendering => recorder != null && recorder.IsRenderingVideo;
		public bool IsRecorderBusy => recorder != null && recorder.IsBusy;
		public bool IsNormalSpeed => Clock == null || Mathf.Approximately(Clock.PlaybackSpeed, 1f);
		/// <summary>No song audio: rendering video, or a speed outside the time stretch's 0.5–2 (0.25).</summary>
		public bool IsAudioMutedForRender => IsVideoRendering || (Clock != null && !BGMPlayer.CanPlayAtSpeed(Clock.PlaybackSpeed));

		public CameraMode ActiveCameraMode
		{
			get => cameraMode;
			set => SetCameraMode(value);
		}

		public bool UseOriginalCamera
		{
			get => cameraMode == CameraMode.Original;
			set => SetCameraMode(value ? CameraMode.Original : CameraMode.Free);
		}

		/// <summary>An MV has no audience.</summary>
		public bool? AudienceVisible
		{
			get => null;
			set { }
		}

		// ------------------------------------------------------------------ characters (lock-on, remote)

		private Sekai.Core.CharacterModel[] Characters
		{
			get
			{
				var model = IsFilm ? null : Sekai.Live.Model.MusicVideoModel.Instance?.MainCharacterModel;
				return model?.CharacterModelList ?? new Sekai.Core.CharacterModel[0];
			}
		}

		// Every person on stage with their models. mv_data lists the members first, then whom the MV adds (isInsertCharacter):
		// in 32 songs doubles of the line-up for another set, in ペンタトニック and エメラルド the other twenty characters.
		private Sekai.Core.CharacterModel[] castOf;
		private Sekai.Core.CharacterModel[][] cast = new Sekai.Core.CharacterModel[0][];

		private Sekai.Core.CharacterModel[][] Cast
		{
			get
			{
				Sekai.Core.CharacterModel[] list = Characters;
				if (list == castOf) return cast;
				// The list is there before its models are: kept once everybody has come.
				castOf = Phase == ReSekaiPlayerPhase.Ready || Array.IndexOf(list, null) < 0 ? list : null;
				Sekai.Core.CharacterInfo[] infos = Sekai.Live.Model.MusicVideoModel.Instance?.MainCharacterModel?.CharacterInfoList;
				var people = new List<List<Sekai.Core.CharacterModel>>();
				var ids = new List<int>();
				for (int i = 0; i < list.Length; i++)
				{
					bool added = infos != null && i < infos.Length && infos[i].IsInsertCharacter;
					if (list[i] == null && (added || list.Skip(i).All(x => x == null))) continue;
					int id = infos != null && i < infos.Length ? infos[i].Id : 0;
					int own = added ? ids.IndexOf(id) : -1;
					if (own >= 0)
					{
						people[own].Add(list[i]);
						continue;
					}
					people.Add(new List<Sekai.Core.CharacterModel> { list[i] });
					ids.Add(id);
				}
				return cast = people.Select(p => p.ToArray()).ToArray();
			}
		}

		/// <summary>
		/// The cast with the models of the cut-ins (特殊镜头, song 484): each cut-in has one of its own, made from the data of
		/// the member it shows.
		/// </summary>
		private Sekai.Core.CharacterModel[][] CastWithCutIns()
		{
			LiveModelData data = mv?.BootData?.LiveModelData;
			Sekai.Live.Model.MusicVideoCharacterModel[] shown = Sekai.Live.Model.MusicVideoModel.Instance?.CutInCharacterModels;
			if (IsFilm || shown == null || data?.Members == null || data.CutInMembers == null) return Cast;
			Sekai.Core.CharacterModel[] list = Characters;
			List<Sekai.Core.CharacterModel>[] people = Cast.Select(models => models.ToList()).ToArray();
			for (int i = 0; i < shown.Length && i < data.CutInMembers.Length; i++)
			{
				// A cut-in that is not to show has no models.
				if (shown[i]?.CharacterModelList == null || data.CutInMembers[i] == null) continue;
				int member = Array.IndexOf(data.Members, data.CutInMembers[i]);
				if (member < 0 || member >= list.Length || list[member] == null) continue;
				Array.Find(people, models => models.Contains(list[member]))?.AddRange(shown[i].CharacterModelList);
			}
			return people.Select(models => models.ToArray()).ToArray();
		}

		public int CharacterCount => Cast.Length;

		public IReadOnlyList<Sekai.Core.CharacterModel> ModelsOf(int index)
		{
			return index >= 0 && index < Cast.Length ? Cast[index] : Array.Empty<Sekai.Core.CharacterModel>();
		}

		public Sekai.Core.CharacterModel GetCharacterAtIndex(int index)
		{
			return index >= 0 && index < Cast.Length ? Cast[index][0] : null;
		}

		/// <summary>Of a member and their doubles, the one on stage; with several there, the one in the picture, else the nearest to the camera.</summary>
		private Sekai.Core.CharacterModel OnStage(Sekai.Core.CharacterModel[] models)
		{
			if (models.Length == 1) return models[0];
			Sekai.Core.CharacterModel best = null;
			float least = float.MaxValue;
			bool seen = ReSekaiStageMap.TryReadCamera(this, out ReSekaiStageMap.View camera);
			foreach (Sekai.Core.CharacterModel model in models)
			{
				if (!ReSekaiStageMap.TryPlace(model, out Vector2 at)) continue;
				float away = seen ? (at - camera.At).sqrMagnitude : at.sqrMagnitude;
				if (seen && !ReSekaiStageMap.InPicture(camera, at.x, at.y)) away += 1e6f;
				if (away >= least) continue;
				least = away;
				best = model;
			}
			return best != null ? best : models[0];
		}

		/// <summary>
		/// On stage the member's model on the set in the picture. A cut-in has models of its own and the stage's are off: the
		/// one of the same character, null when it is not in the shot.
		/// </summary>
		public Sekai.Core.CharacterModel GetShownCharacterAtIndex(int index)
		{
			Sekai.Core.CharacterModel member = GetCharacterAtIndex(index);
			if (member == null) return null;
			if (CutIn == 0) return OnStage(Cast[index]);
			foreach (Sekai.Live.Model.MusicVideoCharacterModel shot in Sekai.Live.Model.MusicVideoModel.Instance.CutInCharacterModels)
			{
				foreach (Sekai.Core.CharacterModel model in shot?.CharacterModelList ?? Array.Empty<Sekai.Core.CharacterModel>())
				{
					if (model != null && model.CharacterDataId == member.CharacterDataId && ReSekaiStageMap.IsShown(model)) return model;
				}
			}
			return null;
		}

		/// <summary>The MV's characters are the CharacterModels of MusicVideoModel (SekaiVL wraps them in PerformerModel); a double counts for itself here.</summary>
		public int CharacterIndexOf(Component motion)
		{
			var character = motion.GetComponentInParent<Sekai.Core.CharacterModel>();
			return character != null ? Array.IndexOf(Characters, character) : -1;
		}

		// ------------------------------------------------------------------ start

		/// <summary>Called by MusicVideoController.OnAwake.</summary>
		public void Attach(MusicVideoController controller)
		{
			mv = controller;
			ReSekaiPlayer.Current = this;
			Clock = new ReSekaiClock();
			ReplayTimeline = new ReSekaiReplayTimeline();
			hud = gameObject.AddComponent<ReSekaiPlayerHud>();
			hud.Setup(this);
			StartCoroutine(WaitForSong());
		}

		/// <summary>The game shows the song title, loads the MV and starts the song; the player takes over from there.</summary>
		private IEnumerator WaitForSong()
		{
			float start = Time.unscaledTime;
			while (mv != null && !mv.IsSongPlaying)
			{
				LoadingProgress = Mathf.Clamp01((Time.unscaledTime - start) / 10f) * 0.9f;
				if (Time.unscaledTime - start > 180f)
				{
					Fail("MV 加载超时", null);
					yield break;
				}
				yield return null;
			}
			if (mv == null) yield break;
			// One frame for the views to start their timelines.
			yield return null;
			try
			{
				TakeOver();
			}
			catch (Exception ex)
			{
				Fail("接管播放失败", ex);
			}
		}

		private void TakeOver()
		{
			IsFilm = MVMovieView.Current != null;
			mainCamera = IsFilm ? MVMovieView.Current.Camera : Sekai.Live.Model.MusicVideoModel.Instance?.MainCameraModel?.MainCameraModel?.MainCamera;
			if (mainCamera == null) throw new InvalidOperationException("没有找到 MV 相机");
			gameTarget = mainCamera.targetTexture;
			shots.Clear();
			shots.Add(new ShotCamera
			{
				Camera = mainCamera,
				PostEffect = mainCamera.GetComponentInParent<Sekai.Core.Graphics.PostEffectV2>() ?? mainCamera.transform.root.GetComponentInChildren<Sekai.Core.Graphics.PostEffectV2>()
			});
			foreach (Sekai.Live.Model.MusicVideoCameraModel cutIn in IsFilm ? new Sekai.Live.Model.MusicVideoCameraModel[0] : Sekai.Live.Model.MusicVideoModel.Instance.CutInCameraModels.ToArray())
			{
				// A cut-in that is not to show has no camera; the others are off until their shot.
				Camera camera = cutIn?.MainCameraModel?.MainCamera;
				if (camera != null) shots.Add(new ShotCamera { Camera = camera, PostEffect = camera.GetComponentInParent<Sekai.Core.Graphics.PostEffectV2>(true) });
			}
			// The MV timeline animates the camera root by name; the camera under it is only moved by the free camera.
			cameraLocalPosition = mainCamera.transform.localPosition;
			cameraLocalRotation = mainCamera.transform.localRotation;

			frontView = gameObject.AddComponent<ReSekaiFrontView>();
			frontView.InitializeDisplay(gameTarget);

			freeCamera = gameObject.AddComponent<ReSekaiFreeCamera>();
			freeCamera.Setup(this, transform, mainCamera);
			freeCamera.IsOverUi = hud.IsOverUi;
			freeCamera.enabled = false;

			recorder = gameObject.AddComponent<ReSekaiOfflineRecorder>();
			recorder.Setup(this);
			Screenshot = gameObject.AddComponent<ReSekaiScreenshot>();
			Screenshot.Setup(this);

			long endMs = SongEndMs();
			// One song: one chapter from the start to the end.
			ReplayTimeline.SetChapters(new[]
			{
				new ReSekaiReplayTimeline.ChapterInfo { stateIndex = 0, label = string.IsNullOrEmpty(MusicTitle) ? "MV" : MusicTitle, startMs = 0L, endMs = endMs }
			});
			Clock.SetRange(0L, endMs);
			Clock.Reset(Math.Max(0L, mv.CurrentMusicTimeMs));
			OwnsTime = true;
			audioPlaying = true;
			Clock.AcquireEngineTime();
			ReSekaiAudio.Apply();

			if (MusicId > 0)
			{
				try
				{
					if (ReplayTimeline.LoadFromDisk(MusicId))
					{
						hud.Toast($"已读取 {ReplayTimeline.Keyframes.Count} 个镜头关键帧");
					}
				}
				catch (Exception ex)
				{
					ReportProblem("关键帧文件损坏，已忽略。", ex);
				}
			}
			ApplyStandIns();
			ApplyQuality(ReSekaiRenderQuality.Preview);
			LoadingProgress = 1f;
			Phase = ReSekaiPlayerPhase.Ready;
		}

		/// <summary>MMD models in place of characters (own feature, see Mmd.MmdStandIns); also after the setting changes.</summary>
		public void ApplyStandIns(bool rebuild = false)
		{
			try
			{
				int count = Mmd.MmdStandIns.Apply(CastWithCutIns(), mv?.BootData?.LiveModelData?.OriginalMember ?? false, rebuild);
				List<string> problems = Mmd.MmdStandIns.Problems;
				if (problems.Count > 0) hud.Toast(problems.Count == 1 ? problems[0] : $"{problems[0]}（另有 {problems.Count - 1} 个问题）", 8f);
				else if (count > 0) hud.Toast($"{count} 个位置换上了 MMD 模型");
			}
			catch (Exception ex)
			{
				ReportProblem("MMD 模型加载失败：" + ex.Message, ex);
			}
		}

		/// <summary>The end of the song: the game ends the MV when the song audio ends (BaseLiveController.musicLength, the cue length).</summary>
		private long SongEndMs()
		{
			return mv.musicLength > 0L ? mv.musicLength : 120000L;
		}

		private void Fail(string message, Exception ex)
		{
			if (ex != null) Debug.LogException(ex);
			FailureText = ex != null ? $"{message}\n{ex.GetType().Name}: {ex.Message}" : message;
			Phase = ReSekaiPlayerPhase.Failed;
		}

		private void ReportProblem(string message, Exception ex)
		{
			if (ex != null) Debug.LogException(ex);
			hud.Toast(message, 6f);
		}

		// ------------------------------------------------------------------ frame

		private void Update()
		{
			if (Phase != ReSekaiPlayerPhase.Ready) return;
			hud.HandleKeyboard();
			hud.HandleGamepad();
			// The keys can leave the MV (Escape; the pad's B, then A on 返回列表？): Release has handed engine time back, and
			// the rest of this frame must not take it again. ApplyEngineTime below set timeScale 0 for a paused MV, so the
			// game's exit never ran on and the screen stayed grey (2026-12-13, the user's first try with a pad).
			if (Phase != ReSekaiPlayerPhase.Ready) return;
			ApplyDisplayResolution();

			if (Clock.IsFixedStep)
			{
				recorder.PrepareSimulationStep();
			}
			else
			{
				Clock.Advance();
				FollowAudio();
			}
			if (!Clock.IsPaused && !Clock.IsFixedStep && Clock.IsAtEnd)
			{
				OnPlaybackFinished();
			}
			ApplyReplayCamera();
			Clock.ApplyEngineTime();
			ReSekaiSpatialAudio.Follow(mainCamera, cameraMode == CameraMode.Free, freeCamera != null && freeCamera.Mirrored);
		}

		/// <summary>
		/// The game reads the song position from the sound driver every frame. The MV timelines run on engine time on
		/// their own (TimelineNode.OnMusicStart plays them once), so instead of moving the clock alone (as SekaiVL
		/// does, where the clock places the timelines) the whole engine time is sped up or slowed down a little until
		/// picture and song meet again. Far apart (a long hitch), the song is restarted where the picture is.
		/// </summary>
		private void FollowAudio()
		{
			Clock.DriftCorrection = 1f;
			if (Clock.IsPaused || IsAudioMutedForRender || !audioPlaying || Time.deltaTime <= 0f) return;
			if (!CP.SingletonMonoBehaviour<SoundManager>.Instance.TryGetAudioSyncedUnityTimer(out long audioMs) || audioMs <= 0L) return;
			if (audioMs >= Clock.EndMs) return;
			double drift = (audioMs - Clock.CurrentTimeMs) / 1000.0;
			double size = Math.Abs(drift);
			if (size < AudioIgnoreThresholdSec) return;
			if (size > AudioRestartThresholdSec)
			{
				if (Time.unscaledTime >= nextAudioRestartTime)
				{
					nextAudioRestartTime = Time.unscaledTime + AudioRestartCooldownSec;
					Debug.Log($"[SekaiMV] picture and song {size * 1000.0:0} ms apart at {Clock.CurrentTimeMs / 1000.0:0.0} s (last frame {Time.unscaledDeltaTime * 1000f:0} ms): the song restarts at the picture");
					RestartSongAudio();
				}
				return;
			}
			// Small differences are closed gently (at most 3 %, as before). A hitch of the picture leaves it a tenth of a second
			// or two behind the song, short of the restart above; at 3 % that took three to eight seconds of visibly late
			// picture. From 50 ms on the picture now closes the gap at up to 8 %: 0.2 s in about two and a half seconds.
			bool far = size > AudioCatchUpThresholdSec;
			Clock.DriftCorrection = 1f + Mathf.Clamp((float)drift * (far ? 1f : 0.5f), far ? -0.08f : -0.03f, far ? 0.08f : 0.03f);
			if (size > AudioLogThresholdSec && Time.unscaledTime >= nextDriftLogTime)
			{
				nextDriftLogTime = Time.unscaledTime + 1f;
				Debug.Log($"[SekaiMV] picture {(drift > 0 ? "behind" : "ahead of")} the song by {size * 1000.0:0} ms at {Clock.CurrentTimeMs / 1000.0:0.0} s (last frame {Time.unscaledDeltaTime * 1000f:0} ms); closing at {(Clock.DriftCorrection - 1f) * 100f:+0.0;-0.0} %");
			}
		}

		private const double AudioCatchUpThresholdSec = 0.05;
		private const double AudioLogThresholdSec = 0.08;
		private float nextDriftLogTime;

		/// <summary>Restart the song audio at the clock position (after a seek, a step or a speed change).</summary>
		public void RestartSongAudio()
		{
			SoundManager sound = CP.SingletonMonoBehaviour<SoundManager>.Instance;
			sound.StopIngame();
			audioPlaying = false;
			long t = Clock.CurrentTimeMs;
			if (IsAudioMutedForRender || t < 0L || t >= Clock.EndMs) return;
			// Other speeds go through the time stretch, so the song keeps its pitch.
			if (!sound.BGMPlayer.PrepareIngameSpeed(Clock.PlaybackSpeed))
			{
				RefreshAudioMute();
				return;
			}
			sound.PlayIngameBGM(mv.VocalCueName, t / 1000f);
			audioPlaying = true;
		}

		// ------------------------------------------------------------------ camera

		public void ToggleCameraMode() => SetCameraMode(cameraMode == CameraMode.Original ? CameraMode.Free : CameraMode.Original);

		private void SetCameraMode(CameraMode mode)
		{
			if (freeCamera == null || cameraMode == mode) return;
			if (IsFilm)
			{
				hud.Toast("这首 MV 是一段影像，没有自由镜头");
				return;
			}
			if (mode == CameraMode.Free)
			{
				// Start where the MV camera is, so switching does not jump.
				mvFieldOfView = mainCamera.fieldOfView;
				freeCamera.SetPoseImmediate(mainCamera.transform.position, mainCamera.transform.rotation, mainCamera.fieldOfView, 0f);
			}
			else
			{
				// Back under the MV's animated root; the timeline writes the field of view again on its next frame.
				mainCamera.transform.localPosition = cameraLocalPosition;
				mainCamera.transform.localRotation = cameraLocalRotation;
				mainCamera.fieldOfView = mvFieldOfView;
				ReplayTimeline.PathPlaybackEnabled = false;
			}
			cameraMode = mode;
			freeCamera.enabled = mode == CameraMode.Free;
			// Playing, the timeline takes a cut-in off or puts it on by itself on the next frame.
			if (shots.Count > 1 && Clock.IsPaused && !IsRecorderBusy) SeekInternal(Clock.CurrentTimeMs, restartAudio: false);
		}

		/// <summary>
		/// Playing or recording, the path drives the camera every frame. Paused, it places the camera only when the time
		/// or the keyframes change and leaves it free in between, so a shot can be adjusted and recorded with K (as in MMD).
		/// </summary>
		private void ApplyReplayCamera()
		{
			if (IsFilm) return;
			// Turning the keyframe path on hands the camera to it.
			if (ReplayTimeline.PathPlaybackEnabled && cameraMode == CameraMode.Original) SetCameraMode(CameraMode.Free);
			bool usePath = cameraMode == CameraMode.Free && ReplayTimeline.PathPlaybackEnabled && ReplayTimeline.Keyframes.Count >= 1;
			bool adjustable = Clock.IsPaused && !IsRecorderBusy;
			freeCamera.DrivenByReplayPath = usePath && !adjustable;
			if (!usePath)
			{
				pathAppliedMs = long.MinValue;
				return;
			}
			long now = Clock.CurrentTimeMs;
			if (adjustable && now == pathAppliedMs && ReplayTimeline.Revision == pathAppliedRevision) return;
			pathAppliedMs = now;
			pathAppliedRevision = ReplayTimeline.Revision;
			if (ReplayTimeline.Evaluate(Clock.CurrentTimeSec * 1000.0, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out ReSekaiLensPull lens))
			{
				freeCamera.SetPoseImmediate(pos, rot, fov, roll, lockOnIdx);
				freeCamera.SetLens(lens);
				if (lockOnIdx >= 0)
				{
					freeCamera.UpdateLockOnAim();
					freeCamera.ApplyToCamera();
				}
			}
		}

		/// <summary>The paused camera was moved away from the path and the change is not a keyframe yet.</summary>
		public bool IsCameraOffPath
		{
			get
			{
				if (cameraMode != CameraMode.Free || !ReplayTimeline.PathPlaybackEnabled || !Clock.IsPaused || ReplayTimeline.Keyframes.Count == 0) return false;
				if (!ReplayTimeline.Evaluate(Clock.CurrentTimeSec * 1000.0, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out _)) return false;
				if (freeCamera.LensAdjusted) return true;
				if (lockOnIdx != freeCamera.LockOnCharacterIndex) return true;
				if ((pos - freeCamera.Position).sqrMagnitude > 1e-4f || Mathf.Abs(fov - freeCamera.FieldOfView) > 0.05f || Mathf.Abs(roll - freeCamera.Roll) > 0.05f) return true;
				return lockOnIdx < 0 && Quaternion.Angle(Quaternion.Euler(rot.eulerAngles.x, rot.eulerAngles.y, roll), freeCamera.CurrentRotation) > 0.1f;
			}
		}

		// ------------------------------------------------------------------ transport

		public void TogglePause()
		{
			if (Phase != ReSekaiPlayerPhase.Ready || IsRecorderBusy) return;
			SetPaused(!Clock.IsPaused);
		}

		public void SetPaused(bool paused)
		{
			// Playing at the end starts the song again (the MV stops there instead of leaving).
			if (!paused && Clock.IsAtEnd && !IsRecorderBusy) SeekInternal(Clock.StartMs, restartAudio: false);
			if (Clock.IsPaused == paused) return;
			Clock.IsPaused = paused;
			ReSekaiAudio.SetPaused(paused);
			if (!paused && songAudioStale)
			{
				songAudioStale = false;
				RestartSongAudio();
			}
			Clock.ApplyEngineTime();
		}

		public void SetSpeed(float speed)
		{
			if (Mathf.Approximately(Clock.PlaybackSpeed, speed)) return;
			Clock.PlaybackSpeed = speed;
			RefreshAudioMute();
			// Restarted at the new speed (time-stretched), or stopped where it cannot be heard.
			if (!Clock.IsPaused) RestartSongAudio();
			else songAudioStale = true;
			Clock.ApplyEngineTime();
		}

		public void RefreshAudioMute()
		{
			ReSekaiAudio.SetMuted(IsAudioMutedForRender);
		}

		public void Seek(long targetMs)
		{
			if (Phase != ReSekaiPlayerPhase.Ready || IsRecorderBusy) return;
			SeekInternal(targetMs, restartAudio: !Clock.IsPaused);
		}

		/// <summary>Preview while the slider is held.</summary>
		public void ScrubPreview(long targetMs)
		{
			if (Phase != ReSekaiPlayerPhase.Ready || IsRecorderBusy) return;
			if (Time.unscaledTime - lastScrubTime < LiveScrubIntervalMs / 1000f) return;
			lastScrubTime = Time.unscaledTime;
			SeekInternal(targetMs, restartAudio: false);
		}

		public bool SeekInternal(long targetMs, bool restartAudio)
		{
			Clock.ClearPendingSteps();
			Clock.SetTimeMs(targetMs);
			try
			{
				var particles = FindObjectsOfType<ParticleSystem>();
				float[] particleTimes = Array.ConvertAll(particles, x => x.time);
				// The game's own pause and resume at the new time (TimelineNode.OnPause/OnResume set director.time).
				mv.SeekViews(Clock.CurrentTimeMs);
				// Bursts from before the jump would hang on, in a paused player forever (as in SekaiVL's LiveState seek).
				for (int i = 0; i < particles.Length; i++)
				{
					if (particles[i] != null && !particles[i].isEmitting && particles[i].time == particleTimes[i])
					{
						particles[i].Clear(withChildren: false);
					}
				}
				if (restartAudio && !IsAudioMutedForRender)
				{
					RestartSongAudio();
				}
				else
				{
					CP.SingletonMonoBehaviour<SoundManager>.Instance.StopIngame();
					audioPlaying = false;
				}
			}
			catch (Exception ex)
			{
				SetPaused(true);
				ReportProblem("跳转失败：" + ex.Message, ex);
				return false;
			}
			songAudioStale = !restartAudio;
			nextAudioRestartTime = Time.unscaledTime + 1f;
			if (Clock.IsPaused) Clock.RequestSettle();
			ApplyReplayCamera();
			return true;
		}

		public void StepFrame(int direction)
		{
			if (Phase != ReSekaiPlayerPhase.Ready || IsRecorderBusy) return;
			SetPaused(true);
			if (direction > 0)
			{
				// One real simulation step: cloth, tweens and motion move along.
				songAudioStale = true;
				Clock.RequestStep();
			}
			else
			{
				SeekInternal((long)Math.Round((Clock.CurrentTimeSec - ReSekaiClock.SimulationStepSec) * 1000.0), restartAudio: false);
			}
		}

		public void JumpChapter(int delta)
		{
			var chapters = ReplayTimeline.Chapters;
			if (chapters.Count == 0) return;
			long now = Clock.CurrentTimeMs;
			int current = 0;
			for (int i = 0; i < chapters.Count; i++)
			{
				if (now >= chapters[i].startMs) current = i;
			}
			// Like a music player: "previous" first returns to the start of the current chapter.
			int target = delta < 0 && now - chapters[current].startMs > 3000L ? current : current + delta;
			target = Mathf.Clamp(target, 0, chapters.Count - 1);
			if (chapters[target].isWaitOrFinal) return;
			Seek(chapters[target].startMs);
		}

		/// <summary>The chapter under the clock (the HUD's chapter list).</summary>
		public int CurrentChapterIndex
		{
			get
			{
				var chapter = ReplayTimeline.GetChapterAt(Clock.CurrentTimeMs);
				return chapter != null ? chapter.stateIndex : -1;
			}
		}

		private void OnPlaybackFinished()
		{
			if (IsRecorderBusy) return;
			SetPaused(true);
			hud.Toast("MV 结束，按播放从头开始。");
		}

		// ------------------------------------------------------------------ camera keyframes

		public ReSekaiReplayTimeline.CameraKeyframe CaptureKeyframe() => CaptureKeyframeAt(Clock.CurrentTimeMs);

		/// <summary>The current camera as the keyframe at this time (a new one, or the pose of the one already there).</summary>
		public ReSekaiReplayTimeline.CameraKeyframe CaptureKeyframeAt(long timeMs)
		{
			if (Phase != ReSekaiPlayerPhase.Ready || IsRecorderBusy) return null;
			if (cameraMode != CameraMode.Free) SetCameraMode(CameraMode.Free);
			bool existed = ReplayTimeline.FindAt(timeMs) != null;
			var kf = ReplayTimeline.AddOrUpdateKeyframe(timeMs, freeCamera.Position, freeCamera.CurrentRotation,
				freeCamera.FieldOfView, freeCamera.Roll, freeCamera.LockOnCharacterIndex, freeCamera.Lens);
			SaveKeyframes();
			hud.Toast($"{(existed ? "已更新" : "已添加")}关键帧 {ReSekaiClock.FormatTimeMs(timeMs - Clock.StartMs)}（共 {ReplayTimeline.Keyframes.Count} 个）");
			return kf;
		}

		public void SaveKeyframes()
		{
			if (MusicId <= 0) return;
			try
			{
				ReplayTimeline.SaveToDisk(MusicId, MusicTitle);
			}
			catch (Exception ex)
			{
				ReportProblem("关键帧保存失败：" + ex.Message, ex);
			}
		}

		// ------------------------------------------------------------------ output size and quality

		/// <summary>0 = follow the window.</summary>
		public int DisplayHeight
		{
			get => PlayerPrefs.GetInt("DISPLAY_HEIGHT", Application.isMobilePlatform ? 720 : 0);
			set
			{
				PlayerPrefs.SetInt("DISPLAY_HEIGHT", value);
				ApplyDisplayResolution();
			}
		}

		/// <summary>The picture size (before supersampling).</summary>
		public Vector2Int CurrentOutputSize
		{
			get
			{
				RenderTexture rt = RenderTexture;
				if (rt == null) return Vector2Int.zero;
				return requestedResolution.x > 0 ? requestedResolution : new Vector2Int(rt.width, rt.height);
			}
		}

		/// <summary>The size the MV is actually rendered at.</summary>
		public Vector2Int RenderSize
		{
			get
			{
				RenderTexture rt = RenderTexture;
				return rt != null ? new Vector2Int(rt.width, rt.height) : Vector2Int.zero;
			}
		}

		private ReSekaiQualityProfile activeQuality;

		/// <summary>The picture options in use (a copy of the watching or the rendering profile).</summary>
		public ReSekaiQualityProfile ActiveQuality => activeQuality;

		/// <summary>Switch picture options. While a video renders, the recorder sets the output size itself.</summary>
		public void ApplyQuality(ReSekaiQualityProfile quality)
		{
			activeQuality = quality.Clone();
			if (Clock != null && Clock.OwnsEngineTime) Clock.ApplyLivePace();
			ReSekaiHdrDisplay.Apply(this, activeQuality);
			ApplyPicture(activeQuality);
			requestedResolution = Vector2Int.zero;
			ApplyDisplayResolution();
		}

		/// <summary>The options that change how the MV is drawn, apart from its size.</summary>
		private void ApplyPicture(ReSekaiQualityProfile quality)
		{
			int msaa = ReSekaiRenderQuality.ApplyGlobal(quality);
			foreach (ShotCamera shot in shots) ApplyPicture(shot, quality, msaa);
			int monitor = Mathf.Clamp(quality.monitor, 0, MonitorScales.Length - 1);
			// Resizing the screens rebuilds their render texture, so only when it changes (sliders apply every frame).
			if (monitor == appliedMonitor) return;
			appliedMonitor = monitor;
			SetMonitorResolution(MonitorScales[monitor]);
		}

		private static void ApplyPicture(ShotCamera shot, ReSekaiQualityProfile quality, int msaa)
		{
			Camera camera = shot.Camera;
			if (camera != null)
			{
				camera.allowMSAA = msaa > 1;
				if (camera.TryGetComponent<UniversalAdditionalCameraData>(out var data))
				{
					data.antialiasingQuality = AntialiasingQuality.High;
					// TAA (experimental) is the render pipeline's own, asked for on the camera; SMAA is the game's, in its post
					// chain below. The pipeline runs TAA only on a base camera without a stack, with post-processing on and no MSAA.
					bool wasTaa = data.antialiasing == AntialiasingMode.TemporalAntiAliasing;
					if (quality.taa)
					{
						data.antialiasing = AntialiasingMode.TemporalAntiAliasing;
						// The game leaves the pipeline's own post-processing off on this camera (its post chain is a pass of its
						// own); TAA is resolved in the pipeline's, so it goes on while TAA is.
						if (!wasTaa) shot.PostProcessingBeforeTaa = data.renderPostProcessing;
						data.renderPostProcessing = true;
					}
					else if (wasTaa)
					{
						data.antialiasing = AntialiasingMode.None;
						data.renderPostProcessing = shot.PostProcessingBeforeTaa;
					}
					if (quality.taa != wasTaa)
					{
						Debug.Log($"[SekaiMV] TAA {(quality.taa ? "on" : "off")}: camera {camera.name}, render type {data.renderType}, stack {(data.renderType == CameraRenderType.Base ? data.cameraStack.Count : -1)}, "
							+ $"post-processing {data.renderPostProcessing}, dynamic resolution {camera.allowDynamicResolution}, MSAA {msaa}");
					}
				}
			}
			if (shot.PostEffect != null)
			{
				// The MV's post chain applies these every frame (PostEffectV2.SetAntiAliasing, BloomScale).
				shot.PostEffect.SetAntiAliasing(quality.smaa && !quality.taa ? AntialiasingMode.SubpixelMorphologicalAntiAliasing : AntialiasingMode.None);
				shot.PostEffect.BloomScale = ReSekaiRenderQuality.EffectiveBloom(quality);
			}
		}

		public void BeginStill(ReSekaiQualityProfile quality, RenderTexture target)
		{
			ApplyPicture(quality);
			ShotCamera shown = shots[CutIn];
			if (shown.PostEffect != null) shown.PostEffect.ApplyPictureOptions();
			SetTargets(target);
		}

		public void EndStill()
		{
			SetTargets(ownTarget != null ? ownTarget : gameTarget);
			ApplyPicture(activeQuality);
		}

		private void SetTargets(RenderTexture target)
		{
			foreach (ShotCamera shot in shots)
			{
				if (shot.Camera != null) shot.Camera.targetTexture = target;
			}
		}

		/// <summary>
		/// Each MV sets its own screen size (MusicVideoData.CameraInfo.SubCameraCustomWidth/Height, Background3DView.OnLoad);
		/// the levels (ReSekaiPlayerApp.MonitorLabels) scale it, so the screens keep their shape.
		/// </summary>
		private static readonly int[] MonitorScales = { 1, 2, 4, 8 };
		private int appliedMonitor = -1;
		private Vector2Int gameMonitorSize;

		/// <summary>The stage screens show the MV's sub camera through LiveMonitorManager.subCameraRenderTexture (read every frame).</summary>
		private void SetMonitorResolution(int scale)
		{
			var monitors = Sekai.Rendering.Utility.System.SingletonMonoBehaviour<Sekai.Core.LiveMonitorManager>.Instance;
			var subCamera = IsFilm ? null : Sekai.Live.Model.MusicVideoModel.Instance?.MainCameraModel?.SubCameraModel?.subCamera;
			RenderTexture current = monitors != null ? monitors.subCameraRenderTexture : null;
			if (current == null || subCamera == null) return;
			if (gameMonitorSize == Vector2Int.zero) gameMonitorSize = new Vector2Int(current.width, current.height);
			float fit = Mathf.Min(scale, 4096f / Mathf.Max(gameMonitorSize.x, gameMonitorSize.y));
			fit = Mathf.Max(1f, fit);
			var wanted = new Vector2Int(Mathf.RoundToInt(gameMonitorSize.x * fit), Mathf.RoundToInt(gameMonitorSize.y * fit));
			if (current.width == wanted.x && current.height == wanted.y) return;
			monitors.CreateSubCameraRenderTexture(Sekai.Core.SubCameraResolution.Custom, wanted.x, wanted.y);
			Sekai.Core.Setup3DUtility.SetupCameraUtility.SetSubCameraRenderTarget(subCamera.CurrentCamera);
		}

		private void ApplyDisplayResolution()
		{
			if (IsVideoRendering) return;
			int limit = Application.isMobilePlatform ? 1080 : 2160;
			int height = DisplayHeight > 0 ? DisplayHeight : Mathf.Min(Screen.height, limit);
			// Keep the window's shape so nothing is cropped or stretched.
			int width = Mathf.RoundToInt(height * (float)Screen.width / Mathf.Max(1, Screen.height));
			SetOutputSize(width & ~1, height & ~1);
		}

		public void SetOutputSize(int width, int height)
		{
			var wanted = new Vector2Int(width, height);
			if (wanted == requestedResolution || width < 16 || height < 16 || mainCamera == null) return;
			requestedResolution = wanted;
			float scale = activeQuality != null ? ReSekaiRenderQuality.EffectiveScale(activeQuality, width, height) : 1f;
			int msaa = activeQuality != null ? ReSekaiRenderQuality.EffectiveMsaa(activeQuality, width, height) : 1;
			SetRenderTarget(Mathf.RoundToInt(width * scale) & ~1, Mathf.RoundToInt(height * scale) & ~1, msaa);
			frontView.SetRenderTexture(RenderTexture, wanted, activeQuality);
		}

		/// <summary>
		/// The MV camera renders into the game's BackgroundTexture, sized by the MV quality type. Here it gets a target of
		/// the output size times the supersampling, with MSAA when asked for; the stage screens that show the main camera
		/// read it through LiveMonitorManager, the same field the game sets.
		/// </summary>
		private void SetRenderTarget(int width, int height, int msaa)
		{
			RenderTextureFormat targetFormat = ReSekaiRenderQuality.FloatTargets ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.Default;
			if (ownTarget != null && ownTarget.width == width && ownTarget.height == height && ownTarget.antiAliasing == msaa
				&& (ownTarget.format == RenderTextureFormat.ARGBHalf) == ReSekaiRenderQuality.FloatTargets) return;
			RenderTexture old = ownTarget;
			var desc = new RenderTextureDescriptor(width, height, targetFormat, 24) { msaaSamples = Mathf.Max(1, msaa) };
			ownTarget = new RenderTexture(desc) { name = "MVRenderTarget" };
			ownTarget.Create();
			SetTargets(ownTarget);
			Sekai.Rendering.Utility.System.SingletonMonoBehaviour<Sekai.Core.LiveMonitorManager>.Instance.mainCameraRenderTexture = ownTarget;
			if (old != null)
			{
				old.Release();
				Destroy(old);
			}
		}

		// ------------------------------------------------------------------ leaving

		/// <summary>Called by MusicVideoController when the app loses focus or is suspended.</summary>
		public void OnSystemPause(bool pause)
		{
			if (!pause || Phase != ReSekaiPlayerPhase.Ready) return;
			recorder.OnAppSuspended();
			if (!IsRecorderBusy) SetPaused(true);
		}

		/// <summary>
		/// Back to the list the MV was started from through the game's own exit (it unloads the MV): the game's MV list when
		/// its confirm screen started it, else the start panel (MVLaunch.LeaveMV).
		/// </summary>
		public void ReturnToDashboard()
		{
			if (Phase == ReSekaiPlayerPhase.Exiting) return;
			Phase = ReSekaiPlayerPhase.Exiting;
			Release();
			if (mv != null)
			{
				mv.RequestExit();
			}
			else
			{
				MVLaunch.LeaveMV();
			}
		}

		/// <summary>Back to the start panel whatever started the MV (remote exit_mv, another app asking for a song).</summary>
		public void ReturnToPanel()
		{
			MVLaunch.PreferPanel();
			ReturnToDashboard();
		}

		private void Release()
		{
			if (released) return;
			released = true;
			StopAllCoroutines();
			// Each part is independent: one failing must not leave the app muted, frozen or in fixed-step time.
			Guard(() => recorder?.Abort("已退出"));
			Guard(() => Clock.ReleaseEngineTime());
			Guard(ReSekaiHdrDisplay.Stop);
			Guard(ReSekaiSpatialAudio.Rest);
			Guard(ReSekaiAudio.Reset);
			Guard(() => CP.SingletonMonoBehaviour<SoundManager>.Instance?.StopIngame());
			Guard(RestoreGameTarget);
			Guard(ReSekaiRenderQuality.RestoreGlobal);
			OwnsTime = false;
		}

		/// <summary>The game's own unload releases the target it created; give it back first.</summary>
		private void RestoreGameTarget()
		{
			if (mainCamera != null && gameTarget != null)
			{
				SetTargets(gameTarget);
				Sekai.Rendering.Utility.System.SingletonMonoBehaviour<Sekai.Core.LiveMonitorManager>.Instance.mainCameraRenderTexture = gameTarget;
			}
			if (ownTarget != null)
			{
				ownTarget.Release();
				Destroy(ownTarget);
				ownTarget = null;
			}
		}

		private static void Guard(Action action)
		{
			try
			{
				action();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		private void OnDestroy()
		{
			if (ReSekaiPlayer.Current == (IReSekaiPlayer)this) ReSekaiPlayer.Current = null;
			Guard(() => Clock?.ReleaseEngineTime());
			Guard(ReSekaiHdrDisplay.Stop);
			Guard(ReSekaiSpatialAudio.Rest);
			Guard(ReSekaiAudio.Reset);
			Guard(RestoreGameTarget);
			Guard(Mmd.MmdStandIn.ReleaseUnseen);
		}
	}
}
