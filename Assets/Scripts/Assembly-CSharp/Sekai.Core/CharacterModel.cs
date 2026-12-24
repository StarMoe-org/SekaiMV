using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using CP;
using JetBrains.Annotations;
using NaughtyAttributes;
using ReSekai.Decompiler;
using Sekai.Core.Live;
using Sekai.Extensions;
using Sekai.Live;
using Sekai.Live.Model;
using Sekai.Rendering;
using Sekai.Rendering.Setup3DUtility;
using Sekai.Scripts.Live.Character;
using Sekai.Scripts.Live.Common;
using UTJ;
using UTJ.GameObjectExtensions;
using UnityEngine;
using UnityEngine.Events;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class CharacterModel : global::UnityEngine.MonoBehaviour, global::Sekai.Rendering.ISekaiCharacterReflectionOff, global::Sekai.Core.Live.ITimelineCharacterModel
	{
		public enum ModelVersion
		{
			V1,
			V2
		}

		public enum ModelState
		{
			Normal,
			Suppressing,
			Disable
		}

		private class MaterialValidator
		{
			private readonly global::System.Collections.Generic.Dictionary<string, string[]> map;

			public MaterialValidator()
			{
				map = new global::System.Collections.Generic.Dictionary<string, string[]>
				{
					{
						"Face",
						new string[5] { "mtl_chr_00", "mtl_chr_ehl_00", "mtl_chr_eye_00", "mtl_chr_eyebrow_00", "mtl_chr_eyelash_00" }
					},
					{
						"Hair",
						new string[1] { "mtl_chr_hair_00" }
					},
					{
						"Body",
						new string[1] { "mtl_bdy_[0-9]+" }
					},
					{
						"Hip",
						global::System.Array.Empty<string>()
					},
					{
						"Acc",
						new string[1] { "mtl_chr_acc_[0-9]+" }
					}
				};
			}

			public void Validate(global::UnityEngine.Renderer renderer, global::UnityEngine.Material material)
			{
				string materialName = material.name.ToLower();
				string name = renderer.name;
				if (map.ContainsKey(name))
				{
					map[name].Any((string pattern) => global::System.Text.RegularExpressions.Regex.IsMatch(materialName, pattern));
				}
			}
		}

		private static class MaterialNameDefine
		{
			public static class RegexPattern
			{
				public const string Body = "mtl_bdy_[0-9]+";

				public const string Acc = "mtl_chr_acc_[0-9]+";
			}

			public const string Character = "mtl_chr_00";

			public const string EyeHighlight = "mtl_chr_ehl_00";

			public const string Eye = "mtl_chr_eye_00";

			public const string Eyebrow = "mtl_chr_eyebrow_00";

			public const string Eyelash = "mtl_chr_eyelash_00";

			public const string Hair = "mtl_chr_hair_00";
		}

		private static class RenderQueueDefine
		{
			public const int Face = 2000;

			public const int Hair = 2451;

			public const int Eye = 2001;

			public const int EyeHighlight = 2001;

			public const int Eyelash = 2450;

			public const int Eyebrow = 2001;

			public const int Body = 2000;

			public const int Acc = 2000;
		}

		private static class GameObjectNameDefine
		{
			public const string Face = "Face";

			public const string Body = "Body";

			public const string Hair = "Hair";

			public const string Hip = "Hip";

			public const string Neck = "Neck";

			public const string Acc = "Acc";
		}

		private class RendererBufferCacheTable
		{
			public RendererBufferCache[] RendererBufferCaches { get; private set; }

			public RendererBufferCache Face { get; private set; }

			public RendererBufferCache Body { get; private set; }

			public RendererBufferCache Hair { get; private set; }

			public RendererBufferCache Acc { get; private set; }

			public void Rebuild(global::UnityEngine.Renderer[] renderers)
			{
				RendererBufferCaches = new RendererBufferCache[renderers.Length];
				int num = renderers.Length;
				if (num < 1)
				{
					return;
				}
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Renderer renderer = renderers[(nint)num3];
					RendererBufferCache rendererBufferCache = new RendererBufferCache(renderer);
					RendererBufferCache[] array = RendererBufferCaches;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (rendererBufferCache != null)
					{
						object obj = rendererBufferCache;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num3] = rendererBufferCache;
					switch (renderer.gameObject.name)
					{
					case "Acc":
						Acc = rendererBufferCache;
						break;
					case "Hair":
						Hair = rendererBufferCache;
						break;
					case "Body":
						Body = rendererBufferCache;
						break;
					case "Face":
						Face = rendererBufferCache;
						break;
					}
					num = renderers.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}

			public void Release()
			{
				RendererBufferCache[] array = RendererBufferCaches;
				if (array == null)
				{
					return;
				}
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						array[(nint)num].Release();
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				RendererBufferCaches = null;
				Face?.Release();
				Body?.Release();
				Hair?.Release();
				Face = null;
				Body = null;
				Hair = null;
			}
		}

		private class RendererBufferCache
		{
			public global::UnityEngine.Renderer renderer { get; private set; }

			public MaterialData[] MaterialDatas { get; private set; }

			public RendererBufferCache(global::UnityEngine.Renderer r)
			{
				renderer = r;
				MaterialDatas = new MaterialData[r.sharedMaterials.Length];
				MaterialData[] array = MaterialDatas;
				long num = 4L;
				while (true)
				{
					if (num + -4L >= array.Length)
					{
						return;
					}
					MaterialData materialData = new MaterialData(r.sharedMaterials[(nint)(num + -4L)]);
					if (materialData != null)
					{
						object obj = materialData;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							break;
						}
					}
					array[(nint)(num + -4L)] = materialData;
					array = MaterialDatas;
					num++;
				}
				throw new global::System.ArrayTypeMismatchException();
			}

			[global::System.Diagnostics.ConditionalAttribute("SEKAI_DEBUG")]
			private void OverrideShader(global::UnityEngine.Material[] materials)
			{
				if (materials == null)
				{
					throw new global::System.NullReferenceException();
				}
			}

			[global::System.Diagnostics.ConditionalAttribute("SEKAI_DEBUG")]
			private void OverrideShader(global::UnityEngine.Material material)
			{
				if (!(material == null) && !(material.shader == null))
				{
					global::UnityEngine.Shader shader = LoadShader(material.shader.name);
					if (shader != null)
					{
						int renderQueue = material.renderQueue;
						material.shader = shader;
						material.renderQueue = renderQueue;
					}
				}
			}

			private static global::UnityEngine.Shader LoadShader(string shaderName)
			{
				global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find(shaderName);
				if (shader == null)
				{
					global::CP.LogUtility.LogError("アプリ内シェーダーのロードに失敗しました: shaderName=" + shaderName);
				}
				return shader;
			}

			public void Release()
			{
				renderer = null;
				MaterialData[] array = MaterialDatas;
				if (array == null)
				{
					return;
				}
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						array[(nint)num].Release();
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num++;
						num2++;
					}
					MaterialDatas = null;
				}
				else
				{
					MaterialDatas = null;
				}
			}

			public global::UnityEngine.Material[] GetFaceMaterials(global::UnityEngine.Material[] materials, int indexA, int indexB)
			{
				int num = materials.Length;
				if (num >= 1)
				{
					int num2 = 0;
					while (true)
					{
						if ((uint)indexA >> 31 << 31 == 0 && num > indexB && (uint)indexB >> 31 << 31 == 0 && num > indexA)
						{
							if ((uint)indexB >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)indexA >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Material material = materials[indexB];
							global::UnityEngine.Material material2 = materials[indexA];
							if (material is not null)
							{
								object obj = material;
								if (((!materials.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							materials[indexA] = material;
							if (material2 is not null)
							{
								object obj2 = material2;
								if (((!materials.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							materials[indexB] = material2;
						}
						num = materials.Length;
						if (num2 + 1 >= num)
						{
							break;
						}
						num2++;
					}
					return materials;
				}
				return materials;
			}
		}

		internal class MaterialData
		{
			public readonly CharacterMaterialType Type;

			public global::UnityEngine.Material SharedMaterial { get; private set; }

			public MaterialData(global::UnityEngine.Material material)
			{
				SharedMaterial = material;
				Type = SetMaterialType(material);
			}

			private CharacterMaterialType SetMaterialType(global::UnityEngine.Material material)
			{
				string text = material.name.ToLower();
				switch (text)
				{
				case "mtl_chr_00":
					return CharacterMaterialType.Face;
				case "mtl_chr_eye_00":
					return CharacterMaterialType.Eye;
				case "mtl_chr_eyebrow_00":
					return CharacterMaterialType.Eyebrow;
				case "mtl_chr_eyelash_00":
					return CharacterMaterialType.Eyelash;
				case "mtl_chr_ehl_00":
					return CharacterMaterialType.EyeHighlight;
				case "mtl_chr_hair_00":
					return CharacterMaterialType.Hair;
				default:
					if (global::System.Text.RegularExpressions.Regex.IsMatch(text, "mtl_bdy_[0-9]+"))
					{
						return CharacterMaterialType.Body;
					}
					return (!global::System.Text.RegularExpressions.Regex.IsMatch(text, "mtl_chr_acc_[0-9]+")) ? CharacterMaterialType.Other : CharacterMaterialType.Acc;
				}
			}

			public void Release()
			{
				SharedMaterial = null;
			}
		}

		public class BlendShapeIndexTable : global::Sekai.Rendering.IBlendShapeIndexTable
		{
			public int[] LeftEyeClose { get; }

			public int[] RightEyeClose { get; }

			public BlendShapeIndexTable(CharacterSettings settings, global::UnityEngine.Mesh mesh)
			{
				int[] array;
				if (mesh == null)
				{
					LeftEyeClose = new int[0];
					array = new int[0];
				}
				else
				{
					LeftEyeClose = (from data in settings.LeftCloseEyeBlendShapeNames
						select data.DeformerName + "." + data.TargetShapeName into name
						select mesh.GetBlendShapeIndex(name)).ToArray();
					array = (from data in settings.RightCloseEyeBlendShapeNames
						select data.DeformerName + "." + data.TargetShapeName into name
						select mesh.GetBlendShapeIndex(name)).ToArray();
				}
				RightEyeClose = array;
			}
		}

		public delegate void AnotherCharacterSetup(out global::UnityEngine.GameObject face, out global::UnityEngine.GameObject body, out global::UnityEngine.GameObject hair, out global::UnityEngine.GameObject hip, out global::UnityEngine.GameObject headJoint, out global::UnityEngine.Transform positionNote, out float characterHeight);

		private const string KeywordUseDitherAlpha = "USE_DITHER_ALPHA";

		private int forceUpdateSpringBoneFrame = 60;

		private ModelState _modelState;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::UTJ.SpringManager[] springManagers;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		public int formationId;

		private int _rendererFormationId;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.Color defaultSkinColor;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color shadow1SkinColor;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color shadow2SkinColor;

		private global::UnityEngine.Renderer[] renderers;

		private global::UnityEngine.Transform headTransform;

		private global::UnityEngine.Transform _directionalLightTransform;

		private global::Sekai.SekaiCharacterDirectionalLight _characterDirectionalLightData;

		private global::UnityEngine.Events.UnityAction characterAction;

		private bool isReflectionHidingPrev;

		public static float MusicTime
		{
			set
			{
				global::UnityEngine.Shader.SetGlobalFloat(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.GlobalEyeTime, value);
			}
		}

		public int CharacterDataId { get; private set; }

		public global::UnityEngine.SkinnedMeshRenderer FaceRenderer { get; set; }

		public global::UnityEngine.SkinnedMeshRenderer BodyRenderer { get; private set; }

		public global::System.Collections.Generic.List<global::UnityEngine.MeshRenderer> OptionalRenderers { get; } = new global::System.Collections.Generic.List<global::UnityEngine.MeshRenderer>();

		public global::System.Collections.Generic.List<string> AssetBundleNames { get; set; }

		public float DitherAlpha { get; private set; } = 1f;

		private const int STENCIL_FORMATION_ID_DEFAULT = -1;

		private int _stencilFormationId = -1;

		private readonly RendererBufferCacheTable rendererBufferTable = new RendererBufferCacheTable();

		private const string RANGE_LIMIT_KEYWORD = "_FACE_SHADOW_RANGE_LIMIT";

		private readonly int CharacterReflectionOffId = global::UnityEngine.Shader.PropertyToID("_CharacterReflectionOff");

		private readonly MaterialValidator materialValidator = new MaterialValidator();

		private global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState currentMeshOffState = global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState.None;

		public global::Sekai.UnitType UnitType { get; set; }

		public float DefaultHeelOffset { get; private set; }

		public int RendererFormationId => _rendererFormationId;

		public int FormationId => formationId;

		public int GameObjectHashCode => gameObject.GetHashCode();

		public float Height { get; private set; }

		public float HeelOffset { get; private set; }

		public global::UnityEngine.GameObject HeadJoint { get; private set; }

		public CharacterShadowController ShadowController { get; private set; }

		public global::UnityEngine.GameObject Face { get; private set; }

		public global::UnityEngine.GameObject Body { get; private set; }

		public global::UnityEngine.GameObject Hair { get; private set; }

		public global::UnityEngine.GameObject Hip { get; private set; }

		public global::UnityEngine.GameObject Neck { get; private set; }

		public global::UnityEngine.GameObject Acc { get; private set; }

		public bool HasCommonAccessory { get; private set; }

		public global::UnityEngine.Transform PositionNote { get; private set; }

		public global::UnityEngine.Transform HeadTransform
		{
			get
			{
				return headTransform;
			}
			set
			{
				headTransform = value;
			}
		}

		public bool IsReflectionHiding { get; private set; }

		public global::Sekai.Core.Live.OriginalSpringParams[] originalHipSpringParams { get; private set; }

		public global::Sekai.Core.Live.OriginalSpringParams[] originalNeckSpringParams { get; private set; }

		[global::NaughtyAttributes.ButtonAttribute("Refresh Stencil", global::NaughtyAttributes.EButtonEnableMode.Always)]
		private void RefreshStencil()
		{
			RebuildMaterialCache();
			SetupRenderQueueAndStencil(rendererBufferTable, _rendererFormationId);
		}

		public void SetupRenderQueueAndStencil()
		{
			RebuildMaterialCache();
			SetupRenderQueueAndStencil(rendererBufferTable, _rendererFormationId);
		}

		private void SetupMaterial(RendererBufferCacheTable bufferCacheTable, int formationId)
		{
			RendererBufferCache[] rendererBufferCaches = bufferCacheTable.RendererBufferCaches;
			if (rendererBufferCaches.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				foreach (global::UnityEngine.Material item in rendererBufferCaches[(nint)num].MaterialDatas.Select((MaterialData data) => data.SharedMaterial))
				{
					SetupRenderQueueAndStencil(bufferCacheTable, formationId);
				}
				if (num2 + 1 >= rendererBufferCaches.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void RebuildMaterialCache()
		{
			renderers = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>();
			rendererBufferTable.Rebuild(renderers);
		}

		private void SetupRenderQueueAndStencil(RendererBufferCacheTable bufferCacheTable, int formationId)
		{
			RendererBufferCache[] rendererBufferCaches = bufferCacheTable.RendererBufferCaches;
			if (rendererBufferCaches.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MaterialData[] materialDatas = rendererBufferCaches[(nint)num].MaterialDatas;
				if (materialDatas.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						SetStencil(materialDatas[(nint)num3], formationId);
						if (num3 + 1L >= materialDatas.Length)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= rendererBufferCaches.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void UpdateRenderQueueAndStencil(global::UnityEngine.Renderer renderer, MaterialData materialData, int formationId)
		{
			SetStencil(materialData, formationId);
		}

		private void OnDestroy()
		{
			rendererBufferTable.Release();
		}

		[global::System.Diagnostics.ConditionalAttribute("SEKAI_DEBUG")]
		private void ValidateMaterial(global::UnityEngine.Renderer renderer, global::UnityEngine.Material material)
		{
			materialValidator.Validate(renderer, material);
		}

		private void SetStencil(MaterialData materialData, int formationId)
		{
			int stencilFormationId = _stencilFormationId;
			CharacterMaterialType type = materialData.Type;
			global::UnityEngine.Material sharedMaterial = materialData.SharedMaterial;
			CharacterMaterialData characterMaterialData = CharacterStencilDataFactory.Create(type, (stencilFormationId < 0) ? formationId : stencilFormationId);
			sharedMaterial.renderQueue = (int)characterMaterialData.RenderQueue;
			SetBaseStencil(sharedMaterial, characterMaterialData.BaseStencil);
			SetOverlayStencil(sharedMaterial, characterMaterialData.OverlayStencil);
		}

		private static void SetBaseStencil(global::UnityEngine.Material material, CharacterStencilData data)
		{
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.Stencil, (int)data.StencilRef);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.ReadMask, (int)data.ReadMask);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.WriteMask, (int)data.WriteMask);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.StencilComp, (int)data.Comp);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.StencilOp, (int)data.Pass);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.StencilFail, (int)data.Fail);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.StencilZFail, (int)data.ZFail);
		}

		private static void SetOverlayStencil(global::UnityEngine.Material material, CharacterStencilData data)
		{
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.EyelashStencil, (int)data.StencilRef);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.EyelashReadMask, (int)data.ReadMask);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.EyelashWriteMask, (int)data.WriteMask);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.EyelashStencilComp, (int)data.Comp);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.EyelashStencilOp, (int)data.Pass);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.EyelashStencilFail, (int)data.Fail);
			material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.EyelashStencilZFail, (int)data.ZFail);
		}

		private void SetupCharacterSettings()
		{
			global::UnityEngine.SkinnedMeshRenderer component = Face.GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
			if (component == null)
			{
				global::UnityEngine.Debug.LogError("Face に SkinnedMeshRenerer がアタッチされていません", gameObject);
			}
			global::Sekai.Rendering.SekaiCharacterEye component2 = Face.GetComponent<global::Sekai.Rendering.SekaiCharacterEye>();
			if (component2 == null)
			{
				global::UnityEngine.Debug.LogError("Face に SekaiCharacterEye がアタッチされていません", gameObject);
			}
			if (component.sharedMesh == null)
			{
				global::UnityEngine.Debug.LogError("faceRendererのmeshがnullです");
			}
			if (component != null && component2 != null)
			{
				global::UnityEngine.Mesh sharedMesh = component.sharedMesh;
				CharacterSettings characterSettings = global::UnityEngine.Resources.Load<CharacterSettings>($"CharacterSettings/{CharacterDataId:D2}");
				if (characterSettings != null)
				{
					component2.Setup(new BlendShapeIndexTable(characterSettings, sharedMesh), (!global::Sekai.Live.Model.MusicVideoModel.IsExistInstance) ? global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.None : global::Sekai.Live.Model.MusicVideoModel.Instance.current3DType);
				}
				else
				{
					global::UnityEngine.Debug.LogError($"CharacterSettingsのロードに失敗しました。 characterId={CharacterDataId}", gameObject);
				}
			}
		}

		private void SetupHeadTransform()
		{
			headTransform = global::Sekai.Extensions.TransformExtensions.FindDeep(gameObject.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>().rootBone, "Head");
		}

		public void SetupHairShadow(bool useHairShadow)
		{
			global::Sekai.Rendering.SekaiCharacterHair componentInChildren = gameObject.GetComponentInChildren<global::Sekai.Rendering.SekaiCharacterHair>();
			if (componentInChildren == null)
			{
				global::UnityEngine.Debug.LogWarning("SekaiCharacterHairがアタッチされたHairオブジェクトが存在しません gameObject.name=" + gameObject.name);
				return;
			}
			if (headTransform != null)
			{
				componentInChildren.Setup(headTransform, useHairShadow);
			}
			if (!useHairShadow)
			{
				return;
			}
			global::System.Delegate obj = global::System.Delegate.Combine(characterAction, new global::UnityEngine.Events.UnityAction(componentInChildren.OnUpdate));
			if (obj is not null)
			{
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
				characterAction = obj as global::UnityEngine.Events.UnityAction;
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				characterAction = null;
			}
		}

		public void SetupShadowController()
		{
			ShadowController = CharacterShadowController.Create(this);
		}

		private void SetupEyeMaterialController()
		{
			global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController.Create(this);
		}

		private void SetupSkin(global::UnityEngine.Color defaultSkinColor, global::UnityEngine.Color shadow1SkinColor, global::UnityEngine.Color shadow2SkinColor)
		{
			this.defaultSkinColor = defaultSkinColor;
			this.shadow1SkinColor = shadow1SkinColor;
			this.shadow2SkinColor = shadow2SkinColor;
			UpdateSkinColor();
		}

		public void SetupSpringBone()
		{
			global::UTJ.SpringManager[] array = springManagers;
			if (array == null)
			{
				springManagers = gameObject.GetComponentsInChildren<global::UTJ.SpringManager>();
				array = springManagers;
			}
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UTJ.SpringManager springManager = array[(nint)num];
				springManager.FindSpringBones(includeInactive: true);
				global::UTJ.SpringBone[] springBones = springManager.springBones;
				if (springBones.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						springBones[(nint)num3].Initialize(springManager);
						if (num4 + 1 >= springBones.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				springManager.UpdateBoneIsAnimatedStates(new global::System.Collections.Generic.List<string>());
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupFaceShadowAction()
		{
			global::UnityEngine.Vector3 up = headTransform.up;
			float num2;
			float num3;
			if ((float)global::System.Math.Sqrt(up.x * up.x + up.z * up.z) > 1E-05f)
			{
				float num = -up.x / (float)global::System.Math.Sqrt(up.x * up.x + up.z * up.z);
				num2 = -up.z / (float)global::System.Math.Sqrt(up.x * up.x + up.z * up.z);
				num3 = num;
			}
			else
			{
				num3 = global::UnityEngine.Vector2.zero.x;
				num2 = global::UnityEngine.Vector2.zero.y;
			}
			global::UnityEngine.Vector3 vector = headTransform.rotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			global::UnityEngine.Vector3 forward = _directionalLightTransform.forward;
			float num5;
			float num6;
			if ((float)global::System.Math.Sqrt(forward.x * forward.x + forward.z * forward.z) > 1E-05f)
			{
				float num4 = forward.x / (float)global::System.Math.Sqrt(forward.x * forward.x + forward.z * forward.z);
				num5 = forward.z / (float)global::System.Math.Sqrt(forward.x * forward.x + forward.z * forward.z);
				num6 = num4;
			}
			else
			{
				num6 = global::UnityEngine.Vector2.zero.x;
				num5 = global::UnityEngine.Vector2.zero.y;
			}
			global::UnityEngine.Vector3 vector3 = _directionalLightTransform.rotation.eulerAngles;
			global::UnityEngine.Vector3 vector4 = vector3;
			foreach (global::UnityEngine.Material item in rendererBufferTable.Face.MaterialDatas.Select((MaterialData data) => data.SharedMaterial))
			{
				if (_characterDirectionalLightData.UseFaceShadowLimiter)
				{
					item.EnableKeyword("_FACE_SHADOW_RANGE_LIMIT");
				}
				else
				{
					item.DisableKeyword("_FACE_SHADOW_RANGE_LIMIT");
				}
				item.SetFloat(value: _characterDirectionalLightData.FaceShadowLimitRange, nameID: global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.RangeLimit);
				item.SetVector(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.SekaiCharacterHeadDotDirectionalLight, new global::UnityEngine.Vector4
				{
					x = num3 * num6 + num2 * num5,
					y = global::System.Math.Abs(global::System.Math.Abs(vector4.y - vector2.y) + -180f) / -180f + 1f
				});
			}
		}

		public void SetupHeelOffset()
		{
			global::UnityEngine.Transform transform = base.transform.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform x) => x.name == "PositionOffset");
			global::UnityEngine.Transform transform2 = base.transform.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform x) => x.name == "OffsetValue");
			if (transform != null && transform2 != null)
			{
				transform.localPosition = transform2.localPosition;
				HeelOffset = transform.localPosition.y;
			}
		}

		private void SetupAccessoryMaterial()
		{
			RendererBufferCache acc = rendererBufferTable.Acc;
			if (acc == null || acc.MaterialDatas.IsNullOrEmpty())
			{
				return;
			}
			MaterialData[] materialDatas = rendererBufferTable.Acc.MaterialDatas;
			if (materialDatas.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Material sharedMaterial = materialDatas[(nint)num].SharedMaterial;
				// SekaiMV: when costumes are picked in quick succession the accessory of the pick before can be destroyed
				// already; its material is then gone, the call below threw, and the model update stopped half way (the
				// costume screen kept showing the old state).
				if (sharedMaterial != null && sharedMaterial.HasFloat(global::Sekai.ShaderPropertyID.IS_ACCESSORY_ID))
				{
					sharedMaterial.SetFloat(global::Sekai.ShaderPropertyID.IS_ACCESSORY_ID, 1f);
				}
				if (num2 + 1 >= materialDatas.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void OverrideRendererFormationId(int rendererFormationId, int stencilFormationId)
		{
			RendererBufferCache[] rendererBufferCaches = rendererBufferTable.RendererBufferCaches;
			if (rendererBufferCaches.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MaterialData[] materialDatas = rendererBufferCaches[(nint)num].MaterialDatas;
				if (materialDatas.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						MaterialData materialData = materialDatas[(nint)num3];
						_rendererFormationId = rendererFormationId;
						_stencilFormationId = stencilFormationId;
						UpdateFormation(null, materialData);
						if (num3 + 1L >= materialDatas.Length)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= rendererBufferCaches.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetupFormation(int formationId)
		{
			this.formationId = formationId;
			_rendererFormationId = formationId;
			UpdateFormation();
		}

		private void SetupDitherTexture(global::UnityEngine.Renderer[] targetRenderers)
		{
			if (targetRenderers == null || targetRenderers.Length == 0)
			{
				return;
			}
			global::UnityEngine.Texture2D value = global::UnityEngine.Resources.Load<global::UnityEngine.Texture2D>("Core/VirtualLive/Avatar/BayerMatrix");
			if (targetRenderers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Material[] sharedMaterials = targetRenderers[(nint)num].sharedMaterials;
				if (sharedMaterials.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						sharedMaterials[(nint)num3].SetTexture(global::Sekai.ShaderPropertyID.DITHER_TEX_ID, value);
						if (num4 + 1 >= sharedMaterials.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				if (num2 + 1 >= targetRenderers.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void ValidateAnimator()
		{
			global::UnityEngine.Animator animator = gameObject.GetComponent<global::UnityEngine.Animator>();
			if (animator == null)
			{
				animator = gameObject.GetComponentInChildren<global::UnityEngine.Animator>();
			}
			ValidateAnimator(animator);
		}

		private void ValidateAnimator(global::UnityEngine.Animator animator)
		{
			if (animator != null && animator.cullingMode != global::UnityEngine.AnimatorCullingMode.AlwaysAnimate)
			{
				animator.cullingMode = global::UnityEngine.AnimatorCullingMode.AlwaysAnimate;
			}
		}

		public void Setup(int characterId, global::Sekai.Live.CharacterSetupSignals signals, float height, global::Sekai.Scripts.Live.Common.CharacterLightData lightData, global::UnityEngine.Color[] skinColors, AnotherCharacterSetup anotherCharacterSetup = null)
		{
			CharacterDataId = characterId;
			name = "CharacterModel";
			if (anotherCharacterSetup != null)
			{
				anotherCharacterSetup(out var face, out var body, out var hair, out var hip, out var headJoint, out var positionNote, out var characterHeight);
				Face = face;
				Body = body;
				Hair = hair;
				Hip = hip;
				HeadJoint = headJoint;
				PositionNote = positionNote;
				global::UnityEngine.Transform transform = PositionNote;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				float x = global::UnityEngine.Vector3.one.x;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = characterHeight * x,
					y = characterHeight * y,
					z = characterHeight * z
				};
				Height = characterHeight;
				headTransform = headJoint.transform;
				BodyRenderer = body.GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
				return;
			}
			global::UnityEngine.Transform transform2 = base.transform.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform transform6) => transform6.name == "Position");
			if (transform2 is null)
			{
				transform2 = base.transform;
			}
			PositionNote = transform2;
			global::UnityEngine.Transform transform3 = PositionNote;
			float y2 = global::UnityEngine.Vector3.one.y;
			float z2 = global::UnityEngine.Vector3.one.z;
			float x2 = global::UnityEngine.Vector3.one.x;
			transform3.localScale = new global::UnityEngine.Vector3
			{
				x = x2 * height,
				y = y2 * height,
				z = z2 * height
			};
			Height = height;
			if (signals.isHeelOffset)
			{
				SetupHeelOffset();
			}
			renderers = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>();
			Face = gameObject.FindChildByName("Face")?.gameObject;
			Body = gameObject.FindChildByName("Body")?.gameObject;
			Hair = gameObject.FindChildByName("Hair")?.gameObject;
			Hip = gameObject.FindChildByName("Hip")?.gameObject;
			Neck = gameObject.FindChildByName("Neck")?.gameObject;
			Acc = gameObject.FindChildByName("Acc")?.gameObject;
			HasCommonAccessory = Acc != null && !Acc.transform.parent.name.Contains("Character");
			ValidateAnimator();
			RebuildMaterialCache();
			SetupRenderQueueAndStencil(rendererBufferTable, _rendererFormationId);
			if (lightData != null)
			{
				_directionalLightTransform = lightData.DirectionalLight.transform;
				_characterDirectionalLightData = lightData.DirectionalLight.CharacterDirectionalLightData;
			}
			if (_directionalLightTransform != null && _characterDirectionalLightData != null && characterAction == null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(null, new global::UnityEngine.Events.UnityAction(SetupFaceShadowAction));
				if (obj is not null)
				{
					if (!(obj is global::UnityEngine.Events.UnityAction))
					{
						throw new global::System.InvalidCastException();
					}
					characterAction = obj as global::UnityEngine.Events.UnityAction;
					if (!(obj is global::UnityEngine.Events.UnityAction))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					characterAction = null;
				}
			}
			SetupCharacterSettings();
			UpdateReflection();
			SetupDitherTexture(renderers);
			SetupHeadTransform();
			global::UnityEngine.Transform transform4 = base.transform.Find("Body");
			if ((bool)transform4)
			{
				global::UnityEngine.SkinnedMeshRenderer component = transform4.GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
				if ((bool)component)
				{
					global::UnityEngine.Transform transform5 = global::System.Array.Find(component.bones, (global::UnityEngine.Transform p) => p.name == "Head");
					HeadJoint = ((!(transform5 == null)) ? transform5.gameObject : null);
				}
				BodyRenderer = component;
			}
			// SekaiMV: some bodies do not use the head bone themselves (cos01003, cos01084): take it from the skeleton.
			if (HeadJoint == null && headTransform != null) HeadJoint = headTransform.gameObject;
			SetupSpringBone();
			forceUpdateSpringBoneFrame = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("force_update_spring_bone_frame_count", forceUpdateSpringBoneFrame);
			SetupAccessoryMaterial();
			if (!skinColors.IsNullOrEmpty())
			{
				int num = skinColors.Length;
				switch (num)
				{
				case 0:
					throw new global::System.IndexOutOfRangeException();
				case 1:
					throw new global::System.IndexOutOfRangeException();
				}
				if (2u >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				SetupSkin(skinColors[0], skinColors[1], skinColors[2]);
			}
			SetupEyeMaterialController();
		}

		public void GachaModelSetup(int characterId, float height, global::Sekai.Scripts.Live.Common.CharacterLightData lightData, global::UnityEngine.Color[] skinColors)
		{
			CharacterDataId = characterId;
			global::UnityEngine.Transform transform = base.transform.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform transform3) => transform3.name == "Position");
			if (transform is null)
			{
				transform = base.transform;
			}
			PositionNote = transform;
			global::UnityEngine.Transform transform2 = PositionNote;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			transform2.localScale = new global::UnityEngine.Vector3
			{
				x = x * height,
				y = y * height,
				z = z * height
			};
			Height = height;
			renderers = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>();
			Face = gameObject.FindChildByName("Face")?.gameObject;
			Body = gameObject.FindChildByName("Body")?.gameObject;
			Hair = gameObject.FindChildByName("Hair")?.gameObject;
			Hip = gameObject.FindChildByName("Hip")?.gameObject;
			Neck = gameObject.FindChildByName("Neck")?.gameObject;
			SetupRenderQueueAndStencil(rendererBufferTable, _rendererFormationId);
			if (lightData != null)
			{
				_directionalLightTransform = lightData.DirectionalLight.transform;
				_characterDirectionalLightData = lightData.DirectionalLight.CharacterDirectionalLightData;
			}
			if (_directionalLightTransform != null && _characterDirectionalLightData != null && characterAction == null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(null, new global::UnityEngine.Events.UnityAction(SetupFaceShadowAction));
				if (obj is not null)
				{
					if (!(obj is global::UnityEngine.Events.UnityAction))
					{
						throw new global::System.InvalidCastException();
					}
					characterAction = obj as global::UnityEngine.Events.UnityAction;
					if (!(obj is global::UnityEngine.Events.UnityAction))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					characterAction = null;
				}
			}
			SetupCharacterSettings();
			UpdateReflection();
			SetupDitherTexture(renderers);
			SetupHeadTransform();
			if (!skinColors.IsNullOrEmpty())
			{
				int num = skinColors.Length;
				switch (num)
				{
				case 0:
					throw new global::System.IndexOutOfRangeException();
				case 1:
					throw new global::System.IndexOutOfRangeException();
				}
				if (2u >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				SetupSkin(skinColors[0], skinColors[1], skinColors[2]);
			}
			name = "CharacterModel";
		}

		public void SetupOriginalSpringParams(bool useSpringBoneController)
		{
			if (useSpringBoneController)
			{
				originalHipSpringParams = GetInitSpringParams(Hip);
				originalNeckSpringParams = GetInitSpringParams(Neck);
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.Core.Live.OriginalSpringParams[] GetInitSpringParams(global::UnityEngine.GameObject ownerGameObject)
		{
			global::Sekai.Core.Live.OriginalSpringParams[] array;
			if (ownerGameObject == null)
			{
				array = null;
			}
			else
			{
				global::UTJ.SpringManager component = ownerGameObject.GetComponent<global::UTJ.SpringManager>();
				if (component == null)
				{
					return null;
				}
				global::UTJ.SpringBone[] springBones = component.springBones;
				if (springBones != null)
				{
					array = new global::Sekai.Core.Live.OriginalSpringParams[springBones.Length];
					if (springBones.Length < 1)
					{
						return array;
					}
					long num = 0L;
					while (true)
					{
						global::UTJ.SpringBone springBone = springBones[(nint)num];
						if (!(springBone == null))
						{
							if (springBone is null)
							{
								throw new global::System.NullReferenceException();
							}
							if ((uint)num >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float stiffnessForce = springBone.stiffnessForce;
							float dragForce = springBone.dragForce;
							float windInfluence = springBone.windInfluence;
							array[(nint)num] = new global::Sekai.Core.Live.OriginalSpringParams
							{
								Stiffness = stiffnessForce,
								Drag = dragForce,
								Wind = windInfluence
							};
						}
						if (num + 1L >= springBones.Length)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					array = null;
				}
			}
			return array;
		}

		public void UnloadAssetBundles()
		{
			if (AssetBundleNames.IsNullOrEmpty())
			{
				return;
			}
			foreach (string item in AssetBundleNames)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(item, unloadLoadedAssets: true);
			}
		}

		public void DisposeSpringManagers()
		{
			springManagers = null;
		}

		private void UpdateSkinColor()
		{
			if (rendererBufferTable.RendererBufferCaches.IsNullOrEmpty())
			{
				return;
			}
			RendererBufferCache[] rendererBufferCaches = rendererBufferTable.RendererBufferCaches;
			if (rendererBufferCaches.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				foreach (global::UnityEngine.Material item in rendererBufferCaches[(nint)num].MaterialDatas.Select((MaterialData data) => data.SharedMaterial))
				{
					item.SetColor(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.DefaultSkinColor, defaultSkinColor);
					item.SetColor(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.Shadow1SkinColor, shadow1SkinColor);
					item.SetColor(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.Shadow2SkinColor, shadow2SkinColor);
				}
				if (num2 + 1 >= rendererBufferCaches.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void UpdateFormation()
		{
			if (rendererBufferTable.RendererBufferCaches.IsNullOrEmpty())
			{
				return;
			}
			RendererBufferCache[] rendererBufferCaches = rendererBufferTable.RendererBufferCaches;
			if (rendererBufferCaches.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					using (global::System.Collections.Generic.IEnumerator<global::UnityEngine.Material> enumerator = rendererBufferCaches[(nint)num].MaterialDatas.Select((MaterialData data) => data.SharedMaterial).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.SetInt(global::Sekai.ShaderPropertyID.CHARACTER_ID, _rendererFormationId);
						}
					}
					if (num2 + 1 >= rendererBufferCaches.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			SetupRenderQueueAndStencil(rendererBufferTable, _rendererFormationId);
		}

		private void UpdateFormation(global::UnityEngine.Renderer renderer, MaterialData materialData)
		{
			materialData.SharedMaterial.SetInt(global::Sekai.ShaderPropertyID.CHARACTER_ID, _rendererFormationId);
			SetStencil(materialData, _rendererFormationId);
		}

		public void UpdateDitherAlpha(float ditherAlpha)
		{
			global::UnityEngine.Renderer[] array = renderers;
			DitherAlpha = ditherAlpha;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				global::UnityEngine.Material[] sharedMaterials = array[(nint)num2].sharedMaterials;
				if (sharedMaterials.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						global::UnityEngine.Material material = sharedMaterials[(nint)num3];
						if (!(DitherAlpha >= 0.99f))
						{
							material.EnableKeyword("USE_DITHER_ALPHA");
							material.SetFloat(value: DitherAlpha, nameID: global::Sekai.ShaderPropertyID.DITHER_ALPHA_ID);
						}
						else
						{
							material.DisableKeyword("USE_DITHER_ALPHA");
						}
						if (num4 + 1 >= sharedMaterials.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				array = renderers;
				num2 = (uint)(num + 1);
				num++;
			}
			if (ShadowController != null)
			{
				ShadowController.UpdateShadowDitherAlpha(ditherAlpha);
			}
		}

		public void CalmDownSpringBone()
		{
			if (global::CP.GameObjectUtility.IsNull(gameObject))
			{
				return;
			}
			global::UTJ.SpringManager[] array = springManagers;
			if (array == null)
			{
				springManagers = gameObject.GetComponentsInChildren<global::UTJ.SpringManager>();
				array = springManagers;
			}
			if (global::CP.GameObjectUtility.IsNull(array))
			{
				return;
			}
			global::UTJ.SpringManager[] array2 = springManagers;
			if (array2.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UTJ.SpringManager springManager = array2[(nint)num];
				springManager.FindSpringBones(includeInactive: true);
				springManager.UpdateForceProviders();
				if (forceUpdateSpringBoneFrame >= 1)
				{
					int num3 = 0;
					while (true)
					{
						springManager.UpdateDynamics();
						if (num3 + 1 >= forceUpdateSpringBoneFrame)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= array2.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void PauseSpringBone(bool isPaused)
		{
			global::UTJ.SpringManager[] array = springManagers;
			if (array == null)
			{
				springManagers = gameObject.GetComponentsInChildren<global::UTJ.SpringManager>();
				array = springManagers;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if (num == num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num3].isPaused = isPaused;
				if (num == num2 + 1)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetShadowController()
		{
			ShadowController = transform.GetComponentInChildren<CharacterShadowController>();
			ShadowController.ReSetup(this);
		}

		public void UpdateReflection()
		{
			if (renderers == null)
			{
				return;
			}
			RendererBufferCache[] rendererBufferCaches = rendererBufferTable.RendererBufferCaches;
			if (rendererBufferCaches.Length >= 1)
			{
				bool flag = IsReflectionHiding;
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					foreach (global::UnityEngine.Material item in rendererBufferCaches[(nint)num].MaterialDatas.Select((MaterialData data) => data.SharedMaterial))
					{
						item.SetInt(CharacterReflectionOffId, flag ? 1 : 0);
					}
					if (num2 + 1 >= rendererBufferCaches.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (IsReflectionHiding)
			{
				SekaiCharacterReflectionOffSettings.RegisterCharacterReflectionOff(this);
			}
			else
			{
				SekaiCharacterReflectionOffSettings.UnregisterCharacterReflectionOff(this);
			}
			isReflectionHidingPrev = IsReflectionHiding;
		}

		private void UpdateEyelashData()
		{
			if (headTransform == null || rendererBufferTable.Face == null)
			{
				return;
			}
			global::UnityEngine.Vector3 forward = headTransform.forward;
			foreach (global::UnityEngine.Material item in rendererBufferTable.Face.MaterialDatas.Select((MaterialData data) => data.SharedMaterial))
			{
				item.SetVector(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.FaceFront, new global::UnityEngine.Vector4
				{
					x = forward.x,
					y = forward.y,
					z = forward.z
				});
			}
		}

		public bool IsAnyRendererVisible()
		{
			global::UnityEngine.Renderer[] array = renderers;
			int num = array.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			int num2 = 0;
			long num3 = 0L;
			int num4;
			while (true)
			{
				if (array[(nint)num3].isVisible)
				{
					return result;
				}
				num4 = array.Length;
				if (num2 + 1 >= num4)
				{
					break;
				}
				ulong num5 = (uint)(num2 + 1);
				int num6 = num2 + 1;
				result = num2 + 1 < num4;
				num2 = num6;
				num3 = (long)num5;
			}
			return num2 + 1 < num4;
		}

		private void UpdateCharacterMaterialParameters()
		{
			if (rendererBufferTable == null || _characterDirectionalLightData == null)
			{
				return;
			}
			RendererBufferCache[] rendererBufferCaches = rendererBufferTable.RendererBufferCaches;
			if (rendererBufferCaches.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				foreach (global::UnityEngine.Material item in rendererBufferCaches[(nint)num].MaterialDatas.Select((MaterialData data) => data.SharedMaterial))
				{
					UpdateShadowParameters(item);
					UpdateHsvcParameters(item);
				}
				if (num2 + 1 >= rendererBufferCaches.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void UpdateShadowParameters(global::UnityEngine.Material material)
		{
			material.SetFloat(value: _characterDirectionalLightData.ShadowTexWeight, nameID: global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.ShadowTexWeight);
			float value;
			int shadowWidth;
			if (_characterDirectionalLightData.UseShadowFade)
			{
				material.SetInt(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.FadeMode, (int)_characterDirectionalLightData.Fade);
				value = _characterDirectionalLightData.ShadowWidth;
				shadowWidth = global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.ShadowWidth;
			}
			else
			{
				shadowWidth = global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.ShadowWidth;
				value = 0f;
			}
			material.SetFloat(shadowWidth, value);
		}

		private void UpdateHsvcParameters(global::UnityEngine.Material material)
		{
			global::Sekai.SekaiCharacterDirectionalLight characterDirectionalLightData = _characterDirectionalLightData;
			float value;
			int contrast;
			if (characterDirectionalLightData.UseHsvControl)
			{
				float hue = characterDirectionalLightData.Hue;
				float sine = default;
				float cosine = default;
				global::ReSekai.Decompiler.NativeImports.sincosf(hue * (float)3.141592653589793 + hue * (float)3.141592653589793, ref sine, ref cosine);
				material.SetFloat(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.HueSinAngle, sine);
				material.SetFloat(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.HueCosAngle, cosine);
				material.SetFloat(value: _characterDirectionalLightData.Saturation, nameID: global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.Saturation);
				material.SetFloat(value: _characterDirectionalLightData.Value, nameID: global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.Value);
				value = _characterDirectionalLightData.Contrast;
				contrast = global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.Contrast;
			}
			else
			{
				material.SetFloat(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.HueSinAngle, 0f);
				material.SetFloat(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.HueCosAngle, 1f);
				material.SetFloat(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.Saturation, 0.5f);
				material.SetFloat(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.Value, 0.5f);
				contrast = global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.Contrast;
				value = 0.5f;
			}
			material.SetFloat(contrast, value);
		}

		public void UpdateModelState(ModelState modelState)
		{
			_modelState = modelState;
		}

		public void SetPositionOffsetNoteY(float heelOffset)
		{
			global::UnityEngine.Transform transform = base.transform.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform x) => x.name == "PositionOffset");
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = heelOffset,
				z = localPosition.z
			};
			HeelOffset = heelOffset;
		}

		public void SetReflectionOff(bool useAnyClip)
		{
			bool flag = isReflectionHidingPrev;
			IsReflectionHiding = useAnyClip;
			bool flag2;
			if (flag == useAnyClip)
			{
				flag2 = useAnyClip;
			}
			else
			{
				UpdateReflection();
				flag2 = IsReflectionHiding;
			}
			isReflectionHidingPrev = flag2;
		}

		public void UpdatePosition(global::UnityEngine.Vector3 position)
		{
			transform.position = position;
		}

		public void UpdateMeshView(bool isVisible)
		{
			RendererBufferCache[] rendererBufferCaches = rendererBufferTable.RendererBufferCaches;
			if (rendererBufferCaches == null)
			{
				return;
			}
			if (rendererBufferCaches.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					rendererBufferCaches[(nint)num].renderer.enabled = isVisible;
					if (num2 + 1 >= rendererBufferCaches.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			if (ShadowController != null)
			{
				ShadowController.SetDrawEnable(isVisible);
			}
		}

		public void UpdateMeshView(global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState meshOffState)
		{
			RendererBufferCacheTable rendererBufferCacheTable = rendererBufferTable;
			RendererBufferCache[] rendererBufferCaches = rendererBufferCacheTable.RendererBufferCaches;
			if (rendererBufferCaches == null || currentMeshOffState == meshOffState)
			{
				return;
			}
			if ((uint)meshOffState <= 4u)
			{
				switch (meshOffState)
				{
				case global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState.None:
					if (rendererBufferCaches.Length >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							rendererBufferCaches[(nint)num3].renderer.enabled = true;
							if (num4 + 1 >= rendererBufferCaches.Length)
							{
								break;
							}
							num3++;
							num4++;
						}
					}
					goto IL_01e0;
				case global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState.HairHide:
					rendererBufferCacheTable.Hair.renderer.enabled = false;
					goto IL_01e0;
				case global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState.FaceHide:
					rendererBufferCacheTable.Face.renderer.enabled = false;
					goto IL_01e0;
				case global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState.BodyHide:
					rendererBufferCacheTable.Body.renderer.enabled = false;
					break;
				default:
					{
						if (rendererBufferCaches.Length < 1)
						{
							break;
						}
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							rendererBufferCaches[(nint)num].renderer.enabled = false;
							if (num2 + 1 >= rendererBufferCaches.Length)
							{
								break;
							}
							num++;
							num2++;
						}
						break;
					}
					IL_01e0:
					if (!(ShadowController != null))
					{
						currentMeshOffState = meshOffState;
						return;
					}
					ShadowController.SetDrawEnable(enable: true);
					currentMeshOffState = meshOffState;
					return;
				}
				if (!(ShadowController != null))
				{
					currentMeshOffState = meshOffState;
					return;
				}
				ShadowController.SetDrawEnable(enable: false);
				currentMeshOffState = meshOffState;
			}
			else
			{
				currentMeshOffState = meshOffState;
			}
		}

		public void UpdateMeshViewTimeline(global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState meshOffState)
		{
			if (_modelState == ModelState.Normal && rendererBufferTable.RendererBufferCaches != null && currentMeshOffState != meshOffState)
			{
				UpdateMeshView(meshOffState);
			}
		}

		public void UpdateMeshViewCutIn(global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState meshOffState)
		{
			if (_modelState == ModelState.Suppressing && rendererBufferTable.RendererBufferCaches != null && currentMeshOffState != meshOffState)
			{
				UpdateMeshView(meshOffState);
			}
		}

		public void UpdateInSubCameraAssetHiddenLayer(global::Sekai.Core.Live.DisplayCameraLayerKinds displayCameraLayerKind)
		{
			global::Sekai.Core.Live.ObjectDisplayCameraLayerUtility.SetLayer(displayCameraLayerKind, gameObject);
		}

		public void UpdateReflectionColorBlend(global::Sekai.Core.Live.ReflectionBlendMode mode, global::UnityEngine.Color color)
		{
			RendererBufferCache[] rendererBufferCaches = rendererBufferTable.RendererBufferCaches;
			if (rendererBufferCaches.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MaterialData[] materialDatas = rendererBufferCaches[(nint)num].MaterialDatas;
				if (materialDatas.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						global::UnityEngine.Material sharedMaterial = materialDatas[(nint)num3].SharedMaterial;
						int value;
						int value2;
						int value3;
						if (sharedMaterial.GetShaderPassEnabled("Character-Caster"))
						{
							int num5 = ((sharedMaterial.HasProperty(ReflectionColorBlendShaderPropertyId.ReflectionCasterSrcBlendId) && sharedMaterial.HasProperty(ReflectionColorBlendShaderPropertyId.ReflectionCasterDstBlendId)) ? 1 : 0);
							if (((sharedMaterial.HasProperty(ReflectionColorBlendShaderPropertyId.StencilPassOperationId) ? 1 : 0) & num5) != 0 && sharedMaterial.HasProperty(ReflectionColorBlendShaderPropertyId.ReflectionBlendColorId) && sharedMaterial.HasProperty(ReflectionColorBlendShaderPropertyId.BlendModeId))
							{
								sharedMaterial.SetInt(ReflectionColorBlendShaderPropertyId.BlendModeId, (int)mode);
								if ((uint)mode <= 3u)
								{
									switch (mode)
									{
									case global::Sekai.Core.Live.ReflectionBlendMode.Multiplication:
										value = 2;
										value2 = 0;
										goto IL_02d2;
									case global::Sekai.Core.Live.ReflectionBlendMode.Additive:
										value3 = 1;
										value = 1;
										value2 = 1;
										goto IL_0302;
									case global::Sekai.Core.Live.ReflectionBlendMode.Normal:
										{
											value = 5;
											value2 = 10;
											goto IL_02d2;
										}
										IL_02d2:
										value3 = 1;
										goto IL_0302;
									}
								}
								value3 = 0;
								value = 1;
								value2 = 10;
								goto IL_0302;
							}
						}
						IL_0370:
						if (num4 + 1 >= materialDatas.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
						continue;
						IL_0302:
						sharedMaterial.SetInt(ReflectionColorBlendShaderPropertyId.StencilPassOperationId, value3);
						sharedMaterial.SetInt(ReflectionColorBlendShaderPropertyId.ReflectionCasterSrcBlendId, value);
						sharedMaterial.SetInt(ReflectionColorBlendShaderPropertyId.ReflectionCasterDstBlendId, value2);
						sharedMaterial.SetColor(ReflectionColorBlendShaderPropertyId.ReflectionBlendColorId, color);
						goto IL_0370;
					}
				}
				if (num2 + 1 >= rendererBufferCaches.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UpdateAmbientColor(global::Sekai.Core.Live.CharacterPartsAmbientLightClip.BlendMode mode, bool[] flags, global::UnityEngine.Color color)
		{
			RendererBufferCacheTable rendererBufferCacheTable = rendererBufferTable;
			RendererBufferCache face = rendererBufferCacheTable.Face;
			if (face != null)
			{
				UpdateAmbientColor(mode, face.MaterialDatas, flags, color);
				rendererBufferCacheTable = rendererBufferTable;
			}
			RendererBufferCache body = rendererBufferCacheTable.Body;
			if (body != null)
			{
				UpdateAmbientColor(mode, body.MaterialDatas, flags, color);
				rendererBufferCacheTable = rendererBufferTable;
			}
			RendererBufferCache hair = rendererBufferCacheTable.Hair;
			if (hair != null)
			{
				UpdateAmbientColor(mode, hair.MaterialDatas, flags, color);
				rendererBufferCacheTable = rendererBufferTable;
			}
			RendererBufferCache acc = rendererBufferCacheTable.Acc;
			if (acc != null)
			{
				UpdateAmbientColor(mode, acc.MaterialDatas, flags, color);
			}
		}

		private void UpdateAmbientColor(global::Sekai.Core.Live.CharacterPartsAmbientLightClip.BlendMode mode, MaterialData[] materialDatas, bool[] flags, global::UnityEngine.Color color)
		{
			if (materialDatas.Length < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				bool flag = IsAmbientActive(materialDatas, flags, num);
				MaterialData materialData = materialDatas[(nint)num2];
				float r;
				float g;
				float b;
				float a;
				if (!flag)
				{
					r = 1f;
					g = 1f;
					b = 1f;
					a = 1f;
				}
				else
				{
					float r2 = color.r;
					float g2 = color.g;
					float b2 = color.b;
					a = (float)mode;
					b = b2;
					g = g2;
					r = r2;
				}
				materialData.SharedMaterial.SetColor(global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.AdditionalAmbientColor, new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				});
				if (num + 1 >= materialDatas.Length)
				{
					break;
				}
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private static bool IsAmbientActive(MaterialData[] materialDatas, bool[] flags, int materialIndex)
		{
			MaterialData materialData = materialDatas[materialIndex];
			if (flags == null)
			{
				throw new global::System.NullReferenceException();
			}
			CharacterMaterialType type = materialData.Type;
			if ((uint)type >> 31 << 31 == 0 && (int)type < flags.Length)
			{
				return flags[(int)type];
			}
			global::CP.LogUtility.LogError($"materialDatas[{materialIndex}].Type が不正な値です : typeIndex={(int)type}");
			return true;
		}

		private void UpdateAmbientColor(MaterialData[] materialDatas, bool[] flags, global::UnityEngine.Color color)
		{
			if (materialDatas.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MaterialData materialData = materialDatas[(nint)num];
				bool flag = flags[(int)materialData.Type];
				global::UnityEngine.Material sharedMaterial = materialData.SharedMaterial;
				int additionalAmbientColor = global::Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.AdditionalAmbientColor;
				float a;
				float b2;
				float g2;
				float r2;
				if (flag)
				{
					float r = color.r;
					float g = color.g;
					float b = color.b;
					a = color.a;
					b2 = b;
					g2 = g;
					r2 = r;
				}
				else
				{
					r2 = 1f;
					g2 = 1f;
					b2 = 1f;
					a = 1f;
				}
				sharedMaterial.SetColor(additionalAmbientColor, new global::UnityEngine.Color
				{
					r = r2,
					g = g2,
					b = b2,
					a = a
				});
				if (num2 + 1 >= materialDatas.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void Update()
		{
			UpdateEyelashData();
			UpdateCharacterMaterialParameters();
			characterAction?.Invoke();
		}
	}
}
