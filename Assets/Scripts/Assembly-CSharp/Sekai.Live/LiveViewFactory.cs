using System.Collections.Generic;
using CP;
using Sekai.Core.Live;
using UnityEngine;

namespace Sekai.Live
{
	public class LiveViewFactory
	{
		public static global::Sekai.Core.Live.LiveViewBase[] Create(global::Sekai.LiveBootDataBase bootData, global::UnityEngine.Transform root)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveViewBase> list = new global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveViewBase>();
			global::Sekai.LivePlayMode livePlayMode = bootData.LivePlayMode;
			string path;
			if ((uint)(livePlayMode + -1) > 5u)
			{
				path = "Live/View/FrontUIView";
			}
			else
			{
				switch (livePlayMode + -1)
				{
				case global::Sekai.LivePlayMode.CheerfulCarnival:
					break;
				case global::Sekai.LivePlayMode.MusicVideo:
					path = "Live/View/FrontCheerfulCarnivalUIView";
					goto IL_00dc;
				case global::Sekai.LivePlayMode.Challenge:
					path = "Live/View/FrontMusicVideoView";
					goto IL_00dc;
				default:
					path = "Live/View/FrontMultiUIView";
					goto IL_00dc;
				case global::Sekai.LivePlayMode.Multi:
				case global::Sekai.LivePlayMode.Tutorial:
					path = "Live/View/FrontUIView";
					goto IL_00dc;
				}
				path = "Live/View/FrontRankUIView";
			}
			IL_00dc:
			list.Add(LoadLiveView(path, root));
			// SekaiMV: a film has a view of its own (the game's Background2DView is not in this app).
			list.Add(bootData.MusicCategory == global::Sekai.MusicCategory.mv ? LoadLiveView("Live/View/Background3DView", root) : global::Sekai.MVPlayer.MVMovieView.Create(root));
			return list.ToArray();
		}

		private static void AddFrontMusicInfoDebugView(global::UnityEngine.Transform root, global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveViewBase> viewList)
		{
		}

		private static void AddPerformanceTestView(global::UnityEngine.Transform root, global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveViewBase> viewList)
		{
		}

		private static global::Sekai.Core.Live.LiveViewBase LoadLiveView(string path, global::UnityEngine.Transform root)
		{
			return global::CP.GameObjectUtility.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(path), root).GetComponent<global::Sekai.Core.Live.LiveViewBase>();
		}
	}
}
