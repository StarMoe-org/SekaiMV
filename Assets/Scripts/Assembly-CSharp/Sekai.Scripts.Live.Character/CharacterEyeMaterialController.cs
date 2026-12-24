using System;
using System.Collections.Generic;
using Sekai.Core;
using Sekai.Core.Live;
using Sekai.Core.Live.CharacterWaterEye;
using UnityEngine;

namespace Sekai.Scripts.Live.Character
{
	public class CharacterEyeMaterialController : global::UnityEngine.MonoBehaviour
	{
		private class MaterialIndexTable
		{
			public int Highlight = -1;

			public int Base = -1;
		}

		private static readonly global::System.Collections.Generic.Dictionary<int, global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController> _materialControllers = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController>();

		private const int MaxMaterialCount = 5;

		private static readonly int TintColorId = global::UnityEngine.Shader.PropertyToID("_TintColor");

		private global::UnityEngine.Material _eyeBaseMaterial;

		private global::UnityEngine.MaterialPropertyBlock[] materialPropertyBlockArray = new global::UnityEngine.MaterialPropertyBlock[5];

		private global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer;

		private MaterialIndexTable materialIndexTable;

		private global::Sekai.Core.Live.CharacterWaterEye.IEyeMaterialPreset basePreset;

		private global::Sekai.Core.Live.CharacterWaterEye.IHighlightMaterialPreset highlightPreset;

		public static CharacterEyeMaterialController GetController(global::Sekai.Core.Live.ITimelineCharacterModel model)
		{
			CharacterEyeMaterialController value;
			return (!_materialControllers.TryGetValue(model.GameObjectHashCode, out value)) ? null : value;
		}

		public static void Create(global::Sekai.Core.CharacterModel characterModel)
		{
			int gameObjectHashCode = characterModel.GameObjectHashCode;
			global::UnityEngine.GameObject face = characterModel.Face;
			if (face != null)
			{
				CharacterEyeMaterialController characterEyeMaterialController = face.GetComponent<CharacterEyeMaterialController>();
				if (characterEyeMaterialController is null)
				{
					characterEyeMaterialController = face.AddComponent<CharacterEyeMaterialController>();
				}
				characterEyeMaterialController.hideFlags = global::UnityEngine.HideFlags.DontSave;
				characterEyeMaterialController.skinnedMeshRenderer = face.GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
				characterEyeMaterialController.CreateMaterialIndexTable();
				if (_materialControllers.ContainsKey(gameObjectHashCode))
				{
					bool flag = _materialControllers[gameObjectHashCode] == null;
				}
				_materialControllers[gameObjectHashCode] = characterEyeMaterialController;
			}
		}

		// ReSekai (2026-12-16): the table above was never emptied, here as in the game (7.1.0 has no removal either). Each
		// entry holds its controller, and through it the eye material and texture of a model long destroyed: every MV
		// watched left 11 of each behind (measured; with the table cleared they were freed). A phone session is short;
		// a desktop one is not.
		private void OnDestroy()
		{
			int key = 0;
			bool found = false;
			foreach (global::System.Collections.Generic.KeyValuePair<int, CharacterEyeMaterialController> pair in _materialControllers)
			{
				if (ReferenceEquals(pair.Value, this))
				{
					key = pair.Key;
					found = true;
					break;
				}
			}
			if (found) _materialControllers.Remove(key);
		}

		private void SetMaterialProperty(int materialIndex, int propertyId, float value)
		{
			global::UnityEngine.MaterialPropertyBlock propertyBlock = GetPropertyBlock(materialIndex);
			if (propertyBlock != null)
			{
				propertyBlock.SetFloat(propertyId, value);
				skinnedMeshRenderer.SetPropertyBlock(propertyBlock, materialIndex);
			}
		}

		private global::UnityEngine.MaterialPropertyBlock GetPropertyBlock(int materialIndex)
		{
			if ((uint)materialIndex >> 31 << 31 == 0)
			{
				global::UnityEngine.MaterialPropertyBlock[] array = materialPropertyBlockArray;
				if (array.Length <= materialIndex)
				{
					materialPropertyBlockArray = new global::UnityEngine.MaterialPropertyBlock[materialIndex + 1];
					int num = array.Length;
					if (num >= 1)
					{
						long num2 = 0L;
						uint num3 = (uint)num;
						while (true)
						{
							if ((uint)num2 >= num3)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.MaterialPropertyBlock[] array2 = materialPropertyBlockArray;
							if ((uint)num2 >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array2[(nint)num2] = array[(nint)num2];
							int num4 = array.Length;
							if (num2 + 1L >= num4)
							{
								break;
							}
							num2++;
							num3 = (uint)num4;
						}
					}
				}
				global::UnityEngine.MaterialPropertyBlock[] array3 = materialPropertyBlockArray;
				if (array3[materialIndex] == null)
				{
					array3[materialIndex] = new global::UnityEngine.MaterialPropertyBlock();
				}
				if (skinnedMeshRenderer.HasPropertyBlock())
				{
					global::UnityEngine.MaterialPropertyBlock[] array4 = materialPropertyBlockArray;
					int num5 = array4.Length;
					skinnedMeshRenderer.GetPropertyBlock(array4[materialIndex], materialIndex);
				}
				return materialPropertyBlockArray[materialIndex];
			}
			return null;
		}

		public void ApplyBaseEyePreset(global::Sekai.Core.Live.CharacterWaterEye.IEyeMaterialPreset preset)
		{
			basePreset = preset;
			int num = materialIndexTable.Base;
			if ((uint)num >> 31 << 31 == 0)
			{
				global::UnityEngine.MaterialPropertyBlock propertyBlock = GetPropertyBlock(num);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity, preset.DistortionIntensity);
				propertyBlock.SetTexture(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTex, preset.DistortionTex);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTexTilingX, preset.DistortionTexTilingX);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTexTilingY, preset.DistortionTexTilingY);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollSpeed, preset.DistortionScrollSpeed);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollX, preset.DistortionScrollX);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollY, preset.DistortionScrollY);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionFPS, preset.DistortionFPS);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity, preset.DistortionIntensity);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensityX, preset.DistortionIntensityX);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensityY, preset.DistortionIntensityY);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionOffsetX, preset.DistortionOffsetX);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionOffsetY, preset.DistortionOffsetY);
				skinnedMeshRenderer.SetPropertyBlock(propertyBlock, num);
			}
		}

		public void ApplyHighlightEyePreset(global::Sekai.Core.Live.CharacterWaterEye.IHighlightMaterialPreset preset)
		{
			highlightPreset = preset;
			int highlight = materialIndexTable.Highlight;
			if ((uint)highlight >> 31 << 31 == 0)
			{
				global::UnityEngine.MaterialPropertyBlock propertyBlock = GetPropertyBlock(highlight);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity, preset.DistortionIntensity);
				propertyBlock.SetTexture(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTex, preset.DistortionTex);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTexTilingX, preset.DistortionTexTilingX);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionTexTilingY, preset.DistortionTexTilingY);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollSpeed, preset.DistortionScrollSpeed);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollX, preset.DistortionScrollX);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionScrollY, preset.DistortionScrollY);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionFPS, preset.DistortionFPS);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity, preset.DistortionIntensity);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensityX, preset.DistortionIntensityX);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensityY, preset.DistortionIntensityY);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionOffsetX, preset.DistortionOffsetX);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionOffsetY, preset.DistortionOffsetY);
				skinnedMeshRenderer.SetPropertyBlock(propertyBlock, highlight);
			}
		}

		public void SetEyeTintColorBlended(global::UnityEngine.Color weightedClipColor, float totalWeight)
		{
			if (!(totalWeight <= 0f))
			{
				float a;
				float b;
				float g;
				float r;
				if (!(totalWeight >= 1f))
				{
					global::UnityEngine.Color currentBaseTint = GetCurrentBaseTint();
					float num = weightedClipColor.r + (1f - totalWeight) * currentBaseTint.r;
					float num2 = weightedClipColor.g + (1f - totalWeight) * currentBaseTint.g;
					float num3 = weightedClipColor.b + (1f - totalWeight) * currentBaseTint.b;
					a = weightedClipColor.a + (1f - totalWeight) * currentBaseTint.a;
					b = num3;
					g = num2;
					r = num;
				}
				else
				{
					float num4 = weightedClipColor.r * (1f / totalWeight);
					float num5 = weightedClipColor.g * (1f / totalWeight);
					float num6 = weightedClipColor.b * (1f / totalWeight);
					a = weightedClipColor.a * (1f / totalWeight);
					b = num6;
					g = num5;
					r = num4;
				}
				ApplyEyeTintColor(materialIndexTable.Base, new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				});
			}
			else
			{
				ResetEyeTintColor();
			}
		}

		public void ResetEyeTintColor()
		{
			ApplyEyeTintColor(materialIndexTable.Base, GetCurrentBaseTint());
		}

		private global::UnityEngine.Color GetCurrentBaseTint()
		{
			if (_eyeBaseMaterial != null)
			{
				if (!_eyeBaseMaterial.HasProperty(TintColorId))
				{
					return new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					};
				}
				return _eyeBaseMaterial.GetColor(TintColorId);
			}
			return new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
		}

		private void ApplyEyeTintColor(int materialIndex, global::UnityEngine.Color color)
		{
			global::UnityEngine.MaterialPropertyBlock propertyBlock = GetPropertyBlock(materialIndex);
			if (propertyBlock != null)
			{
				propertyBlock.SetColor(TintColorId, color);
				skinnedMeshRenderer.SetPropertyBlock(propertyBlock, materialIndex);
			}
		}

		public void Enable()
		{
			EnableDistortion();
		}

		public void Disable()
		{
			DisableDistortion();
		}

		private void EnableDistortion()
		{
			if (basePreset != null)
			{
				SetMaterialProperty(materialIndexTable.Base, global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity, basePreset.DistortionIntensity);
			}
			if (highlightPreset != null)
			{
				SetMaterialProperty(materialIndexTable.Highlight, global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity, highlightPreset.DistortionIntensity);
			}
		}

		private void DisableDistortion()
		{
			if (basePreset != null)
			{
				SetMaterialProperty(materialIndexTable.Base, global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity, 0f);
			}
			if (highlightPreset != null)
			{
				SetMaterialProperty(materialIndexTable.Highlight, global::Sekai.ShaderPropertyID.CharacterWaterEye.DistortionIntensity, 0f);
			}
		}

		public void ApplyEyeFlipbook(global::UnityEngine.Texture2D eyeFlipbookTex, global::UnityEngine.Vector3 sheetValue, int totalFrames, float fps, float clipLocalTime, float offsetX, float offsetY)
		{
			int num = materialIndexTable.Base;
			if ((uint)num >> 31 << 31 != 0)
			{
				return;
			}
			float value;
			if (totalFrames >= 1)
			{
				int num2;
				if (fps * clipLocalTime == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float num3 = fps * clipLocalTime;
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				int num4 = num2;
				int num5;
				if (fps * clipLocalTime == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = fps * clipLocalTime;
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				int num7 = num5;
				int num8 = totalFrames;
				int num9 = num7;
				value = num4 - num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} * totalFrames;
			}
			else
			{
				value = 0f;
			}
			global::UnityEngine.MaterialPropertyBlock propertyBlock = GetPropertyBlock(num);
			propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.EyeFlipbook.EyeFlipbookEnabled, 1f);
			propertyBlock.SetTexture(global::Sekai.ShaderPropertyID.EyeFlipbook.EyeFlipbookTex, (!(eyeFlipbookTex != null)) ? global::UnityEngine.Texture2D.blackTexture : eyeFlipbookTex);
			propertyBlock.SetVector(global::Sekai.ShaderPropertyID.EyeFlipbook.SheetValue, new global::UnityEngine.Vector4
			{
				x = sheetValue.x,
				y = sheetValue.y,
				z = sheetValue.z
			});
			propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.EyeFlipbook.EyeFlipbookCurrentFrame, value);
			propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.EyeFlipbook.EyeFlipbookOffsetX, offsetX);
			propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.EyeFlipbook.EyeFlipbookOffsetY, offsetY);
			skinnedMeshRenderer.SetPropertyBlock(propertyBlock, num);
		}

		public void DisableEyeFlipbook()
		{
			int num = materialIndexTable.Base;
			if ((uint)num >> 31 << 31 == 0)
			{
				global::UnityEngine.MaterialPropertyBlock propertyBlock = GetPropertyBlock(num);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.EyeFlipbook.EyeFlipbookEnabled, 0f);
				propertyBlock.SetTexture(global::Sekai.ShaderPropertyID.EyeFlipbook.EyeFlipbookTex, global::UnityEngine.Texture2D.blackTexture);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.EyeFlipbook.EyeFlipbookOffsetX, 0f);
				propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.EyeFlipbook.EyeFlipbookOffsetY, 0f);
				skinnedMeshRenderer.SetPropertyBlock(propertyBlock, num);
			}
		}

		private void CreateMaterialIndexTable()
		{
			materialIndexTable = new MaterialIndexTable();
			global::UnityEngine.Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
			int num = sharedMaterials.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					string text = sharedMaterials[(nint)num2].name;
					if (text.Contains("_ehl_"))
					{
						materialIndexTable.Highlight = num3;
					}
					if (text.Contains("_eye_"))
					{
						materialIndexTable.Base = num3;
					}
					num = sharedMaterials.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			int num4 = materialIndexTable.Base;
			if ((uint)num4 >> 31 << 31 == 0 && num4 < num)
			{
				_eyeBaseMaterial = sharedMaterials[num4];
			}
		}
	}
}
