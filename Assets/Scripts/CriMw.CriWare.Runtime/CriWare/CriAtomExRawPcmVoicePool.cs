#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExRawPcmVoicePool : CriAtomExVoicePool
	{
		public enum RawPcmFormat
		{
			Sint16,
			Float32
		}

		protected struct RawPcmPlayerConfig
		{
			public RawPcmFormat format;

			public int maxChannels;

			public int maxSamplingRate;

			public int soundRendererType;

			public int decodeLatency;

			private global::System.IntPtr context;
		}

		protected struct RawPcmVoicePoolConfig
		{
			public uint identifier;

			public int numVoices;

			public RawPcmPlayerConfig playerConfig;
		}

		public CriAtomExRawPcmVoicePool(int numVoices, int maxChannels, int maxSamplingRate, RawPcmFormat format, uint identifier = 0u)
		{
			_identifier = identifier;
			_numVoices = numVoices;
			_maxChannels = maxChannels;
			_maxSamplingRate = maxSamplingRate;
			RawPcmVoicePoolConfig config = new RawPcmVoicePoolConfig
			{
				identifier = identifier,
				numVoices = numVoices,
				playerConfig = 
				{
					format = format,
					maxChannels = maxChannels,
					maxSamplingRate = maxSamplingRate,
					soundRendererType = 2
				}
			};
			if (!((_handle = criAtomExVoicePool_AllocateRawPcmVoicePool(ref config, (nint)0, 0)) == (nint)0))
			{
				CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
				return;
			}
			throw new global::System.Exception("CriAtomExRawPcmVoicePool() failed.");
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern global::System.IntPtr criAtomExVoicePool_AllocateRawPcmVoicePool(ref RawPcmVoicePoolConfig config, global::System.IntPtr work, int work_size);
	}
}

#endif
