using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine.LowLevel;

namespace ReSekai
{
	/// <summary>
	/// Where the main thread's frame goes, in release players too (they have no profiler markers): while it runs, a time
	/// stamp sits between every step of Unity's player loop, and each step gets the time to the next stamp. A step that
	/// waits for jobs (skinning, cloth) is charged with the wait. For the remote control's perf tool.
	/// </summary>
	public static class ReSekaiLoopTimer
	{
		private struct Stamp { }

		private static PlayerLoopSystem original;
		private static bool running;
		private static string[] names;
		private static double[] sums;
		private static long last;
		private static int lastIndex = -1;
		private static int frames;

		public static bool Running => running;

		public static void Begin()
		{
			if (running) return;
			original = PlayerLoop.GetCurrentPlayerLoop();
			PlayerLoopSystem root = original;
			var labels = new List<string>();
			var phases = new PlayerLoopSystem[root.subSystemList?.Length ?? 0];
			for (int i = 0; i < phases.Length; i++)
			{
				PlayerLoopSystem phase = root.subSystemList[i];
				string phaseName = phase.type != null ? phase.type.Name : "phase" + i;
				var steps = new List<PlayerLoopSystem>();
				PlayerLoopSystem[] inner = phase.subSystemList ?? new PlayerLoopSystem[0];
				steps.Add(Mark(labels.Count));
				labels.Add(inner.Length > 0 ? Label(phaseName, inner[0]) : phaseName);
				for (int j = 0; j < inner.Length; j++)
				{
					steps.Add(inner[j]);
					steps.Add(Mark(labels.Count));
					// What runs from this stamp on: the next step, or the gap to the next phase.
					labels.Add(j + 1 < inner.Length ? Label(phaseName, inner[j + 1]) : "(" + phaseName + " → next)");
				}
				phase.subSystemList = steps.ToArray();
				phases[i] = phase;
			}
			root.subSystemList = phases;
			names = labels.ToArray();
			sums = new double[names.Length];
			lastIndex = -1;
			frames = 0;
			running = true;
			PlayerLoop.SetPlayerLoop(root);
		}

		/// <summary>Stops and gives the average milliseconds per frame of each step, largest first.</summary>
		public static List<KeyValuePair<string, double>> End()
		{
			var result = new List<KeyValuePair<string, double>>();
			if (!running) return result;
			running = false;
			PlayerLoop.SetPlayerLoop(original);
			int n = System.Math.Max(1, frames);
			for (int i = 0; i < names.Length; i++)
			{
				result.Add(new KeyValuePair<string, double>(names[i], sums[i] / n));
			}
			result.Sort((a, b) => b.Value.CompareTo(a.Value));
			return result;
		}

		private static string Label(string phase, PlayerLoopSystem step) => phase + "." + (step.type != null ? step.type.Name : "?");

		private static PlayerLoopSystem Mark(int index)
		{
			return new PlayerLoopSystem { type = typeof(Stamp), updateDelegate = () => OnStamp(index) };
		}

		private static void OnStamp(int index)
		{
			long now = Stopwatch.GetTimestamp();
			if (lastIndex >= 0 && running)
			{
				sums[lastIndex] += (now - last) * 1000.0 / Stopwatch.Frequency;
			}
			if (index == 0) frames++;
			last = now;
			lastIndex = index;
		}
	}
}
