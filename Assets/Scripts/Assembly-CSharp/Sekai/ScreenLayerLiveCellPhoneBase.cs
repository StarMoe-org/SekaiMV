using System;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public abstract class ScreenLayerLiveCellPhoneBase : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform contentRoot;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform cellPhoneTransform;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform[] positions;

		public const global::DG.Tweening.Ease AnimationEasing = global::DG.Tweening.Ease.OutQuad;

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		public void RemoveScreen()
		{
			ScreenManager.Instance.RemoveScreen(screenData.ScreenType);
			ScreenExitDone();
		}

		protected void AllContentDeactivate()
		{
			foreach (global::UnityEngine.Transform item in contentRoot)
			{
				item.gameObject.SetActive(value: false);
			}
		}

		protected virtual void MoveToTargetPosition(int positionIndex)
		{
			global::UnityEngine.Transform[] array = positions;
			if (array.Length > positionIndex)
			{
				global::UnityEngine.Vector3 localPosition = array[positionIndex].localPosition;
				global::UnityEngine.Vector3 localScale = positions[positionIndex].localScale;
				global::UnityEngine.Vector3 vector = positions[positionIndex].localRotation.eulerAngles;
				global::UnityEngine.Vector3 endValue = vector;
				global::DG.Tweening.Tweener tweener = cellPhoneTransform.DOLocalMove(localPosition, 0.2f).SetEase(global::DG.Tweening.Ease.OutQuad);
				global::DG.Tweening.Tweener tweener2 = cellPhoneTransform.DOScale(localScale, 0.2f).SetEase(global::DG.Tweening.Ease.OutQuad);
				cellPhoneTransform.DORotate(endValue, 0.2f).SetEase(global::DG.Tweening.Ease.OutQuad);
			}
			else
			{
				global::CP.LogUtility.LogError("指定のIndexの座標オブジェクトが存在しない");
			}
		}

		protected void WarpToTargetPosition(int positionIndex, global::UnityEngine.Transform rectTransform)
		{
			global::UnityEngine.Transform[] array = positions;
			if (array.Length > positionIndex)
			{
				rectTransform.localPosition = array[positionIndex].localPosition;
				rectTransform.localScale = positions[positionIndex].localScale;
				global::UnityEngine.Vector3 vector = positions[positionIndex].localRotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				rectTransform.localRotation = global::UnityEngine.Quaternion.Euler(vector2.x, vector2.y, vector2.z);
			}
			else
			{
				global::CP.LogUtility.LogError("指定のIndexの座標オブジェクトが存在しない");
			}
		}
	}
}
