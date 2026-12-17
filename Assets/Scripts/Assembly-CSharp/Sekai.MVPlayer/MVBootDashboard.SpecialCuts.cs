using System.Collections.Generic;
using System.Linq;
using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Song-based special camera (特殊镜头 / アナザーカット) configuration dialog:
	/// lists every cut-in slot of the selected song (4 or 6 for WL1, 1 for WL2), lets the player toggle each slot
	/// independently, and assigns any current stage member to any slot (the same member may occupy multiple slots).
	/// </summary>
	public partial class MVBootDashboard
	{
		private bool specialCutsOpen;
		private Vector2 specialCutsScroll;

		private void OpenSpecialCuts()
		{
			if (!ready || launcher.Busy) return;
			if (MVSpecialCuts.GetSlots(musicId).Count == 0) return;
			specialCutsOpen = true;
			specialCutsScroll = Vector2.zero;
		}

		private void CloseSpecialCuts()
		{
			specialCutsOpen = false;
		}

		/// <summary>The 特殊镜头 row inside 舞台成员, with a summary, per-song config button, and the global switch.</summary>
		private void DrawSpecialCuts(ref G.Column col, bool tight)
		{
			List<MVSpecialCuts.CutInSlotInfo> slots = MVSpecialCuts.GetSlots(musicId);
			if (slots.Count == 0) return;

			List<MVSpecialCuts.SlotResolution> resolved = MVSpecialCuts.ResolveAll(musicId, originalMember);
			bool globalOn = MVSpecialCuts.Enabled;
			bool customized = MVSpecialCuts.HasCustomSong(musicId);

			const string label = "特殊镜头";
			const string configLabel = "配置";
			Rect row = col.Take(tight ? 38f : 44f, tight ? 4f : 8f);
			Rect toggle = new Rect(row.xMax - 44f, row.center.y - 12f, 44f, 24f);
			string switchTip = "总开关：打开后按下方配置播放特殊镜头；自由镜头下不切换。\n这首歌原有：" + FormatOriginalSlotNames(slots, false);
			bool on = G.Switch(toggle, globalOn, 0x7D02, switchTip);
			MVSpecialCuts.Enabled = on;

			float cfgHeight = tight ? 32f : 36f;
			float cfgWidth = G.ButtonWidth(configLabel, ReSekaiIcon.Camera, 12, cfgHeight, null, ReSekaiIcon.None, null, false, 12f);
			Rect cfgRect = new Rect(toggle.x - 8f - cfgWidth, row.center.y - cfgHeight / 2f, cfgWidth, cfgHeight);
			if (G.Button(cfgRect, configLabel, ReSekaiIcon.Camera, customized ? G.Look.Tinted : G.Look.Panel, false,
				"配置本曲各特殊镜头槽位的登场角色与触发开关（可从舞台成员中任选，允许同角色多槽位）", null, 12))
			{
				OpenSpecialCuts();
			}

			if (Event.current.type != EventType.Repaint) return;
			float title = G.Measure(label, 14, true) + 12f;
			float room = cfgRect.x - 8f - row.x - title;
			G.Line(new Rect(row.x, row.y, title, row.height), label, 14, G.TextColor, true);
			if (room <= 20f) return;

			string summary = FormatSpecialCutsSummary(resolved, on, false);
			if (G.Measure(summary, 12, false, ReSekaiFont.Game) > room)
			{
				summary = FormatSpecialCutsSummary(resolved, on, true);
			}
			bool anyActive = on && resolved.Any(r => r.Triggers);
			G.Line(new Rect(row.x + title, row.y + 1f, room, row.height), summary, 12, anyActive ? G.AccentInk : G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Game);
		}

		private void DrawSpecialCutsModal()
		{
			MasterMusicAll music = Current;
			List<MVSpecialCuts.CutInSlotInfo> slots = music == null ? new List<MVSpecialCuts.CutInSlotInfo>() : MVSpecialCuts.GetSlots(musicId);
			if (music == null || slots.Count == 0)
			{
				CloseSpecialCuts();
				return;
			}
			List<MVSpecialCuts.StageMemberInfo> stageMembers = MVSpecialCuts.GetStageMembers(musicId, originalMember);
			List<MVSpecialCuts.SlotResolution> resolved = new List<MVSpecialCuts.SlotResolution>(slots.Count);
			int activeCount = 0, enabledCount = 0;
			for (int i = 0; i < slots.Count; i++)
			{
				MVSpecialCuts.SlotResolution r = MVSpecialCuts.ResolveSlot(musicId, slots[i], stageMembers);
				resolved.Add(r);
				if (r.WouldTriggerIfGlobalOn) enabledCount++;
				if (r.Triggers) activeCount++;
			}

			Rect area = G.Area;
			float w = Mathf.Min(area.width - 24f, 880f);
			float inner = w - 48f;
			const float header = 84f, footer = 68f;
			float content = LayoutSpecialCuts(inner, false, resolved, stageMembers);
			float h = Mathf.Min(area.height - 24f, header + content + footer);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - h / 2f, w, h);
			G.FloatingPanel(box, 22f);

			Rect close = new Rect(box.xMax - 24f - 44f, box.y + 20f, 44f, 44f);
			if (G.Button(close, null, ReSekaiIcon.Close, G.Look.Panel, false, "关闭", null, 0, ReSekaiIcon.None, null, null, 22f))
			{
				CloseSpecialCuts();
				return;
			}
			float titleWidth = close.x - box.x - 24f - 12f;
			G.Line(new Rect(box.x + 24f, box.y + 18f, titleWidth, 28f), $"特殊镜头配置 · {music.music.title}", 17, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			string sub = MVSpecialCuts.Enabled
				? $"共 {slots.Count} 个槽位，当前生效 {activeCount}/{slots.Count} · 从舞台成员中任选角色（支持同一角色多槽位）"
				: $"全局特殊镜头开关当前已关闭（打开后生效 {enabledCount}/{slots.Count}）";
			G.Line(new Rect(box.x + 24f, box.y + 48f, titleWidth, 20f), sub, 12, MVSpecialCuts.Enabled && activeCount > 0 ? G.AccentInk : G.TextDim);

			Rect view = new Rect(box.x + 24f, box.y + header, w - 36f, h - header - footer);
			float width = Mathf.Min(G.BeginScroll(36, view, ref specialCutsScroll, content), inner);
			LayoutSpecialCuts(width, true, resolved, stageMembers);
			G.EndScroll();

			// Footer: global master switch at left, reset + done at right.
			Rect footRect = new Rect(box.x + 24f, box.yMax - footer, w - 48f, footer);
			var buttons = new G.Row(footRect.x, footRect.xMax, footRect.y, footer, 8f);
			const string doneLabel = "完成", resetLabel = "恢复默认";
			if (G.Button(buttons.FromRight(G.ButtonWidth(doneLabel, ReSekaiIcon.Check, 13, 42f, null, ReSekaiIcon.None, null, true, 18f), 42f),
				doneLabel, ReSekaiIcon.Check, G.Look.Accent, false, null, null, 13, ReSekaiIcon.None, null, true))
			{
				CloseSpecialCuts();
				return;
			}
			bool wasEnabled = GUI.enabled;
			GUI.enabled = wasEnabled && MVSpecialCuts.HasCustomSong(musicId);
			if (G.Button(buttons.FromRight(G.ButtonWidth(resetLabel, ReSekaiIcon.Undo, 13, 42f, null, ReSekaiIcon.None, null, false, 14f), 42f),
				resetLabel, ReSekaiIcon.Undo, G.Look.Line, false, "重置本曲所有槽位为默认（全部开启、自动匹配原角色）", null, 13))
			{
				MVSpecialCuts.ResetSong(musicId);
				Notice("已恢复本曲默认特殊镜头设置", ReSekaiToastKind.Success);
			}
			GUI.enabled = wasEnabled;

			const string masterLabel = "特殊镜头总开关";
			float masterLabelW = G.Measure(masterLabel, 13) + 6f;
			float leftRoom = buttons.Right - footRect.x;
			if (leftRoom >= 44f + 8f + masterLabelW)
			{
				Rect masterToggle = new Rect(footRect.x, footRect.center.y - 12f, 44f, 24f);
				MVSpecialCuts.Enabled = G.Switch(masterToggle, MVSpecialCuts.Enabled, 0x7D03, "总开关：关闭后所有歌曲都不播放特殊镜头");
				G.Line(new Rect(masterToggle.xMax + 8f, footRect.y, leftRoom - 52f, footer), masterLabel, 13, G.TextDim);
			}
		}

		/// <summary>Lays out (and optionally draws) the slot cards inside the special cuts modal. Returns total content height.</summary>
		private float LayoutSpecialCuts(float width, bool draw, List<MVSpecialCuts.SlotResolution> resolved, List<MVSpecialCuts.StageMemberInfo> stageMembers)
		{
			float y = 0f;
			bool multi = resolved.Count > 1;
			string lineupNote = originalMember
				? "当前舞台：原版成员（关闭单个槽位开关可禁止该镜头触发）"
				: "当前舞台：自定义阵容（可从下方任选舞台成员安插到各槽位）";

			if (multi)
			{
				const float barH = 34f;
				const string allOnLabel = "全部开启", allOffLabel = "全部关闭";
				float onW = G.ButtonWidth(allOnLabel, ReSekaiIcon.Check, 12, barH, null, ReSekaiIcon.None, null, false, 12f);
				float offW = G.ButtonWidth(allOffLabel, ReSekaiIcon.EyeOff, 12, barH, null, ReSekaiIcon.None, null, false, 12f);
				if (draw)
				{
					Rect offRect = new Rect(width - offW, y, offW, barH);
					Rect onRect = new Rect(offRect.x - 8f - onW, y, onW, barH);
					float noteW = onRect.x - 10f;
					if (noteW > 40f) G.Line(new Rect(0f, y, noteW, barH), lineupNote, 12, G.TextDim);
					if (G.Button(onRect, allOnLabel, ReSekaiIcon.Check, G.Look.Panel, false, "开启本曲所有特殊镜头槽位", null, 12))
					{
						MVSpecialCuts.SetAllSlotsEnabled(musicId, true);
					}
					if (G.Button(offRect, allOffLabel, ReSekaiIcon.EyeOff, G.Look.Panel, false, "关闭本曲所有特殊镜头槽位", null, 12))
					{
						MVSpecialCuts.SetAllSlotsEnabled(musicId, false);
					}
				}
				y += barH + 10f;
			}
			else
			{
				if (draw) G.Line(new Rect(0f, y, width, 24f), lineupNote, 12, G.TextDim);
				y += 30f;
			}

			const float cardPad = 14f;
			const float chipH = 36f;
			const float chipGap = 6f;
			float innerW = Mathf.Max(120f, width - cardPad * 2f);
			int chipCount = 1 + stageMembers.Count; // Auto + stage members
			int perRow = Mathf.Clamp(Mathf.FloorToInt((innerW + chipGap) / 118f), 2, chipCount);
			float chipW = (innerW - chipGap * (perRow - 1)) / perRow;
			int rows = (chipCount + perRow - 1) / perRow;
			float chipsH = rows * chipH + Mathf.Max(0, rows - 1) * chipGap;
			float cardH = cardPad + 28f + 22f + 8f + chipsH + cardPad;

			for (int i = 0; i < resolved.Count; i++)
			{
				MVSpecialCuts.SlotResolution r = resolved[i];
				MVSpecialCuts.CutInSlotInfo slot = r.Slot;
				Rect card = new Rect(0f, y, width, cardH);
				if (draw)
				{
					G.Card(card, 14f);
					float cx = card.x + cardPad;
					float cy = card.y + cardPad;

					// Card header: slot number + original role at left, individual enable switch at right.
					Rect slotToggle = new Rect(card.xMax - cardPad - 44f, cy + 2f, 44f, 24f);
					bool wanted = G.Switch(slotToggle, r.SlotEnabled, 0x7D10 + slot.CutInNo, "单独控制该槽位的特殊镜头是否触发");
					if (wanted != r.SlotEnabled) MVSpecialCuts.SetSlotEnabled(musicId, slot.CutInNo, wanted);

					string origName = FormatCharacterLabel(slot.OriginalCharacterId, slot.OriginalUnit, false);
					string headTitle = $"槽位 {slot.CutInNo}  ·  原：{origName}";
					G.Line(new Rect(cx, cy, slotToggle.x - 10f - cx, 28f), headTitle, 14, r.SlotEnabled ? G.TextColor : G.TextDim, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);

					// Status line showing who will actually appear in this slot.
					string statusText;
					Color statusColor;
					if (!r.SlotEnabled)
					{
						statusText = "当前：不触发（该槽位已关闭）";
						statusColor = G.TextDim;
					}
					else if (r.IsAuto)
					{
						if (r.ResolvedStageIndex >= 0)
						{
							statusText = $"当前：自动触发 → #{r.ResolvedStageIndex + 1} {FormatCharacterLabel(r.Target.CharacterId, r.Target.Unit, false)}";
							statusColor = MVSpecialCuts.Enabled ? G.AccentInk : G.TextDim;
						}
						else
						{
							statusText = "当前：不触发（原角色不在当前舞台阵容，可在下方任选一位舞台成员）";
							statusColor = G.TextDim;
						}
					}
					else
					{
						if (r.ResolvedStageIndex >= 0)
						{
							statusText = $"当前：指定触发 → #{r.ResolvedStageIndex + 1} {FormatCharacterLabel(r.Target.CharacterId, r.Target.Unit, false)}";
							statusColor = MVSpecialCuts.Enabled ? G.AccentInk : G.TextDim;
						}
						else
						{
							statusText = $"当前：不触发（舞台位置 #{r.MemberSlotSetting + 1} 当前为空位）";
							statusColor = G.TextDim;
						}
					}
					G.Line(new Rect(cx, cy + 28f, innerW, 20f), statusText, 12, statusColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Game);

					// Member picker chips (dim slightly when slot is disabled, still editable so player can configure before enabling).
					float chipsTop = cy + 56f;
					Color savedColor = GUI.color;
					if (!r.SlotEnabled) GUI.color = new Color(savedColor.r, savedColor.g, savedColor.b, savedColor.a * 0.62f);
					for (int c = 0; c < chipCount; c++)
					{
						int colIdx = c % perRow;
						int rowIdx = c / perRow;
						Rect chipRect = new Rect(cx + colIdx * (chipW + chipGap), chipsTop + rowIdx * (chipH + chipGap), chipW, chipH);
						int ctrlId = 0x7D40 + slot.CutInNo * 16 + c;
						if (c == 0)
						{
							bool selected = r.IsAuto;
							if (G.Click(chipRect, ctrlId, out bool hover, out bool down) && !selected)
							{
								MVSpecialCuts.SetSlotMember(musicId, slot.CutInNo, MVSpecialCuts.AutoMemberSlot);
							}
							if (Event.current.type == EventType.Repaint)
							{
								DrawCutChip(chipRect, "自动（原角色）", selected, hover, down, true, ReSekaiFont.Ui,
									$"跟随原角色（{origName}）：仅当该角色在当前舞台阵容中时触发");
							}
						}
						else
						{
							int stageIdx = c - 1;
							MVSpecialCuts.StageMemberInfo m = stageMembers[stageIdx];
							bool selected = !r.IsAuto && r.MemberSlotSetting == stageIdx;
							bool clickable = m.HasMember;
							bool wasGui = GUI.enabled;
							GUI.enabled = wasGui && clickable;
							if (G.Click(chipRect, ctrlId, out bool hover, out bool down) && clickable && !selected)
							{
								MVSpecialCuts.SetSlotMember(musicId, slot.CutInNo, stageIdx);
							}
							if (Event.current.type == EventType.Repaint)
							{
								string chipText = m.HasMember
									? $"#{stageIdx + 1} {FormatCharacterLabel(m.CharacterId, m.Unit, true)}"
									: $"#{stageIdx + 1} 空位";
								// A long unit name does not fit on a narrow screen: the position already tells two Mikus apart.
								if (m.HasMember && G.Measure(chipText, 12, selected, ReSekaiFont.Game) > chipRect.width - 12f)
								{
									chipText = $"#{stageIdx + 1} {CharacterName(Master.GetMasterGameCharacter(m.CharacterId))}";
								}
								string full = m.HasMember
									? $"舞台位置 #{stageIdx + 1}：{FormatCharacterLabel(m.CharacterId, m.Unit, false)}（点击安插到槽位 {slot.CutInNo}）"
									: $"舞台位置 #{stageIdx + 1} 当前为空位";
								DrawCutChip(chipRect, chipText, selected, hover, down, clickable, m.HasMember ? ReSekaiFont.Game : ReSekaiFont.Ui, full);
							}
							GUI.enabled = wasGui;
						}
					}
					GUI.color = savedColor;
				}
				y += cardH + 10f;
			}
			return y;
		}

		private static void DrawCutChip(Rect r, string text, bool selected, bool hover, bool down, bool enabled, ReSekaiFont font, string tip)
		{
			Color bg = selected ? Color.Lerp(G.PanelColor, G.AccentColor, 0.16f)
				: !enabled ? G.PanelColor
				: hover && !down ? G.SelectedColor : G.Raised;
			G.Round(r, 9f, bg);
			if (selected) G.RoundOutline(r, 9f, 2f, G.AccentLight);
			Color ink = !enabled ? G.TextFaint : selected ? G.AccentInk : G.TextColor;
			G.Line(new Rect(r.x + 6f, r.y, r.width - 12f, r.height), text, 12, ink, selected, TextAnchor.MiddleCenter, font);
			if (hover) G.SetTip(tip);
			else if (G.LastControlFocused) G.SetFocusTip(tip);
		}

		private static string FormatCharacterLabel(int characterId, UnitType unit, bool brief)
		{
			MasterGameCharacter c = Master.GetMasterGameCharacter(characterId);
			if (c == null) return "?";
			string name = CharacterName(c);
			if (c.SupportUnitType != SupportUnitType.full) return name;
			if (unit == UnitType.none) unit = c.UnitType;
			return $"{name}（{(brief && unit == UnitType.piapro ? "VS" : UnitName(unit))}）";
		}

		private static string FormatOriginalSlotNames(List<MVSpecialCuts.CutInSlotInfo> slots, bool brief)
		{
			return string.Join("、", slots.Select(s => FormatCharacterLabel(s.OriginalCharacterId, s.OriginalUnit, brief)));
		}

		private static string FormatSpecialCutsSummary(List<MVSpecialCuts.SlotResolution> resolved, bool globalOn, bool brief)
		{
			if (!globalOn) return "已全局关闭";
			int total = resolved.Count;
			if (total == 0) return string.Empty;
			if (total == 1)
			{
				MVSpecialCuts.SlotResolution r = resolved[0];
				string orig = FormatCharacterLabel(r.Slot.OriginalCharacterId, r.Slot.OriginalUnit, brief);
				if (!r.SlotEnabled) return $"已关闭（原 {orig}）";
				if (!r.Triggers) return $"未触发（原 {orig}，点配置指定）";
				string target = FormatCharacterLabel(r.Target.CharacterId, r.Target.Unit, brief);
				bool sameChar = r.Target.CharacterId == r.Slot.OriginalCharacterId;
				return r.IsExplicit && !sameChar ? $"{target}（原 {orig}）" : target;
			}
			var activeNames = new List<string>();
			for (int i = 0; i < total; i++)
			{
				MVSpecialCuts.SlotResolution r = resolved[i];
				if (!r.Triggers) continue;
				activeNames.Add(FormatCharacterLabel(r.Target.CharacterId, r.Target.Unit, brief));
			}
			if (activeNames.Count == 0) return $"0/{total}（点右侧配置）";
			return $"{activeNames.Count}/{total}：" + string.Join("、", activeNames);
		}
	}
}
