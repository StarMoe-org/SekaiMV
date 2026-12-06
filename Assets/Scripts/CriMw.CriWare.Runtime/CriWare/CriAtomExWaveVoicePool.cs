#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExWaveVoicePool : CriAtomExVoicePool
	{
		public struct Config
		{
			public uint identifier;

			public int numVoices;

			public PlayerConfig playerConfig;

			public bool isStreamingOnly;

			public int minChannels;

			public static Config Default()
			{
				Config config = default;
				CRIWAREB9ED8928(ref config);
				return config;
			}
		}

		public static void SetDefaultConfigForWaveVoicePool(ref Config config)
		{
			CRIWAREB9ED8928(ref config);
		}

		public CriAtomExWaveVoicePool(Config config)
		{
			_identifier = config.identifier;
			_numVoices = config.numVoices;
			_maxChannels = config.playerConfig.maxChannels;
			_maxSamplingRate = config.playerConfig.maxSamplingRate;
			Config config2 = config;
			_handle = criAtomExVoicePool_AllocateWaveVoicePool(ref config2, (nint)0, 0);
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
		}

		public CriAtomExWaveVoicePool(int numVoices, int maxChannels, int maxSamplingRate, bool streamingFlag, uint identifier = 0u)
		{
			_identifier = identifier;
			_numVoices = numVoices;
			_maxChannels = maxChannels;
			_maxSamplingRate = maxSamplingRate;
			Config config = new Config
			{
				identifier = identifier,
				numVoices = numVoices,
				playerConfig = 
				{
					maxChannels = maxChannels,
					maxSamplingRate = maxSamplingRate,
					streamingFlag = streamingFlag,
					soundRendererType = 2
				},
				minChannels = 1
			};
			if (!((_handle = criAtomExVoicePool_AllocateWaveVoicePool(ref config, (nint)0, 0)) == (nint)0))
			{
				CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
				return;
			}
			throw new global::System.Exception("CriAtomExWaveVoicePool() failed.");
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern global::System.IntPtr criAtomExVoicePool_AllocateWaveVoicePool(ref Config config, global::System.IntPtr work, int work_size);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void CRIWAREB9ED8928(ref Config config);
	}
}

#endif
