using UnityEngine;
using G = global::ReSekai.ReSekaiGui;

namespace ReSekai
{
	/// <summary>Draws the small window (<see cref="ReSekaiSmallWindow"/>) over the picture, and its part of the 练习 drawer.</summary>
	public partial class ReSekaiPlayerHud
	{
		private static readonly int WindowHint = "ReSekaiSmallWindow".GetHashCode();
		/// <summary>The window's height as a share of the screen's; more on a phone, where a face would be too small.</summary>
		private static readonly float[] WindowShares = { 0.3f, 0.4f, 0.5f };
		private static readonly float[] WindowSharesLow = { 0.36f, 0.43f, 0.49f };
		private const float WindowButtonInset = 6f;
		private const float WindowButtonSize = 32f;
		/// <summary>Narrower than this the button for the framing shows its icon only.</summary>
		private const float WindowNarrow = 150f;
		private const int WindowCloseButton = 1, WindowFramingButton = 2;

		private ReSekaiSmallWindow window;

		/// <summary>On now, as far as the player goes; whether there is somebody to show is the window's own matter.</summary>
		public bool WindowVisible => ReSekaiSmallWindow.Shown && !player.ShowsFilm() && !editMode && !player.IsRecorderBusy;

		private void ToggleWindow()
		{
			ReSekaiSmallWindow.Shown = !ReSekaiSmallWindow.Shown;
			Toast(ReSekaiSmallWindow.Shown ? "小窗已开启，可拖动" : "小窗已关闭", 2f);
		}

		// ------------------------------------------------------------------ drawer

		private bool windowRowsLaidOut;
		private int windowCountLaidOut;
		private string[] windowMemberLabels;

		private string[] WindowMemberLabels(int count)
		{
			if (windowMemberLabels != null && windowMemberLabels.Length == count + 1) return windowMemberLabels;
			windowMemberLabels = new string[count + 1];
			windowMemberLabels[0] = "自动";
			for (int i = 1; i <= count; i++) windowMemberLabels[i] = i.ToString();
			return windowMemberLabels;
		}

		/// <summary>The window's rows of the 练习 drawer: a card of its own under the stage map's.</summary>
		private void DrawWindowSection(float contentWidth)
		{
			if (Event.current.type == EventType.Layout)
			{
				windowRowsLaidOut = ReSekaiSmallWindow.Shown;
				windowCountLaidOut = player.CharacterCount;
			}
			bool shown = windowRowsLaidOut;
			int count = windowCountLaidOut;
			bool crowd = count > NumbersAtMost;
			GUILayout.Space(5f);
			bool on = G.LSwitch("小窗", ReSekaiSmallWindow.Shown, "单独跟拍一名角色，不计入录像与截屏", "N", false, shown);
			if (on != ReSekaiSmallWindow.Shown) ReSekaiSmallWindow.Shown = on;
			if (!shown) return;
			if (count > 0 && !crowd)
			{
				int member = G.LJoinedChoice("角色", WindowMemberLabels(count), window.Chosen < count ? window.Chosen + 1 : 0, true, true);
				if (member >= 0) window.Chosen = member - 1;
			}
			int pick = G.LJoinedChoice("景别", ReSekaiSmallWindow.FramingNames, (int)ReSekaiSmallWindow.Shot, true, true);
			if (pick >= 0) ReSekaiSmallWindow.Shot = (ReSekaiSmallWindow.Framing)pick;
			pick = G.LJoinedChoice("大小", ReSekaiSmallWindow.SizeNames, ReSekaiSmallWindow.Size, true, true);
			if (pick >= 0) ReSekaiSmallWindow.Size = pick;
			bool facing = G.LSwitch("始终正对角色", ReSekaiSmallWindow.Facing, null, null, true, true);
			if (facing != ReSekaiSmallWindow.Facing) ReSekaiSmallWindow.Facing = facing;
			bool alone = G.LSwitch("隐藏其他角色", ReSekaiSmallWindow.Alone, "仅小窗内生效", null, true);
			if (alone != ReSekaiSmallWindow.Alone) ReSekaiSmallWindow.Alone = alone;
			if (!crowd) return;
			// So many are picked by name, as in 跟随角色.
			GUILayout.Space(6f);
			G.LLabel("小窗角色");
			int cell = DrawCrowd(contentWidth, "自动", window.Chosen);
			if (cell >= 0) window.Chosen = cell - 1;
		}

		// ------------------------------------------------------------------ window

		private void DrawSmallWindow(Rect area)
		{
			if (!WindowVisible)
			{
				windowPanel.Rect = Rect.zero;
				return;
			}
			if (Event.current.type != EventType.Repaint) return;
			// It lies on the stage picture: slate, with its words in the slate palette.
			using var onSlate = G.Slate();
			float h = OnPixels(area.height * (area.height < 520f ? WindowSharesLow : WindowShares)[ReSekaiSmallWindow.Size]);
			float w = OnPixels(h * ReSekaiSmallWindow.Aspect);
			Rect r = LayOutPanel(area, windowPanel, new Vector2(area.xMax - Margin - w, area.y + BelowTopBar), w, h);
			r.x = OnPixels(r.x);
			r.y = OnPixels(r.y);
			windowPanel.Rect = r;
			window.SetPixels(Mathf.RoundToInt(w * G.Scale), Mathf.RoundToInt(h * G.Scale));

			int member = window.Member;
			string name = member < 0 ? null : ReSekaiPractice.MemberName(player.CharacterDataIdOf(member)) ?? $"{member + 1} 号";
			ReSekaiSmallWindow.View now = window.Now;
			G.Round(r, PanelRadius, G.SlatePalette.Ground);
			Texture picture = window.Picture;
			if (picture != null) GUI.DrawTexture(r, picture, ScaleMode.StretchToFill, true, 0f, G.Tint(Color.white), 0f, PanelRadius);
			else if (now == ReSekaiSmallWindow.View.Away || now == ReSekaiSmallWindow.View.Hidden)
			{
				string state = member < 0 ? "当前无角色登场" : now == ReSekaiSmallWindow.View.Hidden ? "已隐藏" : "当前未登场";
				float y = r.center.y - (name != null ? 22f : 11f);
				if (name != null)
				{
					G.Line(new Rect(r.x + 10f, y, r.width - 20f, 24f), name, 14, G.TextColor, true, TextAnchor.MiddleCenter);
					y += 24f;
				}
				G.Line(new Rect(r.x + 10f, y, r.width - 20f, 20f), state, 13, G.TextDim, false, TextAnchor.MiddleCenter);
			}
			G.RoundOutline(r, PanelRadius, 1.5f, G.OverlayEdge);
			if (!hudVisible || hudAlpha <= 0.005f) return;

			Color saved = GUI.color;
			GUI.color = new Color(saved.r, saved.g, saved.b, saved.a * hudAlpha);
			if (member >= 0) DrawWindowName(r, member, now == ReSekaiSmallWindow.View.Live ? name : null);
			DrawWindowButton(CloseRect(r), ReSekaiIcon.Close, null, WindowCloseButton);
			DrawWindowButton(FramingRect(r), ReSekaiIcon.Refresh, r.width < WindowNarrow ? null : ReSekaiSmallWindow.FramingNames[(int)ReSekaiSmallWindow.Shot], WindowFramingButton);
			GUI.color = saved;
		}

		/// <summary>On the grid of the screen's own pixels, so the picture is not drawn between them.</summary>
		private static float OnPixels(float v) => Mathf.Round(v * G.Scale) / G.Scale;

		/// <summary>The number, in the character's colour as on the map, and the name.</summary>
		private void DrawWindowName(Rect r, int member, string name)
		{
			const float height = 28f, disc = 20f;
			float room = r.width - 8f - WindowButtonSize - WindowButtonInset - 6f;
			float w = name == null ? height : Mathf.Min(room, 4f + disc + 6f + G.Measure(name, 13, true) + 12f);
			Rect plate = new Rect(r.x + 8f, r.y + 8f, w, height);
			G.Round(plate, height / 2f, G.OverlayFill);
			Sekai.Core.CharacterModel ch = player.GetCharacterAtIndex(member);
			Color color = ch != null ? ReSekaiStageMap.MemberColor(ch, member) : G.TabOnColor;
			G.Dot(plate.x + 4f + disc / 2f, plate.center.y, disc / 2f, color);
			G.Text(new Rect(plate.x + 4f, plate.y, disc, height), (member + 1).ToString(), 12, InkOn(color), true, TextAnchor.MiddleCenter);
			if (name != null) G.Line(new Rect(plate.x + 4f + disc + 6f, plate.y, w - disc - 18f, height), name, 13, G.TextColor, true);
		}

		private static Rect CloseRect(Rect r) => new Rect(r.xMax - WindowButtonInset - WindowButtonSize, r.y + WindowButtonInset, WindowButtonSize, WindowButtonSize);

		private static Rect FramingRect(Rect r)
		{
			float w = r.width < WindowNarrow ? WindowButtonSize : 74f;
			return new Rect(r.xMax - WindowButtonInset - w, r.yMax - WindowButtonInset - WindowButtonSize, w, WindowButtonSize);
		}

		private void DrawWindowButton(Rect r, ReSekaiIcon icon, string label, int button)
		{
			bool down = GUIUtility.hotControl == windowPanel.ControlId && windowPanel.Pressed == button;
			G.Round(r, r.height / 2f, G.OverlayFill);
			if (down || (G.Hover(r) && !OverControls(Event.current.mousePosition))) G.Round(r, r.height / 2f, new Color(1f, 1f, 1f, down ? 0.2f : 0.12f));
			G.RoundOutline(r, r.height / 2f, 1.5f, G.OverlayEdge);
			if (label == null)
			{
				ReSekaiIcons.Draw(r, icon, G.TextColor, 16f);
				return;
			}
			float text = G.Measure(label, 13), x = r.center.x - (15f + 5f + text) / 2f;
			ReSekaiIcons.Draw(new Rect(x, r.y, 15f, r.height), icon, G.TextColor, 15f);
			G.Text(new Rect(x + 20f, r.y, text + 4f, r.height), label, 13, G.TextColor);
		}

		/// <summary>The window's buttons are there with the other controls; a finger gets some more room than they show.</summary>
		private int WindowButtonAt(Vector2 p)
		{
			if (!hudVisible || hudAlpha <= 0.6f) return 0;
			Rect r = windowPanel.Rect;
			float more = Application.isMobilePlatform ? WindowButtonInset : 0f;
			if (Grown(CloseRect(r), more).Contains(p)) return WindowCloseButton;
			return Grown(FramingRect(r), more).Contains(p) ? WindowFramingButton : 0;
		}

		private static Rect Grown(Rect r, float by) => new Rect(r.x - by, r.y - by, r.width + by * 2f, r.height + by * 2f);

		private void PressWindowButton(int button)
		{
			if (button == WindowCloseButton) ToggleWindow();
			else ReSekaiSmallWindow.Shot = (ReSekaiSmallWindow.Framing)(((int)ReSekaiSmallWindow.Shot + 1) % ReSekaiSmallWindow.FramingNames.Length);
		}
	}
}
