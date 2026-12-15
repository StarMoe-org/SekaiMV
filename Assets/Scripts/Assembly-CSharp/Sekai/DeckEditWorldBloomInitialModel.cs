using Sekai.ApiData;

namespace Sekai
{
	public class DeckEditWorldBloomInitialModel
	{
		public enum InitialChapterType
		{
			None,
			SpecifiedChapterNo,
			HeldChapter
		}

		public InitialChapterType ChapterType { get; private set; }

		public int SupportDeckIndex { get; }

		public bool ShouldCreateSupportDeck { get; private set; }

		public DeckEditWorldBloomInitialModel(ScreenLayerDeckEdit.BootData bootData)
		{
			ShouldCreateSupportDeck = true;
			if (bootData != null)
			{
				ChapterType = (bootData.StartChapterNo.HasValue ? InitialChapterType.SpecifiedChapterNo : InitialChapterType.HeldChapter);
				int? startChapterNo = bootData.StartChapterNo;
				int num;
				if (startChapterNo.HasValue)
				{
					num = startChapterNo.Value + -1;
				}
				else
				{
					global::Sekai.ApiData.MasterWorldBloom openMasterWorldBloom = null /* SekaiMV: no events here, so no World Bloom chapter is ever open */;
					num = ((openMasterWorldBloom != null) ? (openMasterWorldBloom.chapterNo + -1) : 0);
				}
				SupportDeckIndex = num;
			}
			else
			{
				ChapterType = InitialChapterType.None;
			}
		}

		public void SetInitialChapterType(InitialChapterType initialChapterType)
		{
			ChapterType = initialChapterType;
		}

		public void SetShouldSupportDeckCreateFlag(bool shouldCreateSupportDeck)
		{
			ShouldCreateSupportDeck = shouldCreateSupportDeck;
		}

		private int GetHeldWorldBloomSupportDeckIndex()
		{
			global::Sekai.ApiData.MasterWorldBloom openMasterWorldBloom = null /* SekaiMV: no events here, so no World Bloom chapter is ever open */;
			if (openMasterWorldBloom == null)
			{
				return 0;
			}
			return openMasterWorldBloom.chapterNo + -1;
		}
	}
}
