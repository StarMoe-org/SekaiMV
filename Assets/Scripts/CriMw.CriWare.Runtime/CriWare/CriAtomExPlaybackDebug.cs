#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriAtomExPlaybackDebug
	{
		public static bool GetParameter(CriAtomExPlayback playback, CriAtomEx.Parameter parameterId, out float value)
		{
			return criAtomExPlayback_GetParameterFloat32(playback.id, (int)parameterId, out value) == 1;
		}

		public static bool GetParameter(CriAtomExPlayback playback, CriAtomEx.Parameter parameterId, out uint value)
		{
			return criAtomExPlayback_GetParameterUint32(playback.id, (int)parameterId, out value) == 1;
		}

		public static bool GetParameter(CriAtomExPlayback playback, CriAtomEx.Parameter parameterId, out int value)
		{
			return criAtomExPlayback_GetParameterSint32(playback.id, (int)parameterId, out value) == 1;
		}

		public static bool GetAisacControl(CriAtomExPlayback playback, uint controlId, out float value)
		{
			return criAtomExPlayback_GetAisacControlById(playback.id, controlId, out value) == 1;
		}

		public static bool GetAisacControl(CriAtomExPlayback playback, string controlName, out float value)
		{
			return criAtomExPlayback_GetAisacControlByName(playback.id, controlName, out value) == 1;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExPlayback_GetParameterFloat32(uint id, int parameterId, out float value);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExPlayback_GetParameterUint32(uint id, int parameterId, out uint value);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExPlayback_GetParameterSint32(uint id, int parameterId, out int value);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExPlayback_GetAisacControlById(uint id, uint controlId, out float value);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExPlayback_GetAisacControlByName(uint id, string controlName, out float value);
	}
}

#endif
