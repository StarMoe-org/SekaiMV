using System;
using System.Runtime.InteropServices;

public class CriHcaDecoder
{
	private global::System.IntPtr nativeHandle = (nint)0;

	public CriHcaDecoder(int maxChannels = 8)
	{
		criHcaDecoderUnity_Initialize();
		nativeHandle = criHcaDecoderUnity_Create(maxChannels);
	}

	public void SetFormat(int numChannels, int samplingRate, int voiceBitrate)
	{
		criHcaDecoderUnity_Reset(nativeHandle, numChannels, samplingRate, voiceBitrate);
	}

	public void DecodeHcaToInterleavedPcm(byte[] source, int dataOffset, int dataLength, float[] output, ref int processedDataLength, ref int outputSampleCount)
	{
		global::System.Runtime.InteropServices.GCHandle gCHandle = global::System.Runtime.InteropServices.GCHandle.Alloc(source, global::System.Runtime.InteropServices.GCHandleType.Pinned);
		global::System.Runtime.InteropServices.GCHandle gCHandle2 = global::System.Runtime.InteropServices.GCHandle.Alloc(output, global::System.Runtime.InteropServices.GCHandleType.Pinned);
		criHcaDecoderUnity_DecodeHcaToInterleavedPcm(nativeHandle, gCHandle.AddrOfPinnedObject(), dataOffset, dataLength, gCHandle2.AddrOfPinnedObject(), ref processedDataLength, ref outputSampleCount);
		gCHandle.Free();
		gCHandle2.Free();
	}

	public void DecodeHcaToInterleavedPcm(global::System.IntPtr source, int dataOffset, int dataLength, global::System.IntPtr output, ref int processedDataLength, ref int outputSampleCount)
	{
		criHcaDecoderUnity_DecodeHcaToInterleavedPcm(nativeHandle, source, dataOffset, dataLength, output, ref processedDataLength, ref outputSampleCount);
	}

	public void DecodeHcaToPcm(byte[] source, int dataOffset, int dataLength, float[][] output, ref int processedDataLength, ref int outputSampleCount)
	{
		global::System.Runtime.InteropServices.GCHandle gCHandle = global::System.Runtime.InteropServices.GCHandle.Alloc(source, global::System.Runtime.InteropServices.GCHandleType.Pinned);
		global::System.Runtime.InteropServices.GCHandle gCHandle2 = global::System.Runtime.InteropServices.GCHandle.Alloc(output, global::System.Runtime.InteropServices.GCHandleType.Pinned);
		criHcaDecoderUnity_DecodeHcaToPcm(nativeHandle, gCHandle.AddrOfPinnedObject(), dataOffset, dataLength, gCHandle2.AddrOfPinnedObject(), ref processedDataLength, ref outputSampleCount);
		gCHandle.Free();
		gCHandle2.Free();
	}

	public void DecodeHcaToPcm(global::System.IntPtr source, int dataOffset, int dataLength, global::System.IntPtr output, ref int processedDataLength, ref int outputSampleCount)
	{
		criHcaDecoderUnity_DecodeHcaToPcm(nativeHandle, source, dataOffset, dataLength, output, ref processedDataLength, ref outputSampleCount);
	}

	~CriHcaDecoder()
	{
		global::System.IntPtr intPtr = nativeHandle;
		try
		{
			if (intPtr != (nint)0)
			{
				criHcaDecoderUnity_Destroy(nativeHandle);
				nativeHandle = (nint)0;
			}
			criHcaDecoderUnity_Finalize();
		}
		finally
		{
		}
	}

	[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
	private static extern void criHcaDecoderUnity_Initialize();

	[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
	private static extern void criHcaDecoderUnity_Finalize();

	[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
	private static extern global::System.IntPtr criHcaDecoderUnity_Create(int maxChannels);

	[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
	private static extern void criHcaDecoderUnity_Destroy(global::System.IntPtr handle);

	[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
	private static extern void criHcaDecoderUnity_Reset(global::System.IntPtr handle, int numChannels, int samplingRate, int voiceBitrate);

	[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
	private static extern void criHcaDecoderUnity_DecodeHcaToPcm(global::System.IntPtr handle, global::System.IntPtr data, int dataOffset, int dataLength, global::System.IntPtr output, ref int processedDataLength, ref int outputSampleCount);

	[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
	private static extern void criHcaDecoderUnity_DecodeHcaToInterleavedPcm(global::System.IntPtr handle, global::System.IntPtr data, int dataOffset, int dataLength, global::System.IntPtr output, ref int processedDataLength, ref int outputSampleCount);
}
