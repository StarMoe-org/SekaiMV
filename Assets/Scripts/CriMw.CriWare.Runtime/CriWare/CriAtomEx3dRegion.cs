#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomEx3dRegion : CriDisposable
	{
		public struct Config
		{
			public int reserved;
		}

		private static class UnsafeNativeMethods
		{
			[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
			internal static extern global::System.IntPtr criAtomEx3dRegion_Create(ref Config config, global::System.IntPtr work, int work_size);

			[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
			internal static extern void criAtomEx3dRegion_Destroy(global::System.IntPtr ex_3d_region);

			[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
			internal static extern bool criAtomEx3dRegion_IsDestroyable(global::System.IntPtr ex3dRegion);
		}

		private global::System.IntPtr handle = (nint)0;

		public global::System.IntPtr nativeHandle => handle;

		public CriAtomEx3dRegion()
		{
			Config config = default;
			handle = UnsafeNativeMethods.criAtomEx3dRegion_Create(ref config, (nint)0, 0);
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
		}

		public override void Dispose()
		{
			Dispose(disposing: true);
		}

		private void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			if (!(handle != (nint)0))
			{
				if (!disposing)
				{
					return;
				}
			}
			else
			{
				UnsafeNativeMethods.criAtomEx3dRegion_Destroy(handle);
				handle = (nint)0;
				if (!disposing)
				{
					return;
				}
			}
			global::System.GC.SuppressFinalize(this);
		}

		~CriAtomEx3dRegion()
		{
			Dispose(disposing: false);
		}

		public bool IsDestroyable()
		{
			return UnsafeNativeMethods.criAtomEx3dRegion_IsDestroyable(handle);
		}
	}
}

#endif
