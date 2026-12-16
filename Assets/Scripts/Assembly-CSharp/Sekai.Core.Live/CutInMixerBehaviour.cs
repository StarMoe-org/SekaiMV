using System;
using System.Linq;
using Sekai.Core.Live.Component;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class CutInMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private int _currentClipIndexForUpdate;

		private int _currentClipIndexForCutInSwitch;

		private CutInClip[] _cutInClips;

		private global::Sekai.Core.Live.Component.CutInController _cutInController;

		private const int DISABLE_CLIPINDEX = -1;

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public void Setup(global::Sekai.Core.Live.Component.CutInController controller)
		{
			_cutInController = controller;
			_currentClipIndexForUpdate = -1;
			_currentClipIndexForCutInSwitch = -1;
			_cutInClips = Clips.Select((global::UnityEngine.Timeline.TimelineClip x) => x.asset).OfType<CutInClip>().ToArray();
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			double time = Director.time;
			if (global::Sekai.MVPlayer.MVPlayerController.HoldsCutIns)
			{
				// SekaiMV: no shot at this time (a running one ends), and no fade into one.
				SwitchCutIn(double.NegativeInfinity);
				global::Sekai.Scripts.Live.CutIn.CutInTransition.Instance.Transition = 0f;
				return;
			}
			SwitchCutIn(time);
			TransitionCutIn(time);
		}

		private void SwitchCutIn(double time)
		{
			int currentClipIndex = GetCurrentClipIndex((CutInClip cutInClip) =>
			{
				double num = time;
				double start = cutInClip.Start;
				return start <= num && ((start + cutInClip.Duration >= num) ? true : false);
			});
			int currentClipIndexForCutInSwitch = _currentClipIndexForCutInSwitch;
			if (currentClipIndex != -1)
			{
				if (currentClipIndexForCutInSwitch != currentClipIndex)
				{
					if (currentClipIndexForCutInSwitch != -1)
					{
						_cutInController.EndCutIn(time);
						_currentClipIndexForCutInSwitch = -1;
					}
					CutInClip clip = _cutInClips[currentClipIndex];
					if (CutInFlags.IsCutInActive(clip))
					{
						_cutInController.BeginCutIn(clip, time);
						_currentClipIndexForCutInSwitch = currentClipIndex;
					}
				}
			}
			else if (currentClipIndexForCutInSwitch != -1)
			{
				global::Sekai.Core.Live.Component.CutInController cutInController = _cutInController;
				_currentClipIndexForCutInSwitch = -1;
				cutInController.EndCutIn(time);
			}
		}

		private void TransitionCutIn(double time)
		{
			double time2 = time;
			int cutInOffScreenSimulateIndex = GetCutInOffScreenSimulateIndex(time);
			if (cutInOffScreenSimulateIndex != -1)
			{
				_cutInController.OnSuppressSpringBoneUpdate(global::Sekai.Core.Live.Component.CutInController.PlayerType.CutIn, offscreenSimulate: true, cutInOffScreenSimulateIndex);
			}
			if (GetMainOffScreenSimulateIndex(time2) != -1)
			{
				_cutInController.OnSuppressSpringBoneUpdate(global::Sekai.Core.Live.Component.CutInController.PlayerType.Main, offscreenSimulate: true);
			}
			int currentClipIndex = GetCurrentClipIndex((CutInClip cutInClip) =>
			{
				float entryTransitionInDuration = cutInClip.EntryTransitionInDuration;
				double start = cutInClip.Start;
				double num = time2;
				return start - (double)entryTransitionInDuration <= num && ((start + cutInClip.Duration + (double)cutInClip.ExitTransitionOutDuration >= num) ? true : false);
			});
			if (currentClipIndex != -1)
			{
				CutInClip clip = _cutInClips[currentClipIndex];
				if (CutInFlags.IsCutInActive(clip))
				{
					_cutInController.OnUpdateCutIn(time2, clip);
				}
			}
		}

		private int GetCurrentClipIndex(global::System.Func<global::Sekai.Core.Live.CutInClip, bool> contains)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = 0;
			long num2 = 0L;
			double num3 = 0.0;
			int result = -1;
			while (num < array.Length)
			{
				UnityEngine.Object asset = array[(nint)num2].asset;
				CutInClip cutInClip = ((asset is null || !(asset is CutInClip)) ? null : (asset as CutInClip));
				if (!(cutInClip == null) && CutInFlags.IsCutInActive(cutInClip) && contains(cutInClip))
				{
					double start = cutInClip.Start;
					if (num3 < start)
					{
						num3 = start;
						result = num;
					}
				}
				array = Clips;
				num++;
				num2++;
			}
			return result;
		}

		private int GetCutInOffScreenSimulateIndex(double time)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num < array.Length)
				{
					UnityEngine.Object asset = array[(nint)num2].asset;
					CutInClip cutInClip = ((asset is null || !(asset is CutInClip)) ? null : (asset as CutInClip));
					if (!(cutInClip == null) && CutInFlags.IsCutInActive(cutInClip))
					{
						double start = cutInClip.Start;
						if (start >= time && start + -2.0 <= time)
						{
							break;
						}
					}
					array = Clips;
					num++;
					num2++;
					continue;
				}
				num = -1;
				break;
			}
			return num;
		}

		private int GetMainOffScreenSimulateIndex(double time)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num < array.Length)
				{
					UnityEngine.Object asset = array[(nint)num2].asset;
					CutInClip cutInClip = ((asset is null || !(asset is CutInClip)) ? null : (asset as CutInClip));
					if (!(cutInClip == null) && CutInFlags.IsCutInActive(cutInClip))
					{
						double end = cutInClip.End;
						if (end >= time && end + -2.0 <= time)
						{
							break;
						}
					}
					array = Clips;
					num++;
					num2++;
					continue;
				}
				num = -1;
				break;
			}
			return num;
		}
	}
}
