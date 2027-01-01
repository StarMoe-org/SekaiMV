using System;
using System.Linq;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace ReSekai
{
	/// <summary>
	/// The settings page's card 区服: which servers are switched on, how their sync goes, and 主区服. Each server's own data
	/// sources are in a dialog behind 数据来源. Whatever a row says or offers has its place at all times. For an app with
	/// the switches (<see cref="ReSekaiServers"/>), in place of the launcher's card 数据来源.
	/// </summary>
	public sealed class ReSekaiServersCard
	{
		/// <summary>What the app says and does.</summary>
		public sealed class App
		{
			/// <summary>Under the title; under 主区服; beside 主数据 and 资源 in the dialog.</summary>
			public string Note, MainNote, TablesNote, FilesNote;

			/// <summary>Nothing runs that the switches would disturb.</summary>
			public Func<bool> Idle;

			public Func<bool> Online;

			/// <summary>The servers whose content is on the page now, and 主区服 among them.</summary>
			public Func<ReSekaiServer[]> Open;
			public Func<ReSekaiServer> Main;

			public Action<ReSekaiServer> SetMain;
			public Action<ReSekaiServer, bool> Switch;

			/// <summary>Syncs one server anew.</summary>
			public Action<ReSekaiServer> Sync;
		}

		/// <summary>The card's key for ReSekaiLauncher.</summary>
		public const string Key = "servers";

		private const float ServerRowHeight = 56f;

		private static readonly string[] ServerNames = ReSekaiServers.All.Select(s => s.Name).ToArray();

		private readonly App app;
		private readonly ReSekaiLauncher launcher;

		public ReSekaiServersCard(ReSekaiLauncher launcher, App app)
		{
			this.launcher = launcher;
			this.app = app;
		}

		/// <summary>The dialog 数据来源 is up: the app draws it over everything (ReSekaiLauncher.BeginModal, <see cref="DrawDialog"/>).</summary>
		public bool IsOpen => sourcesOf != null;

		/// <summary>The server whose data sources are being edited, null when the dialog is closed.</summary>
		private ReSekaiServer sourcesOf;
		private ReSekaiSourceEditor sourceEditor;
		private Vector2 sourceScroll;
		private float sourceHeight = 320f;

		public void Draw(ReSekaiLauncher.Sheet s)
		{
			s.Begin(Key, "区服");
			s.Note(app.Note, null, 8f);
			bool was = GUI.enabled, idle = app.Idle(), narrow = s.Width < 460f;
			for (int i = 0; i < ReSekaiServers.All.Length; i++) DrawServerRow(s.Take(ServerRowHeight, 0f), ReSekaiServers.All[i], i, idle, narrow);

			s.Y += 12f;
			s.Label("主区服");
			GUI.enabled = was && idle;
			ReSekaiServer[] open = app.Open();
			int picked = G.Segmented(s.Take(G.SegmentedHeight, 6f), ServerNames, Array.IndexOf(ReSekaiServers.All, app.Main()), off: i => !open.Contains(ReSekaiServers.All[i]));
			GUI.enabled = was;
			if (picked >= 0 && ReSekaiServers.All[picked] != app.Main()) app.SetMain(ReSekaiServers.All[picked]);
			s.Note(app.MainNote);
			s.End();
		}

		private void DrawServerRow(Rect r, ReSekaiServer server, int index, bool idle, bool narrow)
		{
			bool was = GUI.enabled, on = ReSekaiServers.IsOn(server), last = on && !ReSekaiServers.CanSwitchOff(server);
			ReSekaiSyncState.Part now = server.State.Current;
			bool failed = on && server.State.Failed && !ReSekaiServers.IsQueued(server);
			if (index > 0) G.Fill(new Rect(r.x, r.y, r.width, 1f), G.Hairline);

			var row = new G.Row(r, 10f);
			Rect toggle = row.FromRight(44f, 24f);
			GUI.enabled = was && idle && !last;
			bool wanted = G.Switch(toggle, on, 0x5E40 + index, last ? "至少开启一个区服" : on ? "关闭" + server.Name : "开启" + server.Name);
			GUI.enabled = was;
			if (wanted != on && idle && !last) app.Switch(server, wanted);
			string source = narrow ? "来源" : "数据来源";
			if (G.Button(row.FromRight(G.ButtonWidth(source, ReSekaiIcon.None, 13, G.ControlHeight, null, ReSekaiIcon.None, null, false, 14f), G.ControlHeight), source, ReSekaiIcon.None, G.Look.Panel, false, narrow ? server.Name + "的数据来源" : null, null, 13, key: 0x5E50 + index)) OpenSources(server);
			// 重试 has its place also when there is nothing to retry.
			Rect retry = row.FromRight(narrow ? G.ControlHeight : 60f, G.ControlHeight);
			if (failed && G.Button(retry, narrow ? null : "重试", narrow ? ReSekaiIcon.Refresh : ReSekaiIcon.None, G.Look.Tinted, false, "重新下载" + server.Name + "的数据", null, 13, key: 0x5E60 + index)) SyncServer(server);

			if (Event.current.type != EventType.Repaint) return;
			Rect text = row.Rest();
			(string says, bool bad) = ServerStatus(server, on, failed, narrow);
			G.Line(new Rect(text.x, r.y + 7f, text.width, 22f), server.Name, 14, on ? G.TextColor : G.TextDim, true);
			Rect line = new Rect(text.x, r.y + 29f, text.width, 20f);
			G.Line(line, says, 12, bad ? G.DangerText : G.TextDim);
			if (G.Hover(line) && G.Fit(says, line.width, 12) != says) G.SetTip(says);
			if (!on || now == null || !now.Running) return;
			Rect bar = new Rect(r.x, r.yMax - 4f, r.width, 3f);
			G.Round(bar, 1.5f, G.Raised);
			if (now.Fraction > 0f) G.Round(new Rect(bar.x, bar.y, Mathf.Max(3f, bar.width * now.Fraction), bar.height), 1.5f, G.AccentFill);
		}

		/// <summary>What is here of a server and what its sync does, on one line.</summary>
		private (string, bool) ServerStatus(ReSekaiServer server, bool on, bool failed, bool narrow)
		{
			ReSekaiSyncState state = server.State;
			ReSekaiSyncState.Part now = state.Current;
			if (!on)
			{
				if (ReSekaiServers.IsHere(server)) return ("未开启，数据已保存在本机", false);
				bool official = server.FileSource == ReSekaiServer.OfficialFiles, japan = server == ReSekaiServers.Japan;
				int list = official ? japan ? 34 : 24 : japan ? 15 : 13;
				return (narrow ? $"未开启，首次需下载约 {3 + list} MB" : $"未开启，首次开启需下载主数据约 3 MB、资源清单约 {list} MB", false);
			}
			if (now != null && now.Running) return (narrow ? $"{now.Name} {now.Amount}" : $"正在下载{now.Name}（{(now == state.Tables ? 1 : 2)}/2），{now.Amount}", false);
			// A failure at once is still seen to be a new one.
			if (ReSekaiServers.IsQueued(server) || server == retried && Time.unscaledTime - retriedAt < 0.8f) return ("等待下载", false);
			bool here = app.Open().Contains(server);
			if (failed)
			{
				string what = now.Name + (here ? "更新失败" : "下载失败");
				return (narrow ? what : $"{what}：{now.Error.TrimEnd('。')}" + (here ? "，正在使用已保存的数据" : string.Empty), true);
			}
			if (!here) return (ReSekaiServers.IsHere(server) ? "正在读取数据" : app.Online() ? "尚未同步" : "离线，尚无数据", false);
			return ((app.Online() ? "已同步" : "离线") + $"，主数据 {state.Tables.Version}" + (narrow ? string.Empty : $"，资源 {state.List.Version}"), false);
		}

		private ReSekaiServer retried;
		private float retriedAt;

		private void SyncServer(ReSekaiServer server)
		{
			retried = server;
			retriedAt = Time.unscaledTime;
			app.Sync(server);
		}

		private void OpenSources(ReSekaiServer server)
		{
			sourcesOf = server;
			sourceEditor = new ReSekaiSourceEditor(server);
			sourceScroll = Vector2.zero;
		}

		public void Close()
		{
			sourceEditor?.Close();
			sourceEditor = null;
			sourcesOf = null;
		}

		/// <summary>数据来源 of one server: nothing is changed before 保存.</summary>
		public void DrawDialog()
		{
			const float pad = 24f;
			bool compact = launcher.Compact;
			float head = compact ? 50f : 60f, foot = compact ? 60f : 72f;
			Rect full = G.Area;
			bool two = compact && full.width >= 720f;
			float w = Mathf.Min(two ? 760f : 640f, full.width - 32f);
			float h = Mathf.Min(head + sourceHeight + foot, full.height - 16f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			G.FloatingPanel(panel, 20f);
			G.Text(new Rect(panel.x + pad, panel.y, panel.width - 100f, head), sourcesOf.Name + "：数据来源", 17, G.TextColor, true);
			bool close = G.Button(new Rect(panel.xMax - 56f, panel.y + (head - 40f) / 2f, 40f, 40f), null, ReSekaiIcon.Close, G.Look.Ghost, false, "关闭");

			Rect view = new Rect(panel.x + pad, panel.y + head, panel.width - pad - 12f, panel.height - head - foot);
			float width = Mathf.Min(G.BeginScroll(33, view, ref sourceScroll, sourceHeight), panel.width - pad * 2f), bottom;
			if (two)
			{
				float half = (width - 24f) / 2f;
				var left = new G.Column(0f, 2f, half);
				var right = new G.Column(half + 24f, 2f, half);
				sourceEditor.DrawTables(ref left, true, false, app.TablesNote);
				sourceEditor.DrawFiles(ref right, true, false, app.FilesNote);
				bottom = Mathf.Max(left.Y, right.Y);
			}
			else
			{
				var col = new G.Column(0f, 2f, width);
				sourceEditor.DrawTables(ref col, compact, false, app.TablesNote);
				col.Space(compact ? 10f : 20f);
				sourceEditor.DrawFiles(ref col, compact, false, app.FilesNote);
				bottom = col.Y;
			}
			G.EndScroll();
			if (Event.current.type == EventType.Repaint) sourceHeight = bottom + 8f;

			Rect bar = new Rect(panel.x + pad, panel.yMax - foot, panel.width - pad * 2f, foot);
			G.Fill(new Rect(panel.x + 1f, bar.y, panel.width - 2f, 1f), G.Hairline);
			var row = new G.Row(bar, 10f);
			string save = ReSekaiServers.IsOn(sourcesOf) ? "保存并同步" : "保存";
			float saveWidth = G.ButtonWidth("保存并同步", ReSekaiIcon.None, 14, G.LargeControlHeight, null, ReSekaiIcon.None, null, true, 24f);
			bool was = GUI.enabled;
			GUI.enabled = was && sourceEditor.CanSave && !launcher.Busy;
			bool saved = G.Button(row.FromRight(saveWidth, G.LargeControlHeight), save, ReSekaiIcon.None, G.Look.Accent, false, null, null, 14);
			GUI.enabled = was;
			close |= G.Button(row.FromRight(88f, G.LargeControlHeight), "取消", ReSekaiIcon.None, G.Look.Line, false, null, null, 14);
			if (saved)
			{
				ReSekaiServer server = sourcesOf;
				sourceEditor.Save();
				Close();
				if (ReSekaiServers.IsOn(server)) SyncServer(server);
			}
			else if (close) Close();
		}
	}
}
