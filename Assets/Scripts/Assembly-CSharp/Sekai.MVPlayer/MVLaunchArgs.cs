using System;
using System.Linq;
using ReSekai;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Opening SekaiMV on one song from another app (SekaiSL's 看 MV): <c>-music &lt;musicId&gt; [-vocal &lt;musicVocalId&gt;]</c>
	/// in the Android intent's "unity" extra (the channel -remote uses; the Windows command line works the same way).
	/// A cold start plays it once the list is synced. When SekaiMV already runs, the caller starts it again without
	/// clearing the task (a cleared Unity task kills its own new activity): the activity is single-task, so the new
	/// intent arrives through onNewIntent and is read when the app comes back to the front. An MV that is playing goes
	/// back to the list first; a recording is not interrupted.
	/// </summary>
	public static class MVLaunchArgs
	{
		private static int? music;
		private static int? vocal;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Read()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			ReadIntent();
#else
			Take(Environment.GetCommandLineArgs());
#endif
			var host = new GameObject("MVLaunchArgs") { hideFlags = HideFlags.HideAndDontSave };
			UnityEngine.Object.DontDestroyOnLoad(host);
			host.AddComponent<Watcher>();
		}

		/// <summary>Takes -music/-vocal from the arguments; true when a song was asked for.</summary>
		private static bool Take(string[] args)
		{
			int? asked = IntAfter(args, "-music");
			if (!asked.HasValue) return false;
			music = asked;
			vocal = IntAfter(args, "-vocal");
			Debug.Log($"[MVLaunchArgs] asked for music {music} vocal {vocal?.ToString() ?? "default"}");
			return true;
		}

		/// <summary>Plays the asked song from the ready list. A vocal the song does not have becomes its default one.</summary>
		private static void PlayFrom(MVBootDashboard dashboard)
		{
			int id = music.Value;
			int? wanted = vocal;
			music = null;
			vocal = null;
			string error = dashboard.RemotePlay(id, wanted, null, null, null);
			if (error != null && wanted.HasValue && dashboard.HasMusic(id)) error = dashboard.RemotePlay(id, null, null, null, null);
			if (error != null && dashboard.IsHiddenSpoiler(id)) dashboard.ShowNotice(error);
			else if (error != null) dashboard.ShowNotice(dashboard.HasMusic(id) ? $"无法打开编号为 {id} 的歌曲：{error}" : $"编号为 {id} 的歌曲没有 3D MV（或当前数据中尚未收录）");
		}

		private static int? IntAfter(string[] args, string name)
		{
			int i = Array.IndexOf(args, name);
			return i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int value) && value > 0 ? value : (int?)null;
		}

		/// <summary>Reads the activity's current intent and removes -music/-vocal from it, so a later return does not replay it.</summary>
		private static void ReadIntent()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			try
			{
				using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
				using (var intent = activity.Call<AndroidJavaObject>("getIntent"))
				{
					string extra = intent?.Call<string>("getStringExtra", "unity");
					if (string.IsNullOrEmpty(extra)) return;
					string[] args = extra.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					if (!Take(args)) return;
					string[] rest = args.Where((a, i) => a != "-music" && a != "-vocal" && (i == 0 || (args[i - 1] != "-music" && args[i - 1] != "-vocal"))).ToArray();
					using (intent.Call<AndroidJavaObject>("putExtra", "unity", string.Join(" ", rest))) { }
				}
			}
			catch (Exception e)
			{
				Debug.LogWarning("[MVLaunchArgs] intent: " + e.Message);
			}
#endif
		}

		private sealed class Watcher : MonoBehaviour
		{
			private float nextCheck;

			private void OnApplicationPause(bool paused)
			{
				if (!paused) ReadIntent();
			}

			private void Update()
			{
				if (!music.HasValue || Time.unscaledTime < nextCheck) return;
				nextCheck = Time.unscaledTime + 0.25f;
				MVBootDashboard dashboard = FindObjectOfType<MVBootDashboard>();
				if (dashboard != null)
				{
					if (dashboard.IsReady && !dashboard.IsBusy) PlayFrom(dashboard);
					return;
				}
				// Loading, the costume screen or leaving: asked again once the list is back.
				MVPlayerController player = FindObjectOfType<MVPlayerController>();
				if (player == null || player.Phase != ReSekaiPlayerPhase.Ready) return;
				if (player.IsRecorderBusy)
				{
					FindObjectOfType<ReSekaiPlayerHud>()?.Toast($"正在录制，未打开编号为 {music} 的歌曲");
					music = null;
					vocal = null;
					return;
				}
				// The song is played from the panel, also after an MV the game's own screens started.
				player.ReturnToPanel();
			}
		}
	}
}
