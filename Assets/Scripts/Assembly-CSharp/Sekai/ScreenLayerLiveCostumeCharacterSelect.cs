using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Sekai.UI;

namespace Sekai
{
	public class ScreenLayerLiveCostumeCharacterSelect : ScreenLayerCharacterSelectBase
	{
		private ScreenLayerLiveCostumeSelect.BootData costumeSelectBootData = new ScreenLayerLiveCostumeSelect.BootData();

		private CharacterSelectCellBase selectCell;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> bodyAllMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CostumeSelectCell.ViewData> headAllMap;

		protected override void OnBoot(BootArgBase bootArg)
		{
			base.OnBoot(bootArg);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.IsExecutingSerialAPI())
			{
				StartCoroutine(WaitForAPI());
				return;
			}
			ScreenBootDone();
			// SekaiMV: no tutorial slides here.
		}

		private global::System.Collections.IEnumerator WaitForAPI()
		{
			while (global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.IsExecutingSerialAPI())
			{
				yield return null;
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			base.OnInitComponent();
		}

		protected override void CreateScreen(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData tab, global::System.Action<global::Sekai.CharacterSelectCellBase> onClickCell)
		{
			base.CreateScreen(tab, onClickCell);
		}

		protected override void OnScreenStart()
		{
			base.OnScreenStart();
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
			base.OnExitStart();
		}

		protected override void OnExited()
		{
			base.OnExited();
		}

		protected override void OnExitScene()
		{
		}

		protected override void OnSelectedTab(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData tab)
		{
			base.OnSelectedTab(tab);
			CreateScreen(tab, OnClickCharacterCell);
		}

		private void OnClickCharacterCell(CharacterSelectCellBase clickCell)
		{
			selectCell = clickCell;
			if (CostumeUtility.IsChangeableUnit(clickCell.MasterCharacter))
			{
				LiveCostumeUnitSelectDialog liveCostumeUnitSelectDialog = ScreenManager.Instance.Show1ButtonDialog<LiveCostumeUnitSelectDialog>(DialogType.LiveCostumeUnitSelectDialog, null);
				liveCostumeUnitSelectDialog.Setup(selectCell.MasterCharacter);
				liveCostumeUnitSelectDialog.OnSelectCharacter = OnSelectUnit;
			}
			else
			{
				CharacterSelectCellBase characterSelectCellBase = selectCell;
				TransitionCostumeSelect(characterSelectCellBase, characterSelectCellBase.MasterCharacter.UnitType);
			}
		}

		private void OnSelectUnit(MasterGameCharacter masterGameCharacter, UnitType unitType)
		{
			TransitionCostumeSelect(selectCell, unitType);
		}

		private void TransitionCostumeSelect(CharacterSelectCellBase targetCell, UnitType unitType)
		{
			foreach (CharacterSelectCellBase currentCell in currentCells)
			{
				if (currentCell.Equals(targetCell))
				{
					currentCell.EndAnimationForSelect();
				}
				else
				{
					currentCell.EndAnimation();
				}
			}
			MasterGameCharacter masterCharacter = targetCell.MasterCharacter;
			ScreenLayerLiveCostumeSelect.BootData bootData = costumeSelectBootData;
			bootData.CharacterId = masterCharacter.id;
			bootData.UnitType = unitType;
			ScreenManager.Instance.BootArgObject = costumeSelectBootData;
			ScreenManager.Instance.PushUIScreen(MenuScreenType.LiveCostumeSelect);
			ScreenLayerLiveCostumeSelect layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerLiveCostumeSelect>(MenuScreenType.LiveCostumeSelect);
		}
	}
}
