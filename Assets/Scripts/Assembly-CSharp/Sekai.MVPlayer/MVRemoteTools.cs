using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Sekai;
using Sekai.MVPlayer;

namespace ReSekai
{
	/// <summary>SekaiMV's part of the remote control: its name, the list page tools (list_mvs, play_mv, exit_mv) and status.</summary>
	public sealed partial class ReSekaiRemote
	{
		private const string AgentName = "SekaiMV（世界计划 3D MV 播放器）";

		private const string McpInstructions = "SekaiMV：世界计划（Project SEKAI）的 3D MV 播放器。完整说明（坐标、关键帧行为、构图、例子）请调用 help 工具（同 GET /help）。先调用 status。列表页用 list_mvs 找歌、play_mv 播放（可选演唱版本和成员），"
			+ "播放后用 screenshot 看画面、camera 摆机位（或切回 MV 原镜头）、playback 控制播放、record 录制视频。时间单位是秒，从歌曲开头算；角色编号从 1 开始。";

		private static List<Tool> Tools()
		{
			if (tools != null) return tools;
			tools = new List<Tool>
			{
				new Tool { Name = "help", Run = (r, c) => r.Help(c), Schema = Schema("{}"),
					Description = "完整使用说明（同 GET /help）：调用方式、坐标和时间约定、关键帧的确切行为、工作流程、构图建议、限制。第一次使用先读。" },
				new Tool { Name = "status", Run = (r, c) => r.Status(c), Schema = Schema("{}"),
					Description = "当前状态：在列表页还是 MV 里、播放时间、歌曲长度、镜头模式和机位、角色名单（cast）、录制进度。" },
				new Tool { Name = "list_mvs", Run = (r, c) => r.ListMvs(c),
					Schema = Schema("{\"query\":{\"type\":\"string\",\"description\":\"歌名、读音或编号的一部分\"},\"limit\":{\"type\":\"integer\",\"default\":30},"
						+ "\"details\":{\"type\":\"boolean\",\"default\":false,\"description\":\"同时列出演唱版本（含 cover）和位置数\"}}"),
					Description = "在列表页查找有 3D MV 的歌，返回编号和歌名；details 时附演唱版本（编号、名称、歌手）和位置数（26 人都上场的 MV 是 26）。" },
				new Tool { Name = "play_mv", Run = (r, c) => r.PlayMv(c),
					Schema = Schema("{\"id\":{\"type\":\"integer\",\"description\":\"歌曲编号\"},\"vocal\":{\"type\":\"integer\",\"description\":\"演唱版本编号（list_mvs details），不给用上次播放的版本，没播放过的用设置里的默认演唱版本\"},"
						+ "\"version\":{\"type\":\"string\",\"enum\":[\"sekai\",\"original\"],\"description\":\"成员版本（有两种时）：セカイver. 或 オリジナルver.\"},"
						+ "\"original_members\":{\"type\":\"boolean\",\"description\":\"用 MV 自带的角色和服装（不用位置上的）\"},"
						+ "\"special_cuts\":{\"type\":\"boolean\",\"description\":\"有特殊镜头的歌是否播放特殊镜头，不给就沿用列表页上的开关\"},"
						+ "\"members\":{\"type\":\"array\",\"items\":{\"type\":\"object\"},\"description\":\"每个位置的角色，按位置顺序 [{character: 角色编号, unit: 团体（piapro、light_sound、idol、street、theme_park、school_refusal，虚拟歌手可选）}]，个数要等于位置数（26 人都上场的 MV 给 26 个不重复的角色，或只给前 6 个）。想换上其他角色的发型时再加：hair_character 来源角色编号，hair_costume_id 发型的 costume3d 编号（不给用默认发型），hair_unit 来源是虚拟歌手时的团体，hair_head_id 该发型专用头饰的 costume3d 编号，match_color 染成本人的发色（默认 true），strip_acc 去掉自带发饰（默认 true），auto_fit 贴合头型（默认 true），forehead_mode 额头上的刘海阴影：rebake 新刘海（默认）、clean 不要阴影、raw 保持原样\"}}", "id"),
					Description = "从列表页播放 3D MV（缺资源会先下载）。立刻返回，用 status 看进度，screen 变成 mv 且 phase 为 Ready 即可操作。" },
				new Tool { Name = "exit_mv", Run = (r, c) => r.ExitMv(c), Schema = Schema("{}"), Description = "退出 MV，回到列表页。" },
				new Tool { Name = "timelines", Run = (r, c) => r.Timelines(c), Schema = Schema("{}"),
					Description = "诊断用：场景里每条时间线（PlayableDirector）的状态、时间、长度、结尾方式和图是否还在，以及受时间线驱动的 Animator。" }
			};
			tools.AddRange(PlayerTools());
			return tools;
		}

		/// <summary>Diagnostics: every PlayableDirector (state, time, length, wrap mode, graph) and the animators timelines drive.</summary>
		private IEnumerator Timelines(Call c)
		{
			var directors = new JArray();
			foreach (UnityEngine.Playables.PlayableDirector d in Resources.FindObjectsOfTypeAll<UnityEngine.Playables.PlayableDirector>())
			{
				if (d == null || !d.gameObject.scene.IsValid()) continue;
				Transform parent = d.transform.parent;
				directors.Add(new JObject
				{
					["name"] = (parent != null ? parent.name + "/" : string.Empty) + d.name,
					["asset"] = d.playableAsset != null ? d.playableAsset.name : null,
					["active"] = d.isActiveAndEnabled, ["state"] = d.state.ToString(), ["graph"] = d.playableGraph.IsValid(),
					["time"] = Math.Round(d.time, 3), ["duration"] = Math.Round(d.duration, 3), ["wrap"] = d.extrapolationMode.ToString(),
					["update"] = d.timeUpdateMode.ToString()
				});
			}
			var animators = new JArray();
			foreach (Animator a in FindObjectsOfType<Animator>())
			{
				if (!a.hasBoundPlayables && a.runtimeAnimatorController == null) continue;
				animators.Add(new JObject
				{
					["name"] = a.name, ["enabled"] = a.enabled, ["bound"] = a.hasBoundPlayables,
					["controller"] = a.runtimeAnimatorController != null ? a.runtimeAnimatorController.name : null,
					["culling"] = a.cullingMode.ToString(), ["speed"] = Math.Round(a.speed, 3)
				});
				if (animators.Count >= 40) break;
			}
			IReSekaiPlayer p = Player();
			c.Json(new JObject { ["clock"] = p != null && p.Clock != null ? Math.Round(p.Clock.CurrentTimeSec, 3) : 0.0, ["directors"] = directors, ["animators"] = animators });
			yield break;
		}

		/// <summary>The gamepad's part of status: the focus ring (null when it is not showing) and the mapping.</summary>
		private static void PadStatus(JObject o)
		{
			o["nav"] = ReSekai.ReSekaiGui.NavFocusInfo;
			o["nav_controls"] = ReSekai.ReSekaiGui.NavDump;
			o["gamepad_map"] = ReSekaiGamepad.MapText;
			o["volume"] = Math.Round(ReSekaiAudio.Volume, 3);
		}

		private IEnumerator Status(Call c)
		{
			var o = new JObject { ["update"] = ReSekaiUpdate.ToJson() };
			IReSekaiPlayer p = Player();
			if (p == null)
			{
				MVBootDashboard d = FindObjectOfType<MVBootDashboard>();
				o["screen"] = d != null ? "list" : "loading";
				if (d != null) o["ready"] = d.IsReady;
				if (d != null)
				{
					o["busy"] = d.IsBusy;
					o["message"] = d.StatusLine;
					o["preview"] = d.PreviewPlaying;
					if (d.IsBusy) o["progress"] = Math.Round(d.Progress, 2);
				}
				PadStatus(o);
				c.Json(o);
				yield break;
			}
			o["screen"] = "mv";
			o["mv"] = new JObject { ["id"] = p.ContentId, ["title"] = p.ContentTitle, ["vocal"] = p.Subtitle };
			PlayerStatus(o, p);
			if (p is MVPlayerController player) o["cut_in"] = player.CutIn;
			if (p.Phase == ReSekaiPlayerPhase.Ready)
			{
				ReSekaiClock clock = p.Clock;
				// Where the song audio is (the player keeps the picture within a few hundredths of a second of it).
				if (!clock.IsPaused && !p.IsAudioMutedForRender && CP.SingletonMonoBehaviour<SoundManager>.Instance.TryGetAudioSyncedUnityTimer(out long audioMs) && audioMs > 0L)
				{
					o["audio_time"] = Sec(audioMs - clock.StartMs);
				}
				else if (clock.IsPaused && ReSekaiAudio.IsHolding && CP.SingletonMonoBehaviour<SoundManager>.Instance.TryGetAudioSyncedUnityTimer(out long heldMs))
				{
					// The song while the count-down's beeps are let through: it should stand still.
					o["held_audio_ms"] = heldMs;
				}
			}
			PadStatus(o);
			c.Json(o);
		}

		private static MVBootDashboard ListScreen()
		{
			MVBootDashboard d = FindObjectOfType<MVBootDashboard>();
			if (d == null || !d.IsReady) throw new InvalidOperationException("数据尚未同步完成，请在 status 的 ready 为 true 后再试");
			return d;
		}

		private IEnumerator ListMvs(Call c)
		{
			string query = (string)c.Args["query"] ?? string.Empty;
			int limit = Mathf.Clamp((int?)c.Args["limit"] ?? 30, 1, 300);
			bool details = (bool?)c.Args["details"] ?? false;
			MVBootDashboard d = ListScreen();
			List<MasterMusicAll> found = d.FindMusics(query);
			var list = new JArray();
			foreach (MasterMusicAll m in found.Take(limit))
			{
				var o = new JObject { ["id"] = m.id, ["title"] = m.music.title };
				if (details)
				{
					yield return ReadStage(d, m.id);
					o["vocals"] = new JArray((m.musicVocals ?? new MasterMusicVocal[0]).OrderBy(v => v.seq)
						.Select(v => (object)new JObject { ["id"] = v.id, ["name"] = MVBootDashboard.DescribeVocal(v) }).ToArray());
					o["slots"] = MVDeck.SlotCount(m.id);
					List<MasterCard> cuts = MVSpecialCuts.Cards(m.id);
					if (cuts.Count > 0) o["special_cuts"] = new JArray(cuts.Select(card => (object)card.characterId).ToArray());
				}
				list.Add(o);
			}
			c.Json(new JObject { ["total"] = found.Count, ["shown"] = list.Count, ["mvs"] = list });
			yield break;
		}

		/// <summary>Until it is known how many are on stage in an MV (a few KB, once); at most ten seconds.</summary>
		private static IEnumerator ReadStage(MVBootDashboard d, int musicId)
		{
			float until = Time.realtimeSinceStartup + 10f;
			while (d.HasMusic(musicId) && !MVStage.Knows(musicId) && Time.realtimeSinceStartup < until)
			{
				MVStage.Tick(musicId, d.Online);
				yield return null;
			}
		}

		private IEnumerator PlayMv(Call c)
		{
			if (Player() != null) throw new InvalidOperationException("已经在 MV 里，先 exit_mv");
			MVBootDashboard d = ListScreen();
			DefaultMusicType? type = null;
			string version = (string)c.Args["version"];
			if (!string.IsNullOrEmpty(version))
			{
				if (version == "sekai") type = DefaultMusicType.sekai;
				else if (version == "original") type = DefaultMusicType.original_music;
				else throw new ArgumentException("version 只能是 sekai 或 original");
			}
			List<(int character, UnitType? unit)> members = null;
			List<MVHairSwapSpec> hairSwaps = null;
			if (c.Args["members"] is JArray given)
			{
				members = new List<(int, UnitType?)>();
				hairSwaps = new List<MVHairSwapSpec>();
				foreach (JToken item in given)
				{
					int character = item.Type == JTokenType.Integer ? (int)item : (int?)item["character"] ?? throw new ArgumentException("members 每项要有 character");
					UnitType? unit = null;
					string unitName = item.Type == JTokenType.Object ? (string)item["unit"] : null;
					if (!string.IsNullOrEmpty(unitName))
					{
						if (!Enum.TryParse(unitName, out UnitType parsed)) throw new ArgumentException($"没有 {unitName} 这个团体");
						unit = parsed;
					}
					members.Add((character, unit));

					hairSwaps.Add(item.Type == JTokenType.Object ? ReadHair((JObject)item) : null);
				}
			}
			if (members != null) yield return ReadStage(d, (int)c.Args["id"]);
			if ((bool?)c.Args["special_cuts"] is bool cuts) MVSpecialCuts.Enabled = cuts;
			string error = d.RemotePlay((int)c.Args["id"], (int?)c.Args["vocal"], type, (bool?)c.Args["original_members"], members, hairSwaps);
			if (error != null) throw new InvalidOperationException(error);
			c.Text("已开始（缺资源会先下载），用 status 查看进度。");
			yield break;
		}

		/// <summary>The hair_… fields of a member; null when it keeps its own.</summary>
		private static MVHairSwapSpec ReadHair(JObject item)
		{
			if (!((int?)item["hair_character"] is int donor) || donor <= 0) return null;
			UnitType unit = UnitType.none;
			if (!string.IsNullOrEmpty((string)item["hair_unit"]) && !Enum.TryParse((string)item["hair_unit"], out unit)) throw new ArgumentException($"没有 {item["hair_unit"]} 这个团体");
			int? costume = (int?)item["hair_costume_id"];
			MVDonorHairOption hair = MVHairCatalog.ListHairOptions(donor).FirstOrDefault(o => (costume == null || o.Costume3dId == costume) && (unit == UnitType.none || o.Unit == unit));
			if (hair == null) throw new ArgumentException(costume == null ? $"角色 {donor} 没有可用的发型" : $"角色 {donor} 没有编号为 {costume} 的发型");
			string forehead = (string)item["forehead_mode"] ?? MVHairSwapSpec.ForeheadRebake;
			if (forehead != MVHairSwapSpec.ForeheadRebake && forehead != MVHairSwapSpec.ForeheadClean && forehead != MVHairSwapSpec.ForeheadRaw) throw new ArgumentException("forehead_mode 只能是 rebake、clean 或 raw");
			var spec = new MVHairSwapSpec
			{
				donorCharacterId = donor, donorUnit = hair.Unit.ToString(), donorHairCostume3dId = hair.Costume3dId, donorAssetbundleName = hair.AssetbundleName,
				donorDisplayName = hair.DisplayLabel, matchTargetColor = (bool?)item["match_color"] ?? true, stripBuiltInAccessory = (bool?)item["strip_acc"] ?? true,
				autoFitHead = (bool?)item["auto_fit"] ?? true, foreheadMode = forehead
			};
			if ((int?)item["hair_head_id"] is int head && head > 0)
			{
				MVDonorHeadOption headgear = MVHairCatalog.ListDedicatedHeadOptions(donor, hair.Costume3dId, hair.Unit).FirstOrDefault(o => o.Costume3dId == head);
				if (headgear == null) throw new ArgumentException($"这个发型没有编号为 {head} 的专用头饰");
				spec.donorHeadCostume3dId = headgear.Costume3dId;
				spec.donorHeadAssetbundleName = headgear.AssetbundleName;
				spec.donorHeadDisplayName = headgear.DisplayLabel;
			}
			return spec;
		}

		private IEnumerator ExitMv(Call c)
		{
			IReSekaiPlayer p = Player();
			if (p == null) throw new InvalidOperationException("不在 MV 里");
			if (p.IsRecorderBusy) throw new InvalidOperationException("正在录制，先 record action=cancel");
			// The list page is the panel, where list_mvs / play_mv work, also after an MV the game's own screens started.
			MVLaunch.PreferPanel();
			p.ReturnToDashboard();
			c.Text("正在回到列表页。");
			yield break;
		}
	}
}
