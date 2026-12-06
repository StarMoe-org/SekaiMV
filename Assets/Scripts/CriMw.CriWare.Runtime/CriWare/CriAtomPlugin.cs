#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;
using UnityEngine;

namespace CriWare
{
	public static class CriAtomPlugin
	{
		public struct FileOpenCondition
		{
			public int freeBindsCount;

			public int freeFilesCount;

			public int freeLoadersCount;

			public bool CanLoadAcf
			{
				get
				{
					if (freeFilesCount >= 1)
					{
						if (freeLoadersCount <= 0)
						{
							global::UnityEngine.Debug.LogWarning("[CRIWARE] Resources for Load ACF not enough. Increase 'Number of Loaders' in Library Initializer.");
							return false;
						}
						return true;
					}
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Resources for Load ACF not enough. Increase 'Number of Loaders' in Library Initializer.");
					return false;
				}
			}

			public bool CanLoadAcb
			{
				get
				{
					if (freeFilesCount >= 1)
					{
						if (freeLoadersCount <= 0)
						{
							global::UnityEngine.Debug.LogWarning("[CRIWARE] Resources for Load ACB not enough. Increase 'Number of Loaders' in Library Initializer.");
							return false;
						}
						return true;
					}
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Resources for Load ACB not enough. Increase 'Number of Loaders' in Library Initializer.");
					return false;
				}
			}

			public bool CanLoadAcbWithAwb
			{
				get
				{
					if (CanLoadAcb)
					{
						return CanAttachAwb;
					}
					return false;
				}
			}

			public bool CanAttachAwb
			{
				get
				{
					if (freeFilesCount >= 1)
					{
						if (freeBindsCount <= 0)
						{
							global::UnityEngine.Debug.LogWarning("[CRIWARE] Resources for Load AWB not enough. Increase 'Number of Binders' in Library Initializer.");
							return false;
						}
						return true;
					}
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Resources for Load AWB not enough. Increase 'Number of Binders' in Library Initializer.");
					return false;
				}
			}
		}

		[global::System.Runtime.InteropServices.UnmanagedFunctionPointerAttribute(global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public delegate ulong CallbackFromNativeDelegate(global::System.IntPtr ptr1);

		private static int initializationCount = 0;

		private static global::System.Collections.Generic.List<global::System.IntPtr> effectInterfaceList;

		private static bool isConfigured;

		private static float timeSinceStartup;

		private static Common.CpuUsage cpuUsage;

		private static int CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT;

		private static ushort CRIATOMPARAMETER2_ID_INVALID;

		private static ulong temporalStorage;

		public static bool isInitialized => initializationCount > 0;

		public static event global::System.Action OnFinalized;

		public static void Log(string log)
		{
		}

		public static void ExecuteQueuedCueLinkCallbacks()
		{
			if (CriAtom.HasCueLinkCallback)
			{
				CRIWAREB9EDC2C9();
			}
		}

		public static void ExecuteQueuedEventCallbacks()
		{
			if (CriAtom.HasUserCallback)
			{
				CRIWARE6376514D();
			}
		}

		public static void ExecuteQueuedBeatSyncCallbacks()
		{
			if (CriAtom.HasBeatSyncCallback)
			{
				CRIWARE1982DA00();
			}
		}

		public static bool GetAudioEffectInterfaceList(out global::System.Collections.Generic.List<global::System.IntPtr> effect_interface_list)
		{
			bool flag = IsLibraryInitialized();
			if (flag)
			{
				effect_interface_list = null;
			}
			else
			{
				if (effectInterfaceList == null)
				{
					effectInterfaceList = new global::System.Collections.Generic.List<global::System.IntPtr>();
				}
				effect_interface_list = effectInterfaceList;
			}
			return !flag;
		}

		public static void SetConfigParameters(int max_virtual_voices, int max_voice_limit_groups, int max_categories, byte max_aisacs, byte max_bus_sends, int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame, int max_cuelink_callbacks_per_frame, int num_standard_memory_voices, int num_standard_streaming_voices, int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices, int output_sampling_rate, int num_asr_output_channels, CriAtom.SpeakerMapping speakerMapping, bool uses_in_game_preview, float server_frequency, int max_parameter_blocks, int categories_per_playback, int max_faders, int num_buses, float max_pitch, CriAtomEx.SoundRendererType sound_renderer_type, bool enable_sonicsync_for_common)
		{
			CRIWARE893F494B(max_virtual_voices, max_voice_limit_groups, max_categories, max_aisacs, max_bus_sends, max_sequence_events_per_frame, max_beatsync_callbacks_per_frame, max_cuelink_callbacks_per_frame, num_standard_memory_voices, num_standard_streaming_voices, num_hca_mx_memory_voices, num_hca_mx_streaming_voices, output_sampling_rate, num_asr_output_channels, speakerMapping, uses_in_game_preview, server_frequency, max_parameter_blocks, categories_per_playback, max_faders, num_buses, max_pitch, sound_renderer_type, enable_sonicsync_for_common);
			isConfigured = true;
		}

		public static void SetConfigMonitorParametes(int max_preview_objects, int communication_buffer_size, int playback_position_update_interval)
		{
			CRIWAREA1992BC3((uint)max_preview_objects, (uint)((communication_buffer_size & 0x3FFFFF) << 10), playback_position_update_interval);
		}

		public static void SetConfigAdditionalParameters_EDITOR(bool enable_user_pcm_output, int user_pcm_buffer_length)
		{
			CRIWARE7402012B(enable_user_pcm_output);
		}

		public static void SetConfigAdditionalParameters_PC(long buffering_time_pc, bool use_microsoft_spatial_sound)
		{
			CRIWARE88F0008E(buffering_time_pc, use_microsoft_spatial_sound);
		}

		public static void SetConfigAdditionalParameters_LINUX(CriAtomConfig.LinuxOutput output, int pulse_latency_usec)
		{
			CRIWAREC2F00A9B((int)output, pulse_latency_usec);
		}

		public static void SetConfigAdditionalParameters_IOS(bool enable_sonicsync, uint buffering_time_ios, bool override_ipod_music_ios)
		{
			CRIWAREA69F40B7(enable_sonicsync, buffering_time_ios, override_ipod_music_ios);
		}

		public static void SetConfigAdditionalParameters_ANDROID(bool enable_sonicsync, int num_low_delay_memory_voices, int num_low_delay_streaming_voices, int sound_buffering_time, int sound_start_buffering_time, bool use_fast_mixer, bool use_aaudio, int stream_type)
		{
			CRIWAREB8664B63(enable_sonicsync, num_low_delay_memory_voices, num_low_delay_streaming_voices, sound_buffering_time, sound_start_buffering_time, use_fast_mixer, enable_sonicsync ? stream_type : 0);
			// ReSekai: this code came from the Android build and runs elsewhere too (WebGL); the Java part only works on Android.
			if (use_fast_mixer && global::UnityEngine.Application.platform == global::UnityEngine.RuntimePlatform.Android)
			{
				using (global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				{
					global::UnityEngine.AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity");
					global::System.Exception ex2;
					bool flag;
					try
					{
						CRIWAREB09AD891(androidJavaObject.GetRawObject());
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (androidJavaObject != null)
						{
							flag = true;
							goto IL_00e1;
						}
						flag = true;
						goto IL_00f0;
					}
					ex2 = null;
					flag = false;
					goto IL_00e1;
					IL_00f0:
					if (ex2 != null)
					{
						throw ex2;
					}
					if (!flag)
					{
					}
					goto end_IL_0062;
					IL_00e1:
					((global::System.IDisposable)androidJavaObject).Dispose();
					goto IL_00f0;
					end_IL_0062:;
				}
			}
			CRIWAREF27CB8CB(use_aaudio);
		}

		public static void SetConfigAdditionalParameters_VITA(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, int num_mana_decoders)
		{
		}

		public static void SetConfigAdditionalParameters_PS4(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, bool use_audio3d, int num_audio3d_memory_voices, int num_audio3d_streaming_voices)
		{
		}

		public static void SetConfigAdditionalParameters_PS5(int max_channel_ports, int max_object_ports)
		{
		}

		public static void SetConfigAdditionalParameters_SWITCH(bool enable_sonicsync, int num_opus_memory_voices, int num_opus_streaming_voices, bool init_socket)
		{
		}

		public static void SetConfigAdditionalParameters_WEBGL(int num_webaudio_voices)
		{
		}

		public static void SetMaxSamplingRateForStandardVoicePool(int sampling_rate_for_memory, int sampling_rate_for_streaming)
		{
			CRIWARE03B9E389(sampling_rate_for_memory, sampling_rate_for_streaming);
		}

		public static int GetRequiredMaxVirtualVoices(CriAtomConfig atomConfig)
		{
			CriAtomConfig.StandardVoicePoolConfig standardVoicePoolConfig = atomConfig.standardVoicePoolConfig;
			CriAtomConfig.HcaMxVoicePoolConfig hcaMxVoicePoolConfig = atomConfig.hcaMxVoicePoolConfig;
			CriAtomConfig.AndroidLowLatencyStandardVoicePoolConfig androidLowLatencyStandardVoicePoolConfig = atomConfig.androidLowLatencyStandardVoicePoolConfig;
			int memoryVoices = standardVoicePoolConfig.memoryVoices;
			int streamingVoices = standardVoicePoolConfig.streamingVoices;
			int memoryVoices2 = hcaMxVoicePoolConfig.memoryVoices;
			return streamingVoices + memoryVoices + hcaMxVoicePoolConfig.streamingVoices + memoryVoices2 + androidLowLatencyStandardVoicePoolConfig.memoryVoices + androidLowLatencyStandardVoicePoolConfig.streamingVoices;
		}

		public static void InitializeLibrary()
		{
			int num = initializationCount;
			initializationCount = num + 1;
			if (num != 0)
			{
				return;
			}
			if (IsLibraryInitialized())
			{
				FinalizeLibrary();
				initializationCount = 1;
			}
			if (!isConfigured)
			{
				global::UnityEngine.Debug.Log("[CRIWARE] Atom initialization parameters are not configured. Initializes Atom by default parameters.");
			}
			CriFsPlugin.InitializeLibrary();
			CRIWARE2EA3E3EA();
			if (effectInterfaceList != null)
			{
				for (int num2 = 0; num2 < effectInterfaceList.Count; num2++)
				{
					bool flag = CriAtomExAsr.criAtomExAsr_RegisterEffectInterface(effectInterfaceList[num2]);
				}
				CriAtomServer.CreateInstance();
				CriAtomListener.CreateDummyNativeListener();
			}
			else
			{
				CriAtomServer.CreateInstance();
				CriAtomListener.CreateDummyNativeListener();
			}
		}

		public static bool IsLibraryInitialized()
		{
			return CRIWARE5DA58264();
		}

		public static void FinalizeLibrary()
		{
			int num = initializationCount;
			initializationCount = num + -1;
			if (num + -1 < 0)
			{
				initializationCount = 0;
				if (!IsLibraryInitialized())
				{
					return;
				}
			}
			if (initializationCount == 0)
			{
				CriAtomListener.DestroyDummyNativeListener();
				CriAtomServer.DestroyInstance();
				CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Atom);
				global::System.Collections.Generic.List<global::System.IntPtr> list = effectInterfaceList;
				if (list != null)
				{
					global::System.Collections.Generic.List<global::System.IntPtr> list2 = effectInterfaceList;
					list.Clear();
					effectInterfaceList = null;
				}
				CRIWARE350A7D20();
				CriAtomPlugin.OnFinalized?.Invoke();
				CriAtomPlugin.OnFinalized = null;
				CriFsPlugin.FinalizeLibrary();
			}
		}

		public static void Pause(bool pause)
		{
			if (isInitialized)
			{
				CRIWAREF96375A3(pause);
			}
		}

		public static Common.CpuUsage GetCpuUsage()
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			if (realtimeSinceStartup - timeSinceStartup > 1f)
			{
				CriAtomEx.GetPerformanceInfo(out var info);
				cpuUsage = new Common.CpuUsage
				{
					last = (float)info.lastServerTime * 100f / (float)info.averageServerInterval,
					average = (float)info.averageServerTime * 100f / (float)info.averageServerInterval,
					peak = (float)info.maxServerTime * 100f / (float)info.averageServerInterval
				};
				CriAtomEx.ResetPerformanceMonitor();
				timeSinceStartup = realtimeSinceStartup;
			}
			return cpuUsage;
		}

		public static int GetOutputSamplingRate()
		{
			return CRIWAREB6760528();
		}

		public static int GetOutputChannels()
		{
			return CRIWAREB92B9B3C();
		}

		public static bool IsInitializedForPcmOutput()
		{
			return false;
		}

		public static ushort GetLoopCountParameterId()
		{
			ushort num = CRIWARECC7FD29F(CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT);
			if (CRIATOMPARAMETER2_ID_INVALID != num)
			{
				return num;
			}
			throw new global::System.Exception("GetNativeParameterId failed.");
		}

		public static void DecryptAcb(global::System.IntPtr acb_hn, ulong key, ulong nonce)
		{
			temporalStorage = key ^ 0x17D207B5350050L;
			CRIWARE7460322F(acb_hn, CallbackFromNative, (nint)0);
			temporalStorage = 0uL;
		}

		public static FileOpenCondition GetFileOpenCondition()
		{
			bool numBinds = CriFs.GetNumBinds(out var curNum, out var _, out var limit);
			bool numOpenedFiles = CriFs.GetNumOpenedFiles(out var curNum2, out var _, out var limit2);
			bool numUsedLoaders = CriFs.GetNumUsedLoaders(out var curNum3, out var _, out var limit3);
			return new FileOpenCondition
			{
				freeBindsCount = limit - curNum,
				freeFilesCount = limit2 - curNum2,
				freeLoadersCount = limit3 - curNum3
			};
		}

		[global::AOT.MonoPInvokeCallbackAttribute(typeof(CallbackFromNativeDelegate))]
		private static ulong CallbackFromNative(global::System.IntPtr ptr1)
		{
			return temporalStorage;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE893F494B(int max_virtual_voices, int max_voice_limit_groups, int max_categories, byte max_aisacs, byte max_bus_sends, int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame, int max_cuelink_callbacks_per_frame, int num_standard_memory_voices, int num_standard_streaming_voices, int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices, int output_sampling_rate, int num_asr_output_channels, CriAtom.SpeakerMapping speakerMapping, bool uses_in_game_preview, float server_frequency, int max_parameter_blocks, int categories_per_playback, int max_faders, int num_buses, float max_pitch, CriAtomEx.SoundRendererType sound_renderer_type, bool enable_sonicsync_for_common);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREA1992BC3(uint max_preivew_objects, uint communication_buffer_size, int playback_position_update_interval);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE7402012B(bool enable_user_pcm_out_mode);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE88F0008E(long buffering_time_pc, bool use_microsoft_spatial_sound);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREC2F00A9B(int output, int pulse_latency_usec);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREA69F40B7(bool enable_sonicsync, uint buffering_time_ios, bool override_ipod_music_ios);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREB8664B63(bool enable_sonicsync, int num_low_delay_memory_voices, int num_low_delay_streaming_voices, int sound_buffering_time, int sound_start_buffering_time, bool apply_hw_property, int stream_type);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREB09AD891(global::System.IntPtr android_context);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREF27CB8CB(bool flag);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE2EA3E3EA();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern bool CRIWARE5DA58264();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE350A7D20();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREF96375A3(bool pause);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern uint CRIWAREC8EE65D6();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWAREDFACE175(int code);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWAREB2032086(global::System.IntPtr cbfunc, string separator_string);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWARE652F4785(global::System.IntPtr cbfunc);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE6376514D();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWARE8BB08498(global::System.IntPtr cbfunc);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE1982DA00();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWARED35B0F10(global::System.IntPtr cbfunc);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREB9EDC2C9();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE03B9E389(int sampling_rate_for_memory, int sampling_rate_for_streaming);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWARE3D80594E();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWARE86FB4BFD();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWARE7460322F(global::System.IntPtr acb_hn, CallbackFromNativeDelegate func, global::System.IntPtr obj);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern ushort CRIWARECC7FD29F(int id);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool CRIWARE1EE000FF();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int CRIWAREB6760528();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int CRIWAREB92B9B3C();

		static CriAtomPlugin()
		{
			CriAtomPlugin.OnFinalized = null;
			effectInterfaceList = null;
			isConfigured = false;
			timeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT = 0;
			CRIATOMPARAMETER2_ID_INVALID = ushort.MaxValue;
			temporalStorage = 0uL;
		}
	}
}

#endif
