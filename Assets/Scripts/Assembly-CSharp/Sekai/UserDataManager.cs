using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;

using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.Extensions;

using Sekai.Mysekai;

using Sekai.Service;
using Sekai.StoryFavorite;
using UnityEngine;

namespace Sekai
{
	public class UserDataManager : global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>
	{
		public static bool LoginBonusStatus;

		private readonly UserInformationModel information = new UserInformationModel();

		public RefreshableType[] refreshableTypes;

		private UserAreaList areaList;

		private UserCardList cardList;

		private UserBondList bondList;

		private UserDeckList deckList;

		private UserMusicList musicList;

		private global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>> _userMusicVocals;

		private global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>>> _userMusicResults;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop> shopMap;

		private UserPracticeTicketList practiceTicketList;

		private UserSkillPracticeTicketList skillPracticeTicketList;

		private global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.UserGacha> gachaMap;

		private global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint> gachaBonusPoint;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacterMissionV2> characterMissionMap;

		private UserNormalMissionList normalMissionList;

		private UserBeginnerMissionList beginnerMissionList;

		private UserBeginnerMissionV2List beginnerMissionV2List;

		private UserMaterial[] materialList;

		private global::Sekai.ApiData.UserVirtualItem[] virtualItemList;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.UserUnit> unitMap;

		private global::System.Collections.Generic.List<global::Sekai.UserPresentData> presents;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> unitEspisodeStatusMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> specialEspisodeStatus;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> characterProfileEpisodeStatusMap;

		private UserTopic[] unreadTopics;

		private UserHomeBanner[] homeBanners;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserMaterialExchange> materialExchangeMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilExchange> gachaCeilExchangeMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilItem> gachaCeilItemMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilExchangeSubstituteCost> gachaCeilExchangeSubstituteCostMap;

		private UserBoostItem[] boostItemList;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStamp> stampMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStampFavoriteTabs> _stampFavoriteTabsMap;

		private global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> stampFavoriteMap;

		private UserCharacterCostume3D[] characterCostume3DList;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DStatus> costume3DStatusMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DShopItem> costume3DShopItemMap;

		private UserCostume3DShopItem[] costume3DShopItemList;

		public UserCharacter[] characters;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter> characterMap;

		private global::System.Collections.Generic.Dictionary<global::System.Tuple<int, string>, global::Sekai.UserCharacterMissionV2> userCharacterMissionMap;

		private global::System.Collections.Generic.Dictionary<global::System.Tuple<int, int>, global::Sekai.UserCharacterMissionV2Status> userCharacterMissionStatusMap;

		private global::System.Collections.Generic.Dictionary<global::System.Tuple<string, int>, global::Sekai.UserMissionStatus> userMissionStatuses;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.UserNormalMission> normalMissionMap;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.UserBeginnerMission> beginnerMissionMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBeginnerMissionV2> beginnerMissionV2Map;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserLiveMission> liveMissionMap;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.UserHonorMission> honorMissionMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventMission> eventMissionMap;

		private global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> areaItemEffectList;

		private global::System.Collections.Generic.Dictionary<int, string> characterResourceConvertTable;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard> cardMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBonds> bondMap;

		

		public UserFixCostume[] userFixCostumes;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> userHonors;

		public global::System.Collections.Generic.List<global::Sekai.UserProfileHonor> userProfileHonors;

		private UserProfile profile;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLivePlayStatus> userChallengeLivePlayStatusMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloDeck> userChallengeLiveSoloDeckMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloResult> userChallengeLiveSoloResultMap;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> userChallengeLiveSoloStageMap;

		public UserChallengeLiveSoloStage[] userChallengeLiveSoloStages;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>> userChallengeLiveSoloHighScoreRewardsMap;

		public UserChallengeLivePlayDay userChallengeLivePlayDay;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>> userCharacterLiveUsageCountsMap;

		private UserNews[] news;

		private global::System.Collections.Generic.Dictionary<string, object> temporaryCacheMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualShop> virtualShopMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveScheduleStatus> virtualLiveScheduleStatusMap;

		public global::System.Collections.Generic.List<global::Sekai.UserVirtualLiveBeginnerScheduleStatus> virtualLiveBeginnerScheduleStatuses;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveVirtualLiveStatus> archiveVirtualLiveStatusMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveReward> virtualLiveRewardMap;

		public UserAvatar avatar;

		public UserAvatarCostume[] avatarCostumes;

		public UserAvatarAccessory[] avatarAccessories;

		public UserAvatarSkinColor[] avatarSkinColors;

		public UserAvatarCoordinate[] avatarCoordinates;

		public UserAvatarMotion[] avatarMotions;

		public UserAvatarMotionFavorite[] avatarMotionFavorites;

		public UserPenlight[] penlights;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserReleaseCondition> userReleaseConditionMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserReleaseCondition>();

		public UserReleaseCondition[] newReleaseConditions;

		public global::System.Collections.Generic.Dictionary<global::Sekai.OneTimeBehaviorType, global::Sekai.UserOneTimeBehavior> userOneTimeBehaviorMap;

		private UserMultiIngameCutins userMultiIngameCutins;

		public UserLoginBonus[] userLoginBonuses;

		public UserGachaTicket[] userGachaTickets;

		private UserPlatformInherit userPlatformInheritIos;

		private UserPlatformInherit userPlatformInheritAndroid;

		private UserInherit userInherit;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEvent> userEventMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventItem> userEventItemMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventExchange> userEventExchangeMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventEpisodeStatus> userEventEpisodeStatusMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveEventEpisodeStatus> UserArchiveEventEpisodeStatuses;

		private UserEventBreakTime userEventBreakTime;

		private UserMultiLivePenalty multiLivePenalty;

		

		public global::System.Collections.Generic.List<global::Sekai.UserBillingRefund> UserBillingRefunds;

		public global::System.Collections.Generic.List<global::Sekai.UserFriend> userFriends = new global::System.Collections.Generic.List<global::Sekai.UserFriend>();

		public global::System.Collections.Generic.List<global::Sekai.UserBlockData> UserBlockList;

		public global::System.Collections.Generic.List<global::Sekai.UserGachaWish> userGachaWishes;

		public UserGiftGachaWish[] userGiftGachaWishes;

		public global::System.Collections.Generic.List<global::Sekai.UserCategorizedGachaWish> userCategorizedGachaWishes;

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserGachaSelectCharacter> userGachaSelectCharacters;

		

		

		

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfile> userCustomProfiles;

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCard> userCustomProfileCards;

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> userCustomProfileResources;

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResourceUsages> userCustomProfileResourceUsages;

		public global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket> StreamingLiveTickets;

		public global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet> VirtualLivePamphlets;

		public global::System.Collections.Generic.List<global::Sekai.UserUsedStreamingLiveTickets> UsedStreamingLiveTickets;

		public UserCustomProfileGacha[] UserCustomProfileGachas;

		private global::System.Collections.Generic.List<global::Sekai.UserBoostGranted> userBoostGranteds;

		private global::System.Collections.Generic.List<global::Sekai.UserBoostReceivables> userBoostReceivables;

		private UserBoostReceived userBoostReceived;

		private global::System.Collections.Generic.List<global::Sekai.UserPanelMissionCampaign> userPanelMissionCampaigns = new global::System.Collections.Generic.List<global::Sekai.UserPanelMissionCampaign>();

		private UserPanelMissionSheet[] userPanelMissionSheets;

		private UserPanelMission[] userPanelMissions;

		private UserPanelMissionAchievedElement[] userPanelMissionAchievedElements;

		private UserColorfulPass colorfulPass;

		private UserAutoLive autoLive;

		private global::System.Collections.Generic.List<global::Sekai.UserMusicAchievement> userMusicAchievements;

		private ViewableAppeal viewableAppeal;

		private UserUnprocessedOrder[] unprocessedOrders;

		private UserFriendInvitationCampaign[] userFriendInvitationCampaign;

		private global::Sekai.ApiData.UserSerialCodeItem[] _userSerialCodeItems;

		public UserFriendInvitationCampaignMissionRewardCounts[] userFriendInvitationCampaignMissionRewardCounts;

		public global::Sekai.ApiData.UserWorldBloom[] userWorldBlooms;

		public global::Sekai.ApiData.UserWorldBloomSupportDeck[] userWorldBloomSupportDecks;

		

		private UserActionSet[] userActionSets;

		public UserPaidVirtualLive userPaidVirtualLives;

		public UserPaidVirtualLiveShopItem userPaidVirtualLiveShopItems;

		public UserPaidVirtualLiveStatus[] userPaidVirtualLiveStatuses;

		public UserStoryMission userStoryMission;

		public UserBookmarkedStory[] userBookmarkedStories;

		public UserEventArchiveCompleteReadReward[] userEventArchiveCompleteReadRewards;

		public UserBeginnerMissionBehavior userBeginnerMissionBehavior;

		public global::System.Collections.Generic.List<global::Sekai.UserAdReward> userAdRewards;

		private global::System.Collections.Generic.List<global::Sekai.UserPlatforms> _userPlatforms;

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> _userVirtualLiveTransitionItems;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward> _userVirtualLiveTotalCheerPointRewardMap;

		public long lastLoginAt;

		private int currentBoost;

		private int currentVirtualCoin;

		private int currentFreeJewel;

		private int currentPaidJewel;

		private int liveBeforeBoost;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> userBondsHonors;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonorWord> userBondsHonorWords;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserHonorBackground> userHonorBackgrounds;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserHonorWord> userHonorWords;

		public global::Sekai.StoryFavorite.UserStoryFavorite[] userStoryFavorites;

		private global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> _allCustomMusicScoreBookmarksCache;

		private global::Sekai.ApiData.UserRateChoiceGachaWish[] _userRateChoiceGachaWishes;

		private global::Sekai.ApiData.UserPlayerFrame[] _userPlayerFrames;

		public bool IsForceAllReloadOnlyMysekai = true;

		public string RankLiveJwtSecretKey { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.UserInvitation> UserInvitations { get; private set; }

		public UserConfig UserConfig { get; private set; }

		public UserPreliminaryTournamentLiveResult[] userPreliminaryTournamentLiveResults { get; set; }

		public UserRankMatchSeason[] userRankMatchSeason { get; set; }

		

		public UserMusicMyList[] UserMusicMyList { get; private set; }

		public UserGachaFreeResource[] UserGachaFreeResources { get; private set; }

		public UserOfflineEvent[] UserOfflineEvents { get; private set; }

		public UserColorfulPassV2 userColorfulPassV2 { get; private set; }

		public global::Sekai.ApiData.UserLiveCharacterArchiveVoice UserLiveCharacterArchiveVoice { get; private set; }

		public global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus[] userMysekaiFixtureGameCharacterPerformanceBonuses { get; private set; }

		public global::Sekai.ApiData.UserMysekaiCharacterTalk[] userMysekaiCharacterTalks { get; private set; }

		public global::Sekai.ApiData.UserBirthdayParty[] userBirthdayParties { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> userCustomMusicScorePublisheds { get; private set; }

		public global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse userCustomMusicScoreBookmarks { get; private set; }

		public int CurrentBoost
		{
			get
			{
				return currentBoost;
			}
			set
			{
				currentBoost = value;
				global::CP.SystemUtility.SafeCallback(this.OnUpdateUserInformation, information);
			}
		}

		public int CurrentVirtualCoin
		{
			get
			{
				return currentVirtualCoin;
			}
			set
			{
				currentVirtualCoin = value;
				global::CP.SystemUtility.SafeCallback(this.OnUpdateUserInformation, information);
			}
		}

		public int CurrentTotalJewel
		{
			get
			{
				int num = currentFreeJewel;
				return currentPaidJewel + num;
			}
		}

		public int CurrentPaidJewel => currentPaidJewel;

		public int LiveBeforeBoost
		{
			get
			{
				return liveBeforeBoost;
			}
			set
			{
				int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.currentBoost;
				liveBeforeBoost = ((value >= 0) ? ((num >= value) ? value : num) : 0);
			}
		}

		public FreeLiveBootData FreeLiveBootData { get; set; }

		

		

		

		

		

		

		public ChallengeLiveBootData ChallengeLiveBootData { get; set; }

		

		

		

		

		

		public MusicVideoLiveBootData MusicVideoLiveBootData { get; set; }

		// SekaiMV: the game's MV screens are back; these two are what they keep about the MV being watched (no server reads them).
		public MusicVideoWatchedData MusicVideoWatchedData { get; set; }

		public void SetMusicVideoWatchedDataFromMemorial(object data)
		{
		}

		

		

		

		public UserInformationModel Information => information;

		public UserTutorial Tutorial { get; set; }

		public UserAreaList AreaList
		{
			get
			{
				return areaList;
			}
			set
			{
				areaList = value;
			}
		}

		public UserCardList CardList
		{
			get
			{
				return cardList;
			}
			set
			{
				cardList = value;
			}
		}

		public UserBondList BondList
		{
			get
			{
				return bondList;
			}
			set
			{
				bondList = value;
			}
		}

		public UserDeckList DeckList
		{
			get
			{
				return deckList;
			}
			set
			{
				deckList = value;
			}
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop> ShopMap => shopMap;

		public UserMusicList MusicList
		{
			get
			{
				return musicList;
			}
			set
			{
				musicList = value;
			}
		}

		public UserCostume3DShopItem[] Costume3DShopItemList
		{
			get
			{
				return costume3DShopItemList;
			}
			set
			{
				costume3DShopItemList = value;
			}
		}

		public UserNormalMissionList NormalMissionList
		{
			get
			{
				return normalMissionList;
			}
			set
			{
				normalMissionList = value;
			}
		}

		public UserBeginnerMissionList BeginnerMissionList
		{
			get
			{
				return beginnerMissionList;
			}
			set
			{
				beginnerMissionList = value;
			}
		}

		public UserBeginnerMissionV2List BeginnerMissionV2List
		{
			get
			{
				return beginnerMissionV2List;
			}
			set
			{
				beginnerMissionV2List = value;
			}
		}

		public UserTopic[] UnreadTopics => unreadTopics;

		public int PresentCount => presents?.Count ?? 0;

		public global::System.Collections.Generic.List<global::Sekai.UserPresentData> PresentList => presents;

		public UserHomeBanner[] HomeBanners => homeBanners;

		public UserPracticeTicketList PracticeTicketList
		{
			get
			{
				return practiceTicketList;
			}
			set
			{
				practiceTicketList = value;
			}
		}

		public UserSkillPracticeTicketList SkillPracticeTicketList
		{
			get
			{
				return skillPracticeTicketList;
			}
			set
			{
				skillPracticeTicketList = value;
			}
		}

		public UserMaterial[] MaterialList
		{
			get
			{
				return materialList;
			}
			set
			{
				materialList = value;
			}
		}

		public global::Sekai.ApiData.UserVirtualItem[] VirtualItemList
		{
			get
			{
				return virtualItemList;
			}
			set
			{
				virtualItemList = value;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> AreaItemEffectList
		{
			get
			{
				return areaItemEffectList;
			}
			set
			{
				areaItemEffectList = value;
			}
		}

		public UserBoostItem[] BoostItemList
		{
			get
			{
				return boostItemList;
			}
			set
			{
				boostItemList = value;
			}
		}

		public UserNews[] News
		{
			get
			{
				return news;
			}
			set
			{
				news = value;
			}
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter> CharacterMap => characterMap;

		public UserProfile Profile => profile;

		public UserInherit UserInheritIdPass => userInherit;

		public UserPlatformInherit UserInheritAndroid => userPlatformInheritAndroid;

		public UserPlatformInherit UserInheritIOS => userPlatformInheritIos;

		public bool IsMultiLivePenalty
		{
			get
			{
				UserMultiLivePenalty userMultiLivePenalty = multiLivePenalty;
				if (userMultiLivePenalty != null)
				{
					return userMultiLivePenalty.penaltyEndAt >= TimeUtility.GetCurrentTimestamp();
				}
				return false;
			}
		}

		public long MultiLivePenaltyEndAt => multiLivePenalty?.penaltyEndAt ?? 0L;

		public UserColorfulPass ColorfulPass => colorfulPass;

		public UserColorfulPassV2 UserColorfulPassV2 => userColorfulPassV2;

		public UserUnprocessedOrder[] UnprocessedOrders => unprocessedOrders;

		

		public int[] ObtainedBondsRewardIds { get; set; }

		

		public global::Sekai.ApiData.UserMysekaiMaterialPossession UserMysekaiMaterialPossession { get; private set; }

		public global::Sekai.ApiData.UserMysekaiMaterial[] UserMysekaiMaterials { get; private set; }

		public global::Sekai.ApiData.UserMysekaiTreasureBox[] UserMysekaiTreasureBoxes { get; private set; }

		public global::Sekai.ApiData.UserMysekaiBlueprint[] UserMysekaiBlueprints { get; private set; }

		public global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount[] UserMysekaiBlueprintLendCraftCounts { get; private set; }

		public global::Sekai.ApiData.UserMysekaiItem[] UserMysekaiItems { get; private set; }

		public global::Sekai.ApiData.UserMysekaiTool[] UserMysekaiTools { get; private set; }

		public global::Sekai.ApiData.UserMysekaiFixture[] UserMysekaiFixtures { get; private set; }

		public global::Sekai.ApiData.UserMysekaiCanvas[] UserMysekaiCanvases { get; private set; }

		public global::Sekai.ApiData.UserMysekaiHarvestMap[] UserMysekaiHarvestMaps { get; private set; }

		public global::Sekai.ApiData.UserMysekaiGamedata UserMysekaiGamedata { get; private set; }

		public global::Sekai.ApiData.UserMysekaiStamina UserMysekaiStamina { get; private set; }

		public global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] UserMysekaiSiteHousingLayouts { get; private set; }

		public global::Sekai.ApiData.UserMysekaiGate[] UserMysekaiGates { get; private set; }

		public global::Sekai.ApiData.UserMysekaiGateSkin UserMysekaiGateSkin { get; private set; }

		public global::Sekai.ApiData.UserMysekaiGateCharacter[] UserMysekaiGateCharacters { get; private set; }

		public global::Sekai.ApiData.UserMysekaiGateCommonInfo UserMysekaiGateCommonInfo { get; private set; }

		public global::Sekai.ApiData.UserMysekaiMusicRecord[] UserMysekaiMusicRecords { get; private set; }

		public global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[] UserMysekaiMusicPlayFixtureSettings { get; private set; }

		public global::Sekai.ApiData.UserMysekaiConvertSlot[] UserMysekaiConvertSlots { get; private set; }

		public global::Sekai.ApiData.UserMysekaiConvertItemHistory[] UserMysekaiConvertItemHistories { get; private set; }

		public global::Sekai.ApiData.UserMysekaiPhenomena[] UserMysekaiPhenomenas { get; private set; }

		

		public int TodayMysekaiPhenomenaId { get; private set; }

		public int CurrentPhenomenaIndex { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> MysekaiPhenomenaSchedules { get; private set; } = new global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule>();

		public global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot[] UserMysekaiSiteHousingPresetSlots { get; private set; }

		public global::Sekai.ApiData.UserMysekaiPhotoDecoration[] UserMysekaiPhotoDecorations { get; private set; }

		public global::Sekai.ApiData.UserMysekaiPhoto[] UserMysekaiPhotos { get; private set; }

		public global::Sekai.ApiData.UserMysekaiNormalMissionSheet UserMysekaiNormalMissionSheet { get; private set; }

		public global::Sekai.ApiData.UserMysekaiNormalMission[] UserMysekaiNormalMissions { get; private set; }

		public global::Sekai.ApiData.UserMysekaiNormalMission[] BeforeUserMysekaiNormalMissions { get; private set; }

		public global::Sekai.ApiData.UserMysekaiColorfulPass UserMysekaiColorfulPass { get; private set; }

		public global::Sekai.ApiData.UserMysekaiVisitSetting UserMysekaiVisitSetting { get; private set; }

		public global::Sekai.ApiData.UserMysekaiBlueprintShopItem[] UserMysekaiBlueprintShopItems { get; private set; }

		public global::Sekai.ApiData.UserMysekaiShop[] UserMysekaiShops { get; private set; }

		public global::Sekai.ApiData.UserMysekaiReleaseElement[] UserMysekaiReleaseElements { get; private set; }

		public global::Sekai.ApiData.UserMysekaiHousingCompetition[] UserMysekaiHousingCompetitions { get; private set; }

		public bool MysekaiOwnerIdWhenEnabled { get; private set; }

		public global::Sekai.ApiData.UserMysekaiSystemFixtureAction[] UserMysekaiSystemFixtureActions { get; private set; }

		public long CurrentJoinSceneTimeStamp { get; private set; }

		public event global::System.Action<global::Sekai.UserInformationModel> OnUpdateUserInformation;

		public event global::System.Action OnUpdateUserCard;

		public event global::System.Action OnUpdateUserMusic;

		public event global::System.Action OnUpdateUserInvitation;

		public event global::System.Action OnUpdateFriend;

		public event global::System.Action<global::Sekai.UserGachaCeilItem[]> OnUpdateGachaCeilItem;

		public event global::System.Action<global::Sekai.UserEventItem[]> OnUpdateEventItem;

		public event global::System.Action OnUpdateMysekaiMission;

		public override void OnInitialize()
		{
			ResetUpdateHandler();
			CreateCharacterResourceTable();
			
			temporaryCacheMap = new global::System.Collections.Generic.Dictionary<string, object>();
			UserMysekaiGamedata = null;
			
		}

		public void ResetParameter()
		{
			OnInitialize();
			userChallengeLivePlayDay = null;
		}

		public void AddTemporaryCache(string key, object cache)
		{
			temporaryCacheMap[key] = cache;
		}

		public bool TryGetTemporaryCache<T>(string key, out T cacheObject)
		{
			cacheObject = default;
			if (temporaryCacheMap.TryGetValue(key, out var value))
			{
				if ((T)((value is T) ? value : null) != null)
				{
					T val;
					if (value != null)
					{
						val = (T)((value is T) ? value : null);
						if (val == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						val = default;
					}
					cacheObject = val;
					if (value != null && (T)((value is T) ? value : null) == null)
					{
						throw new global::System.InvalidCastException();
					}
					return true;
				}
				global::CP.LogUtility.LogError("指定した型情報が不正です．");
				return false;
			}
			return false;
		}

		public bool ContainsTemporaryCache(string key)
		{
			return temporaryCacheMap.ContainsKey(key);
		}

		public void RemoveTemporaryCache(string key)
		{
			if (ContainsTemporaryCache(key))
			{
				temporaryCacheMap.Remove(key);
			}
		}

		public void ClearAllTemporaryCache()
		{
			temporaryCacheMap.Clear();
		}

		public bool TryUseLocalJewel(int cost)
		{
			int num = currentFreeJewel;
			int num2 = currentPaidJewel;
			if (num2 + num >= cost)
			{
				if (num < cost)
				{
					currentFreeJewel = 0;
					currentPaidJewel = num - cost + num2;
				}
				else
				{
					currentFreeJewel = num - cost;
				}
				global::CP.SystemUtility.SafeCallback(this.OnUpdateUserInformation, information);
			}
			return num2 + num >= cost;
		}

		public bool HasPurchasedAnyColorfulPass()
		{
			return userColorfulPassV2?.HasColorfulPass ?? false;
		}

		private void CreateCharacterResourceTable()
		{
			characterResourceConvertTable = new global::System.Collections.Generic.Dictionary<int, string>();
			characterResourceConvertTable.Add(21, "21");
			characterResourceConvertTable.Add(22, "22");
			characterResourceConvertTable.Add(23, "23");
			characterResourceConvertTable.Add(24, "24");
			characterResourceConvertTable.Add(25, "25");
			characterResourceConvertTable.Add(26, "26");
			characterResourceConvertTable.Add(13, "13");
			characterResourceConvertTable.Add(14, "14");
			characterResourceConvertTable.Add(15, "15");
			characterResourceConvertTable.Add(16, "16");
			characterResourceConvertTable.Add(5, "5");
			characterResourceConvertTable.Add(6, "6");
			characterResourceConvertTable.Add(7, "7");
			characterResourceConvertTable.Add(8, "8");
			characterResourceConvertTable.Add(9, "9");
			characterResourceConvertTable.Add(10, "10");
			characterResourceConvertTable.Add(11, "11");
			characterResourceConvertTable.Add(12, "12");
			characterResourceConvertTable.Add(1, "1");
			characterResourceConvertTable.Add(2, "2");
			characterResourceConvertTable.Add(3, "3");
			characterResourceConvertTable.Add(4, "4");
			characterResourceConvertTable.Add(17, "17");
			characterResourceConvertTable.Add(18, "18");
			characterResourceConvertTable.Add(19, "19");
			characterResourceConvertTable.Add(20, "20");
		}

		public string GetCharacterResourceName(int characterId)
		{
			if (characterResourceConvertTable.ContainsKey(characterId))
			{
				return characterResourceConvertTable[characterId];
			}
			return string.Empty;
		}

		public UserMusicAchievement[] GetMusicAchievementsOf(int musicId)
		{
			return userMusicAchievements.FindAll((UserMusicAchievement x) => x.musicId == musicId).ToArray();
		}

		public ViewableAppeal GetAppeal()
		{
			return viewableAppeal;
		}

		public int[] GetAppealIds()
		{
			return viewableAppeal?.appealIds;
		}

		public UserCard GetCard(int cardId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard> dictionary = cardMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(cardId))
				{
					return null;
				}
				return cardMap[cardId];
			}
			return null;
		}

		public UserBonds GetBond(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBonds> dictionary = bondMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(id))
				{
					return null;
				}
				return bondMap[id];
			}
			return null;
		}

		public UserShop GetShop(int shopId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop> dictionary = shopMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(shopId))
				{
					return null;
				}
				return shopMap[shopId];
			}
			return null;
		}

		public bool IsPlatformLinked()
		{
			UserPlatformInherit userPlatformInherit = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userPlatformInheritAndroid;
			if (userPlatformInherit != null)
			{
				if (userPlatformInherit.userId != global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.information.userRegistration.userId)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public UserUnit GetUnit(UnitType unit)
		{
			return GetUnit(unit.ToString());
		}

		public UserUnit GetUnit(string unit)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.UserUnit> dictionary = unitMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(unit))
				{
					return null;
				}
				return unitMap[unit];
			}
			return null;
		}

		public UserEpisodeStatus GetUnitEpisodeStatus(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = unitEspisodeStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(episodeId))
				{
					return null;
				}
				return unitEspisodeStatusMap[episodeId];
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> GetUnitEpisodeStatusMap()
		{
			return unitEspisodeStatusMap;
		}

		public bool CheckUnreadUnitStory()
		{
			
			
		 return default; }

		public bool CheckUnreadArchiveEventStory()
		{
			
			
		 return default; }

		public UserEpisodeStatus GetSpecialEpisodeStatus(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = specialEspisodeStatus;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(episodeId))
				{
					return null;
				}
				return specialEspisodeStatus[episodeId];
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> GetSpecialEpisodeStatusMap()
		{
			return specialEspisodeStatus;
		}

		public UserEpisodeStatus GetCharacterProfileEpisodeStatus(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = characterProfileEpisodeStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(episodeId))
				{
					return null;
				}
				return characterProfileEpisodeStatusMap[episodeId];
			}
			return null;
		}

		public UserCharacterCostume3D GetCharacterCostume3D(int characterId, UnitType targetUnit)
		{
			return characterCostume3DList?.FirstOrDefault((UserCharacterCostume3D x) => x.characterId == characterId && x.UnitType == targetUnit);
		}

		public UserCostume3DShopItem GetCostume3DShopItem(int shopItemId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DShopItem> dictionary = costume3DShopItemMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(shopItemId))
				{
					return null;
				}
				return costume3DShopItemMap[shopItemId];
			}
			return null;
		}

		public UserCostume3DStatus GetCostume3DStatus(int costume3dId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DStatus> dictionary = costume3DStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(costume3dId))
				{
					return null;
				}
				return costume3DStatusMap[costume3dId];
			}
			return null;
		}

		public MasterTopic[] GetUnreadTopics()
		{
			if (unreadTopics != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterTopic> list = new global::System.Collections.Generic.List<global::Sekai.MasterTopic>();
				UserTopic[] array = unreadTopics;
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						UserTopic userTopic = array[(nint)num];
						list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterTopic(userTopic.topicId));
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return list.ToArray();
				}
				return list.ToArray();
			}
			return null;
		}

		public MasterTopic[] GetUnreadRuleSlideTopics()
		{
			return GetUnreadTopics()?.Where((MasterTopic x) => x.topicType.Equals("rule_slide")).ToArray();
		}

		public MasterTopic[] GetUnreadTopics(string topicType)
		{
			return GetUnreadTopics()?.Where((MasterTopic x) => x.topicType.Equals(topicType)).ToArray();
		}

		public MasterTopic[] GetUnreadVirtualLiveRewardTopics()
		{
			return GetUnreadTopics()?.Where((MasterTopic x) => x.topicType.Equals("virtual_live_reward")).ToArray();
		}

		public MasterTopic GetUnreadVirtualLiveTutorialTopic()
		{
			return GetUnreadTopics()?.FirstOrDefault((MasterTopic x) => x.topicType.Equals("virtual_live_tutorial"));
		}

		public void ExecuteTopicAPIOfAllUnreadVirtualLiveTutorial()
		{
			MasterTopic[] array = GetUnreadTopics();
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MasterTopic masterTopic = array[(nint)num];
				if (masterTopic.topicType.Equals("virtual_live_tutorial"))
				{
					UIUtility.ExecuteTopicAPI(masterTopic);
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public UserMaterialExchange GetMaterialExchange(int materialExchageId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserMaterialExchange> dictionary = materialExchangeMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(materialExchageId))
				{
					return null;
				}
				return materialExchangeMap[materialExchageId];
			}
			return null;
		}

		public UserGachaCeilExchange GetGachaCeilExchange(int gachaCeilExchangeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilExchange> dictionary = gachaCeilExchangeMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(gachaCeilExchangeId))
				{
					return null;
				}
				return gachaCeilExchangeMap[gachaCeilExchangeId];
			}
			return null;
		}

		public UserGachaCeilItem GetGachaCeilItem(int gachaCeilItemId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilItem> dictionary = gachaCeilItemMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(gachaCeilItemId))
				{
					return null;
				}
				return gachaCeilItemMap[gachaCeilItemId];
			}
			return null;
		}

		public UserGachaCeilItem[] GetGachaCeilItems()
		{
			if (gachaCeilItemMap != null)
			{
				global::System.Collections.Generic.List<global::Sekai.UserGachaCeilItem> list = new global::System.Collections.Generic.List<global::Sekai.UserGachaCeilItem>();
				foreach (UserGachaCeilItem item in gachaCeilItemMap.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserGachaCeilItem> x) => x.Value))
				{
					list.Add(item);
				}
				return list.ToArray();
			}
			return null;
		}

		public UserGachaCeilExchangeSubstituteCost GetGachaCeilExchangeSubstituteCost(int gachaCeilExchangeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilExchangeSubstituteCost> dictionary = gachaCeilExchangeSubstituteCostMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(gachaCeilExchangeId))
				{
					return null;
				}
				return gachaCeilExchangeSubstituteCostMap[gachaCeilExchangeId];
			}
			return null;
		}

		public UserStamp GetStamp(int stampId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStamp> dictionary = stampMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(stampId))
				{
					return null;
				}
				return stampMap[stampId];
			}
			return null;
		}

		public UserStamp[] GetStamps()
		{
			return stampMap?.Values.ToArray();
		}

		public UserStampFavoriteTabs[] GetFavoriteStampTabs()
		{
			return _stampFavoriteTabsMap?.Values.ToArray();
		}

		public global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> GetFavoriteStamps()
		{
			return stampFavoriteMap;
		}

		public UserCharacter GetCharacter(int charaId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter> dictionary = characterMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(charaId))
				{
					return null;
				}
				return characterMap[charaId];
			}
			return null;
		}

		public UserCharacterMissionV2 GetCharacterMission(int characterId, string missionType)
		{
			if (userCharacterMissionMap != null)
			{
				global::System.Tuple<int, string> key = new global::System.Tuple<int, string>(characterId, missionType);
				if (!userCharacterMissionMap.ContainsKey(key))
				{
					return null;
				}
				return userCharacterMissionMap[key];
			}
			return null;
		}

		public UserCharacterMissionV2Status GetCharacterMissionStatus(int missionId, int seq)
		{
			if (userCharacterMissionStatusMap != null)
			{
				global::System.Tuple<int, int> key = new global::System.Tuple<int, int>(missionId, seq);
				if (!userCharacterMissionStatusMap.ContainsKey(key))
				{
					return null;
				}
				return userCharacterMissionStatusMap[key];
			}
			return null;
		}

		public UserCharacterMissionV2Status[] GetCharacterMissionStatusAll()
		{
			return userCharacterMissionStatusMap?.Values.ToArray();
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.UserCharacterMissionV2Status> GetCharacterMissionStatusAllEnumerable()
		{
			return userCharacterMissionStatusMap?.Values;
		}

		public UserCharacterMissionV2[] GetCharacterMissionAll()
		{
			return userCharacterMissionMap.Values.ToArray();
		}

		public UserCharacterMissionV2[] GetCharacterMissionByCharacterId(int characterId)
		{
			if (userCharacterMissionMap != null)
			{
				global::System.Collections.Generic.List<global::Sekai.UserCharacterMissionV2> list = new global::System.Collections.Generic.List<global::Sekai.UserCharacterMissionV2>();
				foreach (global::System.Collections.Generic.KeyValuePair<global::System.Tuple<int, string>, global::Sekai.UserCharacterMissionV2> item in userCharacterMissionMap.Where((global::System.Collections.Generic.KeyValuePair<global::System.Tuple<int, string>, global::Sekai.UserCharacterMissionV2> x) => x.Key.Item1 == characterId))
				{
					list.Add(item.Value);
				}
				if (list.Count == 0)
				{
					return null;
				}
				return list.ToArray();
			}
			return null;
		}

		public UserNormalMission GetNormalMission(string missionType)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.UserNormalMission> dictionary = normalMissionMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(missionType))
				{
					return null;
				}
				return normalMissionMap[missionType];
			}
			return null;
		}

		public UserBeginnerMission GetBeginnerMission(string missionType)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.UserBeginnerMission> dictionary = beginnerMissionMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(missionType))
				{
					return null;
				}
				return beginnerMissionMap[missionType];
			}
			return null;
		}

		public UserBeginnerMissionV2 GetBeginnerMissionV2(int missionV2Id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBeginnerMissionV2> dictionary = beginnerMissionV2Map;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(missionV2Id))
				{
					return null;
				}
				return beginnerMissionV2Map[missionV2Id];
			}
			return null;
		}

		public UserHonorMission GetHonorMission(string missionType)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.UserHonorMission> dictionary = honorMissionMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(missionType))
				{
					return null;
				}
				return honorMissionMap[missionType];
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.UserHonorMission> GetHonorMissionMap()
		{
			return honorMissionMap;
		}

		public UserLiveMission GetLiveMission(int periodId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserLiveMission> dictionary = liveMissionMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(periodId))
				{
					return null;
				}
				return liveMissionMap[periodId];
			}
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public UserLiveMission[] GetLiveMissions()
		{
			return liveMissionMap?.Values.ToArray();
		}

		public global::System.Collections.Generic.List<global::Sekai.UserEventMission> GetEventMissionList()
		{
			return eventMissionMap?.Values.ToList();
		}

		

		public UserMissionStatus GetMissionStatus(string missionType, int missionId)
		{
			if (userMissionStatuses != null)
			{
				global::System.Tuple<string, int> key = new global::System.Tuple<string, int>(missionType, missionId);
				if (!userMissionStatuses.ContainsKey(key))
				{
					return null;
				}
				return userMissionStatuses[key];
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<global::System.Tuple<string, int>, global::Sekai.UserMissionStatus> GetMissionStatusMap()
		{
			return userMissionStatuses;
		}

		public UserGacha GetGacha(int gachaId, int gachaBehaviorId)
		{
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair = default;
			keyValuePair = new global::System.Collections.Generic.KeyValuePair<int, int>(gachaId, gachaBehaviorId);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.UserGacha> dictionary = gachaMap;
			if (dictionary == null)
			{
				return null;
			}
			if (dictionary.ContainsKey(keyValuePair))
			{
				return gachaMap[keyValuePair];
			}
			return null;
		}

		public UserGachaBonusPoint GetGachaBonusPoint(int gachaId)
		{
			global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint> list = gachaBonusPoint;
			if (list != null)
			{
				global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint>.Enumerator enumerator = list.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00a6;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00a6:
					if (enumerator.Current.gachaId != gachaId)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
				return new UserGachaBonusPoint(gachaId);
			}
			return null;
		}

		public UnitType GetCostumeFixUnit(int masterGameCharacterId)
		{
			UserFixCostume[] array = userFixCostumes;
			if (array != null)
			{
				int num = array.Length;
				if (num < 1)
				{
					return UnitType.none;
				}
				long num2 = 0L;
				int num3 = 0;
				UserFixCostume userFixCostume;
				while (true)
				{
					userFixCostume = array[(nint)num2];
					if (userFixCostume.characterId == masterGameCharacterId)
					{
						break;
					}
					if (num3 + 1 < num)
					{
						num2++;
						num3++;
						continue;
					}
					return UnitType.none;
				}
				return global::CP.TextUtility.StringToEnum(userFixCostume.unit, UnitType.none);
			}
			return UnitType.none;
		}

		public bool IsFixCostume(int masterGameCharacterId, string unit)
		{
			UserFixCostume[] array = userFixCostumes;
			if (array != null)
			{
				int num = 0;
				long num2 = 0L;
				int num3;
				while (true)
				{
					num3 = array.Length;
					if (num >= num3)
					{
						return num < num3;
					}
					UserFixCostume userFixCostume = array[(nint)num2];
					if (userFixCostume.characterId == masterGameCharacterId)
					{
						if (userFixCostume.unit == unit)
						{
							break;
						}
						array = userFixCostumes;
					}
					num++;
					num2++;
				}
				return num < num3;
			}
			return false;
		}

		public UserHonor GetHonor(int honorId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> dictionary = userHonors;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(honorId))
				{
					return null;
				}
				return userHonors[honorId];
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> GetHonors()
		{
			return userHonors;
		}

		public bool HasHonorBackground(int honorBackgroundId)
		{
			return userHonorBackgrounds?.ContainsKey(honorBackgroundId) ?? false;
		}

		public bool HasHonorWord(int honorWordId)
		{
			return userHonorWords?.ContainsKey(honorWordId) ?? false;
		}

		public UserChallengeLivePlayStatus GetChallengeLivePlayStatus(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLivePlayStatus> dictionary = userChallengeLivePlayStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return new UserChallengeLivePlayStatus(characterId);
				}
				return userChallengeLivePlayStatusMap[characterId];
			}
			return new UserChallengeLivePlayStatus(characterId);
		}

		public global::Sekai.CustomProfile.UserCustomProfileResource GetUserCustomProfileResource(int id, Sekai.CustomProfile.ResourceType type)
		{
			foreach (global::Sekai.CustomProfile.UserCustomProfileResource userCustomProfileResource in userCustomProfileResources)
			{
				if (userCustomProfileResource.customProfileResourceId != id || userCustomProfileResource.ResourceType != type)
				{
					continue;
				}
				return userCustomProfileResource;
			}
			return null;
		}

		public UserChallengeLivePlayDay GetChallengeLivePlayDay()
		{
			return userChallengeLivePlayDay;
		}

		public UserChallengeLiveSoloDeck GetChallengeLiveSoloDeck(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloDeck> dictionary = userChallengeLiveSoloDeckMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return new UserChallengeLiveSoloDeck(characterId);
				}
				return userChallengeLiveSoloDeckMap[characterId];
			}
			return new UserChallengeLiveSoloDeck(characterId);
		}

		public UserChallengeLiveSoloResult GetChallengeLiveSoloResult(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloResult> dictionary = userChallengeLiveSoloResultMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return new UserChallengeLiveSoloResult(characterId);
				}
				return userChallengeLiveSoloResultMap[characterId];
			}
			return new UserChallengeLiveSoloResult(characterId);
		}

		public UserChallengeLiveSoloResult[] GetChallengeLiveSoloResults()
		{
			return userChallengeLiveSoloResultMap?.Values.ToArray();
		}

		public global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage> GetChallengeLiveSoloStages(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> dictionary = userChallengeLiveSoloStageMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return null;
				}
				return userChallengeLiveSoloStageMap[characterId];
			}
			return null;
		}

		public UserChallengeLiveSoloStage GetCurrentChallengeLiveSoloStages(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> dictionary = userChallengeLiveSoloStageMap;
			UserChallengeLiveSoloStage result;
			if (dictionary == null || !dictionary.ContainsKey(characterId))
			{
				result = new UserChallengeLiveSoloStage(characterId);
			}
			else
			{
				try
				{
					global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>.Enumerator enumerator = (from x in GetChallengeLiveSoloStages(characterId)
						where x.ChallengeLiveStageStatus == ChallengeLiveStageStatus.in_progress
						select x).ToList().GetEnumerator();
					result = null;
					try
					{
						while (enumerator.MoveNext())
						{
							UserChallengeLiveSoloStage current = enumerator.Current;
							if (current.ChallengeLiveStageType == ChallengeLiveStageType.normal)
							{
								result = current;
								break;
							}
							result = current;
						}
					}
					finally
					{
						enumerator.Dispose();
					}
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					result = new UserChallengeLiveSoloStage(characterId);
					return result;
				}
				return result;
			}
			return result;
		}

		public UserChallengeLiveSoloStage GetChallengeLiveSoloStage(int characterId, int stage)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> dictionary = userChallengeLiveSoloStageMap;
			if (dictionary != null && dictionary.ContainsKey(characterId))
			{
				try
				{
					return userChallengeLiveSoloStageMap[characterId].Where((UserChallengeLiveSoloStage x) => x.rank == stage).FirstOrDefault();
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			return new UserChallengeLiveSoloStage(characterId);
		}

		public global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward> GetChallengeLiveSoloHighScoreRewards(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>> dictionary = userChallengeLiveSoloHighScoreRewardsMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return null;
				}
				return userChallengeLiveSoloHighScoreRewardsMap[characterId];
			}
			return null;
		}

		public UserChallengeLiveHighScoreReward GetCurrentChallengeLiveSoloHighScoreReward(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>> dictionary = userChallengeLiveSoloHighScoreRewardsMap;
			if (dictionary != null && dictionary.ContainsKey(characterId))
			{
				try
				{
					return userChallengeLiveSoloHighScoreRewardsMap[characterId].Where((UserChallengeLiveHighScoreReward x) => x.ChallengeLiveHighStageStatus == ChallengeLiveStageStatus.in_progress).FirstOrDefault();
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			return new UserChallengeLiveHighScoreReward(characterId);
		}

		public bool CheckChallengeLivExStage(int characterId, int stage)
		{
			global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage> challengeLiveSoloStages = GetChallengeLiveSoloStages(characterId);
			int num = ((challengeLiveSoloStages == null) ? 1 : (challengeLiveSoloStages.Where((UserChallengeLiveSoloStage x) => x.ChallengeLiveStageStatus == ChallengeLiveStageStatus.complete && x.ChallengeLiveStageType == ChallengeLiveStageType.normal).ToList()?.Max((UserChallengeLiveSoloStage x) => x.rank) ?? 1));
			int num2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveStages(characterId).Max((MasterChallengeLiveStage x) => x.rank);
			return stage == 101 && num >= num2;
		}

		public UserLoginBonus[] GetUserLoginBonus()
		{
			return userLoginBonuses;
		}

		public UserGachaTicket[] GetGachaTickets()
		{
			return userGachaTickets;
		}

		public UserVirtualShop GetVirtualLiveShop(int virtualShopId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualShop> dictionary = virtualShopMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(virtualShopId))
				{
					return null;
				}
				return virtualShopMap[virtualShopId];
			}
			return null;
		}

		public UserVirtualLiveScheduleStatus GetVirtualLiveScheduleStatus(int virtualLiveScheduleId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveScheduleStatus> dictionary = virtualLiveScheduleStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(virtualLiveScheduleId))
				{
					return null;
				}
				return virtualLiveScheduleStatusMap[virtualLiveScheduleId];
			}
			return null;
		}

		public UserVirtualLiveBeginnerScheduleStatus[] GetVirtualLiveBeginnerScheduleStatus(int beginnerScheduleId)
		{
			return virtualLiveBeginnerScheduleStatuses?.Where((UserVirtualLiveBeginnerScheduleStatus x) => x.virtualLiveBeginnerScheduleId == beginnerScheduleId).ToArray();
		}

		public UserArchiveVirtualLiveStatus GetArchiveVirtualLiveStatus(int virtualLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveVirtualLiveStatus> dictionary = archiveVirtualLiveStatusMap;
			if (dictionary == null)
			{
				return null;
			}
			UserArchiveVirtualLiveStatus value;
			return (!dictionary.TryGetValue(virtualLiveId, out value)) ? null : value;
		}

		public UserVirtualLiveReward GetVirtualLiveReward(int virtualLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveReward> dictionary = virtualLiveRewardMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(virtualLiveId))
				{
					return null;
				}
				return virtualLiveRewardMap[virtualLiveId];
			}
			return null;
		}

		public UserReleaseCondition GetReleaseCondition(int releaseConditionId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserReleaseCondition> dictionary = userReleaseConditionMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(releaseConditionId))
				{
					return null;
				}
				return userReleaseConditionMap[releaseConditionId];
			}
			return null;
		}

		public UserOneTimeBehavior GetUserOneTimeBehavior(OneTimeBehaviorType oneTimeBehaviorType)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.OneTimeBehaviorType, global::Sekai.UserOneTimeBehavior> dictionary = userOneTimeBehaviorMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(oneTimeBehaviorType))
				{
					return null;
				}
				return userOneTimeBehaviorMap[oneTimeBehaviorType];
			}
			return null;
		}

		public bool IsUserOneTimeBehavior(OneTimeBehaviorType oneTimeBehaviorType)
		{
			return userOneTimeBehaviorMap?.ContainsKey(oneTimeBehaviorType) ?? false;
		}

		public UserCharacterLiveUsageCount GetUserCharacterLiveUsageCount(int characterId, CharacterLiveUsageType characterLiveUsageType)
		{
			CharacterLiveUsageType characterLiveUsageType2 = characterLiveUsageType;
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>> dictionary = userCharacterLiveUsageCountsMap;
			UserCharacterLiveUsageCount userCharacterLiveUsageCount;
			if (dictionary != null)
			{
				if (dictionary.ContainsKey(characterId))
				{
					userCharacterLiveUsageCount = userCharacterLiveUsageCountsMap[characterId].FirstOrDefault((UserCharacterLiveUsageCount x) => x.CharacterLiveUsageType == characterLiveUsageType2);
					if (userCharacterLiveUsageCount == null)
					{
						userCharacterLiveUsageCount = new UserCharacterLiveUsageCount(characterId, characterLiveUsageType2);
					}
				}
				else
				{
					userCharacterLiveUsageCount = new UserCharacterLiveUsageCount(characterId, characterLiveUsageType2);
				}
			}
			else
			{
				userCharacterLiveUsageCount = new UserCharacterLiveUsageCount(characterId, characterLiveUsageType);
			}
			return userCharacterLiveUsageCount;
		}

		public UserMultiIngameCutins GetUserMultiIngameCutins()
		{
			return userMultiIngameCutins;
		}

		public UserBoostGranted GetUserBoostGranteds(int boostPresentId)
		{
			return userBoostGranteds.FirstOrDefault((UserBoostGranted x) => x.boostPresentId == boostPresentId);
		}

		public int GetBoostAutoRecoverMax()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("boost_recovery_max_count");
			UserColorfulPassV2 userColorfulPassV = userColorfulPassV2;
			if (userColorfulPassV != null)
			{
				if (!userColorfulPassV.HasColorfulPass)
				{
					return num;
				}
				int colorfulPassId = userColorfulPassV2.colorfulPassId;
				int maxLiveBonusCount = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterColorfulPassV2(colorfulPassId).maxLiveBonusCount;
				num = ((maxLiveBonusCount <= num) ? num : maxLiveBonusCount);
			}
			return num;
		}

		public int GetAutoLiveDailyLimitCount()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("auto_live_daily_play_count_limit");
			UserColorfulPassV2 userColorfulPassV = userColorfulPassV2;
			if (userColorfulPassV != null)
			{
				if (!userColorfulPassV.HasColorfulPass)
				{
					return num;
				}
				int colorfulPassId = userColorfulPassV2.colorfulPassId;
				int maxAutoPlayCount = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterColorfulPassV2(colorfulPassId).maxAutoPlayCount;
				num = ((maxAutoPlayCount <= num) ? num : maxAutoPlayCount);
			}
			return num;
		}

		public global::System.Collections.Generic.List<global::Sekai.UserBoostReceivables> GetUserBoostReceivables()
		{
			return userBoostReceivables;
		}

		public UserBoostReceived GetUserBoostReceived()
		{
			UserBoostReceived userBoostReceived = this.userBoostReceived;
			if (userBoostReceived == null)
			{
				new UserBoostReceived().receivedCount = 0;
				userBoostReceived = this.userBoostReceived;
			}
			return userBoostReceived;
		}

		public bool IsUnprocessedOrder(string productId)
		{
			UserUnprocessedOrder[] array = unprocessedOrders;
			if (array != null)
			{
				if (array.Length == 0)
				{
					return false;
				}
				return array.Any((UserUnprocessedOrder x) => x.productId == productId);
			}
			return false;
		}

		public UserUsedStreamingLiveTickets GetUserUsedStreamingLiveTickets(int virtualLiveId)
		{
			if (UsedStreamingLiveTickets.IsNullOrEmpty())
			{
				return null;
			}
			global::System.Collections.Generic.List<global::Sekai.UserUsedStreamingLiveTickets>.Enumerator enumerator = UsedStreamingLiveTickets.GetEnumerator();
			while (true)
			{
				try
				{
					if (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							throw new global::System.NullReferenceException();
						}
						goto IL_00bf;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						break;
					}
					throw;
				}
				enumerator.Dispose();
				break;
				IL_00bf:
				if (enumerator.Current.virtualLiveId != virtualLiveId)
				{
					continue;
				}
				((global::System.Collections.Generic.List<global::Sekai.UserUsedStreamingLiveTickets>.Enumerator)enumerator).Dispose();
				return enumerator.Current;
			}
			return null;
		}

		public UserStreamingLiveTicket GetUserStreamingLiveTicket(int streamingLiveTicketId)
		{
			global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket> streamingLiveTickets = StreamingLiveTickets;
			if (streamingLiveTickets != null && !streamingLiveTickets.IsNullOrEmpty())
			{
				global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>.Enumerator enumerator = StreamingLiveTickets.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00d2;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00d2:
					if (enumerator.Current.streamingLiveTicketeId != streamingLiveTicketId)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}

		public UserVirtualLivePamphlet GetUserVirtualLivePamphlet(int virtualLivePamphletId)
		{
			global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet> virtualLivePamphlets = VirtualLivePamphlets;
			if (virtualLivePamphlets != null && !virtualLivePamphlets.IsNullOrEmpty())
			{
				global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet>.Enumerator enumerator = VirtualLivePamphlets.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00d2;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00d2:
					if (enumerator.Current.virtualLivePamphletId != virtualLivePamphletId)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}

		public UserEvent GetUserEvent(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEvent> dictionary = userEventMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(id))
				{
					return null;
				}
				return userEventMap[id];
			}
			return null;
		}

		public UserEventItem GetUserEventItem(int eventItemId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventItem> dictionary = userEventItemMap;
			if (dictionary == null)
			{
				return null;
			}
			bool flag = dictionary.TryGetValue(eventItemId, out var value);
			return value;
		}

		public UserEventExchange GetUserEventExchange(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventExchange> dictionary = userEventExchangeMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(id))
				{
					return null;
				}
				return userEventExchangeMap[id];
			}
			return null;
		}

		public UserEventEpisodeStatus GetUserEventEpisodeStatus(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventEpisodeStatus> dictionary = userEventEpisodeStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(id))
				{
					return null;
				}
				return userEventEpisodeStatusMap[id];
			}
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public UserEventBreakTime GetUserEventBreakTime()
		{
			return userEventBreakTime;
		}

		public void ResetUpdateHandler()
		{
			this.OnUpdateUserInformation = null;
			this.OnUpdateGachaCeilItem = null;
			this.OnUpdateEventItem = null;
			this.OnUpdateMysekaiMission = null;
		}

		public void UpdateRefreshableTypes(string[] updateData)
		{
			if (updateData != null)
			{
				refreshableTypes = updateData.Select((string refreshableType) => global::CP.TextUtility.StringToEnum(refreshableType, RefreshableType.convert_gacha_ceil_item)).ToArray();
			}
		}

		

		/// <summary>Game method (d92359e6) without its Boost part: the Boost type went with the live-energy crop.</summary>
		public void UpdateUserInformation(UserRegistration userRegistration, UserGamedata userGamedata, ChargedCurrency chargedCurrency)
		{
			if (userRegistration != null)
			{
				information.SetUserRegistration(userRegistration);
			}
			bool changed = userRegistration != null;
			if (userGamedata != null)
			{
				information.SetUserGamedata(userGamedata);
				currentVirtualCoin = userGamedata.virtualCoin;
				lastLoginAt = userGamedata.lastLoginAt;
				changed = true;
			}
			if (chargedCurrency != null)
			{
				information.SetChargedCurrency(chargedCurrency);
				int paid = chargedCurrency.paid;
				currentFreeJewel = chargedCurrency.free;
				currentPaidJewel = paid;
				changed = true;
			}
			if (changed)
			{
				global::CP.SystemUtility.SafeCallback(this.OnUpdateUserInformation, information);
			}
		}

		public void UpdateUserTutorial(UserTutorial updateData)
		{
			if (updateData != null)
			{
				Tutorial = updateData;
			}
		}

		private void UpdateConfig(UserConfig updateData)
		{
			if (updateData != null)
			{
				UserConfig = updateData;
			}
		}

		public void UpdateAreaList(UserArea[] updateData)
		{
			if (updateData != null)
			{
				UserAreaList userAreaList = areaList;
				if (userAreaList == null)
				{
					areaList = new UserAreaList();
					userAreaList = areaList;
				}
				userAreaList.userAreas = updateData;
				areaItemEffectList = DeckUtility.GetAreaItemBuffList();
			}
		}

		private void UpdateCardList(UserCard[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			UserCardList userCardList = cardList;
			if (userCardList == null)
			{
				cardList = new UserCardList();
				userCardList = cardList;
			}
			userCardList.userCards = updateData;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard> dictionary = cardMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				cardMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard>();
			}
			UserCard[] userCards = cardList.userCards;
			if (userCards.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserCard userCard = userCards[(nint)num];
					cardMap.Add(userCard.cardId, userCard);
					if (num2 + 1 >= userCards.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			this.OnUpdateUserCard?.Invoke();
		}

		private void UpdateBondList(UserBonds[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			UserBondList userBondList = bondList;
			if (userBondList == null)
			{
				bondList = new UserBondList();
				userBondList = bondList;
			}
			userBondList.userBonds = updateData;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBonds> dictionary = bondMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				bondMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBonds>();
			}
			UserBonds[] userBonds = bondList.userBonds;
			if (userBonds.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserBonds userBonds2 = userBonds[(nint)num];
				bondMap.Add(userBonds2.bondsGroupId, userBonds2);
				if (num2 + 1 >= userBonds.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void UpdateDeckList(UserDeck[] updateData)
		{
			if (updateData != null)
			{
				UserDeckList userDeckList = deckList;
				if (userDeckList == null)
				{
					deckList = new UserDeckList();
					userDeckList = deckList;
				}
				userDeckList.userDecks = updateData;
			}
		}

		private void UpdateMusicList(UserMusic[] updateData)
		{
			if (updateData != null)
			{
				UserMusicList userMusicList = musicList;
				if (userMusicList == null)
				{
					musicList = new UserMusicList();
					userMusicList = musicList;
				}
				userMusicList.userMusics = updateData;
				this.OnUpdateUserMusic?.Invoke();
			}
		}

		private void UpdateMusicResults(UserMusicResult[] updateData)
		{
			if (updateData != null)
			{
				UserMusicList userMusicList = musicList;
				if (userMusicList == null)
				{
					musicList = new UserMusicList();
					userMusicList = musicList;
				}
				userMusicList.userMusicResults = updateData;
				_userMusicResults = (from result in updateData
					group result by result.musicId).ToDictionary((global::System.Linq.IGrouping<int, global::Sekai.UserMusicResult> groupingResult) => groupingResult.Key, CreateMusicDifficultyMusicResult);
				this.OnUpdateUserMusic?.Invoke();
			}
		}

		private global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> CreateMusicDifficultyMusicResult(global::System.Linq.IGrouping<int, global::Sekai.UserMusicResult> groupingResult)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>>();
			foreach (UserMusicResult item in groupingResult)
			{
				MusicDifficulty musicDifficulty = item.MusicDifficulty;
				if (!dictionary.ContainsKey(musicDifficulty))
				{
					dictionary.Add(musicDifficulty, new global::System.Collections.Generic.List<global::Sekai.UserMusicResult>());
				}
				dictionary[musicDifficulty].Add(item);
			}
			return dictionary;
		}

		private void UpdateMusicVocals(global::System.Collections.Generic.List<global::Sekai.UserMusicVocal> updateData)
		{
			if (updateData != null)
			{
				_userMusicVocals = CreateMusicVocals(updateData);
			}
		}

		private global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>> CreateMusicVocals(global::System.Collections.Generic.List<global::Sekai.UserMusicVocal> userMusicVocals)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>>();
			foreach (UserMusicVocal userMusicVocal in userMusicVocals)
			{
				int musicId = userMusicVocal.musicId;
				if (!dictionary.ContainsKey(musicId))
				{
					dictionary.Add(musicId, new global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>());
				}
				dictionary[musicId].Add(userMusicVocal);
			}
			return dictionary;
		}

		private void UpdatePracticeTicketList(UserPracticeTicket[] updateData)
		{
			if (updateData != null)
			{
				UserPracticeTicketList userPracticeTicketList = practiceTicketList;
				if (userPracticeTicketList == null)
				{
					practiceTicketList = new UserPracticeTicketList();
					userPracticeTicketList = practiceTicketList;
				}
				userPracticeTicketList.userPracticeTickets = updateData;
			}
		}

		private void UpdateSkillPracticeTicketList(UserSkillPracticeTicket[] updateData)
		{
			if (updateData != null)
			{
				UserSkillPracticeTicketList userSkillPracticeTicketList = skillPracticeTicketList;
				if (userSkillPracticeTicketList == null)
				{
					skillPracticeTicketList = new UserSkillPracticeTicketList();
					userSkillPracticeTicketList = skillPracticeTicketList;
				}
				userSkillPracticeTicketList.userSkillPracticeTickets = updateData;
			}
		}

		private void UpdateGachas(UserGacha[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.UserGacha> dictionary = gachaMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				gachaMap = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.UserGacha>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserGacha userGacha = updateData[(nint)num];
				int gachaId = userGacha.gachaId;
				int gachaBehaviorId = userGacha.gachaBehaviorId;
				global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.UserGacha> dictionary2 = gachaMap;
				global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair = default;
				dictionary2.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(gachaId, gachaBehaviorId), userGacha);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateGachaBonusPoints(UserGachaBonusPoint[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint> list = gachaBonusPoint;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
			else
			{
				gachaBonusPoint = new global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint>();
			}
			int num = updateData.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint> list2 = gachaBonusPoint;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				list2.Add(updateData[(nint)num2]);
				int num4 = updateData.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		public void UpdateGachaBonusPoint(UserGachaBonusPoint updateData)
		{
			if (updateData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint> list = gachaBonusPoint;
				if (list == null)
				{
					gachaBonusPoint = new global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint>();
					list = gachaBonusPoint;
				}
				int num = list.FindIndex((UserGachaBonusPoint x) =>
				{
					UserGachaBonusPoint userGachaBonusPoint2 = updateData;
					return x.gachaId == userGachaBonusPoint2.gachaId;
				});
				global::System.Collections.Generic.List<global::Sekai.UserGachaBonusPoint> list2 = gachaBonusPoint;
				UserGachaBonusPoint userGachaBonusPoint = updateData;
				if (num != -1)
				{
					list2[num] = userGachaBonusPoint;
				}
				else
				{
					list2.Add(userGachaBonusPoint);
				}
			}
		}

		private void UpdateShopList(UserShop[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop> dictionary = shopMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				shopMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserShop userShop = updateData[(nint)num];
				shopMap.Add(userShop.shopId, userShop);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateMaterialList(UserMaterial[] updateData)
		{
			if (updateData != null)
			{
				materialList = updateData;
			}
		}

		private void UpdateVirtualItemList(global::Sekai.ApiData.UserVirtualItem[] updateData)
		{
			if (updateData != null)
			{
				virtualItemList = updateData;
			}
		}

		private void UpdateUnitList(UserUnit[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<string, global::Sekai.UserUnit> dictionary = unitMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				unitMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.UserUnit>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserUnit userUnit = updateData[(nint)num];
				unitMap.Add(userUnit.unit, userUnit);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdatePresent(global::System.Collections.Generic.List<global::Sekai.UserPresentData> updateData)
		{
			if (updateData != null)
			{
				presents = updateData;
			}
		}

		private void UpdateUnitEpisodeStatus(UserEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = unitEspisodeStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				unitEspisodeStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEpisodeStatus userEpisodeStatus = updateData[(nint)num];
				unitEspisodeStatusMap.Add(userEpisodeStatus.episodeId, userEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateSpecialEpisodeStatus(UserEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = specialEspisodeStatus;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				specialEspisodeStatus = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEpisodeStatus userEpisodeStatus = updateData[(nint)num];
				specialEspisodeStatus.Add(userEpisodeStatus.episodeId, userEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateCharacterProfileEpisodeStatus(UserEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = characterProfileEpisodeStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				characterProfileEpisodeStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEpisodeStatus userEpisodeStatus = updateData[(nint)num];
				characterProfileEpisodeStatusMap.Add(userEpisodeStatus.episodeId, userEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateUnreadTopics(UserTopic[] updateData)
		{
			if (updateData != null)
			{
				unreadTopics = updateData;
			}
		}

		private void UpdateHomeBanners(UserHomeBanner[] updateData)
		{
			if (updateData != null)
			{
				homeBanners = updateData;
			}
		}

		private void UpdateMaterialExchanges(UserMaterialExchange[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserMaterialExchange> dictionary = materialExchangeMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				materialExchangeMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserMaterialExchange>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserMaterialExchange userMaterialExchange = updateData[(nint)num];
				materialExchangeMap.Add(userMaterialExchange.materialExchangeId, userMaterialExchange);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateGachaCeilExchanges(UserGachaCeilExchange[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilExchange> dictionary = gachaCeilExchangeMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				gachaCeilExchangeMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilExchange>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserGachaCeilExchange userGachaCeilExchange = updateData[(nint)num];
				gachaCeilExchangeMap.Add(userGachaCeilExchange.gachaCeilExchangeId, userGachaCeilExchange);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateGachaCeilItems(UserGachaCeilItem[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilItem> dictionary = gachaCeilItemMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				gachaCeilItemMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilItem>();
			}
			if (updateData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserGachaCeilItem userGachaCeilItem = updateData[(nint)num];
					gachaCeilItemMap.Add(userGachaCeilItem.gachaCeilItemId, userGachaCeilItem);
					if (num2 + 1 >= updateData.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				global::CP.SystemUtility.SafeCallback(this.OnUpdateGachaCeilItem, updateData);
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(this.OnUpdateGachaCeilItem, updateData);
			}
		}

		private void UpdateGachaCeilExchangeSubstituteCosts(UserGachaCeilExchangeSubstituteCost[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilExchangeSubstituteCost> dictionary = gachaCeilExchangeSubstituteCostMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				gachaCeilExchangeSubstituteCostMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserGachaCeilExchangeSubstituteCost>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserGachaCeilExchangeSubstituteCost userGachaCeilExchangeSubstituteCost = updateData[(nint)num];
				gachaCeilExchangeSubstituteCostMap.Add(userGachaCeilExchangeSubstituteCost.gachaCeilExchangeId, userGachaCeilExchangeSubstituteCost);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateGUserGiftGachaWish(UserGiftGachaWish[] updateData)
		{
			if (updateData != null)
			{
				userGiftGachaWishes = updateData;
			}
		}

		private void UpdateUserCategorizedGachaWish(UserCategorizedGachaWish[] updateData)
		{
			if (updateData != null)
			{
				userCategorizedGachaWishes = new global::System.Collections.Generic.List<global::Sekai.UserCategorizedGachaWish>(updateData);
			}
		}

		private void UpdateUserGachaSelectCharacter(global::Sekai.ApiData.UserGachaSelectCharacter[] updateData)
		{
			if (updateData != null)
			{
				userGachaSelectCharacters = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserGachaSelectCharacter>(updateData);
			}
		}

		private void UpdateMusicMyList(UserMusicMyList[] updateData)
		{
			if (updateData != null)
			{
				UserMusicMyList = updateData;
			}
		}

		private void UpdateUserGachaFreeResources(UserGachaFreeResource[] updateData)
		{
			UserGachaFreeResources = ((updateData == null) ? UserGachaFreeResources : updateData);
		}

		public void UpdateUserOfflineEvents(UserOfflineEvent[] updateData)
		{
			UserOfflineEvents = ((updateData == null) ? UserOfflineEvents : updateData);
		}

		public void UpdateUserColorfulPassV2(UserColorfulPassV2 updateData)
		{
			if (updateData != null)
			{
				userColorfulPassV2 = updateData;
				ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
				if (layerComponent != null)
				{
					layerComponent.UpdateLiveBoost();
				}
			}
		}

		private void UpdateBoostItems(UserBoostItem[] updateData)
		{
			if (updateData != null)
			{
				boostItemList = updateData;
			}
		}

		private void UpdateStamps(UserStamp[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStamp> dictionary = stampMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				stampMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStamp>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserStamp userStamp = updateData[(nint)num];
				stampMap.Add(userStamp.stampId, userStamp);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateFavoriteStampTabs(UserStampFavoriteTabs[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStampFavoriteTabs> stampFavoriteTabsMap = _stampFavoriteTabsMap;
			if (stampFavoriteTabsMap != null)
			{
				stampFavoriteTabsMap.Clear();
			}
			else
			{
				_stampFavoriteTabsMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStampFavoriteTabs>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserStampFavoriteTabs userStampFavoriteTabs = updateData[(nint)num];
				_stampFavoriteTabsMap.Add(userStampFavoriteTabs.TabNum, userStampFavoriteTabs);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateFavoriteStamps(UserStampFavorite[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> list = stampFavoriteMap;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
			else
			{
				stampFavoriteMap = new global::System.Collections.Generic.List<global::Sekai.UserStampFavorite>();
			}
			int num = updateData.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> list2 = stampFavoriteMap;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				list2.Add(updateData[(nint)num2]);
				int num4 = updateData.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		private void UpdateCharacterCostume3Ds(UserCharacterCostume3D[] updateData)
		{
			if (updateData != null)
			{
				characterCostume3DList = updateData;
			}
		}

		/// <summary>SekaiMV: costumes that came after the mock user was made (MVServers) are owned as all the others.</summary>
		public void AddCostume3DStatuses(global::System.Collections.Generic.IEnumerable<int> costume3dIds)
		{
			if (costume3DStatusMap == null || costume3DStatusMap.Count == 0)
			{
				return;
			}
			UserCostume3DStatus like = costume3DStatusMap.Values.First();
			foreach (int id in costume3dIds)
			{
				if (!costume3DStatusMap.ContainsKey(id))
				{
					costume3DStatusMap.Add(id, new UserCostume3DStatus { costume3dId = id, status = like.status, obtainedAt = like.obtainedAt });
				}
			}
		}

		private void UpdateCostume3DStatuses(UserCostume3DStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DStatus> dictionary = costume3DStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				costume3DStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserCostume3DStatus userCostume3DStatus = updateData[(nint)num];
				costume3DStatusMap.Add(userCostume3DStatus.costume3dId, userCostume3DStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateCostume3DShopItems(UserCostume3DShopItem[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DShopItem> dictionary = costume3DShopItemMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				costume3DShopItemMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DShopItem>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserCostume3DShopItem userCostume3DShopItem = updateData[(nint)num];
				costume3DShopItemMap.Add(userCostume3DShopItem.costume3dShopItemId, userCostume3DShopItem);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateCharacters(UserCharacter[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter> dictionary = characterMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				characterMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter>();
			}
			if (updateData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserCharacter userCharacter = updateData[(nint)num];
					characterMap.Add(userCharacter.characterId, userCharacter);
					if (num2 + 1 >= updateData.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				characters = updateData;
			}
			else
			{
				characters = updateData;
			}
		}

		private void UpdateCharacterMission(UserCharacterMissionV2[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<global::System.Tuple<int, string>, global::Sekai.UserCharacterMissionV2> dictionary = userCharacterMissionMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				userCharacterMissionMap = new global::System.Collections.Generic.Dictionary<global::System.Tuple<int, string>, global::Sekai.UserCharacterMissionV2>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserCharacterMissionV2 userCharacterMissionV = updateData[(nint)num];
				userCharacterMissionMap[new global::System.Tuple<int, string>(userCharacterMissionV.characterId, userCharacterMissionV.characterMissionType)] = userCharacterMissionV;
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateMissionStatus(UserMissionStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<global::System.Tuple<string, int>, global::Sekai.UserMissionStatus> dictionary = userMissionStatuses;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				userMissionStatuses = new global::System.Collections.Generic.Dictionary<global::System.Tuple<string, int>, global::Sekai.UserMissionStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserMissionStatus userMissionStatus = updateData[(nint)num];
				userMissionStatuses[new global::System.Tuple<string, int>(userMissionStatus.missionType, userMissionStatus.missionId)] = userMissionStatus;
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateCharacterMissionStatus(UserCharacterMissionV2Status[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<global::System.Tuple<int, int>, global::Sekai.UserCharacterMissionV2Status> dictionary = userCharacterMissionStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				userCharacterMissionStatusMap = new global::System.Collections.Generic.Dictionary<global::System.Tuple<int, int>, global::Sekai.UserCharacterMissionV2Status>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserCharacterMissionV2Status userCharacterMissionV2Status = updateData[(nint)num];
				userCharacterMissionStatusMap[new global::System.Tuple<int, int>(userCharacterMissionV2Status.missionId, userCharacterMissionV2Status.seq)] = userCharacterMissionV2Status;
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateNormalMission(UserNormalMission[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			UserNormalMissionList userNormalMissionList = normalMissionList;
			if (userNormalMissionList == null)
			{
				normalMissionList = new UserNormalMissionList();
				userNormalMissionList = normalMissionList;
			}
			userNormalMissionList.userNormalMissions = updateData;
			normalMissionMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.UserNormalMission>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserNormalMission userNormalMission = updateData[(nint)num];
				normalMissionMap.Add(userNormalMission.normalMissionType, userNormalMission);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateBeginnerMission(UserBeginnerMission[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			UserBeginnerMissionList userBeginnerMissionList = beginnerMissionList;
			if (userBeginnerMissionList == null)
			{
				beginnerMissionList = new UserBeginnerMissionList();
				userBeginnerMissionList = beginnerMissionList;
			}
			userBeginnerMissionList.userBeginnerMissions = updateData;
			beginnerMissionMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.UserBeginnerMission>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserBeginnerMission userBeginnerMission = updateData[(nint)num];
				beginnerMissionMap.Add(userBeginnerMission.beginnerMissionType, userBeginnerMission);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateBeginnerMissionV2(UserBeginnerMissionV2[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			UserBeginnerMissionV2List userBeginnerMissionV2List = beginnerMissionV2List;
			if (userBeginnerMissionV2List == null)
			{
				beginnerMissionV2List = new UserBeginnerMissionV2List();
				userBeginnerMissionV2List = beginnerMissionV2List;
			}
			userBeginnerMissionV2List.userBeginnerMissions = updateData;
			beginnerMissionV2Map = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBeginnerMissionV2>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserBeginnerMissionV2 userBeginnerMissionV = updateData[(nint)num];
				beginnerMissionV2Map.Add(userBeginnerMissionV.beginnerMissionV2Id, userBeginnerMissionV);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateLiveMission(UserLiveMission[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserLiveMission> dictionary = liveMissionMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				liveMissionMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserLiveMission>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserLiveMission userLiveMission = updateData[(nint)num];
				liveMissionMap.Add(userLiveMission.liveMissionPeriodId, userLiveMission);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateHonorMission(UserHonorMission[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			honorMissionMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.UserHonorMission>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserHonorMission userHonorMission = updateData[(nint)num];
				honorMissionMap.Add(userHonorMission.honorMissionType, userHonorMission);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateEventMission(UserEventMission[] updateData)
		{
			if (eventMissionMap != null)
			{
				if (updateData == null)
				{
					return;
				}
			}
			else
			{
				eventMissionMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventMission>();
				if (updateData == null)
				{
					return;
				}
			}
			eventMissionMap.Clear();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEventMission userEventMission = updateData[(nint)num];
				eventMissionMap.Add(userEventMission.eventMissionId, userEventMission);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateFixCostume(UserFixCostume[] updateData)
		{
			if (updateData != null)
			{
				userFixCostumes = updateData;
			}
		}

		private void UpdateHonor(UserHonor[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userHonors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserHonor userHonor = updateData[(nint)num];
				userHonors.Add(userHonor.honorId, userHonor);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateBondsHonor(UserBondsHonor[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userBondsHonors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserBondsHonor userBondsHonor = updateData[(nint)num];
				userBondsHonors.Add(userBondsHonor.bondsHonorId, userBondsHonor);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateUserStoryFavorite(global::Sekai.StoryFavorite.UserStoryFavorite[] updateData)
		{
			if (updateData != null)
			{
				userStoryFavorites = updateData;
			}
		}

		private void UpdateBondsHonorWord(UserBondsHonorWord[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userBondsHonorWords = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonorWord>(updateData.Length);
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserBondsHonorWord userBondsHonorWord = updateData[(nint)num];
				userBondsHonorWords.Add(userBondsHonorWord.bondsHonorWordId, userBondsHonorWord);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateHonorBackground(global::Sekai.ApiData.UserHonorBackground[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userHonorBackgrounds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserHonorBackground>(updateData.Length);
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.UserHonorBackground userHonorBackground = updateData[(nint)num];
				userHonorBackgrounds.Add(userHonorBackground.honorBackgroundId, userHonorBackground);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateHonorWord(global::Sekai.ApiData.UserHonorWord[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userHonorWords = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserHonorWord>(updateData.Length);
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.UserHonorWord userHonorWord = updateData[(nint)num];
				userHonorWords.Add(userHonorWord.honorWordId, userHonorWord);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateProfileHonor(UserProfileHonor[] updateData)
		{
			if (updateData != null)
			{
				userProfileHonors = new global::System.Collections.Generic.List<global::Sekai.UserProfileHonor>(updateData);
			}
		}

		private void UpdateProfile(UserProfile updateData)
		{
			if (updateData != null)
			{
				profile = updateData;
			}
		}

		private void UpdateChallengeLiveStatus(UserChallengeLivePlayStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLivePlayStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLivePlayStatus>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserChallengeLivePlayStatus userChallengeLivePlayStatus = updateData[(nint)num];
				userChallengeLivePlayStatusMap.Add(userChallengeLivePlayStatus.characterId, userChallengeLivePlayStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateChallengeLiveSoloDeck(UserChallengeLiveSoloDeck[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLiveSoloDeckMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloDeck>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserChallengeLiveSoloDeck userChallengeLiveSoloDeck = updateData[(nint)num];
				userChallengeLiveSoloDeckMap.Add(userChallengeLiveSoloDeck.characterId, userChallengeLiveSoloDeck);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateChallengeLiveSoloResult(UserChallengeLiveSoloResult[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLiveSoloResultMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloResult>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserChallengeLiveSoloResult userChallengeLiveSoloResult = updateData[(nint)num];
				userChallengeLiveSoloResultMap.Add(userChallengeLiveSoloResult.characterId, userChallengeLiveSoloResult);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateChallengeLiveSoloStage(UserChallengeLiveSoloStage[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLiveSoloStageMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>>();
			int num = updateData.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> dictionary = userChallengeLiveSoloStageMap;
					if (dictionary == null)
					{
						throw new global::System.NullReferenceException();
					}
					UserChallengeLiveSoloStage userChallengeLiveSoloStage = updateData[(nint)num3];
					if (!dictionary.Keys.Contains(userChallengeLiveSoloStage.characterId))
					{
						userChallengeLiveSoloStageMap[userChallengeLiveSoloStage.characterId] = new global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>();
					}
					userChallengeLiveSoloStageMap[userChallengeLiveSoloStage.characterId].Add(userChallengeLiveSoloStage);
					num = updateData.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
				userChallengeLiveSoloStages = updateData;
			}
			else
			{
				userChallengeLiveSoloStages = updateData;
			}
		}

		private void UpdateChallengeLiveSoloHighScoreReward(UserChallengeLiveHighScoreReward[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLiveSoloHighScoreRewardsMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>>();
			int num = updateData.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>> dictionary = userChallengeLiveSoloHighScoreRewardsMap;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				UserChallengeLiveHighScoreReward userChallengeLiveHighScoreReward = updateData[(nint)num3];
				if (!dictionary.Keys.Contains(userChallengeLiveHighScoreReward.characterId))
				{
					userChallengeLiveSoloHighScoreRewardsMap[userChallengeLiveHighScoreReward.characterId] = new global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>();
				}
				userChallengeLiveSoloHighScoreRewardsMap[userChallengeLiveHighScoreReward.characterId].Add(userChallengeLiveHighScoreReward);
				num = updateData.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		private void UpdateChallengeLivePlayDay(UserChallengeLivePlayDay updateData)
		{
			if (updateData != null)
			{
				userChallengeLivePlayDay = updateData;
			}
		}

		private void UpdateVirtualShops(UserVirtualShop[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualShop> dictionary = virtualShopMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				virtualShopMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualShop>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserVirtualShop userVirtualShop = updateData[(nint)num];
				virtualShopMap.Add(userVirtualShop.virtualShopId, userVirtualShop);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateVirtualLiveScheduleStatus(UserVirtualLiveScheduleStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveScheduleStatus> dictionary = virtualLiveScheduleStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				virtualLiveScheduleStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveScheduleStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserVirtualLiveScheduleStatus userVirtualLiveScheduleStatus = updateData[(nint)num];
				virtualLiveScheduleStatusMap.Add(userVirtualLiveScheduleStatus.virtualLiveScheduleId, userVirtualLiveScheduleStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateVirtualLiveBeginnerScheduleStatus(UserVirtualLiveBeginnerScheduleStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserVirtualLiveBeginnerScheduleStatus> list = virtualLiveBeginnerScheduleStatuses;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
			else
			{
				virtualLiveBeginnerScheduleStatuses = new global::System.Collections.Generic.List<global::Sekai.UserVirtualLiveBeginnerScheduleStatus>();
			}
			int num = updateData.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::Sekai.UserVirtualLiveBeginnerScheduleStatus> list2 = virtualLiveBeginnerScheduleStatuses;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				list2.Add(updateData[(nint)num2]);
				int num4 = updateData.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		private void UpdateArchiveVirtualLiveStatus(UserArchiveVirtualLiveStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveVirtualLiveStatus> dictionary = archiveVirtualLiveStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				archiveVirtualLiveStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveVirtualLiveStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserArchiveVirtualLiveStatus userArchiveVirtualLiveStatus = updateData[(nint)num];
				archiveVirtualLiveStatusMap[userArchiveVirtualLiveStatus.virtualLiveId] = userArchiveVirtualLiveStatus;
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateVirtualLiveReward(UserVirtualLiveReward[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveReward> dictionary = virtualLiveRewardMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				virtualLiveRewardMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveReward>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserVirtualLiveReward userVirtualLiveReward = updateData[(nint)num];
				virtualLiveRewardMap.Add(userVirtualLiveReward.virtualLiveId, userVirtualLiveReward);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateAvatar(UserAvatar updateData)
		{
			if (updateData != null)
			{
				avatar = updateData;
			}
		}

		private void UpdateAvatarCostumes(UserAvatarCostume[] updateData)
		{
			if (updateData != null)
			{
				avatarCostumes = updateData;
			}
		}

		private void UpdateAvatarAccessories(UserAvatarAccessory[] updateData)
		{
			if (updateData != null)
			{
				avatarAccessories = updateData;
			}
		}

		private void UpdateAvatarSkinColors(UserAvatarSkinColor[] updateData)
		{
			if (updateData != null)
			{
				avatarSkinColors = updateData;
			}
		}

		private void UpdateAvatarCoordinates(UserAvatarCoordinate[] updateData)
		{
			if (updateData != null)
			{
				avatarCoordinates = updateData;
			}
		}

		private void UpdateAvatarMotions(UserAvatarMotion[] updateData)
		{
			if (updateData != null)
			{
				avatarMotions = updateData;
			}
		}

		private void UpdateAvatarMotionFavorites(UserAvatarMotionFavorite[] updateData)
		{
			if (updateData != null)
			{
				avatarMotionFavorites = updateData;
			}
		}

		private void UpdatePenlights(UserPenlight[] updateData)
		{
			if (updateData != null)
			{
				penlights = updateData;
			}
		}

		public void UpdateReleaseConditions(UserReleaseCondition[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userReleaseConditionMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserReleaseCondition>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserReleaseCondition userReleaseCondition = updateData[(nint)num];
				userReleaseConditionMap.Add(userReleaseCondition.releaseConditionId, userReleaseCondition);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateNewReleaseConditions(UserReleaseCondition[] updateData)
		{
			newReleaseConditions = updateData;
		}

		private void UpdateOneTimeBehaviors(UserOneTimeBehavior[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userOneTimeBehaviorMap = new global::System.Collections.Generic.Dictionary<global::Sekai.OneTimeBehaviorType, global::Sekai.UserOneTimeBehavior>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserOneTimeBehavior userOneTimeBehavior = updateData[(nint)num];
				userOneTimeBehaviorMap.Add(userOneTimeBehavior.OneTimeBehaviorType, userOneTimeBehavior);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateCharacterLiveUsageCounts(UserCharacterLiveUsageCount[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userCharacterLiveUsageCountsMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>>();
			int num = updateData.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>> dictionary = userCharacterLiveUsageCountsMap;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				UserCharacterLiveUsageCount userCharacterLiveUsageCount = updateData[(nint)num3];
				if (!dictionary.Keys.Contains(userCharacterLiveUsageCount.characterId))
				{
					userCharacterLiveUsageCountsMap[userCharacterLiveUsageCount.characterId] = new global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>();
				}
				userCharacterLiveUsageCountsMap[userCharacterLiveUsageCount.characterId].Add(userCharacterLiveUsageCount);
				num = updateData.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public void UpdateComboCutin(UserMultiIngameCutins updateData)
		{
			if (updateData != null)
			{
				userMultiIngameCutins = updateData;
			}
		}

		private void UpdateLoginBonus(UserLoginBonus[] updateData)
		{
			if (updateData != null)
			{
				userLoginBonuses = updateData;
			}
		}

		private void UpdateGachaTicket(UserGachaTicket[] updateData)
		{
			if (updateData != null)
			{
				userGachaTickets = updateData;
			}
		}

		public void UpdateInherits(UserInherit updateDataIPass, UserPlatformInherit userDataAndroid, UserPlatformInherit userDataIOS)
		{
			if (updateDataIPass != null)
			{
				userInherit = updateDataIPass;
			}
			if (userDataAndroid != null)
			{
				userPlatformInheritAndroid = userDataAndroid;
			}
			if (userDataIOS != null)
			{
				userPlatformInheritIos = userDataIOS;
			}
		}

		private void UpdateEvent(UserEvent[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userEventMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEvent>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEvent userEvent = updateData[(nint)num];
				userEventMap.Add(userEvent.eventId, userEvent);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateEventItem(UserEventItem[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userEventItemMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventItem>();
			if (updateData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserEventItem userEventItem = updateData[(nint)num];
					userEventItemMap.Add(userEventItem.eventItemId, userEventItem);
					if (num2 + 1 >= updateData.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				global::CP.SystemUtility.SafeCallback(this.OnUpdateEventItem, updateData);
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(this.OnUpdateEventItem, updateData);
			}
		}

		private void UpdateEvenExchange(UserEventExchange[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userEventExchangeMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventExchange>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEventExchange userEventExchange = updateData[(nint)num];
				userEventExchangeMap.Add(userEventExchange.eventExchangeId, userEventExchange);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void UpdateEvenEpisodeStatus(UserEventEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userEventEpisodeStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventEpisodeStatus>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEventEpisodeStatus userEventEpisodeStatus = updateData[(nint)num];
				userEventEpisodeStatusMap.Add(userEventEpisodeStatus.episodeId, userEventEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateArchiveEventEpisodeStatus(UserArchiveEventEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			UserArchiveEventEpisodeStatuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveEventEpisodeStatus>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserArchiveEventEpisodeStatus userArchiveEventEpisodeStatus = updateData[(nint)num];
				UserArchiveEventEpisodeStatuses.Add(userArchiveEventEpisodeStatus.episodeId, userArchiveEventEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void UpdateUserEventBreakTime(UserEventBreakTime updateData)
		{
			if (updateData != null)
			{
				userEventBreakTime = updateData;
			}
		}

		public UserArchiveEventEpisodeStatus[] GetArchiveEventEpisodeStatuses()
		{
			return UserArchiveEventEpisodeStatuses?.Values.ToArray();
		}

		public global::System.Collections.Generic.List<int> GetArchiveEventEpisodeIdByStatus(string status)
		{
			if (UserArchiveEventEpisodeStatuses != null)
			{
				global::System.Collections.Generic.List<global::Sekai.UserArchiveEventEpisodeStatus> list = new global::System.Collections.Generic.List<global::Sekai.UserArchiveEventEpisodeStatus>();
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserArchiveEventEpisodeStatus> userArchiveEventEpisodeStatus in UserArchiveEventEpisodeStatuses)
				{
					if (userArchiveEventEpisodeStatus.Value.status == status)
					{
						list.Add(userArchiveEventEpisodeStatus.Value);
					}
				}
				return list.Select((UserArchiveEventEpisodeStatus e) => e.episodeId).ToList();
			}
			return null;
		}

		public UserArchiveEventEpisodeStatus GetArchiveEventEpisodeStatusByEpisodeId(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveEventEpisodeStatus> userArchiveEventEpisodeStatuses = UserArchiveEventEpisodeStatuses;
			if (userArchiveEventEpisodeStatuses != null)
			{
				if (!userArchiveEventEpisodeStatuses.ContainsKey(episodeId))
				{
					return null;
				}
				return UserArchiveEventEpisodeStatuses[episodeId];
			}
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserMusicVocal> GetUserMusicVocals(int musicId)
		{
			return _userMusicVocals?.GetValueOrDefault(musicId);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> GetUserMusicResults(int musicId)
		{
			global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>>> userMusicResults = _userMusicResults;
			global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> value;
			if (userMusicResults != null)
			{
				return (!userMusicResults.TryGetValue(musicId, out value)) ? null : value;
			}
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public UserMusicResult GetUserMusicResult(int musicId, string difficulty, string playType)
		{
			if (_userMusicResults != null)
			{
				global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> userMusicResults = GetUserMusicResults(musicId);
				if (userMusicResults == null)
				{
					return null;
				}
				if (global::System.Enum.TryParse<MusicDifficulty>(difficulty, out var result))
				{
					if (!userMusicResults.TryGetValue(result, out var value))
					{
						return null;
					}
					global::System.Collections.Generic.List<global::Sekai.UserMusicResult>.Enumerator enumerator = value.GetEnumerator();
					while (true)
					{
						bool flag;
						try
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							flag = enumerator.Current.playType == playType;
						}
						catch (global::System.Exception ex)
						{
							enumerator.Dispose();
							if (ex == null)
							{
								return null;
							}
							throw;
						}
						if (!flag)
						{
							continue;
						}
						((global::System.Collections.Generic.List<global::Sekai.UserMusicResult>.Enumerator)enumerator).Dispose();
						return enumerator.Current;
					}
					enumerator.Dispose();
					return null;
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "難易度の種別が不正です > " + difficulty);
				return null;
			}
			return null;
		}

		private void UpdateMultiLivePenalty(UserMultiLivePenalty updateData)
		{
			if (updateData != null)
			{
				multiLivePenalty = updateData;
			}
		}

		

		private void UpdateBillingRefund(global::System.Collections.Generic.List<global::Sekai.UserBillingRefund> updateDatas)
		{
			global::System.Collections.Generic.List<global::Sekai.UserBillingRefund> list;
			if (!updateDatas.IsNullOrEmpty())
			{
				list = updateDatas;
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::Sekai.UserBillingRefund>();
				UserBillingRefund userBillingRefund = new UserBillingRefund();
				
				list.Add(userBillingRefund);
			}
			UserBillingRefunds = list;
		}

		private void UpdateStreamingLiveTickets(UserStreamingLiveTicket[] streamingLiveTickets)
		{
			global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket> streamingLiveTickets2;
			if (streamingLiveTickets != null)
			{
				streamingLiveTickets2 = ((!streamingLiveTickets.IsNullOrEmpty()) ? new global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>(streamingLiveTickets) : new global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>());
			}
			else
			{
				if (StreamingLiveTickets != null)
				{
					return;
				}
				streamingLiveTickets2 = new global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>();
			}
			StreamingLiveTickets = streamingLiveTickets2;
		}

		private void UpdateVirtualLivePamphlets(UserVirtualLivePamphlet[] virtualLivePamphlets)
		{
			global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet> virtualLivePamphlets2;
			if (virtualLivePamphlets != null)
			{
				virtualLivePamphlets2 = new global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet>(virtualLivePamphlets);
			}
			else
			{
				if (VirtualLivePamphlets != null)
				{
					return;
				}
				virtualLivePamphlets2 = new global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet>();
			}
			VirtualLivePamphlets = virtualLivePamphlets2;
		}

		private void UpdateUserUsedStreamingLiveTickets(UserUsedStreamingLiveTickets[] userUsedVirtualLiveTicketsArray)
		{
			if (userUsedVirtualLiveTicketsArray != null)
			{
				UsedStreamingLiveTickets = userUsedVirtualLiveTicketsArray.ToList();
			}
			else if (UsedStreamingLiveTickets == null)
			{
				UsedStreamingLiveTickets = new global::System.Collections.Generic.List<global::Sekai.UserUsedStreamingLiveTickets>();
			}
		}

		private void UpdateUserFriends(UserFriend[] friends)
		{
			if (friends == null)
			{
				return;
			}
			try
			{
				userFriends = new global::System.Collections.Generic.List<global::Sekai.UserFriend>(friends);
				this.OnUpdateFriend?.Invoke();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void UpdateUserBlockList(UserBlockData[] updateData)
		{
			if (updateData != null)
			{
				UserBlockList = new global::System.Collections.Generic.List<global::Sekai.UserBlockData>(updateData);
			}
		}

		

		

		

		private void UpdateMusicAchievements(UserMusicAchievement[] achievements)
		{
			if (achievements == null && userMusicAchievements == null)
			{
				userMusicAchievements = new global::System.Collections.Generic.List<global::Sekai.UserMusicAchievement>();
			}
			else if (achievements != null)
			{
				userMusicAchievements = new global::System.Collections.Generic.List<global::Sekai.UserMusicAchievement>(achievements);
				this.OnUpdateUserMusic?.Invoke();
			}
		}

		private void UpdateViewableAppeal(ViewableAppeal updateData)
		{
			if (updateData != null)
			{
				viewableAppeal = updateData;
			}
		}

		private void UpdateGachaWish(UserGachaWish[] updateData)
		{
			if (updateData != null)
			{
				userGachaWishes = new global::System.Collections.Generic.List<global::Sekai.UserGachaWish>(updateData);
			}
		}

		private void UpdateUserBoostGranteds(UserBoostGranted[] updateData)
		{
			if (updateData != null)
			{
				userBoostGranteds = new global::System.Collections.Generic.List<global::Sekai.UserBoostGranted>(updateData);
			}
		}

		private void UpdateUserBoostReceivables(UserBoostReceivables[] updateData)
		{
			if (updateData != null)
			{
				userBoostReceivables = new global::System.Collections.Generic.List<global::Sekai.UserBoostReceivables>(updateData);
			}
		}

		private void UpdateUserBoostReceived(UserBoostReceived updateData)
		{
			if (updateData != null)
			{
				userBoostReceived = updateData;
			}
		}

		private void UpdatePanelMissionCampaign(UserPanelMissionCampaign[] updateData)
		{
			if (updateData != null)
			{
				userPanelMissionCampaigns = new global::System.Collections.Generic.List<global::Sekai.UserPanelMissionCampaign>(updateData);
			}
		}

		private void UpdatePanelMissionSheet(UserPanelMissionSheet[] updateData)
		{
			if (updateData != null)
			{
				userPanelMissionSheets = updateData;
				UpdatePanelMissionCampaign(CreateUserPanelMissionCampaigns(userPanelMissionSheets));
			}
		}

		private void UpdatePanelMission(UserPanelMission[] updateData)
		{
			if (updateData != null)
			{
				userPanelMissions = updateData;
			}
		}

		private void UpdatePanelMissionAchievedElement(UserPanelMissionAchievedElement[] updateData)
		{
			if (updateData != null)
			{
				userPanelMissionAchievedElements = updateData;
				UpdateUserPanelMissions(userPanelMissions, userPanelMissionAchievedElements);
			}
		}

		private UserPanelMissionCampaign[] CreateUserPanelMissionCampaigns(UserPanelMissionSheet[] userPanelMissionSheets)
		{
			global::System.Collections.Generic.List<global::Sekai.UserPanelMissionCampaign> list = new global::System.Collections.Generic.List<global::Sekai.UserPanelMissionCampaign>();
			if (userPanelMissionSheets.IsNullOrEmpty())
			{
				return global::System.Array.Empty<UserPanelMissionCampaign>();
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserPanelMissionSheet[]> item in (from sheet in userPanelMissionSheets
				group sheet by sheet.panelMissionCampaignId).ToDictionary((global::System.Linq.IGrouping<int, global::Sekai.UserPanelMissionSheet> group) => group.Key, (global::System.Linq.IGrouping<int, global::Sekai.UserPanelMissionSheet> group) => group.ToArray()))
			{
				UserPanelMissionCampaign userPanelMissionCampaign = new UserPanelMissionCampaign();
				userPanelMissionCampaign.userPanelMissionSheets = item.Value;
				userPanelMissionCampaign.panelMissionCampaignId = item.Key;
				list.Add(userPanelMissionCampaign);
			}
			return list.ToArray();
		}

		private void UpdateUserPanelMissions(UserPanelMission[] userPanelMissions, UserPanelMissionAchievedElement[] userPanelMissionAchievedElements)
		{
			if (userPanelMissions == null || userPanelMissionAchievedElements == null || userPanelMissions.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				if ((uint)num >= (uint)userPanelMissions.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				UserPanelMission mission = userPanelMissions[(nint)num];
				mission.userPanelMissionAchievedElements = userPanelMissionAchievedElements.Where((UserPanelMissionAchievedElement element) =>
				{
					UserPanelMission userPanelMission = mission;
					return element.panelMissionId == userPanelMission.panelMissionId;
				}).ToArray();
				if (num + 1L >= userPanelMissions.Length)
				{
					break;
				}
				num++;
			}
		}

		private void UpdateAutoLive(UserAutoLive updateData)
		{
			if (updateData != null)
			{
				autoLive = updateData;
			}
		}

		public void UpdateUserActionSets(UserActionSet[] updateData)
		{
			if (updateData != null)
			{
				userActionSets = updateData;
			}
		}

		public UserAutoLive GetUserAutoLive()
		{
			return autoLive;
		}

		public global::System.Collections.Generic.List<global::Sekai.UserGachaWish> GetUserGachaWishList()
		{
			return userGachaWishes;
		}

		public global::System.Collections.Generic.List<global::Sekai.UserCategorizedGachaWish> GetUserCategorizedGachaWishList()
		{
			return userCategorizedGachaWishes;
		}

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserGachaSelectCharacter> GetUserGachaSelectCharacterList()
		{
			return userGachaSelectCharacters;
		}

		public global::Sekai.ApiData.UserGachaSelectCharacter GetUserGachaSelectCharacterByGachaId(int gachaId)
		{
			return userGachaSelectCharacters?.FirstOrDefault((global::Sekai.ApiData.UserGachaSelectCharacter x) => x.gachaId == gachaId);
		}

		public void UpdateColorfulPass(UserColorfulPassReceiveResponse response)
		{
			UserColorfulPass userColorfulPass = response?.userColorfulPass;
			if (userColorfulPass == null)
			{
				userColorfulPass = new UserColorfulPass();
			}
			colorfulPass = userColorfulPass;
		}

		private void UpdateCustomProfile(global::Sekai.CustomProfile.UserCustomProfile[] profiles, global::Sekai.CustomProfile.UserCustomProfileCard[] cards, global::Sekai.CustomProfile.UserCustomProfileResource[] resources, global::Sekai.CustomProfile.UserCustomProfileResourceUsages[] resourceUsages)
		{
			if (profiles != null)
			{
				userCustomProfiles = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfile>(profiles);
			}
			else if (userCustomProfiles == null)
			{
				userCustomProfiles = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfile>();
			}
			if (cards != null)
			{
				userCustomProfileCards = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCard>(cards);
			}
			else if (userCustomProfileCards == null)
			{
				userCustomProfileCards = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCard>();
			}
			if (resources != null)
			{
				userCustomProfileResources = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>(resources);
			}
			else if (userCustomProfileResources == null)
			{
				userCustomProfileResources = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>();
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResourceUsages> list;
			if (resourceUsages != null)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResourceUsages>(resourceUsages);
			}
			else
			{
				if (userCustomProfileResourceUsages != null)
				{
					return;
				}
				list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResourceUsages>();
			}
			userCustomProfileResourceUsages = list;
		}

		private void UpdateUnprocessedOrder(UserUnprocessedOrder[] updateData)
		{
			if (updateData != null)
			{
				unprocessedOrders = updateData;
			}
		}

		private void UpdateUserCustomProfileGacha(UserCustomProfileGacha[] updateData)
		{
			if (updateData != null)
			{
				UserCustomProfileGachas = updateData;
			}
		}

		private void UpdateUserFriendInvitationCampaign(UserFriendInvitationCampaign[] updateData)
		{
			if (updateData != null)
			{
				userFriendInvitationCampaign = updateData;
			}
		}

		private void UpdateUserFriendInvitationCampaignMissionRewardCounts(UserFriendInvitationCampaignMissionRewardCounts[] updateData)
		{
			if (updateData != null)
			{
				userFriendInvitationCampaignMissionRewardCounts = updateData;
			}
		}

		private void UpdateUserWorldBlooms(global::Sekai.ApiData.UserWorldBloom[] userWorldBlooms)
		{
			if (userWorldBlooms != null)
			{
				this.userWorldBlooms = userWorldBlooms;
			}
		}

		private void UpdateUserWorldBloomSupportDecks(global::Sekai.ApiData.UserWorldBloomSupportDeck[] userWorldBloomSupportDecks)
		{
			if (userWorldBloomSupportDecks != null)
			{
				this.userWorldBloomSupportDecks = userWorldBloomSupportDecks;
			}
		}

		

		public void UpdateUserInvitation(global::System.Collections.Generic.List<global::Sekai.UserInvitation> updateData)
		{
			UserInvitations = updateData;
			this.OnUpdateUserInvitation?.Invoke();
		}

		public void DeleteUserInvitation(string invitationId)
		{
			global::System.Collections.Generic.List<global::Sekai.UserInvitation> list = UserInvitations;
			if (list == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (num >= list.Count)
				{
					return;
				}
				if (list[num].invitationId == invitationId)
				{
					break;
				}
				list = UserInvitations;
				num++;
			}
			UserInvitations.RemoveAt(num);
			this.OnUpdateUserInvitation?.Invoke();
		}

		public void UpdateuserPreliminaryTournamentLiveResult(UserPreliminaryTournamentLiveResult[] data)
		{
			if (data != null)
			{
				userPreliminaryTournamentLiveResults = data;
			}
		}

		public void UpdateUserRankMatchSeason(UserRankMatchSeason[] data)
		{
			if (data != null)
			{
				userRankMatchSeason = data;
				if (userRankMatchSeason == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
		}

		

		public void UpdateUserPaidVirtualLive(UserPaidVirtualLive data)
		{
			if (data != null)
			{
				userPaidVirtualLives = data;
			}
		}

		public void UpdateUserPaidVirtualLiveShopItem(UserPaidVirtualLiveShopItem data)
		{
			if (data != null)
			{
				userPaidVirtualLiveShopItems = data;
			}
		}

		public void UpdateUserPaidVirtualLiveStatus(UserPaidVirtualLiveStatus[] data)
		{
			if (data != null)
			{
				userPaidVirtualLiveStatuses = data;
			}
		}

		public void UpdateUserEventArchiveCompleteReadRewards(UserEventArchiveCompleteReadReward[] data)
		{
			if (data != null)
			{
				userEventArchiveCompleteReadRewards = data;
			}
		}

		public void UpdateUserBeginnerMissionBehavior(UserBeginnerMissionBehavior data)
		{
			if (data != null)
			{
				userBeginnerMissionBehavior = data;
			}
		}

		public void UpdateUserStoryMission(UserStoryMission data)
		{
			if (data != null)
			{
				userStoryMission = data;
			}
		}

		public void UpdateUserAdRewards(UserAdReward[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserAdReward> list = userAdRewards;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
			else
			{
				userAdRewards = new global::System.Collections.Generic.List<global::Sekai.UserAdReward>();
			}
			int num = updateData.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::Sekai.UserAdReward> list2 = userAdRewards;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				list2.Add(updateData[(nint)num2]);
				int num4 = updateData.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		private void UpdateUserPlatforms(global::System.Collections.Generic.List<global::Sekai.UserPlatforms> userPlatforms)
		{
			if (userPlatforms != null)
			{
				_userPlatforms = userPlatforms;
			}
		}

		public void UpdateUserAdReward(UserAdReward updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserAdReward> list = userAdRewards;
			if (list != null)
			{
				int num = list.FindIndex((UserAdReward obj) =>
				{
					UserAdReward userAdReward = updateData;
					return obj.id == userAdReward.id;
				});
				global::System.Collections.Generic.List<global::Sekai.UserAdReward> list2 = userAdRewards;
				if (num != -1)
				{
					list2[num].lastPlayStartAt = updateData.lastPlayStartAt;
					userAdRewards[num].lastRewardedAt = updateData.lastRewardedAt;
					userAdRewards[num].dailyCount = updateData.dailyCount;
					userAdRewards[num].UpdateDateTime();
				}
				else
				{
					list2.Add(updateData);
				}
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.UserAdReward> list3 = (userAdRewards = new global::System.Collections.Generic.List<global::Sekai.UserAdReward>());
				global::System.Collections.Generic.List<global::Sekai.UserAdReward> list4 = userAdRewards;
				list3.Add(updateData);
			}
		}

		public UserAdReward GetUserAdReward(int id)
		{
			if (userAdRewards.IsNullOrEmpty())
			{
				return null;
			}
			return userAdRewards.FirstOrDefault((UserAdReward master) => master.id == id);
		}

		public void UpdateAll(SuiteUser updateData, bool isMysekaiForceReloadEnabled = true)
		{
			if (updateData == null)
			{
				return;
			}
			UserBoostReceived userBoostReceived = updateData.userBoostReceived;
			if (userBoostReceived != null)
			{
				this.userBoostReceived = userBoostReceived;
			}
			// SekaiMV: the crop removed this call with Boost (live energy); restored without the boost argument.
			UpdateUserInformation(updateData.userRegistration, updateData.userGamedata, updateData.userChargedCurrency);
			UpdateRefreshableTypes(updateData.refreshableTypes);
			UserTutorial userTutorial = updateData.userTutorial;
			if (userTutorial != null)
			{
				Tutorial = userTutorial;
			}
			UserConfig userConfig = updateData.userConfig;
			if (userConfig != null)
			{
				UserConfig = userConfig;
			}
			UpdateAreaList(updateData.userAreas);
			UpdateCardList(updateData.userCards);
			UpdateBondList(updateData.userBonds);
			UpdateDeckList(updateData.userDecks);
			UpdateMusicList(updateData.userMusics);
			UpdateMusicResults(updateData.userMusicResults);
			UpdateMusicVocals(updateData.userMusicVocals);
			UpdateShopList(updateData.userShops);
			UpdatePracticeTicketList(updateData.userPracticeTickets);
			UpdateSkillPracticeTicketList(updateData.userSkillPracticeTickets);
			UserMaterial[] userMaterials = updateData.userMaterials;
			if (userMaterials != null)
			{
				materialList = userMaterials;
			}
			global::Sekai.ApiData.UserVirtualItem[] userVirtualItems = updateData.userVirtualItems;
			if (userVirtualItems != null)
			{
				virtualItemList = userVirtualItems;
			}
			UpdateGachas(updateData.userGachas);
			UpdateGachaBonusPoints(updateData.userGachaBonusPoints);
			UpdateUnitEpisodeStatus(updateData.userUnitEpisodeStatuses);
			UpdateSpecialEpisodeStatus(updateData.userSpecialEpisodeStatuses);
			UpdateCharacterProfileEpisodeStatus(updateData.userCharacterProfileEpisodeStatuses);
			UpdateUnitList(updateData.userUnits);
			global::System.Collections.Generic.List<global::Sekai.UserPresentData> userPresents = updateData.userPresents;
			if (userPresents != null)
			{
				presents = userPresents;
			}
			UserTopic[] unreadUserTopics = updateData.unreadUserTopics;
			if (unreadUserTopics != null)
			{
				unreadTopics = unreadUserTopics;
			}
			UserHomeBanner[] userHomeBanners = updateData.userHomeBanners;
			if (userHomeBanners != null)
			{
				homeBanners = userHomeBanners;
			}
			UpdateMaterialExchanges(updateData.userMaterialExchanges);
			UpdateGachaCeilExchanges(updateData.userGachaCeilExchanges);
			UpdateGachaCeilItems(updateData.userGachaCeilItems);
			UpdateGachaCeilExchangeSubstituteCosts(updateData.userGachaCeilExchangeSubstituteCosts);
			UserGiftGachaWish[] array = updateData.userGiftGachaWishes;
			if (array != null)
			{
				userGiftGachaWishes = array;
			}
			UpdateUserCategorizedGachaWish(updateData.userCategorizedGachaWishes);
			UpdateUserGachaSelectCharacter(updateData.userGachaSelectCharacters);
			UserMusicMyList[] userMusicMyList = updateData.userMusicMyList;
			if (userMusicMyList != null)
			{
				UserMusicMyList = userMusicMyList;
			}
			UpdateUserGachaFreeResources(updateData.userGachaFreeResources);
			UpdateUserOfflineEvents(updateData.userOfflineEvents);
			UserBoostItem[] userBoostItems = updateData.userBoostItems;
			if (userBoostItems != null)
			{
				boostItemList = userBoostItems;
			}
			UpdateStamps(updateData.userStamps);
			UpdateFavoriteStampTabs(updateData.UserStampFavoriteTabs);
			UpdateFavoriteStamps(updateData.userStampFavorites);
			UserCharacterCostume3D[] userCharacterCostume3ds = updateData.userCharacterCostume3ds;
			if (userCharacterCostume3ds != null)
			{
				characterCostume3DList = userCharacterCostume3ds;
			}
			UpdateCostume3DStatuses(updateData.userCostume3dStatuses);
			UpdateCostume3DShopItems(updateData.userCostume3dShopItems);
			UpdateCharacters(updateData.userCharacters);
			UpdateCharacterMission(updateData.userCharacterMissions);
			UpdateMissionStatus(updateData.userMissionStatuses);
			UpdateCharacterMissionStatus(updateData.userCharacterMissionStatuses);
			UpdateNormalMission(updateData.userNormalMissions);
			UpdateBeginnerMission(updateData.userBeginnerMissions);
			UpdateBeginnerMissionV2(updateData.userBeginnerMissionV2s);
			UpdateLiveMission(updateData.userLiveMissions);
			UpdateHonorMission(updateData.userHonorMissions);
			UpdateEventMission(updateData.userEventMissions);
			UserFixCostume[] array2 = updateData.userFixCostumes;
			if (array2 != null)
			{
				userFixCostumes = array2;
			}
			UpdateHonor(updateData.userHonors);
			UpdateBondsHonor(updateData.userBondsHonors);
			UpdateBondsHonorWord(updateData.userBondsHonorWords);
			UpdateHonorBackground(updateData.userHonorBackgrounds);
			UpdateHonorWord(updateData.userHonorWords);
			UpdateProfileHonor(updateData.userProfileHonors);
			UserProfile userProfile = updateData.userProfile;
			if (userProfile != null)
			{
				profile = userProfile;
			}
			UpdateChallengeLiveStatus(updateData.userChallengeLivePlayStatuses);
			UpdateChallengeLiveSoloDeck(updateData.userChallengeLiveSoloDecks);
			UpdateChallengeLiveSoloStage(updateData.userChallengeLiveSoloStages);
			UpdateChallengeLiveSoloResult(updateData.userChallengeLiveSoloResults);
			UpdateChallengeLiveSoloHighScoreReward(updateData.userChallengeLiveSoloHighScoreRewards);
			UserChallengeLivePlayDay userChallengeLivePlayDay = updateData.userChallengeLivePlayDay;
			if (userChallengeLivePlayDay != null)
			{
				this.userChallengeLivePlayDay = userChallengeLivePlayDay;
			}
			UpdateVirtualShops(updateData.userVirtualShops);
			UpdateVirtualLiveScheduleStatus(updateData.userVirtualLiveScheduleStatuses);
			UpdateVirtualLiveBeginnerScheduleStatus(updateData.userVirtualLiveBeginnerScheduleStatuses);
			UpdateArchiveVirtualLiveStatus(updateData.userArchiveVirtualLiveStatuses);
			UpdateVirtualLiveReward(updateData.userVirtualLiveRewards);
			UserAvatar userAvatar = updateData.userAvatar;
			if (userAvatar != null)
			{
				avatar = userAvatar;
			}
			UserAvatarCostume[] userAvatarCostumes = updateData.userAvatarCostumes;
			if (userAvatarCostumes != null)
			{
				avatarCostumes = userAvatarCostumes;
			}
			UserAvatarAccessory[] userAvatarAccessories = updateData.userAvatarAccessories;
			if (userAvatarAccessories != null)
			{
				avatarAccessories = userAvatarAccessories;
			}
			UserAvatarSkinColor[] userAvatarSkinColors = updateData.userAvatarSkinColors;
			if (userAvatarSkinColors != null)
			{
				avatarSkinColors = userAvatarSkinColors;
			}
			UserAvatarCoordinate[] userAvatarCoordinates = updateData.userAvatarCoordinates;
			if (userAvatarCoordinates != null)
			{
				avatarCoordinates = userAvatarCoordinates;
			}
			UserAvatarMotion[] userAvatarMotions = updateData.userAvatarMotions;
			if (userAvatarMotions != null)
			{
				avatarMotions = userAvatarMotions;
			}
			UserAvatarMotionFavorite[] userAvatarMotionFavorites = updateData.userAvatarMotionFavorites;
			if (userAvatarMotionFavorites != null)
			{
				avatarMotionFavorites = userAvatarMotionFavorites;
			}
			UserPenlight[] userPenlights = updateData.userPenlights;
			if (userPenlights != null)
			{
				penlights = userPenlights;
			}
			UserLoginBonus[] array3 = updateData.userLoginBonuses;
			if (array3 != null)
			{
				userLoginBonuses = array3;
			}
			UserGachaTicket[] array4 = updateData.userGachaTickets;
			if (array4 != null)
			{
				userGachaTickets = array4;
			}
			UpdateReleaseConditions(updateData.userReleaseConditions);
			newReleaseConditions = updateData.newReleaseConditions;
			UpdateOneTimeBehaviors(updateData.userOneTimeBehaviors);
			UpdateCharacterLiveUsageCounts(updateData.userCharacterLiveUsageCounts);
			UpdateInherits(updateData.userInherit, updateData.userPlatformInheritAndroid, updateData.userPlatformInheritIos);
			UserMultiLivePenalty userMultiLivePenalty = updateData.userMultiLivePenalty;
			if (userMultiLivePenalty != null)
			{
				multiLivePenalty = userMultiLivePenalty;
			}
			UpdatePanelMissionSheet(updateData.userPanelMissionSheets);
			UserPanelMission[] array5 = updateData.userPanelMissions;
			if (array5 != null)
			{
				userPanelMissions = array5;
			}
			UpdatePanelMissionAchievedElement(updateData.userPanelMissionAchievedElements);
			UserAutoLive userAutoLive = updateData.userAutoLive;
			if (userAutoLive != null)
			{
				autoLive = userAutoLive;
			}
			UpdateGachaWish(updateData.userGachaWishes);
			UpdateMusicAchievements(updateData.userMusicAchievements);
			ViewableAppeal viewableAppeal = updateData.viewableAppeal;
			if (viewableAppeal != null)
			{
				this.viewableAppeal = viewableAppeal;
			}
			UserActionSet[] array6 = updateData.userActionSets;
			if (array6 != null)
			{
				userActionSets = array6;
			}
			UpdateUserColorfulPassV2(updateData.userColorfulPassV2);
			UpdateUserFriends(updateData.userFriends);
			UpdateUserBlockList(updateData.userBlocks);
			UpdateEvent(updateData.userEvents);
			UpdateEventItem(updateData.userEventItems);
			UpdateEvenExchange(updateData.userEventExchanges);
			UpdateEvenEpisodeStatus(updateData.userEventEpisodeStatuses);
			UpdateArchiveEventEpisodeStatus(updateData.userArchiveEventEpisodeStatuses);
			UserEventBreakTime userEventBreakTime = updateData.userEventBreakTime;
			if (userEventBreakTime != null)
			{
				this.userEventBreakTime = userEventBreakTime;
			}
			
			
			
			UpdateUserBoostGranteds(updateData.userBoostGranteds);
			UpdateUserBoostReceivables(updateData.userBoostReceivables);
			UpdateCustomProfile(updateData.userCustomProfiles, updateData.userCustomProfileCards, updateData.userCustomProfileResources, updateData.userCustomProfileResourceUsages);
			
			UpdateBillingRefund(updateData.userBillingRefunds);
			UpdateStreamingLiveTickets(updateData.userStreamingLiveTickets);
			UpdateVirtualLivePamphlets(updateData.userVirtualLivePamphlets);
			UpdateUserUsedStreamingLiveTickets(updateData.userUsedStreamingLiveTickets);
			UserUnprocessedOrder[] userUnprocessedOrders = updateData.userUnprocessedOrders;
			if (userUnprocessedOrders != null)
			{
				unprocessedOrders = userUnprocessedOrders;
			}
			UserCustomProfileGacha[] userCustomProfileGachas = updateData.userCustomProfileGachas;
			if (userCustomProfileGachas != null)
			{
				UserCustomProfileGachas = userCustomProfileGachas;
			}
			UserFriendInvitationCampaign[] userFriendInvitationCampaigns = updateData.userFriendInvitationCampaigns;
			if (userFriendInvitationCampaigns != null)
			{
				userFriendInvitationCampaign = userFriendInvitationCampaigns;
			}
			UserFriendInvitationCampaignMissionRewardCounts[] array7 = updateData.userFriendInvitationCampaignMissionRewardCounts;
			if (array7 != null)
			{
				userFriendInvitationCampaignMissionRewardCounts = array7;
			}
			
			
			UserPreliminaryTournamentLiveResult[] array8 = updateData.userPreliminaryTournamentLiveResults;
			if (array8 != null)
			{
				userPreliminaryTournamentLiveResults = array8;
			}
			UpdateUserRankMatchSeason(updateData.userRankMatchSeasons);
			
			
			UserPaidVirtualLive userPaidVirtualLive = updateData.userPaidVirtualLives;
			if (userPaidVirtualLive != null)
			{
				userPaidVirtualLives = userPaidVirtualLive;
			}
			UserPaidVirtualLiveShopItem userPaidVirtualLiveShopItem = updateData.userPaidVirtualLiveShopItems;
			if (userPaidVirtualLiveShopItem != null)
			{
				userPaidVirtualLiveShopItems = userPaidVirtualLiveShopItem;
			}
			UserPaidVirtualLiveStatus[] array9 = updateData.userPaidVirtualLiveStatuses;
			if (array9 != null)
			{
				userPaidVirtualLiveStatuses = array9;
			}
			UserEventArchiveCompleteReadReward[] array10 = updateData.userEventArchiveCompleteReadRewards;
			if (array10 != null)
			{
				userEventArchiveCompleteReadRewards = array10;
			}
			global::Sekai.StoryFavorite.UserStoryFavorite[] array11 = updateData.userStoryFavorites;
			if (array11 != null)
			{
				userStoryFavorites = array11;
			}
			UserBookmarkedStory[] array12 = updateData.userBookmarkedStories;
			if (array12 != null)
			{
				userBookmarkedStories = array12;
			}
			UserBeginnerMissionBehavior userBeginnerMissionBehavior = updateData.userBeginnerMissionBehavior;
			if (userBeginnerMissionBehavior != null)
			{
				this.userBeginnerMissionBehavior = userBeginnerMissionBehavior;
			}
			global::Sekai.ApiData.UserWorldBloomSupportDeck[] array13 = updateData.userWorldBloomSupportDecks;
			if (array13 != null)
			{
				userWorldBloomSupportDecks = array13;
			}
			global::Sekai.ApiData.UserWorldBloom[] array14 = updateData.userWorldBlooms;
			if (array14 != null)
			{
				userWorldBlooms = array14;
			}
			global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice = updateData.userLiveCharacterArchiveVoice;
			if (userLiveCharacterArchiveVoice != null)
			{
				UserLiveCharacterArchiveVoice = userLiveCharacterArchiveVoice;
			}
			global::Sekai.ApiData.UserSerialCodeItem[] userSerialCodeItems = updateData.userSerialCodeItems;
			if (userSerialCodeItems != null)
			{
				_userSerialCodeItems = userSerialCodeItems;
			}
			global::Sekai.ApiData.UserRateChoiceGachaWish[] userRateChoiceGachaWishes = updateData.userRateChoiceGachaWishes;
			if (userRateChoiceGachaWishes != null)
			{
				_userRateChoiceGachaWishes = userRateChoiceGachaWishes;
			}
			global::Sekai.ApiData.UserMysekaiMaterialPossession userMysekaiMaterialPossession = updateData.userMysekaiMaterialPossession;
			if (userMysekaiMaterialPossession != null)
			{
				UserMysekaiMaterialPossession = userMysekaiMaterialPossession;
			}
			global::Sekai.ApiData.UserMysekaiMaterial[] userMysekaiMaterials = updateData.userMysekaiMaterials;
			if (userMysekaiMaterials != null)
			{
				UserMysekaiMaterials = userMysekaiMaterials;
			}
			global::Sekai.ApiData.UserMysekaiTreasureBox[] userMysekaiTreasureBoxes = updateData.userMysekaiTreasureBoxes;
			if (userMysekaiTreasureBoxes != null)
			{
				UserMysekaiTreasureBoxes = userMysekaiTreasureBoxes;
			}
			UpdateUserMysekaiBlueprint(updateData.userMysekaiBlueprints);
			global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount[] userMysekaiBlueprintLendCraftCounts = updateData.userMysekaiBlueprintLendCraftCounts;
			if (userMysekaiBlueprintLendCraftCounts != null)
			{
				UserMysekaiBlueprintLendCraftCounts = userMysekaiBlueprintLendCraftCounts;
			}
			global::Sekai.ApiData.UserMysekaiItem[] userMysekaiItems = updateData.userMysekaiItems;
			if (userMysekaiItems != null)
			{
				UserMysekaiItems = userMysekaiItems;
			}
			global::Sekai.ApiData.UserMysekaiTool[] userMysekaiTools = updateData.userMysekaiTools;
			if (userMysekaiTools != null)
			{
				UserMysekaiTools = userMysekaiTools;
			}
			global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures = updateData.userMysekaiFixtures;
			if (userMysekaiFixtures != null)
			{
				UserMysekaiFixtures = userMysekaiFixtures;
			}
			global::Sekai.ApiData.UserMysekaiCanvas[] userMysekaiCanvases = updateData.userMysekaiCanvases;
			if (userMysekaiCanvases != null)
			{
				UserMysekaiCanvases = userMysekaiCanvases;
			}
			global::Sekai.ApiData.UserMysekaiHarvestMap[] userMysekaiHarvestMaps = updateData.userMysekaiHarvestMaps;
			if (userMysekaiHarvestMaps != null)
			{
				UserMysekaiHarvestMaps = userMysekaiHarvestMaps;
			}
			UpdateUserMysekaiGamedata(updateData.userMysekaiGamedata);
			global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina = updateData.userMysekaiStamina;
			if (userMysekaiStamina != null)
			{
				UserMysekaiStamina = userMysekaiStamina;
			}
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] userMysekaiSiteHousingLayouts = updateData.userMysekaiSiteHousingLayouts;
			if (userMysekaiSiteHousingLayouts != null)
			{
				UserMysekaiSiteHousingLayouts = userMysekaiSiteHousingLayouts;
			}
			global::Sekai.ApiData.UserMysekaiGate[] userMysekaiGates = updateData.userMysekaiGates;
			if (userMysekaiGates != null)
			{
				UserMysekaiGates = userMysekaiGates;
			}
			global::Sekai.ApiData.UserMysekaiGateSkin userMysekaiGateSkin = updateData.userMysekaiGateSkin;
			if (userMysekaiGateSkin != null)
			{
				UserMysekaiGateSkin = userMysekaiGateSkin;
			}
			global::Sekai.ApiData.UserMysekaiGateCharacter[] userMysekaiGateCharacters = updateData.userMysekaiGateCharacters;
			if (userMysekaiGateCharacters != null)
			{
				UserMysekaiGateCharacters = userMysekaiGateCharacters;
			}
			global::Sekai.ApiData.UserMysekaiGateCommonInfo userMysekaiGateCommonInfo = updateData.userMysekaiGateCommonInfo;
			if (userMysekaiGateCommonInfo != null)
			{
				UserMysekaiGateCommonInfo = userMysekaiGateCommonInfo;
			}
			global::Sekai.ApiData.UserMysekaiMusicRecord[] userMysekaiMusicRecords = updateData.userMysekaiMusicRecords;
			if (userMysekaiMusicRecords != null)
			{
				UserMysekaiMusicRecords = userMysekaiMusicRecords;
			}
			global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[] userMysekaiMusicPlayFixtureSettings = updateData.userMysekaiMusicPlayFixtureSettings;
			if (userMysekaiMusicPlayFixtureSettings != null)
			{
				UserMysekaiMusicPlayFixtureSettings = userMysekaiMusicPlayFixtureSettings;
			}
			global::Sekai.ApiData.UserMysekaiConvertSlot[] userMysekaiConvertSlots = updateData.userMysekaiConvertSlots;
			if (userMysekaiConvertSlots != null)
			{
				UserMysekaiConvertSlots = userMysekaiConvertSlots;
			}
			global::Sekai.ApiData.UserMysekaiConvertItemHistory[] userMysekaiConvertItemHistories = updateData.userMysekaiConvertItemHistories;
			if (userMysekaiConvertItemHistories != null)
			{
				UserMysekaiConvertItemHistories = userMysekaiConvertItemHistories;
			}
			global::Sekai.ApiData.UserMysekaiPhenomena[] userMysekaiPhenomenas = updateData.userMysekaiPhenomenas;
			if (userMysekaiPhenomenas != null)
			{
				UserMysekaiPhenomenas = userMysekaiPhenomenas;
			}
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot[] userMysekaiSiteHousingPresetSlots = updateData.userMysekaiSiteHousingPresetSlots;
			if (userMysekaiSiteHousingPresetSlots != null)
			{
				UserMysekaiSiteHousingPresetSlots = userMysekaiSiteHousingPresetSlots;
			}
			global::Sekai.ApiData.UserMysekaiPhotoDecoration[] userMysekaiPhotoDecorations = updateData.userMysekaiPhotoDecorations;
			if (userMysekaiPhotoDecorations != null)
			{
				UserMysekaiPhotoDecorations = userMysekaiPhotoDecorations;
			}
			global::Sekai.ApiData.UserMysekaiPhoto[] userMysekaiPhotos = updateData.userMysekaiPhotos;
			if (userMysekaiPhotos != null)
			{
				UserMysekaiPhotos = userMysekaiPhotos;
			}
			global::Sekai.ApiData.UserMysekaiNormalMissionSheet userMysekaiNormalMissionSheet = updateData.userMysekaiNormalMissionSheet;
			if (userMysekaiNormalMissionSheet != null)
			{
				UserMysekaiNormalMissionSheet = userMysekaiNormalMissionSheet;
			}
			UpdateMysekaiMission(updateData.userMysekaiNormalMissions);
			global::Sekai.ApiData.UserMysekaiVisitSetting userMysekaiVisitSetting = updateData.userMysekaiVisitSetting;
			if (userMysekaiVisitSetting != null)
			{
				UserMysekaiVisitSetting = userMysekaiVisitSetting;
			}
			global::Sekai.ApiData.UserMysekaiBlueprintShopItem[] userMysekaiBlueprintShopItems = updateData.userMysekaiBlueprintShopItems;
			if (userMysekaiBlueprintShopItems != null)
			{
				UserMysekaiBlueprintShopItems = userMysekaiBlueprintShopItems;
			}
			global::Sekai.ApiData.UserMysekaiShop[] userMysekaiShops = updateData.userMysekaiShops;
			if (userMysekaiShops != null)
			{
				UserMysekaiShops = userMysekaiShops;
			}
			global::Sekai.ApiData.UserMysekaiColorfulPass userMysekaiColorfulPass = updateData.userMysekaiColorfulPass;
			if (userMysekaiColorfulPass != null)
			{
				UserMysekaiColorfulPass = userMysekaiColorfulPass;
			}
			global::Sekai.ApiData.UserMysekaiReleaseElement[] userMysekaiReleaseElements = updateData.userMysekaiReleaseElements;
			if (userMysekaiReleaseElements != null)
			{
				UserMysekaiReleaseElements = userMysekaiReleaseElements;
			}
			global::Sekai.ApiData.UserMysekaiHousingCompetition[] userMysekaiHousingCompetitions = updateData.userMysekaiHousingCompetitions;
			if (userMysekaiHousingCompetitions != null)
			{
				UserMysekaiHousingCompetitions = userMysekaiHousingCompetitions;
			}
			global::Sekai.ApiData.UserMysekaiSystemFixtureAction[] userMysekaiSystemFixtureActions = updateData.userMysekaiSystemFixtureActions;
			if (userMysekaiSystemFixtureActions != null)
			{
				UserMysekaiSystemFixtureActions = userMysekaiSystemFixtureActions;
			}
			UpdateUserAdRewards(updateData.userAdRewards);
			global::System.Collections.Generic.List<global::Sekai.UserPlatforms> userPlatforms = updateData.userPlatforms;
			if (userPlatforms != null)
			{
				_userPlatforms = userPlatforms;
			}
			global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice2 = updateData.userLiveCharacterArchiveVoice;
			if (userLiveCharacterArchiveVoice2 != null)
			{
				UserLiveCharacterArchiveVoice = userLiveCharacterArchiveVoice2;
			}
			UserStoryMission userStoryMission = updateData.userStoryMission;
			if (userStoryMission != null)
			{
				this.userStoryMission = userStoryMission;
			}
			global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus[] array15 = updateData.userMysekaiFixtureGameCharacterPerformanceBonuses;
			if (array15 != null)
			{
				userMysekaiFixtureGameCharacterPerformanceBonuses = array15;
			}
			global::Sekai.ApiData.UserMysekaiCharacterTalk[] array16 = updateData.userMysekaiCharacterTalks;
			if (array16 != null)
			{
				userMysekaiCharacterTalks = array16;
			}
			global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames = updateData.userPlayerFrames;
			if (userPlayerFrames != null)
			{
				_userPlayerFrames = userPlayerFrames;
			}
			global::Sekai.ApiData.UserBirthdayParty[] array17 = updateData.userBirthdayParties;
			if (array17 != null)
			{
				userBirthdayParties = array17;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> userVirtualLiveTransitionItems = updateData.userVirtualLiveTransitionItems;
			if (userVirtualLiveTransitionItems != null)
			{
				_userVirtualLiveTransitionItems = userVirtualLiveTransitionItems;
			}
			UpdateUserVirtualLiveTotalCheerPointRewards(updateData.userVirtualLiveTotalCheerPointRewards);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> list = updateData.userCustomMusicScorePublisheds;
			if (list != null)
			{
				userCustomMusicScorePublisheds = list;
			}
			UpdateCustomMusicScoreBookmark(updateData.userCustomMusicScoreBookmarks);
			try
			{
				if (ScreenManager.ExistsInstance && ScreenManager.Instance.IsActiveScreen(MenuScreenType.InsertNoti))
				{
					if (updateData.userCharacterMissions != null)
					{
						
						
						
						
					}
					if (updateData.userNormalMissions != null)
					{
						
					}
					if (updateData.userBeginnerMissions != null)
					{
						
					}
					if (updateData.userBeginnerMissionV2s != null)
					{
						
					}
					if (updateData.userHonorMissions != null)
					{
						
					}
					if (updateData.userEventMissions != null)
					{
						
						
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				if (!isMysekaiForceReloadEnabled)
				{
					return;
				}
				goto IL_1eb8;
			}
			if (!isMysekaiForceReloadEnabled)
			{
				return;
			}
			IL_1eb8:
			IsForceAllReloadOnlyMysekai = true;
		}

		private void UpdateUserCharacterArchiveVoice(global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice)
		{
			if (userLiveCharacterArchiveVoice != null)
			{
				UserLiveCharacterArchiveVoice = userLiveCharacterArchiveVoice;
			}
		}

		public UserBondsHonor GetBondHonor(int bondsHonorID)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> dictionary = userBondsHonors;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(bondsHonorID))
				{
					return null;
				}
				return userBondsHonors[bondsHonorID];
			}
			return null;
		}

		public void SaveRankLiveJwtSecretKey(string ck)
		{
			RankLiveJwtSecretKey = ck;
		}

		

		public int GetEventStorySelectReturnData(bool dispose)
		{
			
			int result;
			{
				
				{
					result = 0;
				}
			}
			return result;
		}

		public MenuScreenType GetReturnScreenTypeFromMusicVideo()
		{
			
		 return default; }

		public UserGiftGachaWish GetUserGiftGachaWishByGachaId(int gachaId)
		{
			if (userGiftGachaWishes.IsNullOrEmpty())
			{
				return null;
			}
			return userGiftGachaWishes.FirstOrDefault((UserGiftGachaWish master) => master.gachaId == gachaId);
		}

		public UserActionSet[] GetUserActionSets()
		{
			if (userActionSets.IsNullOrEmpty())
			{
				return null;
			}
			return userActionSets;
		}

		public UserFriendInvitationCampaign GetUserFriendInvitationCampaign(int campaignId)
		{
			UserFriendInvitationCampaign userFriendInvitationCampaign;
			if (!this.userFriendInvitationCampaign.IsNullOrEmpty())
			{
				UserFriendInvitationCampaign[] array = this.userFriendInvitationCampaign;
				int num = array.Length;
				if (num < 1)
				{
					userFriendInvitationCampaign = null;
				}
				else
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						userFriendInvitationCampaign = array[(nint)num3];
						if (userFriendInvitationCampaign.id == campaignId)
						{
							break;
						}
						if (num != num2 + 1)
						{
							num3 = (uint)(num2 + 1);
							num2++;
							continue;
						}
						userFriendInvitationCampaign = null;
						break;
					}
				}
			}
			else
			{
				userFriendInvitationCampaign = null;
			}
			return userFriendInvitationCampaign;
		}

		public UserFriendInvitationCampaign[] GetUserFriendInvitationCampaign()
		{
			return userFriendInvitationCampaign;
		}

		public int GetUserFriendInvitationCampaignMissionRewardCount(int campaignGroupId, int countGroupId)
		{
			if (!this.userFriendInvitationCampaignMissionRewardCounts.IsNullOrEmpty())
			{
				UserFriendInvitationCampaignMissionRewardCounts[] array = this.userFriendInvitationCampaignMissionRewardCounts;
				int num = array.Length;
				if (num < 1)
				{
					return 0;
				}
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					UserFriendInvitationCampaignMissionRewardCounts userFriendInvitationCampaignMissionRewardCounts = array[(nint)num3];
					if (userFriendInvitationCampaignMissionRewardCounts.friendInvitationCampaignGroupId == campaignGroupId && userFriendInvitationCampaignMissionRewardCounts.countGroupId == countGroupId)
					{
						return userFriendInvitationCampaignMissionRewardCounts.count;
					}
					if (num == num2 + 1)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				return 0;
			}
			return 0;
		}

		public UserPanelMissionCampaign GetPanelMissionCampaign(int campainId)
		{
			if (userPanelMissionCampaigns.IsNullOrEmpty())
			{
				return null;
			}
			global::System.Collections.Generic.List<global::Sekai.UserPanelMissionCampaign>.Enumerator enumerator = userPanelMissionCampaigns.GetEnumerator();
			while (true)
			{
				try
				{
					if (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							throw new global::System.NullReferenceException();
						}
						goto IL_00bf;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						break;
					}
					throw;
				}
				enumerator.Dispose();
				break;
				IL_00bf:
				if (enumerator.Current.panelMissionCampaignId != campainId)
				{
					continue;
				}
				((global::System.Collections.Generic.List<global::Sekai.UserPanelMissionCampaign>.Enumerator)enumerator).Dispose();
				return enumerator.Current;
			}
			return null;
		}

		public void ChangeDummyPanelMissionData(int campainId, int index, UserPanelMissionSheet sheet)
		{
			UserPanelMissionCampaign userPanelMissionCampaign = GetPanelMissionCampaign(campainId);
			if (userPanelMissionCampaign == null)
			{
				userPanelMissionCampaign = new UserPanelMissionCampaign();
				userPanelMissionCampaign.panelMissionCampaignId = campainId;
				userPanelMissionCampaigns.Add(userPanelMissionCampaign);
			}
			if (userPanelMissionCampaign.userPanelMissionSheets.IsNullOrEmpty())
			{
				userPanelMissionCampaign.userPanelMissionSheets = new UserPanelMissionSheet[global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMission(campainId).selectableLimit];
			}
			UserPanelMissionSheet[] array = userPanelMissionCampaign.userPanelMissionSheets;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (sheet != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(sheet)) ? null : sheet) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[index] = sheet;
			}
			else
			{
				array[index] = sheet;
			}
		}

		public UserMusicMyList GetMusicMyListData(int listId)
		{
			if (UserMusicMyList.IsNullOrEmpty())
			{
				return null;
			}
			return UserMusicMyList.FirstOrDefault((UserMusicMyList master) => master.listNo == listId);
		}

		public bool HasUserPaidVirtualLive(int paidVirtualLiveId)
		{
			return userPaidVirtualLives?.paidVirtualLiveIds.Contains(paidVirtualLiveId) ?? false;
		}

		public UserPaidVirtualLiveStatus GetUserPaidVirtualLiveStatus(int paidVirtualLiveId)
		{
			return userPaidVirtualLiveStatuses?.FirstOrDefault((UserPaidVirtualLiveStatus status) => status.paidVirtualLiveId == paidVirtualLiveId);
		}

		private void UpdateUserBookmarkedEventStory(UserBookmarkedStory[] userBookmarkedStories)
		{
			if (userBookmarkedStories != null)
			{
				this.userBookmarkedStories = userBookmarkedStories;
			}
		}

		public void UpdateUserMysekaiFixtureGameCharacterPerformanceBonus(global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus[] data)
		{
			if (data != null)
			{
				userMysekaiFixtureGameCharacterPerformanceBonuses = data;
			}
		}

		public void UpdateUserMysekaiCharacterTalk(global::Sekai.ApiData.UserMysekaiCharacterTalk[] data)
		{
			if (data != null)
			{
				userMysekaiCharacterTalks = data;
			}
		}

		public void UpdateUserMysekaiHousingCompetition(global::Sekai.ApiData.UserMysekaiHousingCompetition[] data)
		{
			if (data != null)
			{
				UserMysekaiHousingCompetitions = data;
			}
		}

		public void UpdateUserBirthdayParties(global::Sekai.ApiData.UserBirthdayParty[] data)
		{
			if (data != null)
			{
				userBirthdayParties = data;
			}
		}

		private void UpdateUserVirtualLiveTransitionItems(global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> updateData)
		{
			if (updateData != null)
			{
				_userVirtualLiveTransitionItems = updateData;
			}
		}

		private void UpdateUserVirtualLiveTotalCheerPointRewards(global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward> userVirtualLiveTotalCheerPointRewardMap = _userVirtualLiveTotalCheerPointRewardMap;
			if (userVirtualLiveTotalCheerPointRewardMap != null)
			{
				userVirtualLiveTotalCheerPointRewardMap.Clear();
			}
			else
			{
				_userVirtualLiveTotalCheerPointRewardMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward userVirtualLiveTotalCheerPointReward = updateData[(nint)num];
				_userVirtualLiveTotalCheerPointRewardMap[userVirtualLiveTotalCheerPointReward.virtualLiveId] = userVirtualLiveTotalCheerPointReward;
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateCustomMusicScorePublished(global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> data)
		{
			if (data != null)
			{
				userCustomMusicScorePublisheds = data;
			}
		}

		private void UpdateCustomMusicScoreBookmark(global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse data)
		{
			if (data != null)
			{
				userCustomMusicScoreBookmarks = data;
				_allCustomMusicScoreBookmarksCache = null;
			}
		}

		public void AddCustomMusicScorePublished([JetBrains.Annotations.NotNull] global::Sekai.ApiData.UserCustomMusicScorePublishedResponse data)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> list = userCustomMusicScorePublisheds;
			if (list == null)
			{
				userCustomMusicScorePublisheds = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>();
				list = userCustomMusicScorePublisheds;
			}
			list.Add(data);
		}

		public void RemoveCustomMusicScorePublished(string userCustomMusicScoreId)
		{
			userCustomMusicScorePublisheds?.RemoveAll((global::Sekai.ApiData.UserCustomMusicScorePublishedResponse x) => x.userCustomMusicScoreId == userCustomMusicScoreId);
		}

		public void RemoveCustomMusicScoreBookmark(string userCustomMusicScoreId)
		{
			global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse customMusicScoreBookmarkListResponse = userCustomMusicScoreBookmarks;
			if (customMusicScoreBookmarkListResponse != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> userCustomMusicScoreBookmarkList = customMusicScoreBookmarkListResponse.userCustomMusicScoreBookmarkList;
				if (userCustomMusicScoreBookmarkList == null)
				{
					_allCustomMusicScoreBookmarksCache = null;
					return;
				}
				int num = userCustomMusicScoreBookmarkList.RemoveAll((global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse x) => x.userCustomMusicScorePublished?.userCustomMusicScoreId == userCustomMusicScoreId);
			}
			_allCustomMusicScoreBookmarksCache = null;
		}

		public void SetCustomMusicScoreBookmarkReviewed(string userCustomMusicScoreId)
		{
			global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse customMusicScoreBookmarkListResponse = userCustomMusicScoreBookmarks;
			if (customMusicScoreBookmarkListResponse != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> userCustomMusicScoreBookmarkList = customMusicScoreBookmarkListResponse.userCustomMusicScoreBookmarkList;
				if (userCustomMusicScoreBookmarkList != null)
				{
					global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse userCustomMusicScorePublishedBookmarkResponse = userCustomMusicScoreBookmarkList.FirstOrDefault((global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse x) => x.userCustomMusicScorePublished?.userCustomMusicScoreId == userCustomMusicScoreId);
					if (userCustomMusicScorePublishedBookmarkResponse != null)
					{
						global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScorePublished = userCustomMusicScorePublishedBookmarkResponse.userCustomMusicScorePublished;
						if (userCustomMusicScorePublished != null)
						{
							userCustomMusicScorePublished.isReviewed = true;
						}
					}
				}
				global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse customMusicScoreBookmarkListResponse2 = userCustomMusicScoreBookmarks;
				if (customMusicScoreBookmarkListResponse2 == null)
				{
					_allCustomMusicScoreBookmarksCache = null;
					return;
				}
				global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse> customMusicScoreOfficialCreatorBookmarkList = customMusicScoreBookmarkListResponse2.customMusicScoreOfficialCreatorBookmarkList;
				if (customMusicScoreOfficialCreatorBookmarkList == null)
				{
					_allCustomMusicScoreBookmarksCache = null;
					return;
				}
				global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse customMusicScoreOfficialCreatorPublishedBookmarkResponse = customMusicScoreOfficialCreatorBookmarkList.FirstOrDefault((global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse x) => x.customMusicScoreOfficialCreatorPublished?.customMusicScoreId == userCustomMusicScoreId);
				if (customMusicScoreOfficialCreatorPublishedBookmarkResponse == null)
				{
					_allCustomMusicScoreBookmarksCache = null;
					return;
				}
				global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse customMusicScoreOfficialCreatorPublished = customMusicScoreOfficialCreatorPublishedBookmarkResponse.customMusicScoreOfficialCreatorPublished;
				if (customMusicScoreOfficialCreatorPublished == null)
				{
					_allCustomMusicScoreBookmarksCache = null;
					return;
				}
				customMusicScoreOfficialCreatorPublished.isReviewed = true;
			}
			_allCustomMusicScoreBookmarksCache = null;
		}

		public void UpdateCustomMusicScorePlayResult([JetBrains.Annotations.NotNull] string customMusicScoreId, string playResult)
		{
			UpdateCustomMusicScoreUserPlayResult(customMusicScoreId, playResult);
			if (userCustomMusicScoreBookmarks != null)
			{
				UpdateCustomMusicScoreBookmarkPlayResult(customMusicScoreId, playResult);
			}
		}

		private void UpdateCustomMusicScoreUserPlayResult([JetBrains.Annotations.NotNull] string customMusicScoreId, string playResult)
		{
			MusicClearStatus clearStatusFromPlayResult = MusicUtility.GetClearStatusFromPlayResult(playResult);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> list = userCustomMusicScorePublisheds;
			if (list != null)
			{
				global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScorePublishedResponse = list.Find((global::Sekai.ApiData.UserCustomMusicScorePublishedResponse x) => x.userCustomMusicScoreId == customMusicScoreId);
				if (userCustomMusicScorePublishedResponse != null && clearStatusFromPlayResult > MusicUtility.GetClearStatusFromPlayResult(userCustomMusicScorePublishedResponse.playResult))
				{
					userCustomMusicScorePublishedResponse.playResult = playResult;
				}
			}
		}

		private void UpdateCustomMusicScoreBookmarkPlayResult([JetBrains.Annotations.NotNull] string customMusicScoreId, string playResult)
		{
			MusicClearStatus clearStatusFromPlayResult = MusicUtility.GetClearStatusFromPlayResult(playResult);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> userCustomMusicScoreBookmarkList = userCustomMusicScoreBookmarks.userCustomMusicScoreBookmarkList;
			int num;
			bool flag;
			if (userCustomMusicScoreBookmarkList != null)
			{
				global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse userCustomMusicScorePublishedBookmarkResponse = userCustomMusicScoreBookmarkList.Find((global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse x) => x.userCustomMusicScorePublished?.userCustomMusicScoreId == customMusicScoreId);
				if (userCustomMusicScorePublishedBookmarkResponse == null)
				{
					num = 0;
					flag = false;
				}
				else
				{
					global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScorePublished = userCustomMusicScorePublishedBookmarkResponse.userCustomMusicScorePublished;
					if (userCustomMusicScorePublished == null)
					{
						num = 0;
						flag = false;
					}
					else if (clearStatusFromPlayResult <= MusicUtility.GetClearStatusFromPlayResult(userCustomMusicScorePublished.playResult))
					{
						num = 0;
						flag = false;
					}
					else
					{
						userCustomMusicScorePublishedBookmarkResponse.userCustomMusicScorePublished.playResult = playResult;
						num = 1;
						flag = true;
					}
				}
			}
			else
			{
				num = 0;
				flag = false;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse> customMusicScoreOfficialCreatorBookmarkList = userCustomMusicScoreBookmarks.customMusicScoreOfficialCreatorBookmarkList;
			if (customMusicScoreOfficialCreatorBookmarkList != null)
			{
				global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse customMusicScoreOfficialCreatorPublishedBookmarkResponse = customMusicScoreOfficialCreatorBookmarkList.Find((global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse x) => x.customMusicScoreOfficialCreatorPublished?.customMusicScoreId == customMusicScoreId);
				if (customMusicScoreOfficialCreatorPublishedBookmarkResponse != null)
				{
					global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse customMusicScoreOfficialCreatorPublished = customMusicScoreOfficialCreatorPublishedBookmarkResponse.customMusicScoreOfficialCreatorPublished;
					if (customMusicScoreOfficialCreatorPublished != null && clearStatusFromPlayResult > MusicUtility.GetClearStatusFromPlayResult(customMusicScoreOfficialCreatorPublished.playResult))
					{
						customMusicScoreOfficialCreatorPublishedBookmarkResponse.customMusicScoreOfficialCreatorPublished.playResult = playResult;
						_allCustomMusicScoreBookmarksCache = null;
						return;
					}
				}
				if (num != 0)
				{
					_allCustomMusicScoreBookmarksCache = null;
				}
			}
			else if (flag)
			{
				_allCustomMusicScoreBookmarksCache = null;
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.UserBirthdayParty GetUserBirthdayParty(int birthdayPartyId)
		{
			if (userBirthdayParties.IsNullOrEmpty())
			{
				return null;
			}
			return userBirthdayParties.FirstOrDefault((global::Sekai.ApiData.UserBirthdayParty data) => data.birthdayPartyId == birthdayPartyId);
		}

		public UserEventArchiveCompleteReadReward GetUserEventArchiveCompleteReadRewardByEventStoryId(int eventStoryId)
		{
			if (userEventArchiveCompleteReadRewards.IsNullOrEmpty())
			{
				return null;
			}
			return userEventArchiveCompleteReadRewards.FirstOrDefault((UserEventArchiveCompleteReadReward data) => data.eventStoryId == eventStoryId);
		}

		

		public global::Sekai.ApiData.UserWorldBloom GetUserWorldBloomByEventIdAndCharacterId(int eventId, int gameCharacterId)
		{
			if (userWorldBlooms.IsNullOrEmpty())
			{
				return null;
			}
			return userWorldBlooms.FirstOrDefault((global::Sekai.ApiData.UserWorldBloom data) => data.eventId == eventId && data.gameCharacterId == gameCharacterId);
		}

		public int GetObtainedStoryMissionCount()
		{
			return userStoryMission?.progress ?? 0;
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserPlatforms> GetUserPlatforms()
		{
			return _userPlatforms;
		}

		private void UpdateUserSerialCodeItems(global::Sekai.ApiData.UserSerialCodeItem[] userSerialCodeItems)
		{
			if (userSerialCodeItems != null)
			{
				_userSerialCodeItems = userSerialCodeItems;
			}
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserSerialCodeItem> GetUserSerialCodeItems()
		{
			return _userSerialCodeItems;
		}

		

		

		private void UpdateUserPlayerFrame(global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames)
		{
			if (userPlayerFrames != null)
			{
				_userPlayerFrames = userPlayerFrames;
			}
		}

		public global::Sekai.ApiData.UserPlayerFrame GetUserPlayerFrame(int frameId)
		{
			global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames = _userPlayerFrames;
			if (userPlayerFrames != null)
			{
				if (userPlayerFrames.Length == 0)
				{
					return null;
				}
				return userPlayerFrames.FirstOrDefault((global::Sekai.ApiData.UserPlayerFrame frame) => frame.playerFrameId == frameId);
			}
			return null;
		}

		public global::Sekai.ApiData.UserPlayerFrame GetUserPlayerFrame(PlayerFrameAttachStatus frameAttachStatus)
		{
			global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames = _userPlayerFrames;
			if (userPlayerFrames != null)
			{
				if (userPlayerFrames.Length == 0)
				{
					return null;
				}
				return userPlayerFrames.FirstOrDefault((global::Sekai.ApiData.UserPlayerFrame frame) => frame.PlayerFrameAttachStatus == frameAttachStatus);
			}
			return null;
		}

		public global::Sekai.ApiData.UserPlayerFrame[] GetUserPlayerFrames()
		{
			global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames = _userPlayerFrames;
			if (userPlayerFrames != null)
			{
				return (userPlayerFrames.Length != 0) ? userPlayerFrames : null;
			}
			return null;
		}

		public UserPanelMission GetUserPanelMission(int panelMissionId)
		{
			UserPanelMission[] array = userPanelMissions;
			if (array != null)
			{
				if (array.Length == 0)
				{
					return null;
				}
				return array.FirstOrDefault((UserPanelMission mission) => mission.panelMissionId == panelMissionId);
			}
			return null;
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserVirtualLiveTransitionItem> GetUserVirtualLiveTransitionItems()
		{
			return _userVirtualLiveTransitionItems;
		}

		public global::Sekai.ApiData.UserVirtualLiveTransitionItem GetUserVirtualLiveTransitionItem(int virtualLiveTransitionItemId)
		{
			return _userVirtualLiveTransitionItems?.FirstOrDefault((global::Sekai.ApiData.UserVirtualLiveTransitionItem item) => item.virtualLiveTransitionItemId == virtualLiveTransitionItemId);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward GetUserVirtualLiveTotalCheerPointReward(int virtualLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward> userVirtualLiveTotalCheerPointRewardMap = _userVirtualLiveTotalCheerPointRewardMap;
			if (userVirtualLiveTotalCheerPointRewardMap == null)
			{
				return null;
			}
			global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward value;
			return (!userVirtualLiveTotalCheerPointRewardMap.TryGetValue(virtualLiveId, out value)) ? null : value;
		}

		[JetBrains.Annotations.NotNull]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> GetUserCustomMusicScoreBookmarksAsPublished()
		{
			return from x in GetAllCustomMusicScoreBookmarks()
				select x.userCustomMusicScorePublished;
		}

		[JetBrains.Annotations.NotNull]
		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> GetAllCustomMusicScoreBookmarks()
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> allCustomMusicScoreBookmarksCache = _allCustomMusicScoreBookmarksCache;
			if (allCustomMusicScoreBookmarksCache != null)
			{
				return allCustomMusicScoreBookmarksCache.AsReadOnly();
			}
			global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse customMusicScoreBookmarkListResponse = userCustomMusicScoreBookmarks;
			object first;
			if (customMusicScoreBookmarkListResponse != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> userCustomMusicScoreBookmarkList = customMusicScoreBookmarkListResponse.userCustomMusicScoreBookmarkList;
				if (userCustomMusicScoreBookmarkList != null)
				{
					first = userCustomMusicScoreBookmarkList;
					goto IL_00b7;
				}
			}
			customMusicScoreBookmarkListResponse = userCustomMusicScoreBookmarks;
			global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse[] array = (global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse[])global::System.Linq.Enumerable.Empty<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse>();
			if (customMusicScoreBookmarkListResponse != null)
			{
				first = array;
				goto IL_00b7;
			}
			first = array;
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> enumerable = (global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse[])global::System.Linq.Enumerable.Empty<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse>();
			IL_01cc:
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> list = ((global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse>)first).Concat(enumerable).ToList();
			if (list.Any((global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse x) => x.userCustomMusicScorePublished.customMusicScoreSearchSortValue != 0f))
			{
				list = list.OrderByDescending((global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse x) => x.userCustomMusicScorePublished.customMusicScoreSearchSortValue).ToList();
			}
			_allCustomMusicScoreBookmarksCache = list;
			allCustomMusicScoreBookmarksCache = _allCustomMusicScoreBookmarksCache;
			return allCustomMusicScoreBookmarksCache.AsReadOnly();
			IL_00b7:
			global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse> customMusicScoreOfficialCreatorBookmarkList = customMusicScoreBookmarkListResponse.customMusicScoreOfficialCreatorBookmarkList;
			if (customMusicScoreOfficialCreatorBookmarkList == null)
			{
				enumerable = (global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse[])global::System.Linq.Enumerable.Empty<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse>();
			}
			else
			{
				enumerable = from x in customMusicScoreOfficialCreatorBookmarkList.Select(ConvertOfficialToBookmark)
					where x != null
					select x;
				if (enumerable == null)
				{
					enumerable = (global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse[])global::System.Linq.Enumerable.Empty<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse>();
				}
			}
			goto IL_01cc;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private static global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse ConvertOfficialToBookmark(global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse official)
		{
			global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScorePublishedResponse = global::Sekai.Service.CustomMusicScorePublishedListResult.ConvertOfficialToUserResponse(official.customMusicScoreOfficialCreatorPublished);
			global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse userCustomMusicScorePublishedBookmarkResponse;
			if (userCustomMusicScorePublishedResponse != null)
			{
				userCustomMusicScorePublishedBookmarkResponse = new global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse();
				userCustomMusicScorePublishedBookmarkResponse.userCustomMusicScorePublished = userCustomMusicScorePublishedResponse;
				userCustomMusicScorePublishedBookmarkResponse.bookmarkedAt = official.bookmarkedAt;
			}
			else
			{
				userCustomMusicScorePublishedBookmarkResponse = null;
			}
			return userCustomMusicScorePublishedBookmarkResponse;
		}

		private void UpdateUserRateChoiceGachaWishes(global::Sekai.ApiData.UserRateChoiceGachaWish[] data)
		{
			if (data != null)
			{
				_userRateChoiceGachaWishes = data;
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.UserRateChoiceGachaWish[] GetUserRateChoiceGachaWishes(int gachaId)
		{
			return _userRateChoiceGachaWishes?.Where((global::Sekai.ApiData.UserRateChoiceGachaWish x) => x.gachaId == gachaId).ToArray();
		}

		public void AddMysekaiMissionHandler(global::System.Action handler)
		{
			OnUpdateMysekaiMission += handler;
		}

		public void RemoveMysekaiMissionHandler(global::System.Action handler)
		{
			OnUpdateMysekaiMission -= handler;
		}

		public void UpdateUserMysekaiMaterialPossession(global::Sekai.ApiData.UserMysekaiMaterialPossession data)
		{
			if (data != null)
			{
				UserMysekaiMaterialPossession = data;
			}
		}

		public void UpdateUserMysekaiMaterial(global::Sekai.ApiData.UserMysekaiMaterial[] data)
		{
			if (data != null)
			{
				UserMysekaiMaterials = data;
			}
		}

		public void UpdateUserMysekaiTreasureBox(global::Sekai.ApiData.UserMysekaiTreasureBox[] data)
		{
			if (data != null)
			{
				UserMysekaiTreasureBoxes = data;
			}
		}

		public void UpdateUserMysekaiBlueprint(global::Sekai.ApiData.UserMysekaiBlueprint[] data)
		{
			if (data != null)
			{
				UserMysekaiBlueprints = data;
				UpdateMissionRequireData();
			}
		}

		public void UpdateUserMysekaiBlueprintLendCraftCounts(global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount[] data)
		{
			if (data != null)
			{
				UserMysekaiBlueprintLendCraftCounts = data;
			}
		}

		public int GetMysekaiBlueprintLendCraftCount(int mysekaiBlueprintTermId)
		{
			global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount[] array = UserMysekaiBlueprintLendCraftCounts;
			if (array != null)
			{
				global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount userMysekaiBlueprintLendCraftCount = array.FirstOrDefault((global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount x) => x.mysekaiBlueprintTermId == mysekaiBlueprintTermId);
				if (userMysekaiBlueprintLendCraftCount == null)
				{
					return 0;
				}
				int craftCount = userMysekaiBlueprintLendCraftCount.craftCount;
				int? num = null;
				return new int?(craftCount).GetValueOrDefault();
			}
			return 0;
		}

		public void UpdateUserMysekaiItem(global::Sekai.ApiData.UserMysekaiItem[] data)
		{
			if (data != null)
			{
				UserMysekaiItems = data;
			}
		}

		public void UpdateUserMysekaiTool(global::Sekai.ApiData.UserMysekaiTool[] data)
		{
			if (data != null)
			{
				UserMysekaiTools = data;
			}
		}

		public void UpdateUserMysekaiFixture(global::Sekai.ApiData.UserMysekaiFixture[] data)
		{
			if (data != null)
			{
				UserMysekaiFixtures = data;
			}
		}

		public void UpdateUserMysekaiCanvas(global::Sekai.ApiData.UserMysekaiCanvas[] data)
		{
			if (data != null)
			{
				UserMysekaiCanvases = data;
			}
		}

		public void UpdateUserMysekaiHarvestMap(global::Sekai.ApiData.UserMysekaiHarvestMap[] data)
		{
			if (data != null)
			{
				UserMysekaiHarvestMaps = data;
			}
		}

		public void UpdateUserMysekaiGamedata(global::Sekai.ApiData.UserMysekaiGamedata data)
		{
			if (data != null)
			{
				global::Sekai.ApiData.UserMysekaiGamedata prev = UserMysekaiGamedata;
				UserMysekaiGamedata = data;
				
			}
		}

		public void UpdateUserMysekaiStamina(global::Sekai.ApiData.UserMysekaiStamina data)
		{
			if (data != null)
			{
				UserMysekaiStamina = data;
			}
		}

		public void UpdateUserMysekaiSiteHousingLayouts(global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] data)
		{
			if (data != null)
			{
				UserMysekaiSiteHousingLayouts = data;
			}
		}

		public void UpdateUserMysekaiGate(global::Sekai.ApiData.UserMysekaiGate[] data)
		{
			if (data != null)
			{
				UserMysekaiGates = data;
			}
		}

		public void UpdateUserMysekaiGateSkin(global::Sekai.ApiData.UserMysekaiGateSkin data)
		{
			if (data != null)
			{
				UserMysekaiGateSkin = data;
			}
		}

		public void UpdateUserMysekaiGateCharacter(global::Sekai.ApiData.UserMysekaiGateCharacter[] data)
		{
			if (data != null)
			{
				UserMysekaiGateCharacters = data;
			}
		}

		public void UpdateUserMysekaiGateCommonInfo(global::Sekai.ApiData.UserMysekaiGateCommonInfo data)
		{
			if (data != null)
			{
				UserMysekaiGateCommonInfo = data;
			}
		}

		public void UpdateMysekaiMusicRecord(global::Sekai.ApiData.UserMysekaiMusicRecord[] data)
		{
			if (data != null)
			{
				UserMysekaiMusicRecords = data;
			}
		}

		public bool HasMysekaiMusicRecord(int mysekaiMusicRecordId)
		{
			return UserMysekaiMusicRecords?.Any((global::Sekai.ApiData.UserMysekaiMusicRecord x) => x.mysekaiMusicRecordId == mysekaiMusicRecordId) ?? false;
		}

		public void UpdateMysekaiMusicPlayFixtureSetting(global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[] data)
		{
			if (data != null)
			{
				UserMysekaiMusicPlayFixtureSettings = data;
			}
		}

		public void UpdateMysekaiConvertSlot(global::Sekai.ApiData.UserMysekaiConvertSlot[] data)
		{
			if (data != null)
			{
				UserMysekaiConvertSlots = data;
			}
		}

		public void UpdateMysekaiConvertItemHistory(global::Sekai.ApiData.UserMysekaiConvertItemHistory[] data)
		{
			if (data != null)
			{
				UserMysekaiConvertItemHistories = data;
			}
		}

		public void UpdateMysekaiPhenomena(global::Sekai.ApiData.UserMysekaiPhenomena[] data)
		{
			if (data != null)
			{
				UserMysekaiPhenomenas = data;
			}
		}

		public void UpdateMysekaiTodayPhenomena(int phenomenaId)
		{
			if (phenomenaId != 0)
			{
				CurrentPhenomenaIndex = GetTodayCurrentPhenomenaIndex();
				TodayMysekaiPhenomenaId = phenomenaId;
			}
		}

		public void UpdateMysekaiTodayPhenomena(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> mysekaiSecretPhenomenaSchedules)
		{
			if (!mysekaiSecretPhenomenaSchedules.IsNullOrEmpty())
			{
				MysekaiPhenomenaSchedules = mysekaiSecretPhenomenaSchedules;
				int num = (CurrentPhenomenaIndex = GetTodayCurrentPhenomenaIndex());
				if ((uint)num >> 31 << 31 == 0 && mysekaiSecretPhenomenaSchedules.Count > num)
				{
					TodayMysekaiPhenomenaId = mysekaiSecretPhenomenaSchedules[num].mysekaiPhenomenaId;
				}
				else
				{
					global::CP.LogUtility.LogError($"MysekaiPhenomenaScheduleの範囲外のインデックスが指定されました。CurrentPhenomenaIndex: {num}, Count: {mysekaiSecretPhenomenaSchedules.Count}");
				}
			}
		}

		private int GetTodayCurrentPhenomenaIndex()
		{
			int num;
			if (!MysekaiPhenomenaSchedules.IsNullOrEmpty())
			{
				if (MysekaiPhenomenaSchedules.Count == 0)
				{
					num = 0;
				}
				else
				{
					global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(UserMysekaiGamedata.refreshedAt);
					global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[] masterMysekaiRefreshTimePeriods = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRefreshTimePeriods();
					global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> list = MysekaiPhenomenaSchedules;
					num = 0;
					while (true)
					{
						if (num < list.Count)
						{
							global::Sekai.ApiData.MysekaiPhenomenaSchedule mysekaiPhenomenaSchedule = MysekaiPhenomenaSchedules[num];
							global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod masterMysekaiRefreshTimePeriod = masterMysekaiRefreshTimePeriods.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod x) =>
							{
								global::Sekai.ApiData.MysekaiPhenomenaSchedule mysekaiPhenomenaSchedule2 = mysekaiPhenomenaSchedule;
								return x.id == mysekaiPhenomenaSchedule2.mysekaiRefreshTimePeriodId;
							});
							global::System.DateTime dateTime2 = TimeUtility.TimestampToDateTime(mysekaiPhenomenaSchedule.scheduleDate);
							global::System.DateTime dateTime3 = dateTime2.AddHours(masterMysekaiRefreshTimePeriod.startHour - dateTime2.Hour);
							global::System.DateTime dateTime4 = dateTime2.AddHours(masterMysekaiRefreshTimePeriod.endHour - dateTime2.Hour);
							if (dateTime3 <= dateTime && dateTime < dateTime4)
							{
								break;
							}
							list = MysekaiPhenomenaSchedules;
							num++;
							continue;
						}
						num = -1;
						break;
					}
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		public void UpdateMysekaiPreset(global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot[] data)
		{
			if (data != null)
			{
				UserMysekaiSiteHousingPresetSlots = data;
			}
		}

		public void UpdateMysekaiPhotoDecoration(global::Sekai.ApiData.UserMysekaiPhotoDecoration[] data)
		{
			if (data != null)
			{
				UserMysekaiPhotoDecorations = data;
			}
		}

		public void UpdateMysekaiPhoto(global::Sekai.ApiData.UserMysekaiPhoto[] data)
		{
			if (data != null)
			{
				UserMysekaiPhotos = data;
			}
		}

		public void UpdateMysekaiMissionSheet(global::Sekai.ApiData.UserMysekaiNormalMissionSheet data)
		{
			if (data != null)
			{
				UserMysekaiNormalMissionSheet = data;
			}
		}

		public void UpdateMysekaiColorfulPass(global::Sekai.ApiData.UserMysekaiColorfulPass data)
		{
			if (data != null)
			{
				UserMysekaiColorfulPass = data;
			}
		}

		public void UpdateMysekaiBlueprintShopItem(global::Sekai.ApiData.UserMysekaiBlueprintShopItem[] data)
		{
			if (data != null)
			{
				UserMysekaiBlueprintShopItems = data;
			}
		}

		public void UpdateUserMysekaiShops(global::Sekai.ApiData.UserMysekaiShop[] data)
		{
			if (data != null)
			{
				UserMysekaiShops = data;
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.UserMysekaiShop GetUserMysekaiShop(int mysekaiShopId)
		{
			global::Sekai.ApiData.UserMysekaiShop[] array = UserMysekaiShops;
			global::Sekai.ApiData.UserMysekaiShop userMysekaiShop;
			if (array != null)
			{
				int num = array.Length;
				if (num < 1)
				{
					userMysekaiShop = null;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						userMysekaiShop = array[(nint)num2];
						if (userMysekaiShop.mysekaiShopId == mysekaiShopId)
						{
							break;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						userMysekaiShop = null;
						break;
					}
				}
			}
			else
			{
				userMysekaiShop = null;
			}
			return userMysekaiShop;
		}

		public bool HasMysekaiBlueprint(int mysekaiBlueprintId)
		{
			return UserMysekaiBlueprints?.Any((global::Sekai.ApiData.UserMysekaiBlueprint x) => x.mysekaiBlueprintId == mysekaiBlueprintId) ?? false;
		}

		public bool HasMysekaiBlueprintByFixtureId(int mysekaiFixtureId)
		{
			
			global::Sekai.ApiData.UserMysekaiBlueprint[] array = UserMysekaiBlueprints;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				int craftTargetId;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiBlueprint userMysekaiBlueprint = array[(nint)num];
					craftTargetId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(userMysekaiBlueprint.mysekaiBlueprintId).craftTargetId;
					if (craftTargetId == mysekaiFixtureId)
					{
						return craftTargetId == mysekaiFixtureId;
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return craftTargetId == mysekaiFixtureId;
			}
			return false;
		}

		public bool HasMysekaiFixture(int mysekaiFixtureId)
		{
			global::Sekai.ApiData.UserMysekaiFixture[] array = UserMysekaiFixtures;
			int num = array.Length;
			int num2;
			if (num >= 1)
			{
				num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = array[(nint)num3];
					if (userMysekaiFixture.mysekaiFixtureId == mysekaiFixtureId && userMysekaiFixture.quantity > 0)
					{
						break;
					}
					if (num != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					num2++;
					break;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2 < num;
		}

		public global::Sekai.ApiData.UserMysekaiSiteHousingLayout GetUserMysekaiSiteHousingLayouts(int mysekaiSiteId)
		{
			return UserMysekaiSiteHousingLayouts.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingLayout userData) => userData.mysekaiSiteId == mysekaiSiteId);
		}

		public global::Sekai.ApiData.UserMysekaiFixture GetUserMysekaiFixture(int mysekaiFixtureId)
		{
			global::Sekai.ApiData.UserMysekaiFixture[] array = UserMysekaiFixtures;
			global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture;
			if (array != null)
			{
				int num = array.Length;
				if (num < 1)
				{
					userMysekaiFixture = null;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						userMysekaiFixture = array[(nint)num2];
						if (userMysekaiFixture.mysekaiFixtureId == mysekaiFixtureId)
						{
							break;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						userMysekaiFixture = null;
						break;
					}
				}
			}
			else
			{
				userMysekaiFixture = null;
			}
			return userMysekaiFixture;
		}

		public global::Sekai.ApiData.UserMysekaiFixture GetUserMysekaiFixture(int mysekaiFixtureId, int mysekaiTextureId)
		{
			global::Sekai.ApiData.UserMysekaiFixture[] array = UserMysekaiFixtures;
			global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture;
			if (array != null)
			{
				int num = array.Length;
				if (num < 1)
				{
					userMysekaiFixture = null;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						userMysekaiFixture = array[(nint)num2];
						if (userMysekaiFixture.mysekaiFixtureId == mysekaiFixtureId && userMysekaiFixture.textureId == mysekaiTextureId)
						{
							break;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						userMysekaiFixture = null;
						break;
					}
				}
			}
			else
			{
				userMysekaiFixture = null;
			}
			return userMysekaiFixture;
		}

		public global::Sekai.ApiData.UserMysekaiCanvas GetUserMysekaiCanvas(int mysekaiFixtureId)
		{
			global::Sekai.ApiData.UserMysekaiCanvas[] array = UserMysekaiCanvases;
			global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas;
			if (array != null)
			{
				int num = array.Length;
				if (num < 1)
				{
					userMysekaiCanvas = null;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						userMysekaiCanvas = array[(nint)num2];
						if (userMysekaiCanvas.mysekaiFixtureId == mysekaiFixtureId)
						{
							break;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						userMysekaiCanvas = null;
						break;
					}
				}
			}
			else
			{
				userMysekaiCanvas = null;
			}
			return userMysekaiCanvas;
		}

		public global::Sekai.ApiData.UserMysekaiCanvas GetUserMysekaiCanvas(int mysekaiFixtureId, int cardId, bool isSpecialTraining)
		{
			global::Sekai.ApiData.UserMysekaiCanvas[] array = UserMysekaiCanvases;
			global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas;
			if (array != null)
			{
				int num = array.Length;
				if (num < 1)
				{
					userMysekaiCanvas = null;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						userMysekaiCanvas = array[(nint)num2];
						if (userMysekaiCanvas.mysekaiFixtureId == mysekaiFixtureId && userMysekaiCanvas.cardId == cardId && userMysekaiCanvas.isSpecialTraining == isSpecialTraining)
						{
							break;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						userMysekaiCanvas = null;
						break;
					}
				}
			}
			else
			{
				userMysekaiCanvas = null;
			}
			return userMysekaiCanvas;
		}

		public global::Sekai.ApiData.UserMysekaiGate GetUserMysekaiGateById(int mysekaiGateId)
		{
			return UserMysekaiGates?.FirstOrDefault((global::Sekai.ApiData.UserMysekaiGate x) => x.mysekaiGateId == mysekaiGateId);
		}

		public global::Sekai.ApiData.UserMysekaiGateCharacter[] GetUserMysekaiGateCharacter(int mysekaiGateId)
		{
			return UserMysekaiGateCharacters?.Where((global::Sekai.ApiData.UserMysekaiGateCharacter x) => x.mysekaiGateId == mysekaiGateId).ToArray();
		}

		public global::Sekai.ApiData.UserMysekaiColorfulPass GetUserMysekaiColorfulPass()
		{
			return UserMysekaiColorfulPass;
		}

		public void UpdateMysekaiMission(global::Sekai.ApiData.UserMysekaiNormalMission[] data)
		{
			if (data != null)
			{
				if (BeforeUserMysekaiNormalMissions == null)
				{
					BeforeUserMysekaiNormalMissions = data;
				}
				UserMysekaiNormalMissions = data;
				UpdateMissionRequireData();
				this.OnUpdateMysekaiMission?.Invoke();
				BeforeUserMysekaiNormalMissions = UserMysekaiNormalMissions;
			}
		}

		public void UpdateMissionRequireData()
		{
			try
			{
				
				global::Sekai.ApiData.UserMysekaiNormalMissionSheet userMysekaiNormalMissionSheet = UserMysekaiNormalMissionSheet;
				if (userMysekaiNormalMissionSheet == null)
				{
					return;
				}
				
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void RegisterMissionRequirePutFixture(int fixtureId)
		{
			if (HasMysekaiFixture(fixtureId))
			{
				{
					
				}
				RegisterSpecificPutGenre(fixtureId);
			}
		}

		private void RegisterMissionRequirePutFixtureBySite(int fixtureId, int siteId)
		{
			if (HasMysekaiFixture(fixtureId))
			{
				{
					
				}
				{
					
				}
				RegisterSpecificPutGenre(fixtureId);
			}
		}

		private void RegisterPutGenre(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			{
				
			}
			{
				
			}
		}

		private void RegisterSpecificPutGenre(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			foreach (global::Sekai.ApiData.MasterMysekaiFixtureTabView mysekaiFixtureTabView in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTabViews())
			{
				
				
			}
			{
				
			}
			{
				
			}
		}

		private void RegisterMissionRequireFixture(int fixtureId)
		{
			{
				
			}
			if (HasMysekaiBlueprintByFixtureId(fixtureId))
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
				{
					
				}
				{
					
				}
			}
		}

		private global::System.Collections.IEnumerator RegisterMissionTagFixtures(int targetTagId)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixture> masterFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixtures();
			if (masterFixtures == null)
			{
				yield break;
			}
			int interval = 0;
			foreach (global::Sekai.ApiData.MasterMysekaiFixture item in masterFixtures)
			{
				if (item.FixtureTagIds != null)
				{
					int[] fixtureTagIds = item.FixtureTagIds;
					if (fixtureTagIds.Length >= 1)
					{
						long num = 0L;
						while (true)
						{
							if (fixtureTagIds[(nint)num] == targetTagId)
							{
								RegisterMissionRequireFixture(item.id);
							}
							if (num + 1L >= fixtureTagIds.Length)
							{
								break;
							}
							num++;
						}
					}
				}
				int num2 = interval;
				interval = num2 + 1;
				if (num2 + 1 >= 100)
				{
					interval = 0;
					yield return null;
				}
			}
		}

		private global::System.Collections.IEnumerator RegisterPutMissionTagFixtures(int targetTagId, int siteId)
		{
			global::Sekai.ApiData.UserMysekaiFixture[] array = UserMysekaiFixtures;
			if (array == null)
			{
				yield break;
			}
			global::Sekai.ApiData.UserMysekaiFixture[] array2 = array;
			int interval = 0;
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				global::Sekai.ApiData.UserMysekaiFixture[] array3 = array2;
				if (num2 >= array3.Length)
				{
					break;
				}
				global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = array3[(nint)num3];
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiFixture.mysekaiFixtureId);
				if (masterFixture != null)
				{
					if (masterFixture.FixtureTagIds != null)
					{
						int[] fixtureTagIds = masterFixture.FixtureTagIds;
						if (fixtureTagIds.Length >= 1)
						{
							long num4 = 0L;
							while (true)
							{
								if (fixtureTagIds[(nint)num4] == targetTagId)
								{
									int id = masterFixture.id;
									if (siteId != 0)
									{
										RegisterMissionRequirePutFixtureBySite(id, siteId);
									}
									else
									{
										RegisterMissionRequirePutFixture(id);
									}
								}
								if (num4 + 1L >= fixtureTagIds.Length)
								{
									break;
								}
								num4++;
							}
						}
					}
					int num5 = interval;
					interval = num5 + 1;
					if (num5 + 1 >= 100)
					{
						interval = 0;
						yield return null;
					}
				}
				int num6 = num;
				num = num6 + 1;
				num2 = num6 + 1;
				num3 = (uint)(num6 + 1);
			}
		}

		public global::Sekai.ApiData.UserMysekaiPhoto GetUserMysekaiPhoto(int seq)
		{
			return UserMysekaiPhotos?.FirstOrDefault((global::Sekai.ApiData.UserMysekaiPhoto x) => x.seq == seq);
		}

		public void UpdateUserMysekaiVisitSetting(global::Sekai.ApiData.UserMysekaiVisitSetting data)
		{
			if (data != null)
			{
				UserMysekaiVisitSetting = data;
			}
		}

		

		public void UpdateUserMysekaiReleaseElement(global::Sekai.ApiData.UserMysekaiReleaseElement[] data)
		{
			if (data != null)
			{
				UserMysekaiReleaseElements = data;
			}
		}

		

		public void UpdateUserMysekaiSystemFixtureActions(global::Sekai.ApiData.UserMysekaiSystemFixtureAction[] data)
		{
			if (data != null)
			{
				UserMysekaiSystemFixtureActions = data;
			}
		}

		public bool IsActionedSystemFixture(int systemFixtureId)
		{
			global::Sekai.ApiData.UserMysekaiSystemFixtureAction[] array = UserMysekaiSystemFixtureActions;
			if (array != null)
			{
				if (array.Length == 0)
				{
					return false;
				}
				return array.Any((global::Sekai.ApiData.UserMysekaiSystemFixtureAction action) => action.mysekaiSystemFixtureId == systemFixtureId);
			}
			return false;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.UserMysekaiConvertSlot GetMysekaiConvertSlot(int slotId)
		{
			global::Sekai.ApiData.UserMysekaiConvertSlot[] array = UserMysekaiConvertSlots;
			int num = array.Length;
			global::Sekai.ApiData.UserMysekaiConvertSlot userMysekaiConvertSlot;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					userMysekaiConvertSlot = array[(nint)num3];
					if (userMysekaiConvertSlot.slotId == slotId)
					{
						break;
					}
					if (num != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					userMysekaiConvertSlot = null;
					break;
				}
			}
			else
			{
				userMysekaiConvertSlot = null;
			}
			return userMysekaiConvertSlot;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting GetMusicPlayFixtureSetting(int mysekaiSiteId)
		{
			global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting userMysekaiMusicPlayFixtureSetting;
			if (!UserMysekaiMusicPlayFixtureSettings.IsNullOrEmpty())
			{
				global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[] array = UserMysekaiMusicPlayFixtureSettings;
				int num = array.Length;
				if (num < 1)
				{
					userMysekaiMusicPlayFixtureSetting = null;
				}
				else
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						userMysekaiMusicPlayFixtureSetting = array[(nint)num3];
						if (userMysekaiMusicPlayFixtureSetting.mysekaiSiteId == mysekaiSiteId)
						{
							break;
						}
						if (num != num2 + 1)
						{
							num3 = (uint)(num2 + 1);
							num2++;
							continue;
						}
						userMysekaiMusicPlayFixtureSetting = null;
						break;
					}
				}
			}
			else
			{
				userMysekaiMusicPlayFixtureSetting = null;
			}
			return userMysekaiMusicPlayFixtureSetting;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.UserMysekaiHousingCompetition GetMysekaiHousingCompetition(int mysekaiHousingCompetitionId)
		{
			return UserMysekaiHousingCompetitions?.FirstOrDefault((global::Sekai.ApiData.UserMysekaiHousingCompetition x) => x.mysekaiHousingCompetitionId == mysekaiHousingCompetitionId);
		}

		public void EnabledMysekai(bool mysekaiOwnerIdWhenEnabled)
		{
			MysekaiOwnerIdWhenEnabled = mysekaiOwnerIdWhenEnabled;
		}

		public void UpdateCurrentJoinSceneTimeStamp(long timestamp)
		{
			if (timestamp > 0L)
			{
				CurrentJoinSceneTimeStamp = timestamp;
			}
			else
			{
				global::CP.LogUtility.LogError("UpdateCurrentJoinSceneTimeStamp: Invalid timestamp value.");
			}
		}
	}
}
