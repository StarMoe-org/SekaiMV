using System;
using System.Collections.Generic;
using CP;
using MessagePack.Formatters;
using MessagePack.Formatters.CP;
using MessagePack.Formatters.Sekai;
using MessagePack.Formatters.Sekai.APIData;
using MessagePack.Formatters.Sekai.ApiData;
using MessagePack.Formatters.Sekai.CustomProfile;
using MessagePack.Formatters.Sekai.ImageCache;
using MessagePack.Formatters.Sekai.StoryFavorite;
using Sekai;
using Sekai.APIData;
using Sekai.ApiData;
using Sekai.CustomProfile;
using Sekai.ImageCache;
using Sekai.Live;
using Sekai.Mysekai;
using Sekai.StoryFavorite;
using UnityEngine;

namespace MessagePack.Resolvers
{
	internal static class GeneratedResolverGetFormatterHelper
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, int> lookup;

		static GeneratedResolverGetFormatterHelper()
		{
			lookup = new global::System.Collections.Generic.Dictionary<global::System.Type, int>(2879)
			{
				{
					typeof(global::Sekai.UserResource[]),
					0
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeCost>),
					1
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeRelationChild>),
					2
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeRelationParent>),
					3
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserStampFavoriteTab>),
					4
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserStampFavorite>),
					5
				},
				{
					typeof(global::System.Collections.Generic.List<int>),
					6
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserResource>),
					7
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserGamedata.PaidUnitPrice>),
					8
				},
				{
					typeof(global::Sekai.UserActionSet[]),
					9
				},
				{
					typeof(global::Sekai.UserAreaItem[]),
					10
				},
				{
					typeof(global::Sekai.UserArea[]),
					11
				},
				{
					typeof(global::Sekai.UserCardEpisode[]),
					12
				},
				{
					typeof(global::Sekai.UserCard[]),
					13
				},
				{
					typeof(global::Sekai.UserBonds[]),
					14
				},
				{
					typeof(global::Sekai.UserDeck[]),
					15
				},
				{
					typeof(global::Sekai.UserMusic[]),
					16
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>),
					17
				},
				{
					typeof(global::Sekai.UserMusicResult[]),
					18
				},
				{
					typeof(global::Sekai.UserShopItem[]),
					19
				},
				{
					typeof(global::Sekai.UserShop[]),
					20
				},
				{
					typeof(global::Sekai.UserPracticeTicket[]),
					21
				},
				{
					typeof(global::Sekai.UserSkillPracticeTicket[]),
					22
				},
				{
					typeof(global::Sekai.UserMaterial[]),
					23
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualItem[]),
					24
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[]),
					25
				},
				{
					typeof(global::Sekai.UserGacha[]),
					26
				},
				{
					typeof(global::Sekai.UserGachaBonusPoint[]),
					27
				},
				{
					typeof(global::Sekai.UserEpisodeStatus[]),
					28
				},
				{
					typeof(global::Sekai.UserUnit[]),
					29
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserPresentData>),
					30
				},
				{
					typeof(global::Sekai.UserCostume3DStatus[]),
					31
				},
				{
					typeof(global::Sekai.UserCostume3DShopItem[]),
					32
				},
				{
					typeof(global::Sekai.UserCharacterCostume3D[]),
					33
				},
				{
					typeof(global::Sekai.UserTopic[]),
					34
				},
				{
					typeof(global::Sekai.UserHomeBanner[]),
					35
				},
				{
					typeof(global::Sekai.UserMaterialExchange[]),
					36
				},
				{
					typeof(global::Sekai.UserGachaCeilExchange[]),
					37
				},
				{
					typeof(global::Sekai.UserGachaCeilItem[]),
					38
				},
				{
					typeof(global::Sekai.UserGachaCeilExchangeSubstituteCost[]),
					39
				},
				{
					typeof(global::Sekai.UserBoostItem[]),
					40
				},
				{
					typeof(global::Sekai.UserStamp[]),
					41
				},
				{
					typeof(global::Sekai.UserStampFavoriteTabs[]),
					42
				},
				{
					typeof(global::Sekai.UserStampFavorite[]),
					43
				},
				{
					typeof(global::Sekai.UserCharacter[]),
					44
				},
				{
					typeof(global::Sekai.UserCharacterMissionV2Status[]),
					45
				},
				{
					typeof(global::Sekai.UserCharacterMissionV2[]),
					46
				},
				{
					typeof(global::Sekai.UserMissionStatus[]),
					47
				},
				{
					typeof(global::Sekai.UserNormalMission[]),
					48
				},
				{
					typeof(global::Sekai.UserBeginnerMission[]),
					49
				},
				{
					typeof(global::Sekai.UserBeginnerMissionV2[]),
					50
				},
				{
					typeof(global::Sekai.UserLiveMission[]),
					51
				},
				{
					typeof(global::Sekai.UserEventMission[]),
					52
				},
				{
					typeof(global::Sekai.UserFixCostume[]),
					53
				},
				{
					typeof(global::Sekai.UserHonor[]),
					54
				},
				{
					typeof(global::Sekai.UserHonorMission[]),
					55
				},
				{
					typeof(global::Sekai.UserProfileHonor[]),
					56
				},
				{
					typeof(global::Sekai.UserChallengeLivePlayStatus[]),
					57
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloDeck[]),
					58
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloResult[]),
					59
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloStage[]),
					60
				},
				{
					typeof(global::Sekai.UserChallengeLiveHighScoreReward[]),
					61
				},
				{
					typeof(global::Sekai.UserCharacterLiveUsageCount[]),
					62
				},
				{
					typeof(global::Sekai.UserOneTimeBehavior[]),
					63
				},
				{
					typeof(global::Sekai.UserNews[]),
					64
				},
				{
					typeof(global::Sekai.UserVirtualShopItem[]),
					65
				},
				{
					typeof(global::Sekai.UserVirtualShop[]),
					66
				},
				{
					typeof(global::Sekai.UserVirtualLiveScheduleStatus[]),
					67
				},
				{
					typeof(global::Sekai.UserVirtualLiveBeginnerScheduleStatus[]),
					68
				},
				{
					typeof(global::Sekai.UserArchiveVirtualLiveStatus[]),
					69
				},
				{
					typeof(global::Sekai.UserVirtualLiveReward[]),
					70
				},
				{
					typeof(global::Sekai.UserPanelMissionSheet[]),
					71
				},
				{
					typeof(global::Sekai.UserPanelMissionCampaign[]),
					72
				},
				{
					typeof(global::Sekai.UserPanelMissionAchievedElement[]),
					73
				},
				{
					typeof(global::Sekai.UserPanelMission[]),
					74
				},
				{
					typeof(global::Sekai.UserAvatarAccessory[]),
					75
				},
				{
					typeof(global::Sekai.UserAvatarCostume[]),
					76
				},
				{
					typeof(global::Sekai.UserAvatarSkinColor[]),
					77
				},
				{
					typeof(global::Sekai.UserAvatarCoordinate[]),
					78
				},
				{
					typeof(global::Sekai.UserAvatarMotion[]),
					79
				},
				{
					typeof(global::Sekai.UserAvatarMotionFavorite[]),
					80
				},
				{
					typeof(global::Sekai.UserPenlight[]),
					81
				},
				{
					typeof(global::Sekai.UserLoginBonus[]),
					82
				},
				{
					typeof(global::Sekai.UserGachaTicket[]),
					83
				},
				{
					typeof(global::Sekai.UserReleaseCondition[]),
					84
				},
				{
					typeof(global::Sekai.UserEvent[]),
					85
				},
				{
					typeof(global::Sekai.UserEventItem[]),
					86
				},
				{
					typeof(global::Sekai.UserEventEpisodeStatus[]),
					87
				},
				{
					typeof(global::Sekai.UserEventExchange[]),
					88
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserBillingRefund>),
					89
				},
				{
					typeof(global::Sekai.UserArchiveEventEpisodeStatus[]),
					90
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem>),
					91
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrame[]),
					92
				},
				{
					typeof(global::Sekai.UserFriend[]),
					93
				},
				{
					typeof(global::Sekai.UserGachaWish[]),
					97
				},
				{
					typeof(global::Sekai.UserBoostGranted[]),
					98
				},
				{
					typeof(global::Sekai.UserBoostReceivables[]),
					99
				},
				{
					typeof(global::Sekai.UserMusicAchievement[]),
					100
				},
				{
					typeof(global::Sekai.CustomProfile.UserCustomProfile[]),
					101
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData>),
					102
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>),
					103
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData>),
					104
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData>),
					105
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>),
					106
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData>),
					107
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData>),
					108
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>),
					109
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData>),
					110
				},
				{
					typeof(global::Sekai.CustomProfile.UserCustomProfileCard[]),
					111
				},
				{
					typeof(global::Sekai.CustomProfile.UserCustomProfileResource[]),
					112
				},
				{
					typeof(global::Sekai.CustomProfile.UserCustomProfileResourceUsages[]),
					113
				},
				{
					typeof(global::Sekai.UserStreamingLiveTicket[]),
					114
				},
				{
					typeof(global::Sekai.UserUsedStreamingLiveTickets[]),
					115
				},
				{
					typeof(global::Sekai.UserVirtualLivePamphlet[]),
					116
				},
				{
					typeof(global::Sekai.UserUnprocessedOrder[]),
					117
				},
				{
					typeof(global::Sekai.UserCustomProfileGacha[]),
					118
				},
				{
					typeof(global::Sekai.UserFriendInvitationMission[]),
					119
				},
				{
					typeof(global::Sekai.UserFriendInvitationCampaign[]),
					120
				},
				{
					typeof(global::Sekai.UserFriendInvitationCampaignMissionRewardCounts[]),
					121
				},
				{
					typeof(global::Sekai.UserBondsHonor[]),
					123
				},
				{
					typeof(global::Sekai.UserBondsHonorWord[]),
					124
				},
				{
					typeof(global::Sekai.ApiData.UserHonorBackground[]),
					125
				},
				{
					typeof(global::Sekai.ApiData.UserHonorWord[]),
					126
				},
				{
					typeof(global::Sekai.UserPreliminaryTournamentLiveResult[]),
					127
				},
				{
					typeof(global::Sekai.UserRankMatchSeason[]),
					128
				},
				{
					typeof(global::Sekai.UserGiftGachaWish[]),
					129
				},
				{
					typeof(global::Sekai.UserCategorizedGachaWish[]),
					130
				},
				{
					typeof(global::Sekai.ApiData.UserGachaSelectCharacter[]),
					131
				},
				{
					typeof(global::Sekai.UserBlockData[]),
					132
				},
				{
					typeof(Sekai.UserAdReward[]),
					133
				},
				{
					typeof(global::Sekai.UserMusicMyList[]),
					134
				},
				{
					typeof(global::Sekai.UserGachaFreeResource[]),
					135
				},
				{
					typeof(global::Sekai.UserOfflineEvent[]),
					136
				},
				{
					typeof(global::Sekai.UserPaidVirtualLiveStatus[]),
					137
				},
				{
					typeof(global::Sekai.StoryFavorite.UserStoryFavorite[]),
					138
				},
				{
					typeof(global::Sekai.UserBookmarkedStory[]),
					139
				},
				{
					typeof(global::Sekai.UserEventArchiveCompleteReadReward[]),
					140
				},
				{
					typeof(global::Sekai.ApiData.UserSerialCodeItem[]),
					141
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiTreasureBox[]),
					142
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiMaterial[]),
					143
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiBlueprint[]),
					144
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiItem[]),
					145
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiTool[]),
					146
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiFixture[]),
					147
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCanvas[]),
					148
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture>),
					149
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop>),
					150
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHarvestMap[]),
					151
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>),
					152
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout>),
					153
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>),
					154
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>),
					155
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout>),
					156
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>),
					157
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>),
					158
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout>),
					159
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout>),
					160
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>),
					161
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>),
					162
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingLayout[]),
					163
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGate[]),
					164
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGateCharacter[]),
					165
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiMusicRecord[]),
					166
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[]),
					167
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiConvertObtainResource>),
					168
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiConvertSlot[]),
					169
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiConvertItemHistory[]),
					170
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiPhenomena[]),
					171
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiPhotoDecoration[]),
					172
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiPhoto[]),
					173
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot[]),
					174
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiNormalMission[]),
					175
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiReleaseElement[]),
					176
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiBlueprintShopItem[]),
					177
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiShop[]),
					178
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount[]),
					179
				},
				{
					typeof(global::Sekai.ApiData.UserWorldBloomSupportDeck[]),
					180
				},
				{
					typeof(global::Sekai.ApiData.UserWorldBloom[]),
					181
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserPlatforms>),
					182
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus[]),
					183
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCharacterTalk[]),
					184
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetition[]),
					185
				},
				{
					typeof(global::Sekai.ApiData.UserBirthdayParty[]),
					186
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSystemFixtureAction[]),
					187
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem>),
					188
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>),
					189
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse>),
					190
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse>),
					191
				},
				{
					typeof(global::Sekai.ApiData.UserRateChoiceGachaWish[]),
					192
				},
				{
					typeof(global::Sekai.MasterVirtualLiveSetlist[]),
					193
				},
				{
					typeof(global::Sekai.MasterVirtualLiveSchedule[]),
					194
				},
				{
					typeof(global::Sekai.MasterVirtualLiveBeginnerSchedule[]),
					195
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCharacter[]),
					196
				},
				{
					typeof(global::Sekai.MasterVirtualLiveReward[]),
					197
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerPointReward[]),
					198
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward[]),
					199
				},
				{
					typeof(global::Sekai.MasterVirtualItem[]),
					200
				},
				{
					typeof(global::Sekai.MasterVirtualLiveAppeal[]),
					201
				},
				{
					typeof(global::Sekai.MasterVirtualLiveBackgroundMusic[]),
					202
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLive>),
					203
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveSchedule>),
					204
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveBeginnerSchedule>),
					205
				},
				{
					typeof(global::Sekai.MusicSelectMVFilterType[]),
					206
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, byte[]>),
					207
				},
				{
					typeof(global::System.Collections.Generic.List<string>),
					209
				},
				{
					typeof(global::System.Collections.Generic.KeyValuePair<int, int>),
					211
				},
				{
					typeof(global::Sekai.UserStoryEpisodeBookmark[]),
					212
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalk[]),
					213
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserPlayerFrameAttach>),
					216
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonPlayableTime[]),
					217
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierMusic[]),
					218
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierReward[]),
					219
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels[]),
					220
				},
				{
					typeof(global::Sekai.MasterMissionReward[]),
					221
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCustomProfileGachaShopGameCharacter>),
					223
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, string>),
					224
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSettingData>),
					225
				},
				{
					typeof(global::System.Collections.Generic.List<long>),
					230
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay>),
					231
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponse>),
					232
				},
				{
					typeof(global::Sekai.MasterSpecialStoryEpisode[]),
					233
				},
				{
					typeof(global::Sekai.UserCardMasterLessonResponse.UserMasterLessonReward[]),
					234
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest>),
					235
				},
				{
					typeof(global::Sekai.StoryFavorite.FriendStoryFavoriteStatus[]),
					236
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.UserDeck>),
					237
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserCharacterCostume3D>),
					238
				},
				{
					typeof(global::Sekai.MasterShopItemCost[]),
					239
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor>),
					240
				},
				{
					typeof(global::Sekai.MasterUnitStoryEpisode[]),
					241
				},
				{
					typeof(global::Sekai.MasterUnitStoryChapter[]),
					242
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse>),
					243
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit>),
					244
				},
				{
					typeof(global::System.Collections.Generic.HashSet<int>),
					245
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserStamp>),
					246
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>),
					248
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>>),
					249
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleClientMetaElement>),
					250
				},
				{
					typeof(global::Sekai.RuleAgreements[]),
					251
				},
				{
					typeof(global::Sekai.MasterHonorLevel[]),
					252
				},
				{
					typeof(global::Sekai.MasterCostume3dShopItemCost[]),
					253
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserStampUseHistory>),
					254
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>),
					257
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>),
					258
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>>),
					259
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>),
					261
				},
				{
					typeof(global::Sekai.StoryFavorite.FriendStoryFavoriteComment[]),
					262
				},
				{
					typeof(global::Sekai.CardRarityFilterType[]),
					264
				},
				{
					typeof(global::Sekai.SkillFilterType[]),
					265
				},
				{
					typeof(global::Sekai.CardList.FilterCostumeType[]),
					266
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.CharaTicketItemFilterDialog.SettingData>),
					267
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserFriendRequestCacheData>),
					268
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, int>),
					269
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, long>),
					270
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MVCacheEntry>),
					271
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<long, long>),
					273
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, bool>),
					275
				},
				{
					typeof(global::Sekai.VLVisibleAvatar?),
					281
				},
				{
					typeof(global::Sekai.VLQuality?),
					282
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserInvitation>),
					289
				},
				{
					typeof(global::Sekai.UnitUpdateExpResult[]),
					290
				},
				{
					typeof(global::Sekai.SystemAppVersion[]),
					291
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameCutinCharacters>),
					292
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter>),
					294
				},
				{
					typeof(global::Sekai.MasterCardParameter[]),
					295
				},
				{
					typeof(global::Sekai.MasterSpecialTrainingCost[]),
					296
				},
				{
					typeof(global::Sekai.MasterMasterLessonAchieveResource[]),
					297
				},
				{
					typeof(global::Sekai.MasterCardExchangeResource[]),
					298
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLiveShopCost[]),
					299
				},
				{
					typeof(global::Sekai.DeckCardUpdateExpResult[]),
					300
				},
				{
					typeof(global::Sekai.UserBondsUpdateExpResult[]),
					301
				},
				{
					typeof(global::Sekai.LimitedTermScoreRankRewardResult[]),
					302
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserRateChoiceGachaWishRequest.RateChoiceGachaDetail>),
					304
				},
				{
					typeof(global::Sekai.MasterMusicDifficulty[]),
					305
				},
				{
					typeof(global::Sekai.MasterMusicVocalCharacter[]),
					306
				},
				{
					typeof(global::Sekai.MasterMusicVocal[]),
					307
				},
				{
					typeof(global::Sekai.MasterMusicAchievement[]),
					308
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>),
					309
				},
				{
					typeof(global::Sekai.MVOnlyDeckCharacterLocalData[]),
					310
				},
				{
					typeof(global::Sekai.MVOnlyDeckCostumeLocalData[]),
					311
				},
				{
					typeof(global::Sekai.ResourceBoxDetail[]),
					313
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool>),
					317
				},
				{
					typeof(global::Sekai.UserMvDeck[]),
					318
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingCompetitionBackNumber>),
					321
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule>),
					323
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingCompetitionBanInfo>),
					324
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumber>),
					325
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, int>),
					326
				},
				{
					typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>>),
					327
				},
				{
					typeof(global::Sekai.UserBoostItemRequest.Cost[]),
					329
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.BulkHarvestFixture>),
					330
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop>),
					331
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed>),
					332
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>),
					333
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>),
					334
				},
				{
					typeof(global::Sekai.StoryFavorite.UserStoryComment[]),
					335
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserEvent>),
					336
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserEventItem>),
					337
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserDeferredBillingAPIRequest>),
					338
				},
				{
					typeof(global::Sekai.EventRankingReward[]),
					340
				},
				{
					typeof(global::Sekai.EventRankingRewardRange[]),
					341
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserShopItemData>),
					343
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserPresentHistoryData>),
					346
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRankObtainedExp[]),
					347
				},
				{
					typeof(global::Sekai.MasterGameCharacter[]),
					348
				},
				{
					typeof(global::Sekai.MasterOutsideCharacter[]),
					349
				},
				{
					typeof(global::Sekai.MasterUnitProfile[]),
					350
				},
				{
					typeof(global::Sekai.MasterActionSet[]),
					351
				},
				{
					typeof(global::Sekai.MasterArea[]),
					352
				},
				{
					typeof(global::Sekai.MasterCharacter2D[]),
					353
				},
				{
					typeof(global::Sekai.MasterCard[]),
					354
				},
				{
					typeof(global::Sekai.MasterSkillEffectDetail[]),
					355
				},
				{
					typeof(global::Sekai.MasterSkillEffect[]),
					356
				},
				{
					typeof(global::Sekai.MasterSkill[]),
					357
				},
				{
					typeof(global::Sekai.MasterCardEpisode[]),
					358
				},
				{
					typeof(global::Sekai.MasterCardRarity[]),
					359
				},
				{
					typeof(global::Sekai.ApiData.MasterCardSupply[]),
					360
				},
				{
					typeof(global::Sekai.ApiData.MasterCardSupplyGroup[]),
					361
				},
				{
					typeof(global::Sekai.MasterMusic[]),
					362
				},
				{
					typeof(global::Sekai.MasterMusicArtist[]),
					363
				},
				{
					typeof(global::Sekai.MasterMusicTag[]),
					364
				},
				{
					typeof(global::Sekai.MasterMusicCollaboration[]),
					365
				},
				{
					typeof(global::Sekai.MasterMusicDanceMembers[]),
					366
				},
				{
					typeof(global::Sekai.MasterMusicVideoCharacter[]),
					367
				},
				{
					typeof(global::Sekai.MasterReleaseCondition[]),
					368
				},
				{
					typeof(global::Sekai.MasterPlayLevelScore[]),
					369
				},
				{
					typeof(global::Sekai.MasterShop[]),
					370
				},
				{
					typeof(global::Sekai.MasterShopItem[]),
					371
				},
				{
					typeof(global::Sekai.MasterCostume3DShopItem[]),
					372
				},
				{
					typeof(global::Sekai.MasterAreaItem[]),
					373
				},
				{
					typeof(global::Sekai.MasterAreaItemLevel[]),
					374
				},
				{
					typeof(global::Sekai.MasterMaterial[]),
					375
				},
				{
					typeof(global::Sekai.MasterIngamePlayLevels[]),
					376
				},
				{
					typeof(global::Sekai.MasterIngameNotes[]),
					377
				},
				{
					typeof(global::Sekai.MasterIngameNoteJudges[]),
					378
				},
				{
					typeof(global::Sekai.MasterIngameCombos[]),
					379
				},
				{
					typeof(global::Sekai.MasterIngameCutins[]),
					380
				},
				{
					typeof(global::Sekai.MasterIngameCutinCharacters[]),
					381
				},
				{
					typeof(global::Sekai.MasterIngameJudgeFrame[]),
					382
				},
				{
					typeof(global::Sekai.MasterGachaBehavior[]),
					383
				},
				{
					typeof(global::Sekai.MasterGachaPickup[]),
					384
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterGachaDetail>),
					385
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterGachaCardRarityRate>),
					386
				},
				{
					typeof(global::Sekai.MasterGacha[]),
					387
				},
				{
					typeof(global::Sekai.MasterGachaBonus[]),
					388
				},
				{
					typeof(global::Sekai.MasterGachaBonusPoint[]),
					389
				},
				{
					typeof(global::Sekai.MasterGachaExtra[]),
					390
				},
				{
					typeof(global::Sekai.MasterGachaTabParent[]),
					391
				},
				{
					typeof(global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup[]),
					392
				},
				{
					typeof(global::Sekai.ApiData.MasterGachaBonusRewardItemGroup[]),
					393
				},
				{
					typeof(global::Sekai.MasterGachaFreebieGroup[]),
					394
				},
				{
					typeof(global::Sekai.MasterGachaCharacterBonus[]),
					395
				},
				{
					typeof(global::Sekai.ApiData.MasterRateChoiceGachaWish[]),
					396
				},
				{
					typeof(global::Sekai.MasterCustomProfileGachaTabParent[]),
					397
				},
				{
					typeof(global::Sekai.MasterGiftGachaExchange[]),
					398
				},
				{
					typeof(global::Sekai.MasterPracticeTicket[]),
					399
				},
				{
					typeof(global::Sekai.MasterSkillPracticeTicket[]),
					400
				},
				{
					typeof(global::Sekai.MasterLevel[]),
					401
				},
				{
					typeof(global::Sekai.MasterUnitStoryEpisodeGroup[]),
					402
				},
				{
					typeof(global::Sekai.MasterUnitStory[]),
					403
				},
				{
					typeof(global::Sekai.MasterSpecialStory[]),
					404
				},
				{
					typeof(Sekai.MasterConfig[]),
					405
				},
				{
					typeof(global::Sekai.MasterCostume3D[]),
					406
				},
				{
					typeof(global::Sekai.MasterCostume3DModel[]),
					407
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]),
					408
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume3dModelDefaultHair[]),
					409
				},
				{
					typeof(global::Sekai.MasterCardCostume3D[]),
					410
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume2d[]),
					411
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit[]),
					412
				},
				{
					typeof(global::Sekai.MasterTopic[]),
					413
				},
				{
					typeof(global::Sekai.MasterRuleSlide[]),
					414
				},
				{
					typeof(global::Sekai.MasterLiveStage[]),
					415
				},
				{
					typeof(global::Sekai.MasterMultiLiveLobby[]),
					416
				},
				{
					typeof(global::Sekai.MasterLessonCost[]),
					417
				},
				{
					typeof(global::Sekai.MasterMasterLesson[]),
					418
				},
				{
					typeof(global::Sekai.MasterMasterLessonReward[]),
					419
				},
				{
					typeof(global::Sekai.MasterCardSkillCost[]),
					420
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchange>),
					421
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>),
					424
				},
				{
					typeof(global::Sekai.ApiData.MasterHomeExchangeButton[]),
					425
				},
				{
					typeof(global::Sekai.MasterJewelBehavior[]),
					426
				},
				{
					typeof(global::Sekai.MasterBoostItem[]),
					427
				},
				{
					typeof(global::Sekai.ApiData.MasterGoogleAchievement[]),
					428
				},
				{
					typeof(global::Sekai.MasterStamp[]),
					429
				},
				{
					typeof(global::Sekai.CharacterRankAchieveResource[]),
					430
				},
				{
					typeof(global::Sekai.MasterCharacterRank[]),
					431
				},
				{
					typeof(global::Sekai.MasterSystemLive2D[]),
					433
				},
				{
					typeof(global::Sekai.MasterNormalMission[]),
					435
				},
				{
					typeof(global::Sekai.MasterBeginnerMission[]),
					436
				},
				{
					typeof(global::Sekai.MasterBeginnerMissionV2[]),
					437
				},
				{
					typeof(global::Sekai.MasterHonorMission[]),
					438
				},
				{
					typeof(global::Sekai.MasterHonorMissionTypeOrder[]),
					439
				},
				{
					typeof(global::Sekai.MasterEventMission[]),
					440
				},
				{
					typeof(Sekai.MasterEventMissionSelectableReward[]),
					441
				},
				{
					typeof(global::Sekai.MasterLiveMission[]),
					442
				},
				{
					typeof(global::Sekai.MasterLiveMissionPeriod[]),
					443
				},
				{
					typeof(global::Sekai.MasterPenlight[]),
					444
				},
				{
					typeof(global::Sekai.MasterPenlightColor[]),
					445
				},
				{
					typeof(global::Sekai.MasterResourceBox[]),
					446
				},
				{
					typeof(global::Sekai.MasterAreaPlaylist[]),
					447
				},
				{
					typeof(global::Sekai.MasterTip[]),
					448
				},
				{
					typeof(global::Sekai.MasterGachaCeilItem[]),
					449
				},
				{
					typeof(global::Sekai.MasterGachaCeilExchangeSubstituteCost[]),
					450
				},
				{
					typeof(global::Sekai.MasterGachaCeilExchange[]),
					451
				},
				{
					typeof(global::Sekai.MasterGachaCeilExchangeSummary[]),
					452
				},
				{
					typeof(global::Sekai.MasterPlayerRankReward[]),
					453
				},
				{
					typeof(global::Sekai.MasterCharacterProfile[]),
					454
				},
				{
					typeof(global::Sekai.MasterHonor[]),
					455
				},
				{
					typeof(global::Sekai.MasterHonorGroup[]),
					456
				},
				{
					typeof(global::Sekai.ChallengeLiveDetail[]),
					457
				},
				{
					typeof(global::Sekai.MasterChallengeLive[]),
					458
				},
				{
					typeof(global::Sekai.MasterChallengeLiveDeck[]),
					459
				},
				{
					typeof(global::Sekai.MasterChallengeLiveStage[]),
					460
				},
				{
					typeof(global::Sekai.MasterChallengeLiveStageEx[]),
					461
				},
				{
					typeof(global::Sekai.MasterChallengeLiveHighScoreReward[]),
					462
				},
				{
					typeof(global::Sekai.MasterChallengeLiveCharacter[]),
					463
				},
				{
					typeof(global::Sekai.MasterChallengeLivePlayDayReward[]),
					464
				},
				{
					typeof(global::Sekai.MasterChallengeLivePlayDayRewardPeriod[]),
					465
				},
				{
					typeof(global::Sekai.MasterVirtualLive[]),
					466
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessage[]),
					467
				},
				{
					typeof(global::Sekai.MasterPanelMissionReward[]),
					468
				},
				{
					typeof(global::Sekai.MasterPanelMission[]),
					469
				},
				{
					typeof(global::Sekai.MasterPanelMissionSheet[]),
					470
				},
				{
					typeof(global::Sekai.MasterPanelMissionSheetGroup[]),
					471
				},
				{
					typeof(global::Sekai.MasterPanelMissionCampaign[]),
					472
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit[]),
					473
				},
				{
					typeof(global::Sekai.MasterGameCharacterUnit[]),
					474
				},
				{
					typeof(global::Sekai.MasterWording[]),
					475
				},
				{
					typeof(global::Sekai.MasterAvatarAccessory[]),
					476
				},
				{
					typeof(global::Sekai.MasterAvatarCostume[]),
					477
				},
				{
					typeof(global::Sekai.MasterAvatarMotion[]),
					478
				},
				{
					typeof(global::Sekai.MasterAvatarSkinColor[]),
					479
				},
				{
					typeof(global::Sekai.MasterAvatarCoordinate[]),
					480
				},
				{
					typeof(global::Sekai.MasterVirtualShopItem[]),
					481
				},
				{
					typeof(global::Sekai.MasterVirtualShop[]),
					482
				},
				{
					typeof(global::Sekai.MasterNGWord[]),
					483
				},
				{
					typeof(global::Sekai.MasterCharacter3D[]),
					484
				},
				{
					typeof(global::Sekai.MasterBillingShopItem[]),
					485
				},
				{
					typeof(global::Sekai.MasterBillingShopItemGroup[]),
					486
				},
				{
					typeof(global::Sekai.MasterBillingShopItemExchangeCost[]),
					487
				},
				{
					typeof(global::Sekai.MasterBiilingProduct[]),
					488
				},
				{
					typeof(global::Sekai.MasterColorfulPass[]),
					489
				},
				{
					typeof(global::Sekai.MasterColorfulPassV2[]),
					490
				},
				{
					typeof(global::Sekai.MasterLiveMissionPath[]),
					491
				},
				{
					typeof(global::Sekai.MasterLoginBonus[]),
					492
				},
				{
					typeof(global::Sekai.MasterBeginnerLoginBonus[]),
					493
				},
				{
					typeof(global::Sekai.MasterBeginnerLoginBonusSummary[]),
					494
				},
				{
					typeof(global::Sekai.MasterLimitedLoginBonus[]),
					495
				},
				{
					typeof(global::Sekai.MasterLoginBonusLive2D[]),
					496
				},
				{
					typeof(global::Sekai.MasterGachaTicket[]),
					497
				},
				{
					typeof(global::Sekai.MasterFacility[]),
					498
				},
				{
					typeof(global::Sekai.MasterBoost[]),
					499
				},
				{
					typeof(global::Sekai.MasterEpisodeCharacter[]),
					500
				},
				{
					typeof(global::Sekai.MasterEpisodeBackgroundMusic[]),
					501
				},
				{
					typeof(global::Sekai.MasterEpisodeMusicVideoCostume[]),
					502
				},
				{
					typeof(global::Sekai.MasterEvent[]),
					503
				},
				{
					typeof(global::Sekai.MasterEventDeckBonus[]),
					510
				},
				{
					typeof(global::Sekai.ApiData.MasterEventShuffleUnitBonus[]),
					511
				},
				{
					typeof(global::Sekai.MasterEventRarityBonusRate[]),
					512
				},
				{
					typeof(global::Sekai.MasterEventItem[]),
					513
				},
				{
					typeof(global::Sekai.MasterEventStory[]),
					516
				},
				{
					typeof(global::Sekai.MasterEventExchangeSummary[]),
					517
				},
				{
					typeof(global::Sekai.MasterPreliminaryTournament[]),
					520
				},
				{
					typeof(global::Sekai.MasterEventStoryUnit[]),
					521
				},
				{
					typeof(global::Sekai.MasterEventCard[]),
					522
				},
				{
					typeof(global::Sekai.MasterEventMusic[]),
					523
				},
				{
					typeof(global::Sekai.ApiData.MasterEventBreakTime[]),
					524
				},
				{
					typeof(global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina[]),
					525
				},
				{
					typeof(global::Sekai.MasterBoostPresent[]),
					526
				},
				{
					typeof(global::Sekai.MasterBoostPresentCost[]),
					527
				},
				{
					typeof(global::Sekai.MasterAppeal[]),
					528
				},
				{
					typeof(global::Sekai.MasterGameCharacterUnit3DMotion[]),
					529
				},
				{
					typeof(global::Sekai.MasterStreamingLiveBGM[]),
					530
				},
				{
					typeof(global::Sekai.CustomProfile.MasterTextColor[]),
					531
				},
				{
					typeof(global::Sekai.CustomProfile.MasterResource[]),
					532
				},
				{
					typeof(global::Sekai.CustomProfile.MasterFont[]),
					533
				},
				{
					typeof(global::Sekai.CustomProfile.MasterResourceExcludeCard[]),
					534
				},
				{
					typeof(global::Sekai.MasterCustomProfileCharacterIconResource[]),
					535
				},
				{
					typeof(global::Sekai.MasterCustomProfileMaterialResource[]),
					536
				},
				{
					typeof(global::Sekai.MasterCustomProfileUserInterfaceIconResource[]),
					537
				},
				{
					typeof(global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior[]),
					538
				},
				{
					typeof(global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail[]),
					539
				},
				{
					typeof(global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha[]),
					540
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomProfileGachaShop[]),
					541
				},
				{
					typeof(global::Sekai.ApiData.MasterCollectionShopTab[]),
					542
				},
				{
					typeof(global::Sekai.MasterStreamingLiveTicket[]),
					543
				},
				{
					typeof(global::Sekai.MasterBondsHonorWord[]),
					544
				},
				{
					typeof(global::Sekai.ApiData.MasterHonorBackground[]),
					545
				},
				{
					typeof(global::Sekai.ApiData.MasterHonorWord[]),
					546
				},
				{
					typeof(global::Sekai.MasterFriendInvitationCampaignMissionReward[]),
					547
				},
				{
					typeof(global::Sekai.MasterFriendInvitationCampaignMission[]),
					548
				},
				{
					typeof(global::Sekai.MasterFriendInvitationCampaign[]),
					549
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorLevel>),
					555
				},
				{
					typeof(global::Sekai.MasterBondsHonor[]),
					556
				},
				{
					typeof(global::Sekai.MasterSpecialSeason[]),
					557
				},
				{
					typeof(global::Sekai.MasterSpecialSeasonArea[]),
					558
				},
				{
					typeof(global::Sekai.MasterBond[]),
					559
				},
				{
					typeof(global::Sekai.MasterBondsReward[]),
					560
				},
				{
					typeof(global::Sekai.MasterBondLive2d[]),
					561
				},
				{
					typeof(global::Sekai.MasterBondRankUpLive2d[]),
					562
				},
				{
					typeof(global::Sekai.MasterVirtualBoothShop[]),
					563
				},
				{
					typeof(global::Sekai.MasterClientConfig[]),
					564
				},
				{
					typeof(global::Sekai.MasterIngameNoteJudgeTechnicalScore[]),
					565
				},
				{
					typeof(global::Sekai.MasterRankMatchPenalty[]),
					566
				},
				{
					typeof(global::Sekai.MasterRankMatchPlacement[]),
					567
				},
				{
					typeof(global::Sekai.MasterRankMatchBonusPointCondition[]),
					568
				},
				{
					typeof(global::Sekai.MasterRankMatchTier[]),
					569
				},
				{
					typeof(global::Sekai.MasterRankMatchGrade[]),
					570
				},
				{
					typeof(global::Sekai.MasterRankMatchClass[]),
					571
				},
				{
					typeof(global::Sekai.MasterRankMatchSeason[]),
					572
				},
				{
					typeof(global::Sekai.MasterRankMatchTierBonusPoint[]),
					573
				},
				{
					typeof(global::Sekai.MasterVirtualLivePamphlet[]),
					574
				},
				{
					typeof(global::Sekai.MasterMusicAssetVariant[]),
					575
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicCategory[]),
					576
				},
				{
					typeof(global::Sekai.MasterMusicOriginal[]),
					577
				},
				{
					typeof(global::Sekai.MasterLimitedTitleScreen[]),
					578
				},
				{
					typeof(global::Sekai.MasterCharacterMissionV2[]),
					579
				},
				{
					typeof(global::Sekai.MasterCharacterMissionV2Ex[]),
					580
				},
				{
					typeof(global::Sekai.MasterCharacterMissionV2ParameterGroup[]),
					581
				},
				{
					typeof(global::Sekai.MasterCharacterMissionV2AreaItem[]),
					582
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLive[]),
					583
				},
				{
					typeof(global::Sekai.MasterStreamingLiveSetlist[]),
					584
				},
				{
					typeof(global::Sekai.MasterStreamingLiveArchive[]),
					585
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLiveShopItem[]),
					586
				},
				{
					typeof(global::Sekai.MasterStreamingLiveCategory[]),
					587
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLiveShopItemGroup[]),
					588
				},
				{
					typeof(global::Sekai.ApiData.MasterLimitedTimeMusic[]),
					589
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloom[]),
					590
				},
				{
					typeof(global::Sekai.MasterVirtualItemRelation[]),
					591
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessageRelation[]),
					592
				},
				{
					typeof(global::Sekai.MasterAnother3dmvCutIn[]),
					593
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus[]),
					594
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonus[]),
					595
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonus[]),
					596
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]),
					597
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[]),
					598
				},
				{
					typeof(Sekai.MasterCardExtra[]),
					599
				},
				{
					typeof(Sekai.MasterSubGameCharacter[]),
					600
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicSoundTrack[]),
					601
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicSoundTrackCategory[]),
					602
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveVoice[]),
					603
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[]),
					604
				},
				{
					typeof(global::Sekai.ApiData.MasterLiveClearVoice[]),
					605
				},
				{
					typeof(Sekai.MasterAdReward[]),
					606
				},
				{
					typeof(global::Sekai.MasterMaterialAutoExchangeMusicVocals[]),
					607
				},
				{
					typeof(Sekai.MasterAreaSpiritWorldTreeReactionLottery[]),
					608
				},
				{
					typeof(Sekai.MasterAreaSpiritWorldTree[]),
					609
				},
				{
					typeof(global::Sekai.ApiData.MasterAreaDecoration[]),
					610
				},
				{
					typeof(global::Sekai.MasterStoryMission[]),
					611
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterSerialCodeCampaignReward>),
					612
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeCampaign[]),
					613
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeItem[]),
					614
				},
				{
					typeof(global::Sekai.MasterBillingShopTabParents[]),
					615
				},
				{
					typeof(global::Sekai.MasterBillingShopTabChildren[]),
					616
				},
				{
					typeof(Sekai.MasterVirtualShopItemFirstPurchaseBonus[]),
					617
				},
				{
					typeof(global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]),
					618
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[]),
					619
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]),
					620
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[]),
					621
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayParty[]),
					622
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[]),
					623
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[]),
					624
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[]),
					625
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[]),
					626
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyScenario[]),
					627
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFrame[]),
					628
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFrameGroup[]),
					629
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFramePart[]),
					630
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomCostume2d[]),
					631
				},
				{
					typeof(global::Sekai.MasterOneTimeBehavior[]),
					632
				},
				{
					typeof(global::Sekai.ApiData.MasterEventHonorBonus[]),
					633
				},
				{
					typeof(global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]),
					634
				},
				{
					typeof(global::Sekai.ApiData.MasterEventCardBonusLimit[]),
					635
				},
				{
					typeof(global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[]),
					636
				},
				{
					typeof(global::Sekai.ApiData.MasterEventTotalPowerLimit[]),
					637
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup>),
					638
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem>),
					639
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode>),
					640
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomMusicScoreTag[]),
					641
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel[]),
					642
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile[]),
					643
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator[]),
					644
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSite[]),
					645
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteLevel[]),
					646
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteGroup[]),
					647
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteLayout[]),
					648
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMaterial[]),
					649
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiItem[]),
					650
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTool[]),
					651
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprint[]),
					652
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintTerm[]),
					653
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup[]),
					654
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[]),
					655
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRankRelease[]),
					656
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[]),
					657
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiStamina[]),
					658
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteBgm[]),
					659
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomena[]),
					660
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor[]),
					661
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomenaGroup[]),
					662
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomenaBgm[]),
					663
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixture[]),
					664
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline[]),
					665
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[]),
					666
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout[]),
					667
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureTag[]),
					668
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureTagGroup[]),
					669
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureTabView[]),
					670
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureMainGenre[]),
					671
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureSubGenre[]),
					672
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiItemTab[]),
					673
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMaterialTab[]),
					674
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiToolTab[]),
					675
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSystemFixture[]),
					676
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon[]),
					677
				},
				{
					typeof(global::Sekai.ApiData.MasterPenlightUnit[]),
					678
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost[]),
					679
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost[]),
					680
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePutSound[]),
					681
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[]),
					682
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[]),
					683
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[]),
					684
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[]),
					685
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiShop[]),
					686
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiShopCost[]),
					687
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[]),
					688
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialTalk[]),
					689
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialCutScene[]),
					690
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique[]),
					691
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion[]),
					692
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction[]),
					693
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCutScene[]),
					694
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication[]),
					695
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet[]),
					696
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting[]),
					697
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition[]),
					698
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue[]),
					699
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[]),
					700
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry[]),
					701
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[]),
					702
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup[]),
					703
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup[]),
					704
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup[]),
					705
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon[]),
					706
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[]),
					707
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk[]),
					708
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction[]),
					709
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm[]),
					710
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication[]),
					711
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall[]),
					712
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGate[]),
					713
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateLevel[]),
					714
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateMaterialGroup[]),
					715
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate[]),
					716
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[]),
					717
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateSkin[]),
					718
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateCommonSkin[]),
					719
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateUnitSkin[]),
					720
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[]),
					721
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCustomFixture[]),
					722
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePlant[]),
					723
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRank[]),
					724
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMusicRecord[]),
					725
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation[]),
					726
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation[]),
					727
				},
				{
					typeof(global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[]),
					728
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial[]),
					729
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRecycleResource[]),
					730
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[]),
					731
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup[]),
					732
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItem[]),
					733
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItemTab[]),
					734
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[]),
					735
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[]),
					736
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[]),
					737
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[]),
					738
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[]),
					739
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePossession[]),
					740
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMaterialPossession[]),
					741
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhotoDecoration[]),
					742
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhotoEffect[]),
					743
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiNormalMissionSheet[]),
					744
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiNormalMission[]),
					745
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiNormalMissionReward[]),
					746
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp[]),
					747
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMissionPass[]),
					748
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[]),
					749
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[]),
					750
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[]),
					751
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureLabel[]),
					752
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintShop[]),
					753
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteFootstep[]),
					754
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureFootstep[]),
					755
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint[]),
					756
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialUseResource[]),
					757
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit[]),
					758
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup[]),
					759
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup[]),
					760
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiReleaseElement[]),
					761
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[]),
					762
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[]),
					763
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiHousingExhibition[]),
					764
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction[]),
					765
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[]),
					766
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d[]),
					767
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiHousingCompetition[]),
					768
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[]),
					769
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[]),
					770
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[]),
					771
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter>),
					772
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter>),
					773
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile>),
					774
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet>),
					775
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea>),
					776
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D>),
					777
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard>),
					778
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>),
					779
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>),
					780
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward>),
					781
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill>),
					782
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode>),
					783
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>),
					784
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply>),
					785
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup>),
					786
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>),
					787
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration>),
					788
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty>),
					789
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>),
					790
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>),
					791
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>),
					792
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>),
					793
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>),
					794
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShopItem[]>),
					795
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem>),
					796
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]>),
					797
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial>),
					798
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels>),
					799
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNotes>),
					800
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNoteJudges>),
					801
				},
				{
					typeof(global::System.Collections.Generic.KeyValuePair<int, float>),
					802
				},
				{
					typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>),
					803
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins>),
					804
				},
				{
					typeof(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>),
					805
				},
				{
					typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>>),
					806
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileGachaTabParent>),
					807
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket>),
					808
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket>),
					809
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>),
					810
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>),
					811
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup>),
					812
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>),
					813
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>),
					814
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig>),
					815
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D>),
					816
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]>),
					817
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel>),
					818
				},
				{
					typeof(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>),
					819
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>),
					820
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]>),
					821
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit>),
					822
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>),
					823
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide>),
					824
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage>),
					825
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMultiLiveLobby>),
					826
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>),
					827
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>),
					828
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>),
					829
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>),
					830
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost>),
					831
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange>),
					832
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior>),
					833
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostItem>),
					834
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp>),
					835
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank>),
					836
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>),
					837
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>),
					838
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal>),
					840
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement>),
					841
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers>),
					842
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>),
					843
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>),
					844
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>),
					845
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>),
					846
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>),
					847
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>),
					848
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission>),
					849
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission>),
					850
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMissionV2>),
					851
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorMission>),
					852
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMission>),
					854
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMission>),
					855
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMissionSelectableReward>),
					856
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPeriod>),
					857
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight>),
					858
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor>),
					859
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist>),
					860
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilItem>),
					861
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary>),
					862
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward>),
					863
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile>),
					864
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor>),
					865
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup>),
					866
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive>),
					867
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>),
					868
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>),
					869
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>),
					870
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>),
					871
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>),
					872
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>),
					873
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>),
					874
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>),
					875
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter>),
					876
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>),
					877
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage>),
					878
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>),
					879
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPanelMissionCampaign>),
					880
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterWording>),
					881
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory>),
					882
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume>),
					883
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion>),
					884
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor>),
					885
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate>),
					886
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>),
					887
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShopItem>),
					888
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem>),
					889
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>),
					890
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>),
					891
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit>),
					892
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D>),
					893
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItem>),
					894
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemGroup>),
					895
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemExchangeCost>),
					896
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct>),
					897
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPass>),
					898
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPassV2>),
					899
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPath>),
					900
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus>),
					901
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonus>),
					902
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonusSummary>),
					903
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLimitedLoginBonus>),
					904
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonusLive2D>),
					905
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTicket>),
					906
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility>),
					907
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoost>),
					908
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>),
					909
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>),
					910
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>),
					911
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic>),
					912
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume>),
					913
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent>),
					914
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>),
					915
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>),
					916
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus>),
					924
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>),
					925
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>),
					926
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>),
					927
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>),
					928
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>),
					929
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate>),
					930
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>),
					931
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>),
					932
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem>),
					933
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory>),
					934
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary>),
					936
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEventCard>),
					937
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>),
					938
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime>),
					939
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>),
					940
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>>),
					941
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresent>),
					942
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresentCost>),
					943
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal>),
					944
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion>),
					945
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>),
					946
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>),
					947
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterTextColor>),
					948
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>),
					949
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>>),
					950
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource>),
					951
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource>),
					952
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource>),
					953
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard>),
					954
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont>),
					955
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>),
					956
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileGachaShop>),
					957
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>),
					958
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord>),
					959
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground>),
					960
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord>),
					961
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFriendInvitationCampaign>),
					962
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor>),
					971
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>),
					972
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>),
					973
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>),
					974
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>),
					975
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameNoteJudgeTechnicalScore>),
					976
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>),
					977
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement>),
					978
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition>),
					979
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>),
					980
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade>),
					981
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass>),
					982
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>),
					983
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint>),
					984
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet>),
					985
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>),
					986
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2>),
					987
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2Ex>),
					988
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>),
					989
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>>),
					990
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2AreaItem>),
					991
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive>),
					992
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice>),
					993
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>),
					994
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice>),
					995
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>),
					996
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup>),
					997
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>),
					998
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode>),
					999
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreTag>),
					1000
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel>),
					1001
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile>),
					1002
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>),
					1003
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixture>),
					1004
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon>),
					1005
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixture>),
					1006
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCustomFixture>),
					1007
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlant>),
					1008
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag>),
					1009
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup>),
					1010
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTabView>),
					1011
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureMainGenre>),
					1012
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureSubGenre>),
					1013
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline>),
					1014
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout>),
					1015
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItemTab>),
					1016
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialTab>),
					1017
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiToolTab>),
					1018
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterial>),
					1019
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSite>),
					1020
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomena>),
					1021
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor>),
					1022
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>),
					1023
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>>),
					1024
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBgm>),
					1025
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePutSound>),
					1026
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiShop>),
					1027
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>),
					1028
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>>),
					1029
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk>),
					1030
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialTalk>),
					1031
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialCutScene>),
					1032
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique>),
					1033
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCutScene>),
					1034
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication>),
					1035
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion>),
					1036
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction>),
					1037
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint>),
					1038
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet>),
					1039
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting>),
					1040
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue>),
					1041
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition>),
					1042
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk>),
					1043
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry>),
					1044
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition>),
					1045
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup>),
					1046
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup>),
					1047
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup>),
					1048
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon>),
					1049
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline>),
					1050
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk>),
					1051
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction>),
					1052
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm>),
					1053
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication>),
					1054
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall>),
					1055
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprint>),
					1056
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm>),
					1057
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>),
					1058
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>>),
					1059
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>),
					1060
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>>),
					1061
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit>),
					1062
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup>),
					1063
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTool>),
					1064
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItem>),
					1065
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGate>),
					1066
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateLevel>),
					1067
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateMaterialGroup>),
					1068
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate>),
					1069
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterLottery>),
					1070
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateSkin>),
					1071
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCommonSkin>),
					1072
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateUnitSkin>),
					1073
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRank>),
					1074
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMusicRecord>),
					1075
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation>),
					1076
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation>),
					1077
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardMysekaiCanvasBonus>),
					1078
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial>),
					1079
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRecycleResource>),
					1080
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup>),
					1081
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoDecoration>),
					1082
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoEffect>),
					1083
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionSheet>),
					1084
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>),
					1085
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>>),
					1086
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>),
					1087
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>>),
					1088
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp>),
					1089
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>),
					1090
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>>),
					1091
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit>),
					1092
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>),
					1093
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>>),
					1094
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRankObtainedExp>),
					1095
				},
				{
					typeof(global::Sekai.AnotherUserCard[]),
					1096
				},
				{
					typeof(global::Sekai.AnotherUserCharacter[]),
					1097
				},
				{
					typeof(global::Sekai.AnotherUserChallengeLiveSoloStage[]),
					1098
				},
				{
					typeof(global::Sekai.AnotherUserMusicDifficultyClearCount[]),
					1099
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.ImageCacheMeta>),
					1100
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement>),
					1101
				},
				{
					typeof(global::Sekai.UserDeckUpdate[]),
					1102
				},
				{
					typeof(global::Sekai.UserWorldBloomSupportDeckUpdate[]),
					1103
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto>),
					1104
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai>),
					1105
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserHonorMission>),
					1106
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector3>),
					1114
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserOfflineEvent>),
					1115
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse>),
					1118
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserRanking>),
					1121
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserVirtualLiveRankingResult>),
					1122
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserStampUsage>),
					1124
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage>),
					1125
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserPenlightColorUsage>),
					1126
				},
				{
					typeof(global::Sekai.MusicPlay[]),
					1127
				},
				{
					typeof(global::Sekai.LoadingTime[]),
					1128
				},
				{
					typeof(global::Sekai.UserRanking[]),
					1129
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat>),
					1130
				},
				{
					typeof(global::Sekai.UserStoryRecommendResponse.UserStoryRecommend[]),
					1131
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest>),
					1132
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserPanelMissionSheet>),
					1134
				},
				{
					typeof(global::Sekai.MusicDifficulty[]),
					1141
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, object>),
					1142
				},
				{
					typeof(global::Sekai.UserObtainResourceResult[]),
					1143
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileTemplateLayoutData.Unit>),
					1144
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserHomeCardSlotRequest>),
					1145
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScoreDraft>),
					1146
				},
				{
					typeof(global::Sekai.UserWorldBloomRanking[]),
					1147
				},
				{
					typeof(global::Sekai.UserWorldBloomChapterRankingBorderResponse[]),
					1148
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent>),
					1149
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiChatMessage>),
					1150
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGacha>),
					1151
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonus>),
					1152
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonusPoint>),
					1153
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaExtra>),
					1154
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGiftGachaExchange>),
					1155
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTabParent>),
					1156
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup>),
					1157
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusRewardItemGroup>),
					1158
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaFreebieGroup>),
					1159
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCharacterBonus>),
					1160
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterRateChoiceGachaWish>),
					1161
				},
				{
					typeof(global::Sekai.UserConvertedGachaCeilItem[]),
					1162
				},
				{
					typeof(global::Sekai.UserReceivedEventMissionReward[]),
					1163
				},
				{
					typeof(global::Sekai.UserReceivedFriendInvitationCampaignMissionReward[]),
					1164
				},
				{
					typeof(Sekai.UserObtainedMaterialAutoExchangeMusicVocal[]),
					1165
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScorePublishedBanInfo[]),
					1166
				},
				{
					typeof(global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward[]),
					1167
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>),
					1168
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>>),
					1169
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DShopItem>),
					1170
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserProfileHonor>),
					1172
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterLimitedTitleScreen>),
					1174
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder>),
					1180
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery>),
					1181
				},
				{
					typeof(global::Sekai.UserMultiLiveClearScoreResponse[]),
					1185
				},
				{
					typeof(global::Sekai.UserGrantedChallengeLiveHighScoreReward[]),
					1187
				},
				{
					typeof(global::Sekai.UserReportVirtualLiveChat[]),
					1188
				},
				{
					typeof(global::Sekai.UserGachaSpinObtainPrize[]),
					1189
				},
				{
					typeof(global::Sekai.UserGachaFreebie[]),
					1190
				},
				{
					typeof(global::Sekai.ApiData.GachaCharacterAllBonusObtain[]),
					1191
				},
				{
					typeof(global::Sekai.ApiData.GachaCharacterRepeatedBonusObtain[]),
					1192
				},
				{
					typeof(global::Sekai.UserStoryMusicPlay[]),
					1193
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource>),
					1194
				},
				{
					typeof(global::Sekai.SortOrderBy),
					1195
				},
				{
					typeof(global::Sekai.MusicSelectClearFilterType),
					1196
				},
				{
					typeof(global::Sekai.MusicSelectSortType),
					1197
				},
				{
					typeof(global::Sekai.MusicSelectMVFilterType),
					1198
				},
				{
					typeof(global::Sekai.MusicSelectMusicFilterType),
					1199
				},
				{
					typeof(global::Sekai.PublishedFilteredData.FilteredType),
					1213
				},
				{
					typeof(global::Sekai.MusicTag),
					1214
				},
				{
					typeof(global::Sekai.MusicDifficulty),
					1217
				},
				{
					typeof(global::Sekai.LiveMusicData.CollaborationModeState),
					1218
				},
				{
					typeof(global::Sekai.UnitType),
					1227
				},
				{
					typeof(global::Sekai.CardList.FilterUnit),
					1228
				},
				{
					typeof(global::Sekai.CardList.FilterAttribute),
					1229
				},
				{
					typeof(global::Sekai.CardList.FilterEpisode),
					1230
				},
				{
					typeof(global::Sekai.CardList.FilterAnotherCutIn),
					1231
				},
				{
					typeof(global::Sekai.CardRarityFilterType),
					1232
				},
				{
					typeof(global::Sekai.SkillFilterType),
					1233
				},
				{
					typeof(global::Sekai.CardList.FilterCostumeType),
					1234
				},
				{
					typeof(global::Sekai.CardList.SortKey),
					1235
				},
				{
					typeof(global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave),
					1236
				},
				{
					typeof(global::Sekai.CardList.FilterType),
					1237
				},
				{
					typeof(global::Sekai.CategoryTabType),
					1238
				},
				{
					typeof(global::Sekai.MusicListViewMode),
					1239
				},
				{
					typeof(global::Sekai.MusicVideoSortKey),
					1241
				},
				{
					typeof(global::Sekai.PossessionState),
					1246
				},
				{
					typeof(global::Sekai.VLVisibleAvatar),
					1253
				},
				{
					typeof(global::Sekai.VLQuality),
					1254
				},
				{
					typeof(global::Sekai.CustomProfile.CardMemberType),
					1256
				},
				{
					typeof(global::Sekai.CardSupplyType),
					1258
				},
				{
					typeof(global::Sekai.LiveSettingData.LiveModeType),
					1262
				},
				{
					typeof(global::Sekai.MVQualityType),
					1263
				},
				{
					typeof(global::Sekai.CardRarityType),
					1264
				},
				{
					typeof(global::Sekai.StoryType),
					1266
				},
				{
					typeof(global::Sekai.CustomProfile.ResourceType),
					1267
				},
				{
					typeof(global::Sekai.StampUtility.StampViewPage),
					1268
				},
				{
					typeof(global::Sekai.StampUtility.StampSortMode),
					1269
				},
				{
					typeof(global::Sekai.ScoreCalculateType),
					1274
				},
				{
					typeof(global::Sekai.MusicSelectionType),
					1275
				},
				{
					typeof(global::Sekai.MusicCacheNumType),
					1278
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique),
					1281
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop),
					1282
				},
				{
					typeof(global::Sekai.UserFriendInvitationCampaignMissionRewardCounts),
					1283
				},
				{
					typeof(global::Sekai.UserResource),
					1284
				},
				{
					typeof(global::Sekai.MasterCardEpisode),
					1285
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus),
					1286
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint),
					1287
				},
				{
					typeof(global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina),
					1288
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiStamina),
					1290
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialExchangeCost),
					1291
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialExchangeRelationChild),
					1292
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialExchangeRelationParent),
					1293
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialExchange),
					1294
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiUpdateTutorialSectionRequest),
					1295
				},
				{
					typeof(global::Sekai.ApiData.UserStampFavoriteTab),
					1296
				},
				{
					typeof(global::Sekai.UserStampFavorite),
					1297
				},
				{
					typeof(Sekai.ApiData.UserStampFavoriteResource),
					1298
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay),
					1299
				},
				{
					typeof(global::Sekai.UserRegistration),
					1302
				},
				{
					typeof(global::Sekai.UserGamedata),
					1303
				},
				{
					typeof(global::Sekai.UserGamedata.PaidUnitPrice),
					1304
				},
				{
					typeof(global::Sekai.ChargedCurrency),
					1305
				},
				{
					typeof(global::Sekai.UserTutorial),
					1307
				},
				{
					typeof(global::Sekai.UserConfig),
					1308
				},
				{
					typeof(global::Sekai.UserActionSet),
					1309
				},
				{
					typeof(global::Sekai.UserAreaItem),
					1310
				},
				{
					typeof(global::Sekai.UserAreaPlaylistStatus),
					1311
				},
				{
					typeof(global::Sekai.UserAreaStatus),
					1312
				},
				{
					typeof(global::Sekai.UserArea),
					1313
				},
				{
					typeof(global::Sekai.UserCardEpisode),
					1314
				},
				{
					typeof(global::Sekai.UserCard),
					1315
				},
				{
					typeof(global::Sekai.UserBonds),
					1316
				},
				{
					typeof(global::Sekai.UserDeck),
					1317
				},
				{
					typeof(global::Sekai.UserMusic),
					1318
				},
				{
					typeof(global::Sekai.UserMusicVocal),
					1319
				},
				{
					typeof(global::Sekai.UserMusicResult),
					1320
				},
				{
					typeof(global::Sekai.UserShopItem),
					1321
				},
				{
					typeof(global::Sekai.UserShop),
					1322
				},
				{
					typeof(global::Sekai.UserPracticeTicket),
					1323
				},
				{
					typeof(global::Sekai.UserSkillPracticeTicket),
					1324
				},
				{
					typeof(global::Sekai.UserMaterial),
					1325
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualItem),
					1326
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward),
					1327
				},
				{
					typeof(global::Sekai.UserGacha),
					1328
				},
				{
					typeof(global::Sekai.UserGachaBonusPoint),
					1329
				},
				{
					typeof(global::Sekai.UserEpisodeStatus),
					1330
				},
				{
					typeof(global::Sekai.UserUnit),
					1331
				},
				{
					typeof(global::Sekai.UserPresentData),
					1332
				},
				{
					typeof(global::Sekai.UserCostume3DStatus),
					1333
				},
				{
					typeof(global::Sekai.UserCostume3DShopItem),
					1334
				},
				{
					typeof(global::Sekai.UserCharacterCostume3D),
					1335
				},
				{
					typeof(global::Sekai.UserTopic),
					1336
				},
				{
					typeof(global::Sekai.UserHomeBanner),
					1337
				},
				{
					typeof(global::Sekai.UserMaterialExchange),
					1338
				},
				{
					typeof(global::Sekai.UserGachaCeilExchange),
					1339
				},
				{
					typeof(global::Sekai.UserGachaCeilItem),
					1340
				},
				{
					typeof(global::Sekai.UserGachaCeilExchangeSubstituteCost),
					1341
				},
				{
					typeof(global::Sekai.UserBoostItem),
					1342
				},
				{
					typeof(global::Sekai.UserStamp),
					1343
				},
				{
					typeof(global::Sekai.UserStampFavoriteTabs),
					1344
				},
				{
					typeof(global::Sekai.UserCharacter),
					1345
				},
				{
					typeof(global::Sekai.UserCharacterMissionV2Status),
					1346
				},
				{
					typeof(global::Sekai.UserCharacterMissionV2),
					1347
				},
				{
					typeof(global::Sekai.UserMissionStatus),
					1348
				},
				{
					typeof(global::Sekai.UserNormalMission),
					1349
				},
				{
					typeof(global::Sekai.UserBeginnerMission),
					1350
				},
				{
					typeof(global::Sekai.UserBeginnerMissionV2),
					1351
				},
				{
					typeof(global::Sekai.UserLiveMission),
					1352
				},
				{
					typeof(global::Sekai.UserEventMission),
					1353
				},
				{
					typeof(global::Sekai.UserFixCostume),
					1354
				},
				{
					typeof(global::Sekai.UserHonor),
					1355
				},
				{
					typeof(global::Sekai.UserHonorMission),
					1356
				},
				{
					typeof(global::Sekai.UserProfileHonor),
					1357
				},
				{
					typeof(global::Sekai.UserProfile),
					1358
				},
				{
					typeof(global::Sekai.UserChallengeLivePlayStatus),
					1359
				},
				{
					typeof(global::Sekai.UserChallengeLivePlayDay),
					1360
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloDeck),
					1361
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloResult),
					1362
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloStage),
					1363
				},
				{
					typeof(global::Sekai.UserChallengeLiveHighScoreReward),
					1364
				},
				{
					typeof(global::Sekai.UserCharacterLiveUsageCount),
					1365
				},
				{
					typeof(global::Sekai.UserOneTimeBehavior),
					1366
				},
				{
					typeof(global::Sekai.UserNews),
					1367
				},
				{
					typeof(global::Sekai.UserVirtualShopItem),
					1368
				},
				{
					typeof(global::Sekai.UserVirtualShop),
					1369
				},
				{
					typeof(global::Sekai.UserVirtualLiveScheduleStatus),
					1370
				},
				{
					typeof(global::Sekai.UserVirtualLiveBeginnerScheduleStatus),
					1371
				},
				{
					typeof(global::Sekai.UserArchiveVirtualLiveStatus),
					1372
				},
				{
					typeof(global::Sekai.UserVirtualLiveReward),
					1373
				},
				{
					typeof(global::Sekai.UserPanelMissionSheet),
					1374
				},
				{
					typeof(global::Sekai.UserPanelMissionCampaign),
					1375
				},
				{
					typeof(global::Sekai.UserPanelMissionAchievedElement),
					1376
				},
				{
					typeof(global::Sekai.UserPanelMission),
					1377
				},
				{
					typeof(global::Sekai.UserAvatar),
					1378
				},
				{
					typeof(global::Sekai.UserAvatarAccessory),
					1379
				},
				{
					typeof(global::Sekai.UserAvatarCostume),
					1380
				},
				{
					typeof(global::Sekai.UserAvatarSkinColor),
					1381
				},
				{
					typeof(global::Sekai.UserAvatarCoordinate),
					1382
				},
				{
					typeof(global::Sekai.UserAvatarMotion),
					1383
				},
				{
					typeof(global::Sekai.UserAvatarMotionFavorite),
					1384
				},
				{
					typeof(global::Sekai.UserPenlight),
					1385
				},
				{
					typeof(global::Sekai.UserLoginBonus),
					1386
				},
				{
					typeof(global::Sekai.UserGachaTicket),
					1387
				},
				{
					typeof(global::Sekai.UserReleaseCondition),
					1388
				},
				{
					typeof(global::Sekai.UserPlatformInherit),
					1389
				},
				{
					typeof(global::Sekai.UserInherit),
					1390
				},
				{
					typeof(global::Sekai.UserEvent),
					1391
				},
				{
					typeof(global::Sekai.UserEventItem),
					1392
				},
				{
					typeof(global::Sekai.UserEventEpisodeStatus),
					1393
				},
				{
					typeof(global::Sekai.UserEventExchange),
					1394
				},
				{
					typeof(global::Sekai.UserEventBreakTime),
					1395
				},
				{
					typeof(global::Sekai.UserMultiLivePenalty),
					1396
				},
				{
					typeof(global::Sekai.UserBillingRefund),
					1398
				},
				{
					typeof(global::Sekai.UserAutoLive),
					1399
				},
				{
					typeof(global::Sekai.UserArchiveEventEpisodeStatus),
					1400
				},
				{
					typeof(global::Sekai.ApiData.PlayerFramePartsLayoutItem),
					1401
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrame),
					1402
				},
				{
					typeof(global::Sekai.UserFriendProfile),
					1403
				},
				{
					typeof(global::Sekai.UserLoginStatus),
					1404
				},
				{
					typeof(global::Sekai.UserFriend),
					1405
				},
				{
					typeof(global::Sekai.UserGachaWish),
					1409
				},
				{
					typeof(global::Sekai.UserBoostGranted),
					1410
				},
				{
					typeof(global::Sekai.UserBoostReceivables),
					1411
				},
				{
					typeof(global::Sekai.UserBoostReceived),
					1412
				},
				{
					typeof(global::Sekai.UserMusicAchievement),
					1413
				},
				{
					typeof(global::Sekai.ViewableAppeal),
					1414
				},
				{
					typeof(global::Sekai.CustomProfile.UserCustomProfile),
					1415
				},
				{
					typeof(global::Sekai.CustomProfile.Float3),
					1416
				},
				{
					typeof(global::Sekai.CustomProfile.Float4),
					1417
				},
				{
					typeof(global::Sekai.CustomProfile.ObjectData),
					1418
				},
				{
					typeof(global::Sekai.CustomProfile.GeneralData),
					1419
				},
				{
					typeof(global::Sekai.CustomProfile.ImageData),
					1420
				},
				{
					typeof(global::Sekai.CustomProfile.CardData),
					1421
				},
				{
					typeof(global::Sekai.CustomProfile.HonorData),
					1422
				},
				{
					typeof(global::Sekai.CustomProfile.BondsHonorData),
					1423
				},
				{
					typeof(global::Sekai.CustomProfile.TextData),
					1424
				},
				{
					typeof(global::Sekai.CustomProfile.CollectionData),
					1425
				},
				{
					typeof(Sekai.CustomProfile.ShapeData),
					1426
				},
				{
					typeof(global::Sekai.CustomProfile.IconShapeData),
					1427
				},
				{
					typeof(global::Sekai.CustomProfile.ProfileCardData),
					1428
				},
				{
					typeof(global::Sekai.CustomProfile.UserCustomProfileCard),
					1429
				},
				{
					typeof(global::Sekai.CustomProfile.UserCustomProfileResource),
					1430
				},
				{
					typeof(global::Sekai.CustomProfile.UserCustomProfileResourceUsages),
					1431
				},
				{
					typeof(global::Sekai.UserStreamingLiveTicket),
					1432
				},
				{
					typeof(global::Sekai.UserUsedStreamingLiveTickets),
					1433
				},
				{
					typeof(global::Sekai.UserVirtualLivePamphlet),
					1434
				},
				{
					typeof(global::Sekai.UserUnprocessedOrder),
					1435
				},
				{
					typeof(global::Sekai.UserCustomProfileGacha),
					1436
				},
				{
					typeof(global::Sekai.UserFriendInvitationMission),
					1437
				},
				{
					typeof(global::Sekai.UserFriendInvitationCampaign),
					1438
				},
				{
					typeof(global::Sekai.UserBondsHonor),
					1440
				},
				{
					typeof(global::Sekai.UserBondsHonorWord),
					1441
				},
				{
					typeof(global::Sekai.ApiData.UserHonorBackground),
					1442
				},
				{
					typeof(global::Sekai.ApiData.UserHonorWord),
					1443
				},
				{
					typeof(global::Sekai.UserPreliminaryTournamentLiveResult),
					1444
				},
				{
					typeof(global::Sekai.UserRankMatchSeason),
					1445
				},
				{
					typeof(global::Sekai.UserGiftGachaWish),
					1447
				},
				{
					typeof(global::Sekai.UserCategorizedGachaWish),
					1448
				},
				{
					typeof(global::Sekai.ApiData.UserGachaSelectCharacter),
					1449
				},
				{
					typeof(global::Sekai.UserBlockData),
					1450
				},
				{
					typeof(Sekai.UserAdReward),
					1451
				},
				{
					typeof(global::Sekai.UserMusicMyList),
					1452
				},
				{
					typeof(global::Sekai.UserGachaFreeResource),
					1453
				},
				{
					typeof(global::Sekai.UserOfflineEvent),
					1454
				},
				{
					typeof(global::Sekai.UserColorfulPassV2),
					1455
				},
				{
					typeof(global::Sekai.UserPaidVirtualLive),
					1456
				},
				{
					typeof(global::Sekai.UserPaidVirtualLiveShopItem),
					1457
				},
				{
					typeof(global::Sekai.UserPaidVirtualLiveStatus),
					1458
				},
				{
					typeof(global::Sekai.StoryFavorite.UserStoryFavorite),
					1459
				},
				{
					typeof(global::Sekai.UserBookmarkedStory),
					1460
				},
				{
					typeof(global::Sekai.UserEventArchiveCompleteReadReward),
					1461
				},
				{
					typeof(global::Sekai.ApiData.UserSerialCodeItem),
					1462
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiTreasureBox),
					1463
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiMaterialPossession),
					1464
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiMaterial),
					1465
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiBlueprint),
					1466
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiItem),
					1467
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiTool),
					1468
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiFixture),
					1469
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiColorfulPass),
					1470
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCanvas),
					1471
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHarvestFixture),
					1472
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHarvestMap),
					1473
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGamedata),
					1474
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiStamina),
					1475
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiFixturePosition),
					1476
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiFixtureLayout),
					1477
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout),
					1478
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCanvasLayout),
					1479
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout),
					1480
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout),
					1481
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout),
					1482
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout),
					1483
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout),
					1484
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGrowingPlantLayout),
					1485
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData),
					1486
				},
				{
					typeof(global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData),
					1487
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingLayout),
					1488
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGate),
					1489
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGateSkin),
					1490
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGateCharacter),
					1491
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGateCommonInfo),
					1492
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiMusicRecord),
					1493
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting),
					1494
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiConvertObtainResource),
					1495
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiConvertSlot),
					1496
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiConvertItemHistory),
					1497
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiPhenomena),
					1498
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiPhotoDecoration),
					1499
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiPhoto),
					1500
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot),
					1501
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiNormalMissionSheet),
					1502
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiNormalMission),
					1503
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiVisitSetting),
					1504
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiReleaseElement),
					1505
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiBlueprintShopItem),
					1506
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiShop),
					1507
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount),
					1508
				},
				{
					typeof(global::Sekai.UserBeginnerMissionBehavior),
					1509
				},
				{
					typeof(global::Sekai.ApiData.UserWorldBloomSupportDeck),
					1510
				},
				{
					typeof(global::Sekai.ApiData.UserWorldBloom),
					1511
				},
				{
					typeof(global::Sekai.ApiData.UserLiveCharacterArchiveVoice),
					1512
				},
				{
					typeof(global::Sekai.UserStoryMission),
					1513
				},
				{
					typeof(global::Sekai.UserPlatforms),
					1514
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus),
					1515
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCharacterTalk),
					1516
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetition),
					1517
				},
				{
					typeof(global::Sekai.ApiData.UserBirthdayParty),
					1518
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSystemFixtureAction),
					1519
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualLiveTransitionItem),
					1520
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScoreInfo),
					1521
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScorePublishedResponse),
					1522
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse),
					1523
				},
				{
					typeof(global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse),
					1524
				},
				{
					typeof(global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse),
					1525
				},
				{
					typeof(global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse),
					1526
				},
				{
					typeof(global::Sekai.ApiData.UserRateChoiceGachaWish),
					1527
				},
				{
					typeof(global::Sekai.SuiteUser),
					1528
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiTutorialResponse),
					1529
				},
				{
					typeof(global::Sekai.ApiData.DebugUserBirthdayPartySetMysekaiMaterialCountRequest),
					1530
				},
				{
					typeof(global::Sekai.MasterCharacterProfile),
					1531
				},
				{
					typeof(Sekai.MasterCardExtra),
					1532
				},
				{
					typeof(global::Sekai.MasterCharacterMissionV2Ex),
					1533
				},
				{
					typeof(global::Sekai.ApiData.MasterCardSupplyGroup),
					1534
				},
				{
					typeof(global::Sekai.MasterMaterialAutoExchangeMusicVocals),
					1536
				},
				{
					typeof(global::Sekai.ApiData.MasterCollectionShopTab),
					1537
				},
				{
					typeof(global::Sekai.MasterVirtualLiveSetlist),
					1538
				},
				{
					typeof(global::Sekai.MasterVirtualLiveSchedule),
					1539
				},
				{
					typeof(global::Sekai.MasterVirtualLiveBeginnerSchedule),
					1540
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCharacter),
					1541
				},
				{
					typeof(global::Sekai.MasterVirtualLiveReward),
					1542
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerPointReward),
					1543
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward),
					1544
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointSurplusReward),
					1545
				},
				{
					typeof(global::Sekai.VirtualLiveWaitingRoom),
					1546
				},
				{
					typeof(global::Sekai.MasterVirtualItem),
					1547
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveVirtualItemOverrideCost),
					1548
				},
				{
					typeof(global::Sekai.MasterVirtualLiveAppeal),
					1549
				},
				{
					typeof(global::Sekai.MasterVirtualLiveBackgroundMusic),
					1550
				},
				{
					typeof(global::Sekai.MasterVirtualLiveInformation),
					1551
				},
				{
					typeof(global::Sekai.MasterVirtualLive),
					1552
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteHousingPreset),
					1554
				},
				{
					typeof(global::Sekai.UserBoostGrantRequest),
					1555
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiConvertShortenRequest),
					1556
				},
				{
					typeof(global::Sekai.MasterArea),
					1557
				},
				{
					typeof(global::Sekai.MasterGachaInformation),
					1558
				},
				{
					typeof(global::Sekai.UserStoryRequest),
					1559
				},
				{
					typeof(global::Sekai.UserStoryResponse),
					1560
				},
				{
					typeof(global::Sekai.UserStoryCostResponse),
					1561
				},
				{
					typeof(global::Sekai.MusicSelectSortFilterSettingData),
					1562
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod),
					1563
				},
				{
					typeof(global::Sekai.MasterOutsideCharacter),
					1572
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomCostume2d),
					1573
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk),
					1574
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiHousingExhibition),
					1575
				},
				{
					typeof(global::Sekai.UserPaidVirtualLiveShopItemResponse),
					1576
				},
				{
					typeof(global::Sekai.MasterAvatarSkinColor),
					1577
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhotoEffect),
					1578
				},
				{
					typeof(global::Sekai.MasterBondsReward),
					1580
				},
				{
					typeof(global::Sekai.UserStoryEpisodeBookmark),
					1581
				},
				{
					typeof(global::Sekai.PostStoryEpisodeBookmarkRequest),
					1582
				},
				{
					typeof(global::Sekai.StoryEpisodeBookmarkResponse),
					1583
				},
				{
					typeof(global::Sekai.PostStoryEpisodeBookmarkResponse),
					1584
				},
				{
					typeof(global::Sekai.PatchStoryEpisodeBookmarkRequest),
					1585
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup),
					1586
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag),
					1587
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalk),
					1588
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet),
					1589
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicSoundTrack),
					1592
				},
				{
					typeof(global::Sekai.UserBeginnerMissionV2List),
					1593
				},
				{
					typeof(global::Sekai.DebugPanelMissionWholeSheetOperationAPIRequest),
					1595
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiItemTab),
					1596
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTool),
					1597
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertFixtureLevel),
					1598
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialCutScene),
					1599
				},
				{
					typeof(global::Sekai.ApiData.MysekaiPhenomenaSchedule),
					1600
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound),
					1601
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup),
					1602
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrameAttach),
					1603
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrameChangeAttachedRequest),
					1604
				},
				{
					typeof(global::Sekai.MasterCardRarity),
					1605
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonPlayableTime),
					1606
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierMusic),
					1607
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierReward),
					1608
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels),
					1609
				},
				{
					typeof(global::Sekai.MasterRankMatchSeason),
					1610
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiNormalMissionSelectSheetRequest),
					1611
				},
				{
					typeof(global::Sekai.ApiData.MasterCardSupply),
					1612
				},
				{
					typeof(global::Sekai.MasterBillingShopItem),
					1613
				},
				{
					typeof(global::Sekai.ApiData.DebugUserResource),
					1614
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGateLevelUpRequest),
					1615
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue),
					1616
				},
				{
					typeof(global::Sekai.MasterEventDeckBonus),
					1617
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateMaterialGroup),
					1618
				},
				{
					typeof(global::Sekai.ApiData.UserHomeCardSlotRequest),
					1619
				},
				{
					typeof(global::Sekai.MasterMissionReward),
					1620
				},
				{
					typeof(global::Sekai.MasterEventMission),
					1621
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomProfileGachaShopGameCharacter),
					1646
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomProfileGachaShop),
					1647
				},
				{
					typeof(global::Sekai.MusicSettingData),
					1648
				},
				{
					typeof(global::Sekai.MusicSettingDataList),
					1649
				},
				{
					typeof(global::Sekai.MasterVirtualBoothShop),
					1650
				},
				{
					typeof(global::Sekai.MasterCustomProfileMaterialResource),
					1652
				},
				{
					typeof(global::Sekai.MasterLiveMissionPeriod),
					1653
				},
				{
					typeof(global::Sekai.MasterLiveMission),
					1654
				},
				{
					typeof(Sekai.MasterConfig),
					1655
				},
				{
					typeof(global::Sekai.UserGiftGachaWishRequest),
					1657
				},
				{
					typeof(global::Sekai.MasterMusicDanceMembers),
					1658
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMusicRecordCategory),
					1661
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse),
					1662
				},
				{
					typeof(global::Sekai.ApiData.UserHonorForMysekai),
					1667
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomenaGroup),
					1668
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiVisitSettingRequest),
					1669
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiRoomKickoutRequest),
					1670
				},
				{
					typeof(global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponse),
					1671
				},
				{
					typeof(global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse),
					1672
				},
				{
					typeof(global::Sekai.ApiData.MasterCardMysekaiCanvasBonus),
					1673
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord),
					1674
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d),
					1675
				},
				{
					typeof(global::Sekai.MasterBondRankUpLive2d),
					1676
				},
				{
					typeof(global::Sekai.CustomProfileCollectionGachaExecuteRequest),
					1677
				},
				{
					typeof(global::Sekai.CustomProfileCollectionGachaExecuteResponse),
					1678
				},
				{
					typeof(global::Sekai.DebugPanelMissionSheetOperationRequest),
					1679
				},
				{
					typeof(global::Sekai.MasterAreaItemLevel),
					1680
				},
				{
					typeof(global::Sekai.MasterStamp),
					1681
				},
				{
					typeof(global::Sekai.MasterBoost),
					1682
				},
				{
					typeof(global::Sekai.DebugUpdateLiveMissionStatusRequest),
					1683
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRankObtainedExp),
					1684
				},
				{
					typeof(global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit),
					1685
				},
				{
					typeof(global::Sekai.MasterSpecialStoryEpisode),
					1686
				},
				{
					typeof(global::Sekai.MasterSpecialStory),
					1687
				},
				{
					typeof(global::Sekai.UserCardList),
					1688
				},
				{
					typeof(global::Sekai.UserCardPracticeTicketRequest),
					1689
				},
				{
					typeof(global::Sekai.UpdateExpResult),
					1690
				},
				{
					typeof(global::Sekai.UserCardPracticeTicketResponse),
					1691
				},
				{
					typeof(global::Sekai.UserCardSkillPracticeTicketRequest),
					1692
				},
				{
					typeof(global::Sekai.UserCardSkillPracticeTicketResponse),
					1693
				},
				{
					typeof(global::Sekai.UserCardSkillPracticeMaterialRequest),
					1694
				},
				{
					typeof(global::Sekai.UserCardSkillPracticeMaterialResponse),
					1695
				},
				{
					typeof(global::Sekai.UserCardMasterLessonResponse.UserMasterLessonReward),
					1696
				},
				{
					typeof(global::Sekai.UserCardMasterLessonResponse),
					1697
				},
				{
					typeof(global::Sekai.UserCardSpecialTrainingRequest),
					1698
				},
				{
					typeof(global::Sekai.UserCardDefaultImageRequest),
					1699
				},
				{
					typeof(global::Sekai.UserCardExchangeRequest),
					1700
				},
				{
					typeof(global::Sekai.UserCardExchangeResponse),
					1701
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureMainGenre),
					1702
				},
				{
					typeof(global::Sekai.MasterCustomProfileCharacterIconResource),
					1703
				},
				{
					typeof(global::Sekai.ApplicationLocalVersionData),
					1704
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonus),
					1705
				},
				{
					typeof(global::Sekai.MasterCardExchangeResource),
					1706
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest),
					1707
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest),
					1708
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry),
					1709
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest),
					1712
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern),
					1713
				},
				{
					typeof(global::Sekai.StoryFavorite.FriendStoryFavoriteStatus),
					1714
				},
				{
					typeof(global::Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesResponse),
					1715
				},
				{
					typeof(global::Sekai.MasterVirtualLiveStage),
					1716
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRecycleResource),
					1717
				},
				{
					typeof(global::Sekai.MasterMusicCollaboration),
					1718
				},
				{
					typeof(global::Sekai.MasterColorfulPassV2),
					1720
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCustomFixture),
					1721
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume3dModelDefaultHair),
					1722
				},
				{
					typeof(global::Sekai.MasterShopItemCost),
					1723
				},
				{
					typeof(global::Sekai.MasterShopItem),
					1724
				},
				{
					typeof(global::Sekai.ApiData.MysekaiHousingCompetitionReviewCountResponse),
					1725
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint),
					1726
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixture.MasterGridSize),
					1727
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor),
					1728
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureTagGroup),
					1729
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixture),
					1730
				},
				{
					typeof(global::Sekai.UserPanelMissionCampaignRequest),
					1731
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMaterial),
					1732
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile),
					1733
				},
				{
					typeof(global::Sekai.MasterUnitStoryEpisode),
					1734
				},
				{
					typeof(global::Sekai.MasterUnitStoryChapter),
					1735
				},
				{
					typeof(global::Sekai.MasterUnitStory),
					1736
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline),
					1737
				},
				{
					typeof(global::Sekai.UserEventExchangeResponse),
					1738
				},
				{
					typeof(global::Sekai.UserReportVirtualLiveChat),
					1739
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureFootstep),
					1740
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteGroup),
					1741
				},
				{
					typeof(global::Sekai.PatchUserMusicMyListResponse),
					1742
				},
				{
					typeof(global::Sekai.PutUserMusicMyListRequest),
					1743
				},
				{
					typeof(global::Sekai.PutUserMusicMyListResponse),
					1744
				},
				{
					typeof(global::Sekai.ApiData.CustomMusicScorePublishedTabListResponse),
					1745
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicNewlyWrittenInstrumental),
					1746
				},
				{
					typeof(global::Sekai.UserPreliminaryTournamentLiveStartRequest),
					1747
				},
				{
					typeof(global::Sekai.UserPreliminaryTournamentLiveStartResponse),
					1748
				},
				{
					typeof(global::Sekai.UserPreliminaryTournamentLiveClearRequest),
					1749
				},
				{
					typeof(global::Sekai.UserPreliminaryTournamentLiveClearResponse),
					1750
				},
				{
					typeof(global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse),
					1751
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit),
					1752
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiTutorialPostResponse),
					1753
				},
				{
					typeof(global::Sekai.ApiData.UserStreamingLiveLoadingTime),
					1754
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiPhotoUploadDummyRequest),
					1755
				},
				{
					typeof(global::Sekai.ApiData.MasterEventBreakTime),
					1756
				},
				{
					typeof(global::Sekai.ApiData.DebugUserCustomMusicScoreDraftCreateRequest),
					1757
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiNormalMissionReward),
					1758
				},
				{
					typeof(global::Sekai.ApiData.MasterCollaborationMode),
					1759
				},
				{
					typeof(global::Sekai.UserMissionReceiveRequest),
					1760
				},
				{
					typeof(global::Sekai.UserMissionReceiveResponse),
					1761
				},
				{
					typeof(global::Sekai.DebugUserDateRequest),
					1762
				},
				{
					typeof(global::Sekai.DebugUserDateResponse),
					1763
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintTerm),
					1764
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialUseResource),
					1765
				},
				{
					typeof(global::Sekai.CharacterRankBadgeSetting),
					1766
				},
				{
					typeof(global::Sekai.ReadHistoryData),
					1767
				},
				{
					typeof(global::Sekai.PublishedFilteredData),
					1768
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel),
					1769
				},
				{
					typeof(global::Sekai.MasterAreaPlaylist),
					1770
				},
				{
					typeof(global::Sekai.UsageHistoryData),
					1772
				},
				{
					typeof(global::Sekai.AssetBundleElement),
					1773
				},
				{
					typeof(global::Sekai.EditorAssetBundleInfo),
					1774
				},
				{
					typeof(global::Sekai.AssetBundleInfo),
					1775
				},
				{
					typeof(global::Sekai.AssetBundleClientMetaElement),
					1776
				},
				{
					typeof(global::Sekai.AssetBundleClientMetaInfo),
					1777
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiFixturePossession),
					1778
				},
				{
					typeof(global::Sekai.MasterBillingShopItemExchangeCost),
					1779
				},
				{
					typeof(global::Sekai.MasterOneTimeBehavior),
					1780
				},
				{
					typeof(global::Sekai.RuleAgreements),
					1781
				},
				{
					typeof(global::Sekai.PostUserRuleAgreementResponse),
					1782
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMaterialTab),
					1783
				},
				{
					typeof(global::Sekai.MasterHonorLevel),
					1784
				},
				{
					typeof(global::Sekai.MasterHonor),
					1785
				},
				{
					typeof(global::Sekai.MasterHonorGroup),
					1786
				},
				{
					typeof(global::Sekai.ApiData.UserHomeCard),
					1787
				},
				{
					typeof(global::Sekai.MasterEventCard),
					1788
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon),
					1789
				},
				{
					typeof(global::Sekai.UserPracticeTicketList),
					1790
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiShopExchangeResponse),
					1791
				},
				{
					typeof(Sekai.ApiData.MasterEventMissionSelectableReward),
					1792
				},
				{
					typeof(global::Sekai.MasterIngameCombos),
					1793
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation),
					1798
				},
				{
					typeof(global::Sekai.MasterCostume3dShopItemCost),
					1799
				},
				{
					typeof(global::Sekai.MasterCostume3DShopItem),
					1800
				},
				{
					typeof(global::Sekai.UserBondList),
					1801
				},
				{
					typeof(global::Sekai.PostLinkClickLogAPIRequest),
					1802
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest),
					1803
				},
				{
					typeof(global::Sekai.ApiData.MasterEventHonorBonus),
					1804
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateCharacterLottery),
					1805
				},
				{
					typeof(global::Sekai.UserStampUseHistory),
					1806
				},
				{
					typeof(global::Sekai.UserStampUseHistoryRequest),
					1807
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon),
					1811
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication),
					1812
				},
				{
					typeof(global::Sekai.MasterUnitStoryEpisodeGroup),
					1813
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveVoice),
					1814
				},
				{
					typeof(global::Sekai.DebugRaiseUnitRankRequest),
					1815
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveGroup),
					1816
				},
				{
					typeof(global::Sekai.MusicCollaborationModeCacheData),
					1817
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonus),
					1818
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItem),
					1819
				},
				{
					typeof(global::Sekai.DeckCardOrderEntry),
					1820
				},
				{
					typeof(global::Sekai.DeckCardOrderLocalSettings),
					1821
				},
				{
					typeof(global::Sekai.ApiData.MasterEventShuffleUnitBonus),
					1823
				},
				{
					typeof(global::Sekai.MasterEpisodeBackgroundMusic),
					1824
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest),
					1825
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory),
					1828
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse),
					1829
				},
				{
					typeof(global::Sekai.ApiData.UserSerialCodeProcessResponse),
					1830
				},
				{
					typeof(global::Sekai.InformationResponse),
					1831
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiConvertStartRequest),
					1832
				},
				{
					typeof(global::Sekai.DebugRaiseCharaRankRequest),
					1833
				},
				{
					typeof(global::Sekai.MasterCardCostume3D),
					1834
				},
				{
					typeof(global::Sekai.MasterTip),
					1835
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon),
					1836
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureTabView),
					1838
				},
				{
					typeof(global::Sekai.MasterGachaBehavior),
					1839
				},
				{
					typeof(global::Sekai.MasterStreamingLiveCategory),
					1840
				},
				{
					typeof(global::Sekai.MasterWording),
					1841
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateSkin),
					1842
				},
				{
					typeof(global::Sekai.MasterEventStoryUnit),
					1843
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveTransitionItem),
					1844
				},
				{
					typeof(global::Sekai.StoryFavorite.FriendStoryFavoriteComment),
					1846
				},
				{
					typeof(global::Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsResponse),
					1847
				},
				{
					typeof(global::Sekai.AccountLinkageAPIRequest),
					1848
				},
				{
					typeof(global::Sekai.AccountLinkageAPIResponse),
					1849
				},
				{
					typeof(global::Sekai.AccountUnLinkAPIResponse),
					1850
				},
				{
					typeof(global::Sekai.UserRestrictInfo),
					1851
				},
				{
					typeof(global::Sekai.PostStoreAccountInheritAPIResponse),
					1852
				},
				{
					typeof(global::Sekai.UserSkillPracticeTicketList),
					1853
				},
				{
					typeof(global::Sekai.UserReportReason),
					1854
				},
				{
					typeof(global::Sekai.ApiData.UserReportMysekaiHousingRequest),
					1855
				},
				{
					typeof(Sekai.MasterSubGameCharacter),
					1858
				},
				{
					typeof(global::Sekai.SortFilterSettingData),
					1859
				},
				{
					typeof(global::Sekai.CharaTicketItemFilterDialog.SettingData),
					1860
				},
				{
					typeof(global::Sekai.MusicSelectLastSettingData),
					1861
				},
				{
					typeof(global::Sekai.VolumeSettingData),
					1862
				},
				{
					typeof(global::Sekai.UserFriendRequestCacheData),
					1864
				},
				{
					typeof(global::Sekai.MVCacheEntry),
					1865
				},
				{
					typeof(global::Sekai.MVCacheSettingData),
					1866
				},
				{
					typeof(global::Sekai.ApplicationLocalSettings),
					1880
				},
				{
					typeof(global::Sekai.ApiData.DebugUserCustomMusicScorePublishedCreateRequest),
					1881
				},
				{
					typeof(global::Sekai.ApiData.EventRankingRewardCondition),
					1882
				},
				{
					typeof(global::Sekai.ApiData.UserEventRankingRewardConditionResponse),
					1883
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintShop),
					1884
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFramePart),
					1885
				},
				{
					typeof(global::Sekai.ApiData.DebugUserLiveCharacterArchiveVoiceRequest),
					1886
				},
				{
					typeof(global::Sekai.MasterEventExchangeSummary),
					1889
				},
				{
					typeof(global::Sekai.ApiData.UserGachaSelectCharacterResponse),
					1890
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse),
					1919
				},
				{
					typeof(global::Sekai.UserInvitation),
					1920
				},
				{
					typeof(global::Sekai.PostUserInvitationRequest),
					1921
				},
				{
					typeof(global::Sekai.GetUserInvitationResponse),
					1922
				},
				{
					typeof(global::Sekai.MasterAvatarCoordinate),
					1923
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiItem),
					1924
				},
				{
					typeof(global::Sekai.MasterJewelBehavior),
					1925
				},
				{
					typeof(global::Sekai.UserAreaList),
					1926
				},
				{
					typeof(global::Sekai.UnitUpdateExpResult),
					1927
				},
				{
					typeof(global::Sekai.UserActionSetResponse),
					1928
				},
				{
					typeof(global::Sekai.MasterShop),
					1929
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup),
					1930
				},
				{
					typeof(global::Sekai.MasterPracticeTicket),
					1931
				},
				{
					typeof(global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop),
					1932
				},
				{
					typeof(Sekai.MasterEventMissionSelectableReward),
					1933
				},
				{
					typeof(global::Sekai.SystemResponse),
					1934
				},
				{
					typeof(global::Sekai.SystemAppVersion),
					1935
				},
				{
					typeof(global::Sekai.SystemFullResponse),
					1936
				},
				{
					typeof(global::Sekai.AppInfoResponse),
					1937
				},
				{
					typeof(global::Sekai.ApiData.DebugUserBirthdayPartySetDeliveryTotalPointRequest),
					1938
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGate),
					1939
				},
				{
					typeof(global::Sekai.MasterLevel),
					1940
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiObtainMysekaiMusicRecordRequest),
					1941
				},
				{
					typeof(global::Sekai.ApiData.MasterEventSkillScoreUpLimit),
					1942
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiRoomMigrateRequest),
					1943
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiRefreshRequest),
					1944
				},
				{
					typeof(global::Sekai.SuiteUserCommonResponse),
					1945
				},
				{
					typeof(global::Sekai.UserBanInfo),
					1946
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation),
					1947
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateImageData),
					1948
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateStoryFavoriteData),
					1949
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateHonorData),
					1950
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateStampData),
					1951
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateGeneralData),
					1952
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateTextData),
					1953
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateShapeData),
					1954
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateIconShapeData),
					1955
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateCardMemberData),
					1956
				},
				{
					typeof(global::Sekai.CustomProfile.GenerateCollectionData),
					1957
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionBackNumber),
					1958
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus),
					1959
				},
				{
					typeof(global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultResponse),
					1960
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCutScene),
					1961
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprint),
					1962
				},
				{
					typeof(global::Sekai.UserNameGameData),
					1963
				},
				{
					typeof(global::Sekai.UserNameAPIRequest),
					1964
				},
				{
					typeof(global::Sekai.UserNameAPIResponse),
					1965
				},
				{
					typeof(global::Sekai.UserAPIRequest),
					1966
				},
				{
					typeof(global::Sekai.UserAPIResponse),
					1967
				},
				{
					typeof(global::Sekai.UserDeviceIdResponse),
					1968
				},
				{
					typeof(global::Sekai.UserParamRequest),
					1969
				},
				{
					typeof(global::Sekai.UserAuthRequest),
					1970
				},
				{
					typeof(global::Sekai.UserAuthResponse),
					1971
				},
				{
					typeof(global::Sekai.UserAuth),
					1972
				},
				{
					typeof(global::Sekai.RuleAgreementRequest),
					1973
				},
				{
					typeof(global::Sekai.UserBillableLimitAgeAPIRequest),
					1974
				},
				{
					typeof(global::Sekai.UserSNCParam),
					1975
				},
				{
					typeof(global::Sekai.UserSNCResponse),
					1976
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit),
					1977
				},
				{
					typeof(global::Sekai.MasterEpisodeCharacter),
					1978
				},
				{
					typeof(global::Sekai.MasterRankMatchTier),
					1979
				},
				{
					typeof(global::Sekai.MasterRankMatchGrade),
					1980
				},
				{
					typeof(global::Sekai.MasterRankMatchClass),
					1981
				},
				{
					typeof(global::Sekai.MasterCharacter3D),
					1982
				},
				{
					typeof(global::Sekai.MasterLiveMissionPath),
					1983
				},
				{
					typeof(global::Sekai.APIData.UserRetrySoloLiveRequest),
					1984
				},
				{
					typeof(global::Sekai.MasterIngameCutinCharacters),
					1985
				},
				{
					typeof(global::Sekai.MasterLimitedLoginBonus),
					1988
				},
				{
					typeof(global::Sekai.MasterBoostPresent),
					1989
				},
				{
					typeof(global::Sekai.MasterBoostPresentCost),
					1990
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition),
					1991
				},
				{
					typeof(global::Sekai.ApiData.MysekaiHousingCompetitionBackNumber),
					1992
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePossession),
					1993
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus),
					1994
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank),
					1995
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiGateCharacterVisitResponse),
					1996
				},
				{
					typeof(global::Sekai.ApiData.MasterLimitedTimeMusic),
					1997
				},
				{
					typeof(global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse),
					1998
				},
				{
					typeof(global::Sekai.UserMusicList),
					1999
				},
				{
					typeof(global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest),
					2000
				},
				{
					typeof(global::Sekai.MasterLoginBonus),
					2001
				},
				{
					typeof(global::Sekai.MasterAvatarMotion),
					2002
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication),
					2003
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward),
					2004
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRank),
					2005
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessageRelation),
					2006
				},
				{
					typeof(global::Sekai.MasterCardParameter),
					2007
				},
				{
					typeof(global::Sekai.MasterSpecialTrainingCost),
					2008
				},
				{
					typeof(global::Sekai.MasterMasterLessonAchieveResource),
					2009
				},
				{
					typeof(global::Sekai.MasterCard),
					2010
				},
				{
					typeof(global::Sekai.ApiData.GachaCharacterRepeatedBonusObtain),
					2011
				},
				{
					typeof(global::Sekai.ApiData.MasterGoogleAchievement),
					2012
				},
				{
					typeof(global::Sekai.MasterEventMusic),
					2013
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomena),
					2014
				},
				{
					typeof(global::Sekai.UserCategorizedGachaWishRequest),
					2015
				},
				{
					typeof(global::Sekai.DebugAddCharaExpRequest),
					2016
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward),
					2017
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateUnitSkin),
					2018
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease),
					2019
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial),
					2020
				},
				{
					typeof(global::Sekai.MasterSystemLive2D),
					2021
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse),
					2023
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLiveShopCost),
					2024
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLiveShopItem),
					2025
				},
				{
					typeof(global::Sekai.DeckCardUpdateExpResult),
					2029
				},
				{
					typeof(global::Sekai.UserBondsUpdateExpResult),
					2030
				},
				{
					typeof(global::Sekai.LimitedTermScoreRankRewardResult),
					2031
				},
				{
					typeof(global::Sekai.UserLivePoint),
					2032
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureLabel),
					2038
				},
				{
					typeof(global::Sekai.ApiData.UserAdRewardPutResponse),
					2039
				},
				{
					typeof(global::Sekai.MasterRankMatchTierBonusPoint),
					2040
				},
				{
					typeof(global::Sekai.MasterRankMatchBonusPointCondition),
					2041
				},
				{
					typeof(global::Sekai.ApiData.UserRateChoiceGachaWishRequest.RateChoiceGachaDetail),
					2042
				},
				{
					typeof(global::Sekai.ApiData.UserRateChoiceGachaWishRequest),
					2043
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeCampaignReward),
					2044
				},
				{
					typeof(global::Sekai.MasterMusic),
					2045
				},
				{
					typeof(global::Sekai.MasterMusicArtist),
					2046
				},
				{
					typeof(global::Sekai.MasterMusicDifficulty),
					2047
				},
				{
					typeof(global::Sekai.MasterMusicVocalCharacter),
					2048
				},
				{
					typeof(global::Sekai.MasterMusicVocal),
					2049
				},
				{
					typeof(global::Sekai.MasterMusicAchievement),
					2050
				},
				{
					typeof(global::Sekai.MasterMusicVideoCharacter),
					2051
				},
				{
					typeof(global::Sekai.MasterMusicAll),
					2052
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition),
					2053
				},
				{
					typeof(global::Sekai.MVOnlyDeckCharacterLocalData),
					2054
				},
				{
					typeof(global::Sekai.MVOnlyDeckCostumeLocalData),
					2055
				},
				{
					typeof(global::Sekai.MVOnlyDeckFixCostumeLocalData),
					2056
				},
				{
					typeof(global::Sekai.MVOnlyDeckCacheData),
					2057
				},
				{
					typeof(global::Sekai.UserBeginnerMissionList),
					2058
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayParty),
					2059
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItemTab),
					2060
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicCategory),
					2061
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomenaBgm),
					2063
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting),
					2064
				},
				{
					typeof(global::Sekai.UserAdRewardReceiveResponse),
					2065
				},
				{
					typeof(global::Sekai.PostUserAdRewardAPIRequest),
					2066
				},
				{
					typeof(global::Sekai.PutUserAdRewardAPIRequest),
					2067
				},
				{
					typeof(global::Sekai.PutUserAdRewardResponse),
					2068
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiPhotoSaveRequest),
					2069
				},
				{
					typeof(global::Sekai.MasterBeginnerMission),
					2071
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomMusicScoreTag),
					2072
				},
				{
					typeof(global::Sekai.ResourceBoxDetail),
					2073
				},
				{
					typeof(global::Sekai.MasterResourceBox),
					2074
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMusicRecord),
					2077
				},
				{
					typeof(global::Sekai.MasterGachaFreebieGroup),
					2078
				},
				{
					typeof(global::Sekai.UserMusicVideoRequest),
					2079
				},
				{
					typeof(global::Sekai.MasterSkillPracticeTicket),
					2080
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule),
					2081
				},
				{
					typeof(global::Sekai.ApiData.CustomMusicScorePublishedSearchResponse),
					2084
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteLayout),
					2086
				},
				{
					typeof(global::Sekai.MasterGachaTabParent),
					2087
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse),
					2088
				},
				{
					typeof(global::Sekai.MasterIngamePlayLevels),
					2089
				},
				{
					typeof(global::Sekai.ImageCache.ImageCache),
					2090
				},
				{
					typeof(global::Sekai.DebugAddUserBoostRequest),
					2091
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiReleaseElement),
					2092
				},
				{
					typeof(global::Sekai.MasterFacility),
					2093
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest),
					2094
				},
				{
					typeof(global::Sekai.PostUserPaidVirtualLiveScheduleRequest),
					2095
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiRecycleToolRequest),
					2096
				},
				{
					typeof(global::Sekai.MasterBond),
					2097
				},
				{
					typeof(global::Sekai.UserMvDeck),
					2099
				},
				{
					typeof(global::Sekai.UserMvDeckData),
					2100
				},
				{
					typeof(global::Sekai.UserHonorRequest),
					2101
				},
				{
					typeof(global::Sekai.PrivateRoomNumberPayload),
					2105
				},
				{
					typeof(global::Sekai.PrivateRoomNumberRequest),
					2106
				},
				{
					typeof(global::Sekai.PrivateRoomNumberPatchRequest),
					2107
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateCommonSkin),
					2108
				},
				{
					typeof(global::Sekai.MasterReleaseCondition),
					2109
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyMysekaiSiteHarvestFixtureRepeatRefresh),
					2110
				},
				{
					typeof(Sekai.ApiData.MasterVirtualShopItemFirstPurchaseBonus),
					2111
				},
				{
					typeof(global::Sekai.MasterPlayerRankReward),
					2112
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureSubGenre),
					2113
				},
				{
					typeof(global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse),
					2114
				},
				{
					typeof(global::Sekai.UserTutorialRequest),
					2115
				},
				{
					typeof(global::Sekai.MasterGachaBonusPoint),
					2116
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse),
					2117
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionGetBackNumberListResponse),
					2118
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteLevel),
					2121
				},
				{
					typeof(Sekai.ApiData.MasterCardExtra),
					2122
				},
				{
					typeof(global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup),
					2123
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse),
					2124
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionBanInfo),
					2125
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiResponse),
					2126
				},
				{
					typeof(Sekai.MasterAdReward),
					2127
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiConvertReceiveResponse),
					2128
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScoreDraft),
					2129
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGateChangeSkinRequest),
					2170
				},
				{
					typeof(global::Sekai.MasterRankMatchPenalty),
					2171
				},
				{
					typeof(global::Sekai.ApiData.UserRateChoiceGachaWishResponse),
					2174
				},
				{
					typeof(global::Sekai.MasterStoryMission),
					2175
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup),
					2176
				},
				{
					typeof(global::Sekai.MasterStreamingLiveTicket),
					2177
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement),
					2178
				},
				{
					typeof(global::Sekai.UserBoostItemRequest.Cost),
					2179
				},
				{
					typeof(global::Sekai.UserBoostItemRequest),
					2180
				},
				{
					typeof(global::Sekai.ApiData.BulkHarvestFixture),
					2182
				},
				{
					typeof(global::Sekai.ApiData.MysekaiStaminaUsed),
					2183
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest),
					2184
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFrameGroup),
					2185
				},
				{
					typeof(global::Sekai.ApiData.MysekaiHousingExhibitionMysekaiGate),
					2186
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse),
					2187
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiOperateGamedataRequest),
					2188
				},
				{
					typeof(global::Sekai.UserGachaWishRequest),
					2189
				},
				{
					typeof(global::Sekai.StoryFavorite.PostShareStoryFavoriteRequest),
					2190
				},
				{
					typeof(global::Sekai.MasterMultiLiveLobby),
					2191
				},
				{
					typeof(global::Sekai.StoryFavorite.UserStoryComment),
					2192
				},
				{
					typeof(global::Sekai.StoryFavorite.GetStoryFavoriteCommentResponse),
					2193
				},
				{
					typeof(global::Sekai.UserDiarkisAuthResponse),
					2196
				},
				{
					typeof(global::Sekai.MasterCustomProfileGachaTabParent),
					2197
				},
				{
					typeof(global::Sekai.MasterBillingShopItemGroup),
					2198
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLive),
					2200
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume2d),
					2201
				},
				{
					typeof(global::Sekai.DebugUserProgressCharacterMissionRequest),
					2202
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest),
					2204
				},
				{
					typeof(global::Sekai.UserRanking),
					2205
				},
				{
					typeof(global::Sekai.ApiData.MasterRateChoiceGachaWish),
					2206
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup),
					2207
				},
				{
					typeof(global::Sekai.MasterBiilingProduct),
					2208
				},
				{
					typeof(global::Sekai.DebugUserLiveMissionRequest),
					2209
				},
				{
					typeof(global::Sekai.MasterSpecialSeason),
					2210
				},
				{
					typeof(global::Sekai.MasterSpecialSeasonArea),
					2211
				},
				{
					typeof(global::Sekai.ApiData.MasterLiveClearVoice),
					2212
				},
				{
					typeof(global::Sekai.UserInfoBillingAPIRequest),
					2214
				},
				{
					typeof(global::Sekai.UserInfoBillingReceiveResponse),
					2215
				},
				{
					typeof(global::Sekai.UserBeforeBillingAPIRequest),
					2216
				},
				{
					typeof(global::Sekai.UserBeforeBillingReceiveResponse),
					2217
				},
				{
					typeof(global::Sekai.UserBillingAPIRequest),
					2218
				},
				{
					typeof(global::Sekai.UserDeferredBillingAPIRequest),
					2219
				},
				{
					typeof(global::Sekai.UserDeferredBillingAPIResponse),
					2220
				},
				{
					typeof(global::Sekai.UserDeferredSyncAPIRequest),
					2221
				},
				{
					typeof(global::Sekai.UserDeferredSyncAPIResponse),
					2222
				},
				{
					typeof(global::Sekai.UserBillingReceiveResponse),
					2223
				},
				{
					typeof(global::Sekai.UserAfterBillingAPIRequest),
					2224
				},
				{
					typeof(global::Sekai.UserBillingHistory),
					2225
				},
				{
					typeof(global::Sekai.UserAfterBillingReceiveResponse),
					2226
				},
				{
					typeof(global::Sekai.UserBillableLimitAgeReceiveResponse),
					2227
				},
				{
					typeof(global::Sekai.UserBillingRefundReceiveResponse),
					2228
				},
				{
					typeof(global::Sekai.DeleteUserBillingBulkAPIResponse),
					2229
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiConvertReceiveRequest),
					2230
				},
				{
					typeof(global::Sekai.ACLocalCacheData),
					2233
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest),
					2234
				},
				{
					typeof(global::Sekai.MasterMusicOriginal),
					2235
				},
				{
					typeof(global::Sekai.LiveSettingData),
					2236
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiRecycleResponse),
					2237
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSystemFixture),
					2238
				},
				{
					typeof(global::Sekai.MasterCustomProfileUserInterfaceIconResource),
					2239
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion),
					2241
				},
				{
					typeof(global::Sekai.DebugReleaseLiveCharacterArchiveVoiceRequest),
					2242
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour),
					2243
				},
				{
					typeof(global::Sekai.EventRankingReward),
					2244
				},
				{
					typeof(global::Sekai.EventRankingRewardRange),
					2245
				},
				{
					typeof(global::Sekai.MasterEvent),
					2246
				},
				{
					typeof(global::Sekai.MasterGachaTicket),
					2248
				},
				{
					typeof(global::Sekai.GetAndroidGpgsSubResponse),
					2249
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture),
					2250
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest),
					2251
				},
				{
					typeof(global::Sekai.PostRecommendStoryClickLogAPIRequest),
					2252
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse),
					2253
				},
				{
					typeof(global::Sekai.ApiData.UserReportMysekaiHousingCompetitionRequest),
					2254
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMissionPass),
					2255
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup),
					2256
				},
				{
					typeof(global::Sekai.UserPenlightRequest),
					2257
				},
				{
					typeof(global::Sekai.UserPenlightResponse),
					2258
				},
				{
					typeof(global::Sekai.UserGachaCeilItemExchangeRequest),
					2259
				},
				{
					typeof(global::Sekai.UserGachaCeilExchangeRequest),
					2260
				},
				{
					typeof(global::Sekai.UserGachaCeilExchangeResponse),
					2261
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHarvestSpawnRequest),
					2262
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline),
					2263
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest),
					2264
				},
				{
					typeof(global::Sekai.MasterEventRarityBonusRate),
					2265
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialAutoExchangeMusicVocal),
					2266
				},
				{
					typeof(global::Sekai.DebugPanelMissionOperationRequest),
					2267
				},
				{
					typeof(global::Sekai.MasterMusicTag),
					2268
				},
				{
					typeof(global::Sekai.UserShopItemData),
					2269
				},
				{
					typeof(global::Sekai.UserShopItemResponse),
					2270
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest),
					2271
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse),
					2273
				},
				{
					typeof(global::Sekai.UserBlockListRequest),
					2274
				},
				{
					typeof(global::Sekai.UserPrivateRoomSettings),
					2279
				},
				{
					typeof(global::Sekai.MultiLiveRequest),
					2280
				},
				{
					typeof(global::Sekai.MultiLiveResponse),
					2281
				},
				{
					typeof(global::Sekai.UserMultiLiveRequest),
					2282
				},
				{
					typeof(global::Sekai.UserMultiLiveResponse),
					2283
				},
				{
					typeof(global::Sekai.UserMultiLiveClearScoreRequest),
					2284
				},
				{
					typeof(global::Sekai.UserMultiLiveClearRequest),
					2285
				},
				{
					typeof(global::Sekai.UserMultiLiveClearScoreResponse),
					2286
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScoreLiveResultResponse),
					2287
				},
				{
					typeof(global::Sekai.ApiData.OfficialMusicScoreLiveResultResponse),
					2288
				},
				{
					typeof(global::Sekai.ApiData.CustomMusicScoreLiveResultResponse),
					2289
				},
				{
					typeof(global::Sekai.UserMultiLiveClearResponse),
					2290
				},
				{
					typeof(global::Sekai.UserMultiIngameCutins),
					2292
				},
				{
					typeof(global::Sekai.UserMultiLivePenaltyRequest),
					2293
				},
				{
					typeof(global::Sekai.UserPresentHistoryData),
					2294
				},
				{
					typeof(global::Sekai.UserPresentReceiveResponse),
					2295
				},
				{
					typeof(global::Sekai.UserPresentHistoriesResponse),
					2296
				},
				{
					typeof(global::Sekai.UserPresentAPIRequest),
					2297
				},
				{
					typeof(global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultRequest),
					2298
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFrame),
					2299
				},
				{
					typeof(global::Sekai.MasterGiftGachaExchange),
					2300
				},
				{
					typeof(global::Sekai.UserAppeal),
					2301
				},
				{
					typeof(global::Sekai.UserAppealRequest),
					2302
				},
				{
					typeof(global::Sekai.MasterClientConfig),
					2303
				},
				{
					typeof(global::Sekai.MasterGameCharacter),
					2304
				},
				{
					typeof(global::Sekai.MasterUnitProfile),
					2305
				},
				{
					typeof(global::Sekai.MasterActionSet),
					2306
				},
				{
					typeof(global::Sekai.MasterCharacter2D),
					2307
				},
				{
					typeof(global::Sekai.MasterSkillEffectDetail),
					2308
				},
				{
					typeof(global::Sekai.MasterSkillEnhanceCondition),
					2309
				},
				{
					typeof(global::Sekai.MasterSkillEnhance),
					2310
				},
				{
					typeof(global::Sekai.MasterSkillEffect),
					2311
				},
				{
					typeof(global::Sekai.MasterSkill),
					2312
				},
				{
					typeof(global::Sekai.MasterPlayLevelScore),
					2313
				},
				{
					typeof(global::Sekai.MasterAreaItem),
					2314
				},
				{
					typeof(global::Sekai.MasterMaterial),
					2315
				},
				{
					typeof(global::Sekai.MasterIngameNotes),
					2316
				},
				{
					typeof(global::Sekai.MasterIngameNoteJudges),
					2317
				},
				{
					typeof(global::Sekai.MasterIngameCutins),
					2318
				},
				{
					typeof(global::Sekai.MasterIngameJudgeFrame),
					2319
				},
				{
					typeof(global::Sekai.MasterGachaPickup),
					2320
				},
				{
					typeof(global::Sekai.MasterGachaDetail),
					2321
				},
				{
					typeof(global::Sekai.MasterGachaCardRarityRate),
					2322
				},
				{
					typeof(global::Sekai.MasterGacha),
					2323
				},
				{
					typeof(global::Sekai.MasterGachaBonus),
					2324
				},
				{
					typeof(global::Sekai.MasterGachaExtra),
					2325
				},
				{
					typeof(global::Sekai.ApiData.MasterGachaBonusRewardItemGroup),
					2326
				},
				{
					typeof(global::Sekai.MasterGachaCharacterBonus),
					2327
				},
				{
					typeof(global::Sekai.MasterCostume3D),
					2328
				},
				{
					typeof(global::Sekai.MasterCostume3DModel),
					2329
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit),
					2330
				},
				{
					typeof(global::Sekai.MasterTopic),
					2331
				},
				{
					typeof(global::Sekai.MasterRuleSlide),
					2332
				},
				{
					typeof(global::Sekai.MasterLiveStage),
					2333
				},
				{
					typeof(global::Sekai.MasterLessonCost),
					2334
				},
				{
					typeof(global::Sekai.MasterMasterLesson),
					2335
				},
				{
					typeof(global::Sekai.MasterMasterLessonReward),
					2336
				},
				{
					typeof(global::Sekai.MasterCardSkillCost),
					2337
				},
				{
					typeof(global::Sekai.MasterMaterialExchangeSummary),
					2341
				},
				{
					typeof(global::Sekai.ApiData.MasterHomeExchangeButton),
					2342
				},
				{
					typeof(global::Sekai.MasterBoostItem),
					2343
				},
				{
					typeof(global::Sekai.CharacterRankAchieveResource),
					2344
				},
				{
					typeof(global::Sekai.MasterCharacterRank),
					2345
				},
				{
					typeof(global::Sekai.MasterNormalMission),
					2347
				},
				{
					typeof(global::Sekai.MasterBeginnerMissionV2),
					2348
				},
				{
					typeof(global::Sekai.MasterHonorMission),
					2349
				},
				{
					typeof(global::Sekai.MasterHonorMissionTypeOrder),
					2350
				},
				{
					typeof(global::Sekai.MasterPenlight),
					2351
				},
				{
					typeof(global::Sekai.MasterPenlightColor),
					2352
				},
				{
					typeof(global::Sekai.MasterGachaCeilItem),
					2353
				},
				{
					typeof(global::Sekai.MasterGachaCeilExchangeCost),
					2354
				},
				{
					typeof(global::Sekai.MasterGachaCeilExchangeSubstituteCost),
					2355
				},
				{
					typeof(global::Sekai.MasterGachaCeilExchange),
					2356
				},
				{
					typeof(global::Sekai.MasterGachaCeilExchangeSummary),
					2357
				},
				{
					typeof(global::Sekai.ChallengeLiveDetail),
					2358
				},
				{
					typeof(global::Sekai.MasterChallengeLive),
					2359
				},
				{
					typeof(global::Sekai.MasterChallengeLiveDeck),
					2360
				},
				{
					typeof(global::Sekai.MasterChallengeLiveStage),
					2361
				},
				{
					typeof(global::Sekai.MasterChallengeLiveStageEx),
					2362
				},
				{
					typeof(global::Sekai.MasterChallengeLiveHighScoreReward),
					2363
				},
				{
					typeof(global::Sekai.MasterChallengeLiveCharacter),
					2364
				},
				{
					typeof(global::Sekai.MasterChallengeLivePlayDayReward),
					2365
				},
				{
					typeof(global::Sekai.MasterChallengeLivePlayDayRewardPeriod),
					2366
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessage),
					2367
				},
				{
					typeof(global::Sekai.MasterPanelMissionReward),
					2368
				},
				{
					typeof(global::Sekai.MasterPanelMission),
					2369
				},
				{
					typeof(global::Sekai.MasterPanelMissionSheet),
					2370
				},
				{
					typeof(global::Sekai.MasterPanelMissionSheetGroup),
					2371
				},
				{
					typeof(global::Sekai.MasterPanelMissionCampaign),
					2372
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit),
					2373
				},
				{
					typeof(global::Sekai.MasterGameCharacterUnit),
					2374
				},
				{
					typeof(global::Sekai.MasterAvatarAccessory),
					2375
				},
				{
					typeof(global::Sekai.MasterAvatarCostume),
					2376
				},
				{
					typeof(global::Sekai.MasterVirtualShopItem),
					2377
				},
				{
					typeof(global::Sekai.MasterVirtualShop),
					2378
				},
				{
					typeof(global::Sekai.MasterNGWord),
					2379
				},
				{
					typeof(global::Sekai.MasterColorfulPass),
					2380
				},
				{
					typeof(global::Sekai.MasterBeginnerLoginBonus),
					2381
				},
				{
					typeof(global::Sekai.MasterBeginnerLoginBonusSummary),
					2382
				},
				{
					typeof(global::Sekai.MasterLoginBonusLive2D),
					2383
				},
				{
					typeof(global::Sekai.MasterEpisodeMusicVideoCostume),
					2384
				},
				{
					typeof(global::Sekai.MasterEventItem),
					2391
				},
				{
					typeof(global::Sekai.MasterEventStory),
					2394
				},
				{
					typeof(global::Sekai.MasterPreliminaryTournament),
					2397
				},
				{
					typeof(global::Sekai.MasterAppeal),
					2398
				},
				{
					typeof(global::Sekai.MasterGameCharacterUnit3DMotion),
					2399
				},
				{
					typeof(global::Sekai.MasterStreamingLiveBGM),
					2400
				},
				{
					typeof(global::Sekai.CustomProfile.MasterTextColor),
					2401
				},
				{
					typeof(global::Sekai.CustomProfile.MasterResource),
					2402
				},
				{
					typeof(global::Sekai.CustomProfile.MasterFont),
					2403
				},
				{
					typeof(global::Sekai.CustomProfile.MasterResourceExcludeCard),
					2404
				},
				{
					typeof(global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior),
					2405
				},
				{
					typeof(global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail),
					2406
				},
				{
					typeof(global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha),
					2407
				},
				{
					typeof(global::Sekai.MasterBondsHonorWord),
					2408
				},
				{
					typeof(global::Sekai.ApiData.MasterHonorBackground),
					2409
				},
				{
					typeof(global::Sekai.ApiData.MasterHonorWord),
					2410
				},
				{
					typeof(global::Sekai.MasterFriendInvitationCampaignMissionReward),
					2411
				},
				{
					typeof(global::Sekai.MasterFriendInvitationCampaignMission),
					2412
				},
				{
					typeof(global::Sekai.MasterFriendInvitationCampaign),
					2413
				},
				{
					typeof(global::Sekai.MasterBondsHonorLevel),
					2419
				},
				{
					typeof(global::Sekai.MasterBondsHonor),
					2420
				},
				{
					typeof(global::Sekai.MasterBondLive2d),
					2421
				},
				{
					typeof(global::Sekai.MasterIngameNoteJudgeTechnicalScore),
					2422
				},
				{
					typeof(global::Sekai.MasterRankMatchPlacement),
					2423
				},
				{
					typeof(global::Sekai.MasterVirtualLivePamphlet),
					2424
				},
				{
					typeof(global::Sekai.MasterMusicAssetVariant),
					2425
				},
				{
					typeof(global::Sekai.MasterLimitedTitleScreen),
					2426
				},
				{
					typeof(global::Sekai.MasterCharacterMissionV2),
					2427
				},
				{
					typeof(global::Sekai.MasterCharacterMissionV2ParameterGroup),
					2428
				},
				{
					typeof(global::Sekai.MasterCharacterMissionV2AreaItem),
					2429
				},
				{
					typeof(global::Sekai.MasterStreamingLiveSetlist),
					2430
				},
				{
					typeof(global::Sekai.MasterStreamingLiveArchive),
					2431
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLiveShopItemGroup),
					2432
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloom),
					2433
				},
				{
					typeof(global::Sekai.MasterVirtualItemRelation),
					2434
				},
				{
					typeof(global::Sekai.MasterAnother3dmvCutIn),
					2435
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus),
					2436
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomRankingRewardRange),
					2437
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicSoundTrackCategory),
					2438
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveVoiceTag),
					2439
				},
				{
					typeof(Sekai.MasterAreaSpiritWorldTreeReactionLottery),
					2440
				},
				{
					typeof(Sekai.MasterAreaSpiritWorldTree),
					2441
				},
				{
					typeof(global::Sekai.ApiData.MasterAreaDecoration),
					2442
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeCampaign),
					2443
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeItem),
					2444
				},
				{
					typeof(global::Sekai.MasterBillingShopTabParents),
					2445
				},
				{
					typeof(global::Sekai.MasterBillingShopTabChildren),
					2446
				},
				{
					typeof(Sekai.MasterVirtualShopItemFirstPurchaseBonus),
					2447
				},
				{
					typeof(global::Sekai.ApiData.MasterSubGameCharacterPenlightColor),
					2448
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus),
					2449
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture),
					2450
				},
				{
					typeof(global::Sekai.ApiData.MasterBirthdayPartyScenario),
					2451
				},
				{
					typeof(global::Sekai.ApiData.MasterEventCardBonusLimit),
					2452
				},
				{
					typeof(global::Sekai.ApiData.MasterEventTotalPowerLimit),
					2453
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel),
					2454
				},
				{
					typeof(global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator),
					2455
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSite),
					2456
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiRankRelease),
					2457
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiStaminaRecovery),
					2458
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteBgm),
					2459
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor),
					2460
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout),
					2461
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureTag),
					2462
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiToolTab),
					2463
				},
				{
					typeof(global::Sekai.ApiData.MasterPenlightUnit),
					2464
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost),
					2465
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost),
					2466
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePutSound),
					2467
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget),
					2468
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiShop),
					2469
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiShopCost),
					2470
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialTalk),
					2471
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction),
					2472
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk),
					2473
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup),
					2474
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup),
					2475
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline),
					2476
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction),
					2477
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm),
					2478
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall),
					2479
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateLevel),
					2480
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate),
					2481
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixturePlant),
					2482
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation),
					2483
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone),
					2484
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice),
					2485
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot),
					2486
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMaterialPossession),
					2487
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiPhotoDecoration),
					2488
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiNormalMissionSheet),
					2489
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiNormalMission),
					2490
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp),
					2491
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiColorfulPass),
					2492
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter),
					2493
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture),
					2494
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiSiteFootstep),
					2495
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit),
					2496
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup),
					2497
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup),
					2498
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction),
					2499
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiHousingCompetition),
					2500
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource),
					2501
				},
				{
					typeof(global::Sekai.SuiteMaster),
					2502
				},
				{
					typeof(global::Sekai.CachedMaserDataAll),
					2503
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionMysekaiGate),
					2504
				},
				{
					typeof(global::Sekai.DebugClearMusicsRequest),
					2505
				},
				{
					typeof(Sekai.ApiData.MasterMysekaiSiteHarvestUnavailableSpot),
					2506
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScorePublishRequest),
					2507
				},
				{
					typeof(global::Sekai.AnotherUser),
					2508
				},
				{
					typeof(global::Sekai.AnotherUserCard),
					2509
				},
				{
					typeof(global::Sekai.AnotherUserCharacter),
					2510
				},
				{
					typeof(global::Sekai.AnotherUserChallengeLiveSoloStage),
					2511
				},
				{
					typeof(global::Sekai.AnotherUserMusicDifficultyClearCount),
					2512
				},
				{
					typeof(global::Sekai.AnotherUserConfig),
					2513
				},
				{
					typeof(global::Sekai.AnotherUserMultiLiveTopScoreCount),
					2514
				},
				{
					typeof(global::Sekai.AnotherTotalPower),
					2515
				},
				{
					typeof(global::Sekai.GetAnotherProfileResponse),
					2516
				},
				{
					typeof(global::Sekai.UserHonorMissions),
					2517
				},
				{
					typeof(global::Sekai.DebugPutFriendInvitationCampaignOperateEntryRequest),
					2518
				},
				{
					typeof(global::Sekai.DebugPutFriendInvitationCampaignMissionOperationRequest),
					2519
				},
				{
					typeof(global::CP.StorageLogSettings),
					2520
				},
				{
					typeof(global::Sekai.ImageCache.ImageCacheMeta),
					2521
				},
				{
					typeof(global::Sekai.ImageCache.ImageCacheMetaInfos),
					2522
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingSketchRequest),
					2523
				},
				{
					typeof(global::Sekai.StampLocalSetting),
					2524
				},
				{
					typeof(global::Sekai.StampViewLocalSetting),
					2525
				},
				{
					typeof(global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest),
					2526
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponse),
					2527
				},
				{
					typeof(global::Sekai.ApiData.UserAdRewardPostRequest),
					2528
				},
				{
					typeof(global::Sekai.DebugAddUserExpRequest),
					2529
				},
				{
					typeof(global::Sekai.ApiData.UserAdRewardPutRequest),
					2530
				},
				{
					typeof(global::Sekai.UserDeckUpdate),
					2531
				},
				{
					typeof(global::Sekai.UserWorldBloomSupportDeckUpdate),
					2532
				},
				{
					typeof(global::Sekai.PutUserDeckRequest),
					2533
				},
				{
					typeof(global::Sekai.UserDeckResponse),
					2534
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse),
					2535
				},
				{
					typeof(global::Sekai.UserNormalMissionList),
					2536
				},
				{
					typeof(global::Sekai.ApiData.DiarkisDynamicProperty),
					2537
				},
				{
					typeof(global::Sekai.ApiData.UserOfflineEventResponse),
					2583
				},
				{
					typeof(global::Sekai.PutUserLoginStatusRequest),
					2584
				},
				{
					typeof(global::Sekai.UserLiveRequest),
					2585
				},
				{
					typeof(global::Sekai.UpdatedResources),
					2586
				},
				{
					typeof(global::Sekai.UserLive),
					2589
				},
				{
					typeof(global::Sekai.UserLiveClearRequest),
					2590
				},
				{
					typeof(global::Sekai.UserLiveClearResponse),
					2591
				},
				{
					typeof(global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopListResponse),
					2592
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiCraftRequest),
					2593
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest),
					2594
				},
				{
					typeof(global::Sekai.DebugPresetUserStoryFavoriteAPIRequest),
					2595
				},
				{
					typeof(global::Sekai.UserFixCostumeRequest),
					2597
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiObtainFixturesBulkRequest),
					2598
				},
				{
					typeof(global::Sekai.UserVirtualLiveRankingResult),
					2609
				},
				{
					typeof(global::Sekai.UserVirtualLiveRankingResponse),
					2610
				},
				{
					typeof(global::Sekai.PostUserVirtualLiveScheduleRequest),
					2611
				},
				{
					typeof(global::Sekai.UserStampUsage),
					2613
				},
				{
					typeof(global::Sekai.UserAvatarMotionUsage),
					2614
				},
				{
					typeof(global::Sekai.UserPenlightColorUsage),
					2615
				},
				{
					typeof(global::Sekai.UserVirtualLiveAction),
					2616
				},
				{
					typeof(global::Sekai.MusicPlay),
					2617
				},
				{
					typeof(global::Sekai.LoadingTime),
					2618
				},
				{
					typeof(global::Sekai.UserVirtualLiveUpdateRequest),
					2619
				},
				{
					typeof(global::Sekai.UserVirtualLiveUpdateResponse),
					2620
				},
				{
					typeof(global::Sekai.UserVirtualLiveChannelResponse.ChannelResponse),
					2621
				},
				{
					typeof(global::Sekai.UserVirtualLiveChannelResponse),
					2622
				},
				{
					typeof(global::Sekai.UserVirtualLiveChannelRequest),
					2623
				},
				{
					typeof(global::Sekai.UserColorfulPassV2ReceiveResponse),
					2624
				},
				{
					typeof(global::Sekai.UserVirtualLiveLobbyAction),
					2625
				},
				{
					typeof(global::Sekai.UserVirtualLiveWaitingRoomLogRequest),
					2626
				},
				{
					typeof(global::Sekai.UserVirtualLiveLogRequest),
					2627
				},
				{
					typeof(global::Sekai.ApiData.UserReportChat),
					2628
				},
				{
					typeof(global::Sekai.ApiData.UserReportMysekaiChatRequest),
					2629
				},
				{
					typeof(global::Sekai.UserStoryRecommendResponse.UserStoryRecommend),
					2630
				},
				{
					typeof(global::Sekai.UserStoryRecommendResponse),
					2631
				},
				{
					typeof(global::Sekai.AccountDeviceIdData),
					2632
				},
				{
					typeof(global::Sekai.MasterStreamingLiveSetlistCharacter),
					2633
				},
				{
					typeof(global::Sekai.ApiData.UserGachaSelectCharacterRequest),
					2634
				},
				{
					typeof(global::Sekai.UserCostume3DShopResponse),
					2635
				},
				{
					typeof(global::Sekai.StoryFavorite.PutMyStoryFavoriteCommentRequest),
					2636
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest),
					2637
				},
				{
					typeof(global::Sekai.DebugRaiseBondRankRequest),
					2638
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit),
					2639
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest),
					2640
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest),
					2641
				},
				{
					typeof(global::Sekai.MasterStreamingLiveScriptableData),
					2643
				},
				{
					typeof(global::Sekai.ApiData.UserSerialCodeItemProcessRequest),
					2645
				},
				{
					typeof(global::Sekai.ApiData.UserHomeCardResponse),
					2646
				},
				{
					typeof(global::Sekai.ModuleMaintenanceResponse),
					2647
				},
				{
					typeof(global::Sekai.UserStoryMissionResponse),
					2648
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest),
					2650
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiRoomResponse),
					2661
				},
				{
					typeof(global::Sekai.UserOfflineEventEntry),
					2662
				},
				{
					typeof(global::Sekai.PostUserOfflineEventApiResponse),
					2663
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiMusicPlayEjectRequest),
					2664
				},
				{
					typeof(Sekai.ApiData.UserObtainedMaterialAutoExchangeMusicVocal),
					2676
				},
				{
					typeof(global::Sekai.UserFriendInvitationCampaignRequest),
					2677
				},
				{
					typeof(global::Sekai.UserObtainResourceResult),
					2678
				},
				{
					typeof(global::Sekai.UserFriendInvitationCampaignRegisterResponse),
					2679
				},
				{
					typeof(global::Sekai.UserFriendInvitationCampaignResponse),
					2680
				},
				{
					typeof(global::Sekai.CustomProfile.StoryFavoriteData),
					2681
				},
				{
					typeof(global::Sekai.CustomProfile.MiniCharaData),
					2682
				},
				{
					typeof(global::Sekai.CustomProfile.ScreenFilterData),
					2683
				},
				{
					typeof(global::Sekai.CustomProfile.ProfileTemplateLayoutData.Unit),
					2684
				},
				{
					typeof(global::Sekai.CustomProfile.ProfileTemplateLayoutData),
					2685
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest),
					2686
				},
				{
					typeof(global::Sekai.UserInheritRequest),
					2687
				},
				{
					typeof(global::Sekai.UserInheritResponse),
					2688
				},
				{
					typeof(global::Sekai.UserIPassInheritRequest),
					2689
				},
				{
					typeof(global::Sekai.UserIPassInheritResponse),
					2690
				},
				{
					typeof(global::Sekai.UserInheritLimitEventEndResponse),
					2691
				},
				{
					typeof(global::Sekai.PlatformInheritResponse),
					2692
				},
				{
					typeof(global::Sekai.ApiData.MasterBillingShopTabParent),
					2694
				},
				{
					typeof(global::Sekai.DebugAddBlockUserAPIRequest),
					2695
				},
				{
					typeof(global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent),
					2696
				},
				{
					typeof(global::Sekai.DebugAddBondExpRequest),
					2698
				},
				{
					typeof(global::Sekai.ApiData.UserSerialCodeItemProcessResponse),
					2699
				},
				{
					typeof(global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget),
					2700
				},
				{
					typeof(global::Sekai.UserDeckList),
					2701
				},
				{
					typeof(global::Sekai.ApiData.UserBirthdayPartyGatherResponse),
					2702
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiRoomEntryResponse),
					2703
				},
				{
					typeof(global::Sekai.UserVirtualShopResponse),
					2704
				},
				{
					typeof(global::Sekai.ApiData.UserHomeCardRequest),
					2705
				},
				{
					typeof(global::Sekai.DebugRaiseUserRankRequest),
					2706
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse),
					2707
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiBlueprintShopPurchaseResponse),
					2708
				},
				{
					typeof(global::Sekai.UserUsedVirtualLiveTicketRequest),
					2709
				},
				{
					typeof(global::Sekai.MasterCharacterRankReward),
					2710
				},
				{
					typeof(global::Sekai.PostUserCardMasterLessonAPIRequest),
					2711
				},
				{
					typeof(global::Sekai.PostUserCardMasterLessonAPIResponse),
					2712
				},
				{
					typeof(global::Sekai.UserShopResponse),
					2717
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse),
					2718
				},
				{
					typeof(global::Sekai.UserColorfulPass),
					2719
				},
				{
					typeof(global::Sekai.UserColorfulPassReceiveResponse),
					2720
				},
				{
					typeof(global::Sekai.UserWorldBloomRanking),
					2721
				},
				{
					typeof(global::Sekai.UserEventRankingResponse),
					2722
				},
				{
					typeof(global::Sekai.UserWorldBloomChapterRankingBorderResponse),
					2723
				},
				{
					typeof(global::Sekai.UserEventRankingBorderResponse),
					2724
				},
				{
					typeof(global::Sekai.ApiData.UserBirthdayPartyGatherRequest),
					2725
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiChatMessage),
					2726
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiChatLogRequest),
					2727
				},
				{
					typeof(global::Sekai.PostUserConfigRequest),
					2728
				},
				{
					typeof(global::Sekai.ApiData.DebugUserCustomProfileObtainAllRequest),
					2729
				},
				{
					typeof(global::Sekai.UserExchangeResponse),
					2731
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiRoomRequest),
					2732
				},
				{
					typeof(global::Sekai.UserHomeRefreshRequest),
					2733
				},
				{
					typeof(global::Sekai.UserConvertedGachaCeilItem),
					2734
				},
				{
					typeof(global::Sekai.UserReceivedEventMissionReward),
					2735
				},
				{
					typeof(global::Sekai.UserReceivedFriendInvitationCampaignMissionReward),
					2736
				},
				{
					typeof(Sekai.UserObtainedMaterialAutoExchangeMusicVocal),
					2737
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScorePublishedBanInfo),
					2738
				},
				{
					typeof(global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward),
					2739
				},
				{
					typeof(global::Sekai.UserHomeRefreshResponse),
					2740
				},
				{
					typeof(global::Sekai.UserAvatarRequest),
					2741
				},
				{
					typeof(global::Sekai.UserAvatarResponse),
					2742
				},
				{
					typeof(global::Sekai.UserAvatarMotionFavoriteRequest),
					2743
				},
				{
					typeof(global::Sekai.UserAvatarMotionFavoriteResponse),
					2744
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiRecoveryStaminaRequest),
					2745
				},
				{
					typeof(global::Sekai.DebugReadAllEventStoriesRequest),
					2746
				},
				{
					typeof(global::Sekai.PutUserFriendFavoriteRequest),
					2749
				},
				{
					typeof(global::Sekai.PostUserFriendRequest),
					2750
				},
				{
					typeof(global::Sekai.ExampleResponse),
					2751
				},
				{
					typeof(global::Sekai.ExampleRequest),
					2752
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiPhotoSetToMysekaiInfoRequest),
					2753
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest),
					2754
				},
				{
					typeof(global::Sekai.ApiData.MysekaiToolUsed),
					2755
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHarvestRequest),
					2756
				},
				{
					typeof(global::Sekai.DebugAddUnitExpRequest),
					2757
				},
				{
					typeof(Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery),
					2758
				},
				{
					typeof(global::Sekai.SnippetMasterResourceBoxCacheData),
					2759
				},
				{
					typeof(global::Sekai.SnippetMasterCostume3dModelDefaultHairCacheData),
					2855
				},
				{
					typeof(global::Sekai.ApiData.UserSerialCodeProcessRequest),
					2761
				},
				{
					typeof(Sekai.ApiData.MasterAdReward),
					2764
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiObtainMysekaiRankExpRequest),
					2765
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiGateChangeGateRequest),
					2768
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse),
					2772
				},
				{
					typeof(global::Sekai.PutUserProfileRequest),
					2773
				},
				{
					typeof(global::Sekai.UserData),
					2774
				},
				{
					typeof(global::Sekai.GetUserProfileResponse),
					2775
				},
				{
					typeof(global::Sekai.PutUserProfileHonorRequest),
					2776
				},
				{
					typeof(global::Sekai.UserRankMatchRankingResponse),
					2777
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiBlueprintLendCraftCountRequest),
					2778
				},
				{
					typeof(Sekai.UserStampFavoriteResource),
					2779
				},
				{
					typeof(global::Sekai.UserStampFavoriteRequest),
					2780
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource),
					2781
				},
				{
					typeof(global::Sekai.ApiData.GachaCharacterAllBonusObtain),
					2782
				},
				{
					typeof(global::Sekai.UserLiveResultCharacterRequest),
					2783
				},
				{
					typeof(global::Sekai.BirthdayPartyReadInformationCacheData),
					2786
				},
				{
					typeof(global::Sekai.ClientErrorResponse),
					2787
				},
				{
					typeof(global::Sekai.MusicCacheSettingData),
					2788
				},
				{
					typeof(global::Sekai.UserSerialCodeRequest),
					2789
				},
				{
					typeof(Sekai.ApiData.MasterSubGameCharacter),
					2790
				},
				{
					typeof(global::Sekai.ApiData.UserBillingShopItemExchangeResponse),
					2795
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiOwnerLayoutResponse),
					2796
				},
				{
					typeof(global::Sekai.UserCharacterMissionV2Response),
					2798
				},
				{
					typeof(global::Sekai.StoryFavorite.PostMyStoryFavoriteCommentRequest),
					2799
				},
				{
					typeof(global::Sekai.ApiData.MasterUnitAsset),
					2800
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiRoomMigrateResponse),
					2801
				},
				{
					typeof(global::Sekai.ApiData.DebugUserEventBreakTimeUpdateRequest),
					2809
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiHarvestGatherRequest),
					2810
				},
				{
					typeof(global::Sekai.CustomProfile.UserCustomProfileCardOrder),
					2811
				},
				{
					typeof(global::Sekai.CustomProfile.UserSaveCustomProfileCardRequest),
					2812
				},
				{
					typeof(global::Sekai.CustomProfile.UserSaveCustomProfileRequest),
					2813
				},
				{
					typeof(global::Sekai.CustomProfile.UserSetCustomProfileRequest),
					2814
				},
				{
					typeof(global::Sekai.UserStreamVirtualLiveLogRequest),
					2815
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume2dGroup),
					2817
				},
				{
					typeof(global::Sekai.UserCharacterCostume3DRequest),
					2818
				},
				{
					typeof(Sekai.ApiData.MasterAreaSpiritWorldTree),
					2819
				},
				{
					typeof(global::Sekai.ApiData.MasterBillingShopTabChild),
					2820
				},
				{
					typeof(global::Sekai.UserChallengeLiveStartRequest),
					2842
				},
				{
					typeof(global::Sekai.UserChallengeLiveStartResponse),
					2843
				},
				{
					typeof(global::Sekai.UserChallengeLiveClearRequest),
					2844
				},
				{
					typeof(global::Sekai.UserChallengeLiveStageResult),
					2845
				},
				{
					typeof(global::Sekai.UserGrantedChallengeLiveHighScoreReward),
					2846
				},
				{
					typeof(global::Sekai.UserChallengeLiveHighScoreResult),
					2847
				},
				{
					typeof(global::Sekai.UserChallengeLiveClearResponse),
					2848
				},
				{
					typeof(global::Sekai.UserGrantedChallengeLiveHighScoreExpReward),
					2849
				},
				{
					typeof(global::Sekai.UserChallengeLiveCharacterResponse),
					2850
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloDeckResponse),
					2851
				},
				{
					typeof(global::Sekai.UserChallengeLiveReceiveSelectRewardResponse),
					2852
				},
				{
					typeof(global::Sekai.DebugAddFriendAPIRequest),
					2853
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiSystemFixtureActionResponse),
					2854
				},
				{
					typeof(Sekai.ApiData.UserAdReward),
					2856
				},
				{
					typeof(global::Sekai.ApiData.DebugUserVirtualLiveScheduleStatusUpdateRequest),
					2857
				},
				{
					typeof(global::Sekai.ApiData.UserHomeCardSetting),
					2858
				},
				{
					typeof(global::Sekai.PostCustomProfileCommunityReportRequest),
					2859
				},
				{
					typeof(global::Sekai.PostFriendCommunityReportRequest),
					2860
				},
				{
					typeof(global::Sekai.PostProfileCommunityReportRequest),
					2861
				},
				{
					typeof(global::Sekai.PostVirtualLiveCommunityReportRequest),
					2862
				},
				{
					typeof(global::Sekai.PostVirtualLiveCheerMessageCommunityReportRequest),
					2863
				},
				{
					typeof(global::Sekai.PostUserNameCommunityReportRequest),
					2864
				},
				{
					typeof(global::Sekai.PostStoryFavoriteCommunityReportRequest),
					2865
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse),
					2866
				},
				{
					typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalkFreeTimeline),
					2867
				},
				{
					typeof(global::Sekai.UserGachaRequest),
					2868
				},
				{
					typeof(global::Sekai.UserGachaSpinObtainPrize),
					2869
				},
				{
					typeof(global::Sekai.UserGachaFreebie),
					2870
				},
				{
					typeof(global::Sekai.UserGachaResponse),
					2871
				},
				{
					typeof(global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest),
					2872
				},
				{
					typeof(global::Sekai.ApiData.DebugUserMysekaiNormalMissionProgressRequest),
					2873
				},
				{
					typeof(global::Sekai.UserStoryMusicPlay),
					2874
				},
				{
					typeof(global::Sekai.UserStoryLogRequest),
					2875
				},
				{
					typeof(global::Sekai.UserStoryLogResponse),
					2876
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiStaminaRequest),
					2877
				},
				{
					typeof(global::Sekai.ApiData.UserMysekaiShopExchangeRequest),
					2878
				}
			};
		}

		internal static object GetFormatter(global::System.Type t)
		{
			if (lookup.TryGetValue(t, out var value))
			{
				if ((uint)value <= 2878u)
				{
					return value switch
					{
						2878 => (object)new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiShopExchangeRequestFormatter(), 
						2877 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiStaminaRequestFormatter(), 
						2876 => new global::MessagePack.Formatters.Sekai.UserStoryLogResponseFormatter(), 
						2875 => new global::MessagePack.Formatters.Sekai.UserStoryLogRequestFormatter(), 
						2874 => new global::MessagePack.Formatters.Sekai.UserStoryMusicPlayFormatter(), 
						2873 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiNormalMissionProgressRequestFormatter(), 
						2872 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequestFormatter(), 
						2871 => new global::MessagePack.Formatters.Sekai.UserGachaResponseFormatter(), 
						2870 => new global::MessagePack.Formatters.Sekai.UserGachaFreebieFormatter(), 
						2869 => new global::MessagePack.Formatters.Sekai.UserGachaSpinObtainPrizeFormatter(), 
						2868 => new global::MessagePack.Formatters.Sekai.UserGachaRequestFormatter(), 
						2867 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkFreeTimelineFormatter(), 
						2866 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiNormalMissionRewardResponseFormatter(), 
						2865 => new global::MessagePack.Formatters.Sekai.PostStoryFavoriteCommunityReportRequestFormatter(), 
						2864 => new global::MessagePack.Formatters.Sekai.PostUserNameCommunityReportRequestFormatter(), 
						2863 => new global::MessagePack.Formatters.Sekai.PostVirtualLiveCheerMessageCommunityReportRequestFormatter(), 
						2862 => new global::MessagePack.Formatters.Sekai.PostVirtualLiveCommunityReportRequestFormatter(), 
						2861 => new global::MessagePack.Formatters.Sekai.PostProfileCommunityReportRequestFormatter(), 
						2860 => new global::MessagePack.Formatters.Sekai.PostFriendCommunityReportRequestFormatter(), 
						2859 => new global::MessagePack.Formatters.Sekai.PostCustomProfileCommunityReportRequestFormatter(), 
						2858 => new global::MessagePack.Formatters.Sekai.ApiData.UserHomeCardSettingFormatter(), 
						2857 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserVirtualLiveScheduleStatusUpdateRequestFormatter(), 
						2856 => new MessagePack.Formatters.Sekai.ApiData.UserAdRewardFormatter(), 
						2854 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSystemFixtureActionResponseFormatter(), 
						2853 => new global::MessagePack.Formatters.Sekai.DebugAddFriendAPIRequestFormatter(), 
						2852 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveReceiveSelectRewardResponseFormatter(), 
						2851 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveSoloDeckResponseFormatter(), 
						2850 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveCharacterResponseFormatter(), 
						2849 => new global::MessagePack.Formatters.Sekai.UserGrantedChallengeLiveHighScoreExpRewardFormatter(), 
						2848 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveClearResponseFormatter(), 
						2847 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveHighScoreResultFormatter(), 
						2846 => new global::MessagePack.Formatters.Sekai.UserGrantedChallengeLiveHighScoreRewardFormatter(), 
						2845 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveStageResultFormatter(), 
						2844 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveClearRequestFormatter(), 
						2843 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveStartResponseFormatter(), 
						2842 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveStartRequestFormatter(), 
						2820 => new global::MessagePack.Formatters.Sekai.ApiData.MasterBillingShopTabChildFormatter(), 
						2819 => new MessagePack.Formatters.Sekai.ApiData.MasterAreaSpiritWorldTreeFormatter(), 
						2818 => new global::MessagePack.Formatters.Sekai.UserCharacterCostume3DRequestFormatter(), 
						2817 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCostume2dGroupFormatter(), 
						2815 => new global::MessagePack.Formatters.Sekai.UserStreamVirtualLiveLogRequestFormatter(), 
						2814 => new global::MessagePack.Formatters.Sekai.CustomProfile.UserSetCustomProfileRequestFormatter(), 
						2813 => new global::MessagePack.Formatters.Sekai.CustomProfile.UserSaveCustomProfileRequestFormatter(), 
						2812 => new global::MessagePack.Formatters.Sekai.CustomProfile.UserSaveCustomProfileCardRequestFormatter(), 
						2811 => new global::MessagePack.Formatters.Sekai.CustomProfile.UserCustomProfileCardOrderFormatter(), 
						2810 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHarvestGatherRequestFormatter(), 
						2809 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserEventBreakTimeUpdateRequestFormatter(), 
						2801 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiRoomMigrateResponseFormatter(), 
						2800 => new global::MessagePack.Formatters.Sekai.ApiData.MasterUnitAssetFormatter(), 
						2799 => new global::MessagePack.Formatters.Sekai.StoryFavorite.PostMyStoryFavoriteCommentRequestFormatter(), 
						2798 => new global::MessagePack.Formatters.Sekai.UserCharacterMissionV2ResponseFormatter(), 
						2796 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiOwnerLayoutResponseFormatter(), 
						2795 => new global::MessagePack.Formatters.Sekai.ApiData.UserBillingShopItemExchangeResponseFormatter(), 
						2790 => new MessagePack.Formatters.Sekai.ApiData.MasterSubGameCharacterFormatter(), 
						2789 => new global::MessagePack.Formatters.Sekai.UserSerialCodeRequestFormatter(), 
						2788 => new global::MessagePack.Formatters.Sekai.MusicCacheSettingDataFormatter(), 
						2787 => new global::MessagePack.Formatters.Sekai.ClientErrorResponseFormatter(), 
						2786 => new global::MessagePack.Formatters.Sekai.BirthdayPartyReadInformationCacheDataFormatter(), 
						2783 => new global::MessagePack.Formatters.Sekai.UserLiveResultCharacterRequestFormatter(), 
						2782 => new global::MessagePack.Formatters.Sekai.ApiData.GachaCharacterAllBonusObtainFormatter(), 
						2781 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResourceFormatter(), 
						2780 => new global::MessagePack.Formatters.Sekai.UserStampFavoriteRequestFormatter(), 
						2779 => new MessagePack.Formatters.Sekai.UserStampFavoriteResourceFormatter(), 
						2778 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiBlueprintLendCraftCountRequestFormatter(), 
						2777 => new global::MessagePack.Formatters.Sekai.UserRankMatchRankingResponseFormatter(), 
						2776 => new global::MessagePack.Formatters.Sekai.PutUserProfileHonorRequestFormatter(), 
						2775 => new global::MessagePack.Formatters.Sekai.GetUserProfileResponseFormatter(), 
						2774 => new global::MessagePack.Formatters.Sekai.UserDataFormatter(), 
						2773 => new global::MessagePack.Formatters.Sekai.PutUserProfileRequestFormatter(), 
						2772 => new global::MessagePack.Formatters.Sekai.ApiData.UserPlayerFrameChangeAttachedResponseFormatter(), 
						2768 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGateChangeGateRequestFormatter(), 
						2765 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiObtainMysekaiRankExpRequestFormatter(), 
						2764 => new MessagePack.Formatters.Sekai.ApiData.MasterAdRewardFormatter(), 
						2761 => new global::MessagePack.Formatters.Sekai.ApiData.UserSerialCodeProcessRequestFormatter(), 
						2759 => new global::MessagePack.Formatters.Sekai.SnippetMasterResourceBoxCacheDataFormatter(), 
						2855 => new global::MessagePack.Formatters.Sekai.SnippetMasterCostume3dModelDefaultHairCacheDataFormatter(), 
						2758 => new MessagePack.Formatters.Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLotteryFormatter(), 
						2757 => new global::MessagePack.Formatters.Sekai.DebugAddUnitExpRequestFormatter(), 
						2756 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHarvestRequestFormatter(), 
						2755 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiToolUsedFormatter(), 
						2754 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequestFormatter(), 
						2753 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiPhotoSetToMysekaiInfoRequestFormatter(), 
						2752 => new global::MessagePack.Formatters.Sekai.ExampleRequestFormatter(), 
						2751 => new global::MessagePack.Formatters.Sekai.ExampleResponseFormatter(), 
						2750 => new global::MessagePack.Formatters.Sekai.PostUserFriendRequestFormatter(), 
						2749 => new global::MessagePack.Formatters.Sekai.PutUserFriendFavoriteRequestFormatter(), 
						2746 => new global::MessagePack.Formatters.Sekai.DebugReadAllEventStoriesRequestFormatter(), 
						2745 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiRecoveryStaminaRequestFormatter(), 
						2744 => new global::MessagePack.Formatters.Sekai.UserAvatarMotionFavoriteResponseFormatter(), 
						2743 => new global::MessagePack.Formatters.Sekai.UserAvatarMotionFavoriteRequestFormatter(), 
						2742 => new global::MessagePack.Formatters.Sekai.UserAvatarResponseFormatter(), 
						2741 => new global::MessagePack.Formatters.Sekai.UserAvatarRequestFormatter(), 
						2740 => new global::MessagePack.Formatters.Sekai.UserHomeRefreshResponseFormatter(), 
						2739 => new global::MessagePack.Formatters.Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusRewardFormatter(), 
						2738 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScorePublishedBanInfoFormatter(), 
						2737 => new MessagePack.Formatters.Sekai.UserObtainedMaterialAutoExchangeMusicVocalFormatter(), 
						2736 => new global::MessagePack.Formatters.Sekai.UserReceivedFriendInvitationCampaignMissionRewardFormatter(), 
						2735 => new global::MessagePack.Formatters.Sekai.UserReceivedEventMissionRewardFormatter(), 
						2734 => new global::MessagePack.Formatters.Sekai.UserConvertedGachaCeilItemFormatter(), 
						2733 => new global::MessagePack.Formatters.Sekai.UserHomeRefreshRequestFormatter(), 
						2732 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiRoomRequestFormatter(), 
						2731 => new global::MessagePack.Formatters.Sekai.UserExchangeResponseFormatter(), 
						2729 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserCustomProfileObtainAllRequestFormatter(), 
						2728 => new global::MessagePack.Formatters.Sekai.PostUserConfigRequestFormatter(), 
						2727 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiChatLogRequestFormatter(), 
						2726 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiChatMessageFormatter(), 
						2725 => new global::MessagePack.Formatters.Sekai.ApiData.UserBirthdayPartyGatherRequestFormatter(), 
						2724 => new global::MessagePack.Formatters.Sekai.UserEventRankingBorderResponseFormatter(), 
						2723 => new global::MessagePack.Formatters.Sekai.UserWorldBloomChapterRankingBorderResponseFormatter(), 
						2722 => new global::MessagePack.Formatters.Sekai.UserEventRankingResponseFormatter(), 
						2721 => new global::MessagePack.Formatters.Sekai.UserWorldBloomRankingFormatter(), 
						2720 => new global::MessagePack.Formatters.Sekai.UserColorfulPassReceiveResponseFormatter(), 
						2719 => new global::MessagePack.Formatters.Sekai.UserColorfulPassFormatter(), 
						2718 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponseFormatter(), 
						2717 => new global::MessagePack.Formatters.Sekai.UserShopResponseFormatter(), 
						2712 => new global::MessagePack.Formatters.Sekai.PostUserCardMasterLessonAPIResponseFormatter(), 
						2711 => new global::MessagePack.Formatters.Sekai.PostUserCardMasterLessonAPIRequestFormatter(), 
						2710 => new global::MessagePack.Formatters.Sekai.MasterCharacterRankRewardFormatter(), 
						2709 => new global::MessagePack.Formatters.Sekai.UserUsedVirtualLiveTicketRequestFormatter(), 
						2708 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiBlueprintShopPurchaseResponseFormatter(), 
						2707 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScoreDraftListResponseFormatter(), 
						2706 => new global::MessagePack.Formatters.Sekai.DebugRaiseUserRankRequestFormatter(), 
						2705 => new global::MessagePack.Formatters.Sekai.ApiData.UserHomeCardRequestFormatter(), 
						2704 => new global::MessagePack.Formatters.Sekai.UserVirtualShopResponseFormatter(), 
						2703 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiRoomEntryResponseFormatter(), 
						2702 => new global::MessagePack.Formatters.Sekai.ApiData.UserBirthdayPartyGatherResponseFormatter(), 
						2701 => new global::MessagePack.Formatters.Sekai.UserDeckListFormatter(), 
						2700 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiSiteHarvestFixtureTargetFormatter(), 
						2699 => new global::MessagePack.Formatters.Sekai.ApiData.UserSerialCodeItemProcessResponseFormatter(), 
						2698 => new global::MessagePack.Formatters.Sekai.DebugAddBondExpRequestFormatter(), 
						2696 => new global::MessagePack.Formatters.Sekai.ApiData.UserBirthdayPartyGatherRequestContentFormatter(), 
						2695 => new global::MessagePack.Formatters.Sekai.DebugAddBlockUserAPIRequestFormatter(), 
						2694 => new global::MessagePack.Formatters.Sekai.ApiData.MasterBillingShopTabParentFormatter(), 
						2692 => new global::MessagePack.Formatters.Sekai.PlatformInheritResponseFormatter(), 
						2691 => new global::MessagePack.Formatters.Sekai.UserInheritLimitEventEndResponseFormatter(), 
						2690 => new global::MessagePack.Formatters.Sekai.UserIPassInheritResponseFormatter(), 
						2689 => new global::MessagePack.Formatters.Sekai.UserIPassInheritRequestFormatter(), 
						2688 => new global::MessagePack.Formatters.Sekai.UserInheritResponseFormatter(), 
						2687 => new global::MessagePack.Formatters.Sekai.UserInheritRequestFormatter(), 
						2686 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequestFormatter(), 
						2685 => new global::MessagePack.Formatters.Sekai.CustomProfile.ProfileTemplateLayoutDataFormatter(), 
						2684 => new global::MessagePack.Formatters.Sekai.CustomProfile.ProfileTemplateLayoutData_UnitFormatter(), 
						2683 => new global::MessagePack.Formatters.Sekai.CustomProfile.ScreenFilterDataFormatter(), 
						2682 => new global::MessagePack.Formatters.Sekai.CustomProfile.MiniCharaDataFormatter(), 
						2681 => new global::MessagePack.Formatters.Sekai.CustomProfile.StoryFavoriteDataFormatter(), 
						2680 => new global::MessagePack.Formatters.Sekai.UserFriendInvitationCampaignResponseFormatter(), 
						2679 => new global::MessagePack.Formatters.Sekai.UserFriendInvitationCampaignRegisterResponseFormatter(), 
						2678 => new global::MessagePack.Formatters.Sekai.UserObtainResourceResultFormatter(), 
						2677 => new global::MessagePack.Formatters.Sekai.UserFriendInvitationCampaignRequestFormatter(), 
						2676 => new MessagePack.Formatters.Sekai.ApiData.UserObtainedMaterialAutoExchangeMusicVocalFormatter(), 
						2664 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiMusicPlayEjectRequestFormatter(), 
						2663 => new global::MessagePack.Formatters.Sekai.PostUserOfflineEventApiResponseFormatter(), 
						2662 => new global::MessagePack.Formatters.Sekai.UserOfflineEventEntryFormatter(), 
						2661 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiRoomResponseFormatter(), 
						2650 => new global::MessagePack.Formatters.Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequestFormatter(), 
						2648 => new global::MessagePack.Formatters.Sekai.UserStoryMissionResponseFormatter(), 
						2647 => new global::MessagePack.Formatters.Sekai.ModuleMaintenanceResponseFormatter(), 
						2646 => new global::MessagePack.Formatters.Sekai.ApiData.UserHomeCardResponseFormatter(), 
						2645 => new global::MessagePack.Formatters.Sekai.ApiData.UserSerialCodeItemProcessRequestFormatter(), 
						2643 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveScriptableDataFormatter(), 
						2641 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequestFormatter(), 
						2640 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingEditLayoutRequestFormatter(), 
						2639 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHousingLayoutEditFormatter(), 
						2638 => new global::MessagePack.Formatters.Sekai.DebugRaiseBondRankRequestFormatter(), 
						2637 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequestFormatter(), 
						2636 => new global::MessagePack.Formatters.Sekai.StoryFavorite.PutMyStoryFavoriteCommentRequestFormatter(), 
						2635 => new global::MessagePack.Formatters.Sekai.UserCostume3DShopResponseFormatter(), 
						2634 => new global::MessagePack.Formatters.Sekai.ApiData.UserGachaSelectCharacterRequestFormatter(), 
						2633 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveSetlistCharacterFormatter(), 
						2632 => new global::MessagePack.Formatters.Sekai.AccountDeviceIdDataFormatter(), 
						2631 => new global::MessagePack.Formatters.Sekai.UserStoryRecommendResponseFormatter(), 
						2630 => new global::MessagePack.Formatters.Sekai.UserStoryRecommendResponse_UserStoryRecommendFormatter(), 
						2629 => new global::MessagePack.Formatters.Sekai.ApiData.UserReportMysekaiChatRequestFormatter(), 
						2628 => new global::MessagePack.Formatters.Sekai.ApiData.UserReportChatFormatter(), 
						2627 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveLogRequestFormatter(), 
						2626 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveWaitingRoomLogRequestFormatter(), 
						2625 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveLobbyActionFormatter(), 
						2624 => new global::MessagePack.Formatters.Sekai.UserColorfulPassV2ReceiveResponseFormatter(), 
						2623 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveChannelRequestFormatter(), 
						2622 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveChannelResponseFormatter(), 
						2621 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveChannelResponse_ChannelResponseFormatter(), 
						2620 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveUpdateResponseFormatter(), 
						2619 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveUpdateRequestFormatter(), 
						2618 => new global::MessagePack.Formatters.Sekai.LoadingTimeFormatter(), 
						2617 => new global::MessagePack.Formatters.Sekai.MusicPlayFormatter(), 
						2616 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveActionFormatter(), 
						2615 => new global::MessagePack.Formatters.Sekai.UserPenlightColorUsageFormatter(), 
						2614 => new global::MessagePack.Formatters.Sekai.UserAvatarMotionUsageFormatter(), 
						2613 => new global::MessagePack.Formatters.Sekai.UserStampUsageFormatter(), 
						2611 => new global::MessagePack.Formatters.Sekai.PostUserVirtualLiveScheduleRequestFormatter(), 
						2610 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveRankingResponseFormatter(), 
						2609 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveRankingResultFormatter(), 
						2598 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiObtainFixturesBulkRequestFormatter(), 
						2597 => new global::MessagePack.Formatters.Sekai.UserFixCostumeRequestFormatter(), 
						2595 => new global::MessagePack.Formatters.Sekai.DebugPresetUserStoryFavoriteAPIRequestFormatter(), 
						2594 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequestFormatter(), 
						2593 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCraftRequestFormatter(), 
						2592 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopListResponseFormatter(), 
						2591 => new global::MessagePack.Formatters.Sekai.UserLiveClearResponseFormatter(), 
						2590 => new global::MessagePack.Formatters.Sekai.UserLiveClearRequestFormatter(), 
						2589 => new global::MessagePack.Formatters.Sekai.UserLiveFormatter(), 
						2586 => new global::MessagePack.Formatters.Sekai.UpdatedResourcesFormatter(), 
						2585 => new global::MessagePack.Formatters.Sekai.UserLiveRequestFormatter(), 
						2584 => new global::MessagePack.Formatters.Sekai.PutUserLoginStatusRequestFormatter(), 
						2583 => new global::MessagePack.Formatters.Sekai.ApiData.UserOfflineEventResponseFormatter(), 
						2537 => new global::MessagePack.Formatters.Sekai.ApiData.DiarkisDynamicPropertyFormatter(), 
						2536 => new global::MessagePack.Formatters.Sekai.UserNormalMissionListFormatter(), 
						2535 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponseFormatter(), 
						2534 => new global::MessagePack.Formatters.Sekai.UserDeckResponseFormatter(), 
						2533 => new global::MessagePack.Formatters.Sekai.PutUserDeckRequestFormatter(), 
						2532 => new global::MessagePack.Formatters.Sekai.UserWorldBloomSupportDeckUpdateFormatter(), 
						2531 => new global::MessagePack.Formatters.Sekai.UserDeckUpdateFormatter(), 
						2530 => new global::MessagePack.Formatters.Sekai.ApiData.UserAdRewardPutRequestFormatter(), 
						2529 => new global::MessagePack.Formatters.Sekai.DebugAddUserExpRequestFormatter(), 
						2528 => new global::MessagePack.Formatters.Sekai.ApiData.UserAdRewardPostRequestFormatter(), 
						2527 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseFormatter(), 
						2526 => new global::MessagePack.Formatters.Sekai.StoryFavorite.DeleteShareStoryFavoriteRequestFormatter(), 
						2525 => new global::MessagePack.Formatters.Sekai.StampViewLocalSettingFormatter(), 
						2524 => new global::MessagePack.Formatters.Sekai.StampLocalSettingFormatter(), 
						2523 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingSketchRequestFormatter(), 
						2522 => new global::MessagePack.Formatters.Sekai.ImageCache.ImageCacheMetaInfosFormatter(), 
						2521 => new global::MessagePack.Formatters.Sekai.ImageCache.ImageCacheMetaFormatter(), 
						2520 => new global::MessagePack.Formatters.CP.StorageLogSettingsFormatter(), 
						2519 => new global::MessagePack.Formatters.Sekai.DebugPutFriendInvitationCampaignMissionOperationRequestFormatter(), 
						2518 => new global::MessagePack.Formatters.Sekai.DebugPutFriendInvitationCampaignOperateEntryRequestFormatter(), 
						2517 => new global::MessagePack.Formatters.Sekai.UserHonorMissionsFormatter(), 
						2516 => new global::MessagePack.Formatters.Sekai.GetAnotherProfileResponseFormatter(), 
						2515 => new global::MessagePack.Formatters.Sekai.AnotherTotalPowerFormatter(), 
						2514 => new global::MessagePack.Formatters.Sekai.AnotherUserMultiLiveTopScoreCountFormatter(), 
						2513 => new global::MessagePack.Formatters.Sekai.AnotherUserConfigFormatter(), 
						2512 => new global::MessagePack.Formatters.Sekai.AnotherUserMusicDifficultyClearCountFormatter(), 
						2511 => new global::MessagePack.Formatters.Sekai.AnotherUserChallengeLiveSoloStageFormatter(), 
						2510 => new global::MessagePack.Formatters.Sekai.AnotherUserCharacterFormatter(), 
						2509 => new global::MessagePack.Formatters.Sekai.AnotherUserCardFormatter(), 
						2508 => new global::MessagePack.Formatters.Sekai.AnotherUserFormatter(), 
						2507 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScorePublishRequestFormatter(), 
						2506 => new MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteHarvestUnavailableSpotFormatter(), 
						2505 => new global::MessagePack.Formatters.Sekai.DebugClearMusicsRequestFormatter(), 
						2504 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionMysekaiGateFormatter(), 
						2503 => new global::MessagePack.Formatters.Sekai.CachedMaserDataAllFormatter(), 
						2502 => new global::MessagePack.Formatters.Sekai.SuiteMasterFormatter(), 
						2501 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureDisassembleResourceFormatter(), 
						2500 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiHousingCompetitionFormatter(), 
						2499 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkSoloActionFormatter(), 
						2498 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroupFormatter(), 
						2497 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroupFormatter(), 
						2496 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimitFormatter(), 
						2495 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteFootstepFormatter(), 
						2494 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixtureFormatter(), 
						2493 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacterFormatter(), 
						2492 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiColorfulPassFormatter(), 
						2491 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExpFormatter(), 
						2490 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiNormalMissionFormatter(), 
						2489 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiNormalMissionSheetFormatter(), 
						2488 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiPhotoDecorationFormatter(), 
						2487 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiMaterialPossessionFormatter(), 
						2486 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiConvertFixtureSlotFormatter(), 
						2485 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoiceFormatter(), 
						2484 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZoneFormatter(), 
						2483 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelationFormatter(), 
						2482 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixturePlantFormatter(), 
						2481 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRateFormatter(), 
						2480 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGateLevelFormatter(), 
						2479 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCallFormatter(), 
						2478 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkTermFormatter(), 
						2477 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkPreActionFormatter(), 
						2476 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimelineFormatter(), 
						2475 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroupFormatter(), 
						2474 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroupFormatter(), 
						2473 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalkFormatter(), 
						2472 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionFormatter(), 
						2471 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiTutorialTalkFormatter(), 
						2470 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiShopCostFormatter(), 
						2469 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiShopFormatter(), 
						2468 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetFormatter(), 
						2467 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixturePutSoundFormatter(), 
						2466 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCostFormatter(), 
						2465 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCostFormatter(), 
						2464 => new global::MessagePack.Formatters.Sekai.ApiData.MasterPenlightUnitFormatter(), 
						2463 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiToolTabFormatter(), 
						2462 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureTagFormatter(), 
						2461 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayoutFormatter(), 
						2460 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColorFormatter(), 
						2459 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteBgmFormatter(), 
						2458 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiStaminaRecoveryFormatter(), 
						2457 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiRankReleaseFormatter(), 
						2456 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteFormatter(), 
						2455 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorFormatter(), 
						2454 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevelFormatter(), 
						2453 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventTotalPowerLimitFormatter(), 
						2452 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventCardBonusLimitFormatter(), 
						2451 => new global::MessagePack.Formatters.Sekai.ApiData.MasterBirthdayPartyScenarioFormatter(), 
						2450 => new global::MessagePack.Formatters.Sekai.ApiData.MasterBirthdayPartyMysekaiFixtureFormatter(), 
						2449 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonusFormatter(), 
						2448 => new global::MessagePack.Formatters.Sekai.ApiData.MasterSubGameCharacterPenlightColorFormatter(), 
						2447 => new MessagePack.Formatters.Sekai.MasterVirtualShopItemFirstPurchaseBonusFormatter(), 
						2446 => new global::MessagePack.Formatters.Sekai.MasterBillingShopTabChildrenFormatter(), 
						2445 => new global::MessagePack.Formatters.Sekai.MasterBillingShopTabParentsFormatter(), 
						2444 => new global::MessagePack.Formatters.Sekai.ApiData.MasterSerialCodeItemFormatter(), 
						2443 => new global::MessagePack.Formatters.Sekai.ApiData.MasterSerialCodeCampaignFormatter(), 
						2442 => new global::MessagePack.Formatters.Sekai.ApiData.MasterAreaDecorationFormatter(), 
						2441 => new MessagePack.Formatters.Sekai.MasterAreaSpiritWorldTreeFormatter(), 
						2440 => new MessagePack.Formatters.Sekai.MasterAreaSpiritWorldTreeReactionLotteryFormatter(), 
						2439 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCharacterArchiveVoiceTagFormatter(), 
						2438 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMusicSoundTrackCategoryFormatter(), 
						2437 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomRankingRewardRangeFormatter(), 
						2436 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckBonusFormatter(), 
						2435 => new global::MessagePack.Formatters.Sekai.MasterAnother3dmvCutInFormatter(), 
						2434 => new global::MessagePack.Formatters.Sekai.MasterVirtualItemRelationFormatter(), 
						2433 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomFormatter(), 
						2432 => new global::MessagePack.Formatters.Sekai.MasterPaidVirtualLiveShopItemGroupFormatter(), 
						2431 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveArchiveFormatter(), 
						2430 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveSetlistFormatter(), 
						2429 => new global::MessagePack.Formatters.Sekai.MasterCharacterMissionV2AreaItemFormatter(), 
						2428 => new global::MessagePack.Formatters.Sekai.MasterCharacterMissionV2ParameterGroupFormatter(), 
						2427 => new global::MessagePack.Formatters.Sekai.MasterCharacterMissionV2Formatter(), 
						2426 => new global::MessagePack.Formatters.Sekai.MasterLimitedTitleScreenFormatter(), 
						2425 => new global::MessagePack.Formatters.Sekai.MasterMusicAssetVariantFormatter(), 
						2424 => new global::MessagePack.Formatters.Sekai.MasterVirtualLivePamphletFormatter(), 
						2423 => new global::MessagePack.Formatters.Sekai.MasterRankMatchPlacementFormatter(), 
						2422 => new global::MessagePack.Formatters.Sekai.MasterIngameNoteJudgeTechnicalScoreFormatter(), 
						2421 => new global::MessagePack.Formatters.Sekai.MasterBondLive2dFormatter(), 
						2420 => new global::MessagePack.Formatters.Sekai.MasterBondsHonorFormatter(), 
						2419 => new global::MessagePack.Formatters.Sekai.MasterBondsHonorLevelFormatter(), 
						2413 => new global::MessagePack.Formatters.Sekai.MasterFriendInvitationCampaignFormatter(), 
						2412 => new global::MessagePack.Formatters.Sekai.MasterFriendInvitationCampaignMissionFormatter(), 
						2411 => new global::MessagePack.Formatters.Sekai.MasterFriendInvitationCampaignMissionRewardFormatter(), 
						2410 => new global::MessagePack.Formatters.Sekai.ApiData.MasterHonorWordFormatter(), 
						2409 => new global::MessagePack.Formatters.Sekai.ApiData.MasterHonorBackgroundFormatter(), 
						2408 => new global::MessagePack.Formatters.Sekai.MasterBondsHonorWordFormatter(), 
						2407 => new global::MessagePack.Formatters.Sekai.CustomProfile.MasterCustomProfileCollectionGachaFormatter(), 
						2406 => new global::MessagePack.Formatters.Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetailFormatter(), 
						2405 => new global::MessagePack.Formatters.Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehaviorFormatter(), 
						2404 => new global::MessagePack.Formatters.Sekai.CustomProfile.MasterResourceExcludeCardFormatter(), 
						2403 => new global::MessagePack.Formatters.Sekai.CustomProfile.MasterFontFormatter(), 
						2402 => new global::MessagePack.Formatters.Sekai.CustomProfile.MasterResourceFormatter(), 
						2401 => new global::MessagePack.Formatters.Sekai.CustomProfile.MasterTextColorFormatter(), 
						2400 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveBGMFormatter(), 
						2399 => new global::MessagePack.Formatters.Sekai.MasterGameCharacterUnit3DMotionFormatter(), 
						2398 => new global::MessagePack.Formatters.Sekai.MasterAppealFormatter(), 
						2397 => new global::MessagePack.Formatters.Sekai.MasterPreliminaryTournamentFormatter(), 
						2394 => new global::MessagePack.Formatters.Sekai.MasterEventStoryFormatter(), 
						2391 => new global::MessagePack.Formatters.Sekai.MasterEventItemFormatter(), 
						2384 => new global::MessagePack.Formatters.Sekai.MasterEpisodeMusicVideoCostumeFormatter(), 
						2383 => new global::MessagePack.Formatters.Sekai.MasterLoginBonusLive2DFormatter(), 
						2382 => new global::MessagePack.Formatters.Sekai.MasterBeginnerLoginBonusSummaryFormatter(), 
						2381 => new global::MessagePack.Formatters.Sekai.MasterBeginnerLoginBonusFormatter(), 
						2380 => new global::MessagePack.Formatters.Sekai.MasterColorfulPassFormatter(), 
						2379 => new global::MessagePack.Formatters.Sekai.MasterNGWordFormatter(), 
						2378 => new global::MessagePack.Formatters.Sekai.MasterVirtualShopFormatter(), 
						2377 => new global::MessagePack.Formatters.Sekai.MasterVirtualShopItemFormatter(), 
						2376 => new global::MessagePack.Formatters.Sekai.MasterAvatarCostumeFormatter(), 
						2375 => new global::MessagePack.Formatters.Sekai.MasterAvatarAccessoryFormatter(), 
						2374 => new global::MessagePack.Formatters.Sekai.MasterGameCharacterUnitFormatter(), 
						2373 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCheerMessageDisplayLimitFormatter(), 
						2372 => new global::MessagePack.Formatters.Sekai.MasterPanelMissionCampaignFormatter(), 
						2371 => new global::MessagePack.Formatters.Sekai.MasterPanelMissionSheetGroupFormatter(), 
						2370 => new global::MessagePack.Formatters.Sekai.MasterPanelMissionSheetFormatter(), 
						2369 => new global::MessagePack.Formatters.Sekai.MasterPanelMissionFormatter(), 
						2368 => new global::MessagePack.Formatters.Sekai.MasterPanelMissionRewardFormatter(), 
						2367 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCheerMessageFormatter(), 
						2366 => new global::MessagePack.Formatters.Sekai.MasterChallengeLivePlayDayRewardPeriodFormatter(), 
						2365 => new global::MessagePack.Formatters.Sekai.MasterChallengeLivePlayDayRewardFormatter(), 
						2364 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveCharacterFormatter(), 
						2363 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveHighScoreRewardFormatter(), 
						2362 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveStageExFormatter(), 
						2361 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveStageFormatter(), 
						2360 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveDeckFormatter(), 
						2359 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveFormatter(), 
						2358 => new global::MessagePack.Formatters.Sekai.ChallengeLiveDetailFormatter(), 
						2357 => new global::MessagePack.Formatters.Sekai.MasterGachaCeilExchangeSummaryFormatter(), 
						2356 => new global::MessagePack.Formatters.Sekai.MasterGachaCeilExchangeFormatter(), 
						2355 => new global::MessagePack.Formatters.Sekai.MasterGachaCeilExchangeSubstituteCostFormatter(), 
						2354 => new global::MessagePack.Formatters.Sekai.MasterGachaCeilExchangeCostFormatter(), 
						2353 => new global::MessagePack.Formatters.Sekai.MasterGachaCeilItemFormatter(), 
						2352 => new global::MessagePack.Formatters.Sekai.MasterPenlightColorFormatter(), 
						2351 => new global::MessagePack.Formatters.Sekai.MasterPenlightFormatter(), 
						2350 => new global::MessagePack.Formatters.Sekai.MasterHonorMissionTypeOrderFormatter(), 
						2349 => new global::MessagePack.Formatters.Sekai.MasterHonorMissionFormatter(), 
						2348 => new global::MessagePack.Formatters.Sekai.MasterBeginnerMissionV2Formatter(), 
						2347 => new global::MessagePack.Formatters.Sekai.MasterNormalMissionFormatter(), 
						2345 => new global::MessagePack.Formatters.Sekai.MasterCharacterRankFormatter(), 
						2344 => new global::MessagePack.Formatters.Sekai.CharacterRankAchieveResourceFormatter(), 
						2343 => new global::MessagePack.Formatters.Sekai.MasterBoostItemFormatter(), 
						2342 => new global::MessagePack.Formatters.Sekai.ApiData.MasterHomeExchangeButtonFormatter(), 
						2341 => new global::MessagePack.Formatters.Sekai.MasterMaterialExchangeSummaryFormatter(), 
						2337 => new global::MessagePack.Formatters.Sekai.MasterCardSkillCostFormatter(), 
						2336 => new global::MessagePack.Formatters.Sekai.MasterMasterLessonRewardFormatter(), 
						2335 => new global::MessagePack.Formatters.Sekai.MasterMasterLessonFormatter(), 
						2334 => new global::MessagePack.Formatters.Sekai.MasterLessonCostFormatter(), 
						2333 => new global::MessagePack.Formatters.Sekai.MasterLiveStageFormatter(), 
						2332 => new global::MessagePack.Formatters.Sekai.MasterRuleSlideFormatter(), 
						2331 => new global::MessagePack.Formatters.Sekai.MasterTopicFormatter(), 
						2330 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCustomProfileCollectionResourceUnitFormatter(), 
						2329 => new global::MessagePack.Formatters.Sekai.MasterCostume3DModelFormatter(), 
						2328 => new global::MessagePack.Formatters.Sekai.MasterCostume3DFormatter(), 
						2327 => new global::MessagePack.Formatters.Sekai.MasterGachaCharacterBonusFormatter(), 
						2326 => new global::MessagePack.Formatters.Sekai.ApiData.MasterGachaBonusRewardItemGroupFormatter(), 
						2325 => new global::MessagePack.Formatters.Sekai.MasterGachaExtraFormatter(), 
						2324 => new global::MessagePack.Formatters.Sekai.MasterGachaBonusFormatter(), 
						2323 => new global::MessagePack.Formatters.Sekai.MasterGachaFormatter(), 
						2322 => new global::MessagePack.Formatters.Sekai.MasterGachaCardRarityRateFormatter(), 
						2321 => new global::MessagePack.Formatters.Sekai.MasterGachaDetailFormatter(), 
						2320 => new global::MessagePack.Formatters.Sekai.MasterGachaPickupFormatter(), 
						2319 => new global::MessagePack.Formatters.Sekai.MasterIngameJudgeFrameFormatter(), 
						2318 => new global::MessagePack.Formatters.Sekai.MasterIngameCutinsFormatter(), 
						2317 => new global::MessagePack.Formatters.Sekai.MasterIngameNoteJudgesFormatter(), 
						2316 => new global::MessagePack.Formatters.Sekai.MasterIngameNotesFormatter(), 
						2315 => new global::MessagePack.Formatters.Sekai.MasterMaterialFormatter(), 
						2314 => new global::MessagePack.Formatters.Sekai.MasterAreaItemFormatter(), 
						2313 => new global::MessagePack.Formatters.Sekai.MasterPlayLevelScoreFormatter(), 
						2312 => new global::MessagePack.Formatters.Sekai.MasterSkillFormatter(), 
						2311 => new global::MessagePack.Formatters.Sekai.MasterSkillEffectFormatter(), 
						2310 => new global::MessagePack.Formatters.Sekai.MasterSkillEnhanceFormatter(), 
						2309 => new global::MessagePack.Formatters.Sekai.MasterSkillEnhanceConditionFormatter(), 
						2308 => new global::MessagePack.Formatters.Sekai.MasterSkillEffectDetailFormatter(), 
						2307 => new global::MessagePack.Formatters.Sekai.MasterCharacter2DFormatter(), 
						2306 => new global::MessagePack.Formatters.Sekai.MasterActionSetFormatter(), 
						2305 => new global::MessagePack.Formatters.Sekai.MasterUnitProfileFormatter(), 
						2304 => new global::MessagePack.Formatters.Sekai.MasterGameCharacterFormatter(), 
						2303 => new global::MessagePack.Formatters.Sekai.MasterClientConfigFormatter(), 
						2302 => new global::MessagePack.Formatters.Sekai.UserAppealRequestFormatter(), 
						2301 => new global::MessagePack.Formatters.Sekai.UserAppealFormatter(), 
						2300 => new global::MessagePack.Formatters.Sekai.MasterGiftGachaExchangeFormatter(), 
						2299 => new global::MessagePack.Formatters.Sekai.ApiData.MasterPlayerFrameFormatter(), 
						2298 => new global::MessagePack.Formatters.Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultRequestFormatter(), 
						2297 => new global::MessagePack.Formatters.Sekai.UserPresentAPIRequestFormatter(), 
						2296 => new global::MessagePack.Formatters.Sekai.UserPresentHistoriesResponseFormatter(), 
						2295 => new global::MessagePack.Formatters.Sekai.UserPresentReceiveResponseFormatter(), 
						2294 => new global::MessagePack.Formatters.Sekai.UserPresentHistoryDataFormatter(), 
						2293 => new global::MessagePack.Formatters.Sekai.UserMultiLivePenaltyRequestFormatter(), 
						2292 => new global::MessagePack.Formatters.Sekai.UserMultiIngameCutinsFormatter(), 
						2290 => new global::MessagePack.Formatters.Sekai.UserMultiLiveClearResponseFormatter(), 
						2289 => new global::MessagePack.Formatters.Sekai.ApiData.CustomMusicScoreLiveResultResponseFormatter(), 
						2288 => new global::MessagePack.Formatters.Sekai.ApiData.OfficialMusicScoreLiveResultResponseFormatter(), 
						2287 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScoreLiveResultResponseFormatter(), 
						2286 => new global::MessagePack.Formatters.Sekai.UserMultiLiveClearScoreResponseFormatter(), 
						2285 => new global::MessagePack.Formatters.Sekai.UserMultiLiveClearRequestFormatter(), 
						2284 => new global::MessagePack.Formatters.Sekai.UserMultiLiveClearScoreRequestFormatter(), 
						2283 => new global::MessagePack.Formatters.Sekai.UserMultiLiveResponseFormatter(), 
						2282 => new global::MessagePack.Formatters.Sekai.UserMultiLiveRequestFormatter(), 
						2281 => new global::MessagePack.Formatters.Sekai.MultiLiveResponseFormatter(), 
						2280 => new global::MessagePack.Formatters.Sekai.MultiLiveRequestFormatter(), 
						2279 => new global::MessagePack.Formatters.Sekai.UserPrivateRoomSettingsFormatter(), 
						2274 => new global::MessagePack.Formatters.Sekai.UserBlockListRequestFormatter(), 
						2273 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiFixtureDisassembleResponseFormatter(), 
						2271 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiRecycleMaterialRequestFormatter(), 
						2270 => new global::MessagePack.Formatters.Sekai.UserShopItemResponseFormatter(), 
						2269 => new global::MessagePack.Formatters.Sekai.UserShopItemDataFormatter(), 
						2268 => new global::MessagePack.Formatters.Sekai.MasterMusicTagFormatter(), 
						2267 => new global::MessagePack.Formatters.Sekai.DebugPanelMissionOperationRequestFormatter(), 
						2266 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialAutoExchangeMusicVocalFormatter(), 
						2265 => new global::MessagePack.Formatters.Sekai.MasterEventRarityBonusRateFormatter(), 
						2264 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequestFormatter(), 
						2263 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureIdleTimelineFormatter(), 
						2262 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHarvestSpawnRequestFormatter(), 
						2261 => new global::MessagePack.Formatters.Sekai.UserGachaCeilExchangeResponseFormatter(), 
						2260 => new global::MessagePack.Formatters.Sekai.UserGachaCeilExchangeRequestFormatter(), 
						2259 => new global::MessagePack.Formatters.Sekai.UserGachaCeilItemExchangeRequestFormatter(), 
						2258 => new global::MessagePack.Formatters.Sekai.UserPenlightResponseFormatter(), 
						2257 => new global::MessagePack.Formatters.Sekai.UserPenlightRequestFormatter(), 
						2256 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroupFormatter(), 
						2255 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiMissionPassFormatter(), 
						2254 => new global::MessagePack.Formatters.Sekai.ApiData.UserReportMysekaiHousingCompetitionRequestFormatter(), 
						2253 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiTutorialHarvestResponseFormatter(), 
						2252 => new global::MessagePack.Formatters.Sekai.PostRecommendStoryClickLogAPIRequestFormatter(), 
						2251 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiFixtureDisassembleRequestFormatter(), 
						2250 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteHarvestFixtureFormatter(), 
						2249 => new global::MessagePack.Formatters.Sekai.GetAndroidGpgsSubResponseFormatter(), 
						2248 => new global::MessagePack.Formatters.Sekai.MasterGachaTicketFormatter(), 
						2246 => new global::MessagePack.Formatters.Sekai.MasterEventFormatter(), 
						2245 => new global::MessagePack.Formatters.Sekai.EventRankingRewardRangeFormatter(), 
						2244 => new global::MessagePack.Formatters.Sekai.EventRankingRewardFormatter(), 
						2243 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHourFormatter(), 
						2242 => new global::MessagePack.Formatters.Sekai.DebugReleaseLiveCharacterArchiveVoiceRequestFormatter(), 
						2241 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkMotionFormatter(), 
						2239 => new global::MessagePack.Formatters.Sekai.MasterCustomProfileUserInterfaceIconResourceFormatter(), 
						2238 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSystemFixtureFormatter(), 
						2237 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiRecycleResponseFormatter(), 
						2236 => new global::MessagePack.Formatters.Sekai.LiveSettingDataFormatter(), 
						2235 => new global::MessagePack.Formatters.Sekai.MasterMusicOriginalFormatter(), 
						2234 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequestFormatter(), 
						2233 => new global::MessagePack.Formatters.Sekai.ACLocalCacheDataFormatter(), 
						2230 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiConvertReceiveRequestFormatter(), 
						2229 => new global::MessagePack.Formatters.Sekai.DeleteUserBillingBulkAPIResponseFormatter(), 
						2228 => new global::MessagePack.Formatters.Sekai.UserBillingRefundReceiveResponseFormatter(), 
						2227 => new global::MessagePack.Formatters.Sekai.UserBillableLimitAgeReceiveResponseFormatter(), 
						2226 => new global::MessagePack.Formatters.Sekai.UserAfterBillingReceiveResponseFormatter(), 
						2225 => new global::MessagePack.Formatters.Sekai.UserBillingHistoryFormatter(), 
						2224 => new global::MessagePack.Formatters.Sekai.UserAfterBillingAPIRequestFormatter(), 
						2223 => new global::MessagePack.Formatters.Sekai.UserBillingReceiveResponseFormatter(), 
						2222 => new global::MessagePack.Formatters.Sekai.UserDeferredSyncAPIResponseFormatter(), 
						2221 => new global::MessagePack.Formatters.Sekai.UserDeferredSyncAPIRequestFormatter(), 
						2220 => new global::MessagePack.Formatters.Sekai.UserDeferredBillingAPIResponseFormatter(), 
						2219 => new global::MessagePack.Formatters.Sekai.UserDeferredBillingAPIRequestFormatter(), 
						2218 => new global::MessagePack.Formatters.Sekai.UserBillingAPIRequestFormatter(), 
						2217 => new global::MessagePack.Formatters.Sekai.UserBeforeBillingReceiveResponseFormatter(), 
						2216 => new global::MessagePack.Formatters.Sekai.UserBeforeBillingAPIRequestFormatter(), 
						2215 => new global::MessagePack.Formatters.Sekai.UserInfoBillingReceiveResponseFormatter(), 
						2214 => new global::MessagePack.Formatters.Sekai.UserInfoBillingAPIRequestFormatter(), 
						2212 => new global::MessagePack.Formatters.Sekai.ApiData.MasterLiveClearVoiceFormatter(), 
						2211 => new global::MessagePack.Formatters.Sekai.MasterSpecialSeasonAreaFormatter(), 
						2210 => new global::MessagePack.Formatters.Sekai.MasterSpecialSeasonFormatter(), 
						2209 => new global::MessagePack.Formatters.Sekai.DebugUserLiveMissionRequestFormatter(), 
						2208 => new global::MessagePack.Formatters.Sekai.MasterBiilingProductFormatter(), 
						2207 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteHousingPresetGroupFormatter(), 
						2206 => new global::MessagePack.Formatters.Sekai.ApiData.MasterRateChoiceGachaWishFormatter(), 
						2205 => new global::MessagePack.Formatters.Sekai.UserRankingFormatter(), 
						2204 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiNormalMissionRewardRequestFormatter(), 
						2202 => new global::MessagePack.Formatters.Sekai.DebugUserProgressCharacterMissionRequestFormatter(), 
						2201 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCostume2dFormatter(), 
						2200 => new global::MessagePack.Formatters.Sekai.MasterPaidVirtualLiveFormatter(), 
						2198 => new global::MessagePack.Formatters.Sekai.MasterBillingShopItemGroupFormatter(), 
						2197 => new global::MessagePack.Formatters.Sekai.MasterCustomProfileGachaTabParentFormatter(), 
						2196 => new global::MessagePack.Formatters.Sekai.UserDiarkisAuthResponseFormatter(), 
						2193 => new global::MessagePack.Formatters.Sekai.StoryFavorite.GetStoryFavoriteCommentResponseFormatter(), 
						2192 => new global::MessagePack.Formatters.Sekai.StoryFavorite.UserStoryCommentFormatter(), 
						2191 => new global::MessagePack.Formatters.Sekai.MasterMultiLiveLobbyFormatter(), 
						2190 => new global::MessagePack.Formatters.Sekai.StoryFavorite.PostShareStoryFavoriteRequestFormatter(), 
						2189 => new global::MessagePack.Formatters.Sekai.UserGachaWishRequestFormatter(), 
						2188 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiOperateGamedataRequestFormatter(), 
						2187 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponseFormatter(), 
						2186 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiHousingExhibitionMysekaiGateFormatter(), 
						2185 => new global::MessagePack.Formatters.Sekai.ApiData.MasterPlayerFrameGroupFormatter(), 
						2184 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteBulkHarvestRequestFormatter(), 
						2183 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiStaminaUsedFormatter(), 
						2182 => new global::MessagePack.Formatters.Sekai.ApiData.BulkHarvestFixtureFormatter(), 
						2180 => new global::MessagePack.Formatters.Sekai.UserBoostItemRequestFormatter(), 
						2179 => new global::MessagePack.Formatters.Sekai.UserBoostItemRequest_CostFormatter(), 
						2178 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElementFormatter(), 
						2177 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveTicketFormatter(), 
						2176 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGameCharacterUnitGroupFormatter(), 
						2175 => new global::MessagePack.Formatters.Sekai.MasterStoryMissionFormatter(), 
						2174 => new global::MessagePack.Formatters.Sekai.ApiData.UserRateChoiceGachaWishResponseFormatter(), 
						2171 => new global::MessagePack.Formatters.Sekai.MasterRankMatchPenaltyFormatter(), 
						2170 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGateChangeSkinRequestFormatter(), 
						2129 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScoreDraftFormatter(), 
						2128 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiConvertReceiveResponseFormatter(), 
						2127 => new MessagePack.Formatters.Sekai.MasterAdRewardFormatter(), 
						2126 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiResponseFormatter(), 
						2125 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionBanInfoFormatter(), 
						2124 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGateCharacterVisitResponseFormatter(), 
						2123 => new global::MessagePack.Formatters.Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroupFormatter(), 
						2122 => new MessagePack.Formatters.Sekai.ApiData.MasterCardExtraFormatter(), 
						2121 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteLevelFormatter(), 
						2118 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionGetBackNumberListResponseFormatter(), 
						2117 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponseFormatter(), 
						2116 => new global::MessagePack.Formatters.Sekai.MasterGachaBonusPointFormatter(), 
						2115 => new global::MessagePack.Formatters.Sekai.UserTutorialRequestFormatter(), 
						2114 => new global::MessagePack.Formatters.Sekai.ApiData.UserBirthdayPartyDeliveryResponseFormatter(), 
						2113 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureSubGenreFormatter(), 
						2112 => new global::MessagePack.Formatters.Sekai.MasterPlayerRankRewardFormatter(), 
						2111 => new MessagePack.Formatters.Sekai.ApiData.MasterVirtualShopItemFirstPurchaseBonusFormatter(), 
						2110 => new global::MessagePack.Formatters.Sekai.ApiData.MasterBirthdayPartyMysekaiSiteHarvestFixtureRepeatRefreshFormatter(), 
						2109 => new global::MessagePack.Formatters.Sekai.MasterReleaseConditionFormatter(), 
						2108 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGateCommonSkinFormatter(), 
						2107 => new global::MessagePack.Formatters.Sekai.PrivateRoomNumberPatchRequestFormatter(), 
						2106 => new global::MessagePack.Formatters.Sekai.PrivateRoomNumberRequestFormatter(), 
						2105 => new global::MessagePack.Formatters.Sekai.PrivateRoomNumberPayloadFormatter(), 
						2101 => new global::MessagePack.Formatters.Sekai.UserHonorRequestFormatter(), 
						2100 => new global::MessagePack.Formatters.Sekai.UserMvDeckDataFormatter(), 
						2099 => new global::MessagePack.Formatters.Sekai.UserMvDeckFormatter(), 
						2097 => new global::MessagePack.Formatters.Sekai.MasterBondFormatter(), 
						2096 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiRecycleToolRequestFormatter(), 
						2095 => new global::MessagePack.Formatters.Sekai.PostUserPaidVirtualLiveScheduleRequestFormatter(), 
						2094 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScoreDraftCreateRequestFormatter(), 
						2093 => new global::MessagePack.Formatters.Sekai.MasterFacilityFormatter(), 
						2092 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiReleaseElementFormatter(), 
						2091 => new global::MessagePack.Formatters.Sekai.DebugAddUserBoostRequestFormatter(), 
						2090 => new global::MessagePack.Formatters.Sekai.ImageCache.ImageCacheFormatter(), 
						2089 => new global::MessagePack.Formatters.Sekai.MasterIngamePlayLevelsFormatter(), 
						2088 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteBulkHarvestResponseFormatter(), 
						2087 => new global::MessagePack.Formatters.Sekai.MasterGachaTabParentFormatter(), 
						2086 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteLayoutFormatter(), 
						2084 => new global::MessagePack.Formatters.Sekai.ApiData.CustomMusicScorePublishedSearchResponseFormatter(), 
						2081 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGateRefreshScheduleFormatter(), 
						2080 => new global::MessagePack.Formatters.Sekai.MasterSkillPracticeTicketFormatter(), 
						2079 => new global::MessagePack.Formatters.Sekai.UserMusicVideoRequestFormatter(), 
						2078 => new global::MessagePack.Formatters.Sekai.MasterGachaFreebieGroupFormatter(), 
						2077 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiMusicRecordFormatter(), 
						2074 => new global::MessagePack.Formatters.Sekai.MasterResourceBoxFormatter(), 
						2073 => new global::MessagePack.Formatters.Sekai.ResourceBoxDetailFormatter(), 
						2072 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCustomMusicScoreTagFormatter(), 
						2071 => new global::MessagePack.Formatters.Sekai.MasterBeginnerMissionFormatter(), 
						2069 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiPhotoSaveRequestFormatter(), 
						2068 => new global::MessagePack.Formatters.Sekai.PutUserAdRewardResponseFormatter(), 
						2067 => new global::MessagePack.Formatters.Sekai.PutUserAdRewardAPIRequestFormatter(), 
						2066 => new global::MessagePack.Formatters.Sekai.PostUserAdRewardAPIRequestFormatter(), 
						2065 => new global::MessagePack.Formatters.Sekai.UserAdRewardReceiveResponseFormatter(), 
						2064 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingFormatter(), 
						2063 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiPhenomenaBgmFormatter(), 
						2061 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMusicCategoryFormatter(), 
						2060 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiConvertItemTabFormatter(), 
						2059 => new global::MessagePack.Formatters.Sekai.ApiData.MasterBirthdayPartyFormatter(), 
						2058 => new global::MessagePack.Formatters.Sekai.UserBeginnerMissionListFormatter(), 
						2057 => new global::MessagePack.Formatters.Sekai.MVOnlyDeckCacheDataFormatter(), 
						2056 => new global::MessagePack.Formatters.Sekai.MVOnlyDeckFixCostumeLocalDataFormatter(), 
						2055 => new global::MessagePack.Formatters.Sekai.MVOnlyDeckCostumeLocalDataFormatter(), 
						2054 => new global::MessagePack.Formatters.Sekai.MVOnlyDeckCharacterLocalDataFormatter(), 
						2053 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingConditionFormatter(), 
						2052 => new global::MessagePack.Formatters.Sekai.MasterMusicAllFormatter(), 
						2051 => new global::MessagePack.Formatters.Sekai.MasterMusicVideoCharacterFormatter(), 
						2050 => new global::MessagePack.Formatters.Sekai.MasterMusicAchievementFormatter(), 
						2049 => new global::MessagePack.Formatters.Sekai.MasterMusicVocalFormatter(), 
						2048 => new global::MessagePack.Formatters.Sekai.MasterMusicVocalCharacterFormatter(), 
						2047 => new global::MessagePack.Formatters.Sekai.MasterMusicDifficultyFormatter(), 
						2046 => new global::MessagePack.Formatters.Sekai.MasterMusicArtistFormatter(), 
						2045 => new global::MessagePack.Formatters.Sekai.MasterMusicFormatter(), 
						2044 => new global::MessagePack.Formatters.Sekai.ApiData.MasterSerialCodeCampaignRewardFormatter(), 
						2043 => new global::MessagePack.Formatters.Sekai.ApiData.UserRateChoiceGachaWishRequestFormatter(), 
						2042 => new global::MessagePack.Formatters.Sekai.ApiData.UserRateChoiceGachaWishRequest_RateChoiceGachaDetailFormatter(), 
						2041 => new global::MessagePack.Formatters.Sekai.MasterRankMatchBonusPointConditionFormatter(), 
						2040 => new global::MessagePack.Formatters.Sekai.MasterRankMatchTierBonusPointFormatter(), 
						2039 => new global::MessagePack.Formatters.Sekai.ApiData.UserAdRewardPutResponseFormatter(), 
						2038 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureLabelFormatter(), 
						2032 => new global::MessagePack.Formatters.Sekai.UserLivePointFormatter(), 
						2031 => new global::MessagePack.Formatters.Sekai.LimitedTermScoreRankRewardResultFormatter(), 
						2030 => new global::MessagePack.Formatters.Sekai.UserBondsUpdateExpResultFormatter(), 
						2029 => new global::MessagePack.Formatters.Sekai.DeckCardUpdateExpResultFormatter(), 
						2025 => new global::MessagePack.Formatters.Sekai.MasterPaidVirtualLiveShopItemFormatter(), 
						2024 => new global::MessagePack.Formatters.Sekai.MasterPaidVirtualLiveShopCostFormatter(), 
						2023 => new global::MessagePack.Formatters.Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponseFormatter(), 
						2021 => new global::MessagePack.Formatters.Sekai.MasterSystemLive2DFormatter(), 
						2020 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterialFormatter(), 
						2019 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiConvertFixtureLevelReleaseFormatter(), 
						2018 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGateUnitSkinFormatter(), 
						2017 => new global::MessagePack.Formatters.Sekai.ApiData.MasterBirthdayPartyDeliveryTotalRewardFormatter(), 
						2016 => new global::MessagePack.Formatters.Sekai.DebugAddCharaExpRequestFormatter(), 
						2015 => new global::MessagePack.Formatters.Sekai.UserCategorizedGachaWishRequestFormatter(), 
						2014 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiPhenomenaFormatter(), 
						2013 => new global::MessagePack.Formatters.Sekai.MasterEventMusicFormatter(), 
						2012 => new global::MessagePack.Formatters.Sekai.ApiData.MasterGoogleAchievementFormatter(), 
						2011 => new global::MessagePack.Formatters.Sekai.ApiData.GachaCharacterRepeatedBonusObtainFormatter(), 
						2010 => new global::MessagePack.Formatters.Sekai.MasterCardFormatter(), 
						2009 => new global::MessagePack.Formatters.Sekai.MasterMasterLessonAchieveResourceFormatter(), 
						2008 => new global::MessagePack.Formatters.Sekai.MasterSpecialTrainingCostFormatter(), 
						2007 => new global::MessagePack.Formatters.Sekai.MasterCardParameterFormatter(), 
						2006 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCheerMessageRelationFormatter(), 
						2005 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiRankFormatter(), 
						2004 => new global::MessagePack.Formatters.Sekai.ApiData.MasterBirthdayPartyDeliveryRewardFormatter(), 
						2003 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunicationFormatter(), 
						2002 => new global::MessagePack.Formatters.Sekai.MasterAvatarMotionFormatter(), 
						2001 => new global::MessagePack.Formatters.Sekai.MasterLoginBonusFormatter(), 
						2000 => new global::MessagePack.Formatters.Sekai.ApiData.UserBirthdayPartyDeliveryRequestFormatter(), 
						1999 => new global::MessagePack.Formatters.Sekai.UserMusicListFormatter(), 
						1998 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponseFormatter(), 
						1997 => new global::MessagePack.Formatters.Sekai.ApiData.MasterLimitedTimeMusicFormatter(), 
						1996 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiGateCharacterVisitResponseFormatter(), 
						1995 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRankFormatter(), 
						1994 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusFormatter(), 
						1993 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixturePossessionFormatter(), 
						1992 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiHousingCompetitionBackNumberFormatter(), 
						1991 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkConditionFormatter(), 
						1990 => new global::MessagePack.Formatters.Sekai.MasterBoostPresentCostFormatter(), 
						1989 => new global::MessagePack.Formatters.Sekai.MasterBoostPresentFormatter(), 
						1988 => new global::MessagePack.Formatters.Sekai.MasterLimitedLoginBonusFormatter(), 
						1985 => new global::MessagePack.Formatters.Sekai.MasterIngameCutinCharactersFormatter(), 
						1984 => new global::MessagePack.Formatters.Sekai.APIData.UserRetrySoloLiveRequestFormatter(), 
						1983 => new global::MessagePack.Formatters.Sekai.MasterLiveMissionPathFormatter(), 
						1982 => new global::MessagePack.Formatters.Sekai.MasterCharacter3DFormatter(), 
						1981 => new global::MessagePack.Formatters.Sekai.MasterRankMatchClassFormatter(), 
						1980 => new global::MessagePack.Formatters.Sekai.MasterRankMatchGradeFormatter(), 
						1979 => new global::MessagePack.Formatters.Sekai.MasterRankMatchTierFormatter(), 
						1978 => new global::MessagePack.Formatters.Sekai.MasterEpisodeCharacterFormatter(), 
						1977 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimitFormatter(), 
						1976 => new global::MessagePack.Formatters.Sekai.UserSNCResponseFormatter(), 
						1975 => new global::MessagePack.Formatters.Sekai.UserSNCParamFormatter(), 
						1974 => new global::MessagePack.Formatters.Sekai.UserBillableLimitAgeAPIRequestFormatter(), 
						1973 => new global::MessagePack.Formatters.Sekai.RuleAgreementRequestFormatter(), 
						1972 => new global::MessagePack.Formatters.Sekai.UserAuthFormatter(), 
						1971 => new global::MessagePack.Formatters.Sekai.UserAuthResponseFormatter(), 
						1970 => new global::MessagePack.Formatters.Sekai.UserAuthRequestFormatter(), 
						1969 => new global::MessagePack.Formatters.Sekai.UserParamRequestFormatter(), 
						1968 => new global::MessagePack.Formatters.Sekai.UserDeviceIdResponseFormatter(), 
						1967 => new global::MessagePack.Formatters.Sekai.UserAPIResponseFormatter(), 
						1966 => new global::MessagePack.Formatters.Sekai.UserAPIRequestFormatter(), 
						1965 => new global::MessagePack.Formatters.Sekai.UserNameAPIResponseFormatter(), 
						1964 => new global::MessagePack.Formatters.Sekai.UserNameAPIRequestFormatter(), 
						1963 => new global::MessagePack.Formatters.Sekai.UserNameGameDataFormatter(), 
						1962 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiBlueprintFormatter(), 
						1961 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCutSceneFormatter(), 
						1960 => new global::MessagePack.Formatters.Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultResponseFormatter(), 
						1959 => new global::MessagePack.Formatters.Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonusFormatter(), 
						1958 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionBackNumberFormatter(), 
						1957 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateCollectionDataFormatter(), 
						1956 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateCardMemberDataFormatter(), 
						1955 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateIconShapeDataFormatter(), 
						1954 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateShapeDataFormatter(), 
						1953 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateTextDataFormatter(), 
						1952 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateGeneralDataFormatter(), 
						1951 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateStampDataFormatter(), 
						1950 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateHonorDataFormatter(), 
						1949 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateStoryFavoriteDataFormatter(), 
						1948 => new global::MessagePack.Formatters.Sekai.CustomProfile.GenerateImageDataFormatter(), 
						1947 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelationFormatter(), 
						1946 => new global::MessagePack.Formatters.Sekai.UserBanInfoFormatter(), 
						1945 => new global::MessagePack.Formatters.Sekai.SuiteUserCommonResponseFormatter(), 
						1944 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiRefreshRequestFormatter(), 
						1943 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiRoomMigrateRequestFormatter(), 
						1942 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventSkillScoreUpLimitFormatter(), 
						1941 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiObtainMysekaiMusicRecordRequestFormatter(), 
						1940 => new global::MessagePack.Formatters.Sekai.MasterLevelFormatter(), 
						1939 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGateFormatter(), 
						1938 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserBirthdayPartySetDeliveryTotalPointRequestFormatter(), 
						1937 => new global::MessagePack.Formatters.Sekai.AppInfoResponseFormatter(), 
						1936 => new global::MessagePack.Formatters.Sekai.SystemFullResponseFormatter(), 
						1935 => new global::MessagePack.Formatters.Sekai.SystemAppVersionFormatter(), 
						1934 => new global::MessagePack.Formatters.Sekai.SystemResponseFormatter(), 
						1933 => new MessagePack.Formatters.Sekai.MasterEventMissionSelectableRewardFormatter(), 
						1932 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiSiteHarvestResourceDropFormatter(), 
						1931 => new global::MessagePack.Formatters.Sekai.MasterPracticeTicketFormatter(), 
						1930 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupFormatter(), 
						1929 => new global::MessagePack.Formatters.Sekai.MasterShopFormatter(), 
						1928 => new global::MessagePack.Formatters.Sekai.UserActionSetResponseFormatter(), 
						1927 => new global::MessagePack.Formatters.Sekai.UnitUpdateExpResultFormatter(), 
						1926 => new global::MessagePack.Formatters.Sekai.UserAreaListFormatter(), 
						1925 => new global::MessagePack.Formatters.Sekai.MasterJewelBehaviorFormatter(), 
						1924 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiItemFormatter(), 
						1923 => new global::MessagePack.Formatters.Sekai.MasterAvatarCoordinateFormatter(), 
						1922 => new global::MessagePack.Formatters.Sekai.GetUserInvitationResponseFormatter(), 
						1921 => new global::MessagePack.Formatters.Sekai.PostUserInvitationRequestFormatter(), 
						1920 => new global::MessagePack.Formatters.Sekai.UserInvitationFormatter(), 
						1919 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHarvestHarvestResponseFormatter(), 
						1890 => new global::MessagePack.Formatters.Sekai.ApiData.UserGachaSelectCharacterResponseFormatter(), 
						1889 => new global::MessagePack.Formatters.Sekai.MasterEventExchangeSummaryFormatter(), 
						1886 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserLiveCharacterArchiveVoiceRequestFormatter(), 
						1885 => new global::MessagePack.Formatters.Sekai.ApiData.MasterPlayerFramePartFormatter(), 
						1884 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiBlueprintShopFormatter(), 
						1883 => new global::MessagePack.Formatters.Sekai.ApiData.UserEventRankingRewardConditionResponseFormatter(), 
						1882 => new global::MessagePack.Formatters.Sekai.ApiData.EventRankingRewardConditionFormatter(), 
						1881 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserCustomMusicScorePublishedCreateRequestFormatter(), 
						1880 => new global::MessagePack.Formatters.Sekai.ApplicationLocalSettingsFormatter(), 
						1866 => new global::MessagePack.Formatters.Sekai.MVCacheSettingDataFormatter(), 
						1865 => new global::MessagePack.Formatters.Sekai.MVCacheEntryFormatter(), 
						1864 => new global::MessagePack.Formatters.Sekai.UserFriendRequestCacheDataFormatter(), 
						1862 => new global::MessagePack.Formatters.Sekai.VolumeSettingDataFormatter(), 
						1861 => new global::MessagePack.Formatters.Sekai.MusicSelectLastSettingDataFormatter(), 
						1860 => new global::MessagePack.Formatters.Sekai.CharaTicketItemFilterDialog_SettingDataFormatter(), 
						1859 => new global::MessagePack.Formatters.Sekai.SortFilterSettingDataFormatter(), 
						1858 => new MessagePack.Formatters.Sekai.MasterSubGameCharacterFormatter(), 
						1855 => new global::MessagePack.Formatters.Sekai.ApiData.UserReportMysekaiHousingRequestFormatter(), 
						1854 => new global::MessagePack.Formatters.Sekai.UserReportReasonFormatter(), 
						1853 => new global::MessagePack.Formatters.Sekai.UserSkillPracticeTicketListFormatter(), 
						1852 => new global::MessagePack.Formatters.Sekai.PostStoreAccountInheritAPIResponseFormatter(), 
						1851 => new global::MessagePack.Formatters.Sekai.UserRestrictInfoFormatter(), 
						1850 => new global::MessagePack.Formatters.Sekai.AccountUnLinkAPIResponseFormatter(), 
						1849 => new global::MessagePack.Formatters.Sekai.AccountLinkageAPIResponseFormatter(), 
						1848 => new global::MessagePack.Formatters.Sekai.AccountLinkageAPIRequestFormatter(), 
						1847 => new global::MessagePack.Formatters.Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsResponseFormatter(), 
						1846 => new global::MessagePack.Formatters.Sekai.StoryFavorite.FriendStoryFavoriteCommentFormatter(), 
						1844 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveTransitionItemFormatter(), 
						1843 => new global::MessagePack.Formatters.Sekai.MasterEventStoryUnitFormatter(), 
						1842 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGateSkinFormatter(), 
						1841 => new global::MessagePack.Formatters.Sekai.MasterWordingFormatter(), 
						1840 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveCategoryFormatter(), 
						1839 => new global::MessagePack.Formatters.Sekai.MasterGachaBehaviorFormatter(), 
						1838 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureTabViewFormatter(), 
						1836 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSystemFixtureTypeIconFormatter(), 
						1835 => new global::MessagePack.Formatters.Sekai.MasterTipFormatter(), 
						1834 => new global::MessagePack.Formatters.Sekai.MasterCardCostume3DFormatter(), 
						1833 => new global::MessagePack.Formatters.Sekai.DebugRaiseCharaRankRequestFormatter(), 
						1832 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiConvertStartRequestFormatter(), 
						1831 => new global::MessagePack.Formatters.Sekai.InformationResponseFormatter(), 
						1830 => new global::MessagePack.Formatters.Sekai.ApiData.UserSerialCodeProcessResponseFormatter(), 
						1829 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingEditLayoutResponseFormatter(), 
						1828 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistoryFormatter(), 
						1825 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiMusicPlaySetRequestFormatter(), 
						1824 => new global::MessagePack.Formatters.Sekai.MasterEpisodeBackgroundMusicFormatter(), 
						1823 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventShuffleUnitBonusFormatter(), 
						1821 => new global::MessagePack.Formatters.Sekai.DeckCardOrderLocalSettingsFormatter(), 
						1820 => new global::MessagePack.Formatters.Sekai.DeckCardOrderEntryFormatter(), 
						1819 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiConvertItemFormatter(), 
						1818 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonusFormatter(), 
						1817 => new global::MessagePack.Formatters.Sekai.MusicCollaborationModeCacheDataFormatter(), 
						1816 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveGroupFormatter(), 
						1815 => new global::MessagePack.Formatters.Sekai.DebugRaiseUnitRankRequestFormatter(), 
						1814 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCharacterArchiveVoiceFormatter(), 
						1813 => new global::MessagePack.Formatters.Sekai.MasterUnitStoryEpisodeGroupFormatter(), 
						1812 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunicationFormatter(), 
						1811 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiReleaseConditionIconFormatter(), 
						1807 => new global::MessagePack.Formatters.Sekai.UserStampUseHistoryRequestFormatter(), 
						1806 => new global::MessagePack.Formatters.Sekai.UserStampUseHistoryFormatter(), 
						1805 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGateCharacterLotteryFormatter(), 
						1804 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventHonorBonusFormatter(), 
						1803 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequestFormatter(), 
						1802 => new global::MessagePack.Formatters.Sekai.PostLinkClickLogAPIRequestFormatter(), 
						1801 => new global::MessagePack.Formatters.Sekai.UserBondListFormatter(), 
						1800 => new global::MessagePack.Formatters.Sekai.MasterCostume3DShopItemFormatter(), 
						1799 => new global::MessagePack.Formatters.Sekai.MasterCostume3dShopItemCostFormatter(), 
						1798 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelationFormatter(), 
						1793 => new global::MessagePack.Formatters.Sekai.MasterIngameCombosFormatter(), 
						1792 => new MessagePack.Formatters.Sekai.ApiData.MasterEventMissionSelectableRewardFormatter(), 
						1791 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiShopExchangeResponseFormatter(), 
						1790 => new global::MessagePack.Formatters.Sekai.UserPracticeTicketListFormatter(), 
						1789 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonFormatter(), 
						1788 => new global::MessagePack.Formatters.Sekai.MasterEventCardFormatter(), 
						1787 => new global::MessagePack.Formatters.Sekai.ApiData.UserHomeCardFormatter(), 
						1786 => new global::MessagePack.Formatters.Sekai.MasterHonorGroupFormatter(), 
						1785 => new global::MessagePack.Formatters.Sekai.MasterHonorFormatter(), 
						1784 => new global::MessagePack.Formatters.Sekai.MasterHonorLevelFormatter(), 
						1783 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiMaterialTabFormatter(), 
						1782 => new global::MessagePack.Formatters.Sekai.PostUserRuleAgreementResponseFormatter(), 
						1781 => new global::MessagePack.Formatters.Sekai.RuleAgreementsFormatter(), 
						1780 => new global::MessagePack.Formatters.Sekai.MasterOneTimeBehaviorFormatter(), 
						1779 => new global::MessagePack.Formatters.Sekai.MasterBillingShopItemExchangeCostFormatter(), 
						1778 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiFixturePossessionFormatter(), 
						1777 => new global::MessagePack.Formatters.Sekai.AssetBundleClientMetaInfoFormatter(), 
						1776 => new global::MessagePack.Formatters.Sekai.AssetBundleClientMetaElementFormatter(), 
						1775 => new global::MessagePack.Formatters.Sekai.AssetBundleInfoFormatter(), 
						1774 => new global::MessagePack.Formatters.Sekai.EditorAssetBundleInfoFormatter(), 
						1773 => new global::MessagePack.Formatters.Sekai.AssetBundleElementFormatter(), 
						1772 => new global::MessagePack.Formatters.Sekai.UsageHistoryDataFormatter(), 
						1770 => new global::MessagePack.Formatters.Sekai.MasterAreaPlaylistFormatter(), 
						1769 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixturePutLimitLevelFormatter(), 
						1768 => new global::MessagePack.Formatters.Sekai.PublishedFilteredDataFormatter(), 
						1767 => new global::MessagePack.Formatters.Sekai.ReadHistoryDataFormatter(), 
						1766 => new global::MessagePack.Formatters.Sekai.CharacterRankBadgeSettingFormatter(), 
						1765 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiTutorialUseResourceFormatter(), 
						1764 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiBlueprintTermFormatter(), 
						1763 => new global::MessagePack.Formatters.Sekai.DebugUserDateResponseFormatter(), 
						1762 => new global::MessagePack.Formatters.Sekai.DebugUserDateRequestFormatter(), 
						1761 => new global::MessagePack.Formatters.Sekai.UserMissionReceiveResponseFormatter(), 
						1760 => new global::MessagePack.Formatters.Sekai.UserMissionReceiveRequestFormatter(), 
						1759 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCollaborationModeFormatter(), 
						1758 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiNormalMissionRewardFormatter(), 
						1757 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserCustomMusicScoreDraftCreateRequestFormatter(), 
						1756 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventBreakTimeFormatter(), 
						1755 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiPhotoUploadDummyRequestFormatter(), 
						1754 => new global::MessagePack.Formatters.Sekai.ApiData.UserStreamingLiveLoadingTimeFormatter(), 
						1753 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiTutorialPostResponseFormatter(), 
						1752 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimitFormatter(), 
						1751 => new global::MessagePack.Formatters.Sekai.ApiData.CustomMusicScorePublishedSearchListResponseFormatter(), 
						1750 => new global::MessagePack.Formatters.Sekai.UserPreliminaryTournamentLiveClearResponseFormatter(), 
						1749 => new global::MessagePack.Formatters.Sekai.UserPreliminaryTournamentLiveClearRequestFormatter(), 
						1748 => new global::MessagePack.Formatters.Sekai.UserPreliminaryTournamentLiveStartResponseFormatter(), 
						1747 => new global::MessagePack.Formatters.Sekai.UserPreliminaryTournamentLiveStartRequestFormatter(), 
						1746 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMusicNewlyWrittenInstrumentalFormatter(), 
						1745 => new global::MessagePack.Formatters.Sekai.ApiData.CustomMusicScorePublishedTabListResponseFormatter(), 
						1744 => new global::MessagePack.Formatters.Sekai.PutUserMusicMyListResponseFormatter(), 
						1743 => new global::MessagePack.Formatters.Sekai.PutUserMusicMyListRequestFormatter(), 
						1742 => new global::MessagePack.Formatters.Sekai.PatchUserMusicMyListResponseFormatter(), 
						1741 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteGroupFormatter(), 
						1740 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureFootstepFormatter(), 
						1739 => new global::MessagePack.Formatters.Sekai.UserReportVirtualLiveChatFormatter(), 
						1738 => new global::MessagePack.Formatters.Sekai.UserEventExchangeResponseFormatter(), 
						1737 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixturePlayerTimelineFormatter(), 
						1736 => new global::MessagePack.Formatters.Sekai.MasterUnitStoryFormatter(), 
						1735 => new global::MessagePack.Formatters.Sekai.MasterUnitStoryChapterFormatter(), 
						1734 => new global::MessagePack.Formatters.Sekai.MasterUnitStoryEpisodeFormatter(), 
						1733 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfileFormatter(), 
						1732 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiMaterialFormatter(), 
						1731 => new global::MessagePack.Formatters.Sekai.UserPanelMissionCampaignRequestFormatter(), 
						1730 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureFormatter(), 
						1729 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureTagGroupFormatter(), 
						1728 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureAnotherColorFormatter(), 
						1727 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixture_MasterGridSizeFormatter(), 
						1726 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintFormatter(), 
						1725 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiHousingCompetitionReviewCountResponseFormatter(), 
						1724 => new global::MessagePack.Formatters.Sekai.MasterShopItemFormatter(), 
						1723 => new global::MessagePack.Formatters.Sekai.MasterShopItemCostFormatter(), 
						1722 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCostume3dModelDefaultHairFormatter(), 
						1721 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCustomFixtureFormatter(), 
						1720 => new global::MessagePack.Formatters.Sekai.MasterColorfulPassV2Formatter(), 
						1718 => new global::MessagePack.Formatters.Sekai.MasterMusicCollaborationFormatter(), 
						1717 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiRecycleResourceFormatter(), 
						1716 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveStageFormatter(), 
						1715 => new global::MessagePack.Formatters.Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesResponseFormatter(), 
						1714 => new global::MessagePack.Formatters.Sekai.StoryFavorite.FriendStoryFavoriteStatusFormatter(), 
						1713 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCostume3dModelNotAvailablePatternFormatter(), 
						1712 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteBulkHarvestFormatter(), 
						1709 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntryFormatter(), 
						1708 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequestFormatter(), 
						1707 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequestFormatter(), 
						1706 => new global::MessagePack.Formatters.Sekai.MasterCardExchangeResourceFormatter(), 
						1705 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonusFormatter(), 
						1704 => new global::MessagePack.Formatters.Sekai.ApplicationLocalVersionDataFormatter(), 
						1703 => new global::MessagePack.Formatters.Sekai.MasterCustomProfileCharacterIconResourceFormatter(), 
						1702 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureMainGenreFormatter(), 
						1701 => new global::MessagePack.Formatters.Sekai.UserCardExchangeResponseFormatter(), 
						1700 => new global::MessagePack.Formatters.Sekai.UserCardExchangeRequestFormatter(), 
						1699 => new global::MessagePack.Formatters.Sekai.UserCardDefaultImageRequestFormatter(), 
						1698 => new global::MessagePack.Formatters.Sekai.UserCardSpecialTrainingRequestFormatter(), 
						1697 => new global::MessagePack.Formatters.Sekai.UserCardMasterLessonResponseFormatter(), 
						1696 => new global::MessagePack.Formatters.Sekai.UserCardMasterLessonResponse_UserMasterLessonRewardFormatter(), 
						1695 => new global::MessagePack.Formatters.Sekai.UserCardSkillPracticeMaterialResponseFormatter(), 
						1694 => new global::MessagePack.Formatters.Sekai.UserCardSkillPracticeMaterialRequestFormatter(), 
						1693 => new global::MessagePack.Formatters.Sekai.UserCardSkillPracticeTicketResponseFormatter(), 
						1692 => new global::MessagePack.Formatters.Sekai.UserCardSkillPracticeTicketRequestFormatter(), 
						1691 => new global::MessagePack.Formatters.Sekai.UserCardPracticeTicketResponseFormatter(), 
						1690 => new global::MessagePack.Formatters.Sekai.UpdateExpResultFormatter(), 
						1689 => new global::MessagePack.Formatters.Sekai.UserCardPracticeTicketRequestFormatter(), 
						1688 => new global::MessagePack.Formatters.Sekai.UserCardListFormatter(), 
						1687 => new global::MessagePack.Formatters.Sekai.MasterSpecialStoryFormatter(), 
						1686 => new global::MessagePack.Formatters.Sekai.MasterSpecialStoryEpisodeFormatter(), 
						1685 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimitFormatter(), 
						1684 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiRankObtainedExpFormatter(), 
						1683 => new global::MessagePack.Formatters.Sekai.DebugUpdateLiveMissionStatusRequestFormatter(), 
						1682 => new global::MessagePack.Formatters.Sekai.MasterBoostFormatter(), 
						1681 => new global::MessagePack.Formatters.Sekai.MasterStampFormatter(), 
						1680 => new global::MessagePack.Formatters.Sekai.MasterAreaItemLevelFormatter(), 
						1679 => new global::MessagePack.Formatters.Sekai.DebugPanelMissionSheetOperationRequestFormatter(), 
						1678 => new global::MessagePack.Formatters.Sekai.CustomProfileCollectionGachaExecuteResponseFormatter(), 
						1677 => new global::MessagePack.Formatters.Sekai.CustomProfileCollectionGachaExecuteRequestFormatter(), 
						1676 => new global::MessagePack.Formatters.Sekai.MasterBondRankUpLive2dFormatter(), 
						1675 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiFixtureCharacter2dFormatter(), 
						1674 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecordFormatter(), 
						1673 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCardMysekaiCanvasBonusFormatter(), 
						1672 => new global::MessagePack.Formatters.Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponseFormatter(), 
						1671 => new global::MessagePack.Formatters.Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponseFormatter(), 
						1670 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiRoomKickoutRequestFormatter(), 
						1669 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiVisitSettingRequestFormatter(), 
						1668 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiPhenomenaGroupFormatter(), 
						1667 => new global::MessagePack.Formatters.Sekai.ApiData.UserHonorForMysekaiFormatter(), 
						1662 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCharacterTalkReadResponseFormatter(), 
						1661 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiMusicRecordCategoryFormatter(), 
						1658 => new global::MessagePack.Formatters.Sekai.MasterMusicDanceMembersFormatter(), 
						1657 => new global::MessagePack.Formatters.Sekai.UserGiftGachaWishRequestFormatter(), 
						1655 => new global::MessagePack.Formatters.Sekai.MasterConfigFormatter(), 
						1654 => new global::MessagePack.Formatters.Sekai.MasterLiveMissionFormatter(), 
						1653 => new global::MessagePack.Formatters.Sekai.MasterLiveMissionPeriodFormatter(), 
						1652 => new global::MessagePack.Formatters.Sekai.MasterCustomProfileMaterialResourceFormatter(), 
						1650 => new global::MessagePack.Formatters.Sekai.MasterVirtualBoothShopFormatter(), 
						1649 => new global::MessagePack.Formatters.Sekai.MusicSettingDataListFormatter(), 
						1648 => new global::MessagePack.Formatters.Sekai.MusicSettingDataFormatter(), 
						1647 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCustomProfileGachaShopFormatter(), 
						1646 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCustomProfileGachaShopGameCharacterFormatter(), 
						1621 => new global::MessagePack.Formatters.Sekai.MasterEventMissionFormatter(), 
						1620 => new global::MessagePack.Formatters.Sekai.MasterMissionRewardFormatter(), 
						1619 => new global::MessagePack.Formatters.Sekai.ApiData.UserHomeCardSlotRequestFormatter(), 
						1618 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiGateMaterialGroupFormatter(), 
						1617 => new global::MessagePack.Formatters.Sekai.MasterEventDeckBonusFormatter(), 
						1616 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValueFormatter(), 
						1615 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGateLevelUpRequestFormatter(), 
						1614 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserResourceFormatter(), 
						1613 => new global::MessagePack.Formatters.Sekai.MasterBillingShopItemFormatter(), 
						1612 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCardSupplyFormatter(), 
						1611 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiNormalMissionSelectSheetRequestFormatter(), 
						1610 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonFormatter(), 
						1609 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonTierMusicPlayLevelsFormatter(), 
						1608 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonTierRewardFormatter(), 
						1607 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonTierMusicFormatter(), 
						1606 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonPlayableTimeFormatter(), 
						1605 => new global::MessagePack.Formatters.Sekai.MasterCardRarityFormatter(), 
						1604 => new global::MessagePack.Formatters.Sekai.ApiData.UserPlayerFrameChangeAttachedRequestFormatter(), 
						1603 => new global::MessagePack.Formatters.Sekai.ApiData.UserPlayerFrameAttachFormatter(), 
						1602 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupFormatter(), 
						1601 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSoundFormatter(), 
						1600 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiPhenomenaScheduleFormatter(), 
						1599 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiTutorialCutSceneFormatter(), 
						1598 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiConvertFixtureLevelFormatter(), 
						1597 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiToolFormatter(), 
						1596 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiItemTabFormatter(), 
						1595 => new global::MessagePack.Formatters.Sekai.DebugPanelMissionWholeSheetOperationAPIRequestFormatter(), 
						1593 => new global::MessagePack.Formatters.Sekai.UserBeginnerMissionV2ListFormatter(), 
						1592 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMusicSoundTrackFormatter(), 
						1589 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkTweetFormatter(), 
						1588 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkFormatter(), 
						1587 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTagFormatter(), 
						1586 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupFormatter(), 
						1585 => new global::MessagePack.Formatters.Sekai.PatchStoryEpisodeBookmarkRequestFormatter(), 
						1584 => new global::MessagePack.Formatters.Sekai.PostStoryEpisodeBookmarkResponseFormatter(), 
						1583 => new global::MessagePack.Formatters.Sekai.StoryEpisodeBookmarkResponseFormatter(), 
						1582 => new global::MessagePack.Formatters.Sekai.PostStoryEpisodeBookmarkRequestFormatter(), 
						1581 => new global::MessagePack.Formatters.Sekai.UserStoryEpisodeBookmarkFormatter(), 
						1580 => new global::MessagePack.Formatters.Sekai.MasterBondsRewardFormatter(), 
						1578 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiPhotoEffectFormatter(), 
						1577 => new global::MessagePack.Formatters.Sekai.MasterAvatarSkinColorFormatter(), 
						1576 => new global::MessagePack.Formatters.Sekai.UserPaidVirtualLiveShopItemResponseFormatter(), 
						1575 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiHousingExhibitionFormatter(), 
						1574 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalkFormatter(), 
						1573 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomCostume2dFormatter(), 
						1572 => new global::MessagePack.Formatters.Sekai.MasterOutsideCharacterFormatter(), 
						1563 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiRefreshTimePeriodFormatter(), 
						1562 => new global::MessagePack.Formatters.Sekai.MusicSelectSortFilterSettingDataFormatter(), 
						1561 => new global::MessagePack.Formatters.Sekai.UserStoryCostResponseFormatter(), 
						1560 => new global::MessagePack.Formatters.Sekai.UserStoryResponseFormatter(), 
						1559 => new global::MessagePack.Formatters.Sekai.UserStoryRequestFormatter(), 
						1558 => new global::MessagePack.Formatters.Sekai.MasterGachaInformationFormatter(), 
						1557 => new global::MessagePack.Formatters.Sekai.MasterAreaFormatter(), 
						1556 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiConvertShortenRequestFormatter(), 
						1555 => new global::MessagePack.Formatters.Sekai.UserBoostGrantRequestFormatter(), 
						1554 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiSiteHousingPresetFormatter(), 
						1552 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveFormatter(), 
						1551 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveInformationFormatter(), 
						1550 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveBackgroundMusicFormatter(), 
						1549 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveAppealFormatter(), 
						1548 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveVirtualItemOverrideCostFormatter(), 
						1547 => new global::MessagePack.Formatters.Sekai.MasterVirtualItemFormatter(), 
						1546 => new global::MessagePack.Formatters.Sekai.VirtualLiveWaitingRoomFormatter(), 
						1545 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveTotalCheerPointSurplusRewardFormatter(), 
						1544 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveTotalCheerPointRewardFormatter(), 
						1543 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCheerPointRewardFormatter(), 
						1542 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveRewardFormatter(), 
						1541 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCharacterFormatter(), 
						1540 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveBeginnerScheduleFormatter(), 
						1539 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveScheduleFormatter(), 
						1538 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveSetlistFormatter(), 
						1537 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCollectionShopTabFormatter(), 
						1536 => new global::MessagePack.Formatters.Sekai.MasterMaterialAutoExchangeMusicVocalsFormatter(), 
						1534 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCardSupplyGroupFormatter(), 
						1533 => new global::MessagePack.Formatters.Sekai.MasterCharacterMissionV2ExFormatter(), 
						1532 => new MessagePack.Formatters.Sekai.MasterCardExtraFormatter(), 
						1531 => new global::MessagePack.Formatters.Sekai.MasterCharacterProfileFormatter(), 
						1530 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserBirthdayPartySetMysekaiMaterialCountRequestFormatter(), 
						1529 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiTutorialResponseFormatter(), 
						1528 => new global::MessagePack.Formatters.Sekai.SuiteUserFormatter(), 
						1527 => new global::MessagePack.Formatters.Sekai.ApiData.UserRateChoiceGachaWishFormatter(), 
						1526 => new global::MessagePack.Formatters.Sekai.ApiData.CustomMusicScoreBookmarkListResponseFormatter(), 
						1525 => new global::MessagePack.Formatters.Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponseFormatter(), 
						1524 => new global::MessagePack.Formatters.Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponseFormatter(), 
						1523 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponseFormatter(), 
						1522 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScorePublishedResponseFormatter(), 
						1521 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScoreInfoFormatter(), 
						1520 => new global::MessagePack.Formatters.Sekai.ApiData.UserVirtualLiveTransitionItemFormatter(), 
						1519 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSystemFixtureActionFormatter(), 
						1518 => new global::MessagePack.Formatters.Sekai.ApiData.UserBirthdayPartyFormatter(), 
						1517 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHousingCompetitionFormatter(), 
						1516 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCharacterTalkFormatter(), 
						1515 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonusFormatter(), 
						1514 => new global::MessagePack.Formatters.Sekai.UserPlatformsFormatter(), 
						1513 => new global::MessagePack.Formatters.Sekai.UserStoryMissionFormatter(), 
						1512 => new global::MessagePack.Formatters.Sekai.ApiData.UserLiveCharacterArchiveVoiceFormatter(), 
						1511 => new global::MessagePack.Formatters.Sekai.ApiData.UserWorldBloomFormatter(), 
						1510 => new global::MessagePack.Formatters.Sekai.ApiData.UserWorldBloomSupportDeckFormatter(), 
						1509 => new global::MessagePack.Formatters.Sekai.UserBeginnerMissionBehaviorFormatter(), 
						1508 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiBlueprintLendCraftCountFormatter(), 
						1507 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiShopFormatter(), 
						1506 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiBlueprintShopItemFormatter(), 
						1505 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiReleaseElementFormatter(), 
						1504 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiVisitSettingFormatter(), 
						1503 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiNormalMissionFormatter(), 
						1502 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiNormalMissionSheetFormatter(), 
						1501 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHousingPresetSlotFormatter(), 
						1500 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiPhotoFormatter(), 
						1499 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiPhotoDecorationFormatter(), 
						1498 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiPhenomenaFormatter(), 
						1497 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiConvertItemHistoryFormatter(), 
						1496 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiConvertSlotFormatter(), 
						1495 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiConvertObtainResourceFormatter(), 
						1494 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiMusicPlayFixtureSettingFormatter(), 
						1493 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiMusicRecordFormatter(), 
						1492 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGateCommonInfoFormatter(), 
						1491 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGateCharacterFormatter(), 
						1490 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGateSkinFormatter(), 
						1489 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGateFormatter(), 
						1488 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHousingLayoutFormatter(), 
						1487 => new global::MessagePack.Formatters.Sekai.ApiData.MysekaiFixtureSurfaceAppearanceDataFormatter(), 
						1486 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHousingLayoutDataFormatter(), 
						1485 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGrowingPlantLayoutFormatter(), 
						1484 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayoutFormatter(), 
						1483 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayoutFormatter(), 
						1482 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCustomFixtureHonorLayoutFormatter(), 
						1481 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCustomFixturePenlightLayoutFormatter(), 
						1480 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayoutFormatter(), 
						1479 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCanvasLayoutFormatter(), 
						1478 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCustomFixturePhotoLayoutFormatter(), 
						1477 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiFixtureLayoutFormatter(), 
						1476 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiFixturePositionFormatter(), 
						1475 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiStaminaFormatter(), 
						1474 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiGamedataFormatter(), 
						1473 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiHarvestMapFormatter(), 
						1472 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHarvestFixtureFormatter(), 
						1471 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiCanvasFormatter(), 
						1470 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiColorfulPassFormatter(), 
						1469 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiFixtureFormatter(), 
						1468 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiToolFormatter(), 
						1467 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiItemFormatter(), 
						1466 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiBlueprintFormatter(), 
						1465 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiMaterialFormatter(), 
						1464 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiMaterialPossessionFormatter(), 
						1463 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiTreasureBoxFormatter(), 
						1462 => new global::MessagePack.Formatters.Sekai.ApiData.UserSerialCodeItemFormatter(), 
						1461 => new global::MessagePack.Formatters.Sekai.UserEventArchiveCompleteReadRewardFormatter(), 
						1460 => new global::MessagePack.Formatters.Sekai.UserBookmarkedStoryFormatter(), 
						1459 => new global::MessagePack.Formatters.Sekai.StoryFavorite.UserStoryFavoriteFormatter(), 
						1458 => new global::MessagePack.Formatters.Sekai.UserPaidVirtualLiveStatusFormatter(), 
						1457 => new global::MessagePack.Formatters.Sekai.UserPaidVirtualLiveShopItemFormatter(), 
						1456 => new global::MessagePack.Formatters.Sekai.UserPaidVirtualLiveFormatter(), 
						1455 => new global::MessagePack.Formatters.Sekai.UserColorfulPassV2Formatter(), 
						1454 => new global::MessagePack.Formatters.Sekai.UserOfflineEventFormatter(), 
						1453 => new global::MessagePack.Formatters.Sekai.UserGachaFreeResourceFormatter(), 
						1452 => new global::MessagePack.Formatters.Sekai.UserMusicMyListFormatter(), 
						1451 => new MessagePack.Formatters.Sekai.UserAdRewardFormatter(), 
						1450 => new global::MessagePack.Formatters.Sekai.UserBlockDataFormatter(), 
						1449 => new global::MessagePack.Formatters.Sekai.ApiData.UserGachaSelectCharacterFormatter(), 
						1448 => new global::MessagePack.Formatters.Sekai.UserCategorizedGachaWishFormatter(), 
						1447 => new global::MessagePack.Formatters.Sekai.UserGiftGachaWishFormatter(), 
						1445 => new global::MessagePack.Formatters.Sekai.UserRankMatchSeasonFormatter(), 
						1444 => new global::MessagePack.Formatters.Sekai.UserPreliminaryTournamentLiveResultFormatter(), 
						1443 => new global::MessagePack.Formatters.Sekai.ApiData.UserHonorWordFormatter(), 
						1442 => new global::MessagePack.Formatters.Sekai.ApiData.UserHonorBackgroundFormatter(), 
						1441 => new global::MessagePack.Formatters.Sekai.UserBondsHonorWordFormatter(), 
						1440 => new global::MessagePack.Formatters.Sekai.UserBondsHonorFormatter(), 
						1438 => new global::MessagePack.Formatters.Sekai.UserFriendInvitationCampaignFormatter(), 
						1437 => new global::MessagePack.Formatters.Sekai.UserFriendInvitationMissionFormatter(), 
						1436 => new global::MessagePack.Formatters.Sekai.UserCustomProfileGachaFormatter(), 
						1435 => new global::MessagePack.Formatters.Sekai.UserUnprocessedOrderFormatter(), 
						1434 => new global::MessagePack.Formatters.Sekai.UserVirtualLivePamphletFormatter(), 
						1433 => new global::MessagePack.Formatters.Sekai.UserUsedStreamingLiveTicketsFormatter(), 
						1432 => new global::MessagePack.Formatters.Sekai.UserStreamingLiveTicketFormatter(), 
						1431 => new global::MessagePack.Formatters.Sekai.CustomProfile.UserCustomProfileResourceUsagesFormatter(), 
						1430 => new global::MessagePack.Formatters.Sekai.CustomProfile.UserCustomProfileResourceFormatter(), 
						1429 => new global::MessagePack.Formatters.Sekai.CustomProfile.UserCustomProfileCardFormatter(), 
						1428 => new global::MessagePack.Formatters.Sekai.CustomProfile.ProfileCardDataFormatter(), 
						1427 => new global::MessagePack.Formatters.Sekai.CustomProfile.IconShapeDataFormatter(), 
						1426 => new global::MessagePack.Formatters.Sekai.CustomProfile.ShapeDataFormatter(), 
						1425 => new global::MessagePack.Formatters.Sekai.CustomProfile.CollectionDataFormatter(), 
						1424 => new global::MessagePack.Formatters.Sekai.CustomProfile.TextDataFormatter(), 
						1423 => new global::MessagePack.Formatters.Sekai.CustomProfile.BondsHonorDataFormatter(), 
						1422 => new global::MessagePack.Formatters.Sekai.CustomProfile.HonorDataFormatter(), 
						1421 => new global::MessagePack.Formatters.Sekai.CustomProfile.CardDataFormatter(), 
						1420 => new global::MessagePack.Formatters.Sekai.CustomProfile.ImageDataFormatter(), 
						1419 => new global::MessagePack.Formatters.Sekai.CustomProfile.GeneralDataFormatter(), 
						1418 => new global::MessagePack.Formatters.Sekai.CustomProfile.ObjectDataFormatter(), 
						1417 => new global::MessagePack.Formatters.Sekai.CustomProfile.Float4Formatter(), 
						1416 => new global::MessagePack.Formatters.Sekai.CustomProfile.Float3Formatter(), 
						1415 => new global::MessagePack.Formatters.Sekai.CustomProfile.UserCustomProfileFormatter(), 
						1414 => new global::MessagePack.Formatters.Sekai.ViewableAppealFormatter(), 
						1413 => new global::MessagePack.Formatters.Sekai.UserMusicAchievementFormatter(), 
						1412 => new global::MessagePack.Formatters.Sekai.UserBoostReceivedFormatter(), 
						1411 => new global::MessagePack.Formatters.Sekai.UserBoostReceivablesFormatter(), 
						1410 => new global::MessagePack.Formatters.Sekai.UserBoostGrantedFormatter(), 
						1409 => new global::MessagePack.Formatters.Sekai.UserGachaWishFormatter(), 
						1405 => new global::MessagePack.Formatters.Sekai.UserFriendFormatter(), 
						1404 => new global::MessagePack.Formatters.Sekai.UserLoginStatusFormatter(), 
						1403 => new global::MessagePack.Formatters.Sekai.UserFriendProfileFormatter(), 
						1402 => new global::MessagePack.Formatters.Sekai.ApiData.UserPlayerFrameFormatter(), 
						1401 => new global::MessagePack.Formatters.Sekai.ApiData.PlayerFramePartsLayoutItemFormatter(), 
						1400 => new global::MessagePack.Formatters.Sekai.UserArchiveEventEpisodeStatusFormatter(), 
						1399 => new global::MessagePack.Formatters.Sekai.UserAutoLiveFormatter(), 
						1398 => new global::MessagePack.Formatters.Sekai.UserBillingRefundFormatter(), 
						1396 => new global::MessagePack.Formatters.Sekai.UserMultiLivePenaltyFormatter(), 
						1395 => new global::MessagePack.Formatters.Sekai.UserEventBreakTimeFormatter(), 
						1394 => new global::MessagePack.Formatters.Sekai.UserEventExchangeFormatter(), 
						1393 => new global::MessagePack.Formatters.Sekai.UserEventEpisodeStatusFormatter(), 
						1392 => new global::MessagePack.Formatters.Sekai.UserEventItemFormatter(), 
						1391 => new global::MessagePack.Formatters.Sekai.UserEventFormatter(), 
						1390 => new global::MessagePack.Formatters.Sekai.UserInheritFormatter(), 
						1389 => new global::MessagePack.Formatters.Sekai.UserPlatformInheritFormatter(), 
						1388 => new global::MessagePack.Formatters.Sekai.UserReleaseConditionFormatter(), 
						1387 => new global::MessagePack.Formatters.Sekai.UserGachaTicketFormatter(), 
						1386 => new global::MessagePack.Formatters.Sekai.UserLoginBonusFormatter(), 
						1385 => new global::MessagePack.Formatters.Sekai.UserPenlightFormatter(), 
						1384 => new global::MessagePack.Formatters.Sekai.UserAvatarMotionFavoriteFormatter(), 
						1383 => new global::MessagePack.Formatters.Sekai.UserAvatarMotionFormatter(), 
						1382 => new global::MessagePack.Formatters.Sekai.UserAvatarCoordinateFormatter(), 
						1381 => new global::MessagePack.Formatters.Sekai.UserAvatarSkinColorFormatter(), 
						1380 => new global::MessagePack.Formatters.Sekai.UserAvatarCostumeFormatter(), 
						1379 => new global::MessagePack.Formatters.Sekai.UserAvatarAccessoryFormatter(), 
						1378 => new global::MessagePack.Formatters.Sekai.UserAvatarFormatter(), 
						1377 => new global::MessagePack.Formatters.Sekai.UserPanelMissionFormatter(), 
						1376 => new global::MessagePack.Formatters.Sekai.UserPanelMissionAchievedElementFormatter(), 
						1375 => new global::MessagePack.Formatters.Sekai.UserPanelMissionCampaignFormatter(), 
						1374 => new global::MessagePack.Formatters.Sekai.UserPanelMissionSheetFormatter(), 
						1373 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveRewardFormatter(), 
						1372 => new global::MessagePack.Formatters.Sekai.UserArchiveVirtualLiveStatusFormatter(), 
						1371 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveBeginnerScheduleStatusFormatter(), 
						1370 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveScheduleStatusFormatter(), 
						1369 => new global::MessagePack.Formatters.Sekai.UserVirtualShopFormatter(), 
						1368 => new global::MessagePack.Formatters.Sekai.UserVirtualShopItemFormatter(), 
						1367 => new global::MessagePack.Formatters.Sekai.UserNewsFormatter(), 
						1366 => new global::MessagePack.Formatters.Sekai.UserOneTimeBehaviorFormatter(), 
						1365 => new global::MessagePack.Formatters.Sekai.UserCharacterLiveUsageCountFormatter(), 
						1364 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveHighScoreRewardFormatter(), 
						1363 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveSoloStageFormatter(), 
						1362 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveSoloResultFormatter(), 
						1361 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveSoloDeckFormatter(), 
						1360 => new global::MessagePack.Formatters.Sekai.UserChallengeLivePlayDayFormatter(), 
						1359 => new global::MessagePack.Formatters.Sekai.UserChallengeLivePlayStatusFormatter(), 
						1358 => new global::MessagePack.Formatters.Sekai.UserProfileFormatter(), 
						1357 => new global::MessagePack.Formatters.Sekai.UserProfileHonorFormatter(), 
						1356 => new global::MessagePack.Formatters.Sekai.UserHonorMissionFormatter(), 
						1355 => new global::MessagePack.Formatters.Sekai.UserHonorFormatter(), 
						1354 => new global::MessagePack.Formatters.Sekai.UserFixCostumeFormatter(), 
						1353 => new global::MessagePack.Formatters.Sekai.UserEventMissionFormatter(), 
						1352 => new global::MessagePack.Formatters.Sekai.UserLiveMissionFormatter(), 
						1351 => new global::MessagePack.Formatters.Sekai.UserBeginnerMissionV2Formatter(), 
						1350 => new global::MessagePack.Formatters.Sekai.UserBeginnerMissionFormatter(), 
						1349 => new global::MessagePack.Formatters.Sekai.UserNormalMissionFormatter(), 
						1348 => new global::MessagePack.Formatters.Sekai.UserMissionStatusFormatter(), 
						1347 => new global::MessagePack.Formatters.Sekai.UserCharacterMissionV2Formatter(), 
						1346 => new global::MessagePack.Formatters.Sekai.UserCharacterMissionV2StatusFormatter(), 
						1345 => new global::MessagePack.Formatters.Sekai.UserCharacterFormatter(), 
						1344 => new global::MessagePack.Formatters.Sekai.UserStampFavoriteTabsFormatter(), 
						1343 => new global::MessagePack.Formatters.Sekai.UserStampFormatter(), 
						1342 => new global::MessagePack.Formatters.Sekai.UserBoostItemFormatter(), 
						1341 => new global::MessagePack.Formatters.Sekai.UserGachaCeilExchangeSubstituteCostFormatter(), 
						1340 => new global::MessagePack.Formatters.Sekai.UserGachaCeilItemFormatter(), 
						1339 => new global::MessagePack.Formatters.Sekai.UserGachaCeilExchangeFormatter(), 
						1338 => new global::MessagePack.Formatters.Sekai.UserMaterialExchangeFormatter(), 
						1337 => new global::MessagePack.Formatters.Sekai.UserHomeBannerFormatter(), 
						1336 => new global::MessagePack.Formatters.Sekai.UserTopicFormatter(), 
						1335 => new global::MessagePack.Formatters.Sekai.UserCharacterCostume3DFormatter(), 
						1334 => new global::MessagePack.Formatters.Sekai.UserCostume3DShopItemFormatter(), 
						1333 => new global::MessagePack.Formatters.Sekai.UserCostume3DStatusFormatter(), 
						1332 => new global::MessagePack.Formatters.Sekai.UserPresentDataFormatter(), 
						1331 => new global::MessagePack.Formatters.Sekai.UserUnitFormatter(), 
						1330 => new global::MessagePack.Formatters.Sekai.UserEpisodeStatusFormatter(), 
						1329 => new global::MessagePack.Formatters.Sekai.UserGachaBonusPointFormatter(), 
						1328 => new global::MessagePack.Formatters.Sekai.UserGachaFormatter(), 
						1327 => new global::MessagePack.Formatters.Sekai.ApiData.UserVirtualLiveTotalCheerPointRewardFormatter(), 
						1326 => new global::MessagePack.Formatters.Sekai.ApiData.UserVirtualItemFormatter(), 
						1325 => new global::MessagePack.Formatters.Sekai.UserMaterialFormatter(), 
						1324 => new global::MessagePack.Formatters.Sekai.UserSkillPracticeTicketFormatter(), 
						1323 => new global::MessagePack.Formatters.Sekai.UserPracticeTicketFormatter(), 
						1322 => new global::MessagePack.Formatters.Sekai.UserShopFormatter(), 
						1321 => new global::MessagePack.Formatters.Sekai.UserShopItemFormatter(), 
						1320 => new global::MessagePack.Formatters.Sekai.UserMusicResultFormatter(), 
						1319 => new global::MessagePack.Formatters.Sekai.UserMusicVocalFormatter(), 
						1318 => new global::MessagePack.Formatters.Sekai.UserMusicFormatter(), 
						1317 => new global::MessagePack.Formatters.Sekai.UserDeckFormatter(), 
						1316 => new global::MessagePack.Formatters.Sekai.UserBondsFormatter(), 
						1315 => new global::MessagePack.Formatters.Sekai.UserCardFormatter(), 
						1314 => new global::MessagePack.Formatters.Sekai.UserCardEpisodeFormatter(), 
						1313 => new global::MessagePack.Formatters.Sekai.UserAreaFormatter(), 
						1312 => new global::MessagePack.Formatters.Sekai.UserAreaStatusFormatter(), 
						1311 => new global::MessagePack.Formatters.Sekai.UserAreaPlaylistStatusFormatter(), 
						1310 => new global::MessagePack.Formatters.Sekai.UserAreaItemFormatter(), 
						1309 => new global::MessagePack.Formatters.Sekai.UserActionSetFormatter(), 
						1308 => new global::MessagePack.Formatters.Sekai.UserConfigFormatter(), 
						1307 => new global::MessagePack.Formatters.Sekai.UserTutorialFormatter(), 
						1305 => new global::MessagePack.Formatters.Sekai.ChargedCurrencyFormatter(), 
						1304 => new global::MessagePack.Formatters.Sekai.UserGamedata_PaidUnitPriceFormatter(), 
						1303 => new global::MessagePack.Formatters.Sekai.UserGamedataFormatter(), 
						1302 => new global::MessagePack.Formatters.Sekai.UserRegistrationFormatter(), 
						1299 => new global::MessagePack.Formatters.Sekai.ApiData.UserCustomMusicScoreMiniDisplayFormatter(), 
						1298 => new MessagePack.Formatters.Sekai.ApiData.UserStampFavoriteResourceFormatter(), 
						1297 => new global::MessagePack.Formatters.Sekai.UserStampFavoriteFormatter(), 
						1296 => new global::MessagePack.Formatters.Sekai.ApiData.UserStampFavoriteTabFormatter(), 
						1295 => new global::MessagePack.Formatters.Sekai.ApiData.DebugUserMysekaiUpdateTutorialSectionRequestFormatter(), 
						1294 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialExchangeFormatter(), 
						1293 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialExchangeRelationParentFormatter(), 
						1292 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialExchangeRelationChildFormatter(), 
						1291 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialExchangeCostFormatter(), 
						1290 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiStaminaFormatter(), 
						1288 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventBreakTimeMysekaiStaminaFormatter(), 
						1287 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiCharacterTalkActionPointFormatter(), 
						1286 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonusFormatter(), 
						1285 => new global::MessagePack.Formatters.Sekai.MasterCardEpisodeFormatter(), 
						1284 => new global::MessagePack.Formatters.Sekai.UserResourceFormatter(), 
						1283 => new global::MessagePack.Formatters.Sekai.UserFriendInvitationCampaignMissionRewardCountsFormatter(), 
						1282 => new global::MessagePack.Formatters.Sekai.ApiData.UserMysekaiSiteHarvestResourceDropFormatter(), 
						1281 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUniqueFormatter(), 
						1278 => new global::MessagePack.Formatters.Sekai.MusicCacheNumTypeFormatter(), 
						1275 => new global::MessagePack.Formatters.Sekai.MusicSelectionTypeFormatter(), 
						1274 => new global::MessagePack.Formatters.Sekai.ScoreCalculateTypeFormatter(), 
						1269 => new global::MessagePack.Formatters.Sekai.StampSortModeFormatter(), 
						1268 => new global::MessagePack.Formatters.Sekai.StampViewPageFormatter(), 
						1267 => new global::MessagePack.Formatters.Sekai.CustomProfile.ResourceTypeFormatter(), 
						1266 => new global::MessagePack.Formatters.Sekai.StoryTypeFormatter(), 
						1264 => new global::MessagePack.Formatters.Sekai.CardRarityTypeFormatter(), 
						1263 => new global::MessagePack.Formatters.Sekai.MVQualityTypeFormatter(), 
						1262 => new global::MessagePack.Formatters.Sekai.LiveModeTypeFormatter(), 
						1258 => new global::MessagePack.Formatters.Sekai.CardSupplyTypeFormatter(), 
						1256 => new global::MessagePack.Formatters.Sekai.CustomProfile.CardMemberTypeFormatter(), 
						1254 => new global::MessagePack.Formatters.Sekai.VLQualityFormatter(), 
						1253 => new global::MessagePack.Formatters.Sekai.VLVisibleAvatarFormatter(), 
						1246 => new global::MessagePack.Formatters.Sekai.PossessionStateFormatter(), 
						1241 => new global::MessagePack.Formatters.Sekai.MusicVideoSortKeyFormatter(), 
						1239 => new global::MessagePack.Formatters.Sekai.MusicListViewModeFormatter(), 
						1238 => new global::MessagePack.Formatters.Sekai.CategoryTabTypeFormatter(), 
						1237 => new global::MessagePack.Formatters.Sekai.FilterTypeFormatter(), 
						1236 => new global::MessagePack.Formatters.Sekai.FilterAlreadyHaveFormatter(), 
						1235 => new global::MessagePack.Formatters.Sekai.SortKeyFormatter(), 
						1234 => new global::MessagePack.Formatters.Sekai.FilterCostumeTypeFormatter(), 
						1233 => new global::MessagePack.Formatters.Sekai.SkillFilterTypeFormatter(), 
						1232 => new global::MessagePack.Formatters.Sekai.CardRarityFilterTypeFormatter(), 
						1231 => new global::MessagePack.Formatters.Sekai.FilterAnotherCutInFormatter(), 
						1230 => new global::MessagePack.Formatters.Sekai.FilterEpisodeFormatter(), 
						1229 => new global::MessagePack.Formatters.Sekai.FilterAttributeFormatter(), 
						1228 => new global::MessagePack.Formatters.Sekai.FilterUnitFormatter(), 
						1227 => new global::MessagePack.Formatters.Sekai.UnitTypeFormatter(), 
						1218 => new global::MessagePack.Formatters.Sekai.CollaborationModeStateFormatter(), 
						1217 => new global::MessagePack.Formatters.Sekai.MusicDifficultyFormatter(), 
						1214 => new global::MessagePack.Formatters.Sekai.MusicTagFormatter(), 
						1213 => new global::MessagePack.Formatters.Sekai.FilteredTypeFormatter(), 
						1199 => new global::MessagePack.Formatters.Sekai.MusicSelectMusicFilterTypeFormatter(), 
						1198 => new global::MessagePack.Formatters.Sekai.MusicSelectMVFilterTypeFormatter(), 
						1197 => new global::MessagePack.Formatters.Sekai.MusicSelectSortTypeFormatter(), 
						1196 => new global::MessagePack.Formatters.Sekai.MusicSelectClearFilterTypeFormatter(), 
						1195 => new global::MessagePack.Formatters.Sekai.SortOrderByFormatter(), 
						1194 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource>(), 
						1193 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStoryMusicPlay>(), 
						1192 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.GachaCharacterRepeatedBonusObtain>(), 
						1191 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.GachaCharacterAllBonusObtain>(), 
						1190 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGachaFreebie>(), 
						1189 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGachaSpinObtainPrize>(), 
						1188 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserReportVirtualLiveChat>(), 
						1187 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGrantedChallengeLiveHighScoreReward>(), 
						1185 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMultiLiveClearScoreResponse>(), 
						1181 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery>(), 
						1180 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.UserCustomProfileCardOrder>(), 
						1174 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterLimitedTitleScreen>(), 
						1172 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserProfileHonor>(), 
						1170 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCostume3DShopItem>(), 
						1169 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>>(), 
						1168 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterResourceBox>(), 
						1167 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward>(), 
						1166 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserCustomMusicScorePublishedBanInfo>(), 
						1165 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserObtainedMaterialAutoExchangeMusicVocal>(), 
						1164 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserReceivedFriendInvitationCampaignMissionReward>(), 
						1163 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserReceivedEventMissionReward>(), 
						1162 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserConvertedGachaCeilItem>(), 
						1161 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterRateChoiceGachaWish>(), 
						1160 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGachaCharacterBonus>(), 
						1159 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGachaFreebieGroup>(), 
						1158 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterGachaBonusRewardItemGroup>(), 
						1157 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup>(), 
						1156 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGachaTabParent>(), 
						1155 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGiftGachaExchange>(), 
						1154 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGachaExtra>(), 
						1153 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGachaBonusPoint>(), 
						1152 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGachaBonus>(), 
						1151 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGacha>(), 
						1150 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiChatMessage>(), 
						1149 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent>(), 
						1148 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserWorldBloomChapterRankingBorderResponse>(), 
						1147 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserWorldBloomRanking>(), 
						1146 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserCustomMusicScoreDraft>(), 
						1145 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserHomeCardSlotRequest>(), 
						1144 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.ProfileTemplateLayoutData.Unit>(), 
						1143 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserObtainResourceResult>(), 
						1142 => new global::MessagePack.Formatters.DictionaryFormatter<string, object>(), 
						1141 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MusicDifficulty>(), 
						1134 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserPanelMissionSheet>(), 
						1132 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest>(), 
						1131 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStoryRecommendResponse.UserStoryRecommend>(), 
						1130 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserReportChat>(), 
						1129 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserRanking>(), 
						1128 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.LoadingTime>(), 
						1127 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MusicPlay>(), 
						1126 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserPenlightColorUsage>(), 
						1125 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserAvatarMotionUsage>(), 
						1124 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserStampUsage>(), 
						1122 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserVirtualLiveRankingResult>(), 
						1121 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserRanking>(), 
						1118 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse>(), 
						1115 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserOfflineEvent>(), 
						1114 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::UnityEngine.Vector3>(), 
						1106 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserHonorMission>(), 
						1105 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserHonorForMysekai>(), 
						1104 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiPhoto>(), 
						1103 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserWorldBloomSupportDeckUpdate>(), 
						1102 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserDeckUpdate>(), 
						1101 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement>(), 
						1100 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.ImageCache.ImageCacheMeta>(), 
						1099 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.AnotherUserMusicDifficultyClearCount>(), 
						1098 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.AnotherUserChallengeLiveSoloStage>(), 
						1097 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.AnotherUserCharacter>(), 
						1096 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.AnotherUserCard>(), 
						1095 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiRankObtainedExp>(), 
						1094 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>>(), 
						1093 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>(), 
						1092 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit>(), 
						1091 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>>(), 
						1090 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>(), 
						1089 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp>(), 
						1088 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>>(), 
						1087 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>(), 
						1086 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>>(), 
						1085 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMysekaiNormalMission>(), 
						1084 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiNormalMissionSheet>(), 
						1083 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiPhotoEffect>(), 
						1082 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiPhotoDecoration>(), 
						1081 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup>(), 
						1080 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiRecycleResource>(), 
						1079 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial>(), 
						1078 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCardMysekaiCanvasBonus>(), 
						1077 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation>(), 
						1076 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation>(), 
						1075 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiMusicRecord>(), 
						1074 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiRank>(), 
						1073 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiGateUnitSkin>(), 
						1072 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiGateCommonSkin>(), 
						1071 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiGateSkin>(), 
						1070 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiGateCharacterLottery>(), 
						1069 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate>(), 
						1068 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiGateMaterialGroup>(), 
						1067 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiGateLevel>(), 
						1066 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiGate>(), 
						1065 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiItem>(), 
						1064 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiTool>(), 
						1063 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup>(), 
						1062 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterPenlightUnit>(), 
						1061 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>>(), 
						1060 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>(), 
						1059 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>>(), 
						1058 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>(), 
						1057 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm>(), 
						1056 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiBlueprint>(), 
						1055 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall>(), 
						1054 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication>(), 
						1053 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm>(), 
						1052 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction>(), 
						1051 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk>(), 
						1050 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline>(), 
						1049 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon>(), 
						1048 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup>(), 
						1047 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup>(), 
						1046 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup>(), 
						1045 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition>(), 
						1044 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry>(), 
						1043 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk>(), 
						1042 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition>(), 
						1041 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue>(), 
						1040 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting>(), 
						1039 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet>(), 
						1038 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint>(), 
						1037 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction>(), 
						1036 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion>(), 
						1035 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication>(), 
						1034 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCutScene>(), 
						1033 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique>(), 
						1032 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiTutorialCutScene>(), 
						1031 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiTutorialTalk>(), 
						1030 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk>(), 
						1029 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>>(), 
						1028 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMysekaiShopCost>(), 
						1027 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiShop>(), 
						1026 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixturePutSound>(), 
						1025 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBgm>(), 
						1024 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>>(), 
						1023 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>(), 
						1022 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor>(), 
						1021 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiPhenomena>(), 
						1020 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiSite>(), 
						1019 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiMaterial>(), 
						1018 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiToolTab>(), 
						1017 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiMaterialTab>(), 
						1016 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiItemTab>(), 
						1015 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout>(), 
						1014 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline>(), 
						1013 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixtureSubGenre>(), 
						1012 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixtureMainGenre>(), 
						1011 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixtureTabView>(), 
						1010 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup>(), 
						1009 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixtureTag>(), 
						1008 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixturePlant>(), 
						1007 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiCustomFixture>(), 
						1006 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiFixture>(), 
						1005 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon>(), 
						1004 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMysekaiSystemFixture>(), 
						1003 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>(), 
						1002 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile>(), 
						1001 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel>(), 
						1000 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCustomMusicScoreTag>(), 
						999 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCollaborationMode>(), 
						998 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>(), 
						997 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterVirtualLiveGroup>(), 
						996 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>(), 
						995 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterLiveClearVoice>(), 
						994 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>(), 
						993 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCharacterArchiveVoice>(), 
						992 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPaidVirtualLive>(), 
						991 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacterMissionV2AreaItem>(), 
						990 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>>(), 
						989 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterCharacterMissionV2ParameterGroup>(), 
						988 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacterMissionV2Ex>(), 
						987 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacterMissionV2>(), 
						986 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>(), 
						985 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLivePamphlet>(), 
						984 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchTierBonusPoint>(), 
						983 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchSeason>(), 
						982 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchClass>(), 
						981 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchGrade>(), 
						980 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchTier>(), 
						979 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchBonusPointCondition>(), 
						978 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchPlacement>(), 
						977 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchPenalty>(), 
						976 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterIngameNoteJudgeTechnicalScore>(), 
						975 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>(), 
						974 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterVirtualBoothShop>(), 
						973 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>(), 
						972 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterSpecialSeasonArea>(), 
						971 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBondsHonor>(), 
						962 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterFriendInvitationCampaign>(), 
						961 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterHonorWord>(), 
						960 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterHonorBackground>(), 
						959 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBondsHonorWord>(), 
						958 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterStreamingLiveTicket>(), 
						957 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCustomProfileGachaShop>(), 
						956 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>(), 
						955 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.CustomProfile.MasterFont>(), 
						954 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.MasterResourceExcludeCard>(), 
						953 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterCustomProfileUserInterfaceIconResource>(), 
						952 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterCustomProfileMaterialResource>(), 
						951 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterCustomProfileCharacterIconResource>(), 
						950 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>>(), 
						949 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.MasterResource>(), 
						948 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.CustomProfile.MasterTextColor>(), 
						947 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>(), 
						946 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterStreamingLiveBGM>(), 
						945 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterGameCharacterUnit3DMotion>(), 
						944 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAppeal>(), 
						943 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBoostPresentCost>(), 
						942 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBoostPresent>(), 
						941 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>>(), 
						940 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>(), 
						939 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterEventBreakTime>(), 
						938 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>(), 
						937 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEventCard>(), 
						936 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventExchangeSummary>(), 
						934 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventStory>(), 
						933 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventItem>(), 
						932 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>(), 
						931 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEventRarityBonusRate>(), 
						930 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventRarityBonusRate>(), 
						929 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>(), 
						928 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterEventShuffleUnitBonus>(), 
						927 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>(), 
						926 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>(), 
						925 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEventDeckBonus>(), 
						924 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventDeckBonus>(), 
						916 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>(), 
						915 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEventMusic>(), 
						914 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEvent>(), 
						913 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEpisodeMusicVideoCostume>(), 
						912 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEpisodeBackgroundMusic>(), 
						911 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>(), 
						910 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>(), 
						909 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEpisodeCharacter>(), 
						908 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBoost>(), 
						907 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterFacility>(), 
						906 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGachaTicket>(), 
						905 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLoginBonusLive2D>(), 
						904 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLimitedLoginBonus>(), 
						903 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBeginnerLoginBonusSummary>(), 
						902 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBeginnerLoginBonus>(), 
						901 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLoginBonus>(), 
						900 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLiveMissionPath>(), 
						899 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterColorfulPassV2>(), 
						898 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterColorfulPass>(), 
						897 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBiilingProduct>(), 
						896 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBillingShopItemExchangeCost>(), 
						895 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBillingShopItemGroup>(), 
						894 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBillingShopItem>(), 
						893 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacter3D>(), 
						892 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGameCharacterUnit>(), 
						891 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>(), 
						890 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>(), 
						889 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualItem>(), 
						888 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualShopItem>(), 
						887 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualShop>(), 
						886 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarCoordinate>(), 
						885 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarSkinColor>(), 
						884 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarMotion>(), 
						883 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarCostume>(), 
						882 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarAccessory>(), 
						881 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterWording>(), 
						880 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPanelMissionCampaign>(), 
						879 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>(), 
						878 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLiveCheerMessage>(), 
						877 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>(), 
						876 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterChallengeLiveCharacter>(), 
						875 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>(), 
						874 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterChallengeLiveHighScoreReward>(), 
						873 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>(), 
						872 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterChallengeLiveStageEx>(), 
						871 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>(), 
						870 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterChallengeLiveStage>(), 
						869 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>(), 
						868 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterChallengeLiveDeck>(), 
						867 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterChallengeLive>(), 
						866 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterHonorGroup>(), 
						865 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterHonor>(), 
						864 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacterProfile>(), 
						863 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPlayerRankReward>(), 
						862 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGachaCeilExchangeSummary>(), 
						861 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGachaCeilItem>(), 
						860 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAreaPlaylist>(), 
						859 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPenlightColor>(), 
						858 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPenlight>(), 
						857 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLiveMissionPeriod>(), 
						856 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventMissionSelectableReward>(), 
						855 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventMission>(), 
						854 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLiveMission>(), 
						852 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterHonorMission>(), 
						851 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBeginnerMissionV2>(), 
						850 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBeginnerMission>(), 
						849 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterNormalMission>(), 
						848 => new global::MessagePack.Formatters.DictionaryFormatter<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>(), 
						847 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterBondRankUpLive2d>(), 
						846 => new global::MessagePack.Formatters.DictionaryFormatter<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>(), 
						845 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterBondLive2d>(), 
						844 => new global::MessagePack.Formatters.DictionaryFormatter<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>(), 
						843 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterSystemLive2D>(), 
						842 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicDanceMembers>(), 
						841 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicAchievement>(), 
						840 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicVocal>(), 
						838 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>(), 
						837 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterCharacterRank>(), 
						836 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacterRank>(), 
						835 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterStamp>(), 
						834 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBoostItem>(), 
						833 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterJewelBehavior>(), 
						832 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMaterialExchange>(), 
						831 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCardSkillCost>(), 
						830 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>(), 
						829 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterMasterLessonReward>(), 
						828 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>(), 
						827 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterMasterLesson>(), 
						826 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMultiLiveLobby>(), 
						825 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLiveStage>(), 
						824 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRuleSlide>(), 
						823 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterTopic>(), 
						822 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit>(), 
						821 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCostume2d[]>(), 
						820 => new global::MessagePack.Formatters.DictionaryFormatter<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>(), 
						819 => new global::MessagePack.Formatters.KeyValuePairFormatter<int, global::Sekai.UnitType>(), 
						818 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCostume3DModel>(), 
						817 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCostume3DModel[]>(), 
						816 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCostume3D>(), 
						815 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterConfig>(), 
						814 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterSpecialStory>(), 
						813 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterUnitStory>(), 
						812 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterUnitStoryEpisodeGroup>(), 
						811 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>(), 
						810 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLevel>(), 
						809 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterSkillPracticeTicket>(), 
						808 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPracticeTicket>(), 
						807 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCustomProfileGachaTabParent>(), 
						806 => new global::MessagePack.Formatters.ListFormatter<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>>(), 
						805 => new global::MessagePack.Formatters.KeyValuePairFormatter<int, global::Sekai.MasterIngameJudgeFrame>(), 
						804 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterIngameCutins>(), 
						803 => new global::MessagePack.Formatters.ListFormatter<global::System.Collections.Generic.KeyValuePair<int, float>>(), 
						802 => new global::MessagePack.Formatters.KeyValuePairFormatter<int, float>(), 
						801 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterIngameNoteJudges>(), 
						800 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterIngameNotes>(), 
						799 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterIngamePlayLevels>(), 
						798 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMaterial>(), 
						797 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAreaItemLevel[]>(), 
						796 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAreaItem>(), 
						795 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterShopItem[]>(), 
						794 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterShop>(), 
						793 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>(), 
						792 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterPlayLevelScore>(), 
						791 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterReleaseCondition>(), 
						790 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>(), 
						789 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicDifficulty>(), 
						788 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicCollaboration>(), 
						787 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicAll>(), 
						786 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCardSupplyGroup>(), 
						785 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCardSupply>(), 
						784 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>(), 
						783 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCardEpisode>(), 
						782 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterSkill>(), 
						781 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBondsReward>(), 
						780 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>(), 
						779 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBond>(), 
						778 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCard>(), 
						777 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacter2D>(), 
						776 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterArea>(), 
						775 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterActionSet>(), 
						774 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterUnitProfile>(), 
						773 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterOutsideCharacter>(), 
						772 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGameCharacter>(), 
						771 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource>(), 
						770 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank>(), 
						769 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour>(), 
						768 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiHousingCompetition>(), 
						767 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d>(), 
						766 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline>(), 
						765 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction>(), 
						764 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiHousingExhibition>(), 
						763 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup>(), 
						762 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus>(), 
						761 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiReleaseElement>(), 
						760 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>(), 
						759 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>(), 
						758 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit>(), 
						757 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiTutorialUseResource>(), 
						756 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint>(), 
						755 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureFootstep>(), 
						754 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteFootstep>(), 
						753 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiBlueprintShop>(), 
						752 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureLabel>(), 
						751 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation>(), 
						750 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture>(), 
						749 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter>(), 
						748 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiMissionPass>(), 
						747 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp>(), 
						746 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>(), 
						745 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiNormalMission>(), 
						744 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiNormalMissionSheet>(), 
						743 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiPhotoEffect>(), 
						742 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiPhotoDecoration>(), 
						741 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiMaterialPossession>(), 
						740 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixturePossession>(), 
						739 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiMusicRecordCategory>(), 
						738 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease>(), 
						737 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice>(), 
						736 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord>(), 
						735 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint>(), 
						734 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiConvertItemTab>(), 
						733 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiConvertItem>(), 
						732 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup>(), 
						731 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone>(), 
						730 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiRecycleResource>(), 
						729 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial>(), 
						728 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCardMysekaiCanvasBonus>(), 
						727 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation>(), 
						726 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation>(), 
						725 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiMusicRecord>(), 
						724 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiRank>(), 
						723 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixturePlant>(), 
						722 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCustomFixture>(), 
						721 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule>(), 
						720 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGateUnitSkin>(), 
						719 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGateCommonSkin>(), 
						718 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGateSkin>(), 
						717 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGateCharacterLottery>(), 
						716 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate>(), 
						715 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGateMaterialGroup>(), 
						714 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGateLevel>(), 
						713 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGate>(), 
						712 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall>(), 
						711 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication>(), 
						710 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm>(), 
						709 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction>(), 
						708 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk>(), 
						707 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline>(), 
						706 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon>(), 
						705 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup>(), 
						704 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup>(), 
						703 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup>(), 
						702 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition>(), 
						701 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry>(), 
						700 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk>(), 
						699 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue>(), 
						698 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition>(), 
						697 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting>(), 
						696 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet>(), 
						695 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication>(), 
						694 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCutScene>(), 
						693 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction>(), 
						692 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion>(), 
						691 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique>(), 
						690 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiTutorialCutScene>(), 
						689 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiTutorialTalk>(), 
						688 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod>(), 
						687 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiShopCost>(), 
						686 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiShop>(), 
						685 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup>(), 
						684 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget>(), 
						683 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest>(), 
						682 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture>(), 
						681 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixturePutSound>(), 
						680 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>(), 
						679 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>(), 
						678 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterPenlightUnit>(), 
						677 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon>(), 
						676 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSystemFixture>(), 
						675 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiToolTab>(), 
						674 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiMaterialTab>(), 
						673 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiItemTab>(), 
						672 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureSubGenre>(), 
						671 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureMainGenre>(), 
						670 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureTabView>(), 
						669 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureTagGroup>(), 
						668 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixtureTag>(), 
						667 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout>(), 
						666 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound>(), 
						665 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline>(), 
						664 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixture>(), 
						663 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiPhenomenaBgm>(), 
						662 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>(), 
						661 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor>(), 
						660 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiPhenomena>(), 
						659 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteBgm>(), 
						658 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiStamina>(), 
						657 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel>(), 
						656 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiRankRelease>(), 
						655 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon>(), 
						654 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup>(), 
						653 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiBlueprintTerm>(), 
						652 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiBlueprint>(), 
						651 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiTool>(), 
						650 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiItem>(), 
						649 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiMaterial>(), 
						648 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteLayout>(), 
						647 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteGroup>(), 
						646 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSiteLevel>(), 
						645 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiSite>(), 
						644 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>(), 
						643 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile>(), 
						642 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel>(), 
						641 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCustomMusicScoreTag>(), 
						640 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterCollaborationMode>(), 
						639 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterVirtualLiveTransitionItem>(), 
						638 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterVirtualLiveGroup>(), 
						637 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventTotalPowerLimit>(), 
						636 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit>(), 
						635 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventCardBonusLimit>(), 
						634 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventSkillScoreUpLimit>(), 
						633 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventHonorBonus>(), 
						632 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterOneTimeBehavior>(), 
						631 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomCostume2d>(), 
						630 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterPlayerFramePart>(), 
						629 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterPlayerFrameGroup>(), 
						628 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterPlayerFrame>(), 
						627 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterBirthdayPartyScenario>(), 
						626 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture>(), 
						625 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus>(), 
						624 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward>(), 
						623 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward>(), 
						622 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterBirthdayParty>(), 
						621 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag>(), 
						620 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus>(), 
						619 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup>(), 
						618 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor>(), 
						617 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualShopItemFirstPurchaseBonus>(), 
						616 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBillingShopTabChildren>(), 
						615 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBillingShopTabParents>(), 
						614 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterSerialCodeItem>(), 
						613 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterSerialCodeCampaign>(), 
						612 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterSerialCodeCampaignReward>(), 
						611 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStoryMission>(), 
						610 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterAreaDecoration>(), 
						609 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaSpiritWorldTree>(), 
						608 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaSpiritWorldTreeReactionLottery>(), 
						607 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMaterialAutoExchangeMusicVocals>(), 
						606 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAdReward>(), 
						605 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterLiveClearVoice>(), 
						604 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>(), 
						603 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCharacterArchiveVoice>(), 
						602 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMusicSoundTrackCategory>(), 
						601 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMusicSoundTrack>(), 
						600 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSubGameCharacter>(), 
						599 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardExtra>(), 
						598 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomRankingRewardRange>(), 
						597 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus>(), 
						596 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonus>(), 
						595 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonus>(), 
						594 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus>(), 
						593 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAnother3dmvCutIn>(), 
						592 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCheerMessageRelation>(), 
						591 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualItemRelation>(), 
						590 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloom>(), 
						589 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterLimitedTimeMusic>(), 
						588 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPaidVirtualLiveShopItemGroup>(), 
						587 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveCategory>(), 
						586 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPaidVirtualLiveShopItem>(), 
						585 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveArchive>(), 
						584 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveSetlist>(), 
						583 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPaidVirtualLive>(), 
						582 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacterMissionV2AreaItem>(), 
						581 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacterMissionV2ParameterGroup>(), 
						580 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacterMissionV2Ex>(), 
						579 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacterMissionV2>(), 
						578 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLimitedTitleScreen>(), 
						577 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicOriginal>(), 
						576 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMusicCategory>(), 
						575 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicAssetVariant>(), 
						574 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLivePamphlet>(), 
						573 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchTierBonusPoint>(), 
						572 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeason>(), 
						571 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchClass>(), 
						570 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchGrade>(), 
						569 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchTier>(), 
						568 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchBonusPointCondition>(), 
						567 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchPlacement>(), 
						566 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchPenalty>(), 
						565 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngameNoteJudgeTechnicalScore>(), 
						564 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterClientConfig>(), 
						563 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualBoothShop>(), 
						562 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondRankUpLive2d>(), 
						561 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondLive2d>(), 
						560 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondsReward>(), 
						559 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBond>(), 
						558 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialSeasonArea>(), 
						557 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialSeason>(), 
						556 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondsHonor>(), 
						555 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterBondsHonorLevel>(), 
						549 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterFriendInvitationCampaign>(), 
						548 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterFriendInvitationCampaignMission>(), 
						547 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterFriendInvitationCampaignMissionReward>(), 
						546 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterHonorWord>(), 
						545 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterHonorBackground>(), 
						544 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondsHonorWord>(), 
						543 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveTicket>(), 
						542 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCollectionShopTab>(), 
						541 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCustomProfileGachaShop>(), 
						540 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>(), 
						539 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail>(), 
						538 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior>(), 
						537 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCustomProfileUserInterfaceIconResource>(), 
						536 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCustomProfileMaterialResource>(), 
						535 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCustomProfileCharacterIconResource>(), 
						534 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.MasterResourceExcludeCard>(), 
						533 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.MasterFont>(), 
						532 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.MasterResource>(), 
						531 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.MasterTextColor>(), 
						530 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveBGM>(), 
						529 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGameCharacterUnit3DMotion>(), 
						528 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAppeal>(), 
						527 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBoostPresentCost>(), 
						526 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBoostPresent>(), 
						525 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>(), 
						524 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventBreakTime>(), 
						523 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventMusic>(), 
						522 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventCard>(), 
						521 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventStoryUnit>(), 
						520 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPreliminaryTournament>(), 
						517 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventExchangeSummary>(), 
						516 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventStory>(), 
						513 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventItem>(), 
						512 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventRarityBonusRate>(), 
						511 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventShuffleUnitBonus>(), 
						510 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventDeckBonus>(), 
						503 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEvent>(), 
						502 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEpisodeMusicVideoCostume>(), 
						501 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEpisodeBackgroundMusic>(), 
						500 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEpisodeCharacter>(), 
						499 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBoost>(), 
						498 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterFacility>(), 
						497 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaTicket>(), 
						496 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLoginBonusLive2D>(), 
						495 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLimitedLoginBonus>(), 
						494 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBeginnerLoginBonusSummary>(), 
						493 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBeginnerLoginBonus>(), 
						492 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLoginBonus>(), 
						491 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLiveMissionPath>(), 
						490 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterColorfulPassV2>(), 
						489 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterColorfulPass>(), 
						488 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBiilingProduct>(), 
						487 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBillingShopItemExchangeCost>(), 
						486 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBillingShopItemGroup>(), 
						485 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBillingShopItem>(), 
						484 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacter3D>(), 
						483 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterNGWord>(), 
						482 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualShop>(), 
						481 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualShopItem>(), 
						480 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarCoordinate>(), 
						479 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarSkinColor>(), 
						478 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarMotion>(), 
						477 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarCostume>(), 
						476 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarAccessory>(), 
						475 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterWording>(), 
						474 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGameCharacterUnit>(), 
						473 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>(), 
						472 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPanelMissionCampaign>(), 
						471 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPanelMissionSheetGroup>(), 
						470 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPanelMissionSheet>(), 
						469 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPanelMission>(), 
						468 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPanelMissionReward>(), 
						467 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCheerMessage>(), 
						466 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLive>(), 
						465 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLivePlayDayRewardPeriod>(), 
						464 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLivePlayDayReward>(), 
						463 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveCharacter>(), 
						462 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveHighScoreReward>(), 
						461 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveStageEx>(), 
						460 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveStage>(), 
						459 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveDeck>(), 
						458 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLive>(), 
						457 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ChallengeLiveDetail>(), 
						456 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterHonorGroup>(), 
						455 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterHonor>(), 
						454 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacterProfile>(), 
						453 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPlayerRankReward>(), 
						452 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaCeilExchangeSummary>(), 
						451 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaCeilExchange>(), 
						450 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaCeilExchangeSubstituteCost>(), 
						449 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaCeilItem>(), 
						448 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterTip>(), 
						447 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaPlaylist>(), 
						446 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterResourceBox>(), 
						445 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPenlightColor>(), 
						444 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPenlight>(), 
						443 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLiveMissionPeriod>(), 
						442 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLiveMission>(), 
						441 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventMissionSelectableReward>(), 
						440 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventMission>(), 
						439 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterHonorMissionTypeOrder>(), 
						438 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterHonorMission>(), 
						437 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBeginnerMissionV2>(), 
						436 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBeginnerMission>(), 
						435 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterNormalMission>(), 
						433 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSystemLive2D>(), 
						431 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacterRank>(), 
						430 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CharacterRankAchieveResource>(), 
						429 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStamp>(), 
						428 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterGoogleAchievement>(), 
						427 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBoostItem>(), 
						426 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterJewelBehavior>(), 
						425 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterHomeExchangeButton>(), 
						424 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterMaterialExchangeSummary>(), 
						421 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMaterialExchange>(), 
						420 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardSkillCost>(), 
						419 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMasterLessonReward>(), 
						418 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMasterLesson>(), 
						417 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLessonCost>(), 
						416 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMultiLiveLobby>(), 
						415 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLiveStage>(), 
						414 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRuleSlide>(), 
						413 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterTopic>(), 
						412 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit>(), 
						411 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCostume2d>(), 
						410 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardCostume3D>(), 
						409 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCostume3dModelDefaultHair>(), 
						408 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern>(), 
						407 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCostume3DModel>(), 
						406 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCostume3D>(), 
						405 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterConfig>(), 
						404 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialStory>(), 
						403 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitStory>(), 
						402 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitStoryEpisodeGroup>(), 
						401 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLevel>(), 
						400 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSkillPracticeTicket>(), 
						399 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPracticeTicket>(), 
						398 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGiftGachaExchange>(), 
						397 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCustomProfileGachaTabParent>(), 
						396 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterRateChoiceGachaWish>(), 
						395 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaCharacterBonus>(), 
						394 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaFreebieGroup>(), 
						393 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterGachaBonusRewardItemGroup>(), 
						392 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup>(), 
						391 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaTabParent>(), 
						390 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaExtra>(), 
						389 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaBonusPoint>(), 
						388 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaBonus>(), 
						387 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGacha>(), 
						386 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterGachaCardRarityRate>(), 
						385 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterGachaDetail>(), 
						384 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaPickup>(), 
						383 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGachaBehavior>(), 
						382 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngameJudgeFrame>(), 
						381 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngameCutinCharacters>(), 
						380 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngameCutins>(), 
						379 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngameCombos>(), 
						378 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngameNoteJudges>(), 
						377 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngameNotes>(), 
						376 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngamePlayLevels>(), 
						375 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMaterial>(), 
						374 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaItemLevel>(), 
						373 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaItem>(), 
						372 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCostume3DShopItem>(), 
						371 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterShopItem>(), 
						370 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterShop>(), 
						369 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPlayLevelScore>(), 
						368 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterReleaseCondition>(), 
						367 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicVideoCharacter>(), 
						366 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicDanceMembers>(), 
						365 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicCollaboration>(), 
						364 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicTag>(), 
						363 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicArtist>(), 
						362 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusic>(), 
						361 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCardSupplyGroup>(), 
						360 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCardSupply>(), 
						359 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardRarity>(), 
						358 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardEpisode>(), 
						357 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSkill>(), 
						356 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSkillEffect>(), 
						355 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSkillEffectDetail>(), 
						354 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCard>(), 
						353 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacter2D>(), 
						352 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterArea>(), 
						351 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterActionSet>(), 
						350 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitProfile>(), 
						349 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterOutsideCharacter>(), 
						348 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGameCharacter>(), 
						347 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiRankObtainedExp>(), 
						346 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserPresentHistoryData>(), 
						343 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserShopItemData>(), 
						341 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.EventRankingRewardRange>(), 
						340 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.EventRankingReward>(), 
						338 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserDeferredBillingAPIRequest>(), 
						337 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserEventItem>(), 
						336 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserEvent>(), 
						335 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.StoryFavorite.UserStoryComment>(), 
						334 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>(), 
						333 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>(), 
						332 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MysekaiStaminaUsed>(), 
						331 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop>(), 
						330 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.BulkHarvestFixture>(), 
						329 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBoostItemRequest.Cost>(), 
						327 => new global::MessagePack.Formatters.ListFormatter<global::System.Collections.Generic.Dictionary<string, int>>(), 
						326 => new global::MessagePack.Formatters.DictionaryFormatter<string, int>(), 
						325 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumber>(), 
						324 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionBanInfo>(), 
						323 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MysekaiPhenomenaSchedule>(), 
						321 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetitionBackNumber>(), 
						318 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMvDeck>(), 
						317 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.CardSupplyType, bool>(), 
						313 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ResourceBoxDetail>(), 
						311 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MVOnlyDeckCostumeLocalData>(), 
						310 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MVOnlyDeckCharacterLocalData>(), 
						309 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterMusicVideoCharacter>(), 
						308 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicAchievement>(), 
						307 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicVocal>(), 
						306 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicVocalCharacter>(), 
						305 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicDifficulty>(), 
						304 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserRateChoiceGachaWishRequest.RateChoiceGachaDetail>(), 
						302 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.LimitedTermScoreRankRewardResult>(), 
						301 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBondsUpdateExpResult>(), 
						300 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.DeckCardUpdateExpResult>(), 
						299 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPaidVirtualLiveShopCost>(), 
						298 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardExchangeResource>(), 
						297 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMasterLessonAchieveResource>(), 
						296 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialTrainingCost>(), 
						295 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardParameter>(), 
						294 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiGateCharacter>(), 
						292 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterIngameCutinCharacters>(), 
						291 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.SystemAppVersion>(), 
						290 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UnitUpdateExpResult>(), 
						289 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserInvitation>(), 
						282 => new global::MessagePack.Formatters.NullableFormatter<global::Sekai.VLQuality>(), 
						281 => new global::MessagePack.Formatters.NullableFormatter<global::Sekai.VLVisibleAvatar>(), 
						275 => new global::MessagePack.Formatters.DictionaryFormatter<int, bool>(), 
						273 => new global::MessagePack.Formatters.DictionaryFormatter<long, long>(), 
						271 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MVCacheEntry>(), 
						270 => new global::MessagePack.Formatters.DictionaryFormatter<int, long>(), 
						269 => new global::MessagePack.Formatters.DictionaryFormatter<int, int>(), 
						268 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserFriendRequestCacheData>(), 
						267 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.CharaTicketItemFilterDialog.SettingData>(), 
						266 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CardList.FilterCostumeType>(), 
						265 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.SkillFilterType>(), 
						264 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CardRarityFilterType>(), 
						262 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.StoryFavorite.FriendStoryFavoriteComment>(), 
						261 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>(), 
						259 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>>(), 
						258 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.DeckCardOrderEntry>(), 
						257 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<int>>(), 
						254 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserStampUseHistory>(), 
						253 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCostume3dShopItemCost>(), 
						252 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterHonorLevel>(), 
						251 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.RuleAgreements>(), 
						250 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.AssetBundleClientMetaElement>(), 
						249 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>>(), 
						248 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.AssetBundleElement>(), 
						246 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserStamp>(), 
						245 => new global::MessagePack.Formatters.HashSetFormatter<int>(), 
						244 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit>(), 
						243 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse>(), 
						242 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitStoryChapter>(), 
						241 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitStoryEpisode>(), 
						240 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor>(), 
						239 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterShopItemCost>(), 
						238 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserCharacterCostume3D>(), 
						237 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.UserDeck>(), 
						236 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.StoryFavorite.FriendStoryFavoriteStatus>(), 
						235 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest>(), 
						234 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCardMasterLessonResponse.UserMasterLessonReward>(), 
						233 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialStoryEpisode>(), 
						232 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponse>(), 
						231 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay>(), 
						230 => new global::MessagePack.Formatters.ListFormatter<long>(), 
						225 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MusicSettingData>(), 
						224 => new global::MessagePack.Formatters.DictionaryFormatter<int, string>(), 
						223 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterCustomProfileGachaShopGameCharacter>(), 
						221 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMissionReward>(), 
						220 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>(), 
						219 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeasonTierReward>(), 
						218 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeasonTierMusic>(), 
						217 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeasonPlayableTime>(), 
						216 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserPlayerFrameAttach>(), 
						213 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalk>(), 
						212 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStoryEpisodeBookmark>(), 
						211 => new global::MessagePack.Formatters.KeyValuePairFormatter<int, int>(), 
						209 => new global::MessagePack.Formatters.ListFormatter<string>(), 
						207 => new global::MessagePack.Formatters.DictionaryFormatter<int, byte[]>(), 
						206 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MusicSelectMVFilterType>(), 
						205 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLiveBeginnerSchedule>(), 
						204 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLiveSchedule>(), 
						203 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLive>(), 
						202 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveBackgroundMusic>(), 
						201 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveAppeal>(), 
						200 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualItem>(), 
						199 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward>(), 
						198 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCheerPointReward>(), 
						197 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveReward>(), 
						196 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCharacter>(), 
						195 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveBeginnerSchedule>(), 
						194 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveSchedule>(), 
						193 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveSetlist>(), 
						192 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserRateChoiceGachaWish>(), 
						191 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse>(), 
						190 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse>(), 
						189 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>(), 
						188 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserVirtualLiveTransitionItem>(), 
						187 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiSystemFixtureAction>(), 
						186 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserBirthdayParty>(), 
						185 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiHousingCompetition>(), 
						184 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiCharacterTalk>(), 
						183 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus>(), 
						182 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserPlatforms>(), 
						181 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserWorldBloom>(), 
						180 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserWorldBloomSupportDeck>(), 
						179 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount>(), 
						178 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiShop>(), 
						177 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiBlueprintShopItem>(), 
						176 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiReleaseElement>(), 
						175 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiNormalMission>(), 
						174 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot>(), 
						173 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiPhoto>(), 
						172 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiPhotoDecoration>(), 
						171 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiPhenomena>(), 
						170 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiConvertItemHistory>(), 
						169 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiConvertSlot>(), 
						168 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiConvertObtainResource>(), 
						167 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>(), 
						166 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiMusicRecord>(), 
						165 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiGateCharacter>(), 
						164 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiGate>(), 
						163 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiSiteHousingLayout>(), 
						162 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>(), 
						161 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>(), 
						160 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout>(), 
						159 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout>(), 
						158 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>(), 
						157 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>(), 
						156 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout>(), 
						155 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>(), 
						154 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiCanvasLayout>(), 
						153 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout>(), 
						152 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiFixtureLayout>(), 
						151 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiHarvestMap>(), 
						150 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop>(), 
						149 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture>(), 
						148 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiCanvas>(), 
						147 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiFixture>(), 
						146 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiTool>(), 
						145 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiItem>(), 
						144 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiBlueprint>(), 
						143 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiMaterial>(), 
						142 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserMysekaiTreasureBox>(), 
						141 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserSerialCodeItem>(), 
						140 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEventArchiveCompleteReadReward>(), 
						139 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBookmarkedStory>(), 
						138 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.StoryFavorite.UserStoryFavorite>(), 
						137 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPaidVirtualLiveStatus>(), 
						136 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserOfflineEvent>(), 
						135 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGachaFreeResource>(), 
						134 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMusicMyList>(), 
						133 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAdReward>(), 
						132 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBlockData>(), 
						131 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserGachaSelectCharacter>(), 
						130 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCategorizedGachaWish>(), 
						129 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGiftGachaWish>(), 
						128 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserRankMatchSeason>(), 
						127 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPreliminaryTournamentLiveResult>(), 
						126 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserHonorWord>(), 
						125 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserHonorBackground>(), 
						124 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBondsHonorWord>(), 
						123 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBondsHonor>(), 
						121 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserFriendInvitationCampaignMissionRewardCounts>(), 
						120 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserFriendInvitationCampaign>(), 
						119 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserFriendInvitationMission>(), 
						118 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCustomProfileGacha>(), 
						117 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserUnprocessedOrder>(), 
						116 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualLivePamphlet>(), 
						115 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserUsedStreamingLiveTickets>(), 
						114 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStreamingLiveTicket>(), 
						113 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.UserCustomProfileResourceUsages>(), 
						112 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.UserCustomProfileResource>(), 
						111 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.UserCustomProfileCard>(), 
						110 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.IconShapeData>(), 
						109 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.ShapeData>(), 
						108 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.CollectionData>(), 
						107 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.TextData>(), 
						106 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.BondsHonorData>(), 
						105 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.HonorData>(), 
						104 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.CardData>(), 
						103 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.ImageData>(), 
						102 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.CustomProfile.GeneralData>(), 
						101 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CustomProfile.UserCustomProfile>(), 
						100 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMusicAchievement>(), 
						99 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBoostReceivables>(), 
						98 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBoostGranted>(), 
						97 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGachaWish>(), 
						93 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserFriend>(), 
						92 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserPlayerFrame>(), 
						91 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.PlayerFramePartsLayoutItem>(), 
						90 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserArchiveEventEpisodeStatus>(), 
						89 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserBillingRefund>(), 
						88 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEventExchange>(), 
						87 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEventEpisodeStatus>(), 
						86 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEventItem>(), 
						85 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEvent>(), 
						84 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserReleaseCondition>(), 
						83 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGachaTicket>(), 
						82 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserLoginBonus>(), 
						81 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPenlight>(), 
						80 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarMotionFavorite>(), 
						79 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarMotion>(), 
						78 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarCoordinate>(), 
						77 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarSkinColor>(), 
						76 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarCostume>(), 
						75 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarAccessory>(), 
						74 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPanelMission>(), 
						73 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPanelMissionAchievedElement>(), 
						72 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPanelMissionCampaign>(), 
						71 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPanelMissionSheet>(), 
						70 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualLiveReward>(), 
						69 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserArchiveVirtualLiveStatus>(), 
						68 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualLiveBeginnerScheduleStatus>(), 
						67 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualLiveScheduleStatus>(), 
						66 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualShop>(), 
						65 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualShopItem>(), 
						64 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserNews>(), 
						63 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserOneTimeBehavior>(), 
						62 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCharacterLiveUsageCount>(), 
						61 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLiveHighScoreReward>(), 
						60 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLiveSoloStage>(), 
						59 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLiveSoloResult>(), 
						58 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLiveSoloDeck>(), 
						57 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLivePlayStatus>(), 
						56 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserProfileHonor>(), 
						55 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserHonorMission>(), 
						54 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserHonor>(), 
						53 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserFixCostume>(), 
						52 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEventMission>(), 
						51 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserLiveMission>(), 
						50 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBeginnerMissionV2>(), 
						49 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBeginnerMission>(), 
						48 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserNormalMission>(), 
						47 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMissionStatus>(), 
						46 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCharacterMissionV2>(), 
						45 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCharacterMissionV2Status>(), 
						44 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCharacter>(), 
						43 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStampFavorite>(), 
						42 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStampFavoriteTabs>(), 
						41 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStamp>(), 
						40 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBoostItem>(), 
						39 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGachaCeilExchangeSubstituteCost>(), 
						38 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGachaCeilItem>(), 
						37 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGachaCeilExchange>(), 
						36 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMaterialExchange>(), 
						35 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserHomeBanner>(), 
						34 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserTopic>(), 
						33 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCharacterCostume3D>(), 
						32 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCostume3DShopItem>(), 
						31 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCostume3DStatus>(), 
						30 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserPresentData>(), 
						29 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserUnit>(), 
						28 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEpisodeStatus>(), 
						27 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGachaBonusPoint>(), 
						26 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGacha>(), 
						25 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward>(), 
						24 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserVirtualItem>(), 
						23 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMaterial>(), 
						22 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserSkillPracticeTicket>(), 
						21 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPracticeTicket>(), 
						20 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserShop>(), 
						19 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserShopItem>(), 
						18 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMusicResult>(), 
						17 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserMusicVocal>(), 
						16 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMusic>(), 
						15 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserDeck>(), 
						14 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBonds>(), 
						13 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCard>(), 
						12 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCardEpisode>(), 
						11 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserArea>(), 
						10 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAreaItem>(), 
						9 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserActionSet>(), 
						8 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserGamedata.PaidUnitPrice>(), 
						7 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserResource>(), 
						6 => new global::MessagePack.Formatters.ListFormatter<int>(), 
						5 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserStampFavorite>(), 
						4 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserStampFavoriteTab>(), 
						3 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMaterialExchangeRelationParent>(), 
						2 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMaterialExchangeRelationChild>(), 
						1 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMaterialExchangeCost>(), 
						_ => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserResource>(), 
					};
				}
				return null;
			}
			return null;
		}
	}
}
