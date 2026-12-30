using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using Debug = UnityEngine.Debug;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// SekaiMV's part of the shared sync (<see cref="ReSekaiSync"/>): which master tables it reads and how they become
	/// the game's master data.
	/// </summary>
	public static class MVCdn
	{
		/// <summary>
		/// Large tables the MV player never reads; they stay empty to keep the first sync small.
		/// (SekaiCP's list minus the costume tables: costume3ds, costume3dModels, costume3dModelDefaultHairs and
		/// costume3dModelNotAvailablePatterns are read by the costume screen and the MV-only deck.)
		/// </summary>
		public static readonly HashSet<string> SkipTables = new HashSet<string>
		{
			"gachas", "resourceBoxes", "costume3dShopItems", "virtualLives", "bondsRewards",
			"ingameCutinCharacters", "liveMissions", "characterArchiveVoices",
			"systemLive2ds", "mysekaiCharacterTalks", "materialExchangeSummaries",
			"gachaCeilExchangeSummaries", "eventExchangeSummaries", "mysekaiCharacterTalkTweets", "shopItems",
			"panelMissionCampaigns", "mysekaiCharacterTalkPreActions", "characterArchiveMysekaiCharacterTalkGroups",
			"mysekaiBlueprintMysekaiMaterialCosts", "materialExchanges"
		};

		private static readonly ReSekaiSyncApp App = new ReSekaiSyncApp
		{
			Tag = "MVCdn",
			Tables = MasterTables,
			SkipTables = SkipTables,
			PackName = "_master-mv.msgpack",
			// MVMock reads character3ds.json itself (the default costumes).
			KeepJsonOnPage = new[] { "character3ds" },
			ReloadAfterPagePack = true,
			LoadMaster = LoadMasterAsync,
			SetCookie = cookie => CP.SingletonMonoBehaviour<UserAccountManager>.Instance.SignedCookieSignature = cookie
		};

		public static bool IsReady => ReSekaiSync.IsReady;

		public static ReSekaiSync.VersionInfo Last => ReSekaiSync.Last;

		public static string MasterDir(string dataVersion) => ReSekaiSync.MasterDir(dataVersion);

		/// <summary>Master table names: the msgpack keys of SuiteMaster's fields.</summary>
		public static List<string> MasterTables()
		{
			var names = new List<string>();
			foreach (FieldInfo f in typeof(SuiteMaster).GetFields(BindingFlags.Public | BindingFlags.Instance))
			{
				var key = f.GetCustomAttribute<MessagePack.KeyAttribute>();
				string n = key?.StringKey ?? f.Name;
				if (!string.IsNullOrEmpty(n) && f.FieldType.IsArray) names.Add(n);
			}
			return names;
		}

		/// <summary>What the last sync left on disk; no network.</summary>
		public static UniTask<bool> LoadCachedAsync(Action<string> onStatus = null) => ReSekaiSync.LoadCachedAsync(App, onStatus);

		public static UniTask<bool> SyncAsync(bool force, Action<string> onStatus, CancellationToken ct) => ReSekaiSync.SyncAsync(App, force, onStatus, ct);

		public static List<string> GetMissingBundles(List<string> bundleNames) => ReSekaiSync.GetMissingBundles(bundleNames);

		private static bool downloading;

		/// <summary>
		/// One list at a time: the game's downloader drops the list it is on when it gets another one, and whoever waited for
		/// the first (a jacket, a 试听) would never hear that it ended.
		/// </summary>
		public static async UniTask DownloadBundlesAsync(List<string> needed, Action<string, float> onProgress, CancellationToken ct)
		{
			if (needed.Count == 0) return;
			await DownloadsDoneAsync(ct);
			if (Closed) throw new OperationCanceledException();
			downloading = true;
			try
			{
				await ReSekaiSync.DownloadBundlesAsync(needed, onProgress, ct);
			}
			finally
			{
				downloading = false;
			}
		}

		/// <summary>When no download of this class runs: before the game's own scenes start theirs.</summary>
		public static async UniTask DownloadsDoneAsync(CancellationToken ct)
		{
			while (downloading) await UniTask.Yield(PlayerLoopTiming.Update, ct);
		}

		public static bool Downloading => downloading;

		/// <summary>
		/// The page is being left: nothing of its own starts any more. The game's downloader has one list and one count, so
		/// a file still coming for the page would be counted into the MV's list, which then never ends.
		/// </summary>
		public static bool Closed { get; set; }

		public static List<string> GetStoragePaths(List<string> bundleNames) => ReSekaiSync.GetStoragePaths(bundleNames);

		private static async UniTask LoadMasterAsync(string dir, string dataVersion, Action<string> onStatus, CancellationToken ct)
		{
			SuiteMaster suite = await ReSekaiSync.ReadMasterAsync(App, dir, bytes => CP.BinarySerializer.Deserialize<SuiteMaster>(bytes), onStatus, ct);
			var update = Stopwatch.StartNew();
			CP.SingletonMonoBehaviour<MasterDataManager>.Instance.UpdateMasterData(suite, dataVersion);
			MVServers.Forget();
			Debug.Log($"[MVCdn] master data set up in {update.ElapsedMilliseconds} ms");
		}
	}
}
