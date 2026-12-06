#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExAsr
	{
		internal struct BusAnalyzerConfig
		{
			public int interval;

			public int peakHoldTime;
		}

		public struct BusAnalyzerInfo
		{
			public int numChannels;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 16)]
			public float[] rmsLevels;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 16)]
			public float[] peakLevels;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 16)]
			public float[] peakHoldLevels;

			public BusAnalyzerInfo(byte[] data)
			{
				this = default;
				if (data != null)
				{
					numChannels = global::System.BitConverter.ToInt32(data, 0);
					rmsLevels = new float[16];
					int num = 4;
					long num2 = 0L;
					while (true)
					{
						rmsLevels[(nint)num2] = global::System.BitConverter.ToSingle(data, num);
						if (num2 + 1L == 16L)
						{
							break;
						}
						num += 4;
						num2++;
					}
					peakLevels = new float[16];
					int num3 = 68;
					long num4 = 0L;
					while (true)
					{
						peakLevels[(nint)num4] = global::System.BitConverter.ToSingle(data, num3);
						if (num4 + 1L == 16L)
						{
							break;
						}
						num3 += 4;
						num4++;
					}
					peakHoldLevels = new float[16];
					int num5 = 132;
					long num6 = 0L;
					while (true)
					{
						peakHoldLevels[(nint)num6] = global::System.BitConverter.ToSingle(data, num5);
						if (num6 + 1L == 16L)
						{
							break;
						}
						num5 += 4;
						num6++;
					}
				}
				else
				{
					numChannels = 0;
					rmsLevels = new float[16];
					peakLevels = new float[16];
					peakHoldLevels = new float[16];
				}
			}
		}

		public static void AttachBusAnalyzer(string busName, int interval, int peakHoldTime)
		{
			BusAnalyzerConfig config = new BusAnalyzerConfig
			{
				interval = interval,
				peakHoldTime = peakHoldTime
			};
			criAtomExAsr_AttachBusAnalyzerByName(busName, ref config);
		}

		public static void AttachBusAnalyzer(int interval, int peakHoldTime)
		{
			BusAnalyzerConfig config = new BusAnalyzerConfig
			{
				interval = interval,
				peakHoldTime = peakHoldTime
			};
			int num = 0;
			while (true)
			{
				criAtomExAsr_AttachBusAnalyzer(num, ref config);
				if (num + 1 == 8)
				{
					break;
				}
				num++;
			}
		}

		public static void DetachBusAnalyzer(string busName)
		{
			criAtomExAsr_DetachBusAnalyzerByName(busName);
		}

		public static void DetachBusAnalyzer()
		{
			int num = 0;
			while (true)
			{
				criAtomExAsr_DetachBusAnalyzer(num);
				if (num + 1 == 8)
				{
					break;
				}
				num++;
			}
		}

		public static void GetBusAnalyzerInfo(string busName, out BusAnalyzerInfo info)
		{
			info = default;
			CriStructMemory<BusAnalyzerInfo> criStructMemory = new CriStructMemory<BusAnalyzerInfo>();
			global::System.Exception ex2;
			try
			{
				criAtomExAsr_GetBusAnalyzerInfoByName(busName, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				BusAnalyzerInfo busAnalyzerInfo = default;
				info = new BusAnalyzerInfo(bytes);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory == null)
				{
					goto IL_00a7;
				}
				goto IL_0098;
			}
			ex2 = null;
			goto IL_0098;
			IL_00a7:
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
			IL_0098:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00a7;
		}

		[global::System.ObsoleteAttribute("Use CriAtomExAsr.GetBusAnalyzerInfo(string busName, out BusAnalyzerInfo info)")]
		public static void GetBusAnalyzerInfo(int busId, out BusAnalyzerInfo info)
		{
			info = default;
			CriStructMemory<BusAnalyzerInfo> criStructMemory = new CriStructMemory<BusAnalyzerInfo>();
			global::System.Exception ex2;
			try
			{
				criAtomExAsr_GetBusAnalyzerInfo(busId, criStructMemory.ptr);
				byte[] bytes = criStructMemory.bytes;
				BusAnalyzerInfo busAnalyzerInfo = default;
				info = new BusAnalyzerInfo(bytes);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (criStructMemory == null)
				{
					goto IL_00a7;
				}
				goto IL_0098;
			}
			ex2 = null;
			goto IL_0098;
			IL_00a7:
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
			IL_0098:
			((global::System.IDisposable)criStructMemory).Dispose();
			goto IL_00a7;
		}

		public static void SetBusVolume(string busName, float volume)
		{
			criAtomExAsr_SetBusVolumeByName(busName, volume);
		}

		[global::System.ObsoleteAttribute("Use CriAtomExAsr.SetBusVolume(string busName, float volume)")]
		public static void SetBusVolume(int busId, float volume)
		{
			criAtomExAsr_SetBusVolume(busId, volume);
		}

		public static void SetBusSendLevel(string busName, string sendTo, float level)
		{
			criAtomExAsr_SetBusSendLevelByName(busName, sendTo, level);
		}

		[global::System.ObsoleteAttribute("Use CriAtomExAsr.SetBusSendLevel(string busName, string sendTo, float level)")]
		public static void SetBusSendLevel(int busId, int sendTo, float level)
		{
			criAtomExAsr_SetBusSendLevel(busId, sendTo, level);
		}

		public static void SetBusMatrix(string busName, int inputChannels, int outputChannels, float[] matrix)
		{
			criAtomExAsr_SetBusMatrixByName(busName, inputChannels, outputChannels, matrix);
		}

		[global::System.ObsoleteAttribute("Use CriAtomExAsr.SetBusMatrix(string busName, int inputChannels, int outputChannels, float[] matrix)")]
		public static void SetBusMatrix(int busId, int inputChannels, int outputChannels, float[] matrix)
		{
			criAtomExAsr_SetBusMatrix(busId, inputChannels, outputChannels, matrix);
		}

		public static void SetEffectBypass(string busName, string effectName, bool bypass)
		{
			criAtomExAsr_SetEffectBypass(busName, effectName, bypass);
		}

		public static void SetEffectParameter(string busName, string effectName, uint parameterIndex, float parameterValue)
		{
			criAtomExAsr_SetEffectParameter(busName, effectName, parameterIndex, parameterValue);
			criAtomExAsr_UpdateEffectParameters(busName, effectName);
		}

		public static float GetEffectParameter(string busName, string effectName, uint parameterIndex)
		{
			return criAtomExAsr_GetEffectParameter(busName, effectName, parameterIndex);
		}

		public static bool RegisterEffectInterface(global::System.IntPtr afx_interface)
		{
			return criAtomExAsr_RegisterEffectInterface(afx_interface);
		}

		public static void UnregisterEffectInterface(global::System.IntPtr afx_interface)
		{
			criAtomExAsr_UnregisterEffectInterface(afx_interface);
		}

		public static void GetBusVolume(string busName, out float volume)
		{
			criAtomExAsr_GetBusVolumeByName(busName, out volume);
		}

		public static void EnableBinauralizer(bool enabled)
		{
			criAtomExAsr_EnableBinauralizer(enabled);
		}

		public static bool IsEnabledBinauralizer()
		{
			return criAtomExAsr_IsEnabledBinauralizer();
		}

		public static int GetPcmOutput(int outputChannels, int outputSamples, float[][] buffer)
		{
			return 0;
		}

		public static int GetNumBufferedPcmOutputSamples()
		{
			return 0;
		}

		public static void SetPcmBufferSize(int numSamples)
		{
		}

		public static void PauseOutputVoice(bool sw)
		{
			criAtomExAsr_PauseOutputVoice(sw);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern void criAtomExAsr_AttachBusAnalyzerByName(string busName, ref BusAnalyzerConfig config);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern void criAtomExAsr_AttachBusAnalyzer(int busNo, ref BusAnalyzerConfig config);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern void criAtomExAsr_DetachBusAnalyzerByName(string busName);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern void criAtomExAsr_DetachBusAnalyzer(int busNo);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_GetBusAnalyzerInfoByName(string busName, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_GetBusAnalyzerInfo(int busNo, global::System.IntPtr info);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_SetBusVolumeByName(string busName, float volume);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_SetBusVolume(int busNo, float volume);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_SetBusSendLevelByName(string busName, string sendtoName, float level);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_SetBusSendLevel(int busNo, int sendtoNo, float level);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_SetBusMatrixByName(string busName, int inputChannels, int outputChannels, float[] matrix);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_SetBusMatrix(int busNo, int inputChannels, int outputChannels, float[] matrix);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_SetEffectBypass(string busName, string effectName, bool bypass);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_UpdateEffectParameters(string busName, string effectName);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_SetEffectParameter(string busName, string effectName, uint parameterIndex, float parameterValue);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern float criAtomExAsr_GetEffectParameter(string busName, string effectName, uint parameterIndex);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		internal static extern bool criAtomExAsr_RegisterEffectInterface(global::System.IntPtr afx_interface);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_UnregisterEffectInterface(global::System.IntPtr afx_interface);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_EnableBinauralizer(bool enabled);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criAtomExAsr_IsEnabledBinauralizer();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_PauseOutputVoice(bool sw);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criAtomExAsr_GetBusVolumeByName(string busName, out float volume);
	}
}

#endif
