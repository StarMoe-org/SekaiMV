using System.Collections;
using CP;
using CriWare;
using Sekai.Live;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class MusicVideoController : BaseLiveController
	{
		private bool isFinish;

		private float musicSkipTimeSec = 5.5f;

		// ---- SekaiMV: the player (Sekai.MVPlayer.MVPlayerController) takes over time, pause, audio and the end of the song
		// once the song runs (like SekaiVL's IsExternalClockDriven). Until then, and without it, the game's own flow runs.

		public global::Sekai.MVPlayer.MVPlayerController Player { get; private set; }

		public bool IsExternalClockDriven => Player != null && Player.OwnsTime;

		protected override bool PerformanceTimeFollowsGameTime => IsExternalClockDriven;

		/// <summary>The song is running (the game's own state).</summary>
		public bool IsSongPlaying => state == State.Playing;

		public long CurrentMusicTimeMs => currentMusicTimeMs;

		public string VocalCueName => BootData.MusicData.Vocal.assetbundleName;

		private bool exitRequested;

		/// <summary>Moves every MV view (timelines, characters, cut-ins) to the time, the way the game's pause and resume do.</summary>
		public void SeekViews(long timeMs)
		{
			currentMusicTimeMs = timeMs;
			liveViews.Pause(currentAudioLatencyMusicTimeMs);
			liveViews.Resume(currentAudioLatencyMusicTimeMs);
		}

		/// <summary>Leave through the game's own exit (unloads the MV, then back to OutGame).</summary>
		public void RequestExit()
		{
			exitRequested = true;
			PreExit(0f, 0f);
		}

		protected override void OnAwake()
		{
			base.OnAwake();
			BootData = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData;
			Setup();
			LoadSound();
			liveViews = global::Sekai.Live.LiveViewFactory.Create(BootData, transform);
			liveViews.Setup(this);
			liveViews.OnLoad();
			global::UnityEngine.Coroutine coroutine = StartCoroutine(LiveStart(BootData.canSkipDisplayMusicInfo ? 0f : 6f));
			global::Sekai.LiveBootDataBase bootData = BootData;
			liveOutUIController.Initialize(baseCamera: BaseCamera, playMode: bootData.LivePlayMode);
			Player = gameObject.AddComponent<global::Sekai.MVPlayer.MVPlayerController>();
			Player.Attach(this);
		}

		protected override void Start()
		{
			base.Start();
			global::CP.FramerateUtility.SetFrameRate();
			if (BootData.canSkipDisplayMusicInfo)
			{
				float num = musicSkipTimeSec;
				long num2;
				if (num * 1000f == float.PositiveInfinity)
				{
					num2 = long.MinValue;
				}
				else
				{
					float num3 = num * 1000f;
					num2 = ((num3 != num3) ? 0L : ((!(num3 < 9.223372E+18f)) ? long.MaxValue : ((num3 > -9.223372E+18f) ? ((long)num3) : long.MinValue)));
				}
				currentMusicTimeMs = num2;
			}
		}

		protected override void LoadSound()
		{
			base.LoadSound();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(global::Sekai.AssetBundleNames.GetLiveMusicName(BootData.MusicData.Vocal.assetbundleName));
		}

		protected override global::System.Collections.IEnumerator MusicReady()
		{
			global::Sekai.SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			string assetbundleName = BootData.MusicData.Vocal.assetbundleName;
			long num = currentMusicTimeMs;
			cueId = instance.PlayIngameBGM(assetbundleName, (float)num / 1000f, OnFinished);
			global::CriWare.CriAtomExPlayback? playback = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(cueId);
			while (playback.Value.status != global::CriWare.CriAtomExPlayback.Status.Playing)
			{
				yield return null;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PauseIngame(currentMusicTimeMs);
			yield return new global::UnityEngine.WaitForSeconds(1f);
		}

		protected override void OnMusicStart()
		{
			global::Sekai.LiveTransitioner.SafeFinish();
			base.OnMusicStart();
			liveViews.MusicStart(currentAudioLatencyMusicTimeMs);
			if (BootData?.MusicData?.Music != null && BootData.MusicData.Vocal != null && BootData.LivePlayMode == LivePlayMode.MusicVideo)
			{
				global::Sekai.MVPlayer.MVPresets.RememberPlayedVocal(BootData.MusicData.Music.id, BootData.MusicData.Vocal.id);
			}
		}

		protected override void OnRhythmGameStart()
		{
			state = State.Playing;
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
			if (state == State.Playing)
			{
				if (IsExternalClockDriven)
				{
					// SekaiMV: the player's clock instead of the sound driver's position.
					currentMusicTimeMs = Player.TimeMs;
					liveViews.OnUpdate(currentAudioLatencyMusicTimeMs);
					return;
				}
				long audioSyncedUnityTimer = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetAudioSyncedUnityTimer();
				LiveViewBase[] array = liveViews;
				currentMusicTimeMs = audioSyncedUnityTimer;
				array.OnUpdate(currentAudioLatencyMusicTimeMs);
			}
		}

		protected override void OnSystemPause(bool pause)
		{
			if (IsExternalClockDriven)
			{
				Player.OnSystemPause(pause);
				return;
			}
			if (pause)
			{
				SystemPause();
			}
		}

		protected override void OnPause()
		{
			if (IsExternalClockDriven)
			{
				return;
			}
			if (state == State.Playing)
			{
				state = State.Pause;
				currentMusicTimeMs = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetAudioSyncedUnityTimer();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PauseIngame(currentMusicTimeMs);
				liveViews.Pause(currentAudioLatencyMusicTimeMs);
			}
		}

		protected override void OnResume()
		{
			if (IsExternalClockDriven)
			{
				return;
			}
			state = State.Playing;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ResumeIngame(currentMusicTimeMs);
			liveViews.Resume(currentAudioLatencyMusicTimeMs);
		}

		protected override void OnBackKey()
		{
			if (IsExternalClockDriven)
			{
				return;
			}
			switch (state)
			{
			case State.Playing:
				Pause();
				liveViews.Pause(currentAudioLatencyMusicTimeMs);
				break;
			case State.Pause:
				Resume();
				break;
			}
		}

		private void SystemPause()
		{
			if (state == State.Playing)
			{
				Pause();
				liveViews.Pause(currentAudioLatencyMusicTimeMs);
			}
		}

		protected override void OnRetire()
		{
			
			
			state = State.Exit;
			Exit();
		}

		public override void PreExit(float delay = 0f, float waitTime = 4f)
		{
			if (IsExternalClockDriven && !exitRequested)
			{
				// SekaiMV: the song ending (or its audio being restarted) does not leave; the player pauses at the end.
				return;
			}
			base.PreExit(delay, waitTime);
			if (state != State.Exit)
			{
				state = State.Exit;
				StartCoroutine(LiveExit(waitTime));
			}
		}

		private global::System.Collections.IEnumerator LiveExit(float waitTime)
		{
			yield return new global::UnityEngine.WaitForSeconds(waitTime);
			if (exitRequested)
			{
				// SekaiMV: the player asked to leave; a short fade instead of the song end's 2 s (PACE-4).
				liveViews.Finish(0.3f);
				yield return new global::UnityEngine.WaitForSecondsRealtime(0.3f);
			}
			else
			{
				liveViews.Finish();
				yield return new global::UnityEngine.WaitForSeconds(2f);
			}
			Exit();
		}

		protected override void OnExit()
		{
			liveViews.Finish3D();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopAll();
			global::UnityEngine.Screen.sleepTimeout = -2;
			global::Sekai.Live.ScreenConfig.ResetResolution();
			BackgroundTexture.Release();
			BackgroundTexture = null;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.FromEnter == global::Sekai.MusicVideoFromEnter.Scenario)
			{
				liveOutUIController.PlayLiveTransition(RemoveScene);
				return;
			}
			global::Sekai.OutGameController.BootData.BootScreenType = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReturnScreenTypeFromMusicVideo();
			// SekaiMV: this override never ran the base's OnExit, so GC stayed off after an MV until OutGame's Awake turned it
			// back on; the panel route below no longer passes OutGame.
			global::ReSekai.ReSekaiWeb.SetGCMode(global::UnityEngine.Scripting.GarbageCollector.Mode.Enabled);
			// SekaiMV: back to the game's MV list when the MV was started there (through OutGame), else straight to the start
			// panel; OutGame used to be loaded first only to be left again for the panel (NAT-2, NAT-3).
			global::Sekai.MVPlayer.MVLaunch.LeaveMV();
			static void RemoveScene()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RemoveScene(global::Sekai.SceneManager.Scene.Core);
				global::Sekai.LiveTransitioner.SafeFinish();
			}
		}
	}
}
