#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare
{
	public static class CriFsPlugin
	{
		private static int initializationCount = 0;

		private static bool isConfigured = false;

		public static int defaultInstallBufferSize = 4194304;

		public static int installBufferSize = 4194304;

		public static bool isInitialized => initializationCount > 0;

		public static void SetConfigParameters(int num_loaders, int num_binders, int num_installers, int argInstallBufferSize, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check)
		{
			CRIWARED671D92C(num_loaders, num_binders, num_installers, max_path, minimize_file_descriptor_usage, enable_crc_check);
			installBufferSize = argInstallBufferSize;
			isConfigured = true;
		}

		public static void SetReadDeviceEnabled(int deviceId, bool enabled)
		{
			if (deviceId == 0 && !enabled)
			{
				global::UnityEngine.Debug.LogError("[CRIWARE] Read Device 0 should never be disabled.");
			}
			else
			{
				criFs_SetReadDeviceEnabled(deviceId, enabled);
			}
		}

		public static void SetConfigAdditionalParameters_EDITOR(int additionalLoaders)
		{
		}

		public static void SetConfigAdditionalParameters_ANDROID(int device_read_bps)
		{
			criFsUnity_SetConfigAdditionalParameters_ANDROID(device_read_bps);
		}

		public static void SetMemoryFileSystemThreadPriorityExperimentalAndroid(int prio)
		{
			criFsUnity_SetMemoryFileSystemThreadPriority_ANDROID(prio);
		}

		public static void SetDataDecompressionThreadPriorityExperimentalAndroid(int prio)
		{
			criFsUnity_SetDataDecompressionThreadPriority_ANDROID(prio);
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
					global::UnityEngine.Debug.Log("[CRIWARE] FileSystem initialization parameters are not configured. Initializes FileSystem by default parameters.");
				}
				CRIWARE8B8CF7AE();
			}
		}

		public static bool IsLibraryInitialized()
		{
			return CRIWARE7DA1D7FD();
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
				CriFsServer.DestroyInstance();
				installBufferSize = defaultInstallBufferSize;
				CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Fs);
				CRIWARE60FEBD39();
			}
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARED671D92C(int num_loaders, int num_binders, int num_installers, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE8B8CF7AE();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern bool CRIWARE7DA1D7FD();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWARE60FEBD39();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern uint CRIWARE381EB0B3();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern uint criFsLoader_GetRetryCount();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFs_SetReadDeviceEnabled(int device_id, bool enabled);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criFsUnity_SetConfigAdditionalParameters_ANDROID(int device_read_bps);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void criFsUnity_SetMemoryFileSystemThreadPriority_ANDROID(int prio);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void criFsUnity_SetDataDecompressionThreadPriority_ANDROID(int prio);
	}
}

#endif
