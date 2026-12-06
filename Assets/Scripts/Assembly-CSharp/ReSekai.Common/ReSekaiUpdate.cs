using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace ReSekai
{
	/// <summary>
	/// Looks for a newer release of this app (latest release of StarMoe-org/&lt;product&gt; on GitHub) when a start screen
	/// opens, at most once a day and only while the user leaves it on. The answer is kept, so the notice also shows
	/// offline. One plain GET that carries nothing about the user; no answer (no network, GitHub unreachable) means no notice.
	/// </summary>
	public static class ReSekaiUpdate
	{
		public enum State
		{
			/// <summary>Not checked since the app started (what the last check found still counts).</summary>
			Idle,
			Checking,
			Failed,
			Done
		}

		private const string Owner = "StarMoe-org";
		private const string PrefAuto = "RESEKAI_UPDATE_AUTO";
		private const string PrefChecked = "RESEKAI_UPDATE_CHECKED";
		private const string PrefLatest = "RESEKAI_UPDATE_LATEST";
		private const string PrefPage = "RESEKAI_UPDATE_PAGE";
		private const long DaySeconds = 24 * 60 * 60;

		public static State Current { get; private set; }

		/// <summary>Version of the newest release seen, e.g. 2.3.1; empty before the first answer.</summary>
		public static string Latest => PlayerPrefs.GetString(PrefLatest, string.Empty);

		/// <summary>That release's page, where the downloads are.</summary>
		public static string Page => PlayerPrefs.GetString(PrefPage, $"https://github.com/{Owner}/{ReSekaiApp.Product}/releases/latest");

		/// <summary>The newest release seen is newer than this app.</summary>
		public static bool Newer => Compare(Latest, Application.version) > 0;

		/// <summary>Check by itself when a start screen opens (on by default).</summary>
		public static bool Auto
		{
			get => PlayerPrefs.GetInt(PrefAuto, 1) != 0;
			set
			{
				PlayerPrefs.SetInt(PrefAuto, value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		/// <summary>Checks when the user leaves it on and the last answer is a day old.</summary>
		public static void CheckIfDue()
		{
			// The page is always the published version.
			if (ReSekaiWeb.Active) return;
			long.TryParse(PlayerPrefs.GetString(PrefChecked, "0"), out long last);
			if (Auto && Current == State.Idle && DateTimeOffset.UtcNow.ToUnixTimeSeconds() - last >= DaySeconds) Check().Forget();
		}

		public static async UniTaskVoid Check()
		{
			if (Current == State.Checking) return;
			Current = State.Checking;
			try
			{
				using (UnityWebRequest req = UnityWebRequest.Get($"https://api.github.com/repos/{Owner}/{ReSekaiApp.Product}/releases/latest"))
				{
					req.timeout = 5;
					req.SetRequestHeader("Accept", "application/vnd.github+json");
					req.SetRequestHeader("User-Agent", ReSekaiApp.Product + "/" + Application.version);
					try
					{
						await req.SendWebRequest();
					}
					catch (UnityWebRequestException)
					{
						// The result below says what went wrong.
					}
					if (req.result != UnityWebRequest.Result.Success) throw new Exception(req.error);
					JObject release = JObject.Parse(req.downloadHandler.text);
					string tag = ((string)release["tag_name"] ?? string.Empty).TrimStart('v', 'V');
					if (tag.Length == 0) throw new Exception("no tag_name");
					PlayerPrefs.SetString(PrefLatest, tag);
					PlayerPrefs.SetString(PrefPage, (string)release["html_url"] ?? Page);
					PlayerPrefs.SetString(PrefChecked, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());
					PlayerPrefs.Save();
				}
				Current = State.Done;
			}
			catch (Exception ex)
			{
				Debug.Log("[ReSekaiUpdate] check failed: " + ex.Message);
				Current = State.Failed;
			}
		}

		/// <summary>One line for the settings page.</summary>
		public static string Describe()
		{
			if (Current == State.Checking) return "正在检查…";
			if (Newer) return $"有新版本 {Latest}，在发布页下载。" + (Application.platform == RuntimePlatform.Android ? "安卓版直接覆盖安装，数据保留。" : string.Empty);
			if (Current == State.Failed) return "检查失败：连不上 GitHub，稍后再试。";
			return Latest.Length > 0 ? "已是最新版本。" : "还没有检查过。";
		}

		/// <summary>For the remote control's status.</summary>
		public static JObject ToJson() => new JObject
		{
			["current"] = Application.version, ["latest"] = Latest, ["newer"] = Newer, ["page"] = Page,
			["state"] = Current.ToString().ToLowerInvariant(), ["auto"] = Auto
		};

		/// <summary>Compares dotted version numbers part by part (a missing part is 0); one that doesn't parse is older.</summary>
		public static int Compare(string a, string b)
		{
			int[] x = Parse(a), y = Parse(b);
			if (x == null || y == null) return x == null ? (y == null ? 0 : -1) : 1;
			for (int i = 0; i < Math.Max(x.Length, y.Length); i++)
			{
				int d = (i < x.Length ? x[i] : 0).CompareTo(i < y.Length ? y[i] : 0);
				if (d != 0) return d;
			}
			return 0;
		}

		private static int[] Parse(string version)
		{
			if (string.IsNullOrEmpty(version)) return null;
			string[] parts = version.Split('.');
			var numbers = new int[parts.Length];
			for (int i = 0; i < parts.Length; i++)
			{
				if (!int.TryParse(parts[i], out numbers[i])) return null;
			}
			return numbers;
		}
	}
}
