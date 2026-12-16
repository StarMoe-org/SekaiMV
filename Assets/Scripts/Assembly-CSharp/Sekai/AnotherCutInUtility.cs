using Sekai.Core;
using Sekai.Core.Live;

namespace Sekai
{
	public static class AnotherCutInUtility
	{
		public static void SetupCutInFlag(LiveBootDataBase liveBootData)
		{
			if (liveBootData != null && global::Sekai.MVPlayer.MVSpecialCuts.Enabled)
			{
				bool flag = liveBootData is ChallengeLiveBootData;
				if (flag && flag)
				{
					global::Sekai.Core.Live.CutInFlags.SetDisableAll();
					return;
				}
				
				
				
				
				bool flag4 = liveBootData is FreeLiveBootData;
				if (!flag4 || !flag4)
				{
					bool flag5 = liveBootData is MusicVideoLiveBootData;
					if (!flag5 || !flag5)
					{
						{
							
							{
								global::Sekai.Core.Live.CutInFlags.SetDisableAll();
								return;
							}
							{
								global::Sekai.Core.Live.CutInFlags.SetDisableAll();
								return;
							}
						}
						
						return;
					}
				}
				global::Sekai.Core.Live.CutInFlags.SetFlag(DeckUtility.CollectValidAnotherCutInSettingsDeck(liveBootData.DeckData, liveBootData.MusicData.Music.id, global::Sekai.Core.EntryPoint.PlayMode));
			}
			else
			{
				global::Sekai.Core.Live.CutInFlags.SetDisableAll();
			}
		}

		

		public static bool GetAnotherCutInSupported(BootDataBase bootData)
		{
			if (bootData != null)
			{
				
				
				bool flag2 = bootData is ChallengeLiveBootData;
				if (flag2 && flag2)
				{
					return false;
				}
				
				
				
				
				return true;
			}
			return false;
		}

		public static bool IsCutInEnable(MusicCategory musicCategory)
		{
			if (musicCategory != MusicCategory.mv)
			{
				return false;
			}
			return global::Sekai.Core.Live.CutInFlags.IsCutInEnabled;
		}

		public static int GetParentId(int cutInId)
		{
			long num = ((long)((ulong)(cutInId * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL;
			long num2 = ((int)num + (int)((ulong)(cutInId * 1717986919L) >> 63)) * 1759218605L;
			return (int)num + (int)((ulong)(cutInId * 1717986919L) >> 63) - ((int)(((long)((ulong)num2 >> 44 << 44) >> 44) & 0xFFFFFFFFL) + (int)((ulong)num2 >> 63)) * 10000;
		}
	}
}
