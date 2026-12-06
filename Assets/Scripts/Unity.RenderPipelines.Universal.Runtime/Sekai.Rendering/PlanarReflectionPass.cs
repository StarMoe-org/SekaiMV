using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class PlanarReflectionPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private struct Plane
		{
			public global::UnityEngine.Vector3 normal;

			public float distance;

			public Plane(global::UnityEngine.Vector3 normal, float distance)
			{
				this.normal = normal;
				this.distance = distance;
			}
		}

		public const string ShaderKeyword = "_USE_PLANAR_REFLECTION";

		private const string ProfilerTag = "PlanarReflectionPass";

		private readonly global::UnityEngine.Rendering.ShaderTagId _shaderTagId;

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler;

		private global::UnityEngine.Rendering.RTHandle _reflectionRT;

		private global::UnityEngine.Rendering.RTHandle _reflectionDepthRT;

		private string _reflectionTexName;

		private string _reflectionDepthTexName;

		private PlanarReflectionInfo _planarReflectionInfo;

		private global::UnityEngine.Material _drawStencilMaterial;

		private static PlanarReflectionPass instance;

		public static PlanarReflectionPass Instance
		{
			get
			{
				PlanarReflectionPass planarReflectionPass = instance;
				if (planarReflectionPass == null)
				{
					instance = new PlanarReflectionPass();
					planarReflectionPass = instance;
				}
				return planarReflectionPass;
			}
		}

		public bool EnablePlanarReflection { get; set; }

		public bool EnableObjectTransparentSorting { get; set; }

		public global::UnityEngine.Transform TargetTransform { get; set; }

		public global::System.Collections.Generic.List<global::UnityEngine.Mesh> Meshes { get; set; }

		public void SetPass(global::UnityEngine.Material drawStencilMaterial, PlanarReflectionInfo info)
		{
			renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.BeforeRenderingOpaques;
			_drawStencilMaterial = drawStencilMaterial;
			bool flag = EnablePlanarReflection;
			_planarReflectionInfo = new PlanarReflectionInfo
			{
				width = ((info.width <= 2) ? 2 : info.width),
				height = ((info.height <= 2) ? 2 : info.height),
				clipPlaneOffset = info.clipPlaneOffset,
				planeOffset = info.planeOffset
			};
			if (flag)
			{
				AllocateTargets();
			}
		}

		/// <summary>
		/// ReSekai: the targets used to be made only in <see cref="SetPass"/>, when the renderer feature is created, and
		/// only if reflection was on at that moment. A stage turns it on later (StageNode, e.g. MV 510), so the pass ran
		/// with no targets: ConfigureTarget threw on every frame and the whole picture came out as garbage.
		/// </summary>
		private void AllocateTargets()
		{
			_reflectionRT?.Release();
			_reflectionDepthRT?.Release();
			PlanarReflectionInfo info = _planarReflectionInfo;
			_reflectionRT = global::UnityEngine.Rendering.RTHandles.Alloc(name: _reflectionTexName, width: (info.width <= 2) ? 2 : info.width, height: (info.height <= 2) ? 2 : info.height, slices: 1, depthBufferBits: global::UnityEngine.Rendering.DepthBits.None, colorFormat: global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm, filterMode: global::UnityEngine.FilterMode.Point, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			_reflectionDepthRT = global::UnityEngine.Rendering.RTHandles.Alloc(_planarReflectionInfo.width, _planarReflectionInfo.height, 1, global::UnityEngine.Rendering.DepthBits.Depth24, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, global::UnityEngine.Rendering.TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, global::UnityEngine.Rendering.MSAASamples.None, bindTextureMS: false, useDynamicScale: false, global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage.None, _reflectionDepthTexName);
			global::UnityEngine.Shader.SetGlobalTexture(_reflectionTexName, _reflectionRT);
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			if (EnablePlanarReflection)
			{
				if (_reflectionRT?.rt == null || _reflectionDepthRT?.rt == null)
				{
					AllocateTargets();
				}
				ConfigureTarget(_reflectionRT, _reflectionDepthRT);
				ConfigureClear(global::UnityEngine.Rendering.ClearFlag.All, default);
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			if (Meshes == null || TargetTransform == null || !EnablePlanarReflection)
			{
				return;
			}
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler sampler = _profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				foreach (global::UnityEngine.Mesh item in Meshes)
				{
					if (!(item == null))
					{
						commandBuffer.DrawMesh(item, TargetTransform.localToWorldMatrix, _drawStencilMaterial);
					}
				}
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				global::UnityEngine.Camera camera = renderingData.cameraData.camera;
				global::UnityEngine.Transform transform = TargetTransform;
				global::UnityEngine.Vector3 position = transform.position;
				float planeOffset = _planarReflectionInfo.planeOffset;
				float x = global::UnityEngine.Vector3.up.x;
				float y = global::UnityEngine.Vector3.up.y;
				float z = global::UnityEngine.Vector3.up.z;
				global::UnityEngine.Vector3 up = transform.up;
				float clipPlaneOffset = _planarReflectionInfo.clipPlaneOffset;
				global::UnityEngine.Matrix4x4 reflectionMat = global::UnityEngine.Matrix4x4.identity * global::UnityEngine.Matrix4x4.Scale(new global::UnityEngine.Vector3
				{
					x = 1f,
					y = -1f,
					z = 1f
				});
				CalculateReflectionMatrix(ref reflectionMat, new Plane
				{
					normal = up,
					distance = -(up.z * (position.z + z * planeOffset) + (up.x * (position.x + x * planeOffset) + up.y * (position.y + y * planeOffset))) - clipPlaneOffset
				});
				global::UnityEngine.Matrix4x4 matrix4x = camera.worldToCameraMatrix * reflectionMat;
				float x2 = global::UnityEngine.Vector3.up.x;
				float y2 = global::UnityEngine.Vector3.up.y;
				float z2 = global::UnityEngine.Vector3.up.z;
				Plane plane = CameraSpacePlane(matrix4x, new global::UnityEngine.Vector3
				{
					x = position.x + x * planeOffset - x2 * 0.1f,
					y = position.y + y * planeOffset - y2 * 0.1f,
					z = position.z + z * planeOffset - z2 * 0.1f
				}, up, 1f);
				global::UnityEngine.Matrix4x4 matrix4x2 = camera.CalculateObliqueMatrix(new global::UnityEngine.Vector4
				{
					x = plane.normal.x,
					y = plane.normal.y,
					z = plane.normal.z,
					w = plane.distance
				});
				camera.cullingMatrix = matrix4x2 * matrix4x;
				bool flag = camera.TryGetCullingParameters(out var cullingParameters);
				camera.ResetCullingMatrix();
				global::UnityEngine.Rendering.ScriptableCullingParameters parameters = cullingParameters;
				global::UnityEngine.Rendering.CullingResults cullingResults = scriptableRenderContext.Cull(ref parameters);
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = CreateDrawingSettings(sortingCriteria: (!EnableObjectTransparentSorting) ? renderingData.cameraData.defaultOpaqueSortFlags : global::UnityEngine.Rendering.SortingCriteria.CommonTransparent, shaderTagId: _shaderTagId, renderingData: ref renderingData);
				global::UnityEngine.Rendering.RenderQueueRange all = global::UnityEngine.Rendering.RenderQueueRange.all;
				global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange = null;
				renderQueueRange = all;
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
				filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange);
				commandBuffer.SetViewProjectionMatrices(matrix4x, matrix4x2);
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				scriptableRenderContext.DrawRenderers(cullingResults, ref drawingSettings, ref filteringSettings);
				global::UnityEngine.Rendering.Universal.CameraData cameraData = renderingData.cameraData;
				commandBuffer.SetViewProjectionMatrices(cameraData.GetViewMatrix(), cameraData.GetProjectionMatrix());
			}
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		public void Dispose()
		{
			_reflectionRT?.Release();
			_reflectionDepthRT?.Release();
			_reflectionRT = null;
			_reflectionDepthRT = null;
		}

		private Plane CameraSpacePlane(global::UnityEngine.Matrix4x4 worldToCameraMatrix, global::UnityEngine.Vector3 pos, global::UnityEngine.Vector3 normal, float sideSign)
		{
			float clipPlaneOffset = _planarReflectionInfo.clipPlaneOffset;
			global::UnityEngine.Matrix4x4 matrix4x = worldToCameraMatrix;
			global::UnityEngine.Vector3 vector = matrix4x.MultiplyPoint(new global::UnityEngine.Vector3
			{
				x = pos.x + normal.x * clipPlaneOffset,
				y = pos.y + normal.y * clipPlaneOffset,
				z = pos.z + normal.z * clipPlaneOffset
			});
			global::UnityEngine.Vector3 vector2 = matrix4x.MultiplyVector(normal);
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
			{
				float num = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
				float num2 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
				num3 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num5 = global::UnityEngine.Vector3.zero.x;
				num4 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			return new Plane
			{
				normal = 
				{
					x = num5 * sideSign,
					y = num4 * sideSign,
					z = num3 * sideSign
				},
				distance = -(vector.z * (num3 * sideSign) + (vector.x * (num5 * sideSign) + vector.y * (num4 * sideSign)))
			};
		}

		private void CalculateReflectionMatrix(ref global::UnityEngine.Matrix4x4 reflectionMat, Plane plane)
		{
			reflectionMat = new global::UnityEngine.Matrix4x4
			{
				m00 = 1f - plane.normal.x * (plane.normal.x + plane.normal.x),
				m10 = plane.normal.x * (plane.normal.y * -2f),
				m20 = plane.normal.x * (plane.normal.z * -2f),
				m01 = plane.normal.y * (plane.normal.x * -2f),
				m11 = 1f - plane.normal.y * (plane.normal.y + plane.normal.y),
				m21 = plane.normal.y * (plane.normal.z * -2f),
				m02 = plane.normal.z * (plane.normal.x * -2f),
				m12 = plane.normal.z * (plane.normal.y * -2f),
				m22 = 1f - plane.normal.z * (plane.normal.z + plane.normal.z),
				m03 = plane.normal.x * (plane.distance * -2f),
				m13 = plane.normal.y * (plane.distance * -2f),
				m23 = plane.normal.z * (plane.distance * -2f),
				m33 = 1f
			};
		}

		public void SetShaderEnableKeyword(bool enablePlanarReflection)
		{
			if (enablePlanarReflection)
			{
				global::UnityEngine.Shader.EnableKeyword("_USE_PLANAR_REFLECTION");
			}
			else
			{
				global::UnityEngine.Shader.DisableKeyword("_USE_PLANAR_REFLECTION");
			}
		}

		public PlanarReflectionPass()
		{
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			_shaderTagId = new global::UnityEngine.Rendering.ShaderTagId("ReflectionCaster");
			_profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("PlanarReflectionPass");
			_reflectionTexName = "_ReflectionTex";
			_reflectionDepthTexName = "_ReflectionDepthTex";
		}
	}
}
