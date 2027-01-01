using System;
using System.Collections.Generic;
using UnityEngine;
using G = global::ReSekai.ReSekaiGui;
using Look = global::ReSekai.ReSekaiGui.Look;
using PadControl = ReSekai.ReSekaiGamepad.Control;

namespace ReSekai
{
	/// <summary>
	/// The player's settings, drawn by one piece of code in two places: as cards on the start frame's settings page (no
	/// player needed: the saved watching quality, frame rate, HDR, volume, spatial audio, gamepad mapping, keyboard
	/// shortcuts) and in the player's 设置 drawer (the same on three tabs, plus what needs the running player: the picture
	/// size in use and 观看分辨率). The 录制 drawer draws the recording quality with the same code.
	/// Everything is laid out in fixed-height strips (<see cref="Form.Take"/>): the page takes them from its card
	/// (ReSekaiLauncher.Sheet), the drawer from GUILayout, so both look and behave the same. The pref keys and the remote
	/// control's quality schema are those of ReSekaiRenderQuality, ReSekaiAudio, ReSekaiSpatialAudio and ReSekaiGamepad.
	/// </summary>
	public static class ReSekaiPlayerSettings
	{
		// ------------------------------------------------------------------ the drawing surface

		/// <summary>
		/// Where the settings are drawn: a card column of the settings page, or the drawer's scrolling GUILayout area. All
		/// controls take a full-width strip of a known height (computed from <see cref="Width"/>, never from the strip: in
		/// GUILayout's layout pass it is a placeholder). What hangs under a control (rows a switch reveals) is decided from
		/// the state before the control is drawn, so the layout pass and the event after it ask for the same strips.
		/// </summary>
		public sealed class Form
		{
			private ReSekaiLauncher.Sheet sheet;
			private float width;

			/// <summary>The running player in the drawer; null on the settings page.</summary>
			public IReSekaiPlayer Player { get; private set; }
			/// <summary>Watching cannot keep the chosen frame rate (the drawer measures it); false on the page.</summary>
			public bool RateWarning;
			/// <summary>Frames a second measured while watching, for the warning's text.</summary>
			public float MeasuredRate;

			public bool OnPage => sheet != null;

			/// <summary>Width of a strip.</summary>
			public float Width => sheet != null ? sheet.Width : width;

			internal void Reset(ReSekaiLauncher.Sheet onPage, float drawerWidth, IReSekaiPlayer player, Action<string, ReSekaiToastKind> say)
			{
				sheet = onPage;
				width = drawerWidth;
				Player = player;
				RateWarning = false;
				MeasuredRate = 0f;
				ReSekaiPlayerSettings.say = say;
				ApplyPendingToggles();
			}

			/// <summary>A full-width strip of this height, then a gap.</summary>
			public Rect Take(float height, float gapAfter = 10f)
			{
				if (sheet != null) return sheet.Take(height, gapAfter);
				Rect r = GUILayoutUtility.GetRect(10f, height, GUIStyle.none, GUILayout.ExpandWidth(true), GUILayout.Height(height));
				if (gapAfter > 0f) GUILayout.Space(gapAfter);
				return r;
			}

			/// <summary>A card on the page, after a section heading when given; nothing in the drawer, whose tabs do that.</summary>
			public void BeginCard(string key, string title, string section = null)
			{
				if (sheet == null) return;
				if (section != null) sheet.Section(section);
				sheet.Begin(key, title);
			}

			public void EndCard()
			{
				if (sheet != null) sheet.End();
				else GUILayout.Space(4f);
			}

			/// <summary>A heading within a card or a tab; <paramref name="ruled"/> puts a hairline above it.</summary>
			public void Heading(string title, bool ruled = false)
			{
				if (ruled) G.Fill(Take(1f, 12f), G.Hairline);
				G.Title(Take(24f, 10f), title, 14);
			}

			/// <summary>A small dim label over a control, with an optional value at its right end.</summary>
			public void Label(string text, string value = null)
			{
				Rect r = Take(20f, 6f);
				ReSekaiFont face = value != null ? G.FaceFor(value) : ReSekaiFont.Mono;
				float valueWidth = value != null ? G.Measure(value, 12, false, face) + 4f : 0f;
				G.Line(new Rect(r.x, r.y, r.width - valueWidth - (value != null ? 8f : 0f), r.height), text, 12, G.TextDim);
				if (value != null) G.Text(new Rect(r.xMax - valueWidth, r.y, valueWidth, r.height), value, 12, G.TextColor, false, TextAnchor.MiddleRight, false, face);
			}

			/// <summary>Wrapped small text. Callers keep it non-empty whenever they draw it, so the strip count stays the same.</summary>
			public void Note(string text, Color? color = null, float gapAfter = 10f)
			{
				if (string.IsNullOrEmpty(text)) text = " ";
				float h = Mathf.Max(18f, G.ParagraphHeight(text, 12, Width));
				G.Paragraph(Take(h, gapAfter), text, 12, color ?? G.TextFaint);
			}

			/// <summary>
			/// One short line with a 说明 button at its right end; the button opens <paramref name="details"/> under it (收起
			/// closes them). Long explanations stay out of the way until asked for.
			/// </summary>
			public void Explain(string brief, string details, Color? color = null)
			{
				string id = "explain\u0001" + brief;
				bool open = Opened(id);
				// One label in both states (the button keeps the pad's ring); tinted while open.
				const string label = "说明";
				float bw = G.ButtonWidth(label, ReSekaiIcon.None, 13, 32f, null, ReSekaiIcon.None, null, false, 12f);
				Rect row = Take(32f, open ? 4f : 10f);
				Rect text = new Rect(row.x, row.y, row.width - bw - 8f, row.height);
				G.Line(text, brief, 12, color ?? G.TextFaint);
				if (Event.current.type == EventType.Repaint && G.Fit(brief, text.width, 12) != brief && G.Hover(text)) G.SetTip(brief);
				if (G.Button(new Rect(row.xMax - bw, row.y, bw, row.height), label, ReSekaiIcon.None, open ? Look.Tinted : Look.Ghost, false, open ? "收起说明" : "展开说明", null, 13)) Toggle(id);
				if (open) Note(details, G.TextFaint);
			}

			/// <summary>One of several, side by side (the kit's one selected look). Returns the index clicked, or -1.</summary>
			public int Choice(string[] labels, int selected, string[] tips = null, int dangerIndex = -1)
			{
				return G.Segmented(Take(44f, 10f), labels, selected, labels.Length > 4 ? 12 : 13, dangerIndex, tips, true);
			}

			/// <summary>Label and value over a slider.</summary>
			public float Slider(string label, string valueText, float value, float min, float max)
			{
				Label(label, valueText);
				return G.Slider(Take(30f, 10f), value, min, max);
			}

			/// <summary>A switch with its label (and a one-line note) on a raised strip; the whole strip toggles it.</summary>
			public bool Switch(string label, bool on, string note = null)
			{
				float h = note != null ? G.SwitchRowHeight : 48f;
				Rect r = Take(h, 8f);
				bool clicked = G.Click(r, ("ReSekaiSettingSwitch" + label).GetHashCode(), out bool hover, out bool down);
				if (clicked) on = !on;
				if (Event.current.type != EventType.Repaint) return on;
				bool focused = G.LastControlFocused;
				G.Round(r, 14f, down ? G.SelectedColor : hover ? Color.Lerp(G.Raised, G.SelectedColor, 0.5f) : G.Raised);
				float textW = r.width - 14f - 68f;
				bool cut = G.Measure(label, 14) > textW || (note != null && G.Measure(note, 12) > textW);
				if (cut)
				{
					string tip = note != null ? label + "\n" + note : label;
					if (hover) G.SetTip(tip);
					else if (focused) G.SetFocusTip(tip);
				}
				if (note == null)
				{
					G.Line(new Rect(r.x + 14f, r.y, textW, r.height), label, 14, G.TextColor);
				}
				else
				{
					G.Line(new Rect(r.x + 14f, r.y + 6f, textW, 24f), label, 14, G.TextColor);
					G.Line(new Rect(r.x + 14f, r.y + 30f, textW, 20f), note, 12, G.TextFaint);
				}
				G.DrawSwitch(new Rect(r.xMax - 12f - 44f, r.center.y - 13f, 44f, 26f), on);
				return on;
			}

			public bool Button(string text, ReSekaiIcon icon = ReSekaiIcon.None, Look look = Look.Panel, string tip = null)
			{
				return G.Button(Take(G.LargeControlHeight, 10f), text, icon, look, false, tip, null, 13);
			}

			/// <summary>
			/// A row that shows or hides a group of settings under it, with a chevron; true while open (as of the last
			/// layout pass). Opening applies from the next layout pass.
			/// </summary>
			public bool Expander(string id, string label)
			{
				bool open = Opened(id);
				Rect r = Take(40f, open ? 12f : 10f);
				// One label in both states (the button keeps the pad's ring); the chevron says which.
				if (G.Button(r, label, ReSekaiIcon.None, Look.Line, false, open ? "收起" : "展开", null, 13, open ? ReSekaiIcon.ChevronUp : ReSekaiIcon.ChevronDown)) Toggle(id);
				return open;
			}
		}

		// Open explanations and groups, shared by the page and the drawer; changes wait for the next layout pass.
		private static readonly HashSet<string> opened = new HashSet<string>();
		private static readonly List<string> pendingToggles = new List<string>();

		/// <summary>Every group and explanation open (for pictures: a test probe sets it; never saved).</summary>
		public static bool ExpandAll;

		private static bool Opened(string id) => ExpandAll || opened.Contains(id);

		private static void Toggle(string id)
		{
			if (!pendingToggles.Contains(id)) pendingToggles.Add(id);
		}

		private static void ApplyPendingToggles()
		{
			if (pendingToggles.Count == 0 || Event.current == null || Event.current.type != EventType.Layout) return;
			foreach (string id in pendingToggles)
			{
				if (!opened.Remove(id)) opened.Add(id);
			}
			pendingToggles.Clear();
		}

		private static readonly Form pageForm = new Form();
		private static readonly Form drawerForm = new Form();
		private static Action<string, ReSekaiToastKind> say;
		private static readonly Action<string, ReSekaiToastKind> pageSay = (text, kind) =>
		{
			ReSekaiLauncher launcher = ReSekaiLauncher.Shown;
			if (launcher != null) launcher.Say(text, kind);
		};

		private static void Say(string text, ReSekaiToastKind kind = ReSekaiToastKind.Info) => say?.Invoke(text, kind);

		// ------------------------------------------------------------------ entry points

		/// <summary>
		/// The player's cards on the settings page (ReSekaiLauncher host.LeftCards): 画质与帧率 under the page's 显示, then
		/// 声音 and 操作 (手柄与键盘), each under its own section heading. Works with no MV loaded: it shows and saves the
		/// watching profile, which the next MV starts with.
		/// </summary>
		public static void DrawSettingsPageCards(ReSekaiLauncher.Sheet s)
		{
			Form f = pageForm;
			f.Reset(s, 0f, ReSekaiPlayer.Current, pageSay);
			DrawQualityCard(f);
			DrawSoundCard(f, "声音");
			DrawControlsCard(f, "操作");
			Tick();
		}

		/// <summary>The tabs of the player's 设置 drawer.</summary>
		public static readonly string[] TabLabels = { "画质", "声音", "操作" };

		/// <summary>
		/// One tab of the player's 设置 drawer, inside its GUILayout scroll area <paramref name="width"/> wide: the settings
		/// page's card, with what needs the running player added.
		/// </summary>
		public static void DrawSettingsDrawer(float width, IReSekaiPlayer player, int tab, bool rateWarning, float measuredRate, Action<string, ReSekaiToastKind> toast)
		{
			Form f = drawerForm;
			f.Reset(null, width, player, toast);
			f.RateWarning = rateWarning;
			f.MeasuredRate = measuredRate;
			if (tab == 0) DrawQualityCard(f);
			else if (tab == 1) DrawSoundCard(f, null);
			else DrawControlsCard(f, null);
		}

		/// <summary>
		/// The 录制 drawer's 画质 tab: the recording profile, with the same controls as the watching one, and for an MP4 the
		/// encoder.
		/// </summary>
		public static void DrawRecordQuality(float width, IReSekaiPlayer player, Action<string, ReSekaiToastKind> toast)
		{
			Form f = drawerForm;
			f.Reset(null, width, player, toast);
			if (player == null) return;
			ReSekaiQualityProfile q = ReSekaiRenderQuality.Record;
			string before = JsonUtility.ToJson(q);
			DrawProfile(f, true);
			DrawAdvanced(f, true);
			if (player.Recorder.Mode == ReSekaiOfflineRecorder.OutputMode.Video) DrawEncoder(f, q);
			if (JsonUtility.ToJson(q) != before) QualityChanged(f, true);
		}

		/// <summary>Whether a PNG sequence is recorded with 16 bits a channel: of the recording's profile, chosen beside the format.</summary>
		public static bool RecordPng16
		{
			get => ReSekaiRenderQuality.Record.png16;
			set
			{
				ReSekaiRenderQuality.Record.png16 = value;
				SaveSoon();
			}
		}

		// ------------------------------------------------------------------ saving, gamepad capture (once a frame)

		private static float saveAt = -1f;
		private static int tickFrame = -1;
		private static bool quitHooked;

		/// <summary>
		/// Once a frame (the HUD's Update, the settings page's drawing): writes a changed quality profile once the drag is
		/// over, and takes the gamepad control being chosen for a role.
		/// </summary>
		public static void Tick()
		{
			if (tickFrame == Time.frameCount) return;
			tickFrame = Time.frameCount;
			if (saveAt > 0f && Time.unscaledTime >= saveAt && !Input.GetMouseButton(0)) Flush();
			TickCapture();
		}

		/// <summary>Writes a pending quality change now (the HUD going away, the app quitting).</summary>
		public static void Flush()
		{
			if (saveAt <= 0f) return;
			saveAt = -1f;
			ReSekaiRenderQuality.Save();
		}

		private static void QualityChanged(Form f, bool forRecording)
		{
			SaveSoon();
			IReSekaiPlayer p = f.Player;
			if (!forRecording && p != null && !p.IsRecorderBusy) p.ApplyQuality(ReSekaiRenderQuality.Preview);
		}

		private static void SaveSoon()
		{
			saveAt = Time.unscaledTime + 1f;
			if (quitHooked) return;
			quitHooked = true;
			Application.quitting += Flush;
		}

		private static int captureRole = -1;
		private static int captureFrame;
		private static float captureUntil;
		private static int padRowsFrame = -10;

		/// <summary>A gamepad role is waiting for the control the user presses for it (ReSekaiGamepad.Capturing meanwhile).</summary>
		public static bool Capturing => captureRole >= 0;

		/// <summary>
		/// Back (Esc, Android back) while a role waits for its control: cancels that and returns true, so the caller goes
		/// no further back. The pad's own buttons are taken by the capture itself.
		/// </summary>
		public static bool TakeBack()
		{
			if (captureRole < 0) return false;
			CancelCapture("已取消");
			return true;
		}

		public static void CancelCapture(string message = null)
		{
			if (captureRole < 0) return;
			captureRole = -1;
			ReSekaiGamepad.Capturing = false;
			if (message != null) Say(message);
		}

		private static void StartCapture(int role)
		{
			captureRole = role;
			captureFrame = Time.frameCount;
			captureUntil = Time.unscaledTime + 6f;
			padRowsFrame = Time.frameCount;
			ReSekaiGamepad.Capturing = true;
		}

		/// <summary>The next control pressed goes to the role (the one that had it takes the role's old control); 6 s, Esc or leaving the rows cancel.</summary>
		private static void TickCapture()
		{
			if (captureRole < 0) return;
			if (Time.frameCount - padRowsFrame > 3)
			{
				CancelCapture();
				return;
			}
			if (Time.frameCount <= captureFrame) return;   // the press that started it
			if (!ReSekaiGamepad.Connected)
			{
				CancelCapture("手柄已断开，已取消");
				return;
			}
			if (Time.unscaledTime > captureUntil)
			{
				CancelCapture("未按下按键，已取消");
				return;
			}
			if (!ReSekaiGamepad.TryCapture(out PadControl control)) return;
			var role = (ReSekaiGamepad.Button)captureRole;
			captureRole = -1;
			ReSekaiGamepad.Capturing = false;
			int other = ReSekaiGamepad.Assign(role, control);
			string name = ReSekaiGamepad.ControlName(control);
			Say(other >= 0
				? $"「{RoleBase[(int)role]}」改为 {name}，「{RoleBase[other]}」换到 {ReSekaiGamepad.Name((ReSekaiGamepad.Button)other)}"
				: $"「{RoleBase[(int)role]}」：{name}", ReSekaiToastKind.Success);
			ReSekaiGamepad.Pulse();
		}

		// ------------------------------------------------------------------ 画质与帧率

		private static readonly string[] SuperSampleLabels = { "关", "1.5×", "2×", "3×", "4×" };
		private static readonly string[] AnisoLabels = { "关", "2×", "4×", "8×", "16×" };
		private static readonly int[] AnisoValues = { 0, 2, 4, 8, 16 };
		private static readonly string[] HdrPeakLabels = { "400", "600", "1000" };
		private static readonly string[] CodecLabels = { "H.264", "H.265", ReSekaiRenderQuality.AppleEncoder ? "H.265 硬件" : "H.265 显卡" };
		/// <summary>The text field on 录制 › 画质.</summary>
		public const string EncoderArgsField = "rs-encoder-args";
		private static readonly string[] EncoderPresetLabels = { "快", "中", "慢", "最慢" };

		private static void DrawQualityCard(Form f)
		{
			f.BeginCard("rs-player-quality", "画质与帧率");
			DrawProfile(f, false);
			DrawFrameRate(f);
			if (f.Player != null) DrawView(f);
			DrawAdvanced(f, false);
			DrawHdrDisplay(f);
			f.EndCard();
		}

		/// <summary>The preset of a quality profile and what it comes to. A change is saved a second after the drag ends; watching applies it at once.</summary>
		private static void DrawProfile(Form f, bool forRecording)
		{
			IReSekaiPlayer p = f.Player;
			ReSekaiQualityProfile q = forRecording ? ReSekaiRenderQuality.Record : ReSekaiRenderQuality.Preview;
			string before = JsonUtility.ToJson(q);
			bool film = p != null && p.ShowsFilm();
			// Decided before the controls, so a change does not add or drop a line within this event.
			string cut = !forRecording && p != null ? WatchingCut(q, p.CurrentOutputSize) : null;

			bool encoderHidden = forRecording && p != null && p.Recorder.Mode != ReSekaiOfflineRecorder.OutputMode.Video;
			int match = MatchingPreset(q, forRecording, encoderHidden, before);
			f.Label("画质预设", match < 0 ? "自定义" : null);
			int pick = f.Choice(ReSekaiRenderQuality.PresetLabels, match);
			if (pick >= 0) ApplyPreset(q, pick, forRecording, encoderHidden);
			f.Note(p != null ? InUse(p, q, forRecording) : "仅用于观看，下次播放时生效", G.TextDim);
			if (cut != null) f.Note(cut, G.WarnColor);
			if (film) f.Note("当前播放的是影像，画质选项不生效");
			if (JsonUtility.ToJson(q) != before) QualityChanged(f, forRecording);
		}

		/// <summary>Why watching does not get the chosen supersampling, or null.</summary>
		private static string WatchingCut(ReSekaiQualityProfile q, Vector2Int size)
		{
			if (size.x < 16 || size.y < 16) return null;
			float fits = ReSekaiRenderQuality.EffectiveScale(q, size.x, size.y);
			return fits + 0.01f < q.superSample ? $"显存不足，观看时已降至 {fits:0.##}×，录制不受影响" : null;
		}

		/// <summary>Behind 高级画质选项: supersampling, anisotropic filtering, SMAA, dithering, model detail, bloom, the stage screens.</summary>
		private static void DrawAdvanced(Form f, bool forRecording)
		{
			// Open as of the last layout pass (a click opens it from the next one).
			if (!f.Expander(forRecording ? "record-advanced" : "watch-advanced", "高级画质选项")) return;
			IReSekaiPlayer p = f.Player;
			ReSekaiQualityProfile q = forRecording ? ReSekaiRenderQuality.Record : ReSekaiRenderQuality.Preview;
			string before = JsonUtility.ToJson(q);
			// How a recording that the memory cannot hold in one go is made. Before the controls, as above.
			int grid = forRecording ? ReSekaiRenderQuality.JitterGrid(q, p.Recorder.Width, p.Recorder.Height, out _) : 1;

			f.Label("超采样");
			int pick = f.Choice(SuperSampleLabels, Array.FindIndex(ReSekaiRenderQuality.SuperSampleSteps, v => Mathf.Abs(v - q.superSample) < 0.01f));
			if (pick >= 0) q.superSample = ReSekaiRenderQuality.SuperSampleSteps[pick];
			if (grid > 1) f.Note($"显存不足以单次渲染，将分 {grid * grid} 次合成，画质不变", G.WarnColor);

			f.Label("各向异性过滤");
			pick = f.Choice(AnisoLabels, Array.IndexOf(AnisoValues, q.aniso));
			if (pick >= 0) q.aniso = AnisoValues[pick];

			q.smaa = f.Switch("SMAA 抗锯齿", q.smaa);
			if (ReSekaiPlayerApp.OffersTaa)
			{
				q.taa = f.Switch("TAA 抗锯齿（实验性）", q.taa, "替代 SMAA，快速运动处可能出现拖影");
			}
			q.dither = f.Switch("抑制色带", q.dither);
			q.lodBias = Mathf.Round(f.Slider("模型细节", q.lodBias.ToString("0.0") + (q.lodBias < 0.35f ? "（原版）" : string.Empty), q.lodBias, 0.3f, 8f) * 10f) / 10f;
			q.bloom = Mathf.Round(f.Slider("泛光强度", q.bloom.ToString("0.00") + "×", q.bloom, 0f, 3f) * 20f) / 20f;
			if (ReSekaiRenderQuality.MonitorLabels.Length >= 2)
			{
				f.Label("舞台大屏清晰度");
				pick = f.Choice(ReSekaiRenderQuality.MonitorLabels, q.monitor);
				if (pick >= 0) q.monitor = pick;
			}
			if (JsonUtility.ToJson(q) != before) QualityChanged(f, forRecording);
		}

		/// <summary>
		/// Recording an MP4: the dynamic range, the encoder and its quality; the rest behind 高级编码选项. What the chosen
		/// range or encoder does not use is left out. Everything is decided from the state before the controls are drawn.
		/// </summary>
		private static void DrawEncoder(Form f, ReSekaiQualityProfile q)
		{
			IReSekaiPlayer p = f.Player;
			string argsProblem = ReSekaiEncoderArgs.Problem(q.encoderArgs);
			string encoderProblem = ReSekaiOfflineRecorder.EncoderUnavailableReason(q);
			// Said under its own field, or with no ffmpeg at all under the start button.
			if (encoderProblem == argsProblem || !p.Recorder.CanEncodeVideo) encoderProblem = null;
			string[] hdrLabels = ReSekaiRenderQuality.HdrLabels;
			bool hdrVideo = q.hdr > 0 && hdrLabels.Length > 1;
			// 杜比视界 is made by the system's own encoder, HDR10 and HLG by x265 with its fixed format.
			bool systemEncoder = hdrVideo && q.hdr >= 3;
			// Apple's chip knows no speeds.
			bool speeds = hdrVideo || q.codec != 2 || !ReSekaiRenderQuality.AppleEncoder;
			bool slow = !systemEncoder && (hdrVideo || q.codec == 1) && p.Recorder.Height >= 2160 && q.encoderPreset >= 2;

			f.Heading("视频编码", true);
			int pick;
			if (hdrLabels.Length > 1)
			{
				f.Label("动态范围");
				pick = f.Choice(hdrLabels, Mathf.Clamp(q.hdr, 0, hdrLabels.Length - 1));
				if (pick >= 0) q.hdr = pick;
			}
			if (hdrVideo)
			{
				if (systemEncoder) f.Note("不支持杜比视界的设备将按 HLG 播放");
				f.Label("高光峰值（尼特）");
				pick = f.Choice(HdrPeakLabels, Array.IndexOf(ReSekaiRenderQuality.HdrPeakValues, ReSekaiRenderQuality.HdrPeakOf(q)));
				if (pick >= 0) q.hdrPeak = ReSekaiRenderQuality.HdrPeakValues[pick];
				DrawHdrBloom(f, q);
			}
			else
			{
				f.Label("编码器");
				pick = f.Choice(CodecLabels, q.codec);
				if (pick >= 0) q.codec = pick;
			}
			if (encoderProblem != null) f.Note(encoderProblem, G.WarnColor);
			q.crf = Mathf.RoundToInt(f.Slider("CRF（越小画质越高）", q.crf.ToString(), q.crf, 0f, 30f));
			if (slow) f.Note("4K 及以上使用慢速编码时，单帧可能耗时数秒至二十秒", G.WarnColor);
			if (systemEncoder) return;
			if (!f.Expander("record-encoder", "高级编码选项"))
			{
				if (argsProblem != null) f.Note("附加编码参数：" + argsProblem, G.WarnColor);
				return;
			}
			if (speeds)
			{
				f.Label("编码速度");
				pick = f.Choice(EncoderPresetLabels, q.encoderPreset);
				if (pick >= 0) q.encoderPreset = pick;
			}
			if (!hdrVideo)
			{
				q.tenBit = f.Switch("10 位色深", q.tenBit, "部分旧版剪辑软件无法打开");
				q.chroma444 = f.Switch("4:4:4 色度采样", q.chroma444, "兼容性较低");
			}
			f.Label("附加编码参数（ffmpeg，可选）");
			q.encoderArgs = G.TextField(f.Take(40f, 6f), EncoderArgsField, q.encoderArgs ?? string.Empty, ReSekaiEncoderArgs.MaxLength, "-maxrate 40M -bufsize 80M", ReSekaiIcon.None, ReSekaiFont.Mono, true, TextAnchor.MiddleLeft, 12);
			f.Note(argsProblem ?? "同名参数以此处为准，仅支持编码器选项", argsProblem != null ? G.WarnColor : G.TextFaint);
		}

		/// <summary>The glow under HDR, as a share of 泛光强度: the game's glow lies on the parts HDR lifts most and would spread into a haze.</summary>
		private static void DrawHdrBloom(Form f, ReSekaiQualityProfile q)
		{
			float value = Mathf.Clamp(q.hdrBloom, 0f, 2f);
			q.hdrBloom = Mathf.Round(f.Slider("HDR 泛光强度", value.ToString("0.00") + "×", value, 0f, 2f) * 20f) / 20f;
		}

		/// <summary>The size rendered and shown now, or of a recording.</summary>
		private static string InUse(IReSekaiPlayer p, ReSekaiQualityProfile q, bool forRecording)
		{
			if (forRecording)
			{
				ReSekaiOfflineRecorder rec = p.Recorder;
				int grid = ReSekaiRenderQuality.JitterGrid(q, rec.Width, rec.Height, out float scale);
				string passes = grid > 1 ? $"（分 {grid * grid} 次合成）" : string.Empty;
				return $"渲染 {Mathf.RoundToInt(rec.Width * scale * grid)}×{Mathf.RoundToInt(rec.Height * scale * grid)}{passes} · 输出 {rec.Width}×{rec.Height}";
			}
			Vector2Int size = p.CurrentOutputSize;
			Vector2Int render = p.RenderSize;
			return $"渲染 {render.x}×{render.y} · 输出 {size.x}×{size.y}";
		}

		private static string presetJson;
		private static bool presetForRecording, presetEncoderHidden;
		private static int presetMatch = -1;

		/// <summary>The preset the profile equals (apart from what a preset leaves alone), or -1: the preset row shows which one is in use.</summary>
		private static int MatchingPreset(ReSekaiQualityProfile q, bool forRecording, bool encoderHidden, string json)
		{
			if (json == presetJson && forRecording == presetForRecording && encoderHidden == presetEncoderHidden) return presetMatch;
			presetJson = json;
			presetForRecording = forRecording;
			presetEncoderHidden = encoderHidden;
			presetMatch = -1;
			for (int i = 0; i < ReSekaiRenderQuality.PresetLabels.Length; i++)
			{
				ReSekaiQualityProfile preset = ReSekaiRenderQuality.Preset(i, forRecording);
				KeepOwn(preset, q, encoderHidden);
				if (JsonUtility.ToJson(preset) == json)
				{
					presetMatch = i;
					break;
				}
			}
			return presetMatch;
		}

		/// <summary>A preset is about the picture: the frame rate, the HDR choices and the kind of PNG stay.</summary>
		private static void ApplyPreset(ReSekaiQualityProfile q, int index, bool forRecording, bool encoderHidden)
		{
			ReSekaiQualityProfile own = q.Clone();
			JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(ReSekaiRenderQuality.Preset(index, forRecording)), q);
			KeepOwn(q, own, encoderHidden);
		}

		private static void KeepOwn(ReSekaiQualityProfile into, ReSekaiQualityProfile from, bool encoderHidden)
		{
			into.frameRate = from.frameRate;
			into.hdrDisplay = from.hdrDisplay;
			into.hdr = from.hdr;
			into.hdrPeak = from.hdrPeak;
			into.hdrBloom = from.hdrBloom;
			into.encoderArgs = from.encoderArgs;
			into.png16 = from.png16;
			// With a picture sequence the encoder's rows are not shown: a preset neither changes them unseen nor differs by them.
			if (!encoderHidden) return;
			into.codec = from.codec;
			into.crf = from.crf;
			into.encoderPreset = from.encoderPreset;
			into.tenBit = from.tenBit;
			into.chroma444 = from.chroma444;
		}

		private static double ratesHz = -1.0;
		private static List<int> rates;
		private static string[] rateLabels;

		/// <summary>ReSekaiClock.FrameRateChoices with labels, built again only when the display's rate changes.</summary>
		private static List<int> FrameRates()
		{
			double hz = ReSekaiClock.DisplayHz;
			if (rates != null && Math.Abs(hz - ratesHz) < 0.01) return rates;
			ratesHz = hz;
			rates = ReSekaiClock.FrameRateChoices();
			rateLabels = new string[rates.Count];
			for (int i = 0; i < rates.Count; i++) rateLabels[i] = rates[i] == 0 ? "60 原版" : rates[i] == ReSekaiClock.MatchDisplay ? "跟随显示器" : rates[i].ToString();
			return rates;
		}

		/// <summary>Frame rate while watching: 30, the game's 60, 120 where the display can show it, the display's own.</summary>
		private static void DrawFrameRate(Form f)
		{
			ReSekaiQualityProfile q = ReSekaiRenderQuality.Preview;
			List<int> choices = FrameRates();
			string before = JsonUtility.ToJson(q);
			int choice = ReSekaiClock.FrameRateChoice(q.frameRate);
			int shown = ReSekaiClock.EffectiveRate(q.frameRate);
			bool warn = f.RateWarning;
			f.Label("帧率", $"{(Application.isMobilePlatform ? "屏幕" : "显示器")} {ReSekaiClock.DisplayHz:0.#} Hz");
			int pick = f.Choice(rateLabels, choices.IndexOf(choice));
			if (pick >= 0) q.frameRate = choices[pick];
			int rate = shown == 0 ? ReSekaiClock.SimulationFps : shown;
			if (warn) f.Note($"当前约 {f.MeasuredRate:0} 帧/秒，低于所选帧率，建议降低帧率或超采样", G.WarnColor);
			else if (ReSekaiClock.SyncDivisor(rate) <= 0 && !ReSekaiClock.DividesDisplay(rate)) f.Note("刷新率不是该帧率的整数倍，画面间隔不均匀");
			if (JsonUtility.ToJson(q) != before) QualityChanged(f, false);
		}

		/// <summary>The display in HDR mode while watching, where the display and the build can do it.</summary>
		private static void DrawHdrDisplay(Form f)
		{
			if (!ReSekaiHdrDisplay.Available) return;
			ReSekaiQualityProfile q = ReSekaiRenderQuality.Preview;
			string before = JsonUtility.ToJson(q);
			bool on = q.hdrDisplay;
			q.hdrDisplay = f.Switch("HDR 显示（实验性）", q.hdrDisplay, "画面延迟增加 1 帧");
			if (on)
			{
				f.Label("高光峰值（尼特）");
				int pick = f.Choice(HdrPeakLabels, Array.IndexOf(ReSekaiRenderQuality.HdrPeakValues, ReSekaiRenderQuality.HdrPeakOf(q)));
				if (pick >= 0) q.hdrPeak = ReSekaiRenderQuality.HdrPeakValues[pick];
				DrawHdrBloom(f, q);
			}
			if (JsonUtility.ToJson(q) != before) QualityChanged(f, false);
		}

		private static string[] displayLabels;
		private static int[] displayHeights;

		/// <summary>The drawer only: the size of the picture while watching.</summary>
		private static void DrawView(Form f)
		{
			IReSekaiPlayer p = f.Player;
			if (displayLabels == null)
			{
				var labels = new List<string> { "跟随窗口" };
				var heights = new List<int> { 0 };
				if (Application.isMobilePlatform) { labels.Add("540p"); heights.Add(540); }
				labels.Add("720p"); heights.Add(720);
				labels.Add("1080p"); heights.Add(1080);
				if (!Application.isMobilePlatform) { labels.Add("1440p"); heights.Add(1440); }
				displayLabels = labels.ToArray();
				displayHeights = heights.ToArray();
			}
			f.Label("观看分辨率");
			int pick = f.Choice(displayLabels, Array.IndexOf(displayHeights, p.DisplayHeight));
			if (pick >= 0) p.DisplayHeight = displayHeights[pick];
		}

		/// <summary>
		/// Why MSAA comes down at this size, ending in "<paramref name="lowered"/> n×", or null when it does not. Above the
		/// card's own limit (Apple's chips stop at 4×: 8× is drawn as 4×) it is the card, not its memory; only a cut below
		/// that limit is the memory.
		/// </summary>
		internal static string MsaaLowered(ReSekaiQualityProfile q, int width, int height, string lowered)
		{
			// MSAA is gone (ReSekaiQualityProfile.msaa): nothing is ever lowered, whatever an old profile still holds.
			int wanted = 1;
			int msaa = ReSekaiRenderQuality.EffectiveMsaa(q, width, height);
			if (msaa >= wanted) return null;
			string to = msaa > 1 ? msaa + "×" : "关";
			int card = Mathf.Min(wanted, ReSekaiRenderQuality.MaxMsaa);
			if (msaa >= card) return $"这块显卡最高支持 MSAA {card}×，{lowered} {to}";
			if (card < wanted) return $"这块显卡最高支持 MSAA {card}×，显卡内存也不够 {card}×，{lowered} {to}";
			return $"显卡内存不够 MSAA {wanted}×，{lowered} {to}";
		}

		// ------------------------------------------------------------------ 声音

		private static int headStatusFrame = -1;
		private static string headStatus;
		private static bool headRefused;

		private static void DrawSoundCard(Form f, string section)
		{
			f.BeginCard("rs-player-sound", "声音", section);
			float volume = ReSekaiAudio.Volume;
			float picked = f.Slider("音量", $"{volume * 100f:F0}%", volume, 0f, 1f);
			if (!Mathf.Approximately(picked, volume)) ReSekaiAudio.Volume = picked;
			if (ReSekaiSpatialAudio.Supported) DrawSpatialAudio(f);
			f.EndCard();
		}

		/// <summary>Headphone spatial audio: the song's two channels as two speakers in front, or on the stage as heard from the free camera.</summary>
		private static void DrawSpatialAudio(Form f)
		{
			ReSekaiSpatialAudio.Mode mode = ReSekaiSpatialAudio.Current;
			// The system's answer comes in on its own: read once a frame, so the layout pass and the event agree.
			if (headStatusFrame != Time.frameCount)
			{
				headStatusFrame = Time.frameCount;
				headStatus = ReSekaiSpatialAudio.HeadTrackingStatus(out headRefused);
			}
			string status = headStatus;
			f.Label("空间音频（耳机）");
			int pick = f.Choice(ReSekaiSpatialAudio.Labels, (int)mode);
			if (pick >= 0 && pick != (int)mode) ReSekaiSpatialAudio.Set((ReSekaiSpatialAudio.Mode)pick, ReSekaiSpatialAudio.HeadTracking);
			if (mode == ReSekaiSpatialAudio.Mode.Off) return;
			bool head = f.Switch("头部追踪（AirPods，实验性）", ReSekaiSpatialAudio.HeadTracking, "每次启动需重新开启");
			if (head != ReSekaiSpatialAudio.HeadTracking) ReSekaiSpatialAudio.Set(mode, head);
			if (status != null) f.Note(status, headRefused ? G.WarnColor : (Color?)null);
			f.Note("仅影响收听，不影响录制");
		}

		// ------------------------------------------------------------------ 手柄与键盘

		/// <summary>What each role does: its base action, and with the function role held.</summary>
		internal static readonly string[] RoleBase =
		{
			"播放 / 暂停", "返回", "记录关键帧", ReSekaiPlayerApp.HasOriginalCamera ? "原镜头 / 自由镜头" : ReSekaiPlayerApp.HasChapters ? "下一章" : "（无）",
			"跟随下一个角色", "跟随上一个角色", "上一个机位", "下一个机位",
			"用手柄操作界面", "镜头路径开关", "快速移动开关", "倾斜归零",
			"按住：第二层（关键帧与时间）", "按住：右摇杆改为缩放与倾斜", "下降", "上升",
		};

		internal static readonly string[] RoleLayer =
		{
			"用当前机位覆盖选中关键帧", "重做", "删除选中关键帧", "撤销",
			"前进 5 秒", "后退 5 秒", "上一个关键帧", "下一个关键帧",
			null, "切换过渡方式", null, null, "右摇杆左右逐帧", null, null, null,
		};

		private static void DrawControlsCard(Form f, string section)
		{
			f.BeginCard("rs-player-controls", "手柄与键盘", section);
			if (!f.OnPage) f.Heading("手柄");
			if (ReSekaiGamepad.Connected) DrawGamepad(f);
			else f.Note(f.OnPage ? "手柄未连接" : "未连接", G.TextDim);
			// The tab has room for the keys; on the page they stay folded, and on a phone, which rarely has a keyboard.
			if (f.OnPage || Application.isMobilePlatform)
			{
				if (f.Expander("keys", "键盘快捷键")) DrawKeyList(f);
			}
			else
			{
				f.Heading("键盘快捷键", true);
				DrawKeyList(f);
			}
			f.EndCard();
		}

		/// <summary>
		/// One row per role with the control it sits on: pick a row, then press a control; a control already in use swaps.
		/// View settings and the way back to the default.
		/// </summary>
		private static void DrawGamepad(Form f)
		{
			padRowsFrame = Time.frameCount;
			int capturing = captureRole;
			bool defaultMap = ReSekaiGamepad.IsDefaultMap;
			string fn = ReSekaiGamepad.Name(ReSekaiGamepad.Button.Function);
			f.Explain("点选一项后按下新按键即可更改",
				$"已占用的按键会互换；按 Esc 或 6 秒内无操作则取消。\n界面操作的按键固定：十字键或左摇杆移动，{ReSekaiGamepad.ControlName(PadControl.South)} 确认，{ReSekaiGamepad.ControlName(PadControl.East)} 返回，{ReSekaiGamepad.ControlName(PadControl.Start)} 退出。");
			for (int i = 0; i < ReSekaiGamepad.Count; i++)
			{
				bool layered = RoleLayer[i] != null;
				Rect row = f.Take(layered ? 52f : 44f, 4f);
				bool picked = capturing == i;
				if (G.ListRow(row, picked, 0x6A00 + i, -1f, 10f) && captureRole < 0) StartCapture(i);
				if (Event.current.type != EventType.Repaint) continue;
				string key = picked ? "请按下按键…" : ReSekaiGamepad.Name((ReSekaiGamepad.Button)i);
				float tagWidth = G.TagWidth(key, 13) + 4f;
				Rect text = new Rect(row.x + 12f, row.y, row.width - tagWidth - 30f, row.height);
				if (layered)
				{
					G.Line(new Rect(text.x, row.y + 5f, text.width, 22f), RoleBase[i], 14, G.TextColor);
					G.Line(new Rect(text.x, row.y + 27f, text.width, 20f), $"按住 {fn}：{RoleLayer[i]}", 12, G.TextDim);
				}
				else
				{
					G.Line(text, RoleBase[i], 14, G.TextColor);
				}
				Rect tag = new Rect(row.xMax - 10f - tagWidth, row.center.y - 13f, tagWidth, 26f);
				G.Tag(tag, key, picked ? G.OnAccent : G.TextColor, picked ? G.AccentFill : G.Alpha(G.TextColor, 0.08f), 13);
			}
			f.Take(0f, 6f);
			bool invert = f.Switch("反转垂直视角", ReSekaiGamepad.InvertLookY);
			if (invert != ReSekaiGamepad.InvertLookY) ReSekaiGamepad.InvertLookY = invert;
			float speed = f.Slider("视角转动速度", $"{ReSekaiGamepad.LookSpeed:0.00}×", ReSekaiGamepad.LookSpeed, 0.5f, 2f);
			if (!Mathf.Approximately(speed, ReSekaiGamepad.LookSpeed)) ReSekaiGamepad.LookSpeed = speed;
			if (!defaultMap && f.Button("恢复默认按键", ReSekaiIcon.Refresh, Look.Line))
			{
				CancelCapture();
				ReSekaiGamepad.ResetMap();
				Say("已恢复默认按键", ReSekaiToastKind.Success);
			}
		}

		// Pairs: the key, what it does.
		private static string[] keyLines;
		private static bool keyLinesOfFilm;

		private static void Key(List<string> lines, string keys, string action)
		{
			lines.Add(keys);
			lines.Add(action);
		}

		/// <summary>The player's keyboard shortcuts (they work while an MV plays and no text field has the keyboard).</summary>
		private static string[] KeyLines(bool film)
		{
			if (keyLines != null && film == keyLinesOfFilm) return keyLines;
			keyLinesOfFilm = film;
			var lines = new List<string>();
			Key(lines, "空格", "播放 / 暂停");
			Key(lines, "← →", "上一帧 / 下一帧");
			Key(lines, "Shift + ← →", "后退 / 前进 5 秒");
			bool chapters = ReSekaiPlayerApp.HasChapters;
			if (chapters) Key(lines, "PageUp PageDown", "上一章 / 下一章");
			Key(lines, "↑ ↓", "音量");
			if (!film) Key(lines, "K", "记录关键帧");
			if (!film && ReSekaiPlayerApp.HasOriginalCamera) Key(lines, "C", "原镜头 / 自由镜头");
			if (!film)
			{
				Key(lines, "W A S D", "移动镜头");
				Key(lines, "Q E", "下降 / 上升");
				Key(lines, "按住 Shift / Ctrl", "加速 / 减速移动");
				Key(lines, "A D · W S · Q E", "跟拍时：环绕 · 远近 · 升降");
			}
			Key(lines, "F12", "截屏（不含界面）");
			Key(lines, "H", "隐藏 / 显示界面");
			Key(lines, "M", "镜像画面");
			Key(lines, "[ ]", "循环起点 / 终点");
			Key(lines, "L", "循环开关");
			Key(lines, "B", "添加书签");
			if (!film) AddStageKeys(lines);
			Key(lines, "Return", "对话框：确定");
			Key(lines, "Esc", "关闭面板，再按一次返回列表");
			keyLines = lines.ToArray();
			return keyLines;
		}

		private static void AddStageKeys(List<string> lines)
		{
			Key(lines, "P", "走位图");
			Key(lines, "N", "小窗");
			// A Mac's keyboard: Command (Ctrl works there too, ReSekaiInput.Control takes both).
			string mod = Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor ? "Command" : "Ctrl";
			Key(lines, mod + " + Z / Y", "撤销 / 重做");
			Key(lines, "[ ]", "上 / 下一个关键帧（编辑时间轴）");
			// Both keys delete (ReSekaiPlayerHud.HandleEditKeys): a Mac's delete key is Backspace.
			Key(lines, "Delete / Backspace", "删除选中关键帧（编辑时间轴）");
			Key(lines, mod + " + C / V", "复制 / 粘贴机位（编辑时间轴）");
			Key(lines, "1 2 3 4", "过渡方式（编辑时间轴）");
		}

		private static void DrawKeyList(Form f)
		{
			G.KeyTable(height => f.Take(height, 2f), KeyLines(f.Player != null && f.Player.ShowsFilm()));
			f.Take(0f, 6f);
		}
	}
}
