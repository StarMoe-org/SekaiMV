using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Core;
using Sekai.Core.Live;
using Sekai.Core.Live.Component;
using Sekai.Core.Rendering;
using Sekai.Core.Setup3DUtility;
using Sekai.Extensions;
using Sekai.Live.Model;
using Sekai.Rendering;
using Sekai.Rendering.Setup3DUtility;
using Sekai.Rendering.Utility.System;
using Sekai.Scripts.Live.CutIn;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

namespace Sekai.Live
{
	public class Background3DView : global::Sekai.Core.Live.LiveViewBase
	{
		public const float TimelineFps = 60f;

		private Background3DPlayer _mainBgPlayer;

		private readonly global::System.Collections.Generic.List<global::Sekai.Live.Background3DPlayer> _cutinBgPlayers = new global::System.Collections.Generic.List<global::Sekai.Live.Background3DPlayer>();

		private global::Sekai.Core.MusicVideoData _mainMVData;

		private global::Sekai.Core.MusicVideoData[] _cutInMVDatas;

		private global::UnityEngine.Playables.PlayableDirector _cutInDirector;

		private global::Sekai.LiveBootDataBase _bootData;

		private string _mainMVBundleName;

		private string[] _cutInMVBundleNames;

		private bool _isCutInSupported;

		public override void Setup(global::Sekai.Core.Live.BaseLiveController baseController)
		{
			SetupForClient(baseController);
			Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.Begin();
			global::Sekai.Core.Setup3DUtility.SetupCameraUtility.SetMainCameraRenderTexture(baseController.BackgroundTexture);
			global::Sekai.LiveBootDataBase bootData = _bootData;
			global::Sekai.LiveCharacterModelData[] cutInMembers = bootData.LiveModelData.CutInMembers;
			bool isCutInSupported = cutInMembers != null && cutInMembers.Length != 0 && global::Sekai.CutInControlUtility.CheckCutInSupported(bootData, _mainMVData.CutinInfo.ChildIds);
			global::Sekai.Core.MusicVideoData mainMVData = _mainMVData;
			_isCutInSupported = isCutInSupported;
			int[] childIds = mainMVData.CutinInfo.ChildIds;
			int num = ((childIds != null) ? ((!childIds.IsNullOrEmpty()) ? (_isCutInSupported ? _mainMVData.CutinInfo.ChildIds.Length : 0) : 0) : 0);
			global::Sekai.Live.Model.MusicVideoModel.CreateInstance(num);
			global::Sekai.Live.Model.MusicVideoModel.Instance.RegisterSetup3DType(global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.MusicVideo);
			_mainBgPlayer = MusicVideoPlayerFactory.CreateMain(transform, _mainMVData);
			if (!_isCutInSupported)
			{
				return;
			}
			_cutInMVDatas = new global::Sekai.Core.MusicVideoData[num];
			_cutInMVBundleNames = new string[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				int musicId = _mainMVData.CutinInfo.ChildIds[(nint)num2];
				_cutInMVBundleNames[(nint)num2] = global::Sekai.AssetBundleNames.GetMusicVideoDataBundleName(musicId);
				string[] cutInMVBundleNames = _cutInMVBundleNames;
				global::Sekai.Core.MusicVideoData[] cutInMVDatas = _cutInMVDatas;
				global::Sekai.Core.MusicVideoData musicVideoData = global::Sekai.AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(cutInMVBundleNames[(nint)num2], "data");
				if (cutInMVDatas == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (musicVideoData is not null)
				{
					object obj = musicVideoData;
					if (((!cutInMVDatas.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				cutInMVDatas[(nint)num2] = musicVideoData;
				Background3DPlayer item = MusicVideoPlayerFactory.CreateCutIn(transform, num3, _cutInMVDatas[(nint)num2]);
				_cutinBgPlayers.Add(item);
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public override void OnLoad()
		{
			base.OnLoad();
			global::Sekai.Core.MusicVideoData mainMVData = _mainMVData;
			if (mainMVData.CameraInfo.UseSubCamera)
			{
				global::Sekai.Core.Setup3DUtility.SetupCameraUtility.CreateSubCameraRenderTexture(width: mainMVData.CameraInfo.SubCameraCustomWidth, height: mainMVData.CameraInfo.SubCameraCustomHeight, resolution: mainMVData.CameraInfo.SubCameraResolution);
			}
			global::CP.GameObjectUtility.ChangeLayer(_mainBgPlayer.gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
			global::Sekai.LiveBootDataBase bootData = _bootData;
			global::Sekai.MVQualityType mVQualityType = bootData.MVQualityType;
			global::UnityEngine.Rendering.Universal.AntialiasingMode antialiasingMode = global::Sekai.AntiAliasingUtility.GetAntialiasingMode(mVQualityType, bootData.LivePlayMode);
			global::Sekai.LiveCharacterModelData[] members = _bootData.LiveModelData.Members;
			Background3DPlayer mainBgPlayer = _mainBgPlayer;
			if (mainBgPlayer is null)
			{
				throw new global::System.NullReferenceException();
			}
			mainBgPlayer.OnLoad(new global::Sekai.Core.RuntimeMusicVideoData
			{
				mvQualityType = mVQualityType,
				antialiasingAntialiasingMode = antialiasingMode,
				cutInOrder = -1,
				Members = members
			}, null);
			global::System.Collections.Generic.List<global::Sekai.Live.Background3DPlayer> cutinBgPlayers = _cutinBgPlayers;
			long num = 0L;
			int num2 = 0;
			while (num < cutinBgPlayers.Count)
			{
				global::Sekai.LiveBootDataBase bootData2 = _bootData;
				global::Sekai.MVQualityType mVQualityType2 = bootData2.MVQualityType;
				global::UnityEngine.Rendering.Universal.AntialiasingMode antialiasingMode2 = global::Sekai.AntiAliasingUtility.GetAntialiasingMode(mVQualityType2, bootData2.LivePlayMode);
				global::Sekai.LiveCharacterModelData[] array = new global::Sekai.LiveCharacterModelData[1];
				global::Sekai.LiveCharacterModelData[] cutInMembers = _bootData.LiveModelData.CutInMembers;
				if ((uint)num >= (uint)cutInMembers.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[0] = cutInMembers[(nint)num];
				_cutinBgPlayers[num2].OnLoad(parentMvData: _mainMVData, runtimeMvData: new global::Sekai.Core.RuntimeMusicVideoData
				{
					mvQualityType = mVQualityType2,
					antialiasingAntialiasingMode = antialiasingMode2,
					isCutIn = true,
					cutInOrder = num2,
					Members = array
				});
				cutinBgPlayers = _cutinBgPlayers;
				num++;
				num2++;
			}
			if (_isCutInSupported)
			{
				SetupCutInController();
			}
		}

		private void SetupCutInController()
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("Cutin");
			gameObject.transform.parent = transform;
			gameObject.hideFlags = global::UnityEngine.HideFlags.DontSave;
			_cutInDirector = gameObject.AddComponent<global::UnityEngine.Playables.PlayableDirector>();
			_cutInDirector.playOnAwake = false;
			global::Sekai.Core.Live.Component.CutInController cutInController = gameObject.AddComponent<global::Sekai.Core.Live.Component.CutInController>();
			cutInController.SetIsUseSubCameraArray(_cutInMVDatas.Select((global::Sekai.Core.MusicVideoData data) => data.CameraInfo.UseSubCamera).ToArray());
			global::UnityEngine.Timeline.TimelineAsset timelineAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Timeline.TimelineAsset>(global::Sekai.AssetBundleNames.GetLiveTimelinelName(_mainMVData.Id, "cutin"), "timeline");
			if (timelineAsset == null)
			{
				global::CP.LogUtility.LogError("アナザーカットTimelineのロードに失敗しました");
				return;
			}
			timelineAsset.durationMode = global::UnityEngine.Timeline.TimelineAsset.DurationMode.FixedLength;
			timelineAsset.fixedDuration = _mainBgPlayer.TimelineDuration;
			_cutInDirector.playableAsset = timelineAsset;
			_cutInDirector.Play();
			cutInController.RegisterMainTimeline(_mainBgPlayer);
			global::System.Collections.Generic.List<global::Sekai.Live.Background3DPlayer> cutinBgPlayers = _cutinBgPlayers;
			for (int num = 0; num < cutinBgPlayers.Count; num++)
			{
				cutInController.RegisterCutinTimeline(num, cutinBgPlayers[num]);
				cutinBgPlayers = _cutinBgPlayers;
			}
			global::Sekai.Live.Model.MusicVideoModel.Instance.MainTimelineModel.RegisterCutInControlDirector(_cutInDirector);
		}

		private void SetupForClient(global::Sekai.Core.Live.BaseLiveController baseController)
		{
			_bootData = baseController.BootData;
			_mainMVBundleName = global::Sekai.AssetBundleNames.GetMusicVideoDataBundleName(_bootData.MusicData.Music.id);
			_mainMVData = global::Sekai.AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(_mainMVBundleName, "data");
			global::Sekai.Core.MusicVideoData mainMVData = _mainMVData;
			baseController.BootData.StageId = mainMVData.StageInfo.Id;
		}

		public override void OnUpdate(float time)
		{
			base.OnUpdate(time);
			_mainBgPlayer.OnUpdate(0f);
			foreach (Background3DPlayer cutinBgPlayer in _cutinBgPlayers)
			{
				cutinBgPlayer.OnUpdate(0f);
			}
		}

		private void Unload()
		{
			global::Sekai.Core.CharacterShadowController.ClearShadowMeshAndMaterial();
			global::Sekai.Rendering.SekaiMusicItemSettings.ClearTransparentMusicItem();
			SekaiCharacterReflectionOffSettings.ClearMemberNum();
			SekaiCharacterReflectionOffSettings.ClearCharacterReflection();
			global::Sekai.Core.Rendering.RenderConfig.lookAtTargetCamera = null;
			global::Sekai.Core.Setup3DUtility.SetupCameraUtility.ReleaseCameraRenderTextures();
			Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.End();
			global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
			if (instance != null)
			{
				global::Sekai.Live.Model.MusicVideoModel.Destroyed(instance);
			}
			CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_mainMVBundleName);
			if (!_cutInMVBundleNames.IsNullOrEmpty())
			{
				string[] cutInMVBundleNames = _cutInMVBundleNames;
				if (cutInMVBundleNames.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						string assetName = cutInMVBundleNames[(nint)num];
						CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetName);
						if (num + 1L >= cutInMVBundleNames.Length)
						{
							break;
						}
						num++;
					}
				}
			}
			if (_mainBgPlayer != null)
			{
				_mainBgPlayer.Unload();
				global::CP.GameObjectUtility.Destroy(_mainBgPlayer.gameObject);
			}
			global::System.Collections.Generic.List<global::Sekai.Live.Background3DPlayer> cutinBgPlayers = _cutinBgPlayers;
			if (cutinBgPlayers != null)
			{
				foreach (Background3DPlayer item in cutinBgPlayers)
				{
					if (item != null)
					{
						item.Unload();
						global::CP.GameObjectUtility.Destroy(item.gameObject);
					}
				}
				global::System.Collections.Generic.List<global::Sekai.Live.Background3DPlayer> cutinBgPlayers2 = _cutinBgPlayers;
				int count = cutinBgPlayers2.Count;
				cutinBgPlayers2.Clear();
			}
			if (_cutInDirector != null)
			{
				global::CP.GameObjectUtility.Destroy(_cutInDirector.gameObject);
				_cutInDirector = null;
			}
		}

		public override void Retry()
		{
			base.Retry();
			_mainBgPlayer.Retry();
			foreach (Background3DPlayer cutinBgPlayer in _cutinBgPlayers)
			{
				cutinBgPlayer.Retry();
			}
		}

		public override void MusicStart(float time)
		{
			if (_isCutInSupported)
			{
				_cutInDirector.time = time;
				_cutInDirector.Play();
			}
			global::Sekai.Scripts.Live.CutIn.CutInTransition.Instance.Initialize();
			_mainBgPlayer.MusicStart(time);
			foreach (Background3DPlayer cutinBgPlayer in _cutinBgPlayers)
			{
				cutinBgPlayer.MusicStart(time);
			}
		}

		public override void Pause(float time)
		{
			if (_isCutInSupported)
			{
				_cutInDirector.time = time;
				_cutInDirector.Pause();
			}
			_mainBgPlayer.Pause(time);
			foreach (Background3DPlayer cutinBgPlayer in _cutinBgPlayers)
			{
				cutinBgPlayer.Pause(time);
			}
		}

		public override void Resume(float time)
		{
			if (_isCutInSupported)
			{
				_cutInDirector.time = time;
				// ReSekai: started again when it had run to its end and stopped (see TimelineNode.OnResume).
				if (_cutInDirector.playableGraph.IsValid()) _cutInDirector.Resume();
				else if (time < _cutInDirector.duration) _cutInDirector.Play();
			}
			_mainBgPlayer.Resume(time);
			foreach (Background3DPlayer cutinBgPlayer in _cutinBgPlayers)
			{
				cutinBgPlayer.Resume(time);
			}
		}

		public override void OnFailure(float time)
		{
			Pause(time);
		}

		public override void Finish3D()
		{
			Unload();
		}
	}
}
