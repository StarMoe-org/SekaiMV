using UnityEngine;

namespace Sekai
{
	public class UIPartsMVIconGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _label3dMvObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _label2dMvObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _labelOriginalMvObj;

		public void Setup(MasterMusicAllModel musicAll)
		{
			bool active = MusicUtility.HasMusicCategoryOf(musicAll, MusicCategory.mv);
			bool active2 = MusicUtility.HasAny2DMV(musicAll);
			bool active3 = MusicUtility.HasMusicCategoryOf(musicAll, MusicCategory.original);
			_label3dMvObj.SetActive(active);
			// SekaiMV plays 3D MVs only: no 2D and original-video marks.
			_label2dMvObj.SetActive(value: false);
			_labelOriginalMvObj.SetActive(value: false);
		}

		public void Setup(MasterMusicAllModel musicAll, int musicVocalId)
		{
			int id = musicAll.Music.Id;
			bool active = MusicUtility.HasCommonMusicCategory(id, MusicCategory.mv);
			bool active2 = MusicUtility.HasWatchable2DMv(id, musicVocalId);
			bool active3 = MusicUtility.HasCommonMusicCategory(id, MusicCategory.original);
			_label3dMvObj.SetActive(active);
			// SekaiMV plays 3D MVs only: no 2D and original-video marks.
			_label2dMvObj.SetActive(value: false);
			_labelOriginalMvObj.SetActive(value: false);
		}
	}
}
