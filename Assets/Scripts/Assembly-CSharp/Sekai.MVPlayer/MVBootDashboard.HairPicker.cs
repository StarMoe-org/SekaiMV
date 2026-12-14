using System;
using System.Collections.Generic;
using System.Linq;
using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	public partial class MVBootDashboard
	{
		private int hairSlot = -1;
		private int hairDonorCharId;
		private Vector2 hairScroll;
		private bool hairOnlySameFigure = true;

		private void OpenHairPicker(int slot)
		{
			if (!ready || launcher.Busy) return;
			hairSlot = slot;
			hairScroll = Vector2.zero;

			MVOnlyDeckCharacterLocalData[] slots = MVDeck.Slots;
			MasterGameCharacter targetChar = slot >= 0 && slot < slots.Length && slots[slot].characterId != 0
				? Master.GetMasterGameCharacter(slots[slot].characterId) : null;

			MVHairSwapSpec existing = MVHairSwapStore.GetSlotRaw(slot);
			if (existing != null && existing.HasDonorCharacter)
			{
				hairDonorCharId = existing.donorCharacterId;
				MasterGameCharacter donor = Master.GetMasterGameCharacter(hairDonorCharId);
				if (targetChar != null && donor != null && !MVHairSwapStore.IsSameFigureGroup(targetChar, donor))
				{
					hairOnlySameFigure = false;
				}
			}
			else
			{
				hairDonorCharId = 0;
				hairOnlySameFigure = true;
			}
		}

		private void CloseHairPicker()
		{
			hairSlot = -1;
		}

		private void DrawHairPicker()
		{
			Rect area = G.Area;
			float w = Mathf.Min(area.width - 24f, 920f);
			float maxHeight = area.height - 24f;
			float inner = w - 48f;

			MVOnlyDeckCharacterLocalData[] slots = MVDeck.Slots;
			MasterGameCharacter targetChar = hairSlot >= 0 && hairSlot < slots.Length && slots[hairSlot].characterId != 0
				? Master.GetMasterGameCharacter(slots[hairSlot].characterId) : null;
			MVHairSwapSpec raw = MVHairSwapStore.GetSlotRaw(hairSlot);
			if (raw != null && raw.HasDonorCharacter)
			{
				hairDonorCharId = raw.donorCharacterId;
			}

			float content = LayoutHairPicker(inner, false, targetChar, raw);
			float h = Mathf.Min(maxHeight, 88f + content + 24f);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - h / 2f, w, h);
			G.FloatingPanel(box, 22f);

			Rect tile = new Rect(box.x + 24f, box.y + 24f, 36f, 36f);
			G.Round(tile, 10f, G.Accent(0.18f));
			G.Text(tile, (hairSlot + 1).ToString(), 15, G.AccentColor, false, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);

			float closeX = box.xMax - 24f - 44f;
			float headerRight = closeX - 10f;
			if (raw != null && raw.HasDonorCharacter)
			{
				string clearLabel = raw.IsActive ? "恢复原发型" : "取消来源";
				float clearW = G.ButtonWidth(clearLabel, ReSekaiIcon.Undo, 13, 38f, null, ReSekaiIcon.None, null, false, 12f);
				Rect clearRect = new Rect(headerRight - clearW, box.y + 25f, clearW, 38f);
				if (G.Button(clearRect, clearLabel, ReSekaiIcon.Undo, G.Look.Danger, false, "清除该位置的发型移植来源并恢复原发型", null, 13))
				{
					MVHairSwapStore.ClearSlot(hairSlot);
					MVPresets.KeepSong();
					hairDonorCharId = 0;
					raw = null;
					launcher.Status = $"位置 {hairSlot + 1} 已恢复原本发型";
				}
				headerRight = clearRect.x - 8f;
			}
			if (G.Button(new Rect(closeX, box.y + 22f, 44f, 44f), null, ReSekaiIcon.Close, G.Look.Panel, false, "关闭", null, 0, ReSekaiIcon.None, null, null, 22f))
			{
				CloseHairPicker();
				return;
			}

			string targetName = targetChar != null ? CharacterName(targetChar) : "角色";
			float titleW = Mathf.Max(80f, headerRight - (tile.xMax + 14f));
			G.Line(new Rect(tile.xMax + 14f, box.y + 20f, titleW, 24f), $"位置 {hairSlot + 1} · 给 {targetName} 移植其他角色发型", 17, G.TextColor, true);
			string sub = raw != null && raw.IsActive
				? "当前移植：" + MVHairSwapStore.Describe(raw)
				: raw != null && raw.HasDonorCharacter
					? $"已选来源：{MVHairSwapStore.GetCharacterDisplayName(raw.donorCharacterId)} · 进入「换装」挑选具体发型"
					: "选择发型来源角色后，即可在「换装」界面直接按缩略图挑选发型";
			G.Line(new Rect(tile.xMax + 14f, box.y + 44f, titleW, 18f), sub, 12, raw != null ? G.AccentColor : G.TextDim);

			Rect view = new Rect(box.x + 24f, box.y + 82f, w - 24f - 12f, h - 82f - 22f);
			float scrollW = Mathf.Min(G.BeginScroll(35, view, ref hairScroll, content), inner);
			bool openCostumeNow = LayoutHairPickerAndCheckOpen(scrollW, targetChar, raw);
			G.EndScroll();

			if (openCostumeNow)
			{
				int slotToOpen = hairSlot;
				CloseHairPicker();
				OpenCostume(slotToOpen, CostumePartType.hair);
			}
		}

		private bool LayoutHairPickerAndCheckOpen(float width, MasterGameCharacter targetChar, MVHairSwapSpec raw)
		{
			bool openCostume = false;
			LayoutHairPickerCore(width, true, targetChar, raw, ref openCostume);
			return openCostume;
		}

		private float LayoutHairPicker(float width, bool draw, MasterGameCharacter targetChar, MVHairSwapSpec raw)
		{
			bool unused = false;
			return LayoutHairPickerCore(width, draw, targetChar, raw, ref unused);
		}

		private float LayoutHairPickerCore(float width, bool draw, MasterGameCharacter targetChar, MVHairSwapSpec raw, ref bool openCostume)
		{
			float y = 0f;
			bool wide = width >= 620f;

			// Step 1 (only step in this modal): choose donor source character.
			if (draw)
			{
				string figNote = hairOnlySameFigure ? "同体型筛选（女→女 / 男→男，骨架最契合）" : "已显示全部体型（跨体型可能需手动微调）";
				Heading(new Rect(0f, y, Mathf.Max(120f, width - 132f), 24f), "选择发型来源角色", figNote);
				Rect figToggle = new Rect(width - 44f, y, 44f, 24f);
				G.Text(new Rect(figToggle.x - 76f, y, 68f, 24f), "仅同体型", 12, G.TextDim, false, TextAnchor.MiddleRight);
				bool nextOnlySame = G.Switch(figToggle, hairOnlySameFigure, 0x7920, "仅列出同体型角色（推荐）");
				if (nextOnlySame != hairOnlySameFigure)
				{
					hairOnlySameFigure = nextOnlySame;
				}
			}
			y += 32f;

			float labelWidth = wide ? 170f : 0f;
			float gridX = wide ? labelWidth + 12f : 0f;
			float gridWidth = width - gridX;
			int perRow = wide ? 6 : Mathf.Max(2, (int)(gridWidth / 112f));
			float cell = (gridWidth - 6f * (perRow - 1)) / perRow;
			int clickedCharId = 0;

			IEnumerable<MasterGameCharacter> donorCandidates = Master.GetMasterGameCharacterList().OrderBy(c => c.id);
			if (hairOnlySameFigure && targetChar != null)
			{
				donorCandidates = donorCandidates.Where(c => MVHairSwapStore.IsSameFigureGroup(targetChar, c));
			}

			foreach (IGrouping<UnitType, MasterGameCharacter> group in donorCandidates.GroupBy(c => c.UnitType))
			{
				List<MasterGameCharacter> members = group.ToList();
				if (members.Count == 0) continue;
				if (!wide)
				{
					if (draw) G.Line(new Rect(0f, y, width, 20f), UnitName(group.Key), 12, G.TextDim);
					y += 22f;
				}
				int rows = (members.Count + perRow - 1) / perRow;
				if (draw)
				{
					if (wide) G.Line(new Rect(0f, y, labelWidth, 38f), UnitName(group.Key), 12, G.TextDim);
					for (int i = 0; i < members.Count; i++)
					{
						MasterGameCharacter c = members[i];
						Rect r = new Rect(gridX + i % perRow * (cell + 6f), y + i / perRow * 44f, cell, 38f);
						bool selected = c.id == hairDonorCharId;
						bool isAppliedDonor = raw != null && raw.IsActive && raw.donorCharacterId == c.id;
						if (G.Click(r, 0x7A00 + c.id, out bool hover, out bool down)) clickedCharId = c.id;
						if (Event.current.type != EventType.Repaint) continue;
						G.Round(r, 10f, selected ? G.AccentColor : isAppliedDonor ? Color.Lerp(G.Raised, G.AccentColor, 0.18f) : hover && !down ? G.ButtonColor : G.Raised);
						if (isAppliedDonor && !selected) G.RoundOutline(r, 10f, 1.5f, G.AccentColor);
						G.Line(new Rect(r.x + 6f, r.y, r.width - 12f, r.height), CharacterName(c), 12, selected ? G.OnAccent : G.TextColor, selected || isAppliedDonor, TextAnchor.MiddleCenter);
					}
				}
				y += rows * 38f + (rows - 1) * 6f + 8f;
			}

			if (draw && clickedCharId > 0)
			{
				hairDonorCharId = clickedCharId;
				MVHairSwapStore.SetDonorCharacter(hairSlot, clickedCharId);
				UseSlots();
				MVPresets.KeepSong();
				raw = MVHairSwapStore.GetSlotRaw(hairSlot);
				launcher.Status = $"位置 {hairSlot + 1} 已设来源角色：{MVHairSwapStore.GetCharacterDisplayName(clickedCharId)}，请进入换装界面选择发型";
			}

			y += 10f;
			if (draw) G.Fill(new Rect(0f, y, width, 1f), G.Hairline);
			y += 14f;

			// Next-step guidance card + primary button to jump straight into Dressing Room (Hair tab).
			bool hasDonor = hairDonorCharId > 0;
			string donorName = hasDonor ? MVHairSwapStore.GetCharacterDisplayName(hairDonorCharId) : string.Empty;
			string tipTitle = hasDonor
				? $"已选择「{donorName}」作为发型来源，前往换装界面挑选发型"
				: "请先在上方点选一位发型来源角色";
			string tipBody = hasDonor
				? $"进入换装界面的「ヘアスタイル（发型）」页后，{donorName} 的发型会直接列在当前角色发型之后（带缩略图预览）；选中移植发型时，「アクセサリ（头饰）」页会自动置前对应的专用头饰和同套通用头饰，左上角「移植发型设置」可调节染发、额头投影与 3D 贴合微调。"
				: "选定来源角色后，可直接进入换装界面查看真实缩略图，对比切换原角色与来源角色的发型。";

			float btnW = wide ? 214f : width - 32f;
			float textW = wide ? Mathf.Max(140f, width - btnW - 44f) : width - 32f;
			float bodyH = Mathf.Max(34f, G.ParagraphHeight(tipBody, 12, textW));
			float cardH = wide ? Mathf.Max(92f, 20f + 22f + 6f + bodyH + 16f) : (20f + 22f + 6f + bodyH + 14f + 44f + 16f);

			if (draw)
			{
				Rect card = new Rect(0f, y, width, cardH);
				G.Round(card, 14f, hasDonor ? Color.Lerp(G.Raised, G.AccentColor, 0.08f) : G.Raised);
				G.RoundOutline(card, 14f, 1f, hasDonor ? G.Accent(0.45f) : G.Hairline);
				G.Line(new Rect(card.x + 16f, card.y + 14f, textW, 22f), tipTitle, 14, hasDonor ? G.TextColor : G.TextDim, true);
				G.Paragraph(new Rect(card.x + 16f, card.y + 40f, textW, bodyH), tipBody, 12, G.TextDim);

				Rect btnRect = wide
					? new Rect(card.xMax - 16f - btnW, card.center.y - 22f, btnW, 44f)
					: new Rect(card.x + 16f, card.yMax - 16f - 44f, btnW, 44f);
				bool prevE = GUI.enabled;
				GUI.enabled = prevE && hasDonor;
				if (G.Button(btnRect, "进入换装界面选择发型", ReSekaiIcon.Eye, G.Look.Accent, false, "直接打开换装界面的发型列表", null, 13, ReSekaiIcon.None, null, true, 12f))
				{
					openCostume = true;
				}
				GUI.enabled = prevE;
			}
			y += cardH + 6f;
			return y;
		}
	}
}
