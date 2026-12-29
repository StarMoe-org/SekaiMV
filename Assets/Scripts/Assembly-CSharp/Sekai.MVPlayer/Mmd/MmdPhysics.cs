using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Sekai.MVPlayer.Mmd
{
	/// <summary>
	/// The model's own rigid bodies and joints on Bullet, the engine MMD runs them on (native plugin mmdbullet, built from
	/// Tools/MmdBullet). Bodies, joints, springs, damping and collision groups go in as the model gives them, in the model's
	/// units and axes, with MMD's gravity (no floor: the stage's isn't where the model's is). Steps follow the MV's clock (1/60 s per step, in substeps), so recordings and
	/// replays stay the same. Bodies that follow their bone (mode 0) and bodies on bones the dance drives are kinematic; the
	/// others move their bone (mode 1: where it is and how it turns, mode 2: how it turns).
	/// </summary>
	public sealed class MmdPhysics
	{
		/// <summary>Runtime settings (remote tool <c>mmd tune</c>), taken when a stand-in is built.</summary>
		public sealed class Tuning
		{
			/// <summary>Gravity in model units per s² (MMD's 9.8 × 10).</summary>
			public float gravity = 98f;
			/// <summary>Substeps per 1/60 s step.</summary>
			public int substeps = 2;
			/// <summary>Solver iterations (Bullet's default is 10).</summary>
			public int iterations = 10;
			/// <summary>Share of a joint's error past its limits corrected per step, as three.js's MMD player sets it (0: Bullet's own 0.2).</summary>
			public float stopErp = 0.475f;
			/// <summary>Whether two jointed bodies may collide (three.js's MMD player keeps them apart).</summary>
			public bool linkedCollide;
			/// <summary>Bodies collide at all (for diagnosis).</summary>
			public bool collisions = true;
			/// <summary>Hang back pieces that got caught (for diagnosis).</summary>
			public bool rehang = true;
			/// <summary>Simulate bodies placed far outside the model as well (for diagnosis).</summary>
			public bool strays;
		}

		public static readonly Tuning Settings = new Tuning();

		private sealed class Body
		{
			public int id;
			public Transform bone;
			public int boneIndex;
			public byte mode;
			public bool kinematic;
			/// <summary>The body in its bone's frame, at rest.</summary>
			public Vector3 offsetPosition;
			public Quaternion offsetRotation;
			/// <summary>The body in the model's rest pose, in the model's own space.</summary>
			public Vector3 restPosition;
			public Quaternion restRotation;
			/// <summary>Kinematic bodies, in the physics frame: the pose at the last step and the one to reach over this frame's steps.</summary>
			public Vector3 fromPosition, toPosition;
			public Quaternion fromRotation, toRotation;
		}

		/// <summary>MMD's space is Unity's turned half round Y.</summary>
		private static readonly Quaternion Half = Quaternion.Euler(0f, 180f, 0f);

		private IntPtr world;
		/// <summary>The physics frame: the model's root where it was built, in model units (world = position + rotation · p · unit).</summary>
		private Vector3 framePosition;
		private Quaternion frameRotation = Quaternion.identity;
		private float unit = 1f;
		private readonly List<Body> bodies = new List<Body>();
		private readonly List<Body> kinematics = new List<Body>();
		/// <summary>Bodies that move their bone, parents first.</summary>
		private readonly List<Body> drivers = new List<Body>();
		private readonly List<(Transform bone, Vector3 position, Quaternion rotation)> rest = new List<(Transform, Vector3, Quaternion)>();
		private int[] kinematicIds, driverIds, allIds;
		private float[] kinematicPoses, driverPoses, allPoses;
		private int substeps = 1;
		private int dynamicCount;
		private Transform[] boneTransforms;
		private Transform root;

		/// <summary>Moving bodies joined into one piece (a ponytail, the skirt) and the still body it hangs from.</summary>
		private sealed class Piece
		{
			public Body anchor;
			public readonly List<Body> members = new List<Body>();
			/// <summary>Each member at rest, in the anchor's frame at rest.</summary>
			public readonly List<(Vector3 position, Quaternion rotation)> offsets = new List<(Vector3, Quaternion)>();
			public int[] ids;
			public float[] poses;
			public int brokenFrames;
			/// <summary>Steps since it was hung back, and how often it tore again right after.</summary>
			public int heldFrames = int.MaxValue;
			public int failures;
		}

		/// <summary>A joint pulled this far past its slide limits (model units, MMD's 8 cm) for <see cref="BrokenFrames"/> frames
		/// means its piece is caught on the wrong side of a collider; the piece is hung back in its rest shape.</summary>
		private const float BrokenGap = 1f;
		private const int BrokenFrames = 6;
		/// <summary>Torn again within this many frames, hanging back did not help: the piece is not caught, its joints do not
		/// hold the way the model sets them. After <see cref="MostFailures"/> of these it is left alone until the next jump in
		/// time (it would snap back every few frames).</summary>
		private const int HoldFrames = 30;
		private const int MostFailures = 2;
		private readonly List<Piece> pieces = new List<Piece>();
		private int[] jointPiece;
		private float[] jointErrors;

		/// <summary>How many times a piece was hung back after getting caught.</summary>
		public int Recoveries { get; private set; }

		/// <summary>Moving bodies left out because the model places them far outside itself.</summary>
		public int Strays { get; private set; }

		/// <summary>Every bone the physics moves (the pose leaves them alone).</summary>
		public readonly HashSet<Transform> simulated = new HashSet<Transform>();
		/// <summary>Each chain's tip and the bone the chain hangs from (hair, skirt, ribbons), for the meter.</summary>
		public readonly List<(Transform end, Transform anchor)> Ends = new List<(Transform, Transform)>();
		public int JointCount { get; private set; }
		public int ColliderCount { get; private set; }
		public int BodyCount => bodies.Count;
		public int DynamicCount => dynamicCount;
		public bool Active => world != IntPtr.Zero && drivers.Count > 0;
		/// <summary>Why there is no physics, when the model has bodies but the plugin is missing.</summary>
		public string Problem { get; private set; }

		/// <summary>Builds the bodies and joints in the model's rest pose (bones not yet turned); <see cref="Reset"/> starts them.</summary>
		public static MmdPhysics Build(MmdModel model, HashSet<int> drivenBones)
		{
			PmxModel pmx = model.pmx;
			Tuning settings = Settings;
			var physics = new MmdPhysics { substeps = Mathf.Clamp(settings.substeps, 1, 8), unit = model.unit };
			int n = pmx.bodies.Length, boneCount = pmx.bones.Length;
			if (n == 0) return physics;
			if (!Native.Ready(out string problem))
			{
				physics.Problem = problem;
				return physics;
			}
			Transform root = model.root.transform;
			physics.framePosition = root.position;
			physics.frameRotation = root.rotation * Half;
			Vector3 gravity = Quaternion.Inverse(physics.frameRotation) * Vector3.down * settings.gravity;
			physics.world = Native.mb_create(gravity.x, gravity.y, gravity.z, Mathf.Clamp(settings.iterations, 1, 64));
			Native.mb_set_option(physics.world, 1, Mathf.Clamp01(settings.stopErp));
			Native.mb_set_option(physics.world, 2, settings.linkedCollide ? 1f : 0f);
			physics.boneTransforms = model.bones;
			physics.root = root;

			// A moving body more than the model's own size away from it is a slip of its author (Gene's cloak weight at -78 in a
			// model 20 high): on its joint it is a lever that tears the cloth about. It follows its bone, without its joints.
			var bounds = new Bounds(pmx.positions[0], Vector3.zero);
			foreach (Vector3 p in pmx.positions) bounds.Encapsulate(p);
			bounds.Expand(2f * Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z));
			var stray = new bool[n];
			var kinematic = new bool[n];
			for (int i = 0; i < n; i++)
			{
				PmxModel.RigidBody b = pmx.bodies[i];
				kinematic[i] = b.mode == 0 || b.bone < 0 || b.bone >= boneCount || drivenBones.Contains(b.bone) || b.mass <= 0f;
				if (kinematic[i] || settings.strays || bounds.Contains(b.position)) continue;
				stray[i] = kinematic[i] = true;
				physics.Strays++;
			}
			for (int i = 0; i < n; i++)
			{
				for (int j = i + 1; j < n; j++)
				{
					if (kinematic[i] && kinematic[j] || !Collides(pmx.bodies[i], pmx.bodies[j])) continue;
					physics.ColliderCount++;
					break;
				}
			}

			var size = new float[3];
			var pose = new float[7];
			for (int i = 0; i < n; i++)
			{
				PmxModel.RigidBody b = pmx.bodies[i];
				bool onBone = b.bone >= 0 && b.bone < boneCount;
				Transform bone = onBone ? model.bones[b.bone] : root;
				// In the model's own space at rest; the world pose it stands for, to tie it to its bone.
				Quaternion mmdRotation = Euler(b.rotation);
				Vector3 position = physics.ToWorld(b.position);
				Quaternion rotation = physics.ToWorld(mmdRotation);
				size[0] = b.size.x;
				size[1] = b.size.y;
				size[2] = b.size.z;
				Write(pose, 0, b.position, mmdRotation);
				int id = Native.mb_add_body(physics.world, b.shape, size, b.mass, pose, b.linearDamping, b.angularDamping, b.restitution, b.friction,
					1 << (b.group & 15), settings.collisions ? b.mask : 0, kinematic[i] ? 1 : 0);
				var body = new Body
				{
					id = id, bone = bone, boneIndex = onBone ? b.bone : -1, mode = b.mode, kinematic = kinematic[i], restPosition = b.position, restRotation = mmdRotation,
					offsetPosition = Quaternion.Inverse(bone.rotation) * (position - bone.position),
					offsetRotation = Quaternion.Inverse(bone.rotation) * rotation
				};
				physics.bodies.Add(body);
				if (body.kinematic)
				{
					physics.kinematics.Add(body);
					continue;
				}
				physics.dynamicCount++;
				// The first moving body on a bone moves it.
				if (physics.simulated.Add(bone))
				{
					physics.drivers.Add(body);
					physics.rest.Add((bone, bone.localPosition, bone.localRotation));
				}
			}
			physics.drivers.Sort((a, b) => Depth(a.bone) != Depth(b.bone) ? Depth(a.bone).CompareTo(Depth(b.bone)) : a.boneIndex.CompareTo(b.boneIndex));

			var limits = new float[12];
			var springs = new float[6];
			var joined = new List<(int a, int b)>();
			foreach (PmxModel.Joint j in pmx.joints)
			{
				if (j.bodyA < 0 || j.bodyA >= n || j.bodyB < 0 || j.bodyB >= n || j.bodyA == j.bodyB) continue;
				if (kinematic[j.bodyA] && kinematic[j.bodyB] || stray[j.bodyA] || stray[j.bodyB]) continue;
				Write(pose, 0, j.position, Euler(j.rotation));
				Write(limits, 0, j.moveMin);
				Write(limits, 3, j.moveMax);
				Write(limits, 6, j.rotateMin);
				Write(limits, 9, j.rotateMax);
				Write(springs, 0, j.moveSpring);
				Write(springs, 3, j.rotateSpring);
				if (Native.mb_add_joint(physics.world, physics.bodies[j.bodyA].id, physics.bodies[j.bodyB].id, pose, limits, springs) < 0) continue;
				physics.JointCount++;
				joined.Add((j.bodyA, j.bodyB));
			}

			physics.kinematicIds = physics.kinematics.ConvertAll(b => b.id).ToArray();
			physics.kinematicPoses = new float[7 * physics.kinematicIds.Length];
			physics.driverIds = physics.drivers.ConvertAll(b => b.id).ToArray();
			physics.driverPoses = new float[7 * physics.driverIds.Length];
			physics.allIds = physics.bodies.ConvertAll(b => b.id).ToArray();
			physics.allPoses = new float[7 * physics.allIds.Length];
			physics.FindPieces(joined);
			physics.FindEnds(model);
			return physics;
		}

		/// <summary>
		/// After a jump in time, the way MMD starts: every body in the model's rest pose where the root is now, a settle so
		/// the hair hangs, the kinematic bodies carried over to the current pose (hair is pushed aside by the arms instead of
		/// starting inside them), then a settle with the pose held. <paramref name="settleSteps"/> is in 1/60 s steps.
		/// </summary>
		public void Reset(int settleSteps)
		{
			if (!Active) return;
			foreach (Piece piece in pieces)
			{
				piece.brokenFrames = piece.failures = 0;
				piece.heldFrames = int.MaxValue;
			}
			foreach ((Transform bone, Vector3 position, Quaternion rotation) in rest)
			{
				bone.localPosition = position;
				bone.localRotation = rotation;
			}
			Quaternion back = Quaternion.Inverse(frameRotation);
			Quaternion turn = back * root.rotation * Half;
			Vector3 shift = back * (root.position - framePosition) / unit;
			for (int i = 0; i < bodies.Count; i++)
			{
				Body b = bodies[i];
				b.fromPosition = shift + turn * b.restPosition;
				b.fromRotation = turn * b.restRotation;
				Write(allPoses, 7 * i, b.fromPosition, b.fromRotation);
			}
			Native.mb_set_poses(world, allIds.Length, allIds, allPoses, 1);
			float dt = 1f / (60f * substeps);
			for (int i = 0; i < settleSteps * substeps; i++) Native.mb_step(world, dt);

			foreach (Body k in kinematics) (k.toPosition, k.toRotation) = Target(k);
			int carry = Mathf.Max(1, settleSteps * 3 / 2) * substeps;
			for (int s = 1; s <= carry; s++)
			{
				float f = Mathf.SmoothStep(0f, 1f, s / (float)carry);
				for (int i = 0; i < kinematics.Count; i++)
				{
					Body k = kinematics[i];
					Write(kinematicPoses, 7 * i, Vector3.Lerp(k.fromPosition, k.toPosition, f), Quaternion.Slerp(k.fromRotation, k.toRotation, f));
				}
				if (kinematicIds.Length > 0) Native.mb_set_poses(world, kinematicIds.Length, kinematicIds, kinematicPoses, 0);
				Native.mb_step(world, dt);
			}
			for (int i = 0; i < settleSteps / 2 * substeps; i++) Native.mb_step(world, dt);
			foreach (Body k in kinematics)
			{
				k.fromPosition = k.toPosition;
				k.fromRotation = k.toRotation;
			}
			Apply();
		}

		/// <summary>Runs <paramref name="steps"/> steps of 1/60 s, the kinematic bodies moving from the last pose to this one.</summary>
		public void Advance(int steps)
		{
			if (!Active || steps <= 0) return;
			foreach (Body k in kinematics)
			{
				k.fromPosition = k.toPosition;
				k.fromRotation = k.toRotation;
				(k.toPosition, k.toRotation) = Target(k);
			}
			int count = steps * substeps;
			float dt = 1f / (60f * substeps);
			for (int s = 1; s <= count; s++)
			{
				float f = s / (float)count;
				for (int i = 0; i < kinematics.Count; i++)
				{
					Body k = kinematics[i];
					Write(kinematicPoses, 7 * i, Vector3.Lerp(k.fromPosition, k.toPosition, f), Quaternion.Slerp(k.fromRotation, k.toRotation, f));
				}
				if (kinematicIds.Length > 0) Native.mb_set_poses(world, kinematicIds.Length, kinematicIds, kinematicPoses, 0);
				Native.mb_step(world, dt);
			}
			Recover();
			Apply();
		}

		/// <summary>Joined moving bodies, each piece with a still body it hangs from (pieces without one are left alone).</summary>
		private void FindPieces(List<(int a, int b)> joined)
		{
			int n = bodies.Count;
			var parent = new int[n];
			for (int i = 0; i < n; i++) parent[i] = i;
			int Find(int i)
			{
				while (parent[i] != i) i = parent[i] = parent[parent[i]];
				return i;
			}
			foreach ((int a, int b) in joined)
			{
				if (!bodies[a].kinematic && !bodies[b].kinematic) parent[Find(a)] = Find(b);
			}
			var byRoot = new Dictionary<int, Piece>();
			jointPiece = new int[joined.Count];
			for (int j = 0; j < joined.Count; j++)
			{
				(int a, int b) = joined[j];
				int moving = bodies[a].kinematic ? b : a, still = bodies[a].kinematic ? a : bodies[b].kinematic ? b : -1;
				int r = Find(moving);
				if (!byRoot.TryGetValue(r, out Piece piece))
				{
					piece = new Piece();
					byRoot[r] = piece;
				}
				if (still >= 0 && piece.anchor == null) piece.anchor = bodies[still];
				jointPiece[j] = r;
			}
			var index = new Dictionary<int, int>();
			foreach (KeyValuePair<int, Piece> kv in byRoot)
			{
				Piece piece = kv.Value;
				if (piece.anchor == null) continue;
				for (int i = 0; i < n; i++)
				{
					if (bodies[i].kinematic || Find(i) != kv.Key) continue;
					Quaternion back = Quaternion.Inverse(piece.anchor.restRotation);
					piece.members.Add(bodies[i]);
					piece.offsets.Add((back * (bodies[i].restPosition - piece.anchor.restPosition), back * bodies[i].restRotation));
				}
				piece.ids = piece.members.ConvertAll(b => b.id).ToArray();
				piece.poses = new float[7 * piece.ids.Length];
				index[kv.Key] = pieces.Count;
				pieces.Add(piece);
			}
			for (int j = 0; j < jointPiece.Length; j++) jointPiece[j] = index.TryGetValue(jointPiece[j], out int p) ? p : -1;
			jointErrors = new float[jointPiece.Length];
		}

		/// <summary>
		/// A piece caught on the wrong side of a collider (a ponytail across a guard plate) stays torn, in MMD too: after a
		/// few frames torn it is hung back from its still body in its rest shape, at rest, and falls from there.
		/// </summary>
		private void Recover()
		{
			if (pieces.Count == 0 || !Settings.rehang) return;
			Native.mb_joint_errors(world, jointErrors.Length, jointErrors);
			var torn = new bool[pieces.Count];
			for (int j = 0; j < jointErrors.Length; j++)
			{
				if (jointPiece[j] >= 0 && jointErrors[j] > BrokenGap) torn[jointPiece[j]] = true;
			}
			for (int p = 0; p < pieces.Count; p++)
			{
				Piece piece = pieces[p];
				piece.brokenFrames = torn[p] ? piece.brokenFrames + 1 : 0;
				if (piece.heldFrames < int.MaxValue) piece.heldFrames++;
				if (piece.brokenFrames < BrokenFrames || piece.failures >= MostFailures) continue;
				piece.brokenFrames = 0;
				piece.failures = piece.heldFrames <= HoldFrames ? piece.failures + 1 : 0;
				piece.heldFrames = 0;
				if (piece.failures >= MostFailures) continue;
				Recoveries++;
				Vector3 at = piece.anchor.toPosition;
				Quaternion turn = piece.anchor.toRotation;
				for (int i = 0; i < piece.members.Count; i++)
				{
					(Vector3 position, Quaternion rotation) = piece.offsets[i];
					Write(piece.poses, 7 * i, at + turn * position, turn * rotation);
				}
				Native.mb_set_poses(world, piece.ids.Length, piece.ids, piece.poses, 1);
			}
		}

		/// <summary>Moving bodies to their bones, parents first.</summary>
		private void Apply()
		{
			Native.mb_get_poses(world, driverIds.Length, driverIds, driverPoses);
			for (int i = 0; i < drivers.Count; i++)
			{
				Body d = drivers[i];
				int o = 7 * i;
				Vector3 position = ToWorld(new Vector3(driverPoses[o], driverPoses[o + 1], driverPoses[o + 2]));
				Quaternion rotation = ToWorld(new Quaternion(driverPoses[o + 3], driverPoses[o + 4], driverPoses[o + 5], driverPoses[o + 6]))
					* Quaternion.Inverse(d.offsetRotation);
				if (d.mode == 1) d.bone.SetPositionAndRotation(position - rotation * d.offsetPosition, rotation);
				else d.bone.rotation = rotation;
			}
		}

		/// <summary>
		/// Diagnosis: every body (PMX order) as [kinematic, position, rotation, where its bone wants it] and every bone's
		/// position, all in the model's own units and axes, as JSON.
		/// </summary>
		public string Dump()
		{
			if (!Active) return "{}";
			Native.mb_get_poses(world, allIds.Length, allIds, allPoses);
			var ci = System.Globalization.CultureInfo.InvariantCulture;
			var sb = new System.Text.StringBuilder(64 * 1024);
			sb.Append("{\"unit\":").Append(unit.ToString("R", ci)).Append(",\"bodies\":[");
			for (int i = 0; i < bodies.Count; i++)
			{
				Body b = bodies[i];
				Vector3 target = Target(b).position;
				if (i > 0) sb.Append(',');
				sb.Append('[').Append(b.kinematic ? 1 : 0);
				for (int k = 0; k < 7; k++) sb.Append(',').Append(allPoses[7 * i + k].ToString("R", ci));
				sb.Append(',').Append(target.x.ToString("R", ci)).Append(',').Append(target.y.ToString("R", ci)).Append(',').Append(target.z.ToString("R", ci)).Append(']');
			}
			sb.Append("],\"bones\":[");
			Quaternion back = Quaternion.Inverse(frameRotation);
			for (int i = 0; i < boneTransforms.Length; i++)
			{
				Vector3 p = boneTransforms[i] != null ? back * (boneTransforms[i].position - framePosition) / unit : Vector3.zero;
				if (i > 0) sb.Append(',');
				sb.Append('[').Append(p.x.ToString("R", ci)).Append(',').Append(p.y.ToString("R", ci)).Append(',').Append(p.z.ToString("R", ci)).Append(']');
			}
			return sb.Append("]}").ToString();
		}

		/// <summary>Where a body belongs on its bone now, in the physics frame.</summary>
		private (Vector3 position, Quaternion rotation) Target(Body b)
		{
			Vector3 position = b.bone.position + b.bone.rotation * b.offsetPosition;
			Quaternion rotation = b.bone.rotation * b.offsetRotation;
			Quaternion back = Quaternion.Inverse(frameRotation);
			return (back * (position - framePosition) / unit, back * rotation * Half);
		}

		private Vector3 ToWorld(Vector3 p) => framePosition + frameRotation * (p * unit);
		private Quaternion ToWorld(Quaternion q) => frameRotation * q * Quaternion.Inverse(Half);

		public void Dispose()
		{
			if (world == IntPtr.Zero) return;
			Native.mb_destroy(world);
			world = IntPtr.Zero;
		}

		/// <summary>The tip of every chain the physics moves, each with the nearest bone above it that the physics leaves alone.</summary>
		private void FindEnds(MmdModel model)
		{
			var hasChainBelow = new HashSet<Transform>();
			foreach (Body d in drivers)
			{
				for (Transform t = d.bone.parent; t != null; t = t.parent) hasChainBelow.Add(t);
			}
			foreach (Body d in drivers)
			{
				if (hasChainBelow.Contains(d.bone) || d.boneIndex < 0) continue;
				Transform anchor = d.bone.parent;
				while (anchor != null && simulated.Contains(anchor)) anchor = anchor.parent;
				if (anchor == null) continue;
				var tip = new GameObject(d.bone.name + " tip") { layer = d.bone.gameObject.layer };
				tip.transform.SetParent(d.bone, false);
				tip.transform.position = TailPosition(model, d.boneIndex);
				Ends.Add((tip.transform, anchor));
			}
		}

		private static int Depth(Transform t)
		{
			int d = 0;
			for (; t != null; t = t.parent) d++;
			return d;
		}

		/// <summary>Where the bone points: its tail bone, its tail offset, else its first child, else onward from its parent.</summary>
		private static Vector3 TailPosition(MmdModel model, int i)
		{
			PmxModel.Bone b = model.pmx.bones[i];
			Transform t = model.bones[i];
			if (b.TailIsBone)
			{
				if (b.tailBone >= 0 && b.tailBone < model.bones.Length && b.tailBone != i) return model.bones[b.tailBone].position;
			}
			else if (b.tailOffset.sqrMagnitude > 1e-8f)
			{
				return t.position + t.rotation * (new Vector3(-b.tailOffset.x, b.tailOffset.y, -b.tailOffset.z) * model.unit);
			}
			foreach (Transform child in t)
			{
				if ((child.position - t.position).sqrMagnitude > 1e-10f) return child.position;
			}
			if (t.parent != null && (t.position - t.parent.position).sqrMagnitude > 1e-10f) return t.position + (t.position - t.parent.position) * 0.5f;
			return t.position;
		}

		/// <summary>PMX keeps, per body, a mask of the groups it collides with; both sides must agree (as in Bullet).</summary>
		private static bool Collides(PmxModel.RigidBody a, PmxModel.RigidBody b)
		{
			return (a.mask & (1 << b.group)) != 0 && (b.mask & (1 << a.group)) != 0;
		}

		/// <summary>MMD rotations (bodies, joints): Euler angles in radians applied Z, X, Y (D3DX yaw-pitch-roll), like Unity's.</summary>
		private static Quaternion Euler(Vector3 radians) => Quaternion.Euler(radians * Mathf.Rad2Deg);

		private static void Write(float[] to, int at, Vector3 v)
		{
			to[at] = v.x;
			to[at + 1] = v.y;
			to[at + 2] = v.z;
		}

		private static void Write(float[] to, int at, Vector3 p, Quaternion q)
		{
			Write(to, at, p);
			to[at + 3] = q.x;
			to[at + 4] = q.y;
			to[at + 5] = q.z;
			to[at + 6] = q.w;
		}

		/// <summary>The plugin (Tools/MmdBullet). Not on the web, where nothing can be loaded beside the page.</summary>
		private static class Native
		{
			private static bool? ready;
			private static string problem;

			public static bool Ready(out string why)
			{
				if (ready == null)
				{
#if UNITY_WEBGL && !UNITY_EDITOR
					ready = false;
					problem = "网页版没有 MMD 物理";
#else
					try
					{
						ready = mb_version() == 3;
						if (ready == false) problem = "MMD 物理插件 mmdbullet 版本不对";
					}
					catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
					{
						ready = false;
						problem = "缺少 MMD 物理插件 mmdbullet，头发和裙子不会动";
						Debug.LogWarning("[MMD] " + ex.Message);
					}
#endif
				}
				why = problem;
				return ready == true;
			}

#if UNITY_WEBGL && !UNITY_EDITOR
			public static int mb_version() => 0;
			public static IntPtr mb_create(float gx, float gy, float gz, int iterations) => IntPtr.Zero;
			public static void mb_destroy(IntPtr world) { }
			public static int mb_add_body(IntPtr world, int shape, float[] size, float mass, float[] pose, float linearDamping, float angularDamping,
				float restitution, float friction, int group, int mask, int kinematic) => -1;
			public static int mb_add_joint(IntPtr world, int a, int b, float[] pose, float[] limits, float[] springs) => -1;
			public static void mb_set_option(IntPtr world, int key, float value) { }
			public static void mb_set_poses(IntPtr world, int count, int[] ids, float[] poses, int reset) { }
			public static void mb_step(IntPtr world, float dt) { }
			public static void mb_get_poses(IntPtr world, int count, int[] ids, float[] poses) { }
			public static void mb_joint_errors(IntPtr world, int count, float[] errors) { }
#else
			private const string Lib = "mmdbullet";
			[DllImport(Lib)] public static extern int mb_version();
			[DllImport(Lib)] public static extern IntPtr mb_create(float gx, float gy, float gz, int iterations);
			[DllImport(Lib)] public static extern void mb_destroy(IntPtr world);
			[DllImport(Lib)] public static extern int mb_add_body(IntPtr world, int shape, float[] size, float mass, float[] pose, float linearDamping,
				float angularDamping, float restitution, float friction, int group, int mask, int kinematic);
			[DllImport(Lib)] public static extern int mb_add_joint(IntPtr world, int a, int b, float[] pose, float[] limits, float[] springs);
			[DllImport(Lib)] public static extern void mb_set_option(IntPtr world, int key, float value);
			[DllImport(Lib)] public static extern void mb_set_poses(IntPtr world, int count, int[] ids, float[] poses, int reset);
			[DllImport(Lib)] public static extern void mb_step(IntPtr world, float dt);
			[DllImport(Lib)] public static extern void mb_get_poses(IntPtr world, int count, int[] ids, [Out] float[] poses);
			[DllImport(Lib)] public static extern void mb_joint_errors(IntPtr world, int count, [Out] float[] errors);
#endif
		}
	}
}
