using System;
using UnityEngine;
using Sekai;

namespace ReSekai
{
	/// <summary>
	/// The single playback clock. It also owns Unity's engine time (timeScale / captureDeltaTime), so
	/// everything that runs on Time.deltaTime (tweens, UniTask delays, performer motion, wind, cloth)
	/// pauses, slows down and steps together with the timelines. DOTween's timeScale-independent tweens
	/// are switched to game time too while the clock owns it.
	/// </summary>
	public class ReSekaiClock
	{
		/// <summary>The game runs its cloth and look-at code once per frame, tuned for 60 fps.</summary>
		public const int SimulationFps = 60;

		public const double SimulationStepSec = 1.0 / SimulationFps;

		/// <summary>Long enough for DOTween to run zero-length tweens, short enough to be invisible.</summary>
		private const float SettleDeltaTime = 0.0002f;

		private double currentTimeSec;
		private int settleFrames;
		private int stepFrames;
		private float savedMaximumDeltaTime = -1f;
		private int savedTargetFrameRate;
		private int savedVSyncCount;

		public double CurrentTimeSec => currentTimeSec;
		public long CurrentTimeMs => (long)Math.Round(currentTimeSec * 1000.0);

		/// <summary>Playable range (the opening countdown and the logout countdown are outside it).</summary>
		public long StartMs { get; private set; }
		public long EndMs { get; private set; }

		public bool IsPaused { get; set; }
		public float PlaybackSpeed { get; set; } = 1f;

		/// <summary>A small factor on engine time that brings timelines running on their own back to the song (SekaiMV).</summary>
		public float DriftCorrection { get; set; } = 1f;

		/// <summary>Fixed-step mode used while rendering a video: every engine frame is exactly one simulation step.</summary>
		public bool IsFixedStep { get; private set; }

		public bool IsAtEnd => EndMs > 0L && CurrentTimeMs >= EndMs;

		public void SetRange(long startMs, long endMs)
		{
			StartMs = Math.Max(0L, startMs);
			EndMs = Math.Max(StartMs + 1L, endMs);
		}

		public void Reset(long startMs)
		{
			IsPaused = false;
			PlaybackSpeed = 1f;
			DriftCorrection = 1f;
			IsFixedStep = false;
			ClearPendingStep();
			settleFrames = 0;
			settleActive = false;
			SetTimeMs(startMs);
		}

		/// <summary>Take over engine time. Must be paired with <see cref="ReleaseEngineTime"/>.</summary>
		public void AcquireEngineTime()
		{
			if (savedMaximumDeltaTime < 0f)
			{
				savedMaximumDeltaTime = Time.maximumDeltaTime;
				savedTargetFrameRate = Application.targetFrameRate;
				savedVSyncCount = QualitySettings.vSyncCount;
			}
			Time.maximumDeltaTime = 0.1f;
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = SimulationFps;
			// The MC ends walks and turns with DOVirtual.DelayedCall, which ignores timeScale by default.
			global::DG.Tweening.Core.DOTweenComponent.IndependentUpdateFollowsGameTime = true;
			ApplyEngineTime();
		}

		public void ReleaseEngineTime()
		{
			Time.captureDeltaTime = 0f;
			Time.timeScale = 1f;
			global::DG.Tweening.Core.DOTweenComponent.IndependentUpdateFollowsGameTime = false;
			if (savedMaximumDeltaTime >= 0f)
			{
				Time.maximumDeltaTime = savedMaximumDeltaTime;
				Application.targetFrameRate = savedTargetFrameRate;
				QualitySettings.vSyncCount = savedVSyncCount;
				savedMaximumDeltaTime = -1f;
			}
		}

		public void BeginFixedStep()
		{
			IsFixedStep = true;
			stepFrames = 0;
			settleFrames = 0;
			Application.targetFrameRate = -1;
			ApplyEngineTime();
		}

		public void EndFixedStep()
		{
			IsFixedStep = false;
			Application.targetFrameRate = SimulationFps;
			ApplyEngineTime();
		}

		/// <summary>Let zero-length tweens and cloth catch up with a seek while paused, without moving the clock.</summary>
		public void RequestSettle(int frames = 3)
		{
			settleFrames = Math.Max(settleFrames, frames);
		}

		/// <summary>Run exactly one simulation step while paused.</summary>
		public void RequestStep()
		{
			stepFrames = Math.Min(stepFrames + 1, 4);
		}

		public void ClearPendingStep()
		{
			stepFrames = 0;
			// A seek from Update can also supersede the step armed at the end of the previous frame.
			stepActive = false;
		}

		/// <summary>Advance by the engine's own delta, which already includes pause, speed and the hitch cap.</summary>
		public void Advance()
		{
			if (!IsFixedStep)
			{
				if (stepActive && !IsAtEnd)
				{
					SetTimeSec(currentTimeSec + SimulationStepSec);
				}
				else if (!IsPaused && !settleActive)
				{
					SetTimeSec(currentTimeSec + Time.deltaTime);
				}
			}
			PushShaderTime();
		}

		private bool settleActive;
		private bool stepActive;

		/// <summary>Call at the end of the frame, after animation and rendering: decides what the next engine frame looks like.</summary>
		public void ApplyEngineTime()
		{
			settleActive = false;
			stepActive = false;
			if (IsFixedStep)
			{
				stepFrames = 0;
				settleFrames = 0;
				Time.timeScale = 1f;
				Time.captureDeltaTime = (float)SimulationStepSec;
			}
			else if (IsPaused && stepFrames > 0 && !IsAtEnd)
			{
				stepFrames--;
				stepActive = true;
				Time.timeScale = 1f;
				Time.captureDeltaTime = (float)SimulationStepSec;
			}
			else if (IsPaused && settleFrames > 0)
			{
				settleFrames--;
				settleActive = true;
				Time.timeScale = 1f;
				Time.captureDeltaTime = SettleDeltaTime;
			}
			else
			{
				settleFrames = 0;
				stepFrames = 0;
				Time.captureDeltaTime = 0f;
				Time.timeScale = IsPaused ? 0f : PlaybackSpeed * DriftCorrection;
			}
		}

		/// <summary>Small correction towards the audio position.</summary>
		public void Nudge(double deltaSec)
		{
			SetTimeSec(currentTimeSec + deltaSec);
		}

		public void SetTimeMs(long targetMs)
		{
			SetTimeSec(targetMs / 1000.0);
		}

		public void SetTimeSec(double targetSec)
		{
			currentTimeSec = Math.Max(StartMs / 1000.0, targetSec);
			if (EndMs > 0L)
			{
				currentTimeSec = Math.Min(currentTimeSec, EndMs / 1000.0);
			}
			PushShaderTime();
		}

		/// <summary>
		/// The stage shaders' time follows the clock where the app drives it (SekaiVL); SekaiMV leaves it to the game
		/// (BaseLiveController.ApplyShaderPerformanceTime, on engine time).
		/// </summary>
		public void PushShaderTime()
		{
			if (ReSekaiPlayerApp.PushesShaderTime)
			{
				Shader.SetGlobalFloat(global::Sekai.ShaderPropertyID.PERFORMANCE_ELAPSED_TIME_ID, (float)currentTimeSec);
			}
		}

		public static string FormatTimeMs(long ms)
		{
			if (ms < 0L) ms = 0L;
			long totalSec = ms / 1000L;
			return $"{totalSec / 60L:00}:{totalSec % 60L:00}.{(ms % 1000L) / 10L:00}";
		}

		public static string FormatClock(long ms)
		{
			if (ms < 0L) ms = 0L;
			long totalSec = ms / 1000L;
			return $"{totalSec / 60L:00}:{totalSec % 60L:00}";
		}
	}
}
