using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using D = ReSekai.ReSekaiDownloads;
using G = ReSekai.ReSekaiGui;

namespace ReSekai
{
	/// <summary>
	/// The download button of an app's own page, for the one thing chosen there: 下载 34.5 MB, 排队第 2, 下载中 37%, 已下载,
	/// 更新, 重试下载. It keeps one width through all of them.
	/// </summary>
	public sealed class ReSekaiDownloadButton
	{
		private readonly ReSekaiLauncher launcher;
		private D.Item item;
		private string choice;
		private int version = -1;
		private float next, since;
		private CancellationTokenSource listing;

		public ReSekaiDownloadButton(ReSekaiLauncher launcher)
		{
			this.launcher = launcher;
		}

		/// <summary>What of the chosen one is not here; -1 while that is not known.</summary>
		public long Missing { get; private set; } = -1L;

		/// <summary>The app has 下载 (not in a browser).</summary>
		public bool On => launcher.Downloads != null;

		public D.Item Item => item;

		/// <summary>The chosen one's entry in the queue, else null.</summary>
		public D.Item Queued => item == null ? null : D.Queue.FirstOrDefault(i => i.kind == item.kind && i.key == item.key);

		/// <summary>播放 was pressed for it and waits for the files.</summary>
		public bool Waiting => On && D.Queue.Count > 0 && Queued?.Waiting == true;

		/// <summary>The chosen one with the chosen options is here in full.</summary>
		public bool Here => Missing == 0L;

		/// <summary>
		/// Every Layout pass. <paramref name="chosen"/> tells one choice from another; the item is made when it changes and
		/// looked at again twice a second (what the options stand for can change). Its files are worked out once the choice
		/// rests, unless <paramref name="look"/> is false (offline, busy, or too much to fetch only for a size).
		/// </summary>
		public void Refresh(string chosen, Func<D.Item> make, bool look)
		{
			if (!On) return;
			float now = Time.unscaledTime;
			if (chosen != choice)
			{
				choice = chosen;
				since = now;
				Missing = -1L;
				listing?.Cancel();
				listing = null;
				item = null;
			}
			else if (version == D.Version && now < next) return;
			version = D.Version;
			next = now + 0.5f;
			item = make();
			if (item == null) return;
			List<string> names = D.KnownList(item);
			if (names != null) Missing = D.MissingBytes(item, names);
			else
			{
				// Downloaded before with the same options: here, as far as the last look at the disk goes, until its files are worked out.
				D.Item done = D.DownloadedOf(item.kind, item.key);
				if (done != null && done.State == D.State.Done && done.options == item.options) Missing = 0L;
				if (listing == null && look && now - since >= 0.3f && D.RoughList(item) == null)
				{
					listing = new CancellationTokenSource();
					ListAsync(item, listing).Forget();
				}
			}
		}

		private async UniTaskVoid ListAsync(D.Item wanted, CancellationTokenSource source)
		{
			try
			{
				await D.ListAsync(wanted, source.Token);
				if (listing == source) listing = null;
			}
			catch (OperationCanceledException)
			{
				// Another choice, or a sync meanwhile: then it is asked for again.
				if (listing == source) listing = null;
			}
			catch (Exception ex)
			{
				// Asked for again only with another choice; pressing the button tells the reason.
				Debug.LogWarning($"[ReSekaiDownloads] files of {wanted.Id}: {ex.Message}");
			}
		}

		public static float Width(float height, float padding = 16f)
		{
			return Mathf.Max(G.ButtonWidth("更新 88.8 MB", ReSekaiIcon.Refresh, 14, height, null, ReSekaiIcon.None, null, false, padding), G.ButtonWidth("下载中 88%", ReSekaiIcon.Refresh, 14, height, null, ReSekaiIcon.None, null, false, padding));
		}

		/// <summary>The button. <paramref name="add"/> makes the item to download; with <paramref name="icon"/> there is only room for the icon.</summary>
		public void Draw(Rect r, bool online, Func<D.Item> add, bool icon = false)
		{
			D.Item queued = Queued;
			bool was = GUI.enabled, ring = false;
			string text;
			ReSekaiIcon sign = ReSekaiIcon.None;
			G.Look look = G.Look.Panel;
			if (queued != null && queued.State != D.State.Failed)
			{
				look = G.Look.Tinted;
				if (D.Holding == D.Hold.Paused && !queued.Waiting && queued.State != D.State.Converting)
				{
					sign = ReSekaiIcon.Pause;
					text = "已暂停" + (queued.State == D.State.Downloading ? " " + Mathf.FloorToInt(queued.Progress * 100f) + "%" : string.Empty);
				}
				else if (queued.State == D.State.Queued)
				{
					int place = D.PlaceOf(queued);
					sign = ReSekaiIcon.Clock;
					text = place > 1 ? "排队第 " + place : "即将下载";
				}
				else
				{
					ring = true;
					text = (queued.State == D.State.Converting ? "转换 " : "下载中 ") + Mathf.FloorToInt(queued.Progress * 100f) + "%";
				}
			}
			else if (queued != null)
			{
				look = G.Look.Danger;
				sign = ReSekaiIcon.Refresh;
				text = "重试下载";
			}
			else if (Missing == 0L)
			{
				look = G.Look.Tinted;
				sign = ReSekaiIcon.Check;
				text = "已下载";
			}
			else
			{
				bool stale = item != null && D.DownloadedOf(item.kind, item.key)?.State == D.State.Stale;
				sign = stale ? ReSekaiIcon.Refresh : ReSekaiIcon.Download;
				text = (stale ? "更新" : "下载") + (Missing > 0L ? " " + ReSekaiDownloadsPage.Size(Missing) : string.Empty);
				GUI.enabled = was && item != null && online;
			}
			const string ringRoom = "　   ";
			bool pressed = G.Button(r, icon ? null : ring ? ringRoom + text : text, sign, look, false, icon ? text : null, null, 14, key: 0x51C7);
			GUI.enabled = was;
			if (ring)
			{
				float x = icon ? r.center.x - 9f : r.center.x - G.Measure(ringRoom + text, 14) / 2f;
				ReSekaiDownloadsPage.Ring(new Rect(x, r.y, 18f, r.height), queued.Progress);
			}
			if (!pressed) return;
			if (queued != null && queued.State != D.State.Failed) launcher.Downloads.Show(queued);
			else if (queued == null && Missing == 0L)
			{
				D.Adopt(item);
				D.Item done = D.DownloadedOf(item.kind, item.key);
				if (done != null) launcher.Downloads.Show(done);
			}
			else D.Add(add());
		}

		/// <summary>The longest of these that fits the width, else the last one.</summary>
		public static string Fit(float width, int size, params string[] lines) => lines.FirstOrDefault(l => G.Measure(l, size) <= width) ?? lines[lines.Length - 1];

		/// <summary>One line on the chosen one's files, beside the button that has the size or the percentage; <paramref name="word"/> is what the app does with it (播放).</summary>
		public string Line(string word)
		{
			D.Item queued = Queued;
			if (queued != null)
			{
				if (queued.State == D.State.Failed) return "下载失败：" + queued.error;
				if (D.Holding == D.Hold.Network) return $"连接失败，{D.RetryIn} 秒后重试";
				if (queued.Waiting) return $"下载完自动{word}";
				switch (queued.State)
				{
				case D.State.Downloading:
					return $"{ReSekaiDownloadsPage.Size(queued.DoneBytes)} / {ReSekaiDownloadsPage.Size(queued.Total)}";
				case D.State.Converting:
					return queued.ToConvert > 0 ? $"转换贴图 {queued.Converted}/{queued.ToConvert}" : "等待转换贴图";
				case D.State.Queued:
					int ahead = D.PlaceOf(queued) - 1;
					return ahead > 0 ? $"前面还有 {ahead} 项" : string.Empty;
				default:
					return ReSekaiDownloadsPage.LineOf(queued);
				}
			}
			if (Missing == 0L) return $"不联网也能{word}";
			return Missing > 0L ? $"{word}前需下载 {ReSekaiDownloadsPage.Size(Missing)}" : $"{word}时先下载缺少的文件";
		}
	}
}
