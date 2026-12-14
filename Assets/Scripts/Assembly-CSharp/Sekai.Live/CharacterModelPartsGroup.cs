using System.Collections.Generic;

namespace Sekai.Live
{
	public class CharacterModelPartsGroup
	{
		public CharacterModelParts Face { get; set; }

		public CharacterModelParts Body { get; set; }

		public CharacterModelParts Accessory { get; set; }

		public CharacterModelParts DonorHair { get; set; }

		public string DonorFaceAssetName { get; set; }

		public global::Sekai.MVPlayer.MVHairSwapSpec HairSwap { get; set; }

		public global::System.Collections.Generic.List<string> AssetBundleNames { get; set; }
	}
}
