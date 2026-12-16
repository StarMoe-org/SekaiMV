using System;
using System.Collections.Generic;
using CP;

namespace Sekai
{
	public class MusicVideoLiveBootData : LiveBootDataBase
	{
		public MusicVideoFromEnter FromEnter { get; set; }

		public MusicVideoLiveBootData(int musicId, string difficulty, int vocalId, int deckId, int[] formationIndexes, MusicVideoFromEnter fromEnter, bool isOriginalMember = false, bool is6MemberMv = false)
			: base(musicId, difficulty, vocalId, deckId, LiveType.solo, LiveMusicData.CollaborationModeState.Off, is6MemberMv)
		{
			LivePlayMode = LivePlayMode.MusicVideo;
			FromEnter = fromEnter;
			MVQualityType qualityType = LiveSettingData.LoadFromStorage().QualityType;
			LiveDeckData deckData = DeckData;
			MVQualityType = qualityType;
			deckData.AttachFormationInfo(formationIndexes);
			LiveModelData = ((!isOriginalMember) ? new LiveModelData(DeckData) : new LiveModelData(isOriginalMember: true));
		}

		public MusicVideoLiveBootData(int musicId, int vocalId, int[] characterIds, MusicVideoFromEnter fromEnter)
			: base(musicId, "easy", vocalId, LiveType.solo, LiveMusicData.CollaborationModeState.Off)
		{
			LivePlayMode = LivePlayMode.MusicVideo;
			FromEnter = MusicVideoFromEnter.Scenario;
			MVQualityType = LiveSettingData.LoadFromStorage().QualityType;
			global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData> list = new global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData>();
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int num = characterIds.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (instance is null)
					{
						throw new global::System.NullReferenceException();
					}
					list.Add(new LiveCharacterModelData(instance.GetCharacter3D(characterIds[(nint)num2])));
					int num4 = characterIds.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				LiveModelData = new LiveModelData(list.ToArray());
			}
			else
			{
				LiveModelData = new LiveModelData(list.ToArray());
			}
		}

		public MusicVideoLiveBootData(int musicId, int vocalId, MasterEpisodeMusicVideoCostume episodeMaster, MusicVideoFromEnter fromEnter)
			: base(musicId, "easy", vocalId, LiveType.solo, LiveMusicData.CollaborationModeState.Off)
		{
			LivePlayMode = LivePlayMode.MusicVideo;
			FromEnter = MusicVideoFromEnter.Scenario;
			MVQualityType = LiveSettingData.LoadFromStorage().QualityType;
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int[] episodeMusicVideoCostumeCharacter3DIdList = instance.GetEpisodeMusicVideoCostumeCharacter3DIdList(episodeMaster);
			global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData> list = new global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData>();
			if (episodeMusicVideoCostumeCharacter3DIdList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					list.Add(new LiveCharacterModelData(instance.GetCharacter3D(episodeMusicVideoCostumeCharacter3DIdList[(nint)num])));
					if (num + 1L >= episodeMusicVideoCostumeCharacter3DIdList.Length)
					{
						break;
					}
					num++;
				}
				LiveModelData = new LiveModelData(list.ToArray());
			}
			else
			{
				LiveModelData = new LiveModelData(list.ToArray());
			}
		}

		public MusicVideoLiveBootData(int musicId, string difficulty, int vocalId, bool isOriginalMember = false, bool is6MemberMv = false)
			: base(musicId, difficulty, vocalId, LiveType.solo, LiveMusicData.CollaborationModeState.Off)
		{
			LivePlayMode = LivePlayMode.MusicVideo;
			FromEnter = MusicVideoFromEnter.MusicVideoSelect;
			MVQualityType = LiveSettingData.LoadFromStorage().QualityType;
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData> list2 = new global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData>();
			MVOnlyDeckCacheData mVOnlyDeckCacheData = MVOnlyDeckCacheData.LoadFromStorage();
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				MVOnlyDeckCharacterLocalData[] mVOnlyDeckCharacterDatas = mVOnlyDeckCacheData.MVOnlyDeckCharacterDatas;
				if ((uint)(num + -4) >= (uint)mVOnlyDeckCharacterDatas.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MVOnlyDeckCostumeLocalData[] mVOnlyDeckCostumeDatas = mVOnlyDeckCacheData.MVOnlyDeckCostumeDatas;
				if ((uint)(num + -4) >= (uint)mVOnlyDeckCostumeDatas.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MVOnlyDeckCharacterLocalData mVOnlyDeckCharacterLocalData = mVOnlyDeckCharacterDatas[(nint)(num2 + -4L)];
				int cardId = mVOnlyDeckCharacterLocalData.cardId;
				if (cardId != 0)
				{
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					MVOnlyDeckCostumeLocalData mVOnlyDeckCostumeLocalData = mVOnlyDeckCostumeDatas[(nint)(num2 + -4L)];
					// SekaiMV: the card that brings the member's special cut in this song, when there is one.
					int liveCardId = global::Sekai.MVPlayer.MVSpecialCuts.CardFor(musicId, mVOnlyDeckCharacterLocalData);
					list.Add(liveCardId);
					LiveModelData liveModelData;
					if (isOriginalMember)
					{
						liveModelData = new LiveModelData(isOriginalMember: true);
					}
					else
					{
						LiveCharacterModelData slotModelData = new LiveCharacterModelData(unitType: mVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(mVOnlyDeckCharacterLocalData.characterId), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(mVOnlyDeckCharacterLocalData.cardId)), hairCostume3DId: mVOnlyDeckCostumeLocalData.hairCostume3dId, bodyCostume3DId: mVOnlyDeckCostumeLocalData.bodyCostume3dId, accessoryCostume3DId: mVOnlyDeckCostumeLocalData.headCostume3dId, characterId: mVOnlyDeckCharacterLocalData.characterId, isSameHeight: false, cardId: liveCardId);
						global::Sekai.MVPlayer.MVHairSwapSpec hairSwap = global::Sekai.MVPlayer.MVHairSwapStore.GetSlot(num + -4);
						if (hairSwap != null && hairSwap.IsActive)
						{
							slotModelData.HairSwap = hairSwap.Clone();
						}
						list2.Add(slotModelData);
						liveModelData = new LiveModelData(list2.ToArray());
					}
					LiveModelData = liveModelData;
					DeckData = new LiveDeckData(list.ToArray());
				}
				if ((uint)(num + -4) > 4u || ((uint)(num + -4) >= 4u && !is6MemberMv))
				{
					break;
				}
				num++;
				num2++;
			}
			if (isOriginalMember && list.Count > 0)
			{
				global::Sekai.MVPlayer.MVSpecialCuts.AddOriginalCards(musicId, list);
				DeckData = new LiveDeckData(list.ToArray());
			}
		}
	}
}
