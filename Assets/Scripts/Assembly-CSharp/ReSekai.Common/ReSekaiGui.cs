using System.Collections.Generic;
using UnityEngine;

namespace ReSekai
{
	/// <summary>Which typeface a text uses.</summary>
	public enum ReSekaiFont
	{
		/// <summary>The system's CJK font: all running text.</summary>
		Ui,
		/// <summary>Space Grotesk Bold: the wordmark and big numbers.</summary>
		Display,
		/// <summary>JetBrains Mono: numbers that line up, time codes, paths.</summary>
		Mono
	}

	/// <summary>
	/// Shared IMGUI look: physical-size scaling, safe area, fonts, colours, touch-drag scrolling. The drawn controls are
	/// in ReSekaiGuiKit.cs, the start screen the apps share in ReSekaiLauncher.cs.
	/// </summary>
	public static partial class ReSekaiGui
	{
		/// <summary>The interface is drawn on a canvas 810 units tall (1440 × 810 at 16:9); sizes in the GUI code are in those units.</summary>
		private const float ReferenceHeight = 810f;
		private const float MinVirtualHeight = 360f;

		// Surfaces, from the back to the front.
		public static readonly Color Ground = Hex(0x0B0D12);
		public static readonly Color PanelColor = Hex(0x11141B);
		public static readonly Color Raised = Hex(0x181C25);
		public static readonly Color ButtonColor = Hex(0x212633);
		public static readonly Color SelectedColor = Hex(0x262C3A);
		public static readonly Color SwitchOff = Hex(0x2B3140);
		public static readonly Color Hairline = new Color(1f, 1f, 1f, 0.07f);
		public static readonly Color HairlineStrong = new Color(1f, 1f, 1f, 0.12f);
		/// <summary>A panel floating on the stage picture.</summary>
		public static readonly Color PanelFill = new Color(0.067f, 0.078f, 0.106f, 0.97f);
		/// <summary>A control floating on the stage picture: dark and see-through.</summary>
		public static readonly Color OverlayFill = new Color(0.043f, 0.051f, 0.071f, 0.86f);

		public static readonly Color TextColor = Hex(0xE9EDF4);
		public static readonly Color TextDim = Hex(0xBAC2CE);
		public static readonly Color TextFaint = Hex(0xA0A8B6);
		public static readonly Color OnAccent = Hex(0x071A1F);
		public static readonly Color KeyColor = Hex(0xFFD24A);
		public static readonly Color WarnColor = Hex(0xF5C451);
		/// <summary>Danger, and a cut in the camera path.</summary>
		public static readonly Color CutColor = Hex(0xFF5E6C);
		public static readonly Color DangerText = Hex(0xFF9AA3);

		/// <summary>The running app's colour (ReSekaiApp.Info.Accent).</summary>
		public static Color AccentColor { get; private set; } = Hex(0x39C5BB);
		private static Color AccentHover = Hex(0x55D5CB);
		private static Color AccentPressed = Hex(0x2CA69D);
		/// <summary>Text on a dark surface that belongs to the accent: a light tint of it.</summary>
		public static Color OutlineText { get; private set; } = Hex(0xCFF3EF);

		private static GUISkin skin;
		/// <summary>The three typefaces of <see cref="ReSekaiFont"/>, then the real bold face of the UI font (null: none found).</summary>
		private static readonly Font[] fonts = new Font[4];
		private const int UiBoldSlot = 3;
		private static readonly Dictionary<int, Vector2> scrollVelocity = new Dictionary<int, Vector2>();

		public static float Scale { get; private set; } = 1f;
		/// <summary>Usable area in GUI units (safe area).</summary>
		public static Rect Area { get; private set; }
		/// <summary>The whole screen in GUI units.</summary>
		public static Rect Full { get; private set; }
		public static Texture2D White => Texture2D.whiteTexture;

		private static Matrix4x4 savedMatrix;
		private static GUISkin savedSkin;

		public static Color Hex(uint rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 0xFF);

		/// <summary>The colour at another opacity.</summary>
		public static Color Alpha(Color c, float a) => new Color(c.r, c.g, c.b, a);

		/// <summary>The accent at an opacity: tinted surfaces and rings.</summary>
		public static Color Accent(float a) => new Color(AccentColor.r, AccentColor.g, AccentColor.b, a);

		public static void Begin()
		{
			NavBeginPass();
			CheckIme();
			EnsureSkin();
			savedMatrix = GUI.matrix;
			savedSkin = GUI.skin;
			GUI.skin = skin;
			Scale = ComputeScale();
			GUI.matrix = Matrix4x4.Scale(new Vector3(Scale, Scale, 1f));
			Full = new Rect(0f, 0f, Screen.width / Scale, Screen.height / Scale);
			Rect safe = Screen.safeArea;
			Area = new Rect(safe.x / Scale, (Screen.height - safe.yMax) / Scale, safe.width / Scale, safe.height / Scale);
		}

		public static void End()
		{
			GUI.matrix = savedMatrix;
			GUI.skin = savedSkin;
		}

		/// <summary>The interface sizes offered on the settings page.</summary>
		public static readonly string[] SizeNames = { "很小", "小", "标准", "大", "很大" };
		private static readonly float[] SizeFactors = { 0.72f, 0.85f, 1f, 1.15f, 1.3f };
		private const string SizePref = "RESEKAI_UI_SIZE5";
		/// <summary>The first card's three sizes (小 / 标准 / 大 = 0..2), now 1..3.</summary>
		private const string OldSizePref = "RESEKAI_UI_SIZE";
		private static int sizeIndex = -1;

		/// <summary>Index into <see cref="SizeNames"/>; applies from the next frame.</summary>
		public static int SizeIndex
		{
			get
			{
				if (sizeIndex < 0)
				{
					int saved = PlayerPrefs.HasKey(SizePref) ? PlayerPrefs.GetInt(SizePref, 2) : PlayerPrefs.GetInt(OldSizePref, 1) + 1;
					saved = ReSekaiShared.Int(ReSekaiShared.UiSize, saved);
					sizeIndex = Mathf.Clamp(saved, 0, SizeFactors.Length - 1);
				}
				return sizeIndex;
			}
			set
			{
				sizeIndex = Mathf.Clamp(value, 0, SizeFactors.Length - 1);
				PlayerPrefs.SetInt(SizePref, sizeIndex);
				PlayerPrefs.Save();
				ReSekaiShared.Follow(ReSekaiShared.UiSize, sizeIndex);
			}
		}

		private static float ComputeScale()
		{
			float scale = Screen.height / ReferenceHeight;
			if (Application.isMobilePlatform && Screen.dpi > 1f)
			{
				// 36 units tall buttons come out at about 5 mm.
				scale = Mathf.Max(scale, Screen.dpi / 180f);
			}
			// A Mac counts points: the interface does not shrink with the window below a readable size.
			scale = Mathf.Max(scale, ReSekaiMac.MinInterfaceScale);
			float factor = SizeFactors[SizeIndex];
			return Mathf.Clamp(scale * factor, 0.75f * factor, Mathf.Max(1f, Screen.height / MinVirtualHeight));
		}

		public static Vector2 ScreenToGui(Vector2 screenPoint)
		{
			return new Vector2(screenPoint.x / Scale, (Screen.height - screenPoint.y) / Scale);
		}

		/// <summary>A flat rectangle; fades with GUI.color like everything else.</summary>
		public static void Fill(Rect rect, Color color)
		{
			if (Event.current.type != EventType.Repaint) return;
			GUI.DrawTexture(rect, White, ScaleMode.StretchToFill, true, 0f, Tint(color), 0f, 0f);
		}

		private static void EnsureSkin()
		{
			if (skin != null && fonts[0] != null) return;
			skin = Object.Instantiate(GUI.skin);
			skin.hideFlags = HideFlags.HideAndDontSave;
			fonts[(int)ReSekaiFont.Display] = LoadFont("resekai/SpaceGrotesk-Bold");
			if (!fontsLooked)
			{
				// Looked up once: the system's font list does not change while the app runs.
				fontsLooked = true;
				if (!ReSekaiWeb.Active) LookUpFonts();
			}
			// The page has no system fonts: its CJK font arrives as a bundle, until then the Latin one stands in.
			fonts[(int)ReSekaiFont.Ui] = ReSekaiWeb.Active ? ReSekaiWeb.UiFont ?? fonts[(int)ReSekaiFont.Display] : Font.CreateDynamicFontFromOSFont(uiNames, 15);
			fonts[UiBoldSlot] = boldFont;
			if (ReSekaiWeb.Active && ReSekaiWeb.UiFont == null) ReSekaiWeb.FontLoaded += ResetSkin;
			fonts[(int)ReSekaiFont.Mono] = LoadFont("resekai/JetBrainsMono-Medium");
			skin.font = fonts[0];

			AccentColor = ReSekaiApp.Current.Accent;
			AccentHover = Color.Lerp(AccentColor, Color.white, 0.18f);
			AccentPressed = Color.Lerp(AccentColor, Color.black, 0.16f);
			OutlineText = Color.Lerp(AccentColor, Color.white, 0.76f);

			var label = new GUIStyle(skin.label) { fontSize = TypeSize(14), wordWrap = false, richText = false, alignment = TextAnchor.MiddleLeft };
			label.normal.textColor = TextColor;
			skin.label = label;
			EnsureKit();
		}

		/// <summary>Builds the skin and the cached styles again (the page's font has arrived).</summary>
		private static void ResetSkin()
		{
			ReSekaiWeb.FontLoaded -= ResetSkin;
			if (skin != null) Object.Destroy(skin);
			skin = null;
			fonts[0] = null;
			ResetKitStyles();
		}

		private static bool fontsLooked;
		private static Font boldFont;

		/// <summary>
		/// The UI families, first found first, each with the other spellings a system may list it under (localized family
		/// names, PostScript-like names); the first spelling is the one asked for when none is listed. All but the last two
		/// have Chinese. On a Mac none of these is listed (macOS keeps PingFang with its downloaded fonts, outside the folders
		/// Unity reads), so the interface stays on Arial with Unity's own fallback for Chinese and a synthesised bold, as
		/// before 12-14. Hiragino Sans GB / Heiti SC were tried as stand-ins on 12-14 and taken out the same night: through
		/// Unity's dynamic font their line metrics put text visibly low in every control, and the W6 face lost the bottom
		/// strokes of some glyphs (星, 近) in the atlas (user: 「字不完整 而且UI怎么普遍感觉不居中」).
		/// </summary>
		private static readonly string[][] UiFamilies =
		{
			new[] { "Microsoft YaHei UI" },
			new[] { "Microsoft YaHei", "微软雅黑" },
			new[] { "Noto Sans CJK SC" },
			new[] { "Noto Sans SC" },
			new[] { "Source Han Sans SC", "思源黑体", "思源黑體" },
			new[] { "PingFang SC", "苹方-简", "苹方-簡", "蘋方-簡" },
			new[] { "Droid Sans Fallback" },
			new[] { "sans-serif" },
			new[] { "Arial" },
		};

		private const int LatinOnlyFamilies = 2;

		/// <summary>The regular UI font's names as asked for: the system's own spelling where it lists the family.</summary>
		private static string[] uiNames = DefaultUiNames();

		private static string[] DefaultUiNames()
		{
			var names = new string[UiFamilies.Length];
			for (int i = 0; i < names.Length; i++) names[i] = UiFamilies[i][0];
			return names;
		}

		/// <summary>What may follow a family's name for its regular face (best first); spaces, hyphens and case do not count.</summary>
		private static readonly string[] RegularSuffixes = { "", "regular", "normal", "book", "w3", "w4", "light" };

		/// <summary>The words that make a face of the family a heavy one, and how good a bold each is (lower is better).</summary>
		private static readonly (string word, int rank)[] BoldWords =
		{
			("semibold", 0), ("demibold", 0), ("bold", 0), ("w6", 0), ("中粗体", 0), ("中粗體", 0), ("粗体", 0), ("粗體", 0),
			("medium", 1), ("w5", 2)
		};

		/// <summary>Lower case, without spaces, hyphens and underscores: "PingFangSC-Semibold" and "PingFang SC Semibold" agree.</summary>
		private static string FontKey(string name)
		{
			var b = new System.Text.StringBuilder(name.Length);
			foreach (char c in name)
			{
				if (c == ' ' || c == '-' || c == '_' || c == '　') continue;
				b.Append(char.ToLowerInvariant(c));
			}
			return b.ToString();
		}

		/// <summary>
		/// How well <paramref name="key"/> (a FontKey) names a heavy face of the family spelt <paramref name="family"/>: the
		/// family, then weight words only ("Semibold", "W6 Bold", "中粗体"). -1 when it does not.
		/// </summary>
		private static int BoldRank(string key, string family)
		{
			if (!key.StartsWith(family, System.StringComparison.Ordinal) || key.Length == family.Length) return -1;
			string rest = key.Substring(family.Length);
			int best = int.MaxValue;
			while (rest.Length > 0)
			{
				int found = -1;
				for (int i = 0; i < BoldWords.Length; i++)
				{
					if (rest.StartsWith(BoldWords[i].word, System.StringComparison.Ordinal))
					{
						found = i;
						break;
					}
				}
				if (found < 0) return -1;
				best = Mathf.Min(best, BoldWords[found].rank);
				rest = rest.Substring(BoldWords[found].word.Length);
			}
			return best;
		}

		/// <summary>How well <paramref name="key"/> names the regular face of the family spelt <paramref name="family"/>; -1 when it does not.</summary>
		private static int RegularRank(string key, string family)
		{
			if (!key.StartsWith(family, System.StringComparison.Ordinal)) return -1;
			string rest = key.Substring(family.Length);
			for (int i = 0; i < RegularSuffixes.Length; i++)
			{
				if (rest == RegularSuffixes[i]) return i;
			}
			return -1;
		}

		/// <summary>The listed name that best matches one of the family's spellings, or null.</summary>
		private static string FindListed(string[] installed, string[] keys, string[] spellings, bool bold, out int rank)
		{
			string found = null;
			rank = int.MaxValue;
			foreach (string spelling in spellings)
			{
				string family = FontKey(spelling);
				for (int i = 0; i < installed.Length; i++)
				{
					int r = bold ? BoldRank(keys[i], family) : RegularRank(keys[i], family);
					if (r < 0 || r >= rank) continue;
					rank = r;
					found = installed[i];
				}
			}
			return found;
		}

		/// <summary>Words that mark a CJK family in the system's list, for the log (in FontKey form: "SourceHanSansSC-Bold" counts).</summary>
		private static readonly string[] CjkWords =
		{
			"pingfang", "苹方", "蘋方", "yahei", "雅黑", "hiragino", "冬青", "ヒラギノ", "sourcehan", "思源", "notosanscjk", "notosanssc",
			"heiti", "黑体", "黑體", "droidsans", "arialunicode"
		};

		/// <summary>
		/// The regular UI font's names and a real bold face, from the system's font list (Font.GetOSInstalledFontNames),
		/// matched with case, spaces and hyphens ignored and under localized or PostScript-like spellings. Each family is asked
		/// for under the name the system lists it by. Bold Chinese then comes from the heavy face of the regular font's family
		/// (or of the first CJK family that has one listed), not Unity's synthesised (smeared) bold; only listed faces count,
		/// since a name Unity does not find falls through silently to the next one. When nothing is listed or the list cannot
		/// be read, the names stay as they were asked for before and bold stays synthesised. The bold font's later names are
		/// the regular ones, so glyphs its face lacks still come from the regular font. Logged once, with the CJK names Unity
		/// lists, so a run's Player.log shows what the system offers.
		/// </summary>
		private static void LookUpFonts()
		{
			string[] installed;
			try
			{
				installed = Font.GetOSInstalledFontNames();
			}
			catch (System.Exception ex)
			{
				Debug.Log("[ReSekaiGui] fonts: system font list unavailable (" + ex.Message + "); regular names as asked, synthesised bold");
				return;
			}
			if (installed == null || installed.Length == 0)
			{
				Debug.Log("[ReSekaiGui] fonts: no system font list; regular names as asked, synthesised bold");
				return;
			}

			var keys = new string[installed.Length];
			var cjk = new List<string>();
			for (int i = 0; i < installed.Length; i++)
			{
				keys[i] = string.IsNullOrEmpty(installed[i]) ? string.Empty : FontKey(installed[i]);
				foreach (string word in CjkWords)
				{
					if (keys[i].Contains(word))
					{
						cjk.Add(installed[i]);
						break;
					}
				}
			}
			Debug.Log($"[ReSekaiGui] system fonts listed: {installed.Length}, CJK-looking {cjk.Count}: "
				+ (cjk.Count == 0 ? "none" : string.Join(" | ", cjk.GetRange(0, Mathf.Min(30, cjk.Count)))));

			int first = -1;
			for (int f = 0; f < UiFamilies.Length; f++)
			{
				string listed = FindListed(installed, keys, UiFamilies[f], false, out _);
				if (listed == null) continue;
				uiNames[f] = listed;
				if (first < 0) first = f;
			}
			bool cjkFirst = first >= 0 && first < UiFamilies.Length - LatinOnlyFamilies;
			if (first < 0) Debug.Log("[ReSekaiGui] UI font: no family of the list is listed; asked by name as before");
			else if (cjkFirst) Debug.Log($"[ReSekaiGui] UI font: {uiNames[first]} (Latin and Chinese)");
			else Debug.Log($"[ReSekaiGui] UI font: {uiNames[first]}; no CJK family of the list is listed, so Chinese comes from Unity's built-in fallback fonts");

			// The heavy face of the regular font's family first, then of the other CJK families in order.
			string face = null;
			int faceFamily = -1;
			if (cjkFirst) face = FindListed(installed, keys, UiFamilies[first], true, out _);
			if (face != null) faceFamily = first;
			for (int f = 0; face == null && f < UiFamilies.Length - LatinOnlyFamilies; f++)
			{
				face = FindListed(installed, keys, UiFamilies[f], true, out _);
				if (face != null) faceFamily = f;
			}
			if (face == null)
			{
				Debug.Log("[ReSekaiGui] bold face: none listed for a CJK family, synthesised bold");
				return;
			}
			var names = new List<string> { face };
			names.AddRange(uiNames);
			boldFont = Font.CreateDynamicFontFromOSFont(names.ToArray(), 15);
			Debug.Log($"[ReSekaiGui] bold face: {face} ({UiFamilies[faceFamily][0]}{(faceFamily == first ? ", the UI font's own" : ", another family than the UI font")})");
		}

		/// <summary>The real bold face of the UI font, or null (bold is then synthesised, as before).</summary>
		public static bool HasBoldFace => fonts[UiBoldSlot] != null;

		/// <summary>
		/// The type ramp: the size a text asked for, as drawn. Small sizes grow most so the tiers stay apart and nothing is
		/// below 12 (8 → 12, 11 → 13, 12 → 14, 14 → 16, 18 → 20, 20-23 one more, 24 and up unchanged). Applied where the
		/// styles are made (text, field and caption styles), so measuring and drawing always agree. Mono is not ramped.
		/// </summary>
		public static int TypeSize(int requested)
		{
			if (requested >= 24) return requested;
			if (requested >= 20) return requested + 1;
			return Mathf.Max(12, requested + 2);
		}

		private static Font LoadFont(string resource)
		{
			Font font = Resources.Load<Font>(resource);
			if (font != null) return font;
			Debug.LogWarning("[ReSekaiGui] font missing: " + resource);
			return fonts[0];
		}

		/// <summary>Finger movement (GUI units) before a touch counts as scrolling or as sliding sideways.</summary>
		private const float ScrollSlop = 8f;

		/// <summary>The finger a scroll area has taken: it scrolls that area until lifted, wherever it goes.</summary>
		private static int scrollFinger = -1, scrollOwner;

		/// <summary>A finger that went down inside a scroll area and has not yet moved far enough to say what it is doing.</summary>
		private static int pendingFinger = -1, pendingOwner;
		private static Vector2 pendingStart;

		/// <summary>
		/// Scroll view for touch, with inertia. A finger that goes down inside and first moves up or down scrolls it, and
		/// keeps scrolling it outside the view until lifted (the press under it is let go). One that first moves sideways
		/// is left to a slider or bar under it, and one that went down outside (on the play bar, say) is never taken.
		/// Taps still reach the buttons.
		/// </summary>
		public static Vector2 DragScroll(int id, Rect viewport, Vector2 scroll)
		{
			if (Event.current.type == EventType.Repaint)
			{
				if (Input.touchCount != 1)
				{
					// No finger, or a second one: whatever was held is let go.
					scrollFinger = pendingFinger = -1;
				}
				else
				{
					Touch t = Input.GetTouch(0);
					Vector2 at = ScreenToGui(t.position);
					bool lifted = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
					if (t.phase == TouchPhase.Began && scrollFinger < 0 && viewport.Contains(at))
					{
						pendingFinger = t.fingerId;
						pendingOwner = id;
						pendingStart = at;
						scrollVelocity[id] = Vector2.zero;
					}
					if (pendingFinger == t.fingerId && pendingOwner == id && !lifted)
					{
						Vector2 moved = at - pendingStart;
						if (Mathf.Abs(moved.y) > ScrollSlop && Mathf.Abs(moved.y) > Mathf.Abs(moved.x))
						{
							pendingFinger = -1;
							scrollFinger = t.fingerId;
							scrollOwner = id;
							// The content catches up with the finger, and the button under it is no longer pressed.
							scroll.y -= moved.y;
							GUIUtility.hotControl = 0;
						}
						else if (Mathf.Abs(moved.x) > ScrollSlop)
						{
							pendingFinger = -1;
						}
					}
					else if (scrollFinger == t.fingerId && scrollOwner == id && t.phase == TouchPhase.Moved)
					{
						float delta = t.deltaPosition.y / Scale;
						scroll.y += delta;
						scrollVelocity[id] = new Vector2(0f, delta / Mathf.Max(0.001f, t.deltaTime));
					}
					if (lifted)
					{
						if (scrollFinger == t.fingerId) scrollFinger = -1;
						if (pendingFinger == t.fingerId) pendingFinger = -1;
					}
				}
				bool held = scrollFinger >= 0 && scrollOwner == id;
				if (!held && scrollVelocity.TryGetValue(id, out Vector2 v) && Mathf.Abs(v.y) > 5f)
				{
					scroll.y += v.y * Time.unscaledDeltaTime;
					scrollVelocity[id] = v * Mathf.Exp(-5f * Time.unscaledDeltaTime);
				}
			}
			scroll.y = Mathf.Max(0f, scroll.y);
			return scroll;
		}

		/// <summary>
		/// A vertical scroll area drawn by rectangles: returns the width left for the content (a thin bar takes 12 units
		/// when the content is taller than the view). Coordinates inside start at 0, 0. Close with <see cref="EndScroll"/>.
		/// Not nested, and <paramref name="view"/> is in screen GUI units (not inside a group).
		/// </summary>
		public static float BeginScroll(int id, Rect view, ref Vector2 scroll, float contentHeight)
		{
			bool bar = contentHeight > view.height + 0.5f;
			float width = view.width - (bar ? 12f : 0f);
			scroll = DragScroll(id, view, scroll);
			WheelScroll(id, view, ref scroll);
			NavScrollBegin(id, view, ref scroll);
			scroll.y = Mathf.Clamp(scroll.y, 0f, Mathf.Max(0f, contentHeight - view.height));
			scroll = GUI.BeginScrollView(view, scroll, new Rect(0f, 0f, width, contentHeight), false, false, GUIStyle.none, ThinScrollbar);
			scrollDepth++;
			scrollVisible = new Rect(scroll.x, scroll.y, view.width, view.height);
			return width;
		}

		/// <summary>Screen pixels one line of the mouse wheel scrolls, off macOS.</summary>
		public const float WheelPixelsPerLine = 40f;

		private static readonly Dictionary<int, int> wheelFrames = new Dictionary<int, int>();

		/// <summary>
		/// The mouse wheel over a scroll view, at the same distance on screen whatever the window and interface size (GUI's
		/// own step is in GUI units, so a notch jumped further the bigger the window): <see cref="WheelPixelsPerLine"/>
		/// screen pixels a line; on macOS a line is ten points, so a trackpad moves the content with the fingers. Applied
		/// once a frame (in its first pass); the wheel events over the view are used up here, so the GUI's scroll view does
		/// not scroll them a second time. Kit scroll views do this themselves; call it just before a GUILayout scroll view
		/// with that view's rectangle (in this OnGUI's GUI coordinates) and any id of its own. True when it scrolled.
		/// </summary>
		public static bool WheelScroll(int id, Rect view, ref Vector2 scroll)
		{
			Event e = Event.current;
			bool over = view.Contains(e.mousePosition);
			if (e.type == EventType.ScrollWheel)
			{
				if (over) e.Use();
				return false;
			}
			if (e.type != EventType.Layout) return false;
			Vector2 lines = Input.mouseScrollDelta;
			if (lines == Vector2.zero) return false;
			if (wheelFrames.TryGetValue(id, out int frame) && frame == Time.frameCount) return false;
			// The pointer from the input system: a layout pass's mouse position may be a frame old.
			Vector3 m = Input.mousePosition;
			Vector2 at = GUIUtility.ScreenToGUIPoint(new Vector2(m.x, Screen.height - m.y));
			if (!view.Contains(at)) return false;
			wheelFrames[id] = Time.frameCount;
			float unit = Mathf.Max(0.01f, GUI.matrix.m11);   // screen pixels per GUI unit here
			float pixels = ReSekaiMac.Active ? ReSekaiMacInput.PointsPerLine * ReSekaiMac.PixelsPerPoint() : WheelPixelsPerLine;
			if (lines.y == 0f) return false;
			scroll.y = Mathf.Max(0f, scroll.y - lines.y * pixels / unit);
			return true;
		}

		public static void EndScroll()
		{
			scrollDepth--;
			NavScrollEnd();
			GUI.EndScrollView();
		}
	}
}
