using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Start screen (Title.unity): sync master data and the manifest, pick an MV, its vocal and the members per slot,
	/// open the game's costume screen for a slot, then play the MV the way the game's MV-only deck does.
	/// The frame, the sync state and the settings page are ReSekaiLauncher's, as in SekaiVL and SekaiCP.
	/// </summary>
	public partial class MVBootDashboard : MonoBehaviour
	{
		private const float RowHeight = 62f;
		private const string PrefMusic = "LAST_MUSIC";
		private const string PrefSlotsMusic = "SLOTS_FOR";

		/// <summary>Bundles the OutGame screens load synchronously; fetched before entering (SekaiCP's list without the profile ones).</summary>
		private static readonly string[] PreloadPrefixes = { "font/", "ui/", "character/character_select" };

		/// <summary>The page cannot fetch a bundle while the game waits for it: the menu sounds the MV screen loads synchronously.</summary>
		private static readonly string[] WebPreloadPrefixes = { "font/", "ui/", "character/character_select", "sound/menu/menu_common" };

		private static readonly Dictionary<UnitType, string> UnitNames = new Dictionary<UnitType, string>
		{
			{ UnitType.piapro, "VIRTUAL SINGER" },
			{ UnitType.light_sound, "Leo/need" },
			{ UnitType.idol, "MORE MORE JUMP!" },
			{ UnitType.street, "Vivid BAD SQUAD" },
			{ UnitType.theme_park, "ワンダーランズ×ショウタイム" },
			{ UnitType.school_refusal, "25時、ナイトコードで。" }
		};

		private static readonly string[] MusicTypeLabels = { "セカイver.", "オリジナルver." };
		private static readonly string[] VocalPreferenceLabels = { "セカイver.", "バーチャル・シンガーver." };

		private static bool started;

		private ReSekaiLauncher launcher;
		private bool ready;
		private Dictionary<int, HashSet<MusicTag>> musicTags = new Dictionary<int, HashSet<MusicTag>>();
		private Vector2 detailScroll;
		private float detailHeight;
		private Vector2 pickerScroll;

		private List<MasterMusicAll> musics = new List<MasterMusicAll>();
		private int musicId;
		private int vocalId;
		private bool vocalPickedManually;
		private bool originalMember = true;

		/// <summary>Slot whose character is being picked (-1 = none); a virtual singer then picks a unit.</summary>
		private int pickSlot = -1;
		/// <summary>The character picker opened as the wardrobe: the pick opens the game's costume screen for that character.</summary>
		private bool wardrobeOpen;
		private MasterGameCharacter pickCharacter;

		/// <summary>The lineup presets dialog is open.</summary>
		private bool lineupsOpen;
		private string lineupName;
		private Vector2 lineupScroll;

		private readonly MVPreview preview = new MVPreview();

		/// <summary>A dialog was up at the last OnGUI.</summary>
		private bool dialogShown;

		/// <summary>The window lost the focus since the panel opened: no 试听 until it is back.</summary>
		private bool focusLost;

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		/// <summary>
		/// The game's SceneEntryPoint.Awake loads the built-in wordings before it creates the singletons
		/// (ApplicationLogger reads its format strings when it starts). Title.unity has no SceneEntryPoint.
		/// </summary>
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void LoadBuiltInWordings()
		{
			WordingManager.Init();
		}

		private void Awake()
		{
			launcher = new ReSekaiLauncher(new ReSekaiLauncher.Host
			{
				Page = "歌曲",
				// The chip, the menu's 重新同步 and the cache card ask for it: its result is a message.
				Sync = force => SyncAsync(force, true).Forget(),
				CacheCleaned = () =>
				{
					CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache();
					ReSekaiServers.LookAgain();
				},
				DataCard = s => servers.Draw(s), FailedCard = ReSekaiServersCard.Key,
				OtherSync = () => MVServers.Progress,
				RemoteCan = "选歌和成员、播放、截图、设置机位、编辑关键帧、录制",
				// The player's settings (画质, 帧率, HDR, 声音, 手柄按键 …) under 显示: the same drawing code as the player's
				// 设置 drawer, so a setting has one place and one look whether an MV runs or not.
				LeftCards = s =>
				{
					ReSekai.ReSekaiPlayerSettings.DrawSettingsPageCards(s);
					DrawSelectionSettings(s);
				},
				Downloads = new ReSekaiDownloadsPage.App
				{
					Unit = "首", Noun = "歌曲", Playing = "播放 MV 时",
					Shares = "和其他歌曲共用的服装、舞台会保留。", Keeps = "收藏、阵容和设置不变，播放时会重新下载。", LooseNote = "试听、播放和取消的下载留下的",
					Queue = new ReSekaiDownloads.Host
					{
						List = MVDownloads.List, ListKey = MVDownloads.ListKey,
						Keep = name => PreloadPrefixes.Any(p => name.StartsWith(p, StringComparison.Ordinal)) || name.StartsWith("music/jacket/", StringComparison.Ordinal)
					},
					Make = MVDownloads.Make, Covers = MVDownloads.Covers,
					Picture = DrawDownloadPicture,
					CanPlay = item => int.TryParse(item.key, out int id) && MVDownloads.KindOf(item) != MVKind.None && MVCatalog.Has(id, MVDownloads.KindOf(item)),
					Play = PlayDownloaded,
					Batches = MVDownloads.Batches(() => musics, ListedMVs, () => listUnit > 0 ? $"（{UnitTips[listUnit] ?? UnitLabels[listUnit]}）" : string.Empty)
				}
			});
			servers = new ReSekaiServersCard(launcher, ServersApp());
		}

		/// <summary>The settings page's card 区服.</summary>
		private ReSekaiServersCard servers;

		private ReSekaiServersCard.App ServersApp() => new ReSekaiServersCard.App
		{
			Note = "已开启区服的歌曲和服装合并显示。开启时下载主数据（歌曲、服装等数据表）和资源清单（文件列表）；模型、歌曲和影像在使用时下载。",
			MainNote = "歌名、服装名称和上线时间以主区服为准。", TablesNote = "歌曲、服装等数据表", FilesNote = "资源清单、模型、歌曲和影像",
			Idle = IsIdle, Online = () => Online, Open = () => MVServers.Open, Main = () => MVServers.Main,
			SetMain = server =>
			{
				MVServers.Main = server;
				BuildMusicList();
			},
			Switch = (server, on) =>
			{
				MVServers.Switch(server, on, Online);
				BuildMusicList();
			},
			Sync = server =>
			{
				if (server is ReSekaiOtherServer other && Online) ReSekaiServers.Update(other);
				else SyncAsync(true, true).Forget();
			}
		};

		private const string SpoilersLabel = "显示未上线内容（剧透）";

		private void DrawSelectionSettings(ReSekaiLauncher.Sheet s)
		{
			s.Section("MV 选曲");
			s.Begin("mv-selection", "演唱版本");
			s.Label("默认演唱版本");
			int selected = (int)MVVocalSelection.DefaultVocal;
			int picked = G.Segmented(s.Take(G.SegmentedHeight, 6f), VocalPreferenceLabels, selected);
			if (picked >= 0 && picked != selected)
			{
				MVVocalSelection.DefaultVocal = (MVVocalSelection.DefaultVocalPreference)picked;
				if (!vocalPickedManually) vocalId = MVVocalSelection.Resolve(Current, mvKind);
			}
			s.Note("未播放过的歌曲优先选择此版本，不影响 MV 成员版本表。");
			s.End();
			s.Begin("mv-lineup-guard", "舞台成员");
			bool guard = MVSelectionSettings.ConfirmFillOriginal;
			if (G.SwitchButton(s.Take(G.LargeControlHeight, 0f), "防误触「填入原版成员」", guard, G.Look.Panel, 13, "重置未保存的自定义阵容前先弹出确认框", 14f))
			{
				MVSelectionSettings.ConfirmFillOriginal = !guard;
			}
			s.End();
			s.Begin("mv-spoilers", "剧透内容");
			bool spoilers = MVSelectionSettings.ShowSpoilers;
			if (G.SwitchButton(s.Take(G.LargeControlHeight, 6f), SpoilersLabel, spoilers, G.Look.Panel, 13, null, 14f))
			{
				MVSelectionSettings.ShowSpoilers = !spoilers;
				if (ready) RebuildMusicList();   // while the first files download, SyncCore does it at the end
			}
			s.Note("开启后显示已写入主数据但未到公开时间的 3D 服装、发型与歌曲；默认关闭。");
			s.End();
		}

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
			MVCdn.Closed = false;
			musicId = PlayerPrefs.GetInt(PrefMusic, 0);
			// A version picked here before leaving for the MV or the game's screens; EnsureVocal checks it against the song.
			vocalId = MVLaunch.TakeSessionVocal(musicId);
			vocalPickedManually = vocalId > 0;
			pickedKind = (MVKind)PlayerPrefs.GetInt(PrefKind, 0);
			originalMember = MVSelectionSettings.OriginalMember;
			if (started && MVCdn.IsReady)
			{
				// Back from OutGame or the MV: everything is still loaded.
				ready = true;
				// The mirror route never sets the game's bundle address: a finished sync is what counts there.
				bool online = ReSekaiSource.Mirror ? MVCdn.Last != null : !string.IsNullOrEmpty(EnvironmentConfig.AssetBundleUrlBase);
				launcher.Net = online ? ReSekaiLauncher.NetState.Online : ReSekaiLauncher.NetState.Offline;
				BuildMusicList();
				ReSekaiSongNames.RefreshAsync(online).Forget();
				CheckDownloadsAsync().Forget();
				return;
			}
			started = true;
			SyncAsync(false, false).Forget();
		}

		private void OnDestroy()
		{
			launcher.Dispose();
			jackets.Dispose();
			preview.Dispose();
			// The focus ring's state is static (ReSekaiGui): left showing, the player's controls could draw the list's ring
			// at its old place over the MV (DrawTooltip draws the last registered controls while nobody feeds) until Menu
			// took the pad. The list is unloaded with Title.unity when an MV or the game's screens start, so its ring goes
			// with it; back on the list the first push shows it again.
			G.NavClear();
		}

		private void Update()
		{
			TickSpin();
			bool online = Online;
			if (ready && !launcher.Busy) jackets.Tick(online);
			preview.Tick(PreviewVocal(), online);
			if (ready && !launcher.Busy && !MVCdn.Closed)
			{
				TickStage(online);
				TickHeads(online);
			}
			if (IsIdle()) MVServers.Tick(IsIdle, names =>
			{
				BuildMusicList();
				CheckDownloadsAsync().Forget();   // a song may have new files
				launcher.Say(names + "的内容已更新", ReSekaiToastKind.Success);
			});
			// A gamepad moves the focus ring through the list and the panels (south presses); east goes back like Escape.
			bool pad = ReSekaiGamepad.Connected;
			if (pad)
			{
				ReSekaiGamepad.InterfaceMode = true;
				ReSekaiPadNav.Feed();
			}
			TickListKeys();
			// The settings page's cards save a dragged quality and wait for a gamepad role's control here too (as the player's
			// Update does): a capture left by switching pages is cancelled within a few frames instead of holding the pad.
			ReSekai.ReSekaiPlayerSettings.Tick();
			// Esc, the mouse's back button (and a test's Back) through ReSekaiInput; the pad's east as the player maps it.
			bool back = ReSekaiInput.PressedOnKeyboard(ReSekaiAction.Back) || (pad && ReSekaiGamepad.RawPressed(ReSekaiGamepad.Control.East));
			if (!back) return;
			// A text field with the keyboard (the search, a lineup's name) takes the press: it only leaves the field.
			if (ReSekaiInput.Typing)
			{
				ReSekaiInput.LeaveField();
				return;
			}
			// A gamepad role waiting for its control on the settings page: Esc cancels that and goes no further back.
			if (ReSekai.ReSekaiPlayerSettings.TakeBack()) return;
			if (servers.IsOpen && !launcher.Asking) servers.Close();
			else if (hairSlot >= 0 && !launcher.Asking) CloseHairPicker();
			else if ((pickSlot >= 0 || wardrobeOpen) && !launcher.Asking) ClosePicker();
			else if (specialCutsOpen && !launcher.Asking) CloseSpecialCuts();
			else if (lineupsOpen && !launcher.Asking) lineupsOpen = false;
			else if (creditsOpen && !launcher.Asking) CloseCredits();
			else if (filterOpen && !launcher.Asking && launcher.Page == 0) filterOpen = false;
			else launcher.Back();
		}

		/// <summary>The page is up and nothing of it runs: the loaded data may be added to.</summary>
		private bool IsIdle() => this != null && ready && !launcher.Busy && !MVCdn.Closed;

		private void OnApplicationFocus(bool focus)
		{
			focusLost = !focus;
			if (!focus) preview.Tick(null, false); // Android stops calling Update here
		}

		/// <summary>The sound file of the picked vocal while the song list is open (试听), else null.</summary>
		private string PreviewVocal()
		{
			if (!MVPreview.On || focusLost || !ready || launcher.Busy || launcher.Page != 0 || spinId != 0) return null;
			return Current?.musicVocals?.FirstOrDefault(v => v.id == vocalId)?.assetbundleName;
		}

		// ------------------------------------------------------------------ work

		private void SetStatus(string text)
		{
			launcher.Status = text;
		}

		/// <summary>
		/// A message of the page: the status line (the remote control's "message", the log) and a toast of the given kind.
		/// </summary>
		private void Notice(string text, ReSekaiToastKind kind)
		{
			launcher.SetStatus(text, false);
			launcher.Say(text, kind);
		}

		/// <summary>How the last sync ended (set by SyncCore; null when it was cancelled or threw, which Run reports itself).</summary>
		private string syncResult;
		private ReSekaiToastKind syncKind;

		/// <summary>
		/// Syncs; <paramref name="asked"/> when the user asked for it (the chip, the menu), so its success is a message. A
		/// start's success only shows in the chip (已同步) and the status line; going offline or failing is always said.
		/// </summary>
		private async UniTaskVoid SyncAsync(bool forceCookie, bool asked)
		{
			if (launcher.Busy) return;   // Run would refuse it too
			syncResult = null;
			await launcher.Run("正在同步", true, ct => SyncCore(forceCookie, ct));
			if (syncResult == null) return;
			launcher.SetStatus(syncResult, false);
			if (syncKind != ReSekaiToastKind.Info) launcher.Say(syncResult, syncKind);
			else if (asked) launcher.Say($"已同步：数据 {MainVersion}，共 {CountText}", ReSekaiToastKind.Success);
		}

		/// <summary>Of the tables of 主区服.</summary>
		private static string MainVersion => MVServers.Main.State.Tables.Version ?? EnvironmentConfig.VersionData.DataVersion;

		private async UniTask SyncCore(bool forceCookie, CancellationToken ct)
		{
			ready = false;
			bool online = await MVCdn.SyncAsync(forceCookie, SetStatus, ct);
			string offline = null;
			if (online)
			{
				launcher.Net = ReSekaiLauncher.NetState.Online;
			}
			else
			{
				ct.ThrowIfCancellationRequested();
				string why = launcher.Status;
				if (!await MVCdn.LoadCachedAsync(SetStatus))
				{
					launcher.Net = ReSekaiLauncher.NetState.Failed;
					// Said after the job (SyncAsync), as an error; the job ends without a line of its own (Run shows its last one).
					syncResult = why + "（首次使用需要联网）";
					syncKind = ReSekaiToastKind.Error;
					launcher.SetStatus(string.Empty, false);
					return;
				}
				launcher.Net = ReSekaiLauncher.NetState.Offline;
				offline = "离线：仅可播放已下载的 MV。" + why;
			}
			await MVServers.ApplyAsync(online, SetStatus, ct);
			// What TitleController did after loading master data: UI texts come from the wordings table.
			WordingManager.Init();
			WordingManager.AddMasterWording();
			MVMock.Use(MVCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion));
			BuildMusicList();
			ReSekaiSongNames.RefreshAsync(online).Forget();
			if (online)
			{
				await PreloadAsync(ct);
			}
			// The settings page works during the download: 显示未上线内容 may have changed since the list was built.
			if (listedSpoilers != MVSelectionSettings.ShowSpoilers) RebuildMusicList();
			ready = true;
			// The state the page and the chip already show is no message (LOOK-3): the job ends with an empty line, which
			// Run does not toast, and SyncAsync sets the status line afterwards.
			CheckDownloadsAsync().Forget();
			syncResult = offline ?? $"就绪 · 数据 {MainVersion} · {CountText}";
			syncKind = offline != null ? ReSekaiToastKind.Warn : ReSekaiToastKind.Info;
			launcher.SetStatus(string.Empty, false);
		}

		private async UniTask PreloadAsync(CancellationToken ct)
		{
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			List<string> names = bundles.GetServerBundleNamesStartingWith(ReSekai.ReSekaiWeb.Active ? WebPreloadPrefixes : PreloadPrefixes);
			List<string> missing = MVCdn.GetMissingBundles(names);
			if (missing.Count > 0)
			{
				await MVCdn.DownloadBundlesAsync(missing, (text, p) =>
				{
					launcher.Status = "下载基础资源 " + text;
					launcher.Progress = p * 0.8f;
				}, ct);
			}
			await ReSekaiBundlePatcher.PrepareAsync(MVCdn.GetStoragePaths(names), (done, total) =>
			{
				launcher.Status = $"转换贴图 {done}/{total}（每个文件仅需转换一次）";
				launcher.Progress = 0.8f + 0.2f * done / Mathf.Max(1, total);
			}, ct);
		}

		/// <summary>显示未上线内容 as it was when the list was built.</summary>
		private bool listedSpoilers;

		/// <summary>显示未上线内容 was switched: which MVs there are depends on it.</summary>
		private void RebuildMusicList()
		{
			MVServers.Refresh();
			BuildMusicList();
		}

		/// <summary>The songs any open server has an MV of (MVCatalog), newest first.</summary>
		private void BuildMusicList()
		{
			listedSpoilers = MVSelectionSettings.ShowSpoilers;
			musics = Master.GetMasterMusicAllMap().Values.Where(m => m.music != null && MVCatalog.KindsOf(m.id) != MVKind.None)
				.OrderByDescending(m => m.music.publishedAt).ThenByDescending(m => m.id).ToList();
			LoadListPicks();
			musicTags = new Dictionary<int, HashSet<MusicTag>>();
			foreach (KeyValuePair<MusicTag, MasterMusicTag[]> pair in Master.GetMasterMusicTagsMap() ?? new Dictionary<MusicTag, MasterMusicTag[]>())
			{
				foreach (MasterMusicTag t in pair.Value ?? Array.Empty<MasterMusicTag>())
				{
					if (!musicTags.TryGetValue(t.musicId, out HashSet<MusicTag> set)) musicTags[t.musicId] = set = new HashSet<MusicTag>();
					set.Add(pair.Key);
				}
			}
			shownFor = null;
			shownKinds.Clear();
			MVNames.Clear();
			jackets.Retry();
			if (musics.Count > 0 && musics.All(m => m.id != musicId))
			{
				SelectMusic((musics.FirstOrDefault(m => (MVCatalog.KindsOf(m.id) & listKinds) != 0) ?? musics[0]).id);
			}
			else if (musicId != 0)
			{
				RefreshKind();
				EnsureVocal();
				EnsureSlots();
			}
		}

		private string CountText => musics.Count + " 首歌曲";

		/// <summary>Null until the master data is in (the list is built from it), so drawing before the first sync is safe.</summary>
		private MasterMusicAll Current => musicId == 0 || musics.Count == 0 ? null : Master.GetMasterMusicAll(musicId);

		private const string PrefKind = "LAST_MUSIC_KIND";

		/// <summary>The kind of MV shown and played: what was picked for the song, else what the list shows it with.</summary>
		private MVKind mvKind = MVKind.Stage;

		/// <summary>None until one is picked for the song.</summary>
		private MVKind pickedKind;

		private void SelectMusic(int id, MVKind kind = MVKind.None)
		{
			musicId = id;
			KeepKind(kind);
			mvKind = KindFor(id);
			vocalId = MVVocalSelection.Resolve(Current, mvKind);
			vocalPickedManually = false;
			StopWaiting();
			detailScroll = Vector2.zero;
			specialCutsOpen = false;
			EnsureSlots();
			PlayerPrefs.SetInt(PrefMusic, musicId);
			PlayerPrefs.Save();
		}

		private void KeepKind(MVKind kind)
		{
			pickedKind = kind;
			PlayerPrefs.SetInt(PrefKind, (int)kind);
		}

		private MVKind KindFor(int id)
		{
			if (pickedKind != MVKind.None && MVCatalog.Has(id, pickedKind)) return pickedKind;
			return shownKinds.TryGetValue(id, out MVKind kind) ? kind : MVCatalog.FirstOf(id);
		}

		/// <summary>After the list or its filters changed.</summary>
		private void RefreshKind()
		{
			MVKind kind = KindFor(musicId);
			if (kind == mvKind || kind == MVKind.None) return;
			// A song the filters leave out stays as it is.
			if (pickedKind == MVKind.None && !shownKinds.ContainsKey(musicId) && MVCatalog.Has(musicId, mvKind)) return;
			mvKind = kind;
			StopWaiting();
			EnsureVocal();
			EnsureSlots();
		}

		private void PickKind(MVKind kind)
		{
			KeepKind(kind);
			PlayerPrefs.Save();
			RefreshKind();
		}

		private bool IsVocalFit(int vocal) => MVVocalSelection.IsValid(Current, vocal) && MVCatalog.Fits(musicId, vocal, mvKind) && MVCatalog.VocalsOf(Current).Any(v => v.id == vocal);

		private void EnsureVocal()
		{
			if (IsVocalFit(vocalId)) return;
			vocalId = MVVocalSelection.Resolve(Current, mvKind);
			vocalPickedManually = false;
		}

		/// <summary>The game's own "default music" setting (セカイver. / オリジナルver.): which MV member table the MV uses.</summary>
		private static DefaultMusicType MusicType => ApplicationLocalSettings.LoadFromStorage().DefaultMusicType;

		/// <summary>True when the MV has its own member table for both versions (MusicUtility.TryGetMusicVideoCharacterTable).</summary>
		private static bool HasBothMusicTypes(MasterMusicAll music)
		{
			return music != null && MusicUtility.TryGetMusicVideoCharacterTable(music, out var table)
				&& table.ContainsKey(DefaultMusicType.sekai) && table.ContainsKey(DefaultMusicType.original_music);
		}

		private void SetMusicType(DefaultMusicType type)
		{
			ApplicationLocalSettings settings = ApplicationLocalSettings.LoadFromStorage();
			settings.DefaultMusicVer = (int)type;
			ApplicationLocalSettings.SaveToStorage(settings);
			// Only the members change; keep a valid manual vocal selection.
			EnsureVocal();
			PlayerPrefs.SetString(PrefSlotsMusic, string.Empty);
			EnsureSlots();
		}

		private string SlotsKey => MVDeck.SongKey(musicId);

		/// <summary>The slots were laid before it was known who is on stage beside the line-up (MVStage).</summary>
		private bool stageUnknown;

		/// <summary>The chosen MV is a film: nobody to choose, the line-up stays that of the last 3D MV.</summary>
		private bool IsFilm => mvKind != MVKind.Stage;

		private void EnsureSlots()
		{
			stageUnknown = !IsFilm && !MVStage.Knows(musicId);
			if (!IsFilm) MVDeck.LoadSlots(musicId);
			else if (MVDeck.IsEmpty)
			{
				// Nothing was picked yet: the game's live scene wants a deck for a film too.
				int stage = musics.FirstOrDefault(m => MVCatalog.Has(m.id, MVKind.Stage))?.id ?? 0;
				if (stage != 0) MVDeck.LoadSlots(stage);
			}
		}

		private void TickStage(bool online)
		{
			if (!stageUnknown) return;
			MVStage.Tick(musicId, online);
			if (MVStage.Knows(musicId)) EnsureSlots();
		}

		/// <summary>Null when the MV starts, otherwise why not.</summary>
		private string Play()
		{
			if (!ready || launcher.Busy || musicId == 0 || vocalId == 0)
			{
				return launcher.Busy ? "正在处理其他任务，请稍后再试" : !ready ? "数据尚未同步完成，请稍后再试" : "请先选择歌曲";
			}
			if (!IsFilm && !MVDeck.IsComplete(musicId))
			{
				const string empty = "有空位：每个位置都需要一个角色";
				launcher.SetStatus(empty, false);
				return empty;
			}
			SetOriginalMember(originalMember);
			Leave(() => MVLaunch.RequestPlay(musicId, vocalId, originalMember, mvKind));
			return null;
		}

		/// <summary>播放 from the page (the button or Return on the chosen song): why not, as a message.</summary>
		private void PlayFromPage()
		{
			string error = PlayWhenHere();
			if (error == null) return;
			// The way forward for an empty slot is on this page.
			if (error.StartsWith("有空位")) error += "（在「舞台成员」中点击「换角色」）";
			Notice(error, ReSekaiToastKind.Warn);
		}

		/// <summary>
		/// On to a scene of the game. A download of this page's own (a jacket, a 试听) ends first: the game's downloader drops
		/// the list it is on when the scene starts its own, and what waited for it would never hear.
		/// The version picked by hand waits for the page to come back, also when the MV never got as far as its music.
		/// </summary>
		private void Leave(Action go)
		{
			MVCdn.Closed = true;
			MVLaunch.KeepSessionVocal(musicId, vocalPickedManually ? vocalId : 0);
			if (!MVCdn.Downloading)
			{
				go();
				return;
			}
			launcher.Run("正在准备", false, async ct =>
			{
				try
				{
					await MVCdn.DownloadsDoneAsync(ct);
				}
				catch (OperationCanceledException)
				{
					MVCdn.Closed = false; // staying here
					throw;
				}
				go();
			}).Forget();
		}

		// ---- for the remote control (ReSekaiRemote)

		public bool IsBusy => launcher.Busy;

		public bool IsReady => ready;

		public bool Online => launcher.Net == ReSekaiLauncher.NetState.Online;

		public bool HasMusic(int id) => musics.Any(m => m.id == id);

		/// <summary>The song has an MV in Japan's data that the list leaves out: its release is still ahead and 显示未上线内容 is off.</summary>
		public bool IsHiddenSpoiler(int id)
		{
			return !MVSelectionSettings.ShowSpoilers && !HasMusic(id) && MVServers.Open.Contains(MVServers.Japan) && Master.GetMasterMusicAll(id)?.music?.publishedAt > TimeUtility.GetCurrentTimestamp()
				&& Master.GetMusicCategoryEntries(id).Any();
		}

		/// <summary>A message in the status line and as a toast (MVLaunchArgs: a song another app asked for).</summary>
		public void ShowNotice(string text)
		{
			Notice(text, ReSekaiToasts.Guess(text));
		}

		public string StatusLine => launcher.Status;

		/// <summary>What the 试听 plays now (a vocal's assetbundleName), or null.</summary>
		public string PreviewPlaying => preview.Playing;

		public float Progress => launcher.Progress;

		/// <summary>The songs that answer the query (MVNames.Find), best first; <paramref name="found"/> gets how each one does.</summary>
		public List<MasterMusicAll> FindMusics(string query, Dictionary<int, MVNames.Hit> found = null)
		{
			query = (query ?? string.Empty).Trim();
			if (query.Length == 0)
			{
				return musics.ToList();
			}
			return musics.Select(m => (m, hit: MVNames.Find(m, query, SingerNames))).Where(x => x.hit.Match != MVNames.Match.None).OrderBy(x => x.hit.Match).Select(x =>
			{
				if (found != null) found[x.m.id] = x.hit;
				return x.m;
			}).ToList();
		}

		/// <summary>Everyone who sings one of the song's versions, for the search: Japanese and Latin names.</summary>
		private static IEnumerable<string> SingerNames(MasterMusicAll m)
		{
			foreach (MasterMusicVocal v in m.musicVocals ?? new MasterMusicVocal[0])
			{
				foreach (MasterMusicVocalCharacter c in v.characters ?? new MasterMusicVocalCharacter[0])
				{
					if (c.characterType == "game_character")
					{
						MasterGameCharacter g = Master.GetMasterGameCharacter(c.characterId);
						if (g == null) continue;
						yield return CharacterName(g);
						yield return g.FullNameEnglish;
					}
					else
					{
						MasterOutsideCharacter o = Master.GetMasterOutsideCharacter(c.characterId);
						if (o != null) yield return o.name;
					}
				}
			}
		}

		public static string DescribeVocal(MasterMusicVocal v) => VocalName(v);

		/// <summary>The songs of <see cref="FindMusics"/> that have this kind of MV.</summary>
		public List<MasterMusicAll> FindMusics(string query, MVKind kind) => FindMusics(query).Where(m => MVCatalog.Has(m.id, kind)).ToList();

		/// <summary>The panel's own steps: pick the MV, the version, the vocal and the members, then play. Null when it starts. Without a kind: 3D, or the film of a song that has none.</summary>
		public string RemotePlay(int id, int? vocal, DefaultMusicType? type, bool? original, IList<(int character, UnitType? unit)> members, IList<MVHairSwapSpec> hairSwaps = null, MVKind kind = MVKind.None)
		{
			if (launcher.Asking) return "正在忙：请先处理当前确认弹窗";
			if (!ready || launcher.Busy)
			{
				return launcher.Busy ? "正在处理其他任务，请稍后再试" : "数据尚未同步完成，请稍后再试";
			}
			MasterMusicAll music = musics.FirstOrDefault(m => m.id == id);
			if (music == null)
			{
				return IsHiddenSpoiler(id) ? $"编号 {id} 的歌还没上线，要播放请先在设置页「MV 选曲」打开「{SpoilersLabel}」" : $"没有编号为 {id} 的 MV（用 list_mvs 查）";
			}
			if (kind == MVKind.None) kind = MVCatalog.FirstOf(id);
			if (!MVCatalog.Has(id, kind)) return $"此歌曲没有 {MVCatalog.NameOf(kind)}";
			if (musicId != id) SelectMusic(id, kind);
			else if (mvKind != kind) PickKind(kind);
			if (IsFilm && members != null) return $"{MVCatalog.NameOf(kind)} 为影像，不能指定成员";
			if (type.HasValue && type.Value != MusicType)
			{
				if (!HasBothMusicTypes(music))
				{
					return "这首 MV 只有一种成员版本";
				}
				SetMusicType(type.Value);
			}
			if (vocal.HasValue)
			{
				if (!IsVocalFit(vocal.Value))
				{
					return MVVocalSelection.IsValid(music, vocal.Value) ? $"编号为 {vocal.Value} 的演唱版本没有 {MVCatalog.NameOf(kind)}" : $"此歌曲没有编号为 {vocal.Value} 的演唱版本";
				}
				vocalId = vocal.Value;
				vocalPickedManually = true;
			}
			if (members != null)
			{
				int slots = MVDeck.SlotCount(id);
				// Five also for an MV with fewer: what callers from before its real number sent.
				// The line-up alone will do where everybody is on stage: the others stay, and make room.
				int lineup = MVDeck.LineupCount(id);
				if (members.Count != slots && members.Count != lineup && (members.Count != 5 || slots > 5))
				{
					return $"这首 MV 有 {slots} 个位置，members 要给 {slots} 个{(slots > lineup ? $"（或前 {lineup} 个）" : string.Empty)}";
				}
				if (slots > lineup && members.Count == slots && members.Select(m => m.character).Distinct().Count() < slots)
				{
					return $"这首 MV 的 {slots} 个位置上每人只出现一次，members 里有重复的角色";
				}
				for (int i = 0; i < slots && i < members.Count; i++)
				{
					MasterGameCharacter character = Master.GetMasterGameCharacter(members[i].character);
					if (character == null)
					{
						return $"没有编号为 {members[i].character} 的角色";
					}
					List<UnitType> units = MVDeck.Units(character);
					UnitType unit = members[i].unit ?? units[0];
					if (!units.Contains(unit))
					{
						return $"{CharacterName(character)} 没有 {unit} 这个团体";
					}
					if (!MVDeck.SetSlot(i, character.id, unit))
					{
						return $"{CharacterName(character)}（{UnitName(unit)}）没有可用的卡";
					}
					if (hairSwaps != null && i < hairSwaps.Count)
					{
						MVHairSwapStore.SetSlot(i, hairSwaps[i]);
					}
				}
				MVStage.Settle(id);
				MVPresets.KeepSong();
			}
			if (original.HasValue)
			{
				SetOriginalMember(original.Value);
			}
			else if (members != null)
			{
				UseSlots();
			}
			return Play();
		}

		private void SetOriginalMember(bool value)
		{
			originalMember = value;
			MVSelectionSettings.SetOriginalMember(value);
		}

		private void OpenCostume(int slot, CostumePartType startPart = CostumePartType.body)
		{
			if (!ready || launcher.Busy)
			{
				return;
			}
			UseSlots();
			Leave(() => MVLaunch.RequestCostume(slot, startPart));
		}

		/// <summary>
		/// Changing who stands where or what they wear means the slots are wanted: with the MV's own members switched on
		/// the change would not reach the stage.
		/// </summary>
		private void UseSlots()
		{
			bool wasOriginal = originalMember;
			SetOriginalMember(false);
			if (wasOriginal) Notice("已关闭「原版成员」：播放时使用此处的角色和服装", ReSekaiToastKind.Info);
		}

		// The entries to the game's own screens: one label and one tip each, wherever they are drawn.
		private const string NativeLabel = "原版界面";
		private const string NativeTip = "用游戏自己的界面选歌、编队和换装";
		private const string MembersLabel = "成员";
		/// <summary>The member page shows ライブ衣装 alone since its 編成 entry was removed (NAT-8): no 编队 here.</summary>
		private const string MembersTip = "用游戏自己的界面给任一角色换装（初音未来等可选各团的版本）";
		private const string WardrobeLabel = "角色服装";
		private const string HairLabel = "换发型";
		private const string ClearHairLabel = "清除移植的发型";
		private const string WardrobeTip = "更改任一角色平时穿的服装（进入游戏的换装界面）";

		/// <summary>The game's own MV list, MV confirm, deck and costume screens instead of this panel.</summary>
		private void OpenNative()
		{
			if (!ready || launcher.Busy) return;
			Leave(MVLaunch.RequestSelect);
		}

		private void OpenMembers()
		{
			if (!ready || launcher.Busy) return;
			Leave(MVLaunch.RequestMembers);
		}

		private void OpenWardrobePicker()
		{
			pickSlot = -1;
			pickCharacter = null;
			pickerScroll = Vector2.zero;
			pickMmd = false;
			wardrobeOpen = true;
		}

		private bool EverybodyOnStage => MVStage.Of(musicId).Others.Length > 0;

		private void ClosePicker()
		{
			pickSlot = -1;
			wardrobeOpen = false;
			pickCharacter = null;
		}

		private void PickCharacter(MasterGameCharacter character)
		{
			List<UnitType> units = MVDeck.Units(character);
			if (units.Count > 1)
			{
				pickCharacter = pickCharacter == character ? null : character;
				return;
			}
			ApplyPick(character, units[0]);
		}

		private void ApplyPick(MasterGameCharacter character, UnitType unit)
		{
			if (wardrobeOpen)
			{
				ClosePicker();
				if (!ready || launcher.Busy) return;
				Leave(() => MVLaunch.RequestWardrobe(character.id, unit));
				return;
			}
			// With everybody on stage whoever is picked stands somewhere already: the two change places.
			int there = EverybodyOnStage ? System.Array.IndexOf(MVDeck.Characters(musicId), character.id) : -1;
			if (there >= 0 && MVDeck.Slots[pickSlot].characterId != character.id) MVDeck.Swap(pickSlot, there);
			if (!MVDeck.SetSlot(pickSlot, character.id, unit))
			{
				Notice($"出错：{CharacterName(character)}（{UnitName(unit)}）没有可用的卡", ReSekaiToastKind.Error);
			}
			else
			{
				// A game character picked for the position takes the MMD model's place.
				if (Mmd.MmdStandIns.PathFor(pickSlot) != null) Mmd.MmdStandIns.Set(pickSlot, null);
				UseSlots();
				MVPresets.KeepSong();
			}
			ClosePicker();
		}

		private static string CharacterName(MasterGameCharacter c)
		{
			return c == null ? "?" : (c.firstName ?? string.Empty) + (c.givenName ?? string.Empty);
		}

		internal static string UnitName(UnitType unit)
		{
			return UnitNames.TryGetValue(unit, out string name) ? name : unit.ToString();
		}

		private static string VocalCaption(MasterMusicVocal v)
		{
			return string.IsNullOrEmpty(v.caption) ? v.musicVocalType : v.caption;
		}

		private static string VocalName(MasterMusicVocal v)
		{
			string singers = Singers(v);
			return string.IsNullOrEmpty(singers) ? VocalCaption(v) : VocalCaption(v) + " · " + singers;
		}

		/// <summary>Who sings this version (game characters and outside characters such as the original singer).</summary>
		private static string Singers(MasterMusicVocal v)
		{
			if (v.characters == null || v.characters.Length == 0)
			{
				return string.Empty;
			}
			// 「、」: the font draws 「・」 with a wide gap after it.
			return string.Join("、", v.characters.OrderBy(c => c.seq).Select(c =>
			{
				if (c.characterType == "game_character")
				{
					MasterGameCharacter g = Master.GetMasterGameCharacter(c.characterId);
					return g != null ? CharacterName(g) : "?";
				}
				MasterOutsideCharacter o = Master.GetMasterOutsideCharacter(c.characterId);
				return o != null ? o.name : "?";
			}));
		}

		// ------------------------------------------------------------------ drawing

		private void OnGUI()
		{
			if (spinId != 0)
			{
				// The game takes no taps until 随机 is done (ScreenLayerSoloLiveMusicSelectBase.OnShuffleStart).
				EventType type = Event.current.type;
				if (type != EventType.Repaint && type != EventType.Layout) Event.current.Use();
			}
			bool picking = pickSlot >= 0 || wardrobeOpen, hairPicking = hairSlot >= 0, filtering = filterOpen && launcher.Page == 0, editing = servers.IsOpen;
			// The search field keeps the keyboard when a song or a button is clicked: a dialog opening over it takes it away.
			bool dialog = picking || hairPicking || specialCutsOpen || lineupsOpen || creditsOpen || filtering || editing;
			if (dialog && !dialogShown) GUIUtility.keyboardControl = 0;
			dialogShown = dialog;
			// Unity gives Update no key presses while a text field has the keyboard, so Esc leaves the field from here.
			if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape && GUIUtility.keyboardControl != 0 && string.IsNullOrEmpty(Input.compositionString))
			{
				ReSekaiInput.LeaveField();
				Event.current.Use();
			}
			RenderCreditCard();
			Rect body = launcher.Begin(dialog);
			if (launcher.Page != 0)
			{
				launcher.DrawPage(body);
			}
			else if (body.width < 720f)
			{
				float h = Mathf.Round(body.height * 0.4f);
				DrawList(new Rect(body.x, body.y, body.width, h - 5f));
				DrawRight(new Rect(body.x, body.y + h + 5f, body.width, body.height - h - 5f));
			}
			else
			{
				float gap = launcher.Compact ? 10f : 20f;
				float w = Mathf.Round(Mathf.Clamp(body.width * 0.405f, 280f, 620f));
				DrawList(new Rect(body.x, body.y, w, body.height));
				DrawRight(new Rect(body.x + w + gap, body.y, body.width - w - gap, body.height));
			}
			if (picking)
			{
				launcher.BeginModal();
				DrawPicker();
			}
			else if (hairPicking)
			{
				launcher.BeginModal();
				DrawHairPicker();
			}
			else if (specialCutsOpen)
			{
				launcher.BeginModal();
				DrawSpecialCutsModal();
			}
			else if (lineupsOpen)
			{
				launcher.BeginModal();
				DrawLineups();
			}
			else if (creditsOpen)
			{
				launcher.BeginModal();
				DrawCredits();
			}
			else if (filtering)
			{
				launcher.BeginModal();
				DrawFilterDialog();
			}
			else if (editing)
			{
				launcher.BeginModal();
				servers.DrawDialog();
			}
			launcher.End();
		}

		private void DrawRight(Rect rect)
		{
			if (spinId != 0) DrawShuffle(rect);
			else DrawDetail(rect);
		}

		private void DrawDetail(Rect rect)
		{
			G.Panel(rect);
			MasterMusicAll music = Current;
			if (music == null)
			{
				G.Text(rect, ready ? "在左侧选择一首歌曲" : "同步完成后，在这里选择演唱版本和成员", 14, G.TextFaint, false, TextAnchor.MiddleCenter);
				if (launcher.Busy) launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 108f, rect.width - 48f, 84f));
				return;
			}
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;

			// Header of the song: number, title, who wrote it; 试听 and 收藏 at its right end.
			float jacketSize = compact ? 56f : 110f;
			float left = rect.x + pad + jacketSize + (compact ? 12f : 24f);
			float titleWidth = rect.xMax - pad - left;
			// Low but wide enough (the 1600 × 900 window): the title shares the first row with 试听 and 收藏, so the number and
			// who wrote the song get a line of their own under it instead of being cut short between the number and the
			// buttons. Only where the title fits whole beside the buttons as icons; else (a phone) the rows stay as they were.
			float iconButtons = ReSekaiWeb.Active ? G.ControlHeight : G.ControlHeight * 2f + 10f;
			bool titleFirst = compact && G.Measure(music.music.title, 19, true, ReSekaiFont.Game) <= titleWidth - iconButtons - 12f;
			float heroHeight = !compact ? 140f : titleFirst ? 80f : 84f;
			Rect hero = new Rect(rect.x, rect.y, rect.width, heroHeight);
			G.HeaderBand(hero, 20f);
			string number = "No. " + music.id;
			string credits = Credits(music.music);
			float tagWidth = G.TagWidth(number, 12);
			// The jacket in a white frame (深色: a faint light one), flat (no shadow).
			Rect jacketRect = new Rect(hero.x + pad, hero.y + (heroHeight - jacketSize) / 2f, jacketSize, jacketSize);
			float frame = compact ? 2f : 3f, jacketRadius = compact ? 10f : 14f;
			G.Round(new Rect(jacketRect.x - frame, jacketRect.y - frame, jacketSize + frame * 2f, jacketSize + frame * 2f), jacketRadius + frame, G.FrameColor);
			DrawJacket(jacketRect, music, true, jacketRadius);
			using (G.Slate())
			{
				if (titleFirst)
				{
					// The buttons keep their labels where the title with its Chinese one leaves the room, else their icons.
					float buttons = DrawSongButtons(hero.xMax - pad, hero.y + 6f, G.ControlHeight, music.id, left + TitleWidth(music, 19, 14) - 24f);
					DrawSongTitle(new Rect(left, hero.y + 6f, Mathf.Max(0f, buttons - 12f - left), G.ControlHeight), music, 19, 14);
					G.Tag(new Rect(left, hero.y + 50f, tagWidth, 24f), number, Color.white, G.Colors.Button, 12);
					float creditsLeft = left + tagWidth + 10f;
					CreditsLine(new Rect(creditsLeft, hero.y + 50f, hero.xMax - pad - creditsLeft, 24f), credits, 12);
				}
				else if (compact)
				{
					G.Tag(new Rect(left, hero.y + 16f, tagWidth, 24f), number, Color.white, G.Colors.Button, 12);
					float buttons = DrawSongButtons(hero.xMax - pad, hero.y + 8f, G.ControlHeight, music.id, left + tagWidth + 10f);
					float creditsLeft = left + tagWidth + 10f;
					CreditsLine(new Rect(creditsLeft, hero.y + 17f, buttons - 10f - creditsLeft, 22f), credits, 12);
					DrawSongTitle(new Rect(left, hero.y + 50f, titleWidth, 30f), music, 19, 14);
				}
				else
				{
					G.Tag(new Rect(left, hero.y + 22f, tagWidth, 26f), number, Color.white, G.Colors.Button, 12);
					DrawSongButtons(hero.xMax - pad, hero.y + 15f, G.ControlHeight, music.id, left + tagWidth + 16f);
					DrawSongTitle(new Rect(left, hero.y + 56f, titleWidth, 42f), music, 28, 16);
					CreditsLine(new Rect(left, hero.y + 100f, titleWidth, 24f), credits, 13);
				}
			}

			// The bottom bar: one main action (播放) and, beside it or above it, the game's own screens.
			float inner = rect.width - pad * 2f;
			PlayBar bar = MeasurePlayBar(inner, compact);
			Rect barRect = new Rect(rect.x + pad, rect.yMax - bar.Height, inner, bar.Height);
			// The bar is a shade off the panel (G.FootColor), under a hairline that runs the panel's width.
			G.RoundCorners(new Rect(rect.x, barRect.y, rect.width, bar.Height), new Vector4(0f, 0f, 20f, 20f), G.FootColor);
			G.Fill(new Rect(rect.x, barRect.y, rect.width, 1.5f), G.Hairline);
			float barPad = compact ? 10f : 14f;
			Rect actions = new Rect(barRect.x, barRect.y + barPad, barRect.width, bar.Height - barPad * 2f);
			if (Event.current.type == EventType.Layout) RefreshDownload(music);
			if (!launcher.DrawBusy(actions)) DrawPlay(actions, music, compact, bar);

			// Version, vocal and members between the two, scrolled when they do not fit.
			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			float top = hero.yMax + 1f;
			Rect view = new Rect(rect.x + pad, top, rect.xMax - rect.x - pad - 8f, barRect.y - top);
			float width = Mathf.Min(G.BeginScroll(20, view, ref detailScroll, detailHeight), rect.width - pad * 2f);
			bool two = width >= 640f;
			// One column in a low panel (the 1600 × 900 window): shorter rows and gaps, the vocals two to a row, so the first
			// stage members are in sight without scrolling (at 1600 × 900 the view is about 300 tall: 8 + 26 headings + 52
			// vocals + 10 + 40 members' head + 46 tools, then two member rows of 52 end at 282).
			bool tight = compact && !two;
			float topPad = tight ? 8f : compact ? 12f : 16f;
			if (two)
			{
				float leftWidth = Mathf.Round((width - 28f) * 0.48f);
				float a = DrawVersions(new G.Column(0f, topPad, leftWidth), music, false);
				float b = DrawSlots(new G.Column(leftWidth + 28f, topPad, width - leftWidth - 28f), false);
				detailHeight = Mathf.Max(a, b) + (compact ? 12f : 20f);
			}
			else
			{
				float a = DrawVersions(new G.Column(0f, topPad, width), music, tight);
				detailHeight = DrawSlots(new G.Column(0f, a + (tight ? 10f : 22f), width), tight) + (compact ? 12f : 20f);
			}
			G.EndScroll();
			GUI.enabled = was;
		}

		/// <summary>
		/// The buttons at the right of the song's header: 试听, 收藏; returns where they begin. Where they would run into
		/// <paramref name="leftLimit"/> they show their icons only (the label becomes the tip).
		/// </summary>
		private static float DrawSongButtons(float right, float y, float height, int id, float leftLimit)
		{
			bool fav = MVFavorites.Has(id);
			string favText = fav ? "已收藏" : "收藏";
			bool preview = !ReSekaiWeb.Active;
			bool on = MVPreview.On;
			float favWidth = Mathf.Max(G.ButtonWidth("已收藏", ReSekaiIcon.StarFilled, 13, height, null, ReSekaiIcon.None, null, true, 14f), 88f);
			float previewWidth = G.ButtonWidth("试听", ReSekaiIcon.Music, 13, height, null, ReSekaiIcon.None, null, on, 14f);
			bool iconsOnly = right - favWidth - (preview ? previewWidth + 10f : 0f) < leftLimit + 40f;
			if (iconsOnly)
			{
				favWidth = height;
				previewWidth = height;
			}
			float x = right - favWidth;
			if (G.Button(new Rect(x, y, favWidth, height), iconsOnly ? null : favText, fav ? ReSekaiIcon.StarFilled : ReSekaiIcon.Star, fav ? G.Look.Tinted : G.Look.Accent, false,
				iconsOnly ? (fav ? "已收藏（点击取消收藏）" : "收藏") : fav ? "点击取消收藏" : "加入「★」列表", null, 13))
			{
				MVFavorites.Toggle(id);
			}
			if (!preview) return x;
			x -= previewWidth + 10f;
			if (G.Button(new Rect(x, y, previewWidth, height), iconsOnly ? null : "试听", ReSekaiIcon.Music, on ? G.Look.Tinted : G.Look.Line, false,
				on ? "试听：开（选中歌曲时播放片段；点击关闭）" : "试听：关（点击打开）", null, 13))
			{
				MVPreview.On = !on;
			}
			return x;
		}

		/// <summary>The song's title, with its Chinese one after it when there is room; a click on the title copies it.</summary>
		private static void DrawSongTitle(Rect r, MasterMusicAll music, int size, int underSize)
		{
			string title = music.music.title;
			string zh = MVNames.Chinese(music);
			float width = G.Measure(title, size, true, ReSekaiFont.Game);
			float room = r.width - width - 14f;
			G.CopyOnClick(new Rect(r.x, r.y, Mathf.Min(r.width, width), r.height), title);
			if (zh != null && room >= Mathf.Min(120f, G.Measure(zh, underSize)))
			{
				G.Text(new Rect(r.x, r.y, width + 4f, r.height), title, size, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Game);
				G.Line(new Rect(r.x + width + 14f, r.y + (size - underSize) * 0.25f, room, r.height), zh, underSize, G.TextDim);
			}
			else
			{
				G.Line(r, title, size, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			}
		}

		/// <summary>The width the song's title takes with its Chinese one after it (as DrawSongTitle draws them).</summary>
		private static float TitleWidth(MasterMusicAll music, int size, int underSize)
		{
			float width = G.Measure(music.music.title, size, true, ReSekaiFont.Game);
			string zh = MVNames.Chinese(music);
			return zh == null ? width : width + 14f + G.Measure(zh, underSize);
		}

		/// <summary>Who wrote the song, on one line; cut short, it shows in full as the tip.</summary>
		private static void CreditsLine(Rect r, string credits, int size)
		{
			if (r.width < 40f || string.IsNullOrEmpty(credits)) return;
			G.Line(r, credits, size, G.TextDim);
			if (Event.current.type == EventType.Repaint && G.Hover(r) && G.Fit(credits, r.width, size) != credits) G.SetTip(credits);
		}

		private static string Credits(MasterMusic m)
		{
			var list = new List<string>(3);
			if (!string.IsNullOrEmpty(m.lyricist) && m.lyricist != "-") list.Add("作词 " + m.lyricist);
			if (!string.IsNullOrEmpty(m.composer) && m.composer != "-") list.Add("作曲 " + m.composer);
			if (!string.IsNullOrEmpty(m.arranger) && m.arranger != "-") list.Add("编曲 " + m.arranger);
			return string.Join(" · ", list);
		}

		private static void Heading(Rect r, string title, string note)
		{
			float w = G.Title(r, title, 15);
			if (note != null) G.Line(new Rect(r.x + w + 12f, r.y + 1f, r.width - w - 12f, r.height), note, 12, G.TextDim);
		}

		/// <summary>Height of a vocal's row and of a stage member's row: two lines of text with room around them.</summary>
		private const float DetailRowHeight = 58f;
		/// <summary>The same rows in a low one-column panel: the two lines with little room around them.</summary>
		private const float TightRowHeight = 48f;

		/// <summary>Where the two lines of a row (24 and 22 tall) start, centred in it.</summary>
		private static float RowTextTop(Rect row) => row.y + Mathf.Round((row.height - 46f) / 2f);

		/// <summary>
		/// Member version and vocal; returns where the column ends. <paramref name="tight"/>: a low one-column panel, with
		/// shorter headings and rows and the vocals two to a row.
		/// </summary>
		private float DrawVersions(G.Column col, MasterMusicAll music, bool tight)
		{
			float headHeight = tight ? 22f : 26f, headGap = tight ? 4f : 10f;
			DrawKinds(ref col, tight, headHeight, headGap);
			if (!IsFilm && HasBothMusicTypes(music))
			{
				Heading(col.Take(headHeight, headGap), "成员版本", "对应游戏的「楽曲の初期設定」");
				DefaultMusicType type = MusicType;
				int picked = G.Segmented(col.Take(G.LargeControlHeight + 4f, tight ? 10f : 22f), MusicTypeLabels, type == DefaultMusicType.sekai ? 0 : 1, 14);
				if (picked >= 0)
				{
					DefaultMusicType wanted = picked == 0 ? DefaultMusicType.sekai : DefaultMusicType.original_music;
					if (wanted != type) SetMusicType(wanted);
				}
			}
			Heading(col.Take(headHeight, headGap), "演唱版本", "含 cover / Another Vocal");
			MasterMusicVocal[] vocals = MVCatalog.VocalsOf(music).OrderBy(v => v.seq).ToArray();
			// Two to a row only where every vocal's name fits its half whole (VocalTextInset of a row's width go to the ring
			// and the margins); on a phone they keep a row each.
			float halfText = (col.W - 6f) / 2f - VocalTextInset(tight);
			int perRow = tight && vocals.Length > 1 && vocals.All(v => G.Measure(VocalCaption(v), 14, true, ReSekaiFont.Game) <= halfText) ? 2 : 1;
			for (int i = 0; i < vocals.Length; i += perRow)
			{
				Rect line = col.Take(tight ? TightRowHeight : DetailRowHeight, tight ? 4f : 6f);
				float w = perRow == 1 ? line.width : (line.width - 6f) / 2f;
				for (int k = 0; k < perRow && i + k < vocals.Length; k++) DrawVocal(new Rect(line.x + k * (w + 6f), line.y, w, line.height), vocals[i + k], tight);
			}
			return col.Y;
		}

		/// <summary>MV 类型, and which of the open servers have it.</summary>
		private void DrawKinds(ref G.Column col, bool tight, float headHeight, float headGap)
		{
			Rect tabs;
			if (tight)
			{
				var row = new G.Row(col.Take(G.SegmentedHeight, 4f), 12f);
				float title = G.TitleWidth("MV 类型", 15) + 4f;
				G.Title(row.Left(title), "MV 类型", 15);
				tabs = row.Rest();
			}
			else
			{
				Heading(col.Take(headHeight, headGap), "MV 类型", null);
				tabs = col.Take(G.LargeControlHeight, 6f);
			}
			int picked = G.Segmented(tabs, MVCatalog.KindNames, MVCatalog.IndexOf(mvKind), 14, off: i => !MVCatalog.Has(musicId, MVCatalog.Kinds[i]));
			ReSekaiServer[] owners = MVCatalog.OwnersOf(musicId, mvKind);
			int open = MVServers.Open.Length;
			string says = open == 1 ? "收录于" + MVServers.Open[0].Name : owners.Length == open ? "已开启的区服均已收录" : "仅收录于" + string.Join("、", owners.Select(s => s.Name));
			G.Line(col.Take(20f, tight ? 8f : 18f), says, 12, G.TextDim);
			if (picked >= 0 && MVCatalog.Kinds[picked] != mvKind) PickKind(MVCatalog.Kinds[picked]);
		}

		/// <summary>What a vocal's row keeps from its text: the ring at the left and the margins (closer in a tight panel).</summary>
		private static float VocalTextInset(bool tight) => tight ? 52f : 62f;

		/// <summary>A vocal to pick: the ring, its name and who sings it; cut short, both show in full as the tip.</summary>
		private void DrawVocal(Rect row, MasterMusicVocal v, bool tight)
		{
			bool on = v.id == vocalId, was = GUI.enabled, fits = MVCatalog.Fits(musicId, v.id, mvKind);
			GUI.enabled = was && fits;
			if (G.Click(row, 0x7E00 + v.id, out bool hover, out bool down) && !on)
			{
				vocalId = v.id;
				vocalPickedManually = true;
			}
			GUI.enabled = was;
			if (Event.current.type != EventType.Repaint) return;
			if (!fits && G.Hover(row)) G.SetTip($"此演唱版本没有 {MVCatalog.NameOf(mvKind)}");
			Color shade = GUI.color;
			if (!fits) GUI.color = new Color(shade.r, shade.g, shade.b, shade.a * 0.45f);
			DrawVocalRow(row, v, tight, on, hover, down);
			GUI.color = shade;
		}

		private void DrawVocalRow(Rect row, MasterMusicVocal v, bool tight, bool on, bool hover, bool down)
		{
			bool focused = G.LastControlFocused;
			G.Round(row, 16f, on ? Color.Lerp(G.PanelColor, G.AccentColor, 0.1f) : hover && !down ? G.Raised : G.PanelColor);
			G.RoundOutline(row, 16f, 2f, on ? G.AccentLight : G.Colors.Edge);
			// The ring 16 in (12 tight), the text 50 in (42) and 12 from the right (10): VocalTextInset.
			Rect ring = new Rect(row.x + (tight ? 12f : 16f), row.center.y - 10f, 20f, 20f);
			if (on)
			{
				G.Dot(ring.center.x, ring.center.y, 10f, G.AccentFill);
				G.Dot(ring.center.x, ring.center.y, 4f, Color.white);
			}
			else
			{
				G.RoundOutline(ring, 10f, 2f, G.Colors.Edge);
			}
			string caption = VocalCaption(v);
			string singers = Singers(v);
			float tx = row.x + (tight ? 42f : 50f), tw = row.xMax - tx - (tight ? 10f : 12f);
			string codes = MVServers.BadgeOf(MVCatalog.OwnersOf(v));
			if (codes != null)
			{
				float cw = CodesWidth(codes);
				DrawCodes(new Rect(row.xMax - 12f - cw, row.center.y - 9f, cw, 18f), codes);
				tw -= cw + 10f;
			}
			bool cut = G.Fit(caption, tw, 14, true, ReSekaiFont.Game) != caption;
			if (string.IsNullOrEmpty(singers))
			{
				G.Line(new Rect(tx, row.y, tw, row.height), caption, 14, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			}
			else
			{
				float top = RowTextTop(row);
				G.Line(new Rect(tx, top, tw, 24f), caption, 14, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				G.Line(new Rect(tx, top + 24f, tw, 22f), singers, 12, on ? G.AccentInk : G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				cut |= G.Fit(singers, tw, 12, false, ReSekaiFont.Game) != singers;
			}
			if (!cut) return;
			string tip = string.IsNullOrEmpty(singers) ? caption : caption + "\n" + singers;
			if (hover) G.SetTip(tip);
			else if (focused) G.SetFocusTip(tip);
		}

		/// <summary>
		/// Buttons laid left to right, wrapping to a new line when the next does not fit; each gets its own rect (the
		/// width is cut to the column's). Returns the rects in order.
		/// </summary>
		private static Rect[] Flow(ref G.Column col, float[] widths, float height, float gap)
		{
			var rects = new Rect[widths.Length];
			Rect line = col.Take(height);
			float x = 0f;
			for (int i = 0; i < widths.Length; i++)
			{
				float w = Mathf.Min(widths[i], col.W);
				if (x > 0f && x + w > col.W + 0.5f)
				{
					col.Space(gap);
					line = col.Take(height);
					x = 0f;
				}
				rects[i] = new Rect(line.x + x, line.y, w, height);
				x += w + gap;
			}
			return rects;
		}

		private void FillOriginalMembers()
		{
			int count = MVDeck.SlotCount(musicId);
			bool needConfirm = MVSelectionSettings.ConfirmFillOriginal && MVDeck.WouldOriginalFillChange(musicId)
				&& !MVPresets.ContainsLineup(MVDeck.Capture(count), count);
			int targetMusicId = musicId;
			string targetKey = SlotsKey;
			void Fill(bool dontAskAgain)
			{
				if (musicId != targetMusicId || SlotsKey != targetKey) return;
				MVPresets.ForgetSong(targetKey);
				MVDeck.SetOriginalMembers(targetMusicId);
				if (dontAskAgain) MVSelectionSettings.ConfirmFillOriginal = false;
				Notice("已填入原版成员", ReSekaiToastKind.Success);
			}

			if (!needConfirm)
			{
				Fill(false);
				return;
			}
			launcher.AskWithCheck("填入原版成员", "你当前设置的阵容还没有保存，确定重置阵容吗？", "下次不再提醒", "确认", true, Fill, "取消");
		}

		/// <summary>
		/// The stage members: who stands where and what they wear; returns where the column ends. <paramref name="tight"/>: a
		/// low one-column panel, with the head on one line and shorter rows.
		/// </summary>
		private float DrawSlots(G.Column col, bool tight)
		{
			if (IsFilm)
			{
				// Where 舞台成员 stands for a 3D one.
				Rect title = col.Take(tight ? 36f : 30f, 4f);
				G.Title(tight ? title : new Rect(title.x, title.y, title.width, 24f), "影像 MV", 15);
				const string note = "MV 为影像，不能更换成员、服装和镜头。";
				float high = G.ParagraphHeight(note, 13, col.W);
				G.Paragraph(col.Take(high, 0f), note, 13, G.TextDim);
				return col.Y;
			}
			// Head: the title and what the slots mean now at the left, the 原版成员 switch at the right.
			Rect head = col.Take(tight ? 36f : 46f, tight ? 4f : 8f);
			const string switchLabel = "原版成员";
			float labelWidth = G.Measure(switchLabel, 13) + 4f;
			Rect toggle = new Rect(head.xMax - 44f, head.center.y - 12f, 44f, 24f);
			float headText = head.width - 44f - 10f - labelWidth - 16f;
			int models = originalMember ? 0 : MmdCount(MVDeck.SlotCount(musicId));
			string headNote = originalMember ? "使用 MV 自带的角色和服装" : models > 0 ? $"{models} 个位置由 MMD 模型来跳" : MVPresets.HasSong(SlotsKey) ? "此 MV 已记住修改过的角色和服装" : "每个位置的角色和服装";
			if (tight)
			{
				// One line: the title, then the note where it fits whole (the switch's tip says the same).
				float titleWidth = Mathf.Min(G.TitleWidth("舞台成员", 15) + 4f, headText);
				G.Title(new Rect(head.x, head.y, titleWidth, head.height), "舞台成员", 15);
				float noteRoom = headText - titleWidth - 12f;
				if (G.Measure(headNote, 12) <= noteRoom) G.Text(new Rect(head.x + titleWidth + 12f, head.y + 1f, noteRoom, head.height), headNote, 12, G.TextDim);
			}
			else
			{
				G.Title(new Rect(head.x, head.y, headText, 24f), "舞台成员", 15);
				G.Line(new Rect(head.x, head.y + 24f, headText, 20f), headNote, 12, G.TextDim);
				if (Event.current.type == EventType.Repaint && G.Hover(new Rect(head.x, head.y, headText, head.height)) && G.Fit(headNote, headText, 12) != headNote) G.SetTip(headNote);
			}
			G.Text(new Rect(toggle.x - 10f - labelWidth, toggle.y, labelWidth, 24f), switchLabel, 13, G.TextDim, false, TextAnchor.MiddleRight);
			bool wanted = G.Switch(toggle, originalMember, 0x7D01, "开启：使用 MV 自带的角色和服装；关闭：使用下方各位置的设定");
			if (wanted != originalMember) SetOriginalMember(wanted);
			DrawSpecialCuts(ref col, tight);

			// What concerns all the slots, above them, so it is seen without scrolling.
			const string lineupLabel = "阵容预设", resetLabel = "填入原版成员";
			const float toolHeight = 40f;
			bool anyHairSwap = MVHairSwapStore.Any(MVDeck.SlotCount(musicId));
			float[] widths =
			{
				G.ButtonWidth(lineupLabel, ReSekaiIcon.List, 13, toolHeight, null, ReSekaiIcon.None, null, false, 14f),
				G.ButtonWidth(resetLabel, ReSekaiIcon.Undo, 13, toolHeight, null, ReSekaiIcon.None, null, false, 14f),
				G.ButtonWidth(WardrobeLabel, ReSekaiIcon.Pencil, 13, toolHeight, null, ReSekaiIcon.None, null, false, 14f),
				anyHairSwap ? G.ButtonWidth(ClearHairLabel, ReSekaiIcon.Trash, 13, toolHeight, null, ReSekaiIcon.None, null, false, 14f) : 0f
			};
			if (!anyHairSwap) System.Array.Resize(ref widths, 3);
			Rect[] tools = Flow(ref col, widths, toolHeight, 8f);
			col.Space(tight ? 6f : 10f);
			if (G.Button(tools[0], lineupLabel, ReSekaiIcon.List, G.Look.Panel, false, "将成员、服装和移植的发型保存为预设，或套用到此 MV", null, 13))
			{
				lineupsOpen = true;
				lineupName = null;
				lineupScroll = Vector2.zero;
			}
			if (G.Button(tools[1], resetLabel, ReSekaiIcon.Undo, G.Look.Panel, false, "将 MV 自带的角色放回各个位置，此 MV 不再保留改动；角色穿着各自设定的服装", null, 13))
			{
				FillOriginalMembers();
			}
			if (G.Button(tools[2], WardrobeLabel, ReSekaiIcon.Pencil, G.Look.Panel, false, WardrobeTip, null, 13))
			{
				OpenWardrobePicker();
			}
			if (anyHairSwap && G.Button(tools[3], ClearHairLabel, ReSekaiIcon.Trash, G.Look.Panel, false, "所有位置均恢复为角色自己的发型", null, 13))
			{
				MVHairSwapStore.ClearAll();
				MVPresets.KeepSong();
				Notice("已清除所有移植的发型", ReSekaiToastKind.Success);
			}

			if (models > 0) DrawCreditsStrip(col.Take(44f, tight ? 4f : 8f));

			MVOnlyDeckCharacterLocalData[] slots = MVDeck.Slots;
			MVOnlyDeckCostumeLocalData[] costumes = MVDeck.Costumes;
			int count = MVDeck.SlotCount(musicId);
			bool low = tight || count > 6;
			// Two buttons a row, with their icons; on a narrow column the icons alone (the label becomes the tip).
			const float buttonHeight = 40f;
			float swapWidth = G.ButtonWidth("换角色", ReSekaiIcon.Refresh, 13, buttonHeight, null, ReSekaiIcon.None, null, false, 12f);
			float dressWidth = G.ButtonWidth("换装", ReSekaiIcon.Pencil, 13, buttonHeight, null, ReSekaiIcon.None, null, false, 12f);
			float hairWidth = G.ButtonWidth(HairLabel, ReSekaiIcon.Copy, 13, buttonHeight, null, ReSekaiIcon.None, null, false, 12f);
			bool iconsOnly = col.W - 52f - 120f < swapWidth + dressWidth + hairWidth + 12f + buttonHeight + 6f + 8f;
			if (iconsOnly) swapWidth = dressWidth = hairWidth = buttonHeight;
			Color saved = GUI.color;
			// With the MV's own members on, the slots are not what shows on stage.
			if (originalMember) GUI.color = new Color(saved.r, saved.g, saved.b, saved.a * 0.55f);
			for (int i = 0; i < count && i < slots.Length; i++)
			{
				MVOnlyDeckCharacterLocalData slot = slots[i];
				MasterGameCharacter c = slot.characterId != 0 ? Master.GetMasterGameCharacter(slot.characterId) : null;
				MVHairSwapSpec hairSwapRaw = MVHairSwapStore.GetSlotRaw(i);
				Rect row = col.Take(low ? TightRowHeight : DetailRowHeight, low ? 4f : 6f);
				G.Round(row, 14f, G.Raised);
				string mmd = Mmd.MmdStandIns.PathFor(i);
				if ((mmd != null || hairSwapRaw != null && hairSwapRaw.IsActive) && !originalMember) G.RoundOutline(row, 14f, 1f, G.Accent(0.45f));
				// The position: a slate disc with its number.
				Rect tile = new Rect(row.x + 12f, row.center.y - 14f, 28f, 28f);
				G.Round(tile, 14f, G.TabOnColor);
				G.Text(tile, (i + 1).ToString(), 12, Color.white, true, TextAnchor.MiddleCenter);

				var buttons = new G.Row(row.x, row.xMax - 10f, row.y, row.height, 6f);
				if (mmd != null)
				{
					// The model brings its own hair and clothes: those buttons would do nothing.
					DrawMmdRow(row, ref buttons, i, c, mmd, iconsOnly);
					continue;
				}
				bool e = GUI.enabled;
				GUI.enabled = e && c != null;
				if (G.Button(buttons.FromRight(dressWidth, buttonHeight), iconsOnly ? null : "换装", ReSekaiIcon.Pencil, G.Look.Panel, false,
					iconsOnly ? "换装（进入游戏的换装界面）" : "进入游戏的换装界面", null, 13)) OpenCostume(i);
				string hairTip = hairSwapRaw != null ? "换发型：" + MVHairCatalog.Describe(hairSwapRaw) : "换发型：换上其他角色的发型";
				if (G.Button(buttons.FromRight(hairWidth, buttonHeight), iconsOnly ? null : HairLabel, ReSekaiIcon.Copy,
					hairSwapRaw != null ? G.Look.Tinted : G.Look.Panel, false, hairTip, null, 13)) OpenHairPicker(i);
				GUI.enabled = e;
				if (G.Button(buttons.FromRight(swapWidth, buttonHeight), iconsOnly ? null : "换角色", ReSekaiIcon.Refresh, G.Look.Panel, false,
					iconsOnly ? "换角色" : null, null, 13)) OpenPicker(i);
				// Left of the buttons every row has, which so stay in line.
				if (c != null && MVDeck.HasOwnCostume(i)
					&& G.Button(buttons.FromRight(buttonHeight, buttonHeight), null, ReSekaiIcon.Undo, G.Look.Ghost, false, "恢复此角色的默认服装", null, 0, ReSekaiIcon.None, null, null, 10f))
				{
					MVDeck.ResetCostume(i);
					UseSlots();
					MVPresets.KeepSong();
					Notice($"已为{CharacterName(c)}恢复默认服装", ReSekaiToastKind.Success);
				}
				if (Event.current.type != EventType.Repaint) continue;
				string sub = string.Empty;
				if (hairSwapRaw != null)
				{
					// The whole of it is the tip of 换发型.
					sub = hairSwapRaw.IsActive ? MVHairCatalog.GetCharacterDisplayName(hairSwapRaw.donorCharacterId) + "的发型" : MVHairCatalog.Describe(hairSwapRaw);
				}
				else
				{
					if (c != null && c.SupportUnitType == SupportUnitType.full) sub = UnitName(CP.TextUtility.StringToEnum(slot.unit, UnitType.none));
					if (i < costumes.Length && costumes[i].bodyCostume3dId != 0)
					{
						string body = MVWardrobe.NameOf(costumes[i].bodyCostume3dId);
						if (body != null) sub = sub.Length > 0 ? sub + " · " + body : body;
					}
				}
				float tx = row.x + 54f, tw = buttons.Right - tx - 4f;
				if (sub.Length == 0)
				{
					G.Line(new Rect(tx, row.y, tw, row.height), c == null ? "空位" : CharacterName(c), 14, c == null ? G.TextFaint : G.TextColor, true, TextAnchor.MiddleLeft, c == null ? ReSekaiFont.Ui : ReSekaiFont.Game);
				}
				else
				{
					float top = RowTextTop(row);
					G.Line(new Rect(tx, top, tw, 24f), c == null ? "空位" : CharacterName(c), 14, G.TextColor, true, TextAnchor.MiddleLeft, c == null ? ReSekaiFont.Ui : ReSekaiFont.Game);
					G.Line(new Rect(tx, top + 24f, tw, 22f), sub, 12, hairSwapRaw != null ? G.AccentInk : G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Game);
					if (Event.current.type == EventType.Repaint && G.Hover(new Rect(tx, row.y, tw, row.height)) && G.Fit(sub, tw, 12, false, ReSekaiFont.Game) != sub) G.SetTip(sub);
				}
			}
			GUI.color = saved;
			return col.Y;
		}

		/// <summary>How the play bar is laid out at a width: the game's screens beside the play button, or above it.</summary>
		private struct PlayBar
		{
			public float Height, PlayWidth, NativeWidth, MembersWidth, DownloadWidth;
			public bool OneRow;
			/// <summary>What the bar says stands over its buttons: beside them there is no room for it.</summary>
			public bool Stacked;
			/// <summary>The game's screens as icons only.</summary>
			public bool Icons;
		}

		private const float PlayHeight = 48f;

		private PlayBar MeasurePlayBar(float width, bool compact)
		{
			var bar = new PlayBar
			{
				PlayWidth = MVCatalog.KindNames.Max(n => G.ButtonWidth("播放 " + n, ReSekaiIcon.Play, 15, PlayHeight, null, ReSekaiIcon.None, null, true, compact ? 18f : 28f)),
				NativeWidth = G.ButtonWidth(NativeLabel, ReSekaiIcon.Home, 14, G.LargeControlHeight, null, ReSekaiIcon.None, null, false, 16f),
				MembersWidth = G.ButtonWidth(MembersLabel, ReSekaiIcon.List, 14, G.LargeControlHeight, null, ReSekaiIcon.None, null, false, 16f)
			};
			// The widest it gets: it keeps its width through 下载 34.5 MB, 排队第 12, 下载中 37% and 已下载.
			bar.DownloadWidth = launcher.Downloads == null ? 0f : ReSekaiDownloadButton.Width(G.LargeControlHeight);
			float download = bar.DownloadWidth > 0f ? bar.DownloadWidth + 8f : 0f, rest = bar.PlayWidth + 16f + download;
			bar.OneRow = width >= rest + bar.NativeWidth + 8f + bar.MembersWidth;
			if (!bar.OneRow && download > 0f && width >= rest + G.LargeControlHeight * 2f + 8f)
			{
				bar.OneRow = bar.Icons = true;
				bar.NativeWidth = bar.MembersWidth = G.LargeControlHeight;
			}
			bar.Stacked = bar.OneRow && !compact && download > 0f && width < rest + bar.NativeWidth + 8f + bar.MembersWidth + 300f;
			float pad = compact ? 10f : 14f;
			bar.Height = bar.OneRow ? (compact ? 68f : bar.Stacked ? 108f : 96f) : pad + G.LargeControlHeight + 8f + PlayHeight + pad;
			return bar;
		}

		private void DrawPlay(Rect r, MasterMusicAll music, bool compact, PlayBar bar)
		{
			Rect play, native, members, download = default;
			Rect says = r;
			if (bar.Stacked)
			{
				says = new Rect(r.x, r.y - 2f, r.width, 28f);
				r = new Rect(r.x, says.yMax, r.width, r.yMax - says.yMax);
			}
			if (bar.OneRow)
			{
				play = new Rect(r.xMax - bar.PlayWidth, r.center.y - PlayHeight / 2f, bar.PlayWidth, PlayHeight);
				download = new Rect(play.x - 8f - bar.DownloadWidth, r.center.y - G.LargeControlHeight / 2f, bar.DownloadWidth, G.LargeControlHeight);
				float from = bar.DownloadWidth > 0f ? download.x : play.x;
				members = new Rect(from - (bar.DownloadWidth > 0f ? 8f : 16f) - bar.MembersWidth, r.center.y - G.LargeControlHeight / 2f, bar.MembersWidth, G.LargeControlHeight);
				native = new Rect(members.x - 8f - bar.NativeWidth, members.y, bar.NativeWidth, G.LargeControlHeight);
			}
			else
			{
				// Too narrow for one row (a phone, a narrow window): the game's screens side by side, the play button below.
				float dw = bar.DownloadWidth > 0f ? Mathf.Min(bar.DownloadWidth, r.width * 0.44f) : 0f, half = (r.width - 8f - (dw > 0f ? dw + 8f : 0f)) / 2f;
				native = new Rect(r.x, r.y, half, G.LargeControlHeight);
				members = new Rect(r.x + half + 8f, r.y, half, G.LargeControlHeight);
				download = new Rect(r.xMax - dw, r.y, dw, G.LargeControlHeight);
				play = new Rect(r.x, r.yMax - PlayHeight, r.width, PlayHeight);
			}
			// The game's own screens (its MV list and member page) are entries of the whole app, so they always sit here.
			if (G.Button(native, bar.Icons ? null : NativeLabel, ReSekaiIcon.Home, G.Look.Panel, false, bar.Icons ? NativeLabel + "：" + NativeTip : NativeTip, null, 14)) OpenNative();
			if (bar.DownloadWidth > 0f && this.download != null) this.download.Draw(download, Online, () => MVDownloads.SongWith(music, mvKind, vocalId, originalMember));
			bool was = GUI.enabled;
			GUI.enabled = was && !IsFilm;
			if (G.Button(members, bar.Icons ? null : MembersLabel, ReSekaiIcon.List, G.Look.Panel, false, bar.Icons ? MembersLabel + "：" + MembersTip : MembersTip, null, 14)) OpenMembers();
			GUI.enabled = was && ready && vocalId != 0;
			if (Waiting)
			{
				if (G.Button(play, "取消播放", ReSekaiIcon.Close, G.Look.Outline, false, "下载继续，完成后不自动播放", null, 15)) StopWaiting();
			}
			else if (G.Button(play, "播放 " + MVCatalog.NameOf(mvKind), ReSekaiIcon.Play, G.Look.Accent, false, "选中歌曲后按回车键也可播放", null, 15)) PlayFromPage();
			GUI.enabled = was;

			if (!bar.OneRow || Event.current.type != EventType.Repaint) return;
			MasterMusicVocal vocal = (music.musicVocals ?? new MasterMusicVocal[0]).FirstOrDefault(v => v.id == vocalId);
			float tw = bar.Stacked ? says.width : native.x - r.x - 16f;
			if (vocal == null || tw < 40f) return;
			string who = IsFilm ? MVCatalog.NameOf(mvKind) : originalMember ? "原版成员" : $"自选 {MVDeck.SlotCount(musicId)} 人";
			// The note repeats what is chosen above it: where it does not fit whole and not even about 16 characters would,
			// it is left out rather than cut to a stub.
			bool roomy = tw >= G.Measure(SixteenCharacters, 13);
			if (compact)
			{
				string note = VocalCaption(vocal) + " · " + who;
				if (!roomy && G.Measure(note, 13) > tw) note = VocalCaption(vocal);
				if (!roomy && G.Measure(note, 13) > tw) return;
				G.Line(new Rect(r.x, r.y, tw, r.height), note, 13, G.TextDim);
			}
			else
			{
				string caption = VocalCaption(vocal), detail = this.download?.Line("播放") ?? who + " · 资源在进入时由游戏的加载界面下载";
				if (bar.Stacked)
				{
					float cw = Mathf.Min(G.Measure(caption, 14, true, ReSekaiFont.Game), tw * 0.45f);
					G.Line(new Rect(says.x, says.y, cw + 2f, says.height), caption, 14, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
					G.Line(new Rect(says.x + cw + 14f, says.y, tw - cw - 14f, says.height), detail, 12, G.TextDim);
					return;
				}
				if (!roomy && (G.Measure(caption, 14, true, ReSekaiFont.Game) > tw || G.Measure(detail, 12) > tw)) return;
				G.Line(new Rect(r.x, r.center.y - 22f, tw, 24f), caption, 14, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				G.Line(new Rect(r.x, r.center.y + 2f, tw, 20f), detail, 12, G.TextDim);
			}
		}

		/// <summary>The width of 16 characters, the least the play bar's note is shown cut short in.</summary>
		private const string SixteenCharacters = "一二三四五六七八九十一二三四五六";

		// ------------------------------------------------------------------ lineup presets

		private const float LineupRowHeight = 66f;

		private void DrawLineups()
		{
			Rect area = G.Area;
			IReadOnlyList<MVPresets.Lineup> lineups = MVPresets.Lineups;
			float w = Mathf.Min(area.width - 24f, 680f);
			float listHeight = lineups.Count == 0 ? 40f : lineups.Count * LineupRowHeight - 6f;
			float h = Mathf.Min(area.height - 24f, 22f + 44f + 18f + 44f + 16f + listHeight + 24f);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - h / 2f, w, h);
			G.FloatingPanel(box, 22f);
			G.Line(new Rect(box.x + 24f, box.y + 18f, w - 110f, 28f), "阵容预设", 18, G.TextColor, true);
			G.Line(new Rect(box.x + 24f, box.y + 47f, w - 110f, 22f), "保存当前每个位置的角色和服装，可套用到任何 MV", 12, G.TextDim);
			if (G.Button(new Rect(box.xMax - 24f - 44f, box.y + 22f, 44f, 44f), null, ReSekaiIcon.Close, G.Look.Panel, false, "关闭", null, 0, ReSekaiIcon.None, null, null, 22f))
			{
				lineupsOpen = false;
				return;
			}

			int count = MVDeck.SlotCount(musicId);
			if (lineupName == null) lineupName = MVPresets.NextName();
			var row = new G.Row(new Rect(box.x + 24f, box.y + 84f, w - 48f, 44f), 8f);
			string clean = MVPresets.CleanName(lineupName);
			bool was = GUI.enabled;
			GUI.enabled = was && clean.Length > 0 && MVDeck.IsComplete(musicId);
			float saveWidth = G.ButtonWidth("保存当前阵容", ReSekaiIcon.Plus, 13, 44f, null, ReSekaiIcon.None, null, false, 14f);
			if (G.Button(row.FromRight(saveWidth), "保存当前阵容", ReSekaiIcon.Plus, G.Look.Accent, false, $"保存此 MV 的 {count} 个位置", null, 13)) SaveLineup(clean, count);
			GUI.enabled = was;
			lineupName = G.TextField(row.Rest(), "mv-lineup-name", lineupName, MVPresets.MaxNameLength, "阵容名称", ReSekaiIcon.None, ReSekaiFont.Ui, true, TextAnchor.MiddleLeft, 13);

			Rect view = new Rect(box.x + 24f, box.y + 84f + 44f + 16f, w - 24f - 12f, box.yMax - 24f - (box.y + 84f + 44f + 16f));
			if (lineups.Count == 0)
			{
				G.Text(new Rect(view.x, view.y, w - 48f, 40f), "暂无阵容预设", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				return;
			}
			float width = Mathf.Min(G.BeginScroll(32, view, ref lineupScroll, listHeight), w - 48f);
			MVPresets.Lineup apply = null, delete = null;
			for (int i = 0; i < lineups.Count; i++)
			{
				MVPresets.Lineup lineup = lineups[i];
				Rect r = new Rect(0f, i * LineupRowHeight, width, LineupRowHeight - 6f);
				G.Round(r, 14f, G.Raised);
				var buttons = new G.Row(r.x, r.xMax - 7f, r.y, r.height, 6f);
				if (G.Button(buttons.FromRight(40f, 40f), null, ReSekaiIcon.Trash, G.Look.Ghost, false, "删除此阵容", null, 0, ReSekaiIcon.None, null, null, 10f)) delete = lineup;
				float applyWidth = G.ButtonWidth("套用", ReSekaiIcon.None, 13, 40f, null, ReSekaiIcon.None, null, true, 16f);
				if (G.Button(buttons.FromRight(applyWidth, 40f), "套用", ReSekaiIcon.None, G.Look.Panel, false, $"套用到此 MV 的前 {Mathf.Min(count, lineup.members.Count)} 个位置", null, 13, ReSekaiIcon.None, null, true)) apply = lineup;
				if (Event.current.type != EventType.Repaint) continue;
				float tx = r.x + 14f, tw = buttons.Right - tx - 4f;
				G.Line(new Rect(tx, r.y + 8f, tw, 24f), lineup.name, 14, G.TextColor, true);
				G.Line(new Rect(tx, r.y + 33f, tw, 22f), LineupSummary(lineup), 12, G.TextDim);
			}
			G.EndScroll();
			if (apply != null) ApplyLineup(apply);
			else if (delete != null)
			{
				MVPresets.Lineup gone = delete;
				launcher.Ask($"删除阵容「{gone.name}」？", null, "删除", true, () => MVPresets.DeleteLineup(gone.name));
			}
		}

		private string LineupSummary(MVPresets.Lineup lineup)
		{
			return $"{lineup.members.Count} 人 · " + string.Join("、", lineup.members.Select(m => CharacterName(Master.GetMasterGameCharacter(m.character))));
		}

		private void SaveLineup(string name, int count)
		{
			void Write()
			{
				MVPresets.SaveLineup(name, count);
				lineupName = MVPresets.NextName();
				Notice($"已保存阵容「{name}」", ReSekaiToastKind.Success);
			}
			if (MVPresets.HasLineup(name))
			{
				launcher.Ask($"阵容「{name}」已存在，是否覆盖？", null, "覆盖", false, Write);
				return;
			}
			Write();
		}

		/// <summary>The lineup's members and costumes on the first slots; this MV keeps them like any other change.</summary>
		private void ApplyLineup(MVPresets.Lineup lineup)
		{
			int count = MVDeck.SlotCount(musicId);
			string error = MVDeck.ApplyMembers(lineup.members, count);
			MVStage.Settle(musicId);
			UseSlots();
			MVPresets.KeepSong();
			lineupsOpen = false;
			if (error != null) Notice($"出错：阵容「{lineup.name}」未能全部套用：{error}", ReSekaiToastKind.Error);
			else if (lineup.members.Count < count) Notice($"已套用「{lineup.name}」：仅有 {lineup.members.Count} 人，其余位置不变{(EverybodyOnStage ? "（与其重复的角色已调换）" : string.Empty)}", ReSekaiToastKind.Warn);
			else if (lineup.members.Count > count) Notice($"已套用「{lineup.name}」的前 {count} 人（此 MV 仅有 {count} 个位置）", ReSekaiToastKind.Warn);
			else Notice($"已套用阵容「{lineup.name}」", ReSekaiToastKind.Success);
		}

		// ------------------------------------------------------------------ character picker

		private void DrawPicker()
		{
			Rect area = G.Area;
			float w = Mathf.Min(area.width - 24f, 1040f);
			float inner = w - 48f;
			float content = LayoutPicker(inner, false);
			float maxHeight = area.height - 24f;
			float h = Mathf.Min(maxHeight, 22f + 44f + 18f + content + 24f);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - h / 2f, w, h);
			G.FloatingPanel(box, 22f);

			int nowId = PickedNow();
			MasterGameCharacter now = nowId != 0 ? Master.GetMasterGameCharacter(nowId) : null;
			string model = wardrobeOpen ? null : Mmd.MmdStandIns.PathFor(pickSlot);
			bool tabs = !wardrobeOpen && MmdOffered;
			float tabsWidth = tabs ? G.SegmentedWidth(PickerTabs, 13) + 12f : 0f;
			float titleWidth = w - 150f - tabsWidth;
			int number = pickSlot + 1;
			Rect tile = new Rect(box.x + 24f, box.y + 26f, 36f, 36f);
			G.Round(tile, 18f, G.TabOnColor);
			if (wardrobeOpen)
			{
				G.Text(tile, "衣", 15, Color.white, true, TextAnchor.MiddleCenter);
				G.Line(new Rect(tile.xMax + 14f, box.y + 18f, w - 150f, 28f), WardrobeLabel, 18, G.TextColor, true);
				G.Line(new Rect(tile.xMax + 14f, box.y + 47f, w - 150f, 22f), "选择角色后进入游戏的换装界面，按「決定」保存。位置未单独换装时，角色穿这里设定的服装", 12, G.TextDim);
			}
			else
			{
				G.Text(tile, number.ToString(), 15, Color.white, true, TextAnchor.MiddleCenter);
				G.Line(new Rect(tile.xMax + 14f, box.y + 18f, titleWidth, 28f), $"位置 {number} · 换角色", 18, G.TextColor, true);
				G.Line(new Rect(tile.xMax + 14f, box.y + 47f, titleWidth, 22f), model != null ? $"当前为 MMD 模型「{Mmd.MmdStandIns.DisplayName(model)}」{(pickMmd ? string.Empty : "，点击一个角色换回游戏角色")}"
					: tabs && pickMmd ? $"当前为{(now == null ? "空位" : CharacterName(now))}，点击一个模型来替换"
					: now == null ? "点击一个角色放入此位置"
					: $"当前为{CharacterName(now)}，点击一个角色{(EverybodyOnStage ? "，两人互换位置" : "即可替换")}", 12, G.TextDim);
			}
			if (G.Button(new Rect(box.xMax - 24f - 44f, box.y + 22f, 44f, 44f), null, ReSekaiIcon.Close, G.Look.Panel, false, "关闭", null, 0, ReSekaiIcon.None, null, null, 22f))
			{
				ClosePicker();
				return;
			}
			if (tabs)
			{
				int tab = G.Segmented(new Rect(box.xMax - 24f - 44f - tabsWidth, box.y + 24f, tabsWidth - 12f, 40f), PickerTabs, pickMmd ? 1 : 0);
				if (tab >= 0 && tab != (pickMmd ? 1 : 0)) ShowMmdTab(tab == 1);
			}
			Rect view = new Rect(box.x + 24f, box.y + 84f, w - 24f - 12f, h - 84f - 24f);
			if (tabs && pickMmd)
			{
				DrawMmdPicker(view, inner);
				return;
			}
			G.BeginScroll(31, view, ref pickerScroll, content);
			LayoutPicker(inner, true);
			G.EndScroll();
		}

		/// <summary>Who stands now where the picker puts someone; 0 for nobody.</summary>
		private int PickedNow()
		{
			MVOnlyDeckCharacterLocalData[] slots = MVDeck.Slots;
			return !wardrobeOpen && pickSlot >= 0 && pickSlot < slots.Length ? slots[pickSlot].characterId : 0;
		}

		/// <summary>Height of a character's cell in the picker.</summary>
		private const float PickerCell = 54f;

		/// <summary>
		/// The characters by unit, six to a row; a virtual singer opens a strip under its row to pick the unit version.
		/// Without <paramref name="draw"/> it only measures. Returns the height.
		/// </summary>
		private float LayoutPicker(float width, bool draw)
		{
			// Narrower than this the names would be cut beside the unit column, so the units get lines of their own.
			bool wide = width >= 900f;
			float labelWidth = wide ? 232f : 0f;
			float gridX = wide ? labelWidth + 16f : 0f;
			float gridWidth = width - gridX;
			int perRow = wide ? 6 : Mathf.Max(2, (int)(gridWidth / 120f));
			float cell = (gridWidth - 8f * (perRow - 1)) / perRow;
			int currentId = draw ? PickedNow() : 0;
			float y = 0f;
			MasterGameCharacter applyCharacter = null;
			UnitType applyUnit = UnitType.none;
			MasterGameCharacter clicked = null;
			foreach (IGrouping<UnitType, MasterGameCharacter> group in Master.GetMasterGameCharacterList().OrderBy(c => c.id).GroupBy(c => c.UnitType))
			{
				List<MasterGameCharacter> members = group.ToList();
				if (!wide)
				{
					if (draw) G.Line(new Rect(0f, y, width, 22f), UnitName(group.Key), 13, G.TextDim);
					y += 26f;
				}
				int rows = (members.Count + perRow - 1) / perRow;
				if (draw)
				{
					if (wide) G.Line(new Rect(0f, y, labelWidth, PickerCell), UnitName(group.Key), 13, G.TextDim);
					for (int i = 0; i < members.Count; i++)
					{
						MasterGameCharacter c = members[i];
						Rect r = new Rect(gridX + i % perRow * (cell + 8f), y + i / perRow * (PickerCell + 8f), cell, PickerCell);
						bool isCurrent = c.id == currentId, isPicking = pickCharacter == c;
						if (G.Click(r, 0x7C00 + c.id, out bool hover, out bool down)) clicked = c;
						// The keyboard's or a pad's ring first shows on the slot's present character.
						if (isCurrent && GUI.enabled) G.NavPrefer();
						if (Event.current.type != EventType.Repaint) continue;
						if (isPicking) G.AccentSurface(r, 14f);
						else G.Round(r, 14f, isCurrent ? Color.Lerp(G.PanelColor, G.AccentColor, 0.12f) : hover && !down ? G.SelectedColor : G.Raised);
						if (isCurrent && !isPicking) G.RoundOutline(r, 14f, 2f, G.AccentLight);
						string wears = wardrobeOpen && c.SupportUnitType != SupportUnitType.full ? Master.GetMasterCostume3D(MVWardrobe.WornBody(c.id, c.UnitType))?.name : null;
						if (string.IsNullOrEmpty(wears))
						{
							G.Line(new Rect(r.x + 4f, r.y, r.width - 8f, r.height), CharacterName(c), 12, isPicking ? G.OnAccent : G.TextColor, isPicking || isCurrent, TextAnchor.MiddleCenter, ReSekaiFont.Game);
						}
						else
						{
							G.Line(new Rect(r.x + 4f, r.y + 6f, r.width - 8f, 22f), CharacterName(c), 12, G.TextColor, MVWardrobe.IsChanged(c.id, c.UnitType), TextAnchor.MiddleCenter, ReSekaiFont.Game);
							G.Line(new Rect(r.x + 6f, r.y + 29f, r.width - 12f, 20f), wears, 11, G.TextDim, false, TextAnchor.MiddleCenter, ReSekaiFont.Game);
						}
					}
				}
				y += rows * PickerCell + (rows - 1) * 8f + 10f;

				if (pickCharacter == null || !members.Contains(pickCharacter)) continue;
				// The unit versions of the virtual singer just picked, under its row.
				List<UnitType> units = MVDeck.Units(pickCharacter);
				float stripWidth = gridWidth - 32f;
				float ux = 0f, uy = 0f;
				var cells = new List<Rect>(units.Count);
				foreach (UnitType unit in units)
				{
					float bw = Mathf.Min(stripWidth, G.ButtonWidth(UnitName(unit), ReSekaiIcon.None, 13, 44f, null, ReSekaiIcon.None, null, false, 14f));
					if (ux + bw > stripWidth + 0.5f && ux > 0f)
					{
						ux = 0f;
						uy += 52f;
					}
					cells.Add(new Rect(ux, uy, bw, 44f));
					ux += bw + 8f;
				}
				float stripHeight = 14f + 22f + 10f + uy + 44f + 16f;
				if (draw)
				{
					Rect strip = new Rect(gridX, y, gridWidth, stripHeight);
					G.Round(strip, 14f, G.Raised);
					G.RoundOutline(strip, 14f, 2f, G.AccentLight);
					string who = CharacterName(pickCharacter);
					float whoWidth = G.Measure(who, 13, true);
					G.Text(new Rect(strip.x + 16f, strip.y + 14f, whoWidth + 4f, 22f), who, 13, G.TextColor, true);
					G.Line(new Rect(strip.x + 16f + whoWidth + 6f, strip.y + 14f, stripWidth - whoWidth - 6f, 22f), "有多个团体版本，请选择一个：", 13, G.TextDim);
					for (int i = 0; i < units.Count; i++)
					{
						Rect b = cells[i];
						b.x += strip.x + 16f;
						b.y += strip.y + 46f;
						string versionWears = wardrobeOpen ? Master.GetMasterCostume3D(MVWardrobe.WornBody(pickCharacter.id, units[i]))?.name : null;
						if (G.Button(b, UnitName(units[i]), ReSekaiIcon.None, G.Look.Panel, false, versionWears, null, 13))
						{
							applyCharacter = pickCharacter;
							applyUnit = units[i];
						}
					}
				}
				y += stripHeight + 10f;
			}
			if (applyCharacter != null) ApplyPick(applyCharacter, applyUnit);
			else if (clicked != null) PickCharacter(clicked);
			return y - 10f;
		}
	}
}
