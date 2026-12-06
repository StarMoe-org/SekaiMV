#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExAcbLoader : CriDisposable
	{
		public enum Status
		{
			Stop,
			Loading,
			Complete,
			Error
		}

		private struct LoaderConfig
		{
			public bool shouldLoadAwbOnMemory;
		}

		private global::System.IntPtr handle = (nint)0;

		private global::System.Runtime.InteropServices.GCHandle? gch;

		public static CriAtomExAcbLoader LoadAcbFileAsync(CriFsBinder binder, string acbPath, string awbPath, bool loadAwbOnMemory = false)
		{
			if (!Common.CheckBinaryVersionCompatibility())
			{
				return null;
			}
			global::System.IntPtr intPtr = binder?.nativeHandle ?? ((global::System.IntPtr)(nint)0);
			LoaderConfig config = new LoaderConfig
			{
				shouldLoadAwbOnMemory = loadAwbOnMemory
			};
			global::System.IntPtr intPtr2 = criAtomExAcbLoader_Create(ref config);
			if (intPtr2 == (nint)0)
			{
				return null;
			}
			if (criAtomExAcbLoader_LoadAcbFileAsync(intPtr2, intPtr, acbPath, intPtr, awbPath))
			{
				return new CriAtomExAcbLoader(intPtr2, null);
			}
			criAtomExAcbLoader_Destroy(intPtr2);
			return null;
		}

		public static CriAtomExAcbLoader LoadAcbDataAsync(byte[] acbData, CriFsBinder awbBinder, string awbPath, bool loadAwbOnMemory = false)
		{
			if (!Common.CheckBinaryVersionCompatibility())
			{
				return null;
			}
			global::System.IntPtr awb_binder = awbBinder?.nativeHandle ?? ((global::System.IntPtr)(nint)0);
			LoaderConfig config = new LoaderConfig
			{
				shouldLoadAwbOnMemory = loadAwbOnMemory
			};
			global::System.IntPtr intPtr = criAtomExAcbLoader_Create(ref config);
			if (intPtr == (nint)0)
			{
				return null;
			}
			global::System.Runtime.InteropServices.GCHandle value = global::System.Runtime.InteropServices.GCHandle.Alloc(acbData, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			if (criAtomExAcbLoader_LoadAcbDataAsync(intPtr, value.AddrOfPinnedObject(), acbData.Length, awb_binder, awbPath))
			{
				global::System.Runtime.InteropServices.GCHandle? gCHandle = null;
				return new CriAtomExAcbLoader(intPtr, value);
			}
			criAtomExAcbLoader_Destroy(intPtr);
			return null;
		}

		public static CriAtomExAcbLoader LoadAcbDataAsync(global::System.IntPtr acbData, int dataSize, CriFsBinder awbBinder, string awbPath, bool loadAwbOnMemory = false)
		{
			if (!Common.CheckBinaryVersionCompatibility())
			{
				return null;
			}
			global::System.IntPtr awb_binder = awbBinder?.nativeHandle ?? ((global::System.IntPtr)(nint)0);
			LoaderConfig config = new LoaderConfig
			{
				shouldLoadAwbOnMemory = loadAwbOnMemory
			};
			global::System.IntPtr intPtr = criAtomExAcbLoader_Create(ref config);
			if (intPtr == (nint)0)
			{
				return null;
			}
			if (criAtomExAcbLoader_LoadAcbDataAsync(intPtr, acbData, dataSize, awb_binder, awbPath))
			{
				return new CriAtomExAcbLoader(intPtr, null);
			}
			criAtomExAcbLoader_Destroy(intPtr);
			return null;
		}

		public Status GetStatus()
		{
			return criAtomExAcbLoader_GetStatus(handle);
		}

		public CriAtomExAcb MoveAcb()
		{
			global::System.IntPtr intPtr = criAtomExAcbLoader_MoveAcbHandle(handle);
			CriAtomExAcb result;
			if (intPtr != (nint)0)
			{
				result = new CriAtomExAcb(intPtr, gch);
				gch = null;
			}
			else
			{
				result = null;
			}
			return result;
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
				criAtomExAcbLoader_Destroy(handle);
				handle = (nint)0;
			}
			if (disposing && ((global::System.Runtime.InteropServices.GCHandle?)gch).HasValue && gch.Value.IsAllocated)
			{
				gch.Value.Free();
			}
		}

		private CriAtomExAcbLoader(global::System.IntPtr handle, global::System.Runtime.InteropServices.GCHandle? dataHandle)
		{
			this.handle = handle;
			if (dataHandle.HasValue)
			{
				global::System.Runtime.InteropServices.GCHandle value = ((global::System.Runtime.InteropServices.GCHandle?)dataHandle).Value;
				global::System.Runtime.InteropServices.GCHandle? gCHandle = null;
				gch = value;
			}
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
		}

		~CriAtomExAcbLoader()
		{
			Dispose(disposing: false);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern global::System.IntPtr criAtomExAcbLoader_Create([global::System.Runtime.InteropServices.InAttribute] ref LoaderConfig config);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAcbLoader_Destroy(global::System.IntPtr acb_loader);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcbLoader_LoadAcbFileAsync(global::System.IntPtr acb_loader, global::System.IntPtr acb_binder, string acb_path, global::System.IntPtr awb_binder, string awb_path);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcbLoader_LoadAcbDataAsync(global::System.IntPtr acb_loader, global::System.IntPtr acb_data, int acb_size, global::System.IntPtr awb_binder, string awb_path);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern Status criAtomExAcbLoader_GetStatus(global::System.IntPtr acb_loader);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAcbLoader_WaitForCompletion(global::System.IntPtr acb_loader);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern global::System.IntPtr criAtomExAcbLoader_MoveAcbHandle(global::System.IntPtr acb_loader);
	}
}

#endif
