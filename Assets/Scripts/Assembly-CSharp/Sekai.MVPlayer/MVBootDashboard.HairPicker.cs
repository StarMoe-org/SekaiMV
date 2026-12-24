using System.Collections.Generic;
using System.Linq;
using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	/// <summary>Whose hair a slot borrows. The hairstyle itself is chosen on the game's costume screen, with its pictures.</summary>
	public partial class MVBootDashboard
	{
		private int hairSlot = -1;
		private Vector2 hairScroll;
		private bool hairSameBuild = true;

		private MasterGameCharacter HairWearer
		{
			get
			{
				MVOnlyDeckCharacterLocalData[] slots = MVDeck.Slots;
				return hairSlot >= 0 && hairSlot < slots.Length && slots[hairSlot].characterId != 0 ? Master.GetMasterGameCharacter(slots[hairSlot].characterId) : null;
			}
		}

		private void OpenHairPicker(int slot)
		{
			if (!ready || launcher.Busy) return;
			hairSlot = slot;
			hairScroll = Vector2.zero;
			MVHairSwapSpec spec = MVHairSwapStore.GetSlotRaw(slot);
			hairSameBuild = spec == null || MVHairCatalog.IsSameFigureGroup(HairWearer, Master.GetMasterGameCharacter(spec.donorCharacterId));
		}

		private void CloseHairPicker()
		{
			hairSlot = -1;
		}

		private void DrawHairPicker()
		{
			MasterGameCharacter wearer = HairWearer;
			if (wearer == null)
			{
				CloseHairPicker();
				return;
			}
			MVHairSwapSpec spec = MVHairSwapStore.GetSlotRaw(hairSlot);
			Rect area = G.Area;
			float w = Mathf.Min(area.width - 24f, 920f);
			float inner = w - 48f;
			const float footer = 72f;
			float content = LayoutDonors(inner, false, wearer, spec);
			float h = Mathf.Min(area.height - 24f, 88f + content + footer);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - h / 2f, w, h);
			G.FloatingPanel(box, 22f);

			Rect close = new Rect(box.xMax - 24f - 44f, box.y + 22f, 44f, 44f);
			if (G.Button(close, null, ReSekaiIcon.Close, G.Look.Panel, false, "关闭", null, 0, ReSekaiIcon.None, null, null, 22f))
			{
				CloseHairPicker();
				return;
			}
			float titleWidth = close.x - box.x - 24f - 12f;
			G.Line(new Rect(box.x + 24f, box.y + 20f, titleWidth, 26f), $"为{CharacterName(wearer)}换上哪位角色的发型？", 17, G.TextColor, true);
			G.Line(new Rect(box.x + 24f, box.y + 46f, titleWidth, 20f), spec == null ? "请先选择角色，再到换装界面中按图片挑选发型" : "当前：" + MVHairCatalog.Describe(spec), 12,
				spec == null ? G.TextDim : G.AccentInk);

			Rect view = new Rect(box.x + 24f, box.y + 82f, w - 36f, h - 82f - footer);
			float width = Mathf.Min(G.BeginScroll(35, view, ref hairScroll, content), inner);
			LayoutDonors(width, true, wearer, spec);
			G.EndScroll();

			var buttons = new G.Row(box.x + 24f, box.xMax - 24f, box.yMax - footer, footer, 8f);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && spec != null;
			const string goLabel = "挑选发型", clearLabel = "恢复原有发型";
			if (G.Button(buttons.FromRight(G.ButtonWidth(goLabel, ReSekaiIcon.Eye, 13, 44f, null, ReSekaiIcon.None, null, true, 18f), 44f), goLabel, ReSekaiIcon.Eye, G.Look.Accent, false,
				"打开游戏的换装界面，来源角色的发型排在自身发型之后", null, 13, ReSekaiIcon.None, null, true))
			{
				int slot = hairSlot;
				CloseHairPicker();
				OpenCostume(slot, CostumePartType.hair);
			}
			if (G.Button(buttons.FromRight(G.ButtonWidth(clearLabel, ReSekaiIcon.Undo, 13, 44f, null, ReSekaiIcon.None, null, false, 14f), 44f), clearLabel, ReSekaiIcon.Undo, G.Look.Line, false, null, null, 13))
			{
				MVHairSwapStore.ClearSlot(hairSlot);
				MVPresets.KeepSong();
				Notice($"{CharacterName(wearer)}已恢复为自己的发型", ReSekaiToastKind.Success);
			}
			GUI.enabled = enabled;
		}

		/// <summary>The characters by unit; draws them, or only measures. Returns the height.</summary>
		private float LayoutDonors(float width, bool draw, MasterGameCharacter wearer, MVHairSwapSpec spec)
		{
			float y = 0f;
			if (draw)
			{
				const string label = "仅显示同体型角色";
				Rect toggle = new Rect(width - 44f, 4f, 44f, 24f);
				G.Text(new Rect(0f, 4f, toggle.x - 10f, 24f), label, 13, G.TextDim, false, TextAnchor.MiddleRight);
				hairSameBuild = G.Switch(toggle, hairSameBuild, 0x7920, "体型相同的角色头型接近，发型更合适");
			}
			y += 38f;

			bool wide = width >= 620f;
			float unitWidth = 0f;
			foreach (string unitName in UnitNames.Values) unitWidth = Mathf.Max(unitWidth, G.Measure(unitName, 13) + 4f);
			float gridX = wide ? unitWidth + 14f : 0f;
			// As many to a row as the longest name allows (six at most): a narrow window had six cells too small for
			// 日野森志歩 or 小豆沢こはね and cut them.
			float nameWidth = 0f;
			foreach (MasterGameCharacter c in Master.GetMasterGameCharacterList()) nameWidth = Mathf.Max(nameWidth, G.Measure(CharacterName(c), 12, true, ReSekaiFont.Game));
			float room = width - gridX;
			int fit = Mathf.FloorToInt((room + 6f) / (nameWidth + 12f + 8f + 6f));
			int perRow = wide ? Mathf.Clamp(fit, 2, 6) : Mathf.Clamp(Mathf.Min(fit, (int)(width / 112f)), 2, 6);
			float cell = (room - 6f * (perRow - 1)) / perRow;
			foreach (IGrouping<UnitType, MasterGameCharacter> unit in Master.GetMasterGameCharacterList().OrderBy(c => c.id)
				.Where(c => !hairSameBuild || MVHairCatalog.IsSameFigureGroup(wearer, c)).GroupBy(c => c.UnitType))
			{
				if (draw) G.Line(new Rect(0f, y, wide ? unitWidth : width, wide ? 40f : 20f), UnitName(unit.Key), 13, G.TextDim);
				if (!wide) y += 22f;
				int i = 0;
				foreach (MasterGameCharacter donor in unit)
				{
					Rect r = new Rect(gridX + i % perRow * (cell + 6f), y + i / perRow * 46f, cell, 40f);
					i++;
					if (!draw) continue;
					bool chosen = spec != null && spec.donorCharacterId == donor.id;
					if (G.Click(r, 0x7A00 + donor.id, out bool hover, out bool down) && !chosen)
					{
						MVHairSwapStore.SetDonorCharacter(hairSlot, donor.id);
						UseSlots();
						MVPresets.KeepSong();
					}
					if (Event.current.type != EventType.Repaint) continue;
					G.Round(r, 10f, chosen ? Color.Lerp(G.PanelColor, G.AccentColor, 0.12f) : hover && !down ? G.SelectedColor : G.Raised);
					if (chosen) G.RoundOutline(r, 10f, 2f, G.AccentLight);
					G.Line(new Rect(r.x + 6f, r.y, r.width - 12f, r.height), CharacterName(donor), 12, G.TextColor, chosen, TextAnchor.MiddleCenter, ReSekaiFont.Game);
				}
				y += (i + perRow - 1) / perRow * 46f + 4f;
			}
			return y;
		}
	}
}
