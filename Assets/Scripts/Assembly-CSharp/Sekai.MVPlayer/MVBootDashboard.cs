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
		private const float RowHeight = 54f;
		private const string PrefMusic = "LAST_MUSIC";
		private const string PrefVocal = "LAST_VOCAL";
		private const string PrefOriginal = "ORIGINAL_MEMBER";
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
		private bool originalMember = true;

		/// <summary>Slot whose character is being picked (-1 = none); a virtual singer then picks a unit.</summary>
		private int pickSlot = -1;
		private MasterGameCharacter pickCharacter;

		/// <summary>The lineup presets dialog is open.</summary>
		private bool lineupsOpen;
		private string lineupName;
		private Vector2 lineupScroll;

		private readonly MVPreview preview = new MVPreview();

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
				MasterUrl = () => EnvironmentConfig.MasterDataBaseUrl,
				SetMasterUrl = url => EnvironmentConfig.MasterDataBaseUrl = url,
				SourceNames = EnvironmentConfig.MasterDataSourceNames,
				SourceUrls = EnvironmentConfig.MasterDataSourceUrls,
				Sync = force => SyncAsync(force).Forget(),
				CacheCleaned = () => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache(),
				RemoteCan = "选歌和成员、播放、截图、摆机位、编辑关键帧、录制"
			});
		}

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
			MVCdn.Closed = false;
			musicId = PlayerPrefs.GetInt(PrefMusic, 0);
			vocalId = PlayerPrefs.GetInt(PrefVocal, 0);
			originalMember = PlayerPrefs.GetInt(PrefOriginal, 1) == 1;
			if (started && MVCdn.IsReady)
			{
				// Back from OutGame or the MV: everything is still loaded.
				ready = true;
				// The mirror route never sets the game's bundle address: a finished sync is what counts there.
				bool online = ReSekaiSource.Mirror ? MVCdn.Last != null : !string.IsNullOrEmpty(EnvironmentConfig.AssetBundleUrlBase);
				launcher.Net = online ? ReSekaiLauncher.NetState.Online : ReSekaiLauncher.NetState.Offline;
				BuildMusicList();
				MVNames.RefreshAsync(online).Forget();
				return;
			}
			started = true;
			SyncAsync(false).Forget();
		}

		private void OnDestroy()
		{
			launcher.Dispose();
			jackets.Dispose();
			preview.Dispose();
		}

		private void Update()
		{
			TickSpin();
			bool online = launcher.Net == ReSekaiLauncher.NetState.Online;
			if (ready && !launcher.Busy) jackets.Tick(online);
			preview.Tick(PreviewVocal(), online);
			if (!Input.GetKeyDown(KeyCode.Escape)) return;
			if (hairSlot >= 0 && !launcher.Asking) CloseHairPicker();
			else if (pickSlot >= 0 && !launcher.Asking) ClosePicker();
			else if (lineupsOpen && !launcher.Asking) lineupsOpen = false;
			else if (filterOpen && !launcher.Asking && launcher.Page == 0) filterOpen = false;
			else launcher.Back();
		}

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

		private async UniTaskVoid SyncAsync(bool forceCookie)
		{
			await launcher.Run("正在同步", true, ct => SyncCore(forceCookie, ct));
		}

		private async UniTask SyncCore(bool forceCookie, CancellationToken ct)
		{
			ready = false;
			bool online = await MVCdn.SyncAsync(forceCookie, SetStatus, ct);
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
					launcher.Status = why + "（第一次使用需要联网）";
					return;
				}
				launcher.Net = ReSekaiLauncher.NetState.Offline;
				launcher.Status = "离线：只能播放已下载的 MV。" + why;
			}
			// What TitleController did after loading master data: UI texts come from the wordings table.
			WordingManager.Init();
			WordingManager.AddMasterWording();
			MVMock.Use(MVCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion));
			BuildMusicList();
			MVNames.RefreshAsync(online).Forget();
			if (online)
			{
				await PreloadAsync(ct);
				launcher.Status = $"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}  {musics.Count} 首 3D MV";
			}
			ready = true;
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
				launcher.Status = $"转换贴图 {done}/{total}（每个文件只做一次）";
				launcher.Progress = 0.8f + 0.2f * done / Mathf.Max(1, total);
			}, ct);
		}

		/// <summary>Songs that have a 3D MV (MusicCategory.mv), newest first.</summary>
		private void BuildMusicList()
		{
			musics = Master.GetMasterMusicAllMap().Values
				.Where(m => m.music != null && m.music.Categories != null && m.music.Categories.Contains(MusicCategory.mv))
				.OrderByDescending(m => m.music.publishedAt).ThenByDescending(m => m.id).ToList();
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
			MVNames.Clear();
			jackets.Retry();
			if (musics.Count > 0 && musics.All(m => m.id != musicId))
			{
				SelectMusic(musics[0].id);
			}
			else if (musicId != 0)
			{
				EnsureVocal();
				EnsureSlots();
			}
		}

		/// <summary>Null until the master data is in (the list is built from it), so drawing before the first sync is safe.</summary>
		private MasterMusicAll Current => musicId == 0 || musics.Count == 0 ? null : Master.GetMasterMusicAll(musicId);

		private void SelectMusic(int id)
		{
			musicId = id;
			vocalId = 0;
			detailScroll = Vector2.zero;
			EnsureVocal();
			EnsureSlots();
			PlayerPrefs.SetInt(PrefMusic, musicId);
			PlayerPrefs.SetInt(PrefVocal, vocalId);
			PlayerPrefs.Save();
		}

		private void EnsureVocal()
		{
			MasterMusicVocal[] vocals = Current?.musicVocals ?? new MasterMusicVocal[0];
			if (vocals.Length > 0 && vocals.All(v => v.id != vocalId))
			{
				vocalId = DefaultVocalId(Current) ?? vocals.OrderBy(v => v.seq).First().id;
			}
		}

		/// <summary>
		/// The vocal the game starts an MV with for the current music version setting
		/// (MusicVideoConfirmContent.SetupVocalBgm → MusicUtility.GetMasterMusicVocal(musicAll, DefaultMusicType)).
		/// </summary>
		private static int? DefaultVocalId(MasterMusicAll music)
		{
			if (music == null)
			{
				return null;
			}
			MasterMusicVocalModel vocal = MusicUtility.GetMasterMusicVocal(new MasterMusicAllModel(music), MusicType);
			return vocal?.Id;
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
			// Another member table: start from its own members and the version's default vocal, as a fresh MV would.
			vocalId = DefaultVocalId(Current) ?? vocalId;
			PlayerPrefs.SetInt(PrefVocal, vocalId);
			PlayerPrefs.SetString(PrefSlotsMusic, string.Empty);
			EnsureSlots();
		}

		private string SlotsKey => $"{musicId}:{(int)MusicType}";

		/// <summary>
		/// A new MV (or member table) gets the members and costumes the player left on it before (MVPresets), else starts
		/// from its own members; the slots stay as the player left them otherwise.
		/// </summary>
		private void EnsureSlots()
		{
			int count = MVDeck.SlotCount(musicId);
			if (PlayerPrefs.GetString(PrefSlotsMusic, string.Empty) != SlotsKey || !MVDeck.IsComplete(musicId))
			{
				List<MVPresets.Member> kept = MVPresets.SongMembers(SlotsKey);
				if (kept == null || kept.Count < count || MVDeck.ApplyMembers(kept, count) != null)
				{
					MVDeck.SetOriginalMembers(musicId);
				}
				PlayerPrefs.SetString(PrefSlotsMusic, SlotsKey);
				PlayerPrefs.Save();
			}
			MVPresets.SetCurrent(SlotsKey, count);
			MVDeck.FillCostumes();
		}

		/// <summary>Null when the MV starts, otherwise why not.</summary>
		private string Play()
		{
			if (!ready || launcher.Busy || musicId == 0 || vocalId == 0)
			{
				return launcher.Busy ? "正在忙：" + launcher.Status : "列表还没准备好";
			}
			if (!MVDeck.IsComplete(musicId))
			{
				launcher.Status = "有空位：每个位置都要有角色";
				return launcher.Status;
			}
			PlayerPrefs.SetInt(PrefOriginal, originalMember ? 1 : 0);
			PlayerPrefs.Save();
			Leave(() => MVLaunch.RequestPlay(musicId, vocalId, originalMember));
			return null;
		}

		/// <summary>
		/// On to a scene of the game. A download of this page's own (a jacket, a 试听) ends first: the game's downloader drops
		/// the list it is on when the scene starts its own, and what waited for it would never hear.
		/// </summary>
		private void Leave(Action go)
		{
			MVCdn.Closed = true;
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

		public bool HasMusic(int id) => musics.Any(m => m.id == id);

		/// <summary>A message in the status line and as a toast (MVLaunchArgs: a song another app asked for).</summary>
		public void ShowNotice(string text)
		{
			launcher.Status = text;
			launcher.Say(text);
		}

		public string StatusLine => launcher.Status;

		/// <summary>What the 试听 plays now (a vocal's assetbundleName), or null.</summary>
		public string PreviewPlaying => preview.Playing;

		public float Progress => launcher.Progress;

		/// <summary>The 3D MVs that answer the query (MVNames.Find), best first; <paramref name="found"/> gets how each one does.</summary>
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

		/// <summary>The panel's own steps: pick the MV, the version, the vocal and the members, then play. Null when it starts.</summary>
		public string RemotePlay(int id, int? vocal, DefaultMusicType? type, bool? original, IList<(int character, UnitType? unit)> members, IList<MVHairSwapSpec> hairSwaps = null)
		{
			if (!ready || launcher.Busy)
			{
				return launcher.Busy ? "正在忙：" + launcher.Status : "列表还没准备好（等同步完成）";
			}
			MasterMusicAll music = musics.FirstOrDefault(m => m.id == id);
			if (music == null)
			{
				return $"没有编号为 {id} 的 3D MV（用 list_mvs 查）";
			}
			if (musicId != id)
			{
				SelectMusic(id);
			}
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
				if (music.musicVocals == null || music.musicVocals.All(v => v.id != vocal.Value))
				{
					return $"这首歌没有编号为 {vocal.Value} 的演唱版本";
				}
				vocalId = vocal.Value;
				PlayerPrefs.SetInt(PrefVocal, vocalId);
			}
			if (members != null)
			{
				int slots = MVDeck.SlotCount(id);
				if (members.Count != slots)
				{
					return $"这首 MV 有 {slots} 个位置，members 要给 {slots} 个";
				}
				for (int i = 0; i < members.Count; i++)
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
				MVPresets.KeepSong();
			}
			if (original.HasValue)
			{
				originalMember = original.Value;
			}
			return Play();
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
			if (!originalMember) return;
			originalMember = false;
			PlayerPrefs.SetInt(PrefOriginal, 0);
			PlayerPrefs.Save();
			launcher.Status = "已关掉「原版成员」，播放时用这里的角色和服装";
		}

		private void ClosePicker()
		{
			pickSlot = -1;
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
			if (!MVDeck.SetSlot(pickSlot, character.id, unit))
			{
				launcher.Status = $"出错：{CharacterName(character)}（{UnitName(unit)}）没有可用的卡";
			}
			else
			{
				UseSlots();
				MVPresets.KeepSong();
			}
			ClosePicker();
		}

		private static string CharacterName(MasterGameCharacter c)
		{
			return c == null ? "?" : (c.firstName ?? string.Empty) + (c.givenName ?? string.Empty);
		}

		private static string UnitName(UnitType unit)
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
			return string.IsNullOrEmpty(singers) ? VocalCaption(v) : VocalCaption(v) + "  " + singers;
		}

		/// <summary>Who sings this version (game characters and outside characters such as the original singer).</summary>
		private static string Singers(MasterMusicVocal v)
		{
			if (v.characters == null || v.characters.Length == 0)
			{
				return string.Empty;
			}
			return string.Join("・", v.characters.OrderBy(c => c.seq).Select(c =>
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
			bool picking = pickSlot >= 0, hairPicking = hairSlot >= 0, filtering = filterOpen && launcher.Page == 0;
			Rect body = launcher.Begin(picking || hairPicking || lineupsOpen || filtering);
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
			else if (lineupsOpen)
			{
				launcher.BeginModal();
				DrawLineups();
			}
			else if (filtering)
			{
				launcher.BeginModal();
				DrawFilterDialog();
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
				G.Text(rect, ready ? "选择左边的歌曲" : "同步完成后在这里选演唱版本和成员", 14, G.TextFaint, false, TextAnchor.MiddleCenter);
				if (launcher.Busy) launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 108f, rect.width - 48f, 84f));
				return;
			}
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;

			// Header of the song: number, title, who wrote it.
			float heroHeight = compact ? 72f : 166f;
			Rect hero = new Rect(rect.x, rect.y, rect.width, heroHeight);
			G.FadeRight(new Rect(hero.x + 1f, hero.y + 1f, hero.width - 2f, hero.height - 1f), G.Accent(0.1f), 17f);
			string number = "No. " + music.id;
			string credits = Credits(music.music);
			float tagWidth = G.TagWidth(number, 12, ReSekaiFont.Mono);
			float jacketSize = compact ? 52f : 110f;
			DrawJacket(new Rect(hero.x + pad, hero.y + (heroHeight - jacketSize) / 2f, jacketSize, jacketSize), music, true, compact ? 9f : 14f);
			float left = hero.x + pad + jacketSize + (compact ? 12f : 24f);
			float titleWidth = hero.xMax - pad - left;
			if (compact)
			{
				G.Tag(new Rect(left, hero.y + 12f, tagWidth, 22f), number, G.AccentColor, G.Accent(0.16f), 12, ReSekaiFont.Mono);
				float buttons = DrawSongButtons(hero.xMax - pad, hero.y + 8f, 30f, music.id);
				float creditsLeft = left + tagWidth + 10f;
				if (buttons - 10f - creditsLeft > 40f) G.Line(new Rect(creditsLeft, hero.y + 12f, buttons - 10f - creditsLeft, 22f), credits, 12, G.TextDim);
				DrawSongTitle(new Rect(left, hero.y + 37f, titleWidth, 30f), music, 19, 14);
			}
			else
			{
				G.Tag(new Rect(left, hero.y + 34f, tagWidth, 24f), number, G.AccentColor, G.Accent(0.16f), 12, ReSekaiFont.Mono);
				DrawSongButtons(hero.xMax - pad, hero.y + 29f, 34f, music.id);
				DrawSongTitle(new Rect(left, hero.y + 66f, titleWidth, 42f), music, 28, 16);
				G.Line(new Rect(left, hero.y + 110f, titleWidth, 22f), credits, 13, G.TextDim);
			}
			G.Fill(new Rect(hero.x + 1f, hero.yMax - 1f, hero.width - 2f, 1f), G.Hairline);

			// Play at the bottom.
			float barHeight = compact ? 68f : 112f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			G.Fill(new Rect(bar.x, bar.y, bar.width, 1f), G.Hairline);
			Rect actions = compact ? new Rect(bar.x, bar.y + 10f, bar.width, 48f) : new Rect(bar.x, bar.y + 14f, bar.width, 84f);
			if (!launcher.DrawBusy(actions)) DrawPlay(actions, music, compact);

			// Version, vocal and members between the two.
			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			float top = hero.yMax + 1f;
			Rect view = new Rect(rect.x + pad, top, rect.xMax - rect.x - pad - 8f, bar.y - top);
			float width = Mathf.Min(G.BeginScroll(20, view, ref detailScroll, detailHeight), rect.width - pad * 2f);
			float topPad = compact ? 12f : 24f;
			bool two = width >= 640f;
			if (two)
			{
				float leftWidth = Mathf.Round((width - 28f) * 0.48f);
				float a = DrawVersions(new G.Column(0f, topPad, leftWidth), music);
				float b = DrawSlots(new G.Column(leftWidth + 28f, topPad, width - leftWidth - 28f));
				detailHeight = Mathf.Max(a, b) + 16f;
			}
			else
			{
				float a = DrawVersions(new G.Column(0f, topPad, width), music);
				detailHeight = DrawSlots(new G.Column(0f, a + 22f, width)) + 16f;
			}
			G.EndScroll();
			GUI.enabled = was;
		}

		private const float FavoriteWidth = 92f;

		/// <summary>The buttons at the right of the song's header: 试听, 收藏; returns where they begin.</summary>
		private static float DrawSongButtons(float right, float y, float height, int id)
		{
			float x = right - FavoriteWidth;
			DrawFavorite(new Rect(x, y, FavoriteWidth, height), id);
			if (ReSekaiWeb.Active) return x;
			x -= height + 10f;
			bool on = MVPreview.On;
			if (G.Button(new Rect(x, y, height, height), null, ReSekaiIcon.Music, on ? G.Look.Tinted : G.Look.Line, false, on ? "试听：开（点一下关闭）" : "试听：关（点一下打开）"))
			{
				MVPreview.On = !on;
			}
			return x;
		}

		private static void DrawFavorite(Rect r, int id)
		{
			bool fav = MVFavorites.Has(id);
			if (G.Button(r, fav ? "已收藏" : "收藏", fav ? ReSekaiIcon.StarFilled : ReSekaiIcon.Star, fav ? G.Look.Panel : G.Look.Outline, fav, null, null, 13))
			{
				MVFavorites.Toggle(id);
			}
		}

		/// <summary>The song's title, with its Chinese one after it when there is room.</summary>
		private static void DrawSongTitle(Rect r, MasterMusicAll music, int size, int underSize)
		{
			string title = music.music.title;
			string zh = MVNames.Chinese(music);
			float width = zh == null ? 0f : G.Measure(title, size, true);
			float room = r.width - width - 14f;
			if (zh != null && room >= Mathf.Min(120f, G.Measure(zh, underSize)))
			{
				G.Text(new Rect(r.x, r.y, width + 4f, r.height), title, size, G.TextColor, true);
				G.Line(new Rect(r.x + width + 14f, r.y + (size - underSize) * 0.25f, room, r.height), zh, underSize, G.TextDim);
			}
			else
			{
				G.Line(r, title, size, G.TextColor, true);
			}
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
			float w = G.Measure(title, 15, true);
			G.Text(new Rect(r.x, r.y, w + 4f, r.height), title, 15, G.TextColor, true);
			if (note != null) G.Line(new Rect(r.x + w + 12f, r.y + 1f, r.width - w - 12f, r.height), note, 12, G.TextDim);
		}

		/// <summary>Member version and vocal; returns where the column ends.</summary>
		private float DrawVersions(G.Column col, MasterMusicAll music)
		{
			if (HasBothMusicTypes(music))
			{
				Heading(col.Take(24f, 10f), "成员版本", "游戏的「楽曲の初期設定」");
				DefaultMusicType type = MusicType;
				int picked = G.Segmented(col.Take(52f, 22f), MusicTypeLabels, type == DefaultMusicType.sekai ? 0 : 1, 14);
				if (picked >= 0)
				{
					DefaultMusicType wanted = picked == 0 ? DefaultMusicType.sekai : DefaultMusicType.original_music;
					if (wanted != type) SetMusicType(wanted);
				}
			}
			Heading(col.Take(24f, 10f), "演唱版本", "含 cover / Another Vocal");
			foreach (MasterMusicVocal v in (music.musicVocals ?? new MasterMusicVocal[0]).OrderBy(v => v.seq))
			{
				bool on = v.id == vocalId;
				Rect row = col.Take(54f, 6f);
				if (G.Click(row, 0x7E00 + v.id, out bool hover, out bool down) && !on)
				{
					vocalId = v.id;
					PlayerPrefs.SetInt(PrefVocal, vocalId);
					PlayerPrefs.Save();
				}
				if (Event.current.type != EventType.Repaint) continue;
				G.Round(row, 12f, on ? Color.Lerp(G.Raised, G.AccentColor, 0.13f) : hover && !down ? G.ButtonColor : G.Raised);
				if (on) G.RoundOutline(row, 12f, 1f, G.Accent(0.6f));
				Rect ring = new Rect(row.x + 16f, row.center.y - 9f, 18f, 18f);
				G.RoundOutline(ring, 9f, 1.6f, on ? G.AccentColor : G.TextFaint);
				if (on) G.Dot(ring.center.x, ring.center.y, 4.5f, G.AccentColor);
				string singers = Singers(v);
				float tx = row.x + 48f, tw = row.xMax - tx - 12f;
				if (string.IsNullOrEmpty(singers))
				{
					G.Line(new Rect(tx, row.y, tw, row.height), VocalCaption(v), 14, G.TextColor, true);
				}
				else
				{
					G.Line(new Rect(tx, row.y + 6f, tw, 22f), VocalCaption(v), 14, G.TextColor, true);
					G.Line(new Rect(tx, row.y + 28f, tw, 18f), singers, 12, G.TextDim);
				}
			}
			return col.Y;
		}

		/// <summary>The stage members: who stands where and what they wear; returns where the column ends.</summary>
		private float DrawSlots(G.Column col)
		{
			Rect head = col.Take(40f, 10f);
			G.Text(new Rect(head.x, head.y, head.width - 120f, 22f), "舞台成员", 15, G.TextColor, true);
			string headNote = originalMember ? "现在用 MV 自带的角色和服装" : MVPresets.HasSong(SlotsKey) ? "这首 MV 记住了你改过的角色和服装" : "每个位置的角色和服装";
			G.Line(new Rect(head.x, head.y + 21f, head.width - 120f, 18f), headNote, 12, G.TextDim);
			Rect toggle = new Rect(head.xMax - 44f, head.y + 6f, 44f, 24f);
			G.Text(new Rect(toggle.x - 76f, toggle.y, 64f, 24f), "原版成员", 13, G.TextDim, false, TextAnchor.MiddleRight);
			originalMember = G.Switch(toggle, originalMember, 0x7D01, "用 MV 自带的角色和服装");

			MVOnlyDeckCharacterLocalData[] slots = MVDeck.Slots;
			MVOnlyDeckCostumeLocalData[] costumes = MVDeck.Costumes;
			int count = MVDeck.SlotCount(musicId);
			Color saved = GUI.color;
			// With the MV's own members on, the slots are not what shows on stage.
			if (originalMember) GUI.color = new Color(saved.r, saved.g, saved.b, saved.a * 0.55f);
			bool anyHairSwap = false;
			for (int i = 0; i < count && i < slots.Length; i++)
			{
				MVOnlyDeckCharacterLocalData slot = slots[i];
				MasterGameCharacter c = slot.characterId != 0 ? Master.GetMasterGameCharacter(slot.characterId) : null;
				MVHairSwapSpec hairSwapRaw = MVHairSwapStore.GetSlotRaw(i);
				bool hasHairSwap = hairSwapRaw != null && hairSwapRaw.IsActive;
				bool hasDonorOnly = hairSwapRaw != null && !hairSwapRaw.IsActive && hairSwapRaw.HasDonorCharacter;
				if (hasHairSwap || hasDonorOnly) anyHairSwap = true;
				Rect row = col.Take(54f, 6f);
				G.Round(row, 12f, G.Raised);
				if (hasHairSwap && !originalMember) G.RoundOutline(row, 12f, 1f, G.Accent(0.45f));
				Rect tile = new Rect(row.x + 12f, row.center.y - 14f, 28f, 28f);
				G.Round(tile, 8f, G.ButtonColor);
				G.Text(tile, (i + 1).ToString(), 12, G.TextDim, false, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);

				var buttons = new G.Row(row.x, row.xMax - 8f, row.y, row.height, 6f);
				bool e = GUI.enabled;
				GUI.enabled = e && c != null;
				if (G.Button(buttons.FromRight(58f, 38f), "换装", ReSekaiIcon.None, G.Look.Panel, false, "打开游戏的换装界面（可挑选移植发型、自动匹配头饰并实时微调）", null, 13, ReSekaiIcon.None, null, true)) OpenCostume(i);
				string hairTip = hasHairSwap
					? "当前移植：" + MVHairSwapStore.Describe(hairSwapRaw)
					: hasDonorOnly
						? "已选来源：" + MVHairSwapStore.DescribeRaw(hairSwapRaw)
						: "选择发型来源角色后，进入换装界面即可按缩略图挑选移植发型";
				if (G.Button(buttons.FromRight(78f, 38f), "发型移植", ReSekaiIcon.None, (hasHairSwap || hasDonorOnly) ? G.Look.Tinted : G.Look.Panel, false, hairTip, null, 13, ReSekaiIcon.None, null, true)) OpenHairPicker(i);
				GUI.enabled = e;
				if (G.Button(buttons.FromRight(72f, 38f), "换角色", ReSekaiIcon.None, G.Look.Panel, false, null, null, 13, ReSekaiIcon.None, null, true))
				{
					pickSlot = i;
					pickCharacter = null;
					pickerScroll = Vector2.zero;
				}
				// Left of the buttons every row has, which so stay in line.
				if (c != null && MVDeck.HasOwnCostume(i)
					&& G.Button(buttons.FromRight(38f, 38f), null, ReSekaiIcon.Undo, G.Look.Ghost, false, "恢复这个角色的默认服装", null, 0, ReSekaiIcon.None, null, null, 10f))
				{
					MVDeck.ResetCostume(i);
					UseSlots();
					MVPresets.KeepSong();
					launcher.Status = $"{CharacterName(c)} 换回了默认服装，以后上台也穿默认的";
				}
				if (Event.current.type != EventType.Repaint) continue;
				string sub = string.Empty;
				if (hasHairSwap)
				{
					sub = "借发 " + MVHairSwapStore.Describe(hairSwapRaw);
				}
				else if (hasDonorOnly)
				{
					sub = MVHairSwapStore.DescribeRaw(hairSwapRaw);
				}
				else
				{
					if (c != null && c.SupportUnitType == SupportUnitType.full) sub = UnitName(CP.TextUtility.StringToEnum(slot.unit, UnitType.none));
					if (i < costumes.Length && costumes[i].bodyCostume3dId != 0)
					{
						MasterCostume3D body = Master.GetMasterCostume3D(costumes[i].bodyCostume3dId);
						if (body != null) sub = sub.Length > 0 ? sub + " · " + body.name : body.name;
					}
				}
				float tx = row.x + 52f, tw = buttons.Right - tx - 4f;
				if (sub.Length == 0)
				{
					G.Line(new Rect(tx, row.y, tw, row.height), c == null ? "空" : CharacterName(c), 14, c == null ? G.TextFaint : G.TextColor, true);
				}
				else
				{
					G.Line(new Rect(tx, row.y + 6f, tw, 22f), c == null ? "空" : CharacterName(c), 14, G.TextColor, true);
					G.Line(new Rect(tx, row.y + 28f, tw, 18f), sub, 12, (hasHairSwap || hasDonorOnly) ? G.AccentColor : G.TextDim);
				}
			}
			GUI.color = saved;
			col.Space(6f);
			var actions = new G.Row(col.Take(40f, 0f), 8f);
			if (G.Button(actions.Left(G.ButtonWidth("阵容预设", ReSekaiIcon.List, 13, 40f, null, ReSekaiIcon.None, null, false, 14f)), "阵容预设", ReSekaiIcon.List, G.Look.Line,
				false, "把成员、服装和跨角色发型存成预设，或套用到这首 MV", null, 13))
			{
				lineupsOpen = true;
				lineupName = null;
				lineupScroll = Vector2.zero;
			}
			float resetWidth = Mathf.Min(actions.Free, G.ButtonWidth("恢复原版成员到位置", ReSekaiIcon.Undo, 13, 40f, null, ReSekaiIcon.None, null, false, 14f));
			if (G.Button(actions.Left(resetWidth), "恢复原版成员到位置", ReSekaiIcon.Undo, G.Look.Line, false, "这首 MV 不再记住改动，角色穿各自记住的服装", null, 13))
			{
				MVPresets.ForgetSong(SlotsKey);
				MVDeck.SetOriginalMembers(musicId);
			}
			if (anyHairSwap)
			{
				float clearWidth = G.ButtonWidth("清除移植发型", ReSekaiIcon.Trash, 13, 40f, null, ReSekaiIcon.None, null, false, 12f);
				if (actions.Free >= clearWidth)
				{
					if (G.Button(actions.Left(clearWidth), "清除移植发型", ReSekaiIcon.Trash, G.Look.Line, false, "恢复全部位置的原角色发型", null, 13))
					{
						MVHairSwapStore.ClearAll();
						MVPresets.KeepSong();
						launcher.Status = "已清除全部跨角色发型";
					}
				}
				else
				{
					Rect clearRow = col.Take(40f, 6f);
					if (G.Button(new Rect(clearRow.x, clearRow.y, Mathf.Min(clearRow.width, clearWidth), 40f), "清除移植发型", ReSekaiIcon.Trash, G.Look.Line, false, "恢复全部位置的原角色发型", null, 13))
					{
						MVHairSwapStore.ClearAll();
						MVPresets.KeepSong();
						launcher.Status = "已清除全部跨角色发型";
					}
				}
			}
			return col.Y;
		}

		private void DrawPlay(Rect r, MasterMusicAll music, bool compact)
		{
			const float h = 48f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready && vocalId != 0;
			float width = G.ButtonWidth("播放 3D MV", ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, null, true, compact ? 18f : 28f);
			Rect play = new Rect(r.xMax - width, r.center.y - h / 2f, width, h);
			if (G.Button(play, "播放 3D MV", ReSekaiIcon.Play, G.Look.Accent, false, null, null, 15))
			{
				string error = Play();
				if (error != null) launcher.Status = error;
			}
			GUI.enabled = was;
			if (Event.current.type != EventType.Repaint) return;
			MasterMusicVocal vocal = (music.musicVocals ?? new MasterMusicVocal[0]).FirstOrDefault(v => v.id == vocalId);
			float tw = play.x - r.x - 16f;
			if (vocal == null || tw < 120f) return;
			string members = originalMember ? "原版成员" : $"自选 {MVDeck.SlotCount(musicId)} 人";
			if (compact)
			{
				G.Line(new Rect(r.x, r.y, tw, r.height), VocalCaption(vocal) + " · " + members, 13, G.TextDim);
			}
			else
			{
				G.Line(new Rect(r.x, r.center.y - 20f, tw, 22f), VocalCaption(vocal), 14, G.TextColor, true);
				G.Line(new Rect(r.x, r.center.y + 1f, tw, 18f), members + " · 资源在进入后由游戏的加载界面下载", 12, G.TextDim);
			}
		}

		// ------------------------------------------------------------------ lineup presets

		private const float LineupRowHeight = 58f;

		private void DrawLineups()
		{
			Rect area = G.Area;
			IReadOnlyList<MVPresets.Lineup> lineups = MVPresets.Lineups;
			float w = Mathf.Min(area.width - 24f, 680f);
			float listHeight = lineups.Count == 0 ? 40f : lineups.Count * LineupRowHeight - 6f;
			float h = Mathf.Min(area.height - 24f, 22f + 44f + 18f + 44f + 16f + listHeight + 24f);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - h / 2f, w, h);
			G.FloatingPanel(box, 22f);
			G.Line(new Rect(box.x + 24f, box.y + 22f, w - 110f, 24f), "阵容预设", 18, G.TextColor, true);
			G.Line(new Rect(box.x + 24f, box.y + 46f, w - 110f, 18f), "存下现在每个位置的角色和服装，在任何 MV 上一键套用", 12, G.TextDim);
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
			if (G.Button(row.FromRight(saveWidth), "保存当前阵容", ReSekaiIcon.Plus, G.Look.Accent, false, $"存下这首 MV 的 {count} 个位置", null, 13)) SaveLineup(clean, count);
			GUI.enabled = was;
			lineupName = G.TextField(row.Rest(), "mv-lineup-name", lineupName, MVPresets.MaxNameLength, "阵容名称", ReSekaiIcon.None, ReSekaiFont.Ui, true, TextAnchor.MiddleLeft, 13);

			Rect view = new Rect(box.x + 24f, box.y + 84f + 44f + 16f, w - 24f - 12f, box.yMax - 24f - (box.y + 84f + 44f + 16f));
			if (lineups.Count == 0)
			{
				G.Text(new Rect(view.x, view.y, w - 48f, 40f), "还没有阵容预设", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				return;
			}
			float width = Mathf.Min(G.BeginScroll(32, view, ref lineupScroll, listHeight), w - 48f);
			MVPresets.Lineup apply = null, delete = null;
			for (int i = 0; i < lineups.Count; i++)
			{
				MVPresets.Lineup lineup = lineups[i];
				Rect r = new Rect(0f, i * LineupRowHeight, width, LineupRowHeight - 6f);
				G.Round(r, 12f, G.Raised);
				var buttons = new G.Row(r.x, r.xMax - 7f, r.y, r.height, 6f);
				if (G.Button(buttons.FromRight(40f, 40f), null, ReSekaiIcon.Trash, G.Look.Ghost, false, "删除这个阵容", null, 0, ReSekaiIcon.None, null, null, 10f)) delete = lineup;
				if (G.Button(buttons.FromRight(58f, 40f), "套用", ReSekaiIcon.None, G.Look.Panel, false, $"放到这首 MV 的前 {Mathf.Min(count, lineup.members.Count)} 个位置", null, 13, ReSekaiIcon.None, null, true)) apply = lineup;
				if (Event.current.type != EventType.Repaint) continue;
				float tx = r.x + 14f, tw = buttons.Right - tx - 4f;
				G.Line(new Rect(tx, r.y + 7f, tw, 22f), lineup.name, 14, G.TextColor, true);
				G.Line(new Rect(tx, r.y + 29f, tw, 18f), LineupSummary(lineup), 12, G.TextDim);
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
				ShowNotice($"已存为阵容「{name}」");
			}
			if (MVPresets.HasLineup(name))
			{
				launcher.Ask($"阵容「{name}」已经有了，覆盖它？", null, "覆盖", false, Write);
				return;
			}
			Write();
		}

		/// <summary>The lineup's members and costumes on the first slots; this MV keeps them like any other change.</summary>
		private void ApplyLineup(MVPresets.Lineup lineup)
		{
			int count = MVDeck.SlotCount(musicId);
			string error = MVDeck.ApplyMembers(lineup.members, count);
			UseSlots();
			MVPresets.KeepSong();
			lineupsOpen = false;
			if (error != null) ShowNotice($"出错：阵容「{lineup.name}」没能全部放上：{error}");
			else if (lineup.members.Count < count) ShowNotice($"已套用「{lineup.name}」：只有 {lineup.members.Count} 人，后面的位置没变");
			else if (lineup.members.Count > count) ShowNotice($"已套用「{lineup.name}」的前 {count} 人（这首 MV 只有 {count} 个位置）");
			else ShowNotice($"已套用阵容「{lineup.name}」");
		}

		// ------------------------------------------------------------------ character picker

		private void DrawPicker()
		{
			Rect area = G.Area;
			float w = Mathf.Min(area.width - 24f, 880f);
			float inner = w - 48f;
			float content = LayoutPicker(inner, false);
			float maxHeight = area.height - 24f;
			float h = Mathf.Min(maxHeight, 22f + 44f + 18f + content + 24f);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - h / 2f, w, h);
			G.FloatingPanel(box, 22f);

			MVOnlyDeckCharacterLocalData[] slots = MVDeck.Slots;
			MasterGameCharacter now = pickSlot < slots.Length && slots[pickSlot].characterId != 0 ? Master.GetMasterGameCharacter(slots[pickSlot].characterId) : null;
			Rect tile = new Rect(box.x + 24f, box.y + 26f, 36f, 36f);
			G.Round(tile, 10f, G.Accent(0.18f));
			G.Text(tile, (pickSlot + 1).ToString(), 15, G.AccentColor, false, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);
			G.Line(new Rect(tile.xMax + 14f, box.y + 22f, w - 150f, 24f), $"位置 {pickSlot + 1} · 选角色", 18, G.TextColor, true);
			G.Line(new Rect(tile.xMax + 14f, box.y + 46f, w - 150f, 18f), now != null ? $"现在是 {CharacterName(now)}，点一个角色直接替换" : "点一个角色放到这个位置", 12, G.TextDim);
			if (G.Button(new Rect(box.xMax - 24f - 44f, box.y + 22f, 44f, 44f), null, ReSekaiIcon.Close, G.Look.Panel, false, "关闭", null, 0, ReSekaiIcon.None, null, null, 22f))
			{
				ClosePicker();
				return;
			}
			Rect view = new Rect(box.x + 24f, box.y + 84f, w - 24f - 12f, h - 84f - 24f);
			G.BeginScroll(31, view, ref pickerScroll, content);
			LayoutPicker(inner, true);
			G.EndScroll();
		}

		/// <summary>
		/// The characters by unit, six to a row; a virtual singer opens a strip under its row to pick the unit version.
		/// Without <paramref name="draw"/> it only measures. Returns the height.
		/// </summary>
		private float LayoutPicker(float width, bool draw)
		{
			bool wide = width >= 640f;
			float labelWidth = wide ? 196f : 0f;
			float gridX = wide ? labelWidth + 16f : 0f;
			float gridWidth = width - gridX;
			int perRow = wide ? 6 : Mathf.Max(2, (int)(gridWidth / 120f));
			float cell = (gridWidth - 8f * (perRow - 1)) / perRow;
			MVOnlyDeckCharacterLocalData[] slots = draw ? MVDeck.Slots : null;
			int currentId = draw && pickSlot >= 0 && pickSlot < slots.Length ? slots[pickSlot].characterId : 0;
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
					if (wide) G.Line(new Rect(0f, y, labelWidth, 48f), UnitName(group.Key), 13, G.TextDim);
					for (int i = 0; i < members.Count; i++)
					{
						MasterGameCharacter c = members[i];
						Rect r = new Rect(gridX + i % perRow * (cell + 8f), y + i / perRow * 56f, cell, 48f);
						bool isCurrent = c.id == currentId, isPicking = pickCharacter == c;
						if (G.Click(r, 0x7C00 + c.id, out bool hover, out bool down)) clicked = c;
						if (Event.current.type != EventType.Repaint) continue;
						G.Round(r, 12f, isPicking ? G.AccentColor : isCurrent ? Color.Lerp(G.Raised, G.AccentColor, 0.16f) : hover && !down ? G.ButtonColor : G.Raised);
						if (isCurrent && !isPicking) G.RoundOutline(r, 12f, 1.5f, G.AccentColor);
						G.Line(new Rect(r.x + 6f, r.y, r.width - 12f, r.height), CharacterName(c), 13, isPicking ? G.OnAccent : G.TextColor, isPicking || isCurrent, TextAnchor.MiddleCenter);
					}
				}
				y += rows * 48f + (rows - 1) * 8f + 10f;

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
					G.RoundOutline(strip, 14f, 1f, G.Accent(0.45f));
					string who = CharacterName(pickCharacter);
					float whoWidth = G.Measure(who, 13, true);
					G.Text(new Rect(strip.x + 16f, strip.y + 14f, whoWidth + 4f, 22f), who, 13, G.TextColor, true);
					G.Line(new Rect(strip.x + 16f + whoWidth + 6f, strip.y + 14f, stripWidth - whoWidth - 6f, 22f), "有多个团体版本，选一个：", 13, G.TextDim);
					for (int i = 0; i < units.Count; i++)
					{
						Rect b = cells[i];
						b.x += strip.x + 16f;
						b.y += strip.y + 46f;
						if (G.Button(b, UnitName(units[i]), ReSekaiIcon.None, G.Look.Panel, false, null, null, 13))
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
