using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai
{
	public class UIParts3DCharacterViewer : UIParts3DViewerBase
	{
		private const string RENDER_STUIDO_PREFAB_PATH = "Live/Prefabs/CharacterModelRenderStudio";

		private LiveCharacterModelData modelBuildData;

		private global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData> reserveModelBuildDatas;

		private bool reloadPendingAfterCurrent;

		public global::System.Action<global::Sekai.CharacterModelRenderStudio> OnChangeModel;

		[global::UnityEngine.HideInInspector]
		public bool isSetTextureSizeRefToParent;

		public float CameraOffsetPosition { get; set; }

		public bool Hold { get; set; }

		protected override bool InitializeStudio()
		{
			if (!(studio != null))
			{
				if (isDestroyed)
				{
					return true;
				}
				global::UnityEngine.GameObject gameObject = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Live/Prefabs/CharacterModelRenderStudio");
				if (!(gameObject == null))
				{
					studio = global::CP.GameObjectUtility.Instantiate<CharacterModelRenderStudio>(gameObject, null, "ModelRenderStudio");
					if (studio == null)
					{
						global::CP.LogUtility.LogError("ModelRenderStudio Instantiate Error");
						return false;
					}
					CharacterModelRenderStudio characterModelRenderStudio = studio as CharacterModelRenderStudio;
					characterModelRenderStudio.CameraOffsetPosition = CameraOffsetPosition;
					characterModelRenderStudio.Hold = Hold;
					ModelRenderStudioBase modelRenderStudioBase;
					if (!isSetTextureSizeRefToParent)
					{
						modelRenderStudioBase = characterModelRenderStudio;
					}
					else
					{
						SetTextureSizeRefToParent();
						modelRenderStudioBase = studio;
					}
					modelRenderStudioBase.Initialize(CameraSettingData);
					return true;
				}
				global::CP.LogUtility.LogError("{0} が見つかりませんLive/Prefabs/CharacterModelRenderStudio");
				return false;
			}
			return true;
		}

		public void SetupCurrentEquipCostume(int characterId, UnitType unitType, int bodyLiveCostumeId, int hairLiveCostumeId, int accessoryLiveCostumeId)
		{
			eventSystemGestureListener.Initialize();
			modelBuildData = new LiveCharacterModelData(characterId, unitType, bodyLiveCostumeId, hairLiveCostumeId, accessoryLiveCostumeId, isSameHeight: true);
			int activeSlot = global::Sekai.MVPlayer.MVLaunch.ActiveCostumeSlot;
			if (activeSlot >= 0)
			{
				global::Sekai.MVPlayer.MVHairSwapSpec hairSwap = global::Sekai.MVPlayer.MVHairSwapStore.GetSlot(activeSlot);
				if (hairSwap != null && hairSwap.IsActive)
				{
					modelBuildData.HairSwap = hairSwap.Clone();
				}
			}
			if (reserveModelBuildDatas == null)
			{
				reserveModelBuildDatas = new global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData>();
			}
			Status status = base.status;
			if (status != Status.Loading && status != Status.Downloading)
			{
				StartDownload();
			}
			else if (!reserveModelBuildDatas.Contains(modelBuildData))
			{
				reserveModelBuildDatas.Add(modelBuildData);
			}
		}

		protected override void OnSuccessDownload(AssetManager.BundleElement element)
		{
			global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData> list = reserveModelBuildDatas;
			if (list != null && list.Count >= 1)
			{
				LiveCharacterModelData liveCharacterModelData = list[0];
				reserveModelBuildDatas.RemoveAt(0);
				if (liveCharacterModelData.Character.id == modelBuildData.Character.id)
				{
					modelBuildData = liveCharacterModelData;
					StartDownload();
					return;
				}
			}
			if (reloadPendingAfterCurrent)
			{
				reloadPendingAfterCurrent = false;
				StartDownload();
				return;
			}
			bool flag = InitializeStudio();
			status = Status.Loading;
			if (studio != null)
			{
				(studio as CharacterModelRenderStudio).ChangeModel(modelBuildData, OnChangeModelFinished, immediateAssetBundle: false);
			}
		}

		protected override void OnFailureDownload(AssetManager.BundleElement element)
		{
			if (this == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData> list = reserveModelBuildDatas;
			if (list.Count >= 1)
			{
				LiveCharacterModelData liveCharacterModelData = list[0];
				reserveModelBuildDatas.RemoveAt(0);
				if (liveCharacterModelData.Character.id != modelBuildData.Character.id)
				{
					StartDownload();
					return;
				}
				modelBuildData = liveCharacterModelData;
			}
			StartDownload();
		}

		protected override global::System.Collections.Generic.List<string> GetDownloadBundles()
		{
			return modelBuildData.GetAssetBundleNames();
		}

		private void SetTextureSizeRefToParent()
		{
			if (this == null || transform == null)
			{
				return;
			}
			global::UnityEngine.RectTransform component = transform.parent.gameObject.GetComponent<global::UnityEngine.RectTransform>();
			if (component != null)
			{
				global::UnityEngine.Vector2 sizeDelta = component.sizeDelta;
				ModelRenderStudioBase modelRenderStudioBase = studio;
				int width;
				if (sizeDelta.x / sizeDelta.y * 1024f == float.PositiveInfinity)
				{
					width = int.MinValue;
				}
				else
				{
					float num = sizeDelta.x / sizeDelta.y * 1024f;
					width = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				modelRenderStudioBase.SetTextureSize(width, 1024);
			}
		}

		public void ChangeCostumeParts(UnitType unitType, MasterCostume3DDataModel costume3D)
		{
			MasterCostume3DModel masterCostume3DModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(costume3D.Id, unitType);
			if (masterCostume3DModel == null)
			{
				return;
			}
			if (costume3D.CostumePartType == CostumePartType.body)
			{
				LiveCharacterModelData liveCharacterModelData = modelBuildData;
				if (liveCharacterModelData.BodyCostumeModel.id == masterCostume3DModel.id)
				{
					return;
				}
				liveCharacterModelData.BodyCostume = costume3D;
				modelBuildData.BodyCostumeModel = masterCostume3DModel;
			}
			else if (costume3D.CostumePartType == CostumePartType.hair)
			{
				LiveCharacterModelData liveCharacterModelData2 = modelBuildData;
				if (liveCharacterModelData2.HairCostumeModel.id == masterCostume3DModel.id)
				{
					return;
				}
				liveCharacterModelData2.HairCostume = costume3D;
				modelBuildData.HairCostumeModel = masterCostume3DModel;
			}
			else if (costume3D.CostumePartType == CostumePartType.head)
			{
				LiveCharacterModelData liveCharacterModelData3 = modelBuildData;
				if (liveCharacterModelData3.AccessoryCostumeModel.id == masterCostume3DModel.id)
				{
					return;
				}
				liveCharacterModelData3.AccessoryCostume = costume3D;
				modelBuildData.AccessoryCostumeModel = masterCostume3DModel;
			}
			CheckLoading();
		}

		public void ChangeCostumeParts(UnitType unitType, MasterCostume3DDataModel hairCostume, MasterCostume3DDataModel bodyCostume, MasterCostume3DDataModel accessoryCostume)
		{
			int num;
			if (bodyCostume != null)
			{
				MasterCostume3DModel masterCostume3DModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(bodyCostume.Id, unitType);
				if (masterCostume3DModel != null)
				{
					LiveCharacterModelData liveCharacterModelData = modelBuildData;
					if (liveCharacterModelData.BodyCostumeModel.id != masterCostume3DModel.id)
					{
						liveCharacterModelData.BodyCostume = bodyCostume;
						modelBuildData.BodyCostumeModel = masterCostume3DModel;
						if (hairCostume == null)
						{
							num = 1;
							goto IL_01f3;
						}
						num = 1;
						goto IL_0131;
					}
				}
			}
			if (hairCostume != null)
			{
				num = 0;
			}
			else
			{
				num = 0;
				goto IL_01f3;
			}
			IL_0131:
			MasterCostume3DModel masterCostume3DModel2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(hairCostume.Id, unitType);
			if (masterCostume3DModel2 != null)
			{
				LiveCharacterModelData liveCharacterModelData2 = modelBuildData;
				if (liveCharacterModelData2.HairCostumeModel.id != masterCostume3DModel2.id)
				{
					liveCharacterModelData2.HairCostume = hairCostume;
					modelBuildData.HairCostumeModel = masterCostume3DModel2;
					num = 1;
				}
			}
			IL_01f3:
			if (accessoryCostume != null)
			{
				MasterCostume3DModel masterCostume3DModel3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(accessoryCostume.Id, unitType);
				if (masterCostume3DModel3 != null)
				{
					LiveCharacterModelData liveCharacterModelData3 = modelBuildData;
					if (liveCharacterModelData3.AccessoryCostumeModel.id != masterCostume3DModel3.id)
					{
						liveCharacterModelData3.AccessoryCostume = accessoryCostume;
						modelBuildData.AccessoryCostumeModel = masterCostume3DModel3;
						CheckLoading();
						return;
					}
				}
			}
			if (num != 0)
			{
				CheckLoading();
			}
		}

		public void SetHairSwap(global::Sekai.MVPlayer.MVHairSwapSpec hairSwap, bool forceReload = false, bool playSe = true)
		{
			if (modelBuildData == null)
			{
				return;
			}
			bool wasActive = modelBuildData.HairSwap != null && modelBuildData.HairSwap.IsActive;
			global::Sekai.MVPlayer.MVHairSwapSpec next = (hairSwap != null && hairSwap.IsActive) ? hairSwap.Clone() : null;
			bool nowActive = next != null;
			modelBuildData.HairSwap = next;
			if (forceReload || wasActive != nowActive)
			{
				CheckLoading(playSe);
			}
		}

		public void SetHairSwapAndParts(
			UnitType unitType,
			global::Sekai.MVPlayer.MVHairSwapSpec hairSwap,
			MasterCostume3DDataModel hairCostume,
			MasterCostume3DDataModel bodyCostume,
			MasterCostume3DDataModel accessoryCostume,
			bool forceReload = false,
			bool playSe = true)
		{
			if (modelBuildData == null)
			{
				return;
			}
			bool changed = forceReload;
			bool wasActive = modelBuildData.HairSwap != null && modelBuildData.HairSwap.IsActive;
			global::Sekai.MVPlayer.MVHairSwapSpec next = (hairSwap != null && hairSwap.IsActive) ? hairSwap.Clone() : null;
			bool nowActive = next != null;
			modelBuildData.HairSwap = next;
			if (wasActive != nowActive)
			{
				changed = true;
			}
			MasterDataManager master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			if (bodyCostume != null)
			{
				MasterCostume3DModel bodyModel = master.GetMasterCostume3DModel(bodyCostume.Id, unitType);
				if (bodyModel != null && (modelBuildData.BodyCostumeModel == null || modelBuildData.BodyCostumeModel.id != bodyModel.id))
				{
					modelBuildData.BodyCostume = bodyCostume;
					modelBuildData.BodyCostumeModel = bodyModel;
					changed = true;
				}
			}
			if (hairCostume != null)
			{
				MasterCostume3DModel hairModel = master.GetMasterCostume3DModel(hairCostume.Id, unitType);
				if (hairModel != null && (modelBuildData.HairCostumeModel == null || modelBuildData.HairCostumeModel.id != hairModel.id))
				{
					modelBuildData.HairCostume = hairCostume;
					modelBuildData.HairCostumeModel = hairModel;
					changed = true;
				}
			}
			if (accessoryCostume != null)
			{
				MasterCostume3DModel accModel = master.GetMasterCostume3DModel(accessoryCostume.Id, unitType);
				if (accModel != null && (modelBuildData.AccessoryCostumeModel == null || modelBuildData.AccessoryCostumeModel.id != accModel.id))
				{
					modelBuildData.AccessoryCostume = accessoryCostume;
					modelBuildData.AccessoryCostumeModel = accModel;
					changed = true;
				}
			}
			if (changed)
			{
				CheckLoading(playSe);
			}
		}

		private void CheckLoading(bool playSe = true)
		{
			Status status = base.status;
			if ((uint)(status + -5) >= 2u)
			{
				if (status == Status.Downloading || status == Status.Loading)
				{
					reloadPendingAfterCurrent = true;
					if (playSe)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CHANGE_COSTUME");
					}
					return;
				}
			}
			else
			{
				reloadPendingAfterCurrent = false;
				base.status = Status.Loading;
				StartDownload();
			}
			if (playSe)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CHANGE_COSTUME");
			}
		}

		private void OnChangeModelFinished()
		{
			global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData> list = reserveModelBuildDatas;
			if (list != null && list.Count >= 1)
			{
				LiveCharacterModelData liveCharacterModelData = list[0];
				reserveModelBuildDatas.RemoveAt(0);
				if (liveCharacterModelData.Character.id == modelBuildData.Character.id)
				{
					modelBuildData = liveCharacterModelData;
					StartDownload();
					return;
				}
			}
			if (reloadPendingAfterCurrent)
			{
				reloadPendingAfterCurrent = false;
				StartDownload();
				return;
			}
			if (!(loadingObj == null))
			{
				loadingObj.SetActive(value: false);
				contentRoot.alpha = 1f;
				status = Status.Show;
				if (studio != null)
				{
					ModelRenderStudioBase modelRenderStudioBase = studio;
					global::CP.SystemUtility.SafeCallback(OnChangeModel, (modelRenderStudioBase is null) ? null : (modelRenderStudioBase as CharacterModelRenderStudio));
				}
			}
		}

		public void PlayMotion(MasterGameCharacterUnit character, Model3dMotionType motionType, bool resetSpringBone = false)
		{
			if (studio != null)
			{
				(studio as CharacterModelRenderStudio).PlayMotion(character, motionType, resetSpringBone);
			}
		}

		public void PlaySystemVoice(string voiceFileName, global::System.Action onFinished)
		{
			ModelRenderStudioBase modelRenderStudioBase = studio;
			if (modelRenderStudioBase is not null && modelRenderStudioBase is CharacterModelRenderStudio)
			{
				(modelRenderStudioBase as CharacterModelRenderStudio).PlaySystemVoice(voiceFileName, onFinished);
			}
		}
	}
}
