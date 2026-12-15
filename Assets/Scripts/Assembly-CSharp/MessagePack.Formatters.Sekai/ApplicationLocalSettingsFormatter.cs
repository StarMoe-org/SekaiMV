using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.Mysekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class ApplicationLocalSettingsFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApplicationLocalSettings>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public ApplicationLocalSettingsFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "BoostConsumeCount", 0 },
				{ "IsAdditionalVoice", 1 },
				{ "IsMysekaiVoice", 2 },
				{ "StampViewPage", 3 },
				{ "StampSortMode", 4 },
				{ "StampOrder", 5 },
				{ "VirtualStampViewPage", 6 },
				{ "VirtualStampSortMode", 7 },
				{ "VirtualStampOrder", 8 },
				{ "IsDoneVirtualFilterTutorial", 9 },
				{ "StampLastFilterState", 10 },
				{ "VirtualItemLastFilterState", 11 },
				{ "CardListSortFilterConfig", 12 },
				{ "DeckEditCardSortFilterConfig", 13 },
				{ "SupportDeckEditCardSortFilterConfig", 14 },
				{ "CardPracticeSortFilterConfig", 15 },
				{ "CardSkillPracticeSortFilterConfig", 16 },
				{ "CardSpecialTrainingSortFilterConfig", 17 },
				{ "CardMasterLessonSortFilterConfig", 18 },
				{ "CardWaitingRoomSortFilterConfig", 19 },
				{ "CharaTicketItemFilterConfig", 20 },
				{ "MusicSelectLastFreeLiveSettingConfig", 21 },
				{ "DefaultMusicVer", 22 },
				{ "LiveVolume", 23 },
				{ "SystemVolume", 24 },
				{ "ScreenFixed", 25 },
				{ "BatteryAlert", 26 },
				{ "NotifyLiveBonusMax", 27 },
				{ "NotifyAtMidnight", 28 },
				{ "IsOriginalMember", 29 },
				{ "ShowNoteSpeedDialog", 30 },
				{ "HideStoryFavoriteComment", 31 },
				{ "LastShowDialogPreliminaryTournamentId", 32 },
				{ "IsAutoScenario", 33 },
				{ "IsColorfulPassExpired", 34 },
				{ "FreeLiveMusicSelectSortFilterConfig", 35 },
				{ "MultiLiveMusicSelectSortFilterConfig", 36 },
				{ "ChallengeLiveMusicSelectSortFilterConfig", 37 },
				{ "MyListSelectSortFilterConfig", 38 },
				{ "MyListLastSelectConfig", 39 },
				{ "hasCheckedArchiveEventStoryList", 40 },
				{ "HasCheckedArchiveUnitStoryList", 41 },
				{ "hasCheckedCanEntryOfflineEventList", 42 },
				{ "allFirends", 43 },
				{ "allFirendRequets", 44 },
				{ "isHideCheerfulCarnivalAnnounce", 45 },
				{ "PaidJewelFirstUseGachaIds", 46 },
				{ "RecollectionGachaSelectedCardIds", 47 },
				{ "GachaBonusSelectedItemIds", 48 },
				{ "customProfileSnapOn", 49 },
				{ "screenShotReadedDesc", 50 },
				{ "streamingLiveMobAvatarViewPattern", 51 },
				{ "lastNoticePreTimeLimitExchangeTicket", 52 },
				{ "MusicVideoSort", 53 },
				{ "UnCheckedFilterMVTypes", 54 },
				{ "MVCacheSettingDataConfig", 55 },
				{ "RemoveAssetVersion", 56 },
				{ "CharacterArchivesSortOrderSetting", 57 },
				{ "CharacterArchivesGachaPlayMode", 58 },
				{ "CharacterArchivesOneWordPlayMode", 59 },
				{ "justReportedUserIdTimesDictionary", 60 },
				{ "CharacterCostumeFilterConfig", 61 },
				{ "MysekaiFixtureShopFilterConfig", 62 },
				{ "LastSelectedMVDeckIndex", 63 },
				{ "LastCharacterMissionDisplayStatus", 64 },
				{ "LastAreaTimeType", 65 },
				{ "LastSelectedLiveBoostDialogTabIndex", 66 },
				{ "MusicShopSortFilterData", 67 },
				{ "AnotherMusicShopSortFilterData", 68 },
				{ "MusicScoreMakerMusicSelectSortFilterData", 69 },
				{ "StampMissionPanelCheckStatusDictionary", 70 },
				{ "MysekaiInventorySortFilterConfigs", 71 },
				{ "MysekaiFixtureFilteredData", 72 },
				{ "MysekaiTopics", 73 },
				{ "UnlockedMasterSiteLevelIds", 74 },
				{ "ShouldCheckMysekaiColorfulPassExpired", 75 },
				{ "MysekaiOptionSettingData", 76 },
				{ "MysekaiMusicRecordSelectLastSettingData", 77 },
				{ "IsFinishedCallCharacterTutorialInPhotoMode", 78 },
				{ "MysekaiBGMFilterData", 79 },
				{ "CollectionGachaSortFilterSettingData", 80 },
				{ "MysekaiPlayerRankUpData", 81 },
				{ "MysekaiHousingCompetitionLotteryListData", 82 },
				{ "HasCheckedBirthdayPartyCraftList", 83 },
				{ "HasCheckedMysekaiBlueprintTermCraftList", 84 },
				{ "virtualLiveGyro", 85 },
				{ "virtualLiveOtherPlayerItem", 86 },
				{ "virtualLiveItemSE", 87 },
				{ "virtualLiveOtherPlayerMessage", 88 },
				{ "virtualLiveOtherRoomMessage", 89 },
				{ "virtualLiveOtherPlayerStamp", 90 },
				{ "virtualLiveAutoAction", 91 },
				{ "virtualLiveOtherRoomItem", 92 },
				{ "virtualLiveOtherPlayerName", 93 },
				{ "virtualLiveLobbyVisibleAvatar", 94 },
				{ "virtualLiveVisibleAvatar", 95 },
				{ "virtualLiveQuality", 96 },
				{ "streamingLiveCameraShake", 97 },
				{ "streamingLiveEnableSe", 98 },
				{ "virtualLiveActionButton", 99 }
			};
			____stringByteKeys = new byte[100][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("BoostConsumeCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsAdditionalVoice"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsMysekaiVoice"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("StampViewPage"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("StampSortMode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("StampOrder"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("VirtualStampViewPage"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("VirtualStampSortMode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("VirtualStampOrder"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsDoneVirtualFilterTutorial"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("StampLastFilterState"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("VirtualItemLastFilterState"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CardListSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("DeckEditCardSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SupportDeckEditCardSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CardPracticeSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CardSkillPracticeSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CardSpecialTrainingSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CardMasterLessonSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CardWaitingRoomSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CharaTicketItemFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MusicSelectLastFreeLiveSettingConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("DefaultMusicVer"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LiveVolume"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SystemVolume"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ScreenFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("BatteryAlert"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NotifyLiveBonusMax"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NotifyAtMidnight"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsOriginalMember"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ShowNoteSpeedDialog"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("HideStoryFavoriteComment"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LastShowDialogPreliminaryTournamentId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsAutoScenario"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsColorfulPassExpired"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FreeLiveMusicSelectSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MultiLiveMusicSelectSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ChallengeLiveMusicSelectSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MyListSelectSortFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MyListLastSelectConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hasCheckedArchiveEventStoryList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("HasCheckedArchiveUnitStoryList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hasCheckedCanEntryOfflineEventList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("allFirends"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("allFirendRequets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isHideCheerfulCarnivalAnnounce"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PaidJewelFirstUseGachaIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RecollectionGachaSelectedCardIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("GachaBonusSelectedItemIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileSnapOn"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("screenShotReadedDesc"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveMobAvatarViewPattern"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastNoticePreTimeLimitExchangeTicket"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MusicVideoSort"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UnCheckedFilterMVTypes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MVCacheSettingDataConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RemoveAssetVersion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CharacterArchivesSortOrderSetting"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CharacterArchivesGachaPlayMode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CharacterArchivesOneWordPlayMode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("justReportedUserIdTimesDictionary"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CharacterCostumeFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiFixtureShopFilterConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LastSelectedMVDeckIndex"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LastCharacterMissionDisplayStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LastAreaTimeType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LastSelectedLiveBoostDialogTabIndex"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MusicShopSortFilterData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AnotherMusicShopSortFilterData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MusicScoreMakerMusicSelectSortFilterData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("StampMissionPanelCheckStatusDictionary"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiInventorySortFilterConfigs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiFixtureFilteredData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiTopics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UnlockedMasterSiteLevelIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ShouldCheckMysekaiColorfulPassExpired"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiOptionSettingData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiMusicRecordSelectLastSettingData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsFinishedCallCharacterTutorialInPhotoMode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiBGMFilterData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CollectionGachaSortFilterSettingData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiPlayerRankUpData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiHousingCompetitionLotteryListData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("HasCheckedBirthdayPartyCraftList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("HasCheckedMysekaiBlueprintTermCraftList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveGyro"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveOtherPlayerItem"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveItemSE"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveOtherPlayerMessage"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveOtherRoomMessage"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveOtherPlayerStamp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveAutoAction"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveOtherRoomItem"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveOtherPlayerName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveLobbyVisibleAvatar"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveVisibleAvatar"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveQuality"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveCameraShake"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveEnableSe"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveActionButton")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApplicationLocalSettings value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 100) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.BoostConsumeCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsAdditionalVoice);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsMysekaiVoice);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.StampViewPage);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.StampSortMode);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.StampOrder);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.VirtualStampViewPage);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.VirtualStampSortMode);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.VirtualStampOrder);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsDoneVirtualFilterTutorial);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.StampLastFilterState);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.VirtualItemLastFilterState);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Serialize(ref bytes, num, value.CardListSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Serialize(ref bytes, num, value.DeckEditCardSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Serialize(ref bytes, num, value.SupportDeckEditCardSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Serialize(ref bytes, num, value.CardPracticeSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Serialize(ref bytes, num, value.CardSkillPracticeSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Serialize(ref bytes, num, value.CardSpecialTrainingSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Serialize(ref bytes, num, value.CardMasterLessonSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Serialize(ref bytes, num, value.CardWaitingRoomSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.CharaTicketItemFilterDialog.SettingData>>().Serialize(ref bytes, num, value.CharaTicketItemFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectLastSettingData>().Serialize(ref bytes, num, value.MusicSelectLastFreeLiveSettingConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.DefaultMusicVer);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.VolumeSettingData>().Serialize(ref bytes, num, value.LiveVolume, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.VolumeSettingData>().Serialize(ref bytes, num, value.SystemVolume, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.ScreenFixed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.BatteryAlert);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.NotifyLiveBonusMax);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.NotifyAtMidnight);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsOriginalMember);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.ShowNoteSpeedDialog);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.HideStoryFavoriteComment);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[32]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.LastShowDialogPreliminaryTournamentId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[33]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsAutoScenario);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[34]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsColorfulPassExpired);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[35]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortFilterSettingData>().Serialize(ref bytes, num, value.FreeLiveMusicSelectSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[36]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortFilterSettingData>().Serialize(ref bytes, num, value.MultiLiveMusicSelectSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[37]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortFilterSettingData>().Serialize(ref bytes, num, value.ChallengeLiveMusicSelectSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[38]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortFilterSettingData>().Serialize(ref bytes, num, value.MyListSelectSortFilterConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[39]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[40]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.HasCheckedArchiveEventStoryList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[41]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.HasCheckedArchiveUnitStoryList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[42]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.HasCheckedCanEntryOfflineEventList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[43]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<long>>().Serialize(ref bytes, num, value.AllFriendUserIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[44]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserFriendRequestCacheData>>().Serialize(ref bytes, num, value.AllFriendRequestUserData, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[45]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsHideCheerfulCarnivalAnnounce);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[46]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.PriorityUsePaidJewelGachaIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[47]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, int>>().Serialize(ref bytes, num, value.RecollectionGachaSelectedCardIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[48]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, int>>().Serialize(ref bytes, num, value.GachaBonusSelectedItemIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[49]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.CustomProfileSnapOn);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[50]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.ScreenShotReadedDesc);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[51]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[52]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, long>>().Serialize(ref bytes, num, value.LastNoticePreTimeLimitExchangeTicket, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[53]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicVideoSortKey>().Serialize(ref bytes, num, value.MusicVideoSort, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[54]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectMVFilterType[]>().Serialize(ref bytes, num, value.UnCheckedFilterMVTypes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[55]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MVCacheSettingData>().Serialize(ref bytes, num, value.MVCacheSettingDataConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[56]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.RemoveAssetVersion, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[57]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[58]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.CharacterArchivesGachaPlayMode);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[59]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.CharacterArchivesOneWordPlayMode);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[60]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<long, long>>().Serialize(ref bytes, num, value.justReportedUserIdTimesDictionary, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[61]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[62]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[63]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.LastSelectedMVDeckIndex);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[64]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[65]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.LastAreaTimeType);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[66]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.LastSelectedLiveBoostDialogTabIndex);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[67]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[68]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[69]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[70]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, bool>>().Serialize(ref bytes, num, value.StampMissionPanelCheckStatusDictionary, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[71]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[72]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[73]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[74]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.UnlockedMasterSiteLevelIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[75]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.ShouldCheckMysekaiColorfulPassExpired);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[76]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[77]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[78]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsFinishedCallCharacterTutorialInPhotoMode);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[79]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[80]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[81]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[82]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[83]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.HasCheckedBirthdayPartyCraftList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[84]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.HasCheckedMysekaiBlueprintTermCraftList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[85]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveGyro, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[86]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveOtherPlayerItem, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[87]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveItemSE, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[88]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveOtherPlayerMessage, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[89]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveOtherRoomMessage, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[90]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveOtherPlayerStamp, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[91]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveAutoAction, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[92]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveOtherRoomItem, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[93]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveOtherPlayerName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[94]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.VLVisibleAvatar?>().Serialize(ref bytes, num, value.virtualLiveLobbyVisibleAvatar, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[95]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.VLVisibleAvatar?>().Serialize(ref bytes, num, value.virtualLiveVisibleAvatar, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[96]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.VLQuality?>().Serialize(ref bytes, num, value.virtualLiveQuality, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[97]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.streamingLiveCameraShake, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[98]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.streamingLiveEnableSe, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[99]);
			return num - offset + formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.virtualLiveActionButton, formatterResolver);
		}

		public global::Sekai.ApplicationLocalSettings Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				applicationLocalSettings = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool? virtualLiveActionButton;
				bool? streamingLiveEnableSe;
				bool? streamingLiveCameraShake;
				global::Sekai.VLQuality? virtualLiveQuality;
				global::Sekai.VLVisibleAvatar? virtualLiveVisibleAvatar;
				global::Sekai.VLVisibleAvatar? virtualLiveLobbyVisibleAvatar;
				bool? virtualLiveOtherPlayerName;
				bool? virtualLiveOtherRoomItem;
				bool? virtualLiveAutoAction;
				bool? virtualLiveOtherPlayerStamp;
				bool? virtualLiveOtherRoomMessage;
				bool? virtualLiveOtherPlayerMessage;
				bool? virtualLiveItemSE;
				bool? virtualLiveOtherPlayerItem;
				bool? virtualLiveGyro;
				global::System.Collections.Generic.List<int> hasCheckedMysekaiBlueprintTermCraftList;
				global::System.Collections.Generic.List<int> hasCheckedBirthdayPartyCraftList;
				bool isFinishedCallCharacterTutorialInPhotoMode;
				bool shouldCheckMysekaiColorfulPassExpired;
				global::System.Collections.Generic.List<int> unlockedMasterSiteLevelIds;
				global::System.Collections.Generic.Dictionary<int, bool> stampMissionPanelCheckStatusDictionary;
				int lastSelectedLiveBoostDialogTabIndex;
				int lastAreaTimeType;
				int lastSelectedMVDeckIndex;
				int characterArchivesOneWordPlayMode;
				global::System.Collections.Generic.Dictionary<long, long> justReportedUserIdTimesDictionary;
				int characterArchivesGachaPlayMode;
				string removeAssetVersion;
				global::Sekai.MVCacheSettingData mVCacheSettingDataConfig;
				global::Sekai.MusicSelectMVFilterType[] unCheckedFilterMVTypes;
				global::Sekai.MusicVideoSortKey musicVideoSort;
				global::System.Collections.Generic.Dictionary<int, long> lastNoticePreTimeLimitExchangeTicket;
				bool screenShotReadedDesc;
				bool customProfileSnapOn;
				global::System.Collections.Generic.Dictionary<int, int> gachaBonusSelectedItemIds;
				global::System.Collections.Generic.Dictionary<int, int> recollectionGachaSelectedCardIds;
				global::System.Collections.Generic.HashSet<int> priorityUsePaidJewelGachaIds;
				bool isHideCheerfulCarnivalAnnounce;
				global::System.Collections.Generic.List<global::Sekai.UserFriendRequestCacheData> allFriendRequestUserData;
				global::System.Collections.Generic.List<long> allFriendUserIds;
				global::System.Collections.Generic.List<int> hasCheckedCanEntryOfflineEventList;
				global::System.Collections.Generic.List<int> hasCheckedArchiveUnitStoryList;
				global::System.Collections.Generic.List<int> hasCheckedArchiveEventStoryList;
				global::Sekai.MusicSelectSortFilterSettingData myListSelectSortFilterConfig;
				global::Sekai.MusicSelectSortFilterSettingData challengeLiveMusicSelectSortFilterConfig;
				global::Sekai.MusicSelectSortFilterSettingData multiLiveMusicSelectSortFilterConfig;
				global::Sekai.MusicSelectSortFilterSettingData freeLiveMusicSelectSortFilterConfig;
				bool isColorfulPassExpired;
				bool isAutoScenario;
				bool hideStoryFavoriteComment;
				bool showNoteSpeedDialog;
				bool isOriginalMember;
				bool notifyAtMidnight;
				bool notifyLiveBonusMax;
				bool batteryAlert;
				bool screenFixed;
				int lastShowDialogPreliminaryTournamentId;
				global::Sekai.VolumeSettingData systemVolume;
				global::Sekai.VolumeSettingData liveVolume;
				int defaultMusicVer;
				global::Sekai.MusicSelectLastSettingData musicSelectLastFreeLiveSettingConfig;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.CharaTicketItemFilterDialog.SettingData> charaTicketItemFilterConfig;
				global::Sekai.SortFilterSettingData cardWaitingRoomSortFilterConfig;
				global::Sekai.SortFilterSettingData cardMasterLessonSortFilterConfig;
				global::Sekai.SortFilterSettingData cardSpecialTrainingSortFilterConfig;
				global::Sekai.SortFilterSettingData cardSkillPracticeSortFilterConfig;
				global::Sekai.SortFilterSettingData cardPracticeSortFilterConfig;
				global::Sekai.SortFilterSettingData supportDeckEditCardSortFilterConfig;
				global::Sekai.SortFilterSettingData deckEditCardSortFilterConfig;
				global::Sekai.SortFilterSettingData cardListSortFilterConfig;
				bool isDoneVirtualFilterTutorial;
				int virtualItemLastFilterState;
				int stampLastFilterState;
				bool isMysekaiVoice;
				bool isAdditionalVoice;
				int virtualStampOrder;
				int virtualStampSortMode;
				int virtualStampViewPage;
				int stampOrder;
				int boostConsumeCount;
				int stampSortMode;
				int stampViewPage;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					virtualLiveActionButton = null;
					streamingLiveEnableSe = null;
					streamingLiveCameraShake = null;
					virtualLiveQuality = null;
					virtualLiveVisibleAvatar = null;
					virtualLiveLobbyVisibleAvatar = null;
					virtualLiveOtherPlayerName = null;
					virtualLiveOtherRoomItem = null;
					virtualLiveAutoAction = null;
					virtualLiveOtherPlayerStamp = null;
					virtualLiveOtherRoomMessage = null;
					virtualLiveOtherPlayerMessage = null;
					virtualLiveItemSE = null;
					virtualLiveOtherPlayerItem = null;
					virtualLiveGyro = null;
					hasCheckedMysekaiBlueprintTermCraftList = null;
					hasCheckedBirthdayPartyCraftList = null;
					isFinishedCallCharacterTutorialInPhotoMode = false;
					shouldCheckMysekaiColorfulPassExpired = false;
					unlockedMasterSiteLevelIds = null;
					stampMissionPanelCheckStatusDictionary = null;
					lastSelectedLiveBoostDialogTabIndex = 0;
					lastAreaTimeType = 0;
					lastSelectedMVDeckIndex = 0;
					characterArchivesOneWordPlayMode = 0;
					justReportedUserIdTimesDictionary = null;
					characterArchivesGachaPlayMode = 0;
					removeAssetVersion = null;
					mVCacheSettingDataConfig = null;
					unCheckedFilterMVTypes = null;
					musicVideoSort = global::Sekai.MusicVideoSortKey.Default;
					lastNoticePreTimeLimitExchangeTicket = null;
					screenShotReadedDesc = false;
					customProfileSnapOn = false;
					gachaBonusSelectedItemIds = null;
					recollectionGachaSelectedCardIds = null;
					priorityUsePaidJewelGachaIds = null;
					isHideCheerfulCarnivalAnnounce = false;
					allFriendRequestUserData = null;
					allFriendUserIds = null;
					hasCheckedCanEntryOfflineEventList = null;
					hasCheckedArchiveUnitStoryList = null;
					hasCheckedArchiveEventStoryList = null;
					myListSelectSortFilterConfig = null;
					challengeLiveMusicSelectSortFilterConfig = null;
					multiLiveMusicSelectSortFilterConfig = null;
					freeLiveMusicSelectSortFilterConfig = null;
					isColorfulPassExpired = false;
					isAutoScenario = false;
					hideStoryFavoriteComment = false;
					showNoteSpeedDialog = false;
					isOriginalMember = false;
					notifyAtMidnight = false;
					notifyLiveBonusMax = false;
					batteryAlert = false;
					screenFixed = false;
					lastShowDialogPreliminaryTournamentId = 0;
					systemVolume = null;
					liveVolume = null;
					defaultMusicVer = 0;
					musicSelectLastFreeLiveSettingConfig = null;
					charaTicketItemFilterConfig = null;
					cardWaitingRoomSortFilterConfig = null;
					cardMasterLessonSortFilterConfig = null;
					cardSpecialTrainingSortFilterConfig = null;
					cardSkillPracticeSortFilterConfig = null;
					cardPracticeSortFilterConfig = null;
					supportDeckEditCardSortFilterConfig = null;
					deckEditCardSortFilterConfig = null;
					cardListSortFilterConfig = null;
					isDoneVirtualFilterTutorial = false;
					virtualItemLastFilterState = 0;
					stampLastFilterState = 0;
					isMysekaiVoice = false;
					isAdditionalVoice = false;
					virtualStampOrder = 0;
					virtualStampSortMode = 0;
					virtualStampViewPage = 0;
					stampOrder = 0;
					boostConsumeCount = 0;
					stampSortMode = 0;
					stampViewPage = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 99u)
						{
							switch (value)
							{
							case 99:
								virtualLiveActionButton = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 98:
								streamingLiveEnableSe = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 97:
								streamingLiveCameraShake = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 96:
								virtualLiveQuality = formatterResolver.GetFormatterWithVerify<global::Sekai.VLQuality?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 95:
								virtualLiveVisibleAvatar = formatterResolver.GetFormatterWithVerify<global::Sekai.VLVisibleAvatar?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 94:
								virtualLiveLobbyVisibleAvatar = formatterResolver.GetFormatterWithVerify<global::Sekai.VLVisibleAvatar?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 93:
								virtualLiveOtherPlayerName = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 92:
								virtualLiveOtherRoomItem = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 91:
								virtualLiveAutoAction = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 90:
								virtualLiveOtherPlayerStamp = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 89:
								virtualLiveOtherRoomMessage = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 88:
								virtualLiveOtherPlayerMessage = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 87:
								virtualLiveItemSE = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 86:
								virtualLiveOtherPlayerItem = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 85:
								virtualLiveGyro = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 84:
								hasCheckedMysekaiBlueprintTermCraftList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 83:
								hasCheckedBirthdayPartyCraftList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 82:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 81:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 80:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 79:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 78:
								isFinishedCallCharacterTutorialInPhotoMode = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 77:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 76:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 75:
								shouldCheckMysekaiColorfulPassExpired = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 74:
								unlockedMasterSiteLevelIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 73:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 72:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 71:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 70:
								stampMissionPanelCheckStatusDictionary = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, bool>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 69:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 68:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 67:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 66:
								lastSelectedLiveBoostDialogTabIndex = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 65:
								lastAreaTimeType = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 64:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 63:
								lastSelectedMVDeckIndex = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 62:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 61:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 60:
								justReportedUserIdTimesDictionary = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<long, long>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 59:
								characterArchivesOneWordPlayMode = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 58:
								characterArchivesGachaPlayMode = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 57:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 56:
								removeAssetVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 55:
								mVCacheSettingDataConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.MVCacheSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 54:
								unCheckedFilterMVTypes = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectMVFilterType[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 53:
								// SekaiMV: restored (the MV list's sort order was not kept). Settings saved before hold nil here.
								if (global::MessagePack.MessagePackBinary.IsNil(bytes, num6 + num5))
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								}
								else
								{
									musicVideoSort = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicVideoSortKey>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								}
								break;
							case 52:
								lastNoticePreTimeLimitExchangeTicket = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, long>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 51:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 50:
								screenShotReadedDesc = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 49:
								customProfileSnapOn = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 48:
								gachaBonusSelectedItemIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 47:
								recollectionGachaSelectedCardIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 46:
								priorityUsePaidJewelGachaIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 45:
								isHideCheerfulCarnivalAnnounce = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 44:
								allFriendRequestUserData = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserFriendRequestCacheData>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 43:
								allFriendUserIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<long>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 42:
								hasCheckedCanEntryOfflineEventList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 41:
								hasCheckedArchiveUnitStoryList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 40:
								hasCheckedArchiveEventStoryList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 39:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							case 38:
								myListSelectSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 37:
								challengeLiveMusicSelectSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 36:
								multiLiveMusicSelectSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 35:
								freeLiveMusicSelectSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectSortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 34:
								isColorfulPassExpired = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 33:
								isAutoScenario = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 32:
								lastShowDialogPreliminaryTournamentId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 31:
								hideStoryFavoriteComment = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 30:
								showNoteSpeedDialog = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 29:
								isOriginalMember = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 28:
								notifyAtMidnight = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 27:
								notifyLiveBonusMax = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 26:
								batteryAlert = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 25:
								screenFixed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 24:
								systemVolume = formatterResolver.GetFormatterWithVerify<global::Sekai.VolumeSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 23:
								liveVolume = formatterResolver.GetFormatterWithVerify<global::Sekai.VolumeSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 22:
								defaultMusicVer = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 21:
								musicSelectLastFreeLiveSettingConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicSelectLastSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 20:
								charaTicketItemFilterConfig = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.CharaTicketItemFilterDialog.SettingData>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 19:
								cardWaitingRoomSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 18:
								cardMasterLessonSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 17:
								cardSpecialTrainingSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 16:
								cardSkillPracticeSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 15:
								cardPracticeSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 14:
								supportDeckEditCardSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 13:
								deckEditCardSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 12:
								cardListSortFilterConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.SortFilterSettingData>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								virtualItemLastFilterState = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 10:
								stampLastFilterState = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 9:
								isDoneVirtualFilterTutorial = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 8:
								virtualStampOrder = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 7:
								virtualStampSortMode = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 6:
								virtualStampViewPage = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 5:
								stampOrder = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 4:
								stampSortMode = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								stampViewPage = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								isMysekaiVoice = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 1:
								isAdditionalVoice = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							default:
								boostConsumeCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					virtualLiveActionButton = null;
					streamingLiveEnableSe = null;
					streamingLiveCameraShake = null;
					virtualLiveQuality = null;
					virtualLiveVisibleAvatar = null;
					virtualLiveLobbyVisibleAvatar = null;
					virtualLiveOtherPlayerName = null;
					virtualLiveOtherRoomItem = null;
					virtualLiveAutoAction = null;
					virtualLiveOtherPlayerStamp = null;
					virtualLiveOtherRoomMessage = null;
					virtualLiveOtherPlayerMessage = null;
					virtualLiveItemSE = null;
					virtualLiveOtherPlayerItem = null;
					virtualLiveGyro = null;
					hasCheckedMysekaiBlueprintTermCraftList = null;
					hasCheckedBirthdayPartyCraftList = null;
					isFinishedCallCharacterTutorialInPhotoMode = false;
					shouldCheckMysekaiColorfulPassExpired = false;
					unlockedMasterSiteLevelIds = null;
					stampMissionPanelCheckStatusDictionary = null;
					lastSelectedLiveBoostDialogTabIndex = 0;
					lastAreaTimeType = 0;
					lastSelectedMVDeckIndex = 0;
					characterArchivesOneWordPlayMode = 0;
					justReportedUserIdTimesDictionary = null;
					characterArchivesGachaPlayMode = 0;
					removeAssetVersion = null;
					mVCacheSettingDataConfig = null;
					unCheckedFilterMVTypes = null;
					musicVideoSort = global::Sekai.MusicVideoSortKey.Default;
					lastNoticePreTimeLimitExchangeTicket = null;
					screenShotReadedDesc = false;
					customProfileSnapOn = false;
					gachaBonusSelectedItemIds = null;
					recollectionGachaSelectedCardIds = null;
					priorityUsePaidJewelGachaIds = null;
					isHideCheerfulCarnivalAnnounce = false;
					allFriendRequestUserData = null;
					allFriendUserIds = null;
					hasCheckedCanEntryOfflineEventList = null;
					hasCheckedArchiveUnitStoryList = null;
					hasCheckedArchiveEventStoryList = null;
					myListSelectSortFilterConfig = null;
					challengeLiveMusicSelectSortFilterConfig = null;
					multiLiveMusicSelectSortFilterConfig = null;
					freeLiveMusicSelectSortFilterConfig = null;
					isColorfulPassExpired = false;
					isAutoScenario = false;
					hideStoryFavoriteComment = false;
					showNoteSpeedDialog = false;
					isOriginalMember = false;
					notifyAtMidnight = false;
					notifyLiveBonusMax = false;
					batteryAlert = false;
					screenFixed = false;
					lastShowDialogPreliminaryTournamentId = 0;
					systemVolume = null;
					liveVolume = null;
					defaultMusicVer = 0;
					musicSelectLastFreeLiveSettingConfig = null;
					charaTicketItemFilterConfig = null;
					cardWaitingRoomSortFilterConfig = null;
					cardMasterLessonSortFilterConfig = null;
					cardSpecialTrainingSortFilterConfig = null;
					cardSkillPracticeSortFilterConfig = null;
					cardPracticeSortFilterConfig = null;
					supportDeckEditCardSortFilterConfig = null;
					deckEditCardSortFilterConfig = null;
					cardListSortFilterConfig = null;
					isDoneVirtualFilterTutorial = false;
					virtualItemLastFilterState = 0;
					stampLastFilterState = 0;
					isMysekaiVoice = false;
					isAdditionalVoice = false;
					virtualStampOrder = 0;
					virtualStampSortMode = 0;
					virtualStampViewPage = 0;
					stampOrder = 0;
					boostConsumeCount = 0;
					stampSortMode = 0;
					stampViewPage = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				applicationLocalSettings = new global::Sekai.ApplicationLocalSettings();
				applicationLocalSettings.StampViewPage = stampViewPage;
				applicationLocalSettings.StampSortMode = stampSortMode;
				applicationLocalSettings.BoostConsumeCount = boostConsumeCount;
				applicationLocalSettings.StampOrder = stampOrder;
				applicationLocalSettings.VirtualStampViewPage = virtualStampViewPage;
				applicationLocalSettings.VirtualStampSortMode = virtualStampSortMode;
				applicationLocalSettings.VirtualStampOrder = virtualStampOrder;
				applicationLocalSettings.IsAdditionalVoice = isAdditionalVoice;
				applicationLocalSettings.IsMysekaiVoice = isMysekaiVoice;
				applicationLocalSettings.StampLastFilterState = stampLastFilterState;
				applicationLocalSettings.VirtualItemLastFilterState = virtualItemLastFilterState;
				applicationLocalSettings.IsDoneVirtualFilterTutorial = isDoneVirtualFilterTutorial;
				applicationLocalSettings.CardListSortFilterConfig = cardListSortFilterConfig;
				applicationLocalSettings.DeckEditCardSortFilterConfig = deckEditCardSortFilterConfig;
				applicationLocalSettings.SupportDeckEditCardSortFilterConfig = supportDeckEditCardSortFilterConfig;
				applicationLocalSettings.CardPracticeSortFilterConfig = cardPracticeSortFilterConfig;
				applicationLocalSettings.CardSkillPracticeSortFilterConfig = cardSkillPracticeSortFilterConfig;
				applicationLocalSettings.CardSpecialTrainingSortFilterConfig = cardSpecialTrainingSortFilterConfig;
				applicationLocalSettings.CardMasterLessonSortFilterConfig = cardMasterLessonSortFilterConfig;
				applicationLocalSettings.CardWaitingRoomSortFilterConfig = cardWaitingRoomSortFilterConfig;
				applicationLocalSettings.CharaTicketItemFilterConfig = charaTicketItemFilterConfig;
				applicationLocalSettings.MusicSelectLastFreeLiveSettingConfig = musicSelectLastFreeLiveSettingConfig;
				applicationLocalSettings.DefaultMusicVer = defaultMusicVer;
				applicationLocalSettings.LiveVolume = liveVolume;
				applicationLocalSettings.SystemVolume = systemVolume;
				applicationLocalSettings.LastShowDialogPreliminaryTournamentId = lastShowDialogPreliminaryTournamentId;
				applicationLocalSettings.ScreenFixed = screenFixed;
				applicationLocalSettings.BatteryAlert = batteryAlert;
				applicationLocalSettings.NotifyLiveBonusMax = notifyLiveBonusMax;
				applicationLocalSettings.NotifyAtMidnight = notifyAtMidnight;
				applicationLocalSettings.IsOriginalMember = isOriginalMember;
				applicationLocalSettings.ShowNoteSpeedDialog = showNoteSpeedDialog;
				applicationLocalSettings.HideStoryFavoriteComment = hideStoryFavoriteComment;
				applicationLocalSettings.IsAutoScenario = isAutoScenario;
				applicationLocalSettings.IsColorfulPassExpired = isColorfulPassExpired;
				applicationLocalSettings.FreeLiveMusicSelectSortFilterConfig = freeLiveMusicSelectSortFilterConfig;
				applicationLocalSettings.MultiLiveMusicSelectSortFilterConfig = multiLiveMusicSelectSortFilterConfig;
				applicationLocalSettings.ChallengeLiveMusicSelectSortFilterConfig = challengeLiveMusicSelectSortFilterConfig;
				applicationLocalSettings.MyListSelectSortFilterConfig = myListSelectSortFilterConfig;
				applicationLocalSettings.HasCheckedArchiveEventStoryList = hasCheckedArchiveEventStoryList;
				applicationLocalSettings.HasCheckedArchiveUnitStoryList = hasCheckedArchiveUnitStoryList;
				applicationLocalSettings.HasCheckedCanEntryOfflineEventList = hasCheckedCanEntryOfflineEventList;
				applicationLocalSettings.AllFriendUserIds = allFriendUserIds;
				applicationLocalSettings.AllFriendRequestUserData = allFriendRequestUserData;
				applicationLocalSettings.IsHideCheerfulCarnivalAnnounce = isHideCheerfulCarnivalAnnounce;
				applicationLocalSettings.PriorityUsePaidJewelGachaIds = priorityUsePaidJewelGachaIds;
				applicationLocalSettings.RecollectionGachaSelectedCardIds = recollectionGachaSelectedCardIds;
				applicationLocalSettings.GachaBonusSelectedItemIds = gachaBonusSelectedItemIds;
				applicationLocalSettings.CustomProfileSnapOn = customProfileSnapOn;
				applicationLocalSettings.ScreenShotReadedDesc = screenShotReadedDesc;
				applicationLocalSettings.LastNoticePreTimeLimitExchangeTicket = lastNoticePreTimeLimitExchangeTicket;
				applicationLocalSettings.MusicVideoSort = musicVideoSort;
				applicationLocalSettings.UnCheckedFilterMVTypes = unCheckedFilterMVTypes;
				applicationLocalSettings.MVCacheSettingDataConfig = mVCacheSettingDataConfig;
				applicationLocalSettings.RemoveAssetVersion = removeAssetVersion;
				applicationLocalSettings.CharacterArchivesGachaPlayMode = characterArchivesGachaPlayMode;
				applicationLocalSettings.justReportedUserIdTimesDictionary = justReportedUserIdTimesDictionary;
				applicationLocalSettings.CharacterArchivesOneWordPlayMode = characterArchivesOneWordPlayMode;
				applicationLocalSettings.LastSelectedMVDeckIndex = lastSelectedMVDeckIndex;
				applicationLocalSettings.LastAreaTimeType = lastAreaTimeType;
				applicationLocalSettings.LastSelectedLiveBoostDialogTabIndex = lastSelectedLiveBoostDialogTabIndex;
				applicationLocalSettings.StampMissionPanelCheckStatusDictionary = stampMissionPanelCheckStatusDictionary;
				applicationLocalSettings.UnlockedMasterSiteLevelIds = unlockedMasterSiteLevelIds;
				applicationLocalSettings.ShouldCheckMysekaiColorfulPassExpired = shouldCheckMysekaiColorfulPassExpired;
				applicationLocalSettings.IsFinishedCallCharacterTutorialInPhotoMode = isFinishedCallCharacterTutorialInPhotoMode;
				applicationLocalSettings.HasCheckedBirthdayPartyCraftList = hasCheckedBirthdayPartyCraftList;
				applicationLocalSettings.HasCheckedMysekaiBlueprintTermCraftList = hasCheckedMysekaiBlueprintTermCraftList;
				applicationLocalSettings.virtualLiveGyro = virtualLiveGyro;
				applicationLocalSettings.virtualLiveOtherPlayerItem = virtualLiveOtherPlayerItem;
				applicationLocalSettings.virtualLiveItemSE = virtualLiveItemSE;
				applicationLocalSettings.virtualLiveOtherPlayerMessage = virtualLiveOtherPlayerMessage;
				applicationLocalSettings.virtualLiveOtherRoomMessage = virtualLiveOtherRoomMessage;
				applicationLocalSettings.virtualLiveOtherPlayerStamp = virtualLiveOtherPlayerStamp;
				applicationLocalSettings.virtualLiveAutoAction = virtualLiveAutoAction;
				applicationLocalSettings.virtualLiveOtherRoomItem = virtualLiveOtherRoomItem;
				applicationLocalSettings.virtualLiveOtherPlayerName = virtualLiveOtherPlayerName;
				applicationLocalSettings.virtualLiveLobbyVisibleAvatar = virtualLiveLobbyVisibleAvatar;
				applicationLocalSettings.virtualLiveVisibleAvatar = virtualLiveVisibleAvatar;
				applicationLocalSettings.virtualLiveQuality = virtualLiveQuality;
				applicationLocalSettings.streamingLiveCameraShake = streamingLiveCameraShake;
				applicationLocalSettings.streamingLiveEnableSe = streamingLiveEnableSe;
				applicationLocalSettings.virtualLiveActionButton = virtualLiveActionButton;
			}
			return applicationLocalSettings;
		}
	}
}
