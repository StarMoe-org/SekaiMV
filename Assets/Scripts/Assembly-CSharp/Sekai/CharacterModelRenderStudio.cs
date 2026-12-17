using System;
using System.Collections;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Core;
using Sekai.Core.Model;
using Sekai.Live;
using Sekai.Rendering.Setup3DUtility;
using UnityEngine;

namespace Sekai
{
	public class CharacterModelRenderStudio : ModelRenderStudioBase
	{
		private global::Sekai.Core.Model.MotionController motionController;

		private global::Sekai.Core.CharacterModel characterModel;

		private global::System.Collections.IEnumerator changeModelRoutine;

		private global::System.Collections.IEnumerator playMotionCoreCoroutine;

		private global::System.Collections.IEnumerator playSystemVoiceCoreCoroutine;

		private LiveCharacterModelData currentModelData;

		public float CameraOffsetPosition { get; set; }

		public bool Hold { get; set; }

		public void ChangeModel(LiveCharacterModelData modelData, global::System.Action onFinished, bool immediateAssetBundle = true)
		{
			LiveCharacterModelData modelData2 = modelData.DeepCopy();
			global::System.Collections.IEnumerator enumerator = changeModelRoutine;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
				changeModelRoutine = null;
			}
			changeModelRoutine = ChangeModelCore(modelData2, onFinished, immediateAssetBundle);
			StartCoroutine(changeModelRoutine);
		}

		public global::System.Collections.IEnumerator ChangeModelCore(LiveCharacterModelData modelData, global::System.Action onFinished, bool immediateAssetBundle = true)
		{
			LiveCharacterModelData liveCharacterModelData = modelData;
			if (liveCharacterModelData == null)
			{
				yield break;
			}
			currentModelData = liveCharacterModelData;
			// SekaiMV: this face may be given other hair later, while its bundle is open: that takes readable meshes.
			global::System.Threading.Tasks.Task readable = global::Sekai.MVPlayer.MVHairSwapRequest.PrepareReadable(global::Sekai.MVPlayer.MVHairSwapRequest.FaceBundleOf(liveCharacterModelData));
			while (!readable.IsCompleted)
			{
				yield return null;
			}
			if (liveCharacterModelData.HairSwap != null)
			{
				// The model on show stays until the borrowed hair is ready.
				yield return global::Cysharp.Threading.Tasks.UniTaskExtensions.ToCoroutine(global::Sekai.MVPlayer.MVHairSwapper.PrepareAsync(new LiveCharacterModelData[1] { liveCharacterModelData }));
			}
			float num = modelData.Character.height;
			float heightRate = ((num + -160f) * 0.5f + 160f) / num;
			if (this.characterModel != null)
			{
				DisposeModelAssets();
				global::Sekai.Core.CharacterModel characterModel = this.characterModel;
				LiveCharacterModelData modelData2 = modelData;
				global::UnityEngine.Transform parent = stageRoot;
				float heightRate2 = heightRate;
				bool flag = immediateAssetBundle;
				this.characterModel = global::Sekai.Live.ModelUtility.UpdateCharacterModel(lightData: CharacterLightData, characterModel: characterModel, modelData: modelData2, characterInfo: default, position: global::UnityEngine.Vector3.zero, parent: parent, heightRate: heightRate2, immediateAssetBundle: flag, combineMesh: false);
			}
			else
			{
				yield return UnloadModel();
				LiveCharacterModelData characterModelData = modelData;
				global::UnityEngine.Transform parent2 = stageRoot;
				float heightRate3 = heightRate;
				bool flag2 = immediateAssetBundle;
				this.characterModel = global::Sekai.Live.ModelUtility.CreateCharacterModel(characterLightData: CharacterLightData, loadType: global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.OutGame, characterModelData: characterModelData, characterInfo: default, parent: parent2, position: global::UnityEngine.Vector3.zero, heightRate: heightRate3, immediateAssetBundle: flag2);
			}
			global::Sekai.MVPlayer.MVHairSwapper.ReleasePrepared();
			this.characterModel.SetupFormation(0);
			this.characterModel.SetupHairShadow(useHairShadow: true);
			model = this.characterModel.gameObject;
			global::Sekai.Core.Model.MotionController motionController = model.gameObject.GetComponent<global::Sekai.Core.Model.MotionController>();
			if (motionController is null)
			{
				motionController = model.gameObject.AddComponent<global::Sekai.Core.Model.MotionController>();
			}
			this.motionController = motionController;
			this.motionController.Setup();
			if (Hold)
			{
				global::Sekai.Core.HoldPosition holdPosition = this.characterModel.gameObject.GetComponent<global::Sekai.Core.HoldPosition>();
				global::Sekai.Core.CharacterModel characterModel2 = this.characterModel;
				if (holdPosition is null)
				{
					holdPosition = characterModel2.gameObject.AddComponent<global::Sekai.Core.HoldPosition>();
					characterModel2 = this.characterModel;
				}
				holdPosition.Setup(characterModel2);
			}
			global::CP.GameObjectUtility.ChangeLayer(model, gameObject.layer, includeChildren: true);
			global::CP.SystemUtility.SafeCallback(onFinished);
			global::Cysharp.Threading.Tasks.UniTask.Void(async () =>
			{
				global::UnityEngine.Renderer[] meshRenderers = this.characterModel.GetComponentsInChildren<global::UnityEngine.Renderer>();
				global::UnityEngine.Renderer[] array = meshRenderers;
				if (array.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						array[(nint)num2].enabled = false;
						if (num3 + 1 >= array.Length)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
				await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
				CharacterModelRenderStudio characterModelRenderStudio = this;
				if (characterModelRenderStudio.currentModelData == modelData && !(characterModelRenderStudio.characterModel == null))
				{
					this.characterModel.CalmDownSpringBone();
					global::UnityEngine.Renderer[] array2 = meshRenderers;
					if (array2.Length >= 1)
					{
						long num4 = 0L;
						int num5 = 0;
						while (true)
						{
							array2[(nint)num4].enabled = true;
							if (num5 + 1 >= array2.Length)
							{
								break;
							}
							num4 = (uint)(num5 + 1);
							num5++;
						}
					}
				}
			});
		}

		private void DisposeModelAssets()
		{
			if (characterModel != null)
			{
				characterModel.DisposeSpringManagers();
				characterModel.UnloadAssetBundles();
			}
		}

		protected override global::System.Collections.IEnumerator UnloadModel()
		{
			CharacterModelRenderStudio characterModelRenderStudio = this;
			characterModelRenderStudio.DisposeModelAssets();
			characterModelRenderStudio.characterModel = null;
			if (characterModelRenderStudio.model != null)
			{
				UnityEngine.Object.Destroy(characterModelRenderStudio.model);
				characterModelRenderStudio.model = null;
			}
			yield return null;
		}

		public void PlayMotion(MasterGameCharacterUnit character, Model3dMotionType motionType, bool resetSpringBone = false, bool forceUpdate = true)
		{
			StartMotion(PlayMotionCore(character, motionType, resetSpringBone, forceUpdate));
		}

		public void PlayMotionByBundleName(string bundleName, bool resetSpringBone = false, bool forceUpdate = true)
		{
			if (string.IsNullOrEmpty(bundleName)) return;
			StartMotion(PlayMotionCore(null, default, resetSpringBone, forceUpdate, bundleName));
		}

		private void StartMotion(IEnumerator routine)
		{
			if (playMotionCoreCoroutine != null)
			{
				StopCoroutine(playMotionCoreCoroutine);
			}
			playMotionCoreCoroutine = routine;
			StartCoroutine(playMotionCoreCoroutine);
		}

		private IEnumerator PlayMotionCore(MasterGameCharacterUnit character, Model3dMotionType motionType, bool resetSpringBone, bool forceUpdate, string bundleName = null)
		{
			while (motionController == null)
			{
				yield return null;
			}
			// Keep the normal (potentially random) lookup at playback time. Explicit previews never use its fallback.
			bundleName ??= AssetBundleNames.GetModel3DMotionBundleName(character, motionType);
			if (!forceUpdate && motionController.GetCurrentMotionBundleName(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION) == bundleName)
			{
				yield break;
			}
			motionController.ChangeMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.FACIAL, bundleName, "face", "face_loop");
			motionController.ChangeMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION, bundleName, "motion", "motion_loop");
			if (resetSpringBone)
			{
				global::DG.Tweening.DOVirtual.DelayedCall(0f, () =>
				{
					characterModel?.CalmDownSpringBone();
				});
			}
		}

		public override global::System.Collections.IEnumerator Destroy()
		{
			global::System.Collections.IEnumerator enumerator = playMotionCoreCoroutine;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
				playMotionCoreCoroutine = null;
			}
			global::System.Collections.IEnumerator enumerator2 = playSystemVoiceCoreCoroutine;
			if (enumerator2 != null)
			{
				StopCoroutine(enumerator2);
				playSystemVoiceCoreCoroutine = null;
			}
			return base.Destroy();
		}

		public void PlaySystemVoice(string voiceFileName, global::System.Action onFinished)
		{
			global::System.Collections.IEnumerator enumerator = playSystemVoiceCoreCoroutine;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
				playSystemVoiceCoreCoroutine = null;
			}
			playSystemVoiceCoreCoroutine = PlaySystemVoiceCore(voiceFileName, onFinished);
			StartCoroutine(playSystemVoiceCoreCoroutine);
		}

		private global::System.Collections.IEnumerator PlaySystemVoiceCore(string voiceFileName, global::System.Action onFinished)
		{
			while (motionController == null)
			{
				yield return null;
			}
			CharacterUtility.PlaySystemVoice(voiceFileName, onFinished, (global::CriWare.CriAtomExOutputAnalyzer analyzer) =>
			{
				motionController.SetLipSync(analyzer);
			});
		}
	}
}
