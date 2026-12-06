#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace CriWare.CriMana.Detail
{
	public class RendererResourceAndroidH264Rgb : RendererResource
	{
		private struct NativeTexture
		{
			public uint nativePtrRGB;

			public uint nativePtrA;

			[global::System.Runtime.InteropServices.MarshalAsAttribute(global::System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 4)]
			public float[] texCoords;
		}

		private const int RenderEventAction_ATTACH = 769;

		private int playerId;

		private int width;

		private int height;

		private int dispWidth;

		private int dispHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private global::UnityEngine.Vector4 movieTextureST = new global::UnityEngine.Vector4
		{
			x = 1f,
			y = -1f,
			w = 1f
		};

		private global::UnityEngine.Vector4 alphaTextureST = global::UnityEngine.Vector4.zero;

		private global::UnityEngine.Texture2D[] textures;

		private global::System.IntPtr[] nativePtrs = new global::System.IntPtr[1];

		private bool needsUpdateTexture;

		private bool needsToDetachInitTexture;

		private bool areTexturesUpdated;

		private bool isStoppingForSeek;

		private bool isStartTriggered = true;

		private uint nativeTextureId;

		public RendererResourceAndroidH264Rgb(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
		{
			this.playerId = playerId;
			uint num = movieInfo.width;
			uint num2 = movieInfo.height;
			uint num3 = movieInfo.dispWidth;
			uint num4 = movieInfo.dispHeight;
			width = (int)num;
			height = (int)num2;
			dispWidth = (int)num3;
			dispHeight = (int)num4;
			uint numAlphaStreams = movieInfo.numAlphaStreams;
			hasAlpha = numAlphaStreams != 0;
			if (numAlphaStreams != 0)
			{
				alphaWidth = (int)(((num + 7 >> 3 << 3) + 15 >> 4 << 4) + 31 >> 5 << 5);
				alphaHeight = (int)(num2 + 15 >> 4 << 4);
			}
			base.additive = additive;
			useUserShader = userShader != null;
			if (userShader != null)
			{
				shader = userShader;
			}
			else
			{
				shader = global::UnityEngine.Shader.Find("CriMana/AndroidH264Rgb");
			}
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			RendererResource.DisposeTextures(textures);
			textures = null;
		}

		public override bool IsPrepared()
		{
			return true;
		}

		public override bool ContinuePreparing()
		{
			return true;
		}

		public override bool IsSuitable(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
		{
			bool flag = width == (int)movieInfo.width && height == (int)movieInfo.height;
			int num = this.playerId;
			global::CriWare.CriMana.CodecType codecType = movieInfo.codecType;
			bool flag2 = hasAlpha;
			uint numAlphaStreams = movieInfo.numAlphaStreams;
			bool flag3 = useUserShader;
			bool flag4 = base.additive;
			bool flag5 = !flag3 || userShader == shader;
			return flag && num == playerId && codecType == global::CriWare.CriMana.CodecType.H264 && flag4 == additive && flag2 == (numAlphaStreams != 0) && flag5;
		}

		public override bool OnPlayerStopForSeek()
		{
			if (textures != null)
			{
				isStoppingForSeek = true;
				isStartTriggered = false;
			}
			return true;
		}

		public override void OnPlayerStart()
		{
			isStartTriggered = true;
		}

		public override bool ShouldSkipDestroyOnStopForSeek()
		{
			return true;
		}

		private void forceUpdateMaterialTextures(global::UnityEngine.Texture[] newTextures)
		{
			if (!(currentMaterial != null))
			{
				return;
			}
			currentMaterial.mainTexture = newTextures[0];
			currentMaterial.SetTexture("_TextureRGB", newTextures[0]);
			if (hasAlpha)
			{
				if (1u >= (uint)newTextures.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Material material = currentMaterial;
				if (material is null)
				{
					throw new global::System.NullReferenceException();
				}
				material.SetTexture("_TextureA", newTextures[1]);
			}
		}

		public override void AttachToPlayer(int playerId)
		{
			uint oes_texture;
			if (isStoppingForSeek)
			{
				oes_texture = nativeTextureId;
			}
			else
			{
				nativeTextureId = uint.MaxValue;
				oes_texture = uint.MaxValue;
			}
			bool flag = criManaUnityPlayer_MediaCodecAttachTexture_ANDROID(playerId, oes_texture);
			needsToDetachInitTexture = true;
		}

		public override bool UpdateFrame(int playerId, global::CriWare.CriMana.FrameInfo frameInfo, ref bool frameDrop)
		{
			if (needsToDetachInitTexture)
			{
				needsToDetachInitTexture = false;
				criManaUnityPlayer_MediaCodecDetachTexture_ANDROID(playerId, uint.MaxValue);
			}
			bool flag = RendererResource.CRIWARE9F502893(playerId, 0, null, frameInfo, ref frameDrop);
			if (flag)
			{
				if (frameDrop)
				{
					return flag;
				}
				needsUpdateTexture = true;
			}
			return flag;
		}

		public override bool UpdateMaterial(global::UnityEngine.Material material)
		{
			if (areTexturesUpdated)
			{
				if (currentMaterial != material)
				{
					currentMaterial = material;
					SetupStaticMaterialProperties();
				}
				if (material == null)
				{
					return false;
				}
				global::UnityEngine.Texture2D[] array = textures;
				if (array != null)
				{
					material.mainTexture = array[0];
					material.SetTexture("_TextureRGB", textures[0]);
					if (hasAlpha && textures[1] != null)
					{
						material.SetTexture("_TextureA", textures[1]);
					}
				}
				material.SetVector("_MovieTexture_ST", movieTextureST);
				if (hasAlpha)
				{
					material.SetVector("_AlphaTexture_ST", alphaTextureST);
				}
				return true;
			}
			return false;
		}

		private void UpdateMovieTextureST(float[] texCoords, float dispWidth, float dispHeight)
		{
			int num = texCoords.Length;
			float x = texCoords[0];
			movieTextureST.x = x;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float y = texCoords[1];
			movieTextureST.y = y;
			float z = texCoords[2];
			movieTextureST.z = z;
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num2 = alphaWidth;
			float w = texCoords[3];
			movieTextureST.w = w;
			float x2 = (((float)num2 != dispWidth) ? ((dispWidth + -0.5f) / (float)num2) : 1f);
			int num3 = alphaHeight;
			float num4 = (((float)num3 != dispHeight) ? ((dispHeight + -0.5f) / (float)num3) : 1f);
			alphaTextureST = new global::UnityEngine.Vector4
			{
				x = x2,
				y = -num4,
				w = num4
			};
		}

		public override void UpdateTextures()
		{
			if (!needsUpdateTexture)
			{
				return;
			}
			bool flag = hasAlpha;
			global::System.IntPtr[] array = nativePtrs;
			array[0] = (nint)0;
			bool flag2 = RendererResource.CRIWARE1A1436DD(playerId, (!flag) ? 1 : 2, array);
			areTexturesUpdated = areTexturesUpdated | flag2;
			if (!flag2 || !(nativePtrs[0] != (nint)0) || !isStartTriggered)
			{
				return;
			}
			global::System.IntPtr[] array2 = nativePtrs;
			needsUpdateTexture = false;
			object obj = global::System.Runtime.InteropServices.Marshal.PtrToStructure(array2[0], typeof(NativeTexture));
			if (obj == null)
			{
				throw new global::System.NullReferenceException();
			}
			NativeTexture reference = (NativeTexture)obj;
			uint nativePtrRGB = reference.nativePtrRGB;
			uint nativePtrA = reference.nativePtrA;
			float[] texCoords = reference.texCoords;
			global::UnityEngine.Texture2D[] array3 = textures;
			if (array3 != null)
			{
				global::UnityEngine.Texture2D texture2D = array3[0];
				nint num = 0;
				texture2D.UpdateExternalTexture(new global::System.IntPtr(nativePtrRGB));
				if (hasAlpha)
				{
					global::UnityEngine.Texture2D texture2D2 = textures[1];
					nint num2 = 0;
					texture2D2.UpdateExternalTexture(new global::System.IntPtr(nativePtrA));
				}
			}
			else
			{
				textures = new global::UnityEngine.Texture2D[2];
				global::UnityEngine.Texture2D[] array4 = textures;
				int num3 = width;
				int num4 = height;
				nint num5 = 0;
				array4[0] = global::UnityEngine.Texture2D.CreateExternalTexture(num3, num4, global::UnityEngine.TextureFormat.ARGB32, mipChain: false, linear: false, new global::System.IntPtr(nativePtrRGB));
				textures[0].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
				if (hasAlpha)
				{
					global::UnityEngine.Texture2D[] array5 = textures;
					int num6 = alphaWidth;
					int num7 = alphaHeight;
					nint num8 = 0;
					array5[1] = global::UnityEngine.Texture2D.CreateExternalTexture(num6, num7, global::UnityEngine.TextureFormat.R8, mipChain: false, linear: false, new global::System.IntPtr(nativePtrA));
					textures[1].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
				}
				if (currentMaterial != null)
				{
					forceUpdateMaterialTextures(textures);
				}
				nativeTextureId = nativePtrRGB;
			}
			UpdateMovieTextureST(texCoords, dispWidth, dispHeight);
			isStoppingForSeek = false;
		}

		public static bool IsSupported()
		{
			bool result;
			if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.Vulkan)
			{
				global::UnityEngine.Debug.Log("[CRIWARE] Another RendererResource will be used for Vulkan. Please use CriManaPlugin.IsCodecSupported instead.");
				result = true;
			}
			else if (criManaUnity_IsMediaCodecSupported_ANDROID((int)global::UnityEngine.SystemInfo.graphicsDeviceType))
			{
				if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2)
				{
					result = true;
				}
				else
				{
					global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find("CriMana/AndroidH264DummySupportCheck");
					if (!shader.isSupported)
					{
						result = false;
					}
					else
					{
						global::UnityEngine.RenderTexture active = global::UnityEngine.RenderTexture.active;
						global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(1, 1, global::UnityEngine.TextureFormat.ARGB32, mipChain: false);
						global::UnityEngine.RenderTexture renderTexture = new global::UnityEngine.RenderTexture(1, 1, 0);
						bool flag = renderTexture.Create();
						global::UnityEngine.Material material = new global::UnityEngine.Material(shader);
						global::UnityEngine.Graphics.Blit(texture2D, renderTexture, material, 0);
						global::UnityEngine.RenderTexture.active = renderTexture;
						texture2D.ReadPixels(new global::UnityEngine.Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
						texture2D.Apply();
						global::UnityEngine.Color pixel = texture2D.GetPixel(0, 0);
						result = pixel.r == 1f && pixel.g == 1f && pixel.b == 1f;
						global::UnityEngine.RenderTexture.active = active;
						UnityEngine.Object.Destroy(material);
						UnityEngine.Object.Destroy(texture2D);
						UnityEngine.Object.Destroy(renderTexture);
					}
				}
			}
			else
			{
				global::UnityEngine.Debug.Log("[CRIWARE] criManaUnity_IsMediaCodecSupported_ANDROID returned false.");
				result = false;
			}
			return result;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criManaUnity_IsMediaCodecSupported_ANDROID(int device_type);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern uint criManaUnity_MediaCodecCreateTexture_ANDROID();

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criManaUnity_MediaCodecDeleteTexture_ANDROID(uint oes_texture);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern bool criManaUnityPlayer_MediaCodecAttachTexture_ANDROID(int player_id, uint oes_texture);

		[global::System.Runtime.InteropServices.DllImportAttribute(global::CriWare.Common.pluginName)]
		private static extern void criManaUnityPlayer_MediaCodecDetachTexture_ANDROID(int player_id, uint oes_texture);
	}
}

#endif
