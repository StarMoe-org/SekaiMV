using System;
using System.Collections;
using NaughtyAttributes;
using Sekai.Constants;
using Sekai.Core;
using Sekai.Live;
using Sekai.Scripts.Live.Common;
using UnityEngine;

namespace Sekai
{
	public abstract class ModelRenderStudioBase : global::UnityEngine.MonoBehaviour
	{
		public abstract class CameraSettingData
		{
			public readonly float NearPosition;

			public readonly float FarPosition;

			public readonly float ZoomDuration;

			public CameraSettingData(float zoomDuration, float nearPosition, float farPosition)
			{
				FarPosition = farPosition;
				ZoomDuration = zoomDuration;
				NearPosition = nearPosition;
			}
		}

		public sealed class OrthographicCameraData : CameraSettingData
		{
			public readonly float NearSize;

			public readonly float FarSize;

			public OrthographicCameraData(float nearSize, float farSize, float zoomDuration, float nearPosition, float farPosition)
				: base(zoomDuration, nearPosition, farPosition)
			{
				NearSize = nearSize;
				FarSize = farSize;
			}
		}

		public sealed class PerspectiveCameraData : CameraSettingData
		{
			public readonly float NearZ;

			public readonly float FarZ;

			public readonly float Fov;

			public PerspectiveCameraData(float nearZ, float farZ, float zoomDuration, float nearPosition, float farPosition, float fov)
				: base(zoomDuration, nearPosition, farPosition)
			{
				NearZ = nearZ;
				FarZ = farZ;
				Fov = fov;
			}
		}

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private float _zoomValue;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private float _zoomMoveValue = 1f;

		private float _moveValue;

		private static readonly string SubCameraPath = "Camera/MonitorCamera";

		protected global::UnityEngine.GameObject model;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Camera renderCamera;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform stageRoot;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform cameraRoot;

		private global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData cameraSetting;

		private int width = 1024;

		private int height = 1024;

		public global::UnityEngine.RenderTexture RenderTexture { get; private set; }

		protected global::Sekai.Scripts.Live.Common.CharacterLightData CharacterLightData { get; private set; }

		public float ZoomDurationRatio { get; private set; }

		public float ZoomMoveValue => _zoomMoveValue;

		public void Initialize(global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData data)
		{
			cameraSetting = data;
			int num = width;
			int num2 = height;
			// ReSekai: the game draws this picture 1024 pixels high without anti-aliasing and stretches it over the screen: fine
			// on a phone, jagged in a desktop window several times that size (the game's render loop takes no MSAA either).
			// On a desktop it is drawn at twice the height of the window (at most 4096) with mip maps, so the UI shrinks it
			// with a proper filter: every screen pixel is the average of the pixels drawn for it.
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor(num, num2, global::UnityEngine.RenderTextureFormat.ARGB32, 24);
			if (!global::UnityEngine.Application.isMobilePlatform && num2 > 0)
			{
				int tall = global::UnityEngine.Mathf.Clamp(global::UnityEngine.Screen.height * 2, num2, 4096);
				renderTextureDescriptor.width = global::UnityEngine.Mathf.Max(1, global::UnityEngine.Mathf.RoundToInt((float)num * tall / num2));
				renderTextureDescriptor.height = tall;
				renderTextureDescriptor.useMipMap = true;
				renderTextureDescriptor.autoGenerateMips = true;
			}
			RenderTexture = new global::UnityEngine.RenderTexture(renderTextureDescriptor);
			if (renderTextureDescriptor.useMipMap)
			{
				RenderTexture.filterMode = global::UnityEngine.FilterMode.Trilinear;
			}
			renderCamera.targetTexture = RenderTexture;
			global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData cameraSettingData = cameraSetting;
			if (cameraSettingData != null)
			{
				if (!(cameraSettingData is global::Sekai.Live.ModelRenderStudioConfig.OrthographicCameraData))
				{
					if (cameraSettingData is global::Sekai.Live.ModelRenderStudioConfig.PerspectiveCameraData)
					{
						global::Sekai.Live.ModelRenderStudioConfig.PerspectiveCameraData perspectiveCameraData = cameraSettingData as global::Sekai.Live.ModelRenderStudioConfig.PerspectiveCameraData;
						renderCamera.orthographic = false;
						renderCamera.fieldOfView = perspectiveCameraData.Fov;
					}
				}
				else
				{
					renderCamera.orthographic = true;
				}
			}
			global::Sekai.Core.GraphicsUtility.CreateGlobalSettings(transform).Quality = global::Sekai.Core.SekaiGlobalSettings.GraphicsQuality.Middle;
			SekaiDirectionalLight sekaiDirectionalLight = global::Sekai.Core.GraphicsUtility.CreateDirectionalLight(cameraRoot);
			global::Sekai.Core.SekaiCharacterAmbientLight component = global::Sekai.Core.GraphicsUtility.CreateCharacterAmbientLight(0, cameraRoot).GetComponent<global::Sekai.Core.SekaiCharacterAmbientLight>();
			global::Sekai.Core.SekaiCharacterRimLight component2 = global::Sekai.Core.GraphicsUtility.CreateCharacterRimLight(cameraRoot).GetComponent<global::Sekai.Core.SekaiCharacterRimLight>();
			component2.Setup(0, renderCamera, global::Sekai.Constants.CharacterLightConstants.CHARACTER_RIM_LIGHT_RANGE);
			component2.Color = global::Sekai.Constants.CharacterLightConstants.CHARACTER_RIM_LIGHT_COLOR;
			component2.transform.localEulerAngles = global::Sekai.Constants.CharacterLightConstants.CHARACTER_RIM_LIGHT_ROTATION;
			sekaiDirectionalLight.transform.localEulerAngles = global::Sekai.Constants.CharacterLightConstants.DIRECTIONAL_LIGHT_ROTATION;
			component.Color = global::Sekai.Constants.CharacterLightConstants.CHARACTER_AMBIENT_LIGHT_COLOR;
			SekaiGlobalSpotLight sekaiGlobalSpotLight = global::Sekai.Core.GraphicsUtility.CreateGlobalSpotLight(cameraRoot);
			CharacterLightData = new global::Sekai.Scripts.Live.Common.CharacterLightData(sekaiDirectionalLight);
			global::UnityEngine.Vector3 localPosition = renderCamera.transform.localPosition;
			global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData cameraSettingData2 = cameraSetting;
			global::UnityEngine.Camera camera = renderCamera;
			float topLowerLimitPosition = cameraSettingData2.TopLowerLimitPosition;
			camera.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = topLowerLimitPosition,
				z = localPosition.z
			};
			Zoom(0f, _zoomMoveValue, isSetUp: true);
		}

		private void SetupZoom()
		{
			Zoom(0f, _zoomMoveValue, isSetUp: true);
		}

		public void SetTextureSize(int width, int height)
		{
			this.width = width;
			this.height = height;
		}

		public void SetCameraCullingMask(global::UnityEngine.LayerMask mask)
		{
			if (renderCamera != null)
			{
				renderCamera.cullingMask = mask;
			}
		}

		protected virtual global::System.Collections.IEnumerator UnloadModel()
		{
			ModelRenderStudioBase modelRenderStudioBase = this;
			if (modelRenderStudioBase.model != null)
			{
				UnityEngine.Object.Destroy(modelRenderStudioBase.model);
				modelRenderStudioBase.model = null;
			}
			yield return global::UnityEngine.Resources.UnloadUnusedAssets();
		}

		public void MoveVertical(float y)
		{
			if (!(ZoomDurationRatio >= 1f))
			{
				CalculateCameraMovePosition(y);
			}
		}

		public void Rotate(float x, float y)
		{
			if (model != null)
			{
				cameraRoot.transform.Rotate(global::UnityEngine.Vector3.up, -x);
			}
		}

		public void Tap()
		{
		}

		public void Zoom(float zoomValue, float moveValue, bool isSetUp = false)
		{
			float zoomValue2 = _zoomValue;
			global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData cameraSettingData = cameraSetting;
			_zoomValue = zoomValue2 + zoomValue;
			float zoomDuration = cameraSettingData.ZoomDuration;
			float num6;
			if (!((zoomValue2 + zoomValue) / zoomDuration < 0f))
			{
				float num = (zoomValue2 + zoomValue) / zoomDuration;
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
			_zoomValue = zoomDuration * num6;
			float num12;
			if (!((zoomValue2 + zoomValue) / zoomDuration < 0f))
			{
				float num7 = (zoomValue2 + zoomValue) / zoomDuration;
				float num8 = 1f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
			}
			else
			{
				num12 = 0f;
			}
			if (zoomDuration * num12 < 0f && !isSetUp)
			{
				return;
			}
			_zoomMoveValue = moveValue;
			float num18;
			if (!((zoomValue2 + zoomValue) / zoomDuration < 0f))
			{
				float num13 = (zoomValue2 + zoomValue) / zoomDuration;
				float num14 = 1f;
				float num15 = num13;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
			}
			else
			{
				num18 = 0f;
			}
			CalculateCameraZoom(moveValue, zoomDuration * num18);
			global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData cameraSettingData2 = cameraSetting;
			if (cameraSettingData2 == null)
			{
				return;
			}
			if (!(cameraSettingData2 is global::Sekai.Live.ModelRenderStudioConfig.OrthographicCameraData))
			{
				global::Sekai.Live.ModelRenderStudioConfig.PerspectiveCameraData perspectiveCameraData = cameraSettingData2 as global::Sekai.Live.ModelRenderStudioConfig.PerspectiveCameraData;
				if (cameraSettingData2 is global::Sekai.Live.ModelRenderStudioConfig.PerspectiveCameraData)
				{
					global::UnityEngine.Vector3 localPosition = renderCamera.transform.localPosition;
					global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData cameraSettingData3 = cameraSetting;
					float zoomValue3 = _zoomValue;
					float zoomDuration2 = cameraSettingData3.ZoomDuration;
					global::UnityEngine.Camera camera = renderCamera;
					float nearZ = perspectiveCameraData.NearZ;
					float farZ = perspectiveCameraData.FarZ;
					global::UnityEngine.Transform transform = camera.transform;
					global::UnityEngine.Vector3 localPosition2 = new global::UnityEngine.Vector3
					{
						x = localPosition.x,
						y = localPosition.y
					};
					float num19 = farZ - nearZ;
					float num25;
					if (!(zoomValue3 / zoomDuration2 < 0f))
					{
						float num20 = zoomValue3 / zoomDuration2;
						float num21 = 1f;
						float num22 = num20;
						uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
						uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
						num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
					}
					else
					{
						num25 = 0f;
					}
					float num26 = 0f;
					float num27 = num25;
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
					uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					localPosition2.z = nearZ + num19 * ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 & num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 > num26)) ? num26 : num27))))));
					transform.localPosition = localPosition2;
				}
			}
			else
			{
				global::Sekai.Live.ModelRenderStudioConfig.OrthographicCameraData orthographicCameraData = cameraSettingData2 as global::Sekai.Live.ModelRenderStudioConfig.OrthographicCameraData;
				float zoomValue4 = _zoomValue;
				float zoomDuration3 = orthographicCameraData.ZoomDuration;
				global::UnityEngine.Camera camera2 = renderCamera;
				float nearSize = orthographicCameraData.NearSize;
				float farSize = orthographicCameraData.FarSize;
				float num35;
				if (!(zoomValue4 / zoomDuration3 < 0f))
				{
					float num30 = zoomValue4 / zoomDuration3;
					float num31 = 1f;
					float num32 = num30;
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					num35 = ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 < num31)) ? num31 : num32))))));
				}
				else
				{
					num35 = 0f;
				}
				float num36 = 0f;
				float num37 = num35;
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
				uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				camera2.orthographicSize = nearSize + ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 & num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 > num36)) ? num36 : num37)))))) * (farSize - nearSize);
			}
		}

		private void CalculateCameraMovePosition(float moveValue)
		{
			global::UnityEngine.Vector3 localPosition = renderCamera.transform.localPosition;
			global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData cameraSettingData = cameraSetting;
			_moveValue = localPosition.y;
			float num = ZoomDurationRatio;
			float bottomLowerLimitPosition = cameraSettingData.BottomLowerLimitPosition;
			float bottomUpperLimitPosition = cameraSettingData.BottomUpperLimitPosition;
			float topLowerLimitPosition = cameraSettingData.TopLowerLimitPosition;
			float topUpperLimitPosition = cameraSettingData.TopUpperLimitPosition;
			float num2 = localPosition.y + moveValue;
			float num3 = bottomUpperLimitPosition - bottomLowerLimitPosition;
			float num8;
			if (!(num < 0f))
			{
				float num4 = 1f;
				float num5 = num;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = 0f;
			}
			float num15;
			if (num2 < bottomLowerLimitPosition + num3 * num8)
			{
				float num9 = bottomUpperLimitPosition - bottomLowerLimitPosition;
				float num14;
				if (!(num < 0f))
				{
					float num10 = 1f;
					float num11 = num;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				num15 = bottomLowerLimitPosition + num9 * num14;
			}
			else
			{
				num15 = localPosition.y + moveValue;
			}
			float num16 = topUpperLimitPosition - topLowerLimitPosition;
			float num21;
			if (!(num < 0f))
			{
				float num17 = 1f;
				float num18 = num;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
			}
			else
			{
				num21 = 0f;
			}
			float moveValue2;
			if (num15 > topLowerLimitPosition + num16 * num21)
			{
				float num22 = topUpperLimitPosition - topLowerLimitPosition;
				float num27;
				if (!(num < 0f))
				{
					float num23 = 1f;
					float num24 = num;
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 < num23)) ? num23 : num24))))));
				}
				else
				{
					num27 = 0f;
				}
				moveValue2 = topLowerLimitPosition + num22 * num27;
			}
			else
			{
				float num28 = localPosition.y + moveValue;
				float num29 = bottomUpperLimitPosition - bottomLowerLimitPosition;
				float num34;
				if (!(num < 0f))
				{
					float num30 = 1f;
					float num31 = num;
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
				}
				else
				{
					num34 = 0f;
				}
				if (num28 < bottomLowerLimitPosition + num29 * num34)
				{
					float num35 = bottomUpperLimitPosition - bottomLowerLimitPosition;
					float num40;
					if (!(num < 0f))
					{
						float num36 = 1f;
						float num37 = num;
						uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
						uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
						num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 < num36)) ? num36 : num37))))));
					}
					else
					{
						num40 = 0f;
					}
					moveValue2 = bottomLowerLimitPosition + num35 * num40;
				}
				else
				{
					moveValue2 = localPosition.y + moveValue;
				}
			}
			_moveValue = moveValue2;
			float num41 = bottomUpperLimitPosition - bottomLowerLimitPosition;
			float num46;
			if (!(num < 0f))
			{
				float num42 = 1f;
				float num43 = num;
				uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
				uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
				num46 = ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 < num42)) ? num42 : num43))))));
			}
			else
			{
				num46 = 0f;
			}
			float num47 = bottomLowerLimitPosition + num41 * num46;
			float num48 = topUpperLimitPosition - topLowerLimitPosition;
			float num53;
			if (!(num < 0f))
			{
				float num49 = 1f;
				float num50 = num;
				uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
				uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
				num53 = ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 < num49)) ? num49 : num50))))));
			}
			else
			{
				num53 = 0f;
			}
			float zoomMoveValue;
			if (num47 == topLowerLimitPosition + num48 * num53)
			{
				zoomMoveValue = 0f;
			}
			else
			{
				float num54 = localPosition.y + moveValue;
				float num55 = bottomUpperLimitPosition - bottomLowerLimitPosition;
				float num60;
				if (!(num < 0f))
				{
					float num56 = 1f;
					float num57 = num;
					uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num57);
					uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
					num60 = ((num57 == num56) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | num59)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : ((!(num57 < num56)) ? num56 : num57))))));
				}
				else
				{
					num60 = 0f;
				}
				float num67;
				if (num54 < bottomLowerLimitPosition + num55 * num60)
				{
					float num61 = bottomUpperLimitPosition - bottomLowerLimitPosition;
					float num66;
					if (!(num < 0f))
					{
						float num62 = 1f;
						float num63 = num;
						uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
						uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
						num66 = ((num63 == num62) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | num65)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : ((!(num63 < num62)) ? num62 : num63))))));
					}
					else
					{
						num66 = 0f;
					}
					num67 = bottomLowerLimitPosition + num61 * num66;
				}
				else
				{
					num67 = localPosition.y + moveValue;
				}
				float num68 = topUpperLimitPosition - topLowerLimitPosition;
				float num73;
				if (!(num < 0f))
				{
					float num69 = 1f;
					float num70 = num;
					uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
					uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
					num73 = ((num70 == num69) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | num72)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : ((!(num70 < num69)) ? num69 : num70))))));
				}
				else
				{
					num73 = 0f;
				}
				float num80;
				if (num67 > topLowerLimitPosition + num68 * num73)
				{
					float num74 = topUpperLimitPosition - topLowerLimitPosition;
					float num79;
					if (!(num < 0f))
					{
						float num75 = 1f;
						float num76 = num;
						uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
						uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
						num79 = ((num76 == num75) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | num78)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : ((!(num76 < num75)) ? num75 : num76))))));
					}
					else
					{
						num79 = 0f;
					}
					num80 = topLowerLimitPosition + num74 * num79;
				}
				else
				{
					float num81 = localPosition.y + moveValue;
					float num82 = bottomUpperLimitPosition - bottomLowerLimitPosition;
					float num87;
					if (!(num < 0f))
					{
						float num83 = 1f;
						float num84 = num;
						uint num85 = (uint)global::System.BitConverter.SingleToInt32Bits(num84);
						uint num86 = (uint)global::System.BitConverter.SingleToInt32Bits(num83);
						num87 = ((num84 == num83) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | num86)) : (((num85 & 0x7FFFFFFF) > 2139095040 && (num85 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : ((!(num84 < num83)) ? num83 : num84))))));
					}
					else
					{
						num87 = 0f;
					}
					if (num81 < bottomLowerLimitPosition + num82 * num87)
					{
						float num88 = bottomUpperLimitPosition - bottomLowerLimitPosition;
						float num93;
						if (!(num < 0f))
						{
							float num89 = 1f;
							float num90 = num;
							uint num91 = (uint)global::System.BitConverter.SingleToInt32Bits(num90);
							uint num92 = (uint)global::System.BitConverter.SingleToInt32Bits(num89);
							num93 = ((num90 == num89) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | num92)) : (((num91 & 0x7FFFFFFF) > 2139095040 && (num91 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040 && (num92 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : ((!(num90 < num89)) ? num89 : num90))))));
						}
						else
						{
							num93 = 0f;
						}
						num80 = bottomLowerLimitPosition + num88 * num93;
					}
					else
					{
						num80 = localPosition.y + moveValue;
					}
				}
				float num94 = bottomUpperLimitPosition - bottomLowerLimitPosition;
				float num99;
				if (!(num < 0f))
				{
					float num95 = 1f;
					float num96 = num;
					uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num96);
					uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
					num99 = ((num96 == num95) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | num98)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : ((!(num96 < num95)) ? num95 : num96))))));
				}
				else
				{
					num99 = 0f;
				}
				float num100 = num80 - (bottomLowerLimitPosition + num94 * num99);
				float num101 = topUpperLimitPosition - topLowerLimitPosition;
				float num106;
				if (!(num < 0f))
				{
					float num102 = 1f;
					float num103 = num;
					uint num104 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
					uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num102);
					num106 = ((num103 == num102) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | num105)) : (((num104 & 0x7FFFFFFF) > 2139095040 && (num104 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : ((!(num103 < num102)) ? num102 : num103))))));
				}
				else
				{
					num106 = 0f;
				}
				float num107 = topLowerLimitPosition + num101 * num106;
				float num108 = bottomUpperLimitPosition - bottomLowerLimitPosition;
				float num113;
				if (!(num < 0f))
				{
					float num109 = 1f;
					float num110 = num;
					uint num111 = (uint)global::System.BitConverter.SingleToInt32Bits(num110);
					uint num112 = (uint)global::System.BitConverter.SingleToInt32Bits(num109);
					num113 = ((num110 == num109) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | num112)) : (((num111 & 0x7FFFFFFF) > 2139095040 && (num111 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040 && (num112 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : ((!(num110 < num109)) ? num109 : num110))))));
				}
				else
				{
					num113 = 0f;
				}
				if (num100 / (num107 - (bottomLowerLimitPosition + num108 * num113)) < 0f)
				{
					zoomMoveValue = 0f;
				}
				else
				{
					float num114 = localPosition.y + moveValue;
					float num115 = bottomUpperLimitPosition - bottomLowerLimitPosition;
					float num120;
					if (!(num < 0f))
					{
						float num116 = 1f;
						float num117 = num;
						uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
						uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
						num120 = ((num117 == num116) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | num119)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : ((!(num117 < num116)) ? num116 : num117))))));
					}
					else
					{
						num120 = 0f;
					}
					float num127;
					if (num114 < bottomLowerLimitPosition + num115 * num120)
					{
						float num121 = bottomUpperLimitPosition - bottomLowerLimitPosition;
						float num126;
						if (!(num < 0f))
						{
							float num122 = 1f;
							float num123 = num;
							uint num124 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
							uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num122);
							num126 = ((num123 == num122) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | num125)) : (((num124 & 0x7FFFFFFF) > 2139095040 && (num124 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num124 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : ((!(num123 < num122)) ? num122 : num123))))));
						}
						else
						{
							num126 = 0f;
						}
						num127 = bottomLowerLimitPosition + num121 * num126;
					}
					else
					{
						num127 = localPosition.y + moveValue;
					}
					float num128 = topUpperLimitPosition - topLowerLimitPosition;
					float num133;
					if (!(num < 0f))
					{
						float num129 = 1f;
						float num130 = num;
						uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
						uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
						num133 = ((num130 == num129) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | num132)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : ((!(num130 < num129)) ? num129 : num130))))));
					}
					else
					{
						num133 = 0f;
					}
					float num140;
					if (num127 > topLowerLimitPosition + num128 * num133)
					{
						float num134 = topUpperLimitPosition - topLowerLimitPosition;
						float num139;
						if (!(num < 0f))
						{
							float num135 = 1f;
							float num136 = num;
							uint num137 = (uint)global::System.BitConverter.SingleToInt32Bits(num136);
							uint num138 = (uint)global::System.BitConverter.SingleToInt32Bits(num135);
							num139 = ((num136 == num135) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | num138)) : (((num137 & 0x7FFFFFFF) > 2139095040 && (num137 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040 && (num138 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : ((!(num136 < num135)) ? num135 : num136))))));
						}
						else
						{
							num139 = 0f;
						}
						num140 = topLowerLimitPosition + num134 * num139;
					}
					else
					{
						float num141 = localPosition.y + moveValue;
						float num142 = bottomUpperLimitPosition - bottomLowerLimitPosition;
						float num147;
						if (!(num < 0f))
						{
							float num143 = 1f;
							float num144 = num;
							uint num145 = (uint)global::System.BitConverter.SingleToInt32Bits(num144);
							uint num146 = (uint)global::System.BitConverter.SingleToInt32Bits(num143);
							num147 = ((num144 == num143) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | num146)) : (((num145 & 0x7FFFFFFF) > 2139095040 && (num145 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : (((num146 & 0x7FFFFFFF) > 2139095040 && (num146 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num145 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : (((num146 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : ((!(num144 < num143)) ? num143 : num144))))));
						}
						else
						{
							num147 = 0f;
						}
						if (num141 < bottomLowerLimitPosition + num142 * num147)
						{
							float num148 = bottomUpperLimitPosition - bottomLowerLimitPosition;
							float num153;
							if (!(num < 0f))
							{
								float num149 = 1f;
								float num150 = num;
								uint num151 = (uint)global::System.BitConverter.SingleToInt32Bits(num150);
								uint num152 = (uint)global::System.BitConverter.SingleToInt32Bits(num149);
								num153 = ((num150 == num149) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | num152)) : (((num151 & 0x7FFFFFFF) > 2139095040 && (num151 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040 && (num152 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : (((num151 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : ((!(num150 < num149)) ? num149 : num150))))));
							}
							else
							{
								num153 = 0f;
							}
							num140 = bottomLowerLimitPosition + num148 * num153;
						}
						else
						{
							num140 = localPosition.y + moveValue;
						}
					}
					float num154 = bottomUpperLimitPosition - bottomLowerLimitPosition;
					float num159;
					if (!(num < 0f))
					{
						float num155 = 1f;
						float num156 = num;
						uint num157 = (uint)global::System.BitConverter.SingleToInt32Bits(num156);
						uint num158 = (uint)global::System.BitConverter.SingleToInt32Bits(num155);
						num159 = ((num156 == num155) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | num158)) : (((num157 & 0x7FFFFFFF) > 2139095040 && (num157 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : (((num158 & 0x7FFFFFFF) > 2139095040 && (num158 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : (((num157 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : (((num158 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : ((!(num156 < num155)) ? num155 : num156))))));
					}
					else
					{
						num159 = 0f;
					}
					float num160 = num140 - (bottomLowerLimitPosition + num154 * num159);
					float num161 = topUpperLimitPosition - topLowerLimitPosition;
					float num166;
					if (!(num < 0f))
					{
						float num162 = 1f;
						float num163 = num;
						uint num164 = (uint)global::System.BitConverter.SingleToInt32Bits(num163);
						uint num165 = (uint)global::System.BitConverter.SingleToInt32Bits(num162);
						num166 = ((num163 == num162) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | num165)) : (((num164 & 0x7FFFFFFF) > 2139095040 && (num164 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040 && (num165 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : (((num164 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : ((!(num163 < num162)) ? num162 : num163))))));
					}
					else
					{
						num166 = 0f;
					}
					float num167 = topLowerLimitPosition + num161 * num166;
					float num168 = bottomUpperLimitPosition - bottomLowerLimitPosition;
					float num173;
					if (!(num < 0f))
					{
						float num169 = 1f;
						float num170 = num;
						uint num171 = (uint)global::System.BitConverter.SingleToInt32Bits(num170);
						uint num172 = (uint)global::System.BitConverter.SingleToInt32Bits(num169);
						num173 = ((num170 == num169) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | num172)) : (((num171 & 0x7FFFFFFF) > 2139095040 && (num171 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num172 & 0x7FFFFFFF) > 2139095040 && (num172 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : (((num171 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num172 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : ((!(num170 < num169)) ? num169 : num170))))));
					}
					else
					{
						num173 = 0f;
					}
					float num174 = num160 / (num167 - (bottomLowerLimitPosition + num168 * num173));
					float num175 = 1f;
					float num176 = num174;
					uint num177 = (uint)global::System.BitConverter.SingleToInt32Bits(num176);
					uint num178 = (uint)global::System.BitConverter.SingleToInt32Bits(num175);
					zoomMoveValue = ((num176 == num175) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | num178)) : (((num177 & 0x7FFFFFFF) > 2139095040 && (num177 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | 0x400000)) : (((num178 & 0x7FFFFFFF) > 2139095040 && (num178 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : (((num177 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | 0x400000)) : (((num178 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : ((!(num176 < num175)) ? num175 : num176))))));
				}
			}
			global::UnityEngine.Camera camera = renderCamera;
			_zoomMoveValue = zoomMoveValue;
			global::UnityEngine.Transform transform = camera.transform;
			global::UnityEngine.Vector3 localPosition2 = new global::UnityEngine.Vector3
			{
				x = localPosition.x
			};
			float num179 = localPosition.y + moveValue;
			float num180 = bottomUpperLimitPosition - bottomLowerLimitPosition;
			float num185;
			if (!(num < 0f))
			{
				float num181 = 1f;
				float num182 = num;
				uint num183 = (uint)global::System.BitConverter.SingleToInt32Bits(num182);
				uint num184 = (uint)global::System.BitConverter.SingleToInt32Bits(num181);
				num185 = ((num182 == num181) ? global::System.BitConverter.Int32BitsToSingle((int)(num183 | num184)) : (((num183 & 0x7FFFFFFF) > 2139095040 && (num183 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num183 | 0x400000)) : (((num184 & 0x7FFFFFFF) > 2139095040 && (num184 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 | 0x400000)) : (((num183 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num183 | 0x400000)) : (((num184 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 | 0x400000)) : ((!(num182 < num181)) ? num181 : num182))))));
			}
			else
			{
				num185 = 0f;
			}
			float num192;
			if (num179 < bottomLowerLimitPosition + num180 * num185)
			{
				float num186 = bottomUpperLimitPosition - bottomLowerLimitPosition;
				float num191;
				if (!(num < 0f))
				{
					float num187 = 1f;
					float num188 = num;
					uint num189 = (uint)global::System.BitConverter.SingleToInt32Bits(num188);
					uint num190 = (uint)global::System.BitConverter.SingleToInt32Bits(num187);
					num191 = ((num188 == num187) ? global::System.BitConverter.Int32BitsToSingle((int)(num189 | num190)) : (((num189 & 0x7FFFFFFF) > 2139095040 && (num189 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num189 | 0x400000)) : (((num190 & 0x7FFFFFFF) > 2139095040 && (num190 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num190 | 0x400000)) : (((num189 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num189 | 0x400000)) : (((num190 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num190 | 0x400000)) : ((!(num188 < num187)) ? num187 : num188))))));
				}
				else
				{
					num191 = 0f;
				}
				num192 = bottomLowerLimitPosition + num186 * num191;
			}
			else
			{
				num192 = localPosition.y + moveValue;
			}
			float num193 = topUpperLimitPosition - topLowerLimitPosition;
			float num198;
			if (!(num < 0f))
			{
				float num194 = 1f;
				float num195 = num;
				uint num196 = (uint)global::System.BitConverter.SingleToInt32Bits(num195);
				uint num197 = (uint)global::System.BitConverter.SingleToInt32Bits(num194);
				num198 = ((num195 == num194) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | num197)) : (((num196 & 0x7FFFFFFF) > 2139095040 && (num196 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : (((num197 & 0x7FFFFFFF) > 2139095040 && (num197 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num197 | 0x400000)) : (((num196 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : (((num197 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num197 | 0x400000)) : ((!(num195 < num194)) ? num194 : num195))))));
			}
			else
			{
				num198 = 0f;
			}
			float y;
			if (num192 > topLowerLimitPosition + num193 * num198)
			{
				float num199 = topUpperLimitPosition - topLowerLimitPosition;
				float num204;
				if (!(num < 0f))
				{
					float num200 = 1f;
					float num201 = num;
					uint num202 = (uint)global::System.BitConverter.SingleToInt32Bits(num201);
					uint num203 = (uint)global::System.BitConverter.SingleToInt32Bits(num200);
					num204 = ((num201 == num200) ? global::System.BitConverter.Int32BitsToSingle((int)(num202 | num203)) : (((num202 & 0x7FFFFFFF) > 2139095040 && (num202 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num202 | 0x400000)) : (((num203 & 0x7FFFFFFF) > 2139095040 && (num203 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num203 | 0x400000)) : (((num202 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num202 | 0x400000)) : (((num203 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num203 | 0x400000)) : ((!(num201 < num200)) ? num200 : num201))))));
				}
				else
				{
					num204 = 0f;
				}
				y = topLowerLimitPosition + num199 * num204;
			}
			else
			{
				float num205 = localPosition.y + moveValue;
				float num206 = bottomUpperLimitPosition - bottomLowerLimitPosition;
				float num211;
				if (!(num < 0f))
				{
					float num207 = 1f;
					float num208 = num;
					uint num209 = (uint)global::System.BitConverter.SingleToInt32Bits(num208);
					uint num210 = (uint)global::System.BitConverter.SingleToInt32Bits(num207);
					num211 = ((num208 == num207) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 | num210)) : (((num209 & 0x7FFFFFFF) > 2139095040 && (num209 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 | 0x400000)) : (((num210 & 0x7FFFFFFF) > 2139095040 && (num210 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : (((num209 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 | 0x400000)) : (((num210 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : ((!(num208 < num207)) ? num207 : num208))))));
				}
				else
				{
					num211 = 0f;
				}
				if (num205 < bottomLowerLimitPosition + num206 * num211)
				{
					float num212 = bottomUpperLimitPosition - bottomLowerLimitPosition;
					float num217;
					if (!(num < 0f))
					{
						float num213 = 1f;
						float num214 = num;
						uint num215 = (uint)global::System.BitConverter.SingleToInt32Bits(num214);
						uint num216 = (uint)global::System.BitConverter.SingleToInt32Bits(num213);
						num217 = ((num214 == num213) ? global::System.BitConverter.Int32BitsToSingle((int)(num215 | num216)) : (((num215 & 0x7FFFFFFF) > 2139095040 && (num215 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num215 | 0x400000)) : (((num216 & 0x7FFFFFFF) > 2139095040 && (num216 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num216 | 0x400000)) : (((num215 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num215 | 0x400000)) : (((num216 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num216 | 0x400000)) : ((!(num214 < num213)) ? num213 : num214))))));
					}
					else
					{
						num217 = 0f;
					}
					y = bottomLowerLimitPosition + num212 * num217;
				}
				else
				{
					y = localPosition.y + moveValue;
				}
			}
			localPosition2.y = y;
			localPosition2.z = localPosition.z;
			transform.localPosition = localPosition2;
		}

		private void CalculateCameraZoom(float moveValue, float zoomValue)
		{
			global::UnityEngine.Vector3 localPosition = renderCamera.transform.localPosition;
			global::Sekai.Live.ModelRenderStudioConfig.CameraSettingData cameraSettingData = cameraSetting;
			float zoomDuration = cameraSettingData.ZoomDuration;
			global::UnityEngine.Camera camera = renderCamera;
			float num6;
			if (!(zoomValue / zoomDuration < 0f))
			{
				float num = zoomValue / zoomDuration;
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
			ZoomDurationRatio = num6;
			float bottomLowerLimitPosition = cameraSettingData.BottomLowerLimitPosition;
			float bottomUpperLimitPosition = cameraSettingData.BottomUpperLimitPosition;
			float topLowerLimitPosition = cameraSettingData.TopLowerLimitPosition;
			float topUpperLimitPosition = cameraSettingData.TopUpperLimitPosition;
			global::UnityEngine.Transform transform = camera.transform;
			global::UnityEngine.Vector3 localPosition2 = new global::UnityEngine.Vector3
			{
				x = localPosition.x
			};
			float num7 = bottomUpperLimitPosition - bottomLowerLimitPosition;
			float num13;
			if (!(zoomValue / zoomDuration < 0f))
			{
				float num8 = zoomValue / zoomDuration;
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
			float num14 = 0f;
			float num15 = num13;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			float num18 = bottomLowerLimitPosition + num7 * ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 > num14)) ? num14 : num15))))));
			float num22;
			if (!(moveValue < 0f))
			{
				float num19 = 1f;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(moveValue);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				num22 = ((moveValue == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(moveValue < num19)) ? num19 : moveValue))))));
			}
			else
			{
				num22 = 0f;
			}
			float num23 = topUpperLimitPosition - topLowerLimitPosition;
			float num29;
			if (!(zoomValue / zoomDuration < 0f))
			{
				float num24 = zoomValue / zoomDuration;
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
			float num30 = 0f;
			float num31 = num29;
			uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
			float num34 = topLowerLimitPosition + num23 * ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 & num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 > num30)) ? num30 : num31))))));
			float num35 = bottomUpperLimitPosition - bottomLowerLimitPosition;
			float num41;
			if (!(zoomValue / zoomDuration < 0f))
			{
				float num36 = zoomValue / zoomDuration;
				float num37 = 1f;
				float num38 = num36;
				uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
				uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
				num41 = ((num38 == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(num38 < num37)) ? num37 : num38))))));
			}
			else
			{
				num41 = 0f;
			}
			float num42 = 0f;
			float num43 = num41;
			uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
			uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
			localPosition2.y = num18 + num22 * (num34 - (bottomLowerLimitPosition + num35 * ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 & num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 > num42)) ? num42 : num43))))))));
			localPosition2.z = localPosition.z;
			transform.localPosition = localPosition2;
		}

		public virtual global::System.Collections.IEnumerator Destroy()
		{
			yield return StartCoroutine(UnloadModel());
			if (RenderTexture != null)
			{
				RenderTexture.Release();
				RenderTexture = null;
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
