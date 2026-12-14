using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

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
			Costume
		}

		public static Kind Pending { get; private set; }

		public static int MusicId { get; private set; }

		public static int VocalId { get; private set; }

		public static bool OriginalMember { get; private set; }

		public static int CostumeSlot { get; private set; }

		public static CostumePartType CostumeStartPart { get; private set; } = CostumePartType.body;

		/// <summary>Slot index while the costume preview screen is open (-1 otherwise), used to preview & live-tweak cross-character hair swaps.</summary>
		public static int ActiveCostumeSlot { get; private set; } = -1;

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		public static void RequestPlay(int musicId, int vocalId, bool originalMember)
		{
			Pending = Kind.Play;
			MusicId = musicId;
			VocalId = vocalId;
			OriginalMember = originalMember;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		public static void RequestCostume(int slot, CostumePartType startPart = CostumePartType.body)
		{
			Pending = Kind.Costume;
			CostumeSlot = slot;
			CostumeStartPart = startPart;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		public static void BackToPanel()
		{
			Pending = Kind.None;
			ActiveCostumeSlot = -1;
			MVHairLiveTweakOverlay.Detach();
			ScreenManager.Instance.OnBackUIScreenOverride = null;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
		}

		/// <summary>Called by OutGameController.CreateScreen once OutGame is up.</summary>
		public static void OnOutGameReady()
		{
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
			default:
				// Back from the MV (MusicVideoController.Exit requests OutGame): return to the start panel.
				BackToPanel();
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
			Users.MusicVideoLiveBootData.SetLiveMode(LiveSettingData.LiveModeType.High3D);
			Users.MusicVideoLiveBootData.LiveEventData = new LiveEventData();
			Users.MusicVideoLiveBootData.LivePlayMode = LivePlayMode.MusicVideo;
			ApplicationLocalSettings.LoadFromStorage().SaveToStorage();
			Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.MusicVideo;
			ApplicationLocalSettings settings = ApplicationLocalSettings.LoadFromStorage();
			settings.IsOriginalMember = OriginalMember;
			ApplicationLocalSettings.SaveToStorage(settings);
			ScreenManager.Instance.AddScreen(MenuScreenType.LiveLoading);
			ScreenManager.Instance.GetLayerComponent<ScreenLayerLiveLoading>(MenuScreenType.LiveLoading).OnFinishedDownloadError = () =>
			{
				Debug.LogError("[SekaiMV] live loading failed, back to the panel");
				BackToPanel();
			};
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
			ActiveCostumeSlot = slot;
			MVHairLiveTweakOverlay.Attach(slot);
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
		/// Back from the costume screen. The game pops it, and its exit (OnExited) destroys the 3D preview and unloads that
		/// character's bundles; going straight to the panel kept the preview alive across scenes, and every later MV drew
		/// that character as a black silhouette until a restart. So: the screen's own exit first, then the panel.
		/// </summary>
		private static async UniTaskVoid LeaveCostume()
		{
			ActiveCostumeSlot = -1;
			MVHairLiveTweakOverlay.Detach();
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

		/// <summary>A costume picked in the costume screen: that character wears it from now on, and this MV keeps its slots.</summary>
		private static void KeepCostume(int slot)
		{
			MVOnlyDeckCacheData deck = MVOnlyDeckCacheData.LoadFromStorage();
			if (slot < 0 || slot >= deck.MVOnlyDeckCostumeDatas.Length || slot >= deck.MVOnlyDeckCharacterDatas.Length) return;
			MVPresets.Costume now = MVPresets.From(deck.MVOnlyDeckCostumeDatas[slot]);
			if (now == null || MVPresets.Same(now, costumeBefore)) return;
			MVOnlyDeckCharacterLocalData member = deck.MVOnlyDeckCharacterDatas[slot];
			MVPresets.RememberWorn(member.characterId, member.unit, now);
			MVPresets.KeepSong();
		}
	}
}
