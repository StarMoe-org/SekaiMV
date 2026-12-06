using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;





using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Scripting;

namespace Sekai
{
	public class OutGameController : SceneEntryPoint
	{
		public enum OutGameBgmType
		{
			Area,
			LiveResult,
			Gacha,
			GachaFirstHalf,
			GachaLatterHalf,
			MultiLiveMatching,
			LoginBonus,
			CustomProfile,
			RankLiveTop,
			RankLiveFixMatch,
			Gacha3rd,
			MusicScoreMaker
		}

		

		

		private static OutGameController instance;

		private OutGameBGMController menuBGMController;

		private MusicViewDataCache musicViewDataCache = new MusicViewDataCache();

		private bool isVirtualLiveOpen;

		public global::System.Action OnApplyOption;

		public const float FADE_TIME = 1f;

		private global::UnityEngine.Rendering.Universal.MsaaQuality[] array = new global::UnityEngine.Rendering.Universal.MsaaQuality[4]
		{
			global::UnityEngine.Rendering.Universal.MsaaQuality.Disabled,
			global::UnityEngine.Rendering.Universal.MsaaQuality._2x,
			global::UnityEngine.Rendering.Universal.MsaaQuality._4x,
			global::UnityEngine.Rendering.Universal.MsaaQuality._8x
		};

		private int index;

		public OutGameBGMController BGMController => menuBGMController;

		public MusicViewDataCache MusicViewData => musicViewDataCache;

		public static OutGameBootData BootData { get; set; }

		public static OutGameController Instance => instance;

		public ApplicationLocalSettings LocalSettings { get; set; }

		public string AreaBgmName { get; set; }

		public global::System.Action OnReadyOutGameEvent { get; set; }

		public global::System.Action OnStartedOutGameEvent { get; set; }

		public string lastBgmBundleName { get; private set; }

		protected override void Awake()
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "アウトゲームへ遷移しました");
			base.Awake();
			global::CP.FramerateUtility.SetFrameRate(60);
			global::ReSekai.ReSekaiWeb.SetGCMode(global::UnityEngine.Scripting.GarbageCollector.Mode.Enabled);
			AreaBgmName = "BGM_AREA_2";
			menuBGMController = new OutGameBGMController();
			instance = this;
			if (BootData == null)
			{
				BootData = new OutGameBootData();
			}
			// SekaiMV (as SekaiCP): the start panel has already set up the bundle manager (manifest, download address, cookie).
			
			
			
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateUserMusic += OnUpdateUserMusic;
			SoundUtility.SetupGlobalSeSettings(GlobalSeSettings.Normal);
		}

		protected override void Start()
		{
			LocalSettings = ApplicationLocalSettings.LoadFromStorage();
			ApplicationLocalSettings applicationLocalSettings = LocalSettings;
			if (applicationLocalSettings.SystemVolume == null)
			{
				applicationLocalSettings.SystemVolume = applicationLocalSettings.SetupSystemVolume();
			}
			SoundManager soundManager = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			VolumeSettingData systemVolume = LocalSettings.SystemVolume;
			soundManager.SetupVolume(1f, systemVolume.Bgm, systemVolume.Se, systemVolume.Voice);
			ScreenManager.Instance.SetupBgmPlayer(new OutGameBgmPlayer());
			ScreenManager.Instance.SetupLayerBackgroundChanger(new OutGameBackgroundPlayer());
			PlayBgmBeforeLoading();
			global::UnityEngine.Camera camera = ScreenManager.Instance.CreateEmptyBaseCamera();
			ScreenManager.Instance.FadeIn(0f, 0f);
			ScreenManager.Instance.AddScreen(MenuScreenType.TouchEffect);
			
			OutGameBootData outGameBootData = BootData;
			if (outGameBootData.IsDownloadStartApp)
			{
				
			}
			else
			{
				switch (outGameBootData.BootScreenType)
				{
				case MenuScreenType.RankLiveResult:
					
					
					break;
				case MenuScreenType.MultiLiveResult:
				case MenuScreenType.CheerfulCarnivalResult:
					
					
					break;
				default:
					
					break;
				case MenuScreenType.FreeLiveResult:
				case MenuScreenType.ChallengeLiveResult:
					
					
					break;
				}
			}
			
			
			// SekaiMV (as SekaiCP): no server; everything is local or downloaded on demand.
			ProcessAfterDownload();
			musicViewDataCache.CreateCacheAsync().Forget();
		}

		private void OnDestroy()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateUserMusic -= OnUpdateUserMusic;
			musicViewDataCache.Dispose();
			instance = null;
		}

		private void OnFinishOutGameStartSystemAPI(APICore<EmptyRequest, SystemResponse> apiCore)
		{
			if (BootData.IsDownloadStartApp)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.DownloadResourceList(OnFinishDownloadResourceList);
			}
			else
			{
				ProcessAfterDownload();
			}
		}

		private void OnFishModuleMaintenanceAPI(APICore<EmptyRequest, ModuleMaintenanceResponse> apiCore)
		{
			isVirtualLiveOpen = false;
			if (apiCore.Result.State == APIState.SuccessComplete)
			{
				isVirtualLiveOpen = (byte)(sbyte)((apiCore.Response.isOngoing ? 1u : 0u) ^ 1u) != 0;
			}
		}

		private void OnFinishDownloadResourceList(global::CP.HttpResult httpResult)
		{
			if (httpResult.HttpStatus == global::CP.HttpResult.Status.Success)
			{
				DownloadStartApp().Forget();
				return;
			}
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_ERROR_TO_TITLE", "WORD_OK", () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}, DisplayLayerType.Layer_Overlay);
		}

		private bool IsTutorialDL()
		{
			
			return false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask DownloadStartApp()
		{
			
			global::System.Collections.Generic.List<string> categories = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<string> addBundleList = new global::System.Collections.Generic.List<string>();
			string messageKey;
			if (IsTutorialDL())
			{
				categories.Add("Tutorial");
				messageKey = "MSG_DOWNLOAD_TUTORIAL_SIZE";
			}
			else
			{
				categories.Add("StartApp");
				categories.Add("Tutorial");
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				if (applicationLocalSettings.IsAdditionalVoice)
				{
					categories.Add(AssetBundleCategory.AdditionalVoice.ToString());
				}
				if (!applicationLocalSettings.IsMysekaiVoice)
				{
					messageKey = "MSG_DOWNLOAD_CONFIRM_SIZE";
				}
				else
				{
					categories.Add(AssetBundleCategory.MysekaiVoice.ToString());
					messageKey = "MSG_DOWNLOAD_CONFIRM_SIZE";
				}
			}
			
			
			{
				
				
				
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitCategoryDownloadInfo(categories, addBundleList) >= 1)
			{
				
				if (BootData.IsConfirmDownload)
				{
					ScreenManager.Instance.Show2ButtonDialog<AdditionalDownloadConfirmDialog>(DialogType.AdditionalDownloadConfirmDialog, () =>
					{
						OutGameController outGameController = this;
						
						
					}, () =>
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
					}, DisplayLayerType.Layer_Loading, DialogSize.Manual, allowCloseExternal: false).Setup(global::System.Math.Round(global::System.Math.Ceiling((double)global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero).ToString(), messageKey, addBackKeyEvent: true);
				}
				else
				{
					
					
				}
				BootData.IsConfirmDownload = false;
			}
			else
			{
				BootData.IsDownloadStartApp = false;
				ProcessAfterDownload();
			}
		}

		private void OnFinishDownload(AssetBundleManager.DownloadInfo info)
		{
			BootData.IsDownloadStartApp = false;
			ProcessAfterDownload();
		}

		private void OnErrorDownload(AssetBundleManager.DownloadInfo info)
		{
			UIUtility.ShowDownloadErrorDialog(info, () =>
			{
				info.ErrorAction = AssetBundleManager.DownloadErrorAction.Cancel;
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StopDownloadCoroutine();
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			});
		}

		private void ProcessAfterDownload()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.FontAssetManager>.Instance.SetupOnDemandFontAsset();
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("ui/smartphone");
			if (BootData.BootScreenType == MenuScreenType.Home)
			{
				DeleteMusicVocalAssets(UpdateAllClientMeta).Forget();
				return;
			}
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle("sound/menu/menu_common"))
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle("sound/menu/menu_common");
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.AddUnloadIgnoreSoundBundle("sound/menu/menu_common");
			CreateScreen();
		}

		private void UpdateAllClientMeta()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleMetaManager>.Instance.StartUpdateAllClientMeta(global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetClientBundleNameList(), () =>
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle("sound/menu/menu_common"))
				{
					bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle("sound/menu/menu_common");
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.AddUnloadIgnoreSoundBundle("sound/menu/menu_common");
				CreateScreen();
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask DeleteMusicVocalAssets(global::System.Action onFinish)
		{
			MusicCacheSettingDataModel musicCacheSetting = new MusicCacheSettingDataModel();
			if (musicCacheSetting.Exists)
			{
				onFinish?.Invoke();
				return;
			}
			CacheMusicVocalAssetDeleter cacheController = new CacheMusicVocalAssetDeleter(musicCacheSetting, new ClientConfigMusicCacheNumModel(), 3);
			
			MasterMusicVocal[] deleteTargetMusicVocals = cacheController.DeleteTargetMusicVocals;
			
			await cacheController.DeleteExtraMusicVocalAssetBundle(this.GetCancellationTokenOnDestroy(), (int deletedAssetBundleCount) =>
			{
				
			});
			MusicCacheSettingData.SaveToStorage(musicCacheSetting.CacheNumType, cacheController.CacheTargetMusicVocalIds);
			ScreenManager.Instance.ReleaseAssetRemovingScreen(this);
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => ScreenManager.Instance.IsActiveScreen(MenuScreenType.AssetRemoving));
			
			onFinish?.Invoke();
		}

		private void CreateScreen()
		{
			// SekaiMV: no home screen. The start panel's request runs here: play the MV, the costume screen of a slot,
			// or (back from the MV) return to the panel.
			global::Sekai.MVPlayer.MVLaunch.OnOutGameReady();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> SuperVirtualLiveComeBackProcess()
		{
			
			bool result;
			
			
			result = false;
			return result;
		}

		private void VirtualLiveComeBackForceComplete()
		{
			
		}

		private void SuperVirtualLiveComeBackForceComplete()
		{
			
		}

		private async global::Cysharp.Threading.Tasks.UniTask CreateScreenCore()
		{
			try
			{
				
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			{
				ScreenManager.Instance.AddScreen(MenuScreenType.Area);
				ScreenManager.Instance.AddScreen(MenuScreenType.Header);
			}
			switch (BootData.BootScreenType)
			{
			case MenuScreenType.FreeLiveResult:
			case MenuScreenType.MultiLiveResult:
			case MenuScreenType.CheerfulCarnivalResult:
			case MenuScreenType.RankLiveResult:
				instance.PlayBgm(OutGameBgmType.LiveResult);
				break;
			}
			
			if (BootData.BootScreenType != MenuScreenType.Home)
			{
				
				
			}
			MenuScreenType bootScreenType = BootData.BootScreenType;
			if (bootScreenType > MenuScreenType.Blank)
			{
				if (bootScreenType != MenuScreenType.CheerfulCarnivalResult && bootScreenType != MenuScreenType.RankLiveResult && bootScreenType != MenuScreenType.MusicScoreMakerCreated)
				{
					goto IL_0b13;
				}
			}
			else if ((uint)(bootScreenType + -28) > 37u || (((1L << (int)(bootScreenType + -28)) & 1L) | (long)((((ulong)(1L << (int)(bootScreenType + -28)) >> 24) & 1L) << 24) | (long)((((ulong)(1L << (int)(bootScreenType + -28)) >> 37) & 1L) << 37)) == 0L)
			{
				goto IL_0b13;
			}
			IL_0b27:
			if (BootData.BootScreenType == MenuScreenType.EventStorySelect)
			{
				ScreenManager.Instance.ClearScreenStack();
				ScreenManager.Instance.PushScreenStack(MenuScreenType.Home);
				ScreenManager.Instance.PushScreenStack(MenuScreenType.StoryCategorySelect);
				ScreenManager.Instance.PushScreenStack(MenuScreenType.ArchiveEventSelect);
			}
			if (BootData.BootScreenType == MenuScreenType.CheerfulCarnivalTop)
			{
				ScreenManager.Instance.ClearScreenStack();
				ScreenManager.Instance.PushScreenStack(MenuScreenType.Home);
			}
			if (BootData.BootScreenType == MenuScreenType.MusicVideoSelect)
			{
				ScreenManager.Instance.ClearScreenStack();
				ScreenManager.Instance.PushScreenStack(MenuScreenType.Home);
				ScreenManager.Instance.PushScreenStack(MenuScreenType.LiveTop);
			}
			if (BootData.BootScreenType == MenuScreenType.Inventory)
			{
				ScreenManager.Instance.ClearScreenStack();
				ScreenManager.Instance.PushScreenStack(MenuScreenType.Home);
			}
			if (BootData.BootScreenType == MenuScreenType.MusicScoreMakerTop)
			{
				StackForMusicScoreMakerTop();
			}
			if (BootData.BootScreenType == MenuScreenType.MusicScoreMakerCreate)
			{
				this.StackForMusicScoreMakerCreate();
			}
			if (BootData.BootScreenType == MenuScreenType.MusicScoreMakerCreated)
			{
				this.StackForMusicScoreMakerCreated();
			}
			OutGameBootData outGameBootData = BootData;
			if (outGameBootData.BootScreenType == MenuScreenType.EventStorySelect)
			{
				
				
				
				
			}
			else if (outGameBootData.BootScreenType == MenuScreenType.Inventory)
			{
				
				
			}
			else {
				ScreenManager.Instance.ChangeUIScreen(BootData.BootScreenType);
			}
			ScreenManager.Instance.ReleaseLoadingScreen(this);
			
			CommunityReportUtility.UpdateReportedUserIdCache();
			MVCacheSettingData mVCacheSettingDataConfig = ApplicationLocalSettings.LoadFromStorage().MVCacheSettingDataConfig;
			bool initializedMVCache = mVCacheSettingDataConfig != null;
			await MVSaveSettingUtility.UpdateMVCache(MusicCategory.mv, mVCacheSettingDataConfig != null);
			await MVSaveSettingUtility.UpdateMVCache(MusicCategory.mv_2d, initializedMVCache);
			await MVSaveSettingUtility.UpdateMVCache(MusicCategory.original, initializedMVCache);
			MusicCacheSettingDataModel musicCacheSetting = new MusicCacheSettingDataModel();
			CacheMusicVocalAssetDeleter cacheMusicVocalAssetDeleter = new CacheMusicVocalAssetDeleter(musicCacheSetting, new ClientConfigMusicCacheNumModel());
			if (musicCacheSetting.CacheNumType != MusicCacheNumType.MusicsAll)
			{
				await cacheMusicVocalAssetDeleter.DeleteExtraMusicVocalAssetBundle(this.GetCancellationTokenOnDestroy(), null);
				MusicCacheSettingData.SaveToStorage(musicCacheSetting.CacheNumType, cacheMusicVocalAssetDeleter.CacheTargetMusicVocalIds);
			}
			return;
			IL_0b13:
			PlayBgm(OutGameBgmType.Area);
			goto IL_0b27;
		}

		private void StackForMusicScoreMakerTop()
		{
			ScreenManager.Instance.ClearScreenStack();
			ScreenManager.Instance.PushScreenStack(MenuScreenType.Home);
			ScreenManager.Instance.PushScreenStack(MenuScreenType.LiveTop);
		}

		private void StackForMusicScoreMakerCreate()
		{
			StackForMusicScoreMakerTop();
			ScreenManager.Instance.PushScreenStack(MenuScreenType.MusicScoreMakerTop);
		}

		private void StackForMusicScoreMakerCreated()
		{
			StackForMusicScoreMakerTop();
			ScreenManager.Instance.PushScreenStack(MenuScreenType.MusicScoreMakerTop);
		}

		private void OnReadyOutGame()
		{
			OnReadyOutGameEvent?.Invoke();
			if (LiveTransitioner.Exists)
			{
				LiveTransitioner.Instance.Finish();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.SendParam();
			global::CP.DelayCall.Reserve(1f, OnStartedOutGame);
		}

		private void OnStartedOutGame()
		{
			OnStartedOutGameEvent?.Invoke();
			BootData.IsCameFromTitle = false;
		}

		protected override void ExitScene()
		{
			base.ExitScene();
			
			SceneManager.Scene nextScene = global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene;
			if (nextScene != SceneManager.Scene.VirtualLiveLobby && nextScene != SceneManager.Scene.MusicScoreMaker)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(0.25f);
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				if (applicationLocalSettings.SystemVolume == null)
				{
					applicationLocalSettings.SystemVolume = applicationLocalSettings.SetupSystemVolume();
				}
				SoundManager soundManager = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				VolumeSettingData systemVolume = applicationLocalSettings.SystemVolume;
				soundManager.SetupVolume(1f, systemVolume.Bgm, systemVolume.Se, systemVolume.Voice);
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.NextScene == SceneManager.Scene.VirtualLiveLobby)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.AddUnloadIgnoreSoundBundle(lastBgmBundleName);
			}
			menuBGMController.UnloadAll();
		}

		private void PlayBgmBeforeLoading()
		{
			if (BootData.BootScreenType == MenuScreenType.MusicScoreMakerCreated)
			{
				PlayBgm(OutGameBgmType.MusicScoreMaker);
			}
		}

		public void PlayBgm(OutGameBgmType type)
		{
			string currentBGMName = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMName();
			if ((uint)type <= 11u)
			{
				string menuBGMName;
				string bgmName;
				switch (type)
				{
				case OutGameBgmType.MusicScoreMaker:
					menuBGMName = AssetBundleNames.GetMenuBGMName("bgm_score_maker");
					bgmName = "BGM_SCORE_MAKER";
					goto IL_0203;
				case OutGameBgmType.Gacha3rd:
					menuBGMName = AssetBundleNames.GetMenuBGMName("gacha_3rd");
					bgmName = "BGM_GACHA_SCENE_3RD_ANV";
					goto IL_0203;
				case OutGameBgmType.RankLiveFixMatch:
					menuBGMName = AssetBundleNames.GetMenuBGMName("bgm_rank_matching");
					bgmName = "BGM_RANK_MATCHING";
					goto IL_0203;
				case OutGameBgmType.RankLiveTop:
					menuBGMName = AssetBundleNames.GetMenuBGMName("rank_live");
					bgmName = "BGM_RANK_TOP";
					goto IL_0203;
				case OutGameBgmType.CustomProfile:
					menuBGMName = AssetBundleNames.GetMenuBGMName("custom_profile");
					bgmName = "BGM_CUSTOM";
					goto IL_0203;
				case OutGameBgmType.LoginBonus:
					menuBGMName = AssetBundleNames.GetMenuBGMName("login_bonus");
					bgmName = "BGM_LOGIN_BONUS";
					goto IL_0203;
				case OutGameBgmType.MultiLiveMatching:
					menuBGMName = AssetBundleNames.GetMenuBGMName("multi_live");
					bgmName = "BGM_MULTI_LIVE";
					goto IL_0203;
				case OutGameBgmType.GachaLatterHalf:
					menuBGMName = AssetBundleNames.GetMenuBGMName("gacha_scene");
					bgmName = "BGM_GACHA2";
					goto IL_0203;
				case OutGameBgmType.GachaFirstHalf:
					menuBGMName = AssetBundleNames.GetMenuBGMName("gacha_scene");
					bgmName = "BGM_GACHA1";
					goto IL_0203;
				case OutGameBgmType.Gacha:
					menuBGMName = AssetBundleNames.GetMenuBGMName("gacha");
					bgmName = "BGM_GACHA";
					goto IL_0203;
				case OutGameBgmType.LiveResult:
					menuBGMName = AssetBundleNames.GetMenuBGMName("live_result");
					bgmName = "BGM_LIVE_RESULT_2";
					goto IL_0203;
				default:
					{
						
						
						break;
					}
					IL_0203:
					PlayMenuBGM(menuBGMName, bgmName);
					break;
				}
			}
			else
			{
				
				
			}
			MasterLimitedTitleScreen limitedTitle = null;
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TryGetTemporaryCache<MasterLimitedTitleScreen>(TemporaryCacheKey.LIMITED_TITLE_DISPLAY_DATA, out limitedTitle);
			MasterLimitedTitleScreen masterLimitedTitleScreen = limitedTitle;
			global::System.Action callback;
			if (masterLimitedTitleScreen != null)
			{
				if (!(currentBGMName == masterLimitedTitleScreen.bgmAssetbundleName))
				{
					return;
				}
				callback = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(limitedTitle.bgmAssetbundleName);
				};
			}
			else
			{
				if (!(currentBGMName == "BGM_TITLE_2026"))
				{
					return;
				}
				callback = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Unload("BGM_TITLE_2026");
				};
			}
			global::CP.SystemUtility.DelayCall(this, callback, 0.35f);
		}

		public void PlayAreaBGM(int areaId, MasterAreaPlaylist playlist)
		{
			string text = string.Empty;
			if (SpecialSeasonUtility.ExistsSpecialSeasonArea(areaId, SpecialSeasonAreaUseType.bgm))
			{
				MasterSpecialSeasonArea specialSeasonArea = SpecialSeasonUtility.GetSpecialSeasonArea(areaId, SpecialSeasonAreaUseType.bgm);
				if (specialSeasonArea != null)
				{
					text = AssetBundleNames.GetAreaBGMName(specialSeasonArea.assetbundleName);
					AreaBgmName = specialSeasonArea.fileName;
					menuBGMController.LoadAndPlay(text, AreaBgmName, isFadeLoop: false);
				}
			}
			else
			{
				(string, string) areaBgmInfo = AreaUtility.GetAreaBgmInfo(areaId, playlist);
				if (!string.IsNullOrEmpty(areaBgmInfo.Item1))
				{
					if (string.IsNullOrEmpty(areaBgmInfo.Item2))
					{
						text = AssetBundleNames.GetAreaBGMName("normal_area");
						AreaBgmName = "BGM_AREA_2";
					}
					else
					{
						text = AssetBundleNames.GetAreaBGMName(areaBgmInfo.Item1);
						AreaBgmName = areaBgmInfo.Item2;
					}
				}
				else
				{
					text = AssetBundleNames.GetAreaBGMName("normal_area");
					AreaBgmName = "BGM_AREA_2";
				}
				menuBGMController.LoadAndPlay(text, AreaBgmName, isFadeLoop: false);
			}
			lastBgmBundleName = text;
		}

		public void PlayMenuBGM(string bundleName, string bgmName)
		{
			menuBGMController.LoadAndPlay(bundleName, bgmName, isFadeLoop: false);
			lastBgmBundleName = bundleName;
		}

		private void OnUpdateUserMusic()
		{
			musicViewDataCache.CreateCacheAsync().Forget();
		}

		public void SetupBeatSync()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMName() == "BGM_AREA_2")
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StartBPMHandling(160);
			}
		}

		public void OnApplicationPause(bool pause)
		{
			SoundManager soundManager = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			if (pause)
			{
				soundManager.Pause();
				return;
			}
			soundManager.Resume();
			ExecuteSystemAPI(null);
		}

		private void ExecuteSystemAPI(APICore<EmptyRequest, SystemResponse>.OnAPIEventHandler onFinished)
		{
			
			
		}
	}
}
