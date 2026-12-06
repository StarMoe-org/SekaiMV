#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriAtomExDebug
	{
		public struct ResourcesInfo
		{
			public CriAtomEx.ResourceUsage virtualVoiceUsage;

			public CriAtomEx.ResourceUsage sequenceUsage;

			public CriAtomEx.ResourceUsage sequenceTrackUsage;

			public CriAtomEx.ResourceUsage sequenceTrackItemUsage;

			public CriAtomEx.ResourceUsage parameterBlock;

			public CriAtomEx.ResourceUsage beatSyncInfo;

			public CriAtomEx.ResourceUsage beatSyncTransitionSetting;

			public CriAtomEx.ResourceUsage beatSyncJob;
		}

		public static void GetResourcesInfo(out ResourcesInfo resourcesInfo)
		{
			criAtomExDebug_GetResourcesInfo(out resourcesInfo);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExDebug_GetResourcesInfo(out ResourcesInfo resourcesInfo);
	}
}

#endif
