using System.Collections.Generic;

namespace Sekai.Live
{
	public class CharacterModelPartsGroup
	{
		public CharacterModelParts Face { get; set; }

		public CharacterModelParts Body { get; set; }

		public CharacterModelParts Accessory { get; set; }

		/// <summary>SekaiMV: another character's hair to wear; null for the own.</summary>
		public global::Sekai.MVPlayer.MVHairSwapRequest HairSwap { get; set; }

		public global::System.Collections.Generic.List<string> AssetBundleNames { get; set; }
	}
}
