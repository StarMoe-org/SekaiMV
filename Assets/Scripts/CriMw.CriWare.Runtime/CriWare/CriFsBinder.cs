#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriFsBinder : CriDisposable
	{
		public enum Status
		{
			None,
			Analyze,
			Complete,
			Unbind,
			Removed,
			Invalid,
			Error
		}

		public struct ContentsFileInfo
		{
			public readonly string directory;

			public readonly string fileName;

			public uint readSize;

			public uint extractSize;

			public ulong offset;

			public int fileId;

			private string userStr;

			public ContentsFileInfo(byte[] data, int startIndex)
			{
				this = default;
				int startIndex2;
				if (global::System.IntPtr.Size == 4)
				{
					int value = global::System.BitConverter.ToInt32(data, startIndex);
					nint num = 0;
					directory = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value));
					int value2 = global::System.BitConverter.ToInt32(data, startIndex + 4);
					nint num2 = 0;
					fileName = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value2));
					readSize = global::System.BitConverter.ToUInt32(data, startIndex + 8);
					extractSize = global::System.BitConverter.ToUInt32(data, startIndex + 12);
					offset = global::System.BitConverter.ToUInt64(data, startIndex + 16);
					startIndex2 = startIndex + 24;
				}
				else
				{
					long value3 = global::System.BitConverter.ToInt64(data, startIndex);
					nint num3 = 0;
					directory = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value3));
					long value4 = global::System.BitConverter.ToInt64(data, startIndex + 8);
					nint num4 = 0;
					fileName = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(new global::System.IntPtr(value4));
					readSize = global::System.BitConverter.ToUInt32(data, startIndex + 16);
					extractSize = global::System.BitConverter.ToUInt32(data, startIndex + 20);
					offset = global::System.BitConverter.ToUInt64(data, startIndex + 24);
					startIndex2 = startIndex + 32;
				}
				int num5 = global::System.BitConverter.ToInt32(data, startIndex2);
				userStr = null;
				fileId = num5;
			}
		}

		private global::System.IntPtr handle;

		public global::System.IntPtr nativeHandle => handle;

		public CriFsBinder()
		{
			string message;
			if (CriFsPlugin.IsLibraryInitialized())
			{
				handle = (nint)0;
				uint num = criFsBinder_Create(out handle);
				if (!(handle == (nint)0))
				{
					CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Fs);
					return;
				}
				message = "criFsBinder_Create() failed.";
			}
			else
			{
				message = "CriFsPlugin is not initialized.";
			}
			throw new global::System.Exception(message);
		}

		public override void Dispose()
		{
			Dispose(disposing: false);
			global::System.GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			if (handle != (nint)0)
			{
				uint num = criFsBinder_Destroy(handle);
				handle = (nint)0;
			}
		}

		public uint BindCpk(CriFsBinder srcBinder, string path)
		{
			if (!(handle != (nint)0))
			{
				return 0u;
			}
			uint num = criFsBinder_BindCpk(handle, srcBinder?.handle ?? ((global::System.IntPtr)(nint)0), path, (nint)0, 0, out var bindId);
			return bindId;
		}

		public uint BindDirectory(CriFsBinder srcBinder, string path)
		{
			if (!(handle != (nint)0))
			{
				return 0u;
			}
			uint num = criFsBinder_BindDirectory(handle, srcBinder?.handle ?? ((global::System.IntPtr)(nint)0), path, (nint)0, 0, out var bindId);
			return bindId;
		}

		public uint BindFile(CriFsBinder srcBinder, string path)
		{
			uint num = criFsBinder_BindFile(handle, srcBinder?.handle ?? ((global::System.IntPtr)(nint)0), path, (nint)0, 0, out var bindId);
			return bindId;
		}

		public uint BindFileSection(CriFsBinder srcBinder, string path, ulong offset, int size, string sectionName)
		{
			if (!(handle != (nint)0))
			{
				return 0u;
			}
			uint num = criFsBinder_BindFileSection(handle, srcBinder?.handle ?? ((global::System.IntPtr)(nint)0), path, offset, size, sectionName, (nint)0, 0, out var bindId);
			return bindId;
		}

		public static void Unbind(uint bindId)
		{
			if (CriFsPlugin.IsLibraryInitialized())
			{
				criFsBinder_Unbind(bindId);
			}
		}

		public static Status GetStatus(uint bindId)
		{
			if (CriFsPlugin.IsLibraryInitialized())
			{
				int num = criFsBinder_GetStatus(bindId, out var status);
				return status;
			}
			return Status.Removed;
		}

		public long GetFileSize(string path)
		{
			if (!(handle != (nint)0))
			{
				return -1L;
			}
			long size;
			return (criFsBinder_GetFileSize(handle, path, out size) != 0) ? (-1L) : size;
		}

		public long GetFileSize(int id)
		{
			if (!(handle != (nint)0))
			{
				return -1L;
			}
			long size;
			return (criFsBinder_GetFileSizeById(handle, id, out size) != 0) ? (-1L) : size;
		}

		public bool GetContentsFileInfo(string path, out ContentsFileInfo info)
		{
			info = default;
			CriStructMemory<ContentsFileInfo> criStructMemory = new CriStructMemory<ContentsFileInfo>();
			int num;
			global::System.Exception ex2;
			bool result;
			try
			{
				num = criFsBinder_GetContentsFileInfo(handle, path, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				ContentsFileInfo contentsFileInfo = default;
				info = new ContentsFileInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00d0;
				}
				result = false;
				goto IL_00df;
			}
			result = num == 0;
			ex2 = null;
			goto IL_00d0;
			IL_00df:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00d0:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00df;
		}

		public bool GetContentsFileInfo(int id, out ContentsFileInfo info)
		{
			info = default;
			CriStructMemory<ContentsFileInfo> criStructMemory = new CriStructMemory<ContentsFileInfo>();
			int num;
			global::System.Exception ex2;
			bool result;
			try
			{
				num = criFsBinder_GetContentsFileInfoById(handle, id, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				ContentsFileInfo contentsFileInfo = default;
				info = new ContentsFileInfo(bytes, 0);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory != null)
				{
					result = false;
					goto IL_00d0;
				}
				result = false;
				goto IL_00df;
			}
			result = num == 0;
			ex2 = null;
			goto IL_00d0;
			IL_00df:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_00d0:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00df;
		}

		public static bool GetContentsFileInfoByIndex(uint bindId, int index, int numFiles, out ContentsFileInfo[] info)
		{
			global::System.Exception ex2;
			bool result;
			if ((uint)index >> 31 << 31 == 0 && numFiles > 0)
			{
				info = new ContentsFileInfo[numFiles];
				CriStructMemory<ContentsFileInfo> criStructMemory = new CriStructMemory<ContentsFileInfo>(numFiles);
				int num;
				try
				{
					num = criFsBinder_GetContentsFileInfoByIndex(bindId, index, criStructMemory.ptr, numFiles);
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						ContentsFileInfo[] array = info;
						byte[] bytes = criStructMemory.bytes;
						int num4 = global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(ContentsFileInfo));
						ContentsFileInfo contentsFileInfo = default;
						contentsFileInfo = new ContentsFileInfo(bytes, num4 * num2);
						if ((uint)num3 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num3] = contentsFileInfo;
						if ((uint)numFiles == num3 + 1L)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (criStructMemory != null)
					{
						result = false;
						((global::System.IDisposable)criStructMemory).Dispose();
						goto IL_0241;
					}
					result = false;
					goto IL_0241;
				}
				if (criStructMemory != null)
				{
					result = num == 0;
					ex2 = null;
					((global::System.IDisposable)criStructMemory).Dispose();
					goto IL_0241;
				}
				result = num == 0;
				ex2 = null;
			}
			else
			{
				throw new global::System.Exception("Invalid parameters.");
			}
			IL_0241:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
		}

		public static int GetNumContentsFiles(uint bindId)
		{
			return CRIWARE9D570B0D(bindId);
		}

		public static void SetPriority(uint bindId, int priority)
		{
			if (CriFsPlugin.IsLibraryInitialized())
			{
				criFsBinder_SetPriority(bindId, priority);
			}
		}

		~CriFsBinder()
		{
			Dispose(disposing: false);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint criFsBinder_Create(out global::System.IntPtr binder);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint criFsBinder_Destroy(global::System.IntPtr binder);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint criFsBinder_BindCpk(global::System.IntPtr binder, global::System.IntPtr srcBinder, string path, global::System.IntPtr work, int worksize, out uint bindId);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint criFsBinder_BindDirectory(global::System.IntPtr binder, global::System.IntPtr srcBinder, string path, global::System.IntPtr work, int worksize, out uint bindId);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint criFsBinder_BindFile(global::System.IntPtr binder, global::System.IntPtr srcBinder, string path, global::System.IntPtr work, int worksize, out uint bindId);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint criFsBinder_BindFileSection(global::System.IntPtr binder, global::System.IntPtr srcBinder, string path, ulong offset, int size, string sectionName, global::System.IntPtr work, int worksize, out uint bindId);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsBinder_Unbind(uint bindId);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsBinder_GetStatus(uint bindId, out Status status);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsBinder_GetFileSize(global::System.IntPtr binder, string path, out long size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsBinder_GetFileSizeById(global::System.IntPtr binder, int id, out long size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsBinder_SetPriority(uint bindId, int priority);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsBinder_GetContentsFileInfo(global::System.IntPtr binder, string path, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsBinder_GetContentsFileInfoById(global::System.IntPtr binder, int id, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int criFsBinder_GetContentsFileInfoByIndex(uint id, int index, global::System.IntPtr info, int num);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern int CRIWARE9D570B0D(uint id);
	}
}

#endif
