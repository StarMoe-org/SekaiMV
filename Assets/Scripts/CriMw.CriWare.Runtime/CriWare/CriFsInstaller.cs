#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriFsInstaller : CriDisposable
	{
		public enum Status
		{
			Stop,
			Busy,
			Complete,
			Error
		}

		private enum CopyPolicy
		{
			Always
		}

		private byte[] installBuffer;

		private global::System.Runtime.InteropServices.GCHandle installBufferGch;

		private global::System.IntPtr handle;

		public CriFsInstaller()
		{
			string message;
			if (CriFsPlugin.IsLibraryInitialized())
			{
				handle = (nint)0;
				int num = criFsInstaller_Create(out handle, CopyPolicy.Always);
				if (!(handle == (nint)0))
				{
					CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Fs);
					return;
				}
				message = "criFsInstaller_Create() failed.";
			}
			else
			{
				message = "CriFsPlugin is not initialized.";
			}
			throw new global::System.Exception(message);
		}

		public override void Dispose()
		{
			Dispose(disposing: true);
			global::System.GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			if (handle != (nint)0)
			{
				int num = criFsInstaller_Destroy(handle);
				handle = (nint)0;
			}
			if (disposing && installBuffer != null)
			{
				installBufferGch.Free();
				installBuffer = null;
			}
		}

		public void Copy(CriFsBinder binder, string srcPath, string dstPath, int installBufferSize)
		{
			string src_path = (srcPath.StartsWith("http:") ? ("net2:" + srcPath) : (srcPath.StartsWith("https:") ? ("net2:" + srcPath) : srcPath));
			global::System.IntPtr binder2;
			global::System.IntPtr installer;
			nint buffer;
			long buffer_size;
			if (installBufferSize >= 1)
			{
				installBuffer = new byte[installBufferSize];
				installBufferGch = global::System.Runtime.InteropServices.GCHandle.Alloc(installBuffer, global::System.Runtime.InteropServices.GCHandleType.Pinned);
				binder2 = binder?.nativeHandle ?? ((global::System.IntPtr)(nint)0);
				installer = handle;
				buffer = installBufferGch.AddrOfPinnedObject();
				buffer_size = installBuffer.Length;
			}
			else
			{
				installer = handle;
				binder2 = binder?.nativeHandle ?? ((global::System.IntPtr)(nint)0);
				buffer = 0;
				buffer_size = 0L;
			}
			criFsInstaller_Copy(installer, binder2, src_path, dstPath, buffer, buffer_size);
		}

		public void Stop()
		{
			if (handle != (nint)0)
			{
				criFsInstaller_Stop(handle);
			}
		}

		public Status GetStatus()
		{
			if (!(handle != (nint)0))
			{
				return Status.Stop;
			}
			int num = criFsInstaller_GetStatus(handle, out var status);
			return status;
		}

		public float GetProgress()
		{
			if (!(handle != (nint)0))
			{
				return 0f;
			}
			int num = criFsInstaller_GetProgress(handle, out var progress);
			return progress;
		}

		public static void ExecuteMain()
		{
			criFsInstaller_ExecuteMain();
		}

		~CriFsInstaller()
		{
			Dispose(disposing: false);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern int criFsInstaller_ExecuteMain();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsInstaller_Create(out global::System.IntPtr installer, CopyPolicy option);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsInstaller_Destroy(global::System.IntPtr installer);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsInstaller_Copy(global::System.IntPtr installer, global::System.IntPtr binder, string src_path, string dst_path, global::System.IntPtr buffer, long buffer_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsInstaller_Stop(global::System.IntPtr installer);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsInstaller_GetStatus(global::System.IntPtr installer, out Status status);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsInstaller_GetProgress(global::System.IntPtr installer, out float progress);
	}
}

#endif
