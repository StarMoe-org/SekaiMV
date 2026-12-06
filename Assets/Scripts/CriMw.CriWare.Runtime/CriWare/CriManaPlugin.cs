#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using CriWare.CriMana;
using CriWare.CriMana.Detail;
using UnityEngine;
using UnityEngine.Rendering;

namespace CriWare
{
	public class CriManaPlugin
	{
		private static int initializationCount = 0;

		private static bool isConfigured = false;

		private static bool enabledMultithreadedRendering = false;

		public static int renderingEventOffset = 1129775104;

		public static bool isInitialized => initializationCount > 0;

		public static bool isMultithreadedRenderingEnabled => enabledMultithreadedRendering;

		public static void SetConfigParameters(bool graphicsMultiThreaded, int num_decoders, int max_num_of_entries)
		{
			global::UnityEngine.Rendering.GraphicsDeviceType graphicsDeviceType = global::UnityEngine.SystemInfo.graphicsDeviceType;
			int offset = renderingEventOffset;
			enabledMultithreadedRendering = graphicsMultiThreaded;
			Common.criWareUnity_SetRenderingEventOffsetForMana(offset);
			CRIWARE61D25984((int)graphicsDeviceType, enabledMultithreadedRendering, num_decoders, max_num_of_entries);
			isConfigured = true;
		}

		private static void SetupVp9()
		{
			global::System.Type vp9ExpansionClass = GetVp9ExpansionClass();
			if (vp9ExpansionClass == null)
			{
				return;
			}
			if (IsVp9CodecSupported())
			{
				global::System.Reflection.MethodInfo method = vp9ExpansionClass.GetMethod("SetupVp9Decoder");
				if (method == null)
				{
					global::UnityEngine.Debug.LogError("[CRIWARE] ERROR: CriManaVp9.SetupVp9Decoder method is not found.");
				}
				else
				{
					method.Invoke(null, null);
				}
			}
			else
			{
				global::UnityEngine.Debug.Log("[CRIWARE] VP9 video playback is not supported on the current platform.");
			}
		}

		[global::System.ObsoleteAttribute("Use CriWareVITA.EnableH264Playback and CriWareVITA.SetH264DecoderMaxSize instead.")]
		public static void SetConfigAdditonalParameters_VITA(bool use_h264_playback, int width, int height)
		{
		}

		public static void SetConfigAdditonalParameters_PC(bool use_h264_playback)
		{
		}

		public static void UseLegacyDecoder_PC(bool useLegacyDecoder)
		{
		}

		public static bool IsLegacyDecoderUsed_PC()
		{
			return false;
		}

		public static void SetConfigAdditonalParameters_ANDROID(bool enable_buffer_output_for_h264, bool enable_buffer_output_for_vp9)
		{
			// ReSekai: this code came from the Android build and runs elsewhere too (WebGL); the Java part only works on Android.
			if (global::UnityEngine.Application.platform != global::UnityEngine.RuntimePlatform.Android)
			{
				return;
			}
			global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass("android.os.Build$VERSION");
			global::System.Exception ex2;
			try
			{
				if (androidJavaClass.GetStatic<int>("SDK_INT") >= 16)
				{
					criManaUnity_SetConfigAdditionalParameters_ANDROID(enable_buffer_output_for_h264, enable_buffer_output_for_vp9);
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (androidJavaClass == null)
				{
					goto IL_0094;
				}
				goto IL_0085;
			}
			ex2 = null;
			goto IL_0085;
			IL_0094:
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
			IL_0085:
			((global::System.IDisposable)androidJavaClass).Dispose();
			goto IL_0094;
		}

		public static void SetConfigAdditonalParameters_WEBGL(string webworkerPath, uint heapSize)
		{
		}

		public static void InitializeLibrary()
		{
			int num = initializationCount;
			initializationCount = num + 1;
			if (num == 0)
			{
				if (IsLibraryInitialized())
				{
					FinalizeLibrary();
					initializationCount = 1;
				}
				if (!isConfigured)
				{
					global::UnityEngine.Debug.Log("[CRIWARE] Mana initialization parameters are not configured. Initializes Mana by default parameters.");
				}
				CriFsPlugin.InitializeLibrary();
				CriAtomPlugin.InitializeLibrary();
				SetupVp9();
				CRIWARECF1918FA();
				global::CriWare.CriMana.Detail.AutoResisterRendererResourceFactories.InvokeAutoRegister();
			}
		}

		public static bool IsLibraryInitialized()
		{
			return CRIWARE39B9723F();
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
				CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Mana);
				CRIWAREEA336D77();
				global::CriWare.CriMana.Detail.RendererResourceFactory.DisposeAllFactories();
				CriAtomPlugin.FinalizeLibrary();
				CriFsPlugin.FinalizeLibrary();
			}
		}

		public static bool IsCodecSupported(global::CriWare.CriMana.CodecType codecType)
		{
			switch (codecType)
			{
			case global::CriWare.CriMana.CodecType.VP9:
				return IsVp9CodecSupported();
			case global::CriWare.CriMana.CodecType.H264:
				if (global::UnityEngine.SystemInfo.graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2)
				{
					break;
				}
				return global::CriWare.CriMana.Detail.RendererResourceAndroidH264Rgb.IsSupported();
			default:
				global::UnityEngine.Debug.LogError("[CRIWARE] Invalid format " + codecType.ToString() + " is specified to CriManaPlugin.IsCodecSupported.");
				return false;
			case global::CriWare.CriMana.CodecType.SofdecPrime:
				break;
			}
			return true;
		}

		private static global::System.Type GetVp9ExpansionClass()
		{
			global::System.Type type = global::System.Type.GetType("CriManaVp9");
			if (type == null)
			{
				return global::System.Type.GetType("CriWare.CriManaVp9, CriMw.CriWare.Vp9.Runtime");
			}
			return type;
		}

		private static bool IsVp9CodecSupported()
		{
			global::System.Type vp9ExpansionClass = GetVp9ExpansionClass();
			if (!(vp9ExpansionClass == null))
			{
				global::System.Reflection.MethodInfo method = vp9ExpansionClass.GetMethod("SupportCurrentPlatform");
				if (method == null)
				{
					global::UnityEngine.Debug.Log("function not found");
					return false;
				}
				object obj = method.Invoke(null, null);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				return (bool)obj;
			}
			return false;
		}

		private static bool IsH264CodecSupported()
		{
			if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2)
			{
				return global::CriWare.CriMana.Detail.RendererResourceAndroidH264Rgb.IsSupported();
			}
			return true;
		}

		public static void SetDecodeThreadPriorityAndroidExperimental(int prio)
		{
			criManaUnity_SetDecodeThreadPriority_ANDROID(prio);
		}

		public static bool ShouldSampleRed(global::UnityEngine.Rendering.GraphicsDeviceType type, global::System.IntPtr tex_ptr)
		{
			if (type == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3)
			{
				return criManaUnity_ShouldSwitchTextureSampleColorToRedGLES30_ANDROID(tex_ptr);
			}
			return false;
		}

		public static void UseStreamerManager(bool flag)
		{
			criMana_UseStreamerManager(flag);
		}

		public static bool IsStreamerManagerUsed()
		{
			return criMana_IsStreamerManagerUsed();
		}

		public static void Lock()
		{
			CRIWAREECDDBD10();
		}

		public static void Unlock()
		{
			CRIWARE9DF42D29();
		}

		public static uint GetPrimeBufferAlignmentSize()
		{
			return CRIWARE747D292C();
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE61D25984(int graphics_api, bool graphics_multi_threaded, int num_decoders, int num_of_max_entries);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARECF1918FA();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern bool CRIWARE39B9723F();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREEA336D77();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWAREEB04B642(bool flag);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWAREECDDBD10();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void CRIWARE9DF42D29();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint CRIWARE747D292C();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void criMana_UseStreamerManager(bool flag);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern bool criMana_IsStreamerManagerUsed();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern uint CRIWARE19DE17CC();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void criManaUnity_SetDecodeThreadPriority_ANDROID(int prio);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criManaUnity_SetConfigAdditionalParameters_ANDROID(bool buffer_h264, bool buffer_vp9);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern bool criManaUnity_IsBufferOutputForH264Enabled_ANDROID();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void criManaUnity_EnableSwitchTextureSampleColorGLES30_ANDROID();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criManaUnity_ShouldSwitchTextureSampleColorToRedGLES30_ANDROID(global::System.IntPtr tex_ptr);
	}
}

#endif
