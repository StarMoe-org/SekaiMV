using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;

using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerHeader : ScreenLayer
	{
		public sealed class BoostData : BootArgBase, global::System.IDisposable
		{
			public global::System.Action OnSelectedMenu { get; private set; }

			public BoostData(global::System.Action onSelectedMenu)
			{
				OnSelectedMenu = onSelectedMenu;
			}

			public void Dispose()
			{
				OnSelectedMenu = null;
			}
		}

		private enum DisplayState
		{
			Unknown,
			Show,
			Hide,
			Swap
		}

		public enum MenuStateType
		{
			Wait,
			Open,
			Cancel
		}

		[global::System.SerializableAttribute]
		public class BoostConfigData
		{
			public readonly int BOOST_AUTO_RECOVER_MAX;

			public readonly int BOOST_HAVE_MAX;

			public BoostConfigData()
			{
				BOOST_AUTO_RECOVER_MAX = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBoostAutoRecoverMax();
				BOOST_HAVE_MAX = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("boost_max_count");
			}
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Action _003C_003E9__164_1;

			public static global::System.Action _003C_003E9__164_3;

			internal void _003COnClickBlockListButton_003Eb__164_1()
			{
			}

			internal void _003COnClickBlockListButton_003Eb__164_3()
			{
			}
		}

		private global::UnityEngine.Vector3 screenDisplayHidePosition;

		private bool cachedScreenDisplayHidePosition;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh rankText;

		[global::UnityEngine.SerializeField]
		private UIPartsGaugeExp rankExpGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh liveBoostText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject liveBoostRecoverCountObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh liveBoostRecoverCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh currencyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh currencyPaidText;

		[global::UnityEngine.SerializeField]
		private TweenPosition playerInfoTween;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup backUIScreenCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton backUIScreenButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup menuButtonCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup screenNameCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage screenNameImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText screenSubNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage iconRankImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject playerInfoCover;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject rankRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject currencyRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject currencyPaidRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject liveBoostRoot;

		

		

		

		[global::UnityEngine.SerializeField]
		private EventItemHeaderExtension eventItemHeader;

		

		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton menuButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _menuButtonPadding;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject menuBadge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton liveBoostButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton currencyButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage iconJewelImage;

		

		

		[global::UnityEngine.SerializeField]
		private BlockListButton blockListButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton communityReportButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton idCopyButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup optionButtonFadeRoot;

		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _playerRankButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _nextPlayerRankExpBalloon;

		private IScreenInOutAnim screenInOutAnim;

		public static BoostConfigData boostConfigData;

		private DisplayState screenDisplayState;

		private DisplayState backUIScreenDisplayState;

		private DisplayState menuButtonDisplayState;

		private DisplayState screenNameDisplayState;

		private DisplayState playerInfoDisplayState;

		private HeaderCategory currentHeaderCategory = HeaderCategory.Default;

		private global::System.Action<global::Sekai.HeaderCategory> swapCurrentHeaderAction;

		private HeaderExtensionBase currentHeaderExtension;

		public global::System.Action OnClickHeaderAction;

		public global::System.Func<global::Sekai.ScreenLayerHeader.MenuStateType> OnClickMenu;

		private bool enableButton;

		private int boostAutoRecoverMax;

		private BoostData _boostData;

		public HeaderCategory CurrentHeaderCategory => currentHeaderCategory;

		public MenuStateType MenuState { get; set; } = MenuStateType.Open;

		

		public global::Sekai.UI.CustomButton LiveBoostButton => liveBoostButton;

		public global::System.Action<global::Sekai.BlockListButton.BlockStatus> OnChangeBlockListEvent { get; set; }

		public bool EnableMenuButton
		{
			get
			{
				return menuButton.enabled;
			}
			set
			{
				menuButton.enabled = value;
			}
		}

		public bool IsMenuButtonShown => menuButtonDisplayState == DisplayState.Show;

		public bool EnableBackUIScreen
		{
			get
			{
				return backUIScreenButton.enabled;
			}
			set
			{
				backUIScreenButton.enabled = value;
			}
		}

		public bool EnableButton
		{
			get
			{
				return enableButton;
			}
			set
			{
				global::Sekai.UI.CustomButton customButton = currencyButton;
				global::Sekai.UI.CustomButton customButton2 = menuButton;
				global::Sekai.UI.CustomButton customButton3 = liveBoostButton;
				customButton.enabled = value;
				customButton3.enabled = value;
				customButton2.enabled = value;
				enableButton = value;
			}
		}

		public bool EnableLiveBoostButton
		{
			get
			{
				return liveBoostButton.enabled;
			}
			set
			{
				liveBoostButton.enabled = value;
			}
		}

		public bool EnableCurrencyButton
		{
			get
			{
				return currencyButton.enabled;
			}
			set
			{
				currencyButton.enabled = value;
			}
		}

		public bool AutoUpdateRankEnabled { get; set; }

		public global::UnityEngine.RectTransform RankIconRectTransform => iconRankImage.rectTransform;

		public global::UnityEngine.RectTransform JewelIconRectTransform => iconJewelImage.rectTransform;

		protected override void OnBoot(BootArgBase bootArg)
		{
			if (bootArg != null)
			{
				_boostData = bootArg as BoostData;
				BoostData boostData = bootArg as BoostData;
			}
			else
			{
				_boostData = null;
			}
			AutoUpdateRankEnabled = true;
			ScreenBootDone();
			boostConfigData = new BoostConfigData();
		}

		protected override void OnInitComponent()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			UpdatePlayerInfo();
			currentHeaderExtension?.UpdateInfo();
			HideBackUIScreen();
			SetupOnUpdateUserDataCallBack();
			SetActivePlayerInfoHeader((HeaderCategory)0);
			ScreenManager.Instance.BackKeyChecker.BackButton = backUIScreenButton;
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
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateUserInformation -= OnUpdateUserData;
		}

		protected override void OnExited()
		{
			ScreenManager.Instance.BackKeyChecker.BackButton = null;
		}

		protected override void OnExitScene()
		{
		}

		private void OnUpdateUserData(UserInformationModel information)
		{
			UpdatePlayerInfo();
			currentHeaderExtension?.UpdateInfo();
		}

		public void ShowScreen(bool isAnim = true)
		{
			if (screenDisplayState == DisplayState.Show)
			{
				return;
			}
			screenDisplayState = DisplayState.Show;
			if (isAnim)
			{
				if (!screenData.EnableTapScreenAnimation)
				{
					ScreenManager.Instance.DisableTapScreen(this);
				}
				PlayShowAnimation();
			}
			else
			{
				OnFinishShowAnim();
				screenRootObject.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
		}

		public void ShowScreenImmediate()
		{
			ShowScreen(isAnim: false);
			global::UnityEngine.CanvasGroup component = screenRootObject.GetComponent<global::UnityEngine.CanvasGroup>();
			if (component != null)
			{
				component.blocksRaycasts = true;
			}
		}

		public void SetActivePlayerInfoHeader(HeaderCategory category)
		{
			currentHeaderCategory = category;
			if ((((uint)category >> 8) & 1) << 8 == 0)
			{
				HideMenuButton(isAnim: false);
			}
			else
			{
				ShowMenuButton(isAnim: false);
			}
			rankRoot.SetActive((category & HeaderCategory.Rank) != 0);
			currencyRoot.SetActive((((uint)category >> 1) & 1) != 0);
			currencyPaidRoot.SetActive((((uint)category >> 10) & 1) != 0);
			liveBoostRoot.SetActive((((uint)category >> 2) & 1) != 0);
			
			
			
			eventItemHeader.gameObject.SetActive((((uint)category >> 6) & 1) != 0);
			
			
		}

		private void PlayShowAnimation()
		{
			DestroyScreenInOutAnimation();
			CacheScreenDisplayHidePosition();
			screenInOutAnim = CreateSlideInOutAnimation(screenDisplayHidePosition, global::UnityEngine.Vector3.zero);
			screenInOutAnim.Play(OnFinishShowAnim);
		}

		private void CacheScreenDisplayHidePosition()
		{
			if (!cachedScreenDisplayHidePosition)
			{
				cachedScreenDisplayHidePosition = true;
				float y = ScreenManager.Instance.ContentSize.y;
				screenDisplayHidePosition = new global::UnityEngine.Vector3
				{
					y = y * 1.2f * 0.25f
				};
			}
		}

		private void OnFinishShowAnim()
		{
			DestroyScreenInOutAnimation();
			if (!screenData.EnableTapScreenAnimation)
			{
				ScreenManager.Instance.EnableTapScreen(this);
			}
		}

		private IScreenInOutAnim CreateSlideInOutAnimation(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 target)
		{
			ScreenSlideInOut screenSlideInOut = screenRootObject.AddComponent<ScreenSlideInOut>();
			screenSlideInOut.Setup(screenRootObject);
			screenSlideInOut.SetVector(start, target);
			return screenSlideInOut;
		}

		private void DestroyScreenInOutAnimation()
		{
			IScreenInOutAnim screenInOutAnim = this.screenInOutAnim;
			if (screenInOutAnim == null)
			{
				return;
			}
			screenInOutAnim.Destory();
			IScreenInOutAnim screenInOutAnim2 = this.screenInOutAnim;
			if (screenInOutAnim2 != null)
			{
				bool flag = screenInOutAnim2 is ScreenInOutAnimBase;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				ScreenInOutAnimBase screenInOutAnimBase = screenInOutAnim2 as ScreenInOutAnimBase;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			UnityEngine.Object.Destroy(screenInOutAnim2 as ScreenInOutAnimBase);
			this.screenInOutAnim = null;
		}

		public void HideScreen(bool isAnim = true)
		{
			if (screenDisplayState == DisplayState.Hide)
			{
				return;
			}
			screenDisplayState = DisplayState.Hide;
			if (isAnim)
			{
				if (!screenData.EnableTapScreenAnimation)
				{
					ScreenManager.Instance.DisableTapScreen(this);
				}
				PlayHideAnimation();
			}
			else
			{
				OnFinishHideAnim();
				CacheScreenDisplayHidePosition();
				screenRootObject.transform.localPosition = screenDisplayHidePosition;
			}
		}

		private void PlayHideAnimation()
		{
			DestroyScreenInOutAnimation();
			CacheScreenDisplayHidePosition();
			screenInOutAnim = CreateSlideInOutAnimation(screenRootObject.transform.localPosition, screenDisplayHidePosition);
			screenInOutAnim.Play(OnFinishHideAnim);
		}

		private void OnFinishHideAnim()
		{
			if (!screenData.EnableTapScreenAnimation)
			{
				ScreenManager.Instance.EnableTapScreen(this);
			}
			DestroyScreenInOutAnimation();
		}

		private void UpdateDisplay()
		{
			UpdatePlayerInfo();
			currentHeaderExtension?.UpdateInfo();
		}

		public void UpdatePlayerInfo()
		{
			UpdateExp();
			UpdateLiveBoostText();
			bool flag = UpdateLiveBoostCount();
			// ReSekai: offline there is no charged currency (only the server sends it). Without this the NullReferenceException
			// stopped OnInitComponent here, so the header's back button never reached the back key and the screen's AddScreen
			// stopped half way (原版界面, the user's own log of 2026-12-13). The jewel counts stay as the prefab has them.
			global::Sekai.ChargedCurrency charged = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information?.chargedCurrency;
			if (charged != null)
			{
				currencyText.SetText(charged.Total.ToString());
				currencyPaidText.SetText(charged.paid.ToString());
			}
			
		}

		public void UpdateExp()
		{
			if (AutoUpdateRankEnabled)
			{
				SetRankInfo(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.rank, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.totalExp);
			}
		}

		public void SetRankInfo(int rank, int totalExp, bool enabledPlayerRankExpButton = true)
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = rankText;
			int num = rank;
			customTextMesh.SetText(num.ToString());
			int lvMax = LevelUtility.GetLvMax("user");
			int needsLvUpExp = LevelUtility.GetNeedsLvUpExp("user", (num + 1 < 1) ? 1 : ((num + 1 <= lvMax) ? (num + 1) : lvMax));
			rankExpGauge.Setup(expNeedNowLv: LevelUtility.GetNeedsLvUpExp("user", num), lvNow: num, lvMax: lvMax, afterTotalExp: totalExp, expNeedNextLv: needsLvUpExp);
			SetupShowPlayerRankExpBalloonButton(num, lvMax, needsLvUpExp, totalExp, enabledPlayerRankExpButton);
		}

		private void SetupShowPlayerRankExpBalloonButton(int rank, int rankMax, int expNeedNextLv, int playerTotalExp, bool enabledPlayerRankExpButton)
		{
			_playerRankButton.interactable = enabledPlayerRankExpButton;
			string text = ((rank != rankMax) ? string.Format(WordingManager.Get("MSG_NEXT_PLAYER_EXP"), expNeedNextLv - playerTotalExp) : WordingManager.Get("MSG_NEXT_PLAYER_EXP_MAX"));
			_nextPlayerRankExpBalloon.Initialize();
			_playerRankButton.RemoveAllAndAddListener(() =>
			{
				_nextPlayerRankExpBalloon.Setup(text);
			});
		}

		public void HidePlayerRankExpBalloon()
		{
			_nextPlayerRankExpBalloon.Hide();
		}

		public void SetJewelInfo(int jewel)
		{
			currencyText.SetText(((int)jewel).ToString());
		}

		public void UpdateLiveBoost()
		{
			UpdateLiveBoostText();
			UpdateLiveBoostCount();
		}

		private void UpdateLiveBoostText()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBoostAutoRecoverMax();
			int currentBoost = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost;
			global::Sekai.UI.CustomTextMesh customTextMesh = liveBoostText;
			object arg;
			object arg2;
			string format;
			if (currentBoost > num)
			{
				arg = currentBoost;
				arg2 = num;
				format = "<color=#ff5599>{0}</color>/{1}";
			}
			else
			{
				arg = currentBoost;
				arg2 = num;
				format = "{0}/{1}";
			}
			customTextMesh.SetText(string.Format(format, arg, arg2));
		}

		private bool UpdateLiveBoostCount()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBoostAutoRecoverMax();
			UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			global::UnityEngine.GameObject gameObject = liveBoostRecoverCountObj;
			int currentBoost = instance.CurrentBoost;
			if (currentBoost < num != gameObject.activeSelf)
			{
				liveBoostRecoverCountObj.SetActive(currentBoost < num);
			}
			if (currentBoost < num)
			{
				
				
				int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("boost_recovery_second");
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				
				global::Sekai.UI.CustomTextMesh customTextMesh = liveBoostRecoverCountText;
				
				
				long num5 = masterConfigToInt * 1000L;
				
				
				
				
				long num10 = masterConfigToInt * 1000L;
				
				
				long num13 = masterConfigToInt * 1000L;
				
				
				
				
				long num17 = masterConfigToInt * 1000L;
				
				
				
				
				long num22 = masterConfigToInt * 1000L;
				
				
				long num25 = masterConfigToInt * 1000L;
				
				
				
				
				long num30 = masterConfigToInt * 1000L;
				
				
				
				
				long num35 = masterConfigToInt * 1000L;
				
				
				long num38 = masterConfigToInt * 1000L;
				
				
				
				
				long num43 = masterConfigToInt * 1000L;
				
				
				
				
				long num48 = masterConfigToInt * 1000L;
				
				
				long num51 = masterConfigToInt * 1000L;
				
				
				
				
				long num56 = masterConfigToInt * 1000L;
				
				
				
				
				long num61 = masterConfigToInt * 1000L;
				
				
				long num64 = masterConfigToInt * 1000L;
				
				
				
				
				long num69 = masterConfigToInt * 1000L;
				
				
				
				
				long num74 = masterConfigToInt * 1000L;
				
				
				long num77 = masterConfigToInt * 1000L;
				
				
				int currentBoost2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost;
				
				
				long num81 = masterConfigToInt * 1000L;
				
				
			}
			if (num == boostAutoRecoverMax)
			{
				return false;
			}
			boostAutoRecoverMax = num;
			return true;
		}

		private void UpdateExtension()
		{
			currentHeaderExtension?.UpdateInfo();
		}

		public void ShowBackUIScreen(bool isAnim = true)
		{
			if (backUIScreenDisplayState == DisplayState.Show)
			{
				return;
			}
			global::UnityEngine.CanvasGroup canvasGroup = backUIScreenCanvasGroup;
			backUIScreenDisplayState = DisplayState.Show;
			canvasGroup.interactable = false;
			backUIScreenCanvasGroup.gameObject.SetActive(value: true);
			global::UnityEngine.CanvasGroup canvasGroup2 = backUIScreenCanvasGroup;
			if (isAnim)
			{
				AlphaCanvasGroup(canvasGroup2, 1f, () =>
				{
					backUIScreenCanvasGroup.interactable = true;
				});
			}
			else
			{
				KillAlphaCanvasGroupAnimation(canvasGroup2, callCompleteCallback: false);
				backUIScreenCanvasGroup.alpha = 1f;
				backUIScreenCanvasGroup.interactable = true;
			}
		}

		public void HideBackUIScreen(bool isAnim = true)
		{
			if (backUIScreenDisplayState == DisplayState.Hide)
			{
				return;
			}
			global::UnityEngine.CanvasGroup canvasGroup = backUIScreenCanvasGroup;
			backUIScreenDisplayState = DisplayState.Hide;
			canvasGroup.interactable = false;
			global::UnityEngine.CanvasGroup canvasGroup2 = backUIScreenCanvasGroup;
			if (isAnim)
			{
				AlphaCanvasGroup(canvasGroup2, 0f, () =>
				{
					backUIScreenCanvasGroup.gameObject.SetActive(value: false);
				});
			}
			else
			{
				KillAlphaCanvasGroupAnimation(canvasGroup2, callCompleteCallback: false);
				backUIScreenCanvasGroup.alpha = 0f;
				backUIScreenCanvasGroup.gameObject.SetActive(value: false);
			}
		}

		/// <summary>
		/// SekaiMV: the game's menu (top right) leads to screens this app does not have (the costume screen is its only game
		/// screen), so the button stays hidden whatever a screen's header asks for.
		/// </summary>
		public void ShowMenuButton(bool isAnim = true)
		{
			HideMenuButton(isAnim: false);
		}

		public void HideMenuButton(bool isAnim = true)
		{
			if (menuButtonDisplayState == DisplayState.Hide)
			{
				return;
			}
			global::UnityEngine.CanvasGroup canvasGroup = menuButtonCanvasGroup;
			menuButtonDisplayState = DisplayState.Hide;
			canvasGroup.interactable = false;
			global::UnityEngine.CanvasGroup canvasGroup2 = menuButtonCanvasGroup;
			if (isAnim)
			{
				AlphaCanvasGroup(canvasGroup2, 0f, () =>
				{
					menuButtonCanvasGroup.gameObject.SetActive(value: false);
					_menuButtonPadding.gameObject.SetActive(value: false);
				});
			}
			else
			{
				KillAlphaCanvasGroupAnimation(canvasGroup2, callCompleteCallback: false);
				menuButtonCanvasGroup.alpha = 0f;
				menuButtonCanvasGroup.gameObject.SetActive(value: false);
				_menuButtonPadding.gameObject.SetActive(value: false);
			}
		}

		private void KillAlphaCanvasGroupAnimation(global::UnityEngine.CanvasGroup canvasGroup, bool callCompleteCallback)
		{
			global::DG.Tweening.DOTween.Kill(name + canvasGroup.name, callCompleteCallback);
		}

		private void AlphaCanvasGroup(global::UnityEngine.CanvasGroup canvasGroup, float endValue, global::DG.Tweening.TweenCallback onComplete = null)
		{
			string id = name + canvasGroup.name;
			KillAlphaCanvasGroupAnimation(canvasGroup, callCompleteCallback: false);
			float alpha = canvasGroup.alpha;
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => alpha, (float a) =>
			{
				global::UnityEngine.CanvasGroup canvasGroup2 = canvasGroup;
				alpha = a;
				canvasGroup2.alpha = a;
			}, endValue, 0.2f);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)id);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
			((global::DG.Tweening.Tweener)t).OnComplete(onComplete);
		}

		public void SetScreenName(string screenName)
		{
			screenNameImage.SpriteName = screenName;
			screenNameImage.SetNativeSize();
		}

		public void SetScreenSubName(string screenSubName)
		{
			screenSubNameText.SetWordingText(screenSubName);
		}

		public void SetScreenSubName(string screenSubName, params object[] args)
		{
			screenSubNameText.SetWordingText(screenSubName, args);
		}

		public void SetScreenSubNameText(string text)
		{
			screenSubNameText.text = text;
		}

		public void ShowScreenName(bool isAnim = true)
		{
			if (screenNameDisplayState != DisplayState.Show)
			{
				global::UnityEngine.CanvasGroup canvasGroup = screenNameCanvasGroup;
				screenNameDisplayState = DisplayState.Show;
				canvasGroup.gameObject.SetActive(value: true);
				AlphaScreenName(1f, () =>
				{
					screenNameCanvasGroup.interactable = true;
				});
			}
		}

		public void HideScreenName(bool isAnim = true)
		{
			if (screenNameDisplayState != DisplayState.Hide)
			{
				screenNameDisplayState = DisplayState.Hide;
				AlphaScreenName(0f, () =>
				{
					screenNameCanvasGroup.gameObject.SetActive(value: false);
				});
			}
		}

		private void AlphaScreenName(float endValue, global::DG.Tweening.TweenCallback onComplete = null)
		{
			string text = name + "_screenName";
			int num = global::DG.Tweening.DOTween.Kill(text);
			float alpha = screenNameCanvasGroup.alpha;
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => alpha, (float a) =>
			{
				ScreenLayerHeader screenLayerHeader = this;
				alpha = a;
				screenLayerHeader.screenNameCanvasGroup.alpha = a;
			}, endValue, 0.2f);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)text);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
			((global::DG.Tweening.Tweener)t).OnComplete(onComplete);
		}

		public void UpdateExtensionHeader(HeaderCategory headerCategory, global::System.Action<global::Sekai.HeaderExtensionBase> onInitialize = null)
		{
			if (currentHeaderExtension != null && currentHeaderExtension.HeaderCategory == headerCategory)
			{
				currentHeaderExtension.OnInitialize = onInitialize;
				return;
			}
			HeaderExtensionBase showExtensionHeader = GetShowExtensionHeader(headerCategory);
			if (!(showExtensionHeader == null))
			{
				currentHeaderExtension = showExtensionHeader;
				currentHeaderExtension.OnInitialize = onInitialize;
				currentHeaderExtension.Initialize();
			}
		}

		private HeaderExtensionBase GetShowExtensionHeader(HeaderCategory category)
		{
			
		 return default; }

		public void InitializeExtension()
		{
			currentHeaderExtension?.Initialize();
		}

		public void ShowCurrentHeaderType(HeaderCategory category, bool isShowAnim = true)
		{
			if (currentHeaderCategory != category)
			{
				global::System.Action<global::Sekai.HeaderCategory> action = swapCurrentHeaderAction;
				if (action == null)
				{
					ShowPlayerInfo(isShowAnim);
					return;
				}
				action(category);
			}
			ShowPlayerInfo(isShowAnim);
		}

		public void ShowPlayerInfo(bool isAnim = true)
		{
			if ((playerInfoDisplayState | DisplayState.Hide) != DisplayState.Swap)
			{
				playerInfoDisplayState = DisplayState.Show;
				swapCurrentHeaderAction = SetActivePlayerInfoHeader;
				playerInfoTween.gameObject.SetActive(value: true);
				playerInfoTween.ClearCallback();
				playerInfoTween.Play(TweenBase.PlayDirection.Forward);
				if (!isAnim)
				{
					playerInfoTween.ForceFinish();
				}
			}
		}

		public void HidePlayerInfo(bool isAnim = true)
		{
			if (playerInfoDisplayState != DisplayState.Hide)
			{
				playerInfoTween.ClearCallback();
				playerInfoDisplayState = DisplayState.Hide;
				swapCurrentHeaderAction = SetActivePlayerInfoHeader;
				playerInfoTween.SetCallback((TweenBase t) =>
				{
					playerInfoTween.gameObject.SetActive(value: false);
				});
				playerInfoTween.Play(TweenBase.PlayDirection.Back);
				if (!isAnim)
				{
					playerInfoTween.ForceFinish();
				}
			}
		}

		public void HeaderSwap(HeaderCategory category)
		{
			HeaderCategory category2 = category;
			if (currentHeaderCategory == category && playerInfoDisplayState == DisplayState.Show)
			{
				return;
			}
			if (category != 0)
			{
				playerInfoDisplayState = DisplayState.Swap;
				swapCurrentHeaderAction = HeaderSwap;
				playerInfoTween.ClearCallback();
				playerInfoTween.SetCallback((TweenBase _) =>
				{
					SetActivePlayerInfoHeader(category2);
					playerInfoTween.ClearCallback();
					playerInfoTween.SetCallback((TweenBase tweenBase) =>
					{
						playerInfoDisplayState = DisplayState.Show;
					});
					playerInfoTween.Play(TweenBase.PlayDirection.Forward);
					playerInfoTween.gameObject.SetActive(value: true);
				});
				playerInfoTween.Play(TweenBase.PlayDirection.Back);
			}
			else
			{
				global::CP.LogUtility.LogError("ヘッダー指定がありません。");
			}
		}

		public void VisiblePlayerInfoCover(bool visible)
		{
			playerInfoCover.SetActive(visible);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickBoostRecovery()
		{
			OnClickHeaderAction?.Invoke();
			global::Sekai.UI.BoostRecoveryDialog.OpenBoostRecoveryDialog();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCurrencyUp()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.CrystalShop);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickBackUIScreen()
		{
			ScreenManager.Instance.BackUIScreen();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickMenuButton()
		{
			StartCoroutine(CheckMenuDialog());
		}

		

		

		public void CallEventChangeFriendStatus(long userId, bool canRequest)
		{
			
			
		}

		public void ActiveFriendButton(global::System.Action onClick)
		{
			
			
			optionButtonFadeRoot.alpha = 0f;
			optionButtonFadeRoot.DOFade(1f, 0.1f);
		}

		public void DeactiveFriendButton()
		{
			
			int num = optionButtonFadeRoot.DOKill();
			
		}

		public void ActiveBlockListButton(long userId)
		{
			if (!global::CP.GameObjectUtility.IsNull(blockListButton))
			{
				blockListButton.gameObject.SetActive(value: true);
				blockListButton.UpdateStatus(userId);
				blockListButton.OnClickEvent = OnClickBlockListButton;
			}
		}

		public void DeactiveBlockListButton()
		{
			if (!global::CP.GameObjectUtility.IsNull(blockListButton))
			{
				blockListButton.gameObject.SetActive(value: false);
			}
		}

		public void UpdateBlockListButtonStatus(long userId)
		{
			if (!global::CP.GameObjectUtility.IsNull(blockListButton))
			{
				blockListButton.UpdateStatus(userId);
			}
		}

		public void OnClickBlockListButton(BlockListButton.BlockStatus status)
		{
			BlockListButton.BlockStatus status2 = status;
			ScreenManager instance = ScreenManager.Instance;
			global::System.Action onClickOK;
			global::System.Action action;
			string okButtonLabelKey;
			string messageBodyKey;
			string titleKey;
			if (status != BlockListButton.BlockStatus.block)
			{
				onClickOK = () =>
				{
					OnChangeBlockListEvent(status2);
				};
				action = () =>
				{
				};
				okButtonLabelKey = "WORD_BLOCK";
				messageBodyKey = "MSG_BLOCK_LIST_BLOCK_CONFIRM";
				titleKey = "MSG_BLOCK_LIST_BLOCK_CONFIRM_DIALOG_TITLE";
			}
			else
			{
				onClickOK = () =>
				{
					OnChangeBlockListEvent(status2);
				};
				action = () =>
				{
				};
				okButtonLabelKey = "WORD_RELEASE";
				messageBodyKey = "MSG_BLOCK_LIST_UNBLOCK_CONFIRM";
				titleKey = "WORD_BLOCK_LIST_UNBLOCK_DIALOG_TITLE";
			}
			Common2ButtonDialog common2ButtonDialog = instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, titleKey, messageBodyKey, okButtonLabelKey, "WORD_CANCEL", onClickOK, action);
		}

		public void ActiveCommunityReportButton(global::System.Action onClick, long userId)
		{
			communityReportButton.onClick.AddListener(() =>
			{
				onClick?.Invoke();
			});
			communityReportButton.gameObject.SetActive(value: true);
			optionButtonFadeRoot.alpha = 0f;
			global::DG.Tweening.Tweener tweener = optionButtonFadeRoot.DOFade(1f, 0.1f);
			EnabledCommunityReportButton(userId);
		}

		public void EnabledCommunityReportButton(long userId)
		{
			bool flag = CommunityReportUtility.CanReportUserId(userId);
			global::Sekai.UI.CustomButton customButton = communityReportButton;
			if (flag)
			{
				customButton.HideCover();
			}
			else
			{
				customButton.ShowCover();
			}
			communityReportButton.enabled = flag;
		}

		public void DetectiveCommunityReportButton()
		{
			communityReportButton.onClick.RemoveAllListeners();
			int num = optionButtonFadeRoot.DOKill();
			communityReportButton.gameObject.SetActive(value: false);
		}

		public void ActiveIdCopyButton(global::System.Action onClick)
		{
			idCopyButton.onClick.AddListener(() =>
			{
				onClick?.Invoke();
			});
			idCopyButton.gameObject.SetActive(value: true);
			optionButtonFadeRoot.alpha = 0f;
			optionButtonFadeRoot.DOFade(1f, 0.1f);
		}

		public void DeactiveIdCopyButton()
		{
			idCopyButton.onClick.RemoveAllListeners();
			int num = optionButtonFadeRoot.DOKill();
			idCopyButton.gameObject.SetActive(value: false);
		}

		private global::System.Collections.IEnumerator CheckMenuDialog()
		{
			OnClickHeaderAction?.Invoke();
			MenuState = OnClickMenu?.Invoke() ?? MenuStateType.Open;
			while (true)
			{
				switch (MenuState)
				{
				case MenuStateType.Wait:
					yield return null;
					break;
				default:
					yield break;
				case MenuStateType.Open:
					ShowMenu();
					yield break;
				}
			}
		}

		private void ShowMenu()
		{
			BoostData boostData = _boostData;
			if (boostData != null)
			{
				global::System.Action onSelectedMenu = boostData.OnSelectedMenu;
				if (onSelectedMenu == null)
				{
					DialogUtility.ShowMenu();
				}
				else
				{
					onSelectedMenu();
				}
			}
			else
			{
				DialogUtility.ShowMenu();
			}
		}

		private void Update()
		{
			if (state == State.Playing && UpdateLiveBoostCount())
			{
				UpdateLiveBoostText();
			}
		}

		public void RefreshUnreadNewsNoti()
		{
			
		}

		public void ShowAppealBalloon()
		{
			global::System.Collections.Generic.List<string> appealMessageListByType = AppealUtility.GetAppealMessageListByType(MasterAppeal.TargetType.billing_shop);
			
		}

		public void SetupOnUpdateUserDataCallBack()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateUserInformation += OnUpdateUserData;
		}

		public void HideAppealBalloon(float duration = 0f)
		{
			
		}
	}
}
