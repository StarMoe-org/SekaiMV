using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.Live;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public abstract class UIParts3DViewerBase : global::UnityEngine.MonoBehaviour
	{
		public enum Status
		{
			None,
			Initialize,
			Downloading,
			Downloaded,
			Loading,
			Ready,
			Show,
			Error
		}

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.CanvasGroup contentRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage modelTexture;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage shadowTexture;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color shadowColor = new global::UnityEngine.Color
		{
			a = 0.5f
		};

		[global::UnityEngine.SerializeField]
		private bool visibleShadow = true;

		[global::UnityEngine.SerializeField]
		private bool enableTap = true;

		[global::UnityEngine.SerializeField]
		private bool enableDragRotate = true;

		[global::UnityEngine.SerializeField]
		private bool enableDragMove = true;

		[global::UnityEngine.SerializeField]
		private bool enablePinch = true;

		[global::UnityEngine.SerializeField]
		private bool _isFixedPinchPosition;

		[global::UnityEngine.SerializeField]
		private float _pinchSpeed = 0.001f;

		[global::UnityEngine.SerializeField]
		private EventSystemGestureHandler colliderHandler;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject loadingObj;

		[global::UnityEngine.SerializeField]
		protected EventSystemGestureListener eventSystemGestureListener;

		protected ModelRenderStudioBase studio;

		private global::UnityEngine.RectTransform extentionColliderParent;

		protected Status status;

		private global::System.Collections.Generic.List<string> dlBundles;

		private int dlComplete;

		private int dlCount;

		protected bool isDestroyed;

		private float _currentPinchCenter;

		private int _prevTouchCount;

		private bool _isZoomIncontinuous;

		public EventSystemGestureHandler ColliderHandler
		{
			get
			{
				return colliderHandler;
			}
			set
			{
				colliderHandler = value;
			}
		}

		protected global::Sekai.Live.ModelRenderStudioConfig Config { get; private set; }

		protected global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData CameraSettingData { get; private set; }

		public bool IsShow => status == Status.Show;

		public bool IsError => status == Status.Error;

		public Status CurrentStatus => status;

		public bool VisibleShadow
		{
			get
			{
				return visibleShadow;
			}
			set
			{
				global::Sekai.UI.CustomRawImage customRawImage = shadowTexture;
				visibleShadow = value;
				customRawImage.gameObject.SetActive(visibleShadow);
			}
		}

		public bool EnableTap
		{
			get
			{
				return enableTap;
			}
			set
			{
				enableTap = value;
			}
		}

		public bool EnableDragRotate
		{
			get
			{
				return enableDragRotate;
			}
			set
			{
				enableDragRotate = value;
			}
		}

		public bool EnablePinch
		{
			get
			{
				return enablePinch;
			}
			set
			{
				enablePinch = value;
			}
		}

		public global::UnityEngine.Color ShadowColor
		{
			get
			{
				return shadowColor;
			}
			set
			{
				global::Sekai.UI.CustomRawImage customRawImage = shadowTexture;
				shadowColor = value;
				customRawImage.color = value;
			}
		}

		private void Awake()
		{
		}

		// ReSekai: mouse wheel zoom for PC. The game only zooms by pinch (OnPinchScale -> UpdatePinch); one wheel notch
		// counts as the fingers spreading by WheelPinchPixels, the cursor stands in for the pinch centre (UpdatePinchCenter),
		// and the rest is the game's Zoom / CalculatePinchCenterY.
		private const float WheelPinchPixels = 40f;

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> wheelHits = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();

		private void Update()
		{
			float wheel = global::UnityEngine.Input.mouseScrollDelta.y;
			if (wheel == 0f || !enablePinch || studio == null || status != Status.Show || global::UnityEngine.Input.touchCount > 0)
			{
				return;
			}
			global::UnityEngine.Vector2 mouse = global::UnityEngine.Input.mousePosition;
			if (!IsWheelOnModel(mouse))
			{
				return;
			}
			float zoomValue = -wheel * WheelPinchPixels;
			if (zoomValue < 0f && studio.ZoomDurationRatio > 0f)
			{
				_isZoomIncontinuous = true;
				_currentPinchCenter = mouse.y;
			}
			else if (zoomValue > 0f && studio.ZoomDurationRatio < 1f)
			{
				_isZoomIncontinuous = false;
			}
			float moveValue = _isZoomIncontinuous && !_isFixedPinchPosition ? CalculatePinchCenterY() : studio.ZoomMoveValue;
			studio.Zoom(_pinchSpeed * zoomValue, moveValue);
		}

		/// <summary>The wheel zooms only where a drag would turn the model: the topmost UI under the cursor is the gesture collider.</summary>
		private bool IsWheelOnModel(global::UnityEngine.Vector2 mouse)
		{
			global::UnityEngine.EventSystems.EventSystem eventSystem = global::UnityEngine.EventSystems.EventSystem.current;
			if (eventSystem == null || colliderHandler == null)
			{
				return false;
			}
			wheelHits.Clear();
			eventSystem.RaycastAll(new global::UnityEngine.EventSystems.PointerEventData(eventSystem) { position = mouse }, wheelHits);
			return wheelHits.Count > 0 && wheelHits[0].gameObject.transform.IsChildOf(colliderHandler.transform);
		}

		public void Initialize(Model3DViewerType viewerType, bool isResizeScreenContentSize = true)
		{
			loadingObj.SetActive(value: true);
			VisibleShadow = visibleShadow;
			isDestroyed = false;
			global::Sekai.Live.ModelRenderStudioConfig modelRenderStudioConfig = global::UnityEngine.Resources.Load<global::Sekai.Live.ModelRenderStudioConfig>("Live/Config/ModelRenderStudioConfig");
			if (modelRenderStudioConfig == null)
			{
				return;
			}
			CameraSettingData = modelRenderStudioConfig.GetCameraSettings(viewerType);
			if (!InitializeStudio())
			{
				return;
			}
			eventSystemGestureListener.SetOnPinchScaleEnd(OnPinchScaleEnd);
			if (isResizeScreenContentSize)
			{
				float y = ScreenManager.Instance.ContentSize.y;
				global::UnityEngine.RectTransform rectTransform = modelTexture.rectTransform;
				global::UnityEngine.Vector3 localScale = default;
				float x;
				if (!(y * (1f / 1024f) < 1f))
				{
					float num = y * (1f / 1024f);
					float num2 = 1.2f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					x = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					x = 1f;
				}
				localScale.x = x;
				float y2;
				if (!(y * (1f / 1024f) < 1f))
				{
					float num6 = y * (1f / 1024f);
					float num7 = 1.2f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					y2 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
				}
				else
				{
					y2 = 1f;
				}
				localScale.y = y2;
				localScale.z = 1f;
				rectTransform.localScale = localScale;
				shadowTexture.rectTransform.localScale = modelTexture.rectTransform.localScale;
			}
			ModelRenderStudioBase modelRenderStudioBase = studio;
			modelTexture.texture = modelRenderStudioBase.RenderTexture;
			ModelRenderStudioBase modelRenderStudioBase2 = studio;
			shadowTexture.texture = modelRenderStudioBase2.RenderTexture;
			contentRoot.alpha = 0f;
			status = Status.Initialize;
		}

		protected abstract bool InitializeStudio();

		public void SetupExtentionColliderParent(global::UnityEngine.RectTransform parent)
		{
			extentionColliderParent = parent;
		}

		public void SetCameraCullingMask(global::UnityEngine.LayerMask mask)
		{
			if (studio != null)
			{
				studio.SetCameraCullingMask(mask);
			}
		}

		protected void StartDownload()
		{
			loadingObj.SetActive(value: true);
			status = Status.Downloading;
			dlBundles = GetDownloadBundles();
			global::System.Collections.Generic.List<string> list = dlBundles;
			dlComplete = 0;
			dlCount = 0;
			foreach (string item in list)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(item, showDLIndicator: true, OnFinishDownload);
			}
		}

		protected abstract global::System.Collections.Generic.List<string> GetDownloadBundles();

		public void RotateX(float x)
		{
			studio.Rotate(x, 0f);
		}

		private void OnFinishDownload(AssetManager.BundleElement element)
		{
			dlCount++;
			if (element.LoadStatus == AssetManager.BundleElementLoadStatus.Success)
			{
				int num = dlComplete;
				global::System.Collections.Generic.List<string> list = dlBundles;
				dlComplete = num + 1;
				if (num + 1 >= list.Count)
				{
					status = Status.Downloaded;
					global::CP.SystemUtility.SafeCallback(OnSuccessDownload, element);
				}
			}
			else
			{
				global::UnityEngine.CanvasGroup canvasGroup = contentRoot;
				status = Status.Error;
				canvasGroup.alpha = 0f;
			}
			global::System.Collections.Generic.List<string> list2 = dlBundles;
			int num2 = dlCount;
			if (num2 >= list2.Count && num2 != dlComplete)
			{
				global::CP.SystemUtility.SafeCallback(OnDownloadFailed, element);
			}
		}

		private void OnDownloadFailed(AssetManager.BundleElement element)
		{
			if (this == null)
			{
				return;
			}
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				OnFailureDownload(element);
				return;
			}
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_ERROR", "MSG_DOWNLOAD_ERROR", "WORD_RETRY", "WORD_CANCEL", () =>
			{
				OnFailureDownload(element);
			}, null);
		}

		protected abstract void OnSuccessDownload(AssetManager.BundleElement element);

		protected abstract void OnFailureDownload(AssetManager.BundleElement element);

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPointerClick()
		{
			if (enableTap && studio != null)
			{
				studio.Tap();
			}
		}

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData data)
		{
			if (extentionColliderParent != null)
			{
				colliderHandler.transform.SetParent(extentionColliderParent);
				global::UnityEngine.Transform transform = colliderHandler.transform;
				global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
				rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
				rectTransform.sizeDelta = ScreenManager.Instance.ContentSize;
			}
		}

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData data)
		{
			if (extentionColliderParent != null)
			{
				colliderHandler.transform.SetParent(modelTexture.transform);
				global::UnityEngine.Transform transform = colliderHandler.transform;
				global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
				rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
				rectTransform.sizeDelta = modelTexture.rectTransform.sizeDelta;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPinchScale(PointerGestureData data)
		{
			if (enablePinch && !(studio == null))
			{
				float deltaScale = data.DeltaScale;
				if (!(global::System.Math.Abs(deltaScale) <= 0.1f))
				{
					UpdatePinch(-deltaScale, data);
				}
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnDrag(PointerGestureData data)
		{
			if (studio == null || data.PointerCount > 1)
			{
				return;
			}
			global::UnityEngine.Vector2[] dragDelta = data.DragDelta;
			bool flag = enableDragRotate;
			float y = dragDelta[0].y;
			if (flag)
			{
				ModelRenderStudioBase modelRenderStudioBase = studio;
				if (modelRenderStudioBase is null)
				{
					throw new global::System.NullReferenceException();
				}
				modelRenderStudioBase.Rotate(dragDelta[0].x * -0.33f, 0f);
			}
			if (enableDragMove)
			{
				studio.MoveVertical(y * -0.001f);
			}
		}

		public virtual global::System.Collections.IEnumerator Destroy()
		{
			if (studio != null)
			{
				yield return studio.Destroy();
				if (modelTexture != null)
				{
					modelTexture.texture = null;
				}
				if (shadowTexture != null)
				{
					shadowTexture.texture = null;
				}
				isDestroyed = true;
			}
		}

		public void HideModelTexture()
		{
			modelTexture.enabled = false;
		}

		public void ShowModelTexture()
		{
			modelTexture.enabled = true;
		}

		private void UpdatePinch(float zoomValue, PointerGestureData data)
		{
			int touchCount = eventSystemGestureListener.TouchCount;
			if (zoomValue < 0f && touchCount != _prevTouchCount && studio.ZoomDurationRatio > 0f)
			{
				_isZoomIncontinuous = true;
				UpdatePinchCenter(data);
			}
			else if (zoomValue > 0f && studio.ZoomDurationRatio < 1f)
			{
				_isZoomIncontinuous = false;
			}
			ModelRenderStudioBase modelRenderStudioBase;
			float moveValue;
			if (_isZoomIncontinuous)
			{
				if (_isFixedPinchPosition)
				{
					modelRenderStudioBase = studio;
					moveValue = modelRenderStudioBase.ZoomMoveValue;
				}
				else
				{
					moveValue = CalculatePinchCenterY();
					modelRenderStudioBase = studio;
				}
			}
			else
			{
				modelRenderStudioBase = studio;
				moveValue = modelRenderStudioBase.ZoomMoveValue;
			}
			modelRenderStudioBase.Zoom(_pinchSpeed * zoomValue, moveValue);
			_prevTouchCount = eventSystemGestureListener.TouchCount;
		}

		private void UpdatePinchCenter(PointerGestureData data)
		{
			global::UnityEngine.Vector2[] screenPosition = data.ScreenPosition;
			switch (screenPosition.Length)
			{
			case 0:
				throw new global::System.IndexOutOfRangeException();
			case 1:
				throw new global::System.IndexOutOfRangeException();
			}
			float y = screenPosition[0].y;
			_currentPinchCenter = y + (screenPosition[1].y - y) * 0.5f;
		}

		private float CalculatePinchCenterY()
		{
			float zoomMoveValue = studio.ZoomMoveValue;
			float currentPinchCenter = _currentPinchCenter;
			int height = global::UnityEngine.Screen.height;
			float zoomDurationRatio = studio.ZoomDurationRatio;
			float num6;
			if (!(currentPinchCenter / (float)height < 0f))
			{
				float num = currentPinchCenter / (float)height;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = 0f;
			}
			float num7 = num6 - zoomMoveValue;
			float num13;
			if (!(zoomDurationRatio * 0.5f < 0f))
			{
				float num8 = zoomDurationRatio * 0.5f;
				float num9 = 1f;
				float num10 = num8;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
			}
			else
			{
				num13 = 0f;
			}
			float result;
			if (!(zoomMoveValue + num7 * num13 < 0f))
			{
				float num19;
				if (!(currentPinchCenter / (float)height < 0f))
				{
					float num14 = currentPinchCenter / (float)height;
					float num15 = 1f;
					float num16 = num14;
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
				}
				else
				{
					num19 = 0f;
				}
				float num20 = num19 - zoomMoveValue;
				float num26;
				if (!(zoomDurationRatio * 0.5f < 0f))
				{
					float num21 = zoomDurationRatio * 0.5f;
					float num22 = 1f;
					float num23 = num21;
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
				}
				else
				{
					num26 = 0f;
				}
				float num27 = zoomMoveValue + num20 * num26;
				float num28 = 1f;
				float num29 = num27;
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				result = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29))))));
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		private void OnPinchScaleEnd()
		{
			_prevTouchCount = 0;
		}
	}
}
