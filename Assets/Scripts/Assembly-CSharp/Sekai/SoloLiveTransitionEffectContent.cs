using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SoloLiveTransitionEffectContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator tapEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator startEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator buttonEfect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage cellPhoneLightImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] cellPhoneMaskImages;

		public bool SuppressAwakeStopEffect { get; set; }

		private void Awake()
		{
			if (SuppressAwakeStopEffect)
			{
				SuppressAwakeStopEffect = false;
			}
			else
			{
				StopAllEffect();
			}
		}

		public void Setup()
		{
			cellPhoneLightImage.texture = AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>(AssetBundleNames.GetSoloTransitionEffectBundleName(), "tex_smartphone_light");
			global::Sekai.UI.CustomRawImage[] array = cellPhoneMaskImages;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].texture = AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>(AssetBundleNames.GetSoloTransitionEffectBundleName(), "tex_smartphone_mask");
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void PlayButtonEffect()
		{
			buttonEfect.gameObject.SetActive(value: true);
		}

		public void PlayTapEffect()
		{
			StopAllEffect();
			tapEffect.gameObject.SetActive(value: true);
			tapEffect.Play(0);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayStartEffect(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			startEffect.gameObject.SetActive(value: false);
			startEffect.gameObject.SetActive(value: true);
			startEffect.Play(0);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public void StopAllEffect()
		{
			tapEffect.gameObject.SetActive(value: false);
			startEffect.gameObject.SetActive(value: false);
			buttonEfect.gameObject.SetActive(value: false);
		}

		public void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(AssetBundleNames.GetSoloTransitionEffectBundleName());
		}
	}
}
