using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace ReSekai
{
	/// <summary>
	/// Where a server's tables and resources come from, to choose from: the presets with their addresses (to read and to
	/// copy, not to change), or an address of the user's own; 测试 says whether a source has what is needed. The same on the
	/// settings page of every app, where a choice holds at once, and in SekaiMV's dialog of each server, which saves.
	/// Whatever is chosen, and whatever the test says, takes the same place.
	/// </summary>
	public sealed class ReSekaiSourceEditor
	{
		private const float HelpLine = 19f;

		private readonly ReSekaiServer server;

		/// <summary>主数据 or 资源.</summary>
		private sealed class Item
		{
			public string Name, Field;
			public string[] Labels;
			public int Own;            // the index of 自定义
			public int Picked;
			public string Typed;
			public bool Testing;
			public string Tested;      // the address the result is about
			public bool Passed;
			public string Result;
		}

		private readonly Item tables, files;
		private CancellationTokenSource cts = new CancellationTokenSource();

		public ReSekaiSourceEditor(ReSekaiServer server)
		{
			this.server = server;
			tables = new Item { Name = "主数据", Field = "rs-tables-" + server.Key, Labels = ReSekaiServer.TableNames, Own = ReSekaiServer.CustomTables, Picked = server.TableSource, Typed = server.OwnTableUrl ?? PlayerPrefs.GetString(PrefTyped, string.Empty) };
			files = new Item { Name = "资源", Field = "rs-files-" + server.Key, Labels = ReSekaiServer.FileNames, Own = ReSekaiServer.CustomFiles, Picked = server.FileSource, Typed = server.OwnFileUrl };
		}

		/// <summary>The last address typed for the tables, for choosing 自定义 again after a preset.</summary>
		private string PrefTyped => "RESEKAI_SOURCE_" + server.Key + "_typed";

		/// <summary>The address shown: the preset's, or what is typed.</summary>
		private string Url(Item item) => item.Picked == item.Own ? item.Typed.Trim() : item == tables ? server.TableUrls[item.Picked] : server.FileUrl(item.Picked);

		private bool IsValid(Item item) => item.Picked != item.Own || ReSekaiServer.Clean(item.Typed) != null;

		public bool CanSave => IsValid(tables) && IsValid(files);

		/// <summary>True when that changed something.</summary>
		public bool Save()
		{
			bool changed = SaveTables();
			return SaveFiles() || changed;
		}

		private bool SaveTables()
		{
			if (!IsValid(tables)) return false;
			string url = tables.Picked == tables.Own ? ReSekaiServer.Clean(tables.Typed) : server.TableUrls[tables.Picked];
			if (tables.Picked == tables.Own) PlayerPrefs.SetString(PrefTyped, url);
			if (server.TableUrl == url) return false;
			server.TableUrl = url;
			return true;
		}

		private bool SaveFiles()
		{
			if (!IsValid(files)) return false;
			string own = files.Picked == files.Own ? ReSekaiServer.Clean(files.Typed) : server.OwnFileUrl;
			if (server.FileSource == files.Picked && server.OwnFileUrl == own) return false;
			server.OwnFileUrl = own;
			server.FileSource = files.Picked;
			return true;
		}

		/// <summary>Stops a test that is under way; the editor is not drawn any more.</summary>
		public void Close()
		{
			cts.Cancel();
			cts.Dispose();
			cts = new CancellationTokenSource();
			tables.Testing = files.Testing = false;
		}

		/// <param name="live">A choice holds at once (there is nothing to save it with).</param>
		public void DrawTables(ref G.Column col, bool compact, bool live, string note = null)
		{
			if (Draw(ref col, tables, server.State.Tables, compact, note) && live) SaveTables();
		}

		public void DrawFiles(ref G.Column col, bool compact, bool live, string note = null)
		{
			if (Draw(ref col, files, server.State.List, compact, note) && live) SaveFiles();
		}

		/// <summary>One of the two; true when something was chosen or typed.</summary>
		private bool Draw(ref G.Column col, Item item, ReSekaiSyncState.Part state, bool compact, string note)
		{
			bool changed = false, enabled = GUI.enabled, repaint = Event.current.type == EventType.Repaint;
			bool offered = item == tables || ReSekaiSource.Offered;

			// The name, and at the right end what the last sync made of it.
			Rect head = col.Take(compact ? 22f : 26f, compact ? 2f : 8f);
			(string status, bool bad) = Status(state);
			float left = G.Title(head, item.Name, 15) + 12f;
			if (!compact && note != null)
			{
				G.Line(new Rect(head.x + left, head.y + 1f, head.width * 0.5f - left, head.height), note, 12, G.TextDim);
				left = head.width * 0.5f + 8f;
			}
			G.Line(new Rect(head.x + left, head.y + 1f, head.width - left, head.height), status, 12, bad ? G.DangerText : G.TextDim, false, TextAnchor.MiddleRight);

			int picked = G.Segmented(col.Take(compact ? 38f : G.LargeControlHeight, compact ? 4f : 8f), item.Labels, item.Picked, compact ? 12 : 14, off: offered ? null : (Func<int, bool>)(i => i != 0));
			if (picked >= 0 && picked != item.Picked)
			{
				item.Picked = picked;
				GUIUtility.keyboardControl = 0;
				if (picked == item.Own) GUI.FocusControl(item.Field);
				changed = true;
			}

			var row = new G.Row(col.Take(G.LargeControlHeight, compact ? 2f : 6f), 6f);
			bool valid = IsValid(item);
			Rect copy = row.FromRight(40f, 40f), test = row.FromRight(64f, 40f);
			row.Right -= 4f;
			Rect address = row.Rest();
			if (item.Picked == item.Own)
			{
				string typed = G.TextField(address, item.Field, item.Typed, 300, "https://", ReSekaiIcon.None, ReSekaiFont.Mono, false, TextAnchor.MiddleLeft, 12);
				if (typed != item.Typed)
				{
					item.Typed = typed;
					changed = true;
				}
			}
			else Address(address, Url(item), compact ? 11 : 12);
			GUI.enabled = enabled && valid && !item.Testing;
			if (G.Button(test, item.Testing ? "测试中" : "测试", ReSekaiIcon.None, G.Look.Panel, false, null, null, 13, key: 0x7E57 + (item == tables ? 0 : 1))) TestAsync(item).Forget();
			GUI.enabled = enabled && valid && !ReSekaiWeb.Active;
			if (G.Button(copy, null, ReSekaiIcon.Copy, G.Look.Ghost, false, "复制地址", key: 0xC0B7 + (item == tables ? 0 : 1)))
			{
				GUIUtility.systemCopyBuffer = Url(item);
				ReSekaiLauncher.Shown?.Say("已复制地址", ReSekaiToastKind.Success);
			}
			GUI.enabled = enabled;

			(string help, Color color) = Help(item, state, offered);
			// Two lines are kept for it, three where they are short.
			Rect lines = col.Take(HelpLine * (col.W < 380f ? 3f : 2f), 0f);
			if (repaint)
			{
				if (item.Result != null && help == item.Result)
				{
					ReSekaiIcons.Draw(new Rect(lines.x, lines.y, 16f, HelpLine), item.Passed ? ReSekaiIcon.Check : ReSekaiIcon.Warning, color, 14f);
					lines.xMin += 22f;
				}
				G.Paragraph(lines, help, 12, color);
				if (G.ParagraphHeight(help, 12, lines.width) > lines.height + 2f && G.Hover(lines)) G.SetTip(help);
			}
			return changed;
		}

		/// <summary>A preset's address: on two lines when it is long, broken after a slash.</summary>
		private static void Address(Rect r, string url, int size)
		{
			if (Event.current.type != EventType.Repaint) return;
			r.xMin += 4f;
			if (G.Measure(url, size, false, ReSekaiFont.Mono) <= r.width)
			{
				G.Text(r, url, size, G.TextDim, false, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
				return;
			}
			int cut = 0;
			for (int i = url.IndexOf('/'); i >= 0 && i < url.Length - 1; i = url.IndexOf('/', i + 1))
			{
				if (G.Measure(url.Substring(0, i + 1), size, false, ReSekaiFont.Mono) > r.width) break;
				cut = i + 1;
			}
			float half = r.height / 2f;
			G.Text(new Rect(r.x, r.y + 3f, r.width, half - 3f), url.Substring(0, cut), size, G.TextDim, false, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
			G.PathLine(new Rect(r.x, r.y + half, r.width, half - 3f), url.Substring(cut), size, G.TextDim);
		}

		private (string, bool) Status(ReSekaiSyncState.Part p)
		{
			if (!server.On) return ("未开启", false);
			if (p.Running) return ("正在下载 " + p.Amount, false);
			if (p.Error != null) return ("下载失败", true);
			if (p.Version != null) return ("已同步 " + p.Version, false);
			return (server.State.Running ? "等待下载" : "未同步", false);
		}

		private (string, Color) Help(Item item, ReSekaiSyncState.Part state, bool offered)
		{
			string url = Url(item);
			bool own = item.Picked == item.Own;
			if (own && item.Typed.Trim().Length > 0 && !IsValid(item)) return ("地址需以 http:// 或 https:// 开头。", G.DangerText);
			if (item.Testing) return ("正在测试…", G.TextDim);
			if (item.Result != null && item.Tested == url) return (item.Result, item.Passed ? G.TextColor : G.DangerText);
			bool inUse = item == tables ? url == server.TableUrl : item.Picked == server.FileSource;
			if (server.On && inUse && state.Error != null && !state.Running) return (state.Error + "可稍后重试，或选择其他来源后重新同步。", G.DangerText);
			if (item == tables)
			{
				if (own) return ("填写主数据的地址。点击「测试」可检查版本文件和所需的数据表。", G.TextDim);
				if (item.Picked > 0 && server.Repository != null) return ($"MoeSekai 的 GitHub 仓库没有{server.Name}的数据，此处为 Haruki 的仓库，仅在手动选择时使用。", G.TextDim);
				return (server.TableStandIns.Length > 1 ? "无法连接或速度过慢时，自动换用其他来源。" : "无法连接时不会自动换用其他来源。", G.TextDim);
			}
			if (!offered) return ("Mac 版使用的游戏资源仅官方服务器提供，因此固定从官方服务器下载。", G.TextDim);
			if (own) return ("填写资源的地址，目录结构需与 MoeSekai 镜像相同（index/android.json 和 android/）。", G.TextDim);
			if (item.Picked == ReSekaiServer.OfficialFiles) return ("从官方服务器下载。", G.TextDim);
			if (inUse && server.UsesStandIn) return ("镜像暂不可用或尚未更新，本次已改用官方服务器；下次同步时会优先尝试镜像。", G.WarnColor);
			return ("无法连接或尚未更新时，自动改用官方服务器。", G.TextDim);
		}

		private async UniTaskVoid TestAsync(Item item)
		{
			string url = Url(item), address = item.Picked == item.Own ? ReSekaiServer.Clean(item.Typed) : url;
			CancellationToken ct = cts.Token;
			item.Testing = true;
			item.Result = null;
			try
			{
				(bool ok, string text) = item == tables ? await server.TestTablesAsync(address, ct) : await server.TestFilesAsync(item.Picked, address, ct);
				item.Tested = url;
				item.Passed = ok;
				item.Result = text;
			}
			catch (OperationCanceledException)
			{
			}
			finally
			{
				if (!ct.IsCancellationRequested) item.Testing = false;
			}
		}
	}
}
