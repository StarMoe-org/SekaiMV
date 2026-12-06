#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriFsLoader : CriDisposable
	{
		public enum Status
		{
			Stop,
			Loading,
			Complete,
			Error
		}

		private global::System.IntPtr handle;

		private global::System.Runtime.InteropServices.GCHandle dstGch;

		private global::System.Runtime.InteropServices.GCHandle srcGch;

		public CriFsLoader()
		{
			string message;
			if (CriFsPlugin.IsLibraryInitialized())
			{
				handle = (nint)0;
				int num = criFsLoader_Create(out handle);
				if (!(handle == (nint)0))
				{
					CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Fs);
					return;
				}
				message = "criFsLoader_Create() failed.";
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
				int num = criFsLoader_Destroy(handle);
				handle = (nint)0;
			}
			if (disposing)
			{
				if (dstGch.IsAllocated)
				{
					dstGch.Free();
				}
				if (srcGch.IsAllocated)
				{
					srcGch.Free();
				}
			}
		}

		public void Load(CriFsBinder binder, string path, long fileOffset, long loadSize, byte[] buffer)
		{
			dstGch = global::System.Runtime.InteropServices.GCHandle.Alloc(buffer, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			criFsLoader_Load(binder: binder?.nativeHandle ?? ((global::System.IntPtr)(nint)0), loader: handle, path: path, offset: fileOffset, load_size: loadSize, buffer: dstGch.AddrOfPinnedObject(), buffer_size: buffer.Length);
		}

		public void LoadById(CriFsBinder binder, int id, long fileOffset, long loadSize, byte[] buffer)
		{
			dstGch = global::System.Runtime.InteropServices.GCHandle.Alloc(buffer, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			criFsLoader_LoadById(binder: binder?.nativeHandle ?? ((global::System.IntPtr)(nint)0), loader: handle, id: id, offset: fileOffset, load_size: loadSize, buffer: dstGch.AddrOfPinnedObject(), buffer_size: buffer.Length);
		}

		public void LoadWithoutDecompression(CriFsBinder binder, string path, long fileOffset, long loadSize, byte[] buffer)
		{
			dstGch = global::System.Runtime.InteropServices.GCHandle.Alloc(buffer, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			criFsLoader_LoadWithoutDecompression(binder: binder?.nativeHandle ?? ((global::System.IntPtr)(nint)0), loader: handle, path: path, offset: fileOffset, load_size: loadSize, buffer: dstGch.AddrOfPinnedObject(), buffer_size: buffer.Length);
		}

		public void LoadWithoutDecompressionById(CriFsBinder binder, int id, long fileOffset, long loadSize, byte[] buffer)
		{
			dstGch = global::System.Runtime.InteropServices.GCHandle.Alloc(buffer, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			criFsLoader_LoadWithoutDecompressionById(binder: binder?.nativeHandle ?? ((global::System.IntPtr)(nint)0), loader: handle, id: id, offset: fileOffset, load_size: loadSize, buffer: dstGch.AddrOfPinnedObject(), buffer_size: buffer.Length);
		}

		public void DecompressData(long srcSize, byte[] srcBuffer, long dstSize, byte[] dstBuffer)
		{
			srcGch = global::System.Runtime.InteropServices.GCHandle.Alloc(srcBuffer, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			dstGch = global::System.Runtime.InteropServices.GCHandle.Alloc(dstBuffer, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			criFsLoader_DecompressData(handle, srcGch.AddrOfPinnedObject(), srcSize, dstGch.AddrOfPinnedObject(), dstSize);
		}

		public void Stop()
		{
			if (handle != (nint)0)
			{
				criFsLoader_Stop(handle);
			}
		}

		public Status GetStatus()
		{
			Status result;
			if (!(handle != (nint)0))
			{
				result = Status.Stop;
			}
			else
			{
				int num = criFsLoader_GetStatus(handle, out var status);
				if (status == Status.Loading)
				{
					result = status;
					return result;
				}
				result = status;
			}
			if (dstGch.IsAllocated)
			{
				dstGch.Free();
			}
			if (!srcGch.IsAllocated)
			{
				return result;
			}
			srcGch.Free();
			return result;
		}

		public void SetReadUnitSize(int unit_size)
		{
			if (handle != (nint)0)
			{
				criFsLoader_SetReadUnitSize(handle, unit_size);
			}
		}

		~CriFsLoader()
		{
			Dispose(disposing: false);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_Create(out global::System.IntPtr loader);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_Destroy(global::System.IntPtr loader);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_Load(global::System.IntPtr loader, global::System.IntPtr binder, string path, long offset, long load_size, global::System.IntPtr buffer, long buffer_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_LoadById(global::System.IntPtr loader, global::System.IntPtr binder, int id, long offset, long load_size, global::System.IntPtr buffer, long buffer_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_Stop(global::System.IntPtr loader);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_GetStatus(global::System.IntPtr loader, out Status status);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_SetReadUnitSize(global::System.IntPtr loader, long unit_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_LoadWithoutDecompression(global::System.IntPtr loader, global::System.IntPtr binder, string path, long offset, long load_size, global::System.IntPtr buffer, long buffer_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_LoadWithoutDecompressionById(global::System.IntPtr loader, global::System.IntPtr binder, int id, long offset, long load_size, global::System.IntPtr buffer, long buffer_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsLoader_DecompressData(global::System.IntPtr loader, global::System.IntPtr src, long src_size, global::System.IntPtr dst, long dst_size);
	}
}

#endif
