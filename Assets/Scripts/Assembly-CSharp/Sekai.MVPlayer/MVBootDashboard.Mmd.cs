using System;
using System.Collections;
using System.IO;
using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// MMD models on the song page (own feature): the character picker's second page, with the models brought in so far, and
	/// the row of a position a model stands on. What is chosen lives in <see cref="Mmd.MmdStandIns"/>.
	/// </summary>
	public partial class MVBootDashboard
	{
		private static readonly string[] PickerTabs = { "游戏角色", "MMD 模型" };

		/// <summary>The picker shows the MMD models instead of the game's characters.</summary>
		private bool pickMmd;
		private Vector2 mmdScroll;

		private const string MmdTerms = "只读取本机文件，不上传，也不随阵容预设分享。能不能用于录像和发布，请看模型作者的使用规约。";

		private static bool MmdOffered => Mmd.MmdFileDialog.Supported || Mmd.MmdStandIns.Library.Count > 0;

		/// <summary>How many of the song's positions a model stands on.</summary>
		private static int MmdCount(int positions)
		{
			int count = 0;
			for (int i = 0; i < positions; i++)
			{
				if (Mmd.MmdStandIns.PathFor(i) != null) count++;
			}
			return count;
		}

		private void OpenPicker(int slot)
		{
			pickSlot = slot;
			pickCharacter = null;
			pickerScroll = Vector2.zero;
			ShowMmdTab(MmdOffered && Mmd.MmdStandIns.PathFor(slot) != null);
		}

		private void ShowMmdTab(bool show)
		{
			pickMmd = show;
			mmdScroll = Vector2.zero;
			if (show) Mmd.MmdStandIns.RefreshLibrary();
		}

		/// <summary>The row of a position a model stands on: its name, whom it dances for, back to the character, another one.</summary>
		private void DrawMmdRow(Rect row, ref G.Row buttons, int slot, MasterGameCharacter c, string path, bool iconsOnly)
		{
			const float size = 40f;
			string who = c == null ? "游戏角色" : CharacterName(c);
			float swapWidth = iconsOnly ? size : G.ButtonWidth("换角色", ReSekaiIcon.Refresh, 13, size, null, ReSekaiIcon.None, null, false, 12f);
			if (G.Button(buttons.FromRight(swapWidth, size), iconsOnly ? null : "换角色", ReSekaiIcon.Refresh, G.Look.Panel, false, iconsOnly ? "换角色" : null, null, 13)) OpenPicker(slot);
			if (G.Button(buttons.FromRight(size, size), null, ReSekaiIcon.Undo, G.Look.Ghost, false, $"不用 MMD 模型，换回{who}", null, 0, ReSekaiIcon.None, null, null, 10f))
			{
				Mmd.MmdStandIns.Set(slot, null);
				Notice($"{slot + 1} 号位换回了{who}", ReSekaiToastKind.Success);
			}
			if (Event.current.type != EventType.Repaint) return;
			Mmd.MmdStandIns.LibraryItem item = Mmd.MmdStandIns.Find(path);
			string trouble = item?.Trouble;
			float x = row.x + 54f, right = buttons.Right - 4f, top = RowTextTop(row);
			float badge = G.Measure("MMD", 11, true) + 12f;
			string name = Mmd.MmdStandIns.DisplayName(path);
			float nameWidth = Mathf.Min(G.Measure(name, 14, true), right - x - badge - 6f);
			G.Line(new Rect(x, top, nameWidth, 24f), name, 14, G.TextColor, true);
			Rect mark = new Rect(x + nameWidth + 6f, top + 3f, badge, 18f);
			G.AccentSurface(mark, 5f);
			G.Text(mark, "MMD", 11, G.OnAccent, true, TextAnchor.MiddleCenter);
			G.Line(new Rect(x, top + 24f, right - x, 22f), trouble ?? $"跳{who}的动作和表情", 12, trouble != null ? G.DangerText : G.TextDim);
		}

		/// <summary>The models brought in so far, and the way to bring in another; under them what the app does with the files.</summary>
		private void DrawMmdPicker(Rect view, float width)
		{
			float termsHeight = G.ParagraphHeight(MmdTerms, 12, width);
			Rect list = new Rect(view.x, view.y, view.width, view.height - termsHeight - 14f);
			int perRow = width >= 900f ? 3 : width >= 560f ? 2 : 1;
			const float gap = 10f, height = 92f;
			float cell = (width - gap * (perRow - 1)) / perRow;
			int count = Mmd.MmdStandIns.Library.Count + (Mmd.MmdFileDialog.Supported ? 1 : 0);
			int rows = (count + perRow - 1) / perRow;
			string current = Mmd.MmdStandIns.PathFor(pickSlot);
			Mmd.MmdStandIns.LibraryItem used = null, dropped = null;
			bool import = false;

			G.BeginScroll(33, list, ref mmdScroll, rows * height + (rows - 1) * gap + 2f);
			for (int i = 0; i < count; i++)
			{
				Rect r = new Rect(i % perRow * (cell + gap), i / perRow * (height + gap), cell, height);
				if (i == Mmd.MmdStandIns.Library.Count)
				{
					import = DrawMmdImport(r);
					continue;
				}
				Mmd.MmdStandIns.LibraryItem item = Mmd.MmdStandIns.Library[i];
				Rect trash = new Rect(r.xMax - 42f, r.y + 6f, 36f, 36f);
				DrawMmdCard(r, item, item.path == current, !trash.Contains(Event.current.mousePosition) && G.Hover(r));
				// Over the card, but before its click, so that its press does not also choose the model.
				if (G.Button(trash, null, ReSekaiIcon.Trash, G.Look.Ghost, false, "从列表移除（不删文件）")) dropped = item;
				if (G.Click(r, 0x7E80 + i, out bool _, out bool _)) used = item;
				if (item.path == current && GUI.enabled) G.NavPrefer();
			}
			G.EndScroll();
			G.Paragraph(new Rect(view.x, view.yMax - termsHeight, width, termsHeight), MmdTerms, 12, G.TextDim);

			if (dropped != null)
			{
				int positions = Mmd.MmdStandIns.Forget(dropped.path);
				Notice($"已从列表移除 {dropped.FileName}，文件还在原处{(positions > 0 ? $"；{positions} 个位置换回了游戏角色" : string.Empty)}", ReSekaiToastKind.Success);
			}
			else if (used != null)
			{
				UseMmd(used);
			}
			else if (import)
			{
				StartCoroutine(ImportMmd());
			}
		}

		private static void DrawMmdCard(Rect r, Mmd.MmdStandIns.LibraryItem item, bool current, bool hover)
		{
			if (Event.current.type != EventType.Repaint) return;
			string trouble = item.Trouble;
			if (hover) G.SetTip(trouble != null ? $"{trouble}\n{item.path}" : item.path);
			G.Round(r, 14f, current ? Color.Lerp(G.PanelColor, G.AccentColor, 0.12f) : hover ? G.SelectedColor : G.Raised);
			if (current) G.RoundOutline(r, 14f, 2f, G.AccentLight);
			Rect tile = new Rect(r.x + 12f, r.y + 14f, 64f, 64f);
			G.Round(tile, 12f, G.SelectedColor);
			G.Text(tile, item.Title.Substring(0, char.IsSurrogatePair(item.Title, 0) ? 2 : 1), 24, G.TextDim, true, TextAnchor.MiddleCenter);
			float x = tile.xMax + 12f, w = r.xMax - x - 12f;
			G.Line(new Rect(x, r.y + 10f, w - 34f, 26f), item.Title, 14, G.TextColor, true);
			G.Line(new Rect(x, r.y + 36f, w - (current ? 24f : 0f), 22f), item.FileName, 12, G.TextDim);
			G.Line(new Rect(x, r.y + 58f, w - (current ? 24f : 0f), 22f), trouble ?? $"{item.vertices:N0} 顶点 · 物理 {item.bodies} 处", 12, trouble != null ? G.DangerText : G.TextDim);
			if (current) ReSekaiIcons.Draw(new Rect(r.xMax - 34f, r.yMax - 34f, 22f, 22f), ReSekaiIcon.Check, G.AccentInk, 20f);
		}

		private static bool DrawMmdImport(Rect r)
		{
			bool clicked = G.Click(r, 0x7DFF, out bool hover, out bool down);
			if (Event.current.type != EventType.Repaint) return clicked;
			if (hover && !down) G.Round(r, 14f, G.SelectedColor);
			G.RoundOutline(r, 14f, 1.5f, G.Hairline);
			const string label = "导入模型";
			float w = 24f + G.Measure(label, 14, true);
			ReSekaiIcons.Draw(new Rect(r.center.x - w / 2f, r.y + 20f, 18f, 26f), ReSekaiIcon.Plus, G.AccentInk, 18f);
			G.Text(new Rect(r.center.x - w / 2f + 24f, r.y + 20f, w, 26f), label, 14, G.AccentInk, true);
			G.Text(new Rect(r.x, r.y + 48f, r.width, 22f), "选择解压后的 .pmx 文件", 12, G.TextDim, false, TextAnchor.MiddleCenter);
			return clicked;
		}

		/// <summary>The app stands still while the system's file dialog is open, so this runs outside the page's drawing.</summary>
		private IEnumerator ImportMmd()
		{
			yield return null;
			string folder = null;
			for (int i = Mmd.MmdStandIns.Library.Count - 1; i >= 0 && folder == null; i--)
			{
				string last = Path.GetDirectoryName(Mmd.MmdStandIns.Library[i].path);
				if (Directory.Exists(last)) folder = last;
			}
			string path = Mmd.MmdFileDialog.OpenPmx(folder ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
			if (path == null) yield break;
			Mmd.MmdStandIns.LibraryItem item = Mmd.MmdStandIns.Import(path);
			// A message shown in this frame would be timed from before the dialog, and be over at once.
			yield return null;
			yield return null;
			if (pickSlot >= 0) UseMmd(item);
		}

		private void UseMmd(Mmd.MmdStandIns.LibraryItem item)
		{
			if (item.Trouble != null)
			{
				Notice($"{item.FileName} 用不了：{item.Trouble}", ReSekaiToastKind.Error);
				return;
			}
			Mmd.MmdStandIns.Set(pickSlot, item.path);
			Notice($"{pickSlot + 1} 号位由 MMD 模型「{item.Title}」来跳", ReSekaiToastKind.Success);
			UseSlots();
			ClosePicker();
		}
	}
}
