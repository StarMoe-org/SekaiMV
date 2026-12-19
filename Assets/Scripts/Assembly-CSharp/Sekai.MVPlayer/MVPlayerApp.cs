namespace ReSekai
{
	/// <summary>What SekaiMV answers to the shared player code (ReSekai.Player): an MV is one song with its own camera.</summary>
	public static partial class ReSekaiPlayerApp
	{
		/// <summary>What is played, in the UI ("退出 MV").</summary>
		public const string Noun = "MV";
		/// <summary>What times lie within, in messages ("超出歌曲范围").</summary>
		public const string Span = "歌曲";
		/// <summary>The remote tool that starts playing.</summary>
		public const string EnterTool = "play_mv";

		/// <summary>Chapters to jump between (SekaiVL's setlist); an MV is one song.</summary>
		public const bool HasChapters = false;
		/// <summary>The content's own camera next to the free camera.</summary>
		public const bool HasOriginalCamera = true;
		/// <summary>
		/// Yaw of a camera that sees the performers' faces: the MVs are shot from +z towards -z, the dancers face +z
		/// (checked on MV 550 and 761). The free camera's presets and the follow camera's views turn with it.
		/// </summary>
		public const float FrontYaw = 180f;
		/// <summary>How the song sounds at other speeds (remote help).</summary>
		public const string SpeedSound = "0.5、0.75、2 倍有声且音调不变，0.25 倍静音";
		/// <summary>A stage fade drawn over the picture; the MV's fades are part of its post effects.</summary>
		public const bool HasStageFade = false;
		/// <summary>MC lip sync recorded with the sound.</summary>
		public const bool HasLipSync = false;
		/// <summary>The player's own loading screen; while an MV loads the game's own MV start is on screen.</summary>
		public const bool HasLoadingPanel = false;
		/// <summary>The stage shaders' time follows the player's clock; the MV leaves it to the game.</summary>
		public const bool PushesShaderTime = false;
		/// <summary>Runs after everything else that places the MV camera in LateUpdate.</summary>
		public const int FreeCameraOrder = 30000;
		/// <summary>The picture is rendered with more than 8 bits, so HDR display and HDR video make sense.</summary>
		public static readonly bool HasHdr = true;

		/// <summary>
		/// Leaving goes back to the game's own MV list (原版界面), not the start panel: the MV was started on the game's MV
		/// confirm screen (MVLaunch.ReturnToNative). For the exit's wording, e.g. 返回原版界面 instead of 返回列表.
		/// </summary>
		public static bool ReturnsToGameScreens => global::Sekai.MVPlayer.MVLaunch.ReturnToNative;

		/// <summary>The game's 3D MV at high quality already runs SMAA (AntiAliasingUtility.GetAntialiasingMode).</summary>
		public const bool OriginalSmaa = true;
		/// <summary>
		/// Whether the picture options show the TAA switch. Off: the 12-15 trial (run taa3, song 681, 5120x2880) gave 202 fps
		/// against SMAA's 212 and visibly stepped character edges, in motion and when paused, because the game's character
		/// shaders write no motion vectors. The remote quality tool still takes "taa" for experiments.
		/// </summary>
		public const bool OffersTaa = false;
		public const int DefaultMonitor = 0;
		public static readonly string[] MonitorLabels = { "原版", "2×", "4×", "8×" };
		public const string MonitorHelp = "舞台大屏的清晰度：0 原版，1–3 为 MV 自带尺寸的 2、4、8 倍";
	}
}
