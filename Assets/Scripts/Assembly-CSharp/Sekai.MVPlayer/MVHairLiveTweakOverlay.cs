using System;
using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Floating "移植发型设置" panel on the Costume Preview screen (<c>LiveCostumeSelect</c>):
	/// - Collapsed button sits cleanly at top-left next to the Back button (away from bottom-left 試着モード).
	/// - Expanded scrollable panel docks on the right half so the 3D character on the left remains 100% visible.
	/// - Combines dyeing / forehead shadow / skull fit / Acc stripping options (formerly Step 3 of HairPicker),
	///   v4 auto-fit diagnostic metrics, 60fps geometric &amp; regional live tweaks (including TipProtect &amp; Bang Y/Z),
	///   and collapsible advanced fit/color rebuild sliders.
	/// </summary>
	public sealed class MVHairLiveTweakOverlay : MonoBehaviour
	{
		private static readonly string[] ForeheadModeLabels = { "重烘焙新刘海", "仅清旧额头影", "保留原面部" };
		private static readonly string[] ForeheadModeValues =
		{
			MVHairSwapSpec.ForeheadRebake,
			MVHairSwapSpec.ForeheadClean,
			MVHairSwapSpec.ForeheadRaw
		};

		private static MVHairLiveTweakOverlay instance;

		private int slot = -1;
		private bool expanded;
		private bool showAdvanced;
		private Vector2 scroll;
		private string targetCharacterName = "目标角色";
		private MVHairSwapRuntime cachedRuntime;
		private MVHairSwapSpec working;
		private Action<MVHairSwapSpec, bool> onChangedCallback;
		private bool dirtyToSave;
		private float saveAtTime;
		private bool dirtyRebuild;
		private float rebuildAtTime;

		public static void Attach(int costumeSlot)
		{
			Detach();
			if (costumeSlot < 0) return;
			var go = new GameObject("MVHairLiveTweakOverlay");
			DontDestroyOnLoad(go);
			instance = go.AddComponent<MVHairLiveTweakOverlay>();
			instance.slot = costumeSlot;
			MVHairSwapSpec s = MVHairSwapStore.GetSlot(costumeSlot);
			instance.working = s != null ? s.Clone() : null;
		}

		public static void Detach()
		{
			if (instance != null)
			{
				instance.FlushSave();
				Destroy(instance.gameObject);
				instance = null;
			}
		}

		/// <summary>
		/// Synchronizes the overlay with <c>ScreenLayerLiveCostumeSelect</c>'s live working hair swap state.
		/// Hides the overlay cleanly whenever a native hairstyle is selected.
		/// </summary>
		public static void SyncFromCostumeSelect(
			MVHairSwapSpec currentWorking,
			string targetName,
			Action<MVHairSwapSpec, bool> onChanged)
		{
			if (instance == null) return;
			instance.onChangedCallback = onChanged;
			if (!string.IsNullOrEmpty(targetName)) instance.targetCharacterName = targetName;
			instance.dirtyRebuild = false;
			if (currentWorking != null && currentWorking.IsActive)
			{
				instance.working = currentWorking.Clone();
				instance.cachedRuntime = null;
			}
			else
			{
				instance.working = null;
				instance.expanded = false;
				instance.cachedRuntime = null;
			}
		}

		private void Update()
		{
			if (MVLaunch.ActiveCostumeSlot < 0 || MVLaunch.ActiveCostumeSlot != slot)
			{
				Detach();
				return;
			}
			if (dirtyRebuild && Time.unscaledTime >= rebuildAtTime)
			{
				dirtyRebuild = false;
				if (working != null && working.IsActive)
				{
					onChangedCallback?.Invoke(working.Clone(), true);
				}
			}
			if (dirtyToSave && Time.unscaledTime >= saveAtTime)
			{
				FlushSave();
			}
		}

		private void OnDestroy()
		{
			FlushSave();
			if (instance == this) instance = null;
		}

		private void FlushSave()
		{
			if (!dirtyToSave || working == null || !working.IsActive || slot < 0) return;
			dirtyToSave = false;
			// Only auto-persist to store when this hair is already the slot's committed donor hair,
			// so previewing an uncommitted hair in 换装 doesn't bypass the 決定 button.
			MVHairSwapSpec committed = MVHairSwapStore.GetSlot(slot);
			if (committed != null
				&& committed.donorCharacterId == working.donorCharacterId
				&& committed.donorHairCostume3dId == working.donorHairCostume3dId
				&& committed.donorHeadCostume3dId == working.donorHeadCostume3dId
				&& string.Equals(committed.donorAssetbundleName, working.donorAssetbundleName, StringComparison.Ordinal))
			{
				MVHairSwapStore.SetSlot(slot, working);
				MVPresets.KeepSong();
			}
		}

		private MVHairSwapRuntime FindRuntime()
		{
			if (cachedRuntime != null && cachedRuntime.CanLiveTweak) return cachedRuntime;
			cachedRuntime = FindObjectOfType<MVHairSwapRuntime>();
			if (cachedRuntime != null && cachedRuntime.CanLiveTweak)
			{
				if (working != null && working.IsActive)
				{
					cachedRuntime.ApplyTweaks(working);
				}
				return cachedRuntime;
			}
			return null;
		}

		private void OnGUI()
		{
			if (slot < 0 || MVLaunch.ActiveCostumeSlot != slot) return;
			if (working == null || !working.IsActive) return;

			MVHairSwapRuntime runtime = FindRuntime();

			GUI.depth = -20;
			G.Begin();
			Rect area = G.Area;

			// Top-left pill right next to the game's Back button (←), completely clear of bottom-left 試着モード.
			if (!expanded)
			{
				string label = "移植发型设置";
				float bw = G.ButtonWidth(label, ReSekaiIcon.Pencil, 13, 40f, null, ReSekaiIcon.None, null, true, 14f);
				Rect pill = new Rect(area.x + 88f, area.y + 18f, bw, 40f);
				if (G.Button(pill, label, ReSekaiIcon.Pencil, G.Look.Overlay, false, "染发、额头投影、3D 颅骨贴合与 60fps 实时微调", null, 13, ReSekaiIcon.None, null, true, 20f))
				{
					expanded = true;
				}
				G.End();
				return;
			}

			// Expanded panel docks on the right half so the 3D character on the left stays completely unobstructed.
			float w = Mathf.Clamp(area.width * 0.46f, 340f, 460f);
			w = Mathf.Min(w, area.width - 28f);
			float maxH = area.height - 28f;
			float innerW = w - 32f;
			float contentH = LayoutContent(innerW, false, runtime, out _, out _);
			float h = Mathf.Min(maxH, 74f + contentH + 18f);
			Rect box = new Rect(area.xMax - w - 14f, area.y + 14f, w, h);

			G.FloatingPanel(box, 18f);

			G.Line(new Rect(box.x + 16f, box.y + 12f, w - 64f, 24f), "移植发型设置", 16, G.TextColor, true);
			string sub = MVHairSwapStore.Describe(working);
			G.Line(new Rect(box.x + 16f, box.y + 36f, w - 64f, 18f), sub, 12, G.AccentColor);

			if (G.Button(new Rect(box.xMax - 44f, box.y + 12f, 32f, 32f), null, ReSekaiIcon.Close, G.Look.Ghost, false, "收起", null, 0, ReSekaiIcon.None, null, null, 16f))
			{
				expanded = false;
				FlushSave();
				G.End();
				return;
			}

			G.Fill(new Rect(box.x + 16f, box.y + 60f, w - 32f, 1f), G.Hairline);

			Rect view = new Rect(box.x + 16f, box.y + 68f, w - 22f, h - 80f);
			float scrollW = Mathf.Min(G.BeginScroll(36, view, ref scroll, contentH), innerW);
			LayoutContent(scrollW, true, runtime, out bool liveChanged, out bool rebuildChanged);
			G.EndScroll();

			if (liveChanged || rebuildChanged)
			{
				if (runtime != null && runtime.CanLiveTweak)
				{
					runtime.ApplyTweaks(working);
				}
				onChangedCallback?.Invoke(working.Clone(), false);
				dirtyToSave = true;
				saveAtTime = Time.unscaledTime + 0.45f;
				if (rebuildChanged)
				{
					dirtyRebuild = true;
					rebuildAtTime = Time.unscaledTime + 0.25f;
				}
			}

			G.End();
		}

		private float LayoutContent(float w, bool draw, MVHairSwapRuntime runtime, out bool liveChanged, out bool rebuildChanged)
		{
			liveChanged = false;
			rebuildChanged = false;
			float y = 2f;

			// --- Diagnostics card (matching SekaiGachaCostume v4 metrics)
			MVHairFitMetrics m = runtime != null ? runtime.Metrics : null;
			if (m != null && m.VertexCount > 0)
			{
				var lines = new System.Collections.Generic.List<string>(5);
				if (m.UsedSphericalFit)
				{
					lines.Add($"自动拟合 · 最大内嵌 {m.ClipBeforeMaxMm:F1} → {m.ClipAfterMaxMm:F1} mm · 头宽比 {m.WidthRatio:F2}×");
					string earLine = $"耳际 {m.EarSeamSnapped} 点";
					if (m.EarSeamMaxMm >= 0f) earLine += $" · 最大边距 {m.EarSeamMaxMm:F2} mm";
					if (m.EarSeamProjected) earLine += " · 边线投影";
					lines.Add(earLine);
					int origCnt = Mathf.Max(0, m.ClipAfterCount - m.ClipExtraCount);
					lines.Add($"内嵌 > 0.25mm：原有 {origCnt} 点 · 新增/加深 {m.ClipExtraCount} 点");
				}
				else
				{
					lines.Add($"基础拟合 · 头宽比 {m.WidthRatio:F2}× · 顶点 {m.VertexCount}");
				}
				if (!string.IsNullOrEmpty(m.ColorModeLabel)) lines.Add("发色：" + m.ColorModeLabel);
				bool showTweakedNote = working.HasManualGeometryTweaks;
				if (showTweakedNote)
				{
					lines.Add(working.EffectiveForeheadMode == MVHairSwapSpec.ForeheadRebake
						? "已手动微调，以上数据和额头阴影未重算。"
						: "已手动微调，以上数据未重算。");
				}

				float cardH = 14f + lines.Count * 17f;
				if (draw)
				{
					Rect card = new Rect(0f, y, w, cardH);
					G.Round(card, 10f, G.Raised);
					float ly = y + 7f;
					for (int i = 0; i < lines.Count; i++)
					{
						Color col = i == 0 ? G.AccentColor : (showTweakedNote && i == lines.Count - 1 ? G.WarnColor : G.TextDim);
						G.Line(new Rect(10f, ly, w - 20f, 16f), lines[i], 11, col);
						ly += 17f;
					}
				}
				y += cardH + 10f;
			}

			// --- Section 1: Dyeing, forehead rebake, skull fit & Acc stripping (moved from HairPicker Step 3)
			if (draw) G.Line(new Rect(0f, y, w, 20f), "染发、额头投影与 3D 贴合选项", 13, G.TextColor, true);
			y += 24f;

			if (draw)
			{
				rebuildChanged |= DrawToggleRow(new Rect(0f, y, w, 36f), $"染成 {targetCharacterName} 发色", ref working.matchTargetColor, 0x7E01, "空间感知 OKLab：自动适配单色、5 段渐变及左右拼色");
			}
			y += 40f;

			if (draw)
			{
				rebuildChanged |= DrawToggleRow(new Rect(0f, y, w, 36f), "自动 3D 颅骨贴合", ref working.autoFitHead, 0x7E02, "72×36 球面颅骨拟合 + 眼位对齐 + 耳上封缝与边线投影");
			}
			y += 40f;

			if (draw)
			{
				bool prevE = GUI.enabled;
				GUI.enabled = prevE && !working.HasDedicatedHead;
				bool stripVal = working.EffectiveStripBuiltInAccessory;
				string stripLabel = working.HasDedicatedHead ? "保留专有头饰（已在头饰页选中整头）" : "去内置发饰并清压痕";
				if (DrawToggleRow(new Rect(0f, y, w, 36f), stripLabel, ref stripVal, 0x7E03, "移除来源自带发圈/发带 Acc 并清理发面烘焙压痕阴影"))
				{
					working.stripBuiltInAccessory = stripVal;
					rebuildChanged = true;
				}
				GUI.enabled = prevE;
			}
			y += 42f;

			if (draw) G.Line(new Rect(0f, y, w, 18f), "额头刘海投影", 12, G.TextDim);
			y += 22f;
			if (draw)
			{
				int curFh = Array.IndexOf(ForeheadModeValues, working.EffectiveForeheadMode);
				if (curFh < 0) curFh = 0;
				int nextFh = G.Segmented(new Rect(0f, y, w, 36f), ForeheadModeLabels, curFh, 12);
				if (nextFh >= 0 && nextFh != curFh)
				{
					working.foreheadMode = ForeheadModeValues[nextFh];
					rebuildChanged = true;
				}
			}
			y += 44f;

			if (draw) G.Fill(new Rect(0f, y, w, 1f), G.Hairline);
			y += 10f;

			// --- Section 2: 60fps real-time geometric + regional adjustments (including v4 TipProtect & Bang Y/Z)
			if (draw) G.Line(new Rect(0f, y, w, 20f), "3D 实时微调（60fps 即时生效）", 13, G.TextColor, true);
			y += 24f;

			bool showFitBlend = working.autoFitHead;
			if (showFitBlend)
			{
				if (draw) liveChanged |= DrawLiveSlider(new Rect(0f, y, w, 28f), "贴合强度", ref working.fitBlend, 0f, 1.30f, $"{working.fitBlend:0.00}");
				y += 30f;
			}
			if (draw) liveChanged |= DrawLiveSlider(new Rect(0f, y, w, 28f), "头宽 X", ref working.extraWidthScale, 0.85f, 1.20f, $"{working.extraWidthScale:0.00}×");
			y += 30f;
			if (draw) liveChanged |= DrawLiveSlider(new Rect(0f, y, w, 28f), "头高 Y", ref working.extraScaleY, 0.85f, 1.20f, $"{working.extraScaleY:0.00}×");
			y += 30f;
			if (draw) liveChanged |= DrawLiveSlider(new Rect(0f, y, w, 28f), "头深 Z", ref working.extraScaleZ, 0.85f, 1.20f, $"{working.extraScaleZ:0.00}×");
			y += 30f;
			if (draw) liveChanged |= DrawLiveSlider(new Rect(0f, y, w, 28f), "上下 Y", ref working.extraOffsetY, -0.020f, 0.020f, $"{working.extraOffsetY * 1000f:+0.0;-0.0;0.0}mm");
			y += 30f;
			if (draw) liveChanged |= DrawLiveSlider(new Rect(0f, y, w, 28f), "前后 Z", ref working.extraOffsetZ, -0.020f, 0.020f, $"{working.extraOffsetZ * 1000f:+0.0;-0.0;0.0}mm");
			y += 30f;
			if (draw) liveChanged |= DrawLiveSlider(new Rect(0f, y, w, 28f), "发梢保护", ref working.tipProtect, 0f, 1f, $"{Mathf.RoundToInt(Mathf.Clamp01(working.tipProtect) * 100f)}%");
			y += 30f;
			if (draw) liveChanged |= DrawLiveSlider(new Rect(0f, y, w, 28f), "刘海 Y", ref working.bangOffsetY, -0.010f, 0.010f, $"{working.bangOffsetY * 1000f:+0.0;-0.0;0.0}mm");
			y += 30f;
			if (draw) liveChanged |= DrawLiveSlider(new Rect(0f, y, w, 28f), "刘海 Z", ref working.bangOffsetZ, -0.008f, 0.008f, $"{working.bangOffsetZ * 1000f:+0.0;-0.0;0.0}mm");
			y += 34f;

			if (draw)
			{
				float rstW = G.ButtonWidth("重置微调", ReSekaiIcon.Undo, 12, 32f, null, ReSekaiIcon.None, null, false, 12f);
				if (G.Button(new Rect(0f, y, rstW, 32f), "重置微调", ReSekaiIcon.Undo, G.Look.Panel, false, "恢复 3D 几何与区域微调到默认值", null, 12))
				{
					working.ResetLiveTweaks();
					liveChanged = true;
				}
				string advText = showAdvanced ? "收起高级参数" : "高级拟合与发色参数";
				float advW = Mathf.Min(w - rstW - 8f, G.ButtonWidth(advText, showAdvanced ? ReSekaiIcon.ChevronUp : ReSekaiIcon.ChevronDown, 12, 32f, null, ReSekaiIcon.None, null, false, 10f));
				if (G.Button(new Rect(rstW + 8f, y, advW, 32f), advText, showAdvanced ? ReSekaiIcon.ChevronUp : ReSekaiIcon.ChevronDown, G.Look.Line, false, null, null, 12))
				{
					showAdvanced = !showAdvanced;
				}
			}
			y += 40f;

			// --- Section 3 (collapsible): Advanced fit & color parameters (triggers debounced rebuild)
			if (showAdvanced)
			{
				const float advCardH = 260f;
				if (draw)
				{
					Rect card = new Rect(0f, y, w, advCardH);
					G.Round(card, 12f, G.Raised);
					float sx = 10f, sw = w - 20f, sy = y + 10f;
					rebuildChanged |= DrawLiveSlider(new Rect(sx, sy, sw, 28f), "防穿模余量", ref working.marginMm, 0f, 5.0f, $"{working.marginMm:0.0}mm"); sy += 30f;
					rebuildChanged |= DrawLiveSlider(new Rect(sx, sy, sw, 28f), "眼位对齐", ref working.eyeAlignWeight, 0f, 1.25f, $"{working.eyeAlignWeight * 100f:0}%"); sy += 30f;
					rebuildChanged |= DrawLiveSlider(new Rect(sx, sy, sw, 28f), "渐变权重", ref working.spatialWeight, 0f, 1.50f, $"{working.spatialWeight * 100f:0}%"); sy += 30f;
					rebuildChanged |= DrawLiveSlider(new Rect(sx, sy, sw, 28f), "发色混合", ref working.colorBlend, 0f, 1f, $"{working.colorBlend * 100f:0}%"); sy += 30f;
					rebuildChanged |= DrawLiveSlider(new Rect(sx, sy, sw, 28f), "色相微调", ref working.hueShift, -0.5f, 0.5f, $"{working.hueShift * 360f:+0;-0;0}°"); sy += 30f;
					rebuildChanged |= DrawLiveSlider(new Rect(sx, sy, sw, 28f), "饱和度", ref working.satScale, 0.5f, 1.5f, $"{working.satScale:0.00}×"); sy += 30f;
					rebuildChanged |= DrawLiveSlider(new Rect(sx, sy, sw, 28f), "明度偏移", ref working.valOffset, -0.25f, 0.25f, $"{working.valOffset:+0.00;-0.00;0.00}"); sy += 34f;
					float rstAllW = G.ButtonWidth("重置全部参数", ReSekaiIcon.Undo, 12, 30f, null, ReSekaiIcon.None, null, false, 10f);
					if (G.Button(new Rect(sx, sy - 4f, rstAllW, 30f), "重置全部参数", ReSekaiIcon.Undo, G.Look.Panel, false, null, null, 12))
					{
						working.ResetTweaks();
						liveChanged = true;
						rebuildChanged = true;
					}
				}
				y += advCardH + 8f;
			}

			return y;
		}

		private static bool DrawToggleRow(Rect r, string label, ref bool value, int hint, string tip)
		{
			G.Round(r, 10f, G.Raised);
			G.Line(new Rect(r.x + 12f, r.y, r.width - 68f, r.height), label, 12, G.TextColor);
			bool next = G.Switch(new Rect(r.xMax - 54f, r.center.y - 12f, 44f, 24f), value, hint, tip);
			if (next == value) return false;
			value = next;
			return true;
		}

		private static bool DrawLiveSlider(Rect r, string label, ref float value, float min, float max, string valueText)
		{
			const float labelW = 74f;
			const float valW = 58f;
			G.Line(new Rect(r.x, r.y, labelW, r.height), label, 12, G.TextDim);
			G.Text(new Rect(r.xMax - valW, r.y, valW, r.height), valueText, 11, G.TextColor, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
			float next = G.Slider(new Rect(r.x + labelW + 4f, r.y, r.width - labelW - valW - 10f, r.height), value, min, max);
			if (Mathf.Approximately(next, value)) return false;
			value = next;
			return true;
		}
	}
}
