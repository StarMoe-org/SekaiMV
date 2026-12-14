using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Text;
using Sekai.Core;

using Sekai.Core.VirtualLive;
using Sekai.Rendering.Setup3DUtility;
using Sekai.Scripts.Live.Common;

using UTJ;
using UnityEngine;
using UnityEngine.Animations;

namespace Sekai.Live
{
	public static class ModelUtility
	{
		private class CombinedTextureInfo
		{
			public readonly int id;

			public readonly global::UnityEngine.Texture2D texture;

			public readonly global::UnityEngine.Vector4[] offsets;

			public readonly global::UnityEngine.Vector2[] scales;

			public CombinedTextureInfo(int id, global::UnityEngine.Texture2D texture, global::UnityEngine.Vector4[] offsets, global::UnityEngine.Vector2[] scales)
			{
				this.id = id;
				this.texture = texture;
				this.offsets = offsets;
				this.scales = scales;
			}
		}

		private static readonly int[] ignore = new int[6] { 5, 6, 7, 10, 15, 16 };

		private static readonly int[] drums;

		public static CharacterModelPartsGroup CreateCharacterModelPartsGroup(global::Sekai.LiveCharacterModelData characterModelData, global::Sekai.Core.CharacterInfo characterInfo, bool disposeAssetBundle = false)
		{
			global::Sekai.MasterCostume3DModel accessoryCostumeModel = characterModelData.AccessoryCostumeModel;
			global::Sekai.HeadCostume3dAssetbundleType headCostume3dAssetbundleType = accessoryCostumeModel.HeadCostume3dAssetbundleType;
			string assetbundleName;
			if (headCostume3dAssetbundleType == global::Sekai.HeadCostume3dAssetbundleType.head_and_hair)
			{
				assetbundleName = accessoryCostumeModel.assetbundleName;
				headCostume3dAssetbundleType = global::Sekai.HeadCostume3dAssetbundleType.head_and_hair;
			}
			else
			{
				assetbundleName = characterModelData.HairCostumeModel.assetbundleName;
			}
			string text = global::Sekai.AssetBundleNames.GetLiveCharacterFaceModelName(assetbundleName, headCostume3dAssetbundleType);
			if (characterInfo.FaceModelType != global::Sekai.Core.FaceModelType.Normal)
			{
				string text2 = text + "_" + characterInfo.FaceModelType.ToString().ToLower();
				text = ((!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2)) ? text : text2);
			}
			string assetbundleName2 = characterModelData.BodyCostumeModel.assetbundleName;
			string liveCharacterBodyModelName = global::Sekai.AssetBundleNames.GetLiveCharacterBodyModelName(characterModelData.Character, assetbundleName2);
			string bodyColorAssetName = ((!string.IsNullOrEmpty(characterModelData.BodyCostumeModel.colorAssetbundleName)) ? global::Sekai.AssetBundleNames.GetLiveCharacterColorTextureName(characterModelData.Character, assetbundleName2, characterModelData.BodyCostumeModel.colorAssetbundleName) : "");
			global::Sekai.MasterCostume3DModel accessoryCostumeModel2 = characterModelData.AccessoryCostumeModel;
			string accessoryColorAssetName;
			string accessoryAssetName;
			bool donorHasDedicatedHead = characterModelData.HairSwap != null && characterModelData.HairSwap.IsActive && characterModelData.HairSwap.HasDedicatedHead;
			if (!donorHasDedicatedHead && accessoryCostumeModel2.HeadCostume3dAssetbundleType != global::Sekai.HeadCostume3dAssetbundleType.head_and_hair)
			{
				string assetbundleName3 = accessoryCostumeModel2.assetbundleName;
				if (string.IsNullOrEmpty(assetbundleName3))
				{
					accessoryColorAssetName = "";
					accessoryAssetName = "";
				}
				else
				{
					accessoryAssetName = global::Sekai.AssetBundleNames.GetLiveHeadOptionalModelName(characterModelData.AccessoryCostumeModel.assetbundleName);
					string colorAssetbundleName = characterModelData.AccessoryCostumeModel.colorAssetbundleName;
					accessoryColorAssetName = ((!string.IsNullOrEmpty(colorAssetbundleName)) ? global::Sekai.AssetBundleNames.GetLiveHeadOptionalColorTextureName(assetbundleName3, colorAssetbundleName) : "");
				}
			}
			else
			{
				accessoryColorAssetName = "";
				accessoryAssetName = "";
			}
			CharacterModelPartsGroup partsGroup = CreateCharacterModelPartsGroup(text, liveCharacterBodyModelName, characterInfo.PrefabType, bodyColorAssetName, accessoryAssetName, accessoryColorAssetName, disposeAssetBundle);
			if (characterModelData.HairSwap != null && characterModelData.HairSwap.IsActive)
			{
				string donorFaceAssetName = characterModelData.HairSwap.ResolveDonorFaceBundleName();
				if (!string.IsNullOrEmpty(donorFaceAssetName) && donorFaceAssetName != text && global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(donorFaceAssetName))
				{
					global::UnityEngine.GameObject donorPrefab = global::Sekai.AssetBundleUtility.LoadGameObject(donorFaceAssetName, "face", disposeAssetBundle);
					if (donorPrefab != null)
					{
						partsGroup.DonorHair = new CharacterModelParts { Prefab = donorPrefab };
						partsGroup.DonorFaceAssetName = donorFaceAssetName;
						partsGroup.HairSwap = characterModelData.HairSwap.Clone();
						partsGroup.AssetBundleNames.Add(donorFaceAssetName);
					}
				}
			}
			return partsGroup;
		}

		public static CharacterModelPartsGroup CreateCharacterModelPartsGroup(string faceAssetName, string bodyAssetName, global::Sekai.Core.ModelPrefabType bodyPrefabType, string bodyColorAssetName, string accessoryAssetName, string accessoryColorAssetName, bool disposeAssetBundle = false)
		{
			CharacterModelPartsGroup characterModelPartsGroup = new CharacterModelPartsGroup();
			characterModelPartsGroup.AssetBundleNames = new global::System.Collections.Generic.List<string>();
			characterModelPartsGroup.Face = new CharacterModelParts();
			characterModelPartsGroup.Face.Prefab = global::Sekai.AssetBundleUtility.LoadGameObject(faceAssetName, "face", disposeAssetBundle);
			characterModelPartsGroup.AssetBundleNames.Add(faceAssetName);
			if (!string.IsNullOrEmpty(accessoryAssetName))
			{
				characterModelPartsGroup.Accessory = new CharacterModelParts();
				characterModelPartsGroup.Accessory.Prefab = global::Sekai.AssetBundleUtility.LoadGameObject(accessoryAssetName, "optional", disposeAssetBundle);
				characterModelPartsGroup.AssetBundleNames.Add(accessoryAssetName);
				if (!string.IsNullOrEmpty(accessoryColorAssetName))
				{
					characterModelPartsGroup.Accessory.HasColorTexture = true;
					global::UnityEngine.Texture2D[] array = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>(accessoryColorAssetName, new string[3] { "tex_acc_C", "tex_acc_S", "tex_acc_H" });
					if (array.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					CharacterModelParts accessory = characterModelPartsGroup.Accessory;
					if (accessory == null)
					{
						throw new global::System.NullReferenceException();
					}
					accessory.ColorTexture = array[0];
					if (1u >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					CharacterModelParts accessory2 = characterModelPartsGroup.Accessory;
					if (accessory2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					accessory2.ShadowTexture = array[1];
					if (2u >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					CharacterModelParts accessory3 = characterModelPartsGroup.Accessory;
					if (accessory3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					accessory3.ValueTexture = array[2];
					characterModelPartsGroup.AssetBundleNames.Add(accessoryColorAssetName);
				}
			}
			characterModelPartsGroup.Body = new CharacterModelParts();
			characterModelPartsGroup.Body.Prefab = global::Sekai.AssetBundleUtility.LoadGameObject(bodyAssetName, bodyPrefabType.ToString().ToLower() + "_body", "body", disposeAssetBundle);
			characterModelPartsGroup.AssetBundleNames.Add(bodyAssetName);
			if (!string.IsNullOrEmpty(bodyColorAssetName))
			{
				characterModelPartsGroup.Body.HasColorTexture = true;
				global::UnityEngine.Texture2D[] array2 = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>(bodyColorAssetName, new string[3] { "tex_body_C", "tex_body_S", "tex_body_H" });
				if (array2.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CharacterModelParts body = characterModelPartsGroup.Body;
				if (body == null)
				{
					throw new global::System.NullReferenceException();
				}
				body.ColorTexture = array2[0];
				if (1u >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CharacterModelParts body2 = characterModelPartsGroup.Body;
				if (body2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				body2.ShadowTexture = array2[1];
				if (2u >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CharacterModelParts body3 = characterModelPartsGroup.Body;
				if (body3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				body3.ValueTexture = array2[2];
				characterModelPartsGroup.AssetBundleNames.Add(bodyColorAssetName);
			}
			return characterModelPartsGroup;
		}

		public static global::Sekai.Core.CharacterModel CreateCharacterModel(global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType loadType, global::Sekai.LiveCharacterModelData characterModelData, global::Sekai.Core.CharacterInfo characterInfo, global::UnityEngine.Transform parent, global::UnityEngine.Vector3 position, float heightRate = 1f, bool immediateAssetBundle = true, bool combineMesh = false, global::Sekai.Scripts.Live.Common.CharacterLightData characterLightData = null)
		{
			global::Sekai.MasterGameCharacter character = characterModelData.Character;
			CharacterModelPartsGroup characterModelPartsGroup = CreateCharacterModelPartsGroup(characterModelData, characterInfo);
			global::Sekai.MasterGameCharacterUnit gameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(type: character.UnitType, id: character.id);
			CharacterSetupSignals signals = new CharacterSetupSignals(characterInfo.IsHeelOffset);
			global::Sekai.MasterCostume3DModel accessoryCostumeModel = characterModelData.AccessoryCostumeModel;
			string accessoryPart = ((accessoryCostumeModel != null) ? accessoryCostumeModel.part : "");
			global::Sekai.Core.CharacterModel characterModel;
			if (!((uint)loadType > 5u))
			{
				switch (loadType)
				{
				case global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.VirtualLive:
					break;
				case global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.StreamingLive:
				case global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.Gacha:
					goto IL_01c1;
				default:
					goto IL_01de;
				}
				global::Sekai.MasterGameCharacter character2 = characterModelData.Character;
				characterModel = CombineCharacterModel(character2.id, characterModelPartsGroup, gameCharacterUnit, signals, accessoryPart, character.height * 0.01f, parent, false, characterLightData);
				characterModel.UnitType = characterModelData.Character3D.GetUnitType();
				characterModel.transform.localPosition = global::UnityEngine.Vector3.zero;
				
				goto IL_02a1;
			}
			IL_01c1:
			global::CP.LogUtility.LogError("不適切なロードタイプです. MVと同様の処理でキャラクターモデルをロードします.");
			goto IL_01de;
			IL_02a1:
			if (immediateAssetBundle)
			{
				foreach (string assetBundleName in characterModelPartsGroup.AssetBundleNames)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(assetBundleName);
				}
			}
			characterModel.SetupRenderQueueAndStencil();
			return characterModel;
			IL_01de:
			global::Sekai.MasterGameCharacter character3 = characterModelData.Character;
			characterModel = CombineCharacterModel(character3.id, characterModelPartsGroup, gameCharacterUnit, signals, accessoryPart, character3.height * heightRate * 0.01f, parent, false, characterLightData);
			characterModel.UnitType = characterModelData.Character.UnitType;
			characterModel.AssetBundleNames = characterModelPartsGroup.AssetBundleNames;
			characterModel.transform.localPosition = position;
			goto IL_02a1;
		}

		

		public static global::Sekai.Core.CharacterModel UpdateCharacterModel(global::Sekai.Core.CharacterModel characterModel, global::Sekai.LiveCharacterModelData modelData, global::Sekai.Core.CharacterInfo characterInfo, global::UnityEngine.Vector3 position, global::UnityEngine.Transform parent, float heightRate = 1f, bool immediateAssetBundle = true, bool combineMesh = true, global::Sekai.Scripts.Live.Common.CharacterLightData lightData = null)
		{
			CharacterModelPartsGroup characterModelPartsGroup = CreateCharacterModelPartsGroup(modelData, characterInfo);
			global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			global::Sekai.MasterGameCharacter character = modelData.Character;
			global::Sekai.MasterGameCharacterUnit gameCharacterUnit = instance.GetMasterGameCharacterUnit(type: character.UnitType, id: character.id);
			global::Sekai.MasterGameCharacter character2 = modelData.Character;
			global::Sekai.MasterCostume3DModel accessoryCostumeModel = modelData.AccessoryCostumeModel;
			float height = character2.height;
			global::Sekai.Core.CharacterModel characterModel2 = UpdateCharacterModel(character2.id, characterModel, characterModelPartsGroup, gameCharacterUnit, (accessoryCostumeModel != null) ? accessoryCostumeModel.part : "", height * heightRate * 0.01f, parent, false, lightData);
			if (immediateAssetBundle)
			{
				foreach (string assetBundleName in characterModelPartsGroup.AssetBundleNames)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(assetBundleName);
				}
			}
			if (characterInfo.IsHeelOffset)
			{
				characterModel.SetupHeelOffset();
			}
			characterModel.UnitType = modelData.Character.UnitType;
			characterModel.transform.localPosition = position;
			characterModel.AssetBundleNames = characterModelPartsGroup.AssetBundleNames;
			return characterModel;
		}

		public static global::Sekai.Core.MusicItemModel CreateMusicItemModel(int musicItemId, global::UnityEngine.Transform parent)
		{
			return UnityEngine.Object.Instantiate(global::Sekai.Core.MVDataLoader.LoadMusicItemModel(musicItemId), parent).AddComponent<global::Sekai.Core.MusicItemModel>();
		}

		public static void UnloadMusicItemModel(int musicItemId)
		{
			string liveMusicItemModelName = global::Sekai.AssetBundleNames.GetLiveMusicItemModelName(((int)musicItemId).ToString("0000"));
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(liveMusicItemModelName);
		}

		public static void UnloadStreamingLiveMusicItemModel(int musicItemId)
		{
			string streamingLiveMusicItemModelNameRaw = global::Sekai.AssetBundleNames.GetStreamingLiveMusicItemModelNameRaw(((int)musicItemId).ToString("0000"));
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(streamingLiveMusicItemModelNameRaw);
		}

		public static global::UnityEngine.GameObject CreateStageObject(string assetName, global::UnityEngine.Transform parent)
		{
			return UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.AssetBundleNames.GetStageObjectBundleName(assetName), assetName), parent);
		}

		public static void UnloadStageObject(string assetName)
		{
			string stageObjectBundleName = global::Sekai.AssetBundleNames.GetStageObjectBundleName(assetName);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(stageObjectBundleName);
		}

		public static global::Sekai.Core.CharacterModel CombineCharacterModel(int characterId, CharacterModelPartsGroup partsGroup, global::Sekai.MasterGameCharacterUnit gameCharacterUnit, CharacterSetupSignals signals, string accessoryPart, float height, global::UnityEngine.Transform parent, bool combineMesh = true, global::Sekai.Scripts.Live.Common.CharacterLightData lightData = null)
		{
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(partsGroup.Face.Prefab, parent);
			global::UnityEngine.GameObject gameObject2 = global::CP.GameObjectUtility.Instantiate(partsGroup.Body.Prefab, parent);
			global::Sekai.Core.CharacterModel characterModel = default;
			try
			{
				characterModel = null;
				characterModel = null;
				characterModel = gameObject2.AddComponent<global::Sekai.Core.CharacterModel>();
				global::UnityEngine.GameObject gameObject3 = CreateCharacterGameObject(characterModel, gameObject2, gameObject, partsGroup, accessoryPart, height, combineMesh: false, skinShadowColor: gameCharacterUnit != null ? (global::UnityEngine.Color?)gameCharacterUnit.SkinShadowColor1 : null);
				characterModel.Setup(characterId, signals, height, lightData, new global::UnityEngine.Color[3] { gameCharacterUnit.SkinColor, gameCharacterUnit.SkinShadowColor1, gameCharacterUnit.SkinShadowColor2 });
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError(ex.ToString());
				UnityEngine.Object.DestroyImmediate(gameObject);
				UnityEngine.Object.DestroyImmediate(gameObject2);
			}
			return characterModel;
		}

		private static global::Sekai.Core.CharacterModel UpdateCharacterModel(int characterId, global::Sekai.Core.CharacterModel characterModel, CharacterModelPartsGroup partsGroup, global::Sekai.MasterGameCharacterUnit gameCharacterUnit, string accessoryPart, float height, global::UnityEngine.Transform parent, bool combineMesh = true, global::Sekai.Scripts.Live.Common.CharacterLightData lightData = null)
		{
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(partsGroup.Face.Prefab, parent);
			global::UnityEngine.GameObject gameObject2 = global::CP.GameObjectUtility.Instantiate(partsGroup.Body.Prefab, parent);
			global::UnityEngine.Transform transform = characterModel.transform;
			while (transform.childCount > 0)
			{
				UnityEngine.Object.DestroyImmediate(characterModel.transform.GetChild(0).gameObject);
				transform = characterModel.transform;
			}
			try
			{
				global::UnityEngine.GameObject gameObject3 = CreateCharacterGameObject(characterModel, gameObject2, gameObject, partsGroup, accessoryPart, height, combineMesh: false, skinShadowColor: gameCharacterUnit != null ? (global::UnityEngine.Color?)gameCharacterUnit.SkinShadowColor1 : null);
				while (gameObject2.transform.childCount > 0)
				{
					gameObject2.transform.GetChild(0).SetParent(characterModel.transform, worldPositionStays: false);
				}
				UnityEngine.Object.DestroyImmediate(gameObject2);
				characterModel.Setup(characterId, new CharacterSetupSignals(isHeelOffset: false), height, lightData, new global::UnityEngine.Color[3] { gameCharacterUnit.SkinColor, gameCharacterUnit.SkinShadowColor1, gameCharacterUnit.SkinShadowColor2 });
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError(ex.ToString());
				UnityEngine.Object.DestroyImmediate(gameObject);
				UnityEngine.Object.DestroyImmediate(gameObject2);
			}
			return characterModel;
		}

		public static global::UnityEngine.GameObject CreateCharacterGameObject(global::Sekai.Core.CharacterModel characterModel, global::UnityEngine.GameObject body, global::UnityEngine.GameObject face, CharacterModelPartsGroup partsGroup, string accessoryPart, float height, bool combineMesh = true, global::UnityEngine.Color? skinShadowColor = null)
		{
			face.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			if (partsGroup.DonorHair?.Prefab != null && partsGroup.HairSwap != null && partsGroup.HairSwap.IsActive)
			{
				face = global::Sekai.MVPlayer.MVHairSwapper.ApplySwap(characterModel, face, partsGroup, skinShadowColor);
			}
			else if (characterModel != null)
			{
				global::Sekai.MVPlayer.MVHairSwapRuntime prevRuntime = characterModel.GetComponent<global::Sekai.MVPlayer.MVHairSwapRuntime>();
				if (prevRuntime != null) prevRuntime.ClearAndDestroy();
			}
			global::UnityEngine.SkinnedMeshRenderer componentInChildren = body.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
			global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = face.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>();
			global::UnityEngine.SkinnedMeshRenderer faceRenderer = componentsInChildren.First((global::UnityEngine.SkinnedMeshRenderer x) => x.name == "Face");
			if (partsGroup.Body.HasColorTexture)
			{
				global::UnityEngine.Material sharedMaterial = componentInChildren.sharedMaterial;
				sharedMaterial.SetTexture(value: partsGroup.Body.ColorTexture, nameID: global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
				sharedMaterial.SetTexture(value: partsGroup.Body.ShadowTexture, nameID: global::Sekai.ShaderPropertyID.SHADOW_TEX_ID);
				sharedMaterial.SetTexture(value: partsGroup.Body.ValueTexture, nameID: global::Sekai.ShaderPropertyID.VALUE_TEX_ID);
				componentInChildren.sharedMaterial = sharedMaterial;
			}
			ModelCombineSetup(componentsInChildren, componentInChildren);
			SpringBoneSetup(body);
			ConstraintSetup(body, height);
			global::UnityEngine.MeshRenderer meshRenderer;
			if (partsGroup.Accessory != null)
			{
				global::UnityEngine.Transform transform = componentInChildren.rootBone.FindDeep(accessoryPart);
				if (!(transform != null))
				{
					meshRenderer = null;
				}
				else
				{
					global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(partsGroup.Accessory.Prefab, transform);
					global::Sekai.Core.CharacterAccessoryTransformController componentInChildren2 = transform.GetComponentInChildren<global::Sekai.Core.CharacterAccessoryTransformController>(includeInactive: true);
					if (componentInChildren2 != null)
					{
						string text = string.Empty;
						if (!string.IsNullOrEmpty(partsGroup.DonorFaceAssetName) && partsGroup.DonorFaceAssetName.Contains("face"))
						{
							text = partsGroup.DonorFaceAssetName;
						}
						else
						{
							global::System.Collections.Generic.List<string> assetBundleNames = partsGroup.AssetBundleNames;
							int num = 0;
							while (true)
							{
								if (num >= assetBundleNames.Count)
								{
									text = "";
									break;
								}
								if (!assetBundleNames[num].Contains("face"))
								{
									assetBundleNames = partsGroup.AssetBundleNames;
									num++;
									continue;
								}
								text = partsGroup.AssetBundleNames[num];
								break;
							}
						}
						string[] array = text.Split('/');
						int num2 = array.Length;
						if (4u >= (uint)num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (num2 == 5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						componentInChildren2.ApplyCharacterAccessoryTransformData(global::Cysharp.Text.ZString.Concat(array[4], "/", array[5]));
					}
					else
					{
						gameObject.transform.localPosition = global::UnityEngine.Vector3.zero;
						gameObject.transform.localEulerAngles = global::UnityEngine.Vector3.zero;
					}
					if (characterModel != null)
					{
						global::Sekai.MVPlayer.MVHairSwapRuntime hairRuntime = characterModel.GetComponent<global::Sekai.MVPlayer.MVHairSwapRuntime>();
						if (hairRuntime != null)
						{
							hairRuntime.RegisterOptionalAccessory(gameObject.transform, transform.name);
						}
					}
					meshRenderer = gameObject.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
					if (partsGroup.Accessory.HasColorTexture)
					{
						global::UnityEngine.Material sharedMaterial2 = meshRenderer.sharedMaterial;
						sharedMaterial2.SetTexture(value: partsGroup.Accessory.ColorTexture, nameID: global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
						sharedMaterial2.SetTexture(value: partsGroup.Accessory.ShadowTexture, nameID: global::Sekai.ShaderPropertyID.SHADOW_TEX_ID);
						sharedMaterial2.SetTexture(value: partsGroup.Accessory.ValueTexture, nameID: global::Sekai.ShaderPropertyID.VALUE_TEX_ID);
						meshRenderer.sharedMaterial = sharedMaterial2;
					}
				}
			}
			else
			{
				meshRenderer = null;
			}
			UnityEngine.Object.DestroyImmediate(face);
			global::System.Collections.Generic.List<global::UnityEngine.MeshRenderer> optionalRenderers = characterModel.OptionalRenderers;
			int count = optionalRenderers.Count;
			optionalRenderers.Clear();
			characterModel.FaceRenderer = faceRenderer;
			if (meshRenderer != null)
			{
				characterModel.OptionalRenderers.Add(meshRenderer);
			}
			return body;
		}

		private static void ModelCombineSetup(global::UnityEngine.SkinnedMeshRenderer[] faceRenderers, global::UnityEngine.SkinnedMeshRenderer bodyRenderer)
		{
			global::UnityEngine.Transform transform = bodyRenderer.rootBone.FindDeep("Neck");
			global::UnityEngine.Transform transform2 = bodyRenderer.rootBone.FindDeep("Head");
			global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = faceRenderers.First((global::UnityEngine.SkinnedMeshRenderer x) => x.name == "Face");
			global::UnityEngine.Transform transform3 = skinnedMeshRenderer.rootBone.FindDeep("Neck");
			global::UnityEngine.Transform transform4 = skinnedMeshRenderer.rootBone.FindDeep("Head");
			SetParentInChildrenRecursive(transform2.transform, transform4);
			int childCount = transform3.childCount;
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::System.Collections.Generic.List<global::UnityEngine.Transform>.Enumerator enumerator;
			if (childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.Transform child = transform3.GetChild(num);
					if (child.name.EndsWith("_target"))
					{
						list.Add(child);
					}
					if (childCount == num + 1)
					{
						break;
					}
					num++;
				}
				enumerator = list.GetEnumerator();
			}
			else
			{
				enumerator = list.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.SetParent(transform.parent);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			if (faceRenderers.Length >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					faceRenderers[(nint)num2].transform.SetParent(bodyRenderer.transform.parent, worldPositionStays: false);
					if (num3 + 1 >= faceRenderers.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			skinnedMeshRenderer.rootBone.SetParent(transform.parent, worldPositionStays: false);
			transform3.localPosition = transform.localPosition;
			transform3.localEulerAngles = transform.localEulerAngles;
			transform4.localPosition = transform2.localPosition;
			transform4.localEulerAngles = transform2.localEulerAngles;
			global::UnityEngine.Transform[] bones = bodyRenderer.bones;
			if (bones.Length >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					if (bones[(nint)num4].name == transform.name)
					{
						object obj = transform3;
						if (((!bones.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						bones[(nint)num4] = transform3;
					}
					if (bones[(nint)num4].name == transform2.name)
					{
						object obj2 = transform4;
						if (((!bones.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						bones[(nint)num4] = transform4;
					}
					if (num5 + 1 >= bones.Length)
					{
						break;
					}
					num4 = (uint)(num5 + 1);
					num5++;
				}
			}
			transform2.transform.SetParent(null);
			UnityEngine.Object.Destroy(transform2.gameObject);
			transform.transform.SetParent(null);
			UnityEngine.Object.Destroy(transform.gameObject);
			bodyRenderer.bones = bones;
			if (faceRenderers.Length < 1)
			{
				return;
			}
			long num6 = 0L;
			int num7 = 0;
			while (true)
			{
				faceRenderers[(nint)num6].rootBone = bodyRenderer.rootBone;
				if (num7 + 1 >= faceRenderers.Length)
				{
					break;
				}
				num6++;
				num7++;
			}
		}

		private static void SetParentInChildrenRecursive(global::UnityEngine.Transform sourceParent, global::UnityEngine.Transform destParent)
		{
			while (sourceParent.childCount != 0)
			{
				global::UnityEngine.Transform child = sourceParent.GetChild(0);
				global::UnityEngine.Vector3 localPosition = child.localPosition;
				global::UnityEngine.Vector3 localEulerAngles = child.localEulerAngles;
				child.SetParent(destParent);
				child.localPosition = localPosition;
				child.localEulerAngles = localEulerAngles;
			}
		}

		private static void ConstraintSetup(global::UnityEngine.GameObject model, float height)
		{
			global::UnityEngine.Transform[] componentsInChildren = model.GetComponentsInChildren<global::UnityEngine.Transform>();
			global::UnityEngine.Animations.RotationConstraint[] componentsInChildren2 = model.GetComponentsInChildren<global::UnityEngine.Animations.RotationConstraint>();
			if (componentsInChildren2.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Animations.RotationConstraint rotationConstraint = componentsInChildren2[(nint)num];
					if (rotationConstraint.sourceCount >= 1)
					{
						int num3 = 0;
						while (true)
						{
							global::UnityEngine.Animations.ConstraintSource source = rotationConstraint.GetSource(num3);
							global::UnityEngine.Transform sourceTransform = source.sourceTransform;
							if (sourceTransform != null)
							{
								source.sourceTransform = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == sourceTransform.name);
								rotationConstraint.SetSource(num3, source);
							}
							if (num3 + 1 >= rotationConstraint.sourceCount)
							{
								break;
							}
							num3++;
						}
					}
					if (num2 + 1 >= componentsInChildren2.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::UnityEngine.Animations.ParentConstraint[] componentsInChildren3 = model.GetComponentsInChildren<global::UnityEngine.Animations.ParentConstraint>();
			if (componentsInChildren3.Length >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					global::UnityEngine.Animations.ParentConstraint parentConstraint = componentsInChildren3[(nint)num4];
					if (parentConstraint.sourceCount >= 1)
					{
						int num6 = 0;
						while (true)
						{
							global::UnityEngine.Animations.ConstraintSource source2 = parentConstraint.GetSource(num6);
							global::UnityEngine.Transform sourceTransform2 = source2.sourceTransform;
							if (sourceTransform2 != null)
							{
								source2.sourceTransform = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == sourceTransform2.name);
								parentConstraint.SetSource(num6, source2);
								global::UnityEngine.Vector3 translationOffset = parentConstraint.GetTranslationOffset(num6);
								parentConstraint.SetTranslationOffset(num6, new global::UnityEngine.Vector3
								{
									x = translationOffset.x * height,
									y = translationOffset.y * height,
									z = translationOffset.z * height
								});
							}
							if (num6 + 1 >= parentConstraint.sourceCount)
							{
								break;
							}
							num6++;
						}
					}
					if (num5 + 1 >= componentsInChildren3.Length)
					{
						break;
					}
					num4 = (uint)(num5 + 1);
					num5++;
				}
			}
			global::UnityEngine.Animations.AimConstraint[] componentsInChildren4 = model.GetComponentsInChildren<global::UnityEngine.Animations.AimConstraint>();
			if (componentsInChildren4.Length < 1)
			{
				return;
			}
			long num7 = 0L;
			int num8 = 0;
			while (true)
			{
				global::UnityEngine.Animations.AimConstraint aimConstraint = componentsInChildren4[(nint)num7];
				if (aimConstraint.sourceCount >= 1)
				{
					int num9 = 0;
					while (true)
					{
						global::UnityEngine.Animations.ConstraintSource source3 = aimConstraint.GetSource(num9);
						global::UnityEngine.Transform sourceTransform3 = source3.sourceTransform;
						if (sourceTransform3 != null)
						{
							source3.sourceTransform = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == sourceTransform3.name);
							aimConstraint.SetSource(num9, source3);
						}
						if (num9 + 1 >= aimConstraint.sourceCount)
						{
							break;
						}
						num9++;
					}
				}
				if (num8 + 1 >= componentsInChildren4.Length)
				{
					break;
				}
				num7 = (uint)(num8 + 1);
				num8++;
			}
		}

		private static void SetupLockOnCameraCollider(global::Sekai.Core.CharacterModel model)
		{
			
		}

		private static void SpringBoneSetup(global::UnityEngine.GameObject model)
		{
			global::UTJ.SpringCapsuleCollider[] componentsInChildren = model.GetComponentsInChildren<global::UTJ.SpringCapsuleCollider>();
			global::UTJ.SpringCapsuleCollider[] second = componentsInChildren.Where((global::UTJ.SpringCapsuleCollider x) => x.name.StartsWith("CL_Hip")).ToArray();
			global::UTJ.SpringCapsuleCollider[] second2 = componentsInChildren.Where((global::UTJ.SpringCapsuleCollider x) => x.name.StartsWith("CL_Chest")).ToArray();
			global::UTJ.SpringCapsuleCollider[] second3 = componentsInChildren.Where((global::UTJ.SpringCapsuleCollider x) => x.name.StartsWith("CL_Left_Arm")).ToArray();
			global::UTJ.SpringCapsuleCollider[] second4 = componentsInChildren.Where((global::UTJ.SpringCapsuleCollider x) => x.name.StartsWith("CL_Right_Arm")).ToArray();
			global::UTJ.SpringCapsuleCollider[] second5 = componentsInChildren.Where((global::UTJ.SpringCapsuleCollider x) => x.name.StartsWith("CL_Left_Elbow")).ToArray();
			global::UTJ.SpringCapsuleCollider[] second6 = componentsInChildren.Where((global::UTJ.SpringCapsuleCollider x) => x.name.StartsWith("CL_Right_Elbow")).ToArray();
			global::UTJ.SpringSphereCollider[] componentsInChildren2 = model.GetComponentsInChildren<global::UTJ.SpringSphereCollider>();
			global::UTJ.SpringSphereCollider[] second7 = componentsInChildren2.Where((global::UTJ.SpringSphereCollider x) => x.name.StartsWith("CL_Hip")).ToArray();
			global::UTJ.SpringSphereCollider[] second8 = componentsInChildren2.Where((global::UTJ.SpringSphereCollider x) => x.name.StartsWith("CL_Chest")).ToArray();
			global::UTJ.SpringSphereCollider[] second9 = componentsInChildren2.Where((global::UTJ.SpringSphereCollider x) => x.name.StartsWith("CL_Left_Arm")).ToArray();
			global::UTJ.SpringSphereCollider[] second10 = componentsInChildren2.Where((global::UTJ.SpringSphereCollider x) => x.name.StartsWith("CL_Right_Arm")).ToArray();
			global::UTJ.SpringSphereCollider[] second11 = componentsInChildren2.Where((global::UTJ.SpringSphereCollider x) => x.name.StartsWith("CL_Left_Elbow")).ToArray();
			global::UTJ.SpringSphereCollider[] second12 = componentsInChildren2.Where((global::UTJ.SpringSphereCollider x) => x.name.StartsWith("CL_Right_Elbow")).ToArray();
			global::Sekai.SekaiSpringBone[] componentsInChildren3 = model.GetComponentsInChildren<global::Sekai.SekaiSpringBone>();
			if (componentsInChildren3.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.SekaiSpringBone sekaiSpringBone = componentsInChildren3[(nint)num];
				global::Sekai.SekaiSpringBone.ColliderFlag colliderFlag = sekaiSpringBone.colliderFlag;
				bool flag4;
				bool flag5;
				bool flag6;
				bool flag7;
				if ((colliderFlag & global::Sekai.SekaiSpringBone.ColliderFlag.Hip) == 0)
				{
					if ((((uint)colliderFlag >> 1) & 1) << 1 != 0)
					{
						goto IL_082e;
					}
					bool flag = (((uint)colliderFlag >> 2) & 1) != 0;
					bool flag2 = (((uint)colliderFlag >> 3) & 1) != 0;
					bool flag3 = (((uint)colliderFlag >> 4) & 1) != 0;
					flag4 = (((uint)colliderFlag >> 5) & 1) != 0;
					flag5 = flag3;
					flag6 = flag2;
					flag7 = flag;
				}
				else
				{
					sekaiSpringBone.capsuleColliders = sekaiSpringBone.capsuleColliders.Concat(second).ToArray();
					sekaiSpringBone.sphereColliders = sekaiSpringBone.sphereColliders.Concat(second7).ToArray();
					global::Sekai.SekaiSpringBone.ColliderFlag colliderFlag2 = sekaiSpringBone.colliderFlag;
					if ((((uint)colliderFlag2 >> 1) & 1) << 1 != 0)
					{
						goto IL_082e;
					}
					bool flag8 = (((uint)colliderFlag2 >> 2) & 1) != 0;
					bool flag9 = (((uint)colliderFlag2 >> 3) & 1) != 0;
					bool flag10 = (((uint)colliderFlag2 >> 4) & 1) != 0;
					flag4 = (((uint)colliderFlag2 >> 5) & 1) != 0;
					flag5 = flag10;
					flag6 = flag9;
					flag7 = flag8;
				}
				if (!flag7)
				{
					goto IL_09a2;
				}
				goto IL_09d3;
				IL_0d78:
				if (num2 + 1 >= componentsInChildren3.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
				continue;
				IL_0bd8:
				if (!flag5)
				{
					goto IL_0c09;
				}
				goto IL_0c37;
				IL_0d02:
				sekaiSpringBone.capsuleColliders = sekaiSpringBone.capsuleColliders.Concat(second6).ToArray();
				sekaiSpringBone.sphereColliders = sekaiSpringBone.sphereColliders.Concat(second12).ToArray();
				goto IL_0d78;
				IL_082e:
				sekaiSpringBone.capsuleColliders = sekaiSpringBone.capsuleColliders.Concat(second2).ToArray();
				sekaiSpringBone.sphereColliders = sekaiSpringBone.sphereColliders.Concat(second8).ToArray();
				global::Sekai.SekaiSpringBone.ColliderFlag colliderFlag3 = sekaiSpringBone.colliderFlag;
				if ((((uint)colliderFlag3 >> 2) & 1) << 2 != 0)
				{
					goto IL_09d3;
				}
				bool flag11 = (((uint)colliderFlag3 >> 3) & 1) != 0;
				bool flag12 = (((uint)colliderFlag3 >> 4) & 1) != 0;
				flag4 = (((uint)colliderFlag3 >> 5) & 1) != 0;
				flag5 = flag12;
				flag6 = flag11;
				goto IL_09a2;
				IL_0c37:
				sekaiSpringBone.capsuleColliders = sekaiSpringBone.capsuleColliders.Concat(second5).ToArray();
				sekaiSpringBone.sphereColliders = sekaiSpringBone.sphereColliders.Concat(second11).ToArray();
				if ((((uint)sekaiSpringBone.colliderFlag >> 5) & 1) << 5 == 0)
				{
					goto IL_0d78;
				}
				goto IL_0d02;
				IL_0c09:
				if (flag4)
				{
					goto IL_0d02;
				}
				goto IL_0d78;
				IL_0aeb:
				sekaiSpringBone.capsuleColliders = sekaiSpringBone.capsuleColliders.Concat(second4).ToArray();
				sekaiSpringBone.sphereColliders = sekaiSpringBone.sphereColliders.Concat(second10).ToArray();
				global::Sekai.SekaiSpringBone.ColliderFlag colliderFlag4 = sekaiSpringBone.colliderFlag;
				if ((((uint)colliderFlag4 >> 4) & 1) << 4 != 0)
				{
					goto IL_0c37;
				}
				flag4 = (((uint)colliderFlag4 >> 5) & 1) != 0;
				goto IL_0c09;
				IL_09a2:
				if (!flag6)
				{
					goto IL_0bd8;
				}
				goto IL_0aeb;
				IL_09d3:
				sekaiSpringBone.capsuleColliders = sekaiSpringBone.capsuleColliders.Concat(second3).ToArray();
				sekaiSpringBone.sphereColliders = sekaiSpringBone.sphereColliders.Concat(second9).ToArray();
				global::Sekai.SekaiSpringBone.ColliderFlag colliderFlag5 = sekaiSpringBone.colliderFlag;
				if ((((uint)colliderFlag5 >> 3) & 1) << 3 != 0)
				{
					goto IL_0aeb;
				}
				bool flag13 = (((uint)colliderFlag5 >> 4) & 1) != 0;
				flag4 = (((uint)colliderFlag5 >> 5) & 1) != 0;
				flag5 = flag13;
				goto IL_0bd8;
			}
		}

		private static void BlendShapeSetup(global::UnityEngine.Mesh mesh)
		{
			global::UnityEngine.Vector3[] normals = mesh.normals;
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3[]> dictionary = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3[]>();
			if (mesh.blendShapeCount >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[mesh.vertexCount];
					string blendShapeName = mesh.GetBlendShapeName(num);
					mesh.GetBlendShapeFrameVertices(num, 0, array, null, null);
					dictionary.Add(blendShapeName, array);
					if (num + 1 >= mesh.blendShapeCount)
					{
						break;
					}
					num++;
				}
				mesh.ClearBlendShapes();
			}
			else
			{
				mesh.ClearBlendShapes();
			}
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Vector3[]> item in dictionary)
			{
				mesh.AddBlendShapeFrame(item.Key, 100f, item.Value, normals, null);
			}
		}

		private static global::UnityEngine.SkinnedMeshRenderer CombineMesh(global::UnityEngine.Transform parent, params global::UnityEngine.SkinnedMeshRenderer[] renderers)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<global::UnityEngine.Color> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Color>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list4 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<int> list5 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> list6 = new global::System.Collections.Generic.List<global::UnityEngine.BoneWeight>();
			global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> list7 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
			if (renderers.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				while (true)
				{
					global::UnityEngine.Mesh sharedMesh = renderers[(nint)num].sharedMesh;
					list.AddRange(renderers[(nint)num].bones);
					list2.AddRange(sharedMesh.vertices);
					list3.AddRange(sharedMesh.colors);
					list4.AddRange(sharedMesh.normals);
					int[] triangles = sharedMesh.GetTriangles(0);
					int num5 = triangles.Length;
					if (num5 >= 1)
					{
						long num6 = 0L;
						uint num7 = (uint)num5;
						while (true)
						{
							if ((uint)num6 >= num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (list5 == null)
							{
								throw new global::System.NullReferenceException();
							}
							list5.Add(triangles[(nint)num6] + num2);
							int num8 = triangles.Length;
							if (num6 + 1L >= num8)
							{
								break;
							}
							num6++;
							num7 = (uint)num8;
						}
					}
					int vertexCount = sharedMesh.vertexCount;
					global::UnityEngine.BoneWeight[] boneWeights = sharedMesh.boneWeights;
					int num9 = boneWeights.Length;
					if (num9 >= 1)
					{
						long num10 = 0L;
						uint num11 = (uint)num9;
						while (true)
						{
							if ((uint)num10 >= num11)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.BoneWeight item = boneWeights[(nint)num10];
							item.boneIndex0 += num3;
							item.boneIndex1 += num3;
							item.boneIndex2 += num3;
							item.boneIndex3 += num3;
							list6.Add(item);
							int num12 = boneWeights.Length;
							if (num10 + 1L >= num12)
							{
								break;
							}
							num10++;
							num11 = (uint)num12;
						}
					}
					int num13 = renderers[(nint)num].bones.Length;
					list7.AddRange(sharedMesh.bindposes);
					if (num4 + 1 >= renderers.Length)
					{
						break;
					}
					num = (uint)(num4 + 1);
					num2 = vertexCount + num2;
					num3 += num13;
					num4++;
				}
			}
			CombinedTextureInfo[] array = new CombinedTextureInfo[3]
			{
				CombineTexture(renderers, global::Sekai.ShaderPropertyID.MAIN_TEX_ID),
				CombineTexture(renderers, global::Sekai.ShaderPropertyID.SHADOW_TEX_ID),
				CombineTexture(renderers, global::Sekai.ShaderPropertyID.VALUE_TEX_ID)
			};
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			mesh.vertices = list2.ToArray();
			mesh.uv = CalculateCombinedUV(renderers, array);
			mesh.colors = list3.ToArray();
			mesh.normals = list4.ToArray();
			mesh.boneWeights = list6.ToArray();
			mesh.subMeshCount = 1;
			mesh.triangles = list5.ToArray();
			global::UnityEngine.Mesh sharedMesh2 = renderers[0].sharedMesh;
			global::UnityEngine.Mesh sharedMesh3 = renderers[1].sharedMesh;
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list8 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			list8.AddRange(sharedMesh2.normals);
			list8.AddRange(new global::UnityEngine.Vector3[sharedMesh3.vertexCount]);
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list9 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(list8.Count);
			if (sharedMesh2.blendShapeCount >= 1)
			{
				int num14 = 0;
				while (true)
				{
					global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[sharedMesh2.vertexCount];
					sharedMesh2.GetBlendShapeFrameVertices(num14, 0, array2, null, null);
					list9.Clear();
					list9.AddRange(array2);
					list9.AddRange(new global::UnityEngine.Vector3[sharedMesh3.vertexCount]);
					mesh.AddBlendShapeFrame(sharedMesh2.GetBlendShapeName(num14), 100f, list9.ToArray(), list8.ToArray(), null);
					if (num14 + 1 >= sharedMesh2.blendShapeCount)
					{
						break;
					}
					num14++;
				}
			}
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("Face");
			gameObject.transform.SetParent(parent, worldPositionStays: false);
			global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<global::UnityEngine.SkinnedMeshRenderer>();
			skinnedMeshRenderer.sharedMesh = mesh;
			skinnedMeshRenderer.bones = list.ToArray();
			skinnedMeshRenderer.rootBone = renderers[0].rootBone;
			skinnedMeshRenderer.sharedMesh.bindposes = list7.ToArray();
			skinnedMeshRenderer.sharedMesh.RecalculateBounds();
			skinnedMeshRenderer.updateWhenOffscreen = true;
			global::UnityEngine.Material material = new global::UnityEngine.Material(renderers[1].sharedMaterial);
			if (array.Length >= 1)
			{
				long num15 = 0L;
				int num16 = 0;
				while (true)
				{
					CombinedTextureInfo combinedTextureInfo = array[(nint)num15];
					material.SetTexture(combinedTextureInfo.id, combinedTextureInfo.texture);
					material.SetTextureScale(combinedTextureInfo.id, new global::UnityEngine.Vector2
					{
						x = 1f,
						y = 1f
					});
					if (num16 + 1 >= array.Length)
					{
						break;
					}
					num15++;
					num16++;
				}
			}
			if (renderers.Length >= 1)
			{
				long num17 = 0L;
				int num18 = 0;
				while (true)
				{
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer2 = renderers[(nint)num17];
					global::UnityEngine.Resources.UnloadAsset(skinnedMeshRenderer2.sharedMesh);
					global::UnityEngine.Resources.UnloadAsset(skinnedMeshRenderer2.sharedMaterial);
					if (num18 + 1 >= renderers.Length)
					{
						break;
					}
					num17++;
					num18++;
				}
				skinnedMeshRenderer.sharedMaterial = material;
				return skinnedMeshRenderer;
			}
			skinnedMeshRenderer.sharedMaterial = material;
			return skinnedMeshRenderer;
		}

		private static CombinedTextureInfo CombineTexture(global::UnityEngine.SkinnedMeshRenderer[] renderers, int propertyId)
		{
			global::UnityEngine.Texture2D[] array = new global::UnityEngine.Texture2D[renderers.Length];
			global::UnityEngine.Vector4[] array2 = new global::UnityEngine.Vector4[renderers.Length];
			global::UnityEngine.Vector2[] array3 = new global::UnityEngine.Vector2[renderers.Length];
			int num2;
			int num5;
			if (renderers.Length >= 1)
			{
				long num = 0L;
				num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int height;
				while (true)
				{
					global::UnityEngine.Material sharedMaterial = renderers[(nint)num].sharedMaterial;
					global::UnityEngine.Texture texture = sharedMaterial.GetTexture(propertyId);
					array[(nint)num] = ((texture is null) ? null : (texture as global::UnityEngine.Texture2D));
					array3[(nint)num] = sharedMaterial.GetTextureScale(propertyId);
					if (num2 <= array[(nint)num].width)
					{
						num2 = array[(nint)num].width;
					}
					height = array[(nint)num].height;
					if (num3 + 1 >= renderers.Length)
					{
						break;
					}
					num++;
					num3++;
					num4 = height + num4;
				}
				num5 = height + num4;
			}
			else
			{
				num2 = 0;
				num5 = 0;
			}
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(num2, num5, global::UnityEngine.TextureFormat.RGBA32, mipChain: false);
			if (array.Length >= 1)
			{
				long num6 = 0L;
				int num7 = 0;
				int num8 = 0;
				while (true)
				{
					texture2D.SetPixels(0, num7, array[(nint)num6].width, array[(nint)num6].height, array[(nint)num6].GetPixels());
					int width = array[(nint)num6].width;
					int height2 = array[(nint)num6].height;
					array2[(nint)num6] = new global::UnityEngine.Vector4
					{
						y = (float)num7 / (float)num5,
						z = (float)width / (float)num2,
						w = (float)height2 / (float)num5
					};
					int height3 = array[(nint)num6].height;
					global::UnityEngine.Resources.UnloadAsset(array[(nint)num6]);
					if (num8 + 1 >= array.Length)
					{
						break;
					}
					num6 = (uint)(num8 + 1);
					num7 = height3 + num7;
					num8++;
				}
				texture2D.Apply();
				return new CombinedTextureInfo(propertyId, texture2D, array2, array3);
			}
			texture2D.Apply();
			return new CombinedTextureInfo(propertyId, texture2D, array2, array3);
		}

		private static global::UnityEngine.Vector2[] CalculateCombinedUV(global::UnityEngine.SkinnedMeshRenderer[] renderers, CombinedTextureInfo[] textureInfo)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector2> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
			CombinedTextureInfo combinedTextureInfo = textureInfo[0];
			if (combinedTextureInfo == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (renderers.Length >= 1)
			{
				global::UnityEngine.Vector4[] offsets = combinedTextureInfo.offsets;
				global::UnityEngine.Vector2[] scales = combinedTextureInfo.scales;
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Vector2[] uv = renderers[(nint)num].sharedMesh.uv;
					if ((uint)num2 >= (uint)offsets.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)scales.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num3 = uv.Length;
					if (num3 >= 1)
					{
						float x = offsets[(nint)num].x;
						float y = offsets[(nint)num].y;
						float z = offsets[(nint)num].z;
						float w = offsets[(nint)num].w;
						global::UnityEngine.Vector2 vector = scales[(nint)num];
						long num4 = 0L;
						uint num5 = (uint)num3;
						while (true)
						{
							if ((uint)num4 >= num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::UnityEngine.Vector2 vector2 = uv[(nint)num4];
							list.Add(new global::UnityEngine.Vector2
							{
								x = x + vector.x * (vector2.x * z),
								y = y + vector.y * (vector2.y * w)
							});
							int num6 = uv.Length;
							if (num4 + 1L >= num6)
							{
								break;
							}
							num4++;
							num5 = (uint)num6;
						}
					}
					if (num2 + 1 >= renderers.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		public static global::Sekai.Core.ModelPrefabType GetModelPrefabTypeFromMusicItemId(int musicItemId)
		{
			if (musicItemId != 0)
			{
				if (ignore.Contains(musicItemId))
				{
					return global::Sekai.Core.ModelPrefabType.Default;
				}
				return drums.Contains(musicItemId) ? global::Sekai.Core.ModelPrefabType.Sit : global::Sekai.Core.ModelPrefabType.Guitar;
			}
			return global::Sekai.Core.ModelPrefabType.Default;
		}

		static ModelUtility()
		{
			int[] array = new int[2];
			int num = array.Length;
			array[0] = 4;
			array[1] = 24;
			drums = array;
		}
	}
}
