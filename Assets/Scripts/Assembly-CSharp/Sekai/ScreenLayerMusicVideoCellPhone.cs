using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMusicVideoCellPhone : ScreenLayerLiveCellPhoneBase
	{
		private enum PositionIndex
		{
			DefaultPosition
		}

		public class MusicSelectData
		{
			public MasterMusicAllModel MusicAllModel { get; }

			public int VocalId { get; }

			public MusicDifficulty Difficulty { get; }

			public LiveType LiveType { get; }

			public MusicSelectData(int musicId, int vocalId, MusicDifficulty difficulty, LiveType liveType)
			{
				MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
				MusicAllModel = ((masterMusicAll == null) ? null : new MasterMusicAllModel(masterMusicAll));
				VocalId = vocalId;
				Difficulty = difficulty;
				LiveType = liveType;
			}

			public bool EnabledChangeVocal()
			{
				MasterMusicAllModel masterMusicAllModel = MusicAllModel;
				if (masterMusicAllModel != null)
				{
					if (!MusicUtility.HasSpecifiedMusic(masterMusicAllModel.Id))
					{
						return false;
					}
					if (!MusicAllModel.ExistsMultipleMusicVocals)
					{
						return false;
					}
					return MusicUtility.CanSwitchToWatchableMvVocal(MusicAllModel, VocalId);
				}
				return false;
			}
		}

		public class BootArg : BootArgBase
		{
			public global::UnityEngine.Transform defaultTransform;
		}

		[global::UnityEngine.SerializeField]
		private JacketContent jacketContent;

		[global::UnityEngine.SerializeField]
		private MusicInfoContent musicInfoContent;

		[global::UnityEngine.SerializeField]
		private CommonButtonContent commonButtonContent;

		[global::UnityEngine.SerializeField]
		private MainButtonContent mainButtonContent;

		[global::UnityEngine.SerializeField]
		private SoloLiveFinalConfirmContent soloLiveFinalConfirmContent;

		[global::UnityEngine.SerializeField]
		private SoloLiveTransitionEffectContent transitionEffectContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		private BootArg bootData;

		public global::System.Action OnClickDecide
		{
			set
			{
				mainButtonContent.OnClickDecide = value;
			}
		}

		public global::System.Action OnClickRandom
		{
			set
			{
				commonButtonContent.OnClickRandom = value;
			}
		}

		public global::System.Action OnClickChangeVocal
		{
			set
			{
				commonButtonContent.OnClickChangeVocal = value;
			}
		}

		public global::System.Action OnClickStart
		{
			set
			{
				soloLiveFinalConfirmContent.OnClickStart = value;
			}
		}

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			transitionEffectContent.Setup();
			BootArg bootArg = bootData;
			if (bootArg != null)
			{
				global::UnityEngine.Transform defaultTransform = bootArg.defaultTransform;
				cellPhoneTransform.position = defaultTransform.position;
				global::UnityEngine.Transform defaultTransform2 = bootData.defaultTransform;
				cellPhoneTransform.rotation = defaultTransform2.rotation;
				global::UnityEngine.RectTransform component = cellPhoneTransform.GetComponent<global::UnityEngine.RectTransform>();
				global::UnityEngine.Rect rect = bootData.defaultTransform.GetComponent<global::UnityEngine.RectTransform>().rect;
				global::UnityEngine.Rect rect2 = component.rect;
				global::UnityEngine.Transform transform = cellPhoneTransform;
				global::UnityEngine.Vector3 localScale = transform.localScale;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = rect.width / rect2.width * localScale.x,
					y = rect.width / rect2.width * localScale.y,
					z = rect.width / rect2.width * localScale.z
				};
				global::UnityEngine.Vector3 localPosition = cellPhoneTransform.transform.localPosition;
				cellPhoneTransform.transform.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x,
					y = localPosition.y + 140f,
					z = localPosition.z
				};
				ContentsFadeIn();
			}
			MoveToTargetPosition(0);
			bootData = null;
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			transitionEffectContent.Dispose();
		}

		protected override void OnExitScene()
		{
		}

		public void SetupMusicSelect(MusicSelectData musicSelectData)
		{
			transform.SetAsLastSibling();
			AllContentDeactivate();
			jacketContent.gameObject.SetActive(value: true);
			musicInfoContent.gameObject.SetActive(value: true);
			mainButtonContent.gameObject.SetActive(value: true);
			commonButtonContent.gameObject.SetActive(value: true);
			MasterMusicAllModel musicAllModel = musicSelectData.MusicAllModel;
			if (musicAllModel != null)
			{
				jacketContent.SetupMusicSelect(musicAllModel, musicSelectData.LiveType);
				MasterMusicAllModel musicAllModel2 = musicSelectData.MusicAllModel;
				musicInfoContent.Setup(vocalId: musicSelectData.VocalId, musicAll: musicAllModel2.MasterMusicAll);
				MasterMusicAllModel musicAllModel3 = musicSelectData.MusicAllModel;
				mainButtonContent.Setup(difficulty: musicSelectData.Difficulty, musicAll: musicAllModel3.MasterMusicAll);
				DisableDecideButtonIfNoWatchableMv(musicSelectData.MusicAllModel.Id, musicSelectData.VocalId);
				CommonButtonContent.EnableButtonInfo enableButtonInfo = new CommonButtonContent.EnableButtonInfo(enableRandom: false, musicSelectData.EnabledChangeVocal(), enableSetting: false);
				commonButtonContent.Setup(enableButtonInfo);
			}
			else
			{
				SetupEmpty();
				CommonButtonContent.EnableButtonInfo enableButtonInfo2 = new CommonButtonContent.EnableButtonInfo(enableRandom: false, enableChangeVocal: false, enableSetting: false);
				commonButtonContent.Setup(enableButtonInfo2);
				mainButtonContent.Setup(null, musicSelectData.Difficulty);
			}
		}

		public void SetupFinalConfirm(int musicId, int vocalId, MusicDifficulty difficulty, LiveType liveType)
		{
			AllContentDeactivate();
			transform.SetAsLastSibling();
			jacketContent.gameObject.SetActive(value: true);
			musicInfoContent.gameObject.SetActive(value: true);
			soloLiveFinalConfirmContent.gameObject.SetActive(value: true);
			transitionEffectContent.gameObject.SetActive(value: true);
			commonButtonContent.gameObject.SetActive(value: true);
			MasterMusicAllModel masterMusicAllModel = new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId));
			jacketContent.SetupMusicSelect(masterMusicAllModel, liveType);
			musicInfoContent.Setup(masterMusicAllModel.MasterMusicAll, vocalId);
			soloLiveFinalConfirmContent.Setup(masterMusicAllModel.MasterMusicAll, difficulty);
			CommonButtonContent.EnableButtonInfo enableButtonInfo = new CommonButtonContent.EnableButtonInfo(enableRandom: false, masterMusicAllModel.ExistsMultipleMusicVocals && MusicUtility.CanSwitchToWatchableMvVocal(masterMusicAllModel, vocalId), enableSetting: false);
			commonButtonContent.Setup(enableButtonInfo);
		}

		public void SetMusicData(MusicSelectData musicSelectData)
		{
			jacketContent.SetMusicData(musicSelectData.MusicAllModel);
			MasterMusicAllModel musicAllModel = musicSelectData.MusicAllModel;
			musicInfoContent.SetMusicData(vocalId: musicSelectData.VocalId, musicAll: musicAllModel.MasterMusicAll);
			CommonButtonContent.EnableButtonInfo enableButtonInfo = new CommonButtonContent.EnableButtonInfo(enableRandom: false, musicSelectData.EnabledChangeVocal(), enableSetting: false);
			commonButtonContent.Setup(enableButtonInfo);
			MasterMusicAllModel musicAllModel2 = musicSelectData.MusicAllModel;
			mainButtonContent.SetMusicData(difficulty: musicSelectData.Difficulty, musicAll: musicAllModel2.MasterMusicAll);
			DisableDecideButtonIfNoWatchableMv(musicSelectData.MusicAllModel.Id, musicSelectData.VocalId);
		}

		private void DisableDecideButtonIfNoWatchableMv(int musicId, int currentVocalId)
		{
			if (!MusicUtility.HasAnyWatchableMv(musicId, currentVocalId))
			{
				mainButtonContent.ChangeEnableDecideButton(enable: false);
			}
		}

		public void SetupEmpty()
		{
			jacketContent.SetupEmpty();
			musicInfoContent.SetupEmpty();
			commonButtonContent.SetupEmpty();
			mainButtonContent.ChangeEnableDecideButton(enable: false);
		}

		public void SetBootData(BootArg bootData)
		{
			this.bootData = bootData;
		}

		public void PlayButtonEffect()
		{
			transitionEffectContent.PlayButtonEffect();
		}

		public void StopAllEffect()
		{
			transitionEffectContent.StopAllEffect();
		}

		public void PlayTapEffect()
		{
			transitionEffectContent.gameObject.SetActive(value: true);
			transitionEffectContent.PlayTapEffect();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("SE_MUSIC_TRANSITION");
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayTransitionEffect(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			transitionEffectContent.gameObject.SetActive(value: true);
			await transitionEffectContent.PlayStartEffect(ct);
		}

		private void ContentsFadeIn()
		{
			canvasGroup.alpha = 0f;
			global::DG.Tweening.DOVirtual.Float(0f, 1f, 0.2f, (float t) =>
			{
				canvasGroup.alpha = t;
			});
		}
	}
}
