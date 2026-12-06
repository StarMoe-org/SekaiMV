#define UNITY_ANDROID
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CP;
using CP.NativePlugin;
using CriWare;
using DG.Tweening;
using Sekai.Live;
using Sekai.Live.Model;
using Sekai.Movie;
using Sekai.Rendering.Utility.System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.Scripting;

namespace Sekai.Core.Live
{
	public class BaseLiveController : global::Sekai.Core.BaseController
	{
		protected enum State
		{
			Wait,
			Playing,
			Pause,
			Resume,
			Failure,
			Disconnect,
			Exit
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CMusicReady_003Ed__53 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public BaseLiveController _003C_003E4__this;

			internal global::CriWare.CriAtomExPlayback? _003Cplayback_003E5__2;

			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CMusicReady_003Ed__53(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.InputDevice>.Enumerator enumerator = default;
				int num = _003C_003E1__state;
				bool result;
				int num2;
				if (num != 2)
				{
					if (num != 1)
					{
						if (num != 0)
						{
							result = false;
							return result;
						}
						_003C_003E1__state = -1;
						BaseLiveController baseLiveController = _003C_003E4__this;
						bool flag = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(global::Sekai.AssetBundleNames.GetLiveMusicName(baseLiveController.BootData.MusicData.Vocal.assetbundleName));
						global::Sekai.SoundManager instance = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
						global::Sekai.MasterMusicVocal vocal = baseLiveController.BootData.MusicData.Vocal;
						baseLiveController.cueId = instance.PrepareIngameBGM(vocal.assetbundleName, (float)baseLiveController.currentMusicTimeMs / 1000f);
						_003Cplayback_003E5__2 = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(baseLiveController.cueId);
					}
					else
					{
						_003C_003E1__state = -1;
					}
					if (_003Cplayback_003E5__2.Value.status == global::CriWare.CriAtomExPlayback.Status.Playing)
					{
						global::UnityEngine.Input.ResetInputAxes();
						foreach (global::UnityEngine.InputSystem.InputDevice device in global::UnityEngine.InputSystem.InputSystem.devices)
						{
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.InputSystem.InputSystem).TypeHandle);
							global::UnityEngine.InputSystem.InputSystem.ResetDevice(device);
						}
						_003C_003E2__current = new global::UnityEngine.WaitForSeconds(1f);
						num2 = 2;
						result = true;
					}
					else
					{
						_003C_003E2__current = null;
						num2 = 1;
						result = true;
					}
				}
				else
				{
					num2 = -1;
					result = false;
				}
				_003C_003E1__state = num2;
				return result;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		protected const float BASE_GAME_START_WAIT_TIME = 6f;

		protected internal LiveResult result;

		protected LiveViewBase[] liveViews;

		protected uint cueId;

		internal float timingAdjust;

		private float delayOptionFrame;

		protected internal long currentMusicTimeMs;

		protected double currentGameTime;

		protected global::Sekai.Live.LiveBundleBuildData liveBundleBuildData;

		protected State state;

		protected internal long musicLength;

		private float accumulateTimeApartFromPause;

		protected float currentAudioLatencyMusicTimeMs
		{
			get
			{
				long num = currentMusicTimeMs;
				float num2 = timingAdjust + (float)num / 1000f;
				float num3 = 0f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				return (num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))));
			}
		}

		public global::UnityEngine.RenderTexture BackgroundTexture { get; protected set; }

		public global::Sekai.LiveBootDataBase BootData { get; protected set; }

		public global::Sekai.LiveSettingData Settings { get; protected set; }

		public global::UnityEngine.Camera BaseCamera { get; set; }

		public global::Sekai.LiveOutUIController liveOutUIController { get; private set; }

		public bool[] ValidCutInSettingsByCutInNo { get; set; } = new bool[10];

		public bool JustPlayingState => state == State.Playing;

		public bool IsPlayableState
		{
			get
			{
				State state = this.state;
				return ((int)(state & State.Playing) | (int)((uint)state >> 2 << 2)) == 1;
			}
		}

		public virtual void OnPlayedInGameCutIn(global::Sekai.MasterInGameCutInCharactersModel cutIn)
		{
		}

		protected override void OnAwake()
		{
			global::UnityEngine.Application.backgroundLoadingPriority = global::UnityEngine.ThreadPriority.High;
			liveBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.Live.LiveBundleBuildData>(global::Sekai.Live.LiveConfig.ConfigBundleNamePath);
			Settings = global::Sekai.LiveSettingData.LoadFromStorage();
			global::Sekai.Live.LiveConfig.LoadMasterConfig();
			global::Sekai.Live.LiveConfig.LoadOptionData();
			global::Sekai.Live.LiveConfig.CacheSpeedTime = 0f;
			global::Sekai.NativeInput.Enable();
			liveOutUIController = new global::Sekai.LiveOutUIController();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
		}

		protected override void OnDisable()
		{
			base.OnDisable();
		}

		protected virtual void Start()
		{
		}

		protected virtual void Setup()
		{
			global::CP.FramerateUtility.SetFrameRate();
			global::UnityEngine.Screen.sleepTimeout = -1;
			global::Sekai.LiveBootDataBase liveBootDataBase = BootData;
			global::Sekai.Live.ScreenConfig.ScreenSize renderTextureSize = global::Sekai.Live.LiveConfig.GetRenderTextureSize(liveBootDataBase.MVQualityType, liveBootDataBase.LivePlayMode);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
			BackgroundTexture = new global::UnityEngine.RenderTexture(new global::UnityEngine.RenderTextureDescriptor(renderTextureSize.width, renderTextureSize.height, global::UnityEngine.RenderTextureFormat.Default, 24));
			global::Sekai.Live.ScreenConfig.DownResolution(BootData.MVQualityType);
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			global::Sekai.VolumeSettingData volumeSettingData = applicationLocalSettings.LiveVolume;
			if (volumeSettingData == null)
			{
				volumeSettingData = applicationLocalSettings.SetupLiveVolume();
			}
			applicationLocalSettings.LiveVolume = volumeSettingData;
			global::Sekai.SoundManager instance = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			global::Sekai.VolumeSettingData liveVolume = applicationLocalSettings.LiveVolume;
			instance.SetupVolume(1f, liveVolume.Bgm, liveVolume.Se, liveVolume.Voice);
			timingAdjust = Settings.TimingAdjustData * (1f / 60f);
			SekaiCharacterReflectionOffSettings.Clear();
			double preferredIOBufferDuration = global::CriWare.CriAtomAudioSession.GetPreferredIOBufferDuration();
			double currentIOBufferDuration = global::CriWare.CriAtomAudioSession.GetCurrentIOBufferDuration();
			
		}

		protected virtual void LoadSound()
		{
			bool flag = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(global::Sekai.AssetBundleNames.GetLiveSEBundleName("default"));
			global::Sekai.LiveMusicData musicData = BootData.MusicData;
			global::Sekai.Live.Model.LiveSEAssetBundleModel liveSEAssetBundleModel = new global::Sekai.Live.Model.LiveSEAssetBundleModel(musicData.CollaboModeState, musicData.CollaborationMode);
			bool flag2 = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(liveSEAssetBundleModel.AssetBundleName);
			bool flag3 = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(global::Sekai.AssetBundleNames.GetLiveMusicName(BootData.MusicData.Vocal.assetbundleName));
			global::Sekai.LiveBootDataBase liveBootDataBase = BootData;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::Sekai.LiveEventData liveEventData = liveBootDataBase.LiveEventData;
				if (liveEventData == null)
				{
					break;
				}
				int value = liveEventData.Cutins.Length;
				int? num3 = null;
				num3 = value;
				if (!num3.HasValue || num >= num3.GetValueOrDefault())
				{
					break;
				}
				global::Sekai.CutinData cutinData = BootData.LiveEventData.Cutins[(nint)num2];
				if (!CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(global::Sekai.AssetBundleNames.GetLiveCutinVoiceAssetBundleName(cutinData.MainCard.VoiceAsset)))
				{
					bool flag4 = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(global::Sekai.AssetBundleNames.GetLiveCutinVoiceAssetBundleName(cutinData.MainCard.VoiceAsset));
				}
				if (!CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(global::Sekai.AssetBundleNames.GetLiveCutinVoiceAssetBundleName(cutinData.SubCard.VoiceAsset)))
				{
					bool flag5 = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(global::Sekai.AssetBundleNames.GetLiveCutinVoiceAssetBundleName(cutinData.SubCard.VoiceAsset));
				}
				liveBootDataBase = BootData;
				num++;
				num2++;
			}
			global::CriWare.CriAtomEx.CueInfo cueInfo = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCueInfos(BootData.MusicData.Vocal.assetbundleName).FirstOrDefault((global::CriWare.CriAtomEx.CueInfo x) =>
			{
				string assetbundleName = BootData.MusicData.Vocal.assetbundleName;
				return x.name.Equals(assetbundleName);
			});
			musicLength = ((cueInfo.length >= 6000L) ? cueInfo.length : 120000L);
		}

		protected virtual void UpdateMusicTime()
		{
			long audioSyncedUnityTimer = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetAudioSyncedUnityTimer();
			if (audioSyncedUnityTimer <= 0L)
			{
				if (currentMusicTimeMs >= 1L)
				{
					currentMusicTimeMs = musicLength;
				}
			}
			else
			{
				currentMusicTimeMs = audioSyncedUnityTimer;
			}
		}

		protected override void OnExit()
		{
			global::Sekai.NativeInput.Disable();
			global::ReSekai.ReSekaiWeb.SetGCMode(global::UnityEngine.Scripting.GarbageCollector.Mode.Enabled);
			CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopAll();
			CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.FreeAll();
			global::UnityEngine.Screen.sleepTimeout = -2;
			global::Sekai.Live.ScreenConfig.ResetResolution();
			BackgroundTexture.Release();
			BackgroundTexture = null;
			global::ReSekai.ReSekaiWeb.SetGCMode(global::UnityEngine.Scripting.GarbageCollector.Mode.Enabled);
		}

		protected internal global::System.Collections.IEnumerator LiveStart(float waitTime)
		{
			global::UnityEngine.Application.backgroundLoadingPriority = global::UnityEngine.ThreadPriority.BelowNormal;
			yield return null;
			global::System.GC.Collect(0, global::System.GCCollectionMode.Forced, blocking: true, compacting: true);
			global::System.GC.WaitForPendingFinalizers();
			global::ReSekai.ReSekaiWeb.SetGCMode(global::UnityEngine.Scripting.GarbageCollector.Mode.Disabled);
			if (!BootData.MusicData.PlayStartEffectEnabled)
			{
				global::Sekai.LiveTransitioner.SafeForceFinish();
			}
			yield return StartCoroutine(MusicReady());
			OnMusicStart();
			if (BootData.MusicData.PlayStartEffectEnabled)
			{
				yield return new global::UnityEngine.WaitForSeconds(waitTime);
			}
			else
			{
				yield return new global::UnityEngine.WaitForSeconds(0.05f);
			}
			OnRhythmGameStart();
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CMusicReady_003Ed__53))]
		protected virtual global::System.Collections.IEnumerator MusicReady()
		{
			//yield-return decompiler failed: Unable to find new state assignment for yield return
			_003CMusicReady_003Ed__53 obj = new _003CMusicReady_003Ed__53(0);
			obj._003C_003E4__this = this;
			return obj;
		}

		protected virtual void OnMusicStart()
		{
			CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ResumePreparedPlaybackIngame();
			accumulateTimeApartFromPause = 0f;
		}

		protected virtual void OnRhythmGameStart()
		{
		}

		protected global::System.Collections.IEnumerator MultiLivePrepareToStart(global::System.Action OnStart)
		{
			yield return null;
			global::System.GC.Collect(0, global::System.GCCollectionMode.Forced, blocking: true, compacting: true);
			global::System.GC.WaitForPendingFinalizers();
			global::ReSekai.ReSekaiWeb.SetGCMode(global::UnityEngine.Scripting.GarbageCollector.Mode.Disabled);
			yield return StartCoroutine(MusicReady());
			CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ResumePreparedPlaybackIngame();
			long num = currentMusicTimeMs;
			float num2 = timingAdjust;
			LiveViewBase[] array = liveViews;
			float num3 = num2 + (float)num / 1000f;
			float num4 = 0f;
			float num5 = num3;
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			array.MusicStart((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5))))));
			long num8 = currentMusicTimeMs;
			global::DG.Tweening.TweenCallback callback = OnStart.Invoke;
			float num9 = 6f - (float)num8 / 1000f;
			float num10 = 0f;
			float num11 = num9;
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			global::DG.Tweening.DOVirtual.DelayedCall((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : ((!(num11 > num10)) ? num10 : num11))))), callback);
		}

		protected override void OnUpdate()
		{
			currentGameTime = global::UnityEngine.Time.realtimeSinceStartupAsDouble;
			base.OnUpdate();
			if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Escape))
			{
				OnBackKey();
			}
			if (state != State.Pause)
			{
				ApplyShaderPerformanceTime(accumulateTimeApartFromPause);
				accumulateTimeApartFromPause += PerformanceTimeFollowsGameTime ? global::UnityEngine.Time.deltaTime : global::UnityEngine.Time.unscaledDeltaTime;
			}
		}

		/// <summary>SekaiMV: while its player owns engine time, pausing, slow motion and video rendering also hold the screens, flipbooks and shader time.</summary>
		protected virtual bool PerformanceTimeFollowsGameTime => false;

		private void ApplyShaderPerformanceTime(float accumulateTimeApartFromPause)
		{
			Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.SetTime(accumulateTimeApartFromPause);
			global::Sekai.Core.SekaiGlobalFlipBookProjector.SetTime(accumulateTimeApartFromPause);
			global::Sekai.Core.CharacterModel.MusicTime = accumulateTimeApartFromPause;
			global::UnityEngine.Shader.SetGlobalFloat(global::Sekai.ShaderPropertyID.PERFORMANCE_ELAPSED_TIME_ID, accumulateTimeApartFromPause);
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_ANDROID")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		private void CheckBackKey()
		{
			if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Escape))
			{
				OnBackKey();
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_ANDROID")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		protected virtual void OnBackKey()
		{
			switch (state)
			{
			case State.Playing:
				OnPause();
				break;
			case State.Pause:
				OnResume();
				break;
			}
		}

		protected virtual void OnReceiveTelephoneNorifier(global::CP.NativePlugin.CallTelephoneUseCaseType @case)
		{
			if (@case == global::CP.NativePlugin.CallTelephoneUseCaseType.Incomming && state == State.Playing)
			{
				OnPause();
			}
		}

		protected virtual void OnFinished()
		{
			CallPreExit();
		}

		protected void CallPreExit()
		{
			if (BootData.MusicData.IsTestPlay)
			{
				PreExit(0f, 0f);
				return;
			}
			long num = currentMusicTimeMs;
			long num2 = musicLength;
			float num3 = (float)((num >= 0L) ? (num2 - num) : 0L) / 1000f + -1f;
			float num4 = 4f;
			float num5 = num3;
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			PreExit(1f, (num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5))))));
		}

		public void Pause()
		{
			OnPause();
		}

		public void Resume()
		{
			OnResume();
		}

		public void Retry()
		{
			OnRetry();
		}

		public void Retire()
		{
			OnRetire();
		}

		protected virtual void OnPause()
		{
		}

		protected virtual void OnResume()
		{
		}

		protected virtual void OnRetry()
		{
		}

		protected virtual void OnRetire()
		{
		}

		public virtual void PreExit(float delay = 0f, float waitTime = 4f)
		{
		}
	}
}
