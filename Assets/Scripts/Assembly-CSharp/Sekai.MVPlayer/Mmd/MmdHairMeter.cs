using System.Collections.Generic;
using ReSekai;
using UnityEngine;
using UTJ;

namespace Sekai.MVPlayer.Mmd
{
	/// <summary>
	/// Test instrument (remote tool mmd, action measure): how far the end of each spring chain (hair, skirt) moves against the bone the
	/// chain hangs from (its first ancestor that is not a spring bone) from one MV frame to the next, for the game's own
	/// hair springs and for a stand-in's, so the MMD physics settings can be matched to the game's. "long" is the mean of
	/// the four chains whose ends lie farthest from their anchors (twin tails), "all" of every chain; "long_hz" is how
	/// often those four swing to and fro (direction reversals of more than 1 mm a frame, halved, per second). The game's
	/// chains are its spring bones and its MagicaCloth bone chains (long twin tails). Frames where the MV clock stands
	/// still or jumps are not counted.
	/// </summary>
	[DefaultExecutionOrder(32001)]
	public sealed class MmdHairMeter : MonoBehaviour
	{
		public sealed class Reading
		{
			public int ends;
			public int frames;
			/// <summary>Mean movement (millimetres per counted frame) of every chain end, and of the four longest.</summary>
			public double allMm, longMm;
			/// <summary>The largest per-frame mean of the four longest.</summary>
			public double longPeakMm;
			/// <summary>Mean anchor-to-end distance (metres) of the four longest chains when measuring began.</summary>
			public double longReach;
			/// <summary>Swings per second of the four longest.</summary>
			public double longHz;
		}

		private sealed class Group
		{
			public Transform head;
			public readonly List<Transform> ends = new List<Transform>();
			public readonly List<Transform> anchors = new List<Transform>();
			public int[] longest = new int[0];
			public double reach;
			public Vector3[] last, lastStep;
			public bool hasLast;
			public double allSum, longSum, longPeak, seconds;
			public int frames, reversals;

			public Reading Read() => new Reading
			{
				ends = ends.Count, frames = frames, allMm = frames > 0 ? allSum / frames : 0.0, longMm = frames > 0 ? longSum / frames : 0.0,
				longPeakMm = longPeak, longReach = reach,
				longHz = seconds > 0.0 && longest.Length > 0 ? reversals * 0.5 / longest.Length / seconds : 0.0
			};

			public void Finish()
			{
				var order = new List<int>();
				for (int i = 0; i < ends.Count; i++) order.Add(i);
				order.Sort((a, b) => Reach(b).CompareTo(Reach(a)));
				longest = order.GetRange(0, Mathf.Min(4, order.Count)).ToArray();
				reach = 0.0;
				foreach (int i in longest) reach += Mathf.Sqrt(Reach(i));
				if (longest.Length > 0) reach /= longest.Length;
			}

			private float Reach(int i) => (ends[i].position - anchors[i].position).sqrMagnitude;
		}

		public Sekai.Core.CharacterModel Character { get; private set; }
		private Group game, mmd;
		private MmdStandIn measuredStandIn;
		private float lastClock = float.NaN;

		public static MmdHairMeter Begin(Sekai.Core.CharacterModel character)
		{
			MmdHairMeter meter = character.GetComponent<MmdHairMeter>() ?? character.gameObject.AddComponent<MmdHairMeter>();
			meter.Character = character;
			meter.game = GameHair(character);
			meter.mmd = null;
			meter.measuredStandIn = null;
			meter.lastClock = float.NaN;
			return meter;
		}

		public Reading Game => game?.Read();

		public Reading Mmd => mmd?.Read();

		private static Group GameHair(Sekai.Core.CharacterModel character)
		{
			var g = new Group();
			foreach (Transform t in character.GetComponentsInChildren<Transform>(true))
			{
				if (t.name == "Head" && t.GetComponentInParent<MmdStandIn>(true) == null)
				{
					g.head = t;
					break;
				}
			}
			if (g.head == null) return g;
			// Every spring chain of the character (twin tails may hang from the neck, as on 洛天依 V4), not a stand-in's.
			var springs = new List<SpringBone>();
			foreach (SpringBone sb in character.GetComponentsInChildren<SpringBone>(true))
			{
				if (sb.GetComponentInParent<MmdStandIn>(true) == null) springs.Add(sb);
			}
			AddEnds(g, springs);
			// MagicaCloth bone chains: from each root down the longest line of children.
			foreach (MagicaCloth.MagicaBoneCloth cloth in character.GetComponentsInChildren<MagicaCloth.MagicaBoneCloth>(true))
			{
				AddMagicaRoots(g, cloth.ClothTarget);
			}
			foreach (MagicaCloth.MagicaBoneSpring cloth in character.GetComponentsInChildren<MagicaCloth.MagicaBoneSpring>(true))
			{
				AddMagicaRoots(g, cloth.ClothTarget);
			}
			if (g.ends.Count > 0) g.Finish();
			return g;
		}

		private static void AddMagicaRoots(Group g, MagicaCloth.BoneClothTarget target)
		{
			if (target == null) return;
			for (int i = 0; i < target.RootCount; i++)
			{
				Transform root = target.GetRoot(i);
				if (root == null || root.parent == null) continue;
				Transform end = Deepest(root, out int depth);
				if (depth == 0) continue;
				g.ends.Add(end);
				g.anchors.Add(root.parent);
			}
		}

		private static Transform Deepest(Transform t, out int depth)
		{
			Transform best = t;
			depth = 0;
			foreach (Transform c in t)
			{
				Transform d = Deepest(c, out int cd);
				if (cd + 1 > depth)
				{
					depth = cd + 1;
					best = d;
				}
			}
			return best;
		}

		private static Group StandInHair(MmdStandIn standIn)
		{
			var g = new Group { head = standIn.Model.Bone("頭") };
			if (g.head == null || standIn.Model.physics == null) return g;
			foreach ((Transform end, Transform anchor) in standIn.Model.physics.Ends)
			{
				if (end == null || anchor == null) continue;
				g.ends.Add(end);
				g.anchors.Add(anchor);
			}
			if (g.ends.Count > 0) g.Finish();
			return g;
		}

		/// <summary>The end of each chain: a spring bone with no spring bone below it; its first child, else itself.</summary>
		private static void AddEnds(Group g, IEnumerable<SpringBone> springs)
		{
			foreach (SpringBone s in springs)
			{
				bool inner = false;
				foreach (Transform c in s.transform)
				{
					if (c.GetComponent<SpringBone>() != null) inner = true;
				}
				if (inner) continue;
				Transform end = s.transform;
				foreach (Transform c in s.transform)
				{
					if (c.GetComponent<SpringBonePivot>() == null)
					{
						end = c;
						break;
					}
				}
				Transform anchor = s.transform.parent;
				while (anchor != null && anchor.GetComponent<SpringBone>() != null) anchor = anchor.parent;
				if (anchor == null) continue;
				g.ends.Add(end);
				g.anchors.Add(anchor);
			}
		}

		private void LateUpdate()
		{
			if (Character == null) return;
			MmdStandIn standIn = MmdStandIn.All.Find(s => s != null && s.Character == Character);
			if (standIn != measuredStandIn)
			{
				measuredStandIn = standIn;
				mmd = standIn != null && standIn.Model != null ? StandInHair(standIn) : null;
			}
			IReSekaiPlayer player = ReSekaiPlayer.Current;
			float clock = player?.Clock != null ? (float)player.Clock.CurrentTimeSec : 0f;
			float step = float.IsNaN(lastClock) ? 0f : clock - lastClock;
			bool advanced = step > 1e-4f && step < 0.2f;
			lastClock = clock;
			Sample(game, advanced, step);
			Sample(mmd, advanced, step);
		}

		private static void Sample(Group g, bool count, float step)
		{
			if (g == null || g.head == null || g.ends.Count == 0) return;
			if (g.last == null) g.last = new Vector3[g.ends.Count];
			if (g.lastStep == null) g.lastStep = new Vector3[g.ends.Count];
			var now = new Vector3[g.ends.Count];
			for (int i = 0; i < g.ends.Count; i++)
			{
				now[i] = g.ends[i] != null && g.anchors[i] != null ? g.anchors[i].InverseTransformPoint(g.ends[i].position) : g.last[i];
			}
			if (g.hasLast && count)
			{
				double all = 0.0, lng = 0.0;
				for (int i = 0; i < now.Length; i++) all += (now[i] - g.last[i]).magnitude;
				foreach (int i in g.longest) lng += (now[i] - g.last[i]).magnitude;
				all = all * 1000.0 / now.Length;
				lng = g.longest.Length > 0 ? lng * 1000.0 / g.longest.Length : 0.0;
				g.allSum += all;
				g.longSum += lng;
				g.longPeak = System.Math.Max(g.longPeak, lng);
				g.frames++;
				g.seconds += step;
				foreach (int i in g.longest)
				{
					Vector3 d = now[i] - g.last[i];
					if (d.magnitude > 0.001f && g.lastStep[i].magnitude > 0.001f && Vector3.Dot(d, g.lastStep[i]) < 0f) g.reversals++;
					if (d.magnitude > 0.001f) g.lastStep[i] = d;
				}
			}
			else if (!count)
			{
				for (int i = 0; i < g.lastStep.Length; i++) g.lastStep[i] = Vector3.zero;
			}
			g.last = now;
			g.hasLast = true;
		}
	}
}
