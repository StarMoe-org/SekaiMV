using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ReSekai
{
	/// <summary>
	/// The small window (小窗) over the picture: one performer filmed by a camera of its own, so a face and the whole dance
	/// can be watched at once. ReSekaiPlayerHud draws it (ReSekaiSmallWindowHud.cs) and lets it be dragged like the stage
	/// map. It is only for the screen: nothing of it is rendered while recording, and stills leave it out.
	/// </summary>
	// After ReSekaiPractice has decided who is drawn and the performers have this frame's pose.
	[DefaultExecutionOrder(31010)]
	public class ReSekaiSmallWindow : MonoBehaviour
	{
		public enum Framing { Face, Half, Full }

		/// <summary>What the window has to show now.</summary>
		public enum View
		{
			/// <summary>Switched off, or not possible now.</summary>
			None,
			Live,
			/// <summary>The performer is not on stage.</summary>
			Away,
			/// <summary>The performer is left out of the picture (画面 › 角色).</summary>
			Hidden
		}

		public static readonly string[] FramingNames = { "脸", "半身", "全身" };
		public static readonly string[] SizeNames = { "小", "中", "大" };
		public const float Aspect = 0.75f;

		// ------------------------------------------------------------------ settings kept between runs

		private const string ShownPref = "PRACTICE_WINDOW";
		private const string FramingPref = "PRACTICE_WINDOW_FRAMING";
		private const string SizePref = "PRACTICE_WINDOW_SIZE";
		private const string FacingPref = "PRACTICE_WINDOW_FACING";
		private const string AlonePref = "PRACTICE_WINDOW_ALONE";
		private const string PlaceXPref = "PRACTICE_WINDOW_X";
		private const string PlaceYPref = "PRACTICE_WINDOW_Y";

		private static bool loaded, shown, facing, alone;
		private static int framing, size;
		private static Vector2 place;

		private static void Load()
		{
			if (loaded) return;
			loaded = true;
			shown = PlayerPrefs.GetInt(ShownPref, 0) != 0;
			framing = Mathf.Clamp(PlayerPrefs.GetInt(FramingPref, 0), 0, FramingNames.Length - 1);
			size = Mathf.Clamp(PlayerPrefs.GetInt(SizePref, 1), 0, SizeNames.Length - 1);
			facing = PlayerPrefs.GetInt(FacingPref, 0) != 0;
			alone = PlayerPrefs.GetInt(AlonePref, 1) != 0;
			place = new Vector2(PlayerPrefs.GetFloat(PlaceXPref, -1f), PlayerPrefs.GetFloat(PlaceYPref, -1f));
		}

		public static bool Shown
		{
			get { Load(); return shown; }
			set { Load(); shown = value; PlayerPrefs.SetInt(ShownPref, value ? 1 : 0); }
		}

		public static Framing Shot
		{
			get { Load(); return (Framing)framing; }
			set { Load(); framing = Mathf.Clamp((int)value, 0, FramingNames.Length - 1); PlayerPrefs.SetInt(FramingPref, framing); }
		}

		/// <summary>Index into <see cref="SizeNames"/>.</summary>
		public static int Size
		{
			get { Load(); return size; }
			set { Load(); size = Mathf.Clamp(value, 0, SizeNames.Length - 1); PlayerPrefs.SetInt(SizePref, size); }
		}

		/// <summary>The camera goes round with the performer; off, it stays on the audience's side.</summary>
		public static bool Facing
		{
			get { Load(); return facing; }
			set { Load(); facing = value; PlayerPrefs.SetInt(FacingPref, value ? 1 : 0); }
		}

		/// <summary>The others are left out of the window (not of the picture): from farther off they stand in front.</summary>
		public static bool Alone
		{
			get { Load(); return alone; }
			set { Load(); alone = value; PlayerPrefs.SetInt(AlonePref, value ? 1 : 0); }
		}

		/// <summary>Where the window was dragged to, 0..1 of the room it has each way; negative: where it starts out.</summary>
		public static Vector2 Place
		{
			get { Load(); return place; }
			set { Load(); place = value; }
		}

		public static void SavePlace()
		{
			PlayerPrefs.SetFloat(PlaceXPref, place.x);
			PlayerPrefs.SetFloat(PlaceYPref, place.y);
		}

		// ------------------------------------------------------------------ the window

		/// <summary>The stage screens' renderer (SetupCameraUtility): characters and stage as in the picture, without the content's post effects.</summary>
		private const int RendererIndex = 10;
		private const float FieldOfView = 30f;
		private const float DownDegrees = 4f;
		/// <summary>Metres from the bottom to the top of the window: face, half, full.</summary>
		private static readonly float[] FrameHeights = { 0.54f, 1.1f, 2.2f };
		/// <summary>How fast the camera follows sideways and up and down (per second): a face stays in place, a jump shows as one.</summary>
		private static readonly float[] FollowSide = { 16f, 10f, 6f }, FollowUp = { 18f, 12f, 2f };
		private const float TurnRate = 6f;
		/// <summary>Farther than this in one frame is a new place, not a step.</summary>
		private const float JumpMetres = 1.5f;
		private const float ScanInterval = 0.25f;
		private const int MaxPixels = 2048;

		private IReSekaiPlayer player;
		private ReSekaiPractice practice;
		private ReSekaiPlayerHud hud;
		private Camera eye;
		private RenderTexture target, turned, picture;
		private Vector2Int wantedPixels;
		private Coroutine finishing;
		private int renderedFrame = -1;
		private bool pictureReady;

		/// <summary>The performer chosen (0-based), -1 for 自动. For this show only: in the next one the numbers are other people.</summary>
		public int Chosen { get; set; } = -1;

		/// <summary>The performer in the window: the one chosen, else the one the camera follows, else the first.</summary>
		public int Member
		{
			get
			{
				int count = player.CharacterCount;
				if (count == 0) return -1;
				if (Chosen >= 0 && Chosen < count) return Chosen;
				int followed = hud.Followed;
				return followed >= 0 ? followed : 0;
			}
		}

		public View Now { get; private set; }

		/// <summary>The finished picture; null while there is none to show.</summary>
		public Texture Picture => Now == View.Live && pictureReady ? picture : null;

		public void Setup(IReSekaiPlayer owner, ReSekaiPractice owningPractice, ReSekaiPlayerHud owningHud)
		{
			player = owner;
			practice = owningPractice;
			hud = owningHud;
		}

		/// <summary>The window's size on screen, in pixels.</summary>
		public void SetPixels(int width, int height)
		{
			wantedPixels = new Vector2Int(Mathf.Clamp(width, 16, MaxPixels), Mathf.Clamp(height, 16, MaxPixels));
		}

		/// <summary>The window's camera, for the screen only (ReSekaiRenderGuard leaves it alone); null while there is none.</summary>
		public static Camera Eye { get; private set; }

		private void LateUpdate()
		{
			PutBack();
			Sekai.Core.CharacterModel model = null;
			Now = Look(ref model);
			bool live = Now == View.Live && wantedPixels.x > 0;
			if (live) live = Prepare();
			if (live)
			{
				Aim(model);
				if (Alone && (Time.unscaledTime >= nextScan || scannedFor != model)) Scan(model);
			}
			else
			{
				followed = null;
				pictureReady = false;
			}
			if (eye != null && eye.enabled != live) eye.enabled = live;
			if (!live && Now == View.None) Release();
		}

		private View Look(ref Sekai.Core.CharacterModel model)
		{
			if (player == null || player.Phase != ReSekaiPlayerPhase.Ready || !hud.WindowVisible) return View.None;
			int member = Member;
			if (member < 0) return View.Away;
			model = player.ModelToFollow(member);
			if (!ReSekaiStageMap.IsShown(model)) return View.Away;
			return practice.IsMemberShown(member) ? View.Live : View.Hidden;
		}

		// ------------------------------------------------------------------ where the camera is

		private Sekai.Core.CharacterModel followed;
		private Framing followedShot;
		private bool followedFacing;
		private long followedMs;
		private Vector3 at;
		private float yaw;

		private void Aim(Sekai.Core.CharacterModel model)
		{
			Vector3 head = model.HeadJoint != null ? model.HeadJoint.transform.position : model.transform.position + Vector3.up * 1.4f;
			Vector3 hip = model.Hip != null ? model.Hip.transform.position : head + Vector3.down * 0.5f;
			Framing shot = Shot;
			Vector3 wanted = shot == Framing.Face ? head + Vector3.up * 0.06f
				: shot == Framing.Half ? new Vector3(Mathf.Lerp(hip.x, head.x, 0.6f), head.y - 0.19f, Mathf.Lerp(hip.z, head.z, 0.6f))
				: hip + Vector3.down * 0.02f;
			float front = ReSekaiPlayerApp.FrontYaw, wantedYaw = front;
			if (Facing)
			{
				// The face for its own shot, the body for the wider ones.
				Transform faces = shot == Framing.Face && model.HeadTransform != null ? model.HeadTransform : model.Hip != null ? model.Hip.transform : model.transform;
				Vector3 ahead = faces.forward;
				ahead.y = 0f;
				// Pointing at the floor or the ceiling there is no side: the last one stays.
				wantedYaw = ahead.sqrMagnitude > 0.06f ? Mathf.Atan2(-ahead.x, -ahead.z) * Mathf.Rad2Deg : followed == model ? yaw : front;
			}
			long now = player.Clock.CurrentTimeMs;
			float dt = Time.deltaTime;
			bool sought = now < followedMs || now - followedMs > 500L || (dt <= 0f && now != followedMs);
			if (followed != model || followedShot != shot || followedFacing != Facing || sought || (wanted - at).sqrMagnitude > JumpMetres * JumpMetres)
			{
				at = wanted;
				yaw = wantedYaw;
			}
			else if (dt > 0f)
			{
				float side = 1f - Mathf.Exp(-FollowSide[(int)shot] * dt), up = 1f - Mathf.Exp(-FollowUp[(int)shot] * dt);
				at = new Vector3(Mathf.Lerp(at.x, wanted.x, side), Mathf.Lerp(at.y, wanted.y, up), Mathf.Lerp(at.z, wanted.z, side));
				yaw = Mathf.LerpAngle(yaw, wantedYaw, 1f - Mathf.Exp(-TurnRate * dt));
			}
			followed = model;
			followedShot = shot;
			followedFacing = Facing;
			followedMs = now;

			float distance = FrameHeights[(int)shot] / (2f * Mathf.Tan(FieldOfView * 0.5f * Mathf.Deg2Rad));
			Quaternion turn = Quaternion.Euler(DownDegrees, yaw, 0f);
			eye.transform.SetPositionAndRotation(at - turn * Vector3.forward * distance, turn);
		}

		// ------------------------------------------------------------------ camera and textures

		private bool Prepare()
		{
			Camera main = player.MainCamera;
			if (main == null) return false;
			if (eye == null)
			{
				var go = new GameObject("ReSekaiSmallWindowCamera");
				go.transform.SetParent(transform, false);
				Eye = eye = go.AddComponent<Camera>();
				eye.enabled = false;
				eye.fieldOfView = FieldOfView;
				eye.nearClipPlane = 0.05f;
				eye.allowHDR = false;
				eye.allowMSAA = false;
				eye.useOcclusionCulling = false;
				// Characters and stage; the content's stickers and lens flares are on layers of the main camera.
				eye.cullingMask = 1 << Sekai.LayerID.LiveMV;
				UniversalAdditionalCameraData data = eye.GetUniversalAdditionalCameraData();
				data.renderPostProcessing = false;
				data.SetRenderer(RendererIndex);
			}
			eye.farClipPlane = main.farClipPlane;
			eye.clearFlags = main.clearFlags;
			eye.backgroundColor = main.backgroundColor;
			// Before the picture, as the stage screens' camera.
			eye.depth = main.depth - 10f;

			// Twice the pixels each way on a computer, shrunk by the final pass: no other smoothing here.
			int fine = Application.isMobilePlatform || wantedPixels.y * 2 > MaxPixels ? 1 : 2;
			if (!Fits(target, wantedPixels.x * fine, wantedPixels.y * fine))
			{
				Free(ref target);
				target = new RenderTexture(wantedPixels.x * fine, wantedPixels.y * fine, 24) { name = "ReSekaiSmallWindow" };
				eye.targetTexture = target;
				pictureReady = false;
			}
			if (!Fits(picture, wantedPixels.x, wantedPixels.y))
			{
				Free(ref picture);
				picture = new RenderTexture(wantedPixels.x, wantedPixels.y, 0, RenderTextureFormat.ARGB32) { name = "ReSekaiSmallWindowPicture" };
				pictureReady = false;
			}
			if (finishing == null) finishing = StartCoroutine(Finish());
			return true;
		}

		private static bool Fits(RenderTexture texture, int width, int height) => texture != null && texture.width == width && texture.height == height;

		private static void Free(ref RenderTexture texture)
		{
			if (texture == null) return;
			texture.Release();
			Destroy(texture);
			texture = null;
		}

		/// <summary>
		/// The render made ready for the screen: shrunk, turned round with the mirrored picture, and without the render's own
		/// alpha. After the frame, as ReSekaiFrontView does it (a blit inside the pipeline's callback draws nothing on OpenGL).
		/// </summary>
		private IEnumerator Finish()
		{
			var endOfFrame = new WaitForEndOfFrame();
			while (true)
			{
				yield return endOfFrame;
				if (target == null || picture == null || renderedFrame != Time.frameCount) continue;
				RenderTexture active = RenderTexture.active;
				RenderTexture source = target;
				if (practice.Mirror)
				{
					if (!Fits(turned, target.width, target.height))
					{
						Free(ref turned);
						turned = new RenderTexture(target.width, target.height, 0, target.format) { name = "ReSekaiSmallWindowTurned" };
					}
					Graphics.Blit(target, turned, new Vector2(-1f, 1f), new Vector2(1f, 0f));
					source = turned;
				}
				Material material = ReSekaiRenderQuality.ResolveMaterial;
				if (material != null)
				{
					ReSekaiRenderQuality.Configure(material, source, picture.width, picture.height, Color.clear, 0f, false);
					Graphics.Blit(source, picture, material, 0);
				}
				else Graphics.Blit(source, picture);
				RenderTexture.active = active;
				pictureReady = true;
			}
		}

		private void Release()
		{
			if (finishing != null) StopCoroutine(finishing);
			finishing = null;
			if (eye != null)
			{
				eye.targetTexture = null;
				Destroy(eye.gameObject);
				Eye = eye = null;
			}
			Free(ref target);
			Free(ref turned);
			Free(ref picture);
			others.Clear();
			scannedFor = null;
			pictureReady = false;
		}

		// ------------------------------------------------------------------ the others left out

		private readonly HashSet<Renderer> others = new HashSet<Renderer>();
		private readonly List<Renderer> switchedOff = new List<Renderer>();
		private Sekai.Core.CharacterModel scannedFor;
		private float nextScan;

		private void Scan(Sekai.Core.CharacterModel model)
		{
			nextScan = Time.unscaledTime + ScanInterval;
			scannedFor = model;
			int member = Member;
			practice.CollectPerformers(i => i == member, others);
		}

		private void OnEnable()
		{
			RenderPipelineManager.beginCameraRendering += Begin;
			RenderPipelineManager.endCameraRendering += End;
		}

		/// <summary>Off for this camera's culling only: the picture and the stage screens are drawn with everybody.</summary>
		private void Begin(ScriptableRenderContext context, Camera camera)
		{
			if (camera != eye || eye == null || !Alone) return;
			foreach (Renderer r in others)
			{
				// What ReSekaiPractice or something else keeps off stays theirs.
				if (r == null || r.forceRenderingOff) continue;
				r.forceRenderingOff = true;
				switchedOff.Add(r);
			}
		}

		private void End(ScriptableRenderContext context, Camera camera)
		{
			if (camera != eye || eye == null) return;
			PutBack();
			renderedFrame = Time.frameCount;
		}

		private void PutBack()
		{
			if (switchedOff.Count == 0) return;
			foreach (Renderer r in switchedOff)
			{
				if (r != null) r.forceRenderingOff = false;
			}
			switchedOff.Clear();
		}

		private void OnDisable()
		{
			RenderPipelineManager.beginCameraRendering -= Begin;
			RenderPipelineManager.endCameraRendering -= End;
			PutBack();
			Now = View.None;
			Release();
		}
	}
}
