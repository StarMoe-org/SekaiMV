using System.Collections.Generic;
using ReSekai;
using UnityEngine;
using UnityEngine.UI;
using G = ReSekai.ReSekaiGui;
using MotionCharacter = Sekai.MVPlayer.MVPreviewMotionCatalog.Character;
using MotionForm = Sekai.MVPlayer.MVPreviewMotionCatalog.Form;

namespace Sekai.MVPlayer
{
	/// <summary>A screen-local motion picker. Only the button and the open drawer catch touches over the viewer.</summary>
	public sealed class MVPreviewMotionOverlay : MonoBehaviour
	{
		public interface IHost
		{
			void OnMotionSelected(MVPreviewMotionSelection selection);
			void OnMotionReset();
			void OnMotionReplay();
		}

		private const string ButtonLabel = "动作替换";
		private static readonly string[] Branches = { "服装预览动作", "演出结算动作" };
		private static MVPreviewMotionOverlay instance;

		private IHost host;
		private MVPreviewMotionCatalog catalog;
		private MVPreviewMotionSelection current;
		private string caption;
		private string status;
		private bool error;
		private bool open;
		private Model3dMotionType branch = Model3dMotionType.Costume;
		private MotionCharacter expandedCharacter;
		private MotionForm expandedForm;
		private bool revealChoices;
		private Vector2 scroll;
		private RectTransform buttonShield;
		private RectTransform panelShield;

		public static void Sync<T>(T screen, string wearer, MVPreviewMotionSelection selection, string statusText, string errorText)
			where T : MonoBehaviour, IHost
		{
			if (instance != null && !ReferenceEquals(instance.host, screen)) Close();
			if (instance == null)
			{
				instance = new GameObject("MVPreviewMotionOverlay").AddComponent<MVPreviewMotionOverlay>();
				instance.host = screen;
				instance.catalog = new MVPreviewMotionCatalog(global::CP.SingletonMonoBehaviour<MasterDataManager>.Instance);
			}
			instance.current = selection;
			instance.caption = selection == null ? $"当前：默认（{wearer} · 服装预览）" : "当前：" + selection.DisplayName;
			instance.error = !string.IsNullOrEmpty(errorText);
			instance.status = instance.error ? errorText : statusText;
		}

		private static float ButtonWidth => G.ButtonWidth(ButtonLabel, ReSekaiIcon.Play, 13, 40f, null, ReSekaiIcon.None, null, true, 14f);

		private static readonly Vector3[] corners = new Vector3[4];

		/// <summary>Right of the game's back button: beside our controls it is larger on a phone than in a window.</summary>
		private static float Left(Rect area)
		{
			float x = area.x + 88f;
			var back = ScreenManager.Instance != null ? ScreenManager.Instance.BackKeyChecker?.BackButton : null;
			if (back == null) return x;
			((RectTransform)back.transform).GetWorldCorners(corners);
			Canvas canvas = back.GetComponentInParent<Canvas>();
			Camera camera = canvas == null || canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
			return Mathf.Max(x, RectTransformUtility.WorldToScreenPoint(camera, corners[2]).x / Screen.width * G.Full.width + 8f);
		}

		public static float NextButtonX(Rect area)
		{
			return Left(area) + (instance != null && instance.isActiveAndEnabled ? ButtonWidth + 8f : 0f);
		}

		public static void ClosePanel()
		{
			if (instance == null) return;
			instance.open = false;
			instance.panelShield.gameObject.SetActive(false);
		}

		public static void Close()
		{
			if (instance == null) return;
			instance.gameObject.SetActive(false);
			Destroy(instance.gameObject);
			instance = null;
		}

		private void Awake()
		{
			Canvas canvas = new GameObject("Shield", typeof(Canvas), typeof(GraphicRaycaster)).GetComponent<Canvas>();
			canvas.transform.SetParent(transform, false);
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 5000;
			buttonShield = CreateShield(canvas, "Button");
			panelShield = CreateShield(canvas, "Panel");
		}

		private static RectTransform CreateShield(Canvas canvas, string name)
		{
			Image image = new GameObject(name, typeof(Image)).GetComponent<Image>();
			image.color = Color.clear;
			image.raycastTarget = true;
			image.rectTransform.SetParent(canvas.transform, false);
			image.gameObject.SetActive(false);
			return image.rectTransform;
		}

		private static void Cover(RectTransform shield, Rect drawn)
		{
			if (Event.current.type != EventType.Repaint) return;
			Rect full = G.Full;
			shield.anchorMin = new Vector2(drawn.x / full.width, 1f - drawn.yMax / full.height);
			shield.anchorMax = new Vector2(drawn.xMax / full.width, 1f - drawn.y / full.height);
			shield.offsetMin = shield.offsetMax = Vector2.zero;
			if (!shield.gameObject.activeSelf) shield.gameObject.SetActive(true);
		}

		private void Update()
		{
			if (instance == this && (!(host is MonoBehaviour screen) || screen == null)) Close();
		}

		private void OnGUI()
		{
			GUI.depth = -21;
			G.Begin();
			Rect area = G.Area;
			Rect button = new Rect(Left(area), area.y + 18f, ButtonWidth, 40f);
			Cover(buttonShield, button);
			if (G.Button(button, ButtonLabel, ReSekaiIcon.Play, G.Look.Overlay, fontSize: 13, bold: true, radius: 20f))
			{
				if (open) ClosePanel();
				else
				{
					MVHairLiveTweakOverlay.ClosePanel();
					open = true;
				}
			}
			if (open) DrawPanel(area);
			G.End();
		}

		private void DrawPanel(Rect area)
		{
			float w = Mathf.Min(Mathf.Clamp(area.width * 0.46f, 340f, 460f), area.width - 28f);
			float inner = w - 32f;
			const float header = 116f, footer = 64f;
			float content = Layout(inner, false);
			float h = Mathf.Min(area.height - 28f, header + content + footer);
			Rect box = new Rect(area.xMax - w - 14f, area.y + 14f, w, h);
			Cover(panelShield, box);
			G.FloatingPanel(box, 18f);
			float x = box.x + 16f;
			G.Line(new Rect(x, box.y + 10f, inner - 44f, 24f), ButtonLabel, 16, G.TextColor, true);
			// Loading and failure take this line's place: a line of their own moved the list under the finger.
			bool hasStatus = !string.IsNullOrEmpty(status);
			string line = hasStatus ? status : caption;
			G.Line(new Rect(x, box.y + 38f, inner, 20f), line, G.Measure(line, 12) > inner ? 11 : 12, hasStatus && error ? G.DangerText : G.AccentInk, hasStatus);
			if (G.Button(new Rect(box.xMax - 52f, box.y + 2f, 42f, 40f), null, ReSekaiIcon.Close, G.Look.Ghost, tip: "收起", radius: 20f)) ClosePanel();
			int tab = branch == Model3dMotionType.Costume ? 0 : 1;
			int pick = G.Segmented(new Rect(x, box.y + header - 50f, inner, 40f), Branches, tab, 13);
			if (pick >= 0 && pick != tab)
			{
				branch = pick == 0 ? Model3dMotionType.Costume : Model3dMotionType.Result;
				expandedCharacter = null;
				expandedForm = null;
				scroll = Vector2.zero;
			}
			Rect view = new Rect(x, box.y + header, inner + 12f, Mathf.Max(1f, h - header - footer));
			float width = Mathf.Min(inner, G.BeginScroll(37, view, ref scroll, content));
			Layout(width, true, view.height);
			G.EndScroll();

			G.Fill(new Rect(x, box.yMax - footer, inner, 1f), G.Hairline);
			float half = (inner - 8f) / 2f;
			if (G.Button(new Rect(x, box.yMax - 52f, half, 40f), "恢复默认动作", ReSekaiIcon.Undo, G.Look.Panel, fontSize: 13)) host.OnMotionReset();
			if (G.Button(new Rect(x + half + 8f, box.yMax - 52f, half, 40f), "重新播放", ReSekaiIcon.Refresh, G.Look.Accent, fontSize: 13)) host.OnMotionReplay();
		}

		// Measure and draw the same rows. A form/version strip belongs immediately under its character's row.
		private float Layout(float width, bool draw, float viewHeight = 0f)
		{
			float y = 0f;
			foreach (var group in catalog.Groups)
			{
				if (draw) G.Line(new Rect(0f, y, width, 20f), group.Name, 12, G.TextDim, true);
				y += 24f;
				int columns = group.Characters.Count > 4 ? 3 : 4;
				float cell = (width + 6f) / columns;
				for (int row = 0; row < group.Characters.Count; row += columns)
				{
					MotionCharacter details = null;
					for (int i = row; i < Mathf.Min(row + columns, group.Characters.Count); i++)
					{
						MotionCharacter character = group.Characters[i];
						if (draw)
						{
							Rect r = new Rect((i - row) * cell, y, cell - 6f, 38f);
							DrawCharacter(r, character);
						}
						if (expandedCharacter == character) details = character;
					}
					y += 44f;
					if (details == null) continue;
					float rowTop = y - 44f;
					y = LayoutChoices(details.Forms(branch), width, y, draw);
					// A singer is often in the last visible row. Bring the new strip into view just once.
					if (draw && revealChoices)
					{
						scroll.y = Mathf.Min(rowTop, Mathf.Max(scroll.y, y - viewHeight));
						revealChoices = false;
					}
				}
				y += 6f;
			}
			return y;
		}

		private void DrawCharacter(Rect r, MotionCharacter character)
		{
			List<MotionForm> forms = character.Forms(branch);
			bool multiple = forms.Count > 1 || (forms.Count == 1 && forms[0].Motions.Count > 1);
			bool chosen = current != null && current.MotionType == branch && current.CharacterId == character.Id;
			bool expanded = expandedCharacter == character;
			if (G.Click(r, 0x8300 + character.Id, out bool hover, out bool down) && forms.Count != 0)
			{
				expandedCharacter = multiple && !expanded ? character : null;
				revealChoices = expandedCharacter != null;
				expandedForm = expandedCharacter != null && forms.Count == 1 ? forms[0] : null;
				if (!multiple) host.OnMotionSelected(forms[0].Motions[0]);
			}
			if (Event.current.type != EventType.Repaint) return;
			G.Round(r, 10f, chosen || expanded ? Color.Lerp(G.PanelColor, G.AccentColor, 0.12f) : hover && !down ? G.SelectedColor : G.Raised);
			if (chosen) G.RoundOutline(r, 10f, 2f, G.AccentLight);
			if (multiple)
			{
				ReSekaiIcons.Draw(new Rect(r.xMax - 18f, r.y, 16f, r.height), expanded ? ReSekaiIcon.ChevronUp : ReSekaiIcon.ChevronDown, G.AccentInk, 12f);
				r.width -= 14f;
			}
			G.Line(r, character.Name, 12, forms.Count == 0 ? G.TextFaint : G.TextColor, chosen, TextAnchor.MiddleCenter, ReSekaiFont.Game);
		}

		private float LayoutChoices(List<MotionForm> forms, float width, float y, bool draw)
		{
			if (forms.Count > 1)
			{
				int columns = Mathf.Min(forms.Count, width >= 348f ? 6 : 3);
				float cell = (width + 4f) / columns;
				for (int i = 0; draw && i < forms.Count; i++)
				{
					MotionForm form = forms[i];
					Rect r = new Rect(i % columns * cell, y + i / columns * 40f, cell - 4f, 36f);
					bool chosen = form == expandedForm || form.Motions.Contains(current);
					if (G.Button(r, form.Label, look: chosen ? G.Look.Tinted : G.Look.Soft, fontSize: 11, bold: chosen, radius: 9f))
					{
						expandedForm = form.Motions.Count > 1 && form != expandedForm ? form : null;
						revealChoices = expandedForm != null;
						if (form.Motions.Count == 1) host.OnMotionSelected(form.Motions[0]);
					}
				}
				y += (forms.Count + columns - 1) / columns * 40f;
			}
			if (expandedForm == null) return y;
			List<MVPreviewMotionSelection> motions = expandedForm.Motions;
			int perRow = Mathf.Min(motions.Count, 4);
			float step = (width + 4f) / perRow;
			for (int i = 0; draw && i < motions.Count; i++)
			{
				Rect r = new Rect(i % perRow * step, y + i / perRow * 40f, step - 4f, 36f);
				bool chosen = motions[i] == current;
				if (G.Button(r, motions[i].VersionLabel, look: chosen ? G.Look.Tinted : G.Look.Soft, fontSize: 12, radius: 9f)) host.OnMotionSelected(motions[i]);
			}
			return y + (motions.Count + perRow - 1) / perRow * 40f;
		}
	}
}
