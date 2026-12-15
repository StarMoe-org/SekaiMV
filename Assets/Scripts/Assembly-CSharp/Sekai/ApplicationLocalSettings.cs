using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;



using Sekai.Mysekai;



namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class ApplicationLocalSettings
	{
		private static ApplicationLocalSettings cache;

		[global::MessagePack.KeyAttribute("virtualLiveGyro")]
		public bool? virtualLiveGyro;

		[global::MessagePack.KeyAttribute("virtualLiveOtherPlayerItem")]
		public bool? virtualLiveOtherPlayerItem;

		[global::MessagePack.KeyAttribute("virtualLiveItemSE")]
		public bool? virtualLiveItemSE;

		[global::MessagePack.KeyAttribute("virtualLiveOtherPlayerMessage")]
		public bool? virtualLiveOtherPlayerMessage;

		[global::MessagePack.KeyAttribute("virtualLiveOtherRoomMessage")]
		public bool? virtualLiveOtherRoomMessage;

		[global::MessagePack.KeyAttribute("virtualLiveOtherPlayerStamp")]
		public bool? virtualLiveOtherPlayerStamp;

		[global::MessagePack.KeyAttribute("virtualLiveAutoAction")]
		public bool? virtualLiveAutoAction;

		[global::MessagePack.KeyAttribute("virtualLiveOtherRoomItem")]
		public bool? virtualLiveOtherRoomItem;

		[global::MessagePack.KeyAttribute("virtualLiveOtherPlayerName")]
		public bool? virtualLiveOtherPlayerName;

		[global::MessagePack.KeyAttribute("virtualLiveLobbyVisibleAvatar")]
		public VLVisibleAvatar? virtualLiveLobbyVisibleAvatar;

		[global::MessagePack.KeyAttribute("virtualLiveVisibleAvatar")]
		public VLVisibleAvatar? virtualLiveVisibleAvatar;

		[global::MessagePack.KeyAttribute("virtualLiveQuality")]
		public VLQuality? virtualLiveQuality;

		[global::MessagePack.KeyAttribute("streamingLiveCameraShake")]
		public bool? streamingLiveCameraShake;

		[global::MessagePack.KeyAttribute("streamingLiveEnableSe")]
		public bool? streamingLiveEnableSe;

		[global::MessagePack.KeyAttribute("virtualLiveActionButton")]
		public bool? virtualLiveActionButton;

		[global::MessagePack.KeyAttribute("BoostConsumeCount")]
		public int BoostConsumeCount { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int EventBoostConsumeCount => BoostConsumeCount;

		[global::MessagePack.KeyAttribute("IsAdditionalVoice")]
		public bool IsAdditionalVoice { get; set; }

		[global::MessagePack.KeyAttribute("IsMysekaiVoice")]
		public bool IsMysekaiVoice { get; set; }

		[global::MessagePack.KeyAttribute("StampViewPage")]
		public int StampViewPage { get; set; }

		[global::MessagePack.KeyAttribute("StampSortMode")]
		public int StampSortMode { get; set; }

		[global::MessagePack.KeyAttribute("StampOrder")]
		public int StampOrder { get; set; }

		[global::MessagePack.KeyAttribute("VirtualStampViewPage")]
		public int VirtualStampViewPage { get; set; }

		[global::MessagePack.KeyAttribute("VirtualStampSortMode")]
		public int VirtualStampSortMode { get; set; }

		[global::MessagePack.KeyAttribute("VirtualStampOrder")]
		public int VirtualStampOrder { get; set; }

		[global::MessagePack.KeyAttribute("IsDoneVirtualFilterTutorial")]
		public bool IsDoneVirtualFilterTutorial { get; set; }

		[global::MessagePack.KeyAttribute("StampLastFilterState")]
		public int StampLastFilterState { get; set; }

		[global::MessagePack.KeyAttribute("VirtualItemLastFilterState")]
		public int VirtualItemLastFilterState { get; set; }

		[global::MessagePack.KeyAttribute("CardListSortFilterConfig")]
		public SortFilterSettingData CardListSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("DeckEditCardSortFilterConfig")]
		public SortFilterSettingData DeckEditCardSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("SupportDeckEditCardSortFilterConfig")]
		public SortFilterSettingData SupportDeckEditCardSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("CardPracticeSortFilterConfig")]
		public SortFilterSettingData CardPracticeSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("CardSkillPracticeSortFilterConfig")]
		public SortFilterSettingData CardSkillPracticeSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("CardSpecialTrainingSortFilterConfig")]
		public SortFilterSettingData CardSpecialTrainingSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("CardMasterLessonSortFilterConfig")]
		public SortFilterSettingData CardMasterLessonSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("CardWaitingRoomSortFilterConfig")]
		public SortFilterSettingData CardWaitingRoomSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("CharaTicketItemFilterConfig")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.CharaTicketItemFilterDialog.SettingData> CharaTicketItemFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("MusicSelectLastFreeLiveSettingConfig")]
		public MusicSelectLastSettingData MusicSelectLastFreeLiveSettingConfig { get; set; }

		[global::MessagePack.KeyAttribute("DefaultMusicVer")]
		public int DefaultMusicVer { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public DefaultMusicType DefaultMusicType => (DefaultMusicType)DefaultMusicVer;

		[global::MessagePack.KeyAttribute("LiveVolume")]
		public VolumeSettingData LiveVolume { get; set; }

		[global::MessagePack.KeyAttribute("SystemVolume")]
		public VolumeSettingData SystemVolume { get; set; }

		[global::MessagePack.KeyAttribute("ScreenFixed")]
		public bool ScreenFixed { get; set; }

		[global::MessagePack.KeyAttribute("BatteryAlert")]
		public bool BatteryAlert { get; set; }

		[global::MessagePack.KeyAttribute("NotifyLiveBonusMax")]
		public bool NotifyLiveBonusMax { get; set; }

		[global::MessagePack.KeyAttribute("NotifyAtMidnight")]
		public bool NotifyAtMidnight { get; set; }

		[global::MessagePack.KeyAttribute("IsOriginalMember")]
		public bool IsOriginalMember { get; set; }

		[global::MessagePack.KeyAttribute("ShowNoteSpeedDialog")]
		public bool ShowNoteSpeedDialog { get; set; }

		[global::MessagePack.KeyAttribute("HideStoryFavoriteComment")]
		public bool HideStoryFavoriteComment { get; set; }

		[global::MessagePack.KeyAttribute("LastShowDialogPreliminaryTournamentId")]
		public int LastShowDialogPreliminaryTournamentId { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveGyro
		{
			get
			{
				bool? flag = virtualLiveGyro;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveGyro = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveOtherPlayerItem
		{
			get
			{
				bool? flag = virtualLiveOtherPlayerItem;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveOtherPlayerItem = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveItemSE
		{
			get
			{
				bool? flag = virtualLiveItemSE;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveItemSE = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveOtherPlayerMessage
		{
			get
			{
				bool? flag = virtualLiveOtherPlayerMessage;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveOtherPlayerMessage = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveOtherRoomMessage
		{
			get
			{
				bool? flag = virtualLiveOtherRoomMessage;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveOtherRoomMessage = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveOtherPlayerStamp
		{
			get
			{
				bool? flag = virtualLiveOtherPlayerStamp;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveOtherPlayerStamp = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveAutoAction
		{
			get
			{
				bool? flag = virtualLiveAutoAction;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveAutoAction = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveOtherRoomItem
		{
			get
			{
				bool? flag = virtualLiveOtherRoomItem;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveOtherRoomItem = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveOtherPlayerName
		{
			get
			{
				bool? flag = virtualLiveOtherPlayerName;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveOtherPlayerName = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public VLVisibleAvatar VirtualLiveLobbyVisibleAvatar
		{
			get
			{
				bool hasValue = ((VLVisibleAvatar?)virtualLiveLobbyVisibleAvatar).HasValue;
				VLVisibleAvatar valueOrDefault = ((VLVisibleAvatar?)virtualLiveLobbyVisibleAvatar).GetValueOrDefault();
				return (!hasValue) ? VLVisibleAvatar.Default : valueOrDefault;
			}
			set
			{
				VLVisibleAvatar? vLVisibleAvatar = null;
				virtualLiveLobbyVisibleAvatar = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public VLVisibleAvatar VirtualLiveVisibleAvatar
		{
			get
			{
				bool hasValue = ((VLVisibleAvatar?)virtualLiveVisibleAvatar).HasValue;
				VLVisibleAvatar valueOrDefault = ((VLVisibleAvatar?)virtualLiveVisibleAvatar).GetValueOrDefault();
				return (!hasValue) ? VLVisibleAvatar.Default : valueOrDefault;
			}
			set
			{
				VLVisibleAvatar? vLVisibleAvatar = null;
				virtualLiveVisibleAvatar = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public VLQuality VirtualLiveQuality
		{
			get
			{
				bool hasValue = ((VLQuality?)virtualLiveQuality).HasValue;
				VLQuality valueOrDefault = ((VLQuality?)virtualLiveQuality).GetValueOrDefault();
				return (!hasValue) ? VLQuality.Default : valueOrDefault;
			}
			set
			{
				VLQuality? vLQuality = null;
				virtualLiveQuality = value;
			}
		}

		[global::MessagePack.KeyAttribute("IsAutoScenario")]
		public bool IsAutoScenario { get; set; }

		[global::MessagePack.KeyAttribute("IsColorfulPassExpired")]
		public bool IsColorfulPassExpired { get; set; }

		[global::MessagePack.KeyAttribute("FreeLiveMusicSelectSortFilterConfig")]
		public MusicSelectSortFilterSettingData FreeLiveMusicSelectSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("MultiLiveMusicSelectSortFilterConfig")]
		public MusicSelectSortFilterSettingData MultiLiveMusicSelectSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("ChallengeLiveMusicSelectSortFilterConfig")]
		public MusicSelectSortFilterSettingData ChallengeLiveMusicSelectSortFilterConfig { get; set; }

		[global::MessagePack.KeyAttribute("MyListSelectSortFilterConfig")]
		public MusicSelectSortFilterSettingData MyListSelectSortFilterConfig { get; set; }

		

		[global::MessagePack.KeyAttribute("hasCheckedArchiveEventStoryList")]
		public global::System.Collections.Generic.List<int> HasCheckedArchiveEventStoryList { get; set; }

		[global::MessagePack.KeyAttribute("HasCheckedArchiveUnitStoryList")]
		public global::System.Collections.Generic.List<int> HasCheckedArchiveUnitStoryList { get; set; }

		[global::MessagePack.KeyAttribute("hasCheckedCanEntryOfflineEventList")]
		public global::System.Collections.Generic.List<int> HasCheckedCanEntryOfflineEventList { get; set; }

		[global::MessagePack.KeyAttribute("allFirends")]
		public global::System.Collections.Generic.List<long> AllFriendUserIds { get; set; }

		[global::MessagePack.KeyAttribute("allFirendRequets")]
		public global::System.Collections.Generic.List<global::Sekai.UserFriendRequestCacheData> AllFriendRequestUserData { get; set; }

		[global::MessagePack.KeyAttribute("isHideCheerfulCarnivalAnnounce")]
		public bool IsHideCheerfulCarnivalAnnounce { get; set; }

		[global::MessagePack.KeyAttribute("PaidJewelFirstUseGachaIds")]
		public global::System.Collections.Generic.HashSet<int> PriorityUsePaidJewelGachaIds { get; set; }

		[global::MessagePack.KeyAttribute("RecollectionGachaSelectedCardIds")]
		public global::System.Collections.Generic.Dictionary<int, int> RecollectionGachaSelectedCardIds { get; set; }

		[global::MessagePack.KeyAttribute("GachaBonusSelectedItemIds")]
		public global::System.Collections.Generic.Dictionary<int, int> GachaBonusSelectedItemIds { get; set; }

		[global::MessagePack.KeyAttribute("customProfileSnapOn")]
		public bool CustomProfileSnapOn { get; set; } = true;

		[global::MessagePack.KeyAttribute("screenShotReadedDesc")]
		public bool ScreenShotReadedDesc { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool StreamingLiveCameraShake
		{
			get
			{
				bool? flag = streamingLiveCameraShake;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				streamingLiveCameraShake = value;
			}
		}

		

		[global::MessagePack.KeyAttribute("lastNoticePreTimeLimitExchangeTicket")]
		public global::System.Collections.Generic.Dictionary<int, long> LastNoticePreTimeLimitExchangeTicket { get; set; } = new global::System.Collections.Generic.Dictionary<int, long>();

		

		[global::MessagePack.KeyAttribute("MusicVideoSort")]
		public MusicVideoSortKey MusicVideoSort { get; set; }

		[global::MessagePack.KeyAttribute("UnCheckedFilterMVTypes")]
		public MusicSelectMVFilterType[] UnCheckedFilterMVTypes { get; set; } = global::System.Array.Empty<MusicSelectMVFilterType>();

		[global::MessagePack.IgnoreMemberAttribute]
		public bool StreamingLiveEnableSe
		{
			get
			{
				bool? flag = streamingLiveEnableSe;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				streamingLiveEnableSe = value;
			}
		}

		[global::MessagePack.KeyAttribute("MVCacheSettingDataConfig")]
		public MVCacheSettingData MVCacheSettingDataConfig { get; set; }

		[global::MessagePack.KeyAttribute("RemoveAssetVersion")]
		public string RemoveAssetVersion { get; set; }

		

		[global::MessagePack.KeyAttribute("CharacterArchivesGachaPlayMode")]
		public int CharacterArchivesGachaPlayMode { get; set; }

		[global::MessagePack.KeyAttribute("CharacterArchivesOneWordPlayMode")]
		public int CharacterArchivesOneWordPlayMode { get; set; }

		[global::MessagePack.KeyAttribute("justReportedUserIdTimesDictionary")]
		public global::System.Collections.Generic.Dictionary<long, long> justReportedUserIdTimesDictionary { get; set; }

		

		

		[global::MessagePack.KeyAttribute("LastSelectedMVDeckIndex")]
		public int LastSelectedMVDeckIndex { get; set; }

		

		[global::MessagePack.KeyAttribute("LastAreaTimeType")]
		public int LastAreaTimeType { get; set; }

		[global::MessagePack.KeyAttribute("LastSelectedLiveBoostDialogTabIndex")]
		public int LastSelectedLiveBoostDialogTabIndex { get; set; }

		

		

		

		[global::MessagePack.KeyAttribute("StampMissionPanelCheckStatusDictionary")]
		public global::System.Collections.Generic.Dictionary<int, bool> StampMissionPanelCheckStatusDictionary { get; set; } = new global::System.Collections.Generic.Dictionary<int, bool>();

		

		

		

		[global::MessagePack.KeyAttribute("UnlockedMasterSiteLevelIds")]
		public global::System.Collections.Generic.List<int> UnlockedMasterSiteLevelIds { get; set; }

		[global::MessagePack.KeyAttribute("ShouldCheckMysekaiColorfulPassExpired")]
		public bool ShouldCheckMysekaiColorfulPassExpired { get; set; }

		

		

		[global::MessagePack.KeyAttribute("IsFinishedCallCharacterTutorialInPhotoMode")]
		public bool IsFinishedCallCharacterTutorialInPhotoMode { get; set; }

		

		

		

		

		[global::MessagePack.KeyAttribute("HasCheckedBirthdayPartyCraftList")]
		public global::System.Collections.Generic.List<int> HasCheckedBirthdayPartyCraftList { get; set; }

		[global::MessagePack.KeyAttribute("HasCheckedMysekaiBlueprintTermCraftList")]
		public global::System.Collections.Generic.List<int> HasCheckedMysekaiBlueprintTermCraftList { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.Collections.Generic.Dictionary<long, long> JustReportedUserIdTimesDictionary
		{
			get
			{
				global::System.Collections.Generic.Dictionary<long, long> dictionary = justReportedUserIdTimesDictionary;
				if (dictionary == null)
				{
					dictionary = new global::System.Collections.Generic.Dictionary<long, long>();
				}
				return dictionary;
			}
			set
			{
				justReportedUserIdTimesDictionary = value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool VirtualLiveActionButton
		{
			get
			{
				bool? flag = virtualLiveActionButton;
				return ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) | !flag.HasValue;
			}
			set
			{
				bool? flag = null;
				virtualLiveActionButton = value;
			}
		}

		public ApplicationLocalSettings()
		{
			StampOrder = 0;
			VirtualStampViewPage = 0;
			VirtualStampSortMode = 0;
			VirtualStampOrder = 0;
			StampViewPage = 0;
			StampSortMode = 0;
			IsDoneVirtualFilterTutorial = false;
			BoostConsumeCount = 3;
			StampLastFilterState = 1;
			VirtualItemLastFilterState = 1;
			CardListSortFilterConfig = CreateCardSortFilterSettingData();
			DeckEditCardSortFilterConfig = CreateCardSortFilterSettingData();
			SupportDeckEditCardSortFilterConfig = SetupSupportDeckEditSortFilterSettingData();
			CardPracticeSortFilterConfig = CreateCardSortFilterSettingData();
			CardPracticeSortFilterConfig.SortKey = CardList.SortKey.Level;
			CardSkillPracticeSortFilterConfig = CreateCardSortFilterSettingData();
			CardSkillPracticeSortFilterConfig.SortKey = CardList.SortKey.SkillLevel;
			CardSpecialTrainingSortFilterConfig = CreateCardSortFilterSettingData();
			CardSpecialTrainingSortFilterConfig.SortKey = CardList.SortKey.Get;
			CardMasterLessonSortFilterConfig = CreateCardSortFilterSettingData();
			CardMasterLessonSortFilterConfig.SortKey = CardList.SortKey.MasterRank;
			CardWaitingRoomSortFilterConfig = CreateCardSortFilterSettingData();
			
			
			MusicSelectLastFreeLiveSettingConfig = SetupMusicSelectLastSettingData();
			DefaultMusicVer = 0;
			LiveVolume = SetupLiveVolume();
			SystemVolume = SetupSystemVolume();
			IsAdditionalVoice = false;
			HideStoryFavoriteComment = false;
			IsAutoScenario = false;
			IsColorfulPassExpired = false;
			ShouldCheckMysekaiColorfulPassExpired = false;
			ScreenFixed = false;
			BatteryAlert = true;
			NotifyLiveBonusMax = true;
			NotifyAtMidnight = false;
			IsOriginalMember = false;
			ShowNoteSpeedDialog = true;
			LastShowDialogPreliminaryTournamentId = 0;
			FreeLiveMusicSelectSortFilterConfig = SetupMusicSelectSortFilterSettingData();
			MultiLiveMusicSelectSortFilterConfig = SetupMusicSelectSortFilterSettingData();
			ChallengeLiveMusicSelectSortFilterConfig = SetupMusicSelectSortFilterSettingData();
			
			MyListSelectSortFilterConfig = SetupMusicSelectSortFilterSettingData();
			HasCheckedArchiveEventStoryList = new global::System.Collections.Generic.List<int>();
			HasCheckedCanEntryOfflineEventList = new global::System.Collections.Generic.List<int>();
			
			UnCheckedFilterMVTypes = global::System.Array.Empty<MusicSelectMVFilterType>();
			PriorityUsePaidJewelGachaIds = new global::System.Collections.Generic.HashSet<int>();
			RecollectionGachaSelectedCardIds = new global::System.Collections.Generic.Dictionary<int, int>();
			if (GachaBonusSelectedItemIds == null)
			{
				GachaBonusSelectedItemIds = new global::System.Collections.Generic.Dictionary<int, int>();
			}
			LastNoticePreTimeLimitExchangeTicket = new global::System.Collections.Generic.Dictionary<int, long>();
			MVCacheSettingDataConfig = null;
			RemoveAssetVersion = null;
			
			CharacterArchivesGachaPlayMode = 0;
			CharacterArchivesOneWordPlayMode = 0;
			justReportedUserIdTimesDictionary = new global::System.Collections.Generic.Dictionary<long, long>();
			LastSelectedMVDeckIndex = -1;
			
			LastAreaTimeType = 0;
			LastSelectedLiveBoostDialogTabIndex = 0;
			
			
			
			
			
			
			UnlockedMasterSiteLevelIds = new global::System.Collections.Generic.List<int>();
			
			IsFinishedCallCharacterTutorialInPhotoMode = false;
			
			
			HasCheckedBirthdayPartyCraftList = new global::System.Collections.Generic.List<int>();
			HasCheckedMysekaiBlueprintTermCraftList = new global::System.Collections.Generic.List<int>();
			IsMysekaiVoice = false;
		}

		private void SetDefaultValueIfNeeded()
		{
			if (CardListSortFilterConfig == null)
			{
				CardListSortFilterConfig = CreateCardSortFilterSettingData();
			}
			if (DeckEditCardSortFilterConfig == null)
			{
				DeckEditCardSortFilterConfig = CreateCardSortFilterSettingData();
			}
			if (SupportDeckEditCardSortFilterConfig == null)
			{
				SupportDeckEditCardSortFilterConfig = SetupSupportDeckEditSortFilterSettingData();
			}
			if (CardPracticeSortFilterConfig == null)
			{
				CardPracticeSortFilterConfig = CreateCardSortFilterSettingData();
				CardPracticeSortFilterConfig.SortKey = CardList.SortKey.Level;
			}
			if (CardSkillPracticeSortFilterConfig == null)
			{
				CardSkillPracticeSortFilterConfig = CreateCardSortFilterSettingData();
				CardSkillPracticeSortFilterConfig.SortKey = CardList.SortKey.SkillLevel;
			}
			if (CardSpecialTrainingSortFilterConfig == null)
			{
				CardSpecialTrainingSortFilterConfig = CreateCardSortFilterSettingData();
				CardSpecialTrainingSortFilterConfig.SortKey = CardList.SortKey.Get;
			}
			if (CardMasterLessonSortFilterConfig == null)
			{
				CardMasterLessonSortFilterConfig = CreateCardSortFilterSettingData();
				CardMasterLessonSortFilterConfig.SortKey = CardList.SortKey.MasterRank;
			}
			if (CardWaitingRoomSortFilterConfig == null)
			{
				CardWaitingRoomSortFilterConfig = CreateCardSortFilterSettingData();
			}
			
			
			if (MusicSelectLastFreeLiveSettingConfig == null)
			{
				MusicSelectLastFreeLiveSettingConfig = SetupMusicSelectLastSettingData();
			}
			if (LiveVolume == null)
			{
				LiveVolume = SetupLiveVolume();
			}
			if (SystemVolume == null)
			{
				SystemVolume = SetupSystemVolume();
			}
			if (FreeLiveMusicSelectSortFilterConfig == null)
			{
				FreeLiveMusicSelectSortFilterConfig = SetupMusicSelectSortFilterSettingData();
			}
			if (MultiLiveMusicSelectSortFilterConfig == null)
			{
				MultiLiveMusicSelectSortFilterConfig = SetupMusicSelectSortFilterSettingData();
			}
			if (ChallengeLiveMusicSelectSortFilterConfig == null)
			{
				ChallengeLiveMusicSelectSortFilterConfig = SetupMusicSelectSortFilterSettingData();
			}
			
			if (MyListSelectSortFilterConfig == null)
			{
				MyListSelectSortFilterConfig = SetupMusicSelectSortFilterSettingData();
			}
			if (UnCheckedFilterMVTypes == null)
			{
				UnCheckedFilterMVTypes = global::System.Array.Empty<MusicSelectMVFilterType>();
			}
			if (HasCheckedArchiveEventStoryList == null)
			{
				HasCheckedArchiveEventStoryList = new global::System.Collections.Generic.List<int>();
			}
			if (HasCheckedCanEntryOfflineEventList == null)
			{
				HasCheckedCanEntryOfflineEventList = new global::System.Collections.Generic.List<int>();
			}
			if (PriorityUsePaidJewelGachaIds == null)
			{
				PriorityUsePaidJewelGachaIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (RecollectionGachaSelectedCardIds == null)
			{
				RecollectionGachaSelectedCardIds = new global::System.Collections.Generic.Dictionary<int, int>();
			}
			if (GachaBonusSelectedItemIds == null)
			{
				GachaBonusSelectedItemIds = new global::System.Collections.Generic.Dictionary<int, int>();
			}
			if (LastNoticePreTimeLimitExchangeTicket == null)
			{
				LastNoticePreTimeLimitExchangeTicket = new global::System.Collections.Generic.Dictionary<int, long>();
			}
			
			if (JustReportedUserIdTimesDictionary == null)
			{
				justReportedUserIdTimesDictionary = new global::System.Collections.Generic.Dictionary<long, long>();
			}
			
			
			
			
			
			
			
			
			
			if (UnlockedMasterSiteLevelIds == null)
			{
				UnlockedMasterSiteLevelIds = new global::System.Collections.Generic.List<int>();
			}
			if (StampMissionPanelCheckStatusDictionary == null)
			{
				StampMissionPanelCheckStatusDictionary = new global::System.Collections.Generic.Dictionary<int, bool>();
			}
			
			
			
			if (HasCheckedBirthdayPartyCraftList == null)
			{
				HasCheckedBirthdayPartyCraftList = new global::System.Collections.Generic.List<int>();
			}
			if (HasCheckedMysekaiBlueprintTermCraftList == null)
			{
				HasCheckedMysekaiBlueprintTermCraftList = new global::System.Collections.Generic.List<int>();
			}
		}

		public static ApplicationLocalSettings LoadFromStorage()
		{
			ApplicationLocalSettings applicationLocalSettings = cache;
			if (applicationLocalSettings == null)
			{
				ApplicationLocalSettings applicationLocalSettings2 = PersistentDataUtility.Load<ApplicationLocalSettings>();
				if (applicationLocalSettings2 == null)
				{
					applicationLocalSettings2 = new ApplicationLocalSettings();
				}
				applicationLocalSettings2.SetDefaultValueIfNeeded();
				cache = applicationLocalSettings2;
				applicationLocalSettings = cache;
			}
			return applicationLocalSettings;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		public static void DeleteSettingsInherit()
		{
			ApplicationLocalSettings applicationLocalSettings = LoadFromStorage();
			applicationLocalSettings.RecollectionGachaSelectedCardIds = null;
			applicationLocalSettings.GachaBonusSelectedItemIds = null;
			SaveToStorage(applicationLocalSettings);
		}

		public static void DeleteSettings()
		{
			DeleteCache();
			SaveToStorage(null);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(ApplicationLocalSettings data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}

		private SortFilterSettingData CreateCardSortFilterSettingData()
		{
			SortFilterSettingData sortFilterSettingData = new SortFilterSettingData();
			sortFilterSettingData.FilterUnit = CardList.FilterUnit.All;
			sortFilterSettingData.FilterAttribute = CardList.FilterAttribute.All;
			sortFilterSettingData.FilterEpisode = CardList.FilterEpisode.All;
			sortFilterSettingData.FilterAnotherCutIn = CardList.FilterAnotherCutIn.All;
			sortFilterSettingData.UnCheckedFilterRarityTypes = global::System.Array.Empty<CardRarityFilterType>();
			sortFilterSettingData.unCheckedFilterSkillTypes = global::System.Array.Empty<SkillFilterType>();
			sortFilterSettingData.FilterCostumeTypes = EnumUtility.GetValues<CardList.FilterCostumeType>();
			sortFilterSettingData.SortKey = CardList.SortKey.Get;
			sortFilterSettingData.UnCheckedCharacterIds = global::System.Array.Empty<int>();
			return sortFilterSettingData;
		}

		private SortFilterSettingData SetupSupportDeckEditSortFilterSettingData()
		{
			SortFilterSettingData sortFilterSettingData = new SortFilterSettingData();
			sortFilterSettingData.FilterUnit = CardList.FilterUnit.All;
			sortFilterSettingData.FilterAttribute = CardList.FilterAttribute.All;
			sortFilterSettingData.FilterEpisode = CardList.FilterEpisode.All;
			sortFilterSettingData.FilterAnotherCutIn = CardList.FilterAnotherCutIn.All;
			sortFilterSettingData.UnCheckedFilterRarityTypes = global::System.Array.Empty<CardRarityFilterType>();
			sortFilterSettingData.unCheckedFilterSkillTypes = global::System.Array.Empty<SkillFilterType>();
			sortFilterSettingData.SortKey = CardList.SortKey.EventSupportBonus;
			sortFilterSettingData.SortOrderByAsc = false;
			sortFilterSettingData.UnCheckedCharacterIds = global::System.Array.Empty<int>();
			return sortFilterSettingData;
		}

		

		

		public MusicSelectSortFilterSettingData SetupMusicSelectSortFilterSettingData()
		{
			MusicSelectSortFilterSettingData musicSelectSortFilterSettingData = new MusicSelectSortFilterSettingData();
			musicSelectSortFilterSettingData.ClearFilterType = MusicSelectClearFilterType.None;
			musicSelectSortFilterSettingData.MusicFilterType = MusicSelectMusicFilterType.None;
			musicSelectSortFilterSettingData.UnCheckedFilterMVTypes = global::System.Array.Empty<MusicSelectMVFilterType>();
			musicSelectSortFilterSettingData.SortType = MusicSelectSortType.Default;
			return musicSelectSortFilterSettingData;
		}

		public MusicSelectLastSettingData SetupMusicSelectLastSettingData()
		{
			MusicSelectLastSettingData musicSelectLastSettingData = new MusicSelectLastSettingData();
			musicSelectLastSettingData.MusicId = 1;
			musicSelectLastSettingData.DifficultyType = MusicDifficulty.easy;
			musicSelectLastSettingData.CategoryTabType = CategoryTabType.ALL;
			musicSelectLastSettingData.MusicSelectViewMode = MusicListViewMode.Grid;
			return musicSelectLastSettingData;
		}

		

		public MVCacheSettingData SetupMVCacheSettingData()
		{
			MVCacheSettingData mVCacheSettingData = new MVCacheSettingData();
			mVCacheSettingData.MVCacheSettingToggleIndexBy3D = 4;
			mVCacheSettingData.MVCacheSettingToggleIndexBy2D = 4;
			mVCacheSettingData.MVCacheSettingToggleIndexByOriginal = 4;
			mVCacheSettingData.Cache3DMVIds = new global::System.Collections.Generic.List<int>();
			mVCacheSettingData.Cache2DMVIds = new global::System.Collections.Generic.List<int>();
			mVCacheSettingData.Cache2DMVEntries = new global::System.Collections.Generic.List<global::Sekai.MVCacheEntry>();
			mVCacheSettingData.CacheOriginalMVIds = new global::System.Collections.Generic.List<int>();
			return mVCacheSettingData;
		}

		public VolumeSettingData SetupLiveVolume()
		{
			VolumeSettingData volumeSettingData = new VolumeSettingData();
			volumeSettingData.Bgm = 1f;
			volumeSettingData.Se = 1f;
			volumeSettingData.Voice = 1f;
			return volumeSettingData;
		}

		public VolumeSettingData SetupSystemVolume()
		{
			VolumeSettingData volumeSettingData = new VolumeSettingData();
			volumeSettingData.Bgm = 1f;
			volumeSettingData.Se = 1f;
			volumeSettingData.Voice = 1f;
			return volumeSettingData;
		}

		public bool IsPriorityPaidJewelGacha(int gachaId)
		{
			return PriorityUsePaidJewelGachaIds?.Contains(gachaId) ?? false;
		}

		public void SetPriorityPaidJewelGacha(int gachaId, bool enabled)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = PriorityUsePaidJewelGachaIds;
			if (hashSet == null)
			{
				PriorityUsePaidJewelGachaIds = new global::System.Collections.Generic.HashSet<int>();
				hashSet = PriorityUsePaidJewelGachaIds;
			}
			bool flag = hashSet.Contains(gachaId);
			global::System.Collections.Generic.HashSet<int> hashSet2 = PriorityUsePaidJewelGachaIds;
			if (flag && !enabled)
			{
				hashSet2.Remove(gachaId);
			}
			else if (!hashSet2.Contains(gachaId) && enabled)
			{
				PriorityUsePaidJewelGachaIds.Add(gachaId);
			}
		}

		public int GetRecollectionGachaSelectedCardId(int gachaId)
		{
			return RecollectionGachaSelectedCardIds.GetValueOrDefault(gachaId, -1);
		}

		public void SetRecollectionGachaSelectedCardId(int gachaId, int cardId)
		{
			RecollectionGachaSelectedCardIds[gachaId] = cardId;
		}

		public int GetGachaBonusSelectedItemId(int gachaId)
		{
			return GachaBonusSelectedItemIds.GetValueOrDefault(gachaId, 0);
		}

		public void SetGachaBonusSelectedItemId(int gachaId, int itemId)
		{
			GachaBonusSelectedItemIds[gachaId] = itemId;
		}
	}
}
