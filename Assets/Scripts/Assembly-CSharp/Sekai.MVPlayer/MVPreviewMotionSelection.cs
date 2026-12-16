namespace Sekai.MVPlayer
{
	/// <summary>One exact preview clip set. It belongs to the current costume screen, not the deck.</summary>
	public sealed class MVPreviewMotionSelection
	{
		public string BundleName { get; }
		public string DisplayName { get; }
		internal Model3dMotionType MotionType { get; }
		internal int CharacterId { get; }
		internal string VersionLabel { get; }

		internal MVPreviewMotionSelection(Model3dMotionType motionType, int characterId, string bundleName, string displayName, int version = 0)
		{
			MotionType = motionType;
			CharacterId = characterId;
			BundleName = bundleName;
			VersionLabel = version > 0 ? $"版本 {version}" : null;
			DisplayName = version > 0 ? $"{displayName} · {VersionLabel}" : displayName;
		}
	}
}
