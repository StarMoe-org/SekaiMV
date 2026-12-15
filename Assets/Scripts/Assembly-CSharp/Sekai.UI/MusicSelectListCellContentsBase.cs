using System;
using CP;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.UI
{
	public class MusicSelectListCellContentsBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform contentRectTransform;

		[global::UnityEngine.SerializeField]
		protected CustomTextMesh title;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UIPartsMusicDifficultyPlayLevel musicDifficultyPlayLevel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsGroupMusicDifficultyClearStatus uiPartsGroupMusicDifficultyClearStatus;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject mv3dObj;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject mv2dObj;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject originalMvObj;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject fullRangeMusic;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject vocalLockObject;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("大会予選UIバッジのGameObject")]
		private global::UnityEngine.GameObject _preliminaryTournamentBadgeObj;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UIPartsCheckBox checkBox;

		protected bool isReleased;

		protected MusicSelectCellBase.ViewData cellViewData;

		protected global::Sekai.MusicDifficulty _difficulty;

		protected global::DG.Tweening.Tweener cachedFadeTween;

		public global::System.Action<bool> OnClickCheckCellEvent;

		protected bool IsEnabledCheckBox { get; private set; }

		public virtual void Setup(MusicSelectCellBase.ViewData data, global::Sekai.MusicDifficulty difficulty, global::Sekai.MusicSelect.CellViewMode cellViewMode = global::Sekai.MusicSelect.CellViewMode.Live)
		{
			cellViewData = data;
			_difficulty = difficulty;
			if ((uint)cellViewMode <= 3u)
			{
				switch (cellViewMode)
				{
				case global::Sekai.MusicSelect.CellViewMode.MyListEdit:
				{
					uiPartsGroupMusicDifficultyClearStatus.Show();
					SetupClearStatus();
					SetupPlayLevel(difficulty);
					global::UnityEngine.RectTransform rectTransform = contentRectTransform;
					IsEnabledCheckBox = true;
					float x = -100f;
					rectTransform.offsetMax = new global::UnityEngine.Vector2
					{
						x = x
					};
					_preliminaryTournamentBadgeObj.SetActive(value: false);
					break;
				}
				case global::Sekai.MusicSelect.CellViewMode.MyList:
				{
					uiPartsGroupMusicDifficultyClearStatus.Show();
					SetupClearStatus();
					SetupPlayLevel(difficulty);
					global::UnityEngine.RectTransform rectTransform = contentRectTransform;
					IsEnabledCheckBox = false;
					float x = 0f;
					rectTransform.offsetMax = new global::UnityEngine.Vector2
					{
						x = x
					};
					_preliminaryTournamentBadgeObj.SetActive(value: false);
					break;
				}
				case global::Sekai.MusicSelect.CellViewMode.MV:
				{
					uiPartsGroupMusicDifficultyClearStatus.Hide();
					musicDifficultyPlayLevel.Hide();
					global::UnityEngine.GameObject preliminaryTournamentBadgeObj = _preliminaryTournamentBadgeObj;
					IsEnabledCheckBox = false;
					preliminaryTournamentBadgeObj.SetActive(value: false);
					break;
				}
				default:
					uiPartsGroupMusicDifficultyClearStatus.Show();
					SetupClearStatus();
					SetupPlayLevel(difficulty);
					IsEnabledCheckBox = false;
					SetupPreliminaryTournamentBadgeObj();
					break;
				}
			}
			global::Sekai.MusicViewDataBase musicData = data.musicData;
			
			{
				bool flag = cellViewData.musicData.IsReleased(difficulty);
				MusicSelectCellBase.ViewData viewData = cellViewData;
				isReleased = flag;
				bool active = global::Sekai.MusicUtility.HasAny2DMV(viewData.musicData.MasterMusicAll);
				bool active2 = global::Sekai.MusicUtility.HasMusicCategoryOf(cellViewData.musicData.MasterMusicAll, global::Sekai.MusicCategory.mv);
				bool active3 = global::Sekai.MusicUtility.HasMusicCategoryOf(cellViewData.musicData.MasterMusicAll, global::Sekai.MusicCategory.original);
				bool isFullLength = cellViewData.musicData.MasterMusicAll.Music.IsFullLength;
				mv2dObj.gameObject.SetActive(value: false); // SekaiMV plays 3D MVs only: no 2D and original-video marks.
				mv3dObj.gameObject.SetActive(active2);
				originalMvObj.gameObject.SetActive(value: false);
				fullRangeMusic.gameObject.SetActive(isFullLength);
				
			}
			global::Sekai.MasterMusicAllModel masterMusicAll = cellViewData.musicData.MasterMusicAll;
			if (masterMusicAll != null)
			{
				title.text = masterMusicAll.Music.Title;
			}
			else
			{
				
				
				
			}
			if (vocalLockObject != null)
			{
				vocalLockObject.SetActive(ShouldShowVocalLockObject(cellViewMode));
			}
			SetupCheckBox();
			checkBox.CheckDefaultValue = data.isCheck;
		}

		protected bool ShouldShowVocalLockObject(global::Sekai.MusicSelect.CellViewMode cellViewMode)
		{
			if (cellViewMode == global::Sekai.MusicSelect.CellViewMode.MV)
			{
				global::Sekai.MasterMusicAllModel masterMusicAll = cellViewData.musicData.MasterMusicAll;
				if (masterMusicAll == null)
				{
					return false;
				}
				if (!isReleased)
				{
					return false;
				}
				return global::Sekai.MusicUtility.RequiresAnotherVocalPurchaseForMv(masterMusicAll);
			}
			return false;
		}

		private void SetupCheckBox()
		{
			global::Sekai.UIPartsCheckBox uIPartsCheckBox = checkBox;
			bool flag = IsEnabledCheckBox;
			global::UnityEngine.GameObject gameObject = uIPartsCheckBox.gameObject;
			if (flag)
			{
				gameObject.SetActive(value: true);
				checkBox.OnCheckValueChanged = OnClickCheckCell;
				checkBox.SetEnableToggle(isReleased);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		protected virtual global::UnityEngine.Vector2 GetCheckBoxOffSetMax()
		{
			return default;
		}

		private void SetActiveClearStatus(bool isActive)
		{
			global::Sekai.UIPartsGroupMusicDifficultyClearStatus uIPartsGroupMusicDifficultyClearStatus = uiPartsGroupMusicDifficultyClearStatus;
			if (isActive)
			{
				uIPartsGroupMusicDifficultyClearStatus.Show();
			}
			else
			{
				uIPartsGroupMusicDifficultyClearStatus.Hide();
			}
		}

		private void SetupClearStatus()
		{
			MusicSelectCellBase.ViewData viewData = cellViewData;
			global::Sekai.MusicViewDataBase musicData = viewData.musicData;
			uiPartsGroupMusicDifficultyClearStatus.Setup(selectedCustomMusicScoreDic: viewData.selectedCustomScores, masterMusicAllModel: musicData.MasterMusicAll);
		}

		private void SetupPlayLevel(global::Sekai.MusicDifficulty difficultyType)
		{
			global::Sekai.MusicViewDataBase musicData = cellViewData.musicData;
			object[] args;
			string formatMessage;
			if (musicData != null)
			{
				if (musicData.MasterMusicAll != null)
				{
					global::Sekai.MusicDifficulty musicDifficulty = ((!musicData.ExistsDifficulty(difficultyType)) ? ((!cellViewData.HasSelectedCustomScore(difficultyType)) ? cellViewData.musicData.MasterMusicAll.GetDefaultDifficulty() : difficultyType) : difficultyType);
					int playLevel = cellViewData.GetPlayLevel(musicDifficulty);
					if (playLevel >= 1)
					{
						musicDifficultyPlayLevel.Setup(musicDifficulty, playLevel);
						musicDifficultyPlayLevel.Show();
						return;
					}
					global::CP.LogUtility.LogError("楽曲プレイレベルが不明. musicId.{0} difficultyType.{1}", cellViewData.musicData.MasterMusicAll.Id, musicDifficulty);
					musicDifficultyPlayLevel.Hide();
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "Not Found Master Music All";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "Not Found View Data";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		public void UpdateTournamentBadgeActive()
		{
			MusicSelectCellBase.ViewData viewData = cellViewData;
			_preliminaryTournamentBadgeObj.SetActive(viewData.IsPreliminaryTournamentMusic());
		}

		private void SetupPreliminaryTournamentBadgeObj()
		{
			MusicSelectCellBase.ViewData viewData = cellViewData;
			global::Sekai.LiveType liveType = viewData.musicData.LiveType;
			_preliminaryTournamentBadgeObj.SetActive(liveType == global::Sekai.LiveType.solo && viewData.IsPreliminaryTournamentMusic());
		}

		public void SetActiveInFade(bool active)
		{
			cachedFadeTween?.Kill();
			int value;
			if (active)
			{
				gameObject.SetActive(value: true);
				canvasGroup.alpha = 0f;
				value = (active ? 1065353216 : 0);
			}
			else
			{
				value = 0;
			}
			cachedFadeTween = canvasGroup.DOFade(global::System.BitConverter.Int32BitsToSingle(value), 0.1f).OnComplete(() =>
			{
				if (!active)
				{
					gameObject.SetActive(value: false);
				}
			});
		}

		public void SetActive(bool active)
		{
			cachedFadeTween?.Kill();
			gameObject.SetActive(active);
			canvasGroup.alpha = ((!active) ? 0f : 1f);
		}

		private void OnClickCheckCell(bool isCheck)
		{
			OnClickCheckCellEvent?.Invoke(isCheck);
			checkBox.Check = isCheck;
		}

		public void Check(bool isCheck)
		{
			checkBox.Check = isCheck;
		}

		public void CheckDefault(bool isCheck)
		{
			checkBox.CheckDefaultValue = isCheck;
		}
	}
}
