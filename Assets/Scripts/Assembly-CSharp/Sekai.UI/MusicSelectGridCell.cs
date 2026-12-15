using System;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Mysekai;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class MusicSelectGridCell : MusicSelectCellBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedFrame;

		[global::UnityEngine.SerializeField]
		private CustomRawImage jacketThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficultyPlayLevel uiPartsMusicDifficulty;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsGroupMusicDifficultyClearStatus uiPartsGroupMusicDifficultyClearStatus;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject mv3dObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject mv2dObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject originalObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject fullRangeObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject vocalLockObject;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("大会予選UIバッジのGameObject")]
		private global::UnityEngine.GameObject _preliminaryTournamentBadgeObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup contentsCanvasGroup;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UIPartsCheckBox _checkBox;

		[global::UnityEngine.SerializeField]
		private UIPartsReleaseConditionsBalloon _transitionBalloon;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject mysekaiBGMSettingObj;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject mysekaiBGMSettingIconObj;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _titleText;

		private global::System.Action<bool, int> _onCheckCellEvent;

		private global::Sekai.MusicSelect.CellViewMode _cellViewMode;

		public new global::System.Action<global::Sekai.UI.MusicSelectGridCell> OnClickCell;

		private bool isLoading;

		private global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object> jacketCacheHandle;

		private global::DG.Tweening.Tweener tween;

		public bool ShowJacket { get; set; }

		public new ViewData ViewData => viewData;

		private bool IsEmptyCell
		{
			get
			{
				ViewData viewData = base.viewData;
				if (viewData != null)
				{
					return viewData.musicData == null;
				}
				return true;
			}
		}

		public bool Select
		{
			get
			{
				ViewData viewData = base.viewData;
				if (viewData != null)
				{
					return viewData.isSelected;
				}
				return false;
			}
			set
			{
				selectedFrame.SetActive(value);
				ViewData viewData = base.viewData;
				if (viewData != null)
				{
					viewData.isSelected = value;
					if (!value)
					{
						_transitionBalloon.Hide(useAnimation: false);
					}
				}
			}
		}

		public void LoadJacket()
		{
			LoadJacket((global::UnityEngine.Texture2D tex) =>
			{
				EnableView(enable: true);
			}).Forget();
		}

		public void SetupEmpty()
		{
			button.SetActive(isActive: false);
			Select = false;
		}

		public override void Setup(ViewData viewData, global::Sekai.MusicDifficulty difficulty, global::Sekai.MusicSelect.CellViewMode cellViewMode, global::System.Action<bool, int> onCheckCellEvent)
		{
			base.viewData = viewData;
			_cellViewMode = cellViewMode;
			_onCheckCellEvent = onCheckCellEvent;
			EnableView(enable: false);
			if (ShowJacket)
			{
				LoadJacket();
			}
			if (base.viewData.musicData != null)
			{
				button.SetActive(isActive: true);
				global::Sekai.MusicViewDataBase musicData = viewData.musicData;
				global::UnityEngine.GameObject gameObject2;
				bool active;
				{
					ViewData viewData2 = base.viewData;
					global::Sekai.MusicViewDataBase musicData2 = viewData2.musicData;
					uiPartsGroupMusicDifficultyClearStatus.Setup(selectedCustomMusicScoreDic: viewData2.selectedCustomScores, masterMusicAllModel: musicData2.MasterMusicAll);
					bool isReleased = base.viewData.musicData.IsReleased(difficulty);
					ViewData viewData3 = base.viewData;
					IsReleased = isReleased;
					bool active2 = global::Sekai.MusicUtility.HasAny2DMV(viewData3.musicData.MasterMusicAll);
					bool active3 = global::Sekai.MusicUtility.HasMusicCategoryOf(base.viewData.musicData.MasterMusicAll, global::Sekai.MusicCategory.mv);
					bool active4 = global::Sekai.MusicUtility.HasMusicCategoryOf(viewData.musicData.MasterMusicAll, global::Sekai.MusicCategory.original);
					active = viewData.musicData.MasterMusicAll.Music.IsFullLength;
					mv2dObj.gameObject.SetActive(value: false); // SekaiMV plays 3D MVs only: no 2D and original-video marks.
					mv3dObj.gameObject.SetActive(active3);
					originalObj.gameObject.SetActive(value: false);
					gameObject2 = fullRangeObj.gameObject;
				}
				gameObject2.SetActive(active);
				UpdatePlayLv(difficulty);
				bool active5 = ShouldShowVocalLockObject();
				lockObject.gameObject.SetActive(!IsReleased);
				if (vocalLockObject != null)
				{
					vocalLockObject.SetActive(active5);
				}
				_transitionBalloon.Initialize();
				SetupCellViewMode(cellViewMode, IsReleased);
				button.onClick.RemoveAllListeners();
				button.onClick.AddListener(OnClick);
				Select = base.viewData.isSelected;
				SetJacketTitle();
				SetMysekaiSettingBGM();
			}
		}

		private void SetJacketTitle()
		{
			if (!(_titleText == null))
			{
				global::UnityEngine.GameObject gameObject;
				bool active;
				if (viewData.musicData.MasterMusicAll != null)
				{
					gameObject = _titleText.gameObject;
					active = false;
				}
				else
				{
					global::Sekai.ApiData.MasterMysekaiMusicRecord masterMysekaiMusicRecord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMusicRecord(viewData.musicData.SelectedId);
					global::Sekai.ApiData.MasterMusicSoundTrack masterMusicSoundTrack = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicSoundTrack(masterMysekaiMusicRecord.externalId);
					_titleText.text = masterMusicSoundTrack?.title;
					gameObject = _titleText.gameObject;
					active = true;
				}
				gameObject.SetActive(active);
			}
		}

		private void SetupCellViewMode(global::Sekai.MusicSelect.CellViewMode cellViewMode, bool enableCheck)
		{
			if ((uint)cellViewMode <= 3u)
			{
				switch (cellViewMode)
				{
				case global::Sekai.MusicSelect.CellViewMode.MyListEdit:
				{
					uiPartsGroupMusicDifficultyClearStatus.gameObject.SetActive(value: true);
					uiPartsMusicDifficulty.gameObject.SetActive(value: true);
					_checkBox.OnCheckValueChanged = OnClickCheckCell;
					ViewData viewData = base.viewData;
					_checkBox.CheckDefaultValue = viewData.isCheck;
					_checkBox.gameObject.SetActive(value: true);
					_preliminaryTournamentBadgeObj.SetActive(value: false);
					break;
				}
				case global::Sekai.MusicSelect.CellViewMode.MyList:
					uiPartsGroupMusicDifficultyClearStatus.gameObject.SetActive(value: true);
					uiPartsMusicDifficulty.gameObject.SetActive(value: true);
					_checkBox.gameObject.SetActive(value: false);
					_preliminaryTournamentBadgeObj.SetActive(value: false);
					break;
				case global::Sekai.MusicSelect.CellViewMode.MV:
					uiPartsGroupMusicDifficultyClearStatus.gameObject.SetActive(value: false);
					uiPartsMusicDifficulty.gameObject.SetActive(value: false);
					_checkBox.gameObject.SetActive(value: false);
					_preliminaryTournamentBadgeObj.SetActive(value: false);
					break;
				default:
					uiPartsGroupMusicDifficultyClearStatus.gameObject.SetActive(value: true);
					uiPartsMusicDifficulty.gameObject.SetActive(value: true);
					_checkBox.gameObject.SetActive(value: false);
					SetupPreliminaryTournamentBadgeObj();
					break;
				}
			}
			_checkBox.SetEnableToggle(enableCheck);
		}

		private void EnableView(bool enable, bool skipAnim = false)
		{
			button.enabled = enable;
			contentsCanvasGroup.alpha = 0f;
			if (!enable)
			{
				return;
			}
			if (skipAnim)
			{
				contentsCanvasGroup.alpha = 1f;
				return;
			}
			tween.Kill();
			tween = global::DG.Tweening.DOVirtual.Float(0f, 1f, 0.1f, (float val) =>
			{
				contentsCanvasGroup.alpha = val;
			});
		}

		public void UpdateDifficulty(global::Sekai.MusicDifficulty difficulty)
		{
			ViewData viewData = base.viewData;
			if (viewData != null && viewData.musicData != null)
			{
				UpdatePlayLv(difficulty);
				ViewData viewData2 = base.viewData;
				global::Sekai.MusicViewDataBase musicData = viewData2.musicData;
				uiPartsGroupMusicDifficultyClearStatus.Setup(selectedCustomMusicScoreDic: viewData2.selectedCustomScores, masterMusicAllModel: musicData.MasterMusicAll);
				IsReleased = base.viewData.musicData.IsReleased(difficulty);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask LoadJacket(global::System.Action<global::UnityEngine.Texture2D> onFinish)
		{
			jacketCacheHandle.Dispose();
			jacketThumbnail.texture = null;
			jacketThumbnail.enabled = false;
			ViewData viewData = base.viewData;
			if (viewData == null)
			{
				return;
			}
			global::Sekai.MusicViewDataBase musicData = viewData.musicData;
			if (musicData != null)
			{
				{
					global::Sekai.MasterMusicAllModel masterMusicAll = musicData.MasterMusicAll;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicUtility).TypeHandle);
					(string, string) jacketResourceInfo = global::Sekai.MusicUtility.GetJacketResourceInfo(masterMusicAll);
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
					jacketCacheHandle = global::Sekai.LruAssetCache.MusicJacket.GetHandle(jacketResourceInfo);
				}
				global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object>.Result result = await jacketCacheHandle.GetResultAsync();
				if (!result.isError)
				{
					UnityEngine.Object loadedObjectWhenSucceeded = result.loadedObjectWhenSucceeded;
					jacketThumbnail.enabled = true;
					global::UnityEngine.Texture2D texture2D = ((loadedObjectWhenSucceeded is not null) ? (loadedObjectWhenSucceeded as global::UnityEngine.Texture2D) : null);
					jacketThumbnail.texture = texture2D;
					onFinish?.Invoke(texture2D);
				}
			}
		}

		public void UpdateTournamentBadgeActive()
		{
			ViewData viewData = base.viewData;
			_preliminaryTournamentBadgeObj.SetActive(viewData.IsPreliminaryTournamentMusic());
		}

		private void OnDisable()
		{
			jacketCacheHandle.Dispose();
		}

		protected override void OnClick()
		{
			ViewData viewData = base.viewData;
			global::System.Action<global::Sekai.UI.MusicSelectGridCell> onClickCell = OnClickCell;
			bool isSelected = viewData.isSelected;
			if (onClickCell != null)
			{
				onClickCell(this);
				if (!isSelected || onClickCell == null)
				{
					return;
				}
			}
			else if (!isSelected)
			{
				return;
			}
			if (!IsReleased)
			{
				ShowReleaseConditionsBalloon();
			}
			if (ShouldShowVocalLockObject())
			{
				ShowAnotherVocalShopBalloon();
			}
		}

		private bool ShouldShowVocalLockObject()
		{
			if (_cellViewMode == global::Sekai.MusicSelect.CellViewMode.MV)
			{
				global::Sekai.MasterMusicAllModel masterMusicAll = viewData.musicData.MasterMusicAll;
				if (masterMusicAll == null)
				{
					return false;
				}
				if (!IsReleased)
				{
					return false;
				}
				return global::Sekai.MusicUtility.RequiresAnotherVocalPurchaseForMv(masterMusicAll);
			}
			return false;
		}

		private void ShowAnotherVocalShopBalloon()
		{
			if (global::Sekai.MusicUtility.TryGetRequiredAnotherVocalForMv(base.viewData.musicData.MasterMusicAll, out var requiredVocalId))
			{
				int musicId = base.viewData.musicData.MusicId;
				UIPartsReleaseConditionsBalloon.ViewData viewData = new UIPartsReleaseConditionsBalloon.ViewData(global::Sekai.MusicSelect.AnotherVocalShopTransitionDescription, () =>
				{
					global::Sekai.Utility.ScreenUtility.ToAnotherVocalShop(musicId, requiredVocalId);
				});
				_transitionBalloon.Setup(viewData);
			}
		}

		public void SelectCell()
		{
			OnClick();
		}

		private void SetupPreliminaryTournamentBadgeObj()
		{
			if (viewData.musicData.LiveType != global::Sekai.LiveType.solo)
			{
				_preliminaryTournamentBadgeObj.SetActive(value: false);
			}
			else
			{
				UpdateTournamentBadgeActive();
			}
		}

		private void UpdatePlayLv(global::Sekai.MusicDifficulty difficultyType)
		{
			ViewData viewData = base.viewData;
			object[] args;
			string formatMessage;
			if (viewData != null)
			{
				global::Sekai.MusicViewDataBase musicData = viewData.musicData;
				if (musicData == null)
				{
					return;
				}
				if (difficultyType == global::Sekai.MusicDifficulty.none)
				{
					uiPartsMusicDifficulty.Hide();
					return;
				}
				if (musicData.MasterMusicAll != null)
				{
					global::Sekai.MusicDifficulty musicDifficulty = ((!musicData.ExistsDifficulty(difficultyType)) ? ((!base.viewData.HasSelectedCustomScore(difficultyType)) ? base.viewData.musicData.MasterMusicAll.GetDefaultDifficulty() : difficultyType) : difficultyType);
					int playLevel = base.viewData.GetPlayLevel(musicDifficulty);
					uiPartsMusicDifficulty.Setup(musicDifficulty, playLevel);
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

		private void OnClickCheckCell(bool isCheck)
		{
			_onCheckCellEvent?.Invoke(isCheck, viewData.index);
			_checkBox.CheckDefaultValue = isCheck;
		}

		private void ShowReleaseConditionsBalloon()
		{
			global::Sekai.MasterReleaseCondition masterReleaseCondition = base.viewData.musicData.GetMasterReleaseCondition();
			if (masterReleaseCondition != null)
			{
				UIPartsReleaseConditionsBalloon.ViewData viewData = ((!isSelectOnly) ? new UIPartsReleaseConditionsBalloon.ViewData(extraId: base.viewData.musicData.MasterMusicAll.Id, releaseConditionId: masterReleaseCondition.id) : new UIPartsReleaseConditionsBalloon.ViewData(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterReleaseCondition.id).sentence));
				_transitionBalloon.Setup(viewData);
			}
			else
			{
				_transitionBalloon.Hide();
			}
		}

		public void SetMysekaiSettingBGM()
		{
			if (mysekaiBGMSettingObj == null || mysekaiBGMSettingIconObj == null)
			{
				return;
			}
			ViewData viewData = base.viewData;
			global::Sekai.MusicViewDataBase musicData = viewData.musicData;
			global::UnityEngine.GameObject gameObject2;
			bool active;
			{
				mysekaiBGMSettingObj.SetActive(value: false);
				gameObject2 = mysekaiBGMSettingIconObj;
				active = false;
			}
			gameObject2.SetActive(active);
		}
	}
}
