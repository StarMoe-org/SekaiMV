using Sekai.Constants;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class SelectedCostumeView : global::UnityEngine.MonoBehaviour
	{
		public class ViewModel
		{
			public int BodyId;

			public int AccessoryId;

			public int HairId;

			public global::Sekai.UnitType SelectUnitType;

			public bool HasAccessoryUnitOverride;

			public global::Sekai.UnitType? AccessoryUnitOverride;

			public bool HasHairUnitOverride;

			public global::Sekai.UnitType? HairUnitOverride;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform bodyThumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform accessoryThumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform hairThumbnailRoot;

		public void SetUp(ViewModel viewModel)
		{
			global::Sekai.UnitType selectUnitType = viewModel.SelectUnitType;
			SetThumbnail(viewModel.BodyId, selectUnitType, bodyThumbnailRoot);
			global::Sekai.UnitType? accUnit = viewModel.HasAccessoryUnitOverride ? viewModel.AccessoryUnitOverride : (global::Sekai.UnitType?)selectUnitType;
			global::Sekai.UnitType? hairUnit = viewModel.HasHairUnitOverride ? viewModel.HairUnitOverride : (global::Sekai.UnitType?)selectUnitType;
			SetThumbnail(viewModel.AccessoryId, accUnit, accessoryThumbnailRoot);
			SetThumbnail(viewModel.HairId, hairUnit, hairThumbnailRoot);
		}

		private void SetThumbnail(int id, global::Sekai.UnitType? selectUnitType, global::UnityEngine.Transform root)
		{
			global::Sekai.UserResource resource = new global::Sekai.UserResource(id, global::Sekai.Constants.ResourceType.costume_3d, 1, 1);
			global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, root, global::Sekai.UIPartsThumbnail.Size.Manual, new global::Sekai.UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = selectUnitType
			}).Stretch();
		}
	}
}
