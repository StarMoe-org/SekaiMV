using System;
using Beebyte.Obfuscator;
using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class SnippetMasterCostume3dModelDefaultHairCacheData : global::System.IDisposable
	{
		[global::MessagePack.KeyAttribute("costume3dModelDefaultHairs")]
		public global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] costume3dModelDefaultHairs;

		public SnippetMasterCostume3dModelDefaultHairCacheData(int arraySize)
		{
			costume3dModelDefaultHairs = new global::Sekai.ApiData.MasterCostume3dModelDefaultHair[arraySize];
		}

		public SnippetMasterCostume3dModelDefaultHairCacheData()
		{
			costume3dModelDefaultHairs = global::System.Array.Empty<global::Sekai.ApiData.MasterCostume3dModelDefaultHair>();
		}

		public void Dispose()
		{
			costume3dModelDefaultHairs = null;
		}
	}
}
