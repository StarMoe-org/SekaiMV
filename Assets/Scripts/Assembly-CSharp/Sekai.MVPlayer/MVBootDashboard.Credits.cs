using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// 借物表 (own feature): the list of sources that goes with a published video when MMD models dance in it, as text to
	/// copy or as a picture for the end of the video. The song's part comes from the game's data, the models' from their
	/// authors' own words (<see cref="Mmd.MmdCredits"/>), which the user can change.
	/// </summary>
	public partial class MVBootDashboard
	{
		private sealed class Credit
		{
			public Mmd.MmdStandIns.LibraryItem Item;
			public Mmd.MmdCredits.Source Source;
			public string Positions;
			public string Text => Item.credit ?? Source.Auto ?? string.Empty;
			public bool Empty => string.IsNullOrWhiteSpace(Text);
		}

		private sealed class CreditWords
		{
			public string Title, Song, Lyrics, Composer, Arranger, Singers, Models, Game, Others, Tool, Unknown;
		}

		private static readonly CreditWords[] CreditLanguages =
		{
			new CreditWords { Title = "借物表", Song = "音乐", Lyrics = "作词", Composer = "作曲", Arranger = "编曲", Singers = "演唱", Models = "模型", Game = "动作・镜头・舞台", Others = "・其他角色", Tool = "制作工具", Unknown = "（没有填作者）" },
			new CreditWords { Title = "お借りしたもの", Song = "楽曲", Lyrics = "作詞", Composer = "作曲", Arranger = "編曲", Singers = "歌", Models = "モデル", Game = "モーション・カメラ・ステージ", Others = "・他のキャラクター", Tool = "ツール", Unknown = "（作者未記入）" }
		};
		private static readonly string[] CreditShapes = { "文字", "图片" }, CreditLanguageNames = { "中文", "日本語" };

		private const string GameTitle = "プロジェクトセカイ カラフルステージ！ feat. 初音ミク";
		/// <summary>As at the foot of the game's own site.</summary>
		private const string GameCopyright = "© SEGA / © Colorful Palette Inc. / © Crypton Future Media, INC. www.piapro.net All rights reserved.";
		private const int CardWidth = 1920, CardHeight = 1080;

		private bool creditsOpen;
		private readonly List<Credit> credits = new List<Credit>();
		private Vector2 creditsScroll, creditsTextScroll;
		private bool creditsPicture;
		private int creditsLanguage;
		private Texture2D creditsCard;
		private string creditsCardText;
		private float creditsCardWait;
		private GUIStyle creditStyle;

		private CreditWords Words => CreditLanguages[creditsLanguage];

		private void OpenCredits()
		{
			Mmd.MmdStandIns.RefreshLibrary();
			credits.Clear();
			int count = MVDeck.SlotCount(musicId);
			for (int i = 0; i < count; i++)
			{
				Mmd.MmdStandIns.LibraryItem item = Mmd.MmdStandIns.Find(Mmd.MmdStandIns.PathFor(i));
				if (item == null || item.Trouble != null) continue;
				Credit credit = credits.Find(c => c.Item == item);
				if (credit != null) credit.Positions += $"、{i + 1}";
				else credits.Add(new Credit { Item = item, Source = Mmd.MmdCredits.Read(item), Positions = (i + 1).ToString() });
			}
			if (credits.Count == 0)
			{
				Notice("这首歌的 MMD 模型都用不了，没有可列的来源", ReSekaiToastKind.Warn);
				return;
			}
			creditsScroll = creditsTextScroll = Vector2.zero;
			creditsOpen = true;
		}

		private void CloseCredits()
		{
			creditsOpen = false;
			creditsCardText = null;
			if (creditsCard != null) Destroy(creditsCard);
			creditsCard = null;
		}

		/// <summary>The strip over the positions, there as long as a model stands on one.</summary>
		private void DrawCreditsStrip(Rect r)
		{
			G.Round(r, 14f, G.Accent(0.12f));
			var row = new G.Row(r.x + 14f, r.xMax - 6f, r.y, r.height, 8f);
			float width = G.ButtonWidth("借物表", ReSekaiIcon.File, 13, 34f, null, ReSekaiIcon.None, null, false, 14f);
			if (G.Button(row.FromRight(width, 34f), "借物表", ReSekaiIcon.File, G.Look.Panel, false, "列出模型、音乐和游戏的来源，可复制文字或存成图片", null, 13)) OpenCredits();
			G.Line(new Rect(row.X, r.y, row.Free, r.height), "发布视频时，请附上模型作者", 12, G.TextColor);
		}

		// ------------------------------------------------------------------ what the list says

		private List<(string head, List<string> lines)> CreditParts()
		{
			CreditWords t = Words;
			MasterMusicAll music = Current;
			MasterMusicVocal vocal = music.musicVocals?.FirstOrDefault(v => v.id == vocalId);
			var song = new List<string> { vocal != null ? $"{music.music.title}（{VocalCaption(vocal)}）" : music.music.title };
			// One line for one person who did it all, as most of these songs have.
			foreach (IGrouping<string, (string job, string who)> g in new[] { (t.Lyrics, music.music.lyricist), (t.Composer, music.music.composer), (t.Arranger, music.music.arranger) }
				.Select(x => (job: x.Item1, who: x.Item2)).Where(x => !string.IsNullOrWhiteSpace(x.who) && x.who != "-").GroupBy(x => x.who))
			{
				song.Add(string.Join("・", g.Select(x => x.job)) + "：" + g.Key);
			}
			string singers = vocal != null ? Singers(vocal) : string.Empty;
			if (singers.Length > 0) song.Add(t.Singers + "：" + singers);
			int positions = MVDeck.SlotCount(musicId);
			bool others = MmdCount(positions) < positions;
			return new List<(string, List<string>)>
			{
				(t.Song, song),
				(t.Models, credits.Select(c => c.Item.Title + "\n" + (c.Empty ? t.Unknown : c.Text.Trim())).ToList()),
				(t.Game + (others ? t.Others : string.Empty), new List<string> { GameTitle, GameCopyright }),
				(t.Tool, new List<string> { ReSekaiApp.Product })
			};
		}

		private string CreditText()
		{
			string models = Words.Models;
			return $"【{Words.Title}】\n" + string.Join("\n\n", CreditParts().Select(p => $"■ {p.head}\n" + string.Join(p.head == models ? "\n\n" : "\n", p.lines)));
		}

		// ------------------------------------------------------------------ the dialog

		private void DrawCredits()
		{
			Rect area = G.Area;
			float w = Mathf.Min(area.width - 24f, 1040f), h = Mathf.Min(area.height - 24f, 640f);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - h / 2f, w, h);
			G.FloatingPanel(box, 22f);
			G.Line(new Rect(box.x + 24f, box.y + 18f, w - 110f, 28f), "借物表", 18, G.TextColor, true);
			G.Line(new Rect(box.x + 24f, box.y + 47f, w - 110f, 22f), "发布视频时放进简介，或接在视频结尾", 12, G.TextDim);
			if (G.Button(new Rect(box.xMax - 24f - 44f, box.y + 22f, 44f, 44f), null, ReSekaiIcon.Close, G.Look.Panel, false, "关闭", null, 0, ReSekaiIcon.None, null, null, 22f))
			{
				CloseCredits();
				return;
			}
			float top = box.y + 84f, bottom = box.yMax - 20f, inner = w - 48f;
			float side = Mathf.Clamp(inner * 0.43f, 260f, 430f);
			DrawCreditModels(new Rect(box.x + 24f, top, inner - side - 8f, bottom - top));
			DrawCreditPreview(new Rect(box.xMax - 24f - side, top, side, bottom - top));
		}

		private void DrawCreditModels(Rect view)
		{
			const float card = 180f, gap = 10f;
			const string note = "改过的署名会记住，下次用同一个模型不用再填。歌曲和游戏的部分自动填好。";
			float width = view.width - 12f;
			float noteHeight = G.ParagraphHeight(note, 12, width);
			G.BeginScroll(34, view, ref creditsScroll, credits.Count * (card + gap) + noteHeight + 4f);
			for (int i = 0; i < credits.Count; i++) DrawCreditModel(new Rect(0f, i * (card + gap), width, card), credits[i], i);
			G.Paragraph(new Rect(0f, credits.Count * (card + gap), width, noteHeight), note, 12, G.TextDim);
			G.EndScroll();
		}

		private void DrawCreditModel(Rect r, Credit credit, int index)
		{
			G.Round(r, 14f, G.Raised);
			G.Line(new Rect(r.x + 14f, r.y + 8f, r.width - 28f, 24f), credit.Item.Title, 14, G.TextColor, true);
			G.Line(new Rect(r.x + 14f, r.y + 31f, r.width - 28f, 20f), $"{credit.Positions} 号位 · {credit.Item.FileName}", 12, G.TextDim);
			string text = CreditField(new Rect(r.x + 12f, r.y + 56f, r.width - 24f, 70f), "mmd-credit-" + index, credit.Text, credit.Empty);
			if (text != credit.Text) Mmd.MmdStandIns.SetCredit(credit.Item, text.Length == 0 && credit.Source.Auto == null ? null : text);

			var row = new G.Row(r.x + 12f, r.xMax - 12f, r.y + 134f, 36f, 6f);
			string document = credit.Source.Document != null ? $"说明文件（{credit.Source.DocumentName}）" : null, model = credit.Source.Model != null ? "模型文件自带的说明" : null;
			const string folder = "打开文件夹";
			float Width(string label) => label == null ? 0f : G.ButtonWidth(label, ReSekaiIcon.None, 12, 34f, null, ReSekaiIcon.None, null, false, 12f) + 6f;
			if (Width(document) + Width(model) + Width(folder) > r.width - 24f)
			{
				document = document != null ? "说明文件" : null;
				model = model != null ? "模型文件" : null;
			}
			if (document != null && G.Button(row.Left(Width(document) - 6f, 34f), document, ReSekaiIcon.None, credit.Text == credit.Source.Document ? G.Look.Tinted : G.Look.Panel, false,
				$"用 {credit.Source.DocumentName} 里的署名", null, 12)) UseCredit(credit, credit.Source.Document);
			if (model != null && G.Button(row.Left(Width(model) - 6f, 34f), model, ReSekaiIcon.None, credit.Text == credit.Source.Model ? G.Look.Tinted : G.Look.Panel, false,
				"用模型文件里作者写的署名", null, 12)) UseCredit(credit, credit.Source.Model);
			if (G.Button(row.Left(Width(folder) - 6f, 34f), folder, ReSekaiIcon.None, G.Look.Ghost, false, "对照模型的说明文件", null, 12)) Application.OpenURL(ReSekaiPaths.FolderUrl(Path.GetDirectoryName(credit.Item.path)));
		}

		private static void UseCredit(Credit credit, string text)
		{
			GUIUtility.keyboardControl = 0;
			Mmd.MmdStandIns.SetCredit(credit.Item, text == credit.Source.Auto ? null : text);
		}

		/// <summary>The kit's text field, for a few lines of text.</summary>
		private string CreditField(Rect r, string name, string value, bool missing)
		{
			if (creditStyle == null)
			{
				creditStyle = new GUIStyle(GUI.skin.label) { fontSize = G.TypeSize(12), wordWrap = true, richText = false, clipping = TextClipping.Clip, alignment = TextAnchor.UpperLeft, padding = new RectOffset(14, 14, 8, 6) };
			}
			foreach (GUIStyleState state in new[] { creditStyle.normal, creditStyle.hover, creditStyle.focused, creditStyle.active }) state.textColor = G.TextColor;
			bool focused = GUI.GetNameOfFocusedControl() == name;
			if (focused) ReSekaiInput.NoteTyping();
			G.Round(r, 14f, G.PanelColor);
			G.RoundOutline(r, 14f, focused || missing ? 2f : 1f, focused ? G.AccentColor : missing ? G.DangerText : G.Hairline);
			if (string.IsNullOrEmpty(value) && !focused) G.Paragraph(new Rect(r.x + 14f, r.y + 8f, r.width - 28f, r.height - 14f), "没有读到作者，请照模型的说明文件填写", 12, G.TextFaint);
			GUI.SetNextControlName(name);
			return GUI.TextArea(r, value ?? string.Empty, 400, creditStyle);
		}

		private void DrawCreditPreview(Rect r)
		{
			float languages = G.SegmentedWidth(CreditLanguageNames, 13) + 8f;
			int shape = G.Segmented(new Rect(r.x, r.y, r.width - languages - 10f, 40f), CreditShapes, creditsPicture ? 1 : 0);
			if (shape >= 0) creditsPicture = shape == 1;
			int language = G.Segmented(new Rect(r.xMax - languages, r.y, languages, 40f), CreditLanguageNames, creditsLanguage);
			if (language >= 0) creditsLanguage = language;

			Rect view = new Rect(r.x, r.y + 50f, r.width, r.height - 50f - 58f);
			G.Round(view, 14f, G.SelectedColor);
			string text = CreditText();
			if (creditsPicture)
			{
				float cw = Mathf.Min(view.width - 16f, (view.height - 16f) * CardWidth / CardHeight), ch = cw * CardHeight / CardWidth;
				Rect card = new Rect(view.center.x - cw / 2f, view.center.y - ch / 2f, cw, ch);
				if (creditsCard != null) GUI.DrawTexture(card, creditsCard, ScaleMode.StretchToFill, false);
				else G.Text(card, "正在生成图片…", 13, G.TextDim, false, TextAnchor.MiddleCenter);
			}
			else
			{
				float width = view.width - 32f - 8f, height = G.ParagraphHeight(text, 12, width);
				G.BeginScroll(35, new Rect(view.x + 16f, view.y + 8f, view.width - 20f, view.height - 16f), ref creditsTextScroll, height + 4f);
				G.Paragraph(new Rect(0f, 2f, width, height), text, 12, G.TextColor);
				G.EndScroll();
			}

			int missing = credits.Count(c => c.Empty);
			string label = creditsPicture ? "存成图片" : "复制文字";
			ReSekaiIcon icon = creditsPicture ? ReSekaiIcon.Download : ReSekaiIcon.Copy;
			float button = G.ButtonWidth(label, icon, 14, 48f, null, ReSekaiIcon.None, null, true, 18f);
			bool was = GUI.enabled;
			GUI.enabled = was && (!creditsPicture || creditsCard != null && creditsCardText == CardKey(text));
			if (G.Button(new Rect(r.xMax - button, r.yMax - 48f, button, 48f), label, icon, G.Look.Accent, false, creditsPicture ? $"{CardWidth}×{CardHeight} 的 PNG" : null, null, 14))
			{
				if (creditsPicture) SaveCreditCard();
				else
				{
					GUIUtility.systemCopyBuffer = text;
					Notice(missing > 0 ? $"已复制，但有 {missing} 个模型没填作者" : "已复制借物表", missing > 0 ? ReSekaiToastKind.Warn : ReSekaiToastKind.Success);
				}
			}
			GUI.enabled = was;
			if (missing > 0) G.Line(new Rect(r.x, r.yMax - 48f, r.width - button - 12f, 48f), $"{missing} 个模型还没有作者", 12, G.DangerText);
			else if (creditsPicture) G.Line(new Rect(r.x, r.yMax - 48f, r.width - button - 12f, 48f), $"{CardWidth}×{CardHeight}", 12, G.TextDim);
		}

		// ------------------------------------------------------------------ the picture

		private string CardKey(string text) => creditsLanguage + text;

		/// <summary>Draws the picture again shortly after the text changed (before the page is drawn: it uses the GUI itself).</summary>
		private void RenderCreditCard()
		{
			if (!creditsOpen || !creditsPicture || Event.current.type != EventType.Repaint) return;
			string key = CardKey(CreditText());
			if (key == creditsCardText) return;
			if (creditsCard != null && Time.unscaledTime < creditsCardWait) return;
			creditsCardText = key;
			creditsCardWait = Time.unscaledTime + 0.5f;
			Texture2D old = creditsCard;
			try
			{
				creditsCard = PaintCreditCard();
				if (old != null) Destroy(old);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				Notice("出错：图片没有生成：" + ex.Message, ReSekaiToastKind.Error);
			}
		}

		/// <summary>
		/// The GUI draws one unit per pixel of the active render texture but clips to the screen, so the card is drawn in
		/// tiles no larger than the screen and read back piece by piece (as SekaiSL's result card).
		/// </summary>
		private Texture2D PaintCreditCard()
		{
			int tw = Mathf.Min(CardWidth, Screen.width), th = Mathf.Min(CardHeight, Screen.height);
			var tex = new Texture2D(CardWidth, CardHeight, TextureFormat.RGB24, true) { filterMode = FilterMode.Trilinear };
			RenderTexture rt = RenderTexture.GetTemporary(tw, th, 0, RenderTextureFormat.ARGB32), before = RenderTexture.active;
			G.Begin();
			try
			{
				RenderTexture.active = rt;
				for (int y = 0; y < CardHeight; y += th)
				{
					for (int x = 0; x < CardWidth; x += tw)
					{
						int tx = Mathf.Min(x, CardWidth - tw), ty = Mathf.Min(y, CardHeight - th);
						GL.Clear(true, true, CardGround);
						GUI.matrix = Matrix4x4.Translate(new Vector3(-tx, -ty, 0f));
						DrawCreditCard();
						tex.ReadPixels(new Rect(0f, 0f, tw, th), tx, CardHeight - ty - th, false);
					}
				}
				tex.Apply(true);
				return tex;
			}
			catch
			{
				Destroy(tex);
				throw;
			}
			finally
			{
				G.End();
				RenderTexture.active = before;
				RenderTexture.ReleaseTemporary(rt);
			}
		}

		private static readonly Color CardGround = new Color32(0x17, 0x16, 0x22, 0xFF), CardInk = new Color32(0xF3, 0xF2, 0xFA, 0xFF), CardHead = new Color32(0xF8, 0xB4, 0xD2, 0xFF);

		private void DrawCreditCard()
		{
			List<(string head, List<string> lines)> parts = CreditParts();
			(string head, List<string> lines) models = parts[1];
			parts.RemoveAt(1);
			const float left = 110f, columns = 80f, column = (CardWidth - left * 2f - columns) / 2f, titleHeight = 118f;
			// As large as fits: a song with five models has a long list.
			int size = 33;
			float height;
			do
			{
				height = titleHeight + Mathf.Max(CardColumn(left, 0f, column, parts, size, false, false), CardColumn(left, 0f, column, new List<(string, List<string>)> { models }, size, true, false));
			}
			while (height > CardHeight - 120f && --size > 14);
			float y = Mathf.Max(40f, (CardHeight - height) / 2f);
			G.Text(new Rect(left, y, CardWidth - left * 2f, 80f), Words.Title, 58, CardInk, true);
			CardColumn(left, y + titleHeight, column, parts, size, false, true);
			CardColumn(left + column + columns, y + titleHeight, column, new List<(string, List<string>)> { models }, size, true, true);
		}

		/// <summary>One column of the card from <paramref name="y"/>; its height. The models have a bold name each.</summary>
		private static float CardColumn(float x, float y, float width, List<(string head, List<string> lines)> parts, int size, bool named, bool draw)
		{
			float start = y;
			void Put(string text, int s, Color color, bool bold, float after)
			{
				text = CardLines(text, s, bold, width);
				float h = G.ParagraphHeight(text, s, width, bold);
				if (draw) G.Paragraph(new Rect(x, y, width, h), text, s, color, bold);
				y += h + after;
			}
			foreach ((string head, List<string> lines) in parts)
			{
				Put(head, size + 2, CardHead, true, size * 0.25f);
				foreach (string line in lines)
				{
					int name = named ? line.IndexOf('\n') : -1;
					if (name >= 0) Put(line.Substring(0, name), size + 6, CardInk, true, 0f);
					Put(name >= 0 ? line.Substring(name + 1) : line, size, CardInk, false, named ? size * 0.8f : size * 0.15f);
				}
				y += size * 1.2f;
			}
			return y - start;
		}

		/// <summary>
		/// What stays on one line of the card: a short bracket (CC BY 4.0), the title's "feat. …", a company of the
		/// copyright line, else everything up to the next space, 、 or ・ (so no name is cut in two).
		/// </summary>
		private static readonly Regex CardPiece = new Regex(@"（[^（）]{1,24}）|feat\. \S+ ?|©[^/©]*?(?:SEGA|Inc\.|INC\.)(?: /)? ?|[^ 、・（]+[ 、・]?|.");

		/// <summary>The text with its line breaks set between those pieces; one wider than the card is left to the kit.</summary>
		private static string CardLines(string text, int size, bool bold, float width)
		{
			var result = new StringBuilder();
			foreach (string line in text.Split('\n'))
			{
				if (result.Length > 0) result.Append('\n');
				float used = 0f;
				foreach (Match piece in CardPiece.Matches(line))
				{
					float w = G.Measure(piece.Value, size, bold);
					if (used > 0f && used + w > width * 0.98f)
					{
						result.Append('\n');
						used = 0f;
					}
					result.Append(piece.Value);
					used += w;
				}
			}
			return result.ToString();
		}

		private void SaveCreditCard()
		{
			try
			{
				string title = string.Concat(Current.music.title.Split(Path.GetInvalidFileNameChars()));
				string folder = ReSekaiPaths.Pictures;
				Directory.CreateDirectory(folder);
				string path = Path.Combine(folder, $"{ReSekaiApp.Product}-{Words.Title}-{title}-{DateTime.Now:yyyyMMdd-HHmmss}.png");
				File.WriteAllBytes(path, creditsCard.EncodeToPNG());
				Notice("图片已存到 " + folder, ReSekaiToastKind.Success);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				Notice("出错：图片没有存上：" + ex.Message, ReSekaiToastKind.Error);
			}
		}
	}
}
