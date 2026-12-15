using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;

using Sekai.Extensions;


using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public static class EventUtility
	{
		public enum EventState
		{
			None,
			Playable,
			Aggrigate,
			Result,
			PreDisplayable
		}

		public enum EventIconType
		{
			Point,
			Badge
		}

		public enum EventIconSize
		{
			S,
			L,
			XL_AD_REWARD
		}

		public enum TotalPowerLimitApplyStartType
		{
			EventStart,
			StandbyScreenDisplayStart
		}

		public struct EventBonusTargets
		{
			private global::System.Collections.Generic.IReadOnlyList<(int characterId, global::Sekai.UnitType unitType)> _Characters;

			private global::System.Collections.Generic.IReadOnlyList<global::Sekai.CardAttributeType> _AttributeTypes;

			public global::System.Collections.Generic.IReadOnlyList<(int characterId, global::Sekai.UnitType unitType)> Characters => _Characters;

			public global::System.Collections.Generic.IReadOnlyList<global::Sekai.CardAttributeType> AttributeTypes => _AttributeTypes;

			public EventBonusTargets((int characterId, UnitType unitType)[] characters, CardAttributeType[] attributeTypes)
			{
				this._Characters = characters;
				this._AttributeTypes = attributeTypes;
			}
		}

		public enum SelectableDialogype
		{
			CheckJoinTeam
		}

		public const string MSG_CHEERFUL_CARNIVAL_CHECK_JOIN_TEAM = "MSG_CHEERFUL_CARNIVAL_CHECK_JOIN_TEAM";

		private static MasterEvent currentOnlyComponentDisplayEventCache;

		private static float currentEventCacheTime;

		public static bool CheckPlayableInSession
		{
			get
			{
				MasterEvent masterEventInSession = GetMasterEventInSession();
				if (masterEventInSession == null)
				{
					return false;
				}
				return GetEventState(masterEventInSession) == EventState.Playable;
			}
		}

		public static bool CheckExistInSession => GetMasterEventInSession() != null;

		public static bool ExistsDisplayableEvent => GetDisplayableMasterEvent() != null;

		public static MasterEvent DisplayableWorldBloomEvent
		{
			get
			{
				MasterEvent masterEvent = GetDisplayableMasterEvent();
				while (true)
				{
					if (masterEvent != null)
					{
						if (!masterEvent.IsWorldBloomEvent())
						{
							masterEvent = null;
							continue;
						}
						break;
					}
					masterEvent = null;
					break;
				}
				return masterEvent;
			}
		}

		public static Common2ButtonDialog OpenSelectableDialog(SelectableDialogype type, global::System.Action onClickDecide = null, global::System.Action onClickCancel = null)
		{
			string cancelButtonLabelKey;
			string okButtonLabelKey;
			string messageBodyKey;
			string titleKey;
			if (type != SelectableDialogype.CheckJoinTeam)
			{
				cancelButtonLabelKey = "";
				okButtonLabelKey = "";
				messageBodyKey = "";
				titleKey = "";
			}
			else
			{
				cancelButtonLabelKey = "WORD_CANCEL";
				okButtonLabelKey = "WORD_OK";
				messageBodyKey = "MSG_CHEERFUL_CARNIVAL_CHECK_JOIN_TEAM";
				titleKey = "WORD_CHEERFUL_CARNIVAL_CHECK_JOIN_TEAM";
			}
			return ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, titleKey, messageBodyKey, okButtonLabelKey, cancelButtonLabelKey, onClickDecide, onClickCancel);
		}

		public static global::System.Collections.Generic.List<string> GetRequireAssetBundleNamesFrom(MasterEvent eventData)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>(8);
			list.Add(AssetBundleNames.GetEventScreenBundleName(eventData.assetbundleName));
			list.Add(ConvertEventSoundBundleName(eventData.bgmAssetbundleName));
			list.Add(AssetBundleNames.GetEventSlideBundleName(eventData.assetbundleName));
			list.Add(AssetBundleNames.GetEventLogoBundleName(eventData.assetbundleName));
			list.Add(AssetBundleNames.GetEventStoryScenarioName(eventData.assetbundleName));
			list.Add(AssetBundleNames.GetEventStoryScreenImageName(eventData.assetbundleName));
			list.Add(AssetBundleNames.GetEventStoryEpisodeImageName(eventData.assetbundleName));
			if (eventData.HasVirtualLive())
			{
				list.Add(AssetBundleNames.GetVirtualLiveBannerBundleName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLive(eventData.virtualLiveId.Value).assetbundleName));
			}
			return list;
		}

		public static global::System.Collections.Generic.List<string> GetCheerfulEventRequireAssetBundleNamesFrom(MasterEvent eventData)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>(8);
			global::System.Collections.Generic.List<string> requireAssetBundleNamesFrom = GetRequireAssetBundleNamesFrom(eventData);
			requireAssetBundleNamesFrom.AddRange(GetCheerfulCarnivalMinimumRequiredBundleNamesFrom(eventData));
			return requireAssetBundleNamesFrom;
		}

		public static global::System.Collections.Generic.List<string> GetCheerfulCarnivalMinimumRequiredBundleNamesFrom(MasterEvent targetEvent)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(AssetBundleNames.GetCheerfulEventTeamImageBundleName(targetEvent.assetbundleName));
			list.Add(AssetBundleNames.GetCheerfulCarnivalBGMName("matching"));
			return list;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask SafeDownloadCheerfulCarnivalMinimumRequiredBundles(UnityEngine.Object commandObject, MasterEvent targetEvent)
		{
			if (!IsCheerfulCarnival(targetEvent) || !IsPlayableEvent(targetEvent))
			{
				return;
			}
			ScreenManager.Instance.DisableTapScreen(commandObject);
			global::System.Collections.Generic.List<string> requireAssetBundleNames = GetCheerfulCarnivalMinimumRequiredBundleNamesFrom(targetEvent);
			bool isWait = true;
			int i = 0;
			int num = 0;
			while (num < requireAssetBundleNames.Count)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(requireAssetBundleNames[i], showDLIndicator: true, (AssetManager.BundleElement element) =>
				{
					isWait = false;
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => isWait);
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
			ScreenManager.Instance.EnableTapScreen(commandObject);
		}

		

		public static global::UnityEngine.Texture2D GetTeamFlagTexture(int eventId, int teamId, out AssetLoader assetLoader)
		{
			MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
			
			assetLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(AssetBundleNames.GetCheerfulEventTeamImageBundleName(masterEvent.assetbundleName));
			
		 return default; }

		public static AssetLoader GetTeamFlagTextureLoader(int eventId)
		{
			MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
			return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(AssetBundleNames.GetCheerfulEventTeamImageBundleName(masterEvent.assetbundleName));
		}

		public static string GetTeamFlagTextureName(int eventId, int teamId)
		{
			MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
			
		 return default; }

		

		public static bool IsSkillScoreUpLimitEventInSession()
		{
			if (CheckPlayableInSession)
			{
				MasterEvent masterEventInSession = GetMasterEventInSession();
				if (masterEventInSession == null)
				{
					return false;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventSkillScoreUpLimit(masterEventInSession.id) != null;
			}
			return false;
		}

		public static bool TryPushTopScreenForEventInSession(bool isWaitExitAnimation = false)
		{
			MasterEvent masterEventStandbyScreenDisplayInSession = GetMasterEventStandbyScreenDisplayInSession();
			if (masterEventStandbyScreenDisplayInSession != null)
			{
				ScreenManager.Instance.PushUIScreen((masterEventStandbyScreenDisplayInSession.EventType != GameEventType.cheerful_carnival) ? MenuScreenType.EventTop : MenuScreenType.CheerfulCarnivalTop, isWaitExitAnimation);
			}
			return masterEventStandbyScreenDisplayInSession != null;
		}

		public static bool TryChangeTopScreenForEventInSession(bool isWaitExitAnimation = false)
		{
			MasterEvent masterEventInSession = GetMasterEventInSession();
			if (masterEventInSession != null)
			{
				MasterEvent masterEventInSession2 = GetMasterEventInSession();
				ScreenManager.Instance.ChangeUIScreen((masterEventInSession2 != null) ? ((masterEventInSession2.EventType != GameEventType.cheerful_carnival) ? MenuScreenType.EventTop : MenuScreenType.CheerfulCarnivalTop) : MenuScreenType.EventTop, isWaitExitAnimation);
			}
			return masterEventInSession != null;
		}

		public static MasterEvent GetDisplayableMasterEvent()
		{
			// SekaiMV: an MV viewer has no events, so there is never one to show. The game picks the event of the day from the
			// master data here; with that, the deck screen showed its bonus strip, and during a World Bloom event the
			// support-deck code (cut from this app) would have run.
			return null;
		}

		public static MasterEvent GetMasterEventInSession()
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterEvent> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvents().GetEnumerator();
			MasterEvent masterEvent;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					masterEvent = enumerator.Current;
					long currentTimestamp = TimeUtility.GetCurrentTimestamp();
					if (masterEvent.startAt <= currentTimestamp && currentTimestamp < masterEvent.closedAt)
					{
						goto IL_00cb;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0101;
			}
			ex2 = null;
			IL_0101:
			if (enumerator != null)
			{
				masterEvent = null;
				goto IL_0123;
			}
			masterEvent = null;
			goto IL_0132;
			IL_00cb:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0123;
			}
			ex2 = null;
			IL_0132:
			if (ex2 == null)
			{
				return masterEvent;
			}
			throw ex2;
			IL_0123:
			enumerator.Dispose();
			goto IL_0132;
		}

		public static MasterEvent GetMasterEventStandbyScreenDisplayInSession()
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterEvent> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvents().GetEnumerator();
			MasterEvent masterEvent;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					masterEvent = enumerator.Current;
					long standbyScreenDisplayStartAt = masterEvent.standbyScreenDisplayStartAt;
					long startAt = masterEvent.startAt;
					long currentTimestamp = TimeUtility.GetCurrentTimestamp();
					if (((standbyScreenDisplayStartAt != 0L) ? standbyScreenDisplayStartAt : startAt) <= currentTimestamp && currentTimestamp < masterEvent.closedAt)
					{
						goto IL_00f9;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_012f;
			}
			ex2 = null;
			IL_012f:
			if (enumerator != null)
			{
				masterEvent = null;
				goto IL_0151;
			}
			masterEvent = null;
			goto IL_0160;
			IL_00f9:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0151;
			}
			ex2 = null;
			IL_0160:
			if (ex2 == null)
			{
				return masterEvent;
			}
			throw ex2;
			IL_0151:
			enumerator.Dispose();
			goto IL_0160;
		}

		public static MasterEvent GetMasterEventOnlyComponentDisplayInSession()
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterEvent> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvents().GetEnumerator();
			MasterEvent masterEvent;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					masterEvent = enumerator.Current;
					long currentTimestamp = TimeUtility.GetCurrentTimestamp();
					if (masterEvent.eventOnlyComponentDisplayStartAt <= currentTimestamp && currentTimestamp < masterEvent.eventOnlyComponentDisplayEndAt)
					{
						goto IL_00cb;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0101;
			}
			ex2 = null;
			IL_0101:
			if (enumerator != null)
			{
				masterEvent = null;
				goto IL_0123;
			}
			masterEvent = null;
			goto IL_0132;
			IL_00cb:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0123;
			}
			ex2 = null;
			IL_0132:
			if (ex2 == null)
			{
				return masterEvent;
			}
			throw ex2;
			IL_0123:
			enumerator.Dispose();
			goto IL_0132;
		}

		public static MasterEvent GetCurrentOnlyComponentDisplayEventCache()
		{
			if (global::UnityEngine.Time.realtimeSinceStartup - currentEventCacheTime >= 1f)
			{
				currentOnlyComponentDisplayEventCache = GetMasterEventOnlyComponentDisplayInSession();
				currentEventCacheTime = global::UnityEngine.Time.realtimeSinceStartup;
			}
			return currentOnlyComponentDisplayEventCache;
		}

		public static bool IsCheerfulCarnival(MasterEvent data)
		{
			if (data == null)
			{
				return false;
			}
			return data.EventType == GameEventType.cheerful_carnival;
		}

		public static bool IsParticipatedCheerfulCarnival(MasterEvent eventData)
		{
			if (eventData != null)
			{
				UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				MasterEvent masterEvent = eventData;
				if (masterEvent == null)
				{
					return false;
				}
				
				
				if (masterEvent.EventType != GameEventType.cheerful_carnival)
				{
					return false;
				}
				
				
				
				{
					return false;
				}
				
				
			}
			return false;
		}

		public static int? GetOwnCheerfulCarnivalTeamId(MasterEvent masterEvent)
		{
			MasterEvent masterEvent2 = masterEvent;
			int? result;
			if (masterEvent2 != null)
			{
				if (masterEvent2.EventType == GameEventType.cheerful_carnival)
				{
					
					{
						
						{
							
							result = null;
							
						}
					}
				}
				else
				{
					result = null;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		

		public static bool TryGetCheerfulCarnivalOwnDefaulTeamNameInSession(out string teamName)
		{
			{
				teamName = string.Empty;
			}
			return !string.IsNullOrEmpty(teamName);
		}

		

		

		

		public static bool TryCheerfulCarnivalEventFromVirtualLive(MasterVirtualLive virtualLive, out MasterEvent destEvent)
		{
			destEvent = default;
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterEvent> enumerator;
			global::System.Exception ex2;
			int num;
			bool result;
			if (virtualLive != null)
			{
				
				destEvent = null;
				result = false;
			}
			else
			{
				destEvent = null;
				result = false;
			}
			return result;
			IL_0290:
			enumerator.Dispose();
			goto IL_029f;
			IL_01fb:
			if (enumerator != null)
			{
				ex2 = null;
				num = 6;
				result = true;
				goto IL_0290;
			}
			ex2 = null;
			num = 6;
			result = true;
			IL_029f:
			if (ex2 == null)
			{
				if (num == 7)
				{
					destEvent = null;
					result = false;
				}
				return result;
			}
			throw ex2;
		}

		public static bool IsAvailableTeamChange(MasterEvent masterEvent)
		{
			
			return false;
		}

		public static bool IsPlayableEvent(MasterEvent masterEvent)
		{
			if (masterEvent != null)
			{
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				if (masterEvent.startAt > currentTimestamp)
				{
					return false;
				}
				return currentTimestamp < masterEvent.aggregateAt;
			}
			return false;
		}

		public static string GetClosedAtText(MasterEvent eventData)
		{
			if (eventData != null)
			{
				if (eventData.aggregateAt > TimeUtility.GetCurrentTimestamp())
				{
					global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(eventData.aggregateAt);
					string format = WordingManager.Get("MSG_DATE_LIMIT");
					object[] array = new object[5] { dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, null };
					object obj = dateTime.Minute;
					if (obj != null)
					{
						array[4] = obj;
						return string.Format(format, array);
					}
					array[4] = obj;
					return string.Format(format, array);
				}
				return WordingManager.Get("WORD_EVENT_CLOSE");
			}
			return string.Empty;
		}

		public static bool IsAllReleasedEpisode(MasterEvent eventData)
		{
			if (eventData != null)
			{
				MasterEventStory masterEventStoryFromEventId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryFromEventId(eventData.id);
				if (masterEventStoryFromEventId == null)
				{
					return false;
				}
				
				int num = 0;
				long num2 = 0L;
				int num3;
				while (true)
				{
					
					
					
					
					
				}
				return num >= num3;
			}
			return false;
		}

		public static void GetNextEpisodeTextFrom(MasterEvent eventData, out bool isExistsNextEpisode, out int nextEpisodeNo, out int remainPoint, out global::System.DateTime nextReleaseDate)
		{
			nextEpisodeNo = 0;
			remainPoint = 0;
			isExistsNextEpisode = false;
			nextReleaseDate = default;
			MasterEventStory masterEventStoryFromEventId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryFromEventId(eventData.id);
			if (masterEventStoryFromEventId == null)
			{
				return;
			}
			
			
			
		}

		public static bool HasUnreadEpisode(MasterEvent eventData)
		{
			if (eventData != null)
			{
				MasterEventStory masterEventStoryFromEventId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryFromEventId(eventData.id);
				if (masterEventStoryFromEventId == null)
				{
					return false;
				}
				
				
				
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					
					
					
					
					num++;
					num2++;
				}
				return false;
			}
			return false;
		}

		[global::System.ObsoleteAttribute("古い形式です。3.1.0以降は主キーが変わるため、EventItemUtilityを使ってください。")]
		public static UserEventItem GetUserEventItemFrom(MasterEvent eventData)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventItem(eventData.id);
		}

		public static string GetRankingStatusText(MasterEvent masterEvent, UserRanking[] rankings, UserRankingStatus rankingStatus)
		{
			string key;
			if (GetEventState(masterEvent) == EventState.Aggrigate)
			{
				key = "WORD_COUNTING";
			}
			else if (GetUserEventPoint(masterEvent.id) > 0)
			{
				if (!rankings.IsNullOrEmpty())
				{
					return string.Format(WordingManager.Get("FMT_RANKING"), rankings.First().rank);
				}
				key = ((rankingStatus == UserRankingStatus.out_of_ranking) ? "WORD_OUT_OF_RANKING" : "WORD_NONPARTICIPATION");
			}
			else
			{
				key = "WORD_NONPARTICIPATION";
			}
			return WordingManager.Get(key);
		}

		public static EventState GetEventState(MasterEvent master)
		{
			if (master != null)
			{
				global::System.DateTime currentTime = TimeUtility.GetCurrentTime();
				if (master.DisplayableStartTime <= currentTime && currentTime < master.StartTime)
				{
					return EventState.PreDisplayable;
				}
				if (master.StartTime <= currentTime && currentTime < master.AggregateTime)
				{
					return EventState.Playable;
				}
				if (master.AggregateTime <= currentTime && currentTime < master.RankingAnnounceAt)
				{
					return EventState.Aggrigate;
				}
				if (!(master.RankingAnnounceAt <= currentTime))
				{
					return EventState.None;
				}
				if (!(currentTime < master.EndTime))
				{
					return EventState.None;
				}
				return EventState.Result;
			}
			return EventState.None;
		}

		public static string ClosedAtTimeToText(long convertTarget)
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(convertTarget);
			return dateTime.Year + "/" + dateTime.Month + "/" + dateTime.Day + "  " + dateTime.Hour.ToString("00") + ":" + dateTime.Minute.ToString("00");
		}

		public static global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> GetOpenedMasterEventExchangeSummaryMap()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> masterEventExchangeSummaryMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventExchangeSummaryMap();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> dictionary;
			if (masterEventExchangeSummaryMap != null)
			{
				if (masterEventExchangeSummaryMap.Values == null)
				{
					dictionary = null;
				}
				else
				{
					dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary>();
					foreach (MasterEventExchangeSummary value in masterEventExchangeSummaryMap.Values)
					{
						if (value != null && TimeUtility.IsWithinCurrentTime(value.startAt, value.endAt))
						{
							dictionary.Add(value.id, value);
						}
					}
				}
			}
			else
			{
				dictionary = null;
			}
			return dictionary;
		}

		public static int GetUserEventPoint(int eventId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEvent(eventId)?.eventPoint ?? 0;
		}

		public static global::UnityEngine.Sprite GetIconSprite(MasterEvent masterEvent, EventIconType iconType, EventIconSize iconSize, int? currentCharacterId = null)
		{
			
			
			global::UnityEngine.Sprite result;
			{
				result = null;
			}
			
		 return default; }

		public static global::UnityEngine.Texture GetIconTexture(MasterEvent masterEvent, EventIconType iconType, EventIconSize iconSize, int? currentCharacterId = null)
		{
			
			
			global::UnityEngine.Texture result;
			{
				result = null;
			}
			
		 return default; }

		public static void GetIconTextureLoader(MasterEvent masterEvent, global::Sekai.UI.UITextureLoader textureLoader, EventIconType iconType, EventIconSize iconSize, int? currentCharacterId = null)
		{
			
			if (!(textureLoader == null))
			{
				
				
			}
		}

		public static (string abName, string assetName) GetEventIconAssetPath(MasterEvent masterEvent, EventIconType iconType, EventIconSize iconSize, int? currentCharacterId = null)
		{
			MasterEventItem masterEventItemByEventIdAndCharacterId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventItemByEventIdAndCharacterId(masterEvent.id, currentCharacterId);
			string text = string.Empty;
			string item;
			switch (iconType)
			{
			case EventIconType.Point:
				item = AssetBundleNames.GetEventIconBundleName(masterEvent.assetbundleName);
				if (!string.IsNullOrEmpty(masterEvent.eventPointAssetbundleName))
				{
					item = AssetBundleNames.GetCommonEventThumbnailName(masterEvent.eventPointAssetbundleName);
				}
				switch (iconSize)
				{
				case EventIconSize.L:
					text = "icon_eventPoint_1";
					break;
				case EventIconSize.S:
					text = "icon_eventPoint_2";
					break;
				}
				break;
			default:
				item = text;
				break;
			case EventIconType.Badge:
				item = AssetBundleNames.GetEventIconBundleName(masterEvent.assetbundleName);
				if (!string.IsNullOrEmpty(masterEventItemByEventIdAndCharacterId.assetbundleName))
				{
					item = AssetBundleNames.GetCommonEventThumbnailName(masterEventItemByEventIdAndCharacterId.assetbundleName);
				}
				switch (iconSize)
				{
				case EventIconSize.L:
					text = "icon_eventBadge_1";
					break;
				case EventIconSize.XL_AD_REWARD:
					text = "icon_eventBadge_4";
					break;
				case EventIconSize.S:
					text = "icon_eventBadge_2";
					break;
				}
				break;
			}
			(string, string) tuple = default;
			return (abName: item, assetName: text);
		}

		public static async void ShowTutorialSlide(MasterEvent masterEvent, string type, global::System.Action onFinish, global::System.Action onStartDownloadAssetBundle = null, global::System.Action onFinishDownloadAssetBundle = null)
		{
			MasterRuleSlide masterRuleSlideByType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRuleSlideByType(type);
			if (masterRuleSlideByType != null)
			{
				global::CP.SystemUtility.SafeCallback(onStartDownloadAssetBundle);
				string ab = GetTutorialSlideBundleName(masterEvent, masterRuleSlideByType);
				bool isFinished = false;
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(ab))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(ab, showDLIndicator: false, (AssetManager.BundleElement bundleElement) =>
					{
						isFinished = true;
					});
				}
				else
				{
					isFinished = true;
				}
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished);
				global::CP.SystemUtility.SafeCallback(onFinishDownloadAssetBundle);
				
			}
			else
			{
				global::CP.LogUtility.LogError(masterEvent.name + "のMasterRuleSlideがありません");
				global::CP.SystemUtility.SafeCallback(onFinish);
			}
		}

		public static string GetTutorialSlideBundleName(MasterEvent masterEvent, MasterRuleSlide masterRuleSlide)
		{
			return string.Format(masterRuleSlide.assetbundleName, masterEvent.assetbundleName);
		}

		public static string ConvertEventSoundBundleName(string soundBundleName)
		{
			string[] array = soundBundleName.Split('/');
			if (array.Length != 0)
			{
				global::System.Collections.Generic.List<string> list = array.ToList();
				list.RemoveAt(list.Count + -1);
				string text = string.Empty;
				foreach (string item in list)
				{
					text += item;
					text += "/";
				}
				return text.TrimEnd('/');
			}
			return string.Empty;
		}

		public static string ConvertEventSoundName(string soundBundleName)
		{
			string[] array = soundBundleName.Split('/');
			int num = array.Length;
			if (num != 0)
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return array[num + -1];
			}
			return string.Empty;
		}

		public static bool CheckNeedsToRevertMenuBgm()
		{
			MenuScreenType nextUIScreenType = ScreenManager.Instance.GetNextUIScreenType();
			if (!ScreenManager.Instance.IsPopUIScreen && nextUIScreenType != MenuScreenType.LiveTop && nextUIScreenType != MenuScreenType.MultiRoomSelect && nextUIScreenType != MenuScreenType.CheerfulCarnivalRoomSelect)
			{
				return (nextUIScreenType == MenuScreenType.StoryTop) | (nextUIScreenType == MenuScreenType.VirtualLiveSelect);
			}
			return true;
		}

		public static global::System.Collections.Generic.List<string> GetNeedsAbList(MasterEvent master)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(AssetBundleNames.GetEventScreenBundleName(master.assetbundleName));
			list.Add(ConvertEventSoundBundleName(master.bgmAssetbundleName));
			list.Add(AssetBundleNames.GetEventLogoBundleName(master.assetbundleName));
			list.Add(AssetBundleNames.GetEventStoryScenarioName(master.assetbundleName));
			list.Add(AssetBundleNames.GetEventStoryScreenImageName(master.assetbundleName));
			list.Add(AssetBundleNames.GetEventStoryEpisodeImageName(master.assetbundleName));
			return list;
		}

		public static bool CheckNewArchiveEvent()
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.MasterEvent> masterEvents = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvents();
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			if (applicationLocalSettings.HasCheckedArchiveEventStoryList.IsNullOrEmpty())
			{
				applicationLocalSettings.HasCheckedArchiveEventStoryList = new global::System.Collections.Generic.List<int>();
			}
			global::System.Collections.Generic.List<int> hasCheckedArchiveEventStoryList = applicationLocalSettings.HasCheckedArchiveEventStoryList;
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterEvent> enumerator = masterEvents.GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					MasterEvent current = enumerator.Current;
					if (CheckActiveArchiveEvent(current) && !hasCheckedArchiveEventStoryList.Contains(current.id))
					{
						goto IL_0127;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_015d;
			}
			ex2 = null;
			goto IL_015d;
			IL_0196:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_015d:
			if (enumerator != null)
			{
				flag = false;
				enumerator.Dispose();
				goto IL_0196;
			}
			flag = false;
			goto IL_0196;
			IL_0127:
			if (enumerator != null)
			{
				ex2 = null;
				enumerator.Dispose();
				goto IL_0196;
			}
			ex2 = null;
			goto IL_0196;
		}

		public static bool CheckActiveArchiveEvent(MasterEvent masterEvent)
		{
			return TimeUtility.GetCurrentTimestamp() >= masterEvent.closedAt;
		}

		

		

		

		

		public static bool IsReadedCheerfulCarnivalTutorialStroy()
		{
			
		 return default; }

		

		public static void ShowRetryLiveDialog(global::System.Action onOk, global::System.Action onCancel)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_ONCE_CHECK_AGAIN_LIVE", "MSG_ONCE_AGAIN_LIVE", "WORD_ONCE_AGAIN_LIVE", "WORD_CANCEL", () =>
			{
				global::CP.SystemUtility.SafeCallback(onOk);
			}, () =>
			{
				global::CP.SystemUtility.SafeCallback(onCancel);
			}, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false);
		}

		public static void ShowNotPlayableEventDialog(global::System.Action onOk)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_CONFIRM", "MSG_NOT_PLAYABLE_EVENT", "WORD_OK", () =>
			{
				global::CP.SystemUtility.SafeCallback(onOk);
			});
		}

		public static void ShowStartCheerfulCarnivalAnnounceDialog(global::System.Action onOk)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_START_CHEERFUL_CARNIVAL_EVENT_ANNOUNCE_TITLE", "MSG_START_CHEERFUL_CARNIVAL_EVENT_ANNOUNCE", "WORD_OK", () =>
			{
				global::CP.SystemUtility.SafeCallback(onOk);
			});
		}

		public static void ShowWarningCheatUserDialog(global::System.Action onOk)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonMediumDialog, "WORD_WARNING", "MSG_NO_CONTEST_REASON_CHEET", "WORD_OK", () =>
			{
				global::CP.SystemUtility.SafeCallback(onOk);
			}, DisplayLayerType.Layer_Overlay);
		}

		public static void ShowWarningRankMatchCheatUserDialog(global::System.Action onOk)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonMediumDialog, "WORD_WARNING", "MSG_NO_CONTEST_RANK_MATCH_CHEAT", "WORD_OK", () =>
			{
				global::CP.SystemUtility.SafeCallback(onOk);
			}, DisplayLayerType.Layer_Overlay);
		}

		

		public static void ShowWarningNuisanceUserDialog(global::System.Action onOk)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonMediumDialog, "WORD_WARNING", "MSG_TROUBLE_MULTILIVE", "WORD_OK", () =>
			{
				global::CP.SystemUtility.SafeCallback(onOk);
			});
		}

		public static void ShowNotEnoughClearUserDialog(global::System.Action onOk)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_WARNING", "MSG_NO_CONTEST_REASON_DISSCONECT", "WORD_OK", () =>
			{
				global::CP.SystemUtility.SafeCallback(onOk);
			});
		}

		public static void ShowWarningOtherCheatUserDialog(global::System.Action onOk)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_WARNING", "MSG_NO_CONTEST_REASON_INVALID", "WORD_OK", () =>
			{
				global::CP.SystemUtility.SafeCallback(onOk);
			});
		}

		

		

		public static void PlayCheerfulCarnivalTutorialStory(global::System.Action onStart, global::System.Action onFinished)
		{
			UIUtility.PlayLiveTransition(LiveTransitioner.TransitionType.VirtualArea, () =>
			{
				
				LiveTransitioner.Instance.Finish();
			});
		}

		public static bool CheckObtainedResultReward(int resultRewardId)
		{
			
			
			
			return false;
		}

		

		public static void RemoveCheerfulCarnivalAnnounce()
		{
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.CheerfulCarnivalAnnounce))
			{
				ScreenManager.Instance.RemoveScreen(MenuScreenType.CheerfulCarnivalAnnounce);
			}
		}

		public static float GetEventDeckBonusRate(int eventId, MasterCard masterCard)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus> masterEventDeckBonusList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventDeckBonusList(eventId, isNarrowDown: false);
			float num;
			if (masterEventDeckBonusList.IsNullOrEmpty())
			{
				num = 0f;
			}
			else
			{
				UnitType unitType = masterCard.SupportUnitType;
				if (unitType == UnitType.none)
				{
					unitType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId).UnitType;
				}
				MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(masterCard.characterId, unitType);
				UnitType unitType2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId).UnitType;
				foreach (MasterEventDeckBonus item in masterEventDeckBonusList)
				{
					if (item.gameCharacterUnitId != 0)
					{
						if (!item.cardAttr.IsNullOrEmpty() && item.AttributeType == masterCard.AttributeType)
						{
							int gameCharacterUnitId = item.gameCharacterUnitId;
							if (gameCharacterUnitId == masterGameCharacterUnit.id)
							{
								num = item.bonusRate;
								return num;
							}
							if (gameCharacterUnitId != 0)
							{
								goto IL_026d;
							}
						}
						else if (item.gameCharacterUnitId != 0)
						{
							goto IL_026d;
						}
					}
					IL_0325:
					if (item.cardAttr.IsNullOrEmpty() || item.AttributeType != masterCard.AttributeType)
					{
						continue;
					}
					num = item.bonusRate;
					if (unitType2 == UnitType.piapro)
					{
						num += GetVirtualSingerEventBonus(masterEventDeckBonusList, masterCard);
					}
					return num;
					IL_026d:
					if (item.cardAttr.IsNullOrEmpty())
					{
						int gameCharacterUnitId2 = item.gameCharacterUnitId;
						if (gameCharacterUnitId2 == masterGameCharacterUnit.id)
						{
							num = item.bonusRate;
							return num;
						}
						if (gameCharacterUnitId2 != 0)
						{
							continue;
						}
					}
					else if (item.gameCharacterUnitId != 0)
					{
						continue;
					}
					goto IL_0325;
				}
				if (unitType2 != UnitType.piapro)
				{
					return 0f;
				}
				num = GetVirtualSingerEventBonus(masterEventDeckBonusList, masterCard);
			}
			return num;
		}

		public static EventBonusTargets GetEventBonusTargets(MasterEvent masterEvent)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UnitType> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UnitType>();
			global::System.Collections.Generic.List<global::Sekai.CardAttributeType> list = new global::System.Collections.Generic.List<global::Sekai.CardAttributeType>();
			global::System.Collections.Generic.HashSet<global::Sekai.CardAttributeType> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.CardAttributeType>();
			global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus> masterEventDeckBonusList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventDeckBonusList(masterEvent.id, isNarrowDown: false);
			if (masterEventDeckBonusList.IsNullOrEmpty())
			{
				return new EventBonusTargets(global::System.Array.Empty<(int, UnitType)>(), global::System.Array.Empty<CardAttributeType>());
			}
			foreach (MasterEventDeckBonus item in masterEventDeckBonusList)
			{
				CardAttributeType attributeType = item.AttributeType;
				if (attributeType != CardAttributeType.undefined && attributeType != CardAttributeType.any && hashSet.Add(attributeType))
				{
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					list.Add(item.AttributeType);
				}
				if (item.gameCharacterUnitId >= 1 && (!dictionary.ContainsKey(item.CharacterId) || global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(item.CharacterId).UnitType == item.Unit))
				{
					dictionary[item.CharacterId] = item.Unit;
				}
			}
			return new EventBonusTargets(dictionary.OrderBy((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> x) => x.Key).Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> x) =>
			{
				(int, UnitType) tuple = default;
				return (characterId: x.Key, unitType: x.Value);
			}).ToArray(), list.ToArray());
		}

		public static float GetCardEventBonus(int eventId, MasterCard masterCard)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetEventBonusRate(eventId, masterCard.id);
		}

		public static float GetLeaderEventBonus(int eventId, MasterCard masterCard)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetEventLeaderBonusRate(eventId, masterCard.id);
		}

		public static float GetMasterRankEventBonus(UserCard userCard, MasterCard masterCard)
		{
			if (userCard == null)
			{
				return 0f;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventRarityBonusRate(masterCard.RarityType).FirstOrDefault((MasterEventRarityBonusRate x) =>
			{
				UserCard userCard2 = userCard;
				return x.masterRank == userCard2.masterRank;
			})?.bonusRate ?? 0f;
		}

		private static float GetVirtualSingerEventBonus(global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus> masterEventDeckBonusList, MasterCard masterCard)
		{
			foreach (MasterEventDeckBonus masterEventDeckBonus in masterEventDeckBonusList)
			{
				if (masterEventDeckBonus.AttributeType == CardAttributeType.undefined)
				{
					continue;
				}
				int gameCharacterUnitId = masterEventDeckBonus.gameCharacterUnitId;
				if (gameCharacterUnitId != 0 && masterCard.SupportUnitType == UnitType.none)
				{
					(int, UnitType) tuple = CharacterUtility.ParseGameCharacterUnitIdOf(gameCharacterUnitId);
					if (masterCard.characterId == tuple.Item1)
					{
						return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("event_piapro_point_bonus");
					}
				}
			}
			return 0f;
		}

		public static bool IsVisibleEventRelatedMusicInfo(int eventId)
		{
			int[] eventRelatedMusics = GetEventRelatedMusics(eventId);
			if (eventRelatedMusics != null)
			{
				if (eventRelatedMusics.Length == 0)
				{
					return false;
				}
				return TimeUtility.IsPassedCurrentTime(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId).closedAt);
			}
			return false;
		}

		public static int[] GetEventRelatedMusics(int eventId)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterEventMusic> masterEventMusics = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventMusics(eventId);
			if (masterEventMusics != null)
			{
				if (masterEventMusics.Count == 0)
				{
					return new int[0];
				}
				return (from i in masterEventMusics
					orderby i.seq
					select i.musicId).ToArray();
			}
			return new int[0];
		}

		public static (bool isReleased, MasterReleaseCondition releaseCondition) CheckEventRelatedMusicInformationReleased(int eventId, int musicId)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterEventMusic> masterEventMusics = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventMusics(eventId);
			(bool, MasterReleaseCondition) result;
			if (masterEventMusics != null)
			{
				MasterEventMusic masterEventMusic = masterEventMusics.FirstOrDefault((MasterEventMusic i) => i.musicId == musicId);
				if (masterEventMusic == null)
				{
					result = default;
				}
				else
				{
					MasterReleaseCondition masterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterEventMusic.releaseConditionId);
					UserReleaseCondition releaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(masterReleaseCondition.id);
					result = default;
					result = (releaseCondition != null, masterReleaseCondition);
				}
			}
			else
			{
				result = default;
			}
			return result;
		}

		public static MasterReleaseCondition GetNotReleasedEventMusic(int eventId)
		{
			foreach (MasterEventMusic masterEventMusic in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventMusics(eventId))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(masterEventMusic.releaseConditionId) != null)
				{
					continue;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterEventMusic.releaseConditionId);
			}
			return null;
		}

		public static void ShowInheritLimitStartDialog(int eventId, global::System.Action onFinisied)
		{
			
			{
				onFinisied?.Invoke();
			}
		}

		

		public static string GetInheritLimitEndString(long timestamp)
		{
			return TimeUtility.TimestampToDateTime(timestamp).ToString("yyyy/MM/dd HH:mm").ChangeNonBreakingSpace();
		}

		public static void CheckEventDownloadAndChangeScreen(UnityEngine.Object holdObject, int eventId = 0)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.AddRange(GetEventStoryAssetBundleNames(eventId));
			CheckDownloadAndChangeScreen(holdObject, list, eventId);
		}

		public static void CheckMainAndEventStoryDownloadAndChangeScreen(UnityEngine.Object holdObject)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.AddRange(GetEventStoryAssetBundleNames());
			list.AddRange(GetUnitStoryAssetBundleNames());
			CheckDownloadAndChangeScreen(holdObject, list);
		}

		private static void CheckDownloadAndChangeScreen(UnityEngine.Object holdObject, global::System.Collections.Generic.List<string> userAssetBundleNames, int eventId = 0)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(userAssetBundleNames) > 0)
			{
				global::System.Action<global::Sekai.AssetBundleManager.DownloadInfo> action2 = default;
				UIUtility.ShowDownloadConfirmDialog(global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize, "MSG_DOWNLOAD_CONFIRM_SIZE", () =>
				{
					
					global::System.Action<global::Sekai.AssetBundleManager.DownloadInfo> action = action2;
					global::System.Collections.Generic.List<string> addBundleNameList = userAssetBundleNames;
					if (action == null)
					{
						action = (action2 = (AssetBundleManager.DownloadInfo info) =>
						{
							OnDownloadFinish(info, holdObject, eventId);
						});
					}
					
					
				}, null);
			}
			else
			{
				CallEventStory(eventId);
			}
		}

		private static global::System.Collections.Generic.List<string> GetEventStoryAssetBundleNames(int eventId = 0)
		{
			MasterEvent[] finishedAndCurrentMasterEvents = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetFinishedAndCurrentMasterEvents();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (finishedAndCurrentMasterEvents.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					MasterEvent masterEvent = finishedAndCurrentMasterEvents[(nint)num];
					if (eventId == 0 || masterEvent.id == eventId)
					{
						list.AddRange(GetNeedsAbList(masterEvent));
						if (((int?)masterEvent.virtualLiveId).HasValue)
						{
							list.Add(AssetBundleNames.GetVirtualLiveBannerBundleName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLive(masterEvent.virtualLiveId.Value).assetbundleName));
						}
					}
					if (num + 1L >= finishedAndCurrentMasterEvents.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private static global::System.Collections.Generic.List<string> GetUnitStoryAssetBundleNames(int id = 0)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			MasterUnitStoryEpisodeGroup[] masterUnitStoryEpisodeGroupAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroupAll();
			if (masterUnitStoryEpisodeGroupAll.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = masterUnitStoryEpisodeGroupAll[(nint)num];
					if (id == 0 || masterUnitStoryEpisodeGroup.id == id)
					{
						list.Add(AssetBundleNames.GetUnitStoryScreenImageName(masterUnitStoryEpisodeGroup.assetbundleName));
						list.Add(AssetBundleNames.GetUnitStoryBGMAssetBundleName(masterUnitStoryEpisodeGroup.assetbundleName));
					}
					if (num + 1L >= masterUnitStoryEpisodeGroupAll.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private static void OnDownloadFinish(AssetBundleManager.DownloadInfo downloadInfo, UnityEngine.Object holdObject, int eventStoryId = 0)
		{
			if (downloadInfo.ResultCode == AssetBundleManager.DownloadResultCode.Success)
			{
				ScreenManager.Instance.ReleaseLoadingScreen(holdObject);
				ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.Common);
				CallEventStory(eventStoryId);
			}
		}

		private static void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo, UnityEngine.Object holdObject)
		{
			UIUtility.ShowDownloadErrorDialog(downloadInfo, () =>
			{
				ScreenManager.Instance.ReleaseLoadingScreen(holdObject);
			});
		}

		private static void CallEventStory(int eventId = 0)
		{
			if (eventId != 0)
			{
				MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
				long standbyScreenDisplayStartAt = masterEvent.standbyScreenDisplayStartAt;
				bool flag = ((standbyScreenDisplayStartAt == 0L) ? TimeUtility.IsWithinCurrentTime(masterEvent.StartTime, masterEvent.EndTime) : TimeUtility.IsWithinCurrentTime(standbyScreenDisplayStartAt, masterEvent.closedAt));
				
				
				
				
			}
			else
			{
				ChangeArchiveEventSelectScreen();
			}
		}

		private static void ChangeArchiveEventSelectScreen()
		{
			MenuScreenType prevUIScreenType = ScreenManager.Instance.GetPrevUIScreenType();
			
			
			
			ScreenManager.Instance.PushUIScreen(MenuScreenType.ArchiveEventSelect);
		}

		public static (string abName, string assetName) GetEventBackgroundName(MasterEvent master, int? chapterNo = null)
		{
			string item;
			string item2;
			if (master.EventType == GameEventType.world_bloom)
			{
				if (!chapterNo.HasValue)
				{
					item = AssetBundleNames.GetEventScreenBundleName(master.assetbundleName);
					item2 = "bg";
				}
				else {
					item = AssetBundleNames.GetEventStoryScreenImageName(master.assetbundleName);
					item2 = $"story_bg_chapter{((int?)chapterNo).Value}";
				}
			}
			else
			{
				item = AssetBundleNames.GetEventScreenBundleName(master.assetbundleName);
				item2 = "bg";
			}
			(string, string) tuple = default;
			return (abName: item, assetName: item2);
		}

		public static (string abName, string assetName) GetResultCharacterAssetNames(MasterEvent master, int? chapterNo = null)
		{
			string eventScreenBundleName;
			string item;
			if (master.EventType == GameEventType.world_bloom)
			{
				if (!chapterNo.HasValue)
				{
					eventScreenBundleName = AssetBundleNames.GetEventScreenBundleName(master.assetbundleName);
					item = "character";
				}
				else {
					eventScreenBundleName = AssetBundleNames.GetEventScreenBundleName(master.assetbundleName);
					item = $"character_chapter{((int?)chapterNo).Value}";
				}
			}
			else
			{
				eventScreenBundleName = AssetBundleNames.GetEventScreenBundleName(master.assetbundleName);
				item = "character";
			}
			(string, string) tuple = default;
			return (abName: eventScreenBundleName, assetName: item);
		}

		public static string GetEventNameByEventStoryEpisodeId(int eventStoryEpisodeId)
		{
			
			object arg;
			string format;
			{
				arg = eventStoryEpisodeId;
				format = "id:{0}のイベントストーリーエピソードのマスタが存在しません.";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format(format, arg));
			return string.Empty;
		}

		public static bool IsDeckEventBonusOverMemberCountLimit(MasterEvent masterEvent, global::System.Collections.Generic.List<global::Sekai.MasterCard> masterCards, int cardId, int deckId = 0)
		{
			if (masterEvent != null)
			{
				bool flag = masterCards.IsNullOrEmpty();
				if (deckId == 0)
				{
					return false;
				}
				if (flag)
				{
					return false;
				}
				global::Sekai.ApiData.MasterEventCardBonusLimit masterEventCardBonusLimit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventCardBonusLimit(masterEvent.id);
				if (masterEventCardBonusLimit == null)
				{
					return false;
				}
				int memberCountLimit = masterEventCardBonusLimit.memberCountLimit;
				global::System.Collections.Generic.List<int> eventBonusCardIds = GetEventBonusCardIds(masterEvent.id, masterCards, memberCountLimit, deckId);
				if (eventBonusCardIds.Count != memberCountLimit)
				{
					return false;
				}
				return !eventBonusCardIds.Contains(cardId);
			}
			return false;
		}

		public static global::System.Collections.Generic.List<int> GetEventBonusCardIds(int eventId, global::System.Collections.Generic.List<global::Sekai.MasterCard> masterCards, int memberCountLimit, int deckId)
		{
			global::System.Collections.Generic.Dictionary<int, int> setOrderByIndexMap = DeckCardOrderLocalSettings.LoadFromStorage().GetSetOrderMapByCardIndices(deckId, from i in global::System.Linq.Enumerable.Range(0, masterCards.Count)
				where masterCards[i] != null
				select i);
			return (from x in (from x in masterCards.Where((MasterCard card) => card != null).Select((MasterCard card, int index) => new
					{
						Index = index,
						CardId = card.id,
						Rate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetEventBonusRate(eventId, card.id),
						SetOrder = ((!setOrderByIndexMap.ContainsKey(index)) ? int.MaxValue : setOrderByIndexMap[index])
					})
					where x.Rate > 0f
					orderby x.Rate descending, x.SetOrder, x.Index
					select x).Take(memberCountLimit)
				select x.CardId).ToList();
		}

		public static TotalPowerDataModel CreateCurrentEventTotalPowerDataModel(TotalPowerLimitApplyStartType applyStartType = TotalPowerLimitApplyStartType.EventStart)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.MasterEvent> masterEvents = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvents();
			long currentTimestamp = TimeUtility.GetCurrentTimestamp();
			int eventId;
			if (masterEvents == null)
			{
				eventId = 0;
				return new TotalPowerDataModel(eventId);
			}
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterEvent> enumerator = masterEvents.GetEnumerator();
			MasterEvent masterEvent;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					masterEvent = enumerator.Current;
					if (masterEvent == null)
					{
						continue;
					}
					long num;
					if (applyStartType == TotalPowerLimitApplyStartType.StandbyScreenDisplayStart)
					{
						num = masterEvent.standbyScreenDisplayStartAt;
						if (num != 0L)
						{
							goto IL_0107;
						}
					}
					num = masterEvent.startAt;
					IL_0107:
					if (TimeUtility.IsWithinTime(currentTimestamp, num, masterEvent.aggregateAt))
					{
						goto IL_014b;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0181;
			}
			ex2 = null;
			IL_0181:
			if (enumerator != null)
			{
				masterEvent = null;
				goto IL_01a3;
			}
			masterEvent = null;
			IL_01b2:
			if (ex2 != null)
			{
				throw ex2;
			}
			eventId = masterEvent?.id ?? 0;
			return new TotalPowerDataModel(eventId);
			IL_01a3:
			enumerator.Dispose();
			goto IL_01b2;
			IL_014b:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_01a3;
			}
			ex2 = null;
			goto IL_01b2;
		}

		public static string GetTotalPowerLimitCautionText(int upperTotalPowerLimit)
		{
			object[] array = new object[1];
			object obj = upperTotalPowerLimit;
			if (obj != null)
			{
				array[0] = obj;
				return WordingManager.GetFormat("MSG_TOTAL_POWER_DETAIL_EVENT_LIMIT_CAUTION", array);
			}
			array[0] = obj;
			return WordingManager.GetFormat("MSG_TOTAL_POWER_DETAIL_EVENT_LIMIT_CAUTION", array);
		}
	}
}
