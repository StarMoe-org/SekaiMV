using System;
using System.Collections.Generic;
using Sekai.Core;
using Sekai.Core.Live;
using Sekai.Live.Model;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Live
{
	public class TimelineNode : NodeBase
	{
		private static class TimelineNameDefine
		{
			public const string Stage = "Stage";

			public const string Character = "Character";

			public const string Camera = "Camera";

			public const string Light = "Light";

			public const string Effect = "Effect";

			public const string Penlight = "Penlight";

			public static readonly string[] Names = new string[6] { "Stage", "Character", "Camera", "Light", "Effect", "Penlight" };

			public static string GetTimelineName(string name)
			{
				return name + "Timeline";
			}
		}

		private global::UnityEngine.Playables.PlayableDirector[] _nodeDirectors;

		private LiveEffectTimelineManager _liveEffectTimelineManager;

		public global::UnityEngine.Transform EffectRoot;

		private double _maxTimelineDuration;

		public override string NodeName { get; } = "Timeline";

		protected override global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> TimelineBindingObject { get; set; }

		public double TimelineDuration => _maxTimelineDuration;

		public override void Initialize(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> timelineBindingObj, global::UnityEngine.Transform root)
		{
			base.Initialize(timelineBindingObj, root);
			_nodeDirectors = new global::UnityEngine.Playables.PlayableDirector[TimelineNameDefine.Names.Length];
			string[] names = TimelineNameDefine.Names;
			if (names.Length < 1)
			{
				return;
			}
			long num = 4L;
			while (true)
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(TimelineNameDefine.GetTimelineName(names[(nint)(num + -4L)]));
				gameObject.transform.SetParent(Transform);
				global::UnityEngine.Playables.PlayableDirector[] nodeDirectors = _nodeDirectors;
				global::UnityEngine.Playables.PlayableDirector playableDirector = gameObject.gameObject.AddComponent<global::UnityEngine.Playables.PlayableDirector>();
				if (nodeDirectors == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (playableDirector is not null)
				{
					object obj = playableDirector;
					if (((!nodeDirectors.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				nodeDirectors[(nint)(num + -4L)] = playableDirector;
				if (num + -3L >= names.Length)
				{
					break;
				}
				num++;
			}
		}

		public override void OnLoad(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData)
		{
			string[] names = TimelineNameDefine.Names;
			int num = names.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (mvData is null)
					{
						throw new global::System.NullReferenceException();
					}
					string text = names[(nint)num3];
					global::UnityEngine.Timeline.TimelineAsset timelineAsset = global::Sekai.Core.MVDataLoader.LoadTimelineAsset(text, mvData.Id);
					_nodeDirectors[(nint)num3].playableAsset = timelineAsset;
					if (text == "Effect")
					{
						_liveEffectTimelineManager = _nodeDirectors[(nint)num3].gameObject.AddComponent<LiveEffectTimelineManager>();
						_liveEffectTimelineManager.Setup(runtimeMvData.isCutIn, runtimeMvData.cutInOrder);
					}
					if (_maxTimelineDuration < timelineAsset.duration)
					{
						_maxTimelineDuration = timelineAsset.duration;
					}
					foreach (global::UnityEngine.Playables.PlayableBinding output in timelineAsset.outputs)
					{
						TimelineBindingObject[output.streamName] = GetBindingObject(Transform, text);
					}
					num = names.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.Live.Model.MusicVideoTimelineModel timelineModel = new global::Sekai.Live.Model.MusicVideoTimelineModel(_nodeDirectors);
			global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
			if (!runtimeMvData.isCutIn)
			{
				instance.RegisterMainTimelineModel(timelineModel);
			}
			else
			{
				instance.RegisterCutInTimelineModel(timelineModel, runtimeMvData.cutInOrder);
			}
		}

		private UnityEngine.Object GetBindingObject(global::UnityEngine.Transform root, string timelineName)
		{
			return ((timelineName == "Effect") ? ((!(EffectRoot == null)) ? EffectRoot : root) : root).gameObject;
		}

		public void BindTimeline()
		{
			global::UnityEngine.Playables.PlayableDirector[] nodeDirectors = _nodeDirectors;
			if (nodeDirectors.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = nodeDirectors[(nint)num];
				foreach (global::UnityEngine.Playables.PlayableBinding output in (playableDirector.playableAsset as global::UnityEngine.Timeline.TimelineAsset).outputs)
				{
					playableDirector.SetGenericBinding(value: TimelineBindingObject[output.streamName], key: output.sourceObject);
				}
				playableDirector.time = 0.0;
				playableDirector.Evaluate();
				if (num2 + 1 >= nodeDirectors.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void OnSetNodeActive(bool active)
		{
			EffectRoot.gameObject.SetActive(active);
			_liveEffectTimelineManager.SetTimelineActive(active);
		}

		public void OnMusicStart(float time)
		{
			global::UnityEngine.Playables.PlayableDirector[] nodeDirectors = _nodeDirectors;
			if (nodeDirectors.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = nodeDirectors[(nint)num];
				playableDirector.time = time;
				playableDirector.Play();
				if (num2 + 1 >= nodeDirectors.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void OnRetry()
		{
			global::UnityEngine.Playables.PlayableDirector[] nodeDirectors = _nodeDirectors;
			if (nodeDirectors.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Playables.PlayableAsset playableAsset = nodeDirectors[(nint)num].playableAsset;
				global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null || !(playableAsset is global::UnityEngine.Timeline.TimelineAsset)) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
				if (!(timelineAsset == null))
				{
					foreach (global::UnityEngine.Timeline.TrackAsset outputTrack in timelineAsset.GetOutputTracks())
					{
						if (outputTrack is global::Sekai.Core.Live.IRetryHandleTrack retryHandleTrack)
						{
							retryHandleTrack.OnRetry();
						}
					}
				}
				if (num2 + 1 >= nodeDirectors.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void OnPause(float time)
		{
			global::UnityEngine.Playables.PlayableDirector[] nodeDirectors = _nodeDirectors;
			if (nodeDirectors.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = nodeDirectors[(nint)num];
				playableDirector.Pause();
				playableDirector.time = time;
				if (num2 + 1 >= nodeDirectors.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void OnResume(float time)
		{
			global::UnityEngine.Playables.PlayableDirector[] nodeDirectors = _nodeDirectors;
			if (nodeDirectors.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = nodeDirectors[(nint)num];
				// ReSekai: a timeline shorter than the song (MV 540's characters: 102.65 s of 103.14 s) stops at its end and
				// drops its graph, and Resume() does not start it again: after a seek back (replay, the recorder's second
				// pass) its objects kept their last pose. Started again, as at music start, when the time is inside it.
				if (playableDirector.playableGraph.IsValid()) playableDirector.Resume();
				else if (time < playableDirector.duration) playableDirector.Play();
				playableDirector.time = time;
				if (num2 + 1 >= nodeDirectors.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
