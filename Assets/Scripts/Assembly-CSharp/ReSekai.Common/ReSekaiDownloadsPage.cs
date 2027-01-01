using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using G = ReSekai.ReSekaiGui;
using D = ReSekai.ReSekaiDownloads;

namespace ReSekai
{
	/// <summary>
	/// 下载: the start screen's page for <see cref="ReSekaiDownloads"/>. The space the cache takes on the left (a strip on a
	/// phone); on the right the queue and what is downloaded. Its dialogs (批量下载, 清理) are drawn by the launcher over the page.
	/// </summary>
	public sealed class ReSekaiDownloadsPage
	{
		/// <summary>What the app brings along.</summary>
		public sealed class App
		{
			public D.Host Queue;
			/// <summary>What one item is counted as (首) and called (歌曲).</summary>
			public string Unit = "首", Noun = "歌曲";
			/// <summary>When the queue rests by itself: 播放 MV 时.</summary>
			public string Playing = "播放时";
			/// <summary>What the app does with one: 首次播放.</summary>
			public string Verb = "播放";
			/// <summary>What deleting one leaves alone.</summary>
			public string Shares = "和其他下载共用的文件会保留。", Keeps = "播放时会重新下载。";
			public string LooseNote = "播放和取消的下载留下的";
			/// <summary>The item's square picture; null: an icon.</summary>
			public Action<Rect, D.Item> Picture;
			/// <summary>Starts a downloaded one; false for a kind that has nothing to start.</summary>
			public Func<D.Item, bool> CanPlay;
			public Action<D.Item> Play;
			/// <summary>An item by kind and key as the app's own button would make it, null when there is none (the remote control).</summary>
			public Func<string, string, D.Item> Make;
			/// <summary>Whether a downloaded item has all of another one with other options (both vocal versions, only one asked for).</summary>
			public Func<D.Item, D.Item, bool> Covers;
			/// <summary>The tabs of 批量下载.</summary>
			public Batch[] Batches = Array.Empty<Batch>();
		}

		/// <summary>One tab of 批量下载: either one of several ranges, or any of several parts, with choices that apply to all.</summary>
		public sealed class Batch
		{
			public string Name, Unit = "首";
			/// <summary>Shown when the picked range has nothing to get.</summary>
			public string Nothing = "这个范围里的都已下载或在队列里";
			/// <summary>The button's words when a count of items says nothing (下载 3 首).</summary>
			public string Go;
			public Range[] Ranges = Array.Empty<Range>();
			/// <summary>Several ranges can be picked (small buttons) instead of one (a list).</summary>
			public bool Many;
			public string ManyLabel;
			public Choice[] Choices = Array.Empty<Choice>();
		}

		public sealed class Range
		{
			public Func<string> Name;
			/// <summary>Everything in it; what is downloaded or queued already is left out here.</summary>
			public Func<List<D.Item>> Items;
			/// <summary>Said when there is nothing in it at all.</summary>
			public string Empty;
			public bool On;
			internal bool None;
		}

		public sealed class Choice
		{
			public string Title;
			public string[] Labels;
			public int Selected;
		}

		/// <summary>The page of the app's own page that is loaded, drawn or not (a minimized window); null in a live.</summary>
		internal static ReSekaiDownloadsPage Current;

		private readonly App app;
		private readonly ReSekaiLauncher launcher;

		private int tab, sort;
		private Vector2 scrollActive, scrollDone;
		/// <summary>Ids picked for deletion; null while not picking.</summary>
		private HashSet<string> picked;

		private bool batchOpen, cleanOpen, cleaning;
		private int batchTab, cleanPick;
		private Vector2 batchScroll;
		private float batchHeight = 300f, cleanHeight = 200f;

		public ReSekaiDownloadsPage(App app, ReSekaiLauncher launcher)
		{
			this.app = app;
			this.launcher = launcher;
			D.Host queue = app.Queue;
			Action<D.Item> finished = queue.Finished, failed = queue.Failed;
			queue.Finished = item =>
			{
				finished?.Invoke(item);
				batch++;
				if (D.ActiveCount > 0) return;
				// The page itself shows it.
				if (launcher.Page != ReSekaiLauncher.DownloadsPage) launcher.Say(batch == 1 ? $"「{item.title}」已下载" : $"{batch} 项下载已完成", ReSekaiToastKind.Success);
				batch = 0;
			};
			queue.Failed = item =>
			{
				failed?.Invoke(item);
				if (launcher.Page != ReSekaiLauncher.DownloadsPage) launcher.Say($"「{item.title}」下载失败：{item.error}", ReSekaiToastKind.Error);
			};
			queue.Stopped = why => launcher.Say("下载已暂停。" + why, ReSekaiToastKind.Error);
			queue.Busy = () => launcher.Busy;
		}

		/// <summary>Finished since the queue was last empty.</summary>
		private int batch;

		public App Info => app;

		/// <summary>A dialog of the page is open (also over other pages).</summary>
		public bool Modal => batchOpen || cleanOpen;

		/// <summary>Esc: closes a dialog or ends picking.</summary>
		public bool Back()
		{
			if (Modal) CloseDialogs();
			else if (launcher.Page == ReSekaiLauncher.DownloadsPage && picked != null) picked = null;
			else return false;
			return true;
		}

		private void CloseDialogs()
		{
			batchOpen = cleanOpen = false;
			estimate?.Cancel();
			estimate = null;
			estimateFor = null;
		}

		public void OpenBatch()
		{
			batchOpen = true;
			batchFor = estimateFor = null;
			batchTop = -1f;
			covered.Clear();
			batchScroll = Vector2.zero;
		}

		public void OpenClean()
		{
			cleanPick = 0;
			cleanOpen = true;
		}

		/// <summary>Below the page's own buttons, where a message covers none of them.</summary>
		internal float MessageTop { get; private set; }

		private int mixedVersion = -1;
		private bool mixed;

		/// <summary>More than one kind is there (songs and costumes): counted as 项, called 内容.</summary>
		private bool Mixed
		{
			get
			{
				if (mixedVersion == D.Version) return mixed;
				mixedVersion = D.Version;
				return mixed = D.Downloaded.Concat(D.Queue).Select(i => i.kind).Distinct().Skip(1).Any();
			}
		}

		/// <summary>The app's own page inside a sentence: 歌曲, but " MYSEKAI " with spaces around.</summary>
		private string Own => launcher.OwnPage.All(c => c < 128) ? " " + launcher.OwnPage + " " : launcher.OwnPage;

		private string Noun => Mixed ? "内容" : app.Noun;
		private string Unit => Mixed ? "项" : app.Unit;

		/// <summary>Shows an item on the page: the queue or the downloaded ones, scrolled to it.</summary>
		public void Show(D.Item item)
		{
			launcher.Page = ReSekaiLauncher.DownloadsPage;
			tab = D.Queue.Contains(item) ? 0 : 1;
			picked = null;
			locate = item.Id;
		}

		private string locate, lit;
		private float litUntil;

		// ------------------------------------------------------------------ words

		/// <summary>34.5 MB, 1.24 GB.</summary>
		public static string Size(double bytes)
		{
			double mb = Math.Max(0.0, bytes) / 1048576.0;
			if (mb >= 10240.0) return (mb / 1024.0).ToString("F1") + " GB";
			if (mb >= 1000.0) return (mb / 1024.0).ToString("F2") + " GB";
			if (mb >= 100.0) return mb.ToString("F0") + " MB";
			return mb >= 0.05 || mb <= 0.0 ? mb.ToString("0.#") + " MB" : "不到 0.1 MB";
		}

		/// <summary>剩余约 40 秒 / 6 分钟 / 1 小时 5 分钟.</summary>
		private static string Duration(double seconds)
		{
			if (seconds < 90.0) return Math.Max(1, Math.Ceiling(seconds)) + " 秒";
			int minutes = (int)Math.Ceiling(seconds / 60.0);
			return minutes < 60 ? minutes + " 分钟" : minutes / 60 + " 小时" + (minutes % 60 > 0 ? " " + minutes % 60 + " 分钟" : string.Empty);
		}

		/// <summary>One line on how far an item is.</summary>
		public static string LineOf(D.Item item)
		{
			switch (item.State)
			{
			case D.State.Listing:
				return "正在计算需要的文件";
			case D.State.Downloading:
				if (D.Paused && !item.Waiting) return $"已暂停，已完成 {Size(item.DoneBytes)} / {Size(item.Total)}，继续时从这里接着下";
				if (!D.UnderWay(item)) return $"排队中，已完成 {Size(item.DoneBytes)} / {Size(item.Total)}";
				string line = $"正在下载 {item.FilesDone}/{item.Files}，{Size(item.DoneBytes)} / {Size(item.Total)}";
				return D.Steady && D.Holding == D.Hold.None ? line + "，剩余约 " + Duration((item.Total - item.DoneBytes) / D.Speed) : line;
			case D.State.Converting:
				return item.ToConvert > 0 ? $"转换贴图 {item.Converted}/{item.ToConvert}（每个文件仅需转换一次）" : "等待转换贴图";
			case D.State.Queued:
				int ahead = D.PlaceOf(item) - 1;
				long get = D.ToGet(item, out bool atLeast);
				return (ahead > 0 ? $"排队中，前面还有 {ahead} 项" : D.Paused ? "已暂停" : "即将开始") + (get >= 0L ? (atLeast ? "，至少需下载 " : "，需下载 ") + Size(get) : string.Empty);
			case D.State.Failed:
				return item.error ?? "下载失败";
			case D.State.Stale:
				if (D.IsElsewhere(item)) return "文件属于未开启的区服，播放前需要重新下载";
				return $"有 {item.Missing?.Count ?? 0} 个文件需要补下，{Size(D.SizeOf(item.Missing ?? new List<string>()))}";
			default:
				return item.note;
			}
		}

		/// <summary>How the queue as a whole does.</summary>
		private string QueueLine(bool brief)
		{
			switch (D.Holding)
			{
			case D.Hold.Paused:
				return "已暂停";
			case D.Hold.NotReady:
				return D.Transferring ? "正在同步，完成后继续下载其余文件" : "同步完成后开始下载";
			case D.Hold.Mobile:
				return "正在使用移动网络，连上 Wi-Fi 后自动继续（可在设置中更改）";
			case D.Hold.Network:
				return $"连接失败：{D.LastError}，{D.RetryIn} 秒后重试";
			}
			if (D.Queue.All(i => i.State == D.State.Failed || i.State == D.State.Converting)) return "文件已下载完，正在转换贴图。" + (brief ? string.Empty : "可以离开这一页。");
			if (D.Left <= 0L && D.Queue.Any(i => i.State == D.State.Listing)) return "正在计算需要的文件。";
			string line = D.Steady ? $"还剩约 {Size(D.Left)}，{Size(D.Speed)}/s，约 {Duration(D.Left / D.Speed)}。" : $"还剩约 {Size(D.Left)}。";
			return brief ? line : line + (D.WhilePlaying ? "可以离开这一页。" : $"可以离开这一页；{app.Playing}自动暂停。");
		}

		// ------------------------------------------------------------------ small parts

		/// <summary>A ring that fills with the progress; <paramref name="size"/> GUI units across.</summary>
		public static void Ring(Rect r, float progress, float size = 18f)
		{
			if (Event.current.type != EventType.Repaint) return;
			const int dots = 28;
			float radius = size / 2f - 1.6f;
			int full = Mathf.RoundToInt(Mathf.Clamp01(progress) * dots);
			for (int pass = 0; pass < 2; pass++)
			{
				for (int i = 0; i < dots; i++)
				{
					bool on = i < full;
					if (on != (pass == 1)) continue;
					float a = i * Mathf.PI * 2f / dots - Mathf.PI / 2f;
					G.Dot(r.center.x + Mathf.Cos(a) * radius, r.center.y + Mathf.Sin(a) * radius, 1.35f, on ? G.AccentColor : G.TrackColor);
				}
			}
		}

		/// <summary>The state of an item as the app's list shows it: a small mark, nothing for one that is not downloaded. True when it drew one.</summary>
		public static bool Mark(Rect r, D.Item item)
		{
			if (item == null) return false;
			switch (item.State)
			{
			case D.State.Listing:
			case D.State.Downloading:
			case D.State.Converting:
				if (item.State != D.State.Converting && !item.Waiting && D.Holding == D.Hold.Paused) ReSekaiIcons.Draw(r, ReSekaiIcon.Pause, G.TextFaint, 16f);
				else Ring(r, item.Progress);
				return true;
			case D.State.Queued:
				ReSekaiIcons.Draw(r, ReSekaiIcon.Clock, G.TextFaint, 16f);
				return true;
			case D.State.Done:
				ReSekaiIcons.Draw(r, ReSekaiIcon.Check, G.AccentInk, 16f);
				return true;
			case D.State.Stale:
				ReSekaiIcons.Draw(r, ReSekaiIcon.Refresh, G.WarnColor, 16f);
				return true;
			case D.State.Failed:
				ReSekaiIcons.Draw(r, ReSekaiIcon.Warning, G.DangerText, 16f);
				return true;
			}
			return false;
		}

		/// <summary>The chip in the header while something downloads or has failed. True when it took a place.</summary>
		internal bool DrawChip(ref G.Row row, bool compact)
		{
			int left = D.ActiveCount, failed = D.FailedCount;
			if (left == 0 && failed == 0) return false;
			bool bad = left == 0, held = D.Holding == D.Hold.Paused, converts = !bad && D.Queue.All(i => i.State == D.State.Failed || i.State == D.State.Converting);
			string text = bad ? $"{failed} 项下载失败" : held && (failed == 0 || compact) ? (compact ? $"剩 {left} 项" : $"已暂停，剩 {left} 项") : compact ? $"剩 {left} 项" : failed > 0 ? $"剩 {left} 项，{failed} 项失败" : converts ? $"正在转换，剩 {left} 项" : $"正在下载，剩 {left} 项";
			float height = compact ? 36f : 44f;
			// One width for all it can say: its words changing do not move what is beside it.
			float words = bad ? G.Measure(text, 13, true) : compact ? Mathf.Max(G.Measure("剩 88 项", 13, true), G.Measure(text, 13, true)) : Mathf.Max(G.Measure("正在下载，剩 88 项", 13, true), G.Measure("剩 88 项，8 项失败", 13, true), G.Measure(text, 13, true));
			float width = Mathf.Ceil(14f + 18f + 8f + words + 16f);
			if (row.Free < width)
			{
				if (row.Free < height) return false;
				width = height;
			}
			Rect r = row.FromRight(width, height);
			if (G.Click(r, 0x51C3, out bool hover, out _))
			{
				launcher.Page = ReSekaiLauncher.DownloadsPage;
				tab = 0;
			}
			if (Event.current.type != EventType.Repaint) return true;
			Color ink = bad ? G.DangerText : G.AccentInk;
			G.Drop(r, height / 2f, 3f);
			G.Round(r, height / 2f, bad ? G.Colors.DangerFill : hover ? Color.Lerp(G.PanelColor, G.AccentColor, 0.1f) : G.PanelColor);
			G.RoundOutline(r, height / 2f, 2f, bad ? G.Alpha(G.CutColor, 0.55f) : G.AccentLight);
			Rect icon = width > height ? new Rect(r.x + 14f, r.y, 18f, r.height) : r;
			D.Item now = D.Queue.FirstOrDefault(D.UnderWay);
			if (bad) ReSekaiIcons.Draw(icon, ReSekaiIcon.Warning, ink, 17f);
			else if (held) ReSekaiIcons.Draw(icon, ReSekaiIcon.Pause, ink, 17f);
			else Ring(icon, now != null ? now.Progress : 0f);
			if (width > height) G.Text(new Rect(r.x + 40f, r.y, r.width - 48f, r.height), text, 13, ink, true, TextAnchor.MiddleLeft, true);
			return true;
		}

		/// <summary>The count on the corner of the page's tab, over it: the tabs keep their width when it comes and goes.</summary>
		internal static void DrawBadge(Rect tab, bool compact)
		{
			int count = D.ActiveCount;
			if (count == 0 || Event.current.type != EventType.Repaint) return;
			string text = compact ? count > 9 ? "9+" : count.ToString() : count > 99 ? "99+" : count.ToString();
			float h = compact ? 16f : 17f, w = Mathf.Max(h, G.Measure(text, 11, true) + 8f);
			Rect r = new Rect(tab.xMax - (compact ? 11f : 14f), tab.y - (compact ? 4f : 3f), w, h);
			G.Round(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), (h + 4f) / 2f, G.PanelColor);
			G.Round(r, h / 2f, G.AccentFill);
			G.Text(r, text, 11, G.OnAccent, true, TextAnchor.MiddleCenter);
		}

		// ------------------------------------------------------------------ the page

		public void Draw(Rect body, bool compact)
		{
			if (compact || body.width < 900f)
			{
				const float strip = 50f;
				DrawStrip(new Rect(body.x, body.y, body.width, strip), compact);
				DrawList(new Rect(body.x, body.y + strip + 10f, body.width, body.height - strip - 10f), compact);
				return;
			}
			const float side = 372f;
			DrawSpace(new Rect(body.x, body.y, side, body.height));
			DrawList(new Rect(body.x + side + 20f, body.y, body.width - side - 20f, body.height), false);
		}

		private void DrawStrip(Rect r, bool compact)
		{
			G.Panel(r, 14f);
			D.Usage u = D.Space;
			var row = new G.Row(new Rect(r.x + 14f, r.y, r.width - 24f, r.height), 12f);
			if (G.Button(row.FromRight(G.ButtonWidth("清理", ReSekaiIcon.None, 13, 36f), 36f), "清理", ReSekaiIcon.None, G.Look.Panel, false, null, null, 13)) OpenClean();
			if (u == null)
			{
				G.Line(row.Rest(), "正在统计缓存", 13, G.TextDim);
				return;
			}
			if (u.Free >= 0L)
			{
				string free = FreeLabel + Size(u.Free);
				float w = G.Measure(free, 13) + 4f;
				if (row.Free > w + 200f) G.Text(row.FromRight(w), free, 13, G.TextDim, false, TextAnchor.MiddleRight);
			}
			G.Line(row.Rest(), $"缓存共占用 {Size(u.Total)}，其中下载的{Noun} {Size(u.Mine)}", 14, G.TextColor);
		}

		private static string FreeLabel => Application.isMobilePlatform ? "手机剩余 " : "磁盘剩余 ";

		private static readonly Color[] UsageColors = { G.Hex(0x1F9189), G.Hex(0x7FD9D2), G.Hex(0x8F8CC4), G.Hex(0xE0A94A), G.Hex(0x6B68A0) };

		private void DrawSpace(Rect r)
		{
			G.Panel(r);
			const float pad = 24f;
			var col = new G.Column(r.x + pad, r.y + pad, r.width - pad * 2f);
			D.Usage u = D.Space;
			G.Line(col.Take(20f, 2f), "缓存共占用", 13, G.TextDim);
			Rect big = col.Take(38f, 14f);
			string number = u != null ? Size(u.Total) : "正在统计";
			float nw = G.Measure(number, 26, true);
			G.Text(new Rect(big.x, big.y, nw + 4f, big.height), number, u != null ? 26 : 16, G.TextColor, true);
			if (u != null && u.Free >= 0L) G.Line(new Rect(big.x + nw + 12f, big.y + 5f, big.width - nw - 12f, big.height - 5f), FreeLabel + Size(u.Free), 13, G.TextDim);
			u = u ?? new D.Usage();

			(string name, string note, long size)[] parts =
			{
				($"下载的{Noun}", u.Mine == 0L ? null : $"{u.Count} {Unit}" + (u.Arriving > 0L ? $"，含未下完的 {Size(u.Arriving)}" : u.MineShared > 0L ? $"，其中 {Size(u.MineShared)} 由多{Unit}共用" : string.Empty), u.Mine),
				// A phone keeps a few only: files whose meshes the app has to read.
				(D.Converts ? "转换后的贴图" : "转换后的文件", $"删除后，{app.Verb}前会重新转换", u.Converted),
				("主数据、字体和界面", null, u.Data),
				("零散文件", app.LooseNote, u.Loose),
				("其他 ReSekai 程序", u.OtherApps.Length > 0 ? $"在 {string.Join("、", u.OtherApps)} 的下载页中管理" : u.Other > 0L ? "含旧版本的文件，两周后自动清除" : null, u.Other),
			};
			Rect bar = col.Take(16f, 16f);
			G.Round(bar, 8f, G.TrackColor);
			long total = Math.Max(1L, u.Total);
			float x = bar.x;
			// The smallest ones get 6 pixels, and the others share what is left.
			const float least = 6f;
			bool Small(long size) => size > 0L && bar.width * size / total < least;
			float wide = bar.width - least * parts.Count(p => Small(p.size));
			long large = Math.Max(1L, parts.Where(p => !Small(p.size)).Sum(p => p.size));
			for (int i = 0; i < parts.Length; i++)
			{
				if (parts[i].size <= 0L) continue;
				float w = Small(parts[i].size) ? least : wide * parts[i].size / large;
				if (w > 1f) G.Round(new Rect(x, bar.y, Mathf.Max(1f, w - 2f), bar.height), Mathf.Min(4f, (w - 2f) / 2f), UsageColors[i]);
				x += w;
			}
			for (int i = 0; i < parts.Length; i++)
			{
				if ((i == 4 || (i == 1 && !D.Converts)) && parts[i].size <= 0L) continue;
				string size = Size(parts[i].size);
				float sw = G.Measure(size, 14, true) + 2f, tw = col.W - 22f - sw - 10f;
				// The size stands beside the name only: the note has the whole width.
				float nw2 = col.W - 22f, nh = parts[i].note != null ? G.ParagraphHeight(parts[i].note, 12, nw2) : 0f;
				Rect row = col.Take(22f + nh, 10f);
				G.Round(new Rect(row.x, row.y + 5f, 12f, 12f), 4f, UsageColors[i]);
				G.Line(new Rect(row.x + 22f, row.y, tw, 22f), parts[i].name, 14, G.TextColor);
				if (nh > 0f) G.Paragraph(new Rect(row.x + 22f, row.y + 22f, nw2, nh), parts[i].note, 12, G.TextDim);
				G.Text(new Rect(row.xMax - sw, row.y, sw, 22f), size, 14, G.TextColor, true, TextAnchor.MiddleRight);
			}
			var foot = new G.Row(new Rect(col.X, r.yMax - 20f - G.ControlHeight, col.W, G.ControlHeight), 8f);
			G.Fill(new Rect(col.X, foot.Y - 16f, col.W, 1.5f), G.Hairline);
			if (G.Button(foot.Left(G.ButtonWidth("清理…", ReSekaiIcon.Trash, 13, foot.H)), "清理…", ReSekaiIcon.Trash, G.Look.Panel, false, null, null, 13)) OpenClean();
			if (G.Button(foot.Left(G.ButtonWidth("下载设置", ReSekaiIcon.None, 13, foot.H)), "下载设置", ReSekaiIcon.None, G.Look.Ghost, false, null, null, 13)) launcher.ShowCard("downloads");
		}

		private int listVersion = -1, listSort = -1;
		private List<D.Item> done = new List<D.Item>();
		private Dictionary<string, long> own = new Dictionary<string, long>();

		private void DrawList(Rect r, bool compact)
		{
			G.Panel(r, compact ? 14f : 20f);
			float pad = compact ? 12f : 24f, top = compact ? 10f : 20f;
			var col = new G.Column(r.x + pad, r.y + top, r.width - pad * 2f);
			IReadOnlyList<D.Item> queue = D.Queue;
			int active = D.ActiveCount, failed = D.FailedCount;
			if (listVersion != D.Version || listSort != sort)
			{
				listVersion = D.Version;
				listSort = sort;
				own = D.OwnSizes();
				done = (sort == 0 ? D.Downloaded.OrderByDescending(i => own[i.Id]) : D.Downloaded.OrderByDescending(i => i.time).AsEnumerable()).ToList();
				picked?.IntersectWith(done.Select(i => i.Id));
			}

			var tools = new G.Row(col.Take(G.ControlHeight, compact ? 6f : 12f), 8f);
			if (app.Batches.Length > 0 && G.Button(tools.FromRight(G.ButtonWidth("批量下载", ReSekaiIcon.Plus, 13, tools.H)), "批量下载", ReSekaiIcon.Plus, G.Look.Accent, false, null, null, 13)) OpenBatch();
			bool was = GUI.enabled;
			if (tab == 0)
			{
				bool paused = D.Paused;
				GUI.enabled = was && active > 0;
				float w = Mathf.Max(G.ButtonWidth("继续", ReSekaiIcon.Play, 13, tools.H), G.ButtonWidth("暂停", ReSekaiIcon.Pause, 13, tools.H));
				if (G.Button(tools.FromRight(w), paused ? "继续" : "暂停", paused ? ReSekaiIcon.Play : ReSekaiIcon.Pause, G.Look.Panel, false, null, null, 13)) D.Pause(!paused);
			}
			else
			{
				GUI.enabled = was && done.Count > 0;
				float w = G.ButtonWidth("取消选择", ReSekaiIcon.None, 13, tools.H);
				if (G.Button(tools.FromRight(w), picked != null ? "取消选择" : "选择", ReSekaiIcon.None, G.Look.Panel, false, null, null, 13)) picked = picked != null ? null : new HashSet<string>();
			}
			GUI.enabled = was;
			string[] tabs = { $"进行中 {active}" + (failed > 0 ? $"，失败 {failed}" : string.Empty), $"已下载 {done.Count}" };
			int go = G.Segmented(tools.Left(Mathf.Min(compact ? 250f : 320f, tools.Free)), tabs, tab, 13);
			if (go >= 0 && go != tab)
			{
				tab = go;
				picked = null;
			}

			Rect sub = col.Take(compact ? 22f : 32f, compact ? 4f : 8f);
			MessageTop = sub.yMax;
			float bottom = r.yMax - (compact ? 6f : 14f);
			if (tab == 0)
			{
				G.Line(sub, active > 0 ? QueueLine(compact) : string.Empty, 12, D.Holding == D.Hold.Network ? G.WarnColor : G.TextDim);
				Rect view = new Rect(col.X, col.Y, r.xMax - col.X - 6f, bottom - col.Y);
				// An app without batches has one item, which may be here already.
				if (queue.Count == 0) Empty(new Rect(col.X, col.Y, col.W, bottom - col.Y), $"没有正在下载的{app.Noun}", app.Batches.Length > 0 ? $"在{Own}页点击「下载」，或一次选择一批" : done.Count > 0 ? $"{app.Noun}已全部下载" : $"在{Own}页点击「下载」");
				else Rows(view, col.W, queue, ref scrollActive, compact, QueueRow);
				return;
			}
			if (picked == null) DrawDoneTools(sub, compact);
			else G.Line(sub, $"点选要删除的{app.Noun}", 12, G.TextDim);
			if (done.Count == 0)
			{
				Empty(new Rect(col.X, col.Y, col.W, bottom - col.Y), $"还没有下载{app.Noun}", null);
				return;
			}
			float foot = picked != null ? (compact ? 50f : 64f) : 0f;
			Rows(new Rect(col.X, col.Y, r.xMax - col.X - 6f, bottom - foot - col.Y), col.W, done, ref scrollDone, compact, DoneRow);
			if (foot > 0f) DrawPickFoot(new Rect(col.X, bottom - foot + 8f, col.W, foot - 8f));
		}

		private void Empty(Rect r, string title, string hint)
		{
			float y = r.center.y - 50f;
			G.Line(new Rect(r.x, y, r.width, 26f), title, 15, G.TextColor, true, TextAnchor.MiddleCenter);
			if (hint != null) G.Line(new Rect(r.x, y + 28f, r.width, 22f), hint, 13, G.TextDim, false, TextAnchor.MiddleCenter);
			if (app.Batches.Length == 0) return;
			float w = G.ButtonWidth("批量下载", ReSekaiIcon.Plus, 14, G.LargeControlHeight);
			if (G.Button(new Rect(r.center.x - w / 2f, y + 62f, w, G.LargeControlHeight), "批量下载", ReSekaiIcon.Plus, G.Look.Panel, false, null, null, 14)) OpenBatch();
		}

		private void DrawDoneTools(Rect sub, bool compact)
		{
			var row = new G.Row(sub, 8f);
			G.Text(row.Left(G.Measure("排序", 12) + 2f), "排序", 12, G.TextDim);
			int pick = G.Segmented(row.Left(compact ? 170f : 190f, sub.height), new[] { "按大小", "按时间" }, sort, 12);
			if (pick >= 0) sort = pick;
			List<D.Item> stale = done.Where(i => i.State == D.State.Stale && !D.Queue.Any(q => q.Id == i.Id)).ToList();
			if (stale.Count == 0) return;
			string text = $"补下 {stale.Count} 项";
			if (G.Button(row.FromRight(G.ButtonWidth(text, ReSekaiIcon.Refresh, 12, sub.height), sub.height), text, ReSekaiIcon.Refresh, G.Look.Outline, false, null, null, 12))
			{
				foreach (D.Item item in stale) D.Update(item);
				tab = 0;
			}
		}

		private void Rows(Rect view, float width, IReadOnlyList<D.Item> items, ref Vector2 scroll, bool compact, Action<Rect, D.Item, bool> draw)
		{
			float height = compact ? 58f : 66f, step = height + (compact ? 4f : 6f);
			if (locate != null)
			{
				int at = items.ToList().FindIndex(i => i.Id == locate);
				if (at >= 0)
				{
					scroll.y = Mathf.Clamp((at + 0.5f) * step - view.height / 2f, 0f, Mathf.Max(0f, items.Count * step - view.height));
					lit = locate;
					litUntil = Time.unscaledTime + 2.5f;
				}
				locate = null;
			}
			width = Mathf.Min(G.BeginScroll(43, view, ref scroll, items.Count * step), width);
			int first = Mathf.Max(0, Mathf.FloorToInt(scroll.y / step)), last = Mathf.Min(items.Count - 1, Mathf.CeilToInt((scroll.y + view.height) / step));
			// A copy: a button of a row changes the list.
			foreach ((D.Item item, int i) in items.Select((item, i) => (item, i)).Skip(first).Take(last - first + 1).ToList())
			{
				Rect row = new Rect(0f, i * step, width, height);
				bool now = D.UnderWay(item);
				G.Round(row, 14f, now ? G.Accent(0.14f) : G.Raised);
				if (lit == item.Id && Time.unscaledTime < litUntil) G.RoundOutline(row, 14f, 2f, G.AccentLight);
				draw(row, item, compact);
			}
			G.EndScroll();
		}

		/// <summary>Picture, title and the line under it, between the row's left end and <paramref name="right"/>.</summary>
		private void Head(Rect row, float x, float right, D.Item item, string line, Color ink, bool bar)
		{
			Rect picture = new Rect(x, row.center.y - 23f, 46f, 46f);
			if (app.Picture != null) app.Picture(picture, item);
			else
			{
				G.Round(picture, 10f, G.PanelColor);
				ReSekaiIcons.Draw(picture, ReSekaiIcon.File, G.TextFaint, 20f);
			}
			Rect text = new Rect(picture.xMax + 14f, row.y, right - picture.xMax - 24f, row.height);
			float y = row.center.y - (bar ? 26f : 22f);
			G.Line(new Rect(text.x, y, text.width, 24f), item.title, 14, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			G.Line(new Rect(text.x, y + 23f, text.width, 20f), line, 12, ink);
			if (bar) G.ProgressBar(new Rect(text.x, y + 46f, text.width, 5f), item.Progress);
		}

		private static Rect IconButton(ref G.Row row) => row.FromRight(36f, 36f);

		private void QueueRow(Rect r, D.Item item, bool compact)
		{
			var row = new G.Row(r.x + 10f, r.xMax - 10f, r.y, r.height, 6f);
			if (G.Button(IconButton(ref row), null, ReSekaiIcon.Close, G.Look.Ghost, false, item.State == D.State.Failed ? "移除" : "取消下载")) D.Cancel(item);
			bool now = D.UnderWay(item);
			if (item.State == D.State.Failed)
			{
				if (G.Button(row.FromRight(G.ButtonWidth("重试", ReSekaiIcon.Refresh, 13, 36f), 36f), "重试", ReSekaiIcon.Refresh, G.Look.Panel, false, null, null, 13)) Retry(item);
			}
			else if (now) G.Text(row.FromRight(62f), Mathf.FloorToInt(item.Progress * 100f) + "%", 20, G.AccentInk, true, TextAnchor.MiddleRight);
			else if (D.PlaceOf(item) > 1)
			{
				string text = compact ? "先下" : "优先下载";
				if (G.Button(row.FromRight(G.ButtonWidth(text, ReSekaiIcon.ChevronUp, 13, 36f), 36f), text, ReSekaiIcon.ChevronUp, G.Look.Ghost, false, null, null, 13)) D.First(item);
			}
			Head(r, r.x + 10f, row.Right, item, LineOf(item), item.State == D.State.Failed ? G.DangerText : G.TextDim, now);
		}

		public static void Retry(D.Item item)
		{
			D.Add(new D.Item { kind = item.kind, key = item.key, title = item.title, note = item.note, options = item.options });
		}

		private void DoneRow(Rect r, D.Item item, bool compact)
		{
			var row = new G.Row(r.x + 10f, r.xMax - 10f, r.y, r.height, 6f);
			float x = r.x + 10f;
			if (picked != null)
			{
				bool on = picked.Contains(item.Id);
				if (G.Click(r, item.Id.GetHashCode(), out bool hover, out _) && !(on ? picked.Remove(item.Id) : picked.Add(item.Id))) return;
				Rect box = new Rect(x + 2f, r.center.y - 12f, 24f, 24f);
				if (on)
				{
					G.Round(box, 8f, G.AccentFill);
					ReSekaiIcons.Draw(box, ReSekaiIcon.Check, G.OnAccent, 15f);
				}
				else G.RoundOutline(box, 8f, 2f, hover ? G.AccentLight : G.Colors.Edge);
				x += 38f;
			}
			else
			{
				if (G.Button(IconButton(ref row), null, ReSekaiIcon.Trash, G.Look.Ghost, false, "删除")) AskDelete(new[] { item });
				if (app.Play != null && (app.CanPlay == null || app.CanPlay(item)) && G.Button(IconButton(ref row), null, ReSekaiIcon.Play, G.Look.Ghost, false, "播放")) app.Play(item);
			}
			long size = own.TryGetValue(item.Id, out long alone) ? alone : item.bytes;
			G.Text(row.FromRight(76f), Size(size), 13, G.TextColor, false, TextAnchor.MiddleRight);
			bool stale = item.State == D.State.Stale;
			string line = LineOf(item);
			if (!stale && item.bytes - size > 104857L) line += $"，另有 {Size(item.bytes - size)} 和其他{app.Noun}共用";
			if (stale && picked == null && G.Button(row.FromRight(G.ButtonWidth("补下", ReSekaiIcon.None, 13, 36f), 36f), "补下", ReSekaiIcon.None, G.Look.Panel, false, null, null, 13))
			{
				D.Update(item);
				tab = 0;
			}
			Head(r, x, row.Right, item, line, stale ? G.WarnColor : G.TextDim, false);
		}

		private string freesFor;
		private string freesText;

		private void DrawPickFoot(Rect r)
		{
			G.Fill(new Rect(r.x, r.y - 4f, r.width, 1.5f), G.Hairline);
			var row = new G.Row(r, 10f);
			bool was = GUI.enabled;
			GUI.enabled = was && picked.Count > 0;
			if (G.Button(row.FromRight(G.ButtonWidth("删除", ReSekaiIcon.Trash, 13, 40f), 40f), "删除", ReSekaiIcon.Trash, G.Look.Destructive, false, null, null, 13)) AskDelete(done.Where(i => picked.Contains(i.Id)).ToList());
			GUI.enabled = was;
			bool all = picked.Count == done.Count;
			if (G.Button(row.FromRight(G.ButtonWidth("全不选", ReSekaiIcon.None, 13, 40f), 40f), all ? "全不选" : "全选", ReSekaiIcon.None, G.Look.Panel, false, null, null, 13))
			{
				picked = all ? new HashSet<string>() : new HashSet<string>(done.Select(i => i.Id));
			}
			string key = D.Version + "|" + picked.Count + "|" + picked.Aggregate(0, (sum, id) => sum ^ id.GetHashCode());
			if (freesFor != key)
			{
				freesFor = key;
				freesText = picked.Count == 0 ? "未选择" : $"已选 {picked.Count} 项，删除可腾出约 {Size(D.Frees(done.Where(i => picked.Contains(i.Id)).ToList(), out _))}{(D.Converts ? "（含转换后的贴图）" : string.Empty)}";
			}
			G.Line(row.Rest(), freesText, 13, G.TextColor);
		}

		private void AskDelete(IReadOnlyList<D.Item> items)
		{
			long frees = D.Frees(items.ToList(), out bool shares);
			string title = $"删除 {items.Count} 项下载？";
			if (items.Count == 1)
			{
				// Only the name is cut when it is long, never the question.
				// Neither whose it is, which stands in brackets behind some names.
				string name = items[0].title;
				int at = name.EndsWith("）", StringComparison.Ordinal) ? name.LastIndexOf('（') : -1;
				string whose = at > 0 ? name.Substring(at) : string.Empty;
				float room = launcher.AskWidth - G.Measure($"删除「{whose}」的下载？", 17, true) - 4f;
				title = $"删除「{G.Fit(name.Substring(0, name.Length - whose.Length), room, 17, true)}{whose}」的下载？";
			}
			launcher.Ask(title, $"可腾出约 {Size(frees)}{(D.Converts ? "，含转换后的贴图" : string.Empty)}。{(shares ? app.Shares : string.Empty)}{app.Keeps}", "删除", true,
				() => Work(async () =>
				{
					picked = null;
					return Freed(await D.DeleteAsync(items));
				}).Forget(), "保留");
		}

		private static string Freed((long freed, int kept) result)
		{
			return $"已腾出 {Size(result.freed)}" + (result.kept > 0 ? $"，{result.kept} 个文件正在使用，已保留" : string.Empty);
		}

		private async UniTaskVoid Work(Func<UniTask<string>> job)
		{
			if (cleaning) return;
			if (!D.Ready)
			{
				launcher.Say("需要先完成同步，才能知道哪些文件可以删除", ReSekaiToastKind.Error);
				return;
			}
			cleaning = true;
			try
			{
				string said = await job();
				if (said != null) launcher.Say(said, ReSekaiToastKind.Success);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				launcher.Say("删除失败：" + ReSekaiErrors.DescribeLocal(ex), ReSekaiToastKind.Error);
			}
			finally
			{
				cleaning = false;
			}
		}

		// ------------------------------------------------------------------ dialogs

		/// <summary>From the launcher, after the page: the open dialog.</summary>
		internal void DrawModal()
		{
			if (batchOpen) DrawBatch();
			else if (cleanOpen) DrawClean();
		}

		private Rect Box(float width, float height)
		{
			Rect full = G.Area;
			float w = Mathf.Min(width, full.width - 32f), h = Mathf.Min(height, full.height - 16f);
			return new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
		}

		/// <summary>A press beside the dialog closes it. True when it did.</summary>
		private bool Outside(Rect box)
		{
			Event e = Event.current;
			if (e.type != EventType.MouseDown || box.Contains(e.mousePosition) || !GUI.enabled) return false;
			CloseDialogs();
			e.Use();
			return true;
		}

		private static bool Radio(Rect r, string name, string note, string right, bool on, int hint)
		{
			bool click = G.Click(r, hint, out bool hover, out _);
			G.Round(r, 12f, on ? G.Accent(0.14f) : hover ? G.Colors.Hover : G.Raised);
			Rect dot = new Rect(r.x + 14f, r.center.y - 10f, 20f, 20f);
			G.Round(dot, 10f, G.PanelColor);
			G.RoundOutline(dot, 10f, on ? 6f : 2f, on ? G.AccentFill : G.Colors.Edge);
			float rw = string.IsNullOrEmpty(right) ? 0f : G.Measure(right, 13) + 4f;
			Rect text = new Rect(r.x + 46f, r.y, r.width - 46f - rw - 24f, r.height);
			if (note == null) G.Line(text, name, 14, G.TextColor);
			else
			{
				G.Line(new Rect(text.x, r.center.y - 21f, text.width, 22f), name, 14, G.TextColor);
				G.Line(new Rect(text.x, r.center.y + 1f, text.width, 20f), note, 12, G.TextDim);
			}
			if (rw > 0f) G.Text(new Rect(r.xMax - 14f - rw, r.y, rw, r.height), right, 13, G.TextDim, false, TextAnchor.MiddleRight);
			return click;
		}

		private string batchFor;
		private List<List<D.Item>> batchItems = new List<List<D.Item>>();
		/// <summary>Found complete on the disk while the sizes were worked out: with other options, or played before.</summary>
		private readonly HashSet<string> covered = new HashSet<string>();
		private float batchTop = -1f;
		private Rect batchArea;

		private bool Open(D.Item item)
		{
			if (covered.Contains(item.Id + item.options)) return false;
			D.State state = D.StateOf(item.kind, item.key);
			if (state == D.State.None || state == D.State.Failed) return true;
			if (state != D.State.Done) return false;
			D.Item have = D.DownloadedOf(item.kind, item.key);
			return have == null || (have.options != item.options && app.Covers?.Invoke(have, item) != true);
		}

		private void DrawBatch()
		{
			bool compact = launcher.Compact;
			float pad = compact ? 16f : 24f, foot = compact ? 60f : 76f, head = compact ? 48f : 60f;
			Rect box = Box(compact ? 680f : 580f, head + batchHeight + foot);
			// The tabs differ in height: the top edge stays.
			if (batchArea != G.Area)
			{
				batchArea = G.Area;
				batchTop = -1f;
			}
			if (batchTop >= 0f) box.y = Mathf.Min(batchTop, G.Area.yMax - 8f - box.height);
			if (Outside(box)) return;
			G.FloatingPanel(box);
			batchTab = Mathf.Clamp(batchTab, 0, app.Batches.Length - 1);
			Batch b = app.Batches[batchTab];
			G.Text(new Rect(box.x + pad, box.y, 160f, head), "批量下载", 17, G.TextColor, true);
			if (app.Batches.Length > 1)
			{
				string[] names = app.Batches.Select(t => t.Name).ToArray();
				float w = Mathf.Min(G.SegmentedWidth(names, 13) + 40f, box.width - 190f - pad);
				int pick = G.Segmented(new Rect(box.xMax - pad - w, box.y + (head - 38f) / 2f, w, 38f), names, batchTab, 13);
				if (pick >= 0) batchTab = pick;
			}

			string key = batchTab + "|" + D.Version + "|" + string.Join(",", b.Choices.Select(c => c.Selected)) + "|" + string.Join(",", b.Ranges.Select(t => t.On ? 1 : 0));
			if (batchFor != key)
			{
				batchFor = key;
				if (!b.Many && b.Ranges.All(t => !t.On) && b.Ranges.Length > 0) b.Ranges[0].On = true;
				batchItems = b.Ranges.Select(t =>
				{
					if (b.Many && !t.On) return null;
					List<D.Item> all = t.Items();
					t.None = all.Count == 0;
					return all.Where(Open).ToList();
				}).ToList();
			}
			List<D.Item> items = b.Ranges.Select((t, i) => t.On ? batchItems[i] : null).Where(l => l != null).SelectMany(l => l).GroupBy(i => i.Id).Select(g => g.First()).ToList();
			Estimate(key, items);

			Rect view = new Rect(box.x + pad, box.y + head, box.width - pad - 8f, box.height - head - foot);
			float width = Mathf.Min(G.BeginScroll(44, view, ref batchScroll, batchHeight), box.width - pad * 2f);
			var col = new G.Column(0f, 0f, width);
			if (b.Many)
			{
				if (b.ManyLabel != null) G.Line(col.Take(20f, 6f), b.ManyLabel, 13, G.TextDim);
				const float gap = 6f, h = 36f;
				float x = 0f;
				foreach (Range t in b.Ranges)
				{
					string name = t.Name();
					float w = G.ChipWidth(name, null, 13);
					if (x > 0f && x + w > width)
					{
						x = 0f;
						col.Space(h + gap);
					}
					if (!t.On) G.Round(new Rect(x, col.Y, w, h), h / 2f, G.Raised);
					if (G.Chip(new Rect(x, col.Y, w, h), name, null, t.On, 13)) t.On = !t.On;
					x += w + gap;
				}
				col.Space(h + 14f);
			}
			else
			{
				for (int i = 0; i < b.Ranges.Length; i++)
				{
					if (Radio(col.Take(compact ? 40f : 48f, i == b.Ranges.Length - 1 ? 14f : 6f), b.Ranges[i].Name(), null, b.Ranges[i].None ? $"0 {b.Unit}" : $"未下载 {batchItems[i]?.Count ?? 0} {b.Unit}", b.Ranges[i].On, 0x51D0 + i))
					{
						for (int k = 0; k < b.Ranges.Length; k++) b.Ranges[k].On = k == i;
					}
				}
			}
			bool beside = compact && b.Choices.Length == 2;
			float choiceTop = col.Y;
			for (int i = 0; i < b.Choices.Length; i++)
			{
				Choice c = b.Choices[i];
				float cw = beside ? (width - 14f) / 2f : width, cx = beside ? i * (cw + 14f) : 0f;
				if (beside) col.Y = choiceTop;
				G.Line(new Rect(cx, col.Y, cw, 20f), c.Title, 13, G.TextDim);
				int pick = G.Segmented(new Rect(cx, col.Y + 26f, cw, compact ? 40f : 46f), c.Labels, c.Selected, 13);
				if (pick >= 0) c.Selected = pick;
				col.Space(26f + (compact ? 40f : 46f) + 14f);
			}
			bool fits = DrawSum(col.Take(compact ? 56f : 70f, 4f), b, items);
			if (Event.current.type == EventType.Repaint)
			{
				if (batchTop < 0f && Mathf.Abs(batchHeight - col.Y) < 1f) batchTop = box.y;
				batchHeight = col.Y;
			}
			G.EndScroll();

			var row = new G.Row(new Rect(box.x + pad, box.yMax - foot, box.width - pad * 2f, foot), 10f);
			bool was = GUI.enabled;
			GUI.enabled = was && items.Count > 0 && fits;
			string go = b.Go ?? $"下载 {items.Count} {b.Unit}";
			float gw = Mathf.Max(G.ButtonWidth(go, ReSekaiIcon.None, 14, 44f), G.ButtonWidth($"下载 888 {b.Unit}", ReSekaiIcon.None, 14, 44f));
			if (G.Button(row.FromRight(gw, 44f), go, ReSekaiIcon.None, G.Look.Accent, false, null, null, 14, key: 0x51C9))
			{
				int count = D.AddAll(items);
				CloseDialogs();
				launcher.Say($"{count} 项已加入下载队列", ReSekaiToastKind.Success);
				tab = 0;
			}
			GUI.enabled = was;
			if (G.Button(row.FromRight(G.ButtonWidth("取消", ReSekaiIcon.None, 14, 44f), 44f), "取消", ReSekaiIcon.None, G.Look.Panel, false, null, null, 14)) CloseDialogs();
		}

		/// <summary>What the picked ones take: worked out in the background. False when it does not fit on the disk.</summary>
		private bool DrawSum(Rect r, Batch b, List<D.Item> items)
		{
			G.Round(r, 14f, G.Raised);
			Rect line = new Rect(r.x + 16f, r.center.y - 25f, r.width - 32f, 28f), under = new Rect(r.x + 16f, r.center.y + 3f, r.width - 32f, 20f);
			if (items.Count == 0)
			{
				G.Line(new Rect(line.x, r.y, line.width, r.height), b.Many && b.Ranges.All(t => !t.On) ? "请先选择" : b.Ranges.Where(t => t.On).All(t => t.None) ? b.Ranges.First(t => t.On).Empty ?? b.Nothing : b.Nothing, 13, G.TextDim);
				return false;
			}
			bool ready = estimated >= items.Count;
			G.Line(line, (!ready ? "正在计算大小，已知 " : estimateRough ? "至少下载 " : "下载 ") + Size(estimateBytes), 18, G.TextColor, true);
			long free = D.Space?.Free ?? -1L;
			double all = estimateBytes + (D.ConvertAtOnce ? estimateCopies : 0.0);
			string where = Application.isMobilePlatform ? "手机" : "磁盘";
			if (!ready) G.Line(under, $"{estimated}/{items.Count}" + (estimateError != null ? "，" + estimateError : string.Empty), 13, G.TextDim);
			else if (free >= 0L && all > free) G.Line(under, $"共需约 {Size(all)}，{where}只剩 {Size(free)}，放不下", 13, G.DangerText);
			else G.Line(under, (D.ConvertAtOnce ? $"转换贴图后共占约 {Size(all)}" : string.Empty) + (D.ConvertAtOnce && free >= 0L ? "，" : string.Empty) + (free >= 0L ? $"{where}剩余 {Size(free)}" : string.Empty), 13, G.TextDim);
			return free < 0L || all < free;
		}

		private CancellationTokenSource estimate;
		private string estimateFor, estimateError;
		private int estimated;
		private bool estimateRough;
		private double estimateBytes, estimateCopies;

		private void Estimate(string key, List<D.Item> items)
		{
			// The queue changing (a download finished) is no reason to begin again.
			string what = batchTab + "|" + items.Count + "|" + items.Aggregate(17, (sum, i) => unchecked(sum * 31 + (i.Id + i.options).GetHashCode()));
			if (estimateFor == what) return;
			estimateFor = what;
			estimate?.Cancel();
			estimate = new CancellationTokenSource();
			estimated = 0;
			estimateRough = false;
			estimateBytes = estimateCopies = 0.0;
			estimateError = null;
			var names = new HashSet<string>();
			var next = new Queue<D.Item>(items);
			var full = new List<D.Item>();
			for (int w = 0; w < 6; w++) EstimateSome(next, names, full, items.Count, estimate.Token).Forget();
		}

		private async UniTaskVoid EstimateSome(Queue<D.Item> next, HashSet<string> names, List<D.Item> full, int count, CancellationToken ct)
		{
			while (next.Count > 0 && !ct.IsCancellationRequested)
			{
				D.Item item = next.Dequeue();
				float began = Time.realtimeSinceStartup;
				try
				{
					List<string> list = D.RoughList(item);
					if (list != null) estimateRough = true;
					else
					{
						list = await D.ListAsync(item, ct);
						if (list.All(D.WasHere)) full.Add(item);
					}
					foreach (string name in list)
					{
						if (!names.Add(name) || D.IsHere(name)) continue;
						long size = D.SizeOf(new[] { name });
						estimateBytes += size;
						estimateCopies += size * CopyFactor(name);
					}
				}
				catch (OperationCanceledException)
				{
					return;
				}
				catch (Exception ex)
				{
					if (ct.IsCancellationRequested) return;
					// It fails again, with its reason, when it is its turn in the queue.
					estimateError = ReSekaiErrors.Describe(ex);
					Debug.LogWarning($"[ReSekaiDownloads] size of {item.Id}: {ex.Message}");
				}
				if (ct.IsCancellationRequested) return;
				estimated++;
				if (estimated == count && full.Count > 0)
				{
					// Nothing to download for these: they leave the choice, and those without a record get one.
					foreach (D.Item here in full)
					{
						covered.Add(here.Id + here.options);
						D.Adopt(here);
					}
					batchFor = null;
				}
				if (Time.realtimeSinceStartup - began > 0.004f) await UniTask.Yield();
			}
		}

		/// <summary>How much a converted copy takes against the download, measured: models carry the textures, the rest is only unpacked.</summary>
		private static double CopyFactor(string name) => name.Contains("/model/") ? 5.5 : 1.0;

		private void DrawClean()
		{
			bool compact = launcher.Compact;
			float pad = compact ? 16f : 24f;
			Rect box = Box(compact ? 640f : 560f, cleanHeight);
			if (Outside(box)) return;
			G.FloatingPanel(box);
			D.Usage u = D.Space ?? new D.Usage();
			var col = new G.Column(box.x + pad, box.y + (compact ? 12f : 20f), box.width - pad * 2f);
			G.Line(col.Take(28f, compact ? 8f : 14f), "清理缓存", 17, G.TextColor, true);
			var rows = new List<(int id, string name, string note, long size)>();
			if (D.Converts) rows.Add((0, "转换后的贴图", $"下次{app.Verb}前重新转换，不用联网", u.Converted));
			rows.Add((1, "零散文件", app.LooseNote, u.Loose));
			rows.Add((2, "全部缓存", D.Converts ? "所有 ReSekai 程序的缓存和下载都会删除，之后需要联网同步" : "下载也会删除，之后需要联网同步", u.Total));
			if (rows.All(t => t.id != cleanPick)) cleanPick = rows[0].id;
			for (int i = 0; i < rows.Count; i++)
			{
				if (Radio(col.Take(compact ? 50f : 56f, 6f), rows[i].name, rows[i].note, Size(rows[i].size), rows[i].id == cleanPick, 0x51E0 + i)) cleanPick = rows[i].id;
			}
			col.Space(6f);
			G.Line(col.Take(20f, compact ? 8f : 14f), "正在使用的文件会跳过。", 13, G.TextDim);
			var foot = new G.Row(col.Take(44f, compact ? 12f : 24f), 10f);
			bool was = GUI.enabled;
			int at = rows.FindIndex(t => t.id == cleanPick);
			GUI.enabled = was && !cleaning && !launcher.Busy && (rows[at].id == 2 || rows[at].size > 0L);
			if (G.Button(foot.FromRight(G.ButtonWidth("正在清理", ReSekaiIcon.None, 14, 44f)), cleaning ? "正在清理" : "清理", ReSekaiIcon.None, G.Look.Destructive, false, null, null, 14))
			{
				if (cleanPick == 2)
				{
					CloseDialogs();
					launcher.CleanCache();
				}
				else
				{
					bool copies = cleanPick == 0;
					Work(async () =>
					{
						string said = Freed(copies ? await D.DeleteCopiesAsync() : await D.DeleteLooseAsync());
						cleanOpen = false;
						return said;
					}).Forget();
				}
			}
			GUI.enabled = was;
			if (G.Button(foot.FromRight(G.ButtonWidth("取消", ReSekaiIcon.None, 14, 44f)), "取消", ReSekaiIcon.None, G.Look.Panel, false, null, null, 14)) CloseDialogs();
			if (Event.current.type == EventType.Repaint) cleanHeight = col.Y - box.y;
		}

		// ------------------------------------------------------------------ settings card

		internal void DrawSettings(ReSekaiLauncher.Sheet s)
		{
			s.Begin("downloads", "下载");
			s.Label("同时下载的文件数");
			int now = Array.IndexOf(D.ParallelChoices, D.Parallel);
			int pick = G.Segmented(s.Take(G.LargeControlHeight + 4f, 14f), D.ParallelChoices.Select(n => n.ToString()).ToArray(), now, 14);
			if (pick >= 0 && pick != now) D.Parallel = D.ParallelChoices[pick];
			bool Toggle(string label, bool on, string note)
			{
				if (G.SwitchButton(s.Take(G.LargeControlHeight, 6f), label, on, G.Look.Panel, 13, null, 14f)) on = !on;
				s.Note(note, null, 14f);
				return on;
			}
			bool playing = Toggle(app.Playing + "继续下载", D.WhilePlaying, $"关闭时会自动暂停，回到{Own}页后继续。");
			if (playing != D.WhilePlaying) D.WhilePlaying = playing;
			if (D.Converts)
			{
				bool convert = Toggle("下载后立即转换贴图", D.ConvertAtOnce, $"首次{app.Verb}不用再等待；关闭时改在首次{app.Verb}前转换。");
				if (convert != D.ConvertAtOnce) D.ConvertAtOnce = convert;
			}
			else
			{
				bool mobile = Toggle("使用移动网络下载", D.OnMobileData, $"关闭时只在 Wi-Fi 下自动下载；{app.Verb}时的下载不受影响。");
				if (mobile != D.OnMobileData) D.OnMobileData = mobile;
			}
			bool auto = Toggle("游戏更新后自动补下", D.AutoUpdate, $"只补已下载的{app.Noun}中有变化的文件。");
			if (auto != D.AutoUpdate) D.AutoUpdate = auto;
			s.End();
		}
	}
}
