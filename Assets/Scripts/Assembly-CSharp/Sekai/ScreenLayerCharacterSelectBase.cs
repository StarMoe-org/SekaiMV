using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using CP.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public abstract class ScreenLayerCharacterSelectBase : ScreenLayer
	{
		public class TabCellData : global::Sekai.UI.UIPartsLeftTabListUnitLogoCell.LogoViewData
		{
			public TabCellData(UnitType unitType)
				: base(unitType, string.Empty)
			{
			}
		}

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsLeftTabList tabList;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform characterRoot;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform backyard;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject characterPrefabS;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject characterPrefabM;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh messageText;

		protected global::System.Collections.Generic.List<global::Sekai.ScreenLayerCharacterSelectBase.TabCellData> tabs;

		protected TabCellData currentTab;

		protected global::System.Collections.Generic.Dictionary<int, global::Sekai.CharacterSelectCellBase> cells;

		protected global::System.Collections.Generic.List<global::Sekai.CharacterSelectCellBase> currentCells;

		protected global::UnityEngine.UI.HorizontalLayoutGroup characterLayoutGroup;

		protected override void OnBoot(BootArgBase bootArg)
		{
			cells = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CharacterSelectCellBase>();
			characterLayoutGroup = characterRoot.GetComponent<global::UnityEngine.UI.HorizontalLayoutGroup>();
		}

		protected override void OnInitComponent()
		{
			CreateTab();
			if (messageText != null && !messageText.WordingKey.IsNullOrEmpty())
			{
				ChangeMessageText(WordingManager.Get(messageText.WordingKey));
			}
		}

		public void ChangeMessageText(string text)
		{
			if (messageText != null)
			{
				messageText.SetText(text);
			}
		}

		protected void CreateTab()
		{
			if (currentTab != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ScreenLayerCharacterSelectBase.TabCellData> list = tabs;
				tabList.Initialize(list.ToArray(), currentTab);
			}
			else
			{
				tabs = new global::System.Collections.Generic.List<global::Sekai.ScreenLayerCharacterSelectBase.TabCellData>();
				tabs.Add(new TabCellData(UnitType.piapro));
				tabs.Add(new TabCellData(UnitType.light_sound));
				tabs.Add(new TabCellData(UnitType.idol));
				tabs.Add(new TabCellData(UnitType.street));
				tabs.Add(new TabCellData(UnitType.theme_park));
				tabs.Add(new TabCellData(UnitType.school_refusal));
				currentTab = tabs[0];
				global::System.Collections.Generic.List<global::Sekai.ScreenLayerCharacterSelectBase.TabCellData> list2 = tabs;
				tabList.Initialize(list2.ToArray(), currentTab);
				tabList.OnSelectCell = OnSelectedTab;
			}
			OnSelectedTab(currentTab);
		}

		protected virtual void OnSelectedTab(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData tab)
		{
			if (tab != null)
			{
				currentTab = tab as TabCellData;
				if (tab is TabCellData)
				{
					TabCellData tabCellData = tab as TabCellData;
				}
			}
			else
			{
				currentTab = null;
			}
		}

		protected virtual void CreateScreen(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData tab, global::System.Action<global::Sekai.CharacterSelectCellBase> onClickCell)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> unitCharacters = CharacterUtility.GetUnitCharacters((tab as global::Sekai.UI.UIPartsLeftTabListUnitLogoCell.LogoViewData).UnitType);
			foreach (CharacterSelectCellBase value in cells.Values)
			{
				value.transform.SetParent(backyard);
			}
			int count = unitCharacters.Count;
			global::UnityEngine.UI.HorizontalLayoutGroup horizontalLayoutGroup = characterLayoutGroup;
			global::UnityEngine.GameObject prefab = ((count >= 5) ? characterPrefabS : characterPrefabM);
			horizontalLayoutGroup.enabled = true;
			currentCells = new global::System.Collections.Generic.List<global::Sekai.CharacterSelectCellBase>();
			global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter>.Enumerator enumerator2 = unitCharacters.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator2.MoveNext())
				{
					MasterGameCharacter current = enumerator2.Current;
					if (cells.ContainsKey(current.id))
					{
						cells[current.id].transform.SetParent(characterRoot);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.CharacterSelectCellBase> dictionary = cells;
						currentCells.Add(dictionary[current.id]);
					}
					else
					{
						CharacterSelectCellBase characterSelectCellBase = global::CP.GameObjectUtility.Instantiate<CharacterSelectCellBase>(prefab, characterRoot, "character" + current.id);
						characterSelectCellBase.Setup(current, num);
						characterSelectCellBase.Enabled = true;
						characterSelectCellBase.OnClick = onClickCell;
						cells.Add(current.id, characterSelectCellBase);
						currentCells.Add(characterSelectCellBase);
					}
					num++;
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
			characterLayoutGroup.CalculateLayoutInputHorizontal();
			characterLayoutGroup.CalculateLayoutInputVertical();
			characterLayoutGroup.SetLayoutHorizontal();
			characterLayoutGroup.SetLayoutVertical();
			global::UnityEngine.Transform transform = characterLayoutGroup.transform;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
			global::UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			characterLayoutGroup.enabled = false;
			foreach (CharacterSelectCellBase currentCell in currentCells)
			{
				currentCell.StartAnimation();
			}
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
			foreach (CharacterSelectCellBase value in cells.Values)
			{
				UnityEngine.Object.Destroy(value.gameObject);
			}
			cells.Clear();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("character/character_select");
		}

		protected override void OnExitScene()
		{
		}

		protected bool EnabledCharacterForBeta1(int characterId)
		{
			return true;
		}

		protected void SetCurrentTab(int index)
		{
			currentTab = tabs[index];
		}
	}
}
