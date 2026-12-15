#define UNITY_ANDROID
#define UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sekai.Extensions;
using Sekai.Live;
using Sekai.ScreenLayerExtention;

using Sekai.UI;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class ScreenManager : global::UnityEngine.MonoBehaviour
	{
		public class SceneBackKeyHandler
		{
			public global::System.Action OnExecuteBackKeyProcess;

			public bool EnableBackKeyProcess;
		}

		public enum BlurStackDirection
		{
			Forward,
			Back
		}

		public enum BlurDialogProcessState
		{
			Ready,
			Opening
		}

		public class BlurLayerTarget : global::System.IEquatable<global::Sekai.ScreenManager.BlurLayerTarget>
		{
			private IBlurTarget Target { get; }

			public global::UnityEngine.GameObject TargetObject { get; }

			public DisplayLayerType LayerType { get; }

			public global::UnityEngine.Canvas TargetCanvas => TargetObject.GetComponent<global::UnityEngine.Canvas>();

			public bool EnableBlur => Target.EnableBlur;

			public bool ExistsTarget
			{
				get
				{
					if (Target != null)
					{
						return TargetObject != null;
					}
					return false;
				}
			}

			public BlurLayerTarget(IBlurTarget target, global::UnityEngine.GameObject targetObject, DisplayLayerType layerType)
			{
				Target = target;
				TargetObject = targetObject;
				LayerType = layerType;
				TargetObject.SetLayer(global::UnityEngine.LayerMask.NameToLayer(DefaultLayerName), needSetChildren: false);
			}

			public void AddCanvasCopyFrom(global::UnityEngine.Canvas baseCanvas)
			{
				global::UnityEngine.Canvas orAddComponentCopyFrom = TargetObject.GetOrAddComponentCopyFrom(baseCanvas);
				orAddComponentCopyFrom.sortingOrder += 1;
				global::Sekai.Utility.ComponentUtility.GetOrAddComponentCopyFrom(other: baseCanvas.gameObject.GetComponent<global::UnityEngine.UI.GraphicRaycaster>(), self: TargetObject);
			}

			public void RemoveCanvasIfExists()
			{
				TargetObject.RemoveComponentIfExists<global::UnityEngine.UI.GraphicRaycaster>();
				TargetObject.RemoveComponentIfExists<global::UnityEngine.Canvas>();
			}

			public bool Equals(BlurLayerTarget other)
			{
				if (other != null)
				{
					if ((object)TargetObject != other.TargetObject)
					{
						return false;
					}
					DisplayLayerType displayLayerType = other.LayerType;
					return LayerType.Equals(displayLayerType);
				}
				return false;
			}

			private void SetLayer(string layerName)
			{
				TargetObject.SetLayer(global::UnityEngine.LayerMask.NameToLayer(layerName), needSetChildren: false);
			}
		}

		public const float SCREEN_TRANSITION_TIME = 0.2f;

		public static readonly global::UnityEngine.Vector2 BASE_SCREEN_SIZE = ScreenManagerConstants.BASE_SCREEN_SIZE;

		private const string DIALOG_PREFAB_PATH_BASE = "Dialog/";

		private static readonly string EffectOverlayLayerName = "EffectOverlay";

		private static ScreenManager instance = null;

		private ScreenLayerState currentUI;

		private ScreenLayerState nextUI;

		private ScreenLayerState prevUI;

		private global::CP.LimitedStack<global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase>> uiScreenStack;

		private global::UnityEngine.Vector2 screenToUIRatio;

		private global::UnityEngine.Vector2 baseScreenToUIRatio;

		private global::UnityEngine.RectTransform rootRect;

		private global::UnityEngine.Canvas rootCanvas;

		private global::UnityEngine.CanvasGroup rootCanvasGroup;

		private ScreenCanvasScaler rootCanvasScaler;

		private float rootScale;

		private float inverseRootScale;

		private global::UnityEngine.Vector2 contentSize;

		private global::UnityEngine.Color fadeInColor;

		private global::UnityEngine.Color fadeOutColor;

		private global::UnityEngine.Camera mainUICamera;

		private global::UnityEngine.Camera backUICamera;

		private ScreenCameraStack cameraStack;

		private global::System.Collections.Generic.Dictionary<global::Sekai.DisplayLayerType, global::UnityEngine.GameObject> displayLayersCache;

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, bool>> disableTapCommandObjects;

		private global::System.Collections.IEnumerator changeUILayerCoroutine;

		public global::System.Action<bool> OnBackUIScreenOverride;

		public bool IsAutoClearBackUIScreenOverride;

		private global::System.Collections.Generic.List<global::Sekai.DialogBase> dialogQueue;

		private global::System.Action onFinishDialogQueue;

		private global::Sekai.ScreenLayerExtention.IBgmPlayer layerBgmPlayer;

		private global::Sekai.ScreenLayerExtention.IBackgroundChanger layerBackgroundChanger;

		private APIExecutor apiExecutor;

		private global::System.Collections.Generic.List<global::Sekai.ChainDialogPlayer> dialogQueuePlayers;

		private global::Sekai.Live.ScreenConfig.ScreenSize screenSize;

		public global::System.Action<global::Sekai.MenuScreenType> OnChangeUILayer;

		public global::System.Action<global::Sekai.Live.ScreenConfig.ScreenSize> OnChangeScreenSize;

		public global::System.Action OnExecuteBackKeyProcess;

		private global::System.Collections.Generic.Dictionary<global::Sekai.SceneManager.Scene, global::Sekai.ScreenManager.SceneBackKeyHandler> _sceneBackKeyHandlers;

		public global::System.Collections.Generic.List<global::Sekai.MenuScreenType> MaintainableScreenList;

		protected ScreenLayerDataList entryScreenLayers;

		protected global::System.Collections.Generic.Dictionary<global::Sekai.MenuScreenType, global::Sekai.ScreenLayerState> screenMap;

		[global::UnityEngine.SerializeField]
		protected ColorFader fadeController;

		[global::UnityEngine.SerializeField]
		private int uiCameraPriority;

		private static readonly string uiBlurLayerManagerPrefabPath = "UI/Blur/UIBlurLayerManager";

		private static readonly string DefaultLayerName = "UI";

		private static readonly string BlurLayerName = "BlurUI";

		private static readonly global::System.Collections.Generic.List<global::Sekai.SceneManager.Scene> EnableBlurSceneList = new global::System.Collections.Generic.List<global::Sekai.SceneManager.Scene>
		{
			SceneManager.Scene.OutGame,
			SceneManager.Scene.MusicScoreMaker
		};

		private UIBlurLayerManager uiBlurLayerManager;

		private readonly global::System.Collections.Generic.List<global::Sekai.ScreenManager.BlurLayerTarget> blurTargets;

		private global::System.Threading.CancellationTokenSource _blurSettingCts;

		private UIBlurLayerManager.Mode blurCaptureModeCached;

		private BlurDialogProcessState blurDlalogProcessState;

		private global::System.Collections.Generic.Queue<(global::Sekai.ScreenManager.BlurLayerTarget, global::Sekai.ScreenManager.BlurStackDirection)> blurQueue;

		public global::System.Action OnExecuteMysekaiBackKeyProcess
		{
			get
			{
				return GetSceneBackKeyHandler(SceneManager.Scene.Mysekai).OnExecuteBackKeyProcess;
			}
			set
			{
				GetSceneBackKeyHandler(SceneManager.Scene.Mysekai).OnExecuteBackKeyProcess = value;
			}
		}

		public bool EnableMysekaiBackKeyProcess
		{
			get
			{
				return GetSceneBackKeyHandler(SceneManager.Scene.Mysekai).EnableBackKeyProcess;
			}
			set
			{
				GetSceneBackKeyHandler(SceneManager.Scene.Mysekai).EnableBackKeyProcess = value;
			}
		}

		public static ScreenManager Instance
		{
			get
			{
				if (instance == null)
				{
					global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find("CanvasRoot");
					if (global::CP.GameObjectUtility.IsNull(gameObject))
					{
						return instance;
					}
					instance = gameObject.GetComponent<ScreenManager>();
				}
				return instance;
			}
		}

		public static bool ExistsInstance => instance != null;

		public object BootArgObject { get; set; }

		public global::UnityEngine.Vector2 ScreenToUIRatio => screenToUIRatio;

		public global::UnityEngine.Vector2 ContentSize => contentSize;

		public global::UnityEngine.Vector2 BaseScreenToUIRatio => baseScreenToUIRatio;

		public float RootScale => rootScale;

		public float InverseRootScale => inverseRootScale;

		public global::UnityEngine.Canvas RootCanvas => rootCanvas;

		public global::UnityEngine.Camera RenderCamera => rootCanvas.worldCamera;

		public bool IsUILayerWorking => changeUILayerCoroutine != null;

		public global::CP.LimitedStack<global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase>> UiScreenStack => uiScreenStack;

		public bool IsPlayFading
		{
			get
			{
				if (fadeController != null)
				{
					return fadeController.IsPlayFading;
				}
				return false;
			}
		}

		public ScreenCameraStack CameraStack => cameraStack;

		public bool IsActiveDialogQueue => dialogQueue.Count > 0;

		public bool IsContentSizeFixed => contentSize.x > 0f;

		public bool IsPopUIScreen { get; private set; }

		public BackKeyChecker BackKeyChecker { get; set; }

		public global::System.Action GetSceneExecuteBackKeyProcess(SceneManager.Scene scene)
		{
			return GetSceneBackKeyHandler(scene).OnExecuteBackKeyProcess;
		}

		public void SetSceneExecuteBackKeyProcess(SceneManager.Scene scene, global::System.Action action)
		{
			GetSceneBackKeyHandler(scene).OnExecuteBackKeyProcess = action;
		}

		public bool GetSceneEnableBackKeyProcess(SceneManager.Scene scene)
		{
			return GetSceneBackKeyHandler(scene).EnableBackKeyProcess;
		}

		public void SetSceneEnableBackKeyProcess(SceneManager.Scene scene, bool enable)
		{
			GetSceneBackKeyHandler(scene).EnableBackKeyProcess = enable;
		}

		public void RemoveSceneBackKeyHandler(SceneManager.Scene scene)
		{
			_sceneBackKeyHandlers.Remove(scene);
		}

		public SceneBackKeyHandler GetSceneBackKeyHandler(SceneManager.Scene scene)
		{
			SceneBackKeyHandler sceneBackKeyHandler;
			if (_sceneBackKeyHandlers.TryGetValue(scene, out var value))
			{
				sceneBackKeyHandler = value;
			}
			else
			{
				sceneBackKeyHandler = new SceneBackKeyHandler();
				_sceneBackKeyHandlers[scene] = sceneBackKeyHandler;
			}
			return sceneBackKeyHandler;
		}

		public static void SetupInstance(ScreenManager target)
		{
			instance = target;
		}

		private void Awake()
		{
			BackKeyChecker = new BackKeyChecker();
			BackKeyChecker.Initialize(OnBackKey);
			layerBgmPlayer = null;
			layerBackgroundChanger = null;
			entryScreenLayers = LoadEntryScreenLayers();
			screenMap = new global::System.Collections.Generic.Dictionary<global::Sekai.MenuScreenType, global::Sekai.ScreenLayerState>();
			displayLayersCache = new global::System.Collections.Generic.Dictionary<global::Sekai.DisplayLayerType, global::UnityEngine.GameObject>();
			disableTapCommandObjects = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, bool>>();
			OnChangeUILayer = null;
			rootCanvas = GetComponent<global::UnityEngine.Canvas>();
			rootCanvasGroup = GetComponent<global::UnityEngine.CanvasGroup>();
			rootCanvasScaler = GetComponent<ScreenCanvasScaler>();
			rootRect = rootCanvas.GetComponent<global::UnityEngine.RectTransform>();
			apiExecutor = GetComponent<APIExecutor>();
			if (apiExecutor == null)
			{
				apiExecutor = gameObject.AddComponent<APIExecutor>();
			}
			APIExecutor aPIExecutor = apiExecutor;
			aPIExecutor.SetupInstance(aPIExecutor);
			if (entryScreenLayers != null)
			{
				ScreenLayerDataList screenLayerDataList = entryScreenLayers;
				int num = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.ScreenLayerData> entries = screenLayerDataList.Entries;
					if (num >= entries.Count)
					{
						break;
					}
					ScreenLayerData screenLayerData = entries[num];
					if (!(screenLayerData == null) && !screenMap.ContainsKey(screenLayerData.ScreenType))
					{
						ScreenLayerState screenLayerState = new ScreenLayerState();
						screenLayerState.Data = screenLayerData;
						screenMap.Add(screenLayerData.ScreenType, screenLayerState);
					}
					screenLayerDataList = entryScreenLayers;
					num++;
				}
			}
			foreach (object value in global::System.Enum.GetValues(typeof(DisplayLayerType)))
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.GameObject layerObject = GetLayerObject((DisplayLayerType)value);
				if (!(layerObject == null))
				{
					disableTapCommandObjects.Add(layerObject.name, new global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, bool>());
				}
			}
			disableTapCommandObjects.Add("all", new global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, bool>());
			SetUpScreenResolution();
			cameraStack = new ScreenCameraStack();
			global::UnityEngine.Camera uICamera = GetUICamera();
			if (uICamera != null)
			{
				cameraStack.SetBaseCamera(uICamera);
			}
			uiScreenStack = new global::CP.LimitedStack<global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase>>(16);
			int width = UnityEngine.Device.Screen.width;
			screenSize.width = width;
			int height = UnityEngine.Device.Screen.height;
			screenSize.height = height;
			global::System.Delegate obj = global::System.Delegate.Combine(OnChangeScreenSize, new global::System.Action<global::Sekai.Live.ScreenConfig.ScreenSize>(ForceUpdateScreenResolution));
			if (obj is not null)
			{
				if (!(obj is global::System.Action<global::Sekai.Live.ScreenConfig.ScreenSize> onChangeScreenSize))
				{
					throw new global::System.InvalidCastException();
				}
				OnChangeScreenSize = onChangeScreenSize;
				if (!(obj is global::System.Action<global::Sekai.Live.ScreenConfig.ScreenSize>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				OnChangeScreenSize = null;
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private static ScreenLayerDataList LoadEntryScreenLayers()
		{
			ScreenLayerDataList screenLayerDataList = global::UnityEngine.Resources.Load<ScreenLayerDataList>("Screen/SceneEntry/EntryScreenLayers");
			if (screenLayerDataList == null)
			{
				global::CP.LogUtility.LogError("entryScreenLayersがロードできませんでした path=" + "Screen/SceneEntry/EntryScreenLayers");
				screenLayerDataList = null;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ScreenLayerData> entries = screenLayerDataList.Entries;
				for (int num = 0; num < entries.Count; num++)
				{
					if (entries[num] == null)
					{
						global::CP.LogUtility.LogError(string.Format("entryScreenLayers.Entries[{0}]がnullです。{1}のInspectorを確認してください", num, "Screen/SceneEntry/EntryScreenLayers"));
					}
					entries = screenLayerDataList.Entries;
				}
			}
			return screenLayerDataList;
		}

		private void Start()
		{
			CalcContentsSize();
		}

		private void SetUpScreenResolution()
		{
			float x = BASE_SCREEN_SIZE.x;
			float y = BASE_SCREEN_SIZE.y;
			int height = UnityEngine.Device.Screen.height;
			int width = UnityEngine.Device.Screen.width;
			ScreenCanvasScaler screenCanvasScaler = rootCanvasScaler;
			screenCanvasScaler.matchWidthOrHeight = ((!((float)height / (float)width < y / x)) ? 0f : 1f);
			screenCanvasScaler.ForceUpdate();
			global::UnityEngine.Canvas.ForceUpdateCanvases();
			rootRect.ForceUpdateRectTransforms();
		}

		private void CalcContentsSize()
		{
			global::UnityEngine.Vector2 sizeDelta = rootRect.sizeDelta;
			int width = UnityEngine.Device.Screen.width;
			global::UnityEngine.RectTransform rectTransform = rootRect;
			screenToUIRatio.x = sizeDelta.x / (float)width;
			global::UnityEngine.Vector2 sizeDelta2 = rectTransform.sizeDelta;
			int height = UnityEngine.Device.Screen.height;
			screenToUIRatio.y = sizeDelta2.y / (float)height;
			global::UnityEngine.Vector3 localScale = transform.localScale;
			global::UnityEngine.Canvas canvas = rootCanvas;
			rootScale = localScale.x;
			global::UnityEngine.Vector3 localScale2 = canvas.transform.localScale;
			global::UnityEngine.RectTransform rectTransform2 = rootRect;
			inverseRootScale = 1f / localScale2.x;
			global::UnityEngine.Vector2 sizeDelta3 = rectTransform2.sizeDelta;
			global::UnityEngine.RectTransform rectTransform3 = rootRect;
			contentSize.x = sizeDelta3.x;
			global::UnityEngine.Vector2 sizeDelta4 = rectTransform3.sizeDelta;
			global::UnityEngine.RectTransform rectTransform4 = rootRect;
			contentSize.y = sizeDelta4.y;
			global::UnityEngine.Vector2 sizeDelta5 = rectTransform4.sizeDelta;
			global::UnityEngine.RectTransform rectTransform5 = rootRect;
			float x = BASE_SCREEN_SIZE.x;
			baseScreenToUIRatio.x = sizeDelta5.x / x;
			global::UnityEngine.Vector2 sizeDelta6 = rectTransform5.sizeDelta;
			float y = BASE_SCREEN_SIZE.y;
			baseScreenToUIRatio.y = sizeDelta6.y / y;
		}

		private void ForceUpdateScreenResolution(global::Sekai.Live.ScreenConfig.ScreenSize screenSize)
		{
			SetUpScreenResolution();
			CalcContentsSize();
		}

		private void Update()
		{
			if (UnityEngine.Device.Screen.width != screenSize.width || UnityEngine.Device.Screen.height != screenSize.height)
			{
				int width = UnityEngine.Device.Screen.width;
				screenSize.width = width;
				int height = UnityEngine.Device.Screen.height;
				global::System.Action<global::Sekai.Live.ScreenConfig.ScreenSize> onChangeScreenSize = OnChangeScreenSize;
				screenSize.height = height;
				onChangeScreenSize?.Invoke(screenSize);
			}
			// SekaiMV: on the game's screens the kit's navigator (ReSekaiUguiNav) is the one back on desktop, Esc included;
			// reading Escape here as well went back a second time. Android keeps this path (MVLaunch.NavOwnsBack is false there).
			if (!global::Sekai.MVPlayer.MVLaunch.NavOwnsBack)
			{
				BackKeyChecker?.Check();
			}
		}

		private void OnDestroy()
		{
			screenMap?.Clear();
			screenMap = null;
		}

		public global::UnityEngine.Camera GetUICamera()
		{
			if (mainUICamera == null)
			{
				global::UnityEngine.Transform transform = base.transform.Find("UICamera");
				if (!(transform != null))
				{
					return mainUICamera;
				}
				mainUICamera = transform.GetComponent<global::UnityEngine.Camera>();
			}
			return mainUICamera;
		}

		public global::UnityEngine.Camera GetBackCamera()
		{
			if (backUICamera == null)
			{
				global::UnityEngine.Transform transform = base.transform.Find("UICameraBack");
				if (!(transform != null))
				{
					return backUICamera;
				}
				backUICamera = transform.GetComponent<global::UnityEngine.Camera>();
			}
			return backUICamera;
		}

		public global::UnityEngine.Vector2 WorldToScreenPoint(global::UnityEngine.Vector3 position, global::UnityEngine.Vector2? referencePoint = null)
		{
			global::UnityEngine.Camera uICamera = GetUICamera();
			bool flag = uICamera == null;
			if (!flag)
			{
				float num;
				float num2;
				if (referencePoint.HasValue)
				{
					if (uICamera is null)
					{
						throw new global::System.NullReferenceException();
					}
					float x = referencePoint.GetValueOrDefault().x;
					num = referencePoint.GetValueOrDefault().y;
					num2 = x;
				}
				else
				{
					int width = UnityEngine.Device.Screen.width;
					int height = UnityEngine.Device.Screen.height;
					if (uICamera is null)
					{
						throw new global::System.NullReferenceException();
					}
					num2 = (float)width * 0.5f;
					num = (float)height * 0.5f;
				}
				global::UnityEngine.Vector3 vector = ((!flag) ? uICamera : null).WorldToScreenPoint(position);
				float scaleFactor = rootCanvas.scaleFactor;
				return new global::UnityEngine.Vector2
				{
					x = (vector.x - num2) / scaleFactor,
					y = (vector.y - num) / scaleFactor
				};
			}
			throw new global::System.NullReferenceException("UICameraが存在しません。");
		}

		public void SetupBgmPlayer(global::Sekai.ScreenLayerExtention.IBgmPlayer layerBgmPlayer)
		{
			this.layerBgmPlayer = layerBgmPlayer;
		}

		public void SetupLayerBackgroundChanger(global::Sekai.ScreenLayerExtention.IBackgroundChanger layerBgChanger)
		{
			layerBackgroundChanger = layerBgChanger;
		}

		public void AddScreen(MenuScreenType screenType)
		{
			StartCoroutine(AddScreenCore(screenType));
		}

		public void AddScreen(MenuScreenType screenType, bool isForward)
		{
			StartCoroutine(AddScreenCore(screenType, isForward));
		}

		public void AddScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg)
		{
			StartCoroutine(AddScreenCore(screenType, bootArg));
		}

		public void AddScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isForward)
		{
			StartCoroutine(AddScreenCore(screenType, isForward));
		}

		public async global::Cysharp.Threading.Tasks.UniTask AddScreenWithoutHeaderSetting(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg = null, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await AddScreenCore(screenType, bootArg, isForward: true, applyHeaderSetting: false).ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public void RemoveScreen(MenuScreenType screenType)
		{
			StartCoroutine(RemoveScreenCore(screenType));
		}

		public global::System.Collections.IEnumerator RemoveScreenCoroutine(MenuScreenType screenType)
		{
			ScreenManager screenManager = this;
			yield return screenManager.StartCoroutine(screenManager.RemoveScreenCore(screenType));
		}

		public async global::Cysharp.Threading.Tasks.UniTask RemoveScreenAsync(MenuScreenType screenType, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await RemoveScreenCoroutine(screenType).ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public bool IsExistInScreenMap(MenuScreenType screenType)
		{
			return screenMap.ContainsKey(screenType);
		}

		public void ChangeUIScreen(MenuScreenType screenType, bool isWaitExitAnimation = false, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)
		{
			ChangeUIScreen(screenType, null, isWaitExitAnimation, isForward, nextScreenAnimationIsForward);
		}

		public void ChangeUIScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = false, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)
		{
			if (changeUILayerCoroutine != null)
			{
				return;
			}
			ScreenLayerState screenLayerState = currentUI;
			MenuScreenType menuScreenType;
			if (screenLayerState != null)
			{
				MenuScreenType screenType2 = screenLayerState.Data.ScreenType;
				menuScreenType = screenType;
				if (screenType2 == menuScreenType)
				{
					global::CP.LogUtility.LogError("ChangeUIScreen Same Screen not change." + screenType2);
					return;
				}
			}
			else
			{
				menuScreenType = screenType;
			}
			CheckModuleMaintenance(menuScreenType, () =>
			{
				ScreenManager screenManager = this;
				screenManager.changeUILayerCoroutine = screenManager.ChangeUIScreenCore(screenType, bootArg, isWaitExitAnimation, isForward, nextScreenAnimationIsForward, isClearBootDataOnExitCancel);
				ScreenManager screenManager2 = this;
				screenManager2.StartCoroutine(screenManager2.changeUILayerCoroutine);
			}).Forget();
		}

		public void PushUIScreen(MenuScreenType screenType, bool isWaitExitAnimation = false)
		{
			PushUIScreen(screenType, null, isWaitExitAnimation);
		}

		public void PushUIScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = false)
		{
			if (changeUILayerCoroutine != null)
			{
				return;
			}
			ScreenLayerState screenLayerState = currentUI;
			MenuScreenType menuScreenType;
			if (screenLayerState != null)
			{
				MenuScreenType screenType2 = screenLayerState.Data.ScreenType;
				menuScreenType = screenType;
				if (screenType2 == menuScreenType)
				{
					global::CP.LogUtility.LogError("PushUIScreen Same Screen not change.");
					return;
				}
			}
			else
			{
				menuScreenType = screenType;
			}
			CheckModuleMaintenance(menuScreenType, () =>
			{
				ScreenManager screenManager = this;
				screenManager.changeUILayerCoroutine = screenManager.PushUIScreenCore(screenType, bootArg, isWaitExitAnimation);
				ScreenManager screenManager2 = this;
				screenManager2.StartCoroutine(screenManager2.changeUILayerCoroutine);
			}).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask CheckModuleMaintenance(MenuScreenType type, global::System.Action onAllow)
		{
			if (MaintainableScreenList.Contains(type))
			{
				DisableTapScreen(this);
				global::CP.API.APIUtility.ExecuteGetModuleMaintenance(type, OnCallBack, APICoreParam.AfterErrorDetectionType.RetryCancel, APICoreParam.AfterInterruptionType.Restart);
			}
			else
			{
				onAllow();
			}
			void OnCallBack(APICore<EmptyRequest, ModuleMaintenanceResponse> core)
			{
				ScreenManager screenManager = this;
				screenManager.EnableTapScreen(screenManager);
				if (core.Result.State == APIState.SuccessComplete)
				{
					if (core.Response.isOngoing)
					{
						this.ShowModuleMaintenanceDialog();
					}
					else
					{
						onAllow();
					}
				}
			}
		}

		public void ShowModuleMaintenanceDialog()
		{
			string messageBodyText = WordingManager.Get("MSG_MODULE_MAINTENANCE");
			Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_MODULE_MAINTENANCE", string.Empty, "WORD_OK", () =>
			{
				OutGameController.BootData.BootScreenType = MenuScreenType.Home;
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
			}, DisplayLayerType.Layer_Overlay).SetMessageBodyText(messageBodyText);
		}

		public void ShowModuleMaintenanceSubWindowDialog()
		{
			Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_MODULE_MAINTENANCE"), null, allowCloseExternal: true, DialogType.SubWindowDialog, DisplayLayerType.Layer_Overlay);
		}

		public void BackUIScreen(bool isWaitExitAnimation = false)
		{
			string message;
			if (fadeController.IsPlayFading)
			{
				message = "[BackUIScreen]Layer is fading";
			}
			else
			{
				if (changeUILayerCoroutine == null)
				{
					if (OnBackUIScreenOverride != null)
					{
						ExecuteBackUIScreenOverride(isWaitExitAnimation);
						return;
					}
					changeUILayerCoroutine = PopUIScreen(isWaitExitAnimation);
					StartCoroutine(changeUILayerCoroutine);
					return;
				}
				message = "[BackUIScreen]Layer is working";
			}
			global::UnityEngine.Debug.LogWarning(message);
		}

		public void ForceBackUIScreen(bool isWaitExitAnimation = false)
		{
			global::System.Collections.IEnumerator enumerator = changeUILayerCoroutine;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
			}
			if (OnBackUIScreenOverride != null)
			{
				ExecuteBackUIScreenOverride(isWaitExitAnimation);
				return;
			}
			changeUILayerCoroutine = PopUIScreen(isWaitExitAnimation);
			StartCoroutine(changeUILayerCoroutine);
		}

		private void ExecuteBackUIScreenOverride(bool isWaitExitAnimation)
		{
			global::CP.SystemUtility.SafeCallback(OnBackUIScreenOverride, isWaitExitAnimation);
			if (IsAutoClearBackUIScreenOverride)
			{
				OnBackUIScreenOverride = null;
			}
		}

		public void PreloadUIScreen(MenuScreenType screenType)
		{
			ScreenLayerState screenLayerState = currentUI;
			if (screenLayerState != null)
			{
				if (screenLayerState.Data.ScreenType != screenType)
				{
					StartCoroutine(PreloadUIScreenCore(screenType));
				}
				else
				{
					global::CP.LogUtility.LogError("PreloadUIScreen Same Screen not preload.");
				}
			}
			else
			{
				StartCoroutine(PreloadUIScreenCore(screenType));
			}
		}

		public void RebuildScreen(MenuScreenType screenType, global::System.Action<global::Sekai.ScreenLayer> onFinished = null, bool isFoward = true, bool isClearBootDataOnExitCancel = false)
		{
			StartCoroutine(RebuildUIScreenCore(screenType, onFinished, isFoward, isClearBootDataOnExitCancel));
		}

		public global::Cysharp.Threading.Tasks.UniTask RebuildScreenAsync(MenuScreenType screenType, global::System.Action<global::Sekai.ScreenLayer> onFinished = null, bool isFoward = true, bool isClearBootDataOnExitCancel = false)
		{
			return RebuildUIScreenCore(screenType, onFinished, isFoward, isClearBootDataOnExitCancel).ToUniTask();
		}

		public global::UnityEngine.GameObject GetLayerObject(DisplayLayerType layerType)
		{
			if (displayLayersCache.ContainsKey(layerType))
			{
				return displayLayersCache[layerType];
			}
			global::UnityEngine.Transform transform = base.transform.Find(layerType.ToString());
			global::UnityEngine.GameObject gameObject;
			if (transform == null)
			{
				gameObject = null;
			}
			else
			{
				gameObject = transform.gameObject;
				displayLayersCache.Add(layerType, gameObject);
			}
			return gameObject;
		}

		private global::System.Collections.IEnumerator ChangeUIScreenCore(MenuScreenType screenType, bool isWaitExitAnimation = true, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)
		{
			yield return ChangeUIScreenCore(screenType, null, isWaitExitAnimation, isForward, nextScreenAnimationIsForward, isClearBootDataOnExitCancel);
		}

		private global::System.Collections.IEnumerator ChangeUIScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = true, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)
		{
			if (screenMap.ContainsKey(screenType))
			{
				ScreenLayerState tmpNextUI = nextUI;
				ScreenLayerState layer = (nextUI = screenMap[screenType]);
				ScreenLayerState screenLayerState = currentUI;
				if (screenLayerState != null)
				{
					screenLayerState.ScreenLayer.OnWillExit();
					ScreenLayerState screenLayerState2;
					while (true)
					{
						screenLayerState2 = currentUI;
						switch (screenLayerState2.ScreenLayer.WillExitBehaviour)
						{
						case ScreenLayer.WillExitBehaviourStatus.None:
							yield return null;
							continue;
						case ScreenLayer.WillExitBehaviourStatus.Cancel:
							changeUILayerCoroutine = null;
							nextUI = tmpNextUI;
							if (isClearBootDataOnExitCancel)
							{
								BootArgObject = null;
							}
							yield break;
						}
						break;
					}
					bool isForward2 = isForward;
					bool flag = isWaitExitAnimation;
					global::UnityEngine.Coroutine coroutine = StartCoroutine(ExitScreen(screenLayerState2, executeOnWillExit: false, isForward2));
					if (flag)
					{
						yield return coroutine;
					}
				}
				prevUI = currentUI;
				currentUI = layer;
				yield return StartCoroutine(AddScreenCore(currentUI, bootArg, nextScreenAnimationIsForward));
				global::CP.SystemUtility.SafeCallback(OnChangeUILayer, currentUI.Data.ScreenType);
				while (currentUI.ScreenLayer.ScreenLayerState != ScreenLayer.State.Playing)
				{
					yield return null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Not Register ScreenLayer;" + screenType);
			}
			changeUILayerCoroutine = null;
		}

		private global::System.Collections.IEnumerator PushUIScreenCore(MenuScreenType screenType, bool isWaitExitAnimation = true)
		{
			yield return PushUIScreenCore(screenType, null, isWaitExitAnimation);
		}

		private global::System.Collections.IEnumerator PushUIScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg = null, bool isWaitExitAnimation = true)
		{
			if (screenMap.ContainsKey(screenType))
			{
				ScreenLayerState tmpNextUI = nextUI;
				ScreenLayerState layer = (nextUI = screenMap[screenType]);
				ScreenLayerState screenLayerState = currentUI;
				if (screenLayerState != null)
				{
					screenLayerState.ScreenLayer.OnWillExit();
					ScreenLayerState screenLayerState2;
					while (true)
					{
						screenLayerState2 = currentUI;
						switch (screenLayerState2.ScreenLayer.WillExitBehaviour)
						{
						case ScreenLayer.WillExitBehaviourStatus.None:
							yield return null;
							continue;
						case ScreenLayer.WillExitBehaviourStatus.Cancel:
							changeUILayerCoroutine = null;
							nextUI = tmpNextUI;
							yield break;
						}
						break;
					}
					global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase> layerData = global::System.Tuple.Create(item2: screenLayerState2.ScreenLayer.GetStackObject(), item1: currentUI, item3: bootArg);
					ScreenLayerState layer2 = currentUI;
					bool flag = isWaitExitAnimation;
					global::UnityEngine.Coroutine coroutine = StartCoroutine(ExitScreen(layer2, executeOnWillExit: false));
					if (flag)
					{
						yield return coroutine;
					}
					uiScreenStack.Push(layerData);
				}
				prevUI = currentUI;
				currentUI = layer;
				yield return StartCoroutine(AddScreenCore(currentUI, bootArg));
				global::CP.SystemUtility.SafeCallback(OnChangeUILayer, currentUI.Data.ScreenType);
				while (currentUI.ScreenLayer.ScreenLayerState != ScreenLayer.State.Playing)
				{
					yield return null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Not Register ScreenLayer;" + screenType);
			}
			changeUILayerCoroutine = null;
		}

		private global::System.Collections.IEnumerator PopUIScreen(bool isWaitExitAnimation = true)
		{
			global::CP.LimitedStack<global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase>> limitedStack = uiScreenStack;
			IsPopUIScreen = true;
			global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase> layerData = limitedStack.Pop();
			if (layerData != null)
			{
				ScreenLayerState tmpNextUI = nextUI;
				nextUI = layerData.Item1;
				ScreenLayerState screenLayerState = currentUI;
				if (screenLayerState != null)
				{
					screenLayerState.ScreenLayer.OnWillExit();
					while (true)
					{
						switch (currentUI.ScreenLayer.WillExitBehaviour)
						{
						case ScreenLayer.WillExitBehaviourStatus.None:
							yield return null;
							continue;
						case ScreenLayer.WillExitBehaviourStatus.Cancel:
							changeUILayerCoroutine = null;
							nextUI = tmpNextUI;
							uiScreenStack.Push(layerData);
							yield break;
						}
						break;
					}
				}
				ScreenLayerState layer = layerData.Item1;
				ScreenLayerState screenLayerState2 = currentUI;
				if (screenLayerState2 != null)
				{
					bool flag = isWaitExitAnimation;
					global::UnityEngine.Coroutine coroutine = StartCoroutine(ExitScreen(screenLayerState2, executeOnWillExit: false, isForward: false));
					if (flag)
					{
						yield return coroutine;
					}
				}
				prevUI = currentUI;
				currentUI = layer;
				global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase> tuple = layerData;
				yield return StartCoroutine(AddScreenCore(currentUI, layerObject: tuple.Item2, bootArg: tuple.Item3, isForward: false));
				global::CP.SystemUtility.SafeCallback(OnChangeUILayer, currentUI.Data.ScreenType);
				while (currentUI.ScreenLayer.ScreenLayerState != ScreenLayer.State.Playing)
				{
					yield return null;
				}
				changeUILayerCoroutine = null;
				IsPopUIScreen = false;
			}
			else
			{
				changeUILayerCoroutine = null;
				IsPopUIScreen = false;
			}
		}

		private global::System.Collections.IEnumerator PreloadUIScreenCore(MenuScreenType screenType)
		{
			ScreenManager screenManager = this;
			if (screenManager.screenMap.ContainsKey(screenType))
			{
				screenManager.InstantiateScreen(screenManager.screenMap[screenType]);
			}
			else
			{
				global::CP.LogUtility.LogError("Not Register ScreenLayer;" + screenType);
			}
			yield break;
		}

		private global::System.Collections.IEnumerator RebuildUIScreenCore(MenuScreenType screenType, global::System.Action<global::Sekai.ScreenLayer> onFinished, bool isFoward = true, bool isClearBootDataOnExitCancel = false)
		{
			if (IsActiveScreen(screenType))
			{
				yield return RemoveScreenCore(screenType, isFoward, isClearBootDataOnExitCancel);
			}
			yield return AddScreenCore(screenType, isFoward);
			if (!screenMap.TryGetValue(screenType, out var value))
			{
				global::CP.LogUtility.LogError("Not Register ScreenLayer;" + screenType);
			}
			global::CP.SystemUtility.SafeCallback(onFinished, value.RefInstance.GetComponent<ScreenLayer>());
		}

		internal global::System.Collections.IEnumerator AddScreenCore(MenuScreenType screenType, bool isForward = true)
		{
			ScreenManager screenManager = this;
			if (screenManager.screenMap.ContainsKey(screenType))
			{
				yield return screenManager.StartCoroutine(screenManager.AddScreenCore(screenManager.screenMap[screenType], null, isForward));
			}
			else
			{
				global::CP.LogUtility.LogError("Not Register ScreenLayer;" + screenType);
			}
		}

		private global::System.Collections.IEnumerator AddScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isForward = true, bool applyHeaderSetting = true)
		{
			ScreenManager screenManager = this;
			if (screenManager.screenMap.ContainsKey(screenType))
			{
				yield return screenManager.StartCoroutine(screenManager.AddScreenCore(screenManager.screenMap[screenType], bootArg, isForward, null, applyHeaderSetting));
			}
			else
			{
				global::CP.LogUtility.LogError("Not Register ScreenLayer;" + screenType);
			}
		}

		private void InstantiateScreen(ScreenLayerState layer)
		{
			if (layer.RefInstance == null)
			{
				if (!InstantiateLayerScreen(layer))
				{
					return;
				}
			}
			else if (layer.ScreenLayer.gameObject.activeSelf)
			{
				return;
			}
			layer.ScreenLayer.gameObject.SetActive(value: false);
		}

		private global::System.Collections.IEnumerator AddScreenCore(ScreenLayerState layer, ScreenLayer.BootArgBase bootArg, bool isForward = true, object layerObject = null, bool applyHeaderSetting = true)
		{
			if (layer.RefInstance == null)
			{
				if (!InstantiateLayerScreen(layer))
				{
					yield break;
				}
			}
			else if (layer.ScreenLayer.gameObject.activeSelf)
			{
				yield break;
			}
			layer.ScreenLayer.gameObject.SetActive(value: true);
			layer.ScreenLayer.LayerStackObject = layerObject;
			global::UnityEngine.RectTransform component = layer.ScreenLayer.GetComponent<global::UnityEngine.RectTransform>();
			if (component != null)
			{
				component.SetAsLastSibling();
			}
			ScreenLayer screenLayer = layer.ScreenLayer;
			screenLayer.ScreenInsertDirection = (ScreenLayer.InsertDirection)((isForward ? 1 : 0) ^ 1);
			yield return StartCoroutine(screenLayer.OnScreenLayerBoot(layer.Data, bootArg));
			if (layer.Data.ScreenType != MenuScreenType.NetworkIndicator)
			{
				BootArgObject = null;
			}
			if (!isForward)
			{
				layer.ScreenLayer.ReverseStartAnimationType();
			}
			layerBgmPlayer?.Play(layer.Data.bgmType);
			layerBackgroundChanger?.Show(layer.Data.BackgroundType);
			if (applyHeaderSetting)
			{
				HeaderUtility.SetDisplayHeader(layer.Data);
			}
			layer.ScreenLayer.OnScreenLayerInitComponent();
			layer.ScreenLayer.OnScreenLayerStart();
		}

		private global::System.Collections.IEnumerator RemoveScreenCore(MenuScreenType screenType, bool isForward = true, bool isClearBootDataOnExitCancel = false)
		{
			ScreenManager screenManager = this;
			if (screenManager.screenMap.ContainsKey(screenType))
			{
				yield return screenManager.StartCoroutine(screenManager.ExitScreen(screenManager.screenMap[screenType], executeOnWillExit: true, isForward, isClearBootDataOnExitCancel));
			}
			else
			{
				global::CP.LogUtility.LogError("removeScreen:Not Register ScreenLayer;" + screenType);
			}
		}

		private global::System.Collections.IEnumerator ExitScreen(ScreenLayerState layer, bool executeOnWillExit, bool isForward = true, bool isClearBootDataOnExitCancel = false)
		{
			if (layer.RefInstance == null)
			{
				yield break;
			}
			if (executeOnWillExit)
			{
				layer.ScreenLayer.OnWillExit();
				while (true)
				{
					switch (layer.ScreenLayer.WillExitBehaviour)
					{
					case ScreenLayer.WillExitBehaviourStatus.None:
						yield return null;
						continue;
					case ScreenLayer.WillExitBehaviourStatus.Cancel:
						if (isClearBootDataOnExitCancel)
						{
							BootArgObject = null;
						}
						yield break;
					}
					break;
				}
			}
			if (!isForward)
			{
				layer.ScreenLayer.ReverseExitAnimationType();
			}
			yield return StartCoroutine(layer.ScreenLayer.OnScreenLayerExitStart());
			layer.RefInstance.SetActive(value: false);
			layer.ScreenLayer.OnScreenLayerExited();
		}

		public void ClearScreenStack()
		{
			uiScreenStack.Clear();
		}

		public void PopScreenStack()
		{
			uiScreenStack.Pop();
		}

		public void PushScreenStack(MenuScreenType screenType, object screenObject = null)
		{
			if (screenMap.ContainsKey(screenType))
			{
				global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase> obj = global::System.Tuple.Create(screenMap[screenType], screenObject, new ScreenLayer.BootArgBase());
				uiScreenStack.Push(obj);
			}
			else
			{
				global::CP.LogUtility.LogError("Not Register ScreenLayer;" + screenType);
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.MenuScreenType> GetScreenStackList()
		{
			global::System.Collections.Generic.List<global::Sekai.MenuScreenType> list = new global::System.Collections.Generic.List<global::Sekai.MenuScreenType>();
			global::CP.LimitedStack<global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase>> limitedStack = uiScreenStack;
			if (limitedStack != null)
			{
				if (limitedStack.Count < 1)
				{
					return list;
				}
				global::CP.LimitedStack<global::System.Tuple<global::Sekai.ScreenLayerState, object, global::Sekai.ScreenLayer.BootArgBase>> limitedStack2 = uiScreenStack;
				for (int num = 0; num < limitedStack2.Count; num++)
				{
					list.Add(uiScreenStack[num].Item1.Data.ScreenType);
					limitedStack2 = uiScreenStack;
				}
				return list;
			}
			return list;
		}

		private bool InstantiateLayerScreen(ScreenLayerState layer)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layer.Data.DisplayLayer);
			bool flag = layerObject == null;
			ScreenLayerData data = layer.Data;
			if (!flag)
			{
				global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(data.LoadScreenLayerPrefab(), layerObject.transform);
				gameObject.transform.localScale = global::UnityEngine.Vector3.one;
				gameObject.transform.localPosition = global::UnityEngine.Vector3.zero;
				gameObject.name = layer.Data.name;
				layer.RefInstance = gameObject;
				layer.ScreenLayer = gameObject.GetComponent<ScreenLayer>();
				if (layer.ScreenLayer == null)
				{
					global::CP.LogUtility.LogError("Not Found ScreenLayer;" + gameObject.name);
					return false;
				}
				if (layer.Data.hasLayerCamera)
				{
					global::UnityEngine.Camera layerCamera = layer.ScreenLayer.LayerCamera;
					if (!(layerCamera != null))
					{
						return true;
					}
					ScreenLayerData data2 = layer.Data;
					cameraStack.AddToStack(layerCamera, data2.layerCameraPriority);
					return true;
				}
				return true;
			}
			global::CP.LogUtility.LogError("Not Found Layer;" + data.DisplayLayer);
			return false;
		}

		public T GetLayerComponent<T>(MenuScreenType screenType) where T : ScreenLayer
		{
			if (screenMap.ContainsKey(screenType))
			{
				T val2;
				if (screenMap[screenType].ScreenLayer is T val)
				{
					val2 = val;
					if (val2 is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				return (!(val2 == null)) ? val2 : null;
			}
			global::CP.LogUtility.LogError("not found " + screenType);
			return null;
		}

		public bool IsActiveScreen(MenuScreenType screenType)
		{
			if (!screenMap.IsNullOrEmpty())
			{
				if (!screenMap.ContainsKey(screenType))
				{
					return false;
				}
				global::UnityEngine.GameObject refInstance = screenMap[screenType].RefInstance;
				if (refInstance == null)
				{
					return false;
				}
				return refInstance.activeSelf;
			}
			return false;
		}

		public bool IsInstantiatedScreen(MenuScreenType screenType)
		{
			if (!screenMap.IsNullOrEmpty())
			{
				if (!screenMap.ContainsKey(screenType))
				{
					return false;
				}
				return !(screenMap[screenType].RefInstance == null);
			}
			return false;
		}

		public void SwitchNetworkIndicatorDisplayType(ScreenLayerNetworkIndicator.DisplayType displayType)
		{
			ScreenLayerNetworkIndicator.CurrentDisplayType = displayType;
			if (IsActiveScreen(MenuScreenType.NetworkIndicator))
			{
				GetLayerComponent<ScreenLayerNetworkIndicator>(MenuScreenType.NetworkIndicator).UpdateDisplayType();
			}
		}

		public ScreenLayerNetworkIndicator ShowNetworkIndicatorScreen(UnityEngine.Object holdObject)
		{
			if (!IsActiveScreen(MenuScreenType.NetworkIndicator))
			{
				ScreenManager screenManager = Instance;
				global::UnityEngine.Coroutine coroutine = screenManager.StartCoroutine(screenManager.AddScreenCore(MenuScreenType.NetworkIndicator));
			}
			ScreenLayerNetworkIndicator layerComponent = GetLayerComponent<ScreenLayerNetworkIndicator>(MenuScreenType.NetworkIndicator);
			layerComponent.Hold(holdObject);
			return layerComponent;
		}

		public void ReleaseNetworkIndicatorScreen(UnityEngine.Object holdObject)
		{
			ScreenLayerNetworkIndicator layerComponent = GetLayerComponent<ScreenLayerNetworkIndicator>(MenuScreenType.NetworkIndicator);
			if (layerComponent != null)
			{
				layerComponent.Release(holdObject);
			}
		}

		public void ReleaseNetworkIndicatorScreenForce()
		{
			ScreenLayerNetworkIndicator layerComponent = GetLayerComponent<ScreenLayerNetworkIndicator>(MenuScreenType.NetworkIndicator);
			if (layerComponent != null)
			{
				layerComponent.ForceRelease();
			}
		}

		

		public void ReleaseLoadingScreen(UnityEngine.Object holdObject)
		{
			
			
		}

		

		public void ReleaseAssetRemovingScreen(UnityEngine.Object holdObject)
		{
			
			
		}

		public void ReleaseLoadingScreenForce()
		{
			
			
		}

		

		public int GetLoadingScreenHoldingCount()
		{
			
			
			return 0;
		}

		public void SetScreenCoverDirect(global::UnityEngine.Color color)
		{
			fadeController.Set(color);
		}

		public void FadeIn(float delay, float duration, global::System.Action onFinish = null)
		{
			fadeController.Play(fadeInColor, delay, duration, onFinish);
		}

		public void FadeIn(global::UnityEngine.Color color, float delay, float duration, global::System.Action onFinish = null)
		{
			fadeController.Play(color, delay, duration, onFinish);
		}

		public void FadeOut(float delay, float duration, global::System.Action onFinish = null)
		{
			ColorFader colorFader = fadeController;
			global::UnityEngine.Color currentColor = colorFader.CurrentColor;
			colorFader.Set(new global::UnityEngine.Color
			{
				a = currentColor.a
			});
			fadeController.Play(fadeOutColor, delay, duration, onFinish);
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeOutAsync(float duration, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.Color currentColor = fadeController.CurrentColor;
			global::UnityEngine.Color baseColor = new global::UnityEngine.Color
			{
				a = currentColor.a
			};
			global::UnityEngine.Color color = fadeOutColor;
			global::UnityEngine.Color targetColor = color;
			using global::System.Threading.CancellationTokenSource cts = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token, gameObject.GetCancellationTokenOnDestroy());
			global::System.Threading.CancellationToken ct = cts.Token;
			fadeController.Set(baseColor);
			float elapsedTime = 0f;
			float num = 0f;
			while (num < duration)
			{
				ColorFader colorFader = fadeController;
				global::UnityEngine.Color color2 = baseColor;
				global::UnityEngine.Color color3 = targetColor;
				global::UnityEngine.Color currentColor2 = default;
				float r = color2.r;
				float num2 = color3.r - color2.r;
				float num8;
				if (!(num / duration < 0f))
				{
					float num3 = num / duration;
					float num4 = 1f;
					float num5 = num3;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				currentColor2.r = r + num2 * num8;
				float g = color2.g;
				float num9 = color3.g - color2.g;
				float num15;
				if (!(num / duration < 0f))
				{
					float num10 = num / duration;
					float num11 = 1f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = 0f;
				}
				currentColor2.g = g + num9 * num15;
				float b = color2.b;
				float num16 = color3.b - color2.b;
				float num22;
				if (!(num / duration < 0f))
				{
					float num17 = num / duration;
					float num18 = 1f;
					float num19 = num17;
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
					uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19))))));
				}
				else
				{
					num22 = 0f;
				}
				currentColor2.b = b + num16 * num22;
				float a = color2.a;
				float num23 = color3.a - color2.a;
				float num29;
				if (!(num / duration < 0f))
				{
					float num24 = num / duration;
					float num25 = 1f;
					float num26 = num24;
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					num29 = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 < num25)) ? num25 : num26))))));
				}
				else
				{
					num29 = 0f;
				}
				currentColor2.a = a + num23 * num29;
				colorFader.CurrentColor = currentColor2;
				await global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
				float num30 = elapsedTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				elapsedTime = num30 + deltaTime;
				num = num30 + deltaTime;
			}
			fadeController.CurrentColor = targetColor;
		}

		public void FadeOut(global::UnityEngine.Color color, float delay, float duration, global::System.Action onFinish = null)
		{
			ColorFader colorFader = fadeController;
			global::UnityEngine.Color currentColor = colorFader.CurrentColor;
			colorFader.Set(new global::UnityEngine.Color
			{
				a = currentColor.a
			});
			fadeController.Play(color, delay, duration, onFinish);
		}

		public void WhiteOut(float delay, float duration, global::System.Action onFinish = null)
		{
			ColorFader colorFader = fadeController;
			global::UnityEngine.Color currentColor = colorFader.CurrentColor;
			colorFader.Set(new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = currentColor.a
			});
			fadeController.Play(ColorUtility.WHITE_ALPHA_1, delay, duration, onFinish);
		}

		public void WhiteIn(float delay, float duration, global::System.Action onFinish = null)
		{
			ColorFader colorFader = fadeController;
			global::UnityEngine.Color currentColor = colorFader.CurrentColor;
			colorFader.Set(new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = currentColor.a
			});
			fadeController.Play(ColorUtility.WHITE_ALPHA_0, delay, duration, onFinish);
		}

		public void FadeRoot(bool isShow, bool interactable, bool blockRaycasts = true, float duration = 0.2f, float delay = 0f, global::System.Action onFinish = null)
		{
			if (rootCanvasGroup == null)
			{
				global::CP.LogUtility.LogError("ScreenManager.rootCanvasGroup is NULL");
				return;
			}
			string text = name + "_fade";
			int num = global::DG.Tweening.DOTween.Kill(text);
			rootCanvasGroup.interactable = interactable;
			rootCanvasGroup.blocksRaycasts = blockRaycasts;
			SetAllLayerCanvasGroup(interactable, blockRaycasts);
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => rootCanvasGroup.alpha, (float a) =>
			{
				rootCanvasGroup.alpha = a;
			}, (!isShow) ? 0f : 1f, duration);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)text);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetDelay(delay);
			global::DG.Tweening.Tweener tweener3 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
			((global::DG.Tweening.Tweener)t).OnComplete((global::DG.Tweening.TweenCallback)(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinish);
			}));
		}

		private void SetAllLayerCanvasGroup(bool interactable, bool blockRaycasts = true)
		{
			foreach (object value in global::System.Enum.GetValues(typeof(DisplayLayerType)))
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				SetLayerCanvasGroup((DisplayLayerType)value, interactable, blockRaycasts);
			}
		}

		public void SetLayerCanvasGroup(DisplayLayerType layer, bool interactable, bool blockRaycasts = true)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layer);
			if (!(layerObject == null))
			{
				global::UnityEngine.CanvasGroup component = layerObject.GetComponent<global::UnityEngine.CanvasGroup>();
				if (!(component == null))
				{
					component.interactable = interactable;
					component.blocksRaycasts = blockRaycasts;
				}
			}
		}

		public void FadeOutLayer(DisplayLayerType layer, float delay, float duration, global::System.Action onFinish = null)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layer);
			if (!(layerObject == null))
			{
				global::UnityEngine.CanvasGroup canvasGroup = layerObject.GetComponent<global::UnityEngine.CanvasGroup>();
				string text = layer.ToString() + "_fade";
				int num = global::DG.Tweening.DOTween.Kill(text);
				global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => canvasGroup.alpha, (float a) =>
				{
					canvasGroup.alpha = a;
				}, 0f, duration);
				global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)text);
				global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetDelay(delay);
				global::DG.Tweening.Tweener tweener3 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
				global::DG.Tweening.Tweener tweener4 = ((global::DG.Tweening.Tweener)t).OnComplete((global::DG.Tweening.TweenCallback)(() =>
				{
					global::CP.SystemUtility.SafeCallback(onFinish);
				}));
			}
		}

		public void FadeInLayer(DisplayLayerType layer, float delay, float duration, global::System.Action onFinish = null)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layer);
			if (!(layerObject == null))
			{
				global::UnityEngine.CanvasGroup canvasGroup = layerObject.GetComponent<global::UnityEngine.CanvasGroup>();
				string text = layer.ToString() + "_fade";
				int num = global::DG.Tweening.DOTween.Kill(text);
				global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => canvasGroup.alpha, (float a) =>
				{
					canvasGroup.alpha = a;
				}, 1f, duration);
				global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)text);
				global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetDelay(delay);
				global::DG.Tweening.Tweener tweener3 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
				global::DG.Tweening.Tweener tweener4 = ((global::DG.Tweening.Tweener)t).OnComplete((global::DG.Tweening.TweenCallback)(() =>
				{
					global::CP.SystemUtility.SafeCallback(onFinish);
				}));
			}
		}

		private global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, bool> GetDisableCommandMap(string key)
		{
			if (!disableTapCommandObjects.ContainsKey(key))
			{
				disableTapCommandObjects.Add(key, new global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, bool>());
			}
			return disableTapCommandObjects[key];
		}

		public void EnableTapScreenForce()
		{
			if (rootCanvasGroup != null)
			{
				rootCanvasGroup.interactable = true;
				GetDisableCommandMap("all").Clear();
			}
		}

		public void EnableTapScreenForce(DisplayLayerType layer)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layer);
			if (!(layerObject == null))
			{
				global::UnityEngine.CanvasGroup component = layerObject.GetComponent<global::UnityEngine.CanvasGroup>();
				if (component != null)
				{
					string key = layerObject.name;
					component.interactable = true;
					GetDisableCommandMap(key).Clear();
				}
			}
		}

		public void DisableTapScreen(UnityEngine.Object commandObject)
		{
			if (rootCanvasGroup != null)
			{
				rootCanvasGroup.interactable = false;
				global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, bool> disableCommandMap = GetDisableCommandMap("all");
				if (!disableCommandMap.ContainsKey(commandObject))
				{
					disableCommandMap.Add(commandObject, value: true);
				}
			}
		}

		public void DisableTapScreen(UnityEngine.Object commandObject, DisplayLayerType layer)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layer);
			if (layerObject == null)
			{
				return;
			}
			global::UnityEngine.CanvasGroup component = layerObject.GetComponent<global::UnityEngine.CanvasGroup>();
			if (component != null)
			{
				string key = layerObject.name;
				component.interactable = false;
				global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, bool> disableCommandMap = GetDisableCommandMap(key);
				if (!disableCommandMap.ContainsKey(commandObject))
				{
					disableCommandMap.Add(commandObject, value: true);
				}
			}
		}

		public void EnableTapScreen(UnityEngine.Object commandObject)
		{
			if (rootCanvasGroup != null)
			{
				EnableTapScreenCore("all", rootCanvasGroup, commandObject);
			}
		}

		public void EnableTapScreen(UnityEngine.Object commandObject, DisplayLayerType layer)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layer);
			if (!(layerObject == null))
			{
				global::UnityEngine.CanvasGroup component = layerObject.GetComponent<global::UnityEngine.CanvasGroup>();
				if (component != null)
				{
					EnableTapScreenCore(layerObject.name, component, commandObject);
				}
			}
		}

		private void EnableTapScreenCore(string key, global::UnityEngine.CanvasGroup canvasGroup, UnityEngine.Object commandObject)
		{
			global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, bool> disableCommandMap = GetDisableCommandMap(key);
			if (disableCommandMap.ContainsKey(commandObject))
			{
				bool flag = disableCommandMap.Remove(commandObject);
				if (disableCommandMap.Count > 0)
				{
					return;
				}
			}
			else if (disableCommandMap.Any())
			{
				return;
			}
			canvasGroup.interactable = true;
		}

		public bool CanTapByRootCanvas()
		{
			if (rootCanvasGroup != null)
			{
				return rootCanvasGroup.interactable;
			}
			return false;
		}

		public bool CanTapByDisplayLayerType(DisplayLayerType layer)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layer);
			if (!(layerObject == null))
			{
				global::UnityEngine.CanvasGroup component = layerObject.GetComponent<global::UnityEngine.CanvasGroup>();
				if (!(component != null))
				{
					return false;
				}
				return component.interactable;
			}
			return false;
		}

		public string GetDisplayLayerName(DisplayLayerType layerTye)
		{
			return global::UnityEngine.LayerMask.LayerToName(GetLayerObject(layerTye).layer);
		}

		public T GetBootData<T>()
		{
			T val;
			if (Instance.BootArgObject != null)
			{
				if (!(Instance.BootArgObject.GetType() == typeof(T)))
				{
					val = default;
				}
				else
				{
					object obj = Instance.BootArgObject;
					if (obj == null)
					{
						val = default;
					}
					else
					{
						val = (T)((obj is T) ? obj : null);
						if (val == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
				}
			}
			else
			{
				val = default;
			}
			return val;
		}

		public MenuScreenType GetPeekScreenType()
		{
			return uiScreenStack.Peek().Item1?.Data.ScreenType ?? MenuScreenType.None;
		}

		public bool TryGetScreenLayerData(MenuScreenType screenType, out ScreenLayerData screenLayerData)
		{
			screenLayerData = null;
			if (screenMap.TryGetValue(screenType, out var value))
			{
				screenLayerData = value.Data;
				return screenLayerData != null;
			}
			return false;
		}

		public MenuScreenType GetCurrentUIScreenType()
		{
			return currentUI?.Data.ScreenType ?? MenuScreenType.None;
		}

		public MenuScreenType GetNextUIScreenType()
		{
			return nextUI?.Data.ScreenType ?? MenuScreenType.None;
		}

		public MenuScreenType GetPrevUIScreenType()
		{
			return prevUI?.Data.ScreenType ?? MenuScreenType.None;
		}

		public void ExitScene()
		{
			foreach (ScreenLayerState value in screenMap.Values)
			{
				if (!(value.RefInstance == null))
				{
					value.ScreenLayer.OnScreenLayerExitScene();
				}
			}
		}

		public T InstantiateDialog<T>(DialogType dialogType, DisplayLayerType layerType) where T : DialogBase
		{
			UnityEngine.Object obj = global::UnityEngine.Resources.Load("Dialog/" + dialogType);
			if (obj is not null && !(obj is global::UnityEngine.GameObject))
			{
				throw new global::System.InvalidCastException();
			}
			global::UnityEngine.GameObject gameObject = obj as global::UnityEngine.GameObject;
			if (gameObject == null)
			{
				return null;
			}
			T dialog = global::CP.GameObjectUtility.Instantiate<T>(gameObject, GetLayerObject(layerType).transform);
			if (dialog == null)
			{
				return null;
			}
			T val = dialog;
			global::System.Action value = () =>
			{
				OnOpenPreprocessDialog(dialog, layerType);
			};
			val.OnOpenPreprocess += value;
			T val2 = dialog;
			global::System.Action value2 = OnOpenedDialog;
			val2.OnOpen += value2;
			T val3 = dialog;
			global::System.Action value3 = () =>
			{
				OnCloseDialog(dialog, layerType);
			};
			val3.OnClose += value3;
			return dialog;
		}

		public T InstantiateDialog<T>(DialogType dialogType, global::UnityEngine.Transform parent) where T : DialogBase
		{
			UnityEngine.Object obj = global::UnityEngine.Resources.Load("Dialog/" + dialogType);
			if (obj is not null && !(obj is global::UnityEngine.GameObject))
			{
				throw new global::System.InvalidCastException();
			}
			global::UnityEngine.GameObject gameObject = obj as global::UnityEngine.GameObject;
			T val;
			if (gameObject == null)
			{
				val = null;
			}
			else
			{
				val = global::CP.GameObjectUtility.Instantiate<T>(gameObject, parent);
				if (val == null)
				{
					return null;
				}
				global::System.Action value = OnOpenedDialog;
				val.OnOpen += value;
			}
			return val;
		}

		public T ShowDialog<T>(DialogType dialogType, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : DialogBase
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(dialogSize, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		public T Show1ButtonDialog<T>(DialogType dialogType, string messageBodyKey, string okButtonLabelKey, global::System.Action onClickOK, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : Common1ButtonDialog
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(messageBodyKey, okButtonLabelKey, onClickOK, dialogSize, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		public T Show1ButtonDialog<T>(DialogType dialogType, string titleKey, string messageBodyKey, string okButtonLabelKey, global::System.Action onClickOK, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : Common1ButtonDialog
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(titleKey, messageBodyKey, okButtonLabelKey, onClickOK, dialogSize, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		public T Show1ButtonDialog<T>(DialogType dialogType, global::System.Action onClickOK, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : Common1ButtonDialog
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				string empty = string.Empty;
				val.Initialize(empty, empty, onClickOK, dialogSize, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		public T Show2ButtonDialog<T>(DialogType dialogType, string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, global::System.Action onClickOK, global::System.Action onClickCancel, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : Common2ButtonDialog
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(messageBodyKey, okButtonLabelKey, cancelButtonLabelKey, onClickOK, onClickCancel, dialogSize, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		public T Show2ButtonDialog<T>(DialogType dialogType, string titleKey, string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, global::System.Action onClickOK, global::System.Action onClickCancel, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : Common2ButtonDialog
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(titleKey, messageBodyKey, okButtonLabelKey, cancelButtonLabelKey, onClickOK, onClickCancel, dialogSize, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		public T Show2ButtonDialog<T>(DialogType dialogType, global::System.Action onClickOK, global::System.Action onClickCancel, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : Common2ButtonDialog
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				string empty = string.Empty;
				val.Initialize(empty, empty, empty, onClickOK, onClickCancel, dialogSize, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		public T Show2ButtonDialog<T>(DialogType dialogType) where T : Common2ButtonDialog
		{
			T val = InstantiateDialog<T>(dialogType, DisplayLayerType.Layer_Dialog);
			if (val == null)
			{
				val = null;
			}
			else
			{
				string empty = string.Empty;
				val.Initialize(empty, empty, empty, null, null);
				val.Open();
			}
			return val;
		}

		public T ShowMultiButtonDialog<T>(DialogType dialogType, string messageBodyKey, global::System.Collections.Generic.Dictionary<string, string> labelKeyDic, global::System.Collections.Generic.Dictionary<string, global::System.Action> actionDic, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : CommonMultiButtonDialog
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(messageBodyKey, labelKeyDic, actionDic, dialogSize, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		public T ShowMultiButtonDialog<T>(DialogType dialogType, global::System.Collections.Generic.Dictionary<string, global::System.Action> actionDic, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : CommonMultiButtonDialog
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(actionDic, dialogSize, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		

		

		public T ShowSubWindowDialog<T>(string messageBody = null, global::System.Action onClose = null, bool allowCloseExternal = true, DialogType dialogType = DialogType.SubWindowDialog, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog) where T : SubWindowDialog
		{
			T val = InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(messageBody, onClose, allowCloseExternal);
				val.Open();
			}
			return val;
		}

		public void CloseDialogs(DisplayLayerType layerType = DisplayLayerType.Layer_Dialog)
		{
			DialogBase[] activeDialogs = GetActiveDialogs(layerType);
			if (activeDialogs == null || activeDialogs.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				activeDialogs[(nint)num].Close();
				if (num2 + 1 >= activeDialogs.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public bool IsActiveDialog(string dialogName, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layerType);
			if (layerObject == null)
			{
				return false;
			}
			return !(layerObject.transform.Find(dialogName) == null);
		}

		public DialogBase GetActiveDialog(string dialogName, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layerType);
			if (!(layerObject == null))
			{
				global::UnityEngine.Transform transform = layerObject.transform.Find(dialogName);
				if (transform == null)
				{
					return null;
				}
				return transform.GetComponent<DialogBase>();
			}
			return null;
		}

		public T GetActiveDialog<T>(DisplayLayerType layerType = DisplayLayerType.Layer_Dialog) where T : DialogBase
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layerType);
			if (layerObject == null)
			{
				return null;
			}
			T componentInChildren = layerObject.GetComponentInChildren<T>();
			return (!(componentInChildren == null)) ? componentInChildren : null;
		}

		public bool TryGetActiveDialog<T>(out T dialog) where T : DialogBase
		{
			dialog = GetActiveDialog<T>();
			return dialog != null;
		}

		public bool TryGetActiveDialog<T>(DisplayLayerType layerType, out T dialog) where T : DialogBase
		{
			dialog = GetActiveDialog<T>(layerType);
			return dialog != null;
		}

		public T[] GetActiveDialogs<T>(DisplayLayerType layerType = DisplayLayerType.Layer_Dialog) where T : DialogBase
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layerType);
			if (layerObject == null)
			{
				return null;
			}
			return layerObject.GetComponentsInChildren<T>();
		}

		public bool ExistsDialog(DisplayLayerType layerType = DisplayLayerType.Layer_Dialog)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layerType);
			if (layerObject == null)
			{
				return false;
			}
			return layerObject.transform.GetComponentInChildren<DialogBase>() != null;
		}

		public DialogBase[] GetActiveDialogs(DisplayLayerType layerType = DisplayLayerType.Layer_Dialog)
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layerType);
			if (layerObject == null)
			{
				return null;
			}
			return layerObject.transform.GetComponentsInChildren<DialogBase>();
		}

		public bool IsActiveDialog<T>(DisplayLayerType layerType = DisplayLayerType.Layer_Dialog) where T : UnityEngine.Object
		{
			global::UnityEngine.GameObject layerObject = GetLayerObject(layerType);
			if (layerObject == null)
			{
				return false;
			}
			global::System.Collections.IEnumerator enumerator = layerObject.transform.GetEnumerator();
			bool flag;
			try
			{
				do
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						flag = false;
						break;
					}
				}
				while (!(((global::UnityEngine.Transform)enumerator.Current).GetComponent<T>() != null));
			}
			finally
			{
				global::System.IDisposable disposable = enumerator as global::System.IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return flag;
		}

		

		public ChainDialogPlayer CreateChainDialogPlayer()
		{
			global::System.Collections.Generic.List<global::Sekai.ChainDialogPlayer>.Enumerator enumerator = dialogQueuePlayers.GetEnumerator();
			ChainDialogPlayer chainDialogPlayer;
			while (true)
			{
				try
				{
					if (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							throw new global::System.NullReferenceException();
						}
						goto IL_008e;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						goto IL_00f2;
					}
					throw;
				}
				enumerator.Dispose();
				goto IL_00f2;
				IL_008e:
				if (enumerator.Current.Status != ChainDialogPlayer.PlayStatus.Ready)
				{
					continue;
				}
				((global::System.Collections.Generic.List<global::Sekai.ChainDialogPlayer>.Enumerator)enumerator).Dispose();
				chainDialogPlayer = enumerator.Current;
				break;
				IL_00f2:
				chainDialogPlayer = new ChainDialogPlayer();
				dialogQueuePlayers.Add(chainDialogPlayer);
				break;
			}
			chainDialogPlayer.Initialize();
			return chainDialogPlayer;
		}

		public void ShowBackground(global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			if (!IsActiveScreen(MenuScreenType.Background))
			{
				global::UnityEngine.Coroutine coroutine = StartCoroutine(AddScreenCore(MenuScreenType.Background));
			}
			ScreenLayerBackground layerComponent = GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background);
			ShowBackgroundEnableBlur(layerComponent);
			layerComponent.ShowBackground((CrossFader.FinishedStatus status) =>
			{
				if (status == CrossFader.FinishedStatus.Completed)
				{
					PauseArea();
				}
				global::CP.SystemUtility.SafeCallback(onFinished, status);
			});
		}

		public void ShowBackground(ScreenLayerBackground.BackgroundType type, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			if (!IsActiveScreen(MenuScreenType.Background))
			{
				global::UnityEngine.Coroutine coroutine = StartCoroutine(AddScreenCore(MenuScreenType.Background));
			}
			ScreenLayerBackground layerComponent = GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background);
			if (type == ScreenLayerBackground.BackgroundType.Common)
			{
				PauseArea();
			}
			ShowBackgroundEnableBlur(layerComponent);
			layerComponent.ShowBackground(type, (CrossFader.FinishedStatus status) =>
			{
				if (status == CrossFader.FinishedStatus.Completed)
				{
					if (type == ScreenLayerBackground.BackgroundType.Common)
					{
						global::CP.SystemUtility.SafeCallback(onFinished, status);
						return;
					}
					PauseArea();
				}
				global::CP.SystemUtility.SafeCallback(onFinished, status);
			});
		}

		public void ShowBackground(string bundleName, string fileName, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			if (!IsActiveScreen(MenuScreenType.Background))
			{
				global::UnityEngine.Coroutine coroutine = StartCoroutine(AddScreenCore(MenuScreenType.Background));
			}
			ScreenLayerBackground layerComponent = GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background);
			ShowBackgroundEnableBlur(layerComponent);
			layerComponent.ShowBackground(bundleName, fileName, (CrossFader.FinishedStatus status) =>
			{
				if (status == CrossFader.FinishedStatus.Completed)
				{
					PauseArea();
				}
				global::CP.SystemUtility.SafeCallback(onFinished, status);
			});
		}

		public void ShowBackgroundSync(string bundleName, string fileName, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null, ScreenLayerBackground.BackgroundType backgroundType = ScreenLayerBackground.BackgroundType.Unknown)
		{
			if (!IsActiveScreen(MenuScreenType.Background))
			{
				global::UnityEngine.Coroutine coroutine = StartCoroutine(AddScreenCore(MenuScreenType.Background));
			}
			ScreenLayerBackground layerComponent = GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background);
			ShowBackgroundEnableBlur(layerComponent);
			layerComponent.ShowBackgroundSync(bundleName, fileName, (CrossFader.FinishedStatus status) =>
			{
				if (status == CrossFader.FinishedStatus.Completed)
				{
					PauseArea();
				}
				global::CP.SystemUtility.SafeCallback(onFinished, status);
			}, backgroundType);
		}

		private void ShowBackgroundEnableBlur(ScreenLayerBackground bg)
		{
			EnableBlur(new BlurLayerTarget(bg, bg.gameObject, DisplayLayerType.Layer_BG));
		}

		public void ActiveArea(bool isActive, bool isRenderAreaSync = true)
		{
			
			
			if (isActive)
			{
				{
					
				}
				if (IsActiveScreen(MenuScreenType.Worldmap))
				{
					global::UnityEngine.Coroutine coroutine = StartCoroutine(RemoveScreenCore(MenuScreenType.Worldmap));
				}
				if (!isRenderAreaSync)
				{
					return;
				}
			}
			else
			{
				
				if (!isRenderAreaSync)
				{
					return;
				}
			}
			
		}

		public void EnableRenderArea(bool isRendering)
		{
			
			{
				
			}
		}

		public void PlayArea()
		{
			
			
		}

		public void PauseArea()
		{
			
			
		}

		public void HideBackground(global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null, bool isPlayArea = true)
		{
			if (IsActiveScreen(MenuScreenType.Background))
			{
				ScreenLayerBackground layerComponent = GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background);
				HideBackgroundDisableBlur();
				layerComponent.HideBackground((CrossFader.FinishedStatus status) =>
				{
					if (status == CrossFader.FinishedStatus.Completed)
					{
						ScreenManager screenManager = this;
						global::UnityEngine.Coroutine coroutine = screenManager.StartCoroutine(screenManager.RemoveScreenCore(MenuScreenType.Background));
					}
					global::CP.SystemUtility.SafeCallback(onFinished, status);
				});
			}
			if (isPlayArea)
			{
				ActiveArea(isActive: true);
				PlayArea();
			}
		}

		public void HideBackgroundDisableBlur()
		{
			ScreenLayerBackground layerComponent = GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background);
			RemoveTarget(new BlurLayerTarget(layerComponent, layerComponent.gameObject, DisplayLayerType.Layer_BG));
			DisableBlur();
		}

		public ScreenLayerBackground.BackgroundType GetCurrentBackgroundType()
		{
			if (IsActiveScreen(MenuScreenType.Background))
			{
				return GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background).GetCurrentBackgroundType();
			}
			return ScreenLayerBackground.BackgroundType.Unknown;
		}

		private void OnBackKey(global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> results)
		{
			OnExecuteBackKeyProcess?.Invoke();
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.ExistsInstance)
			{
				return;
			}
			if (!results.IsNullOrEmpty())
			{
				global::UnityEngine.EventSystems.RaycastResult target = results.OrderByDescending((global::UnityEngine.EventSystems.RaycastResult x) => x.sortingOrder).FirstOrDefault();
				int sortingOrder = target.sortingOrder;
				if (sortingOrder >= 300 && (uint)(sortingOrder + -400) >= 200u)
				{
					global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> list = results.Where((global::UnityEngine.EventSystems.RaycastResult x) =>
					{
						int sortingOrder2 = target.sortingOrder;
						return x.sortingOrder == sortingOrder2;
					}).ToList();
					global::System.Collections.Generic.List<global::Sekai.DialogBase> list2 = new global::System.Collections.Generic.List<global::Sekai.DialogBase>();
					foreach (global::UnityEngine.EventSystems.RaycastResult item in list)
					{
						global::UnityEngine.Transform parent = item.gameObject.transform;
						DialogBase component;
						do
						{
							component = parent.GetComponent<DialogBase>();
							if (component != null)
							{
								break;
							}
							parent = parent.parent;
						}
						while (!(parent == null));
						if (component != null)
						{
							list2.Add(component);
						}
					}
					if (!list2.IsNullOrEmpty())
					{
						DialogBase dialogBase = list2.OrderByDescending((DialogBase x) => x.transform.GetSiblingIndex()).FirstOrDefault();
						if (dialogBase != null)
						{
							dialogBase.ExecuteBackKeyProcess();
						}
					}
					return;
				}
				if (BackKeyChecker.BackButton != null)
				{
					global::Sekai.UI.CustomButton backButton = BackKeyChecker.BackButton;
					if (((global::UnityEngine.EventSystems.RaycastResult)target).gameObject == backButton.gameObject && BackKeyChecker.BackButton.IsInteractable())
					{
						ScreenLayerHeader layerComponent = GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
						if (!(layerComponent == null) && IsActiveScreen(MenuScreenType.Header))
						{
							if (layerComponent.EnableBackUIScreen)
							{
								BackUIScreen();
								layerComponent.HidePlayerRankExpBalloon();
							}
						}
						else if (IsActiveScreen(MenuScreenType.SuperVirtualLiveLobbyHeader))
						{
							
							
						}
						return;
					}
				}
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.ExistsInstance && _sceneBackKeyHandlers.TryGetValue(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene, out var value) && value.EnableBackKeyProcess)
			{
				value.OnExecuteBackKeyProcess?.Invoke();
			}
			if (BackKeyChecker.EnableQuit)
			{
				MenuScreenType menuScreenType = currentUI?.Data.ScreenType ?? MenuScreenType.None;
				SceneManager sceneManager = global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance;
				if (menuScreenType == MenuScreenType.Home)
				{
					sceneManager.RequestScene(SceneManager.Scene.Title);
				}
				else if (sceneManager.CurrentScene == SceneManager.Scene.Title)
				{
					ShowApplicationQuitDialog();
				}
			}
		}

		private void ShowApplicationQuitDialog()
		{
			Common2ButtonDialog common2ButtonDialog = Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_QUIT_CONFIRM", "MSG_QUIT_APPLICATION", "WORD_QUIT_CONFIRM_OK", "WORD_CANCEL", OnApplicationQuitDialogOK, null);
		}

		private void OnApplicationQuitDialogOK()
		{
			global::UnityEngine.Application.Quit();
		}

		public void StartCoroutineInExternal(global::System.Collections.IEnumerator coroutine)
		{
			StartCoroutine(coroutine);
		}

		public global::UnityEngine.Camera CreateEmptyBaseCamera()
		{
			global::UnityEngine.Camera camera = cameraStack.CreateEmptyBaseCamera(transform);
			SetBaseCamera(camera);
			return camera;
		}

		public void SetBaseCamera(global::UnityEngine.Camera camera)
		{
			global::UnityEngine.Camera uICamera = GetUICamera();
			int num = ((!(cameraStack.BaseCamera == uICamera)) ? 4 : ((!(uICamera != null)) ? 4 : 0));
			cameraStack.SetBaseCamera(camera);
			if (num == 0)
			{
				cameraStack.AddToStack(uICamera, uiCameraPriority);
			}
		}

		public void AddToUICameraStack(global::UnityEngine.Camera camera, int priority)
		{
			cameraStack.AddToStack(camera, priority);
		}

		public void AddEffectOverlayLayer()
		{
			global::UnityEngine.Camera uICamera = GetUICamera();
			int num = global::UnityEngine.LayerMask.NameToLayer(EffectOverlayLayerName);
			uICamera.cullingMask += 1 << num;
		}

		public void RemoveEffectOverlayLayer()
		{
			global::UnityEngine.Camera uICamera = GetUICamera();
			int num = global::UnityEngine.LayerMask.NameToLayer(EffectOverlayLayerName);
			uICamera.cullingMask += -1 << num;
		}

		public void ShowOutOfPeriodPlayLoginStoryDialog(global::System.Action onClickOKCallback = null)
		{
			Common1ButtonDialog common1ButtonDialog = Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "MSG_OUT_OF_PERIOD_PLAY_LOGIN_STORY_DIALOG", null, onClickOKCallback);
		}

		public void ShowConfirmPlayLoginStoryDialog(MasterSpecialStoryEpisode masterSpecialStoryEpisode, int lastOpenedSpecialStoryCellViewDataId, global::System.Action<global::Sekai.MasterSpecialStoryEpisode> setMasterSpecialStoryEpisodeCallback, global::System.Action<int> showNewsDialogCallback)
		{
			Common2ButtonDialog common2ButtonDialog = Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "MSG_CONFIRM_PLAY_LOGIN_STORY_DIALOG", "WORD_DECIDE", null, () =>
			{
				setMasterSpecialStoryEpisodeCallback(masterSpecialStoryEpisode);
			}, () =>
			{
				showNewsDialogCallback(lastOpenedSpecialStoryCellViewDataId);
			});
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetUIBlurCaptureMode(UIBlurLayerManager.Mode mode)
		{
			if (uiBlurLayerManager != null)
			{
				blurCaptureModeCached = uiBlurLayerManager.CaptureMode;
			}
			await SetUIBlurCaptureModeCore(mode);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetUIBlurCaptureModeCore(UIBlurLayerManager.Mode mode)
		{
			SetUIBlurLayerManager();
			uiBlurLayerManager.CaptureMode = mode;
			if (!uiBlurLayerManager.IsEnabledBlurImage)
			{
				return;
			}
			switch (uiBlurLayerManager.CaptureMode)
			{
			case UIBlurLayerManager.Mode.Always:
				EnableRenderArea(isRendering: true);
				break;
			case UIBlurLayerManager.Mode.OnShot:
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !uiBlurLayerManager.IsBlurExecuting);
				await global::Cysharp.Threading.Tasks.UniTask.WaitForEndOfFrame(this);
				EnableRenderArea(isRendering: false);
				break;
			}
		}

		public void EnableBlur()
		{
			if (!(uiBlurLayerManager == null))
			{
				SetUICameraCullingMask(addBlur: true);
				uiBlurLayerManager.Enable();
			}
		}

		public void DisableBlur()
		{
			if (!(uiBlurLayerManager == null))
			{
				DisableBlurAsync().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask DisableBlurAsync()
		{
			ScreenLayerState screenLayerState = currentUI;
			if (screenLayerState != null && screenLayerState.Data.ScreenType == MenuScreenType.Home)
			{
				EnableRenderArea(isRendering: true);
			}
			SetUICameraCullingMask(addBlur: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitForEndOfFrame(this);
			uiBlurLayerManager.Disable();
		}

		private void SetUIBlurLayerManager()
		{
			if (!(uiBlurLayerManager != null))
			{
				UnityEngine.Object obj = global::UnityEngine.Resources.Load(uiBlurLayerManagerPrefabPath);
				if (obj is not null && !(obj is global::UnityEngine.GameObject))
				{
					throw new global::System.InvalidCastException();
				}
				global::UnityEngine.GameObject gameObject = obj as global::UnityEngine.GameObject;
				if (!(gameObject == null))
				{
					uiBlurLayerManager = global::CP.GameObjectUtility.Instantiate<UIBlurLayerManager>(gameObject, transform);
				}
			}
		}

		private void EnableBlur(BlurLayerTarget target)
		{
			if (EnableBlurSceneList.Contains(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene) && !IsStacked(target))
			{
				if (target.EnableBlur && target.LayerType >= DisplayLayerType.Layer_Header)
				{
					HideCommonBgParticle();
				}
				SetUIBlurLayerManager();
				AddTarget(target);
				(BlurLayerTarget, BlurStackDirection) tuple = default;
				EnqueueBlur((target, BlurStackDirection.Forward));
			}
		}

		private bool IsStacked(BlurLayerTarget target)
		{
			return blurTargets.Any((BlurLayerTarget x) => x.Equals(target));
		}

		private void AddTarget(BlurLayerTarget target)
		{
			if (!IsStacked(target))
			{
				blurTargets.Add(target);
			}
		}

		private void EnqueueBlur((BlurLayerTarget, BlurStackDirection) blurParam)
		{
			blurQueue.Enqueue(blurParam);
			if (blurQueue.Count == 1)
			{
				DequeueBlur().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask DequeueBlur()
		{
			global::System.Threading.CancellationTokenSource blurSettingCts = _blurSettingCts;
			if (blurSettingCts != null)
			{
				blurSettingCts.Cancel();
				_blurSettingCts?.Dispose();
			}
			_blurSettingCts = new global::System.Threading.CancellationTokenSource();
			while (true)
			{
				global::System.Collections.Generic.Queue<(global::Sekai.ScreenManager.BlurLayerTarget, global::Sekai.ScreenManager.BlurStackDirection)> queue = blurQueue;
				if (queue.Count <= 0)
				{
					break;
				}
				(BlurLayerTarget, BlurStackDirection) tuple = queue.Peek();
				await SetBlur(tuple.Item1, null, tuple.Item2);
				blurQueue.Dequeue();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetBlur(BlurLayerTarget target, global::System.Threading.CancellationTokenSource cts, BlurStackDirection dir = BlurStackDirection.Forward)
		{
			switch (uiBlurLayerManager.CaptureMode)
			{
			case UIBlurLayerManager.Mode.Always:
				SetBlurCore(target, dir);
				break;
			case UIBlurLayerManager.Mode.OnShot:
			{
				
				
				SetBlurCore(target, dir);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !uiBlurLayerManager.BlurExecuting, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _blurSettingCts.Token);
				if (uiBlurLayerManager.IsEnabledBlurImage)
				{
					await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _blurSettingCts.Token);
					EnableRenderArea(isRendering: false);
				}
				break;
			}
			}
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _blurSettingCts.Token);
		}

		private void SetBlurCore(BlurLayerTarget target, BlurStackDirection dir = BlurStackDirection.Forward)
		{
			if (!target.ExistsTarget)
			{
				return;
			}
			BlurLayerTarget blurLayerTarget;
			if (target.EnableBlur)
			{
				blurLayerTarget = target;
			}
			else
			{
				blurLayerTarget = blurTargets.LastOrDefault((BlurLayerTarget x) => x.EnableBlur);
				if (blurLayerTarget == null)
				{
					foreach (BlurLayerTarget blurTarget in blurTargets)
					{
						blurTarget.RemoveCanvasIfExists();
					}
					SetLayer(DefaultLayerName, target);
					DisableBlur();
					return;
				}
			}
			global::UnityEngine.Canvas component = GetLayerObject(blurLayerTarget.LayerType).GetComponent<global::UnityEngine.Canvas>();
			uiBlurLayerManager.SetCanvas(component);
			SetLayer(BlurLayerName, blurLayerTarget);
			EnableBlur();
			BlurLayerTarget dirTarget = ((dir != BlurStackDirection.Back) ? target : blurLayerTarget);
			global::UnityEngine.Canvas canvas = GetLayerObject(dirTarget.LayerType).GetComponent<global::UnityEngine.Canvas>();
			if (dirTarget.EnableBlur)
			{
				foreach (BlurLayerTarget item in blurTargets.Where((BlurLayerTarget x) => !x.Equals(dirTarget)))
				{
					item.RemoveCanvasIfExists();
				}
			}
			else
			{
				BlurLayerTarget blurLayerTarget2 = blurTargets.LastOrDefault((BlurLayerTarget x) =>
				{
					BlurLayerTarget blurLayerTarget3 = dirTarget;
					return x != blurLayerTarget3 && x.LayerType == blurLayerTarget3.LayerType;
				});
				if (blurLayerTarget2 != null)
				{
					canvas = blurLayerTarget2.TargetCanvas;
				}
			}
			if (!(canvas == null))
			{
				dirTarget.AddCanvasCopyFrom(canvas);
				dirTarget.TargetObject.SetLayer(global::UnityEngine.LayerMask.NameToLayer(DefaultLayerName), needSetChildren: false);
			}
		}

		private void SetLayer(string layerName, BlurLayerTarget target)
		{
			if ((uint)target.LayerType >> 31 << 31 != 0)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::UnityEngine.GameObject layerObject = GetLayerObject((DisplayLayerType)num);
				if (!(layerObject == null))
				{
					global::UnityEngine.Canvas[] componentsInChildren = layerObject.GetComponentsInChildren<global::UnityEngine.Canvas>(includeInactive: true);
					if (componentsInChildren.Length >= 1)
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							global::UnityEngine.Canvas canvas = componentsInChildren[(nint)num2];
							if ((object)canvas.gameObject != target.TargetObject)
							{
								canvas.gameObject.SetLayer(global::UnityEngine.LayerMask.NameToLayer(layerName), needSetChildren: false);
							}
							if (num3 + 1 >= componentsInChildren.Length)
							{
								break;
							}
							num2 = (uint)(num3 + 1);
							num3++;
						}
					}
				}
				if (num + 1 > (int)target.LayerType)
				{
					break;
				}
				num++;
			}
		}

		private void SetLayer(string layerName, global::UnityEngine.GameObject target)
		{
			target.SetLayer(global::UnityEngine.LayerMask.NameToLayer(layerName), needSetChildren: false);
		}

		private void DisableBlur(BlurLayerTarget target)
		{
			RemoveTarget(target);
			DisableBlur();
		}

		private void RemoveTarget(BlurLayerTarget target)
		{
			int num = blurTargets.RemoveAll((BlurLayerTarget x) => x.Equals(target));
			target.RemoveCanvasIfExists();
			SetLayer(DefaultLayerName, target);
		}

		private void SetUICameraCullingMask(bool addBlur)
		{
			int num = global::UnityEngine.LayerMask.NameToLayer(DefaultLayerName);
			int cullingMask = (addBlur ? ((1 << global::UnityEngine.LayerMask.NameToLayer(BlurLayerName)) + (1 << num)) : (1 << num));
			GetUICamera().cullingMask = cullingMask;
		}

		public void EnableBlurByScreenLayer(ScreenLayer screenLayer, DisplayLayerType layerType)
		{
			EnableBlurCore(new BlurLayerTarget(screenLayer, screenLayer.gameObject, layerType));
		}

		private void EnableBlurCore(BlurLayerTarget target)
		{
			if (blurDlalogProcessState == BlurDialogProcessState.Ready)
			{
				global::System.Collections.Generic.Queue<(global::Sekai.ScreenManager.BlurLayerTarget, global::Sekai.ScreenManager.BlurStackDirection)> queue = blurQueue;
				blurCaptureModeCached = UIBlurLayerManager.Mode.None;
				blurDlalogProcessState = BlurDialogProcessState.Opening;
				if (queue.Count > 0)
				{
					EnableBlur(target);
					return;
				}
				if (!target.EnableBlur)
				{
					EnableBlur(target);
					return;
				}
				blurCaptureModeCached = ((uiBlurLayerManager != null) ? uiBlurLayerManager.CaptureMode : UIBlurLayerManager.Mode.OnShot);
				SetUIBlurCaptureModeCore(UIBlurLayerManager.Mode.Always).Forget();
			}
			EnableBlur(target);
		}

		public void RemoveBlurByScreenLayer(ScreenLayer screenLayer, DisplayLayerType layerType)
		{
			if (!(screenLayer == null) && EnableBlurSceneList.Contains(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene))
			{
				RemoveBlurTarget(new BlurLayerTarget(screenLayer, screenLayer.gameObject, layerType));
			}
		}

		private void OnOpenPreprocessDialog(DialogBase dialog, DisplayLayerType layerType)
		{
			EnableBlurCore(new BlurLayerTarget(dialog, dialog.gameObject, layerType));
		}

		private void OnOpenedDialog()
		{
			if (blurDlalogProcessState == BlurDialogProcessState.Opening)
			{
				UIBlurLayerManager.Mode mode = blurCaptureModeCached;
				blurDlalogProcessState = BlurDialogProcessState.Ready;
				if (mode != UIBlurLayerManager.Mode.None)
				{
					SetUIBlurCaptureModeCore(mode).Forget();
				}
			}
		}

		private void OnCloseDialog(DialogBase dialog, DisplayLayerType layerType)
		{
			if (!(dialog == null) && EnableBlurSceneList.Contains(global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene))
			{
				RemoveBlurTarget(new BlurLayerTarget(dialog, dialog.gameObject, layerType));
			}
		}

		private void RemoveBlurTarget(BlurLayerTarget target)
		{
			if (target.LayerType >= DisplayLayerType.Layer_UI && target.EnableBlur)
			{
				ShowCommonBgParticle();
			}
			int count = blurTargets.Count;
			RemoveTarget(target);
			if (count <= 1)
			{
				DisableBlur();
				return;
			}
			BlurLayerTarget item = blurTargets.Last();
			(BlurLayerTarget, BlurStackDirection) tuple = default;
			EnqueueBlur((item, BlurStackDirection.Back));
		}

		private void HideCommonBgParticle()
		{
			ScreenLayerBackground layerComponent = GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background);
			if (layerComponent != null)
			{
				layerComponent.HideCommonParticle();
			}
		}

		private void ShowCommonBgParticle()
		{
			ScreenLayerBackground layerComponent = GetLayerComponent<ScreenLayerBackground>(MenuScreenType.Background);
			if (layerComponent != null)
			{
				layerComponent.ShowCommonParticle();
			}
		}

		public ScreenManager()
		{
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			fadeInColor = default;
			fadeOutColor = new global::UnityEngine.Color
			{
				a = 1f
			};
			IsAutoClearBackUIScreenOverride = true;
			contentSize = zero;
			dialogQueue = new global::System.Collections.Generic.List<global::Sekai.DialogBase>();
			dialogQueuePlayers = new global::System.Collections.Generic.List<global::Sekai.ChainDialogPlayer>();
			_sceneBackKeyHandlers = new global::System.Collections.Generic.Dictionary<global::Sekai.SceneManager.Scene, global::Sekai.ScreenManager.SceneBackKeyHandler>();
			MaintainableScreenList = new global::System.Collections.Generic.List<global::Sekai.MenuScreenType>
			{
				MenuScreenType.GachaSelect,
				MenuScreenType.MultiRoomSelect,
				MenuScreenType.CheerfulCarnivalRoomSelect,
				MenuScreenType.CrystalShop,
				MenuScreenType.VirtualLiveSelect
			};
			blurTargets = new global::System.Collections.Generic.List<global::Sekai.ScreenManager.BlurLayerTarget>();
			blurQueue = new global::System.Collections.Generic.Queue<(global::Sekai.ScreenManager.BlurLayerTarget, global::Sekai.ScreenManager.BlurStackDirection)>();
		}
	}
}
