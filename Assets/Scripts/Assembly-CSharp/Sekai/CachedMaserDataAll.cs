using System;
using System.Collections.Generic;
using System.Linq;
using MessagePack;
using Sekai.ApiData;

using Sekai.CustomProfile;
using Sekai.Extensions;

using UnityEngine;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CachedMaserDataAll
	{
		[global::MessagePack.KeyAttribute("gameCharacters")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> gameCharacters;

		[global::MessagePack.KeyAttribute("outsideCharacters")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter> outsideCharacters;

		[global::MessagePack.KeyAttribute("unitProfiles")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile> unitProfiles;

		[global::MessagePack.KeyAttribute("actionSets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet> actionSets;

		[global::MessagePack.KeyAttribute("areas")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea> areas;

		[global::MessagePack.KeyAttribute("character2ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D> character2ds;

		[global::MessagePack.KeyAttribute("cards")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard> cards;

		[global::MessagePack.KeyAttribute("bonds")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>> bonds;

		[global::MessagePack.KeyAttribute("bondRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward> bondRewards;

		[global::MessagePack.KeyAttribute("skills")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill> skills;

		[global::MessagePack.KeyAttribute("cardEpisodes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode> cardEpisodes;

		[global::MessagePack.KeyAttribute("cardRarities")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity> cardRarities;

		[global::MessagePack.KeyAttribute("cardSupplies")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply> cardSupplies;

		[global::MessagePack.KeyAttribute("cardSupplyGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup> cardSupplyGroups;

		[global::MessagePack.KeyAttribute("musicAlls")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> musicAlls;

		[global::MessagePack.KeyAttribute("musicCollaborations")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration> musicCollaborations;

		[global::MessagePack.KeyAttribute("musicDifficulties")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty> musicDifficulties;

		[global::MessagePack.KeyAttribute("musicTags")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]> musicTags;

		[global::MessagePack.KeyAttribute("releaseConditions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition> releaseConditions;

		[global::MessagePack.KeyAttribute("playLevelScores")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>> playLevelScores;

		[global::MessagePack.KeyAttribute("shops")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> shops;

		[global::MessagePack.KeyAttribute("shopItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShopItem[]> shopItems;

		

		[global::MessagePack.KeyAttribute("areaItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem> areaItems;

		[global::MessagePack.KeyAttribute("areaItemLevels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]> areaItemLevels;

		[global::MessagePack.KeyAttribute("materials")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial> materials;

		[global::MessagePack.KeyAttribute("ingamePlayLevels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels> ingamePlayLevels;

		[global::MessagePack.KeyAttribute("ingameNotes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNotes> ingameNotes;

		[global::MessagePack.KeyAttribute("ingameNoteJudges")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNoteJudges> ingameNoteJudges;

		[global::MessagePack.KeyAttribute("ingameCombos")]
		public global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> ingameComboScoreFactors = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>();

		[global::MessagePack.KeyAttribute("ingameCutins")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins> ingameCutins;

		

		[global::MessagePack.KeyAttribute("ingameJudgeFrames")]
		public global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>> ingameJudgeFrames = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>>();

		

		[global::MessagePack.KeyAttribute("customProfileGachaTabs")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileGachaTabParent> customProfileGachaTabs;

		[global::MessagePack.KeyAttribute("practiceTickets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket> practiceTickets;

		[global::MessagePack.KeyAttribute("skillPracticeTickets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket> skillPracticeTickets;

		[global::MessagePack.KeyAttribute("levels")]
		public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> levels;

		[global::MessagePack.KeyAttribute("unitStoryEpisodeGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup> unitStoryEpisodeGroups;

		[global::MessagePack.KeyAttribute("unitStories")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> unitStories;

		[global::MessagePack.KeyAttribute("specialStories")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory> specialStories;

		[global::MessagePack.KeyAttribute("configs")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs;

		[global::MessagePack.KeyAttribute("costume3ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> costume3ds;

		[global::MessagePack.KeyAttribute("costume3dModels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]> costume3dModels;

		[global::MessagePack.KeyAttribute("costume3dModelNotAvailablePatterns")]
		public global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] costume3dModelNotAvailablePatterns;

		[global::MessagePack.IgnoreMemberAttribute]
		private SnippetMasterCostume3dModelDefaultHairCacheData _costume3dModelDefaultHairsData;

		[global::MessagePack.KeyAttribute("defaultAccessoryCostume3dModels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModels;

		[global::MessagePack.KeyAttribute("defaultAccessoryCostume3dModelsByIdAndUnitType")]
		public global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModelsByIdAndUnitType;

		[global::MessagePack.KeyAttribute("cardCostume3ds")]
		public MasterCardCostume3D[] cardCostume3ds;

		[global::MessagePack.KeyAttribute("costume2ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]> costume2ds;

		[global::MessagePack.KeyAttribute("customProfileCollectionResourceUnits")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit> customProfileCollectionResourceUnits;

		[global::MessagePack.KeyAttribute("topics")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic> topics;

		[global::MessagePack.KeyAttribute("ruleSlides")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide> ruleSlides;

		[global::MessagePack.KeyAttribute("liveStages")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage> liveStages;

		[global::MessagePack.KeyAttribute("multiLiveLobbies")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMultiLiveLobby> multiLiveLobbies;

		[global::MessagePack.KeyAttribute("masterLessons")]
		public MasterMasterLesson[] masterLessons;

		[global::MessagePack.KeyAttribute("masterLessonTableByRarity")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>> masterLessonTableByRarity;

		[global::MessagePack.KeyAttribute("masterLessonRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>> masterLessonRewards;

		[global::MessagePack.KeyAttribute("cardSkillCosts")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost> cardSkillCosts;

		[global::MessagePack.KeyAttribute("cardExchangeResources")]
		public MasterCardExchangeResource[] cardExchangeResources;

		[global::MessagePack.KeyAttribute("materialExchanges")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange> materialExchanges;

		[global::MessagePack.KeyAttribute("jewelBehavior")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior> jewelBehaviors;

		[global::MessagePack.KeyAttribute("boostItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostItem> boostItems;

		[global::MessagePack.KeyAttribute("googleAchievements")]
		public global::Sekai.ApiData.MasterGoogleAchievement[] googleAchievements;

		[global::MessagePack.KeyAttribute("stamps")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp> stamps;

		[global::MessagePack.KeyAttribute("characterRanks")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank> characterRanks;

		[global::MessagePack.KeyAttribute("characterRankTableByCharacterId")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>> characterRankTableByCharacterId;

		

		[global::MessagePack.KeyAttribute("musicVocals")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal> musicVocals;

		[global::MessagePack.KeyAttribute("musicAchievements")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement> musicAchievements;

		[global::MessagePack.KeyAttribute("musicDanceMembers")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers> musicDanceMembers;

		[global::MessagePack.KeyAttribute("systemLive2ds")]
		public global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>> systemLive2ds;

		[global::MessagePack.KeyAttribute("bondsLive2ds")]
		public global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>> bondLive2ds;

		[global::MessagePack.KeyAttribute("bondsRankUpLive2ds")]
		public global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>> bondRankUpLive2ds;

		[global::MessagePack.KeyAttribute("normalMissions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission> normalMissions;

		[global::MessagePack.KeyAttribute("beginnerMissions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission> beginnerMissions;

		[global::MessagePack.KeyAttribute("beginnerMissionV2s")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMissionV2> beginnerMissionV2s;

		[global::MessagePack.KeyAttribute("honorMissions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorMission> honorMissions;

		

		[global::MessagePack.KeyAttribute("liveMissions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMission> liveMissions;

		[global::MessagePack.KeyAttribute("eventMissions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMission> eventMissions;

		[global::MessagePack.KeyAttribute("eventMissionSelectableRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMissionSelectableReward> EventMissionSelectableRewards;

		[global::MessagePack.KeyAttribute("liveMissionPeriods")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPeriod> liveMissionPeriods;

		[global::MessagePack.KeyAttribute("penlights")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight> penlights;

		[global::MessagePack.KeyAttribute("penlightColors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> penlightColors;

		[global::MessagePack.IgnoreMemberAttribute]
		private SnippetMasterResourceBoxCacheData _resourceBoxData;

		[global::MessagePack.KeyAttribute("areaPlaylists")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist> areaPlaylists;

		[global::MessagePack.KeyAttribute("tip")]
		public MasterTip[] tips;

		[global::MessagePack.KeyAttribute("gachaCeilItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilItem> gachaCeilItems;

		[global::MessagePack.KeyAttribute("gachaCeilExchangeSummaries")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary> gachaCeilExchangeSummaries;

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward> playerRankRewards;

		[global::MessagePack.KeyAttribute("characterProfiles")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile> characterProfiles;

		[global::MessagePack.KeyAttribute("honors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> honors;

		[global::MessagePack.KeyAttribute("honorGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup> honorGroups;

		[global::MessagePack.KeyAttribute("challengeLives")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive> challengeLives;

		[global::MessagePack.KeyAttribute("challengeLiveDecks")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>> challengeLiveDecks;

		[global::MessagePack.KeyAttribute("challengeLiveStages")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>> challengeLiveStages;

		[global::MessagePack.KeyAttribute("challengeLiveStageExs")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>> challengeLiveStageExs;

		[global::MessagePack.KeyAttribute("challengeLiveHighScoreRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>> challengeLiveHighScoreRewards;

		[global::MessagePack.KeyAttribute("challengeLiveCharacters")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter> challengeLiveCharacters;

		[global::MessagePack.KeyAttribute("challengeLivePlayDayRewardPeriods")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod> challengeLivePlayDayRewardPeriods;

		

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessages")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage> virtualLiveCheerMessages;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageDisplayLimits")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit> virtualLiveCheerMessageDisplayLimits;

		[global::MessagePack.KeyAttribute("panelMissionCampaigns")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPanelMissionCampaign> panelMissionCampaigns;

		[global::MessagePack.KeyAttribute("wordings")]
		public global::System.Collections.Generic.List<global::Sekai.MasterWording> wordings;

		[global::MessagePack.KeyAttribute("avatarAccessories")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory> avatarAccessories;

		[global::MessagePack.KeyAttribute("avatarCostumes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume> avatarCostumes;

		[global::MessagePack.KeyAttribute("avatarMotions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion> avatarMotions;

		[global::MessagePack.KeyAttribute("avatarSkinColors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor> avatarSkinColors;

		[global::MessagePack.KeyAttribute("avatarCoordinates")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate> avatarCoordinates;

		[global::MessagePack.KeyAttribute("virtualShops")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop> virtualShops;

		[global::MessagePack.KeyAttribute("virtualShopItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShopItem> virtualShopItems;

		[global::MessagePack.KeyAttribute("virtualItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem> virtualItems;

		[global::MessagePack.KeyAttribute("gameCharacterUnits")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>> gameCharacterUnits;

		[global::MessagePack.KeyAttribute("ngWordsArray")]
		public string[] ngWordsArray;

		[global::MessagePack.KeyAttribute("gameCharacterUnitById")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit> gameCharacterUnitById;

		[global::MessagePack.KeyAttribute("gameCharacterUnitsCorrespondenceTableForGameCharacterId")]
		public global::System.Collections.Generic.Dictionary<int, int> gameCharacterUnitsCorrespondenceTableForGameCharacterId;

		[global::MessagePack.KeyAttribute("gameCharacterUnitsCorrespondenceTableForUnitType")]
		public global::System.Collections.Generic.Dictionary<int, string> gameCharacterUnitsCorrespondenceTableForUnitType;

		[global::MessagePack.KeyAttribute("character3ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D> character3ds;

		[global::MessagePack.KeyAttribute("billingShopItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItem> billingShopItems;

		[global::MessagePack.KeyAttribute("billingShopItemGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemGroup> billingShopItemGroups;

		[global::MessagePack.KeyAttribute("billingShopItemExchangeCosts")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemExchangeCost> billingShopItemExchangeCosts;

		[global::MessagePack.KeyAttribute("billingProducts")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct> billingProducts;

		[global::MessagePack.KeyAttribute("colorfulPasses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPass> colorfulPasses;

		[global::MessagePack.KeyAttribute("colorfulPassV2s")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPassV2> colorfulPassV2s;

		[global::MessagePack.KeyAttribute("liveMissionPasses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPath> liveMissionPasses;

		[global::MessagePack.KeyAttribute("loginBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus> loginBonuses;

		[global::MessagePack.KeyAttribute("beginnerLoginBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonus> beginnerLoginBonuses;

		[global::MessagePack.KeyAttribute("beginnerLoginBonusSummaries")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonusSummary> beginnerLoginBonusSummaries;

		[global::MessagePack.KeyAttribute("limitedLoginBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLimitedLoginBonus> limitedLoginBonuses;

		[global::MessagePack.KeyAttribute("loginBonusLive2ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonusLive2D> loginBonusLive2ds;

		[global::MessagePack.KeyAttribute("gachaTickets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTicket> gachaTickets;

		[global::MessagePack.KeyAttribute("facilities")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility> facilities;

		[global::MessagePack.KeyAttribute("boosts")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoost> boosts;

		[global::MessagePack.KeyAttribute("episodeCharacters")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>> episodeCharacters;

		[global::MessagePack.KeyAttribute("episodeBackgroundMusics")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic> episodeBackgroundMusics;

		[global::MessagePack.KeyAttribute("episodeMusicVideoCostumes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume> episodeMusicVideoCostumes;

		[global::MessagePack.KeyAttribute("events")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent> events;

		[global::MessagePack.KeyAttribute("eventMusics")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>> eventMusics;

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("eventDeckBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus> eventDeckBonuses;

		[global::MessagePack.KeyAttribute("eventCorrespondenceTableForEventDeckBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>> eventCorrespondenceTableForEventDeckBonuses;

		[global::MessagePack.KeyAttribute("eventShuffleUnitBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus> eventShuffleUnitBonuses;

		[global::MessagePack.KeyAttribute("eventCorrespondenceTableForEventShuffleUnitBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>> eventCorrespondenceTableForEventShuffleUnitBonuses;

		[global::MessagePack.KeyAttribute("eventRarityBonusRates")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate> eventRarityBonusRates;

		[global::MessagePack.KeyAttribute("eventRarityBonusRateCorrespondenceTableForBonusRates")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>> eventRarityBonusRateCorrespondenceTableForBonusRates;

		[global::MessagePack.KeyAttribute("eventItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem> eventItems;

		[global::MessagePack.KeyAttribute("eventStories")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory> eventStories;

		

		[global::MessagePack.KeyAttribute("eventExchangeSummaries")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> eventExchangeSummaries;

		[global::MessagePack.KeyAttribute("preliminaryTournaments")]
		public MasterPreliminaryTournament[] preliminaryTournaments;

		[global::MessagePack.KeyAttribute("materialExchangeSummaries")]
		public global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> materialExchangeSummaries;

		[global::MessagePack.KeyAttribute("homeExchangeButtons")]
		public global::Sekai.ApiData.MasterHomeExchangeButton[] homeExchangeButtons;

		[global::MessagePack.KeyAttribute("eventStoryUnits")]
		public MasterEventStoryUnit[] eventStoryUnits;

		[global::MessagePack.KeyAttribute("eventCards")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>> eventCards;

		[global::MessagePack.KeyAttribute("eventBreakTimes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime> eventBreakTimes;

		[global::MessagePack.KeyAttribute("eventBreakTimeMysekaiStaminas")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>> eventBreakTimeMysekaiStaminas;

		[global::MessagePack.KeyAttribute("boostPresents")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresent> boostPresents;

		[global::MessagePack.KeyAttribute("boostPresentCosts")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresentCost> boostPresentCosts;

		[global::MessagePack.KeyAttribute("appeals")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal> appeals;

		[global::MessagePack.KeyAttribute("gameCharacterUnit3dMotions")]
		public global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion> gameCharacterUnit3dMotions;

		[global::MessagePack.KeyAttribute("streamingLiveBgms")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>> streamingLiveBGMs;

		[global::MessagePack.KeyAttribute("customProfileTextColors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterTextColor> customProfileTextColors;

		[global::MessagePack.KeyAttribute("customProfileResourcesTable")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> customProfileResourcesTable;

		[global::MessagePack.KeyAttribute("customProfileCharacterIconResources")]
		public global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> customProfileCharacterIconResources;

		[global::MessagePack.KeyAttribute("customProfileMaterialResources")]
		public global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource> customProfileMaterialResources;

		[global::MessagePack.KeyAttribute("customProfileUserInterfaceIconResources")]
		public global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource> customProfileUserInterfaceIconResources;

		[global::MessagePack.KeyAttribute("customProfileMemberResourceExcludeCards")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard> customProfileMemberResourceExcludeCards;

		[global::MessagePack.KeyAttribute("customProfileTextFonts")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont> customProfileTextFonts;

		[global::MessagePack.KeyAttribute("customProfileGachas")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha> customProfileGachas;

		[global::MessagePack.KeyAttribute("customProfileGachaShops")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileGachaShop> customProfileGachaShops;

		[global::MessagePack.KeyAttribute("collectionShopTabs")]
		public global::Sekai.ApiData.MasterCollectionShopTab[] collectionShopTabs;

		[global::MessagePack.KeyAttribute("streamingLiveTickets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket> streamingLiveTickets;

		[global::MessagePack.KeyAttribute("bondsHonorWords")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord> bondsHonorWords;

		[global::MessagePack.KeyAttribute("honorBackgrounds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground> honorBackgrounds;

		[global::MessagePack.KeyAttribute("honorWords")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord> honorWords;

		[global::MessagePack.KeyAttribute("friendInvitationCampaigns")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFriendInvitationCampaign> friendInvitationCampaigns;

		

		

		

		

		

		[global::MessagePack.KeyAttribute("bondsHonors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor> bondsHonors;

		[global::MessagePack.KeyAttribute("specialSeasons")]
		public MasterSpecialSeason[] specialSeasons;

		[global::MessagePack.KeyAttribute("specialSeasonAreas")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>> specialSeasonAreas;

		[global::MessagePack.KeyAttribute("virtualBoothShops")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>> virtualBoothShops;

		[global::MessagePack.KeyAttribute("ingameNoteJudgeTechnicalScores")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameNoteJudgeTechnicalScore> ingameNoteJudgeTechnicalScores;

		[global::MessagePack.KeyAttribute("clientConfigs")]
		public MasterClientConfig[] clientConfigs;

		[global::MessagePack.KeyAttribute("rankMatchPenalties")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty> rankMatchPenalty;

		[global::MessagePack.KeyAttribute("rankMatchPlacements")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement> rankMatchPlacement;

		[global::MessagePack.KeyAttribute("rankMatchBonusPointConditiones")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition> rankMatchBonusPointCondition;

		[global::MessagePack.KeyAttribute("rankMatchTiers")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier> rankMatchTier;

		[global::MessagePack.KeyAttribute("rankMatchGrades")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade> rankMatchGrade;

		[global::MessagePack.KeyAttribute("rankMatchClasses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass> rankMatchClass;

		[global::MessagePack.KeyAttribute("rankMatchSeasons")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason> rankMatchSeason;

		[global::MessagePack.KeyAttribute("rankMatchTierBonusPoints")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint> rankMatchTierBonusPoints;

		[global::MessagePack.KeyAttribute("virtualLivePamphlets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet> virtualLivePamphlets;

		[global::MessagePack.KeyAttribute("rankMatchSeasonTierMusicPlayLevels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels> rankMatchSeasonTierMusicPlayLevels;

		[global::MessagePack.KeyAttribute("musicAssetVariants")]
		public MasterMusicAssetVariant[] musicAssetVariants;

		[global::MessagePack.KeyAttribute("musicCategories")]
		public global::Sekai.ApiData.MasterMusicCategory[] musicCategories;

		[global::MessagePack.KeyAttribute("musicOriginals")]
		public MasterMusicOriginal[] musicOriginals;

		[global::MessagePack.KeyAttribute("limitedTitleScreens")]
		public MasterLimitedTitleScreen[] limitedTitleScreens;

		[global::MessagePack.KeyAttribute("characterMissionV2s")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2> characterMissionV2Map;

		[global::MessagePack.KeyAttribute("characterMissionV2ExJsons")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2Ex> characterMissionV2ExMap;

		[global::MessagePack.KeyAttribute("characterMissionV2ParameterGroup")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>> characterMissionV2ParameterGroupMap;

		[global::MessagePack.KeyAttribute("characterMissionV2AreaItem")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2AreaItem> characterMissionV2AreaItemMap;

		[global::MessagePack.KeyAttribute("paidVirtualLives")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive> paidVirtualLiveMap;

		[global::MessagePack.KeyAttribute("streamingLiveArchives")]
		public MasterStreamingLiveArchive[] streamingLiveArchives;

		[global::MessagePack.KeyAttribute("paidVirtualLiveShopItems")]
		public MasterPaidVirtualLiveShopItem[] paidVirtualLiveShopItems;

		[global::MessagePack.KeyAttribute("streamingLiveCategory")]
		public MasterStreamingLiveCategory[] streamingLiveCategory;

		[global::MessagePack.KeyAttribute("paidVirtualLiveShopItemGroups")]
		public MasterPaidVirtualLiveShopItemGroup[] paidVirtualLiveShopItemGroups;

		[global::MessagePack.KeyAttribute("limitedTimeMusics")]
		public global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics;

		[global::MessagePack.KeyAttribute("worldBloomChapterRankingRewardRanges")]
		public global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[] worldBloomChapterRankingRewardRanges;

		[global::MessagePack.KeyAttribute("virtualItemRelations")]
		public MasterVirtualItemRelation[] virtualItemRelations;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageRelations")]
		public MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations;

		[global::MessagePack.KeyAttribute("worldBlooms")]
		public global::Sekai.ApiData.MasterWorldBloom[] worldBlooms;

		[global::MessagePack.KeyAttribute("another3dmvCutIns")]
		public MasterAnother3dmvCutIn[] another3dmvCutIns;

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckBonuses")]
		public global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] worldBloomSupportDeckBonuses;

		[global::MessagePack.KeyAttribute("cardExtras")]
		public MasterCardExtra[] cardExtras;

		[global::MessagePack.KeyAttribute("subGameCharacters")]
		public MasterSubGameCharacter[] subGameCharacters;

		[global::MessagePack.KeyAttribute("musicSoundTracks")]
		public global::Sekai.ApiData.MasterMusicSoundTrack[] musicSoundTracks;

		[global::MessagePack.KeyAttribute("musicSoundTrackCategories")]
		public global::Sekai.ApiData.MasterMusicSoundTrackCategory[] musicSoundTrackCategories;

		[global::MessagePack.KeyAttribute("adRewards")]
		public MasterAdReward[] adRewards;

		[global::MessagePack.KeyAttribute("characterArchiveVoices")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice> characterArchiveVoices;

		[global::MessagePack.KeyAttribute("characterArchiveVoiceTags")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag> characterArchiveVoiceTags;

		[global::MessagePack.KeyAttribute("billingShopTabParents")]
		public MasterBillingShopTabParents[] billingShopTabParents;

		[global::MessagePack.KeyAttribute("billingShopTabChildren")]
		public MasterBillingShopTabChildren[] billingShopTabChildren;

		[global::MessagePack.KeyAttribute("liveClearVoices")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice> liveClearVoices;

		[global::MessagePack.KeyAttribute("materialAutoExchangeVocals")]
		public MasterMaterialAutoExchangeMusicVocals[] materialAutoExchangeMusicVocals;

		[global::MessagePack.KeyAttribute("areaSpiritWorldTrees")]
		public MasterAreaSpiritWorldTree[] areaSpiritWorldTrees;

		[global::MessagePack.KeyAttribute("areaDecorations")]
		public global::Sekai.ApiData.MasterAreaDecoration[] areaDecorations;

		[global::MessagePack.KeyAttribute("storyMissions")]
		public MasterStoryMission[] storyMissions;

		[global::MessagePack.KeyAttribute("serialCodeCampaigns")]
		public global::Sekai.ApiData.MasterSerialCodeCampaign[] serialCodeCampaigns;

		[global::MessagePack.KeyAttribute("serialCodeItems")]
		public global::Sekai.ApiData.MasterSerialCodeItem[] serialCodeItems;

		[global::MessagePack.KeyAttribute("virtualShopItemFirstPurchaseBonuses")]
		public MasterVirtualShopItemFirstPurchaseBonus[] virtualShopItemFirstPurchaseBonuses;

		[global::MessagePack.KeyAttribute("subGameCharacterPenlightColors")]
		public global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] subGameCharacterPenlightColors;

		[global::MessagePack.KeyAttribute("characterArchiveMysekaiCharacterTalkGroups")]
		public global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[] characterArchiveMysekaiCharacterTalkGroups;

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckUnitEventLimitedBonuses")]
		public global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[] worldBloomSupportDeckUnitEventLimitedBonuses;

		[global::MessagePack.KeyAttribute("characterArchiveMysekaiCharacterTalkGroupTags")]
		public global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[] characterArchiveMysekaiCharacterTalkGroupTags;

		[global::MessagePack.KeyAttribute("birthdayParties")]
		public global::Sekai.ApiData.MasterBirthdayParty[] birthdayParties;

		[global::MessagePack.KeyAttribute("birthdayPartyDeliveryRewards")]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] birthdayPartyDeliveryRewards;

		[global::MessagePack.KeyAttribute("birthdayPartyDeliveryTotalRewards")]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] birthdayPartyDeliveryTotalRewards;

		[global::MessagePack.KeyAttribute("birthdayPartyDeliveryPointBonuses")]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[] birthdayPartyDeliveryPointBonuses;

		[global::MessagePack.KeyAttribute("birthdayPartyMysekaiFixtures")]
		public global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] birthdayPartyMysekaiFixtures;

		[global::MessagePack.KeyAttribute("birthdayPartyScenarios")]
		public global::Sekai.ApiData.MasterBirthdayPartyScenario[] birthdayPartyScenarios;

		[global::MessagePack.KeyAttribute("playerFrames")]
		public global::Sekai.ApiData.MasterPlayerFrame[] playerFrames;

		[global::MessagePack.KeyAttribute("playerFrameGroups")]
		public global::Sekai.ApiData.MasterPlayerFrameGroup[] playerFrameGroups;

		[global::MessagePack.KeyAttribute("playerFrameParts")]
		public global::Sekai.ApiData.MasterPlayerFramePart[] playerFrameParts;

		[global::MessagePack.KeyAttribute("worldBloomCostume2ds")]
		public global::Sekai.ApiData.MasterWorldBloomCostume2d[] worldBloomCostume2ds;

		[global::MessagePack.KeyAttribute("oneTimeBehaviors")]
		public MasterOneTimeBehavior[] oneTimeBehaviors;

		[global::MessagePack.KeyAttribute("eventHonorBonuses")]
		public global::Sekai.ApiData.MasterEventHonorBonus[] eventHonorBonuses;

		[global::MessagePack.KeyAttribute("eventSkillScoreUpLimits")]
		public global::Sekai.ApiData.MasterEventSkillScoreUpLimit[] eventSkillScoreUpLimits;

		[global::MessagePack.KeyAttribute("eventCardBonusLimits")]
		public global::Sekai.ApiData.MasterEventCardBonusLimit[] eventCardBonusLimits;

		[global::MessagePack.KeyAttribute("eventMysekaiFixtureGameCharacterPerformanceBonusLimits")]
		public global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[] eventMysekaiFixtureGameCharacterPerformanceBonusLimits;

		[global::MessagePack.KeyAttribute("eventTotalPowerLimits")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit> eventTotalPowerLimits;

		[global::MessagePack.KeyAttribute("virtualLiveGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup> virtualLiveGroups;

		[global::MessagePack.KeyAttribute("virtualLiveTransitionItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems;

		[global::MessagePack.KeyAttribute("collaborationModes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode> collaborationModes;

		[global::MessagePack.KeyAttribute("customMusicScoreTags")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreTag> customMusicScoreTags;

		[global::MessagePack.KeyAttribute("customMusicScoreDifficultyPlayLevels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel> customMusicScoreDifficultyPlayLevels;

		[global::MessagePack.KeyAttribute("customMusicScoreOfficialCreatorProfiles")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile> customMusicScoreOfficialCreatorProfiles;

		[global::MessagePack.KeyAttribute("customMusicScoreOfficialCreators")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator> customMusicScoreOfficialCreators;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator> customMusicScoreOfficialCreatorsByScoreId;

		[global::MessagePack.IgnoreMemberAttribute]
		private string snippetCachePath = string.Empty;

		[global::MessagePack.KeyAttribute("mysekaiSystemFixtures")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixture> mysekaiSystemFixtures;

		[global::MessagePack.KeyAttribute("mysekaiSystemFixtureTypeIcons")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon> mysekaiSystemFixtureTypeIcons;

		[global::MessagePack.KeyAttribute("mysekaiFixtures")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixture> mysekaiFixtures;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtures")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCustomFixture> mysekaiCustomFixtures;

		[global::MessagePack.KeyAttribute("mysekaiFixturePlants")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlant> mysekaiFixturePlants;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTags")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag> mysekaiFixtureTags;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTagGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup> mysekaiFixtureTagGroups;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTabViews")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTabView> mysekaiFixtureTabViews;

		[global::MessagePack.KeyAttribute("mysekaiFixtureMainGenres")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureMainGenre> mysekaiFixtureMainGenres;

		[global::MessagePack.KeyAttribute("mysekaiFixtureSubGenres")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureSubGenre> mysekaiFixtureSubGenres;

		[global::MessagePack.KeyAttribute("mysekaiFixturePlayerTimelines")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline> mysekaiFixturePlayerTimelines;

		[global::MessagePack.KeyAttribute("mysekaiSiteMysekaiPhenomenaSounds")]
		public global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[] mysekaiSiteMysekaiPhenomenaSounds;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetAfterEditHousingLayouts")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout> mysekaiCharacterTalkTweetAfterEditHousingLayouts;

		[global::MessagePack.KeyAttribute("mysekaiItemTabs")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItemTab> mysekaiItemTabs;

		[global::MessagePack.KeyAttribute("mysekaiMaterialTabs")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialTab> mysekaiMaterialTabs;

		[global::MessagePack.KeyAttribute("mysekaiToolTabs")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiToolTab> mysekaiToolTabs;

		[global::MessagePack.KeyAttribute("mysekaiMaterials")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterial> mysekaiMaterials;

		[global::MessagePack.KeyAttribute("mysekaiSites")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSite> mysekaiSites;

		[global::MessagePack.KeyAttribute("mysekaiSiteLevels")]
		public global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels;

		[global::MessagePack.KeyAttribute("mysekaiSiteGroups")]
		public global::Sekai.ApiData.MasterMysekaiSiteGroup[] mysekaiSiteGroups;

		[global::MessagePack.KeyAttribute("mysekaiSiteLayouts")]
		public global::Sekai.ApiData.MasterMysekaiSiteLayout[] mysekaiSiteLayouts;

		[global::MessagePack.KeyAttribute("mysekaiSiteBgms")]
		public global::Sekai.ApiData.MasterMysekaiSiteBgm[] mysekaiSiteBgms;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenas")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomena> mysekaiPhenomenas;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaBackgroundColors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor> mysekaiPhenomenaBackgroundColors;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>> mysekaiPhenomenaGroups;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaBgms")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBgm> mysekaiPhenomenaBgms;

		[global::MessagePack.KeyAttribute("mysekaiFixturePutSounds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePutSound> mysekaiFixturePutSounds;

		[global::MessagePack.KeyAttribute("mysekaiRefreshTimePeriods")]
		public global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[] mysekaiRefreshTimePeriods;

		[global::MessagePack.KeyAttribute("mysekaiReleaseConditionIcons")]
		public global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[] mysekaiReleaseConditionIcons;

		[global::MessagePack.KeyAttribute("mysekaiRankReleases")]
		public global::Sekai.ApiData.MasterMysekaiRankRelease[] mysekaiRankReleases;

		[global::MessagePack.KeyAttribute("mysekaiFixturePutLimitLevels")]
		public global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[] mysekaiFixturePutLimitLevels;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtures")]
		public global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[] mysekaiSiteHarvestFixtures;

		[global::MessagePack.KeyAttribute("mysekaiSiteBulkHarvests")]
		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[] mysekaiSiteBulkHarvests;

		[global::MessagePack.KeyAttribute("mysekaiSiteBulkHarvestTargets")]
		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[] mysekaiSiteBulkHarvestTargets;

		[global::MessagePack.KeyAttribute("mysekaiSiteBulkHarvestTargetGroups")]
		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[] mysekaiSiteBulkHarvestTargetGroups;

		[global::MessagePack.KeyAttribute("mysekaiShops")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiShop> mysekaiShops;

		[global::MessagePack.KeyAttribute("mysekaiShopCosts")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>> mysekaiShopCosts;

		[global::MessagePack.KeyAttribute("mysekaiStaminas")]
		public global::Sekai.ApiData.MasterMysekaiStamina[] mysekaiStaminas;

		[global::MessagePack.KeyAttribute("mysekaiStaminaRecovery")]
		public global::Sekai.ApiData.MasterMysekaiStaminaRecovery mysekaiStaminaRecovery;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalks")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk> mysekaiCharacterTalks;

		[global::MessagePack.KeyAttribute("mysekaiTutorialTalks")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialTalk> mysekaiTutorialTalks;

		[global::MessagePack.KeyAttribute("mysekaiTutorialCutScenes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialCutScene> mysekaiTutorialCutScenes;

		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiCharacterTalkFixtureUniques")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique> mysekaiTutorialMysekaiCharacterTalkFixtureUniques;

		[global::MessagePack.KeyAttribute("mysekaiCutScenes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCutScene> mysekaiCutScenes;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTogetherCommunications")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication> mysekaiCharacterTalkTogetherCommunications;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkMotions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion> mysekaiCharacterTalkMotions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkNoTalkMysekaiFixtureActions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction> mysekaiCharacterTalkNoTalkMysekaiFixtureActions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkActionPoints")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint> mysekaiCharacterTalkActionPoints;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet> mysekaiCharacterTalkTweets;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetGreetings")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting> mysekaiCharacterTalkTweetGreetings;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaTimePeriodTypeIntValues")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue> mysekaiPhenomenaTimePeriodTypeIntValues;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetGreetingConditions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition> mysekaiCharacterTalkTweetGreetingConditions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetWithoutRelatedTalks")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk> mysekaiCharacterTalkTweetWithoutRelatedTalks;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetHousingRoomSiteEntries")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry> mysekaiCharacterTalkTweetHousingRoomSiteEntries;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkConditions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkConditionGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> mysekaiCharacterTalkConditionGroups;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureCommonTweetGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup> mysekaiCharacterTalkFixtureCommonTweetGroups;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup> mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureCommons")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> mysekaiCharacterTalkFixtureCommons;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureTimelines")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> mysekaiCharacterTalkFixtureTimeline;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkSomeCharacterTalks")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk> mysekaiCharacterTalkSomeCharacterTalks;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkPreActions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction> mysekaiCharacterTalkPreActions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTerms")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm> mysekaiCharacterTalkTerms;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureTogetherCommunications")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication> mysekaiFixtureTogetherCommunications;

		[global::MessagePack.KeyAttribute("mysekaiPhotoGameCharacterUnitCalls")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall> mysekaiPhotoGameCharacterUnitCalls;

		[global::MessagePack.KeyAttribute("mysekaiBlueprints")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprint> mysekaiBlueprints;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintTerms")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm> mysekaiBlueprintTerms;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintMysekaiMaterialCosts")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>> mysekaiBlueprintMysekaiMaterialCosts;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintTermMysekaiMaterialCosts")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>> mysekaiBlueprintTermMysekaiMaterialCosts;

		[global::MessagePack.KeyAttribute("penlightUnits")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit> penlightUnits;

		[global::MessagePack.KeyAttribute("mysekaiGameCharacterUnitGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup> mysekaiGameCharacterUnitGroups;

		[global::MessagePack.KeyAttribute("mysekaiTools")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTool> mysekaiTools;

		[global::MessagePack.KeyAttribute("mysekaiItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItem> mysekaiItems;

		[global::MessagePack.KeyAttribute("mysekaiGates")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGate> mysekaiGates;

		[global::MessagePack.KeyAttribute("mysekaiGateLevels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateLevel> mysekaiGateLevels;

		[global::MessagePack.KeyAttribute("mysekaiGateMaterialGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateMaterialGroup> mysekaiGateMaterialGroups;

		[global::MessagePack.KeyAttribute("mysekaiGateCharacterVisitCountRates")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate> mysekaiGateCharacterVisitCountRates;

		[global::MessagePack.KeyAttribute("mysekaiGateCharacterLotteries")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterLottery> mysekaiGateCharacterLotteries;

		[global::MessagePack.KeyAttribute("mysekaiGateSkins")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateSkin> mysekaiGateSkins;

		[global::MessagePack.KeyAttribute("mysekaiGateCommonSkins")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCommonSkin> mysekaiGateCommonSkins;

		[global::MessagePack.KeyAttribute("mysekaiGateUnitSkins")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateUnitSkin> mysekaiGateUnitSkins;

		[global::MessagePack.KeyAttribute("mysekaiGateRefreshSchedules")]
		public global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[] mysekaiGateRefreshSchedules;

		[global::MessagePack.KeyAttribute("mysekaiRanks")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRank> mysekaiRanks;

		[global::MessagePack.KeyAttribute("mysekaiMusicRecords")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMusicRecord> mysekaiMusicRecords;

		[global::MessagePack.KeyAttribute("mysekaiMaterialGameCharacterRelations")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation> mysekaiMaterialGameCharacterRelations;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintMysekaiCanvasRelations")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation> mysekaiBlueprintMysekaiCanvasRelations;

		[global::MessagePack.KeyAttribute("cardMysekaiCanvasBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardMysekaiCanvasBonus> cardMysekaiCanvasBonuses;

		[global::MessagePack.KeyAttribute("mysekaiFixtureOnlyDisassembleMaterials")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial> mysekaiFixtureOnlyDisassembleMaterials;

		[global::MessagePack.KeyAttribute("mysekaiRecycleResources")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRecycleResource> mysekaiRecycleResources;

		[global::MessagePack.KeyAttribute("mysekaiSiteHousingPresetGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup> mysekaiSiteHousingPresetGroups;

		[global::MessagePack.KeyAttribute("mysekaiSiteHousingPreset")]
		public global::Sekai.ApiData.MasterMysekaiSiteHousingPreset mysekaiSiteHousingPreset;

		[global::MessagePack.KeyAttribute("mysekaiSiteHousingLayoutUnavailableZones")]
		public global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[] mysekaiSiteHousingLayoutUnavailableZones;

		[global::MessagePack.KeyAttribute("mysekaiConvertItems")]
		public global::Sekai.ApiData.MasterMysekaiConvertItem[] mysekaiConvertItems;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemTabs")]
		public global::Sekai.ApiData.MasterMysekaiConvertItemTab[] mysekaiConvertItemTabs;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainMysekaiBlueprints")]
		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[] mysekaiConvertItemObtainMysekaiBlueprints;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainMysekaiMusicRecords")]
		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[] mysekaiConvertItemObtainMysekaiMusicRecords;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainMysekaiBlueprintChoices")]
		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[] mysekaiConvertItemObtainMysekaiBlueprintChoices;

		[global::MessagePack.KeyAttribute("mysekaiConvertFixtureLevelReleases")]
		public global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[] mysekaiConvertFixtureLevelReleases;

		[global::MessagePack.KeyAttribute("mysekaiConvertFixtureSlot")]
		public global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot mysekaiConvertFixtureSlot;

		[global::MessagePack.KeyAttribute("mysekaiMusicRecordCategories")]
		public global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[] mysekaiMusicRecordCategories;

		[global::MessagePack.KeyAttribute("mysekaiMaterialPossessions")]
		public global::Sekai.ApiData.MasterMysekaiMaterialPossession[] mysekaiMaterialPossessions;

		[global::MessagePack.KeyAttribute("mysekaiFixturePossessions")]
		public global::Sekai.ApiData.MasterMysekaiFixturePossession[] mysekaiFixturePossessions;

		[global::MessagePack.KeyAttribute("mysekaiPhotoDecorations")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoDecoration> mysekaiPhotoDecorations;

		[global::MessagePack.KeyAttribute("mysekaiPhotoEffects")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoEffect> mysekaiPhotoEffects;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissionSheets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionSheet> mysekaiNormalMissionSheets;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissions")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>> mysekaiNormalMissions;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissionRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>> mysekaiNormalMissionRewards;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissionRewardMysekaiRankObtainedExps")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp> mysekaiNormalMissionRewardMysekaiRankObtainedExps;

		[global::MessagePack.KeyAttribute("mysekaiColorfulPass")]
		public global::Sekai.ApiData.MasterMysekaiColorfulPass mysekaiColorfulpass;

		[global::MessagePack.KeyAttribute("mysekaiMissionPasses")]
		public global::Sekai.ApiData.MasterMysekaiMissionPass[] mysekaiMissionPasses;

		[global::MessagePack.KeyAttribute("mysekaiLiveMissionRewardGameCharacters")]
		public global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[] mysekaiLiveMissionRewardGameCharacters;

		[global::MessagePack.KeyAttribute("mysekaiLiveMissionRewardMysekaiFixtures")]
		public global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[] mysekaiLiveMissionRewardMysekaiFixtures;

		[global::MessagePack.KeyAttribute("mysekaiFixtureMysekaiFixtureLabelRelations")]
		public global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[] mysekaiFixtureMysekaiFixtureLabelRelations;

		[global::MessagePack.KeyAttribute("mysekaiFixtureLabels")]
		public global::Sekai.ApiData.MasterMysekaiFixtureLabel[] mysekaiFixtureLabels;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintShops")]
		public global::Sekai.ApiData.MasterMysekaiBlueprintShop[] mysekaiBlueprintShops;

		[global::MessagePack.KeyAttribute("mysekaiSiteFootsteps")]
		public global::Sekai.ApiData.MasterMysekaiSiteFootstep[] mysekaiSiteFootsteps;

		[global::MessagePack.KeyAttribute("mysekaiFixtureFootsteps")]
		public global::Sekai.ApiData.MasterMysekaiFixtureFootstep[] mysekaiFixtureFootsteps;

		[global::MessagePack.KeyAttribute("mysekaiTutorialUseResources")]
		public global::Sekai.ApiData.MasterMysekaiTutorialUseResource[] mysekaiTutorialUseResources;

		[global::MessagePack.KeyAttribute("mysekaiMissionMysekaiFixtureGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>> mysekaiMissionMysekaiFixtureGroups;

		[global::MessagePack.KeyAttribute("mysekaiReleaseElements")]
		public global::Sekai.ApiData.MasterMysekaiReleaseElement[] mysekaiReleaseElements;

		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiStaminaLimits")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit> mysekaiTutorialMysekaiStaminaLimits;

		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiSiteHarvestFixtureGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>> mysekaiTutorialMysekaiSiteHarvestFixtureGroups;

		[global::MessagePack.KeyAttribute("mysekaiRankObtainedExps")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRankObtainedExp> mysekaiRankObtainedExps;

		[global::MessagePack.KeyAttribute("mysekaiFixtureGameCharacterGroupPerformanceBonuses")]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[] mysekaiFixtureGameCharacterGroupPerformanceBonuses;

		[global::MessagePack.KeyAttribute("mysekaiFixtureGameCharacterPerformanceBonusLimit")]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit mysekaiFixtureGameCharacterPerformanceBonusLimit;

		[global::MessagePack.KeyAttribute("mysekaiFixtureGameCharacterGroups")]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[] mysekaiFixtureGameCharacterGroups;

		[global::MessagePack.KeyAttribute("mysekaiHousingExhibitions")]
		public global::Sekai.ApiData.MasterMysekaiHousingExhibition[] mysekaiHousingExhibitions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkSoloActions")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction[] mysekaiCharacterTalkSoloActions;

		[global::MessagePack.KeyAttribute("mysekaiFixtureIdleTimelines")]
		public global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[] mysekaiFixtureIdleTimelines;

		[global::MessagePack.KeyAttribute("mysekaiFixtureCharacter2ds")]
		public global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d[] mysekaiFixtureCharacter2ds;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitions")]
		public global::Sekai.ApiData.MasterMysekaiHousingCompetition[] mysekaiHousingCompetitions;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionLotteryHours")]
		public global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[] mysekaiHousingCompetitionLotteryHours;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionReviewRanks")]
		public global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[] mysekaiHousingCompetitionReviewRanks;

		[global::MessagePack.KeyAttribute("mysekaiFixtureDisassembleResources")]
		public global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[] mysekaiFixtureDisassembleResources;

		

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public SnippetMasterCostume3dModelDefaultHairCacheData Costume3dModelDefaultHairsData
		{
			get
			{
				SnippetMasterCostume3dModelDefaultHairCacheData costume3dModelDefaultHairsData = _costume3dModelDefaultHairsData;
				if (costume3dModelDefaultHairsData == null)
				{
					_costume3dModelDefaultHairsData = SnippetMasterCacheUtility.LoadFromStorage<SnippetMasterCostume3dModelDefaultHairCacheData>(snippetCachePath);
					costume3dModelDefaultHairsData = _costume3dModelDefaultHairsData;
					if (costume3dModelDefaultHairsData != null)
					{
						return costume3dModelDefaultHairsData;
					}
					_costume3dModelDefaultHairsData = new SnippetMasterCostume3dModelDefaultHairCacheData();
					costume3dModelDefaultHairsData = _costume3dModelDefaultHairsData;
				}
				return costume3dModelDefaultHairsData;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public SnippetMasterResourceBoxCacheData ResourceBoxData
		{
			get
			{
				SnippetMasterResourceBoxCacheData resourceBoxData = _resourceBoxData;
				if (resourceBoxData == null)
				{
					_resourceBoxData = SnippetMasterCacheUtility.LoadFromStorage<SnippetMasterResourceBoxCacheData>(snippetCachePath);
					resourceBoxData = _resourceBoxData;
					if (resourceBoxData != null)
					{
						return resourceBoxData;
					}
					_resourceBoxData = new SnippetMasterResourceBoxCacheData();
					resourceBoxData = _resourceBoxData;
				}
				return resourceBoxData;
			}
		}

		

		public CachedMaserDataAll()
		{
		}

		public CachedMaserDataAll(SuiteMaster masterDataAll, string snippetCachePath)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			this.snippetCachePath = snippetCachePath;
			Create(masterDataAll);
			_ = global::UnityEngine.Time.realtimeSinceStartup;
		}

		public void SetSnippetCachePath(string snippetCachePath)
		{
			this.snippetCachePath = snippetCachePath;
		}

		public void DisposeSnippetCache()
		{
			_resourceBoxData?.Dispose();
			_resourceBoxData = null;
			
			
			
			
			_costume3dModelDefaultHairsData?.Dispose();
			_costume3dModelDefaultHairsData = null;
			
			
			
			
			global::System.GC.Collect(0, global::System.GCCollectionMode.Optimized, blocking: true, compacting: true);
		}

		public void Create(SuiteMaster masterDataAll)
		{
			gameCharacters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter>();
			MasterGameCharacter[] array = masterDataAll.gameCharacters;
			if (array != null && array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MasterGameCharacter masterGameCharacter = array[(nint)num];
					gameCharacters.Add(masterGameCharacter.id, masterGameCharacter);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			outsideCharacters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter>();
			MasterOutsideCharacter[] array2 = masterDataAll.outsideCharacters;
			if (array2 != null && array2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					MasterOutsideCharacter masterOutsideCharacter = array2[(nint)num3];
					outsideCharacters.Add(masterOutsideCharacter.id, masterOutsideCharacter);
					if (num4 + 1 >= array2.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			unitProfiles = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile>();
			MasterUnitProfile[] array3 = masterDataAll.unitProfiles;
			if (array3 != null && array3.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					MasterUnitProfile masterUnitProfile = array3[(nint)num5];
					unitProfiles.Add(masterUnitProfile.unit, masterUnitProfile);
					if (num6 + 1 >= array3.Length)
					{
						break;
					}
					num5++;
					num6++;
				}
			}
			actionSets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet>();
			MasterActionSet[] array4 = masterDataAll.actionSets;
			if (array4 != null && array4.Length >= 1)
			{
				long num7 = 0L;
				int num8 = 0;
				while (true)
				{
					MasterActionSet masterActionSet = array4[(nint)num7];
					actionSets.Add(masterActionSet.id, masterActionSet);
					if (num8 + 1 >= array4.Length)
					{
						break;
					}
					num7++;
					num8++;
				}
			}
			areas = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea>();
			MasterArea[] array5 = masterDataAll.areas;
			if (array5 != null && array5.Length >= 1)
			{
				long num9 = 0L;
				int num10 = 0;
				while (true)
				{
					MasterArea masterArea = array5[(nint)num9];
					areas.Add(masterArea.id, masterArea);
					if (num10 + 1 >= array5.Length)
					{
						break;
					}
					num9++;
					num10++;
				}
			}
			character2ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D>();
			MasterCharacter2D[] array6 = masterDataAll.character2ds;
			if (array6 != null && array6.Length >= 1)
			{
				long num11 = 0L;
				int num12 = 0;
				while (true)
				{
					MasterCharacter2D masterCharacter2D = array6[(nint)num11];
					character2ds.Add(masterCharacter2D.id, masterCharacter2D);
					if (num12 + 1 >= array6.Length)
					{
						break;
					}
					num11++;
					num12++;
				}
			}
			cards = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard>();
			MasterCard[] array7 = masterDataAll.cards;
			if (array7 != null && array7.Length >= 1)
			{
				long num13 = 0L;
				int num14 = 0;
				while (true)
				{
					MasterCard masterCard = array7[(nint)num13];
					cards.Add(masterCard.id, masterCard);
					if (num14 + 1 >= array7.Length)
					{
						break;
					}
					num13++;
					num14++;
				}
			}
			bonds = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>();
			MasterBond[] array8 = masterDataAll.bonds;
			if (array8 != null && array8.Length >= 1)
			{
				long num15 = 0L;
				int num16 = 0;
				while (true)
				{
					MasterBond masterBond = array8[(nint)num15];
					if (!bonds.ContainsKey(masterBond.characterId1))
					{
						bonds[masterBond.characterId1] = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>();
					}
					bonds[masterBond.characterId1][masterBond.characterId2] = masterBond;
					if (num16 + 1 >= array8.Length)
					{
						break;
					}
					num15++;
					num16++;
				}
			}
			bondRewards = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward>();
			MasterBondsReward[] bondsRewards = masterDataAll.bondsRewards;
			if (bondsRewards != null && bondsRewards.Length >= 1)
			{
				long num17 = 0L;
				int num18 = 0;
				while (true)
				{
					MasterBondsReward masterBondsReward = bondsRewards[(nint)num17];
					bondRewards.Add(masterBondsReward.id, masterBondsReward);
					if (num18 + 1 >= bondsRewards.Length)
					{
						break;
					}
					num17++;
					num18++;
				}
			}
			skills = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill>();
			MasterSkill[] array9 = masterDataAll.skills;
			if (array9 != null && array9.Length >= 1)
			{
				long num19 = 0L;
				int num20 = 0;
				while (true)
				{
					MasterSkill masterSkill = array9[(nint)num19];
					skills.Add(masterSkill.id, masterSkill);
					if (num20 + 1 >= array9.Length)
					{
						break;
					}
					num19++;
					num20++;
				}
			}
			cardEpisodes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode>();
			MasterCardEpisode[] array10 = masterDataAll.cardEpisodes;
			if (array10 != null && array10.Length >= 1)
			{
				long num21 = 0L;
				int num22 = 0;
				while (true)
				{
					MasterCardEpisode masterCardEpisode = array10[(nint)num21];
					cardEpisodes.Add(masterCardEpisode.id, masterCardEpisode);
					if (num22 + 1 >= array10.Length)
					{
						break;
					}
					num21++;
					num22++;
				}
			}
			cardRarities = new global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>();
			MasterCardRarity[] array11 = masterDataAll.cardRarities;
			if (array11 != null && array11.Length >= 1)
			{
				long num23 = 0L;
				int num24 = 0;
				while (true)
				{
					MasterCardRarity masterCardRarity = array11[(nint)num23];
					cardRarities.Add(masterCardRarity.Type, masterCardRarity);
					if (num24 + 1 >= array11.Length)
					{
						break;
					}
					num23++;
					num24++;
				}
			}
			cardSupplies = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply>();
			global::Sekai.ApiData.MasterCardSupply[] array12 = masterDataAll.cardSupplies;
			if (array12 != null && array12.Length >= 1)
			{
				long num25 = 0L;
				int num26 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterCardSupply masterCardSupply = array12[(nint)num25];
					cardSupplies.Add(masterCardSupply.id, masterCardSupply);
					if (num26 + 1 >= array12.Length)
					{
						break;
					}
					num25++;
					num26++;
				}
			}
			cardSupplyGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup>();
			global::Sekai.ApiData.MasterCardSupplyGroup[] array13 = masterDataAll.cardSupplyGroups;
			if (array13 != null && array13.Length >= 1)
			{
				long num27 = 0L;
				int num28 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterCardSupplyGroup masterCardSupplyGroup = array13[(nint)num27];
					cardSupplyGroups.Add(masterCardSupplyGroup.id, masterCardSupplyGroup);
					if (num28 + 1 >= array13.Length)
					{
						break;
					}
					num27++;
					num28++;
				}
			}
			musicTags = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>();
			if (masterDataAll.musicTags != null)
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::System.Collections.Generic.List<global::Sekai.MasterMusicTag>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::System.Collections.Generic.List<global::Sekai.MasterMusicTag>>();
				MasterMusicTag[] array14 = masterDataAll.musicTags;
				if (array14.Length >= 1)
				{
					long num29 = 0L;
					int num30 = 0;
					while (true)
					{
						MasterMusicTag masterMusicTag = array14[(nint)num29];
						if (dictionary.ContainsKey(masterMusicTag.MusicTag))
						{
							dictionary[masterMusicTag.MusicTag].Add(masterMusicTag);
						}
						else
						{
							global::System.Collections.Generic.List<global::Sekai.MasterMusicTag> list = new global::System.Collections.Generic.List<global::Sekai.MasterMusicTag>();
							list.Add(masterMusicTag);
							dictionary.Add(masterMusicTag.MusicTag, list);
						}
						if (num30 + 1 >= array14.Length)
						{
							break;
						}
						num29 = (uint)(num30 + 1);
						num30++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicTag, global::System.Collections.Generic.List<global::Sekai.MasterMusicTag>> item in dictionary)
				{
					musicTags.Add(value: item.Value.ToArray(), key: item.Key);
				}
			}
			musicAlls = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>();
			MasterMusic[] musics = masterDataAll.musics;
			if (musics != null && musics.Length >= 1)
			{
				long num31 = 0L;
				while (true)
				{
					if ((uint)num31 >= (uint)musics.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterMusic masterMusic = musics[(nint)num31];
					MasterMusicAll masterMusicAll = new MasterMusicAll();
					MasterMusic masterMusic2 = masterMusic;
					int id = masterMusic2.id;
					masterMusicAll.music = masterMusic2;
					masterMusicAll.id = id;
					masterMusicAll.musicArtist = masterDataAll.musicArtists?.FirstOrDefault((MasterMusicArtist x) =>
					{
						MasterMusic masterMusic7 = masterMusic;
						return x.id == masterMusic7.creatorArtistId;
					});
					if (masterDataAll.musicDifficulties != null)
					{
						global::System.Collections.Generic.List<global::Sekai.MasterMusicDifficulty> list2 = new global::System.Collections.Generic.List<global::Sekai.MasterMusicDifficulty>();
						MasterMusicDifficulty[] array15 = masterDataAll.musicDifficulties;
						if (array15.Length >= 1)
						{
							long num32 = 0L;
							int num33 = 0;
							while (true)
							{
								MasterMusicDifficulty masterMusicDifficulty = array15[(nint)num32];
								MasterMusic masterMusic3 = masterMusic;
								if (masterMusicDifficulty.musicId == masterMusic3.id)
								{
									list2.Add(masterMusicDifficulty);
								}
								if (num33 + 1 >= array15.Length)
								{
									break;
								}
								num32 = (uint)(num33 + 1);
								num33++;
							}
						}
						masterMusicAll.musicDifficulties = list2.ToArray();
					}
					if (masterDataAll.musicVocals != null)
					{
						global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal> list3 = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
						MasterMusicVocal[] array16 = masterDataAll.musicVocals;
						if (array16.Length >= 1)
						{
							long num34 = 0L;
							int num35 = 0;
							while (true)
							{
								MasterMusicVocal masterMusicVocal = array16[(nint)num34];
								MasterMusic masterMusic4 = masterMusic;
								if (masterMusicVocal.musicId == masterMusic4.id)
								{
									list3.Add(masterMusicVocal);
								}
								if (num35 + 1 >= array16.Length)
								{
									break;
								}
								num34 = (uint)(num35 + 1);
								num35++;
							}
						}
						masterMusicAll.musicVocals = list3.ToArray();
					}
					if (masterDataAll.musicAchievements != null)
					{
						global::System.Collections.Generic.List<global::Sekai.MasterMusicAchievement> list4 = new global::System.Collections.Generic.List<global::Sekai.MasterMusicAchievement>();
						MasterMusicAchievement[] array17 = masterDataAll.musicAchievements;
						int num36 = array17.Length;
						if (num36 >= 1)
						{
							long num37 = 0L;
							uint num38 = (uint)num36;
							while (true)
							{
								if ((uint)num37 >= num38)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (list4 == null)
								{
									throw new global::System.NullReferenceException();
								}
								list4.Add(array17[(nint)num37]);
								int num39 = array17.Length;
								if (num37 + 1L >= num39)
								{
									break;
								}
								num37++;
								num38 = (uint)num39;
							}
						}
						masterMusicAll.musicAchievements = list4.ToArray();
					}
					if (masterDataAll.musicVideoCharacters != null)
					{
						masterMusicAll.musicVideoCharacters = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>();
						MasterMusicVideoCharacter[] musicVideoCharacters = masterDataAll.musicVideoCharacters;
						if (musicVideoCharacters.Length >= 1)
						{
							long num40 = 0L;
							int num41 = 0;
							while (true)
							{
								MasterMusicVideoCharacter masterMusicVideoCharacter = musicVideoCharacters[(nint)num40];
								MasterMusic masterMusic5 = masterMusic;
								if (masterMusicVideoCharacter.musicId == masterMusic5.id)
								{
									masterMusicAll.musicVideoCharacters.Add(masterMusicVideoCharacter);
								}
								if (num41 + 1 >= musicVideoCharacters.Length)
								{
									break;
								}
								num40 = (uint)(num41 + 1);
								num41++;
							}
						}
					}
					if (!masterDataAll.limitedTimeMusics.IsNullOrEmpty())
					{
						masterMusicAll.isLimitedTimeMusic = masterDataAll.limitedTimeMusics.Any((global::Sekai.ApiData.MasterLimitedTimeMusic x) =>
						{
							MasterMusic masterMusic7 = masterMusic;
							return x.musicId == masterMusic7.id;
						});
					}
					MasterMusic masterMusic6 = masterMusic;
					musicAlls.Add(masterMusic6.id, masterMusicAll);
					if (num31 + 1L >= musics.Length)
					{
						break;
					}
					num31++;
				}
			}
			musicCollaborations = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration>();
			MasterMusicCollaboration[] array18 = masterDataAll.musicCollaborations;
			if (array18 != null && array18.Length >= 1)
			{
				long num42 = 0L;
				int num43 = 0;
				while (true)
				{
					MasterMusicCollaboration masterMusicCollaboration = array18[(nint)num42];
					musicCollaborations.Add(masterMusicCollaboration.id, masterMusicCollaboration);
					if (num43 + 1 >= array18.Length)
					{
						break;
					}
					num42++;
					num43++;
				}
			}
			musicDifficulties = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty>();
			MasterMusicDifficulty[] array19 = masterDataAll.musicDifficulties;
			if (array19 != null && array19.Length >= 1)
			{
				long num44 = 0L;
				int num45 = 0;
				while (true)
				{
					MasterMusicDifficulty masterMusicDifficulty2 = array19[(nint)num44];
					musicDifficulties.Add(masterMusicDifficulty2.id, masterMusicDifficulty2);
					if (num45 + 1 >= array19.Length)
					{
						break;
					}
					num44++;
					num45++;
				}
			}
			releaseConditions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>();
			MasterReleaseCondition[] array20 = masterDataAll.releaseConditions;
			if (array20 != null && array20.Length >= 1)
			{
				long num46 = 0L;
				int num47 = 0;
				while (true)
				{
					MasterReleaseCondition masterReleaseCondition = array20[(nint)num46];
					releaseConditions.Add(masterReleaseCondition.id, masterReleaseCondition);
					if (num47 + 1 >= array20.Length)
					{
						break;
					}
					num46++;
					num47++;
				}
			}
			playLevelScores = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>();
			MasterPlayLevelScore[] array21 = masterDataAll.playLevelScores;
			if (array21 != null && array21.Length >= 1)
			{
				long num48 = 0L;
				int num49 = 0;
				while (true)
				{
					MasterPlayLevelScore masterPlayLevelScore = array21[(nint)num48];
					if (!playLevelScores.ContainsKey(masterPlayLevelScore.playLevel))
					{
						playLevelScores.Add(masterPlayLevelScore.playLevel, new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>());
					}
					playLevelScores[masterPlayLevelScore.playLevel].Add(masterPlayLevelScore.liveType, masterPlayLevelScore);
					if (num49 + 1 >= array21.Length)
					{
						break;
					}
					num48++;
					num49++;
				}
			}
			shops = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>();
			MasterShop[] array22 = masterDataAll.shops;
			if (array22 != null && array22.Length >= 1)
			{
				long num50 = 0L;
				int num51 = 0;
				while (true)
				{
					MasterShop masterShop = array22[(nint)num50];
					shops.Add(masterShop.id, masterShop);
					if (num51 + 1 >= array22.Length)
					{
						break;
					}
					num50++;
					num51++;
				}
			}
			shopItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShopItem[]>();
			if (masterDataAll.shopItems != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterShopItem>> dictionary2 = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterShopItem>>();
				MasterShopItem[] array23 = masterDataAll.shopItems;
				if (array23.Length >= 1)
				{
					long num52 = 0L;
					int num53 = 0;
					while (true)
					{
						MasterShopItem masterShopItem = array23[(nint)num52];
						if (!dictionary2.ContainsKey(masterShopItem.shopId))
						{
							dictionary2.Add(masterShopItem.shopId, new global::System.Collections.Generic.List<global::Sekai.MasterShopItem>());
						}
						dictionary2[masterShopItem.shopId].Add(masterShopItem);
						if (num53 + 1 >= array23.Length)
						{
							break;
						}
						num52 = (uint)(num53 + 1);
						num53++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.MasterShopItem>> item2 in dictionary2)
				{
					shopItems.Add(value: item2.Value.ToArray(), key: item2.Key);
				}
			}
			
			MasterCostume3DShopItem[] costume3dShopItems = masterDataAll.costume3dShopItems;
			if (costume3dShopItems != null)
			{
				int num54 = costume3dShopItems.Length;
				if (num54 >= 1)
				{
					int num55 = 0;
					long num56 = 0L;
					while (true)
					{
						if ((uint)num55 >= (uint)num54)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterCostume3DShopItem masterCostume3DShopItem = costume3dShopItems[(nint)num56];
						
						num54 = costume3dShopItems.Length;
						if (num55 + 1 >= num54)
						{
							break;
						}
						num55++;
						num56++;
					}
				}
			}
			
			areaItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem>();
			MasterAreaItem[] array24 = masterDataAll.areaItems;
			if (array24 != null && array24.Length >= 1)
			{
				long num57 = 0L;
				int num58 = 0;
				while (true)
				{
					MasterAreaItem masterAreaItem = array24[(nint)num57];
					areaItems.Add(masterAreaItem.id, masterAreaItem);
					if (num58 + 1 >= array24.Length)
					{
						break;
					}
					num57++;
					num58++;
				}
			}
			areaItemLevels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]>();
			if (masterDataAll.areaItemLevels != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>> dictionary3 = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>>();
				MasterAreaItemLevel[] array25 = masterDataAll.areaItemLevels;
				if (array25.Length >= 1)
				{
					long num59 = 0L;
					int num60 = 0;
					while (true)
					{
						MasterAreaItemLevel masterAreaItemLevel = array25[(nint)num59];
						if (!dictionary3.ContainsKey(masterAreaItemLevel.areaItemId))
						{
							dictionary3.Add(masterAreaItemLevel.areaItemId, new global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>());
						}
						dictionary3[masterAreaItemLevel.areaItemId].Add(masterAreaItemLevel);
						if (num60 + 1 >= array25.Length)
						{
							break;
						}
						num59 = (uint)(num60 + 1);
						num60++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>> item3 in dictionary3)
				{
					areaItemLevels.Add(value: item3.Value.ToArray(), key: item3.Key);
				}
			}
			materials = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial>();
			if (masterDataAll.materialExchangeSummaries != null)
			{
				MasterMaterial[] array26 = masterDataAll.materials;
				if (array26.Length >= 1)
				{
					long num61 = 0L;
					int num62 = 0;
					while (true)
					{
						MasterMaterial masterMaterial = array26[(nint)num61];
						materials.Add(masterMaterial.id, masterMaterial);
						if (num62 + 1 >= array26.Length)
						{
							break;
						}
						num61 = (uint)(num62 + 1);
						num62++;
					}
				}
			}
			ingamePlayLevels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels>();
			MasterIngamePlayLevels[] array27 = masterDataAll.ingamePlayLevels;
			if (array27 != null && array27.Length >= 1)
			{
				long num63 = 0L;
				int num64 = 0;
				while (true)
				{
					MasterIngamePlayLevels masterIngamePlayLevels = array27[(nint)num63];
					ingamePlayLevels.Add(masterIngamePlayLevels.playLevel, masterIngamePlayLevels);
					if (num64 + 1 >= array27.Length)
					{
						break;
					}
					num63++;
					num64++;
				}
			}
			ingameNotes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNotes>();
			MasterIngameNotes[] array28 = masterDataAll.ingameNotes;
			if (array28 != null && array28.Length >= 1)
			{
				long num65 = 0L;
				int num66 = 0;
				while (true)
				{
					MasterIngameNotes masterIngameNotes = array28[(nint)num65];
					ingameNotes.Add(masterIngameNotes.id, masterIngameNotes);
					if (num66 + 1 >= array28.Length)
					{
						break;
					}
					num65++;
					num66++;
				}
			}
			ingameNoteJudges = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNoteJudges>();
			MasterIngameNoteJudges[] array29 = masterDataAll.ingameNoteJudges;
			if (array29 != null && array29.Length >= 1)
			{
				long num67 = 0L;
				int num68 = 0;
				while (true)
				{
					MasterIngameNoteJudges masterIngameNoteJudges = array29[(nint)num67];
					ingameNoteJudges.Add(masterIngameNoteJudges.id, masterIngameNoteJudges);
					if (num68 + 1 >= array29.Length)
					{
						break;
					}
					num67++;
					num68++;
				}
			}
			ingameComboScoreFactors = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>();
			MasterIngameCombos[] ingameCombos = masterDataAll.ingameCombos;
			if (ingameCombos != null)
			{
				if (ingameCombos.Length >= 1)
				{
					long num69 = 0L;
					int num70 = 0;
					while (true)
					{
						MasterIngameCombos masterIngameCombos = ingameCombos[(nint)num69];
						int toCount = masterIngameCombos.toCount;
						float scoreCoefficient = masterIngameCombos.scoreCoefficient;
						global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> list5 = ingameComboScoreFactors;
						global::System.Collections.Generic.KeyValuePair<int, float> keyValuePair = default;
						list5.Add(new global::System.Collections.Generic.KeyValuePair<int, float>(toCount, scoreCoefficient));
						if (num70 + 1 >= ingameCombos.Length)
						{
							break;
						}
						num69++;
						num70++;
					}
				}
				ingameComboScoreFactors.Sort((global::System.Collections.Generic.KeyValuePair<int, float> x, global::System.Collections.Generic.KeyValuePair<int, float> y) => x.Key - y.Key);
			}
			ingameCutins = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins>();
			MasterIngameCutins[] array30 = masterDataAll.ingameCutins;
			if (array30 != null && array30.Length >= 1)
			{
				long num71 = 0L;
				int num72 = 0;
				while (true)
				{
					MasterIngameCutins masterIngameCutins = array30[(nint)num71];
					ingameCutins.Add(masterIngameCutins.musicDifficulty, masterIngameCutins);
					if (num72 + 1 >= array30.Length)
					{
						break;
					}
					num71++;
					num72++;
				}
			}
			
			MasterIngameCutinCharacters[] ingameCutinCharacters = masterDataAll.ingameCutinCharacters;
			if (ingameCutinCharacters != null)
			{
				int num73 = ingameCutinCharacters.Length;
				if (num73 >= 1)
				{
					int num74 = 0;
					long num75 = 0L;
					while (true)
					{
						if ((uint)num74 >= (uint)num73)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterIngameCutinCharacters masterIngameCutinCharacters = ingameCutinCharacters[(nint)num75];
						
						num73 = ingameCutinCharacters.Length;
						if (num74 + 1 >= num73)
						{
							break;
						}
						num74++;
						num75++;
					}
				}
			}
			
			ingameJudgeFrames = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>>();
			MasterIngameJudgeFrame[] array31 = masterDataAll.ingameJudgeFrames;
			if (array31 != null && array31.Length >= 1)
			{
				long num76 = 0L;
				int num77 = 0;
				while (true)
				{
					MasterIngameJudgeFrame masterIngameJudgeFrame = array31[(nint)num76];
					int id2 = masterIngameJudgeFrame.id;
					global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>> list6 = ingameJudgeFrames;
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame> keyValuePair2 = default;
					list6.Add(new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>(id2, masterIngameJudgeFrame));
					if (num77 + 1 >= array31.Length)
					{
						break;
					}
					num76++;
					num77++;
				}
			}
			
			MasterGacha[] gachas = masterDataAll.gachas;
			if (gachas != null)
			{
				int num78 = gachas.Length;
				if (num78 >= 1)
				{
					int num79 = 0;
					long num80 = 0L;
					while (true)
					{
						if ((uint)num79 >= (uint)num78)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterGacha masterGacha = gachas[(nint)num80];
						
						num78 = gachas.Length;
						if (num79 + 1 >= num78)
						{
							break;
						}
						num79++;
						num80++;
					}
				}
			}
			MasterGachaBonus[] gachaBonuses = masterDataAll.gachaBonuses;
			if (gachaBonuses != null)
			{
				int num81 = gachaBonuses.Length;
				if (num81 >= 1)
				{
					int num82 = 0;
					long num83 = 0L;
					while (true)
					{
						if ((uint)num82 >= (uint)num81)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterGachaBonus masterGachaBonus = gachaBonuses[(nint)num83];
						
						num81 = gachaBonuses.Length;
						if (num82 + 1 >= num81)
						{
							break;
						}
						num82++;
						num83++;
					}
				}
			}
			MasterGachaBonusPoint[] gachaBonusPoints = masterDataAll.gachaBonusPoints;
			if (gachaBonusPoints != null)
			{
				int num84 = gachaBonusPoints.Length;
				if (num84 >= 1)
				{
					int num85 = 0;
					long num86 = 0L;
					while (true)
					{
						if ((uint)num85 >= (uint)num84)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterGachaBonusPoint masterGachaBonusPoint = gachaBonusPoints[(nint)num86];
						
						num84 = gachaBonusPoints.Length;
						if (num85 + 1 >= num84)
						{
							break;
						}
						num85++;
						num86++;
					}
				}
			}
			MasterGachaExtra[] gachaExtras = masterDataAll.gachaExtras;
			if (gachaExtras != null)
			{
				int num87 = gachaExtras.Length;
				if (num87 >= 1)
				{
					int num88 = 0;
					long num89 = 0L;
					while (true)
					{
						if ((uint)num88 >= (uint)num87)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterGachaExtra masterGachaExtra = gachaExtras[(nint)num89];
						
						num87 = gachaExtras.Length;
						if (num88 + 1 >= num87)
						{
							break;
						}
						num88++;
						num89++;
					}
				}
			}
			MasterGiftGachaExchange[] giftGachaExchanges = masterDataAll.giftGachaExchanges;
			if (giftGachaExchanges != null)
			{
				int num90 = giftGachaExchanges.Length;
				if (num90 >= 1)
				{
					int num91 = 0;
					long num92 = 0L;
					while (true)
					{
						if ((uint)num91 >= (uint)num90)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterGiftGachaExchange masterGiftGachaExchange = giftGachaExchanges[(nint)num92];
						
						num90 = giftGachaExchanges.Length;
						if (num91 + 1 >= num90)
						{
							break;
						}
						num91++;
						num92++;
					}
				}
			}
			MasterGachaTabParent[] gachaTabs = masterDataAll.gachaTabs;
			if (gachaTabs != null)
			{
				int num93 = gachaTabs.Length;
				if (num93 >= 1)
				{
					int num94 = 0;
					long num95 = 0L;
					while (true)
					{
						if ((uint)num94 >= (uint)num93)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterGachaTabParent masterGachaTabParent = gachaTabs[(nint)num95];
						
						num93 = gachaTabs.Length;
						if (num94 + 1 >= num93)
						{
							break;
						}
						num94++;
						num95++;
					}
				}
			}
			global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup[] gachaBonusItemReceivableRewards = masterDataAll.gachaBonusItemReceivableRewards;
			if (gachaBonusItemReceivableRewards != null)
			{
				int num96 = gachaBonusItemReceivableRewards.Length;
				if (num96 >= 1)
				{
					int num97 = 0;
					long num98 = 0L;
					while (true)
					{
						if ((uint)num97 >= (uint)num96)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup masterGachaBonusItemReceivableRewardGroup = gachaBonusItemReceivableRewards[(nint)num98];
						
						num96 = gachaBonusItemReceivableRewards.Length;
						if (num97 + 1 >= num96)
						{
							break;
						}
						num97++;
						num98++;
					}
				}
			}
			global::Sekai.ApiData.MasterGachaBonusRewardItemGroup[] gachaBonusRewardItemGroups = masterDataAll.gachaBonusRewardItemGroups;
			if (gachaBonusRewardItemGroups != null)
			{
				int num99 = gachaBonusRewardItemGroups.Length;
				if (num99 >= 1)
				{
					int num100 = 0;
					long num101 = 0L;
					while (true)
					{
						if ((uint)num100 >= (uint)num99)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						global::Sekai.ApiData.MasterGachaBonusRewardItemGroup masterGachaBonusRewardItemGroup = gachaBonusRewardItemGroups[(nint)num101];
						
						num99 = gachaBonusRewardItemGroups.Length;
						if (num100 + 1 >= num99)
						{
							break;
						}
						num100++;
						num101++;
					}
				}
			}
			MasterGachaFreebieGroup[] gachaFreebieGroups = masterDataAll.gachaFreebieGroups;
			if (gachaFreebieGroups != null)
			{
				int num102 = gachaFreebieGroups.Length;
				if (num102 >= 1)
				{
					int num103 = 0;
					long num104 = 0L;
					while (true)
					{
						if ((uint)num103 >= (uint)num102)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterGachaFreebieGroup masterGachaFreebieGroup = gachaFreebieGroups[(nint)num104];
						
						num102 = gachaFreebieGroups.Length;
						if (num103 + 1 >= num102)
						{
							break;
						}
						num103++;
						num104++;
					}
				}
			}
			MasterGachaCharacterBonus[] gachaCharacterBonuses = masterDataAll.gachaCharacterBonuses;
			if (gachaCharacterBonuses != null)
			{
				int num105 = gachaCharacterBonuses.Length;
				if (num105 >= 1)
				{
					int num106 = 0;
					long num107 = 0L;
					while (true)
					{
						if ((uint)num106 >= (uint)num105)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterGachaCharacterBonus masterGachaCharacterBonus = gachaCharacterBonuses[(nint)num107];
						
						num105 = gachaCharacterBonuses.Length;
						if (num106 + 1 >= num105)
						{
							break;
						}
						num106++;
						num107++;
					}
				}
			}
			global::Sekai.ApiData.MasterRateChoiceGachaWish[] rateChoiceGachaWishes = masterDataAll.rateChoiceGachaWishes;
			if (rateChoiceGachaWishes != null)
			{
				int num108 = rateChoiceGachaWishes.Length;
				if (num108 >= 1)
				{
					int num109 = 0;
					long num110 = 0L;
					while (true)
					{
						if ((uint)num109 >= (uint)num108)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						global::Sekai.ApiData.MasterRateChoiceGachaWish masterRateChoiceGachaWish = rateChoiceGachaWishes[(nint)num110];
						
						num108 = rateChoiceGachaWishes.Length;
						if (num109 + 1 >= num108)
						{
							break;
						}
						num109++;
						num110++;
					}
				}
			}
			
			customProfileGachaTabs = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileGachaTabParent>();
			MasterCustomProfileGachaTabParent[] array32 = masterDataAll.customProfileGachaTabs;
			if (array32 != null && array32.Length >= 1)
			{
				long num111 = 0L;
				int num112 = 0;
				while (true)
				{
					MasterCustomProfileGachaTabParent masterCustomProfileGachaTabParent = array32[(nint)num111];
					customProfileGachaTabs.Add(masterCustomProfileGachaTabParent.id, masterCustomProfileGachaTabParent);
					if (num112 + 1 >= array32.Length)
					{
						break;
					}
					num111++;
					num112++;
				}
			}
			practiceTickets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket>();
			MasterPracticeTicket[] array33 = masterDataAll.practiceTickets;
			if (array33 != null && array33.Length >= 1)
			{
				long num113 = 0L;
				int num114 = 0;
				while (true)
				{
					MasterPracticeTicket masterPracticeTicket = array33[(nint)num113];
					practiceTickets.Add(masterPracticeTicket.id, masterPracticeTicket);
					if (num114 + 1 >= array33.Length)
					{
						break;
					}
					num113++;
					num114++;
				}
			}
			skillPracticeTickets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket>();
			MasterSkillPracticeTicket[] array34 = masterDataAll.skillPracticeTickets;
			if (array34 != null && array34.Length >= 1)
			{
				long num115 = 0L;
				int num116 = 0;
				while (true)
				{
					MasterSkillPracticeTicket masterSkillPracticeTicket = array34[(nint)num115];
					skillPracticeTickets.Add(masterSkillPracticeTicket.id, masterSkillPracticeTicket);
					if (num116 + 1 >= array34.Length)
					{
						break;
					}
					num115++;
					num116++;
				}
			}
			levels = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>();
			MasterLevel[] array35 = masterDataAll.levels;
			if (array35 != null && array35.Length >= 1)
			{
				long num117 = 0L;
				int num118 = 0;
				while (true)
				{
					MasterLevel masterLevel = array35[(nint)num117];
					if (!levels.ContainsKey(masterLevel.levelType))
					{
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel> value = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>();
						levels.Add(masterLevel.levelType, value);
					}
					if (!levels[masterLevel.levelType].ContainsKey(masterLevel.level))
					{
						levels[masterLevel.levelType].Add(masterLevel.level, masterLevel);
					}
					if (num118 + 1 >= array35.Length)
					{
						break;
					}
					num117++;
					num118++;
				}
			}
			unitStoryEpisodeGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup>();
			MasterUnitStoryEpisodeGroup[] array36 = masterDataAll.unitStoryEpisodeGroups;
			if (array36 != null && array36.Length >= 1)
			{
				long num119 = 0L;
				int num120 = 0;
				while (true)
				{
					MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = array36[(nint)num119];
					unitStoryEpisodeGroups.Add(masterUnitStoryEpisodeGroup.id, masterUnitStoryEpisodeGroup);
					if (num120 + 1 >= array36.Length)
					{
						break;
					}
					num119++;
					num120++;
				}
			}
			unitStories = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>();
			MasterUnitStory[] array37 = masterDataAll.unitStories;
			if (array37 != null && array37.Length >= 1)
			{
				long num121 = 0L;
				int num122 = 0;
				while (true)
				{
					MasterUnitStory masterUnitStory = array37[(nint)num121];
					int unitStoryEpisodeGroupId = masterUnitStory.GetUnitStoryEpisodeGroupId();
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup> dictionary4 = unitStoryEpisodeGroups;
					unitStories.Add(dictionary4.Values.First((MasterUnitStoryEpisodeGroup group) => group.id == unitStoryEpisodeGroupId).unit, masterUnitStory);
					if (num122 + 1 >= array37.Length)
					{
						break;
					}
					num121++;
					num122++;
				}
			}
			specialStories = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>();
			MasterSpecialStory[] array38 = masterDataAll.specialStories;
			if (array38 != null && array38.Length >= 1)
			{
				long num123 = 0L;
				int num124 = 0;
				while (true)
				{
					MasterSpecialStory masterSpecialStory = array38[(nint)num123];
					specialStories.Add(masterSpecialStory.id, masterSpecialStory);
					if (num124 + 1 >= array38.Length)
					{
						break;
					}
					num123++;
					num124++;
				}
			}
			configs = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig>();
			MasterConfig[] array39 = masterDataAll.configs;
			if (array39 != null && array39.Length >= 1)
			{
				long num125 = 0L;
				int num126 = 0;
				while (true)
				{
					MasterConfig masterConfig = array39[(nint)num125];
					configs.Add(masterConfig.configKey, masterConfig);
					if (num126 + 1 >= array39.Length)
					{
						break;
					}
					num125++;
					num126++;
				}
			}
			costume3ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D>();
			MasterCostume3D[] array40 = masterDataAll.costume3ds;
			if (array40 != null && array40.Length >= 1)
			{
				long num127 = 0L;
				int num128 = 0;
				while (true)
				{
					MasterCostume3D masterCostume3D = array40[(nint)num127];
					costume3ds.Add(masterCostume3D.id, masterCostume3D);
					if (num128 + 1 >= array40.Length)
					{
						break;
					}
					num127++;
					num128++;
				}
			}
			defaultAccessoryCostume3dModels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel>();
			defaultAccessoryCostume3dModelsByIdAndUnitType = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>();
			costume3dModels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]>();
			if (masterDataAll.costume3dModels != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>> dictionary5 = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>>();
				MasterCostume3DModel[] array41 = masterDataAll.costume3dModels;
				if (array41.Length >= 1)
				{
					int num129 = 0;
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair3 = default;
					long num130 = 0L;
					while (true)
					{
						MasterCostume3DModel masterCostume3DModel = array41[(nint)num130];
						if (!dictionary5.ContainsKey(masterCostume3DModel.costume3dId))
						{
							dictionary5.Add(masterCostume3DModel.costume3dId, new global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>());
						}
						dictionary5[masterCostume3DModel.costume3dId].Add(masterCostume3DModel);
						int characterId = costume3ds[masterCostume3DModel.costume3dId].characterId;
						if (string.IsNullOrEmpty(masterCostume3DModel.assetbundleName) && !defaultAccessoryCostume3dModels.ContainsKey(characterId))
						{
							defaultAccessoryCostume3dModels.Add(characterId, masterCostume3DModel);
						}
						keyValuePair3 = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(characterId, masterCostume3DModel.Unit);
						if (string.IsNullOrEmpty(masterCostume3DModel.assetbundleName) && !defaultAccessoryCostume3dModelsByIdAndUnitType.ContainsKey(keyValuePair3))
						{
							defaultAccessoryCostume3dModelsByIdAndUnitType.Add(keyValuePair3, masterCostume3DModel);
						}
						if (num129 + 1 >= array41.Length)
						{
							break;
						}
						num130 = (uint)(num129 + 1);
						num129++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>> item4 in dictionary5)
				{
					costume3dModels.Add(value: item4.Value.ToArray(), key: item4.Key);
				}
			}
			costume3dModelNotAvailablePatterns = masterDataAll.costume3dModelNotAvailablePatterns;
			SnippetMasterCostume3dModelDefaultHairCacheData snippetMasterCostume3dModelDefaultHairCacheData = new SnippetMasterCostume3dModelDefaultHairCacheData(masterDataAll.costume3dModelDefaultHairs.Length);
			global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] costume3dModelDefaultHairs = masterDataAll.costume3dModelDefaultHairs;
			if (costume3dModelDefaultHairs != null)
			{
				global::System.Array.Copy(costume3dModelDefaultHairs, snippetMasterCostume3dModelDefaultHairCacheData.costume3dModelDefaultHairs, costume3dModelDefaultHairs.Length);
			}
			SnippetMasterCacheUtility.SaveToStorage(snippetMasterCostume3dModelDefaultHairCacheData, snippetCachePath);
			cardCostume3ds = masterDataAll.cardCostume3ds;
			costume2ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]>();
			if (masterDataAll.costume2ds != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCostume2d>> dictionary6 = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCostume2d>>();
				global::Sekai.ApiData.MasterCostume2d[] array42 = masterDataAll.costume2ds;
				if (array42.Length >= 1)
				{
					long num131 = 0L;
					int num132 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterCostume2d masterCostume2d = array42[(nint)num131];
						if (!dictionary6.ContainsKey(masterCostume2d.character2dId))
						{
							dictionary6.Add(masterCostume2d.character2dId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCostume2d>());
						}
						dictionary6[masterCostume2d.character2dId].Add(masterCostume2d);
						if (num132 + 1 >= array42.Length)
						{
							break;
						}
						num131 = (uint)(num132 + 1);
						num132++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCostume2d>> item5 in dictionary6)
				{
					costume2ds.Add(value: item5.Value.ToArray(), key: item5.Key);
				}
			}
			customProfileCollectionResourceUnits = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit>();
			global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit[] array43 = masterDataAll.customProfileCollectionResourceUnits;
			if (array43 != null && array43.Length >= 1)
			{
				long num133 = 0L;
				int num134 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit masterCustomProfileCollectionResourceUnit = array43[(nint)num133];
					customProfileCollectionResourceUnits.Add(masterCustomProfileCollectionResourceUnit.id, masterCustomProfileCollectionResourceUnit);
					if (num134 + 1 >= array43.Length)
					{
						break;
					}
					num133++;
					num134++;
				}
			}
			liveStages = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage>();
			MasterLiveStage[] array44 = masterDataAll.liveStages;
			if (array44 != null && array44.Length >= 1)
			{
				long num135 = 0L;
				int num136 = 0;
				while (true)
				{
					MasterLiveStage masterLiveStage = array44[(nint)num135];
					liveStages.Add(masterLiveStage.id, masterLiveStage);
					if (num136 + 1 >= array44.Length)
					{
						break;
					}
					num135++;
					num136++;
				}
			}
			topics = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>();
			MasterTopic[] array45 = masterDataAll.topics;
			if (array45 != null && array45.Length >= 1)
			{
				long num137 = 0L;
				int num138 = 0;
				while (true)
				{
					MasterTopic masterTopic = array45[(nint)num137];
					topics.Add(masterTopic.id, masterTopic);
					if (num138 + 1 >= array45.Length)
					{
						break;
					}
					num137++;
					num138++;
				}
			}
			ruleSlides = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide>();
			MasterRuleSlide[] array46 = masterDataAll.ruleSlides;
			if (array46 != null && array46.Length >= 1)
			{
				long num139 = 0L;
				int num140 = 0;
				while (true)
				{
					MasterRuleSlide masterRuleSlide = array46[(nint)num139];
					ruleSlides.Add(masterRuleSlide.id, masterRuleSlide);
					if (num140 + 1 >= array46.Length)
					{
						break;
					}
					num139++;
					num140++;
				}
			}
			multiLiveLobbies = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMultiLiveLobby>();
			MasterMultiLiveLobby[] array47 = masterDataAll.multiLiveLobbies;
			if (array47 != null && array47.Length >= 1)
			{
				long num141 = 0L;
				int num142 = 0;
				while (true)
				{
					MasterMultiLiveLobby masterMultiLiveLobby = array47[(nint)num141];
					multiLiveLobbies.Add(masterMultiLiveLobby.id, masterMultiLiveLobby);
					if (num142 + 1 >= array47.Length)
					{
						break;
					}
					num141++;
					num142++;
				}
			}
			MasterMasterLesson[] array48 = masterDataAll.masterLessons;
			if (array48 != null)
			{
				masterLessons = array48;
				masterLessonTableByRarity = new global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>();
				MasterMasterLesson[] array49 = masterLessons;
				int num143 = 4;
				long num144 = 4L;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>> dictionary7;
				while (true)
				{
					int num145 = array49.Length;
					dictionary7 = masterLessonTableByRarity;
					if (num143 + -4 >= num145)
					{
						break;
					}
					if ((uint)(num143 + -4) >= (uint)num145)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!dictionary7.ContainsKey(array49[(nint)(num144 + -4L)].CardRarityType))
					{
						MasterMasterLesson[] array50 = masterLessons;
						if ((uint)(num143 + -4) >= (uint)array50.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						MasterMasterLesson masterMasterLesson = array50[(nint)(num144 + -4L)];
						masterLessonTableByRarity.Add(masterMasterLesson.CardRarityType, new global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>());
					}
					MasterMasterLesson[] array51 = masterLessons;
					if ((uint)(num143 + -4) >= (uint)array51.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterMasterLesson masterMasterLesson2 = array51[(nint)(num144 + -4L)];
					global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson> list7 = masterLessonTableByRarity[masterMasterLesson2.CardRarityType];
					MasterMasterLesson[] array52 = masterLessons;
					if ((uint)(num143 + -4) >= (uint)array52.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list7 == null)
					{
						throw new global::System.NullReferenceException();
					}
					list7.Add(array52[(nint)(num144 + -4L)]);
					array49 = masterLessons;
					num143++;
					num144++;
				}
				foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>> item6 in dictionary7)
				{
					global::System.Comparison<global::Sekai.MasterMasterLesson> comparison = (MasterMasterLesson a, MasterMasterLesson b) => a.masterRank - b.masterRank;
					item6.Value.Sort(comparison);
				}
			}
			masterLessonRewards = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>();
			MasterMasterLessonReward[] array53 = masterDataAll.masterLessonRewards;
			if (array53.Length >= 1)
			{
				long num146 = 0L;
				int num147 = 0;
				while (true)
				{
					MasterMasterLessonReward masterMasterLessonReward = array53[(nint)num146];
					if (!masterLessonRewards.ContainsKey(masterMasterLessonReward.cardId))
					{
						masterLessonRewards.Add(masterMasterLessonReward.cardId, new global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>());
					}
					masterLessonRewards[masterMasterLessonReward.cardId].Add(masterMasterLessonReward);
					if (num147 + 1 >= array53.Length)
					{
						break;
					}
					num146 = (uint)(num147 + 1);
					num147++;
				}
			}
			cardSkillCosts = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost>();
			MasterCardSkillCost[] array54 = masterDataAll.cardSkillCosts;
			if (array54 != null && array54.Length >= 1)
			{
				long num148 = 0L;
				int num149 = 0;
				while (true)
				{
					MasterCardSkillCost masterCardSkillCost = array54[(nint)num148];
					cardSkillCosts.Add(masterCardSkillCost.id, masterCardSkillCost);
					if (num149 + 1 >= array54.Length)
					{
						break;
					}
					num148++;
					num149++;
				}
			}
			MasterCardExchangeResource[] array55 = masterDataAll.cardExchangeResources;
			if (array55 != null)
			{
				cardExchangeResources = array55;
			}
			materialExchanges = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange>();
			global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> list8 = masterDataAll.materialExchangeSummaries;
			if (list8 != null)
			{
				foreach (MasterMaterialExchangeSummary item7 in list8)
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchange> list9 = item7.MaterialExchanges;
					if (list9 == null)
					{
						continue;
					}
					foreach (global::Sekai.ApiData.MasterMaterialExchange item8 in list9)
					{
						materialExchanges.Add(item8.id, item8);
					}
				}
			}
			jewelBehaviors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior>();
			MasterJewelBehavior[] array56 = masterDataAll.jewelBehaviors;
			if (array56 != null && array56.Length >= 1)
			{
				long num150 = 0L;
				int num151 = 0;
				while (true)
				{
					MasterJewelBehavior masterJewelBehavior = array56[(nint)num150];
					jewelBehaviors.Add(masterJewelBehavior.id, masterJewelBehavior);
					if (num151 + 1 >= array56.Length)
					{
						break;
					}
					num150++;
					num151++;
				}
			}
			boostItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostItem>();
			MasterBoostItem[] array57 = masterDataAll.boostItems;
			if (array57 != null && array57.Length >= 1)
			{
				long num152 = 0L;
				int num153 = 0;
				while (true)
				{
					MasterBoostItem masterBoostItem = array57[(nint)num152];
					boostItems.Add(masterBoostItem.id, masterBoostItem);
					if (num153 + 1 >= array57.Length)
					{
						break;
					}
					num152++;
					num153++;
				}
			}
			googleAchievements = masterDataAll.googleAchievements;
			stamps = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp>();
			MasterStamp[] array58 = masterDataAll.stamps;
			if (array58 != null && array58.Length >= 1)
			{
				long num154 = 0L;
				int num155 = 0;
				while (true)
				{
					MasterStamp masterStamp = array58[(nint)num154];
					stamps.Add(masterStamp.id, masterStamp);
					if (num155 + 1 >= array58.Length)
					{
						break;
					}
					num154++;
					num155++;
				}
			}
			characterRanks = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank>();
			characterRankTableByCharacterId = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>();
			MasterCharacterRank[] array59 = masterDataAll.characterRanks;
			if (array59 != null && array59.Length >= 1)
			{
				long num156 = 0L;
				int num157 = 0;
				while (true)
				{
					MasterCharacterRank masterCharacterRank = array59[(nint)num156];
					characterRanks.Add(masterCharacterRank.id, masterCharacterRank);
					if (!characterRankTableByCharacterId.ContainsKey(masterCharacterRank.characterId))
					{
						characterRankTableByCharacterId.Add(masterCharacterRank.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>());
					}
					characterRankTableByCharacterId[masterCharacterRank.characterId].Add(masterCharacterRank);
					if (num157 + 1 >= array59.Length)
					{
						break;
					}
					num156++;
					num157++;
				}
			}
			
			
			
			musicVocals = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal>();
			MasterMusicVocal[] array61 = masterDataAll.musicVocals;
			if (array61 != null && array61.Length >= 1)
			{
				long num160 = 0L;
				int num161 = 0;
				while (true)
				{
					MasterMusicVocal masterMusicVocal2 = array61[(nint)num160];
					musicVocals.Add(masterMusicVocal2.id, masterMusicVocal2);
					if (num161 + 1 >= array61.Length)
					{
						break;
					}
					num160++;
					num161++;
				}
			}
			musicAchievements = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement>();
			MasterMusicAchievement[] array62 = masterDataAll.musicAchievements;
			if (array62 != null && array62.Length >= 1)
			{
				long num162 = 0L;
				int num163 = 0;
				while (true)
				{
					MasterMusicAchievement masterMusicAchievement = array62[(nint)num162];
					musicAchievements.Add(masterMusicAchievement.id, masterMusicAchievement);
					if (num163 + 1 >= array62.Length)
					{
						break;
					}
					num162++;
					num163++;
				}
			}
			musicDanceMembers = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers>();
			MasterMusicDanceMembers[] array63 = masterDataAll.musicDanceMembers;
			if (array63 != null && array63.Length >= 1)
			{
				long num164 = 0L;
				int num165 = 0;
				while (true)
				{
					MasterMusicDanceMembers masterMusicDanceMembers = array63[(nint)num164];
					musicDanceMembers.Add(masterMusicDanceMembers.id, masterMusicDanceMembers);
					if (num165 + 1 >= array63.Length)
					{
						break;
					}
					num164++;
					num165++;
				}
			}
			MasterSystemLive2D[] array64 = masterDataAll.systemLive2ds;
			if (array64 != null)
			{
				systemLive2ds = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>(array64.Length);
				MasterSystemLive2D[] array65 = masterDataAll.systemLive2ds;
				if (array65.Length >= 1)
				{
					int num166 = 0;
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair4 = default;
					long num167 = 0L;
					while (true)
					{
						MasterSystemLive2D masterSystemLive2D = array65[(nint)num167];
						keyValuePair4 = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(masterSystemLive2D.characterId, masterSystemLive2D.UnitType);
						if (systemLive2ds.ContainsKey(keyValuePair4))
						{
							systemLive2ds[keyValuePair4].Add(masterSystemLive2D);
						}
						else
						{
							global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D> list10 = new global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>();
							list10.Add(masterSystemLive2D);
							systemLive2ds.Add(keyValuePair4, list10);
						}
						if (num166 + 1 >= array65.Length)
						{
							break;
						}
						num167 = (uint)(num166 + 1);
						num166++;
					}
				}
			}
			bondLive2ds = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>();
			MasterBondLive2d[] array66 = masterDataAll.bondLive2ds;
			if (array66 != null && array66.Length >= 1)
			{
				int num168 = 0;
				global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair5 = default;
				long num169 = 0L;
				while (true)
				{
					MasterBondLive2d masterBondLive2d = array66[(nint)num169];
					keyValuePair5 = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(masterBondLive2d.characterId, masterBondLive2d.UnitType);
					if (bondLive2ds.ContainsKey(keyValuePair5))
					{
						bondLive2ds[keyValuePair5].Add(masterBondLive2d);
					}
					else
					{
						global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d> list11 = new global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>();
						list11.Add(masterBondLive2d);
						bondLive2ds.Add(keyValuePair5, list11);
					}
					if (num168 + 1 >= array66.Length)
					{
						break;
					}
					num169++;
					num168++;
				}
			}
			bondRankUpLive2ds = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>();
			MasterBondRankUpLive2d[] array67 = masterDataAll.bondRankUpLive2ds;
			if (array67 != null && array67.Length >= 1)
			{
				int num170 = 0;
				global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair6 = default;
				long num171 = 0L;
				while (true)
				{
					MasterBondRankUpLive2d masterBondRankUpLive2d = array67[(nint)num171];
					keyValuePair6 = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(masterBondRankUpLive2d.characterId, masterBondRankUpLive2d.UnitType);
					if (bondRankUpLive2ds.ContainsKey(keyValuePair6))
					{
						bondRankUpLive2ds[keyValuePair6].Add(masterBondRankUpLive2d);
					}
					else
					{
						global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d> list12 = new global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>();
						list12.Add(masterBondRankUpLive2d);
						bondRankUpLive2ds.Add(keyValuePair6, list12);
					}
					if (num170 + 1 >= array67.Length)
					{
						break;
					}
					num171++;
					num170++;
				}
			}
			normalMissions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission>();
			MasterNormalMission[] array68 = masterDataAll.normalMissions;
			if (array68 != null && array68.Length >= 1)
			{
				long num172 = 0L;
				int num173 = 0;
				while (true)
				{
					MasterNormalMission masterNormalMission = array68[(nint)num172];
					normalMissions.Add(masterNormalMission.id, masterNormalMission);
					if (num173 + 1 >= array68.Length)
					{
						break;
					}
					num172++;
					num173++;
				}
			}
			beginnerMissions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission>();
			MasterBeginnerMission[] array69 = masterDataAll.beginnerMissions;
			if (array69 != null && array69.Length >= 1)
			{
				long num174 = 0L;
				int num175 = 0;
				while (true)
				{
					MasterBeginnerMission masterBeginnerMission = array69[(nint)num174];
					beginnerMissions.Add(masterBeginnerMission.id, masterBeginnerMission);
					if (num175 + 1 >= array69.Length)
					{
						break;
					}
					num174++;
					num175++;
				}
			}
			beginnerMissionV2s = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMissionV2>();
			MasterBeginnerMissionV2[] array70 = masterDataAll.beginnerMissionV2s;
			if (array70 != null && array70.Length >= 1)
			{
				long num176 = 0L;
				int num177 = 0;
				while (true)
				{
					MasterBeginnerMissionV2 masterBeginnerMissionV = array70[(nint)num176];
					beginnerMissionV2s.Add(masterBeginnerMissionV.id, masterBeginnerMissionV);
					if (num177 + 1 >= array70.Length)
					{
						break;
					}
					num176++;
					num177++;
				}
			}
			honorMissions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorMission>();
			MasterHonorMission[] array71 = masterDataAll.honorMissions;
			if (array71 != null && array71.Length >= 1)
			{
				long num178 = 0L;
				int num179 = 0;
				while (true)
				{
					MasterHonorMission masterHonorMission = array71[(nint)num178];
					honorMissions.Add(masterHonorMission.id, masterHonorMission);
					if (num179 + 1 >= array71.Length)
					{
						break;
					}
					num178++;
					num179++;
				}
			}
			
			MasterHonorMissionTypeOrder[] array72 = masterDataAll.honorMissionTypeOrders;
			if (array72 != null && array72.Length >= 1)
			{
				long num180 = 0L;
				int num181 = 0;
				while (true)
				{
					MasterHonorMissionTypeOrder masterHonorMissionTypeOrder = array72[(nint)num180];
					
					if (num181 + 1 >= array72.Length)
					{
						break;
					}
					num180++;
					num181++;
				}
			}
			eventMissions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMission>();
			MasterEventMission[] array73 = masterDataAll.eventMissions;
			if (array73 != null && array73.Length >= 1)
			{
				long num182 = 0L;
				int num183 = 0;
				while (true)
				{
					MasterEventMission masterEventMission = array73[(nint)num182];
					eventMissions.Add(masterEventMission.id, masterEventMission);
					if (num183 + 1 >= array73.Length)
					{
						break;
					}
					num182++;
					num183++;
				}
			}
			EventMissionSelectableRewards = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMissionSelectableReward>();
			MasterEventMissionSelectableReward[] eventMissionSelectableRewards = masterDataAll.EventMissionSelectableRewards;
			if (eventMissionSelectableRewards != null && eventMissionSelectableRewards.Length >= 1)
			{
				long num184 = 0L;
				int num185 = 0;
				while (true)
				{
					MasterEventMissionSelectableReward masterEventMissionSelectableReward = eventMissionSelectableRewards[(nint)num184];
					EventMissionSelectableRewards.Add(masterEventMissionSelectableReward.Id, masterEventMissionSelectableReward);
					if (num185 + 1 >= eventMissionSelectableRewards.Length)
					{
						break;
					}
					num184++;
					num185++;
				}
			}
			liveMissions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMission>();
			MasterLiveMission[] array74 = masterDataAll.liveMissions;
			if (array74 != null && array74.Length >= 1)
			{
				long num186 = 0L;
				int num187 = 0;
				while (true)
				{
					MasterLiveMission masterLiveMission = array74[(nint)num186];
					liveMissions.Add(masterLiveMission.id, masterLiveMission);
					if (num187 + 1 >= array74.Length)
					{
						break;
					}
					num186++;
					num187++;
				}
			}
			liveMissionPeriods = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPeriod>();
			MasterLiveMissionPeriod[] array75 = masterDataAll.liveMissionPeriods;
			if (array75 != null && array75.Length >= 1)
			{
				long num188 = 0L;
				int num189 = 0;
				while (true)
				{
					MasterLiveMissionPeriod masterLiveMissionPeriod = array75[(nint)num188];
					liveMissionPeriods.Add(masterLiveMissionPeriod.id, masterLiveMissionPeriod);
					if (num189 + 1 >= array75.Length)
					{
						break;
					}
					num188++;
					num189++;
				}
			}
			liveMissionPeriods = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPeriod>();
			MasterLiveMissionPeriod[] array76 = masterDataAll.liveMissionPeriods;
			if (array76 != null && array76.Length >= 1)
			{
				long num190 = 0L;
				int num191 = 0;
				while (true)
				{
					MasterLiveMissionPeriod masterLiveMissionPeriod2 = array76[(nint)num190];
					liveMissionPeriods.Add(masterLiveMissionPeriod2.id, masterLiveMissionPeriod2);
					if (num191 + 1 >= array76.Length)
					{
						break;
					}
					num190++;
					num191++;
				}
			}
			if (masterDataAll.resourceBoxes != null)
			{
				SnippetMasterResourceBoxCacheData snippetMasterResourceBoxCacheData = new SnippetMasterResourceBoxCacheData();
				MasterResourceBox[] resourceBoxes = masterDataAll.resourceBoxes;
				int num192 = resourceBoxes.Length;
				if (num192 >= 1)
				{
					int num193 = 0;
					long num194 = 0L;
					while (true)
					{
						if ((uint)num193 >= (uint)num192)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (snippetMasterResourceBoxCacheData == null)
						{
							throw new global::System.NullReferenceException();
						}
						MasterResourceBox masterResourceBox = resourceBoxes[(nint)num194];
						if (snippetMasterResourceBoxCacheData.resourceBoxes.ContainsKey(masterResourceBox.resourceBoxPurpose))
						{
							snippetMasterResourceBoxCacheData.resourceBoxes[masterResourceBox.resourceBoxPurpose][masterResourceBox.id] = masterResourceBox;
						}
						else
						{
							global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox> dictionary8 = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>();
							dictionary8.Add(masterResourceBox.id, masterResourceBox);
							snippetMasterResourceBoxCacheData.resourceBoxes[masterResourceBox.resourceBoxPurpose] = dictionary8;
						}
						num192 = resourceBoxes.Length;
						if (num193 + 1 >= num192)
						{
							break;
						}
						num194 = (uint)(num193 + 1);
						num193++;
					}
				}
				SnippetMasterCacheUtility.SaveToStorage(snippetMasterResourceBoxCacheData, snippetCachePath);
			}
			areaPlaylists = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist>();
			MasterAreaPlaylist[] array77 = masterDataAll.areaPlaylists;
			if (array77 != null && array77.Length >= 1)
			{
				long num195 = 0L;
				int num196 = 0;
				while (true)
				{
					MasterAreaPlaylist masterAreaPlaylist = array77[(nint)num195];
					areaPlaylists.Add(masterAreaPlaylist.id, masterAreaPlaylist);
					if (num196 + 1 >= array77.Length)
					{
						break;
					}
					num195++;
					num196++;
				}
			}
			penlights = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight>();
			MasterPenlight[] array78 = masterDataAll.penlights;
			if (array78 != null && array78.Length >= 1)
			{
				long num197 = 0L;
				int num198 = 0;
				while (true)
				{
					MasterPenlight masterPenlight = array78[(nint)num197];
					penlights.Add(masterPenlight.id, masterPenlight);
					if (num198 + 1 >= array78.Length)
					{
						break;
					}
					num197++;
					num198++;
				}
			}
			penlightColors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor>();
			MasterPenlightColor[] array79 = masterDataAll.penlightColors;
			if (array79 != null && array79.Length >= 1)
			{
				long num199 = 0L;
				int num200 = 0;
				while (true)
				{
					MasterPenlightColor masterPenlightColor = array79[(nint)num199];
					penlightColors.Add(masterPenlightColor.id, masterPenlightColor);
					if (num200 + 1 >= array79.Length)
					{
						break;
					}
					num199++;
					num200++;
				}
			}
			if (masterDataAll.areaPlaylists != null)
			{
				tips = masterDataAll.tips;
			}
			gachaCeilItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilItem>();
			MasterGachaCeilItem[] array80 = masterDataAll.gachaCeilItems;
			if (array80.Length >= 1)
			{
				long num201 = 0L;
				int num202 = 0;
				while (true)
				{
					MasterGachaCeilItem masterGachaCeilItem = array80[(nint)num201];
					gachaCeilItems.Add(masterGachaCeilItem.id, masterGachaCeilItem);
					if (num202 + 1 >= array80.Length)
					{
						break;
					}
					num201 = (uint)(num202 + 1);
					num202++;
				}
			}
			gachaCeilExchangeSummaries = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary>();
			MasterGachaCeilExchangeSummary[] array81 = masterDataAll.gachaCeilExchangeSummaries;
			if (array81.Length >= 1)
			{
				long num203 = 0L;
				int num204 = 0;
				while (true)
				{
					MasterGachaCeilExchangeSummary masterGachaCeilExchangeSummary = array81[(nint)num203];
					gachaCeilExchangeSummaries.Add(masterGachaCeilExchangeSummary.id, masterGachaCeilExchangeSummary);
					if (num204 + 1 >= array81.Length)
					{
						break;
					}
					num203 = (uint)(num204 + 1);
					num204++;
				}
			}
			playerRankRewards = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward>();
			MasterPlayerRankReward[] array82 = masterDataAll.playerRankRewards;
			if (array82 != null && array82.Length >= 1)
			{
				long num205 = 0L;
				int num206 = 0;
				while (true)
				{
					MasterPlayerRankReward masterPlayerRankReward = array82[(nint)num205];
					playerRankRewards.Add(masterPlayerRankReward.id, masterPlayerRankReward);
					if (num206 + 1 >= array82.Length)
					{
						break;
					}
					num205++;
					num206++;
				}
			}
			characterProfiles = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile>();
			MasterCharacterProfile[] array83 = masterDataAll.characterProfiles;
			if (array83 != null && array83.Length >= 1)
			{
				long num207 = 0L;
				int num208 = 0;
				while (true)
				{
					MasterCharacterProfile masterCharacterProfile = array83[(nint)num207];
					characterProfiles.Add(masterCharacterProfile.characterId, masterCharacterProfile);
					if (num208 + 1 >= array83.Length)
					{
						break;
					}
					num207++;
					num208++;
				}
			}
			honors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor>();
			MasterHonor[] array84 = masterDataAll.honors;
			if (array84 != null && array84.Length >= 1)
			{
				long num209 = 0L;
				int num210 = 0;
				while (true)
				{
					MasterHonor masterHonor = array84[(nint)num209];
					honors.Add(masterHonor.id, masterHonor);
					if (num210 + 1 >= array84.Length)
					{
						break;
					}
					num209++;
					num210++;
				}
			}
			honorGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup>();
			MasterHonorGroup[] array85 = masterDataAll.honorGroups;
			if (array85 != null && array85.Length >= 1)
			{
				long num211 = 0L;
				int num212 = 0;
				while (true)
				{
					MasterHonorGroup masterHonorGroup = array85[(nint)num211];
					honorGroups.Add(masterHonorGroup.id, masterHonorGroup);
					if (num212 + 1 >= array85.Length)
					{
						break;
					}
					num211++;
					num212++;
				}
			}
			challengeLives = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive>();
			MasterChallengeLive[] array86 = masterDataAll.challengeLives;
			if (array86 != null && array86.Length >= 1)
			{
				long num213 = 0L;
				int num214 = 0;
				while (true)
				{
					MasterChallengeLive masterChallengeLive = array86[(nint)num213];
					challengeLives.Add(masterChallengeLive.id, masterChallengeLive);
					if (num214 + 1 >= array86.Length)
					{
						break;
					}
					num213++;
					num214++;
				}
			}
			challengeLiveDecks = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>();
			if (masterDataAll.challengeLives != null)
			{
				MasterChallengeLiveDeck[] array87 = masterDataAll.challengeLiveDecks;
				if (array87.Length >= 1)
				{
					long num215 = 0L;
					int num216 = 0;
					while (true)
					{
						MasterChallengeLiveDeck masterChallengeLiveDeck = array87[(nint)num215];
						if (!challengeLiveDecks.ContainsKey(masterChallengeLiveDeck.characterId))
						{
							challengeLiveDecks.Add(masterChallengeLiveDeck.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>());
						}
						challengeLiveDecks[masterChallengeLiveDeck.characterId].Add(masterChallengeLiveDeck);
						if (num216 + 1 >= array87.Length)
						{
							break;
						}
						num215 = (uint)(num216 + 1);
						num216++;
					}
				}
			}
			challengeLiveStages = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>();
			MasterChallengeLiveStage[] array88 = masterDataAll.challengeLiveStages;
			if (array88 != null && array88.Length >= 1)
			{
				long num217 = 0L;
				int num218 = 0;
				while (true)
				{
					MasterChallengeLiveStage masterChallengeLiveStage = array88[(nint)num217];
					if (!challengeLiveStages.ContainsKey(masterChallengeLiveStage.characterId))
					{
						challengeLiveStages.Add(masterChallengeLiveStage.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>());
					}
					challengeLiveStages[masterChallengeLiveStage.characterId].Add(masterChallengeLiveStage);
					if (num218 + 1 >= array88.Length)
					{
						break;
					}
					num217++;
					num218++;
				}
			}
			challengeLiveStageExs = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>();
			MasterChallengeLiveStageEx[] array89 = masterDataAll.challengeLiveStageExs;
			if (array89 != null && array89.Length >= 1)
			{
				long num219 = 0L;
				int num220 = 0;
				while (true)
				{
					MasterChallengeLiveStageEx masterChallengeLiveStageEx = array89[(nint)num219];
					if (!challengeLiveStageExs.ContainsKey(masterChallengeLiveStageEx.characterId))
					{
						challengeLiveStageExs.Add(masterChallengeLiveStageEx.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>());
					}
					challengeLiveStageExs[masterChallengeLiveStageEx.characterId].Add(masterChallengeLiveStageEx);
					if (num220 + 1 >= array89.Length)
					{
						break;
					}
					num219++;
					num220++;
				}
			}
			challengeLiveHighScoreRewards = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>();
			MasterChallengeLiveHighScoreReward[] array90 = masterDataAll.challengeLiveHighScoreRewards;
			if (array90 != null && array90.Length >= 1)
			{
				long num221 = 0L;
				int num222 = 0;
				while (true)
				{
					MasterChallengeLiveHighScoreReward masterChallengeLiveHighScoreReward = array90[(nint)num221];
					if (!challengeLiveHighScoreRewards.ContainsKey(masterChallengeLiveHighScoreReward.characterId))
					{
						challengeLiveHighScoreRewards.Add(masterChallengeLiveHighScoreReward.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>());
					}
					challengeLiveHighScoreRewards[masterChallengeLiveHighScoreReward.characterId].Add(masterChallengeLiveHighScoreReward);
					if (num222 + 1 >= array90.Length)
					{
						break;
					}
					num221++;
					num222++;
				}
			}
			challengeLiveCharacters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter>();
			MasterChallengeLiveCharacter[] array91 = masterDataAll.challengeLiveCharacters;
			if (array91 != null && array91.Length >= 1)
			{
				long num223 = 0L;
				int num224 = 0;
				while (true)
				{
					MasterChallengeLiveCharacter masterChallengeLiveCharacter = array91[(nint)num223];
					challengeLiveCharacters.Add(masterChallengeLiveCharacter.characterId, masterChallengeLiveCharacter);
					if (num224 + 1 >= array91.Length)
					{
						break;
					}
					num223++;
					num224++;
				}
			}
			challengeLivePlayDayRewardPeriods = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>();
			MasterChallengeLivePlayDayRewardPeriod[] array92 = masterDataAll.challengeLivePlayDayRewardPeriods;
			if (array92 != null && array92.Length >= 1)
			{
				long num225 = 0L;
				int num226 = 0;
				while (true)
				{
					MasterChallengeLivePlayDayRewardPeriod masterChallengeLivePlayDayRewardPeriod = array92[(nint)num225];
					challengeLivePlayDayRewardPeriods.Add(masterChallengeLivePlayDayRewardPeriod.id, masterChallengeLivePlayDayRewardPeriod);
					if (num226 + 1 >= array92.Length)
					{
						break;
					}
					num225++;
					num226++;
				}
			}
			
			MasterVirtualLive[] virtualLives = masterDataAll.virtualLives;
			if (virtualLives != null)
			{
				int num227 = virtualLives.Length;
				if (num227 >= 1)
				{
					int num228 = 0;
					long num229 = 0L;
					while (true)
					{
						if ((uint)num228 >= (uint)num227)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterVirtualLive masterVirtualLive = virtualLives[(nint)num229];
						
						MasterVirtualLiveSchedule[] virtualLiveSchedules = masterVirtualLive.virtualLiveSchedules;
						if (virtualLiveSchedules.Length >= 1)
						{
							long num230 = 0L;
							int num231 = 0;
							while (true)
							{
								MasterVirtualLiveSchedule masterVirtualLiveSchedule = virtualLiveSchedules[(nint)num230];
								
								if (num231 + 1 >= virtualLiveSchedules.Length)
								{
									break;
								}
								num230 = (uint)(num231 + 1);
								num231++;
							}
						}
						MasterVirtualLiveBeginnerSchedule[] virtualLiveBeginnerSchedules = masterVirtualLive.virtualLiveBeginnerSchedules;
						if (virtualLiveBeginnerSchedules.Length >= 1)
						{
							long num232 = 0L;
							int num233 = 0;
							while (true)
							{
								MasterVirtualLiveBeginnerSchedule masterVirtualLiveBeginnerSchedule = virtualLiveBeginnerSchedules[(nint)num232];
								
								if (num233 + 1 >= virtualLiveBeginnerSchedules.Length)
								{
									break;
								}
								num232 = (uint)(num233 + 1);
								num233++;
							}
						}
						num227 = virtualLives.Length;
						if (num228 + 1 >= num227)
						{
							break;
						}
						num229 = (uint)(num228 + 1);
						num228++;
					}
				}
			}
			
			virtualLiveCheerMessages = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage>();
			MasterVirtualLiveCheerMessage[] array93 = masterDataAll.virtualLiveCheerMessages;
			if (array93 != null && array93.Length >= 1)
			{
				long num234 = 0L;
				int num235 = 0;
				while (true)
				{
					MasterVirtualLiveCheerMessage masterVirtualLiveCheerMessage = array93[(nint)num234];
					virtualLiveCheerMessages.Add(masterVirtualLiveCheerMessage.id, masterVirtualLiveCheerMessage);
					if (num235 + 1 >= array93.Length)
					{
						break;
					}
					num234++;
					num235++;
				}
			}
			virtualLiveCheerMessageDisplayLimits = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>();
			MasterVirtualLiveCheerMessageDisplayLimit[] array94 = masterDataAll.virtualLiveCheerMessageDisplayLimits;
			if (array94 != null && array94.Length >= 1)
			{
				long num236 = 0L;
				int num237 = 0;
				while (true)
				{
					MasterVirtualLiveCheerMessageDisplayLimit masterVirtualLiveCheerMessageDisplayLimit = array94[(nint)num236];
					virtualLiveCheerMessageDisplayLimits.Add(masterVirtualLiveCheerMessageDisplayLimit.id, masterVirtualLiveCheerMessageDisplayLimit);
					if (num237 + 1 >= array94.Length)
					{
						break;
					}
					num236++;
					num237++;
				}
			}
			panelMissionCampaigns = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPanelMissionCampaign>();
			MasterPanelMissionCampaign[] array95 = masterDataAll.panelMissionCampaigns;
			if (array95 != null && array95.Length >= 1)
			{
				long num238 = 0L;
				int num239 = 0;
				while (true)
				{
					MasterPanelMissionCampaign masterPanelMissionCampaign = array95[(nint)num238];
					panelMissionCampaigns.Add(masterPanelMissionCampaign.id, masterPanelMissionCampaign);
					if (num239 + 1 >= array95.Length)
					{
						break;
					}
					num238++;
					num239++;
				}
			}
			avatarCostumes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume>();
			MasterAvatarCostume[] array96 = masterDataAll.avatarCostumes;
			if (array96 != null && array96.Length >= 1)
			{
				long num240 = 0L;
				int num241 = 0;
				while (true)
				{
					MasterAvatarCostume masterAvatarCostume = array96[(nint)num240];
					avatarCostumes[masterAvatarCostume.id] = masterAvatarCostume;
					if (num241 + 1 >= array96.Length)
					{
						break;
					}
					num240++;
					num241++;
				}
			}
			avatarAccessories = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory>();
			MasterAvatarAccessory[] array97 = masterDataAll.avatarAccessories;
			if (array97 != null && array97.Length >= 1)
			{
				long num242 = 0L;
				int num243 = 0;
				while (true)
				{
					MasterAvatarAccessory masterAvatarAccessory = array97[(nint)num242];
					avatarAccessories[masterAvatarAccessory.id] = masterAvatarAccessory;
					if (num243 + 1 >= array97.Length)
					{
						break;
					}
					num242++;
					num243++;
				}
			}
			avatarMotions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion>();
			MasterAvatarMotion[] array98 = masterDataAll.avatarMotions;
			if (array98 != null && array98.Length >= 1)
			{
				long num244 = 0L;
				int num245 = 0;
				while (true)
				{
					MasterAvatarMotion masterAvatarMotion = array98[(nint)num244];
					avatarMotions[masterAvatarMotion.id] = masterAvatarMotion;
					if (num245 + 1 >= array98.Length)
					{
						break;
					}
					num244++;
					num245++;
				}
			}
			avatarSkinColors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor>();
			MasterAvatarSkinColor[] array99 = masterDataAll.avatarSkinColors;
			if (array99 != null && array99.Length >= 1)
			{
				long num246 = 0L;
				int num247 = 0;
				while (true)
				{
					MasterAvatarSkinColor masterAvatarSkinColor = array99[(nint)num246];
					avatarSkinColors[masterAvatarSkinColor.id] = masterAvatarSkinColor;
					if (num247 + 1 >= array99.Length)
					{
						break;
					}
					num246++;
					num247++;
				}
			}
			avatarCoordinates = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate>();
			MasterAvatarCoordinate[] array100 = masterDataAll.avatarCoordinates;
			if (array100 != null && array100.Length >= 1)
			{
				long num248 = 0L;
				int num249 = 0;
				while (true)
				{
					MasterAvatarCoordinate masterAvatarCoordinate = array100[(nint)num248];
					avatarCoordinates[masterAvatarCoordinate.id] = masterAvatarCoordinate;
					if (num249 + 1 >= array100.Length)
					{
						break;
					}
					num248++;
					num249++;
				}
			}
			virtualShops = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>();
			MasterVirtualShop[] array101 = masterDataAll.virtualShops;
			if (array101 != null && array101.Length >= 1)
			{
				long num250 = 0L;
				int num251 = 0;
				while (true)
				{
					MasterVirtualShop masterVirtualShop = array101[(nint)num250];
					virtualShops[masterVirtualShop.id] = masterVirtualShop;
					if (num251 + 1 >= array101.Length)
					{
						break;
					}
					num250++;
					num251++;
				}
			}
			virtualShopItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShopItem>();
			MasterVirtualShop[] array102 = masterDataAll.virtualShops;
			if (array102 != null && array102.Length >= 1)
			{
				long num252 = 0L;
				int num253 = 0;
				while (true)
				{
					MasterVirtualShopItem[] array103 = array102[(nint)num252].virtualShopItems;
					if (array103.Length >= 1)
					{
						long num254 = 0L;
						int num255 = 0;
						while (true)
						{
							MasterVirtualShopItem masterVirtualShopItem = array103[(nint)num254];
							virtualShopItems[masterVirtualShopItem.id] = masterVirtualShopItem;
							if (num255 + 1 >= array103.Length)
							{
								break;
							}
							num254 = (uint)(num255 + 1);
							num255++;
						}
					}
					if (num253 + 1 >= array102.Length)
					{
						break;
					}
					num252 = (uint)(num253 + 1);
					num253++;
				}
			}
			virtualItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem>();
			MasterVirtualItem[] array104 = masterDataAll.virtualItems;
			if (array104 != null && array104.Length >= 1)
			{
				long num256 = 0L;
				int num257 = 0;
				while (true)
				{
					MasterVirtualItem masterVirtualItem = array104[(nint)num256];
					virtualItems[masterVirtualItem.id] = masterVirtualItem;
					if (num257 + 1 >= array104.Length)
					{
						break;
					}
					num256++;
					num257++;
				}
			}
			gameCharacterUnits = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>();
			gameCharacterUnitsCorrespondenceTableForGameCharacterId = new global::System.Collections.Generic.Dictionary<int, int>();
			gameCharacterUnitsCorrespondenceTableForUnitType = new global::System.Collections.Generic.Dictionary<int, string>();
			MasterGameCharacterUnit[] array105 = masterDataAll.gameCharacterUnits;
			if (array105 != null && array105.Length >= 1)
			{
				long num258 = 0L;
				int num259 = 0;
				while (true)
				{
					MasterGameCharacterUnit masterGameCharacterUnit = array105[(nint)num258];
					if (!gameCharacterUnits.ContainsKey(masterGameCharacterUnit.gameCharacterId))
					{
						gameCharacterUnits.Add(masterGameCharacterUnit.gameCharacterId, new global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>());
					}
					gameCharacterUnits[masterGameCharacterUnit.gameCharacterId][masterGameCharacterUnit.UnitType] = masterGameCharacterUnit;
					gameCharacterUnitsCorrespondenceTableForGameCharacterId[masterGameCharacterUnit.id] = masterGameCharacterUnit.gameCharacterId;
					global::System.Collections.Generic.Dictionary<int, string> dictionary9 = gameCharacterUnitsCorrespondenceTableForUnitType;
					string unit = masterGameCharacterUnit.unit;
					dictionary9[masterGameCharacterUnit.id] = unit;
					if (num259 + 1 >= array105.Length)
					{
						break;
					}
					num258++;
					num259++;
				}
			}
			gameCharacterUnitById = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit>();
			MasterGameCharacterUnit[] array106 = masterDataAll.gameCharacterUnits;
			if (array106 != null && array106.Length >= 1)
			{
				long num260 = 0L;
				int num261 = 0;
				while (true)
				{
					MasterGameCharacterUnit masterGameCharacterUnit2 = array106[(nint)num260];
					gameCharacterUnitById[masterGameCharacterUnit2.id] = masterGameCharacterUnit2;
					if (num261 + 1 >= array106.Length)
					{
						break;
					}
					num260++;
					num261++;
				}
			}
			wordings = new global::System.Collections.Generic.List<global::Sekai.MasterWording>();
			MasterWording[] array107 = masterDataAll.wordings;
			if (array107 != null)
			{
				int num262 = array107.Length;
				if (num262 >= 1)
				{
					long num263 = 0L;
					uint num264 = (uint)num262;
					while (true)
					{
						if ((uint)num263 >= num264)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.List<global::Sekai.MasterWording> list13 = wordings;
						if (list13 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list13.Add(array107[(nint)num263]);
						int num265 = array107.Length;
						if (num263 + 1L >= num265)
						{
							break;
						}
						num263++;
						num264 = (uint)num265;
					}
				}
			}
			MasterNGWord[] ngWords = masterDataAll.ngWords;
			if (ngWords != null)
			{
				ngWordsArray = new string[ngWords.Length];
				MasterNGWord[] ngWords2 = masterDataAll.ngWords;
				int num266 = 0;
				long num267 = 0L;
				while (true)
				{
					int num268 = ngWords2.Length;
					if (num266 >= num268)
					{
						break;
					}
					if ((uint)num266 >= (uint)num268)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterNGWord masterNGWord = ngWords2[(nint)num267];
					if (masterNGWord == null)
					{
						throw new global::System.NullReferenceException();
					}
					string[] array108 = ngWordsArray;
					if ((uint)num266 >= (uint)array108.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array108[(nint)num267] = masterNGWord.word;
					ngWords2 = masterDataAll.ngWords;
					num266++;
					num267++;
				}
			}
			else
			{
				ngWordsArray = new string[0];
			}
			character3ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D>();
			MasterCharacter3D[] array109 = masterDataAll.character3ds;
			if (array109 != null && array109.Length >= 1)
			{
				long num269 = 0L;
				int num270 = 0;
				while (true)
				{
					MasterCharacter3D masterCharacter3D = array109[(nint)num269];
					character3ds[masterCharacter3D.id] = masterCharacter3D;
					if (num270 + 1 >= array109.Length)
					{
						break;
					}
					num269++;
					num270++;
				}
			}
			billingShopItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItem>();
			MasterBillingShopItem[] array110 = masterDataAll.billingShopItems;
			if (array110 != null && array110.Length >= 1)
			{
				long num271 = 0L;
				int num272 = 0;
				while (true)
				{
					MasterBillingShopItem masterBillingShopItem = array110[(nint)num271];
					billingShopItems[masterBillingShopItem.id] = masterBillingShopItem;
					if (num272 + 1 >= array110.Length)
					{
						break;
					}
					num271++;
					num272++;
				}
			}
			billingShopItemGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemGroup>();
			MasterBillingShopItemGroup[] array111 = masterDataAll.billingShopItemGroups;
			if (array111 != null && array111.Length >= 1)
			{
				long num273 = 0L;
				int num274 = 0;
				while (true)
				{
					MasterBillingShopItemGroup masterBillingShopItemGroup = array111[(nint)num273];
					billingShopItemGroups[masterBillingShopItemGroup.id] = masterBillingShopItemGroup;
					if (num274 + 1 >= array111.Length)
					{
						break;
					}
					num273++;
					num274++;
				}
			}
			billingShopItemExchangeCosts = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemExchangeCost>();
			MasterBillingShopItemExchangeCost[] array112 = masterDataAll.billingShopItemExchangeCosts;
			if (array112 != null && array112.Length >= 1)
			{
				long num275 = 0L;
				int num276 = 0;
				while (true)
				{
					MasterBillingShopItemExchangeCost masterBillingShopItemExchangeCost = array112[(nint)num275];
					if (!billingShopItemExchangeCosts.ContainsKey(masterBillingShopItemExchangeCost.billingShopItemId))
					{
						billingShopItemExchangeCosts[masterBillingShopItemExchangeCost.billingShopItemId] = masterBillingShopItemExchangeCost;
					}
					if (num276 + 1 >= array112.Length)
					{
						break;
					}
					num275++;
					num276++;
				}
			}
			billingProducts = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct>();
			MasterBiilingProduct[] array113 = masterDataAll.billingProducts;
			if (array113 != null && array113.Length >= 1)
			{
				long num277 = 0L;
				int num278 = 0;
				while (true)
				{
					MasterBiilingProduct masterBiilingProduct = array113[(nint)num277];
					billingProducts[masterBiilingProduct.id] = masterBiilingProduct;
					if (num278 + 1 >= array113.Length)
					{
						break;
					}
					num277++;
					num278++;
				}
			}
			colorfulPasses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPass>();
			MasterColorfulPass[] array114 = masterDataAll.colorfulPasses;
			if (array114 != null && array114.Length >= 1)
			{
				long num279 = 0L;
				int num280 = 0;
				while (true)
				{
					MasterColorfulPass masterColorfulPass = array114[(nint)num279];
					colorfulPasses[masterColorfulPass.id] = masterColorfulPass;
					if (num280 + 1 >= array114.Length)
					{
						break;
					}
					num279++;
					num280++;
				}
			}
			colorfulPassV2s = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPassV2>();
			MasterColorfulPassV2[] array115 = masterDataAll.colorfulPassV2s;
			if (array115 != null && array115.Length >= 1)
			{
				long num281 = 0L;
				int num282 = 0;
				while (true)
				{
					MasterColorfulPassV2 masterColorfulPassV = array115[(nint)num281];
					colorfulPassV2s[masterColorfulPassV.id] = masterColorfulPassV;
					if (num282 + 1 >= array115.Length)
					{
						break;
					}
					num281++;
					num282++;
				}
			}
			liveMissionPasses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPath>();
			MasterLiveMissionPath[] array116 = masterDataAll.liveMissionPasses;
			if (array116 != null && array116.Length >= 1)
			{
				long num283 = 0L;
				int num284 = 0;
				while (true)
				{
					MasterLiveMissionPath masterLiveMissionPath = array116[(nint)num283];
					liveMissionPasses[masterLiveMissionPath.id] = masterLiveMissionPath;
					if (num284 + 1 >= array116.Length)
					{
						break;
					}
					num283++;
					num284++;
				}
			}
			loginBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus>();
			MasterLoginBonus[] array117 = masterDataAll.loginBonuses;
			if (array117 != null)
			{
				if (array117.Length >= 1)
				{
					long num285 = 0L;
					int num286 = 0;
					while (true)
					{
						MasterLoginBonus masterLoginBonus = array117[(nint)num285];
						loginBonuses[masterLoginBonus.id] = masterLoginBonus;
						if (num286 + 1 >= array117.Length)
						{
							break;
						}
						num285++;
						num286++;
					}
				}
				global::System.Linq.IOrderedEnumerable<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterLoginBonus>> orderedEnumerable = loginBonuses.OrderBy((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterLoginBonus> x) => x.Value.day);
			}
			beginnerLoginBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonus>();
			MasterBeginnerLoginBonus[] array118 = masterDataAll.beginnerLoginBonuses;
			if (array118 != null && array118.Length >= 1)
			{
				long num287 = 0L;
				int num288 = 0;
				while (true)
				{
					MasterBeginnerLoginBonus masterBeginnerLoginBonus = array118[(nint)num287];
					beginnerLoginBonuses[masterBeginnerLoginBonus.id] = masterBeginnerLoginBonus;
					if (num288 + 1 >= array118.Length)
					{
						break;
					}
					num287++;
					num288++;
				}
			}
			beginnerLoginBonusSummaries = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonusSummary>();
			MasterBeginnerLoginBonusSummary[] array119 = masterDataAll.beginnerLoginBonusSummaries;
			if (array119 != null && array119.Length >= 1)
			{
				long num289 = 0L;
				int num290 = 0;
				while (true)
				{
					MasterBeginnerLoginBonusSummary masterBeginnerLoginBonusSummary = array119[(nint)num289];
					beginnerLoginBonusSummaries[masterBeginnerLoginBonusSummary.id] = masterBeginnerLoginBonusSummary;
					if (num290 + 1 >= array119.Length)
					{
						break;
					}
					num289++;
					num290++;
				}
			}
			limitedLoginBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLimitedLoginBonus>();
			MasterLimitedLoginBonus[] array120 = masterDataAll.limitedLoginBonuses;
			if (array120 != null && array120.Length >= 1)
			{
				long num291 = 0L;
				int num292 = 0;
				while (true)
				{
					MasterLimitedLoginBonus masterLimitedLoginBonus = array120[(nint)num291];
					limitedLoginBonuses[masterLimitedLoginBonus.id] = masterLimitedLoginBonus;
					if (num292 + 1 >= array120.Length)
					{
						break;
					}
					num291++;
					num292++;
				}
			}
			gachaTickets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTicket>();
			MasterGachaTicket[] array121 = masterDataAll.gachaTickets;
			if (array121 != null && array121.Length >= 1)
			{
				long num293 = 0L;
				int num294 = 0;
				while (true)
				{
					MasterGachaTicket masterGachaTicket = array121[(nint)num293];
					gachaTickets[masterGachaTicket.id] = masterGachaTicket;
					if (num294 + 1 >= array121.Length)
					{
						break;
					}
					num293++;
					num294++;
				}
			}
			loginBonusLive2ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonusLive2D>();
			MasterLoginBonusLive2D[] array122 = masterDataAll.loginBonusLive2ds;
			if (array122 != null && array122.Length >= 1)
			{
				long num295 = 0L;
				int num296 = 0;
				while (true)
				{
					MasterLoginBonusLive2D masterLoginBonusLive2D = array122[(nint)num295];
					loginBonusLive2ds[masterLoginBonusLive2D.id] = masterLoginBonusLive2D;
					if (num296 + 1 >= array122.Length)
					{
						break;
					}
					num295++;
					num296++;
				}
			}
			facilities = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility>();
			MasterFacility[] array123 = masterDataAll.facilities;
			if (array123 != null && array123.Length >= 1)
			{
				long num297 = 0L;
				int num298 = 0;
				while (true)
				{
					MasterFacility masterFacility = array123[(nint)num297];
					facilities[masterFacility.id] = masterFacility;
					if (num298 + 1 >= array123.Length)
					{
						break;
					}
					num297++;
					num298++;
				}
			}
			boosts = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoost>();
			MasterBoost[] array124 = masterDataAll.boosts;
			if (array124 != null && array124.Length >= 1)
			{
				long num299 = 0L;
				int num300 = 0;
				while (true)
				{
					MasterBoost masterBoost = array124[(nint)num299];
					boosts.Add(masterBoost.costBoost, masterBoost);
					if (num300 + 1 >= array124.Length)
					{
						break;
					}
					num299++;
					num300++;
				}
			}
			episodeCharacters = new global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>();
			MasterEpisodeCharacter[] array125 = masterDataAll.episodeCharacters;
			if (array125 != null && array125.Length >= 1)
			{
				long num301 = 0L;
				int num302 = 0;
				while (true)
				{
					MasterEpisodeCharacter masterEpisodeCharacter = array125[(nint)num301];
					if (!episodeCharacters.ContainsKey(masterEpisodeCharacter.StoryType))
					{
						episodeCharacters.Add(masterEpisodeCharacter.StoryType, new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>());
					}
					if (!episodeCharacters[masterEpisodeCharacter.StoryType].ContainsKey(masterEpisodeCharacter.episodeId))
					{
						global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter> value2 = new global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>();
						episodeCharacters[masterEpisodeCharacter.StoryType].Add(masterEpisodeCharacter.episodeId, value2);
					}
					episodeCharacters[masterEpisodeCharacter.StoryType][masterEpisodeCharacter.episodeId].Add(masterEpisodeCharacter);
					if (num302 + 1 >= array125.Length)
					{
						break;
					}
					num301++;
					num302++;
				}
			}
			episodeBackgroundMusics = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic>();
			MasterEpisodeBackgroundMusic[] array126 = masterDataAll.episodeBackgroundMusics;
			if (array126 != null && array126.Length >= 1)
			{
				long num303 = 0L;
				int num304 = 0;
				while (true)
				{
					MasterEpisodeBackgroundMusic masterEpisodeBackgroundMusic = array126[(nint)num303];
					episodeBackgroundMusics.Add(masterEpisodeBackgroundMusic.id, masterEpisodeBackgroundMusic);
					if (num304 + 1 >= array126.Length)
					{
						break;
					}
					num303++;
					num304++;
				}
			}
			episodeMusicVideoCostumes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume>();
			MasterEpisodeMusicVideoCostume[] array127 = masterDataAll.episodeMusicVideoCostumes;
			if (array127 != null && array127.Length >= 1)
			{
				long num305 = 0L;
				int num306 = 0;
				while (true)
				{
					MasterEpisodeMusicVideoCostume masterEpisodeMusicVideoCostume = array127[(nint)num305];
					episodeMusicVideoCostumes.Add(masterEpisodeMusicVideoCostume.id, masterEpisodeMusicVideoCostume);
					if (num306 + 1 >= array127.Length)
					{
						break;
					}
					num305++;
					num306++;
				}
			}
			events = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent>();
			MasterEvent[] array128 = masterDataAll.events;
			if (array128 != null && array128.Length >= 1)
			{
				long num307 = 0L;
				int num308 = 0;
				while (true)
				{
					MasterEvent masterEvent = array128[(nint)num307];
					events.Add(masterEvent.id, masterEvent);
					if (num308 + 1 >= array128.Length)
					{
						break;
					}
					num307++;
					num308++;
				}
			}
			eventMusics = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>();
			MasterEventMusic[] array129 = masterDataAll.eventMusics;
			if (array129 != null && array129.Length >= 1)
			{
				long num309 = 0L;
				int num310 = 0;
				while (true)
				{
					MasterEventMusic masterEventMusic = array129[(nint)num309];
					bool flag2 = eventMusics.ContainsKey(masterEventMusic.eventId);
					global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>> dictionary10 = eventMusics;
					int eventId = masterEventMusic.eventId;
					if (flag2)
					{
						dictionary10[eventId].Add(masterEventMusic);
					}
					else
					{
						dictionary10.Add(eventId, new global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>(new MasterEventMusic[1] { masterEventMusic }));
					}
					if (num310 + 1 >= array129.Length)
					{
						break;
					}
					num309++;
					num310++;
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			eventDeckBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus>();
			eventCorrespondenceTableForEventDeckBonuses = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>();
			MasterEventDeckBonus[] array136 = masterDataAll.eventDeckBonuses;
			if (array136 != null && array136.Length >= 1)
			{
				long num323 = 0L;
				int num324 = 0;
				while (true)
				{
					MasterEventDeckBonus masterEventDeckBonus = array136[(nint)num323];
					eventDeckBonuses.Add(masterEventDeckBonus.id, masterEventDeckBonus);
					if (!eventCorrespondenceTableForEventDeckBonuses.ContainsKey(masterEventDeckBonus.eventId))
					{
						eventCorrespondenceTableForEventDeckBonuses.Add(masterEventDeckBonus.eventId, new global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>());
					}
					eventCorrespondenceTableForEventDeckBonuses[masterEventDeckBonus.eventId].Add(masterEventDeckBonus);
					if (num324 + 1 >= array136.Length)
					{
						break;
					}
					num323++;
					num324++;
				}
			}
			eventShuffleUnitBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>();
			eventCorrespondenceTableForEventShuffleUnitBonuses = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>();
			global::Sekai.ApiData.MasterEventShuffleUnitBonus[] array137 = masterDataAll.eventShuffleUnitBonuses;
			if (array137 != null && array137.Length >= 1)
			{
				long num325 = 0L;
				int num326 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterEventShuffleUnitBonus masterEventShuffleUnitBonus = array137[(nint)num325];
					eventShuffleUnitBonuses.Add(masterEventShuffleUnitBonus.id, masterEventShuffleUnitBonus);
					if (!eventCorrespondenceTableForEventShuffleUnitBonuses.ContainsKey(masterEventShuffleUnitBonus.eventId))
					{
						eventCorrespondenceTableForEventShuffleUnitBonuses.Add(masterEventShuffleUnitBonus.eventId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>());
					}
					eventCorrespondenceTableForEventShuffleUnitBonuses[masterEventShuffleUnitBonus.eventId].Add(masterEventShuffleUnitBonus);
					if (num326 + 1 >= array137.Length)
					{
						break;
					}
					num325++;
					num326++;
				}
			}
			eventRarityBonusRates = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate>();
			eventRarityBonusRateCorrespondenceTableForBonusRates = new global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>();
			MasterEventRarityBonusRate[] array138 = masterDataAll.eventRarityBonusRates;
			if (array138 != null && array138.Length >= 1)
			{
				long num327 = 0L;
				int num328 = 0;
				while (true)
				{
					MasterEventRarityBonusRate masterEventRarityBonusRate = array138[(nint)num327];
					eventRarityBonusRates.Add(masterEventRarityBonusRate.id, masterEventRarityBonusRate);
					if (!eventRarityBonusRateCorrespondenceTableForBonusRates.ContainsKey(masterEventRarityBonusRate.CardRarity))
					{
						eventRarityBonusRateCorrespondenceTableForBonusRates.Add(masterEventRarityBonusRate.CardRarity, new global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>());
					}
					eventRarityBonusRateCorrespondenceTableForBonusRates[masterEventRarityBonusRate.CardRarity].Add(masterEventRarityBonusRate);
					if (num328 + 1 >= array138.Length)
					{
						break;
					}
					num327++;
					num328++;
				}
			}
			eventItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem>();
			MasterEventItem[] array139 = masterDataAll.eventItems;
			if (array139 != null && array139.Length >= 1)
			{
				long num329 = 0L;
				int num330 = 0;
				while (true)
				{
					MasterEventItem masterEventItem = array139[(nint)num329];
					eventItems.Add(masterEventItem.id, masterEventItem);
					if (num330 + 1 >= array139.Length)
					{
						break;
					}
					num329++;
					num330++;
				}
			}
			eventStories = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory>();
			MasterEventStory[] array140 = masterDataAll.eventStories;
			if (array140 != null && array140.Length >= 1)
			{
				long num331 = 0L;
				int num332 = 0;
				while (true)
				{
					MasterEventStory masterEventStory = array140[(nint)num331];
					eventStories.Add(masterEventStory.id, masterEventStory);
					if (num332 + 1 >= array140.Length)
					{
						break;
					}
					num331++;
					num332++;
				}
			}
			
			MasterEventStory[] array141 = masterDataAll.eventStories;
			if (array141 != null && array141.Length >= 1)
			{
				long num333 = 0L;
				int num334 = 0;
				while (true)
				{
					
					
					if (num334 + 1 >= array141.Length)
					{
						break;
					}
					num333 = (uint)(num334 + 1);
					num334++;
				}
			}
			eventExchangeSummaries = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary>();
			MasterEventExchangeSummary[] array143 = masterDataAll.eventExchangeSummaries;
			if (array143 != null && array143.Length >= 1)
			{
				long num337 = 0L;
				int num338 = 0;
				while (true)
				{
					MasterEventExchangeSummary masterEventExchangeSummary = array143[(nint)num337];
					eventExchangeSummaries.Add(masterEventExchangeSummary.id, masterEventExchangeSummary);
					if (num338 + 1 >= array143.Length)
					{
						break;
					}
					num337++;
					num338++;
				}
			}
			MasterPreliminaryTournament[] array144 = masterDataAll.preliminaryTournaments;
			if (array144 != null)
			{
				preliminaryTournaments = array144;
			}
			global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> list14 = masterDataAll.materialExchangeSummaries;
			if (list14 != null)
			{
				materialExchangeSummaries = list14;
			}
			global::Sekai.ApiData.MasterHomeExchangeButton[] array145 = masterDataAll.homeExchangeButtons;
			if (array145 != null)
			{
				homeExchangeButtons = array145;
			}
			MasterEventStoryUnit[] array146 = masterDataAll.eventStoryUnits;
			if (array146 != null)
			{
				eventStoryUnits = array146;
			}
			if (masterDataAll.eventCards != null)
			{
				eventCards = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>();
				MasterEventCard[] array147 = masterDataAll.eventCards;
				if (array147.Length >= 1)
				{
					long num339 = 0L;
					int num340 = 0;
					while (true)
					{
						MasterEventCard masterEventCard = array147[(nint)num339];
						if (!eventCards.ContainsKey(masterEventCard.eventId))
						{
							eventCards.Add(masterEventCard.eventId, new global::System.Collections.Generic.List<global::Sekai.MasterEventCard>());
						}
						eventCards[masterEventCard.eventId].Add(masterEventCard);
						if (num340 + 1 >= array147.Length)
						{
							break;
						}
						num339 = (uint)(num340 + 1);
						num340++;
					}
				}
			}
			if (masterDataAll.eventBreakTimes != null)
			{
				eventBreakTimes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime>();
				global::Sekai.ApiData.MasterEventBreakTime[] array148 = masterDataAll.eventBreakTimes;
				if (array148.Length >= 1)
				{
					long num341 = 0L;
					int num342 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterEventBreakTime masterEventBreakTime = array148[(nint)num341];
						eventBreakTimes.Add(masterEventBreakTime.id, masterEventBreakTime);
						if (num342 + 1 >= array148.Length)
						{
							break;
						}
						num341 = (uint)(num342 + 1);
						num342++;
					}
				}
			}
			if (masterDataAll.eventBreakTimeMysekaiStaminas != null)
			{
				eventBreakTimeMysekaiStaminas = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>>();
				global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina[] array149 = masterDataAll.eventBreakTimeMysekaiStaminas;
				if (array149.Length >= 1)
				{
					long num343 = 0L;
					int num344 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina masterEventBreakTimeMysekaiStamina = array149[(nint)num343];
						if (!eventBreakTimeMysekaiStaminas.ContainsKey(masterEventBreakTimeMysekaiStamina.eventBreakTimeId))
						{
							eventBreakTimeMysekaiStaminas.Add(masterEventBreakTimeMysekaiStamina.eventBreakTimeId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>());
						}
						eventBreakTimeMysekaiStaminas[masterEventBreakTimeMysekaiStamina.eventBreakTimeId].Add(masterEventBreakTimeMysekaiStamina);
						if (num344 + 1 >= array149.Length)
						{
							break;
						}
						num343 = (uint)(num344 + 1);
						num344++;
					}
				}
			}
			if (masterDataAll.boostPresents != null)
			{
				boostPresents = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresent>();
				MasterBoostPresent[] array150 = masterDataAll.boostPresents;
				if (array150.Length >= 1)
				{
					long num345 = 0L;
					int num346 = 0;
					while (true)
					{
						MasterBoostPresent masterBoostPresent = array150[(nint)num345];
						boostPresents.Add(masterBoostPresent.id, masterBoostPresent);
						if (num346 + 1 >= array150.Length)
						{
							break;
						}
						num345 = (uint)(num346 + 1);
						num346++;
					}
				}
			}
			if (masterDataAll.boostPresentCosts != null)
			{
				boostPresentCosts = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresentCost>();
				MasterBoostPresentCost[] array151 = masterDataAll.boostPresentCosts;
				if (array151.Length >= 1)
				{
					long num347 = 0L;
					int num348 = 0;
					while (true)
					{
						MasterBoostPresentCost masterBoostPresentCost = array151[(nint)num347];
						boostPresentCosts.Add(masterBoostPresentCost.id, masterBoostPresentCost);
						if (num348 + 1 >= array151.Length)
						{
							break;
						}
						num347 = (uint)(num348 + 1);
						num348++;
					}
				}
			}
			if (masterDataAll.appeals != null)
			{
				appeals = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal>();
				MasterAppeal[] array152 = masterDataAll.appeals;
				if (array152.Length >= 1)
				{
					long num349 = 0L;
					int num350 = 0;
					while (true)
					{
						MasterAppeal masterAppeal = array152[(nint)num349];
						appeals.Add(masterAppeal.id, masterAppeal);
						if (num350 + 1 >= array152.Length)
						{
							break;
						}
						num349 = (uint)(num350 + 1);
						num350++;
					}
				}
			}
			if (masterDataAll.gameCharacterUnit3dMotions != null)
			{
				gameCharacterUnit3dMotions = new global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion>();
				MasterGameCharacterUnit3DMotion[] array153 = masterDataAll.gameCharacterUnit3dMotions;
				int num351 = array153.Length;
				if (num351 >= 1)
				{
					long num352 = 0L;
					uint num353 = (uint)num351;
					while (true)
					{
						if ((uint)num352 >= num353)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion> list15 = gameCharacterUnit3dMotions;
						if (list15 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list15.Add(array153[(nint)num352]);
						int num354 = array153.Length;
						if (num352 + 1L >= num354)
						{
							break;
						}
						num352++;
						num353 = (uint)num354;
					}
				}
			}
			if (masterDataAll.streamingLiveBgms != null)
			{
				streamingLiveBGMs = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>();
				MasterStreamingLiveBGM[] streamingLiveBgms = masterDataAll.streamingLiveBgms;
				if (streamingLiveBgms.Length >= 1)
				{
					long num355 = 0L;
					int num356 = 0;
					while (true)
					{
						MasterStreamingLiveBGM masterStreamingLiveBGM = streamingLiveBgms[(nint)num355];
						if (!streamingLiveBGMs.ContainsKey(masterStreamingLiveBGM.virtualLiveId))
						{
							streamingLiveBGMs.Add(masterStreamingLiveBGM.virtualLiveId, new global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>());
						}
						streamingLiveBGMs[masterStreamingLiveBGM.virtualLiveId].Add(masterStreamingLiveBGM);
						if (num356 + 1 >= streamingLiveBgms.Length)
						{
							break;
						}
						num355 = (uint)(num356 + 1);
						num356++;
					}
				}
				foreach (global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM> value3 in streamingLiveBGMs.Values)
				{
					value3.Sort((MasterStreamingLiveBGM x, MasterStreamingLiveBGM y) => x.seq - y.seq);
				}
			}
			global::Sekai.CustomProfile.MasterTextColor[] array154 = masterDataAll.customProfileTextColors;
			if (array154 != null)
			{
				customProfileTextColors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterTextColor>(array154.Length);
				global::Sekai.CustomProfile.MasterTextColor[] array155 = masterDataAll.customProfileTextColors;
				if (array155.Length >= 1)
				{
					long num357 = 0L;
					int num358 = 0;
					while (true)
					{
						global::Sekai.CustomProfile.MasterTextColor masterTextColor = array155[(nint)num357];
						customProfileTextColors.Add(masterTextColor.id, masterTextColor);
						if (num358 + 1 >= array155.Length)
						{
							break;
						}
						num357 = (uint)(num358 + 1);
						num358++;
					}
				}
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list16 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			global::Sekai.CustomProfile.MasterResource[] customProfilePlayerInfoResources = masterDataAll.customProfilePlayerInfoResources;
			if (customProfilePlayerInfoResources != null)
			{
				list16.AddRange(customProfilePlayerInfoResources);
			}
			global::Sekai.CustomProfile.MasterResource[] customProfileGeneralBackgroundResources = masterDataAll.customProfileGeneralBackgroundResources;
			if (customProfileGeneralBackgroundResources != null)
			{
				list16.AddRange(customProfileGeneralBackgroundResources);
			}
			global::Sekai.CustomProfile.MasterResource[] customProfileStoryBackgroundResources = masterDataAll.customProfileStoryBackgroundResources;
			if (customProfileStoryBackgroundResources != null)
			{
				list16.AddRange(customProfileStoryBackgroundResources);
			}
			global::Sekai.CustomProfile.MasterResource[] customProfileCollectionResources = masterDataAll.customProfileCollectionResources;
			if (customProfileCollectionResources != null)
			{
				list16.AddRange(customProfileCollectionResources);
			}
			global::Sekai.CustomProfile.MasterResource[] customProfileMemberStandingPictureResources = masterDataAll.customProfileMemberStandingPictureResources;
			if (customProfileMemberStandingPictureResources != null)
			{
				list16.AddRange(customProfileMemberStandingPictureResources);
			}
			global::Sekai.CustomProfile.MasterResource[] customProfileEtcResources = masterDataAll.customProfileEtcResources;
			if (customProfileEtcResources != null)
			{
				list16.AddRange(customProfileEtcResources);
			}
			global::Sekai.CustomProfile.MasterResource[] customProfileShapeResources = masterDataAll.customProfileShapeResources;
			if (customProfileShapeResources != null)
			{
				list16.AddRange(customProfileShapeResources);
			}
			customProfileResourcesTable = new global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>>();
			foreach (global::Sekai.CustomProfile.MasterResource item9 in list16)
			{
				if (!customProfileResourcesTable.ContainsKey(item9.ResourceType))
				{
					customProfileResourcesTable.Add(item9.ResourceType, new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(list16.Count));
				}
				customProfileResourcesTable[item9.ResourceType].Add(item9);
			}
			MasterCustomProfileCharacterIconResource[] array156 = masterDataAll.customProfileCharacterIconResources;
			if (array156 != null)
			{
				customProfileCharacterIconResources = array156.OrderBy((MasterCustomProfileCharacterIconResource x) => x.seq).ToList();
			}
			MasterCustomProfileMaterialResource[] array157 = masterDataAll.customProfileMaterialResources;
			if (array157 != null)
			{
				customProfileMaterialResources = array157.OrderBy((MasterCustomProfileMaterialResource x) => x.seq).ToList();
			}
			MasterCustomProfileUserInterfaceIconResource[] array158 = masterDataAll.customProfileUserInterfaceIconResources;
			if (array158 != null)
			{
				customProfileUserInterfaceIconResources = array158.OrderBy((MasterCustomProfileUserInterfaceIconResource x) => x.seq).ToList();
			}
			global::Sekai.CustomProfile.MasterResourceExcludeCard[] array159 = masterDataAll.customProfileMemberResourceExcludeCards;
			if (array159 != null)
			{
				customProfileMemberResourceExcludeCards = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard>(array159);
			}
			global::Sekai.CustomProfile.MasterFont[] array160 = masterDataAll.customProfileTextFonts;
			if (array160 != null)
			{
				customProfileTextFonts = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont>(array160.Length);
				global::Sekai.CustomProfile.MasterFont[] array161 = masterDataAll.customProfileTextFonts;
				if (array161.Length >= 1)
				{
					long num359 = 0L;
					int num360 = 0;
					while (true)
					{
						global::Sekai.CustomProfile.MasterFont masterFont = array161[(nint)num359];
						customProfileTextFonts.Add(masterFont.id, masterFont);
						if (num360 + 1 >= array161.Length)
						{
							break;
						}
						num359 = (uint)(num360 + 1);
						num360++;
					}
				}
			}
			global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha[] array162 = masterDataAll.customProfileGachas;
			if (array162 != null)
			{
				customProfileGachas = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>(array162.Length);
				global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha[] array163 = masterDataAll.customProfileGachas;
				if (array163.Length >= 1)
				{
					long num361 = 0L;
					int num362 = 0;
					while (true)
					{
						global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha masterCustomProfileCollectionGacha = array163[(nint)num361];
						customProfileGachas.Add(masterCustomProfileCollectionGacha.id, masterCustomProfileCollectionGacha);
						if (num362 + 1 >= array163.Length)
						{
							break;
						}
						num361 = (uint)(num362 + 1);
						num362++;
					}
				}
			}
			global::Sekai.ApiData.MasterCustomProfileGachaShop[] array164 = masterDataAll.customProfileGachaShops;
			if (array164 != null)
			{
				customProfileGachaShops = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileGachaShop>(array164.Length);
				global::Sekai.ApiData.MasterCustomProfileGachaShop[] array165 = masterDataAll.customProfileGachaShops;
				if (array165.Length >= 1)
				{
					long num363 = 0L;
					int num364 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterCustomProfileGachaShop masterCustomProfileGachaShop = array165[(nint)num363];
						customProfileGachaShops.Add(masterCustomProfileGachaShop.id, masterCustomProfileGachaShop);
						if (num364 + 1 >= array165.Length)
						{
							break;
						}
						num363 = (uint)(num364 + 1);
						num364++;
					}
				}
			}
			global::Sekai.ApiData.MasterCollectionShopTab[] array166 = masterDataAll.collectionShopTabs;
			if (array166 != null)
			{
				collectionShopTabs = array166;
			}
			MasterBondsHonorWord[] array167 = masterDataAll.bondsHonorWords;
			if (array167 != null)
			{
				bondsHonorWords = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord>(array167.Length);
				MasterBondsHonorWord[] array168 = masterDataAll.bondsHonorWords;
				int num365 = 0;
				long num366 = 0L;
				while (num365 < array168.Length)
				{
					MasterBondsHonorWord masterBondsHonorWord = array168[(nint)num366];
					bondsHonorWords.Add(masterBondsHonorWord.id, masterBondsHonorWord);
					array168 = masterDataAll.bondsHonorWords;
					num365++;
					num366++;
				}
			}
			global::Sekai.ApiData.MasterHonorBackground[] array169 = masterDataAll.honorBackgrounds;
			if (array169 != null)
			{
				honorBackgrounds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground>(array169.Length);
				global::Sekai.ApiData.MasterHonorBackground[] array170 = masterDataAll.honorBackgrounds;
				int num367 = 0;
				long num368 = 0L;
				while (num367 < array170.Length)
				{
					global::Sekai.ApiData.MasterHonorBackground masterHonorBackground = array170[(nint)num368];
					honorBackgrounds.Add(masterHonorBackground.id, masterHonorBackground);
					array170 = masterDataAll.honorBackgrounds;
					num367++;
					num368++;
				}
			}
			global::Sekai.ApiData.MasterHonorWord[] array171 = masterDataAll.honorWords;
			if (array171 != null)
			{
				honorWords = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord>(array171.Length);
				global::Sekai.ApiData.MasterHonorWord[] array172 = masterDataAll.honorWords;
				int num369 = 0;
				long num370 = 0L;
				while (num369 < array172.Length)
				{
					global::Sekai.ApiData.MasterHonorWord masterHonorWord = array172[(nint)num370];
					honorWords.Add(masterHonorWord.id, masterHonorWord);
					array172 = masterDataAll.honorWords;
					num369++;
					num370++;
				}
			}
			MasterBondsHonor[] array173 = masterDataAll.bondsHonors;
			if (array173 != null)
			{
				bondsHonors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor>(array173.Length);
				MasterBondsHonor[] array174 = masterDataAll.bondsHonors;
				int num371 = 0;
				long num372 = 0L;
				while (num371 < array174.Length)
				{
					MasterBondsHonor masterBondsHonor = array174[(nint)num372];
					bondsHonors.Add(masterBondsHonor.id, masterBondsHonor);
					array174 = masterDataAll.bondsHonors;
					num371++;
					num372++;
				}
			}
			specialSeasons = masterDataAll.specialSeasons;
			if (masterDataAll.specialSeasonAreas != null)
			{
				specialSeasonAreas = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>();
				MasterSpecialSeasonArea[] array175 = masterDataAll.specialSeasonAreas;
				if (array175.Length >= 1)
				{
					long num373 = 0L;
					int num374 = 0;
					while (true)
					{
						MasterSpecialSeasonArea masterSpecialSeasonArea = array175[(nint)num373];
						if (!specialSeasonAreas.ContainsKey(masterSpecialSeasonArea.areaId))
						{
							specialSeasonAreas.Add(masterSpecialSeasonArea.areaId, new global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>());
						}
						specialSeasonAreas[masterSpecialSeasonArea.areaId].Add(masterSpecialSeasonArea);
						if (num374 + 1 >= array175.Length)
						{
							break;
						}
						num373 = (uint)(num374 + 1);
						num374++;
					}
				}
			}
			MasterStreamingLiveTicket[] array176 = masterDataAll.streamingLiveTickets;
			if (array176 != null)
			{
				streamingLiveTickets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>(array176.Length);
				MasterStreamingLiveTicket[] array177 = masterDataAll.streamingLiveTickets;
				if (array177.Length >= 1)
				{
					long num375 = 0L;
					int num376 = 0;
					while (true)
					{
						MasterStreamingLiveTicket masterStreamingLiveTicket = array177[(nint)num375];
						streamingLiveTickets[masterStreamingLiveTicket.id] = masterStreamingLiveTicket;
						if (num376 + 1 >= array177.Length)
						{
							break;
						}
						num375 = (uint)(num376 + 1);
						num376++;
					}
				}
			}
			virtualLivePamphlets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet>();
			MasterVirtualLivePamphlet[] array178 = masterDataAll.virtualLivePamphlets;
			if (array178 != null && array178.Length >= 1)
			{
				long num377 = 0L;
				int num378 = 0;
				while (true)
				{
					MasterVirtualLivePamphlet masterVirtualLivePamphlet = array178[(nint)num377];
					virtualLivePamphlets.Add(masterVirtualLivePamphlet.id, masterVirtualLivePamphlet);
					if (num378 + 1 >= array178.Length)
					{
						break;
					}
					num377++;
					num378++;
				}
			}
			MasterFriendInvitationCampaign[] array179 = masterDataAll.friendInvitationCampaigns;
			if (array179 != null)
			{
				friendInvitationCampaigns = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFriendInvitationCampaign>(array179.Length);
				MasterFriendInvitationCampaign[] array180 = masterDataAll.friendInvitationCampaigns;
				if (array180.Length >= 1)
				{
					long num379 = 0L;
					int num380 = 0;
					while (true)
					{
						MasterFriendInvitationCampaign masterFriendInvitationCampaign = array180[(nint)num379];
						friendInvitationCampaigns.Add(masterFriendInvitationCampaign.id, masterFriendInvitationCampaign);
						if (num380 + 1 >= array180.Length)
						{
							break;
						}
						num379 = (uint)(num380 + 1);
						num380++;
					}
				}
			}
			
			
			
			
			
			
			
			
			
			MasterVirtualBoothShop[] array190 = masterDataAll.virtualBoothShops;
			if (array190 != null)
			{
				virtualBoothShops = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>(array190.Length);
				MasterVirtualBoothShop[] array191 = masterDataAll.virtualBoothShops;
				if (array191.Length >= 1)
				{
					long num391 = 0L;
					int num392 = 0;
					while (true)
					{
						MasterVirtualBoothShop masterVirtualBoothShop = array191[(nint)num391];
						if (!virtualBoothShops.ContainsKey(masterVirtualBoothShop.virtualLiveId))
						{
							virtualBoothShops.Add(masterVirtualBoothShop.virtualLiveId, new global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>());
						}
						virtualBoothShops[masterVirtualBoothShop.virtualLiveId].Add(masterVirtualBoothShop);
						if (num392 + 1 >= array191.Length)
						{
							break;
						}
						num391 = (uint)(num392 + 1);
						num392++;
					}
				}
			}
			if (masterDataAll.ingameNoteJudgeTechnicalScores != null)
			{
				ingameNoteJudgeTechnicalScores = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameNoteJudgeTechnicalScore>();
				MasterIngameNoteJudgeTechnicalScore[] array192 = masterDataAll.ingameNoteJudgeTechnicalScores;
				if (array192.Length >= 1)
				{
					long num393 = 0L;
					int num394 = 0;
					while (true)
					{
						MasterIngameNoteJudgeTechnicalScore masterIngameNoteJudgeTechnicalScore = array192[(nint)num393];
						if (!ingameNoteJudgeTechnicalScores.ContainsKey(masterIngameNoteJudgeTechnicalScore.ingameNoteJadgeType))
						{
							ingameNoteJudgeTechnicalScores.Add(masterIngameNoteJudgeTechnicalScore.ingameNoteJadgeType, masterIngameNoteJudgeTechnicalScore);
						}
						ingameNoteJudgeTechnicalScores[masterIngameNoteJudgeTechnicalScore.ingameNoteJadgeType] = masterIngameNoteJudgeTechnicalScore;
						if (num394 + 1 >= array192.Length)
						{
							break;
						}
						num393 = (uint)(num394 + 1);
						num394++;
					}
				}
			}
			MasterRankMatchTier[] array193 = masterDataAll.rankMatchTier;
			if (array193 != null)
			{
				rankMatchTier = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>(array193.Length);
				MasterRankMatchTier[] array194 = masterDataAll.rankMatchTier;
				if (array194.Length >= 1)
				{
					long num395 = 0L;
					int num396 = 0;
					while (true)
					{
						MasterRankMatchTier masterRankMatchTier = array194[(nint)num395];
						if (!rankMatchTier.ContainsKey(masterRankMatchTier.id))
						{
							rankMatchTier.Add(masterRankMatchTier.id, masterRankMatchTier);
						}
						rankMatchTier[masterRankMatchTier.id] = masterRankMatchTier;
						if (num396 + 1 >= array194.Length)
						{
							break;
						}
						num395 = (uint)(num396 + 1);
						num396++;
					}
				}
			}
			MasterRankMatchPenalty[] array195 = masterDataAll.rankMatchPenalty;
			if (array195 != null)
			{
				rankMatchPenalty = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>(array195.Length);
				MasterRankMatchPenalty[] array196 = masterDataAll.rankMatchPenalty;
				if (array196.Length >= 1)
				{
					long num397 = 0L;
					int num398 = 0;
					while (true)
					{
						MasterRankMatchPenalty masterRankMatchPenalty = array196[(nint)num397];
						if (!rankMatchPenalty.ContainsKey(masterRankMatchPenalty.id))
						{
							rankMatchPenalty.Add(masterRankMatchPenalty.id, masterRankMatchPenalty);
						}
						rankMatchPenalty[masterRankMatchPenalty.id] = masterRankMatchPenalty;
						if (num398 + 1 >= array196.Length)
						{
							break;
						}
						num397 = (uint)(num398 + 1);
						num398++;
					}
				}
			}
			MasterRankMatchPlacement[] array197 = masterDataAll.rankMatchPlacement;
			if (array197 != null)
			{
				rankMatchPlacement = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement>(array197.Length);
				MasterRankMatchPlacement[] array198 = masterDataAll.rankMatchPlacement;
				if (array198.Length >= 1)
				{
					long num399 = 0L;
					int num400 = 0;
					while (true)
					{
						MasterRankMatchPlacement masterRankMatchPlacement = array198[(nint)num399];
						if (!rankMatchPlacement.ContainsKey(masterRankMatchPlacement.id))
						{
							rankMatchPlacement.Add(masterRankMatchPlacement.id, masterRankMatchPlacement);
						}
						rankMatchPlacement[masterRankMatchPlacement.id] = masterRankMatchPlacement;
						if (num400 + 1 >= array198.Length)
						{
							break;
						}
						num399 = (uint)(num400 + 1);
						num400++;
					}
				}
			}
			MasterRankMatchBonusPointCondition[] array199 = masterDataAll.rankMatchBonusPointCondition;
			if (array199 != null)
			{
				rankMatchBonusPointCondition = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition>(array199.Length);
				MasterRankMatchBonusPointCondition[] array200 = masterDataAll.rankMatchBonusPointCondition;
				if (array200.Length >= 1)
				{
					long num401 = 0L;
					int num402 = 0;
					while (true)
					{
						MasterRankMatchBonusPointCondition masterRankMatchBonusPointCondition = array200[(nint)num401];
						if (!rankMatchBonusPointCondition.ContainsKey(masterRankMatchBonusPointCondition.id))
						{
							rankMatchBonusPointCondition.Add(masterRankMatchBonusPointCondition.id, masterRankMatchBonusPointCondition);
						}
						rankMatchBonusPointCondition[masterRankMatchBonusPointCondition.id] = masterRankMatchBonusPointCondition;
						if (num402 + 1 >= array200.Length)
						{
							break;
						}
						num401 = (uint)(num402 + 1);
						num402++;
					}
				}
			}
			MasterRankMatchGrade[] array201 = masterDataAll.rankMatchGrade;
			if (array201 != null)
			{
				rankMatchGrade = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade>(array201.Length);
				MasterRankMatchGrade[] array202 = masterDataAll.rankMatchGrade;
				if (array202.Length >= 1)
				{
					long num403 = 0L;
					int num404 = 0;
					while (true)
					{
						MasterRankMatchGrade masterRankMatchGrade = array202[(nint)num403];
						if (!rankMatchGrade.ContainsKey(masterRankMatchGrade.id))
						{
							rankMatchGrade.Add(masterRankMatchGrade.id, masterRankMatchGrade);
						}
						rankMatchGrade[masterRankMatchGrade.id] = masterRankMatchGrade;
						if (num404 + 1 >= array202.Length)
						{
							break;
						}
						num403 = (uint)(num404 + 1);
						num404++;
					}
				}
			}
			MasterRankMatchClass[] array203 = masterDataAll.rankMatchClass;
			if (array203 != null)
			{
				rankMatchClass = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass>(array203.Length);
				MasterRankMatchClass[] array204 = masterDataAll.rankMatchClass;
				if (array204.Length >= 1)
				{
					long num405 = 0L;
					int num406 = 0;
					while (true)
					{
						MasterRankMatchClass masterRankMatchClass = array204[(nint)num405];
						if (!rankMatchClass.ContainsKey(masterRankMatchClass.id))
						{
							rankMatchClass.Add(masterRankMatchClass.id, masterRankMatchClass);
						}
						rankMatchClass[masterRankMatchClass.id] = masterRankMatchClass;
						if (num406 + 1 >= array204.Length)
						{
							break;
						}
						num405 = (uint)(num406 + 1);
						num406++;
					}
				}
			}
			MasterRankMatchSeason[] array205 = masterDataAll.rankMatchSeason;
			if (array205 != null)
			{
				rankMatchSeason = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>(array205.Length);
				MasterRankMatchSeason[] array206 = masterDataAll.rankMatchSeason;
				if (array206.Length >= 1)
				{
					long num407 = 0L;
					int num408 = 0;
					while (true)
					{
						MasterRankMatchSeason masterRankMatchSeason = array206[(nint)num407];
						if (!rankMatchSeason.ContainsKey(masterRankMatchSeason.id))
						{
							rankMatchSeason.Add(masterRankMatchSeason.id, masterRankMatchSeason);
						}
						rankMatchSeason[masterRankMatchSeason.id] = masterRankMatchSeason;
						if (num408 + 1 >= array206.Length)
						{
							break;
						}
						num407 = (uint)(num408 + 1);
						num408++;
					}
				}
			}
			MasterRankMatchTierBonusPoint[] array207 = masterDataAll.rankMatchTierBonusPoints;
			if (array207 != null)
			{
				rankMatchTierBonusPoints = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint>(array207.Length);
				MasterRankMatchTierBonusPoint[] array208 = masterDataAll.rankMatchTierBonusPoints;
				if (array208.Length >= 1)
				{
					long num409 = 0L;
					int num410 = 0;
					while (true)
					{
						MasterRankMatchTierBonusPoint masterRankMatchTierBonusPoint = array208[(nint)num409];
						if (!rankMatchTierBonusPoints.ContainsKey(masterRankMatchTierBonusPoint.rankMatchTierId))
						{
							rankMatchTierBonusPoints.Add(masterRankMatchTierBonusPoint.rankMatchTierId, masterRankMatchTierBonusPoint);
						}
						rankMatchTierBonusPoints[masterRankMatchTierBonusPoint.rankMatchTierId] = masterRankMatchTierBonusPoint;
						if (num410 + 1 >= array208.Length)
						{
							break;
						}
						num409 = (uint)(num410 + 1);
						num410++;
					}
				}
			}
			if (masterDataAll.rankMatchSeason != null)
			{
				rankMatchSeasonTierMusicPlayLevels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>();
				MasterRankMatchSeason[] array209 = masterDataAll.rankMatchSeason;
				if (array209.Length >= 1)
				{
					long num411 = 0L;
					int num412 = 0;
					while (true)
					{
						MasterRankMatchSeasonTierMusicPlayLevels[] array210 = array209[(nint)num411].rankMatchSeasonTierMusicPlayLevels;
						if (array210 != null && array210.Length >= 1)
						{
							long num413 = 0L;
							int num414 = 0;
							while (true)
							{
								MasterRankMatchSeasonTierMusicPlayLevels masterRankMatchSeasonTierMusicPlayLevels = array210[(nint)num413];
								if (!rankMatchSeasonTierMusicPlayLevels.ContainsKey(masterRankMatchSeasonTierMusicPlayLevels.id))
								{
									rankMatchSeasonTierMusicPlayLevels.Add(masterRankMatchSeasonTierMusicPlayLevels.id, masterRankMatchSeasonTierMusicPlayLevels);
								}
								if (num414 + 1 >= array210.Length)
								{
									break;
								}
								num413++;
								num414++;
							}
						}
						if (num412 + 1 >= array209.Length)
						{
							break;
						}
						num411 = (uint)(num412 + 1);
						num412++;
					}
				}
			}
			MasterMusicAssetVariant[] array211 = masterDataAll.musicAssetVariants;
			if (array211 != null)
			{
				musicAssetVariants = array211;
			}
			global::Sekai.ApiData.MasterMusicCategory[] array212 = masterDataAll.musicCategories;
			if (array212 != null)
			{
				musicCategories = array212;
			}
			MasterMusicOriginal[] array213 = masterDataAll.musicOriginals;
			if (array213 != null)
			{
				musicOriginals = array213;
			}
			MasterLimitedTitleScreen[] array214 = masterDataAll.limitedTitleScreens;
			if (array214 != null)
			{
				limitedTitleScreens = array214;
			}
			MasterCharacterMissionV2[] characterMissionV2s = masterDataAll.characterMissionV2s;
			if (characterMissionV2s != null)
			{
				characterMissionV2Map = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2>(characterMissionV2s.Length);
				MasterCharacterMissionV2[] characterMissionV2s2 = masterDataAll.characterMissionV2s;
				if (characterMissionV2s2.Length >= 1)
				{
					long num415 = 0L;
					int num416 = 0;
					while (true)
					{
						MasterCharacterMissionV2 masterCharacterMissionV = characterMissionV2s2[(nint)num415];
						bool flag3 = characterMissionV2Map.ContainsKey(masterCharacterMissionV.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2> dictionary11 = characterMissionV2Map;
						int id3 = masterCharacterMissionV.id;
						if (flag3)
						{
							dictionary11[id3] = masterCharacterMissionV;
						}
						else
						{
							dictionary11.Add(id3, masterCharacterMissionV);
						}
						if (num416 + 1 >= characterMissionV2s2.Length)
						{
							break;
						}
						num415 = (uint)(num416 + 1);
						num416++;
					}
				}
			}
			MasterCharacterMissionV2Ex[] characterMissionV2Exs = masterDataAll.characterMissionV2Exs;
			if (characterMissionV2Exs != null)
			{
				characterMissionV2ExMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2Ex>(characterMissionV2Exs.Length);
				MasterCharacterMissionV2Ex[] characterMissionV2Exs2 = masterDataAll.characterMissionV2Exs;
				if (characterMissionV2Exs2.Length >= 1)
				{
					long num417 = 0L;
					int num418 = 0;
					while (true)
					{
						MasterCharacterMissionV2Ex masterCharacterMissionV2Ex = characterMissionV2Exs2[(nint)num417];
						bool flag4 = characterMissionV2ExMap.ContainsKey(masterCharacterMissionV2Ex.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2Ex> dictionary12 = characterMissionV2ExMap;
						int id4 = masterCharacterMissionV2Ex.id;
						if (flag4)
						{
							dictionary12[id4] = masterCharacterMissionV2Ex;
						}
						else
						{
							dictionary12.Add(id4, masterCharacterMissionV2Ex);
						}
						if (num418 + 1 >= characterMissionV2Exs2.Length)
						{
							break;
						}
						num417 = (uint)(num418 + 1);
						num418++;
					}
				}
			}
			MasterCharacterMissionV2ParameterGroup[] characterMissionV2ParameterGroups = masterDataAll.characterMissionV2ParameterGroups;
			if (characterMissionV2ParameterGroups != null)
			{
				characterMissionV2ParameterGroupMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>>(characterMissionV2ParameterGroups.Length);
				MasterCharacterMissionV2ParameterGroup[] characterMissionV2ParameterGroups2 = masterDataAll.characterMissionV2ParameterGroups;
				if (characterMissionV2ParameterGroups2.Length >= 1)
				{
					long num419 = 0L;
					int num420 = 0;
					while (true)
					{
						MasterCharacterMissionV2ParameterGroup masterCharacterMissionV2ParameterGroup = characterMissionV2ParameterGroups2[(nint)num419];
						if (characterMissionV2ParameterGroupMap.ContainsKey(masterCharacterMissionV2ParameterGroup.id))
						{
							characterMissionV2ParameterGroupMap[masterCharacterMissionV2ParameterGroup.id].Add(masterCharacterMissionV2ParameterGroup);
						}
						else
						{
							global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup> list17 = new global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>();
							list17.Add(masterCharacterMissionV2ParameterGroup);
							characterMissionV2ParameterGroupMap.Add(masterCharacterMissionV2ParameterGroup.id, list17);
						}
						if (num420 + 1 >= characterMissionV2ParameterGroups2.Length)
						{
							break;
						}
						num419 = (uint)(num420 + 1);
						num420++;
					}
				}
			}
			MasterCharacterMissionV2AreaItem[] characterMissionV2AreaItems = masterDataAll.characterMissionV2AreaItems;
			if (characterMissionV2AreaItems != null)
			{
				characterMissionV2AreaItemMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2AreaItem>(characterMissionV2AreaItems.Length);
				MasterCharacterMissionV2AreaItem[] characterMissionV2AreaItems2 = masterDataAll.characterMissionV2AreaItems;
				if (characterMissionV2AreaItems2.Length >= 1)
				{
					long num421 = 0L;
					int num422 = 0;
					while (true)
					{
						MasterCharacterMissionV2AreaItem masterCharacterMissionV2AreaItem = characterMissionV2AreaItems2[(nint)num421];
						bool flag5 = characterMissionV2AreaItemMap.ContainsKey(masterCharacterMissionV2AreaItem.areaItemId);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2AreaItem> dictionary13 = characterMissionV2AreaItemMap;
						int areaItemId = masterCharacterMissionV2AreaItem.areaItemId;
						if (flag5)
						{
							dictionary13[areaItemId] = masterCharacterMissionV2AreaItem;
						}
						else
						{
							dictionary13.Add(areaItemId, masterCharacterMissionV2AreaItem);
						}
						if (num422 + 1 >= characterMissionV2AreaItems2.Length)
						{
							break;
						}
						num421 = (uint)(num422 + 1);
						num422++;
					}
				}
			}
			MasterPaidVirtualLive[] paidVirtualLives = masterDataAll.paidVirtualLives;
			if (paidVirtualLives != null)
			{
				paidVirtualLiveMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive>(paidVirtualLives.Length);
				MasterPaidVirtualLive[] paidVirtualLives2 = masterDataAll.paidVirtualLives;
				if (paidVirtualLives2.Length >= 1)
				{
					long num423 = 0L;
					int num424 = 0;
					while (true)
					{
						MasterPaidVirtualLive masterPaidVirtualLive = paidVirtualLives2[(nint)num423];
						bool flag6 = paidVirtualLiveMap.ContainsKey(masterPaidVirtualLive.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive> dictionary14 = paidVirtualLiveMap;
						int id5 = masterPaidVirtualLive.id;
						if (flag6)
						{
							dictionary14[id5] = masterPaidVirtualLive;
						}
						else
						{
							dictionary14.Add(id5, masterPaidVirtualLive);
						}
						if (num424 + 1 >= paidVirtualLives2.Length)
						{
							break;
						}
						num423 = (uint)(num424 + 1);
						num424++;
					}
				}
			}
			MasterStreamingLiveArchive[] array215 = masterDataAll.streamingLiveArchives;
			if (array215 != null)
			{
				streamingLiveArchives = array215;
			}
			MasterPaidVirtualLiveShopItem[] array216 = masterDataAll.paidVirtualLiveShopItems;
			if (array216 != null)
			{
				paidVirtualLiveShopItems = array216;
			}
			MasterStreamingLiveCategory[] array217 = masterDataAll.streamingLiveCategory;
			if (array217 != null)
			{
				streamingLiveCategory = array217;
			}
			MasterPaidVirtualLiveShopItemGroup[] array218 = masterDataAll.paidVirtualLiveShopItemGroups;
			if (array218 != null)
			{
				paidVirtualLiveShopItemGroups = array218;
			}
			global::Sekai.ApiData.MasterWorldBloom[] array219 = masterDataAll.worldBlooms;
			if (array219 != null)
			{
				worldBlooms = array219;
			}
			global::Sekai.ApiData.MasterLimitedTimeMusic[] array220 = masterDataAll.limitedTimeMusics;
			if (array220 != null)
			{
				limitedTimeMusics = array220;
			}
			MasterMusicAssetVariant[] array221 = masterDataAll.musicAssetVariants;
			if (array221 != null)
			{
				musicAssetVariants = array221;
			}
			global::Sekai.ApiData.MasterMusicCategory[] array222 = masterDataAll.musicCategories;
			if (array222 != null)
			{
				musicCategories = array222;
			}
			MasterMusicOriginal[] array223 = masterDataAll.musicOriginals;
			if (array223 != null)
			{
				musicOriginals = array223;
			}
			MasterLimitedTitleScreen[] array224 = masterDataAll.limitedTitleScreens;
			if (array224 != null)
			{
				limitedTitleScreens = array224;
			}
			MasterClientConfig[] array225 = masterDataAll.clientConfigs;
			if (array225 != null)
			{
				clientConfigs = array225;
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixture[] array226 = masterDataAll.mysekaiSystemFixtures;
			if (array226 != null)
			{
				mysekaiSystemFixtures = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixture>(array226.Length);
				global::Sekai.ApiData.MasterMysekaiSystemFixture[] array227 = masterDataAll.mysekaiSystemFixtures;
				if (array227.Length >= 1)
				{
					long num425 = 0L;
					int num426 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiSystemFixture masterMysekaiSystemFixture = array227[(nint)num425];
						bool flag7 = mysekaiSystemFixtures.ContainsKey(masterMysekaiSystemFixture.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixture> dictionary15 = mysekaiSystemFixtures;
						int id6 = masterMysekaiSystemFixture.id;
						if (flag7)
						{
							dictionary15[id6] = masterMysekaiSystemFixture;
						}
						else
						{
							dictionary15.Add(id6, masterMysekaiSystemFixture);
						}
						if (num426 + 1 >= array227.Length)
						{
							break;
						}
						num425 = (uint)(num426 + 1);
						num426++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon[] array228 = masterDataAll.mysekaiSystemFixtureTypeIcons;
			if (array228 != null)
			{
				mysekaiSystemFixtureTypeIcons = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon>(array228.Length);
				global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon[] array229 = masterDataAll.mysekaiSystemFixtureTypeIcons;
				if (array229.Length >= 1)
				{
					long num427 = 0L;
					int num428 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon masterMysekaiSystemFixtureTypeIcon = array229[(nint)num427];
						bool flag8 = mysekaiSystemFixtureTypeIcons.ContainsKey(masterMysekaiSystemFixtureTypeIcon.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon> dictionary16 = mysekaiSystemFixtureTypeIcons;
						int id7 = masterMysekaiSystemFixtureTypeIcon.id;
						if (flag8)
						{
							dictionary16[id7] = masterMysekaiSystemFixtureTypeIcon;
						}
						else
						{
							dictionary16.Add(id7, masterMysekaiSystemFixtureTypeIcon);
						}
						if (num428 + 1 >= array229.Length)
						{
							break;
						}
						num427 = (uint)(num428 + 1);
						num428++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixture[] array230 = masterDataAll.mysekaiFixtures;
			if (array230 != null)
			{
				mysekaiFixtures = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixture>(array230.Length);
				global::Sekai.ApiData.MasterMysekaiFixture[] array231 = masterDataAll.mysekaiFixtures;
				if (array231.Length >= 1)
				{
					long num429 = 0L;
					int num430 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture = array231[(nint)num429];
						bool flag9 = mysekaiFixtures.ContainsKey(masterMysekaiFixture.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixture> dictionary17 = mysekaiFixtures;
						int id8 = masterMysekaiFixture.id;
						if (flag9)
						{
							dictionary17[id8] = masterMysekaiFixture;
						}
						else
						{
							dictionary17.Add(id8, masterMysekaiFixture);
						}
						if (num430 + 1 >= array231.Length)
						{
							break;
						}
						num429 = (uint)(num430 + 1);
						num430++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCustomFixture[] array232 = masterDataAll.mysekaiCustomFixtures;
			if (array232 != null)
			{
				mysekaiCustomFixtures = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCustomFixture>(array232.Length);
				global::Sekai.ApiData.MasterMysekaiCustomFixture[] array233 = masterDataAll.mysekaiCustomFixtures;
				if (array233.Length >= 1)
				{
					long num431 = 0L;
					int num432 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = array233[(nint)num431];
						mysekaiCustomFixtures.Add(masterMysekaiCustomFixture.id, masterMysekaiCustomFixture);
						if (num432 + 1 >= array233.Length)
						{
							break;
						}
						num431 = (uint)(num432 + 1);
						num432++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixturePlant[] array234 = masterDataAll.mysekaiFixturePlants;
			if (array234 != null)
			{
				mysekaiFixturePlants = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlant>(array234.Length);
				global::Sekai.ApiData.MasterMysekaiFixturePlant[] array235 = masterDataAll.mysekaiFixturePlants;
				if (array235.Length >= 1)
				{
					long num433 = 0L;
					int num434 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixturePlant masterMysekaiFixturePlant = array235[(nint)num433];
						mysekaiFixturePlants.Add(masterMysekaiFixturePlant.id, masterMysekaiFixturePlant);
						if (num434 + 1 >= array235.Length)
						{
							break;
						}
						num433 = (uint)(num434 + 1);
						num434++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixtureTag[] array236 = masterDataAll.mysekaiFixtureTags;
			if (array236 != null)
			{
				mysekaiFixtureTags = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag>(array236.Length);
				global::Sekai.ApiData.MasterMysekaiFixtureTag[] array237 = masterDataAll.mysekaiFixtureTags;
				if (array237.Length >= 1)
				{
					long num435 = 0L;
					int num436 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixtureTag masterMysekaiFixtureTag = array237[(nint)num435];
						bool flag10 = mysekaiFixtureTags.ContainsKey(masterMysekaiFixtureTag.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag> dictionary18 = mysekaiFixtureTags;
						int id9 = masterMysekaiFixtureTag.id;
						if (flag10)
						{
							dictionary18[id9] = masterMysekaiFixtureTag;
						}
						else
						{
							dictionary18.Add(id9, masterMysekaiFixtureTag);
						}
						if (num436 + 1 >= array237.Length)
						{
							break;
						}
						num435 = (uint)(num436 + 1);
						num436++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixtureTagGroup[] array238 = masterDataAll.mysekaiFixtureTagGroups;
			if (array238 != null)
			{
				mysekaiFixtureTagGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup>(array238.Length);
				global::Sekai.ApiData.MasterMysekaiFixtureTagGroup[] array239 = masterDataAll.mysekaiFixtureTagGroups;
				if (array239.Length >= 1)
				{
					long num437 = 0L;
					int num438 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixtureTagGroup masterMysekaiFixtureTagGroup = array239[(nint)num437];
						bool flag11 = mysekaiFixtureTagGroups.ContainsKey(masterMysekaiFixtureTagGroup.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup> dictionary19 = mysekaiFixtureTagGroups;
						int id10 = masterMysekaiFixtureTagGroup.id;
						if (flag11)
						{
							dictionary19[id10] = masterMysekaiFixtureTagGroup;
						}
						else
						{
							dictionary19.Add(id10, masterMysekaiFixtureTagGroup);
						}
						if (num438 + 1 >= array239.Length)
						{
							break;
						}
						num437 = (uint)(num438 + 1);
						num438++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixtureTabView[] array240 = masterDataAll.mysekaiFixtureTabViews;
			if (array240 != null)
			{
				mysekaiFixtureTabViews = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTabView>(array240.Length);
				global::Sekai.ApiData.MasterMysekaiFixtureTabView[] array241 = masterDataAll.mysekaiFixtureTabViews;
				if (array241.Length >= 1)
				{
					long num439 = 0L;
					int num440 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixtureTabView masterMysekaiFixtureTabView = array241[(nint)num439];
						bool flag12 = mysekaiFixtureTabViews.ContainsKey(masterMysekaiFixtureTabView.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTabView> dictionary20 = mysekaiFixtureTabViews;
						int id11 = masterMysekaiFixtureTabView.id;
						if (flag12)
						{
							dictionary20[id11] = masterMysekaiFixtureTabView;
						}
						else
						{
							dictionary20.Add(id11, masterMysekaiFixtureTabView);
						}
						if (num440 + 1 >= array241.Length)
						{
							break;
						}
						num439 = (uint)(num440 + 1);
						num440++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixtureMainGenre[] array242 = masterDataAll.mysekaiFixtureMainGenres;
			if (array242 != null)
			{
				mysekaiFixtureMainGenres = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureMainGenre>(array242.Length);
				global::Sekai.ApiData.MasterMysekaiFixtureMainGenre[] array243 = masterDataAll.mysekaiFixtureMainGenres;
				if (array243.Length >= 1)
				{
					long num441 = 0L;
					int num442 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixtureMainGenre masterMysekaiFixtureMainGenre = array243[(nint)num441];
						bool flag13 = mysekaiFixtureMainGenres.ContainsKey(masterMysekaiFixtureMainGenre.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureMainGenre> dictionary21 = mysekaiFixtureMainGenres;
						int id12 = masterMysekaiFixtureMainGenre.id;
						if (flag13)
						{
							dictionary21[id12] = masterMysekaiFixtureMainGenre;
						}
						else
						{
							dictionary21.Add(id12, masterMysekaiFixtureMainGenre);
						}
						if (num442 + 1 >= array243.Length)
						{
							break;
						}
						num441 = (uint)(num442 + 1);
						num442++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixtureSubGenre[] array244 = masterDataAll.mysekaiFixtureSubGenres;
			if (array244 != null)
			{
				mysekaiFixtureSubGenres = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureSubGenre>(array244.Length);
				global::Sekai.ApiData.MasterMysekaiFixtureSubGenre[] array245 = masterDataAll.mysekaiFixtureSubGenres;
				if (array245.Length >= 1)
				{
					long num443 = 0L;
					int num444 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixtureSubGenre masterMysekaiFixtureSubGenre = array245[(nint)num443];
						bool flag14 = mysekaiFixtureSubGenres.ContainsKey(masterMysekaiFixtureSubGenre.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureSubGenre> dictionary22 = mysekaiFixtureSubGenres;
						int id13 = masterMysekaiFixtureSubGenre.id;
						if (flag14)
						{
							dictionary22[id13] = masterMysekaiFixtureSubGenre;
						}
						else
						{
							dictionary22.Add(id13, masterMysekaiFixtureSubGenre);
						}
						if (num444 + 1 >= array245.Length)
						{
							break;
						}
						num443 = (uint)(num444 + 1);
						num444++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline[] array246 = masterDataAll.mysekaiFixturePlayerTimelines;
			if (array246 != null)
			{
				mysekaiFixturePlayerTimelines = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline>(array246.Length);
				global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline[] array247 = masterDataAll.mysekaiFixturePlayerTimelines;
				if (array247.Length >= 1)
				{
					long num445 = 0L;
					int num446 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline masterMysekaiFixturePlayerTimeline = array247[(nint)num445];
						bool flag15 = mysekaiFixturePlayerTimelines.ContainsKey(masterMysekaiFixturePlayerTimeline.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline> dictionary23 = mysekaiFixturePlayerTimelines;
						int id14 = masterMysekaiFixturePlayerTimeline.id;
						if (flag15)
						{
							dictionary23[id14] = masterMysekaiFixturePlayerTimeline;
						}
						else
						{
							dictionary23.Add(id14, masterMysekaiFixturePlayerTimeline);
						}
						if (num446 + 1 >= array247.Length)
						{
							break;
						}
						num445 = (uint)(num446 + 1);
						num446++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[] array248 = masterDataAll.mysekaiSiteMysekaiPhenomenaSounds;
			if (array248 != null)
			{
				mysekaiSiteMysekaiPhenomenaSounds = array248;
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout[] array249 = masterDataAll.mysekaiCharacterTalkTweetAfterEditHousingLayouts;
			if (array249 != null)
			{
				mysekaiCharacterTalkTweetAfterEditHousingLayouts = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout>(array249.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout[] array250 = masterDataAll.mysekaiCharacterTalkTweetAfterEditHousingLayouts;
				if (array250.Length >= 1)
				{
					long num447 = 0L;
					int num448 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout masterMysekaiCharacterTalkTweetAfterEditHousingLayout = array250[(nint)num447];
						bool flag16 = mysekaiCharacterTalkTweetAfterEditHousingLayouts.ContainsKey(masterMysekaiCharacterTalkTweetAfterEditHousingLayout.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout> dictionary24 = mysekaiCharacterTalkTweetAfterEditHousingLayouts;
						int id15 = masterMysekaiCharacterTalkTweetAfterEditHousingLayout.id;
						if (flag16)
						{
							dictionary24[id15] = masterMysekaiCharacterTalkTweetAfterEditHousingLayout;
						}
						else
						{
							dictionary24.Add(id15, masterMysekaiCharacterTalkTweetAfterEditHousingLayout);
						}
						if (num448 + 1 >= array250.Length)
						{
							break;
						}
						num447 = (uint)(num448 + 1);
						num448++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication[] array251 = masterDataAll.mysekaiFixtureTogetherCommunications;
			if (array251 != null)
			{
				mysekaiFixtureTogetherCommunications = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication>(array251.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication[] array252 = masterDataAll.mysekaiFixtureTogetherCommunications;
				if (array252.Length >= 1)
				{
					long num449 = 0L;
					int num450 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication masterMysekaiCharacterTalkFixtureTogetherCommunication = array252[(nint)num449];
						bool flag17 = mysekaiFixtureTogetherCommunications.ContainsKey(masterMysekaiCharacterTalkFixtureTogetherCommunication.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication> dictionary25 = mysekaiFixtureTogetherCommunications;
						int id16 = masterMysekaiCharacterTalkFixtureTogetherCommunication.id;
						if (flag17)
						{
							dictionary25[id16] = masterMysekaiCharacterTalkFixtureTogetherCommunication;
						}
						else
						{
							dictionary25.Add(id16, masterMysekaiCharacterTalkFixtureTogetherCommunication);
						}
						if (num450 + 1 >= array252.Length)
						{
							break;
						}
						num449 = (uint)(num450 + 1);
						num450++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiItemTab[] array253 = masterDataAll.mysekaiItemTabs;
			if (array253 != null)
			{
				mysekaiItemTabs = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItemTab>(array253.Length);
				global::Sekai.ApiData.MasterMysekaiItemTab[] array254 = masterDataAll.mysekaiItemTabs;
				if (array254.Length >= 1)
				{
					long num451 = 0L;
					int num452 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiItemTab masterMysekaiItemTab = array254[(nint)num451];
						bool flag18 = mysekaiItemTabs.ContainsKey(masterMysekaiItemTab.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItemTab> dictionary26 = mysekaiItemTabs;
						int id17 = masterMysekaiItemTab.id;
						if (flag18)
						{
							dictionary26[id17] = masterMysekaiItemTab;
						}
						else
						{
							dictionary26.Add(id17, masterMysekaiItemTab);
						}
						if (num452 + 1 >= array254.Length)
						{
							break;
						}
						num451 = (uint)(num452 + 1);
						num452++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiMaterialTab[] array255 = masterDataAll.mysekaiMaterialTabs;
			if (array255 != null)
			{
				mysekaiMaterialTabs = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialTab>(array255.Length);
				global::Sekai.ApiData.MasterMysekaiMaterialTab[] array256 = masterDataAll.mysekaiMaterialTabs;
				if (array256.Length >= 1)
				{
					long num453 = 0L;
					int num454 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiMaterialTab masterMysekaiMaterialTab = array256[(nint)num453];
						bool flag19 = mysekaiMaterialTabs.ContainsKey(masterMysekaiMaterialTab.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialTab> dictionary27 = mysekaiMaterialTabs;
						int id18 = masterMysekaiMaterialTab.id;
						if (flag19)
						{
							dictionary27[id18] = masterMysekaiMaterialTab;
						}
						else
						{
							dictionary27.Add(id18, masterMysekaiMaterialTab);
						}
						if (num454 + 1 >= array256.Length)
						{
							break;
						}
						num453 = (uint)(num454 + 1);
						num454++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiToolTab[] array257 = masterDataAll.mysekaiToolTabs;
			if (array257 != null)
			{
				mysekaiToolTabs = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiToolTab>(array257.Length);
				global::Sekai.ApiData.MasterMysekaiToolTab[] array258 = masterDataAll.mysekaiToolTabs;
				if (array258.Length >= 1)
				{
					long num455 = 0L;
					int num456 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiToolTab masterMysekaiToolTab = array258[(nint)num455];
						bool flag20 = mysekaiToolTabs.ContainsKey(masterMysekaiToolTab.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiToolTab> dictionary28 = mysekaiToolTabs;
						int id19 = masterMysekaiToolTab.id;
						if (flag20)
						{
							dictionary28[id19] = masterMysekaiToolTab;
						}
						else
						{
							dictionary28.Add(id19, masterMysekaiToolTab);
						}
						if (num456 + 1 >= array258.Length)
						{
							break;
						}
						num455 = (uint)(num456 + 1);
						num456++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[] array259 = masterDataAll.mysekaiReleaseConditionIcons;
			if (array259 != null)
			{
				mysekaiReleaseConditionIcons = array259;
			}
			global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[] array260 = masterDataAll.mysekaiRefreshTimePeriods;
			if (array260 != null)
			{
				mysekaiRefreshTimePeriods = array260;
			}
			global::Sekai.ApiData.MasterMysekaiRankRelease[] array261 = masterDataAll.mysekaiRankReleases;
			if (array261 != null)
			{
				mysekaiRankReleases = array261;
			}
			global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[] array262 = masterDataAll.mysekaiFixturePutLimitLevels;
			if (array262 != null)
			{
				mysekaiFixturePutLimitLevels = array262;
			}
			global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[] array263 = masterDataAll.mysekaiSiteHarvestFixtures;
			if (array263 != null)
			{
				mysekaiSiteHarvestFixtures = array263;
			}
			global::Sekai.ApiData.MasterMysekaiStamina[] array264 = masterDataAll.mysekaiStaminas;
			if (array264 != null)
			{
				mysekaiStaminas = array264;
			}
			global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery = masterDataAll.mysekaiStaminaRecovery;
			if (masterMysekaiStaminaRecovery != null)
			{
				mysekaiStaminaRecovery = masterMysekaiStaminaRecovery;
			}
			global::Sekai.ApiData.MasterMysekaiMaterial[] array265 = masterDataAll.mysekaiMaterials;
			if (array265 != null)
			{
				mysekaiMaterials = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterial>(array265.Length);
				global::Sekai.ApiData.MasterMysekaiMaterial[] array266 = masterDataAll.mysekaiMaterials;
				if (array266.Length >= 1)
				{
					long num457 = 0L;
					int num458 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = array266[(nint)num457];
						bool flag21 = mysekaiMaterials.ContainsKey(masterMysekaiMaterial.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterial> dictionary29 = mysekaiMaterials;
						int id20 = masterMysekaiMaterial.id;
						if (flag21)
						{
							dictionary29[id20] = masterMysekaiMaterial;
						}
						else
						{
							dictionary29.Add(id20, masterMysekaiMaterial);
						}
						if (num458 + 1 >= array266.Length)
						{
							break;
						}
						num457 = (uint)(num458 + 1);
						num458++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiSite[] array267 = masterDataAll.mysekaiSites;
			if (array267 != null)
			{
				mysekaiSites = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSite>(array267.Length);
				global::Sekai.ApiData.MasterMysekaiSite[] array268 = masterDataAll.mysekaiSites;
				if (array268.Length >= 1)
				{
					long num459 = 0L;
					int num460 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = array268[(nint)num459];
						bool flag22 = mysekaiSites.ContainsKey(masterMysekaiSite.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSite> dictionary30 = mysekaiSites;
						int id21 = masterMysekaiSite.id;
						if (flag22)
						{
							dictionary30[id21] = masterMysekaiSite;
						}
						else
						{
							dictionary30.Add(id21, masterMysekaiSite);
						}
						if (num460 + 1 >= array268.Length)
						{
							break;
						}
						num459 = (uint)(num460 + 1);
						num460++;
					}
				}
			}
			if (!masterDataAll.mysekaiSiteLayouts.IsNullOrEmpty())
			{
				mysekaiSiteLayouts = masterDataAll.mysekaiSiteLayouts;
			}
			if (!masterDataAll.mysekaiSiteLevels.IsNullOrEmpty())
			{
				mysekaiSiteLevels = masterDataAll.mysekaiSiteLevels;
			}
			if (!masterDataAll.mysekaiSiteGroups.IsNullOrEmpty())
			{
				mysekaiSiteGroups = masterDataAll.mysekaiSiteGroups;
			}
			if (!masterDataAll.mysekaiSiteBgms.IsNullOrEmpty())
			{
				mysekaiSiteBgms = masterDataAll.mysekaiSiteBgms;
			}
			global::Sekai.ApiData.MasterMysekaiPhenomena[] array269 = masterDataAll.mysekaiPhenomenas;
			if (array269 != null)
			{
				mysekaiPhenomenas = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomena>(array269.Length);
				global::Sekai.ApiData.MasterMysekaiPhenomena[] array270 = masterDataAll.mysekaiPhenomenas;
				if (array270.Length >= 1)
				{
					long num461 = 0L;
					int num462 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiPhenomena masterMysekaiPhenomena = array270[(nint)num461];
						bool flag23 = mysekaiPhenomenas.ContainsKey(masterMysekaiPhenomena.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomena> dictionary31 = mysekaiPhenomenas;
						int id22 = masterMysekaiPhenomena.id;
						if (flag23)
						{
							dictionary31[id22] = masterMysekaiPhenomena;
						}
						else
						{
							dictionary31.Add(id22, masterMysekaiPhenomena);
						}
						if (num462 + 1 >= array270.Length)
						{
							break;
						}
						num461 = (uint)(num462 + 1);
						num462++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor[] array271 = masterDataAll.mysekaiPhenomenaBackgroundColors;
			if (array271 != null)
			{
				mysekaiPhenomenaBackgroundColors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor>(array271.Length);
				global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor[] array272 = masterDataAll.mysekaiPhenomenaBackgroundColors;
				if (array272.Length >= 1)
				{
					long num463 = 0L;
					int num464 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor masterMysekaiPhenomenaBackgroundColor = array272[(nint)num463];
						mysekaiPhenomenaBackgroundColors[masterMysekaiPhenomenaBackgroundColor.id] = masterMysekaiPhenomenaBackgroundColor;
						if (num464 + 1 >= array272.Length)
						{
							break;
						}
						num463 = (uint)(num464 + 1);
						num464++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiPhenomenaGroup[] array273 = masterDataAll.mysekaiPhenomenaGroups;
			if (array273 != null)
			{
				mysekaiPhenomenaGroups = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>>(array273.Length);
				global::Sekai.ApiData.MasterMysekaiPhenomenaGroup[] array274 = masterDataAll.mysekaiPhenomenaGroups;
				if (array274.Length >= 1)
				{
					long num465 = 0L;
					int num466 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiPhenomenaGroup masterMysekaiPhenomenaGroup = array274[(nint)num465];
						if (!mysekaiPhenomenaGroups.ContainsKey(masterMysekaiPhenomenaGroup.groupId))
						{
							mysekaiPhenomenaGroups.Add(masterMysekaiPhenomenaGroup.groupId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>());
						}
						mysekaiPhenomenaGroups[masterMysekaiPhenomenaGroup.groupId].Add(masterMysekaiPhenomenaGroup);
						if (num466 + 1 >= array274.Length)
						{
							break;
						}
						num465 = (uint)(num466 + 1);
						num466++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiPhenomenaBgm[] array275 = masterDataAll.mysekaiPhenomenaBgms;
			if (array275 != null)
			{
				mysekaiPhenomenaBgms = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBgm>(array275.Length);
				global::Sekai.ApiData.MasterMysekaiPhenomenaBgm[] array276 = masterDataAll.mysekaiPhenomenaBgms;
				if (array276.Length >= 1)
				{
					long num467 = 0L;
					int num468 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiPhenomenaBgm masterMysekaiPhenomenaBgm = array276[(nint)num467];
						bool flag24 = mysekaiPhenomenaBgms.ContainsKey(masterMysekaiPhenomenaBgm.mysekaiPhenomenaId);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBgm> dictionary32 = mysekaiPhenomenaBgms;
						int mysekaiPhenomenaId = masterMysekaiPhenomenaBgm.mysekaiPhenomenaId;
						if (flag24)
						{
							dictionary32[mysekaiPhenomenaId] = masterMysekaiPhenomenaBgm;
						}
						else
						{
							dictionary32.Add(mysekaiPhenomenaId, masterMysekaiPhenomenaBgm);
						}
						if (num468 + 1 >= array276.Length)
						{
							break;
						}
						num467 = (uint)(num468 + 1);
						num468++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixturePutSound[] array277 = masterDataAll.mysekaiFixturePutSounds;
			if (array277 != null)
			{
				mysekaiFixturePutSounds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePutSound>(array277.Length);
				global::Sekai.ApiData.MasterMysekaiFixturePutSound[] array278 = masterDataAll.mysekaiFixturePutSounds;
				if (array278.Length >= 1)
				{
					long num469 = 0L;
					int num470 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixturePutSound masterMysekaiFixturePutSound = array278[(nint)num469];
						bool flag25 = mysekaiFixturePutSounds.ContainsKey(masterMysekaiFixturePutSound.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePutSound> dictionary33 = mysekaiFixturePutSounds;
						int id23 = masterMysekaiFixturePutSound.id;
						if (flag25)
						{
							dictionary33[id23] = masterMysekaiFixturePutSound;
						}
						else
						{
							dictionary33.Add(id23, masterMysekaiFixturePutSound);
						}
						if (num470 + 1 >= array278.Length)
						{
							break;
						}
						num469 = (uint)(num470 + 1);
						num470++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalk[] array279 = masterDataAll.mysekaiCharacterTalks;
			if (array279 != null)
			{
				mysekaiCharacterTalks = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk>(array279.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalk[] array280 = masterDataAll.mysekaiCharacterTalks;
				if (array280.Length >= 1)
				{
					long num471 = 0L;
					int num472 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = array280[(nint)num471];
						bool flag26 = mysekaiCharacterTalks.ContainsKey(masterMysekaiCharacterTalk.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk> dictionary34 = mysekaiCharacterTalks;
						int id24 = masterMysekaiCharacterTalk.id;
						if (flag26)
						{
							dictionary34[id24] = masterMysekaiCharacterTalk;
						}
						else
						{
							dictionary34.Add(id24, masterMysekaiCharacterTalk);
						}
						if (num472 + 1 >= array280.Length)
						{
							break;
						}
						num471 = (uint)(num472 + 1);
						num472++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiTutorialTalk[] array281 = masterDataAll.mysekaiTutorialTalks;
			if (array281 != null)
			{
				mysekaiTutorialTalks = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialTalk>(array281.Length);
				global::Sekai.ApiData.MasterMysekaiTutorialTalk[] array282 = masterDataAll.mysekaiTutorialTalks;
				if (array282.Length >= 1)
				{
					long num473 = 0L;
					int num474 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiTutorialTalk masterMysekaiTutorialTalk = array282[(nint)num473];
						bool flag27 = mysekaiTutorialTalks.ContainsKey(masterMysekaiTutorialTalk.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialTalk> dictionary35 = mysekaiTutorialTalks;
						int id25 = masterMysekaiTutorialTalk.id;
						if (flag27)
						{
							dictionary35[id25] = masterMysekaiTutorialTalk;
						}
						else
						{
							dictionary35.Add(id25, masterMysekaiTutorialTalk);
						}
						if (num474 + 1 >= array282.Length)
						{
							break;
						}
						num473 = (uint)(num474 + 1);
						num474++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiTutorialCutScene[] array283 = masterDataAll.mysekaiTutorialCutScenes;
			if (array283 != null)
			{
				mysekaiTutorialCutScenes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialCutScene>(array283.Length);
				global::Sekai.ApiData.MasterMysekaiTutorialCutScene[] array284 = masterDataAll.mysekaiTutorialCutScenes;
				if (array284.Length >= 1)
				{
					long num475 = 0L;
					int num476 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiTutorialCutScene masterMysekaiTutorialCutScene = array284[(nint)num475];
						bool flag28 = mysekaiTutorialCutScenes.ContainsKey(masterMysekaiTutorialCutScene.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialCutScene> dictionary36 = mysekaiTutorialCutScenes;
						int id26 = masterMysekaiTutorialCutScene.id;
						if (flag28)
						{
							dictionary36[id26] = masterMysekaiTutorialCutScene;
						}
						else
						{
							dictionary36.Add(id26, masterMysekaiTutorialCutScene);
						}
						if (num476 + 1 >= array284.Length)
						{
							break;
						}
						num475 = (uint)(num476 + 1);
						num476++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique[] array285 = masterDataAll.mysekaiTutorialMysekaiCharacterTalkFixtureUniques;
			if (array285 != null)
			{
				mysekaiTutorialMysekaiCharacterTalkFixtureUniques = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique>(array285.Length);
				global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique[] array286 = masterDataAll.mysekaiTutorialMysekaiCharacterTalkFixtureUniques;
				if (array286.Length >= 1)
				{
					long num477 = 0L;
					int num478 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique masterMysekaiTutorialMysekaiCharacterTalkFixtureUnique = array286[(nint)num477];
						bool flag29 = mysekaiTutorialMysekaiCharacterTalkFixtureUniques.ContainsKey(masterMysekaiTutorialMysekaiCharacterTalkFixtureUnique.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique> dictionary37 = mysekaiTutorialMysekaiCharacterTalkFixtureUniques;
						int id27 = masterMysekaiTutorialMysekaiCharacterTalkFixtureUnique.id;
						if (flag29)
						{
							dictionary37[id27] = masterMysekaiTutorialMysekaiCharacterTalkFixtureUnique;
						}
						else
						{
							dictionary37.Add(id27, masterMysekaiTutorialMysekaiCharacterTalkFixtureUnique);
						}
						if (num478 + 1 >= array286.Length)
						{
							break;
						}
						num477 = (uint)(num478 + 1);
						num478++;
					}
				}
			}
			if (masterDataAll.mysekaiCutScenes != null)
			{
				mysekaiCutScenes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCutScene>();
				global::Sekai.ApiData.MasterMysekaiCutScene[] array287 = masterDataAll.mysekaiCutScenes;
				if (array287.Length >= 1)
				{
					long num479 = 0L;
					int num480 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCutScene masterMysekaiCutScene = array287[(nint)num479];
						mysekaiCutScenes[masterMysekaiCutScene.id] = masterMysekaiCutScene;
						if (num480 + 1 >= array287.Length)
						{
							break;
						}
						num479 = (uint)(num480 + 1);
						num480++;
					}
				}
			}
			if (masterDataAll.mysekaiCharacterTalkTogetherCommunications != null)
			{
				mysekaiCharacterTalkTogetherCommunications = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication>();
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication[] array288 = masterDataAll.mysekaiCharacterTalkTogetherCommunications;
				if (array288.Length >= 1)
				{
					long num481 = 0L;
					int num482 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication masterMysekaiCharacterTalkTogetherCommunication = array288[(nint)num481];
						mysekaiCharacterTalkTogetherCommunications[masterMysekaiCharacterTalkTogetherCommunication.id] = masterMysekaiCharacterTalkTogetherCommunication;
						if (num482 + 1 >= array288.Length)
						{
							break;
						}
						num481 = (uint)(num482 + 1);
						num482++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion[] array289 = masterDataAll.mysekaiCharacterTalkMotions;
			if (array289 != null)
			{
				mysekaiCharacterTalkMotions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion>(array289.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion[] array290 = masterDataAll.mysekaiCharacterTalkMotions;
				if (array290.Length >= 1)
				{
					long num483 = 0L;
					int num484 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion = array290[(nint)num483];
						mysekaiCharacterTalkMotions[masterMysekaiCharacterTalkMotion.id] = masterMysekaiCharacterTalkMotion;
						if (num484 + 1 >= array290.Length)
						{
							break;
						}
						num483 = (uint)(num484 + 1);
						num484++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction[] array291 = masterDataAll.mysekaiCharacterTalkNoTalkMysekaiFixtureActions;
			if (array291 != null)
			{
				mysekaiCharacterTalkNoTalkMysekaiFixtureActions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction>(array291.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction[] array292 = masterDataAll.mysekaiCharacterTalkNoTalkMysekaiFixtureActions;
				if (array292.Length >= 1)
				{
					long num485 = 0L;
					int num486 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction = array292[(nint)num485];
						mysekaiCharacterTalkNoTalkMysekaiFixtureActions[masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction.id] = masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction;
						if (num486 + 1 >= array292.Length)
						{
							break;
						}
						num485 = (uint)(num486 + 1);
						num486++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint[] array293 = masterDataAll.mysekaiCharacterTalkActionPoints;
			if (array293 != null)
			{
				mysekaiCharacterTalkActionPoints = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint>(array293.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint[] array294 = masterDataAll.mysekaiCharacterTalkActionPoints;
				if (array294.Length >= 1)
				{
					long num487 = 0L;
					int num488 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint masterMysekaiCharacterTalkActionPoint = array294[(nint)num487];
						mysekaiCharacterTalkActionPoints[masterMysekaiCharacterTalkActionPoint.id] = masterMysekaiCharacterTalkActionPoint;
						if (num488 + 1 >= array294.Length)
						{
							break;
						}
						num487 = (uint)(num488 + 1);
						num488++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet[] array295 = masterDataAll.mysekaiCharacterTalkTweets;
			if (array295 != null)
			{
				mysekaiCharacterTalkTweets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet>(array295.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet[] array296 = masterDataAll.mysekaiCharacterTalkTweets;
				if (array296.Length >= 1)
				{
					long num489 = 0L;
					int num490 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = array296[(nint)num489];
						mysekaiCharacterTalkTweets[masterMysekaiCharacterTalkTweet.id] = masterMysekaiCharacterTalkTweet;
						if (num490 + 1 >= array296.Length)
						{
							break;
						}
						num489 = (uint)(num490 + 1);
						num490++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting[] array297 = masterDataAll.mysekaiCharacterTalkTweetGreetings;
			if (array297 != null)
			{
				mysekaiCharacterTalkTweetGreetings = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting>(array297.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting[] array298 = masterDataAll.mysekaiCharacterTalkTweetGreetings;
				if (array298.Length >= 1)
				{
					long num491 = 0L;
					int num492 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting masterMysekaiCharacterTalkTweetGreeting = array298[(nint)num491];
						mysekaiCharacterTalkTweetGreetings[masterMysekaiCharacterTalkTweetGreeting.id] = masterMysekaiCharacterTalkTweetGreeting;
						if (num492 + 1 >= array298.Length)
						{
							break;
						}
						num491 = (uint)(num492 + 1);
						num492++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue[] array299 = masterDataAll.mysekaiPhenomenaTimePeriodTypeIntValues;
			if (array299 != null)
			{
				mysekaiPhenomenaTimePeriodTypeIntValues = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue>(array299.Length);
				global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue[] array300 = masterDataAll.mysekaiPhenomenaTimePeriodTypeIntValues;
				if (array300.Length >= 1)
				{
					long num493 = 0L;
					int num494 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue masterMysekaiPhenomenaTimePeriodTypeIntValue = array300[(nint)num493];
						mysekaiPhenomenaTimePeriodTypeIntValues[masterMysekaiPhenomenaTimePeriodTypeIntValue.id] = masterMysekaiPhenomenaTimePeriodTypeIntValue;
						if (num494 + 1 >= array300.Length)
						{
							break;
						}
						num493 = (uint)(num494 + 1);
						num494++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition[] array301 = masterDataAll.mysekaiCharacterTalkTweetGreetingConditions;
			if (array301 != null)
			{
				mysekaiCharacterTalkTweetGreetingConditions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition>(array301.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition[] array302 = masterDataAll.mysekaiCharacterTalkTweetGreetingConditions;
				if (array302.Length >= 1)
				{
					long num495 = 0L;
					int num496 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition masterMysekaiCharacterTalkTweetGreetingCondition = array302[(nint)num495];
						mysekaiCharacterTalkTweetGreetingConditions[masterMysekaiCharacterTalkTweetGreetingCondition.id] = masterMysekaiCharacterTalkTweetGreetingCondition;
						if (num496 + 1 >= array302.Length)
						{
							break;
						}
						num495 = (uint)(num496 + 1);
						num496++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[] array303 = masterDataAll.mysekaiCharacterTalkTweetWithoutRelatedTalks;
			if (array303 != null)
			{
				mysekaiCharacterTalkTweetWithoutRelatedTalks = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk>(array303.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[] array304 = masterDataAll.mysekaiCharacterTalkTweetWithoutRelatedTalks;
				if (array304.Length >= 1)
				{
					long num497 = 0L;
					int num498 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk masterMysekaiCharacterTalkTweetWithoutRelatedTalk = array304[(nint)num497];
						mysekaiCharacterTalkTweetWithoutRelatedTalks[masterMysekaiCharacterTalkTweetWithoutRelatedTalk.id] = masterMysekaiCharacterTalkTweetWithoutRelatedTalk;
						if (num498 + 1 >= array304.Length)
						{
							break;
						}
						num497 = (uint)(num498 + 1);
						num498++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry[] array305 = masterDataAll.mysekaiCharacterTalkTweetHousingRoomSiteEntries;
			if (array305 != null)
			{
				mysekaiCharacterTalkTweetHousingRoomSiteEntries = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry>(array305.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry[] array306 = masterDataAll.mysekaiCharacterTalkTweetHousingRoomSiteEntries;
				if (array306.Length >= 1)
				{
					long num499 = 0L;
					int num500 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry masterMysekaiCharacterTalkTweetHousingRoomSiteEntry = array306[(nint)num499];
						mysekaiCharacterTalkTweetHousingRoomSiteEntries[masterMysekaiCharacterTalkTweetHousingRoomSiteEntry.id] = masterMysekaiCharacterTalkTweetHousingRoomSiteEntry;
						if (num500 + 1 >= array306.Length)
						{
							break;
						}
						num499 = (uint)(num500 + 1);
						num500++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction[] array307 = masterDataAll.mysekaiCharacterTalkPreActions;
			if (array307 != null)
			{
				mysekaiCharacterTalkPreActions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction>(array307.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction[] array308 = masterDataAll.mysekaiCharacterTalkPreActions;
				if (array308.Length >= 1)
				{
					long num501 = 0L;
					int num502 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreAction = array308[(nint)num501];
						mysekaiCharacterTalkPreActions[masterMysekaiCharacterTalkPreAction.id] = masterMysekaiCharacterTalkPreAction;
						if (num502 + 1 >= array308.Length)
						{
							break;
						}
						num501 = (uint)(num502 + 1);
						num502++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] array309 = masterDataAll.mysekaiCharacterTalkConditions;
			if (array309 != null)
			{
				mysekaiCharacterTalkConditions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition>(array309.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] array310 = masterDataAll.mysekaiCharacterTalkConditions;
				if (array310.Length >= 1)
				{
					long num503 = 0L;
					int num504 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = array310[(nint)num503];
						bool flag30 = mysekaiCharacterTalkConditions.ContainsKey(masterMysekaiCharacterTalkCondition.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> dictionary38 = mysekaiCharacterTalkConditions;
						int id28 = masterMysekaiCharacterTalkCondition.id;
						if (flag30)
						{
							dictionary38[id28] = masterMysekaiCharacterTalkCondition;
						}
						else
						{
							dictionary38.Add(id28, masterMysekaiCharacterTalkCondition);
						}
						if (num504 + 1 >= array310.Length)
						{
							break;
						}
						num503 = (uint)(num504 + 1);
						num504++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup[] array311 = masterDataAll.mysekaiCharacterTalkConditionGroups;
			if (array311 != null)
			{
				mysekaiCharacterTalkConditionGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup>(array311.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup[] array312 = masterDataAll.mysekaiCharacterTalkConditionGroups;
				if (array312.Length >= 1)
				{
					long num505 = 0L;
					int num506 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup masterMysekaiCharacterTalkConditionGroup = array312[(nint)num505];
						bool flag31 = mysekaiCharacterTalkConditionGroups.ContainsKey(masterMysekaiCharacterTalkConditionGroup.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> dictionary39 = mysekaiCharacterTalkConditionGroups;
						int id29 = masterMysekaiCharacterTalkConditionGroup.id;
						if (flag31)
						{
							dictionary39[id29] = masterMysekaiCharacterTalkConditionGroup;
						}
						else
						{
							dictionary39.Add(id29, masterMysekaiCharacterTalkConditionGroup);
						}
						if (num506 + 1 >= array312.Length)
						{
							break;
						}
						num505 = (uint)(num506 + 1);
						num506++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup[] array313 = masterDataAll.mysekaiCharacterTalkFixtureCommonTweetGroups;
			if (array313 != null)
			{
				mysekaiCharacterTalkFixtureCommonTweetGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup>(array313.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup[] array314 = masterDataAll.mysekaiCharacterTalkFixtureCommonTweetGroups;
				if (array314.Length >= 1)
				{
					long num507 = 0L;
					int num508 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup masterMysekaiCharacterTalkFixtureCommonTweetGroup = array314[(nint)num507];
						bool flag32 = mysekaiCharacterTalkFixtureCommonTweetGroups.ContainsKey(masterMysekaiCharacterTalkFixtureCommonTweetGroup.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup> dictionary40 = mysekaiCharacterTalkFixtureCommonTweetGroups;
						int id30 = masterMysekaiCharacterTalkFixtureCommonTweetGroup.id;
						if (flag32)
						{
							dictionary40[id30] = masterMysekaiCharacterTalkFixtureCommonTweetGroup;
						}
						else
						{
							dictionary40.Add(id30, masterMysekaiCharacterTalkFixtureCommonTweetGroup);
						}
						if (num508 + 1 >= array314.Length)
						{
							break;
						}
						num507 = (uint)(num508 + 1);
						num508++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup[] array315 = masterDataAll.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
			if (array315 != null)
			{
				mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup>(array315.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup[] array316 = masterDataAll.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
				if (array316.Length >= 1)
				{
					long num509 = 0L;
					int num510 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup masterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup = array316[(nint)num509];
						bool flag33 = mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups.ContainsKey(masterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup> dictionary41 = mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
						int id31 = masterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup.id;
						if (flag33)
						{
							dictionary41[id31] = masterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup;
						}
						else
						{
							dictionary41.Add(id31, masterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup);
						}
						if (num510 + 1 >= array316.Length)
						{
							break;
						}
						num509 = (uint)(num510 + 1);
						num510++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon[] array317 = masterDataAll.mysekaiCharacterTalkFixtureCommons;
			if (array317 != null)
			{
				mysekaiCharacterTalkFixtureCommons = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon>(array317.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon[] array318 = masterDataAll.mysekaiCharacterTalkFixtureCommons;
				if (array318.Length >= 1)
				{
					long num511 = 0L;
					int num512 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon masterMysekaiCharacterTalkFixtureCommon = array318[(nint)num511];
						bool flag34 = mysekaiCharacterTalkFixtureCommons.ContainsKey(masterMysekaiCharacterTalkFixtureCommon.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> dictionary42 = mysekaiCharacterTalkFixtureCommons;
						int id32 = masterMysekaiCharacterTalkFixtureCommon.id;
						if (flag34)
						{
							dictionary42[id32] = masterMysekaiCharacterTalkFixtureCommon;
						}
						else
						{
							dictionary42.Add(id32, masterMysekaiCharacterTalkFixtureCommon);
						}
						if (num512 + 1 >= array318.Length)
						{
							break;
						}
						num511 = (uint)(num512 + 1);
						num512++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[] mysekaiCharacterTalkFixtureTimelines = masterDataAll.mysekaiCharacterTalkFixtureTimelines;
			if (mysekaiCharacterTalkFixtureTimelines != null)
			{
				mysekaiCharacterTalkFixtureTimeline = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline>(mysekaiCharacterTalkFixtureTimelines.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[] mysekaiCharacterTalkFixtureTimelines2 = masterDataAll.mysekaiCharacterTalkFixtureTimelines;
				if (mysekaiCharacterTalkFixtureTimelines2.Length >= 1)
				{
					long num513 = 0L;
					int num514 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = mysekaiCharacterTalkFixtureTimelines2[(nint)num513];
						bool flag35 = mysekaiCharacterTalkFixtureTimeline.ContainsKey(masterMysekaiCharacterTalkFixtureTimeline.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> dictionary43 = mysekaiCharacterTalkFixtureTimeline;
						int id33 = masterMysekaiCharacterTalkFixtureTimeline.id;
						if (flag35)
						{
							dictionary43[id33] = masterMysekaiCharacterTalkFixtureTimeline;
						}
						else
						{
							dictionary43.Add(id33, masterMysekaiCharacterTalkFixtureTimeline);
						}
						if (num514 + 1 >= mysekaiCharacterTalkFixtureTimelines2.Length)
						{
							break;
						}
						num513 = (uint)(num514 + 1);
						num514++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk[] array319 = masterDataAll.mysekaiCharacterTalkSomeCharacterTalks;
			if (array319 != null)
			{
				mysekaiCharacterTalkSomeCharacterTalks = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk>(array319.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk[] array320 = masterDataAll.mysekaiCharacterTalkSomeCharacterTalks;
				if (array320.Length >= 1)
				{
					long num515 = 0L;
					int num516 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk masterMysekaiCharacterTalkSomeCharacterTalk = array320[(nint)num515];
						mysekaiCharacterTalkSomeCharacterTalks[masterMysekaiCharacterTalkSomeCharacterTalk.id] = masterMysekaiCharacterTalkSomeCharacterTalk;
						if (num516 + 1 >= array320.Length)
						{
							break;
						}
						num515 = (uint)(num516 + 1);
						num516++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm[] array321 = masterDataAll.mysekaiCharacterTalkTerms;
			if (array321 != null)
			{
				mysekaiCharacterTalkTerms = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm>(array321.Length);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm[] array322 = masterDataAll.mysekaiCharacterTalkTerms;
				if (array322.Length >= 1)
				{
					long num517 = 0L;
					int num518 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm masterMysekaiCharacterTalkTerm = array322[(nint)num517];
						bool flag36 = mysekaiCharacterTalkTerms.ContainsKey(masterMysekaiCharacterTalkTerm.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm> dictionary44 = mysekaiCharacterTalkTerms;
						int id34 = masterMysekaiCharacterTalkTerm.id;
						if (flag36)
						{
							dictionary44[id34] = masterMysekaiCharacterTalkTerm;
						}
						else
						{
							dictionary44.Add(id34, masterMysekaiCharacterTalkTerm);
						}
						if (num518 + 1 >= array322.Length)
						{
							break;
						}
						num517 = (uint)(num518 + 1);
						num518++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall[] array323 = masterDataAll.mysekaiPhotoGameCharacterUnitCalls;
			if (array323 != null)
			{
				mysekaiPhotoGameCharacterUnitCalls = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall>(array323.Length);
				global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall[] array324 = masterDataAll.mysekaiPhotoGameCharacterUnitCalls;
				if (array324.Length >= 1)
				{
					long num519 = 0L;
					int num520 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall masterMysekaiPhotoGameCharacterUnitCall = array324[(nint)num519];
						bool flag37 = mysekaiPhotoGameCharacterUnitCalls.ContainsKey(masterMysekaiPhotoGameCharacterUnitCall.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall> dictionary45 = mysekaiPhotoGameCharacterUnitCalls;
						int id35 = masterMysekaiPhotoGameCharacterUnitCall.id;
						if (flag37)
						{
							dictionary45[id35] = masterMysekaiPhotoGameCharacterUnitCall;
						}
						else
						{
							dictionary45.Add(id35, masterMysekaiPhotoGameCharacterUnitCall);
						}
						if (num520 + 1 >= array324.Length)
						{
							break;
						}
						num519 = (uint)(num520 + 1);
						num520++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiBlueprint[] array325 = masterDataAll.mysekaiBlueprints;
			if (array325 != null)
			{
				mysekaiBlueprints = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprint>(array325.Length);
				global::Sekai.ApiData.MasterMysekaiBlueprint[] array326 = masterDataAll.mysekaiBlueprints;
				if (array326.Length >= 1)
				{
					long num521 = 0L;
					int num522 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = array326[(nint)num521];
						bool flag38 = mysekaiBlueprints.ContainsKey(masterMysekaiBlueprint.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprint> dictionary46 = mysekaiBlueprints;
						int id36 = masterMysekaiBlueprint.id;
						if (flag38)
						{
							dictionary46[id36] = masterMysekaiBlueprint;
						}
						else
						{
							dictionary46.Add(id36, masterMysekaiBlueprint);
						}
						if (num522 + 1 >= array326.Length)
						{
							break;
						}
						num521 = (uint)(num522 + 1);
						num522++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiBlueprintTerm[] array327 = masterDataAll.mysekaiBlueprintTerms;
			if (array327 != null)
			{
				mysekaiBlueprintTerms = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm>(array327.Length);
				global::Sekai.ApiData.MasterMysekaiBlueprintTerm[] array328 = masterDataAll.mysekaiBlueprintTerms;
				if (array328.Length >= 1)
				{
					long num523 = 0L;
					int num524 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiBlueprintTerm masterMysekaiBlueprintTerm = array328[(nint)num523];
						bool flag39 = mysekaiBlueprintTerms.ContainsKey(masterMysekaiBlueprintTerm.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm> dictionary47 = mysekaiBlueprintTerms;
						int id37 = masterMysekaiBlueprintTerm.id;
						if (flag39)
						{
							dictionary47[id37] = masterMysekaiBlueprintTerm;
						}
						else
						{
							dictionary47.Add(id37, masterMysekaiBlueprintTerm);
						}
						if (num524 + 1 >= array328.Length)
						{
							break;
						}
						num523 = (uint)(num524 + 1);
						num524++;
					}
				}
			}
			if (masterDataAll.mysekaiBlueprintMysekaiMaterialCosts != null)
			{
				mysekaiBlueprintMysekaiMaterialCosts = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>>();
				global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost[] array329 = masterDataAll.mysekaiBlueprintMysekaiMaterialCosts;
				if (array329.Length >= 1)
				{
					long num525 = 0L;
					int num526 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost masterMysekaiBlueprintMysekaiMaterialCost = array329[(nint)num525];
						if (!mysekaiBlueprintMysekaiMaterialCosts.ContainsKey(masterMysekaiBlueprintMysekaiMaterialCost.mysekaiBlueprintId))
						{
							mysekaiBlueprintMysekaiMaterialCosts.Add(masterMysekaiBlueprintMysekaiMaterialCost.mysekaiBlueprintId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>());
						}
						mysekaiBlueprintMysekaiMaterialCosts[masterMysekaiBlueprintMysekaiMaterialCost.mysekaiBlueprintId].Add(masterMysekaiBlueprintMysekaiMaterialCost);
						if (num526 + 1 >= array329.Length)
						{
							break;
						}
						num525 = (uint)(num526 + 1);
						num526++;
					}
				}
			}
			if (masterDataAll.mysekaiBlueprintTermMysekaiMaterialCosts != null)
			{
				mysekaiBlueprintTermMysekaiMaterialCosts = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>>();
				global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost[] array330 = masterDataAll.mysekaiBlueprintTermMysekaiMaterialCosts;
				if (array330.Length >= 1)
				{
					long num527 = 0L;
					int num528 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost masterMysekaiBlueprintTermMysekaiMaterialCost = array330[(nint)num527];
						if (!mysekaiBlueprintTermMysekaiMaterialCosts.ContainsKey(masterMysekaiBlueprintTermMysekaiMaterialCost.groupId))
						{
							mysekaiBlueprintTermMysekaiMaterialCosts.Add(masterMysekaiBlueprintTermMysekaiMaterialCost.groupId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>());
						}
						mysekaiBlueprintTermMysekaiMaterialCosts[masterMysekaiBlueprintTermMysekaiMaterialCost.groupId].Add(masterMysekaiBlueprintTermMysekaiMaterialCost);
						if (num528 + 1 >= array330.Length)
						{
							break;
						}
						num527 = (uint)(num528 + 1);
						num528++;
					}
				}
			}
			global::Sekai.ApiData.MasterPenlightUnit[] array331 = masterDataAll.penlightUnits;
			if (array331 != null)
			{
				penlightUnits = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit>(array331.Length);
				global::Sekai.ApiData.MasterPenlightUnit[] array332 = masterDataAll.penlightUnits;
				if (array332.Length >= 1)
				{
					long num529 = 0L;
					int num530 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterPenlightUnit masterPenlightUnit = array332[(nint)num529];
						bool flag40 = penlightUnits.ContainsKey(masterPenlightUnit.penlightId);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit> dictionary48 = penlightUnits;
						int penlightId = masterPenlightUnit.penlightId;
						if (flag40)
						{
							dictionary48[penlightId] = masterPenlightUnit;
						}
						else
						{
							dictionary48.Add(penlightId, masterPenlightUnit);
						}
						if (num530 + 1 >= array332.Length)
						{
							break;
						}
						num529 = (uint)(num530 + 1);
						num530++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup[] array333 = masterDataAll.mysekaiGameCharacterUnitGroups;
			if (array333 != null)
			{
				mysekaiGameCharacterUnitGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup>(array333.Length);
				global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup[] array334 = masterDataAll.mysekaiGameCharacterUnitGroups;
				if (array334.Length >= 1)
				{
					long num531 = 0L;
					int num532 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup masterMysekaiGameCharacterUnitGroup = array334[(nint)num531];
						bool flag41 = mysekaiGameCharacterUnitGroups.ContainsKey(masterMysekaiGameCharacterUnitGroup.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup> dictionary49 = mysekaiGameCharacterUnitGroups;
						int id38 = masterMysekaiGameCharacterUnitGroup.id;
						if (flag41)
						{
							dictionary49[id38] = masterMysekaiGameCharacterUnitGroup;
						}
						else
						{
							dictionary49.Add(id38, masterMysekaiGameCharacterUnitGroup);
						}
						if (num532 + 1 >= array334.Length)
						{
							break;
						}
						num531 = (uint)(num532 + 1);
						num532++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiTool[] array335 = masterDataAll.mysekaiTools;
			if (array335 != null)
			{
				mysekaiTools = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTool>(array335.Length);
				global::Sekai.ApiData.MasterMysekaiTool[] array336 = masterDataAll.mysekaiTools;
				if (array336.Length >= 1)
				{
					long num533 = 0L;
					int num534 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = array336[(nint)num533];
						bool flag42 = mysekaiTools.ContainsKey(masterMysekaiTool.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTool> dictionary50 = mysekaiTools;
						int id39 = masterMysekaiTool.id;
						if (flag42)
						{
							dictionary50[id39] = masterMysekaiTool;
						}
						else
						{
							dictionary50.Add(id39, masterMysekaiTool);
						}
						if (num534 + 1 >= array336.Length)
						{
							break;
						}
						num533 = (uint)(num534 + 1);
						num534++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiItem[] array337 = masterDataAll.mysekaiItems;
			if (array337 != null)
			{
				mysekaiItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItem>(array337.Length);
				global::Sekai.ApiData.MasterMysekaiItem[] array338 = masterDataAll.mysekaiItems;
				if (array338.Length >= 1)
				{
					long num535 = 0L;
					int num536 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiItem masterMysekaiItem = array338[(nint)num535];
						bool flag43 = mysekaiItems.ContainsKey(masterMysekaiItem.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItem> dictionary51 = mysekaiItems;
						int id40 = masterMysekaiItem.id;
						if (flag43)
						{
							dictionary51[id40] = masterMysekaiItem;
						}
						else
						{
							dictionary51.Add(id40, masterMysekaiItem);
						}
						if (num536 + 1 >= array338.Length)
						{
							break;
						}
						num535 = (uint)(num536 + 1);
						num536++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[] array339 = masterDataAll.mysekaiSiteHarvestFixtures;
			if (array339 != null)
			{
				mysekaiSiteHarvestFixtures = array339;
			}
			global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[] array340 = masterDataAll.mysekaiSiteBulkHarvests;
			if (array340 != null)
			{
				mysekaiSiteBulkHarvests = array340;
			}
			global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[] array341 = masterDataAll.mysekaiSiteBulkHarvestTargets;
			if (array341 != null)
			{
				mysekaiSiteBulkHarvestTargets = array341;
			}
			global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[] array342 = masterDataAll.mysekaiSiteBulkHarvestTargetGroups;
			if (array342 != null)
			{
				mysekaiSiteBulkHarvestTargetGroups = array342;
			}
			global::Sekai.ApiData.MasterMysekaiShop[] array343 = masterDataAll.mysekaiShops;
			if (array343 != null)
			{
				mysekaiShops = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiShop>(array343.Length);
				global::Sekai.ApiData.MasterMysekaiShop[] array344 = masterDataAll.mysekaiShops;
				if (array344.Length >= 1)
				{
					long num537 = 0L;
					int num538 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiShop masterMysekaiShop = array344[(nint)num537];
						bool flag44 = mysekaiShops.ContainsKey(masterMysekaiShop.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiShop> dictionary52 = mysekaiShops;
						int id41 = masterMysekaiShop.id;
						if (flag44)
						{
							dictionary52[id41] = masterMysekaiShop;
						}
						else
						{
							dictionary52.Add(id41, masterMysekaiShop);
						}
						if (num538 + 1 >= array344.Length)
						{
							break;
						}
						num537 = (uint)(num538 + 1);
						num538++;
					}
				}
			}
			if (masterDataAll.mysekaiShopCosts != null)
			{
				mysekaiShopCosts = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>>();
				global::Sekai.ApiData.MasterMysekaiShopCost[] array345 = masterDataAll.mysekaiShopCosts;
				if (array345.Length >= 1)
				{
					long num539 = 0L;
					int num540 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiShopCost masterMysekaiShopCost = array345[(nint)num539];
						if (!mysekaiShopCosts.ContainsKey(masterMysekaiShopCost.mysekaiShopId))
						{
							mysekaiShopCosts.Add(masterMysekaiShopCost.mysekaiShopId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>());
						}
						mysekaiShopCosts[masterMysekaiShopCost.mysekaiShopId].Add(masterMysekaiShopCost);
						if (num540 + 1 >= array345.Length)
						{
							break;
						}
						num539 = (uint)(num540 + 1);
						num540++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiStamina[] array346 = masterDataAll.mysekaiStaminas;
			if (array346 != null)
			{
				mysekaiStaminas = array346;
			}
			global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery2 = masterDataAll.mysekaiStaminaRecovery;
			if (masterMysekaiStaminaRecovery2 != null)
			{
				mysekaiStaminaRecovery = masterMysekaiStaminaRecovery2;
			}
			global::Sekai.ApiData.MasterMysekaiGate[] array347 = masterDataAll.mysekaiGates;
			if (array347 != null)
			{
				mysekaiGates = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGate>(array347.Length);
				global::Sekai.ApiData.MasterMysekaiGate[] array348 = masterDataAll.mysekaiGates;
				if (array348.Length >= 1)
				{
					long num541 = 0L;
					int num542 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiGate masterMysekaiGate = array348[(nint)num541];
						bool flag45 = mysekaiGates.ContainsKey(masterMysekaiGate.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGate> dictionary53 = mysekaiGates;
						int id42 = masterMysekaiGate.id;
						if (flag45)
						{
							dictionary53[id42] = masterMysekaiGate;
						}
						else
						{
							dictionary53.Add(id42, masterMysekaiGate);
						}
						if (num542 + 1 >= array348.Length)
						{
							break;
						}
						num541 = (uint)(num542 + 1);
						num542++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiGateLevel[] array349 = masterDataAll.mysekaiGateLevels;
			if (array349 != null)
			{
				mysekaiGateLevels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateLevel>(array349.Length);
				global::Sekai.ApiData.MasterMysekaiGateLevel[] array350 = masterDataAll.mysekaiGateLevels;
				if (array350.Length >= 1)
				{
					long num543 = 0L;
					int num544 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiGateLevel masterMysekaiGateLevel = array350[(nint)num543];
						bool flag46 = mysekaiGateLevels.ContainsKey(masterMysekaiGateLevel.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateLevel> dictionary54 = mysekaiGateLevels;
						int id43 = masterMysekaiGateLevel.id;
						if (flag46)
						{
							dictionary54[id43] = masterMysekaiGateLevel;
						}
						else
						{
							dictionary54.Add(id43, masterMysekaiGateLevel);
						}
						if (num544 + 1 >= array350.Length)
						{
							break;
						}
						num543 = (uint)(num544 + 1);
						num544++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiGateMaterialGroup[] array351 = masterDataAll.mysekaiGateMaterialGroups;
			if (array351 != null)
			{
				mysekaiGateMaterialGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateMaterialGroup>(array351.Length);
				global::Sekai.ApiData.MasterMysekaiGateMaterialGroup[] array352 = masterDataAll.mysekaiGateMaterialGroups;
				if (array352.Length >= 1)
				{
					long num545 = 0L;
					int num546 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiGateMaterialGroup masterMysekaiGateMaterialGroup = array352[(nint)num545];
						bool flag47 = mysekaiGateMaterialGroups.ContainsKey(masterMysekaiGateMaterialGroup.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateMaterialGroup> dictionary55 = mysekaiGateMaterialGroups;
						int id44 = masterMysekaiGateMaterialGroup.id;
						if (flag47)
						{
							dictionary55[id44] = masterMysekaiGateMaterialGroup;
						}
						else
						{
							dictionary55.Add(id44, masterMysekaiGateMaterialGroup);
						}
						if (num546 + 1 >= array352.Length)
						{
							break;
						}
						num545 = (uint)(num546 + 1);
						num546++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate[] array353 = masterDataAll.mysekaiGateCharacterVisitCountRates;
			if (array353 != null)
			{
				mysekaiGateCharacterVisitCountRates = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate>(array353.Length);
				global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate[] array354 = masterDataAll.mysekaiGateCharacterVisitCountRates;
				if (array354.Length >= 1)
				{
					long num547 = 0L;
					int num548 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate masterMysekaiGateCharacterVisitCountRate = array354[(nint)num547];
						mysekaiGateCharacterVisitCountRates[masterMysekaiGateCharacterVisitCountRate.id] = masterMysekaiGateCharacterVisitCountRate;
						if (num548 + 1 >= array354.Length)
						{
							break;
						}
						num547 = (uint)(num548 + 1);
						num548++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[] array355 = masterDataAll.mysekaiGateCharacterLotteries;
			if (array355 != null)
			{
				mysekaiGateCharacterLotteries = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterLottery>(array355.Length);
				global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[] array356 = masterDataAll.mysekaiGateCharacterLotteries;
				if (array356.Length >= 1)
				{
					long num549 = 0L;
					int num550 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiGateCharacterLottery masterMysekaiGateCharacterLottery = array356[(nint)num549];
						mysekaiGateCharacterLotteries[masterMysekaiGateCharacterLottery.id] = masterMysekaiGateCharacterLottery;
						if (num550 + 1 >= array356.Length)
						{
							break;
						}
						num549 = (uint)(num550 + 1);
						num550++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiGateSkin[] array357 = masterDataAll.mysekaiGateSkins;
			if (array357 != null)
			{
				mysekaiGateSkins = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateSkin>(array357.Length);
				global::Sekai.ApiData.MasterMysekaiGateSkin[] array358 = masterDataAll.mysekaiGateSkins;
				if (array358.Length >= 1)
				{
					long num551 = 0L;
					int num552 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiGateSkin masterMysekaiGateSkin = array358[(nint)num551];
						mysekaiGateSkins[masterMysekaiGateSkin.id] = masterMysekaiGateSkin;
						if (num552 + 1 >= array358.Length)
						{
							break;
						}
						num551 = (uint)(num552 + 1);
						num552++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiGateCommonSkin[] array359 = masterDataAll.mysekaiGateCommonSkins;
			if (array359 != null)
			{
				mysekaiGateCommonSkins = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCommonSkin>(array359.Length);
				global::Sekai.ApiData.MasterMysekaiGateCommonSkin[] array360 = masterDataAll.mysekaiGateCommonSkins;
				if (array360.Length >= 1)
				{
					long num553 = 0L;
					int num554 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiGateCommonSkin masterMysekaiGateCommonSkin = array360[(nint)num553];
						mysekaiGateCommonSkins[masterMysekaiGateCommonSkin.id] = masterMysekaiGateCommonSkin;
						if (num554 + 1 >= array360.Length)
						{
							break;
						}
						num553 = (uint)(num554 + 1);
						num554++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiGateUnitSkin[] array361 = masterDataAll.mysekaiGateUnitSkins;
			if (array361 != null)
			{
				mysekaiGateUnitSkins = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateUnitSkin>(array361.Length);
				global::Sekai.ApiData.MasterMysekaiGateUnitSkin[] array362 = masterDataAll.mysekaiGateUnitSkins;
				if (array362.Length >= 1)
				{
					long num555 = 0L;
					int num556 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiGateUnitSkin masterMysekaiGateUnitSkin = array362[(nint)num555];
						mysekaiGateUnitSkins[masterMysekaiGateUnitSkin.id] = masterMysekaiGateUnitSkin;
						if (num556 + 1 >= array362.Length)
						{
							break;
						}
						num555 = (uint)(num556 + 1);
						num556++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[] array363 = masterDataAll.mysekaiGateRefreshSchedules;
			if (array363 != null)
			{
				mysekaiGateRefreshSchedules = array363;
			}
			global::Sekai.ApiData.MasterMysekaiRank[] array364 = masterDataAll.mysekaiRanks;
			if (array364 != null)
			{
				mysekaiRanks = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRank>(array364.Length);
				global::Sekai.ApiData.MasterMysekaiRank[] array365 = masterDataAll.mysekaiRanks;
				if (array365.Length >= 1)
				{
					long num557 = 0L;
					int num558 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiRank masterMysekaiRank = array365[(nint)num557];
						mysekaiRanks[masterMysekaiRank.id] = masterMysekaiRank;
						if (num558 + 1 >= array365.Length)
						{
							break;
						}
						num557 = (uint)(num558 + 1);
						num558++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiMusicRecord[] array366 = masterDataAll.mysekaiMusicRecords;
			if (array366 != null)
			{
				mysekaiMusicRecords = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMusicRecord>(array366.Length);
				global::Sekai.ApiData.MasterMysekaiMusicRecord[] array367 = masterDataAll.mysekaiMusicRecords;
				if (array367.Length >= 1)
				{
					long num559 = 0L;
					int num560 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiMusicRecord masterMysekaiMusicRecord = array367[(nint)num559];
						mysekaiMusicRecords[masterMysekaiMusicRecord.id] = masterMysekaiMusicRecord;
						if (num560 + 1 >= array367.Length)
						{
							break;
						}
						num559 = (uint)(num560 + 1);
						num560++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiConvertItem[] array368 = masterDataAll.mysekaiConvertItems;
			if (array368 != null)
			{
				mysekaiConvertItems = array368;
			}
			global::Sekai.ApiData.MasterMysekaiConvertItemTab[] array369 = masterDataAll.mysekaiConvertItemTabs;
			if (array369 != null)
			{
				mysekaiConvertItemTabs = array369;
			}
			global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[] array370 = masterDataAll.mysekaiConvertItemObtainMysekaiBlueprints;
			if (array370 != null)
			{
				mysekaiConvertItemObtainMysekaiBlueprints = array370;
			}
			global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[] array371 = masterDataAll.mysekaiConvertItemObtainMysekaiMusicRecords;
			if (array371 != null)
			{
				mysekaiConvertItemObtainMysekaiMusicRecords = array371;
			}
			global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[] array372 = masterDataAll.mysekaiConvertItemObtainMysekaiBlueprintChoices;
			if (array372 != null)
			{
				mysekaiConvertItemObtainMysekaiBlueprintChoices = array372;
			}
			global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[] array373 = masterDataAll.mysekaiConvertFixtureLevelReleases;
			if (array373 != null)
			{
				mysekaiConvertFixtureLevelReleases = array373;
			}
			global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot masterMysekaiConvertFixtureSlot = masterDataAll.mysekaiConvertFixtureSlot;
			if (masterMysekaiConvertFixtureSlot != null)
			{
				mysekaiConvertFixtureSlot = masterMysekaiConvertFixtureSlot;
			}
			global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[] array374 = masterDataAll.mysekaiMusicRecordCategories;
			if (array374 != null)
			{
				mysekaiMusicRecordCategories = array374;
			}
			global::Sekai.ApiData.MasterMysekaiFixturePossession[] array375 = masterDataAll.mysekaiFixturePossessions;
			if (array375 != null)
			{
				mysekaiFixturePossessions = array375;
			}
			global::Sekai.ApiData.MasterMysekaiMaterialPossession[] array376 = masterDataAll.mysekaiMaterialPossessions;
			if (array376 != null)
			{
				mysekaiMaterialPossessions = array376;
			}
			global::Sekai.ApiData.MasterMysekaiPhotoDecoration[] array377 = masterDataAll.mysekaiPhotoDecorations;
			if (array377 != null)
			{
				mysekaiPhotoDecorations = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoDecoration>(array377.Length);
				global::Sekai.ApiData.MasterMysekaiPhotoDecoration[] array378 = masterDataAll.mysekaiPhotoDecorations;
				if (array378.Length >= 1)
				{
					long num561 = 0L;
					int num562 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiPhotoDecoration masterMysekaiPhotoDecoration = array378[(nint)num561];
						mysekaiPhotoDecorations[masterMysekaiPhotoDecoration.id] = masterMysekaiPhotoDecoration;
						if (num562 + 1 >= array378.Length)
						{
							break;
						}
						num561 = (uint)(num562 + 1);
						num562++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiPhotoEffect[] array379 = masterDataAll.mysekaiPhotoEffects;
			if (array379 != null)
			{
				mysekaiPhotoEffects = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoEffect>(array379.Length);
				global::Sekai.ApiData.MasterMysekaiPhotoEffect[] array380 = masterDataAll.mysekaiPhotoEffects;
				if (array380.Length >= 1)
				{
					long num563 = 0L;
					int num564 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiPhotoEffect masterMysekaiPhotoEffect = array380[(nint)num563];
						mysekaiPhotoEffects[masterMysekaiPhotoEffect.id] = masterMysekaiPhotoEffect;
						if (num564 + 1 >= array380.Length)
						{
							break;
						}
						num563 = (uint)(num564 + 1);
						num564++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation[] array381 = masterDataAll.mysekaiMaterialGameCharacterRelations;
			if (array381 != null)
			{
				mysekaiMaterialGameCharacterRelations = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation>(array381.Length);
				global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation[] array382 = masterDataAll.mysekaiMaterialGameCharacterRelations;
				if (array382.Length >= 1)
				{
					long num565 = 0L;
					int num566 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation masterMysekaiMaterialGameCharacterRelation = array382[(nint)num565];
						mysekaiMaterialGameCharacterRelations[masterMysekaiMaterialGameCharacterRelation.id] = masterMysekaiMaterialGameCharacterRelation;
						if (num566 + 1 >= array382.Length)
						{
							break;
						}
						num565 = (uint)(num566 + 1);
						num566++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation[] array383 = masterDataAll.mysekaiBlueprintMysekaiCanvasRelations;
			if (array383 != null)
			{
				mysekaiBlueprintMysekaiCanvasRelations = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation>(array383.Length);
				global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation[] array384 = masterDataAll.mysekaiBlueprintMysekaiCanvasRelations;
				if (array384.Length >= 1)
				{
					long num567 = 0L;
					int num568 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation masterMysekaiBlueprintMysekaiCanvasRelation = array384[(nint)num567];
						mysekaiBlueprintMysekaiCanvasRelations[masterMysekaiBlueprintMysekaiCanvasRelation.id] = masterMysekaiBlueprintMysekaiCanvasRelation;
						if (num568 + 1 >= array384.Length)
						{
							break;
						}
						num567 = (uint)(num568 + 1);
						num568++;
					}
				}
			}
			global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[] array385 = masterDataAll.cardMysekaiCanvasBonuses;
			if (array385 != null)
			{
				cardMysekaiCanvasBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardMysekaiCanvasBonus>(array385.Length);
				global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[] array386 = masterDataAll.cardMysekaiCanvasBonuses;
				if (array386.Length >= 1)
				{
					long num569 = 0L;
					int num570 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterCardMysekaiCanvasBonus masterCardMysekaiCanvasBonus = array386[(nint)num569];
						cardMysekaiCanvasBonuses[masterCardMysekaiCanvasBonus.id] = masterCardMysekaiCanvasBonus;
						if (num570 + 1 >= array386.Length)
						{
							break;
						}
						num569 = (uint)(num570 + 1);
						num570++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial[] array387 = masterDataAll.mysekaiFixtureOnlyDisassembleMaterials;
			if (array387 != null)
			{
				mysekaiFixtureOnlyDisassembleMaterials = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial>(array387.Length);
				global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial[] array388 = masterDataAll.mysekaiFixtureOnlyDisassembleMaterials;
				if (array388.Length >= 1)
				{
					long num571 = 0L;
					int num572 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial masterMysekaiFixtureOnlyDisassembleMaterial = array388[(nint)num571];
						mysekaiFixtureOnlyDisassembleMaterials[masterMysekaiFixtureOnlyDisassembleMaterial.id] = masterMysekaiFixtureOnlyDisassembleMaterial;
						if (num572 + 1 >= array388.Length)
						{
							break;
						}
						num571 = (uint)(num572 + 1);
						num572++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiRecycleResource[] array389 = masterDataAll.mysekaiRecycleResources;
			if (array389 != null)
			{
				mysekaiRecycleResources = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRecycleResource>(array389.Length);
				global::Sekai.ApiData.MasterMysekaiRecycleResource[] array390 = masterDataAll.mysekaiRecycleResources;
				if (array390.Length >= 1)
				{
					long num573 = 0L;
					int num574 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiRecycleResource masterMysekaiRecycleResource = array390[(nint)num573];
						mysekaiRecycleResources[masterMysekaiRecycleResource.id] = masterMysekaiRecycleResource;
						if (num574 + 1 >= array390.Length)
						{
							break;
						}
						num573 = (uint)(num574 + 1);
						num574++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiSiteHousingPreset masterMysekaiSiteHousingPreset = masterDataAll.mysekaiSiteHousingPreset;
			if (masterMysekaiSiteHousingPreset != null)
			{
				mysekaiSiteHousingPreset = masterMysekaiSiteHousingPreset;
			}
			global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup[] array391 = masterDataAll.mysekaiSiteHousingPresetGroups;
			if (array391 != null)
			{
				mysekaiSiteHousingPresetGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup>(array391.Length);
				global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup[] array392 = masterDataAll.mysekaiSiteHousingPresetGroups;
				if (array392.Length >= 1)
				{
					long num575 = 0L;
					int num576 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup masterMysekaiSiteHousingPresetGroup = array392[(nint)num575];
						mysekaiSiteHousingPresetGroups[masterMysekaiSiteHousingPresetGroup.id] = masterMysekaiSiteHousingPresetGroup;
						if (num576 + 1 >= array392.Length)
						{
							break;
						}
						num575 = (uint)(num576 + 1);
						num576++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[] array393 = masterDataAll.mysekaiSiteHousingLayoutUnavailableZones;
			if (array393 != null)
			{
				mysekaiSiteHousingLayoutUnavailableZones = array393;
			}
			global::Sekai.ApiData.MasterMysekaiNormalMissionSheet[] array394 = masterDataAll.mysekaiNormalMissionSheets;
			if (array394 != null)
			{
				mysekaiNormalMissionSheets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionSheet>(array394.Length);
				global::Sekai.ApiData.MasterMysekaiNormalMissionSheet[] array395 = masterDataAll.mysekaiNormalMissionSheets;
				if (array395.Length >= 1)
				{
					long num577 = 0L;
					int num578 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiNormalMissionSheet masterMysekaiNormalMissionSheet = array395[(nint)num577];
						mysekaiNormalMissionSheets[masterMysekaiNormalMissionSheet.id] = masterMysekaiNormalMissionSheet;
						if (num578 + 1 >= array395.Length)
						{
							break;
						}
						num577 = (uint)(num578 + 1);
						num578++;
					}
				}
				if (masterDataAll.mysekaiNormalMissions != null)
				{
					mysekaiNormalMissions = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>>(masterDataAll.mysekaiNormalMissionSheets.Length);
					global::Sekai.ApiData.MasterMysekaiNormalMission[] array396 = masterDataAll.mysekaiNormalMissions;
					if (array396.Length >= 1)
					{
						long num579 = 0L;
						int num580 = 0;
						while (true)
						{
							global::Sekai.ApiData.MasterMysekaiNormalMission masterMysekaiNormalMission = array396[(nint)num579];
							if (!mysekaiNormalMissions.ContainsKey(masterMysekaiNormalMission.mysekaiNormalMissionSheetId))
							{
								mysekaiNormalMissions.Add(masterMysekaiNormalMission.mysekaiNormalMissionSheetId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>());
							}
							mysekaiNormalMissions[masterMysekaiNormalMission.mysekaiNormalMissionSheetId].Add(masterMysekaiNormalMission);
							if (num580 + 1 >= array396.Length)
							{
								break;
							}
							num579 = (uint)(num580 + 1);
							num580++;
						}
					}
				}
			}
			if (masterDataAll.mysekaiNormalMissionRewards != null)
			{
				mysekaiNormalMissionRewards = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>>();
				global::Sekai.ApiData.MasterMysekaiNormalMissionReward[] array397 = masterDataAll.mysekaiNormalMissionRewards;
				if (array397.Length >= 1)
				{
					long num581 = 0L;
					int num582 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiNormalMissionReward masterMysekaiNormalMissionReward = array397[(nint)num581];
						if (!mysekaiNormalMissionRewards.ContainsKey(masterMysekaiNormalMissionReward.mysekaiNormalMissionId))
						{
							mysekaiNormalMissionRewards.Add(masterMysekaiNormalMissionReward.mysekaiNormalMissionId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>());
						}
						mysekaiNormalMissionRewards[masterMysekaiNormalMissionReward.mysekaiNormalMissionId].Add(masterMysekaiNormalMissionReward);
						if (num582 + 1 >= array397.Length)
						{
							break;
						}
						num581 = (uint)(num582 + 1);
						num582++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp[] array398 = masterDataAll.mysekaiNormalMissionRewardMysekaiRankObtainedExps;
			if (array398 != null)
			{
				mysekaiNormalMissionRewardMysekaiRankObtainedExps = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp>(array398.Length);
				global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp[] array399 = masterDataAll.mysekaiNormalMissionRewardMysekaiRankObtainedExps;
				if (array399.Length >= 1)
				{
					long num583 = 0L;
					int num584 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp masterMysekaiNormalMissionRewardMysekaiRankObtainedExp = array399[(nint)num583];
						mysekaiNormalMissionRewardMysekaiRankObtainedExps[masterMysekaiNormalMissionRewardMysekaiRankObtainedExp.id] = masterMysekaiNormalMissionRewardMysekaiRankObtainedExp;
						if (num584 + 1 >= array399.Length)
						{
							break;
						}
						num583 = (uint)(num584 + 1);
						num584++;
					}
				}
			}
			if (masterDataAll.mysekaiMissionMysekaiFixtureGroups != null)
			{
				mysekaiMissionMysekaiFixtureGroups = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>>();
				global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup[] array400 = masterDataAll.mysekaiMissionMysekaiFixtureGroups;
				if (array400.Length >= 1)
				{
					long num585 = 0L;
					int num586 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup masterMysekaiMissionMysekaiFixtureGroup = array400[(nint)num585];
						if (!mysekaiMissionMysekaiFixtureGroups.ContainsKey(masterMysekaiMissionMysekaiFixtureGroup.groupId))
						{
							mysekaiMissionMysekaiFixtureGroups.Add(masterMysekaiMissionMysekaiFixtureGroup.groupId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>());
						}
						mysekaiMissionMysekaiFixtureGroups[masterMysekaiMissionMysekaiFixtureGroup.groupId].Add(masterMysekaiMissionMysekaiFixtureGroup);
						if (num586 + 1 >= array400.Length)
						{
							break;
						}
						num585 = (uint)(num586 + 1);
						num586++;
					}
				}
			}
			if (masterDataAll.mysekaiTutorialMysekaiStaminaLimits != null)
			{
				mysekaiTutorialMysekaiStaminaLimits = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit>();
				global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit[] array401 = masterDataAll.mysekaiTutorialMysekaiStaminaLimits;
				if (array401.Length >= 1)
				{
					long num587 = 0L;
					int num588 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit masterMysekaiTutorialMysekaiStaminaLimit = array401[(nint)num587];
						if (!mysekaiTutorialMysekaiStaminaLimits.ContainsKey(masterMysekaiTutorialMysekaiStaminaLimit.id))
						{
							mysekaiTutorialMysekaiStaminaLimits.Add(masterMysekaiTutorialMysekaiStaminaLimit.id, masterMysekaiTutorialMysekaiStaminaLimit);
						}
						if (num588 + 1 >= array401.Length)
						{
							break;
						}
						num587 = (uint)(num588 + 1);
						num588++;
					}
				}
			}
			if (masterDataAll.mysekaiTutorialMysekaiSiteHarvestFixtureGroups != null)
			{
				mysekaiTutorialMysekaiSiteHarvestFixtureGroups = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>>();
				global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup[] array402 = masterDataAll.mysekaiTutorialMysekaiSiteHarvestFixtureGroups;
				if (array402.Length >= 1)
				{
					long num589 = 0L;
					int num590 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup masterMysekaiTutorialMysekaiSiteHarvestFixtureGroup = array402[(nint)num589];
						if (!mysekaiTutorialMysekaiSiteHarvestFixtureGroups.ContainsKey(masterMysekaiTutorialMysekaiSiteHarvestFixtureGroup.groupId))
						{
							mysekaiTutorialMysekaiSiteHarvestFixtureGroups.Add(masterMysekaiTutorialMysekaiSiteHarvestFixtureGroup.groupId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>());
						}
						mysekaiTutorialMysekaiSiteHarvestFixtureGroups[masterMysekaiTutorialMysekaiSiteHarvestFixtureGroup.groupId].Add(masterMysekaiTutorialMysekaiSiteHarvestFixtureGroup);
						if (num590 + 1 >= array402.Length)
						{
							break;
						}
						num589 = (uint)(num590 + 1);
						num590++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiReleaseElement[] array403 = masterDataAll.mysekaiReleaseElements;
			if (array403 != null)
			{
				mysekaiReleaseElements = array403;
			}
			global::Sekai.ApiData.MasterMysekaiColorfulPass masterMysekaiColorfulPass = masterDataAll.mysekaiColorfulpass;
			if (masterMysekaiColorfulPass != null)
			{
				mysekaiColorfulpass = masterMysekaiColorfulPass;
			}
			global::Sekai.ApiData.MasterMysekaiMissionPass[] array404 = masterDataAll.mysekaiMissionPasses;
			if (array404 != null)
			{
				mysekaiMissionPasses = array404;
			}
			global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[] array405 = masterDataAll.mysekaiLiveMissionRewardGameCharacters;
			if (array405 != null)
			{
				mysekaiLiveMissionRewardGameCharacters = array405;
			}
			global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[] array406 = masterDataAll.mysekaiLiveMissionRewardMysekaiFixtures;
			if (array406 != null)
			{
				mysekaiLiveMissionRewardMysekaiFixtures = array406;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[] array407 = masterDataAll.mysekaiFixtureMysekaiFixtureLabelRelations;
			if (array407 != null)
			{
				mysekaiFixtureMysekaiFixtureLabelRelations = array407;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureLabel[] array408 = masterDataAll.mysekaiFixtureLabels;
			if (array408 != null)
			{
				mysekaiFixtureLabels = array408;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureFootstep[] array409 = masterDataAll.mysekaiFixtureFootsteps;
			if (array409 != null)
			{
				mysekaiFixtureFootsteps = array409;
			}
			global::Sekai.ApiData.MasterMysekaiSiteFootstep[] array410 = masterDataAll.mysekaiSiteFootsteps;
			if (array410 != null)
			{
				mysekaiSiteFootsteps = array410;
			}
			global::Sekai.ApiData.MasterMysekaiBlueprintShop[] array411 = masterDataAll.mysekaiBlueprintShops;
			if (array411 != null)
			{
				mysekaiBlueprintShops = array411;
			}
			global::Sekai.ApiData.MasterMysekaiTutorialUseResource[] array412 = masterDataAll.mysekaiTutorialUseResources;
			if (array412 != null)
			{
				mysekaiTutorialUseResources = array412;
			}
			MasterVirtualItemRelation[] array413 = masterDataAll.virtualItemRelations;
			if (array413 != null)
			{
				virtualItemRelations = array413;
			}
			MasterVirtualLiveCheerMessageRelation[] array414 = masterDataAll.virtualLiveCheerMessageRelations;
			if (array414 != null)
			{
				virtualLiveCheerMessageRelations = array414;
			}
			MasterAnother3dmvCutIn[] array415 = masterDataAll.another3dmvCutIns;
			if (array415 != null)
			{
				another3dmvCutIns = array415;
			}
			global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] array416 = masterDataAll.worldBloomSupportDeckBonuses;
			if (array416 != null)
			{
				worldBloomSupportDeckBonuses = array416;
			}
			global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[] array417 = masterDataAll.worldBloomChapterRankingRewardRanges;
			if (array417 != null)
			{
				worldBloomChapterRankingRewardRanges = array417;
			}
			MasterSubGameCharacter[] array418 = masterDataAll.subGameCharacters;
			if (array418 != null)
			{
				subGameCharacters = array418;
			}
			MasterCardExtra[] array419 = masterDataAll.cardExtras;
			if (array419 != null)
			{
				cardExtras = array419;
			}
			global::Sekai.ApiData.MasterMusicSoundTrack[] array420 = masterDataAll.musicSoundTracks;
			if (array420 != null)
			{
				musicSoundTracks = array420;
			}
			global::Sekai.ApiData.MasterMusicSoundTrackCategory[] array421 = masterDataAll.musicSoundTrackCategories;
			if (array421 != null)
			{
				musicSoundTrackCategories = array421;
			}
			MasterAdReward[] array422 = masterDataAll.adRewards;
			if (array422 != null)
			{
				adRewards = array422;
			}
			global::Sekai.ApiData.MasterCharacterArchiveVoice[] array423 = masterDataAll.characterArchiveVoices;
			if (array423 != null)
			{
				characterArchiveVoices = array423.ToDictionary((global::Sekai.ApiData.MasterCharacterArchiveVoice master) => master.id, (global::Sekai.ApiData.MasterCharacterArchiveVoice master) => master);
			}
			global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[] array424 = masterDataAll.characterArchiveVoiceTags;
			if (array424 != null)
			{
				characterArchiveVoiceTags = array424.ToDictionary((global::Sekai.ApiData.MasterCharacterArchiveVoiceTag master) => master.id, (global::Sekai.ApiData.MasterCharacterArchiveVoiceTag master) => master);
			}
			global::Sekai.ApiData.MasterLiveClearVoice[] array425 = masterDataAll.liveClearVoices;
			if (array425 != null)
			{
				liveClearVoices = array425.ToDictionary((global::Sekai.ApiData.MasterLiveClearVoice master) => master.id, (global::Sekai.ApiData.MasterLiveClearVoice master) => master);
			}
			MasterBillingShopTabParents[] array426 = masterDataAll.billingShopTabParents;
			if (array426 != null)
			{
				billingShopTabParents = array426;
			}
			MasterBillingShopTabChildren[] array427 = masterDataAll.billingShopTabChildren;
			if (array427 != null)
			{
				billingShopTabChildren = array427;
			}
			MasterMaterialAutoExchangeMusicVocals[] array428 = masterDataAll.materialAutoExchangeMusicVocals;
			if (array428 != null)
			{
				materialAutoExchangeMusicVocals = array428;
			}
			MasterAreaSpiritWorldTree[] array429 = masterDataAll.areaSpiritWorldTrees;
			if (array429 != null)
			{
				areaSpiritWorldTrees = array429;
			}
			global::Sekai.ApiData.MasterAreaDecoration[] array430 = masterDataAll.areaDecorations;
			if (array430 != null)
			{
				areaDecorations = array430;
			}
			MasterStoryMission[] array431 = masterDataAll.storyMissions;
			if (array431 != null)
			{
				storyMissions = array431;
			}
			global::Sekai.ApiData.MasterSerialCodeCampaign[] array432 = masterDataAll.serialCodeCampaigns;
			if (array432 != null)
			{
				serialCodeCampaigns = array432;
			}
			global::Sekai.ApiData.MasterSerialCodeItem[] array433 = masterDataAll.serialCodeItems;
			if (array433 != null)
			{
				serialCodeItems = array433;
			}
			global::Sekai.ApiData.MasterMysekaiRankObtainedExp[] array434 = masterDataAll.mysekaiRankObtainedExps;
			if (array434 != null)
			{
				mysekaiRankObtainedExps = array434.ToDictionary((global::Sekai.ApiData.MasterMysekaiRankObtainedExp master) => master.id, (global::Sekai.ApiData.MasterMysekaiRankObtainedExp master) => master);
			}
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[] array435 = masterDataAll.mysekaiFixtureGameCharacterGroupPerformanceBonuses;
			if (array435 != null)
			{
				mysekaiFixtureGameCharacterGroupPerformanceBonuses = array435;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit masterMysekaiFixtureGameCharacterPerformanceBonusLimit = masterDataAll.mysekaiFixtureGameCharacterPerformanceBonusLimit;
			if (masterMysekaiFixtureGameCharacterPerformanceBonusLimit != null)
			{
				mysekaiFixtureGameCharacterPerformanceBonusLimit = masterMysekaiFixtureGameCharacterPerformanceBonusLimit;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[] array436 = masterDataAll.mysekaiFixtureGameCharacterGroups;
			if (array436 != null)
			{
				mysekaiFixtureGameCharacterGroups = array436;
			}
			global::Sekai.ApiData.MasterMysekaiHousingExhibition[] array437 = masterDataAll.mysekaiHousingExhibitions;
			if (array437 != null)
			{
				mysekaiHousingExhibitions = array437;
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction[] array438 = masterDataAll.mysekaiCharacterTalkSoloActions;
			if (array438 != null)
			{
				mysekaiCharacterTalkSoloActions = array438;
			}
			MasterVirtualShopItemFirstPurchaseBonus[] array439 = masterDataAll.virtualShopItemFirstPurchaseBonuses;
			if (array439 != null)
			{
				virtualShopItemFirstPurchaseBonuses = array439;
			}
			global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] array440 = masterDataAll.subGameCharacterPenlightColors;
			if (array440 != null)
			{
				subGameCharacterPenlightColors = array440;
			}
			global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[] array441 = masterDataAll.characterArchiveMysekaiCharacterTalkGroups;
			if (array441 != null)
			{
				characterArchiveMysekaiCharacterTalkGroups = array441;
			}
			global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[] array442 = masterDataAll.worldBloomSupportDeckUnitEventLimitedBonuses;
			if (array442 != null)
			{
				worldBloomSupportDeckUnitEventLimitedBonuses = array442;
			}
			global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[] array443 = masterDataAll.characterArchiveMysekaiCharacterTalkGroupTags;
			if (array443 != null)
			{
				characterArchiveMysekaiCharacterTalkGroupTags = array443;
			}
			global::Sekai.ApiData.MasterPlayerFrame[] array444 = masterDataAll.playerFrames;
			if (array444 != null)
			{
				playerFrames = array444;
			}
			global::Sekai.ApiData.MasterPlayerFrameGroup[] array445 = masterDataAll.playerFrameGroups;
			if (array445 != null)
			{
				playerFrameGroups = array445;
			}
			global::Sekai.ApiData.MasterPlayerFramePart[] array446 = masterDataAll.playerFrameParts;
			if (array446 != null)
			{
				playerFrameParts = array446;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[] array447 = masterDataAll.mysekaiFixtureIdleTimelines;
			if (array447 != null)
			{
				mysekaiFixtureIdleTimelines = array447;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d[] array448 = masterDataAll.mysekaiFixtureCharacter2ds;
			if (array448 != null)
			{
				mysekaiFixtureCharacter2ds = array448;
			}
			global::Sekai.ApiData.MasterWorldBloomCostume2d[] array449 = masterDataAll.worldBloomCostume2ds;
			if (array449 != null)
			{
				worldBloomCostume2ds = array449;
			}
			MasterOneTimeBehavior[] array450 = masterDataAll.oneTimeBehaviors;
			if (array450 != null)
			{
				oneTimeBehaviors = array450;
			}
			global::Sekai.ApiData.MasterEventHonorBonus[] array451 = masterDataAll.eventHonorBonuses;
			if (array451 != null)
			{
				eventHonorBonuses = array451;
			}
			global::Sekai.ApiData.MasterEventSkillScoreUpLimit[] array452 = masterDataAll.eventSkillScoreUpLimits;
			if (array452 != null)
			{
				eventSkillScoreUpLimits = array452;
			}
			global::Sekai.ApiData.MasterEventCardBonusLimit[] array453 = masterDataAll.eventCardBonusLimits;
			if (array453 != null)
			{
				eventCardBonusLimits = array453;
			}
			global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[] array454 = masterDataAll.eventMysekaiFixtureGameCharacterPerformanceBonusLimits;
			if (array454 != null)
			{
				eventMysekaiFixtureGameCharacterPerformanceBonusLimits = array454;
			}
			global::Sekai.ApiData.MasterEventTotalPowerLimit[] array455 = masterDataAll.eventTotalPowerLimits;
			if (array455 != null)
			{
				eventTotalPowerLimits = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>(array455.Length);
				global::Sekai.ApiData.MasterEventTotalPowerLimit[] array456 = masterDataAll.eventTotalPowerLimits;
				if (array456.Length >= 1)
				{
					long num591 = 0L;
					int num592 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterEventTotalPowerLimit masterEventTotalPowerLimit = array456[(nint)num591];
						eventTotalPowerLimits[masterEventTotalPowerLimit.eventId] = masterEventTotalPowerLimit;
						if (num592 + 1 >= array456.Length)
						{
							break;
						}
						num591 = (uint)(num592 + 1);
						num592++;
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiHousingCompetition[] array457 = masterDataAll.mysekaiHousingCompetitions;
			if (array457 != null)
			{
				mysekaiHousingCompetitions = array457;
			}
			global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[] array458 = masterDataAll.mysekaiHousingCompetitionLotteryHours;
			if (array458 != null)
			{
				mysekaiHousingCompetitionLotteryHours = array458;
			}
			global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[] array459 = masterDataAll.mysekaiHousingCompetitionReviewRanks;
			if (array459 != null)
			{
				mysekaiHousingCompetitionReviewRanks = array459;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[] array460 = masterDataAll.mysekaiFixtureDisassembleResources;
			if (array460 != null)
			{
				mysekaiFixtureDisassembleResources = array460;
			}
			global::Sekai.ApiData.MasterBirthdayParty[] array461 = masterDataAll.birthdayParties;
			if (array461 != null)
			{
				birthdayParties = array461;
			}
			global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] array462 = masterDataAll.birthdayPartyDeliveryRewards;
			if (array462 != null)
			{
				birthdayPartyDeliveryRewards = array462;
			}
			global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] array463 = masterDataAll.birthdayPartyDeliveryTotalRewards;
			if (array463 != null)
			{
				birthdayPartyDeliveryTotalRewards = array463;
			}
			global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[] array464 = masterDataAll.birthdayPartyDeliveryPointBonuses;
			if (array464 != null)
			{
				birthdayPartyDeliveryPointBonuses = array464;
			}
			global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] array465 = masterDataAll.birthdayPartyMysekaiFixtures;
			if (array465 != null)
			{
				birthdayPartyMysekaiFixtures = array465;
			}
			global::Sekai.ApiData.MasterBirthdayPartyScenario[] array466 = masterDataAll.birthdayPartyScenarios;
			if (array466 != null)
			{
				birthdayPartyScenarios = array466;
			}
			virtualLiveGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup>();
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup> list18 = masterDataAll.virtualLiveGroups;
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem> list19;
			if (list18 != null)
			{
				foreach (global::Sekai.ApiData.MasterVirtualLiveGroup item10 in list18)
				{
					virtualLiveGroups.Add(item10.id, item10);
				}
				virtualLiveTransitionItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>();
				list19 = masterDataAll.virtualLiveTransitionItems;
				if (list19 != null)
				{
					goto IL_1d7c5;
				}
			}
			else
			{
				virtualLiveTransitionItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>();
				list19 = masterDataAll.virtualLiveTransitionItems;
				if (list19 != null)
				{
					goto IL_1d7c5;
				}
			}
			goto IL_1d87f;
			IL_1d7c5:
			foreach (global::Sekai.ApiData.MasterVirtualLiveTransitionItem item11 in list19)
			{
				virtualLiveTransitionItems.Add(item11.id, item11);
			}
			IL_1d87f:
			collaborationModes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode>();
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode> list20 = masterDataAll.collaborationModes;
			if (list20 != null)
			{
				foreach (global::Sekai.ApiData.MasterCollaborationMode item12 in list20)
				{
					collaborationModes.Add(item12.id, item12);
				}
			}
			customMusicScoreTags = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreTag>();
			global::Sekai.ApiData.MasterCustomMusicScoreTag[] array467 = masterDataAll.customMusicScoreTags;
			if (array467 != null && array467.Length >= 1)
			{
				long num593 = 0L;
				int num594 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterCustomMusicScoreTag masterCustomMusicScoreTag = array467[(nint)num593];
					customMusicScoreTags.Add(masterCustomMusicScoreTag.id, masterCustomMusicScoreTag);
					if (num594 + 1 >= array467.Length)
					{
						break;
					}
					num593++;
					num594++;
				}
			}
			customMusicScoreDifficultyPlayLevels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel>();
			global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel[] array468 = masterDataAll.customMusicScoreDifficultyPlayLevels;
			if (array468 != null && array468.Length >= 1)
			{
				long num595 = 0L;
				int num596 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel masterCustomMusicScoreDifficultyPlayLevel = array468[(nint)num595];
					customMusicScoreDifficultyPlayLevels.Add(masterCustomMusicScoreDifficultyPlayLevel.id, masterCustomMusicScoreDifficultyPlayLevel);
					if (num596 + 1 >= array468.Length)
					{
						break;
					}
					num595++;
					num596++;
				}
			}
			customMusicScoreOfficialCreatorProfiles = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile>();
			global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile[] array469 = masterDataAll.customMusicScoreOfficialCreatorProfiles;
			if (array469 != null && array469.Length >= 1)
			{
				long num597 = 0L;
				int num598 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile masterCustomMusicScoreOfficialCreatorProfile = array469[(nint)num597];
					customMusicScoreOfficialCreatorProfiles.Add(masterCustomMusicScoreOfficialCreatorProfile.id, masterCustomMusicScoreOfficialCreatorProfile);
					if (num598 + 1 >= array469.Length)
					{
						break;
					}
					num597++;
					num598++;
				}
			}
			customMusicScoreOfficialCreators = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>();
			customMusicScoreOfficialCreatorsByScoreId = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>();
			global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator[] array470 = masterDataAll.customMusicScoreOfficialCreators;
			if (array470 == null || array470.Length < 1)
			{
				return;
			}
			long num599 = 0L;
			int num600 = 0;
			while (true)
			{
				global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator masterCustomMusicScoreOfficialCreator = array470[(nint)num599];
				customMusicScoreOfficialCreators.Add(masterCustomMusicScoreOfficialCreator.id, masterCustomMusicScoreOfficialCreator);
				customMusicScoreOfficialCreatorsByScoreId[masterCustomMusicScoreOfficialCreator.scoreId] = masterCustomMusicScoreOfficialCreator;
				if (num600 + 1 >= array470.Length)
				{
					break;
				}
				num599++;
				num600++;
			}
		}

		

		
	}
}
