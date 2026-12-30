using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using Sekai;

namespace ReSekai
{
	/// <summary>
	/// Camera keyframes and the chapter index of a Virtual Live.
	/// Every keyframe says how the camera arrives at it from the previous one (smooth, linear, eased or a hard cut),
	/// so a cut splits the path into independent shots. Edits are undoable; named copies ("schemes") sit next to the
	/// autosaved working file.
	/// </summary>
	public class ReSekaiReplayTimeline
	{
		/// <summary>How the camera travels from the previous keyframe to this one.</summary>
		public enum KeyEase
		{
			/// <summary>Spline through the neighbouring keyframes; speed stays continuous.</summary>
			Smooth,
			/// <summary>Constant speed.</summary>
			Linear,
			/// <summary>Starts and stops at rest.</summary>
			Ease,
			/// <summary>Hard cut: the previous shot holds its last pose, then the picture jumps here.</summary>
			Cut
		}

		/// <summary>Two keyframes closer than this are the same one (half a simulation step).</summary>
		public const long SameKeyframeMs = 8L;
		public const double FrameMs = 1000.0 / ReSekaiClock.SimulationFps;
		private const int MaxUndo = 100;

		[Serializable]
		public class CameraKeyframe
		{
			public long timeMs;
			public float px, py, pz;
			public float rx, ry, rz, rw;
			public float fov = 50f;
			public float roll = 0f;
			public int lockOnCharIndex = -1;
			/// <summary>Depth of field (ReSekaiLens); files without these have none.</summary>
			public float blur;
			public int focus;
			public float focusDistance = ReSekaiLens.DefaultDistance;
			/// <summary>Stored as a number (0 smooth, 1 linear, 2 ease, 3 cut); files without it are all smooth.</summary>
			public KeyEase ease = KeyEase.Smooth;

			[JsonIgnore]
			public Vector3 Position
			{
				get => new Vector3(px, py, pz);
				set { px = value.x; py = value.y; pz = value.z; }
			}

			[JsonIgnore]
			public Quaternion Rotation
			{
				get => new Quaternion(rx, ry, rz, rw);
				set { rx = value.x; ry = value.y; rz = value.z; rw = value.w; }
			}

			[JsonIgnore]
			public ReSekaiLens Lens
			{
				get => new ReSekaiLens { Blur = blur, Focus = focus, Distance = focusDistance };
				set { blur = value.Blur; focus = value.Focus; focusDistance = value.Distance; }
			}

			public CameraKeyframe Clone() => (CameraKeyframe)MemberwiseClone();

			public void CopyPoseFrom(CameraKeyframe other)
			{
				px = other.px; py = other.py; pz = other.pz;
				rx = other.rx; ry = other.ry; rz = other.rz; rw = other.rw;
				fov = other.fov;
				roll = other.roll;
				lockOnCharIndex = other.lockOnCharIndex;
				Lens = other.Lens;
			}
		}

		[Serializable]
		public class ReplayPresetFile
		{
			/// <summary>The virtual live or song (ContentId; the field names stay as SekaiVL's file format has them).</summary>
			public int virtualLiveId;
			public string virtualLiveName;
			public List<CameraKeyframe> keyframes = new List<CameraKeyframe>();
		}

		public class ChapterInfo
		{
			public int stateIndex;
			public string label;
			public long startMs;
			public long endMs;
			public bool isWaitOrFinal;
		}

		private readonly List<List<CameraKeyframe>> undoStack = new List<List<CameraKeyframe>>();
		private readonly List<List<CameraKeyframe>> redoStack = new List<List<CameraKeyframe>>();
		private bool dragging;

		public List<CameraKeyframe> Keyframes { get; } = new List<CameraKeyframe>();
		public List<ChapterInfo> Chapters { get; } = new List<ChapterInfo>();
		public bool PathPlaybackEnabled { get; set; }
		/// <summary>Goes up on every change of the keyframes.</summary>
		public int Revision { get; private set; }
		public bool CanUndo => undoStack.Count > 0;
		public bool CanRedo => redoStack.Count > 0;

		/// <summary>The content's chapters, made by the app (SekaiVL: one per setlist state, SekaiMV: the whole song).</summary>
		public void SetChapters(IEnumerable<ChapterInfo> chapters)
		{
			Chapters.Clear();
			Chapters.AddRange(chapters);
		}

		public long GetFirstMainContentStartMs()
		{
			var firstMain = Chapters.FirstOrDefault(c => !c.isWaitOrFinal);
			return firstMain != null ? firstMain.startMs : 0L;
		}

		public long GetLastMainContentEndMs()
		{
			var lastMain = Chapters.LastOrDefault(c => !c.isWaitOrFinal);
			return lastMain != null ? lastMain.endMs : (Chapters.Count > 0 ? Chapters[Chapters.Count - 1].endMs : 0L);
		}

		public ChapterInfo GetChapterAt(long timeMs)
		{
			ChapterInfo match = null;
			for (int i = 0; i < Chapters.Count; i++)
			{
				if (timeMs >= Chapters[i].startMs) match = Chapters[i];
			}
			return match;
		}

		// ------------------------------------------------------------------ editing

		/// <summary>Snapshot for undo. Every public edit calls it; a drag calls it once at the start.</summary>
		private void RecordUndo()
		{
			undoStack.Add(CloneKeys(Keyframes));
			if (undoStack.Count > MaxUndo) undoStack.RemoveAt(0);
			redoStack.Clear();
		}

		private void Changed()
		{
			SortKeyframes();
			Revision++;
		}

		private static List<CameraKeyframe> CloneKeys(List<CameraKeyframe> source) => source.Select(k => k.Clone()).ToList();

		public bool Undo() => Swap(undoStack, redoStack);

		public bool Redo() => Swap(redoStack, undoStack);

		private bool Swap(List<List<CameraKeyframe>> from, List<List<CameraKeyframe>> to)
		{
			if (from.Count == 0 || dragging) return false;
			to.Add(CloneKeys(Keyframes));
			List<CameraKeyframe> restored = from[from.Count - 1];
			from.RemoveAt(from.Count - 1);
			Keyframes.Clear();
			Keyframes.AddRange(restored);
			Changed();
			return true;
		}

		public CameraKeyframe FindAt(long timeMs)
		{
			for (int i = 0; i < Keyframes.Count; i++)
			{
				if (Math.Abs(Keyframes[i].timeMs - timeMs) <= SameKeyframeMs) return Keyframes[i];
			}
			return null;
		}

		/// <summary>Adds a keyframe, or updates the pose of the one already on this frame (keeping how it is reached).</summary>
		public CameraKeyframe AddOrUpdateKeyframe(long timeMs, Vector3 pos, Quaternion rot, float fov, float roll, int lockOnIdx, ReSekaiLens lens)
		{
			RecordUndo();
			CameraKeyframe kf = FindAt(timeMs);
			if (kf == null)
			{
				kf = new CameraKeyframe { timeMs = timeMs };
				Keyframes.Add(kf);
			}
			kf.Position = pos;
			kf.Rotation = rot;
			kf.fov = fov;
			kf.roll = roll;
			kf.lockOnCharIndex = lockOnIdx;
			kf.Lens = lens;
			Changed();
			return kf;
		}

		public void RemoveKeyframeAt(int index)
		{
			if (index < 0 || index >= Keyframes.Count) return;
			RecordUndo();
			Keyframes.RemoveAt(index);
			Changed();
		}

		public void RemoveKeyframe(CameraKeyframe kf) => RemoveKeyframeAt(Keyframes.IndexOf(kf));

		/// <summary>Replaces every keyframe in one undoable step. The list must be sorted, one keyframe per frame.</summary>
		public void ReplaceKeyframes(IEnumerable<CameraKeyframe> keys)
		{
			RecordUndo();
			Keyframes.Clear();
			Keyframes.AddRange(keys);
			Changed();
		}

		public void ClearKeyframes()
		{
			if (Keyframes.Count == 0) return;
			RecordUndo();
			Keyframes.Clear();
			Changed();
		}

		public void SetEase(CameraKeyframe kf, KeyEase ease)
		{
			if (kf == null || kf.ease == ease || !Keyframes.Contains(kf)) return;
			RecordUndo();
			kf.ease = ease;
			Changed();
		}

		public void SetLockOn(CameraKeyframe kf, int lockOnIdx)
		{
			if (kf == null || kf.lockOnCharIndex == lockOnIdx || !Keyframes.Contains(kf)) return;
			RecordUndo();
			kf.lockOnCharIndex = lockOnIdx;
			Changed();
		}

		/// <summary>False when another keyframe already sits on that frame.</summary>
		public bool MoveKeyframe(CameraKeyframe kf, long timeMs)
		{
			if (kf == null || !Keyframes.Contains(kf) || kf.timeMs == timeMs) return false;
			if (Keyframes.Any(k => k != kf && Math.Abs(k.timeMs - timeMs) <= SameKeyframeMs)) return false;
			if (!dragging) RecordUndo();
			kf.timeMs = timeMs;
			Changed();
			return true;
		}

		/// <summary>A drag is one undo step however many moves it makes.</summary>
		public void BeginDrag()
		{
			if (dragging) return;
			RecordUndo();
			dragging = true;
		}

		public void EndDrag()
		{
			dragging = false;
		}

		private void SortKeyframes() => Keyframes.Sort((a, b) => a.timeMs.CompareTo(b.timeMs));

		// ------------------------------------------------------------------ evaluation

		/// <summary>The components that are interpolated, as one vector.</summary>
		private struct Pose
		{
			public Vector3 P;
			public Vector4 Q;
			public float Fov;
			public float Roll;
			public float Blur;

			public static Pose operator +(Pose a, Pose b) => new Pose { P = a.P + b.P, Q = a.Q + b.Q, Fov = a.Fov + b.Fov, Roll = a.Roll + b.Roll, Blur = a.Blur + b.Blur };
			public static Pose operator -(Pose a, Pose b) => new Pose { P = a.P - b.P, Q = a.Q - b.Q, Fov = a.Fov - b.Fov, Roll = a.Roll - b.Roll, Blur = a.Blur - b.Blur };
			public static Pose operator *(Pose a, float s) => new Pose { P = a.P * s, Q = a.Q * s, Fov = a.Fov * s, Roll = a.Roll * s, Blur = a.Blur * s };
		}

		/// <summary>Quaternion put on the same hemisphere as the reference, so blending takes the short way.</summary>
		private static Pose PoseOf(CameraKeyframe k, Vector4 reference)
		{
			Quaternion r = k.Rotation;
			var q = new Vector4(r.x, r.y, r.z, r.w);
			if (Vector4.Dot(q, reference) < 0f) q = -q;
			return new Pose { P = k.Position, Q = q, Fov = k.fov, Roll = k.roll, Blur = k.blur };
		}

		private static Pose PoseOf(CameraKeyframe k)
		{
			Quaternion r = k.Rotation;
			return PoseOf(k, new Vector4(r.x, r.y, r.z, r.w));
		}

		public bool Evaluate(double timeMs, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out ReSekaiLensPull lens)
		{
			int n = Keyframes.Count;
			if (n == 0)
			{
				pos = Vector3.zero;
				rot = Quaternion.identity;
				fov = 50f;
				roll = 0f;
				lockOnIdx = -1;
				lens = default;
				return false;
			}
			// Keyframe times are whole milliseconds and the clock is not: pick the segment on the millisecond grid,
			// so a keyframe (a cut above all) placed on this frame shows on this frame.
			double grid = Math.Round(timeMs);
			if (n == 1 || grid <= Keyframes[0].timeMs) return Hold(Keyframes[0], out pos, out rot, out fov, out roll, out lockOnIdx, out lens);
			if (grid >= Keyframes[n - 1].timeMs) return Hold(Keyframes[n - 1], out pos, out rot, out fov, out roll, out lockOnIdx, out lens);

			int a = 0;
			while (a < n - 2 && grid >= Keyframes[a + 1].timeMs) a++;
			int b = a + 1;
			CameraKeyframe ka = Keyframes[a], kb = Keyframes[b];
			if (kb.ease == KeyEase.Cut) return Hold(ka, out pos, out rot, out fov, out roll, out lockOnIdx, out lens);

			double span = Math.Max(1.0, kb.timeMs - ka.timeMs);
			float u = Mathf.Clamp01((float)((timeMs - ka.timeMs) / span));
			Pose pa = PoseOf(ka);
			Pose pb = PoseOf(kb, pa.Q);
			Pose result;
			if (kb.ease == KeyEase.Smooth)
			{
				// Cubic Hermite; tangents in "per segment" units.
				Pose ma = StartVelocity(a, pa, pb, span) * (float)span;
				Pose mb = EndVelocity(b, pa, pb, span) * (float)span;
				float u2 = u * u, u3 = u2 * u;
				float h00 = 2f * u3 - 3f * u2 + 1f, h10 = u3 - 2f * u2 + u, h01 = -2f * u3 + 3f * u2, h11 = u3 - u2;
				result = pa * h00 + ma * h10 + pb * h01 + mb * h11;
				float len = result.Q.magnitude;
				rot = len > 1e-5f ? new Quaternion(result.Q.x / len, result.Q.y / len, result.Q.z / len, result.Q.w / len) : ka.Rotation;
			}
			else
			{
				float w = kb.ease == KeyEase.Ease ? u * u * (3f - 2f * u) : u;
				result = pa + (pb - pa) * w;
				rot = Quaternion.Slerp(ka.Rotation, kb.Rotation, w);
			}
			pos = result.P;
			fov = Mathf.Clamp(result.Fov, 10f, 110f);
			roll = result.Roll;
			lockOnIdx = ka.lockOnCharIndex;
			ReSekaiLens from = ka.Lens;
			from.Blur = Mathf.Clamp01(result.Blur);
			lens = new ReSekaiLensPull { From = from, To = kb.Lens, Weight = kb.ease == KeyEase.Linear ? u : u * u * (3f - 2f * u) };
			return true;
		}

		/// <summary>
		/// Speed leaving keyframe a towards b, per millisecond. A smooth neighbour segment shares a Catmull-Rom tangent,
		/// a linear one hands over its speed, an eased one arrives at rest; after a cut (or at the start) the shot
		/// starts at the speed of the straight line to b.
		/// </summary>
		private Pose StartVelocity(int a, Pose pa, Pose pb, double span)
		{
			CameraKeyframe ka = Keyframes[a];
			if (a > 0)
			{
				CameraKeyframe kp = Keyframes[a - 1];
				Pose pp = PoseOf(kp, pa.Q);
				switch (ka.ease)
				{
					case KeyEase.Smooth: return (pb - pp) * (float)(1.0 / Math.Max(1.0, Keyframes[a + 1].timeMs - kp.timeMs));
					case KeyEase.Linear: return (pa - pp) * (float)(1.0 / Math.Max(1.0, ka.timeMs - kp.timeMs));
					case KeyEase.Ease: return default;
				}
			}
			return (pb - pa) * (float)(1.0 / span);
		}

		/// <summary>Speed arriving at keyframe b from a, per millisecond (mirror of <see cref="StartVelocity"/>).</summary>
		private Pose EndVelocity(int b, Pose pa, Pose pb, double span)
		{
			if (b < Keyframes.Count - 1)
			{
				CameraKeyframe kn = Keyframes[b + 1];
				Pose pn = PoseOf(kn, pb.Q);
				switch (kn.ease)
				{
					case KeyEase.Smooth: return (pn - pa) * (float)(1.0 / Math.Max(1.0, kn.timeMs - Keyframes[b - 1].timeMs));
					case KeyEase.Linear: return (pn - pb) * (float)(1.0 / Math.Max(1.0, kn.timeMs - Keyframes[b].timeMs));
					case KeyEase.Ease: return default;
				}
			}
			return (pb - pa) * (float)(1.0 / span);
		}

		private static bool Hold(CameraKeyframe k, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out ReSekaiLensPull lens)
		{
			pos = k.Position;
			rot = k.Rotation;
			fov = k.fov;
			roll = k.roll;
			lockOnIdx = k.lockOnCharIndex;
			lens = new ReSekaiLensPull(k.Lens);
			return true;
		}

		// ------------------------------------------------------------------ files

		public static string ReplayDirectory
		{
			get
			{
				string dir = ReSekai.ReSekaiPaths.Replays;
				Directory.CreateDirectory(dir);
				return dir;
			}
		}

		/// <summary>vl_ / mv_: the app's code.</summary>
		private static string FilePrefix => ReSekaiApp.Current.Code.ToLowerInvariant();

		public static string GetReplayFilePath(int virtualLiveId) => Path.Combine(ReplayDirectory, $"{FilePrefix}_{virtualLiveId}.json");

		public static string GetSchemeDirectory(int virtualLiveId) => Path.Combine(ReplayDirectory, $"{FilePrefix}_{virtualLiveId}_schemes");

		/// <summary>The working set, saved after every edit.</summary>
		public string SaveToDisk(int virtualLiveId, string virtualLiveName)
		{
			string path = GetReplayFilePath(virtualLiveId);
			WriteFile(path, virtualLiveId, virtualLiveName, Keyframes);
			return path;
		}

		public bool LoadFromDisk(int virtualLiveId)
		{
			List<CameraKeyframe> loaded = ReadFile(GetReplayFilePath(virtualLiveId));
			if (loaded == null) return false;
			Keyframes.Clear();
			Keyframes.AddRange(loaded);
			undoStack.Clear();
			redoStack.Clear();
			Changed();
			return true;
		}

		/// <summary>Written through a temp file so a crash never leaves a broken file behind.</summary>
		private static void WriteFile(string path, int virtualLiveId, string virtualLiveName, List<CameraKeyframe> keys)
		{
			var preset = new ReplayPresetFile
			{
				virtualLiveId = virtualLiveId,
				virtualLiveName = virtualLiveName ?? string.Empty,
				keyframes = keys
			};
			string temp = path + ".tmp";
			File.WriteAllText(temp, JsonConvert.SerializeObject(preset, Formatting.Indented));
			if (File.Exists(path)) File.Delete(path);
			File.Move(temp, path);
		}

		private static List<CameraKeyframe> ReadFile(string path)
		{
			if (!File.Exists(path)) return null;
			var preset = JsonConvert.DeserializeObject<ReplayPresetFile>(File.ReadAllText(path));
			if (preset?.keyframes == null) return null;
			var keys = preset.keyframes.Where(k => k != null).ToList();
			keys.Sort((x, y) => x.timeMs.CompareTo(y.timeMs));
			return keys;
		}

		/// <summary>A name that is also a valid file name on Windows and Android; empty when nothing is left.</summary>
		public static string CleanSchemeName(string name)
		{
			if (string.IsNullOrWhiteSpace(name)) return string.Empty;
			char[] invalid = Path.GetInvalidFileNameChars().Concat(new[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|' }).ToArray();
			string cleaned = new string(name.Trim().Select(ch => invalid.Contains(ch) || char.IsControl(ch) ? '_' : ch).ToArray()).Trim('.', ' ');
			return cleaned.Length > 40 ? cleaned.Substring(0, 40) : cleaned;
		}

		/// <summary>Saved schemes of this live, newest first.</summary>
		public static List<string> ListSchemes(int virtualLiveId)
		{
			string dir = GetSchemeDirectory(virtualLiveId);
			if (!Directory.Exists(dir)) return new List<string>();
			return new DirectoryInfo(dir).GetFiles("*.json")
				.OrderByDescending(f => f.LastWriteTimeUtc)
				.Select(f => Path.GetFileNameWithoutExtension(f.Name))
				.ToList();
		}

		public string SaveScheme(int virtualLiveId, string virtualLiveName, string name)
		{
			string clean = CleanSchemeName(name);
			if (clean.Length == 0) throw new ArgumentException("方案名不能为空");
			string dir = GetSchemeDirectory(virtualLiveId);
			Directory.CreateDirectory(dir);
			string path = Path.Combine(dir, clean + ".json");
			WriteFile(path, virtualLiveId, virtualLiveName, Keyframes);
			return path;
		}

		/// <summary>Replaces the working keyframes (undoable).</summary>
		public void LoadScheme(int virtualLiveId, string name)
		{
			List<CameraKeyframe> loaded = ReadFile(Path.Combine(GetSchemeDirectory(virtualLiveId), CleanSchemeName(name) + ".json"));
			if (loaded == null) throw new FileNotFoundException("方案文件不见了或已损坏");
			RecordUndo();
			Keyframes.Clear();
			Keyframes.AddRange(loaded);
			Changed();
		}

		public static void DeleteScheme(int virtualLiveId, string name)
		{
			string path = Path.Combine(GetSchemeDirectory(virtualLiveId), CleanSchemeName(name) + ".json");
			if (File.Exists(path)) File.Delete(path);
		}
	}
}
