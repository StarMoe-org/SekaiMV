#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;
using CriWare.CriAtomDebugDetail;

namespace CriWare
{
	public static class CriAtomExAcbDebug
	{
		public struct AcbInfo
		{
			public string name;

			public uint size;

			public uint version;

			public CriAtomEx.CharacterEncoding characterEncoding;

			public float volume;

			public int numCues;
		}

		private struct AcbInfoForMarshaling
		{
			public global::System.IntPtr namePtr;

			public uint size;

			public uint version;

			public CriAtomEx.CharacterEncoding characterEncoding;

			public float volume;

			public int numCues;

			public void Convert(out AcbInfo x)
			{
				x = default;
				x.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(namePtr);
				uint num = size;
				uint num2 = version;
				x.size = num;
				x.version = num2;
				x.characterEncoding = characterEncoding;
				x.volume = volume;
				x.numCues = numCues;
			}
		}

		public static bool GetAcbInfo(CriAtomExAcb acb, out AcbInfo acbInfo)
		{
			acbInfo = default;
			int num = criAtomExAcb_GetAcbInfo(acb.nativeHandle, out var acbInfo2);
			acbInfo.name = global::CriWare.CriAtomDebugDetail.Utility.PtrToStringAutoOrNull(acbInfo2.namePtr);
			acbInfo.size = acbInfo2.size;
			acbInfo.version = acbInfo2.version;
			acbInfo.characterEncoding = acbInfo2.characterEncoding;
			acbInfo.volume = acbInfo2.volume;
			acbInfo.numCues = acbInfo2.numCues;
			return num == 1;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criAtomExAcb_GetAcbInfo(global::System.IntPtr acbHn, out AcbInfoForMarshaling acbInfo);
	}
}

#endif
