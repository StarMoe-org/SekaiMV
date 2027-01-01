using System;
using System.Collections.Generic;
using ReSekai;
using UnityEngine;

namespace Sekai.MVPlayer.Mmd
{
	/// <summary>
	/// An MMD model dancing in place of one of the MV's characters. The game's character stays in the scene and keeps
	/// every timeline binding (motion, face, visibility, lights, shadow); only its meshes are hidden. After the game has
	/// animated it, each frame copies its pose onto the MMD bones:
	/// <list type="bullet">
	/// <item>Both rigs are first put in the same rest pose: the MMD limbs are turned to the game's T-pose (MMD models
	/// rest in an A-pose). A bone then takes the world rotation of its game bone times a fixed offset between the two
	/// rests, so local axes need not agree.</item>
	/// <item>The hips move by the game hips' offset, scaled by the ratio of leg lengths; the model is scaled so its head
	/// is at the game character's head height.</item>
	/// <item>Upper-arm and forearm twist go to 腕捩 / 手捩 (MMD skins the twist along the arm there), then MMD's appended
	/// bones (D bones, 捩1–3, eyes) follow their sources.</item>
	/// <item>Face blend shapes map to MMD's standard morph names; eye look turns 両目.</item>
	/// <item>The model's rigid bodies and joints run on Bullet (as in MMD) on the MV clock (<see cref="MmdPhysics"/>).</item>
	/// </list>
	/// </summary>
	[DefaultExecutionOrder(32000)]
	public sealed class MmdStandIn : MonoBehaviour
	{
		private sealed class Pair
		{
			public Transform game;
			public Transform mmd;
			/// <summary>Game rest rotation⁻¹ × MMD rest rotation (both in their root's frame).</summary>
			public Quaternion offset;
			public bool twistArm;
			public bool twistForearm;
			public bool wrist;
			/// <summary>Below an appended bone (足先EX under 足首D): posed after the appended bones.</summary>
			public bool late;
		}

		private sealed class Arm
		{
			public Pair arm, elbow, wrist;
			public Transform armTwist, handTwist;
			public Quaternion armRest, elbowRest, wristRest;
			public Vector3 armAxis, forearmAxis;
		}

		private sealed class Append
		{
			public Transform bone;
			public Transform source;
			public Vector3 sourceRestPosition;
			public Vector3 restPosition;
			public float rate;
			public bool rotate, move;
		}

		/// <summary>An IK chain the dance does not pose itself: sleeves, ribbons and the like that follow a limb by IK.</summary>
		private sealed class Ik
		{
			public Transform goal, target;
			public Transform[] links;
			public PmxModel.IkLink[] limits;
			public int loops;
			public float step;
		}

		private sealed class FaceLink
		{
			public int gameShape;
			public int mmdShape;
			public float factor;
		}

		/// <summary>The game's face blend shapes and the MMD morphs they drive (first name the model has wins).</summary>
		private static readonly (string game, string[] mmd, float factor)[] FaceTable =
		{
			("BS_mouth.mouth_a", new[] { "あ" }, 1f),
			("BS_mouth.mouth_i", new[] { "い" }, 1f),
			("BS_mouth.mouth_u", new[] { "う" }, 1f),
			("BS_mouth.mouth_e", new[] { "え" }, 1f),
			("BS_mouth.mouth_o", new[] { "お" }, 1f),
			("BS_mouth.mouth_a2", new[] { "あ２", "あ" }, 0.8f),
			("BS_mouth.mouth_i2", new[] { "い２", "い" }, 0.8f),
			("BS_mouth.mouth_u2", new[] { "う２", "う" }, 0.8f),
			("BS_mouth.mouth_e2", new[] { "え２", "え" }, 0.8f),
			("BS_mouth.mouth_o2", new[] { "お２", "お" }, 0.8f),
			("BS_mouth.mouth_shout", new[] { "あ" }, 1f),
			("BS_mouth.mouth_happy", new[] { "にっこり", "口角上げ" }, 1f),
			("BS_mouth.mouth_niko", new[] { "にっこり", "口角上げ" }, 1f),
			("BS_mouth.mouth_sad", new[] { "口角下げ" }, 1f),
			("BS_eye.eye_close", new[] { "まばたき" }, 1f),
			("BS_eye.eye_wink_L", new[] { "ウィンク２", "まばたき左", "ウィンク" }, 1f),
			("BS_eye.eye_wink_R", new[] { "ｳｨﾝｸ２右", "ウィンク２右", "まばたき右", "ウィンク右" }, 1f),
			// The game's happy eyes stay open: the upper lid does not move, the lower one rises by about 2 mm (measured on a
			// face mesh). MMD's 笑い shuts the eyes, so only a morph for the lower lid will do.
			("BS_eye.eye_happy", new[] { "下瞼上げ", "下まぶた上げ", "下瞼上", "下まぶた上" }, 0.5f),
			("BS_eyeblow.eyeblow_happy", new[] { "にこり", "上" }, 1f),
			("BS_eyeblow.eyeblow_smile", new[] { "にこり", "上" }, 0.7f),
			("BS_eyeblow.eyeblow_sad", new[] { "困る" }, 1f),
			("BS_eyeblow.eyeblow_kime", new[] { "真面目", "怒り" }, 0.7f)
		};

		/// <summary>Properties the MV drives on the replaced character's materials, copied each frame.</summary>
		private static readonly string[] SyncedFloats =
		{
			"_CharacterId", "_ShadowTexWeight", "_FadeMode", "_ShadowWidth", "_HueCosAngle", "_HueSinAngle", "_Saturation",
			"_Value", "_Contrast", "_RimThreshold", "_CharacterReflectionOff"
		};

		public static readonly List<MmdStandIn> All = new List<MmdStandIn>();

		public Sekai.Core.CharacterModel Character { get; private set; }

		public MmdModel Model { get; private set; }

		public string Source { get; private set; }

		private Transform gameRoot;
		private Transform gameFrame;
		private Transform gameHip;
		private Vector3 gameHipRest;
		private Transform mmdCenter;
		private Vector3 mmdCenterRest;
		private float hipScale = 1f;
		private readonly List<Pair> pairs = new List<Pair>();
		private readonly List<Arm> arms = new List<Arm>();
		private readonly Dictionary<Pair, Arm> armOf = new Dictionary<Pair, Arm>();
		/// <summary>Appended bones and IK chains in MMD's deform order (<see cref="Append"/> or <see cref="Ik"/>).</summary>
		private readonly List<object> deforms = new List<object>();
		private readonly List<FaceLink> faceLinks = new List<FaceLink>();
		private readonly List<Renderer> hidden = new List<Renderer>();
		private bool retired;
		private bool wasActive;

		/// <summary>The game face's blend shapes that are on now, with their weights (status).</summary>
		public Dictionary<string, float> FaceNow()
		{
			var on = new Dictionary<string, float>();
			for (int i = 0; gameFace != null && i < gameFace.sharedMesh.blendShapeCount; i++)
			{
				float w = gameFace.GetBlendShapeWeight(i);
				if (Mathf.Abs(w) > 0.5f) on[gameFace.sharedMesh.GetBlendShapeName(i)] = Mathf.Round(w);
			}
			return on;
		}

		/// <summary>IK chains solved each frame (status).</summary>
		public int IkCount => deforms.FindAll(d => d is Ik).Count;

		/// <summary>The shader of the character stood in for, and whether it draws the floor reflection (status).</summary>
		public string SourceShader => sourceMaterial == null ? null : sourceMaterial.shader.name + (Reflects(sourceMaterial.shader) ? ", reflection" : ", no reflection");

		/// <summary>The game's newer character shaders (Toon-v3) have no pass for the floor reflection.</summary>
		private static bool Reflects(Shader shader)
		{
			var lightMode = new UnityEngine.Rendering.ShaderTagId("LightMode");
			for (int pass = 0; pass < shader.passCount; pass++)
			{
				if (shader.FindPassTagValue(pass, lightMode).name == "SekaiReflection") return true;
			}
			return false;
		}

		/// <summary>On stage and not switched off (status); in a cut-in only during its shot.</summary>
		public bool Visible => Model != null && Shown(Model.renderer);

		/// <summary>How many of the game's renderers this stand-in keeps hidden (status).</summary>
		public int HiddenCount => hidden.Count;
		private SkinnedMeshRenderer gameFace;
		private Renderer visibilitySource;
		private Material sourceMaterial;
		private MaterialPropertyBlock block;
		private int[] syncedIds;
		private bool ditherOn;
		private Transform eyes;
		private int lookLeft = -1, lookRight = -1, lookUp = -1, lookDown = -1;
		private float[] mmdWeights;
		private double lastTime;
		private double shownTime;
		private float stepCarry;

		/// <summary>Builds the model and puts it in the character's place. Throws with a readable message.</summary>
		public static MmdStandIn Attach(Sekai.Core.CharacterModel character, PmxModel pmx, string folder, string source)
		{
			SkinnedMeshRenderer body = character.Body != null ? character.Body.GetComponent<SkinnedMeshRenderer>() : null;
			if (body == null || body.sharedMesh == null) throw new InvalidOperationException("角色没有身体网格");
			Transform position = character.PositionNote != null ? character.PositionNote : character.transform;
			var go = new GameObject("MMD stand-in") { layer = character.gameObject.layer };
			go.transform.SetParent(character.transform, false);
			MmdStandIn standIn = go.AddComponent<MmdStandIn>();
			try
			{
				standIn.Setup(character, body, position, pmx, folder, source);
			}
			catch
			{
				standIn.Discard();
				throw;
			}
			All.Add(standIn);
			return standIn;
		}

		private void Awake()
		{
			wasActive = true;
		}

		/// <summary>
		/// Unity calls OnDestroy only on objects that were active once. The characters of a cut-in are off until their shot,
		/// so a stand-in there may never have been: its meshes, textures and physics are freed here.
		/// </summary>
		private void Discard()
		{
			if (!wasActive) Model?.Destroy();
			if (this != null) Destroy(gameObject);
		}

		/// <summary>When the MV ends: what <see cref="OnDestroy"/> does for the others, for the stand-ins whose cut-in never came.</summary>
		public static void ReleaseUnseen()
		{
			foreach (MmdStandIn s in All.ToArray())
			{
				if (s.wasActive) continue;
				s.retired = true;
				All.Remove(s);
				s.Discard();
			}
		}

		/// <summary>Why this model cannot stand in for a character, or null.</summary>
		public static string Unusable(PmxModel pmx)
		{
			int head = pmx.FindBone("頭");
			if (head < 0) return "没有「頭」骨骼，对不上动作";
			return pmx.bones[head].position.y <= 0.01f ? "头部高度不对" : null;
		}

		private void Setup(Sekai.Core.CharacterModel character, SkinnedMeshRenderer body, Transform position, PmxModel pmx, string folder, string source)
		{
			Character = character;
			Source = source;
			gameRoot = position;
			gameFrame = position.Find("PositionOffset") ?? position;

			// The game's rest pose (bind pose), in the Position bone's frame (the body renderer sits on it at rest).
			var rest = new Dictionary<string, (Transform bone, Matrix4x4 matrix)>();
			Transform[] gameBones = body.bones;
			Matrix4x4[] bindposes = body.sharedMesh.bindposes;
			for (int i = 0; i < gameBones.Length && i < bindposes.Length; i++)
			{
				if (gameBones[i] != null && !rest.ContainsKey(gameBones[i].name)) rest[gameBones[i].name] = (gameBones[i], bindposes[i].inverse);
			}
			if (!rest.ContainsKey("Hip") || !rest.ContainsKey("Head")) throw new InvalidOperationException("角色骨架不认识（没有 Hip/Head）");

			float height = position.lossyScale.y;
			string unusable = Unusable(pmx);
			if (unusable != null) throw new InvalidOperationException(unusable);
			float headUnits = pmx.bones[pmx.FindBone("頭")].position.y;
			float gameHead = rest["Head"].matrix.GetColumn(3).y * height;
			if (gameHead <= 0.01f) throw new InvalidOperationException("角色的头部高度不对");
			float unit = Mathf.Clamp(gameHead / headUnits, 0.005f, 1f);

			Model = MmdModelBuilder.Build(pmx, folder, unit, character.gameObject.layer, Application.isMobilePlatform ? 2048 : 4096);
			Transform root = Model.root.transform;
			root.SetParent(transform, false);
			Vector3 parentScale = transform.lossyScale;
			root.localScale = new Vector3(1f / parentScale.x, 1f / parentScale.y, 1f / parentScale.z);
			root.SetPositionAndRotation(gameRoot.position, gameRoot.rotation);

			// Hips: the centre bone carries the offset, scaled by leg length.
			gameHip = rest["Hip"].bone;
			gameHipRest = rest["Hip"].matrix.GetColumn(3);
			mmdCenter = Model.Bone("センター") ?? Model.Bone("グルーブ") ?? Model.Bone("下半身");
			mmdCenterRest = root.InverseTransformPoint(mmdCenter.position);
			Transform mmdLeg = Model.Bone("左足");
			if (mmdLeg != null && rest.ContainsKey("Left_Thigh"))
			{
				float gameLeg = rest["Left_Thigh"].matrix.GetColumn(3).y * height;
				float mmdLegHeight = root.InverseTransformPoint(mmdLeg.position).y;
				if (gameLeg > 0.01f && mmdLegHeight > 0.01f) hipScale = mmdLegHeight / gameLeg;
			}

			// Rigid bodies and joints are placed in the model's own rest pose, before the limbs are turned.
			List<(string game, string mmd)> table = BoneTable();
			var driven = new HashSet<int>();
			foreach ((string _, string mmd) in table)
			{
				if (mmd != null && pmx.FindBone(mmd) is int index && index >= 0) driven.Add(index);
			}
			foreach (string twist in new[] { "左腕捩", "右腕捩", "左手捩", "右手捩" })
			{
				int index = pmx.FindBone(twist);
				if (index >= 0) driven.Add(index);
			}
			Model.physics = MmdPhysics.Build(Model, driven);
			if (Model.physics.Problem != null) Model.problems.Add(Model.physics.Problem);
			BuildPairs(table, rest, root);
			BuildDeforms(driven);
			var appended = new HashSet<Transform>();
			foreach (object d in deforms)
			{
				if (d is Append ap) appended.Add(ap.bone);
			}
			foreach (Pair p in pairs)
			{
				for (Transform t = p.mmd.parent; t != null && !p.late; t = t.parent) p.late = appended.Contains(t);
			}

			gameFace = FindFace(character);
			BuildFace();
			eyes = Model.Bone("両目");

			// Hide the game's meshes (its own switches keep working: the stand-in mirrors the body's).
			visibilitySource = body;
			sourceMaterial = body.sharedMaterial;
			if (sourceMaterial != null && !Reflects(sourceMaterial.shader))
			{
				foreach (Material own in Model.materials) own.SetShaderPassEnabled("SekaiReflection", false);
			}
			foreach (SkinnedMeshRenderer r in character.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				// Not this or another stand-in's mesh (one being replaced is still there until the frame ends).
				if (r.GetComponentInParent<MmdStandIn>(true) != null) continue;
				r.forceRenderingOff = true;
				hidden.Add(r);
			}
			foreach (MeshRenderer r in character.OptionalRenderers)
			{
				if (r == null) continue;
				r.forceRenderingOff = true;
				hidden.Add(r);
			}
			block = new MaterialPropertyBlock();
			syncedIds = Array.ConvertAll(SyncedFloats, Shader.PropertyToID);

			Model.root.SetActive(true);
			Follow();
			Model.physics.Reset(30);
			lastTime = shownTime = Now;
		}

		/// <summary>Game bone → MMD bone (null when the model has no counterpart).</summary>
		private List<(string game, string mmd)> BoneTable()
		{
			var table = new List<(string game, string mmd)>
			{
				("Hip", "下半身"),
				("Spine", Model.Bone("上半身2") != null ? "上半身" : null),
				("Chest", Model.Bone("上半身2") != null ? "上半身2" : "上半身"),
				("Neck", "首"),
				("Head", "頭")
			};
			foreach (string side in new[] { "Left", "Right" })
			{
				string s = side == "Left" ? "左" : "右";
				table.Add((side + "_Shoulder", s + "肩"));
				table.Add((side + "_Arm", s + "腕"));
				table.Add((side + "_Elbow", s + "ひじ"));
				table.Add((side + "_Wrist", s + "手首"));
				bool thumb0 = Model.Bone(s + "親指０") != null;
				table.Add((side + "_Thumb_01", thumb0 ? s + "親指０" : s + "親指１"));
				table.Add((side + "_Thumb_02", thumb0 ? s + "親指１" : s + "親指２"));
				table.Add((side + "_Thumb_03", thumb0 ? s + "親指２" : null));
				foreach ((string game, string mmd) finger in new[] { ("Index", "人指"), ("Middle", "中指"), ("Ring", "薬指"), ("Pinky", "小指") })
				{
					table.Add((side + "_" + finger.game + "_01", s + finger.mmd + "１"));
					table.Add((side + "_" + finger.game + "_02", s + finger.mmd + "２"));
					table.Add((side + "_" + finger.game + "_03", s + finger.mmd + "３"));
				}
				table.Add((side + "_Thigh", s + "足"));
				table.Add((side + "_Knee", s + "ひざ"));
				table.Add((side + "_Ankle", s + "足首"));
				table.Add((side + "_Toe", Model.Bone(s + "足先EX") != null ? s + "足先EX" : null));
			}
			return table;
		}

		private void BuildPairs(List<(string game, string mmd)> table, Dictionary<string, (Transform bone, Matrix4x4 matrix)> rest, Transform root)
		{
			var found = new Dictionary<string, (Transform game, Transform mmd, Quaternion gameRest, Vector3 gameRestPosition)>();
			foreach ((string game, string mmd) in table)
			{
				if (mmd == null || !rest.TryGetValue(game, out var g)) continue;
				Transform m = Model.Bone(mmd);
				if (m == null) continue;
				found[game] = (g.bone, m, g.matrix.rotation, g.matrix.GetColumn(3));
			}

			// Turn the MMD limbs to the game's rest directions (A-pose to T-pose), parents first.
			var aim = new List<(string bone, string child)>();
			foreach (string side in new[] { "Left", "Right" })
			{
				aim.Add((side + "_Shoulder", side + "_Arm"));
				aim.Add((side + "_Arm", side + "_Elbow"));
				aim.Add((side + "_Elbow", side + "_Wrist"));
				aim.Add((side + "_Wrist", side + "_Middle_01"));
				foreach (string f in new[] { "Thumb", "Index", "Middle", "Ring", "Pinky" })
				{
					aim.Add((side + "_" + f + "_01", side + "_" + f + "_02"));
					aim.Add((side + "_" + f + "_02", side + "_" + f + "_03"));
				}
				aim.Add((side + "_Thigh", side + "_Knee"));
				aim.Add((side + "_Knee", side + "_Ankle"));
				aim.Add((side + "_Ankle", side + "_Toe"));
			}
			foreach ((string bone, string child) in aim)
			{
				if (!found.TryGetValue(bone, out var b) || !found.TryGetValue(child, out var c)) continue;
				Vector3 want = root.rotation * (c.gameRestPosition - b.gameRestPosition);
				Vector3 have = c.mmd.position - b.mmd.position;
				if (want.sqrMagnitude < 1e-10f || have.sqrMagnitude < 1e-10f) continue;
				b.mmd.rotation = Quaternion.FromToRotation(have, want) * b.mmd.rotation;
			}

			// Pairs in MMD hierarchy order (parents first).
			var ordered = new List<(string game, int index)>();
			foreach (KeyValuePair<string, (Transform game, Transform mmd, Quaternion gameRest, Vector3 gameRestPosition)> f in found)
			{
				ordered.Add((f.Key, Depth(f.Value.mmd)));
			}
			ordered.Sort((a, b) => a.index.CompareTo(b.index));
			var byName = new Dictionary<string, Pair>();
			foreach ((string game, int _) in ordered)
			{
				var f = found[game];
				Quaternion mmdRest = Quaternion.Inverse(root.rotation) * f.mmd.rotation;
				var pair = new Pair { game = f.game, mmd = f.mmd, offset = Quaternion.Inverse(f.gameRest) * mmdRest };
				pairs.Add(pair);
				byName[game] = pair;
			}

			foreach (string side in new[] { "Left", "Right" })
			{
				string s = side == "Left" ? "左" : "右";
				if (!byName.TryGetValue(side + "_Arm", out Pair arm) || !byName.TryGetValue(side + "_Elbow", out Pair elbow) || !byName.TryGetValue(side + "_Wrist", out Pair wrist)) continue;
				var a = new Arm
				{
					arm = arm, elbow = elbow, wrist = wrist,
					armTwist = Model.Bone(s + "腕捩"), handTwist = Model.Bone(s + "手捩"),
					armRest = arm.mmd.localRotation, elbowRest = elbow.mmd.localRotation, wristRest = wrist.mmd.localRotation,
					armAxis = arm.mmd.InverseTransformDirection(elbow.mmd.position - arm.mmd.position).normalized,
					forearmAxis = elbow.mmd.InverseTransformDirection(wrist.mmd.position - elbow.mmd.position).normalized
				};
				// The twist bones must sit between the joints, unturned, for the split to hold.
				if (a.armTwist != null && (a.armTwist.parent != arm.mmd || elbow.mmd.parent != a.armTwist)) a.armTwist = null;
				if (a.handTwist != null && (a.handTwist.parent != elbow.mmd || wrist.mmd.parent != a.handTwist)) a.handTwist = null;
				arm.twistArm = true;
				elbow.twistForearm = true;
				wrist.wrist = true;
				arms.Add(a);
				armOf[arm] = a;
			}
		}

		private static int Depth(Transform t)
		{
			int d = 0;
			for (; t != null; t = t.parent) d++;
			return d;
		}

		private void BuildDeforms(HashSet<int> driven)
		{
			PmxModel pmx = Model.pmx;
			HashSet<Transform> simulated = Model.physics.simulated;
			var order = new List<int>();
			for (int i = 0; i < pmx.bones.Length; i++)
			{
				PmxModel.Bone b = pmx.bones[i];
				if (driven.Contains(i) || simulated.Contains(Model.bones[i])) continue;
				if (HasAppend(b, i) || FreeChain(b, driven, simulated)) order.Add(i);
			}
			// MMD's deform order: layer, then index.
			order.Sort((a, b) => pmx.bones[a].layer != pmx.bones[b].layer ? pmx.bones[a].layer.CompareTo(pmx.bones[b].layer) : a.CompareTo(b));
			foreach (int i in order)
			{
				PmxModel.Bone b = pmx.bones[i];
				if (FreeChain(b, driven, simulated))
				{
					deforms.Add(new Ik
					{
						goal = Model.bones[i], target = Model.bones[b.ikTarget], links = Array.ConvertAll(b.ikLinks, l => Model.bones[l.bone]),
						limits = b.ikLinks, loops = Mathf.Clamp(b.ikLoops, 1, 64), step = b.ikStep
					});
				}
				if (!HasAppend(b, i)) continue;
				Transform source = Model.bones[b.appendParent];
				deforms.Add(new Append
				{
					bone = Model.bones[i], source = source, sourceRestPosition = source.localPosition,
					restPosition = Model.bones[i].localPosition, rate = b.appendRate, rotate = b.AppendRotate, move = b.AppendMove
				});
			}
		}

		private static bool HasAppend(PmxModel.Bone b, int index) => b.appendParent >= 0 && b.appendParent != index && (b.AppendRotate || b.AppendMove);

		/// <summary>An IK bone whose chain neither the dance (the legs) nor the physics poses.</summary>
		private bool FreeChain(PmxModel.Bone b, HashSet<int> driven, HashSet<Transform> simulated)
		{
			int count = Model.bones.Length;
			if (!b.IsIk || b.ikLinks == null || b.ikLinks.Length == 0 || b.ikTarget < 0 || b.ikTarget >= count) return false;
			foreach (PmxModel.IkLink l in b.ikLinks)
			{
				if (l.bone < 0 || l.bone >= count || driven.Contains(l.bone) || simulated.Contains(Model.bones[l.bone])) return false;
			}
			return true;
		}

		/// <summary>MMD's IK (cyclic coordinate descent): from the link next to the target upward, each turns the target
		/// toward the goal, by at most the chain's step angle times its place.</summary>
		private static void Solve(Ik ik)
		{
			foreach (Transform link in ik.links) link.localRotation = Quaternion.identity;
			for (int pass = 0; pass < ik.loops; pass++)
			{
				if ((ik.target.position - ik.goal.position).sqrMagnitude < 1e-10f) return;
				for (int k = 0; k < ik.links.Length; k++)
				{
					Transform link = ik.links[k];
					Vector3 from = link.InverseTransformPoint(ik.target.position).normalized;
					Vector3 to = link.InverseTransformPoint(ik.goal.position).normalized;
					Vector3 axis = Vector3.Cross(from, to);
					float angle = Mathf.Atan2(axis.magnitude, Vector3.Dot(from, to));
					if (angle < 1e-5f || axis.sqrMagnitude < 1e-12f) continue;
					if (ik.step > 0f) angle = Mathf.Min(angle, ik.step * (k + 1));
					link.localRotation *= Quaternion.AngleAxis(angle * Mathf.Rad2Deg, axis.normalized);
					if (ik.limits[k].limited) link.localRotation = Limit(link.localRotation, ik.limits[k]);
				}
			}
		}

		/// <summary>The turn kept inside a link's limits (the model stands half a turn round: X and Z change sign).</summary>
		private static Quaternion Limit(Quaternion q, PmxModel.IkLink l)
		{
			Vector3 e = q.eulerAngles * Mathf.Deg2Rad;
			float Clamp(float v, float min, float max) => Mathf.Clamp(v > Mathf.PI ? v - 2f * Mathf.PI : v, min, max) * Mathf.Rad2Deg;
			return Quaternion.Euler(Clamp(e.x, -l.max.x, -l.min.x), Clamp(e.y, l.min.y, l.max.y), Clamp(e.z, -l.max.z, -l.min.z));
		}

		private static SkinnedMeshRenderer FindFace(Sekai.Core.CharacterModel character)
		{
			SkinnedMeshRenderer best = null;
			GameObject face = character.Face;
			IEnumerable<SkinnedMeshRenderer> candidates = face != null ? face.GetComponentsInChildren<SkinnedMeshRenderer>(true) : character.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			foreach (SkinnedMeshRenderer r in candidates)
			{
				if (r.sharedMesh == null || r.sharedMesh.blendShapeCount == 0) continue;
				if (best == null || r.sharedMesh.blendShapeCount > best.sharedMesh.blendShapeCount) best = r;
			}
			return best;
		}

		private void BuildFace()
		{
			mmdWeights = new float[Model.mesh.blendShapeCount];
			if (gameFace == null) return;
			Mesh mesh = gameFace.sharedMesh;
			foreach ((string game, string[] names, float factor) in FaceTable)
			{
				int g = mesh.GetBlendShapeIndex(game);
				if (g < 0) continue;
				foreach (string name in names)
				{
					int morph = Model.pmx.FindMorph(name);
					if (morph < 0 || Model.morphShapes[morph] < 0) continue;
					faceLinks.Add(new FaceLink { gameShape = g, mmdShape = Model.morphShapes[morph], factor = factor });
					break;
				}
			}
			lookLeft = mesh.GetBlendShapeIndex("BS_look.look_left");
			lookRight = mesh.GetBlendShapeIndex("BS_look.look_right");
			lookUp = mesh.GetBlendShapeIndex("BS_look.look_up");
			lookDown = mesh.GetBlendShapeIndex("BS_look.look_down");
		}

		private void LateUpdate()
		{
			if (retired) return;
			if (Character == null || Model == null || Model.root == null)
			{
				Retire();
				return;
			}
			// The MV hides a character (all of it, or body, face or hair alone) by switching renderers off.
			bool visible = Shown(visibilitySource) || Shown(gameFace);
			Model.renderer.enabled = visible;
			// The practice mode shows a member again whose meshes it had hidden before this stand-in came.
			foreach (Renderer r in hidden)
			{
				if (r != null && !r.forceRenderingOff) r.forceRenderingOff = true;
			}
			// A member's doubles are on stage for a few seconds of the song: one that is off for longer than a cut stands
			// still (the jump in time then starts the physics again from rest, as a seek does).
			double now = Now;
			if (visible) shownTime = now;
			else if (Math.Abs(now - shownTime) > 1.0) return;
			Follow();
			StepPhysics(now);
			SyncFace();
			SyncMaterials();
		}

		private static double Now
		{
			get
			{
				IReSekaiPlayer player = ReSekaiPlayer.Current;
				return player?.Clock != null ? player.Clock.CurrentTimeSec : Time.timeAsDouble;
			}
		}

		/// <summary>The pose: root, hips, mapped bones (with the arm twist split), appended bones.</summary>
		private void Follow()
		{
			Transform root = Model.root.transform;
			root.SetPositionAndRotation(gameRoot.position, gameRoot.rotation);
			Vector3 hip = gameFrame.InverseTransformPoint(gameHip.position) - gameHipRest;
			mmdCenter.position = root.TransformPoint(mmdCenterRest) + gameFrame.TransformVector(hip) * hipScale;

			// Parents first; an arm (腕, ひじ, 手首 and the twist bones) in one go when its upper arm comes up.
			foreach (Pair p in pairs)
			{
				if (p.late) continue;
				if (p.twistArm) FollowArm(armOf[p]);
				else if (!p.twistForearm && !p.wrist) p.mmd.rotation = p.game.rotation * p.offset;
			}

			// 両目 before the appended bones: 左目 and 右目 follow it.
			if (eyes != null && gameFace != null)
			{
				float x = (Weight(lookDown) - Weight(lookUp)) * 10f;
				float y = (Weight(lookRight) - Weight(lookLeft)) * 14f;
				eyes.localRotation = Quaternion.Euler(x, y, 0f);
			}

			foreach (object deform in deforms)
			{
				if (deform is Ik ik)
				{
					Solve(ik);
					continue;
				}
				var ap = (Append)deform;
				// MMD rests every bone at identity, so the source's local rotation is its turn from rest. D bones take the
				// T-pose turn of their sources (足, ひざ, 足首) as well: they carry the leg's skin.
				if (ap.rotate) ap.bone.localRotation = Scale(ap.source.localRotation, ap.rate);
				if (ap.move) ap.bone.localPosition = ap.restPosition + (ap.source.localPosition - ap.sourceRestPosition) * ap.rate;
			}
			foreach (Pair p in pairs)
			{
				if (p.late) p.mmd.rotation = p.game.rotation * p.offset;
			}
		}

		private static bool Shown(Renderer r) => r != null && r.enabled && r.gameObject.activeInHierarchy;

		private float Weight(int shape) => shape >= 0 ? gameFace.GetBlendShapeWeight(shape) * 0.01f : 0f;

		private static Quaternion Scale(Quaternion q, float rate)
		{
			if (Mathf.Approximately(rate, 1f)) return q;
			if (rate < 0f) return Quaternion.Inverse(Quaternion.SlerpUnclamped(Quaternion.identity, q, -rate));
			return Quaternion.SlerpUnclamped(Quaternion.identity, q, rate);
		}

		/// <summary>The rotation about <paramref name="axis"/> contained in <paramref name="q"/> (swing-twist split).</summary>
		private static Quaternion Twist(Quaternion q, Vector3 axis)
		{
			Vector3 v = new Vector3(q.x, q.y, q.z);
			Vector3 p = Vector3.Dot(v, axis) * axis;
			var t = new Quaternion(p.x, p.y, p.z, q.w);
			float n = Mathf.Sqrt(t.x * t.x + t.y * t.y + t.z * t.z + t.w * t.w);
			if (n < 1e-6f) return Quaternion.identity;
			return new Quaternion(t.x / n, t.y / n, t.z / n, t.w / n);
		}

		private static void FollowArm(Arm a)
		{
			// Upper arm: the swing stays on 腕, the twist goes to 腕捩 (graded along the arm by 腕捩1–3).
			Quaternion armWorld = a.arm.game.rotation * a.arm.offset;
			Quaternion armLocal = Quaternion.Inverse(a.arm.mmd.parent.rotation) * armWorld;
			if (a.armTwist != null)
			{
				Quaternion change = Quaternion.Inverse(a.armRest) * armLocal;
				Quaternion twist = Twist(change, a.armAxis);
				a.arm.mmd.localRotation = a.armRest * change * Quaternion.Inverse(twist);
				a.armTwist.localRotation = twist;
			}
			else
			{
				a.arm.mmd.localRotation = armLocal;
			}

			// Forearm: the elbow bends; its twist and the wrist's go to 手捩.
			Quaternion elbowWorld = a.elbow.game.rotation * a.elbow.offset;
			Quaternion elbowLocal = Quaternion.Inverse(a.elbow.mmd.parent.rotation) * elbowWorld;
			Quaternion forearmTwist = Quaternion.identity;
			if (a.handTwist != null)
			{
				Quaternion change = Quaternion.Inverse(a.elbowRest) * elbowLocal;
				forearmTwist = Twist(change, a.forearmAxis);
				a.elbow.mmd.localRotation = a.elbowRest * change * Quaternion.Inverse(forearmTwist);
				a.handTwist.localRotation = forearmTwist;
			}
			else
			{
				a.elbow.mmd.localRotation = elbowLocal;
			}

			Quaternion wristWorld = a.wrist.game.rotation * a.wrist.offset;
			Quaternion wristLocal = Quaternion.Inverse(a.wrist.mmd.parent.rotation) * wristWorld;
			if (a.handTwist != null)
			{
				// The wrist's own turn about the forearm, measured in 手捩's frame (that of ひじ at rest).
				Quaternion change = wristLocal * Quaternion.Inverse(a.wristRest);
				Quaternion turn = Twist(change, a.forearmAxis);
				a.handTwist.localRotation = forearmTwist * turn;
				wristLocal = Quaternion.Inverse(turn) * wristLocal;
			}
			a.wrist.mmd.localRotation = wristLocal;
		}

		private void StepPhysics(double now)
		{
			MmdPhysics physics = Model.physics;
			if (physics == null || !physics.Active) return;
			double dt = now - lastTime;
			lastTime = now;
			if (dt < -1e-4 || dt > 0.25)
			{
				// A seek: start again from rest in the new pose.
				stepCarry = 0f;
				physics.Reset(30);
				return;
			}
			if (dt <= 0) return;
			stepCarry += (float)(dt * 60.0);
			int steps = Mathf.Min(4, Mathf.FloorToInt(stepCarry + 0.001f));
			stepCarry = Mathf.Max(0f, stepCarry - steps);
			if (stepCarry > 1f) stepCarry = 0f;
			physics.Advance(steps);
		}

		private void SyncFace()
		{
			if (gameFace == null || faceLinks.Count == 0) return;
			Array.Clear(mmdWeights, 0, mmdWeights.Length);
			foreach (FaceLink link in faceLinks) mmdWeights[link.mmdShape] += gameFace.GetBlendShapeWeight(link.gameShape) * link.factor;
			SkinnedMeshRenderer r = Model.renderer;
			for (int i = 0; i < mmdWeights.Length; i++)
			{
				float w = Mathf.Clamp(mmdWeights[i], 0f, 100f);
				if (!Mathf.Approximately(r.GetBlendShapeWeight(i), w)) r.SetBlendShapeWeight(i, w);
			}
		}

		private void SyncMaterials()
		{
			Material m = sourceMaterial;
			if (m == null) return;
			Model.renderer.GetPropertyBlock(block);
			for (int i = 0; i < syncedIds.Length; i++)
			{
				if (m.HasProperty(syncedIds[i])) block.SetFloat(syncedIds[i], m.GetFloat(syncedIds[i]));
			}
			bool wantDither = m.IsKeywordEnabled("USE_DITHER_ALPHA");
			// The game sets the dither level on its materials even where the shader does not list it.
			block.SetFloat(Sekai.ShaderPropertyID.DITHER_ALPHA_ID, wantDither ? m.GetFloat(Sekai.ShaderPropertyID.DITHER_ALPHA_ID) : 1f);
			if (m.HasProperty(Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.AdditionalAmbientColor))
			{
				block.SetColor(Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.AdditionalAmbientColor, m.GetColor(Sekai.ShaderPropertyID.CharacterModelShaderPropertyId.AdditionalAmbientColor));
			}
			if (m.HasProperty(Sekai.ShaderPropertyID.DITHER_TEX_ID) && m.GetTexture(Sekai.ShaderPropertyID.DITHER_TEX_ID) is Texture dither)
			{
				block.SetTexture(Sekai.ShaderPropertyID.DITHER_TEX_ID, dither);
			}
			Model.renderer.SetPropertyBlock(block);
			if (wantDither != ditherOn)
			{
				ditherOn = wantDither;
				foreach (Material own in Model.materials)
				{
					if (wantDither) own.EnableKeyword("USE_DITHER_ALPHA");
					else own.DisableKeyword("USE_DITHER_ALPHA");
				}
			}
		}

		/// <summary>
		/// Takes the stand-in off now: the game's meshes come back at once (Destroy only acts at the end of the frame, after
		/// a replacement may already have hidden them), unless another stand-in still stands in for the same character.
		/// </summary>
		public void Retire()
		{
			if (retired) return;
			retired = true;
			All.Remove(this);
			bool replaced = All.Exists(s => s != null && s.Character == Character);
			if (!replaced)
			{
				foreach (Renderer r in hidden)
				{
					if (r != null) r.forceRenderingOff = false;
				}
			}
			hidden.Clear();
			if (Model?.renderer != null) Model.renderer.enabled = false;
			Discard();
		}

		private void OnDestroy()
		{
			if (!retired)
			{
				retired = true;
				All.Remove(this);
				foreach (Renderer r in hidden)
				{
					if (r != null) r.forceRenderingOff = false;
				}
			}
			Model?.Destroy();
		}
	}
}
