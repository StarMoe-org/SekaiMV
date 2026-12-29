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
		public static async UniTask<List<string>> SongAsync(int musicId, IReadOnlyList<int> vocalIds, bool originalMember, Func<List<string>, UniTask> fetch, CancellationToken ct)
		{
			if (M.GetMasterMusicAll(musicId) == null || vocalIds.Count == 0) throw new ArgumentException($"没有编号为 {musicId} 的歌曲");
			bool film = MVServers.IsSong(musicId);
			if (!film && M.GetMasterMusicAll(musicId).music?.Categories?.Contains(MusicCategory.mv) != true) throw new ArgumentException("这首歌没有 3D MV");
			if (film)
			{
				// Another region's song: the film, the song and what the game's live scene loads for any of them.
				MusicVideoLiveBootData movie = Boot(musicId, vocalIds[0], originalMember: true);
				var files = new HashSet<string>(BootAssetUtility.GetPreDownloadAssetBundleNameList(movie)) { AssetBundleNames.MENU_SE_NAME };
				files.UnionWith(BootAssetUtility.GetDownloadAssetBundleNameList(movie));
				foreach (int id in vocalIds)
				{
					MasterMusicVocal vocal = M.GetMasterMusicVocal(id);
					if (vocal != null) files.Add(AssetBundleNames.GetLiveMusicName(vocal.assetbundleName));
				}
				files.RemoveWhere(string.IsNullOrEmpty);
				return files.ToList();
			}
			string data = AssetBundleNames.GetMusicVideoDataBundleName(musicId);
			await fetch(new List<string> { data });
			ct.ThrowIfCancellationRequested();
			MusicVideoLiveBootData boot = Boot(musicId, vocalIds[0], originalMember);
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
		private static MusicVideoLiveBootData Boot(int musicId, int vocalId, bool originalMember)
		{
			var boot = new MusicVideoLiveBootData(musicId, MusicDifficulty.easy.ToString().ToLower(), vocalId, true, MVDeck.Is6MemberMv(musicId));
			boot.SetLiveMode(MVLaunch.ModeOf(musicId));
			boot.LiveEventData = new LiveEventData();
			boot.LivePlayMode = LivePlayMode.MusicVideo;
			boot.LiveModelData = originalMember ? new LiveModelData(isOriginalMember: true) : new LiveModelData(MVDeck.ModelsFor(musicId));
			return boot;
		}
	}
}
