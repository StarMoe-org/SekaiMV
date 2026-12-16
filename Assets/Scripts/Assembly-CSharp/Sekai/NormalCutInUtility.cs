using Sekai.Core.Live;

namespace Sekai
{
	/// <summary>
	/// The game's NormalCutInUtility without the boot data of the removed modes (multi, rank, carnival). Normal cut-ins
	/// (child MVs 2xxxxx, so far only music 484) play in every live; the other kind depends on the cards in the deck.
	/// </summary>
	public static class NormalCutInUtility
	{
		public static bool GetNormalCutInSupported(BootDataBase bootData)
		{
			return bootData is LiveBootDataBase;
		}

		public static void SetupCutInFlag(LiveBootDataBase liveBootData)
		{
			if (!(liveBootData is ChallengeLiveBootData) && !(liveBootData is FreeLiveBootData) && !(liveBootData is MusicVideoLiveBootData))
			{
				global::Sekai.Core.Live.CutInFlags.SetDisableAll();
				return;
			}
			bool[] array = new bool[10];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = true;
			}
			global::Sekai.Core.Live.CutInFlags.SetFlag(array);
		}
	}
}
