using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SoloLiveFinalConfirmContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton decideButton;

		public global::System.Action OnClickStart;

		public void Setup(MasterMusicAll musicAll, MusicDifficulty difficulty)
		{
			decideButton.onClick.RemoveAllListeners();
			decideButton.onClick.AddListener(() =>
			{
				OnClickStart();
			});
		}
	}
}
