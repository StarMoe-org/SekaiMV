using System;
using ReSekai;
using UnityEngine;
using UnityEngine.UI;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The settings of a borrowed hairstyle, over the game's costume screen: a button beside the back button that opens a
	/// panel on the right, where the character on the left stays in sight. What moves the hair shows at once; what needs
	/// the model built again waits until the slider rests.
	/// </summary>
	public sealed class MVHairLiveTweakOverlay : MonoBehaviour
	{
		/// <summary>The costume screen; the specs handed to it are its own to keep.</summary>
		public interface IHost
		{
			/// <summary>Any change, at once.</summary>
			void OnHairTweaked(MVHairSwapSpec spec);

			/// <summary>The model has to be built again.</summary>
			void OnHairRebuild(MVHairSwapSpec spec);

			/// <summary>Nothing has moved for a moment: the time to save.</summary>
			void OnHairSettled(MVHairSwapSpec spec);
		}

		private static readonly string[] ForeheadLabels = { "新刘海", "不要阴影", "保持原样" };
		private static readonly string[] ForeheadModes = { MVHairSwapSpec.ForeheadRebake, MVHairSwapSpec.ForeheadClean, MVHairSwapSpec.ForeheadRaw };

		private const float SettleSeconds = 0.45f;
		private const float RebuildSeconds = 0.25f;

		private static MVHairLiveTweakOverlay instance;

		private IHost host;
		private MVHairSwapSpec spec;
		private string wearer;
		private bool open;
		private bool more;
		private Vector2 scroll;
		private MVHairSwapRuntime shown;
		private int shownVersion;
		private float settleAt = -1f;
		private float rebuildAt = -1f;
		private RectTransform shield;

		/// <summary>The hair on show; null hides the panel (the character has its own). The panel goes with its screen.</summary>
		public static void Sync<T>(T screen, MVHairSwapSpec current, string wearerName) where T : MonoBehaviour, IHost
		{
			if (current == null || !current.IsActive)
			{
				Close();
				return;
			}
			if (instance == null)
			{
				instance = new GameObject("MVHairLiveTweakOverlay").AddComponent<MVHairLiveTweakOverlay>();
			}
			else if (!current.SameHair(instance.spec))
			{
				instance.Settle();
				instance.rebuildAt = -1f;
			}
			// The same hair again: what still has to be saved or built stays due.
			instance.host = screen;
			instance.spec = current.Clone();
			instance.wearer = wearerName;
			instance.shown = null;
		}

		public static void ClosePanel()
		{
			if (instance != null) instance.open = false;
		}

		public static void Close()
		{
			if (instance == null) return;
			instance.Settle();
			Destroy(instance.gameObject);
			instance = null;
		}

		/// <summary>The game's screen underneath takes the same touches: an invisible picture as large as what is drawn here catches them.</summary>
		private void Awake()
		{
			Canvas canvas = new GameObject("Shield", typeof(Canvas), typeof(GraphicRaycaster)).GetComponent<Canvas>();
			canvas.transform.SetParent(transform, false);
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 5000;
			Image image = new GameObject("Area", typeof(Image)).GetComponent<Image>();
			image.color = Color.clear;
			shield = image.rectTransform;
			shield.SetParent(canvas.transform, false);
		}

		private void Cover(Rect drawn)
		{
			if (Event.current.type != EventType.Repaint) return;
			Rect full = G.Full;
			shield.anchorMin = new Vector2(drawn.x / full.width, 1f - drawn.yMax / full.height);
			shield.anchorMax = new Vector2(drawn.xMax / full.width, 1f - drawn.y / full.height);
			shield.offsetMin = shield.offsetMax = Vector2.zero;
		}

		private void Update()
		{
			if (!(host is MonoBehaviour screen) || screen == null)
			{
				Destroy(gameObject);
				return;
			}
			// A model built meanwhile was built with the settings of when it was asked for.
			MVHairSwapRuntime runtime = MVHairSwapRuntime.Latest;
			if (runtime != null && (runtime != shown || runtime.Version != shownVersion))
			{
				shown = runtime;
				shownVersion = runtime.Version;
				runtime.ApplyTweaks(spec);
			}
			if (rebuildAt >= 0f && Time.unscaledTime >= rebuildAt)
			{
				rebuildAt = -1f;
				host.OnHairRebuild(spec.Clone());
			}
			if (settleAt >= 0f && Time.unscaledTime >= settleAt) Settle();
		}

		private void Settle()
		{
			if (settleAt < 0f) return;
			settleAt = -1f;
			host.OnHairSettled(spec.Clone());
		}

		private void OnGUI()
		{
			GUI.depth = -20;
			G.Begin();
			if (open) DrawPanel(G.Area);
			else DrawButton(G.Area);
			G.End();
		}

		private void DrawButton(Rect area)
		{
			const string label = "移植发型设置";
			float width = G.ButtonWidth(label, ReSekaiIcon.Pencil, 13, 40f, null, ReSekaiIcon.None, null, true, 14f);
			Rect button = new Rect(MVPreviewMotionOverlay.NextButtonX(area), area.y + 18f, width, 40f);
			Cover(button);
			if (G.Button(button, label, ReSekaiIcon.Pencil, G.Look.Overlay, false, "发色、额头阴影、贴合与位置", null, 13,
				ReSekaiIcon.None, null, true, 20f))
			{
				MVPreviewMotionOverlay.ClosePanel();
				open = true;
			}
		}

		private void DrawPanel(Rect area)
		{
			float w = Mathf.Min(Mathf.Clamp(area.width * 0.46f, 340f, 460f), area.width - 28f);
			float inner = w - 32f;
			bool moved = false, rebuild = false;
			float content = Layout(inner, false, ref moved, ref rebuild);
			float h = Mathf.Min(area.height - 28f, 92f + content);
			Rect box = new Rect(area.xMax - w - 14f, area.y + 14f, w, h);
			Cover(box);
			G.FloatingPanel(box, 18f);
			G.Line(new Rect(box.x + 16f, box.y + 12f, w - 76f, 24f), "移植发型设置", 16, G.TextColor, true);
			G.Line(new Rect(box.x + 16f, box.y + 36f, w - 76f, 18f), MVHairCatalog.Describe(spec), 12, G.AccentInk);
			if (G.Button(new Rect(box.xMax - 54f, box.y + 10f, 44f, 44f), null, ReSekaiIcon.Close, G.Look.Ghost, false, "收起", null, 0, ReSekaiIcon.None, null, null, 22f)) open = false;
			G.Fill(new Rect(box.x + 16f, box.y + 60f, inner, 1f), G.Hairline);
			Rect view = new Rect(box.x + 16f, box.y + 68f, w - 22f, h - 80f);
			float width = Mathf.Min(G.BeginScroll(36, view, ref scroll, content), inner);
			Layout(width, true, ref moved, ref rebuild);
			G.EndScroll();
			if (!moved && !rebuild) return;
			if (shown != null) shown.ApplyTweaks(spec);
			host.OnHairTweaked(spec.Clone());
			settleAt = Time.unscaledTime + SettleSeconds;
			if (rebuild) rebuildAt = Time.unscaledTime + RebuildSeconds;
		}

		/// <summary>Draws the settings, or only measures them; returns their height.</summary>
		private float Layout(float w, bool draw, ref bool moved, ref bool rebuild)
		{
			float y = 2f;
			y = LayoutReport(w, y, draw);

			rebuild |= Toggle(w, ref y, draw, $"染成{wearer}的发色", ref spec.matchTargetColor, 0x7E01, "按原来头发的颜色重新上色，渐变和左右两色也会照着来");
			rebuild |= Toggle(w, ref y, draw, "自动贴合头型", ref spec.autoFitHead, 0x7E02, "按两个角色头型的差别调整头发，并接好耳边的发际线");
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && !spec.HasDedicatedHead;
			bool strip = spec.EffectiveStripBuiltInAccessory;
			if (Toggle(w, ref y, draw, spec.HasDedicatedHead ? "去掉自带发饰（正在使用专用头饰）" : "去掉自带发饰", ref strip, 0x7E03, "去掉发型里自带的发圈、发带和发夹"))
			{
				spec.stripBuiltInAccessory = strip;
				rebuild = true;
			}
			GUI.enabled = enabled;

			y += 4f;
			Title(w, ref y, draw, "额头上的刘海阴影");
			if (draw)
			{
				int mode = Array.IndexOf(ForeheadModes, spec.EffectiveForeheadMode);
				int pick = G.Segmented(new Rect(0f, y, w, 40f), ForeheadLabels, mode, 12);
				if (pick >= 0 && pick != mode)
				{
					spec.foreheadMode = ForeheadModes[pick];
					rebuild = true;
				}
			}
			y += 52f;

			Title(w, ref y, draw, "手动调整");
			GUI.enabled = enabled && spec.autoFitHead;
			moved |= Slide(w, ref y, draw, "贴合强度", ref spec.fitBlend, 0f, 1.3f, Percent(spec.fitBlend));
			GUI.enabled = enabled;
			moved |= Slide(w, ref y, draw, "宽", ref spec.extraWidthScale, 0.85f, 1.2f, Percent(spec.extraWidthScale));
			moved |= Slide(w, ref y, draw, "高", ref spec.extraScaleY, 0.85f, 1.2f, Percent(spec.extraScaleY));
			moved |= Slide(w, ref y, draw, "厚", ref spec.extraScaleZ, 0.85f, 1.2f, Percent(spec.extraScaleZ));
			moved |= Slide(w, ref y, draw, "上下", ref spec.extraOffsetY, -0.02f, 0.02f, Millimetres(spec.extraOffsetY));
			moved |= Slide(w, ref y, draw, "前后", ref spec.extraOffsetZ, -0.02f, 0.02f, Millimetres(spec.extraOffsetZ));
			moved |= Slide(w, ref y, draw, "刘海上下", ref spec.bangOffsetY, -0.01f, 0.01f, Millimetres(spec.bangOffsetY));
			moved |= Slide(w, ref y, draw, "刘海前后", ref spec.bangOffsetZ, -0.008f, 0.008f, Millimetres(spec.bangOffsetZ));
			moved |= Slide(w, ref y, draw, "固定发尾", ref spec.tipProtect, 0f, 1f, Percent(spec.tipProtect));
			if (draw) G.Line(new Rect(0f, y, w, 18f), "手动调整不会重算上面的数据和额头阴影", 12, G.TextFaint);
			y += 26f;

			const float buttonHeight = 40f;
			if (draw)
			{
				float resetWidth = G.ButtonWidth("恢复默认", ReSekaiIcon.Undo, 12, buttonHeight, null, ReSekaiIcon.None, null, false, 12f);
				if (G.Button(new Rect(0f, y, resetWidth, buttonHeight), "恢复默认", ReSekaiIcon.Undo, G.Look.Panel, false, "手动调整全部归零", null, 12))
				{
					spec.ResetLiveTweaks();
					moved = true;
				}
				string moreLabel = more ? "收起" : "更多参数";
				ReSekaiIcon moreIcon = more ? ReSekaiIcon.ChevronUp : ReSekaiIcon.ChevronDown;
				float moreWidth = G.ButtonWidth(moreLabel, moreIcon, 12, buttonHeight, null, ReSekaiIcon.None, null, false, 12f);
				if (G.Button(new Rect(resetWidth + 8f, y, moreWidth, buttonHeight), moreLabel, moreIcon, G.Look.Line, false, null, null, 12)) more = !more;
			}
			y += buttonHeight + 12f;
			if (!more) return y;

			rebuild |= Slide(w, ref y, draw, "离头距离", ref spec.marginMm, 0f, 5f, $"{spec.marginMm:0.0} mm");
			rebuild |= Slide(w, ref y, draw, "刘海对齐眼睛", ref spec.eyeAlignWeight, 0f, 1.25f, Percent(spec.eyeAlignWeight));
			rebuild |= Slide(w, ref y, draw, "上色强度", ref spec.colorBlend, 0f, 1f, Percent(spec.colorBlend));
			rebuild |= Slide(w, ref y, draw, "渐变强度", ref spec.spatialWeight, 0f, 1.5f, Percent(spec.spatialWeight));
			rebuild |= Slide(w, ref y, draw, "色相", ref spec.hueShift, -0.5f, 0.5f, $"{spec.hueShift * 360f:+0;-0;0}°");
			rebuild |= Slide(w, ref y, draw, "饱和度", ref spec.satScale, 0.5f, 1.5f, Percent(spec.satScale));
			rebuild |= Slide(w, ref y, draw, "亮度", ref spec.valOffset, -0.25f, 0.25f, $"{spec.valOffset * 100f:+0;-0;0}%");
			y += 6f;
			if (draw)
			{
				float resetWidth = G.ButtonWidth("全部恢复默认", ReSekaiIcon.Undo, 12, buttonHeight, null, ReSekaiIcon.None, null, false, 12f);
				if (G.Button(new Rect(0f, y, resetWidth, buttonHeight), "全部恢复默认", ReSekaiIcon.Undo, G.Look.Panel, false, "发色、贴合、发饰、额头阴影和所有参数都恢复默认", null, 12))
				{
					spec.ResetAll();
					moved = rebuild = true;
				}
			}
			return y + buttonHeight + 8f;
		}

		/// <summary>How the fit came out. Always three lines high: what lies below stays where it is, whatever there is to say.</summary>
		private float LayoutReport(float w, float y, bool draw)
		{
			const float height = 14f + 3f * 18f;
			if (draw)
			{
				G.Round(new Rect(0f, y, w, height), 10f, G.Raised);
				MVHairFitMetrics m = shown != null ? shown.Metrics : null;
				int line = 0;
				if (MVHairSwapper.IsPreparing) ReportLine(w, y, line, "正在处理…");
				else if (m != null)
				{
					ReportLine(w, y, line++, m.Fitted ? $"已贴合：陷进头里最深 {m.ClipBeforeMaxMm:0.0} → {m.ClipAfterMaxMm:0.0} mm，头宽比 {m.WidthRatio:0.00}" : "没有贴合头型");
					if (m.Fitted && m.EarSeamMaxMm >= 0f) ReportLine(w, y, line++, $"耳边发际线最大偏差 {m.EarSeamMaxMm:0.0} mm");
					ReportLine(w, y, line, "发色：" + (string.IsNullOrEmpty(m.ColorModeLabel) ? "没有改动" : m.ColorModeLabel));
				}
			}
			return y + height + 10f;
		}

		private static void ReportLine(float w, float y, int index, string text)
		{
			G.Line(new Rect(12f, y + 7f + index * 18f, w - 24f, 18f), text, 12, G.TextDim);
		}

		private static string Percent(float value) => $"{value * 100f:0}%";

		private static string Millimetres(float metres) => $"{metres * 1000f:+0.0;-0.0;0.0} mm";

		private static void Title(float w, ref float y, bool draw, string text)
		{
			if (draw) G.Line(new Rect(0f, y, w, 20f), text, 13, G.TextColor, true);
			y += 26f;
		}

		private static bool Toggle(float w, ref float y, bool draw, string label, ref bool value, int id, string tip)
		{
			Rect r = new Rect(0f, y, w, 40f);
			y += 46f;
			if (!draw) return false;
			G.Round(r, 10f, G.Raised);
			G.Line(new Rect(r.x + 12f, r.y, r.width - 72f, r.height), label, 13, G.TextColor);
			bool next = G.Switch(new Rect(r.xMax - 56f, r.center.y - 12f, 44f, 24f), value, id, tip);
			if (next == value) return false;
			value = next;
			return true;
		}

		private static bool Slide(float w, ref float y, bool draw, string label, ref float value, float min, float max, string shownValue)
		{
			const float labelWidth = 98f, valueWidth = 64f, height = 34f;
			Rect r = new Rect(0f, y, w, height);
			y += height;
			if (!draw) return false;
			G.Line(new Rect(r.x, r.y, labelWidth, height), label, 12, G.TextDim);
			G.Text(new Rect(r.xMax - valueWidth, r.y, valueWidth, height), shownValue, 12, G.TextColor, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
			float next = G.Slider(new Rect(r.x + labelWidth, r.y, w - labelWidth - valueWidth - 8f, height), value, min, max);
			if (Mathf.Approximately(next, value)) return false;
			value = next;
			return true;
		}
	}
}
