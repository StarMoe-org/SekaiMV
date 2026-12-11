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
		public static readonly Color PanelFill = new Color(0.067f, 0.078f, 0.106f, 0.94f);
		/// <summary>A control floating on the stage picture: dark and see-through.</summary>
		public static readonly Color OverlayFill = new Color(0.043f, 0.051f, 0.071f, 0.72f);

		public static readonly Color TextColor = Hex(0xE9EDF4);
		public static readonly Color TextDim = Hex(0xA7B0BF);
		public static readonly Color TextFaint = Hex(0x8A93A3);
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
		private static readonly Font[] fonts = new Font[3];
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
					sizeIndex = Mathf.Clamp(saved, 0, SizeFactors.Length - 1);
				}
				return sizeIndex;
			}
			set
			{
				sizeIndex = Mathf.Clamp(value, 0, SizeFactors.Length - 1);
				PlayerPrefs.SetInt(SizePref, sizeIndex);
				PlayerPrefs.Save();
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
			// The page has no system fonts: its CJK font arrives as a bundle, until then the Latin one stands in.
			fonts[(int)ReSekaiFont.Ui] = ReSekaiWeb.Active ? ReSekaiWeb.UiFont ?? fonts[(int)ReSekaiFont.Display] : Font.CreateDynamicFontFromOSFont(new[]
			{
				"Microsoft YaHei UI", "Microsoft YaHei", "Noto Sans CJK SC", "Noto Sans SC", "Source Han Sans SC", "PingFang SC",
				"Droid Sans Fallback", "sans-serif", "Arial"
			}, 15);
			if (ReSekaiWeb.Active && ReSekaiWeb.UiFont == null) ReSekaiWeb.FontLoaded += ResetSkin;
			fonts[(int)ReSekaiFont.Mono] = LoadFont("resekai/JetBrainsMono-Medium");
			skin.font = fonts[0];

			AccentColor = ReSekaiApp.Current.Accent;
			AccentHover = Color.Lerp(AccentColor, Color.white, 0.18f);
			AccentPressed = Color.Lerp(AccentColor, Color.black, 0.16f);
			OutlineText = Color.Lerp(AccentColor, Color.white, 0.76f);

			var label = new GUIStyle(skin.label) { fontSize = 14, wordWrap = false, richText = false, alignment = TextAnchor.MiddleLeft };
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
			scroll.y = Mathf.Clamp(scroll.y, 0f, Mathf.Max(0f, contentHeight - view.height));
			scroll = GUI.BeginScrollView(view, scroll, new Rect(0f, 0f, width, contentHeight), false, false, GUIStyle.none, ThinScrollbar);
			scrollDepth++;
			scrollVisible = new Rect(scroll.x, scroll.y, view.width, view.height);
			return width;
		}

		public static void EndScroll()
		{
			scrollDepth--;
			GUI.EndScrollView();
		}
	}
}
