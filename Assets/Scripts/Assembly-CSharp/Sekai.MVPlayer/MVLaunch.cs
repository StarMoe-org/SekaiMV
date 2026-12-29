using System.Linq;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// What the start panel asked OutGame to do. OutGameController hands control here instead of building the home screen:
	/// play the MV (the game's MV-only deck launch), open the game's costume screen for one slot, or go back to the panel.
	/// </summary>
	public static class MVLaunch
	{
		public enum Kind
		{
			None,
			Play,
			Costume,
			Wardrobe,
			Select,
			Members
		}

		public static Kind Pending { get; private set; }

		public static int MusicId { get; private set; }

		public static int VocalId { get; private set; }

		public static bool OriginalMember { get; private set; }

		public static int CostumeSlot { get; private set; }

		public static CostumePartType CostumeStartPart { get; private set; } = CostumePartType.body;

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		public static void RequestPlay(int musicId, int vocalId, bool originalMember)
		{
			ReturnToNative = false;
			Pending = Kind.Play;
			MusicId = musicId;
			VocalId = vocalId;
			OriginalMember = originalMember;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		public static void RequestCostume(int slot, CostumePartType startPart = CostumePartType.body)
		{
			ReturnToNative = false;
			Pending = Kind.Costume;
			CostumeSlot = slot;
			CostumeStartPart = startPart;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		/// <summary>PROTOTYPE: the game's own MV list (MenuScreenType.MusicVideoSelect) instead of the panel's.</summary>
		public static void RequestSelect()
		{
			ReturnToNative = false;
			Pending = Kind.Select;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		/// <summary>PROTOTYPE CHECK: the ids the native list shows under すべて, in its order.</summary>
		public static string NativeListIds()
		{
			var all = OutGameController.Instance.MusicViewData.CacheData.Where(p => MusicUtility.HasMusicCategoryOf(p.Value.MasterMusicAll, MusicCategory.mv)).ToDictionary(p => p.Key, p => p.Value);
			int[] ids = MusicUtility.GetMusicVideoIds(all, CategoryTabType.ALL);
			return ids.Length + ":" + string.Join(",", ids);
		}

		/// <summary>
		/// The game's own member page (MenuScreenType.MemberTop): 編成 opens the game's deck screen, 衣装 its character list,
		/// where a virtual singer asks which unit's version to dress (LiveCostumeUnitSelectDialog), then the costume screen.
		/// </summary>
		public static void RequestMembers()
		{
			ReturnToNative = false;
			Pending = Kind.Members;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		private static void OpenMembers()
		{
			ScreenManager.Instance.AddScreen(MenuScreenType.Header);
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.Common);
			ScreenManager.Instance.ClearScreenStack();
			ScreenManager.Instance.PushUIScreen(MenuScreenType.MemberTop);
			GuardRootBack().Forget();
		}

		private static void OpenSelect()
		{
			SeedNativeSong();
			OpenSelectAsync().Forget();
		}

		private static async UniTaskVoid OpenSelectAsync()
		{
			ScreenManager.Instance.AddScreen(MenuScreenType.Header);
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.Common);
			ScreenManager.Instance.ClearScreenStack();
			// The list reads OutGameController's music cache, which the game has long finished by the time a player gets to
			// this screen; here the screen is the first thing after the scene, so wait for it. Wait for the build itself, not
			// only the count: the count can be complete a frame before the build ends, and the list's own wait
			// (MusicViewDataCache.WaitForCacheComplete) used to spin 3 s on the main thread then (NAT-1).
			MusicViewDataCache cache = OutGameController.Instance.MusicViewData;
			float until = Time.realtimeSinceStartup + 20f;
			int all = M.GetMasterMusicAllMap().Count;
			while ((cache.IsBuilding || cache.CacheData == null || cache.CacheData.Count < all) && Time.realtimeSinceStartup < until)
			{
				await UniTask.Yield();
			}
			ScreenManager.Instance.PushUIScreen(MenuScreenType.MusicVideoSelect);
			GuardRootBack().Forget();
		}

		/// <summary>One delegate for every OutGame entry, so a later GuardRootBack knows the override as its own.</summary>
		private static readonly System.Action<bool> toPanel = _ => BackToPanel();

		/// <summary>
		/// Back on the MV list or the member page (the bottom of the stack) goes to the panel; everywhere above it the game's
		/// own back applies (costume screen -> MV confirm -> MV list), including the overrides those screens set themselves.
		/// </summary>
		private static async UniTaskVoid GuardRootBack()
		{
			while (ScreenManager.Instance != null && CP.SingletonMonoBehaviour<SceneManager>.Instance.CurrentScene == SceneManager.Scene.OutGame)
			{
				MenuScreenType current = ScreenManager.Instance.GetCurrentUIScreenType();
				bool onList = current == MenuScreenType.MusicVideoSelect || current == MenuScreenType.MemberTop;
				if (onList && ScreenManager.Instance.OnBackUIScreenOverride == null) ScreenManager.Instance.OnBackUIScreenOverride = toPanel;
				else if (!onList && ScreenManager.Instance.OnBackUIScreenOverride == toPanel) ScreenManager.Instance.OnBackUIScreenOverride = null;
				await UniTask.Yield();
			}
		}

		/// <summary>The game's costume screen for a character by itself (not an MV slot): it changes what the character wears by default.</summary>
		public static void RequestWardrobe(int characterId, UnitType unit)
		{
			ReturnToNative = false;
			Pending = Kind.Wardrobe;
			WardrobeCharacter = characterId;
			WardrobeUnit = unit;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		public static int WardrobeCharacter { get; private set; }

		public static UnitType WardrobeUnit { get; private set; }

		public static void BackToPanel()
		{
			NoteNativeListSong();
			Pending = Kind.None;
			ReturnToNative = false;
			if (ScreenManager.ExistsInstance) ScreenManager.Instance.OnBackUIScreenOverride = null;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
		}

		// ------------------------------------------------------------------ where an MV returns to (NAT-2, NAT-3)

		/// <summary>
		/// The MV playing (or about to play) was started on the game's own MV confirm screen: leaving it reopens the game's
		/// MV list (its song, tab and sort kept), not the panel. Set by <see cref="NoteNativeLaunch"/>, cleared by every
		/// request from the panel and by <see cref="BackToPanel"/>. The player can word its exit with it (返回原版界面).
		/// </summary>
		public static bool ReturnToNative { get; private set; }

		/// <summary>The next exit from an MV goes to the panel whatever started it (remote exit_mv, another app asking for a song).</summary>
		public static void PreferPanel()
		{
			ReturnToNative = false;
		}

		/// <summary>
		/// Leaving an MV (MusicVideoController.OnExit, or the player when there is no MV object): back to the game's MV list
		/// when the MV was started there (through OutGame, which reopens it), else straight to the panel. The panel route
		/// used to load OutGame first only to leave it again for Title, seconds of grey screen (NAT-2).
		/// </summary>
		public static void LeaveMV()
		{
			if (ReturnToNative)
			{
				CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
				return;
			}
			BackToPanel();
		}

		/// <summary>Called by OutGameController.CreateScreen once OutGame is up.</summary>
		public static void OnOutGameReady()
		{
			EnableNav();
			Kind kind = Pending;
			Pending = Kind.None;
			switch (kind)
			{
			case Kind.Play:
				Play();
				break;
			case Kind.Costume:
				OpenCostume(CostumeSlot);
				break;
			case Kind.Wardrobe:
				OpenWardrobe();
				break;
			case Kind.Select:
				deckAtEntry = DeckSignature();
				OpenSelect();
				break;
			case Kind.Members:
				OpenMembers();
				break;
			default:
				// Back from an MV that the game's own confirm screen started (LeaveMV): its MV list again. Anything else
				// that lands here without a request returns to the start panel.
				if (ReturnToNative) OpenSelect();
				else BackToPanel();
				break;
			}
		}

		/// <summary>
		/// Port of MusicVideoConfirmContent.TransitionLiveForMVOnlyDeck (game 7.1.0). Left out: the live mode button
		/// (always the 3D MV at high quality, LiveModeType.High3D), LastSelectedMusicConfig, Adjust tracking and
		/// MusicVideoWatchedData (server-side watch records). The difficulty is the one the MV confirm screen uses
		/// (ScreenLayerMusicVideoConfirm: contentData.Difficulty = MusicDifficulty.easy).
		/// </summary>
		private static void Play()
		{
			// ScreenLayerMusicVideoConfirm.StartLiveForMVOnlyDeck saves the deck (with DeckView's costume fill) before the launch,
			// costumes picked in the costume screen included (that screen only changes the cached deck).
			MVDeck.FillCostumes();
			MVOnlyDeckCacheData.SaveToStorage(MVOnlyDeckCacheData.LoadFromStorage());
			bool is6MemberMv = MVDeck.Is6MemberMv(MusicId);
			Users.MusicVideoLiveBootData = new MusicVideoLiveBootData(MusicId, MusicDifficulty.easy.ToString().ToLower(), VocalId, OriginalMember, is6MemberMv);
			Users.MusicVideoLiveBootData.SetLiveMode(ModeOf(MusicId));
			Users.MusicVideoLiveBootData.LiveEventData = new LiveEventData();
			Users.MusicVideoLiveBootData.LivePlayMode = LivePlayMode.MusicVideo;
			ApplicationLocalSettings.LoadFromStorage().SaveToStorage();
			Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.MusicVideo;
			MVSelectionSettings.SyncOriginalMemberToNative(OriginalMember);
			ScreenManager.Instance.AddScreen(MenuScreenType.LiveLoading);
			ScreenManager.Instance.GetLayerComponent<ScreenLayerLiveLoading>(MenuScreenType.LiveLoading).OnFinishedDownloadError = () =>
			{
				Debug.LogError("[SekaiMV] live loading failed, back to the panel");
				BackToPanel();
			};
		}

		/// <summary>3D, or for another region's song the kind of film it has.</summary>
		public static LiveSettingData.LiveModeType ModeOf(int musicId)
		{
			if (!MVServers.IsSong(musicId)) return LiveSettingData.LiveModeType.High3D;
			MusicCategory[] kinds = M.GetMasterMusicAll(musicId)?.music?.Categories ?? new MusicCategory[0];
			return kinds.Contains(MusicCategory.mv_2d) ? LiveSettingData.LiveModeType.Mode2D : LiveSettingData.LiveModeType.OriginalMV;
		}

		/// <summary>The slot's costume when the costume screen opened (MVPresets keeps a change).</summary>
		private static MVPresets.Costume costumeBefore;

		/// <summary>Port of DeckCardView.OnClickCostumeSelect for an MV-only deck slot; back returns to the start panel.</summary>
		private static void OpenCostume(int slot)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			MVOnlyDeckCharacterLocalData member = deck.MVOnlyDeckCharacterDatas[slot];
			costumeBefore = MVPresets.From(deck.MVOnlyDeckCostumeDatas[slot]);
			MasterGameCharacter character = M.GetMasterGameCharacter(member.characterId);
			MasterCard card = member.cardId != 0 ? M.GetMasterCard(member.cardId) : null;
			if (character == null)
			{
				BackToPanel();
				return;
			}
			var bootData = new ScreenLayerLiveCostumeSelect.BootData
			{
				CharacterId = character.id,
				UnitType = deck.GetMVOnlyDeckFixCostumeUnitType(character, card),
				CostumePartType = CostumeStartPart,
				IsMVOnlyDeckEdit = true,
				MVOnlyDeckMemberIndex = slot
			};
			// The header carries the back button; in the game the deck screens before it put up the common background.
			ScreenManager.Instance.AddScreen(MenuScreenType.Header);
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.Common);
			ScreenManager.Instance.ClearScreenStack();
			ScreenManager.Instance.BootArgObject = bootData;
			ScreenManager.Instance.OnBackUIScreenOverride = _ => LeaveCostume().Forget();
			ScreenManager.Instance.PushUIScreen(MenuScreenType.LiveCostumeSelect);
		}

		/// <summary>
		/// The costume screen as the game opens it from a character (IsMVOnlyDeckEdit off): 決定 sends the game's
		/// UserCharacterCostume3DRequest, which MVWardrobe answers.
		/// </summary>
		private static void OpenWardrobe()
		{
			MasterGameCharacter character = M.GetMasterGameCharacter(WardrobeCharacter);
			if (character == null || Users.GetCharacterCostume3D(WardrobeCharacter, WardrobeUnit) == null)
			{
				Debug.LogWarning($"[SekaiMV] wardrobe: no costume record for character {WardrobeCharacter} in {WardrobeUnit}");
				BackToPanel();
				return;
			}
			var bootData = new ScreenLayerLiveCostumeSelect.BootData
			{
				CharacterId = character.id,
				UnitType = WardrobeUnit,
				CostumePartType = CostumePartType.body
			};
			ScreenManager.Instance.AddScreen(MenuScreenType.Header);
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.Common);
			ScreenManager.Instance.ClearScreenStack();
			ScreenManager.Instance.BootArgObject = bootData;
			ScreenManager.Instance.OnBackUIScreenOverride = _ => LeaveWardrobe().Forget();
			ScreenManager.Instance.PushUIScreen(MenuScreenType.LiveCostumeSelect);
		}

		/// <summary>Back from the wardrobe: the screen's own exit first (see LeaveCostume), then the panel with the decks refilled.</summary>
		private static async UniTaskVoid LeaveWardrobe()
		{
			ScreenManager.Instance.OnBackUIScreenOverride = null;
			await ScreenManager.Instance.RemoveScreenAsync(MenuScreenType.LiveCostumeSelect);
			float until = Time.realtimeSinceStartup + 5f;
			while (Object.FindObjectOfType<CharacterModelRenderStudio>() != null && Time.realtimeSinceStartup < until)
			{
				await UniTask.Yield();
			}
			BackToPanel();
		}

		/// <summary>
		/// Back from the costume screen. The game pops it, and its exit (OnExited) destroys the 3D preview and unloads that
		/// character's bundles; going straight to the panel kept the preview alive across scenes, and every later MV drew
		/// that character as a black silhouette until a restart. So: the screen's own exit first, then the panel.
		/// </summary>
		private static async UniTaskVoid LeaveCostume()
		{
			ScreenManager.Instance.OnBackUIScreenOverride = null;
			await ScreenManager.Instance.RemoveScreenAsync(MenuScreenType.LiveCostumeSelect);
			// The costume screen only changes the cached deck; the game saves it when the deck screen is left, the panel here.
			MVOnlyDeckCacheData.SaveToStorage(MVOnlyDeckCacheData.LoadFromStorage());
			KeepCostume(CostumeSlot);
			// OnExited destroys the preview without being awaited; its studio removes itself when done.
			float until = Time.realtimeSinceStartup + 5f;
			while (Object.FindObjectOfType<CharacterModelRenderStudio>() != null && Time.realtimeSinceStartup < until)
			{
				await UniTask.Yield();
			}
			BackToPanel();
		}

		/// <summary>
		/// A costume picked for an MV slot stays with that slot (this MV keeps its slots). As in the game it starts from the
		/// character's own costume and is never written back to it.
		/// </summary>
		private static void KeepCostume(int slot)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			if (slot < 0 || slot >= deck.MVOnlyDeckCostumeDatas.Length || slot >= deck.MVOnlyDeckCharacterDatas.Length) return;
			MVPresets.Costume now = MVPresets.From(deck.MVOnlyDeckCostumeDatas[slot]);
			if (now == null || MVPresets.Same(now, costumeBefore)) return;
			MVPresets.KeepSong();
		}

		// ------------------------------------------------------------------ one current song for both UIs (NAT-5)

		// The panel's own keys (MVBootDashboard reads them in Start and writes them when a song or switch is picked).
		public const string PrefMusic = "LAST_MUSIC";
		public const string PrefSlotsMusic = "SLOTS_FOR";

		// The version picked by hand, for the panel when it comes back: neither a restart nor another song keeps it.
		private static int sessionMusicId;
		private static int sessionVocalId;

		public static void KeepSessionVocal(int musicId, int vocalId)
		{
			sessionMusicId = musicId;
			sessionVocalId = vocalId;
		}

		public static int TakeSessionVocal(int musicId)
		{
			int id = musicId == sessionMusicId ? sessionVocalId : 0;
			sessionMusicId = sessionVocalId = 0;
			return id;
		}

		/// <summary>
		/// The game's MV confirm screen starts an MV (MusicVideoConfirmContent.TransitionLive / TransitionLiveForMVOnlyDeck):
		/// leaving it returns to the game's list, and the panel takes the song and vocal the game used.
		/// When the MV-only deck played (or was changed on the game's screens), the panel also keeps that deck as this
		/// song's slots instead of laying its own remembered or original members over it (see <see cref="KeepDeckFor"/>).
		/// </summary>
		public static void NoteNativeLaunch(int musicId, int vocalId, bool originalMemberShown, bool originalMember, bool mvOnlyDeck)
		{
			ReturnToNative = true;
			try
			{
				PlayerPrefs.SetInt(PrefMusic, musicId);
				KeepSessionVocal(musicId, vocalId);
				// Only a manual change saves the switch: ArchiveEventStory can force it on for one launch.
				if ((mvOnlyDeck && !(originalMemberShown && originalMember)) || DeckChangedSinceEntry()) KeepDeckFor(musicId);
				PlayerPrefs.Save();
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[SekaiMV] native launch: song not handed to the panel: " + ex.Message);
			}
		}

		/// <summary>
		/// Before the game's MV list opens: it starts on the panel's song (the tab goes to すべて when the song changes, so
		/// the song is in the list) and the confirm screen on the panel's 原版成员 switch.
		/// </summary>
		private static void SeedNativeSong()
		{
			keepFilmFor = 0;
			try
			{
				int music = PlayerPrefs.GetInt(PrefMusic, 0);
				var config = new LastSelectedMusicConfig();
				if (config.SettingDataConfig == null) config.SettingDataConfig = new MusicSelectLastSettingData();
				MusicSelectLastSettingData data = config.SettingDataConfig;
				// The game's list has no films: it stays on its own song, and the panel on the film unless another is picked there.
				bool film = MVServers.IsSong(music);
				keepFilmFor = film ? data.MusicId : 0;
				if (music > 0 && !film && data.MusicId != music)
				{
					data.MusicId = music;
					data.CategoryTabType = CategoryTabType.ALL;
					config.Save();
				}
				MVSelectionSettings.SyncOriginalMemberToNative(MVSelectionSettings.OriginalMember);
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[SekaiMV] native list: panel song not handed over: " + ex.Message);
			}
		}

		/// <summary>The song the game's list opened on while the panel had a film; 0 without one.</summary>
		private static int keepFilmFor;

		/// <summary>Back from the game's MV list to the panel: the panel opens on the song picked there.</summary>
		private static void NoteNativeListSong()
		{
			try
			{
				if (!NativeScreensShowing() || !ScreenManager.ExistsInstance || ScreenManager.Instance.GetCurrentUIScreenType() != MenuScreenType.MusicVideoSelect) return;
				var list = ScreenManager.Instance.GetLayerComponent<ScreenLayerMusicVideoSelect>(MenuScreenType.MusicVideoSelect);
				int id = list != null ? list.SelectedMusicId : 0;
				if (id <= 0 || id == keepFilmFor || id == PlayerPrefs.GetInt(PrefMusic, 0)) return;
				PlayerPrefs.SetInt(PrefMusic, id);
				if (DeckChangedSinceEntry()) KeepDeckFor(id);
				PlayerPrefs.Save();
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[SekaiMV] native list: song not handed to the panel: " + ex.Message);
			}
		}

		/// <summary>The MV-only deck as it was when the panel opened the game's MV list (members, cards, units, costumes).</summary>
		private static string deckAtEntry;

		private static string DeckSignature()
		{
			try
			{
				MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
				var text = new System.Text.StringBuilder();
				MVOnlyDeckCharacterLocalData[] members = deck.MVOnlyDeckCharacterDatas ?? new MVOnlyDeckCharacterLocalData[0];
				MVOnlyDeckCostumeLocalData[] costumes = deck.MVOnlyDeckCostumeDatas ?? new MVOnlyDeckCostumeLocalData[0];
				for (int i = 0; i < Mathf.Max(members.Length, costumes.Length); i++)
				{
					MVOnlyDeckCharacterLocalData m = i < members.Length ? members[i] : null;
					MVOnlyDeckCostumeLocalData c = i < costumes.Length ? costumes[i] : null;
					if (m != null) text.Append(m.characterId).Append('/').Append(m.cardId).Append('/').Append(m.unit);
					text.Append('|');
					if (c != null) text.Append(c.headCostume3dId).Append('/').Append(c.hairCostume3dId).Append('/').Append(c.bodyCostume3dId).Append('/').Append(c.unit);
					text.Append(';');
				}
				return text.ToString();
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[SekaiMV] MV-only deck not readable: " + ex.Message);
				return null;
			}
		}

		/// <summary>The MV-only deck was changed on the game's screens since the panel opened them.</summary>
		private static bool DeckChangedSinceEntry()
		{
			if (deckAtEntry == null) return false;
			string now = DeckSignature();
			return now != null && now != deckAtEntry;
		}

		/// <summary>
		/// The panel keeps the MV-only deck as it is for this song: SLOTS_FOR is set to the panel's slot key (song and the
		/// game's music version setting), which MVBootDashboard.EnsureSlots compares before it lays the song's remembered
		/// or original members over the deck (a deck with the wrong slot count is still reset there). The kept deck is not
		/// written to MVPresets here.
		/// </summary>
		private static void KeepDeckFor(int musicId)
		{
			PlayerPrefs.SetString(PrefSlotsMusic, MVDeck.SongKey(musicId));
		}

		// ------------------------------------------------------------------ keyboard and pad on the game's screens (A9)

		private static readonly System.Func<bool> nativeShowing = NativeScreensShowing;

		/// <summary>The game's own screens are what shows (OutGame: MV list, confirm, member, costume screens, live loading).</summary>
		public static bool NativeScreensShowing()
		{
			return CP.SingletonMonoBehaviour<SceneManager>.ExistsInstance
				&& CP.SingletonMonoBehaviour<SceneManager>.Instance.CurrentScene == SceneManager.Scene.OutGame;
		}

		/// <summary>
		/// The kit's navigator on the game's screens: arrows / D-pad / stick move a frame, Return / A tap, B and the mouse's
		/// back button go back through the game's own back path (BackKeyChecker.ExecuteBackKey, what Android's back key runs,
		/// so the root override above still sends the list to the panel). On desktop it also owns Esc, and ScreenManager
		/// leaves BackKeyChecker alone meanwhile (<see cref="NavOwnsBack"/>): one back per press, and Esc in a text field
		/// only leaves the field. On Android the back key arrives as Escape and stays with BackKeyChecker as before; both
		/// paths go through the game's 0.2 s input interval, so a press never goes back twice.
		/// </summary>
		private static void EnableNav()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			global::ReSekai.ReSekaiUguiNav.Enable(nativeShowing, null, ownsEscape: false);
#else
			global::ReSekai.ReSekaiUguiNav.Enable(nativeShowing, null, ownsEscape: true);
#endif
		}

		/// <summary>
		/// The navigator takes Esc this frame (the same conditions as its own): ScreenManager.Update skips
		/// BackKeyChecker.Check then. Decided here, not in ScreenManager.cs, which defines UNITY_ANDROID for every platform.
		/// </summary>
		public static bool NavOwnsBack =>
			global::ReSekai.ReSekaiUguiNav.Enabled && global::ReSekai.ReSekaiUguiNav.OwnsEscape && NativeScreensShowing()
			&& EventSystem.current != null
			&& global::ReSekai.ReSekaiLauncher.ShownFrame < Time.frameCount - 2
			&& !(global::ReSekai.ReSekaiGui.NavFeeding && global::ReSekai.ReSekaiGui.NavShown);
	}
}
