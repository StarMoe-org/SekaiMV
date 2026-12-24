using System;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>Selection preferences shared across the panel and native screens: lineup reset guard, 原版成员 persistence, and spoiler visibility.</summary>
	public static class MVSelectionSettings
	{
		public const string PrefOriginal = "ORIGINAL_MEMBER";
		public const string PrefConfirmFillOriginal = "MV_CONFIRM_FILL_ORIGINAL";
		public const string PrefShowSpoilers = "MV_SHOW_SPOILERS";

		// SEGA uses far-future sentinel timestamps (2099-12-31 23:59:59 JST = 4102412399000) for internal
		// never-published entries such as バーチャルライブ用表情差分; keep those hidden even with spoilers enabled.
		private const long NeverPublishedThresholdMs = 4000000000000L;

		public static bool ConfirmFillOriginal
		{
			get => PlayerPrefs.GetInt(PrefConfirmFillOriginal, 1) == 1;
			set => SetFlag(PrefConfirmFillOriginal, value);
		}

		public static bool ShowSpoilers
		{
			get => PlayerPrefs.GetInt(PrefShowSpoilers, 0) == 1;
			set => SetFlag(PrefShowSpoilers, value);
		}

		public static bool OriginalMember => PlayerPrefs.GetInt(PrefOriginal, 1) == 1;

		public static bool IsPublished(long publishedAt)
		{
			return IsPublished(publishedAt, TimeUtility.GetCurrentTimestamp());
		}

		public static bool IsPublished(long publishedAt, long currentAt)
		{
			if (publishedAt <= 0L || TimeUtility.IsPassedTime(currentAt, publishedAt))
			{
				return true;
			}
			return ShowSpoilers && publishedAt < NeverPublishedThresholdMs;
		}

		public static bool IsCostumePublished(MasterCostume3D costume, long currentAt)
		{
			if (costume == null)
			{
				return false;
			}
			if (costume.publishedAt <= 0L || TimeUtility.IsPassedTime(currentAt, costume.publishedAt))
			{
				return true;
			}
			// Another region's costume that is not out there yet is never shown, whatever the spoiler switch says.
			if (!ShowSpoilers || costume.id >= MVServerCostumes.FirstId || costume.publishedAt >= NeverPublishedThresholdMs)
			{
				return false;
			}
			return !string.Equals(costume.archiveDisplayType, "none", StringComparison.OrdinalIgnoreCase);
		}

		private static void SetFlag(string key, bool value)
		{
			int flag = value ? 1 : 0;
			if (PlayerPrefs.GetInt(key, -1) == flag) return;
			PlayerPrefs.SetInt(key, flag);
			PlayerPrefs.Save();
		}

		public static void SetOriginalMember(bool value)
		{
			SetFlag(PrefOriginal, value);
			SyncOriginalMemberToNative(value);
		}

		public static void SyncOriginalMemberToNative(bool value)
		{
			ApplicationLocalSettings settings = ApplicationLocalSettings.LoadFromStorage();
			if (settings.IsOriginalMember == value) return;
			settings.IsOriginalMember = value;
			ApplicationLocalSettings.SaveToStorage(settings);
		}
	}
}
