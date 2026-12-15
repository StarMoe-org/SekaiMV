using System.Collections.Generic;
using UnityEngine;

namespace ReSekai
{
	/// <summary>
	/// The drawn controls: rounded surfaces, icon buttons, segmented choices, switches, sliders, fields, tags and tooltips.
	/// Everything is drawn by hand so it can be rounded and tinted; GUI.color fades it all together.
	/// </summary>
	public static partial class ReSekaiGui
	{
		public enum Look
		{
			/// <summary>Floating on the stage picture: dark and see-through.</summary>
			Overlay,
			/// <summary>Inside a panel: a filled button.</summary>
			Panel,
			/// <summary>No surface until hovered.</summary>
			Ghost,
			/// <summary>The main action.</summary>
			Accent,
			/// <summary>Overlay surface with an accent ring: something open, or the main action of a toolbar.</summary>
			Outline,
			Danger,
			/// <summary>A thin outline only: a quiet action next to louder ones.</summary>
			Line,
			/// <summary>The confirming button of a question that deletes something.</summary>
			Destructive,
			/// <summary>On a see-through panel over the stage: a faint light surface.</summary>
			Soft,
			/// <summary>Something open or chosen that is not the main action: a tint of the accent, accent text.</summary>
			Tinted
		}

		public const string ThinScrollbarName = "cpthinbar";

		// Sizes for the apps' own layouts (GUI units), so controls are alike everywhere and big enough to hit by touch.
		/// <summary>A button or field in a panel or a toolbar.</summary>
		public const float ControlHeight = 40f;
		/// <summary>A main button, a button of a drawer (LButton), a segmented choice of a card.</summary>
		public const float LargeControlHeight = 44f;
		/// <summary>A segmented choice of a drawer or card.</summary>
		public const float SegmentedHeight = 40f;
		/// <summary>The least height of a list row (ListRow).</summary>
		public const float ListRowMinHeight = 48f;
		/// <summary>LSwitchRow.</summary>
		public const float SwitchRowHeight = 56f;
		/// <summary>LSliderRow.</summary>
		public const float SliderRowHeight = 36f;
		/// <summary>The least size anything clickable should offer to a finger.</summary>
		public const float MinHitSize = 40f;

		/// <summary>
		/// A rectangle grown to at least <see cref="MinHitSize"/> each way about its centre: the area to give Click or
		/// Switch for a small control where its neighbours leave room (the kit does not grow controls by itself, so
		/// neighbours never overlap).
		/// </summary>
		public static Rect HitArea(Rect r, float min = MinHitSize)
		{
			float w = Mathf.Max(r.width, min), h = Mathf.Max(r.height, min);
			return new Rect(r.center.x - w / 2f, r.center.y - h / 2f, w, h);
		}

		private static readonly GUIContent tempContent = new GUIContent();
		private static readonly Dictionary<int, GUIStyle> textStyles = new Dictionary<int, GUIStyle>();
		private static readonly Dictionary<int, GUIStyle> fieldStyles = new Dictionary<int, GUIStyle>();
		private static readonly Dictionary<int, Texture2D> cornerTextures = new Dictionary<int, Texture2D>();
		private static readonly Dictionary<string, string> fitted = new Dictionary<string, string>();
		private static readonly Dictionary<string, string> wrapped = new Dictionary<string, string>();
		private static readonly float[] segmentWidths = new float[16];
		private static bool? shaderRounding;
		private static Texture2D fadeDown;
		private static Texture2D fadeUp;
		private static Texture2D fadeRight;
		private static Texture2D glowTexture;
		private static Texture2D dashTexture;
		private static GUIStyle shadowStyle;
		private static GUIStyle sliderNone;
		private static GUIStyle thumbNone;
		private static GUIStyle cell;
		private static readonly GUIStyle[] joinedCells = new GUIStyle[4];
		private static GUIStyle caption;
		private static string frameTip;
		private static string shownTip;
		private static float tipSince;
		private static int scrollDepth;
		/// <summary>What shows of the innermost BeginScroll, in its content coordinates.</summary>
		private static Rect scrollVisible;

		public static GUIStyle ThinScrollbar { get; private set; }

		// ------------------------------------------------------------------ setup

		private static void ResetKitStyles()
		{
			textStyles.Clear();
			fieldStyles.Clear();
		}

		/// <summary>Called by EnsureSkin once the skin and its fonts exist.</summary>
		private static void EnsureKit()
		{
			fadeDown = Ramp(1, 64, (x, y) => y);
			fadeUp = Ramp(1, 64, (x, y) => 1f - y);
			fadeRight = Ramp(64, 1, (x, y) => (1f - x) * (1f - x));
			glowTexture = Ramp(96, 96, (x, y) =>
			{
				float d = Mathf.Clamp01(Vector2.Distance(new Vector2(x, y), new Vector2(0.5f, 0.5f)) * 2f);
				return (1f - d) * (1f - d);
			});
			// A soft rounded shadow, nine-sliced: 24 texels of falloff around a solid middle.
			Texture2D shadow = Ramp(96, 96, (x, y) =>
			{
				float px = x * 95f, py = y * 95f;
				float dx = Mathf.Max(0f, Mathf.Max(36f - px, px - 59f));
				float dy = Mathf.Max(0f, Mathf.Max(36f - py, py - 59f));
				float d = Mathf.Max(0f, Mathf.Sqrt(dx * dx + dy * dy) - 12f);
				float a = Mathf.Clamp01(1f - d / 24f);
				return a * a;
			});
			shadowStyle = new GUIStyle { border = new RectOffset(40, 40, 40, 40) };
			shadowStyle.normal.background = shadow;

			dashTexture = new Texture2D(8, 1, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				wrapMode = TextureWrapMode.Repeat,
				filterMode = FilterMode.Point
			};
			for (int i = 0; i < 8; i++) dashTexture.SetPixel(i, 0, new Color(1f, 1f, 1f, i < 4 ? 1f : 0f));
			dashTexture.Apply();

			sliderNone = new GUIStyle { fixedHeight = 0f };
			thumbNone = new GUIStyle { fixedWidth = 18f, fixedHeight = 22f };
			cell = new GUIStyle { margin = new RectOffset(0, 0, 3, 3) };
			for (int i = 0; i < 4; i++) joinedCells[i] = new GUIStyle { margin = new RectOffset(0, 0, (i & 1) != 0 ? 0 : 3, (i & 2) != 0 ? 0 : 3) };
			caption = new GUIStyle(skin.label)
			{
				fontSize = TypeSize(12), wordWrap = true, richText = false, alignment = TextAnchor.UpperLeft,
				padding = new RectOffset(2, 2, 2, 4), margin = new RectOffset(0, 0, 2, 4), clipping = TextClipping.Overflow
			};
			caption.normal.textColor = TextDim;

			skin.settings.cursorColor = AccentColor;
			skin.settings.selectionColor = Accent(0.35f);

			// A thin rounded scrollbar; GUI finds its thumb and buttons by name in the skin.
			Texture2D pill = PillTexture(6, new Color(1f, 1f, 1f, 0.22f));
			ThinScrollbar = new GUIStyle { name = ThinScrollbarName, fixedWidth = 6f, margin = new RectOffset(6, 0, 0, 0) };
			var thumb = new GUIStyle { name = ThinScrollbarName + "thumb", fixedWidth = 6f, border = new RectOffset(3, 3, 3, 3) };
			thumb.normal.background = pill;
			var up = new GUIStyle { name = ThinScrollbarName + "upbutton", fixedHeight = 0f, fixedWidth = 6f };
			var down = new GUIStyle { name = ThinScrollbarName + "downbutton", fixedHeight = 0f, fixedWidth = 6f };
			var custom = new List<GUIStyle>(skin.customStyles ?? new GUIStyle[0]) { ThinScrollbar, thumb, up, down };
			skin.customStyles = custom.ToArray();
		}

		/// <summary>A white texture whose alpha comes from <paramref name="alpha"/>(x, y), both 0..1 with y up.</summary>
		private static Texture2D Ramp(int width, int height, System.Func<float, float, float> alpha)
		{
			var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear
			};
			var pixels = new Color32[width * height];
			for (int j = 0; j < height; j++)
			{
				for (int i = 0; i < width; i++)
				{
					float a = alpha(width > 1 ? i / (float)(width - 1) : 0f, height > 1 ? j / (float)(height - 1) : 0f);
					pixels[j * width + i] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(a) * 255f));
				}
			}
			tex.SetPixels32(pixels);
			tex.Apply();
			return tex;
		}

		private static Texture2D PillTexture(int size, Color color)
		{
			var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
			float r = size / 2f;
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
					tex.SetPixel(x, y, new Color(color.r, color.g, color.b, color.a * Mathf.Clamp01(r - d + 0.5f)));
				}
			}
			tex.Apply();
			return tex;
		}

		/// <summary>Unity draws rounded rectangles with a built-in shader; if a build lacks it, corners come from textures.</summary>
		private static bool ShaderRounding
		{
			get
			{
				if (shaderRounding == null)
				{
					shaderRounding = Shader.Find("Hidden/Internal-GUIRoundedRect") != null;
					Debug.Log("[ReSekaiGui] rounded corners: " + (shaderRounding.Value ? "GUI shader" : "texture fallback"));
				}
				return shaderRounding.Value;
			}
		}

		// ------------------------------------------------------------------ painting

		/// <summary>The colour as it will show: times GUI.color (the HUD fade) and halved while disabled.</summary>
		public static Color Tint(Color c)
		{
			Color g = GUI.color;
			return new Color(c.r * g.r, c.g * g.g, c.b * g.b, c.a * g.a * (GUI.enabled ? 1f : 0.5f));
		}

		public static void Round(Rect r, float radius, Color color)
		{
			if (Event.current.type != EventType.Repaint || r.width <= 0f || r.height <= 0f) return;
			Color c = Tint(color);
			if (c.a <= 0.002f) return;
			radius = Mathf.Clamp(radius, 0f, Mathf.Min(r.width, r.height) * 0.5f);
			if (radius < 0.5f)
			{
				GUI.DrawTexture(r, White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			}
			else if (ShaderRounding)
			{
				GUI.DrawTexture(r, White, ScaleMode.StretchToFill, true, 0f, c, 0f, radius);
			}
			else
			{
				RoundFromTextures(r, radius, c);
			}
		}

		public static void RoundOutline(Rect r, float radius, float width, Color color)
		{
			if (Event.current.type != EventType.Repaint || r.width <= 0f || r.height <= 0f) return;
			Color c = Tint(color);
			if (c.a <= 0.002f) return;
			radius = Mathf.Clamp(radius, 0f, Mathf.Min(r.width, r.height) * 0.5f);
			if (ShaderRounding)
			{
				GUI.DrawTexture(r, White, ScaleMode.StretchToFill, true, 0f, c, width, radius);
				return;
			}
			GUI.DrawTexture(new Rect(r.x + radius, r.y, r.width - 2f * radius, width), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.x + radius, r.yMax - width, r.width - 2f * radius, width), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.x, r.y + radius, width, r.height - 2f * radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.xMax - width, r.y + radius, width, r.height - 2f * radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
		}

		private static void RoundFromTextures(Rect r, float radius, Color c)
		{
			int px = Mathf.Clamp(Mathf.RoundToInt(radius * Scale), 1, 128);
			if (!cornerTextures.TryGetValue(px, out Texture2D disc) || disc == null)
			{
				disc = PillTexture(px * 2, Color.white);
				disc.filterMode = FilterMode.Bilinear;
				cornerTextures[px] = disc;
			}
			Color saved = GUI.color;
			GUI.color = c;
			GUI.DrawTextureWithTexCoords(new Rect(r.x, r.y, radius, radius), disc, new Rect(0f, 0.5f, 0.5f, 0.5f));
			GUI.DrawTextureWithTexCoords(new Rect(r.xMax - radius, r.y, radius, radius), disc, new Rect(0.5f, 0.5f, 0.5f, 0.5f));
			GUI.DrawTextureWithTexCoords(new Rect(r.x, r.yMax - radius, radius, radius), disc, new Rect(0f, 0f, 0.5f, 0.5f));
			GUI.DrawTextureWithTexCoords(new Rect(r.xMax - radius, r.yMax - radius, radius, radius), disc, new Rect(0.5f, 0f, 0.5f, 0.5f));
			GUI.color = saved;
			GUI.DrawTexture(new Rect(r.x + radius, r.y, r.width - 2f * radius, radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.x, r.y + radius, r.width, r.height - 2f * radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.x + radius, r.yMax - radius, r.width - 2f * radius, radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
		}

		/// <summary>A panel of the start screens: the surface everything else sits on.</summary>
		public static void Panel(Rect r, float radius = 18f)
		{
			Round(r, radius, PanelColor);
			RoundOutline(r, radius, 1f, Hairline);
		}

		/// <summary>A panel or dialog over other content: its shadow first, then a slightly stronger edge.</summary>
		public static void FloatingPanel(Rect r, float radius = 18f)
		{
			Shadow(r);
			Round(r, radius, PanelColor);
			RoundOutline(r, radius, 1f, HairlineStrong);
		}

		public static void Shadow(Rect r, float alpha = 0.55f)
		{
			if (Event.current.type != EventType.Repaint) return;
			Color saved = GUI.color;
			GUI.color = Tint(new Color(0f, 0f, 0f, alpha));
			shadowStyle.Draw(new Rect(r.x - 28f, r.y - 18f, r.width + 56f, r.height + 60f), false, false, false, false);
			GUI.color = saved;
		}

		/// <summary>The colour at full strength on the left, gone at the right; <paramref name="topRadius"/> rounds the two top corners.</summary>
		public static void FadeRight(Rect r, Color color, float topRadius = 0f)
		{
			if (Event.current.type != EventType.Repaint || r.width <= 0f || r.height <= 0f) return;
			if (topRadius > 0.5f && ShaderRounding)
			{
				GUI.DrawTexture(r, fadeRight, ScaleMode.StretchToFill, true, 0f, Tint(color), Vector4.zero, new Vector4(topRadius, topRadius, 0f, 0f));
			}
			else
			{
				GUI.DrawTexture(r, fadeRight, ScaleMode.StretchToFill, true, 0f, Tint(color), 0f, 0f);
			}
		}

		/// <summary>A soft round light, brightest at the centre of the rectangle.</summary>
		public static void Glow(Rect r, Color color)
		{
			if (Event.current.type != EventType.Repaint) return;
			GUI.DrawTexture(r, glowTexture, ScaleMode.StretchToFill, true, 0f, Tint(color), 0f, 0f);
		}

		/// <summary>Black fading to clear: darkest at the top, or at the bottom.</summary>
		public static void Scrim(Rect r, bool darkAtTop, float alpha)
		{
			if (Event.current.type != EventType.Repaint) return;
			GUI.DrawTexture(r, darkAtTop ? fadeDown : fadeUp, ScaleMode.StretchToFill, true, 0f, Tint(new Color(0f, 0f, 0f, alpha)), 0f, 0f);
		}

		/// <summary>A horizontal dashed line, 4 on and 4 off.</summary>
		public static void Dashed(Rect r, Color color)
		{
			if (Event.current.type != EventType.Repaint || r.width <= 0f) return;
			Color saved = GUI.color;
			GUI.color = Tint(color);
			GUI.DrawTextureWithTexCoords(r, dashTexture, new Rect(0f, 0f, r.width / 8f, 1f));
			GUI.color = saved;
		}

		public static void Dot(float centerX, float centerY, float radius, Color color)
		{
			Round(new Rect(centerX - radius, centerY - radius, radius * 2f, radius * 2f), radius, color);
		}

		public static void ProgressBar(Rect r, float value)
		{
			Round(r, r.height / 2f, new Color(1f, 1f, 1f, 0.1f));
			float w = r.width * Mathf.Clamp01(value);
			if (w > 0.5f) Round(new Rect(r.x, r.y, Mathf.Max(w, r.height), r.height), r.height / 2f, AccentColor);
		}

		/// <summary>The refresh icon turning: something is in progress. Only outside scroll views.</summary>
		public static void Spinner(Rect r, Color color, float size = 16f)
		{
			if (Event.current.type != EventType.Repaint) return;
			Matrix4x4 saved = GUI.matrix;
			Vector3 pivot = new Vector3(r.center.x * Scale, r.center.y * Scale, 0f);
			float angle = Time.unscaledTime * 300f % 360f;
			GUI.matrix = Matrix4x4.TRS(pivot, Quaternion.Euler(0f, 0f, angle), Vector3.one) * Matrix4x4.TRS(-pivot, Quaternion.identity, Vector3.one) * saved;
			ReSekaiIcons.Draw(r, ReSekaiIcon.Refresh, color, size);
			GUI.matrix = saved;
		}

		// ------------------------------------------------------------------ text

		public static GUIStyle TextStyle(int size, bool bold = false, TextAnchor anchor = TextAnchor.MiddleLeft, bool clip = false,
			ReSekaiFont font = ReSekaiFont.Ui, bool wrap = false)
		{
			// The two embedded fonts are single weights.
			bold &= font == ReSekaiFont.Ui;
			int key = (size << 12) | ((int)font << 9) | ((int)anchor << 4) | (bold ? 4 : 0) | (clip ? 2 : 0) | (wrap ? 1 : 0);
			if (textStyles.TryGetValue(key, out GUIStyle style)) return style;
			// Bold Chinese from a real heavy face where the system has one; Unity's own bold is a smeared copy of the regular.
			bool boldFace = bold && fonts[UiBoldSlot] != null;
			style = new GUIStyle(skin.label)
			{
				font = boldFace ? fonts[UiBoldSlot] : fonts[(int)font],
				fontSize = font == ReSekaiFont.Mono ? size : TypeSize(size),
				fontStyle = bold && !boldFace ? FontStyle.Bold : FontStyle.Normal,
				alignment = anchor,
				wordWrap = wrap,
				richText = false,
				// CJK glyphs of the system font sit low; a little more room below keeps them centred and uncut.
				padding = font == ReSekaiFont.Ui ? new RectOffset(0, 0, 1, 3) : new RectOffset(0, 0, 0, 0),
				margin = new RectOffset(0, 0, 0, 0),
				clipping = clip ? TextClipping.Clip : TextClipping.Overflow
			};
			textStyles[key] = style;
			return style;
		}

		public static void Text(Rect r, string text, int size, Color color, bool bold = false, TextAnchor anchor = TextAnchor.MiddleLeft, bool clip = false,
			ReSekaiFont font = ReSekaiFont.Ui)
		{
			if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(text)) return;
			GUIStyle style = TextStyle(size, bold, anchor, clip, font);
			style.normal.textColor = color;
			GUI.Label(r, text, style);
		}

		/// <summary>One line that ends in an ellipsis when it does not fit the rectangle.</summary>
		public static void Line(Rect r, string text, int size, Color color, bool bold = false, TextAnchor anchor = TextAnchor.MiddleLeft,
			ReSekaiFont font = ReSekaiFont.Ui)
		{
			if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(text)) return;
			Text(r, Fit(text, r.width, size, bold, font), size, color, bold, anchor, false, font);
		}

		/// <summary>The text, or its longest beginning plus an ellipsis, that fits <paramref name="width"/>.</summary>
		public static string Fit(string text, float width, int size, bool bold = false, ReSekaiFont font = ReSekaiFont.Ui)
		{
			if (string.IsNullOrEmpty(text) || Measure(text, size, bold, font) <= width) return text;
			string key = text + "\u0001" + Mathf.FloorToInt(width) + "\u0001" + size + (bold ? "b" : "n") + (int)font;
			if (fitted.TryGetValue(key, out string cut)) return cut;
			int lo = 0, hi = text.Length;
			while (lo < hi)
			{
				int mid = (lo + hi + 1) / 2;
				if (Measure(text.Substring(0, mid) + "…", size, bold, font) <= width) lo = mid;
				else hi = mid - 1;
			}
			cut = lo > 0 ? text.Substring(0, lo).TrimEnd() + "…" : "…";
			if (fitted.Count > 600) fitted.Clear();
			fitted[key] = cut;
			return cut;
		}

		/// <summary>Wrapped text from the top left of the rectangle.</summary>
		public static void Paragraph(Rect r, string text, int size, Color color, bool bold = false, TextAnchor anchor = TextAnchor.UpperLeft)
		{
			if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(text)) return;
			GUIStyle style = TextStyle(size, bold, anchor, true, ReSekaiFont.Ui, true);
			style.normal.textColor = color;
			GUI.Label(r, Wrap(text, r.width, size, bold), style);
		}

		public static float ParagraphHeight(string text, int size, float width, bool bold = false)
		{
			if (string.IsNullOrEmpty(text)) return 0f;
			tempContent.text = Wrap(text, width, size, bold);
			return Mathf.Ceil(TextStyle(size, bold, TextAnchor.UpperLeft, true, ReSekaiFont.Ui, true).CalcHeight(tempContent, width));
		}

		/// <summary>How wide the widest line of that paragraph is.</summary>
		public static float ParagraphWidth(string text, int size, float width, bool bold = false)
		{
			if (string.IsNullOrEmpty(text)) return 0f;
			float widest = 0f;
			foreach (string line in Wrap(text, width, size, bold).Split('\n')) widest = Mathf.Max(widest, Measure(line, size, bold));
			return Mathf.Min(widest, width);
		}

		private const string NoLineStart = "，。、；：！？）」』】》…·,.;:!?)";
		private const string NoLineEnd = "（「『【《(";

		private static bool IsWide(char c) => c >= 0x2E80;

		/// <summary>Katakana, with its long-vowel mark: a run of it is one (loan) word.</summary>
		private static bool IsKatakana(char c) => c >= 0x30A1 && c <= 0x30FF && c != 0x30FB;

		/// <summary>
		/// The end of one piece that stays on a line: a CJK character, a katakana word (up to 12 characters), or a run of
		/// other characters; with the closing punctuation and spaces after it.
		/// </summary>
		private static int PieceEnd(string s, int i)
		{
			if (IsKatakana(s[i]))
			{
				int limit = Mathf.Min(s.Length, i + 12);
				while (i < limit && IsKatakana(s[i])) i++;
			}
			else if (IsWide(s[i])) i++;
			else while (i < s.Length && !IsWide(s[i]) && s[i] != ' ') i++;
			while (i < s.Length && (s[i] == ' ' || NoLineStart.IndexOf(s[i]) >= 0)) i++;
			return i;
		}

		/// <summary>The pieces of the paragraph being wrapped, and the first piece of each line after the first.</summary>
		private static readonly List<string> wrapPieces = new List<string>();
		private static readonly List<int> wrapBreaks = new List<int>();

		/// <summary>Letters, digits and CJK characters in the text: what is left without spaces and punctuation.</summary>
		private static int Visible(string s)
		{
			int n = 0;
			foreach (char c in s)
			{
				if (!char.IsWhiteSpace(c) && NoLineStart.IndexOf(c) < 0 && NoLineEnd.IndexOf(c) < 0) n++;
			}
			return n;
		}

		private static string JoinPieces(int from, int to)
		{
			if (to - from == 1) return wrapPieces[from];
			var b = new System.Text.StringBuilder();
			for (int i = from; i < to; i++) b.Append(wrapPieces[i]);
			return b.ToString();
		}

		/// <summary>
		/// Line breaks put in by hand. The GUI's own wrapping breaks at a space whenever what follows it does not fit,
		/// and Chinese has no spaces: a line with one Latin word in it ends early and ragged. Here a line may break
		/// after any CJK character and at spaces, never before closing punctuation or after an opening bracket, and a
		/// paragraph never ends in a line of one character (「关。」 alone): the line before gives it its last piece. The
		/// number of lines stays the same, so a height measured with ParagraphHeight still holds.
		/// </summary>
		private static string Wrap(string text, float width, int size, bool bold)
		{
			if (width < 40f || (text.IndexOf('\n') < 0 && Measure(text, size, bold) <= width)) return text;
			string key = text + "\u0001" + Mathf.FloorToInt(width) + "\u0001" + size + (bold ? "b" : "n");
			if (wrapped.TryGetValue(key, out string done)) return done;
			float limit = width - 2f;
			var result = new System.Text.StringBuilder(text.Length + 8);
			string[] paragraphs = text.Split('\n');
			for (int p = 0; p < paragraphs.Length; p++)
			{
				string s = paragraphs[p];
				if (p > 0) result.Append('\n');
				wrapPieces.Clear();
				wrapBreaks.Clear();
				string line = string.Empty;
				for (int i = 0; i < s.Length;)
				{
					int start = i;
					i = PieceEnd(s, i);
					while (i < s.Length && NoLineEnd.IndexOf(s[i - 1]) >= 0) i = PieceEnd(s, i);
					string piece = s.Substring(start, i - start);
					if (line.Length > 0 && Measure((line + piece).TrimEnd(), size, bold) > limit)
					{
						wrapBreaks.Add(wrapPieces.Count);
						line = piece;
					}
					else
					{
						line += piece;
					}
					wrapPieces.Add(piece);
				}
				if (wrapBreaks.Count > 0)
				{
					// The last line's one character takes company from the line before, as long as that keeps a piece and the two fit.
					int last = wrapBreaks[wrapBreaks.Count - 1];
					int lineBefore = wrapBreaks.Count > 1 ? wrapBreaks[wrapBreaks.Count - 2] : 0;
					string tail = JoinPieces(last, wrapPieces.Count);
					while (Visible(tail) < 2 && last - 1 > lineBefore)
					{
						string longer = wrapPieces[last - 1] + tail;
						if (Measure(longer.TrimEnd(), size, bold) > limit) break;
						last--;
						tail = longer;
					}
					wrapBreaks[wrapBreaks.Count - 1] = last;
				}
				int from = 0;
				for (int b = 0; b <= wrapBreaks.Count; b++)
				{
					int to = b < wrapBreaks.Count ? wrapBreaks[b] : wrapPieces.Count;
					if (b > 0) result.Append('\n');
					if (to > from) result.Append(JoinPieces(from, to).TrimEnd());
					from = to;
				}
			}
			done = result.ToString();
			if (wrapped.Count > 300) wrapped.Clear();
			wrapped[key] = done;
			return done;
		}

		/// <summary>Text over the stage picture, with a soft shadow so bright scenes do not swallow it.</summary>
		public static void ShadowText(Rect r, string text, int size, Color color, bool bold = false, TextAnchor anchor = TextAnchor.MiddleLeft, bool clip = false,
			ReSekaiFont font = ReSekaiFont.Ui)
		{
			// A dark halo and a drop shadow: this text sits on the picture, which may be a white spotlight.
			var halo = new Color(0f, 0f, 0f, 0.3f);
			for (int i = 0; i < 4; i++)
			{
				Text(new Rect(r.x + (i < 2 ? -1f : 1f), r.y + (i % 2 == 0 ? -1f : 1f), r.width, r.height), text, size, halo, bold, anchor, clip, font);
			}
			Text(new Rect(r.x, r.y + 1.5f, r.width, r.height), text, size, new Color(0f, 0f, 0f, 0.6f), bold, anchor, clip, font);
			Text(r, text, size, color, bold, anchor, clip, font);
		}

		public static float Measure(string text, int size, bool bold = false, ReSekaiFont font = ReSekaiFont.Ui)
		{
			if (string.IsNullOrEmpty(text)) return 0f;
			tempContent.text = text;
			return TextStyle(size, bold, TextAnchor.MiddleLeft, false, font).CalcSize(tempContent).x;
		}

		// ------------------------------------------------------------------ input

		private static int Hint(string text, int salt) => ((text != null ? text.GetHashCode() : 0) * 31) ^ salt;

		/// <summary>Inside a scroll view only what shows can be pointed at; rows scrolled out of sight must not catch a click meant for what lies below the view.</summary>
		private static bool Reachable(Vector2 mouse) => scrollDepth <= 0 || scrollVisible.Contains(mouse);

		/// <summary>A press that counts when released over the same rectangle, like GUI.Button; true on that release.</summary>
		private static bool Press(int id, Rect r, int hint)
		{
			if (NavControl(hint, r)) return true;   // a gamepad's confirm on the focused control (ReSekaiGuiNav)
			Event e = Event.current;
			switch (e.GetTypeForControl(id))
			{
				case EventType.MouseDown:
					if (GUI.enabled && e.button == 0 && r.Contains(e.mousePosition) && Reachable(e.mousePosition))
					{
						GUIUtility.hotControl = id;
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == id) e.Use();
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == id)
					{
						GUIUtility.hotControl = 0;
						e.Use();
						return r.Contains(e.mousePosition);
					}
					break;
			}
			return false;
		}

		/// <summary>Hover only exists for a mouse.</summary>
		public static bool Hover(Rect r)
		{
			Vector2 mouse = Event.current.mousePosition;
			return !Application.isMobilePlatform && GUI.enabled && GUIUtility.hotControl == 0 && r.Contains(mouse) && Reachable(mouse);
		}

		/// <summary>
		/// A clickable area the caller draws itself (a row, a card): true when clicked. <paramref name="hover"/> and
		/// <paramref name="down"/> are for the drawing.
		/// </summary>
		public static bool Click(Rect r, int hint, out bool hover, out bool down)
		{
			int id = GUIUtility.GetControlID(hint, FocusType.Passive);
			bool clicked = Press(id, r, hint);
			down = GUIUtility.hotControl == id;
			hover = down || Hover(r);
			return clicked;
		}

		// ------------------------------------------------------------------ buttons

		private static float IconSizeFor(int fontSize) => fontSize >= 14 ? 18f : 17f;

		public static float ButtonWidth(string text, ReSekaiIcon icon = ReSekaiIcon.None, int fontSize = 14, float height = ControlHeight, string badge = null, ReSekaiIcon trail = ReSekaiIcon.None, string hint = null,
			bool bold = false, float pad = 12f)
		{
			bool hasText = !string.IsNullOrEmpty(text);
			if (!hasText && badge == null && trail == ReSekaiIcon.None) return height;
			float w = 0f;
			if (icon != ReSekaiIcon.None) w += IconSizeFor(fontSize) + (hasText ? 6f : 0f);
			if (hasText) w += Measure(text, fontSize, bold);
			if (hint != null) w += 5f + Measure(hint, 11);
			if (badge != null) w += 6f + BadgeWidth(badge);
			if (trail != ReSekaiIcon.None) w += 3f + 15f;
			return Mathf.Ceil(w + (icon != ReSekaiIcon.None ? pad - 3f : pad) + (trail != ReSekaiIcon.None ? pad - 4f : pad));
		}

		private static float BadgeWidth(string badge) => Mathf.Max(18f, Measure(badge, 12) + 12f);

		private static float RadiusFor(Rect r) => Mathf.Min(12f, r.height * 0.29f);

		private static Color FaceColor(Look look, bool on, bool hover, bool down)
		{
			if (on || look == Look.Accent) return down ? AccentPressed : hover ? AccentHover : AccentColor;
			switch (look)
			{
				case Look.Overlay:
				case Look.Outline:
					return down ? new Color(0.03f, 0.035f, 0.05f, 0.8f) : hover ? new Color(0.14f, 0.16f, 0.2f, 0.8f) : OverlayFill;
				case Look.Ghost:
					return down ? new Color(1f, 1f, 1f, 0.05f) : hover ? new Color(1f, 1f, 1f, 0.09f) : Color.clear;
				case Look.Line:
					return down ? new Color(1f, 1f, 1f, 0.03f) : hover ? new Color(1f, 1f, 1f, 0.06f) : Color.clear;
				case Look.Danger:
					return Alpha(CutColor, down ? 0.1f : hover ? 0.22f : 0.15f);
				case Look.Destructive:
					return down ? Hex(0xE04F5C) : hover ? Hex(0xFF7480) : CutColor;
				case Look.Soft:
					return new Color(1f, 1f, 1f, down ? 0.05f : hover ? 0.14f : 0.08f);
				case Look.Tinted:
					return Accent(down ? 0.13f : hover ? 0.26f : 0.18f);
				default:
					return down ? Hex(0x1B202B) : hover ? Hex(0x2A3040) : ButtonColor;
			}
		}

		private static Color InkColor(Look look, bool on)
		{
			if (on || look == Look.Accent) return OnAccent;
			if (look == Look.Danger) return DangerText;
			if (look == Look.Destructive) return Hex(0x2A0A0E);
			if (look == Look.Outline) return OutlineText;
			if (look == Look.Tinted) return AccentColor;
			if (look == Look.Line) return TextDim;
			return TextColor;
		}

		/// <summary>
		/// Icon and/or text on a rounded surface. <paramref name="fontSize"/> 0 means 14 on the stage, 13 in panels.
		/// <paramref name="hint"/> is a small dim note after the text (a shortcut key); <paramref name="badge"/> a count pill.
		/// The main action and anything switched on are bold; <paramref name="bold"/> overrides that.
		/// </summary>
		public static bool Button(Rect r, string text, ReSekaiIcon icon = ReSekaiIcon.None, Look look = Look.Panel, bool on = false, string tip = null,
			string badge = null, int fontSize = 0, ReSekaiIcon trail = ReSekaiIcon.None, string hint = null, bool? bold = null, float radius = -1f)
		{
			int key = Hint(text, (int)icon * 7919 + 0x5A17);
			int id = GUIUtility.GetControlID(key, FocusType.Passive);
			bool clicked = Press(id, r, key);
			if (Event.current.type != EventType.Repaint) return clicked;
			bool focused = LastControlFocused;

			if (fontSize <= 0) fontSize = look == Look.Overlay || look == Look.Outline ? 14 : 13;
			bool down = GUIUtility.hotControl == id;
			bool hover = down || Hover(r);
			if (radius < 0f) radius = RadiusFor(r);
			Round(r, radius, FaceColor(look, on, hover, down));
			if (!on)
			{
				if (look == Look.Outline) RoundOutline(r, radius, 1.5f, AccentColor);
				else if (look == Look.Panel || look == Look.Overlay) RoundOutline(r, radius, 1f, Hairline);
				else if (look == Look.Line) RoundOutline(r, radius, 1f, HairlineStrong);
			}
			bool solid = on || look == Look.Accent || look == Look.Destructive;
			bool cut = DrawContent(r, text, icon, InkColor(look, on), bold ?? solid, fontSize, badge, trail, hint, solid);
			// A label cut short shows in full as the tip (after the button's own tip, if it has one).
			Tip(cut ? (tip != null ? text + "\n" + tip : text) : tip, hover, focused);
			return clicked;
		}

		/// <summary>Draws a button's content; true when its text did not fit and ends in an ellipsis.</summary>
		private static bool DrawContent(Rect r, string text, ReSekaiIcon icon, Color ink, bool bold, int fontSize, string badge, ReSekaiIcon trail, string hint, bool onAccent)
		{
			bool hasText = !string.IsNullOrEmpty(text);
			float iconSize = IconSizeFor(fontSize);
			float textW = hasText ? Measure(text, fontSize, bold) : 0f;
			float rest = icon != ReSekaiIcon.None ? iconSize + (hasText ? 6f : 0f) : 0f;
			float hintW = hint != null ? Measure(hint, 11) : 0f;
			if (hint != null) rest += 5f + hintW;
			if (badge != null) rest += 6f + BadgeWidth(badge);
			if (trail != ReSekaiIcon.None) rest += 3f + 15f;
			bool cut = false;
			if (hasText)
			{
				float room = r.width - 12f - rest;
				if (textW > room + 0.5f)
				{
					text = Fit(text, Mathf.Max(0f, room), fontSize, bold);
					textW = Measure(text, fontSize, bold);
					cut = true;
				}
			}
			float w = rest + textW;
			float x = Mathf.Max(r.x + 6f, r.center.x - w / 2f);
			if (icon != ReSekaiIcon.None)
			{
				ReSekaiIcons.Draw(new Rect(x, r.y, iconSize, r.height), icon, ink, iconSize);
				x += iconSize + (hasText ? 6f : 0f);
			}
			if (hasText)
			{
				Text(new Rect(x, r.y, Mathf.Min(textW + 4f, r.xMax - x), r.height), text, fontSize, ink, bold, TextAnchor.MiddleLeft, true);
				x += textW;
			}
			if (hint != null)
			{
				Text(new Rect(x + 5f, r.y, hintW + 2f, r.height), hint, 11, onAccent ? ink : new Color(ink.r, ink.g, ink.b, 0.55f));
				x += 5f + hintW;
			}
			if (badge != null)
			{
				float bw = BadgeWidth(badge);
				Rect b = new Rect(x + 6f, r.center.y - 9f, bw, 18f);
				Round(b, 9f, onAccent ? new Color(0f, 0f, 0f, 0.15f) : new Color(1f, 1f, 1f, 0.14f));
				Text(b, badge, 12, ink, false, TextAnchor.MiddleCenter);
				x += 6f + bw;
			}
			if (trail != ReSekaiIcon.None) ReSekaiIcons.Draw(new Rect(x + 3f, r.y, 15f, r.height), trail, ink, 15f);
			return cut;
		}

		public static void DrawSwitch(Rect s, bool on)
		{
			Round(s, s.height / 2f, on ? AccentColor : SwitchOff);
			float knob = s.height - 6f;
			Round(new Rect(on ? s.xMax - 3f - knob : s.x + 3f, s.y + 3f, knob, knob), knob / 2f, on ? OnAccent : TextDim);
		}

		/// <summary>A bare switch; returns the new state. Its label is the caller's.</summary>
		public static bool Switch(Rect s, bool on, int hint, string tip = null)
		{
			// A little more to hit than what shows.
			Rect hit = new Rect(s.x - 6f, s.y - 8f, s.width + 12f, s.height + 16f);
			if (Click(hit, hint ^ 0x51D3, out bool hover, out _)) on = !on;
			Tip(tip, hover, LastControlFocused);
			if (Event.current.type == EventType.Repaint) DrawSwitch(s, on);
			return on;
		}

		public static float SwitchButtonWidth(string text, int fontSize = 14) => Mathf.Ceil(14f + Measure(text, fontSize) + 10f + 38f + 10f);

		/// <summary>A label with a switch at its right end; the whole surface toggles it.</summary>
		public static bool SwitchButton(Rect r, string text, bool on, Look look = Look.Overlay, int fontSize = 14, string tip = null, float radius = -1f)
		{
			int hint = Hint(text, 0x2B1D);
			int id = GUIUtility.GetControlID(hint, FocusType.Passive);
			bool clicked = Press(id, r, hint);
			if (Event.current.type != EventType.Repaint) return clicked;
			bool focused = LastControlFocused;
			bool down = GUIUtility.hotControl == id;
			bool hover = down || Hover(r);
			Round(r, radius >= 0f ? radius : RadiusFor(r), FaceColor(look, false, hover, down));
			float room = r.width - 66f;
			string shown = Fit(text, room, fontSize);
			Tip(shown != text ? (tip != null ? text + "\n" + tip : text) : tip, hover, focused);
			Text(new Rect(r.x + 14f, r.y, room + 2f, r.height), shown, fontSize, TextColor, false, TextAnchor.MiddleLeft, true);
			DrawSwitch(new Rect(r.xMax - 10f - 38f, r.center.y - 11f, 38f, 22f), on);
			return clicked;
		}

		// ------------------------------------------------------------------ segmented choice, chips, tags

		public static float SegmentedWidth(string[] labels, int fontSize = 13)
		{
			float w = 8f;
			for (int i = 0; i < labels.Length; i++) w += Mathf.Ceil(Measure(labels[i], fontSize, true)) + 22f;
			return w;
		}

		/// <summary>
		/// One of several, side by side. Returns the index clicked this event, or -1. The choice has one look everywhere:
		/// filled with the accent, its label in <see cref="OnAccent"/>; <paramref name="dangerIndex"/> is shown in red (a
		/// cut), filled red with the same dark label when chosen. <paramref name="neutral"/> is kept for the callers and no
		/// longer changes the look (it was a grey fill with accent text, a second "selected" that read as low contrast).
		/// </summary>
		public static int Segmented(Rect r, string[] labels, int selected, int fontSize = 13, int dangerIndex = -1, string[] tips = null, bool neutral = false)
		{
			int n = Mathf.Min(labels.Length, segmentWidths.Length);
			if (n == 0) return -1;
			bool repaint = Event.current.type == EventType.Repaint;
			float radius = RadiusFor(r);
			if (repaint)
			{
				Round(r, radius, new Color(0.035f, 0.04f, 0.055f, 0.72f));
				RoundOutline(r, radius, 1f, Hairline);
			}
			float total = 0f;
			for (int i = 0; i < n; i++)
			{
				segmentWidths[i] = Mathf.Ceil(Measure(labels[i], fontSize, true)) + 22f;
				total += segmentWidths[i];
			}
			const float pad = 4f;
			float spare = r.width - pad * 2f - total;
			int result = -1;
			float x = r.x + pad;
			for (int i = 0; i < n; i++)
			{
				float w = spare >= 0f ? segmentWidths[i] + spare / n : segmentWidths[i] * (r.width - pad * 2f) / total;
				Rect s = new Rect(x, r.y + pad, w, r.height - pad * 2f);
				x += w;
				int hint = Hint(labels[i], 0x3C9 + i);
				int id = GUIUtility.GetControlID(hint, FocusType.Passive);
				if (Press(id, s, hint)) result = i;
				if (!repaint) continue;
				bool focused = LastControlFocused;
				bool on = i == selected;
				bool down = GUIUtility.hotControl == id;
				bool hover = down || Hover(s);
				bool danger = i == dangerIndex;
				if (on) Round(s, radius - 3f, danger ? CutColor : AccentColor);
				else if (hover) Round(s, radius - 3f, new Color(1f, 1f, 1f, down ? 0.03f : 0.07f));
				string label = Fit(labels[i], s.width - 8f, fontSize, on);
				string segmentTip = tips != null && i < tips.Length ? tips[i] : null;
				if (label != labels[i]) segmentTip = segmentTip != null ? labels[i] + "\n" + segmentTip : labels[i];
				Tip(segmentTip, hover, focused);
				Color ink = on ? OnAccent : danger ? DangerText : TextDim;
				Text(s, label, fontSize, ink, on, TextAnchor.MiddleCenter, true);
			}
			return result;
		}

		public static float ChipWidth(string text, string count, int fontSize = 13)
		{
			return Mathf.Ceil(14f + Measure(text, fontSize, true) + (string.IsNullOrEmpty(count) ? 0f : 5f + Measure(count, 12, false, ReSekaiFont.Mono)) + 14f);
		}

		/// <summary>A filter pill with an optional count: lit when it is the one applied.</summary>
		public static bool Chip(Rect r, string text, string count, bool on, int fontSize = 13)
		{
			bool clicked = Click(r, Hint(text, 0x7C11), out bool hover, out bool down);
			if (Event.current.type != EventType.Repaint) return clicked;
			float radius = r.height / 2f;
			if (on)
			{
				Round(r, radius, Accent(down ? 0.1f : 0.15f));
				RoundOutline(r, radius, 1f, Accent(0.55f));
			}
			else
			{
				if (hover) Round(r, radius, new Color(1f, 1f, 1f, down ? 0.03f : 0.06f));
				RoundOutline(r, radius, 1f, HairlineStrong);
			}
			float textW = Measure(text, fontSize, on);
			float countW = string.IsNullOrEmpty(count) ? 0f : 5f + Measure(count, 12, false, ReSekaiFont.Mono);
			float x = r.center.x - (textW + countW) / 2f;
			Text(new Rect(x, r.y, textW + 2f, r.height), text, fontSize, on ? TextColor : TextDim, on);
			if (countW > 0f) Text(new Rect(x + textW + 5f, r.y, countW, r.height), count, 12, on ? AccentColor : TextFaint, false, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
			return clicked;
		}

		public static float TagWidth(string text, int fontSize = 12, ReSekaiFont font = ReSekaiFont.Ui, bool bold = false, ReSekaiIcon icon = ReSekaiIcon.None)
		{
			return Mathf.Ceil(Measure(text, fontSize, bold, font) + 18f + (icon != ReSekaiIcon.None ? 18f : 0f));
		}

		/// <summary>A small label on a tinted surface: a number, a source, a state. Not clickable.</summary>
		public static void Tag(Rect r, string text, Color ink, Color fill, int fontSize = 12, ReSekaiFont font = ReSekaiFont.Ui, bool bold = false, ReSekaiIcon icon = ReSekaiIcon.None)
		{
			if (Event.current.type != EventType.Repaint) return;
			Round(r, Mathf.Min(7f, r.height / 2f), fill);
			float x = r.x + 9f;
			if (icon != ReSekaiIcon.None)
			{
				ReSekaiIcons.Draw(new Rect(x - 2f, r.y, 16f, r.height), icon, ink, 14f);
				x += 18f;
			}
			Text(new Rect(x, r.y, r.xMax - x, r.height), text, fontSize, ink, bold, TextAnchor.MiddleLeft, false, font);
		}

		// ------------------------------------------------------------------ slider, field, rows

		/// <summary>GUI's own slider for the dragging, drawn as a thin track with a round knob.</summary>
		public static float Slider(Rect r, float value, float min, float max)
		{
			// Focused by a gamepad, left and right move it by a twentieth of its range.
			NavControl(0x51D3, r, true, out int navKey);
			value = NavSlider(navKey, value, min, max);
			value = GUI.HorizontalSlider(r, value, min, max, sliderNone, thumbNone);
			if (Event.current.type == EventType.Repaint)
			{
				float t = Mathf.InverseLerp(min, max, value);
				float cx = r.x + 9f + t * (r.width - 18f);
				Rect track = new Rect(r.x, r.center.y - 3f, r.width, 6f);
				Round(track, 3f, SwitchOff);
				if (cx - track.x > 3f) Round(new Rect(track.x, track.y, cx - track.x, 6f), 3f, AccentColor);
				Round(new Rect(cx - 9f, r.center.y - 9f, 18f, 18f), 9f, TextColor);
			}
			return value;
		}

		private static GUIStyle FieldStyle(int size, ReSekaiFont font, TextAnchor anchor, int left)
		{
			int key = (size << 16) | ((int)font << 12) | ((int)anchor << 8) | left;
			if (fieldStyles.TryGetValue(key, out GUIStyle style)) return style;
			style = new GUIStyle(skin.textField)
			{
				font = fonts[(int)font], fontSize = font == ReSekaiFont.Mono ? size : TypeSize(size), alignment = anchor, wordWrap = false, richText = false, clipping = TextClipping.Clip,
				padding = new RectOffset(left, 12, 0, font == ReSekaiFont.Ui ? 2 : 0), margin = new RectOffset(0, 0, 0, 0), border = new RectOffset(0, 0, 0, 0)
			};
			foreach (GUIStyleState state in new[] { style.normal, style.hover, style.focused, style.active, style.onNormal, style.onHover, style.onFocused, style.onActive })
			{
				state.background = null;
				state.textColor = TextColor;
			}
			fieldStyles[key] = style;
			return style;
		}

		/// <summary>
		/// One line of editable text. <paramref name="inset"/> is for a field that sits on a raised card (darker than its
		/// surroundings instead of lighter).
		/// </summary>
		public static string TextField(Rect r, string controlName, string value, int maxLength, string placeholder = null, ReSekaiIcon icon = ReSekaiIcon.None,
			ReSekaiFont font = ReSekaiFont.Ui, bool inset = false, TextAnchor anchor = TextAnchor.MiddleLeft, int fontSize = 14)
		{
			float radius = Mathf.Min(12f, r.height * 0.28f);
			int left = icon != ReSekaiIcon.None ? 42 : 13;
			bool focused = GUI.GetNameOfFocusedControl() == controlName;
			// Esc and Return go to the field while it has the keyboard (ReSekaiInput.Typing); a path or an address (the
			// monospaced fields) is typed without an input method, which in Chinese mode turns "/" and "\" into other marks.
			if (focused) ReSekaiInput.NoteTyping();
			AsciiInput(controlName, focused && font == ReSekaiFont.Mono);
			if (Event.current.type == EventType.Repaint)
			{
				if (focused) Round(new Rect(r.x - 3f, r.y - 3f, r.width + 6f, r.height + 6f), radius + 3f, Accent(0.16f));
				Round(r, radius, inset ? Ground : Raised);
				RoundOutline(r, radius, focused ? 1.5f : 1f, focused ? AccentColor : Hairline);
				if (icon != ReSekaiIcon.None) ReSekaiIcons.Draw(new Rect(r.x + 12f, r.y, 20f, r.height), icon, TextFaint, 18f);
				if (string.IsNullOrEmpty(value) && placeholder != null)
				{
					float room = r.width - left - 13f;
					string shown = Fit(placeholder, room, fontSize, false, font);
					if (shown != placeholder && Hover(r)) SetTip(placeholder);
					Text(new Rect(r.x + left + 1f, r.y, room, r.height), shown, fontSize, TextFaint, false, anchor, true, font);
				}
			}
			GUI.SetNextControlName(controlName);
			return GUI.TextField(r, value ?? string.Empty, maxLength, FieldStyle(fontSize, font, anchor, left));
		}

		private static string imeOffField;
		private static int imeOffFrame;

		/// <summary>The input method off while the named field has the keyboard, back to automatic once it has not.</summary>
		private static void AsciiInput(string field, bool off)
		{
			if (off)
			{
				if (Input.imeCompositionMode != IMECompositionMode.Off) Input.imeCompositionMode = IMECompositionMode.Off;
				imeOffField = field;
				imeOffFrame = Time.frameCount;
			}
			else if (imeOffField == field)
			{
				RestoreIme();
			}
		}

		/// <summary>From Begin: a field that turned the input method off and is no longer drawn with the keyboard gives it back.</summary>
		private static void CheckIme()
		{
			if (imeOffField != null && Time.frameCount - imeOffFrame > 2) RestoreIme();
		}

		private static void RestoreIme()
		{
			imeOffField = null;
			Input.imeCompositionMode = IMECompositionMode.Auto;
		}

		/// <summary>A selectable row; draw its content after. Only the left <paramref name="hitWidth"/> reacts, so a button at the right end stays reachable.</summary>
		public static bool ListRow(Rect r, bool selected, int hint, float hitWidth = -1f, float radius = 12f)
		{
			return ListRow(r, selected, hint, out _, hitWidth, radius);
		}

		private static int doubleClickId;

		/// <summary>
		/// A selectable row that can also be started from: <paramref name="activate"/> is true for a double click, and for
		/// the focus ring's confirm (Return, a pad's A) on a row that is already <paramref name="selected"/> (so the first
		/// Return selects, the second starts). The returned click is true in both cases too. Rows should be at least
		/// <see cref="ListRowMinHeight"/> tall.
		/// </summary>
		public static bool ListRow(Rect r, bool selected, int hint, out bool activate, float hitWidth = -1f, float radius = 12f)
		{
			activate = false;
			Rect hit = hitWidth > 0f ? new Rect(r.x, r.y, Mathf.Min(hitWidth, r.width), r.height) : r;
			int id = GUIUtility.GetControlID(hint, FocusType.Passive);
			Event e = Event.current;
			if (e.GetTypeForControl(id) == EventType.MouseDown && e.button == 0 && e.clickCount >= 2 && GUI.enabled && hit.Contains(e.mousePosition) && Reachable(e.mousePosition))
			{
				doubleClickId = id;
			}
			bool clicked = Press(id, hit, hint);
			if (clicked)
			{
				activate = (LastControlConfirmed && selected) || doubleClickId == id;
				if (doubleClickId == id) doubleClickId = 0;
			}
			if (Event.current.type == EventType.Repaint)
			{
				bool down = GUIUtility.hotControl == id;
				if (selected) Round(r, radius, Accent(0.15f));
				else if (down || Hover(hit)) Round(r, radius, new Color(1f, 1f, 1f, down ? 0.03f : 0.05f));
			}
			return clicked;
		}

		// ------------------------------------------------------------------ GUILayout wrappers (scrolling drawers)

		/// <summary>A full-width layout slot with 3 units above and below.</summary>
		public static Rect LRect(float height)
		{
			return GUILayoutUtility.GetRect(10f, height, cell, GUILayout.ExpandWidth(true), GUILayout.Height(height));
		}

		public static void LHeading(string text, string note = null)
		{
			Rect r = LRect(24f);
			float w = Measure(text, 14, true);
			Text(r, text, 14, TextColor, true);
			if (note != null) Line(new Rect(r.x + w + 10f, r.y + 1f, r.width - w - 10f, r.height), note, 12, TextFaint, false, TextAnchor.MiddleRight);
		}

		/// <summary>A small dim label over a control, with an optional value at the right end.</summary>
		public static void LLabel(string text, string value = null, ReSekaiFont valueFont = ReSekaiFont.Mono)
		{
			Rect r = GUILayoutUtility.GetRect(10f, 20f, joinedCells[2], GUILayout.ExpandWidth(true), GUILayout.Height(20f));
			float valueWidth = value != null ? Measure(value, 12, false, valueFont) + 4f : 0f;
			Line(new Rect(r.x, r.y, r.width - valueWidth - (value != null ? 8f : 0f), r.height), text, 12, TextDim);
			if (value != null) Text(new Rect(r.xMax - valueWidth, r.y, valueWidth, r.height), value, 12, TextColor, false, TextAnchor.MiddleRight, false, valueFont);
		}

		public static void LCaption(string text, Color? color = null)
		{
			caption.normal.textColor = color ?? TextFaint;
			GUILayout.Label(text, caption);
		}

		public static void LSeparator()
		{
			Rect r = LRect(13f);
			if (Event.current.type == EventType.Repaint) GUI.DrawTexture(new Rect(r.x, r.center.y, r.width, 1f), White, ScaleMode.StretchToFill, true, 0f, Tint(Hairline), 0f, 0f);
		}

		public static bool LButton(string text, ReSekaiIcon icon = ReSekaiIcon.None, Look look = Look.Panel, bool on = false, float height = LargeControlHeight, string tip = null)
		{
			return Button(LRect(height), text, icon, look, on, tip);
		}

		/// <summary>Buttons sharing one row equally.</summary>
		public static int LButtonRow(string[] labels, ReSekaiIcon[] icons = null, float height = LargeControlHeight, bool[] enabled = null, Look look = Look.Panel)
		{
			return ButtonRow(LRect(height), labels, icons, enabled, look);
		}

		/// <summary>Buttons sharing a rectangle equally; returns the one clicked or -1.</summary>
		public static int ButtonRow(Rect row, string[] labels, ReSekaiIcon[] icons = null, bool[] enabled = null, Look look = Look.Panel, int fontSize = 13)
		{
			int n = labels.Length;
			float w = (row.width - 6f * (n - 1)) / n;
			int clicked = -1;
			bool was = GUI.enabled;
			for (int i = 0; i < n; i++)
			{
				GUI.enabled = was && (enabled == null || enabled[i]);
				if (Button(new Rect(row.x + i * (w + 6f), row.y, w, row.height), labels[i], icons != null ? icons[i] : ReSekaiIcon.None, look, false, null, null, fontSize)) clicked = i;
			}
			GUI.enabled = was;
			return clicked;
		}

		/// <summary>
		/// A choice of a drawer (GUILayout), in the one selected look of <see cref="Segmented"/>; <paramref name="accent"/> is
		/// kept for the callers and no longer changes the look.
		/// </summary>
		public static int LSegmented(string[] labels, int selected, float height = 44f, int dangerIndex = -1, bool accent = false)
		{
			return Segmented(LRect(height), labels, selected, labels.Length > 4 ? 12 : 13, dangerIndex, null, !accent);
		}

		public static float LSlider(string label, string valueText, float value, float min, float max)
		{
			LLabel(label, valueText);
			return Slider(LRect(24f), value, min, max);
		}

		/// <summary>
		/// Label, slider and value on one line. With <paramref name="resetTip"/> the value is a button that puts the
		/// slider back to <paramref name="resetTo"/>.
		/// </summary>
		public static float LSliderRow(string label, string valueText, float value, float min, float max, string resetTip = null, float resetTo = 0f)
		{
			const float labelWidth = 64f, valueWidth = 50f;
			Rect r = LRect(SliderRowHeight);
			string shown = Fit(label, labelWidth, 12);
			if (shown != label && Event.current.type == EventType.Repaint && Hover(new Rect(r.x, r.y, labelWidth, r.height))) SetTip(label);
			Text(new Rect(r.x, r.y, labelWidth + 2f, r.height), shown, 12, TextDim);
			Rect v = new Rect(r.xMax - valueWidth, r.y, valueWidth, r.height);
			bool reset = resetTip != null && Button(v, valueText, ReSekaiIcon.None, Look.Ghost, false, resetTip, null, 13);
			if (resetTip == null) Text(v, valueText, 13, TextColor, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
			value = Slider(new Rect(r.x + labelWidth + 8f, r.center.y - 14f, r.width - labelWidth - valueWidth - 18f, 28f), value, min, max);
			return reset ? resetTo : value;
		}

		/// <summary>
		/// A switch with its label on a raised card. Rows that follow each other with <paramref name="joinAbove"/> /
		/// <paramref name="joinBelow"/> share one card, split by hairlines.
		/// </summary>
		public static bool LSwitchRow(string label, bool on, string note = null, bool joinAbove = false, bool joinBelow = false)
		{
			const float h = SwitchRowHeight;
			Rect r = GUILayoutUtility.GetRect(10f, h, joinedCells[(joinAbove ? 1 : 0) | (joinBelow ? 2 : 0)], GUILayout.ExpandWidth(true), GUILayout.Height(h));
			int hint = Hint(label, 0x51);
			int id = GUIUtility.GetControlID(hint, FocusType.Passive);
			if (Press(id, r, hint)) on = !on;
			if (Event.current.type == EventType.Repaint)
			{
				bool focused = LastControlFocused;
				bool down = GUIUtility.hotControl == id;
				bool hover = Hover(r);
				float room = r.width - 14f - 68f;
				bool cut = Measure(label, 14) > room || (note != null && Measure(note, 12) > room);
				if (cut) Tip(note != null ? label + "\n" + note : label, hover, focused);
				Color face = down ? Hex(0x151922) : hover ? Hex(0x1D222D) : Raised;
				Round(r, 14f, face);
				if (joinAbove) Fill(new Rect(r.x, r.y, r.width, 14f), face);
				if (joinBelow)
				{
					Fill(new Rect(r.x, r.yMax - 14f, r.width, 14f), face);
					Fill(new Rect(r.x, r.yMax - 1f, r.width, 1f), Hairline);
				}
				float textW = r.width - 14f - 68f;
				if (note == null)
				{
					Line(new Rect(r.x + 14f, r.y, textW, r.height), label, 14, TextColor);
				}
				else
				{
					Line(new Rect(r.x + 14f, r.y + 6f, textW, 24f), label, 14, TextColor);
					Line(new Rect(r.x + 14f, r.y + 30f, textW, 20f), note, 12, TextFaint);
				}
				DrawSwitch(new Rect(r.xMax - 12f - 44f, r.center.y - 13f, 44f, 26f), on);
			}
			return on;
		}

		public static string LTextField(string controlName, string value, int maxLength = 260)
		{
			return TextField(LRect(40f), controlName, value, maxLength, null, ReSekaiIcon.None, ReSekaiFont.Ui, true);
		}

		// ------------------------------------------------------------------ tooltip

		/// <summary>The tip of the control under the pointer, for controls drawn by hand; shown by <see cref="DrawTooltip"/>.</summary>
		public static void SetTip(string tip)
		{
			if (!Application.isMobilePlatform)
			{
				frameTip = tip;
				frameTipFocus = false;
			}
		}

		/// <summary>
		/// The tip of the control that holds the focus ring, shown under it: a keyboard or a pad has no pointer to hover
		/// with (on phones too). Kit controls do this themselves; for controls drawn by hand, call it in the repaint pass
		/// when <see cref="LastControlFocused"/>.
		/// </summary>
		public static void SetFocusTip(string tip)
		{
			frameTip = tip;
			frameTipFocus = true;
		}

		/// <summary>The tip of a control: under the pointer while hovered, under the control while it holds the ring.</summary>
		private static void Tip(string tip, bool hover, bool focused)
		{
			if (tip == null) return;
			if (hover) SetTip(tip);
			else if (focused) SetFocusTip(tip);
		}

		private static bool frameTipFocus, shownTipFocus;

		/// <summary>
		/// Call last in OnGUI: the hovered control's tip, after a short rest, next to the pointer (or the focused control's,
		/// under it). Long tips wrap.
		/// </summary>
		public static void DrawTooltip()
		{
			if (Event.current.type != EventType.Repaint) return;
			DrawNavRing();
			if (frameTip != shownTip || frameTipFocus != shownTipFocus)
			{
				shownTip = frameTip;
				shownTipFocus = frameTipFocus;
				tipSince = Time.unscaledTime;
			}
			frameTip = null;
			if (shownTip == null || Time.unscaledTime - tipSince < 0.45f) return;
			float maxText = Mathf.Min(420f, Full.width - 48f);
			float single = Measure(shownTip, 12);
			bool oneLine = single <= maxText && shownTip.IndexOf('\n') < 0;
			float textW = Mathf.Min(single, maxText);
			float h = oneLine ? 30f : ParagraphHeight(shownTip, 12, textW) + 12f;
			float w = textW + 22f;
			Rect r;
			if (shownTipFocus && navHasFocus)
			{
				Vector2 a = GUIUtility.ScreenToGUIPoint(navFocusRect.min), b = GUIUtility.ScreenToGUIPoint(navFocusRect.max);
				r = new Rect((a.x + b.x) / 2f - w / 2f, b.y + 12f, w, h);
				if (r.yMax > Full.yMax - 4f) r.y = a.y - h - 12f;
			}
			else
			{
				Vector2 m = ScreenToGui(Input.mousePosition);
				r = new Rect(m.x + 12f, m.y + 22f, w, h);
				if (r.yMax > Full.yMax - 4f) r.y = m.y - h - 8f;
			}
			r.x = Mathf.Clamp(r.x, Full.x + 4f, Full.xMax - w - 4f);
			Round(r, 8f, Hex(0x05060A));
			RoundOutline(r, 8f, 1f, HairlineStrong);
			if (oneLine) Text(r, shownTip, 12, TextColor, false, TextAnchor.MiddleCenter);
			else Paragraph(new Rect(r.x + 11f, r.y + 6f, textW, h - 12f), shownTip, 12, TextColor);
		}

		// ------------------------------------------------------------------ row layout

		/// <summary>Lays a toolbar out by hand: items taken from the left or the right end of one line.</summary>
		public struct Row
		{
			public float X;
			public float Right;
			public readonly float Y;
			public readonly float H;
			public readonly float Gap;

			public Row(float x, float right, float y, float h, float gap)
			{
				X = x;
				Right = right;
				Y = y;
				H = h;
				Gap = gap;
			}

			public Row(Rect r, float gap) : this(r.x, r.xMax, r.y, r.height, gap)
			{
			}

			public float Free => Right - X;

			public Rect Left(float width, float height = -1f)
			{
				float h = height > 0f ? height : H;
				Rect r = new Rect(X, Y + (H - h) / 2f, width, h);
				X += width + Gap;
				return r;
			}

			public Rect FromRight(float width, float height = -1f)
			{
				float h = height > 0f ? height : H;
				Right -= width;
				Rect r = new Rect(Right, Y + (H - h) / 2f, width, h);
				Right -= Gap;
				return r;
			}

			/// <summary>What is left between the two ends.</summary>
			public Rect Rest(float height = -1f)
			{
				float h = height > 0f ? height : H;
				return new Rect(X, Y + (H - h) / 2f, Mathf.Max(0f, Right - X), h);
			}

			public void Space(float width) => X += width;

			public void Separator()
			{
				Fill(new Rect(X + 2f, Y + H * 0.22f, 1f, H * 0.56f), new Color(1f, 1f, 1f, 0.1f));
				X += 5f + Gap;
			}

			public void SeparatorFromRight()
			{
				Right -= 5f;
				Fill(new Rect(Right + 2f, Y + H * 0.22f, 1f, H * 0.56f), new Color(1f, 1f, 1f, 0.1f));
				Right -= Gap;
			}
		}

		/// <summary>Lays content out by hand from the top down: each item takes a full-width strip.</summary>
		public struct Column
		{
			public readonly float X;
			public readonly float W;
			public float Y;

			public Column(float x, float y, float w)
			{
				X = x;
				Y = y;
				W = w;
			}

			public Column(Rect r) : this(r.x, r.y, r.width)
			{
			}

			public Rect Take(float height, float gapAfter = 0f)
			{
				Rect r = new Rect(X, Y, W, height);
				Y += height + gapAfter;
				return r;
			}

			public void Space(float height) => Y += height;
		}
	}
}
