#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare
{
	public class Common
	{
		public struct CpuUsage
		{
			public float last;

			public float average;

			public float peak;
		}

		private const string scriptVersionString = "1.02.02(2.42.33_GetTimeAndScaleSyncedWithAudio)";

		public const bool supportsCriFsInstaller = true;

		public const bool supportsCriFsWebInstaller = true;

#if UNITY_WEBGL && !UNITY_EDITOR
		// ReSekai web: the CRI LE WebGL libraries are linked into the page (Plugins/WebGL/CriWare, with ReSekaiCriShim.c).
		public const string pluginName = "__Internal";
#else
		public const string pluginName = "cri_ware_unity";
#endif

		public const global::System.Runtime.InteropServices.CallingConvention pluginCallingConvention = global::System.Runtime.InteropServices.CallingConvention.Winapi;

		private static global::UnityEngine.GameObject _managerObject;

		public static string streamingAssetsPath
		{
			get
			{
				if (global::UnityEngine.Application.platform == global::UnityEngine.RuntimePlatform.Android)
				{
					return "";
				}
				return global::UnityEngine.Application.streamingAssetsPath;
			}
		}

		public static string installTargetPath => global::UnityEngine.Application.persistentDataPath;

#if UNITY_WEBGL && !UNITY_EDITOR
		// ReSekai web: WebGL players have no UnityEngine.Caching (and install nothing).
		public static string installCachePath => global::UnityEngine.Application.temporaryCachePath;
#else
		public static string installCachePath => global::UnityEngine.Caching.currentCacheForWriting.path;
#endif

		public static global::UnityEngine.GameObject managerObject
		{
			get
			{
				if (_managerObject == null)
				{
					_managerObject = global::UnityEngine.GameObject.Find("/CRIWARE");
					if (_managerObject == null)
					{
						_managerObject = new global::UnityEngine.GameObject("CRIWARE");
					}
					global::UnityEngine.Object.DontDestroyOnLoad(_managerObject);
				}
				return _managerObject;
			}
		}

		public static bool IsStreamingAssetsPath(string path)
		{
			if (global::System.IO.Path.IsPathRooted(path))
			{
				return false;
			}
			return (uint)path.IndexOf(':') >> 31 != 0;
		}

		public static string GetScriptVersionString()
		{
			return "1.02.02(2.42.33_GetTimeAndScaleSyncedWithAudio)";
		}

		public static int GetBinaryVersionNumber()
		{
			return CRIWARECE8DBD94();
		}

		public static int GetRequiredBinaryVersionNumber()
		{
			return 16843521;
		}

		public static bool CheckBinaryVersionCompatibility()
		{
			int num = CRIWARECE8DBD94();
			if (num != 16843521)
			{
				global::UnityEngine.Debug.LogError("CRI runtime library is not compatible. Confirm the version number.");
			}
			return num == 16843521;
		}

		public static uint GetFsMemoryUsage()
		{
			return CriFsPlugin.CRIWARE381EB0B3();
		}

		public static uint GetAtomMemoryUsage()
		{
			return CriAtomPlugin.CRIWAREC8EE65D6();
		}

		public static uint GetManaMemoryUsage()
		{
			return CriManaPlugin.CRIWARE19DE17CC();
		}

		public static CpuUsage GetAtomCpuUsage()
		{
			return CriAtomPlugin.GetCpuUsage();
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern int CRIWARECE8DBD94();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		public static extern void criWareUnity_SetRenderingEventOffsetForMana(int offset);
	}
}

#endif
