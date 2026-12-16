using CP;
using Sekai.Core.Live;

namespace Sekai
{
	public static class CutInControlUtility
	{
		public static bool CheckCutInSupported(BootDataBase bootData, int[] childIds)
		{
			return GetAllEqualCutInKinds(childIds) switch
			{
				CutInKinds.AnotherCut => AnotherCutInUtility.GetAnotherCutInSupported(bootData),
				CutInKinds.NormalCut => NormalCutInUtility.GetNormalCutInSupported(bootData),
				_ => false,
			};
		}

		public static void SetupCutInFlag(LiveBootDataBase liveBootData, int[] childIds)
		{
			if (liveBootData != null)
			{
				if (liveBootData.MusicCategory != MusicCategory.mv)
				{
					global::Sekai.Core.Live.CutInFlags.SetDisableAll();
					return;
				}
				switch (GetAllEqualCutInKinds(childIds))
				{
				case CutInKinds.AnotherCut:
					AnotherCutInUtility.SetupCutInFlag(liveBootData);
					break;
				case CutInKinds.NormalCut:
					NormalCutInUtility.SetupCutInFlag(liveBootData);
					break;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("MultiLiveBootData is null");
				global::Sekai.Core.Live.CutInFlags.SetDisableAll();
			}
		}

		private static CutInKinds GetAllEqualCutInKinds(int[] childIds)
		{
			CutInKinds cutInKinds;
			if (childIds == null)
			{
				cutInKinds = CutInKinds.None;
			}
			else
			{
				int num = childIds.Length;
				if (num == 0)
				{
					return CutInKinds.None;
				}
				if (num < 1)
				{
					return CutInKinds.None;
				}
				long num2 = 0L;
				CutInKinds cutInKinds2 = CutInKinds.None;
				while (true)
				{
					cutInKinds = GetCutInKinds(childIds[(nint)num2]);
					if (num2 != 0L && cutInKinds2 != cutInKinds)
					{
						cutInKinds = CutInKinds.None;
						break;
					}
					if (num2 + 1L >= childIds.Length)
					{
						break;
					}
					num2++;
					cutInKinds2 = cutInKinds;
				}
			}
			return cutInKinds;
		}

		private static CutInKinds GetCutInKinds(int cutInId)
		{
			string text = ((int)cutInId).ToString();
			if (text.Length == 6)
			{
				char c = text[0];
				if (c == '1')
				{
					return CutInKinds.AnotherCut;
				}
				return (CutInKinds)((((c == '2') ? 1 : 0) & 1) << 1);
			}
			return CutInKinds.None;
		}
	}
}
