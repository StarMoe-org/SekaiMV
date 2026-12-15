using CP;
using UnityEngine;

namespace Sekai
{
	public abstract class ScreenLayerMemberTopBase : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rightContentRoot;

		protected override void OnBoot(BootArgBase bootArg)
		{
			// SekaiMV: no home-screen Live2D character layer here.
			ScreenBootDone();
		}

		protected override void OnScreenStart()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_DIALOG_OPEN_SIDE");
			global::UnityEngine.GameObject targetObject = rightContentRoot.gameObject;
			float x = ScreenManager.Instance.ContentSize.x;
			CreateSlideAnimation(target: global::UnityEngine.Vector3.zero, targetObject: targetObject, start: new global::UnityEngine.Vector3
			{
				x = x * 1.2f,
				y = -120f
			}).Play(null);
		}

		protected override void OnExitStart()
		{
			global::UnityEngine.GameObject targetObject = rightContentRoot.gameObject;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			float x = ScreenManager.Instance.ContentSize.x;
			CreateSlideAnimation(targetObject, zero, new global::UnityEngine.Vector3
			{
				x = x * 1.2f
			}).Play(null);
		}
	}
}
