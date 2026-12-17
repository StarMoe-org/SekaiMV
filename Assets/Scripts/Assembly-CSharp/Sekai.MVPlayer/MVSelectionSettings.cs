using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>Lineup reset confirmation and 原版成员 persistence shared across the panel and native confirm screen.</summary>
	public static class MVSelectionSettings
	{
		public const string PrefOriginal = "ORIGINAL_MEMBER";
		public const string PrefConfirmFillOriginal = "MV_CONFIRM_FILL_ORIGINAL";

		public static bool ConfirmFillOriginal
		{
			get => PlayerPrefs.GetInt(PrefConfirmFillOriginal, 1) == 1;
			set => SetFlag(PrefConfirmFillOriginal, value);
		}

		public static bool OriginalMember => PlayerPrefs.GetInt(PrefOriginal, 1) == 1;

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
