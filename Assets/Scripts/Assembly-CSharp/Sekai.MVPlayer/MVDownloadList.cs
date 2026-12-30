using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Core;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The files an MV needs, worked out on the list page: the same steps and the same functions as the game's loading
	/// screen (ScreenLayerLiveLoading.StartDownloadAsync, StartMainDownload), without starting anything.
	/// </summary>
	public static class MVDownloadList
	{
		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		/// <summary>
		/// True while a list is made: MVStage.Arrange then leaves the slots alone (it lays them for the song that loads,
		/// and here that is another one than the page shows).
		/// </summary>
		public static bool Listing { get; private set; }

		/// <summary>
		/// The bundles of a song (without their dependencies, which the caller adds as for every other list).
		/// <paramref name="fetch"/> downloads the few KB that say what the rest is.
		/// </summary>
		public static async UniTask<List<string>> SongAsync(int musicId, MVKind kind, IReadOnlyList<int> vocalIds, bool originalMember, Func<List<string>, UniTask> fetch, CancellationToken ct)
		{
			if (M.GetMasterMusicAll(musicId) == null || vocalIds.Count == 0) throw new ArgumentException($"没有编号为 {musicId} 的歌曲");
			if (!MVCatalog.Has(musicId, kind)) throw new ArgumentException($"这首歌没有 {MVCatalog.NameOf(kind)}");
			if (kind != MVKind.Stage)
			{
				// The film, the song and what the game's live scene loads for any of them.
				var files = new HashSet<string> { AssetBundleNames.MENU_SE_NAME };
				foreach (int id in vocalIds)
				{
					// A version of the song can have a film of its own.
					MusicVideoLiveBootData movie = Boot(musicId, kind, id, originalMember: true);
					files.UnionWith(BootAssetUtility.GetPreDownloadAssetBundleNameList(movie));
					files.UnionWith(BootAssetUtility.GetDownloadAssetBundleNameList(movie));
					MasterMusicVocal vocal = M.GetMasterMusicVocal(id);
					if (vocal != null) files.Add(AssetBundleNames.GetLiveMusicName(vocal.assetbundleName));
				}
				files.RemoveWhere(string.IsNullOrEmpty);
				return files.ToList();
			}
			string data = AssetBundleNames.GetMusicVideoDataBundleName(musicId);
			await fetch(new List<string> { data });
			ct.ThrowIfCancellationRequested();
			MusicVideoLiveBootData boot = Boot(musicId, kind, vocalIds[0], originalMember);
			// The special cuts have data of their own.
			List<string> cuts = BootAssetUtility.GetPreDownloadAssetBundleNameList(boot);
			await fetch(cuts);
			ct.ThrowIfCancellationRequested();

			int[] children = AssetBundleUtility.LoadAsset<MusicVideoData>(data, "data", disposeAssetBundle: true).CutinInfo.ChildIds;
			CutInControlUtility.SetupCutInFlag(boot, children);
			// The game's menu sounds: the scene loads them on the way to every MV.
			var names = new HashSet<string>(cuts) { data, AssetBundleNames.MENU_SE_NAME };
			Listing = true;
			try
			{
				names.UnionWith(BootAssetUtility.GetDownloadAssetBundleNameList(boot));
			}
			finally
			{
				Listing = false;
			}
			foreach (int id in vocalIds)
			{
				MasterMusicVocal vocal = M.GetMasterMusicVocal(id);
				if (vocal != null) names.Add(AssetBundleNames.GetLiveMusicName(vocal.assetbundleName));
			}
			names.RemoveWhere(string.IsNullOrEmpty);
			return names.ToList();
		}

		/// <summary>What MVLaunch.Play builds, for any song and without touching the slots.</summary>
		private static MusicVideoLiveBootData Boot(int musicId, MVKind kind, int vocalId, bool originalMember)
		{
			var boot = new MusicVideoLiveBootData(musicId, MusicDifficulty.easy.ToString().ToLower(), vocalId, true, MVDeck.Is6MemberMv(musicId));
			boot.SetLiveMode(MVCatalog.ModeOf(kind));
			boot.LiveEventData = new LiveEventData();
			boot.LivePlayMode = LivePlayMode.MusicVideo;
			boot.LiveModelData = originalMember ? new LiveModelData(isOriginalMember: true) : new LiveModelData(MVDeck.ModelsFor(musicId));
			return boot;
		}
	}
}
