using System;
using UnityEngine;
using G = global::ReSekai.ReSekaiGui;
using Look = global::ReSekai.ReSekaiGui.Look;

namespace ReSekai
{
	/// <summary>
	/// The 画面 drawer: what of the content is in the picture. Whose models are drawn (only for this show), the effects, the
	/// stickers, the content's blur (kept for the next ones, <see cref="ReSekaiPractice"/>), and where the app has them the
	/// audience and the stage fade. All of it holds for recordings and stills too. The top bar's button shows a dot while
	/// something is left out.
	/// </summary>
	public partial class ReSekaiPlayerHud
	{
		private static readonly string[] CastLabels = { "全部", "指定", "不显示" };
		private const int CastCellHint = 0x4E00;

		// As the last layout pass had them, so what a choice adds or drops shows from the next one.
		private ReSekaiPractice.CastView castLaidOut;
		private int castCountLaidOut;
		private bool castAwayLaidOut;
		/// <summary>The show began with its audience: only then is one switched off something left out.</summary>
		private bool? audienceAtStart;
		private Func<int, string> castName;
		private Func<int, bool> castPicked, castAway;

		private bool AudienceLeftOut
		{
			get
			{
				bool? shown = player.AudienceVisible;
				if (audienceAtStart == null) audienceAtStart = shown;
				return audienceAtStart == true && shown == false;
			}
		}

		private bool PictureChanged => practice.LeavesOut || AudienceLeftOut || (ReSekaiPlayerApp.HasStageFade && !player.FrontView.FadeEnabled);

		private void ResetPicture()
		{
			practice.SetCast(ReSekaiPractice.CastView.All);
			practice.EffectsShown = practice.StickersShown = practice.BlurShown = true;
			if (AudienceLeftOut) player.AudienceVisible = true;
			if (ReSekaiPlayerApp.HasStageFade) player.FrontView.FadeEnabled = true;
		}

		private void DrawPictureDrawer(float contentWidth)
		{
			DrawCastSection(contentWidth);
			GUILayout.Space(8f);
			G.LHeading("画面效果");
			bool effects = G.LSwitch("特效", practice.EffectsShown, "粒子与光斑", null, false, true);
			if (effects != practice.EffectsShown) practice.EffectsShown = effects;
			bool free = ReSekaiPlayerApp.HasOriginalCamera && !player.UseOriginalCamera;
			if (practice.HasStickers)
			{
				bool enabled = GUI.enabled;
				GUI.enabled = enabled && !free;
				bool stickers = G.LSwitch("贴纸与画框", practice.StickersShown, "仅原镜头下显示", null, true, true);
				GUI.enabled = enabled;
				if (stickers != practice.StickersShown) practice.StickersShown = stickers;
			}
			bool? audience = player.AudienceVisible;
			bool fade = ReSekaiPlayerApp.HasStageFade;
			// The free camera never has the content's own blur (it is made for its own shots): there it is about 虚化.
			bool blur = G.LSwitch("景深与模糊", practice.BlurShown, !ReSekaiPlayerApp.HasOriginalCamera ? null : free ? "自由镜头下仅影响虚化" : "景深、柔焦与动态模糊", null, true, audience.HasValue || fade);
			if (blur != practice.BlurShown) practice.BlurShown = blur;
			if (audience.HasValue)
			{
				bool wanted = G.LSwitch("观众席", audience.Value, null, null, true, fade);
				if (wanted != audience.Value) player.AudienceVisible = wanted;
			}
			if (fade) player.FrontView.FadeEnabled = G.LSwitch("转场淡入淡出", player.FrontView.FadeEnabled, null, null, true);
			GUILayout.Space(6f);
			bool was = GUI.enabled;
			GUI.enabled = was && PictureChanged;
			if (G.LButton("恢复默认")) ResetPicture();
			GUI.enabled = was;
		}

		private void DrawCastSection(float contentWidth)
		{
			if (castName == null)
			{
				castName = i => CastCellName(i);
				castPicked = i => practice.IsPicked(i);
				castAway = i => !OnStageNow(i);
			}
			if (Event.current.type == EventType.Layout)
			{
				castLaidOut = practice.Cast;
				castCountLaidOut = player.CharacterCount;
				castAwayLaidOut = false;
				if (castLaidOut == ReSekaiPractice.CastView.Picked)
				{
					for (int i = 0; i < castCountLaidOut && !castAwayLaidOut; i++) castAwayLaidOut = !OnStageNow(i);
				}
			}
			bool choosing = castLaidOut == ReSekaiPractice.CastView.Picked;
			int picked = 0;
			for (int i = 0; choosing && i < castCountLaidOut; i++) picked += practice.IsPicked(i) ? 1 : 0;
			G.LHeading("角色", choosing ? $"已选 {picked} / {castCountLaidOut}" : null);
			int view = G.LSegmented(CastLabels, (int)castLaidOut);
			if (view >= 0 && view != (int)castLaidOut) SetCastView((ReSekaiPractice.CastView)view);
			if (!choosing) return;
			if (castCountLaidOut == 0)
			{
				G.LCaption("当前无角色登场");
				return;
			}
			int cell = G.LCells(castCountLaidOut, contentWidth, CastCellHint, castName, castPicked, castAway);
			if (cell >= 0) practice.TogglePicked(cell);
			if (castAwayLaidOut) G.LCaption("浅色表示当前未登场");
		}

		/// <summary>
		/// 指定 starts with one performer picked, to be changed from there: the one the camera follows, else the first one on
		/// stage now. A choice made before is kept.
		/// </summary>
		private void SetCastView(ReSekaiPractice.CastView view)
		{
			int count = player.CharacterCount;
			bool any = false;
			for (int i = 0; i < count && !any; i++) any = practice.IsPicked(i);
			if (view == ReSekaiPractice.CastView.Picked && !any && count > 0)
			{
				int first = Followed;
				for (int i = 0; i < count && first < 0; i++) first = OnStageNow(i) ? i : -1;
				practice.SetCast(view, new[] { Mathf.Max(0, first) });
			}
			else practice.SetCast(view);
		}

		/// <summary>The whole name where the cell has room for it (a grid of three), else the given name.</summary>
		private string CastCellName(int index)
		{
			int id = player.CharacterDataIdOf(index);
			string whole = Crowd ? null : ReSekaiPractice.MemberName(id);
			if (whole != null && whole.Length <= 5) return whole;
			return ReSekaiStageMap.MemberName(id) ?? $"{index + 1} 号";
		}
	}
}
