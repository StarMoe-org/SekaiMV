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
						+ "\"kind\":" + KindSchema("只列出有这种 MV 的歌") + ","
						+ "\"details\":{\"type\":\"boolean\",\"default\":false,\"description\":\"同时列出演唱版本（含 cover）和位置数\"}}"),
					Description = "在列表页查找歌曲，返回编号、歌名、有哪几种 MV 和各自收录的区服（kinds）；details 时附演唱版本（编号、名称、歌手）和位置数（26 人都上场的 MV 是 26）。" },
				new Tool { Name = "play_mv", Run = (r, c) => r.PlayMv(c),
					Schema = Schema("{\"id\":{\"type\":\"integer\",\"description\":\"歌曲编号\"},\"vocal\":{\"type\":\"integer\",\"description\":\"演唱版本编号（list_mvs details），不给用上次播放的版本，没播放过的用设置里的默认演唱版本\"},"
						+ "\"kind\":" + KindSchema("MV 类型，不给用 3D，没有 3D 时用影像") + ","
						+ "\"version\":{\"type\":\"string\",\"enum\":[\"sekai\",\"original\"],\"description\":\"成员版本（有两种时）：セカイver. 或 オリジナルver.\"},"
						+ "\"original_members\":{\"type\":\"boolean\",\"description\":\"用 MV 自带的角色和服装（不用位置上的）\"},"
						+ "\"special_cuts\":{\"type\":\"boolean\",\"description\":\"有特殊镜头的歌是否播放特殊镜头，不给就沿用列表页上的开关\"},"
						+ "\"members\":{\"type\":\"array\",\"items\":{\"type\":\"object\"},\"description\":\"每个位置的角色，按位置顺序 [{character: 角色编号, unit: 团体（piapro、light_sound、idol、street、theme_park、school_refusal，虚拟歌手可选）}]，个数要等于位置数（26 人都上场的 MV 给 26 个不重复的角色，或只给前 6 个）。想换上其他角色的发型时再加：hair_character 来源角色编号，hair_costume_id 发型的 costume3d 编号（不给用默认发型），hair_unit 来源是虚拟歌手时的团体，hair_head_id 该发型专用头饰的 costume3d 编号，match_color 染成本人的发色（默认 true），strip_acc 去掉自带发饰（默认 true），auto_fit 贴合头型（默认 true），forehead_mode 额头上的刘海阴影：rebake 新刘海（默认）、clean 不要阴影、raw 保持原样\"}}", "id"),
					Description = "从列表页播放 MV（缺资源会先下载）。立刻返回，用 status 看进度，screen 变成 mv 且 phase 为 Ready 即可操作。" },
				new Tool { Name = "exit_mv", Run = (r, c) => r.ExitMv(c), Schema = Schema("{}"), Description = "退出 MV，回到列表页。" },
				new Tool { Name = "mmd", Run = (r, c) => r.Mmd(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"status\",\"set\",\"clear\",\"credits\",\"tune\",\"measure\",\"dump\"]},\"slot\":{\"type\":\"integer\",\"description\":\"位置，从 1 开始\"},"
						+ "\"path\":{\"type\":\"string\",\"description\":\"set 时：本机 .pmx 文件的完整路径\"},"
						+ "\"physics\":{\"type\":\"object\",\"description\":\"tune 时：物理参数，没给的不变：gravity（重力，模型单位/秒²，MMD 默认 98）、substeps（每 1/60 秒的子步数）、iterations（求解迭代次数，Bullet 默认 10）、stop_erp（关节超限每步纠正比例，默认 0.475）、linked_collide（关节相连的刚体互相碰撞，默认否）、collisions（刚体碰撞，默认开）、rehang（扯断的一串挂回原形，默认开）、strays（位置远在模型之外的刚体也参与，默认否）\"}}", "action"),
					Description = "MMD 模型替角色跳：status 列出各位置设定和台上的模型（骨骼、物理、问题），set 把某个位置换成 .pmx 模型（播放时开着「原版成员」就不上场），clear 换回游戏角色，credits 列出每个导入过的模型读到的署名（说明文件里的、模型文件里的、用户改的），tune 调物理参数（只在本次运行有效，台上模型重建），measure 从现在起统计某个位置头发末端相对头部每帧移动多少毫米（游戏角色和 MMD 模型各一份，在 status 里看），dump 把某个位置当前所有刚体和骨骼的位置写到 path（诊断用）。在 MV 里改动立刻生效。" },
				new Tool { Name = "timelines", Run = (r, c) => r.Timelines(c), Schema = Schema("{}"),
					Description = "诊断用：场景里每条时间线（PlayableDirector）的状态、时间、长度、结尾方式和图是否还在，以及受时间线驱动的 Animator。" }
			};
			tools.AddRange(DownloadTools("song（歌曲编号）或 costume（starred 为收藏的服装，或角色编号）"));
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

		/// <summary>Which cut-in a model belongs to, from 1; 0 for the stage.</summary>
		private static int CutInOf(Sekai.Core.CharacterModel character)
		{
			Sekai.Live.Model.MusicVideoCharacterModel[] shots = Sekai.Live.Model.MusicVideoModel.Instance?.CutInCharacterModels ?? new Sekai.Live.Model.MusicVideoCharacterModel[0];
			return Array.FindIndex(shots, s => s?.CharacterModelList != null && Array.IndexOf(s.CharacterModelList, character) >= 0) + 1;
		}

		private IEnumerator Mmd(Call c)
		{
			string action = (string)c.Args["action"] ?? "status";
			if (action == "set" || action == "clear")
			{
				int slot = ((int?)c.Args["slot"] ?? 0) - 1;
				if (slot < 0) throw new ArgumentException("slot 从 1 开始");
				string path = action == "set" ? (string)c.Args["path"] : null;
				if (action == "set" && (string.IsNullOrEmpty(path) || !File.Exists(path))) throw new ArgumentException("找不到 path 指的 .pmx 文件");
				if (path != null) Sekai.MVPlayer.Mmd.MmdStandIns.Import(path);
				Sekai.MVPlayer.Mmd.MmdStandIns.Set(slot, path);
				(Player() as MVPlayerController)?.ApplyStandIns();
			}
			if (action == "credits")
			{
				Sekai.MVPlayer.Mmd.MmdStandIns.RefreshLibrary();
				var list = new JArray();
				foreach (Sekai.MVPlayer.Mmd.MmdStandIns.LibraryItem item in Sekai.MVPlayer.Mmd.MmdStandIns.Library)
				{
					Sekai.MVPlayer.Mmd.MmdCredits.Source source = Sekai.MVPlayer.Mmd.MmdCredits.Read(item);
					list.Add(new JObject { ["path"] = item.path, ["name"] = item.Title, ["problem"] = item.Trouble, ["document"] = source.Document, ["document_name"] = source.DocumentName, ["model"] = source.Model, ["edited"] = item.credit });
				}
				c.Json(new JObject { ["models"] = list });
				yield break;
			}
			Sekai.MVPlayer.Mmd.MmdPhysics.Tuning t = Sekai.MVPlayer.Mmd.MmdPhysics.Settings;
			if (action == "tune")
			{
				JObject ph = c.Args["physics"] as JObject ?? new JObject();
				t.gravity = ph["gravity"] != null ? (float)ph["gravity"] : t.gravity;
				t.substeps = ph["substeps"] != null ? Mathf.Clamp((int)ph["substeps"], 1, 8) : t.substeps;
				t.iterations = ph["iterations"] != null ? Mathf.Clamp((int)ph["iterations"], 1, 64) : t.iterations;
				t.stopErp = ph["stop_erp"] != null ? Mathf.Clamp01((float)ph["stop_erp"]) : t.stopErp;
				t.linkedCollide = ph["linked_collide"] != null ? (bool)ph["linked_collide"] : t.linkedCollide;
				t.collisions = ph["collisions"] != null ? (bool)ph["collisions"] : t.collisions;
				t.rehang = ph["rehang"] != null ? (bool)ph["rehang"] : t.rehang;
				t.strays = ph["strays"] != null ? (bool)ph["strays"] : t.strays;
				(Player() as MVPlayerController)?.ApplyStandIns(true);
			}
			if (action == "measure")
			{
				int slot = ((int?)c.Args["slot"] ?? 1) - 1;
				Sekai.Core.CharacterModel ch = (Player() as MVPlayerController)?.GetCharacterAtIndex(slot);
				if (ch == null) throw new ArgumentException("这个位置没有角色");
				Sekai.MVPlayer.Mmd.MmdHairMeter.Begin(ch);
			}
			if (action == "dump")
			{
				int slot = ((int?)c.Args["slot"] ?? 1) - 1;
				string path = (string)c.Args["path"];
				if (string.IsNullOrEmpty(path)) throw new ArgumentException("dump 要给 path");
				Sekai.Core.CharacterModel ch = (Player() as MVPlayerController)?.GetCharacterAtIndex(slot);
				Sekai.MVPlayer.Mmd.MmdStandIn s = ch != null ? Sekai.MVPlayer.Mmd.MmdStandIn.All.Find(x => x != null && x.Character == ch) : null;
				if (s == null || s.Model?.physics == null) throw new ArgumentException("这个位置没有 MMD 模型");
				File.WriteAllText(path, s.Model.physics.Dump());
			}
			var assigned = new JArray();
			foreach ((int slot, string path) in Sekai.MVPlayer.Mmd.MmdStandIns.Assigned) assigned.Add(new JObject { ["slot"] = slot + 1, ["path"] = path });
			var onStage = new JArray();
			foreach (Sekai.MVPlayer.Mmd.MmdStandIn s in Sekai.MVPlayer.Mmd.MmdStandIn.All)
			{
				if (s == null || s.Model == null) continue;
				Sekai.MVPlayer.Mmd.MmdModel m = s.Model;
				onStage.Add(new JObject
				{
					["model"] = m.pmx.name, ["path"] = s.Source, ["vertices"] = m.pmx.positions.Length, ["triangles"] = m.pmx.indices.Length / 3,
					["materials"] = m.materials.Length, ["blend_shapes"] = m.mesh.blendShapeCount, ["metres_per_unit"] = Math.Round(m.unit, 4),
					["rigid_bodies"] = m.physics?.BodyCount ?? 0, ["moving_bodies"] = m.physics?.DynamicCount ?? 0, ["joints"] = m.physics?.JointCount ?? 0,
					["colliders"] = m.physics?.ColliderCount ?? 0, ["recoveries"] = m.physics?.Recoveries ?? 0, ["stray_bodies"] = m.physics?.Strays ?? 0,
					["visible"] = s.Visible, ["cut_in"] = CutInOf(s.Character), ["ik_chains"] = s.IkCount, ["game_face"] = JObject.FromObject(s.FaceNow()), ["replaces_shader"] = s.SourceShader, ["hidden_game_renderers"] = s.HiddenCount, ["problems"] = new JArray(m.problems.ToArray())
				});
			}
			var physics = new JObject { ["gravity"] = t.gravity, ["substeps"] = t.substeps, ["iterations"] = t.iterations, ["stop_erp"] = t.stopErp, ["linked_collide"] = t.linkedCollide, ["collisions"] = t.collisions, ["rehang"] = t.rehang, ["strays"] = t.strays };
			// Each character's own meshes: how many there are and how many are kept from drawing (checks the hiding).
			var cast = new JArray();
			if (Player() is MVPlayerController mv)
			{
				for (int i = 0; i < mv.CharacterCount; i++)
				{
					Sekai.Core.CharacterModel ch = mv.GetCharacterAtIndex(i);
					if (ch == null) continue;
					int total = 0, off = 0, on = 0;
					foreach (SkinnedMeshRenderer r in ch.GetComponentsInChildren<SkinnedMeshRenderer>(true))
					{
						if (r.GetComponentInParent<Sekai.MVPlayer.Mmd.MmdStandIn>(true) != null) continue;
						total++;
						if (r.forceRenderingOff) off++;
						if (r.enabled && r.gameObject.activeInHierarchy) on++;
					}
					var entry = new JObject { ["slot"] = i + 1, ["meshes"] = total, ["forced_off"] = off, ["enabled"] = on,
						["stand_ins"] = Sekai.MVPlayer.Mmd.MmdStandIn.All.FindAll(s => s != null && s.Character == ch).Count };
					Sekai.MVPlayer.Mmd.MmdHairMeter meter = ch.GetComponent<Sekai.MVPlayer.Mmd.MmdHairMeter>();
					if (meter != null)
					{
						JObject Hair(Sekai.MVPlayer.Mmd.MmdHairMeter.Reading r) => r == null ? null : new JObject
						{
							["ends"] = r.ends, ["frames"] = r.frames, ["all_mm"] = Math.Round(r.allMm, 2), ["long_mm"] = Math.Round(r.longMm, 2),
							["long_peak_mm"] = Math.Round(r.longPeakMm, 1), ["long_reach_m"] = Math.Round(r.longReach, 3), ["long_hz"] = Math.Round(r.longHz, 2)
						};
						entry["hair_game"] = Hair(meter.Game);
						entry["hair_mmd"] = Hair(meter.Mmd);
					}
					cast.Add(entry);
				}
			}
			c.Json(new JObject { ["assigned"] = assigned, ["on_stage"] = onStage, ["cast"] = cast, ["physics"] = physics, ["problems"] = new JArray(Sekai.MVPlayer.Mmd.MmdStandIns.Problems.ToArray()) });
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
			if (MVMovieView.Current != null) o["film"] = MVMovieView.Current.Describe();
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

		private static readonly string[] KindKeys = { "3d", "2d", "original" };

		private static string KindSchema(string says) => "{\"type\":\"string\",\"enum\":[\"3d\",\"2d\",\"original\"],\"description\":\"" + says + "（3d、2d、original 原版）\"}";

		private static MVKind KindOf(string name)
		{
			if (string.IsNullOrEmpty(name)) return MVKind.None;
			int i = Array.IndexOf(KindKeys, name);
			return i >= 0 ? MVCatalog.Kinds[i] : throw new ArgumentException("kind 只能是 3d、2d 或 original");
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
			MVKind only = KindOf((string)c.Args["kind"]);
			List<MasterMusicAll> found = only == MVKind.None ? d.FindMusics(query) : d.FindMusics(query, only);
			var list = new JArray();
			foreach (MasterMusicAll m in found.Take(limit))
			{
				var o = new JObject { ["id"] = m.id, ["title"] = m.music.title };
				var kinds = new JObject();
				for (int i = 0; i < KindKeys.Length; i++)
				{
					ReSekaiServer[] owners = MVCatalog.OwnersOf(m.id, MVCatalog.Kinds[i]);
					if (owners.Length > 0) kinds[KindKeys[i]] = new JArray(owners.Select(s => (object)s.Key).ToArray());
				}
				o["kinds"] = kinds;
				if (details)
				{
					if (MVCatalog.Has(m.id, MVKind.Stage)) yield return ReadStage(d, m.id);
					o["vocals"] = new JArray(MVCatalog.VocalsOf(m).OrderBy(v => v.seq)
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
			string error = d.RemotePlay((int)c.Args["id"], (int?)c.Args["vocal"], type, (bool?)c.Args["original_members"], members, hairSwaps, KindOf((string)c.Args["kind"]));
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
