using System;
using System.Runtime.InteropServices;
using CriWare;

namespace CP.CRI
{
	public static class CriAtomExPlayerExtentions
	{
		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern uint criAtomExPlayer_Start(global::System.IntPtr player);

		public static uint StartWithoutPlayback(this global::CriWare.CriAtomExPlayer explayer)
		{
			return criAtomExPlayer_Start(explayer.nativeHandle);
		}
	}
}
