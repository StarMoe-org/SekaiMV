#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriAtomExLatencyEstimator
	{
		public enum Status
		{
			Stop,
			Processing,
			Done,
			Error
		}

		public struct EstimatorInfo
		{
			public Status status;

			public uint estimated_latency;
		}

		public static void InitializeModule()
		{
			criAtomLatencyEstimator_Initialize_ANDROID();
		}

		public static void FinalizeModule()
		{
			criAtomLatencyEstimator_Finalize_ANDROID();
		}

		public static EstimatorInfo GetCurrentInfo()
		{
			return criAtomLatencyEstimator_GetCurrentInfo_ANDROID();
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomLatencyEstimator_Initialize_ANDROID();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomLatencyEstimator_Finalize_ANDROID();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern EstimatorInfo criAtomLatencyEstimator_GetCurrentInfo_ANDROID();
	}
}

#endif
