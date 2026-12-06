#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;

namespace CriWare
{
	public static class CriErrorNotifier
	{
		public delegate void Callback(string message);

		[global::System.Runtime.InteropServices.UnmanagedFunctionPointerAttribute(global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		internal delegate void ErrorCallbackFunc(global::System.IntPtr errmsgPtr, uint p1, uint p2, global::System.IntPtr parray);

		internal static class NativeMethod
		{
			[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
			internal static extern void criErr_SetCallback(ErrorCallbackFunc callback);

			[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
			internal static extern void criErr_SetCallback(global::System.IntPtr callback);

			[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
			internal static extern global::System.IntPtr criErr_ConvertIdToMessage(global::System.IntPtr errmsgPtr, uint p1, uint p2);
		}

		private static object objectLock;

		private static event Callback _onCallbackThreadUnsafe;

		public static event Callback OnCallbackThreadUnsafe
		{
			add
			{
				object obj = objectLock;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(obj, ref lockTaken);
					if (CriErrorNotifier._onCallbackThreadUnsafe == null || CriErrorNotifier._onCallbackThreadUnsafe.GetInvocationList().Length == 0)
					{
						NativeMethod.criErr_SetCallback(null);
						NativeMethod.criErr_SetCallback(ErrorCallbackFromNative);
					}
					_onCallbackThreadUnsafe += value;
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(obj);
					}
				}
			}
			remove
			{
				object obj = objectLock;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(obj, ref lockTaken);
					_onCallbackThreadUnsafe -= value;
					if (CriErrorNotifier._onCallbackThreadUnsafe == null || CriErrorNotifier._onCallbackThreadUnsafe.GetInvocationList().Length == 0)
					{
						NativeMethod.criErr_SetCallback(null);
					}
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(obj);
					}
				}
			}
		}

		public static bool IsRegistered(Callback target)
		{
			bool flag;
			if (CriErrorNotifier._onCallbackThreadUnsafe != null)
			{
				global::System.Delegate[] invocationList = CriErrorNotifier._onCallbackThreadUnsafe.GetInvocationList();
				if (invocationList.Length < 1)
				{
					flag = false;
				}
				else
				{
					long num = 0L;
					while (true)
					{
						global::System.Delegate obj = invocationList[(nint)num];
						if (obj is not null && !(obj is Callback))
						{
							throw new global::System.InvalidCastException();
						}
						flag = obj as Callback == target;
						if (flag || num + 1L >= invocationList.Length)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		public static void CallEvent(string message)
		{
			if (CriErrorNotifier._onCallbackThreadUnsafe != null)
			{
				CriErrorNotifier._onCallbackThreadUnsafe(message);
			}
		}

		public static void SetCallbackNative(global::System.IntPtr errorCallback)
		{
			NativeMethod.criErr_SetCallback(errorCallback);
		}

		internal static void SetCallbackNative(ErrorCallbackFunc errorCallback)
		{
			NativeMethod.criErr_SetCallback(errorCallback);
		}

		internal static ErrorCallbackFunc GetManagedPluginFunc()
		{
			return ErrorCallbackFromNative;
		}

		[global::AOT.MonoPInvokeCallbackAttribute(typeof(ErrorCallbackFunc))]
		private static void ErrorCallbackFromNative(global::System.IntPtr errmsgPtr, uint p1, uint p2, global::System.IntPtr parray)
		{
			CallEvent(global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(NativeMethod.criErr_ConvertIdToMessage(errmsgPtr, p1, p2)));
		}

		static CriErrorNotifier()
		{
			CriErrorNotifier._onCallbackThreadUnsafe = null;
			objectLock = new object();
		}
	}
}

#endif
