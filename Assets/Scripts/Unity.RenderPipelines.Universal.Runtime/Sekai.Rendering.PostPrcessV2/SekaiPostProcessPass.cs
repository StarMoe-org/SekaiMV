using System;
using Pass.PostProcessV2;
using ReSekai.Decompiler;
using Sekai.Rendering.Components;
using Sekai.Rendering.Components.PostProcessV2;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using sekai_rendering.Runtime.Components;

namespace Sekai.Rendering.PostPrcessV2
{
	public class SekaiPostProcessPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private global::Sekai.Rendering.SekaiBuffer buffer;

		private global::UnityEngine.RenderTextureDescriptor descriptor;

		private global::UnityEngine.Rendering.RTHandle source;

		private global::UnityEngine.Rendering.RTHandle destination;

		private global::UnityEngine.Rendering.RTHandle m_EdgeStencilTexture;

		private global::UnityEngine.Rendering.RTHandle m_EdgeColorTexture;

		private global::UnityEngine.Rendering.RTHandle m_BloomTexHandle;

		private global::UnityEngine.Rendering.RTHandle m_CoCHandle;

		private global::UnityEngine.Rendering.RTHandle[] m_BlurMidHandle;

		private global::UnityEngine.Rendering.RTHandle[] m_BlurLowHandle;

		private global::UnityEngine.Rendering.RenderTargetIdentifier[] m_BlurMidTexIdentifiers;

		private global::UnityEngine.Rendering.RTHandle[] m_BlurTmpHandle;

		private global::UnityEngine.Rendering.RTHandle m_DofTex;

		private global::UnityEngine.Rendering.RTHandle m_BlurHandle;

		private global::UnityEngine.Rendering.RTHandle[] m_BoxBlurHandle;

		private global::UnityEngine.Rendering.RTHandle m_SatTexHandle;

		private global::UnityEngine.Rendering.RTHandle m_DirBlurHandle;

		private global::UnityEngine.Rendering.RTHandle m_SmaaHandle;

		private global::UnityEngine.Experimental.Rendering.GraphicsFormat m_SMAAEdgeFormat;

		private global::UnityEngine.Experimental.Rendering.GraphicsFormat m_SMAAFormat;

		private MaterialLibrary materials;

		private global::Pass.PostProcessV2.TextureResources textures;

		private global::Sekai.Rendering.Components.LightOverlay lightOverlay;

		private global::Sekai.Rendering.Components.IncidentLight incidentLight;

		private global::Sekai.Rendering.Components.Saturation saturation;

		private global::Sekai.Rendering.Components.Solarisation solarisation;

		private global::Sekai.Rendering.Components.FadeOutBeforeProp fadeOutBeforeProp;

		private global::Sekai.Rendering.Components.SaturationBlur saturationBlur;

		private global::Sekai.Rendering.Components.LegacyLut lut;

		private global::Sekai.Rendering.Components.LegacyBloom bloom;

		private global::Sekai.Rendering.Components.Antialiasing antialiasing;

		private Sekai.Rendering.Components.PostProcessV2.Vignette vignette;

		private global::Sekai.Rendering.Components.SekaiDof sekaiDof;

		private global::Sekai.Rendering.Components.DirectionalBlur directionalBlur;

		private global::Sekai.Rendering.Components.ScreenDistortion screenDistortion;

		private sekai_rendering.Runtime.Components.ChromaticAberration chromaticAberration;

		private global::Sekai.Rendering.BloomExtension bloomExtension;

		private int postWidth;

		private int postHeight;

		private bool isCreate;

		private bool useBlurTex;

		public SekaiPostProcessPass()
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("SekaiPostProcessPass");
		}

		internal void Setup(global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::Sekai.Rendering.SekaiBuffer buffer, global::UnityEngine.RenderTextureDescriptor baseDescriptor, in global::UnityEngine.Rendering.RTHandle source, in global::UnityEngine.Rendering.RTHandle destination)
		{
			this.buffer = buffer;
			renderPassEvent = evt;
			descriptor = baseDescriptor;
			this.source = source;
			this.destination = destination;
			int width = ((global::UnityEngine.RenderTextureDescriptor)descriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)descriptor).height;
			double num3;
			if (!((float)width / (float)height * 256f >= 0f))
			{
				if ((((double)((float)width / (float)height * 256f) != global::System.Math.Truncate((float)width / (float)height * 256f)) ? ((double)((float)width / (float)height * 256f) - global::System.Math.Truncate((float)width / (float)height * 256f)) : (((double)((float)width / (float)height * 256f) == 0.0) ? ((double)((float)width / (float)height * 256f)) : ((!((double)((float)width / (float)height * 256f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate((float)width / (float)height * 256f);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)width / (float)height * 256f) + num) : global::System.Math.Truncate((float)width / (float)height * 256f));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)((float)width / (float)height * 256f) + -0.5);
				}
			}
			else if ((((double)((float)width / (float)height * 256f) != global::System.Math.Truncate((float)width / (float)height * 256f)) ? ((double)((float)width / (float)height * 256f) - global::System.Math.Truncate((float)width / (float)height * 256f)) : (((double)((float)width / (float)height * 256f) == 0.0) ? ((double)((float)width / (float)height * 256f)) : ((!((double)((float)width / (float)height * 256f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate((float)width / (float)height * 256f);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)width / (float)height * 256f) + num) : global::System.Math.Truncate((float)width / (float)height * 256f));
			}
			else
			{
				num3 = global::System.Math.Floor((double)((float)width / (float)height * 256f) + 0.5);
			}
			bool flag = isCreate;
			int num5;
			if (num3 == double.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				double num6 = num3;
				num5 = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0);
			}
			postWidth = num5;
			postHeight = 256;
			if (!flag)
			{
				isCreate = true;
				materials = new MaterialLibrary();
				AllocBloomHandle(postWidth, postHeight, requireReAllocate: false);
				bloomExtension = new global::Sekai.Rendering.BloomExtension(buffer.SekaiBufferBrightnessHandle, material: materials.bloom, postBlurHeight: postHeight, postBlurWidth: postWidth, destHandle: m_BloomTexHandle);
				textures = new global::Pass.PostProcessV2.TextureResources();
				AllocBlurTexHandle(postWidth, postHeight, requireReAllocate: false);
				AllocSekaiDofHandle(postWidth, postHeight, requireReAllocate: false);
				AllocSatTexHandle(requireReAlloc: false);
				AllocSMAAHandle(requireReAllocate: false);
				AllocDirBlurHandle(requireReAlloc: false);
			}
			m_SMAAFormat = ((global::UnityEngine.QualitySettings.activeColorSpace != global::UnityEngine.ColorSpace.Linear) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB);
			m_SMAAEdgeFormat = ((!global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8_UNorm, global::UnityEngine.Experimental.Rendering.FormatUsage.Render)) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : (global::UnityEngine.SystemInfo.graphicsDeviceVendor.ToLowerInvariant().Contains("arm") ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm));
		}

		public void Dispose()
		{
			source?.Release();
			destination?.Release();
			m_EdgeStencilTexture?.Release();
			m_EdgeColorTexture?.Release();
			DisposeBlurHandle();
			DisposeBloomHandle();
			DisposeSekaiDofHandle();
			DisposeSatTexHandle();
			DisposeDirBlurHandle();
			DisposeSMAAHandle();
			materials?.Cleanup();
			materials = null;
			textures?.Cleanup();
			textures = null;
			bloomExtension?.Dispose();
			bloomExtension = null;
			isCreate = false;
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			overrideCameraTarget = true;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			ConfigureTarget(destination);
			ConfigureClear(global::UnityEngine.Rendering.ClearFlag.Depth, default);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.VolumeStack stack = global::UnityEngine.Rendering.VolumeManager.instance.stack;
			lightOverlay = stack.GetComponent<global::Sekai.Rendering.Components.LightOverlay>();
			incidentLight = stack.GetComponent<global::Sekai.Rendering.Components.IncidentLight>();
			saturation = stack.GetComponent<global::Sekai.Rendering.Components.Saturation>();
			solarisation = stack.GetComponent<global::Sekai.Rendering.Components.Solarisation>();
			fadeOutBeforeProp = stack.GetComponent<global::Sekai.Rendering.Components.FadeOutBeforeProp>();
			saturationBlur = stack.GetComponent<global::Sekai.Rendering.Components.SaturationBlur>();
			lut = stack.GetComponent<global::Sekai.Rendering.Components.LegacyLut>();
			bloom = stack.GetComponent<global::Sekai.Rendering.Components.LegacyBloom>();
			sekaiDof = stack.GetComponent<global::Sekai.Rendering.Components.SekaiDof>();
			antialiasing = stack.GetComponent<global::Sekai.Rendering.Components.Antialiasing>();
			directionalBlur = stack.GetComponent<global::Sekai.Rendering.Components.DirectionalBlur>();
			screenDistortion = stack.GetComponent<global::Sekai.Rendering.Components.ScreenDistortion>();
			vignette = stack.GetComponent<Sekai.Rendering.Components.PostProcessV2.Vignette>();
			chromaticAberration = stack.GetComponent<sekai_rendering.Runtime.Components.ChromaticAberration>();
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler sampler = profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				Render(commandBuffer, ref renderingData);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private global::UnityEngine.RenderTextureDescriptor GetCompatibleDescriptor()
		{
			int width = ((global::UnityEngine.RenderTextureDescriptor)descriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)descriptor).height;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = descriptor.graphicsFormat;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			renderTextureDescriptor.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.width = width;
			renderTextureDescriptor2.height = height;
			renderTextureDescriptor2.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor2;
			result.graphicsFormat = graphicsFormat;
			return result;
		}

		private global::UnityEngine.RenderTextureDescriptor GetCompatibleDescriptor(int width, int height, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, global::UnityEngine.Rendering.DepthBits depthBufferBits = global::UnityEngine.Rendering.DepthBits.None)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			renderTextureDescriptor.depthBufferBits = (int)depthBufferBits;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.width = width;
			renderTextureDescriptor2.height = height;
			renderTextureDescriptor2.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor2;
			result.graphicsFormat = format;
			return result;
		}

		internal static global::UnityEngine.RenderTextureDescriptor GetCompatibleDescriptor(global::UnityEngine.RenderTextureDescriptor desc, int width, int height, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, global::UnityEngine.Rendering.DepthBits depthBufferBits = global::UnityEngine.Rendering.DepthBits.None)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = desc;
			renderTextureDescriptor.depthBufferBits = (int)depthBufferBits;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.width = width;
			renderTextureDescriptor2.height = height;
			renderTextureDescriptor2.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor2;
			result.graphicsFormat = format;
			return result;
		}

		private void Render(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			materials.uber.shaderKeywords = null;
			bool flag = this.saturationBlur.IsActive() || sekaiDof.IsActive();
			global::Sekai.Rendering.Components.SaturationBlur saturationBlur = this.saturationBlur;
			useBlurTex = flag;
			int num = (saturationBlur.IsActive() ? (((!sekaiDof.IsActive()) ? 1 : 0) & 1) : 0);
			if (useBlurTex)
			{
				AllocBlurTexHandle(postWidth, postHeight, requireReAllocate: true);
			}
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(ProfileId.Blur);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler);
			if (num != 0)
			{
				try
				{
					UpdateBlur(cmd);
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			else
			{
				profilingScope.Dispose();
			}
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(ProfileId.Dof)))
			{
				if (sekaiDof.IsActive())
				{
					AllocSekaiDofHandle(postWidth, postHeight, requireReAllocate: true);
					UpdateSekaiDof(cmd, buffer.SekaiBufferColorHandle, buffer.SekaiBufferColorHandle, materials.sekaiDof);
				}
			}
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(ProfileId.Bloom)))
			{
				if (bloom.IsActive())
				{
					AllocBloomHandle(postWidth, postHeight, requireReAllocate: true);
					UpdateBloom(cmd, renderingData.cameraData.camera, materials.uber);
				}
			}
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(ProfileId.SaturationBlur)))
			{
				if (this.saturationBlur.IsActive())
				{
					AllocSatTexHandle(requireReAlloc: true);
					UpdateSaturationBlur(cmd, materials.uber);
				}
			}
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(ProfileId.ScreenDistortion)))
			{
				UpdateScreenDistortion(cmd);
			}
			global::UnityEngine.Rendering.RTHandle smaaHandle;
			if (IsUseSMAA())
			{
				AllocSMAAHandle(requireReAllocate: true);
				smaaHandle = m_SmaaHandle;
			}
			else
			{
				smaaHandle = destination;
			}
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(ProfileId.Uber)))
			{
				if (lightOverlay.IsActive())
				{
					UpdateLightOverlay(cmd, materials.uber);
				}
				if (incidentLight.IsActive())
				{
					UpdateIncidentLight(cmd, materials.uber);
				}
				if (saturation.IsActive())
				{
					UpdateSaturation(cmd, materials.uber);
				}
				if (solarisation.IsActive())
				{
					UpdateSolarisation(cmd);
				}
				else
				{
					ResetSolarisation(cmd);
				}
				if (chromaticAberration.IsActive())
				{
					UpdateChromaticAberration(cmd, materials.uber);
				}
				if (fadeOutBeforeProp.IsActive())
				{
					UpdateFadeOutBeforeProp(cmd);
				}
				else
				{
					ResetFadeOutBeforeProp(cmd);
				}
				if (lut.IsActive())
				{
					UpdateLut(cmd, materials.uber);
				}
				BlitUberPost(cmd, buffer.SekaiBufferColorHandle, smaaHandle);
			}
			if (!IsUseSMAA())
			{
				return;
			}
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(ProfileId.SMAA));
			global::UnityEngine.Rendering.RTHandle rTHandle = destination;
			try
			{
				DoSubpixelMorphologicalAntialiasing(ref renderingData.cameraData, cmd, smaaHandle, rTHandle);
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		private void UpdateScreenDistortion(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			float x;
			float y;
			float z;
			float w;
			float x2;
			float y2;
			float z2;
			float w2;
			if (screenDistortion != null)
			{
				if (!screenDistortion.IsActive())
				{
					x = 0f;
					y = 0f;
					z = 0f;
					w = 0f;
					x2 = 0f;
					y2 = 0f;
					z2 = 0f;
					w2 = 0f;
				}
				else
				{
					x = screenDistortion.IntensityAmount.value;
					y = screenDistortion.ScaleAmount.value;
					z = screenDistortion.OffsetAmount.value;
					w = global::System.Convert.ToSingle(screenDistortion.UseNoise.value);
					float value = screenDistortion.Time.value;
					global::UnityEngine.Vector2 value2 = screenDistortion.NoiseScale.value;
					global::UnityEngine.Vector2 value3 = screenDistortion.NoiseScale.value;
					global::UnityEngine.Vector2 value4 = screenDistortion.NoiseScrollSpeed.value;
					global::UnityEngine.Vector2 value5 = screenDistortion.NoiseScrollSpeed.value;
					float x3 = value2.x;
					float y3 = value3.y;
					float num = value * value4.x;
					w2 = value * value5.y;
					z2 = num;
					y2 = y3;
					x2 = x3;
				}
			}
			else
			{
				x = 0f;
				y = 0f;
				z = 0f;
				w = 0f;
				x2 = 0f;
				y2 = 0f;
				z2 = 0f;
				w2 = 0f;
			}
			cmd.SetGlobalVector(Property.ScreenDistortionParam, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			});
			cmd.SetGlobalVector(Property.ScreenDistortionNoiseTextureParam, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y2,
				z = z2,
				w = w2
			});
		}

		private bool IsUseSMAA()
		{
			if (antialiasing.IsActive())
			{
				return antialiasing.mode.value == global::UnityEngine.Rendering.Universal.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
			}
			return false;
		}

		private void BlitUberPost(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination)
		{
			UpdateVignette(cmd);
			bool flag = directionalBlur.IsActive();
			global::UnityEngine.Material uber = materials.uber;
			global::UnityEngine.Rendering.RTHandle rTHandle;
			global::UnityEngine.Material uber2;
			int pass;
			if (flag)
			{
				UpdateDirectionalBlur(cmd, uber);
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, buffer.SekaiBufferColorHandle, m_DirBlurHandle, materials.uber, 3);
				MaterialLibrary materialLibrary = materials;
				rTHandle = m_DirBlurHandle;
				uber2 = materialLibrary.uber;
				pass = 4;
			}
			else
			{
				DisableDirectionalBlurKeyword(uber);
				uber2 = materials.uber;
				rTHandle = source;
				pass = 1;
			}
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, rTHandle, destination, uber2, pass);
		}

		private void UpdateVignette(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			global::UnityEngine.Color value = vignette.color.value;
			float value2 = vignette.roundness.value;
			global::UnityEngine.Vector2 value3 = vignette.center.value;
			global::UnityEngine.Vector2 value4 = vignette.center.value;
			float value5 = vignette.intensity.value;
			float value6 = vignette.smoothness.value;
			cmd.SetGlobalVector(Property.Vignette.Vignette_Params1, new global::UnityEngine.Vector4
			{
				x = value.r,
				y = value.g,
				z = value.b,
				w = value2
			});
			cmd.SetGlobalVector(Property.Vignette.Vignette_Params2, new global::UnityEngine.Vector4
			{
				x = value3.x,
				y = value4.y,
				z = value5,
				w = value6
			});
		}

		private void UpdateLightOverlay(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material material)
		{
			cmd.SetGlobalColor(Property.BrightColor, lightOverlay.brightColor.value);
			cmd.SetGlobalColor(Property.DarkColor, lightOverlay.darkColor.value);
			global::UnityEngine.Rendering.Vector2Parameter darkPosition = lightOverlay.darkPosition;
			int darkPosition2 = Property.DarkPosition;
			global::UnityEngine.Vector2 value = darkPosition.value;
			cmd.SetGlobalVector(darkPosition2, new global::UnityEngine.Vector4
			{
				x = value.x,
				y = value.y
			});
			global::UnityEngine.Vector2 value2 = lightOverlay.brightPosition.value;
			global::UnityEngine.Vector2 value3 = lightOverlay.darkPosition.value;
			float w = (((float)global::System.Math.Sqrt((value2.x - value3.x) * (value2.x - value3.x) + (value2.y - value3.y) * (value2.y - value3.y)) != 0f) ? (1f / (float)global::System.Math.Sqrt((value2.x - value3.x) * (value2.x - value3.x) + (value2.y - value3.y) * (value2.y - value3.y)) / (float)global::System.Math.Sqrt((value2.x - value3.x) * (value2.x - value3.x) + (value2.y - value3.y) * (value2.y - value3.y))) : 0f);
			cmd.SetGlobalVector(Property.LightVector, new global::UnityEngine.Vector4
			{
				x = value2.x - value3.x,
				y = value2.y - value3.y,
				z = (float)global::System.Math.Sqrt((value2.x - value3.x) * (value2.x - value3.x) + (value2.y - value3.y) * (value2.y - value3.y)),
				w = w
			});
			material.EnableKeyword("_LIGHT_OVERLAY");
		}

		private void UpdateIncidentLight(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material material)
		{
			cmd.SetGlobalColor(Property.IncidentLightColor, incidentLight.incidentLightColor.value);
			cmd.SetGlobalVector(Property.IncidentLightVector, GetIncidentLightVector());
			material.EnableKeyword("_INCIDENT_LIGHT");
		}

		private global::UnityEngine.Vector4 GetIncidentLightVector()
		{
			float value = incidentLight.incidentLightLength.value;
			global::UnityEngine.Vector2 value2 = incidentLight.incidentLightPosition.value;
			float z = ((value > 0f) ? (1f / value / value) : 0f);
			int value3 = incidentLight.incidentLightAddBlend.value;
			return new global::UnityEngine.Vector4
			{
				x = value2.x,
				y = value2.y,
				z = z,
				w = value3
			};
		}

		private void UpdateSaturation(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material material)
		{
			cmd.SetGlobalFloat(Property.Saturation, saturation.saturation.value);
			material.EnableKeyword("_SATURATION");
		}

		private void UpdateSolarisation(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			cmd.SetGlobalFloat(Property.Solarisation, solarisation.solarisation.value);
		}

		private void ResetSolarisation(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			cmd.SetGlobalFloat(Property.Solarisation, 0f);
		}

		private void UpdateChromaticAberration(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material material)
		{
			int value = chromaticAberration.ChromaticAberrationMode.value;
			global::UnityEngine.Vector2 value2 = chromaticAberration.OffsetR.value;
			global::UnityEngine.Vector2 value3 = chromaticAberration.OffsetG.value;
			global::UnityEngine.Vector2 value4 = chromaticAberration.OffsetB.value;
			float value5 = chromaticAberration.ScaleR.value;
			float value6 = chromaticAberration.ScaleG.value;
			float value7 = chromaticAberration.ScaleB.value;
			cmd.SetGlobalInt(Property.ChromaticAberrationParamType, value);
			cmd.SetGlobalVector(Property.ChromaticAberrationOffsetR, new global::UnityEngine.Vector4
			{
				x = value2.x,
				y = value2.y
			});
			cmd.SetGlobalVector(Property.ChromaticAberrationOffsetG, new global::UnityEngine.Vector4
			{
				x = value3.x,
				y = value3.y
			});
			cmd.SetGlobalVector(Property.ChromaticAberrationOffsetB, new global::UnityEngine.Vector4
			{
				x = value4.x,
				y = value4.y
			});
			cmd.SetGlobalVector(Property.ChromaticAberrationScale, new global::UnityEngine.Vector4
			{
				x = value5,
				y = value6,
				z = value7
			});
			material.EnableKeyword("_CHROMATIC_ABERRATION");
		}

		private void UpdateFadeOutBeforeProp(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			global::UnityEngine.Rendering.ClampedFloatParameter clampedFloatParameter = fadeOutBeforeProp.fadeOutBeforeProp;
			int nameID = Property.FadeOutBeforeProp;
			float value = clampedFloatParameter.value;
			cmd.SetGlobalFloat(nameID, value + value + -1f);
			global::UnityEngine.Rendering.ClampedFloatParameter fadeOutBeforePropLerp = fadeOutBeforeProp.fadeOutBeforePropLerp;
			int fadeOutBeforePropLerp2 = Property.FadeOutBeforePropLerp;
			float value2 = fadeOutBeforePropLerp.value;
			cmd.SetGlobalFloat(fadeOutBeforePropLerp2, value2 + value2 + -1f);
		}

		private void ResetFadeOutBeforeProp(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			cmd.SetGlobalFloat(Property.FadeOutBeforeProp, 0f);
			cmd.SetGlobalFloat(Property.FadeOutBeforePropLerp, 0f);
		}

		private void AllocBlurTexHandle(int postWidth, int postHeight, bool requireReAllocate)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			renderTextureDescriptor.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.width = postWidth;
			renderTextureDescriptor2.height = postHeight;
			renderTextureDescriptor2.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
			if (requireReAllocate)
			{
				bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: m_BlurHandle.name, descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor3, handle: ref m_BlurHandle, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				for (long num = 0L; num < Property.BoxBlurTexNames.Length; num++)
				{
					bool flag2 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: Property.BoxBlurTexNames[(nint)num], descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor3, handle: ref m_BlurHandle, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				}
				return;
			}
			m_BlurHandle = global::UnityEngine.Rendering.RTHandles.Alloc(name: Property.BlurTexName, descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor3, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			m_BoxBlurHandle = new global::UnityEngine.Rendering.RTHandle[Property.BoxBlurTexNames.Length];
			long num2 = 0L;
			while (true)
			{
				if (num2 >= Property.BoxBlurTexNames.Length)
				{
					return;
				}
				global::UnityEngine.Rendering.RTHandle[] boxBlurHandle = m_BoxBlurHandle;
				global::UnityEngine.Rendering.RTHandle rTHandle = global::UnityEngine.Rendering.RTHandles.Alloc(name: Property.BoxBlurTexNames[(nint)num2], descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor3, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				if (boxBlurHandle == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle != null)
				{
					object obj = rTHandle;
					if (((!boxBlurHandle.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				boxBlurHandle[(nint)num2] = rTHandle;
				num2++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private void AllocSatTexHandle(bool requireReAlloc)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = m_BlurHandle.rt.descriptor;
			if (requireReAlloc)
			{
				bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: m_BlurHandle.name, handle: ref m_BlurHandle, descriptor: in renderTextureDescriptor, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			}
			else
			{
				m_SatTexHandle = global::UnityEngine.Rendering.RTHandles.Alloc(in renderTextureDescriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, Property.SatTexName);
			}
		}

		private void UpdateSaturationBlur(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material material)
		{
			cmd.SetGlobalFloat(Property.Sat, saturationBlur.SaturationValue);
			cmd.SetGlobalFloat(Property.SatAlpha, saturationBlur.alpha.value);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, m_BlurHandle, m_SatTexHandle, materials.uber, 2);
			cmd.SetGlobalTexture(value: m_SatTexHandle.nameID, nameID: Property.SatTex);
			if (saturationBlur.saturationBlurType == global::Sekai.Rendering.Components.SaturationBlurVolumeType.V2)
			{
				material.DisableKeyword("_SATURATION_BLUR_V1");
				material.EnableKeyword("_SATURATION_BLUR_V2");
			}
			else
			{
				material.EnableKeyword("_SATURATION_BLUR_V1");
				material.DisableKeyword("_SATURATION_BLUR_V2");
			}
		}

		private void DisposeSatTexHandle()
		{
			m_SatTexHandle?.Release();
			m_SatTexHandle = null;
		}

		private void UpdateLut(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material material)
		{
			float value = lut.frontBlend.value;
			float value2 = lut.backBlend.value;
			if (!lut.frontTex.value)
			{
				value = 0f;
			}
			else
			{
				cmd.SetGlobalTexture(Property.FrontLut, lut.frontTex.value);
				cmd.SetGlobalFloat(Property.HalfCol, 0.5f / (float)lut.frontTex.value.width);
				cmd.SetGlobalFloat(Property.Threshold, (float)(lut.frontTex.value.width + -1) / (float)lut.frontTex.value.width);
				global::UnityEngine.Rendering.Vector2Parameter frontNonPoint = lut.frontNonPoint;
				int frontNonLutPosition = Property.FrontNonLutPosition;
				global::UnityEngine.Vector2 value3 = frontNonPoint.value;
				cmd.SetGlobalVector(frontNonLutPosition, new global::UnityEngine.Vector4
				{
					x = value3.x,
					y = value3.y
				});
				global::UnityEngine.Vector2 value4 = lut.frontPoint.value;
				global::UnityEngine.Vector2 value5 = lut.frontNonPoint.value;
				float w = (((float)global::System.Math.Sqrt((value4.x - value5.x) * (value4.x - value5.x) + (value4.y - value5.y) * (value4.y - value5.y)) != 0f) ? (1f / (float)global::System.Math.Sqrt((value4.x - value5.x) * (value4.x - value5.x) + (value4.y - value5.y) * (value4.y - value5.y)) / (float)global::System.Math.Sqrt((value4.x - value5.x) * (value4.x - value5.x) + (value4.y - value5.y) * (value4.y - value5.y))) : 0f);
				cmd.SetGlobalVector(Property.FrontLutVector, new global::UnityEngine.Vector4
				{
					x = value4.x - value5.x,
					y = value4.y - value5.y,
					z = (float)global::System.Math.Sqrt((value4.x - value5.x) * (value4.x - value5.x) + (value4.y - value5.y) * (value4.y - value5.y)),
					w = w
				});
			}
			if (!lut.backTex.value)
			{
				value2 = 0f;
			}
			else
			{
				cmd.SetGlobalTexture(Property.BackLut, lut.backTex.value);
				cmd.SetGlobalFloat(Property.HalfCol, 0.5f / (float)lut.backTex.value.width);
				cmd.SetGlobalFloat(Property.Threshold, (float)(lut.backTex.value.width + -1) / (float)lut.backTex.value.width);
				global::UnityEngine.Rendering.Vector2Parameter backNonPoint = lut.backNonPoint;
				int backNonLutPosition = Property.BackNonLutPosition;
				global::UnityEngine.Vector2 value6 = backNonPoint.value;
				cmd.SetGlobalVector(backNonLutPosition, new global::UnityEngine.Vector4
				{
					x = value6.x,
					y = value6.y
				});
				global::UnityEngine.Vector2 value7 = lut.backPoint.value;
				global::UnityEngine.Vector2 value8 = lut.backNonPoint.value;
				float w2 = (((float)global::System.Math.Sqrt((value7.x - value8.x) * (value7.x - value8.x) + (value7.y - value8.y) * (value7.y - value8.y)) != 0f) ? (1f / (float)global::System.Math.Sqrt((value7.x - value8.x) * (value7.x - value8.x) + (value7.y - value8.y) * (value7.y - value8.y)) / (float)global::System.Math.Sqrt((value7.x - value8.x) * (value7.x - value8.x) + (value7.y - value8.y) * (value7.y - value8.y))) : 0f);
				cmd.SetGlobalVector(Property.BackLutVector, new global::UnityEngine.Vector4
				{
					x = value7.x - value8.x,
					y = value7.y - value8.y,
					z = (float)global::System.Math.Sqrt((value7.x - value8.x) * (value7.x - value8.x) + (value7.y - value8.y) * (value7.y - value8.y)),
					w = w2
				});
			}
			cmd.SetGlobalFloat(Property.FrontLutBlend, value);
			cmd.SetGlobalFloat(Property.BackLutBlend, value2);
			material.EnableKeyword("_COLOR_LUT");
		}

		private void AllocBloomHandle(int postWidth, int postHeight, bool requireReAllocate)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			renderTextureDescriptor.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.width = postWidth;
			renderTextureDescriptor2.height = postHeight;
			renderTextureDescriptor2.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
			if (requireReAllocate)
			{
				bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: m_BlurHandle.name, handle: ref m_BloomTexHandle, descriptor: in renderTextureDescriptor3, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			}
			else
			{
				m_BloomTexHandle = global::UnityEngine.Rendering.RTHandles.Alloc(in renderTextureDescriptor3, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, Property.BloomTexName);
			}
		}

		private void UpdateBloom(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Camera camera, global::UnityEngine.Material material)
		{
			global::Sekai.Rendering.SekaiBuffer sekaiBuffer = buffer;
			this.bloomExtension.SetupBloom(sekaiBuffer.SekaiBufferBrightnessHandle, m_BloomTexHandle);
			global::UnityEngine.Rendering.ClampedFloatParameter intensity = bloom.intensity;
			this.bloomExtension.intensity = intensity.value;
			global::UnityEngine.Rendering.ClampedFloatParameter scatter = bloom.scatter;
			this.bloomExtension.scatter = scatter.value;
			MaterialLibrary materialLibrary = materials;
			this.bloomExtension.Execute(cmd, camera, materialLibrary.bloom, postWidth, postHeight);
			cmd.SetGlobalInt(Property.BloomBlendMode, bloom.useNewBlend.value ? 1 : 0);
			global::Sekai.Rendering.BloomExtension bloomExtension = this.bloomExtension;
			if (bloomExtension == null)
			{
				throw new global::System.NullReferenceException();
			}
			cmd.SetGlobalTexture(value: m_BloomTexHandle.nameID, nameID: bloomExtension.DestPropertyId);
			material.EnableKeyword("_BLOOM");
		}

		private void DisposeBloomHandle()
		{
			m_BloomTexHandle?.Release();
			m_BloomTexHandle = null;
		}

		private void AllocDirBlurHandle(bool requireReAlloc)
		{
			global::UnityEngine.RenderTextureDescriptor compatibleDescriptor = GetCompatibleDescriptor();
			if (requireReAlloc)
			{
				bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: m_DirBlurHandle.name, handle: ref m_DirBlurHandle, descriptor: in compatibleDescriptor, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			}
			else
			{
				m_DirBlurHandle = global::UnityEngine.Rendering.RTHandles.Alloc(in compatibleDescriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, Property.DirBlurName);
			}
		}

		private void UpdateDirectionalBlur(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material material)
		{
			string keyword;
			string keyword2;
			switch (directionalBlur.blurType.value)
			{
			default:
				return;
			case 0:
			{
				cmd.SetGlobalFloat(Property.DirBlurStrength, directionalBlur.blurStrength.value);
				float sine = default;
				float cosine = default;
				global::ReSekai.Decompiler.NativeImports.sincosf((90f - directionalBlur.blurDirection.value) * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
				cmd.SetGlobalVector(Property.DirBlurDirection, new global::UnityEngine.Vector4
				{
					x = cosine,
					y = sine
				});
				keyword = "_RADIAL_BLUR";
				keyword2 = "_DIRECTIONAL_BLUR";
				break;
			}
			case 1:
			{
				cmd.SetGlobalFloat(Property.DirBlurStrength, directionalBlur.blurStrength.value);
				global::UnityEngine.Rendering.Vector2Parameter blurCenterPosition = directionalBlur.blurCenterPosition;
				int dirBlurCenterPosition = Property.DirBlurCenterPosition;
				global::UnityEngine.Vector2 value = blurCenterPosition.value;
				cmd.SetGlobalVector(dirBlurCenterPosition, new global::UnityEngine.Vector4
				{
					x = value.x,
					y = value.y
				});
				keyword = "_DIRECTIONAL_BLUR";
				keyword2 = "_RADIAL_BLUR";
				break;
			}
			}
			material.EnableKeyword(keyword2);
			material.DisableKeyword(keyword);
		}

		private void DisableDirectionalBlurKeyword(global::UnityEngine.Material material)
		{
			material.DisableKeyword("_DIRECTIONAL_BLUR");
			material.DisableKeyword("_RADIAL_BLUR");
		}

		private void DisposeDirBlurHandle()
		{
			m_DirBlurHandle?.Release();
			m_DirBlurHandle = null;
		}

		private void AllocSMAAHandle(bool requireReAllocate)
		{
			global::UnityEngine.RenderTextureDescriptor compatibleDescriptor = GetCompatibleDescriptor();
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = compatibleDescriptor;
			renderTextureDescriptor.depthBufferBits = 0;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat sMAAFormat = m_SMAAFormat;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.stencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.graphicsFormat = sMAAFormat;
			if (requireReAllocate)
			{
				bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: m_SmaaHandle.name, handle: ref m_SmaaHandle, descriptor: in renderTextureDescriptor3, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			}
			else
			{
				m_SmaaHandle = global::UnityEngine.Rendering.RTHandles.Alloc(in compatibleDescriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, Property.SmaaTemp);
			}
		}

		private void DoSubpixelMorphologicalAntialiasing(ref global::UnityEngine.Rendering.Universal.CameraData cameraData, global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination)
		{
			MaterialLibrary materialLibrary = materials;
			if (materialLibrary == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RenderTargetIdentifier nameID = buffer.DepthAttachment.nameID;
			int width = ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).height;
			global::UnityEngine.Material subpixelMorphologicalAntialiasing = materialLibrary.subpixelMorphologicalAntialiasing;
			float x = global::UnityEngine.Vector2.zero.x;
			float y = global::UnityEngine.Vector2.zero.y;
			global::UnityEngine.Rendering.RTHandle edgeStencilTexture;
			if (!(nameID == global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget) && ((global::UnityEngine.RenderTextureDescriptor)descriptor).msaaSamples < 2)
			{
				edgeStencilTexture = buffer.DepthAttachment;
			}
			else
			{
				int width2 = ((global::UnityEngine.RenderTextureDescriptor)descriptor).width;
				int height2 = ((global::UnityEngine.RenderTextureDescriptor)descriptor).height;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
				renderTextureDescriptor.depthBufferBits = 24;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
				renderTextureDescriptor2.width = width2;
				renderTextureDescriptor2.height = height2;
				renderTextureDescriptor2.msaaSamples = 1;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
				renderTextureDescriptor3.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
				bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: Property.EdgeStencilTexture, handle: ref m_EdgeStencilTexture, descriptor: in renderTextureDescriptor3, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				edgeStencilTexture = m_EdgeStencilTexture;
			}
			int width3 = ((global::UnityEngine.RenderTextureDescriptor)descriptor).width;
			int height3 = ((global::UnityEngine.RenderTextureDescriptor)descriptor).height;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = descriptor;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat sMAAEdgeFormat = m_SMAAEdgeFormat;
			renderTextureDescriptor4.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor5 = renderTextureDescriptor4;
			renderTextureDescriptor5.width = width3;
			renderTextureDescriptor5.height = height3;
			renderTextureDescriptor5.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor6 = renderTextureDescriptor5;
			renderTextureDescriptor6.graphicsFormat = sMAAEdgeFormat;
			bool flag2 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: Property.EdgeColorTexture, handle: ref m_EdgeColorTexture, descriptor: in renderTextureDescriptor6, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			global::UnityEngine.Rendering.RTHandle edgeColorTexture = m_EdgeColorTexture;
			int num;
			int num2;
			if (edgeColorTexture.useScaling)
			{
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = edgeColorTexture.rtHandleProperties;
				int x2 = ((global::UnityEngine.Vector2Int)rtHandleProperties.currentRenderTargetSize).x;
				num = ((global::UnityEngine.Vector2Int)rtHandleProperties.currentRenderTargetSize).y;
				num2 = x2;
			}
			else
			{
				num2 = edgeColorTexture.rt.width;
				num = m_EdgeColorTexture.rt.height;
			}
			cmd.SetGlobalVector(Property.Metrics, new global::UnityEngine.Vector4
			{
				x = 1f / (float)num2,
				y = 1f / (float)num,
				z = num2,
				w = num
			});
			cmd.SetGlobalTexture(Property.AreaTexture, textures.smaaAreaTex);
			cmd.SetGlobalTexture(Property.SearchTexture, textures.smaaSearchTex);
			cmd.SetGlobalFloat(Property.StencilRef, 64f);
			cmd.SetGlobalFloat(Property.StencilMask, 64f);
			subpixelMorphologicalAntialiasing.shaderKeywords = null;
			if ((uint)cameraData.antialiasingQuality <= 2u)
			{
				subpixelMorphologicalAntialiasing.EnableKeyword((cameraData.antialiasingQuality == global::UnityEngine.Rendering.Universal.AntialiasingQuality.Low) ? "_SMAA_PRESET_LOW" : ((cameraData.antialiasingQuality != global::UnityEngine.Rendering.Universal.AntialiasingQuality.Medium) ? "_SMAA_PRESET_HIGH" : "_SMAA_PRESET_MEDIUM"));
			}
			global::UnityEngine.Rendering.Universal.RenderingUtils.Blit(destinationColor: m_EdgeColorTexture, cmd: cmd, source: source, viewport: new global::UnityEngine.Rect(x, y, width, height), colorLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, colorStoreAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, destinationDepthStencil: edgeStencilTexture, depthStencilLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, depthStencilStoreAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, clearFlag: global::UnityEngine.Rendering.ClearFlag.ColorStencil, clearColor: default, material: subpixelMorphologicalAntialiasing);
			global::Sekai.Rendering.SekaiBuffer sekaiBuffer = buffer;
			global::UnityEngine.Rendering.Universal.RenderingUtils.Blit(source: m_EdgeColorTexture, destination: sekaiBuffer.SekaiBufferBrightnessHandle, cmd: cmd, viewport: new global::UnityEngine.Rect(x, y, width, height), loadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, storeAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, clearFlag: global::UnityEngine.Rendering.ClearFlag.None, clearColor: default, material: subpixelMorphologicalAntialiasing, passIndex: 1);
			cmd.SetGlobalTexture(Property.BlendTexture, buffer.SekaiBufferBrightnessHandle);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, subpixelMorphologicalAntialiasing, 2);
		}

		private void DisposeSMAAHandle()
		{
			m_SmaaHandle?.Release();
			m_SmaaHandle = null;
		}

		private void GaussianBlur(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source)
		{
			global::UnityEngine.Rendering.RTHandle[] boxBlurHandle = m_BoxBlurHandle;
			int width = postWidth;
			int height = postHeight;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = boxBlurHandle[0].rt.graphicsFormat;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			renderTextureDescriptor.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.width = width;
			renderTextureDescriptor2.height = height;
			renderTextureDescriptor2.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.graphicsFormat = graphicsFormat;
			bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: Property.BoxBlurTexNames[0], handle: ref boxBlurHandle[0], descriptor: in renderTextureDescriptor3, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			global::UnityEngine.Rendering.RTHandle[] boxBlurHandle2 = m_BoxBlurHandle;
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, boxBlurHandle2[0], materials.uber, 6);
			global::UnityEngine.Rendering.RTHandle[] boxBlurHandle3 = m_BoxBlurHandle;
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, boxBlurHandle3[0], source, materials.uber, 7);
		}

		private void UpdateBlur(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, buffer.SekaiBufferColorHandle, m_BlurHandle, materials.uber, 0);
			BoxBlur(cmd, m_BlurHandle);
		}

		private void BoxBlur(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source)
		{
			int num = Property.BoxBlurTexNames.Length;
			global::UnityEngine.Rendering.RTHandle[] boxBlurHandle;
			if (num >= 1)
			{
				int num2 = postHeight;
				int num3 = postWidth;
				boxBlurHandle = m_BoxBlurHandle;
				long num4 = 0L;
				int num5 = 0;
				global::UnityEngine.Rendering.RTHandle rTHandle = source;
				while (true)
				{
					global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = boxBlurHandle[(nint)num4].rt.graphicsFormat;
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
					renderTextureDescriptor.depthBufferBits = 0;
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
					renderTextureDescriptor2.width = num3;
					renderTextureDescriptor2.height = num2;
					renderTextureDescriptor2.msaaSamples = 1;
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
					renderTextureDescriptor3.graphicsFormat = graphicsFormat;
					string name = Property.BoxBlurTexNames[(nint)num4];
					if ((uint)num5 >= (uint)boxBlurHandle.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref boxBlurHandle[(nint)num4], in renderTextureDescriptor3, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
					global::UnityEngine.Rendering.RTHandle[] boxBlurHandle2 = m_BoxBlurHandle;
					if ((uint)num5 >= (uint)boxBlurHandle2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MaterialLibrary materialLibrary = materials;
					if (materialLibrary == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, rTHandle, boxBlurHandle2[(nint)num4], materialLibrary.boxBlur, 0);
					boxBlurHandle = m_BoxBlurHandle;
					rTHandle = boxBlurHandle[(nint)num4];
					if (num == num5 + 1)
					{
						break;
					}
					ulong num6 = (uint)(num5 + 1);
					int num7 = (int)((uint)((num3 < 0) ? (num3 + 1) : num3) >> 1 << 1) >> 1;
					int num8 = (int)((uint)((num2 < 0) ? (num2 + 1) : num2) >> 1 << 1) >> 1;
					num5++;
					num2 = num8;
					num3 = num7;
					num4 = (long)num6;
				}
			}
			else
			{
				boxBlurHandle = m_BoxBlurHandle;
			}
			long num9 = num + -1;
			uint num10 = (uint)(num + -1);
			int num11;
			while (true)
			{
				num11 = boxBlurHandle.Length;
				if (num9 <= 0L)
				{
					break;
				}
				if (num10 >= (uint)num11)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)((int)num10 + -1) >= (uint)num11)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MaterialLibrary materialLibrary2 = materials;
				if (materialLibrary2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, boxBlurHandle[(nint)num9], boxBlurHandle[(nint)(num9 + -1L)], materialLibrary2.boxBlur, 1);
				boxBlurHandle = m_BoxBlurHandle;
				num9 += -1L;
				num10 += uint.MaxValue;
			}
			if (num11 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			MaterialLibrary materialLibrary3 = materials;
			if (materialLibrary3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, boxBlurHandle[0], source, materialLibrary3.boxBlur, 1);
		}

		private void DisposeBlurHandle()
		{
			m_BlurHandle?.Release();
			m_BlurHandle = null;
			if (m_BoxBlurHandle == null)
			{
				return;
			}
			for (long num = 0L; num < Property.BoxBlurTexNames.Length; num++)
			{
				global::UnityEngine.Rendering.RTHandle[] boxBlurHandle = m_BoxBlurHandle;
				global::UnityEngine.Rendering.RTHandle rTHandle = boxBlurHandle[(nint)num];
				if (rTHandle != null)
				{
					rTHandle.Release();
					boxBlurHandle = m_BoxBlurHandle;
				}
				boxBlurHandle[(nint)num] = null;
			}
			m_BoxBlurHandle = null;
		}

		private void AllocSekaiDofHandle(int postWidth, int postHeight, bool requireReAllocate)
		{
			int width = ((global::UnityEngine.RenderTextureDescriptor)descriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)descriptor).height;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			renderTextureDescriptor.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.width = width;
			renderTextureDescriptor2.height = height;
			renderTextureDescriptor2.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = descriptor;
			renderTextureDescriptor4.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor5 = renderTextureDescriptor4;
			renderTextureDescriptor5.width = postWidth;
			renderTextureDescriptor5.height = postHeight;
			renderTextureDescriptor5.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor6 = renderTextureDescriptor5;
			renderTextureDescriptor6.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor7 = descriptor;
			renderTextureDescriptor7.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor8 = renderTextureDescriptor7;
			renderTextureDescriptor8.width = (int)((uint)((postWidth < 0) ? (postWidth + 1) : postWidth) >> 1 << 1) >> 1;
			renderTextureDescriptor8.height = (int)((uint)((postHeight < 0) ? (postHeight + 1) : postHeight) >> 1 << 1) >> 1;
			renderTextureDescriptor8.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor9 = renderTextureDescriptor8;
			renderTextureDescriptor9.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
			global::UnityEngine.RenderTextureDescriptor compatibleDescriptor = GetCompatibleDescriptor();
			if (requireReAllocate)
			{
				bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: m_DofTex.name, handle: ref m_DofTex, descriptor: in compatibleDescriptor, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				bool flag2 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: m_CoCHandle.name, handle: ref m_CoCHandle, descriptor: in renderTextureDescriptor3, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				global::UnityEngine.Rendering.RTHandle[] blurMidHandle = m_BlurMidHandle;
				bool flag3 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: blurMidHandle[0].name, descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor6, handle: ref blurMidHandle[0], filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				global::UnityEngine.Rendering.RTHandle[] blurMidHandle2 = m_BlurMidHandle;
				bool flag4 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: blurMidHandle2[1].name, descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor6, handle: ref blurMidHandle2[1], filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				global::UnityEngine.Rendering.RTHandle[] blurLowHandle = m_BlurLowHandle;
				bool flag5 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: blurLowHandle[0].name, descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor9, handle: ref blurLowHandle[0], filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				global::UnityEngine.Rendering.RTHandle[] blurLowHandle2 = m_BlurLowHandle;
				bool flag6 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: blurLowHandle2[1].name, descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor9, handle: ref blurLowHandle2[1], filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				global::UnityEngine.Rendering.RTHandle[] blurTmpHandle = m_BlurTmpHandle;
				bool flag7 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: blurTmpHandle[0].name, handle: ref blurTmpHandle[0], descriptor: in renderTextureDescriptor6, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
				global::UnityEngine.Rendering.RTHandle[] blurTmpHandle2 = m_BlurTmpHandle;
				bool flag8 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: blurTmpHandle2[1].name, handle: ref blurTmpHandle2[1], descriptor: in renderTextureDescriptor9, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			}
			else
			{
				m_DofTex = global::UnityEngine.Rendering.RTHandles.Alloc(in compatibleDescriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, Property.DofTexName);
				m_CoCHandle = global::UnityEngine.Rendering.RTHandles.Alloc(in renderTextureDescriptor3, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, Property.ColorCoCTexName);
				m_BlurMidHandle = new global::UnityEngine.Rendering.RTHandle[2];
				string name = Property.BlurMidNames[0];
				global::UnityEngine.Rendering.RTHandle[] blurMidHandle3 = m_BlurMidHandle;
				global::UnityEngine.Rendering.RTHandle rTHandle = global::UnityEngine.Rendering.RTHandles.Alloc((global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor6, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
				if (blurMidHandle3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle != null)
				{
					object obj = rTHandle;
					if (((!blurMidHandle3.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				blurMidHandle3[0] = rTHandle;
				string name2 = Property.BlurMidNames[1];
				global::UnityEngine.Rendering.RTHandle[] blurMidHandle4 = m_BlurMidHandle;
				global::UnityEngine.Rendering.RTHandle rTHandle2 = global::UnityEngine.Rendering.RTHandles.Alloc((global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor6, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name2);
				if (blurMidHandle4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle2 != null)
				{
					object obj2 = rTHandle2;
					if (((!blurMidHandle4.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				blurMidHandle4[1] = rTHandle2;
				m_BlurLowHandle = new global::UnityEngine.Rendering.RTHandle[2];
				string name3 = Property.BlurLowNames[0];
				global::UnityEngine.Rendering.RTHandle[] blurLowHandle3 = m_BlurLowHandle;
				global::UnityEngine.Rendering.RTHandle rTHandle3 = global::UnityEngine.Rendering.RTHandles.Alloc((global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor9, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name3);
				if (blurLowHandle3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle3 != null)
				{
					object obj3 = rTHandle3;
					if (((!blurLowHandle3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				blurLowHandle3[0] = rTHandle3;
				string name4 = Property.BlurLowNames[1];
				global::UnityEngine.Rendering.RTHandle[] blurLowHandle4 = m_BlurLowHandle;
				global::UnityEngine.Rendering.RTHandle rTHandle4 = global::UnityEngine.Rendering.RTHandles.Alloc(in renderTextureDescriptor9, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name4);
				if (blurLowHandle4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle4 != null)
				{
					object obj4 = rTHandle4;
					if (((!blurLowHandle4.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				blurLowHandle4[1] = rTHandle4;
				m_BlurTmpHandle = new global::UnityEngine.Rendering.RTHandle[2];
				string name5 = Property.BlurTmpName[0];
				global::UnityEngine.Rendering.RTHandle[] blurTmpHandle3 = m_BlurTmpHandle;
				global::UnityEngine.Rendering.RTHandle rTHandle5 = global::UnityEngine.Rendering.RTHandles.Alloc((global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor6, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name5);
				if (blurTmpHandle3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle5 != null)
				{
					object obj5 = rTHandle5;
					if (((!blurTmpHandle3.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				blurTmpHandle3[0] = rTHandle5;
				string name6 = Property.BlurTmpName[1];
				global::UnityEngine.Rendering.RTHandle[] blurTmpHandle4 = m_BlurTmpHandle;
				global::UnityEngine.Rendering.RTHandle rTHandle6 = global::UnityEngine.Rendering.RTHandles.Alloc(in renderTextureDescriptor6, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name6);
				if (blurTmpHandle4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle6 != null)
				{
					object obj6 = rTHandle6;
					if (((!blurTmpHandle4.GetType().GetElementType().IsInstanceOfType(obj6)) ? null : obj6) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					blurTmpHandle4[1] = rTHandle6;
					m_BlurMidTexIdentifiers = new global::UnityEngine.Rendering.RenderTargetIdentifier[2];
				}
				else
				{
					blurTmpHandle4[1] = rTHandle6;
					m_BlurMidTexIdentifiers = new global::UnityEngine.Rendering.RenderTargetIdentifier[2];
				}
			}
			global::UnityEngine.Rendering.RTHandle rTHandle7 = m_BlurMidHandle[0];
			m_BlurMidTexIdentifiers[0] = rTHandle7.nameID;
			global::UnityEngine.Rendering.RTHandle rTHandle8 = m_BlurMidHandle[1];
			global::UnityEngine.Rendering.RenderTargetIdentifier[] blurMidTexIdentifiers = m_BlurMidTexIdentifiers;
			global::UnityEngine.Rendering.RenderTargetIdentifier nameID = rTHandle8.nameID;
			int num = blurMidTexIdentifiers.Length;
			blurMidTexIdentifiers[1] = nameID;
		}

		private void DisposeSekaiDofHandle()
		{
			m_DofTex?.Release();
			m_DofTex = null;
			m_CoCHandle?.Release();
			m_CoCHandle = null;
			global::UnityEngine.Rendering.RTHandle[] blurMidHandle = m_BlurMidHandle;
			if (blurMidHandle != null)
			{
				for (long num = 0L; num < blurMidHandle.Length; num++)
				{
					global::UnityEngine.Rendering.RTHandle rTHandle = blurMidHandle[(nint)num];
					if (rTHandle != null)
					{
						rTHandle.Release();
						blurMidHandle = m_BlurMidHandle;
					}
					blurMidHandle[(nint)num] = null;
					blurMidHandle = m_BlurMidHandle;
				}
				m_BlurMidHandle = null;
			}
			global::UnityEngine.Rendering.RTHandle[] blurLowHandle = m_BlurLowHandle;
			if (blurLowHandle != null)
			{
				for (long num2 = 0L; num2 < blurLowHandle.Length; num2++)
				{
					global::UnityEngine.Rendering.RTHandle rTHandle2 = blurLowHandle[(nint)num2];
					if (rTHandle2 != null)
					{
						rTHandle2.Release();
						blurLowHandle = m_BlurLowHandle;
					}
					blurLowHandle[(nint)num2] = null;
					blurLowHandle = m_BlurLowHandle;
				}
				m_BlurLowHandle = null;
			}
			global::UnityEngine.Rendering.RTHandle[] blurTmpHandle = m_BlurTmpHandle;
			if (blurTmpHandle == null)
			{
				return;
			}
			for (long num3 = 0L; num3 < blurTmpHandle.Length; num3++)
			{
				global::UnityEngine.Rendering.RTHandle rTHandle3 = blurTmpHandle[(nint)num3];
				if (rTHandle3 != null)
				{
					rTHandle3.Release();
					blurTmpHandle = m_BlurTmpHandle;
				}
				blurTmpHandle[(nint)num3] = null;
				blurTmpHandle = m_BlurTmpHandle;
			}
			m_BlurTmpHandle = null;
		}

		private void UpdateSekaiDof(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Material material)
		{
			global::UnityEngine.Rendering.RTHandle dofTex = m_DofTex;
			cmd.SetGlobalTexture(dofTex.name, buffer.SekaiBufferDepthHandle.rt);
			global::UnityEngine.RenderTextureDescriptor desc = descriptor;
			int num = postWidth;
			int num2 = postHeight;
			global::UnityEngine.Rendering.Universal.PostProcessUtils.SetSourceSize(cmd, desc);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, m_CoCHandle, material, 0);
			global::UnityEngine.Rendering.RenderTargetIdentifier[] blurMidTexIdentifiers = m_BlurMidTexIdentifiers;
			global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, blurMidTexIdentifiers, blurMidTexIdentifiers[0]);
			float y;
			float x2;
			if (source.useScaling)
			{
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				y = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, m_CoCHandle, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, material, 1);
			cmd.SetGlobalVector(Property.InvRenderTargetSize, new global::UnityEngine.Vector4
			{
				x = 1f / (float)num,
				y = 1f / (float)num2
			});
			global::UnityEngine.Rendering.RTHandle[] blurMidHandle = m_BlurMidHandle;
			if (blurMidHandle.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] blurTmpHandle = m_BlurTmpHandle;
			if (blurTmpHandle.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle = blurMidHandle[0];
			Blur(cmd, rTHandle, rTHandle, blurTmpHandle[0], material, 2, (float)num / (float)num2, 1f / ((float)num2 + (float)num2));
			cmd.SetGlobalVector(Property.InvRenderTargetSize, new global::UnityEngine.Vector4
			{
				x = 1f / ((float)num * 0.5f),
				y = 1f / ((float)num2 * 0.5f)
			});
			global::UnityEngine.Rendering.RTHandle[] blurMidHandle2 = m_BlurMidHandle;
			if (blurMidHandle2.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] blurLowHandle = m_BlurLowHandle;
			if (blurLowHandle.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, blurMidHandle2[0], blurLowHandle[0], material, 4);
			global::UnityEngine.Rendering.RTHandle[] blurLowHandle2 = m_BlurLowHandle;
			if (blurLowHandle2.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] blurTmpHandle2 = m_BlurTmpHandle;
			if (1u >= (uint)blurTmpHandle2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle2 = blurLowHandle2[0];
			Blur(cmd, rTHandle2, rTHandle2, blurTmpHandle2[1], material, 3, (float)num / (float)num2, 1f / ((float)num2 + (float)num2));
			global::UnityEngine.Rendering.RTHandle[] blurMidHandle3 = m_BlurMidHandle;
			MaterialLibrary materialLibrary = materials;
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(destination: m_BlurHandle, cmd: cmd, source: blurMidHandle3[0], material: materialLibrary.uber, pass: 0);
			global::UnityEngine.Rendering.RTHandle coCHandle;
			int pass;
			if (sekaiDof.disableForeBokeh.value)
			{
				string[] blurLowNames = Property.BlurLowNames;
				if (blurLowNames.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				cmd.SetGlobalTexture(blurLowNames[0], m_BlurLowHandle[0].rt);
				coCHandle = m_CoCHandle;
				pass = 8;
			}
			else
			{
				cmd.SetGlobalVector(Property.InvRenderTargetSize, new global::UnityEngine.Vector4
				{
					x = 1f / (float)num,
					y = 1f / (float)num2
				});
				global::UnityEngine.Rendering.RTHandle[] blurMidHandle4 = m_BlurMidHandle;
				if (1u >= (uint)blurMidHandle4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RTHandle[] blurTmpHandle3 = m_BlurTmpHandle;
				if (blurTmpHandle3.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RTHandle rTHandle3 = blurMidHandle4[1];
#if UNITY_WEBGL && !UNITY_EDITOR
				WebSnapshot(cmd, WebSnapshotMid, Property.BlurMidNames[1], rTHandle3);
#endif
				Blur(cmd, rTHandle3, rTHandle3, blurTmpHandle3[0], material, 5, (float)num / (float)num2, 1f / ((float)num2 + (float)num2));
				cmd.SetGlobalVector(Property.InvRenderTargetSize, new global::UnityEngine.Vector4
				{
					x = 1f / ((float)num * 0.5f),
					y = 1f / ((float)num2 * 0.5f)
				});
				string[] blurMidNames = Property.BlurMidNames;
				if (1u >= (uint)blurMidNames.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				cmd.SetGlobalTexture(blurMidNames[1], m_BlurMidHandle[1].rt);
				global::UnityEngine.Rendering.RTHandle[] blurMidHandle5 = m_BlurMidHandle;
				if (1u >= (uint)blurMidHandle5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RTHandle[] blurLowHandle3 = m_BlurLowHandle;
				if (1u >= (uint)blurLowHandle3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, blurMidHandle5[1], blurLowHandle3[1], material, 4);
				string[] blurLowNames2 = Property.BlurLowNames;
				if (blurLowNames2.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				cmd.SetGlobalTexture(blurLowNames2[0], m_BlurLowHandle[0].rt);
				string[] blurLowNames3 = Property.BlurLowNames;
				if (1u >= (uint)blurLowNames3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				cmd.SetGlobalTexture(blurLowNames3[1], m_BlurLowHandle[1].rt);
				global::UnityEngine.Rendering.RTHandle[] blurLowHandle4 = m_BlurLowHandle;
				if (1u >= (uint)blurLowHandle4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RTHandle[] blurTmpHandle4 = m_BlurTmpHandle;
				if (1u >= (uint)blurTmpHandle4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RTHandle rTHandle4 = blurLowHandle4[1];
#if UNITY_WEBGL && !UNITY_EDITOR
				WebSnapshot(cmd, WebSnapshotLow, Property.BlurLowNames[1], rTHandle4);
#endif
				Blur(cmd, rTHandle4, rTHandle4, blurTmpHandle4[1], material, 6, (float)num / (float)num2, 1f / ((float)num2 + (float)num2));
#if UNITY_WEBGL && !UNITY_EDITOR
				cmd.SetGlobalTexture(Property.BlurLowNames[1], m_BlurLowHandle[1].rt);
				cmd.ReleaseTemporaryRT(WebSnapshotMid);
				cmd.ReleaseTemporaryRT(WebSnapshotLow);
#endif
				coCHandle = m_CoCHandle;
				pass = 7;
			}
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, coCHandle, destination, material, pass);
		}

#if UNITY_WEBGL && !UNITY_EDITOR
		private static readonly int WebSnapshotMid = global::UnityEngine.Shader.PropertyToID("_ReSekaiWebBlurFgMidCopy");

		private static readonly int WebSnapshotLow = global::UnityEngine.Shader.PropertyToID("_ReSekaiWebBlurFgLowCopy");

		/// <summary>
		/// ReSekai web: the foreground blur passes also sample, through a global texture, the texture they blur into. A phone
		/// GPU reads the old pixels there; WebGL refuses the whole draw (feedback loop) and the depth of field goes wrong.
		/// The global points at a copy of the old pixels for the duration of the blur.
		/// </summary>
		private static void WebSnapshot(global::UnityEngine.Rendering.CommandBuffer cmd, int copyId, string globalName, global::UnityEngine.Rendering.RTHandle target)
		{
			cmd.GetTemporaryRT(copyId, target.rt.descriptor, global::UnityEngine.FilterMode.Bilinear);
			cmd.Blit(target.nameID, copyId);
			cmd.SetGlobalTexture(globalName, copyId);
		}
#endif

		private void Blur(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle from, global::UnityEngine.Rendering.RTHandle to, global::UnityEngine.Rendering.RTHandle sampling, global::UnityEngine.Material material, int blurPass, float widthOverHeight, float oneOverBaseSize)
		{
			cmd.SetGlobalVector(Property.Offsets, new global::UnityEngine.Vector4
			{
				y = oneOverBaseSize * 1.75f
			});
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, from, sampling, material, blurPass);
			cmd.SetGlobalVector(Property.Offsets, new global::UnityEngine.Vector4
			{
				x = 1.75f / widthOverHeight * oneOverBaseSize
			});
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, sampling, to, material, blurPass);
		}
	}
}
