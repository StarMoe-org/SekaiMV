using System;
using UnityEngine;

namespace ReSekai
{
	/// <summary>
	/// What only the player's drawers need beside the shared kit (ReSekai.Common/ReSekaiGuiKit.cs, the same in every app):
	/// switch rows with their shortcut key, joined cards that also hold a choice, headings with buttons, the grid of
	/// performers and the table of keys.
	/// </summary>
	public static partial class ReSekaiGui
	{
		private const float PlainRowHeight = 48f;
		private const float RowLabelWidth = 72f;

		// ------------------------------------------------------------------ the top bar's own icons

		/// <summary>
		/// An icon only the player's top bar has, on the 24-unit grid of <see cref="ReSekaiIcons"/>: lines (x0, y0, x1, y1)
		/// and rings (x, y, radius). The shared set is the same in every app, so these stay here.
		/// </summary>
		public sealed class Shape
		{
			private readonly Vector4[] lines;
			private readonly Vector3[] rings;
			private Texture2D texture;

			public Shape(Vector4[] lines, params Vector3[] rings)
			{
				this.lines = lines;
				this.rings = rings;
			}

			/// <summary>As <see cref="ReSekaiIcons.Draw"/> does it: at the screen's own pixel size, on its pixel grid.</summary>
			public void Draw(Rect rect, Color color, float size)
			{
				float scale = Scale;
				int px = Mathf.Clamp(Mathf.RoundToInt(size * scale), 6, 256);
				if (texture == null || texture.width != px)
				{
					if (texture != null) UnityEngine.Object.Destroy(texture);
					texture = Render(px);
				}
				float side = px / scale;
				float x = Mathf.Round((rect.center.x - side / 2f) * scale) / scale, y = Mathf.Round((rect.center.y - side / 2f) * scale) / scale;
				GUI.DrawTexture(new Rect(x, y, side, side), texture, ScaleMode.StretchToFill, true, 0f, Tint(color), 0f, 0f);
			}

			private Texture2D Render(int px)
			{
				var pixels = new Color32[px * px];
				float unit = 24f / px;
				for (int j = 0; j < px; j++)
				{
					for (int i = 0; i < px; i++)
					{
						var p = new Vector2((i + 0.5f) * unit, (j + 0.5f) * unit);
						float d = float.MaxValue;
						foreach (Vector4 l in lines)
						{
							Vector2 a = new Vector2(l.x, l.y), ab = new Vector2(l.z - l.x, l.w - l.y);
							d = Mathf.Min(d, Vector2.Distance(p, a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude)));
						}
						foreach (Vector3 c in rings) d = Mathf.Min(d, Mathf.Abs(Vector2.Distance(p, c) - c.z));
						// Rows of a texture run from the bottom up.
						pixels[(px - 1 - j) * px + i] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01((0.9f - d) / unit + 0.5f) * 255f));
					}
				}
				var t = new Texture2D(px, px, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
				t.SetPixels32(pixels);
				t.Apply(false, true);
				return t;
			}
		}

		/// <summary>画面: a stack of layers.</summary>
		public static readonly Shape LayersShape = new Shape(new[]
		{
			new Vector4(12, 4, 20, 8), new Vector4(20, 8, 12, 12), new Vector4(12, 12, 4, 8), new Vector4(4, 8, 12, 4),
			new Vector4(4, 12, 12, 16), new Vector4(12, 16, 20, 12), new Vector4(4, 16, 12, 20), new Vector4(12, 20, 20, 16)
		});

		/// <summary>设置: two sliders.</summary>
		public static readonly Shape SlidersShape = new Shape(new[]
		{
			new Vector4(4, 8, 12.4f, 8), new Vector4(17.6f, 8, 20, 8), new Vector4(4, 16, 6.4f, 16), new Vector4(11.6f, 16, 20, 16)
		}, new Vector3(15, 8, 2.6f), new Vector3(9, 16, 2.6f));

		/// <summary>The width of a button of <see cref="ShapeButton"/>, reckoned as the kit's own with an icon.</summary>
		public static float ShapeButtonWidth(string text, float height, float pad) => ButtonWidth(text, ReSekaiIcon.Check, 14, height, null, ReSekaiIcon.None, null, true, pad);

		/// <summary>A flat button (Ghost or Selected) with one of these icons in front of its text, or the icon alone.</summary>
		public static bool ShapeButton(Rect r, string text, Shape shape, Look look, string tip, bool bold, float radius, int key)
		{
			bool pressed = Button(r, null, ReSekaiIcon.None, look, false, tip, radius: radius, key: key);
			if (Event.current.type != EventType.Repaint) return pressed;
			Color ink = SurfaceFor(look, false, Hover(r), false).Ink;
			bool hasText = !string.IsNullOrEmpty(text);
			float iconSize = IconSizeFor(14);
			float textWidth = hasText ? Measure(text, 14, bold) : 0f;
			float x = r.center.x - (iconSize + (hasText ? 6f + textWidth : 0f)) / 2f;
			shape.Draw(new Rect(x, r.y, iconSize, r.height), ink, iconSize);
			if (hasText) Text(new Rect(x + iconSize + 6f, r.y, textWidth + 4f, r.height), text, 14, ink, bold, TextAnchor.MiddleLeft, true);
			return pressed;
		}

		// ------------------------------------------------------------------ rows

		private static Rect JoinedRect(float height, bool joinAbove, bool joinBelow)
		{
			return GUILayoutUtility.GetRect(10f, height, joinedCells[(joinAbove ? 1 : 0) | (joinBelow ? 2 : 0)], GUILayout.ExpandWidth(true), GUILayout.Height(height));
		}

		/// <summary>The card's piece behind one row; it stays as it is while the row is disabled.</summary>
		private static void JoinedFace(Rect r, Color face, bool joinAbove, bool joinBelow)
		{
			bool enabled = GUI.enabled;
			GUI.enabled = true;
			Round(r, 14f, face);
			// One unit into the next row, which is drawn over it: no gap where the edge falls between two pixels.
			if (joinBelow) Fill(new Rect(r.x, r.yMax - 14f, r.width, 15f), face);
			if (joinAbove)
			{
				Fill(new Rect(r.x, r.y, r.width, 14f), face);
				// Drawn by the lower row, over both, and a whole pixel at any scale: thinner it would come and go with the scrolling.
				Fill(new Rect(r.x, r.y, r.width, Mathf.Max(1f, 1f / Scale)), Hairline);
			}
			GUI.enabled = enabled;
		}

		/// <summary>
		/// A switch on a raised card, lower than the kit's when it has no note; <paramref name="key"/> is its shortcut, shown
		/// as a key where there is a keyboard. Joined rows share one card.
		/// </summary>
		public static bool LSwitch(string label, bool on, string note = null, string key = null, bool joinAbove = false, bool joinBelow = false)
		{
			Rect r = JoinedRect(note != null ? SwitchRowHeight : PlainRowHeight, joinAbove, joinBelow);
			int hint = Hint(label, 0x51);
			int id = GUIUtility.GetControlID(hint, FocusType.Passive);
			if (Press(id, r, hint)) on = !on;
			if (Event.current.type != EventType.Repaint) return on;
			bool focused = LastControlFocused;
			bool down = GUIUtility.hotControl == id;
			bool hover = Hover(r);
			JoinedFace(r, down ? (palette.Dark ? palette.Press : palette.RaisedDown) : hover ? (palette.Dark ? palette.Selected : palette.RaisedHover) : Raised, joinAbove, joinBelow);
			float room = r.width - 14f - 68f;
			if (key != null && !Application.isMobilePlatform)
			{
				float w = KeyWidth(key);
				KeyTag(new Rect(r.xMax - 12f - 44f - 10f - w, r.center.y - 12f, w, 24f), key);
				room -= w + 10f;
			}
			if (Measure(label, 14) > room || (note != null && Measure(note, 12) > room)) Tip(note != null ? label + "\n" + note : label, hover, focused);
			Line(new Rect(r.x + 14f, note != null ? r.y + 6f : r.y, room, note != null ? 24f : r.height), label, 14, TextColor);
			if (note != null) Line(new Rect(r.x + 14f, r.y + 30f, room, 20f), note, 12, TextFaint);
			DrawSwitch(new Rect(r.xMax - 12f - 44f, r.center.y - 13f, 44f, 26f), on);
			return on;
		}

		/// <summary>A label and a choice beside it, on a joined card. Returns the index clicked, or -1.</summary>
		public static int LJoinedChoice(string label, string[] labels, int selected, bool joinAbove, bool joinBelow)
		{
			Rect r = JoinedRect(PlainRowHeight, joinAbove, joinBelow);
			if (Event.current.type == EventType.Repaint) JoinedFace(r, Raised, joinAbove, joinBelow);
			Line(new Rect(r.x + 14f, r.y, RowLabelWidth, r.height), label, 12, TextDim);
			return Segmented(new Rect(r.x + 14f + RowLabelWidth, r.y + 5f, r.width - RowLabelWidth - 24f, r.height - 10f), labels, selected, 12, -1, null, true);
		}

		private static void KeyTag(Rect r, string key, bool strong = false)
		{
			ReSekaiFont font = FaceFor(key);
			Tag(r, Fit(key, r.width - 17f, 12, false, font), strong ? TextColor : TextDim, Alpha(TextColor, 0.08f), 12, font);
		}

		private static float KeyWidth(string key) => TagWidth(key, 12, FaceFor(key));

		/// <summary>The face for keys and values has no Chinese letters (空格, 左摇杆, 自定义): a text with any takes the interface's.</summary>
		public static ReSekaiFont FaceFor(string key)
		{
			foreach (char c in key)
			{
				if (c >= 0x2E80) return ReSekaiFont.Ui;
			}
			return ReSekaiFont.Mono;
		}

		/// <summary>A heading whose right end holds buttons: take them with <see cref="Row.FromRight"/>.</summary>
		public static Row LHeadingRow(string text)
		{
			Rect r = LRect(32f);
			Title(r, text, 14);
			return new Row(r, 2f);
		}

		/// <summary>A small button without a surface at the end of a heading (清空).</summary>
		public static bool HeadingButton(ref Row row, string text)
		{
			return Button(row.FromRight(Mathf.Ceil(Measure(text, 12)) + 20f, 32f), text, ReSekaiIcon.None, Look.Ghost, fontSize: 12);
		}

		public static bool HeadingButton(ref Row row, ReSekaiIcon icon, string tip)
		{
			return Button(row.FromRight(32f, 32f), null, icon, Look.Ghost, tip: tip);
		}

		/// <summary>A button with its shortcut behind the label, where there is a keyboard.</summary>
		public static bool KeyedButton(Rect r, string text, string key, ReSekaiIcon icon, Look look = Look.Panel, string tip = null)
		{
			return Button(r, text, icon, look, tip: tip, hint: Application.isMobilePlatform ? null : key);
		}

		/// <summary>
		/// Things to pick by name in a grid, each with its number; any number of them can be on. <paramref name="pale"/> are
		/// drawn dimmer. Returns the index clicked, or -1.
		/// </summary>
		public static int LCells(int count, float width, int hint, Func<int, string> name, Func<int, bool> on, Func<int, bool> pale)
		{
			const float gap = 6f, height = 40f;
			int across = count > 9 ? 4 : 3;
			float cellWidth = (width - gap * (across - 1)) / across;
			int picked = -1;
			Rect row = default;
			for (int i = 0; i < count; i++)
			{
				int column = i % across;
				if (column == 0)
				{
					GUILayout.Space(3f);
					row = LRect(height);
				}
				Rect r = new Rect(row.x + column * (cellWidth + gap), row.y, cellWidth, height);
				if (Click(r, hint + i, out bool hover, out bool down)) picked = i;
				if (Event.current.type != EventType.Repaint) continue;
				bool chosen = on(i);
				if (chosen)
				{
					Round(r, 12f, Accent(palette.Night ? 0.24f : 0.16f));
					RoundOutline(r, 12f, 1.5f, palette.Night ? Accent(0.8f) : AccentLight);
				}
				else Round(r, 12f, down ? palette.Press : hover ? palette.Hover : palette.Trough);
				Text(new Rect(r.x + 8f, r.y, 18f, r.height), (i + 1).ToString(), 11, TextDim, false, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
				bool mark = chosen && across == 3;
				Line(new Rect(r.x + 26f, r.y, r.width - 30f - (mark ? 18f : 0f), r.height), name(i), 13, pale(i) ? TextDim : TextColor, chosen, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				if (mark) ReSekaiIcons.Draw(new Rect(r.xMax - 22f, r.y, 16f, r.height), ReSekaiIcon.Check, AccentInk, 15f);
			}
			return picked;
		}

		/// <summary>Keys at the left, what they do at the right; <paramref name="take"/> gives a strip of a height. Pairs: key, action, key, action …</summary>
		public static void KeyTable(Func<float, Rect> take, params string[] pairs)
		{
			float column = 0f;
			for (int i = 0; i + 1 < pairs.Length; i += 2) column = Mathf.Max(column, KeyWidth(pairs[i]));
			for (int i = 0; i + 1 < pairs.Length; i += 2)
			{
				Rect r = take(28f);
				if (Event.current.type != EventType.Repaint) continue;
				float shown = Mathf.Min(column, r.width * 0.45f);
				KeyTag(new Rect(r.x, r.y + 2f, Mathf.Min(shown, KeyWidth(pairs[i])), 24f), pairs[i], true);
				Line(new Rect(r.x + shown + 10f, r.y, r.width - shown - 10f, r.height), pairs[i + 1], 13, TextDim);
			}
		}
	}
}
