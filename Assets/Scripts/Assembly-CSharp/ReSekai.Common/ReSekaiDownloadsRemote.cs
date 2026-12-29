using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using D = ReSekai.ReSekaiDownloads;

namespace ReSekai
{
	/// <summary>The remote control's tool for 下载; an app with <see cref="ReSekaiLauncher.Host.Downloads"/> adds it to its own.</summary>
	public sealed partial class ReSekaiRemote
	{
		private static List<Tool> DownloadTools(string kinds)
		{
			return new List<Tool>
			{
				new Tool
				{
					Name = "downloads", Run = (r, c) => r.Downloads(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"status\",\"list\",\"add\",\"cancel\",\"first\",\"pause\",\"resume\",\"delete\",\"clean_copies\",\"clean_loose\"],\"default\":\"status\"},"
						+ "\"kind\":{\"type\":\"string\",\"description\":\"" + kinds + "\"},\"keys\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"编号\"},\"names\":{\"type\":\"boolean\",\"default\":false,\"description\":\"list 时也列出文件名和大小（MB）\"}}"),
					Description = "预下载：查看队列和已下载的内容（status），列出文件和大小但不下载（list），加入队列（add）、取消（cancel）、排到最前（first）、暂停和继续、删除已下载的（delete）、清理转换后的贴图或零散文件。只能在列表页使用。"
				}
			};
		}

		private IEnumerator Downloads(Call c)
		{
			ReSekaiDownloadsPage page = ReSekaiDownloadsPage.Current;
			if (page == null || !D.Supported || !ReSekaiSync.IsReady) throw new InvalidOperationException("列表页还没有就绪");
			string action = (string)c.Args["action"] ?? "status", kind = (string)c.Args["kind"] ?? string.Empty;
			string[] keys = (c.Args["keys"] as JArray)?.Select(k => (string)k).ToArray() ?? Array.Empty<string>();
			D.Item Make(string key) => page.Info.Make?.Invoke(kind, key) ?? throw new ArgumentException($"没有 {kind} {key}");
			D.Item Queued(string key) => D.Queue.FirstOrDefault(i => i.kind == kind && i.key == key) ?? throw new ArgumentException($"队列里没有 {kind} {key}");
			UniTask<string>? job = null;
			switch (action)
			{
			case "status":
				break;
			case "list":
				job = Lists(keys.Select(Make).ToList(), (bool?)c.Args["names"] ?? false);
				break;
			case "add":
				D.AddAll(keys.Select(Make).ToList());
				break;
			case "cancel":
				foreach (string key in keys) D.Cancel(Queued(key));
				break;
			case "first":
				foreach (string key in keys) D.First(Queued(key));
				break;
			case "pause":
			case "resume":
				D.Pause(action == "pause");
				break;
			case "delete":
				job = Said(D.DeleteAsync(keys.Select(k => D.DownloadedOf(kind, k) ?? throw new ArgumentException($"没有下载 {kind} {k}")).ToList()));
				break;
			case "clean_copies":
				job = Said(D.DeleteCopiesAsync());
				break;
			case "clean_loose":
				job = Said(D.DeleteLooseAsync());
				break;
			default:
				throw new ArgumentException("没有 " + action + " 这个动作");
			}
			string said = null;
			if (job is UniTask<string> running)
			{
				running = running.Preserve();
				while (running.Status == UniTaskStatus.Pending) yield return null;
				said = running.GetAwaiter().GetResult();
			}
			D.Usage space = D.Space;
			c.Json(new JObject
			{
				["result"] = said, ["hold"] = D.Holding.ToString(), ["error"] = D.Holding == D.Hold.Network ? D.LastError : null, ["speed_mb"] = Math.Round(D.Speed / 1048576.0, 2), ["left_mb"] = Mb(D.Left),
				["queue"] = new JArray(D.Queue.Take(50).Select(i => new JObject
				{
					["id"] = i.Id, ["title"] = i.title, ["state"] = i.State.ToString(), ["progress"] = Math.Round(i.Progress, 3), ["files"] = $"{i.FilesDone}/{i.Files}", ["mb"] = Mb(i.Total), ["error"] = i.error
				})),
				["queued"] = D.Queue.Count,
				["downloaded"] = new JArray(D.Downloaded.Select(i => new JObject
				{
					["id"] = i.Id, ["title"] = i.title, ["note"] = i.note, ["state"] = i.State.ToString(), ["mb"] = Mb(i.bytes), ["files"] = i.bundles.Count, ["missing"] = i.Missing?.Count ?? 0
				})),
				["space_mb"] = space == null ? null : new JObject
				{
					["mine"] = Mb(space.Mine), ["shared"] = Mb(space.MineShared), ["converted"] = Mb(space.Converted), ["data"] = Mb(space.Data), ["loose"] = Mb(space.Loose), ["other_apps"] = Mb(space.Other), ["free"] = Mb(space.Free)
				}
			});
		}

		private static double Mb(double bytes) => Math.Round(bytes / 1048576.0, 1);

		private static async UniTask<string> Said(UniTask<(long freed, int kept)> job)
		{
			(long freed, int kept) = await job;
			return $"freed {Mb(freed)} MB, kept {kept}";
		}

		private static async UniTask<string> Lists(List<D.Item> items, bool files)
		{
			var lines = new List<string>();
			var all = new HashSet<string>();
			foreach (D.Item item in items)
			{
				List<string> names = await D.ListAsync(item, System.Threading.CancellationToken.None);
				all.UnionWith(names);
				lines.Add($"{item.Id} {item.title}: {names.Count} files, {Mb(D.SizeOf(names))} MB, missing {Mb(D.MissingBytes(names))} MB");
			}
			lines.Add($"together {all.Count} files, {Mb(D.SizeOf(all))} MB, missing {Mb(D.MissingBytes(all))} MB");
			if (files) lines.AddRange(all.Select(n => (n, size: D.SizeOf(new[] { n }))).OrderByDescending(f => f.size).Select(f => $"{Math.Round(f.size / 1048576.0, 2)} {f.n}"));
			return string.Join("\n", lines);
		}
	}
}
