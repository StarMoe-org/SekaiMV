using System;
using System.Collections.Generic;
using UnityEngine;
using G = global::ReSekai.ReSekaiGui;

namespace ReSekai
{
	/// <summary>
	/// Draws the stage map (<see cref="ReSekaiStageMap"/>) over the picture and lets it be dragged. It stays while the
	/// controls fade out or are hidden; like the rest of the HUD it is never part of a recording.
	/// </summary>
	public partial class ReSekaiPlayerHud
	{
		private static readonly int MapHint = "ReSekaiStageMap".GetHashCode();
		private static readonly float[] MapShares = { 0.22f, 0.3f, 0.42f };
		/// <summary>The same on a phone, where the same share of the height is too small to read.</summary>
		private static readonly float[] MapSharesLow = { 0.32f, 0.42f, 0.56f };
		private const float MapPad = 8f;
		/// <summary>The strip that says where the audience is.</summary>
		private const float MapStrip = 19f;
		private const float MapGap = 8f;

		private int mapControlId;
		/// <summary>Where the map is, zero while it is not shown; the camera leaves touches there alone.</summary>
		private Rect mapRect;
		private Vector2 mapGrab;
		/// <summary>Half the stage shown, in metres: grows at once when a member goes beyond it, and shrinks when none has needed it for a while.</summary>
		private float mapHalfX = MapHalfX, mapHalfY = MapHalfY;
		private const float MapHalfX = 3.75f, MapHalfY = 3f;
		private Vector2 mapCentre;
		/// <summary>From a member to the edge: room for the beak.</summary>
		private const float MapMargin = 0.6f;
		private const float MapShrinkSeconds = 4f;
		private float mapWideTime;
		private float mapScale;
		private readonly List<MapMember> mapMembers = new List<MapMember>();
		private static Texture2D mapBeak;
		private Texture2D mapViewTexture;
		/// <summary>At the corners of a coarse grid: metres inside the picture, and the strength of the colour there.</summary>
		private Vector2[] mapViewNodes = Array.Empty<Vector2>();

		private class MapMember
		{
			public bool OnStage;
			public Vector2 At;
			/// <summary>Degrees clockwise from facing away from the audience; NaN until known.</summary>
			public float Yaw = float.NaN;
			/// <summary>The name is on the audience's side of the dot: the beak points the other way.</summary>
			public bool NameInFront;
		}

		private bool MapVisible => ReSekaiStageMap.Shown && !editMode && !player.IsRecorderBusy;

		private void ToggleMap()
		{
			ReSekaiStageMap.Shown = !ReSekaiStageMap.Shown;
			Toast(!ReSekaiStageMap.Shown ? "走位图已关闭" : ReSekaiStageMap.CameraShown ? "走位图：圆点是站位，尖角是面向，黄色是相机和它拍到的范围（P 切换）" : "走位图：圆点是站位，尖角是面向（P 切换）", 2f);
		}

		/// <summary>In the 练习 drawer.</summary>
		private void DrawMapSection()
		{
			// The switch as this pass was laid out, so what hangs under it stays the same until the next one.
			bool shown = ReSekaiStageMap.Shown;
			bool on = G.LSwitchRow("走位图", shown, "俯视每人的站位与朝向（P）");
			if (on != shown) ReSekaiStageMap.Shown = on;
			if (!shown) return;
			GUILayout.Space(4f);
			int pick = G.LSegmented(ReSekaiStageMap.SizeNames, ReSekaiStageMap.Size);
			if (pick >= 0 && pick != ReSekaiStageMap.Size) ReSekaiStageMap.Size = pick;
			GUILayout.Space(4f);
			int side = (int)ReSekaiStageMap.AudienceSide;
			pick = G.LSegmented(ReSekaiStageMap.SideNames, side);
			if (pick >= 0 && pick != side) ReSekaiStageMap.AudienceSide = (ReSekaiStageMap.Side)pick;
			G.LCaption((side == 0 ? "自动：镜像时观众在上，否则在下" : side == 1 ? "从台上看台下：圆点向上即向前" : "从台下看台上：圆点向下即向前") + "；走位图可拖动");
			bool camera = G.LSwitchRow("显示相机", ReSekaiStageMap.CameraShown, "黄色是相机和画面拍到的范围");
			if (camera != ReSekaiStageMap.CameraShown) ReSekaiStageMap.CameraShown = camera;
		}

		// ------------------------------------------------------------------ map

		/// <summary>Before the controls, which lie over it.</summary>
		private void DrawStageMap(Rect area)
		{
			if (!MapVisible)
			{
				mapRect = Rect.zero;
				return;
			}
			// The map lies on the stage picture: slate, with its words in the slate palette.
			using var onSlate = G.Slate();
			if (Event.current.type != EventType.Repaint) return;
			ReSekaiStageMap.FindCentre(player);
			if (ReSekaiStageMap.Centre != mapCentre)
			{
				// Another set, another size.
				mapCentre = ReSekaiStageMap.Centre;
				mapHalfX = MapHalfX;
				mapHalfY = MapHalfY;
			}
			ReadMapMembers();
			mapRect = LayOutMap(area);
			bool top = ReSekaiStageMap.AudienceAtTop(practice.Mirror);
			Rect view = new Rect(mapRect.x + MapPad, mapRect.y + (top ? MapStrip : MapPad), mapRect.width - MapPad * 2f, mapRect.height - MapPad - MapStrip);
			bool seen = ReSekaiStageMap.TryReadCamera(player, out ReSekaiStageMap.View camera) && ReSekaiStageMap.CameraShown;
			G.Round(mapRect, 16f, G.Alpha(G.SlatePalette.Ground, 0.92f));
			if (seen) DrawMapPicture(camera, view, top);
			DrawMapFloor(view, top);
			if (seen) DrawMapCamera(camera, view, top);
			// The names under all the dots, and the practised member last, over the others.
			bool chosen = practice.Member >= 0 && practice.Member < mapMembers.Count;
			for (int pass = 0; pass < 2; pass++)
			{
				for (int i = 0; i < mapMembers.Count; i++)
				{
					if (i != practice.Member) DrawMapMember(i, view.center, top, pass == 0);
				}
				if (chosen) DrawMapMember(practice.Member, view.center, top, pass == 0);
			}
		}

		private void ReadMapMembers()
		{
			int count = player.CharacterCount;
			while (mapMembers.Count < count) mapMembers.Add(new MapMember());
			if (mapMembers.Count > count) mapMembers.RemoveRange(count, mapMembers.Count - count);
			float follow = 1f - Mathf.Exp(-Time.unscaledDeltaTime / 0.07f);
			float needX = MapHalfX, needY = MapHalfY;
			for (int i = 0; i < count; i++)
			{
				MapMember m = mapMembers[i];
				m.OnStage = ReSekaiStageMap.TryRead(player, i, out m.At, out Vector2 facing);
				if (!m.OnStage)
				{
					m.Yaw = float.NaN;
					continue;
				}
				needX = Mathf.Max(needX, Mathf.Ceil((Mathf.Abs(m.At.x) + MapMargin) * 4f) / 4f);
				needY = Mathf.Max(needY, Mathf.Ceil((Mathf.Abs(m.At.y) + MapMargin) * 4f) / 4f);
				if (facing == Vector2.zero) continue;
				float yaw = Mathf.Atan2(facing.x, facing.y) * Mathf.Rad2Deg;
				m.Yaw = float.IsNaN(m.Yaw) ? yaw : Mathf.LerpAngle(m.Yaw, yaw, follow);
				// Not back and forth with every sway.
				m.NameInFront = Mathf.Abs(Mathf.DeltaAngle(m.Yaw, 0f)) < (m.NameInFront ? 70f : 45f);
			}
			mapHalfX = Mathf.Max(mapHalfX, needX);
			mapHalfY = Mathf.Max(mapHalfY, needY);
			// Half a metre less is not worth a change of size.
			bool wide = mapHalfX - needX > 0.5f || mapHalfY - needY > 0.5f;
			mapWideTime = wide ? mapWideTime + Time.unscaledDeltaTime : 0f;
			if (mapWideTime < MapShrinkSeconds) return;
			mapHalfX = Mathf.MoveTowards(mapHalfX, needX, Time.unscaledDeltaTime * 6f);
			mapHalfY = Mathf.MoveTowards(mapHalfY, needY, Time.unscaledDeltaTime * 6f);
		}

		private Rect LayOutMap(Rect area)
		{
			float h = area.height * (area.height < 520f ? MapSharesLow : MapShares)[ReSekaiStageMap.Size];
			mapScale = Mathf.Min((h - MapPad - MapStrip) / (2f * mapHalfY), (area.width * 0.6f - MapPad * 2f) / (2f * mapHalfX));
			h = mapScale * 2f * mapHalfY + MapPad + MapStrip;
			float w = mapScale * 2f * mapHalfX + MapPad * 2f;
			Vector2 place = ReSekaiStageMap.Place;
			Rect room = MapRoom(area, w, h);
			if (place.x >= 0f) return new Rect(room.x + room.width * place.x, room.y + room.height * place.y, w, h);
			// Under the title; on a low screen beside the up and down buttons.
			float y = area.y + BelowTopBar;
			float pad = area.yMax - bottomReserved - 124f;
			return new Rect(Mathf.Min(area.x + Margin + (y + h > pad ? 56f : 0f), room.xMax), Mathf.Min(y, room.yMax), w, h);
		}

		/// <summary>Where the map's top left corner may go.</summary>
		private static Rect MapRoom(Rect area, float w, float h)
		{
			return new Rect(area.x + MapGap, area.y + MapGap, Mathf.Max(0f, area.width - MapGap * 2f - w), Mathf.Max(0f, area.height - MapGap * 2f - h));
		}

		/// <summary>One-metre squares, the centre lines, and the edge the audience is at.</summary>
		private void DrawMapFloor(Rect view, bool top)
		{
			G.RoundOutline(mapRect, 16f, 1.5f, G.OverlayEdge);
			for (int x = -Mathf.FloorToInt(mapHalfX); x <= mapHalfX; x++)
			{
				G.Fill(new Rect(view.center.x + x * mapScale - 0.5f, view.y, 1f, view.height), new Color(1f, 1f, 1f, x == 0 ? 0.32f : 0.09f));
			}
			for (int y = -Mathf.FloorToInt(mapHalfY); y <= mapHalfY; y++)
			{
				G.Fill(new Rect(view.x, view.center.y + y * mapScale - 0.5f, view.width, 1f), new Color(1f, 1f, 1f, y == 0 ? 0.18f : 0.09f));
			}
			G.Round(new Rect(view.x, (top ? view.y : view.yMax) - 1f, view.width, 2f), 1f, G.Accent(0.75f));
			G.Text(new Rect(mapRect.x, top ? mapRect.y : mapRect.yMax - MapStrip, mapRect.width, MapStrip), ReSekaiStageMap.Centre == Vector2.zero ? "观众" : "观众（另一处布景）", 11, G.TextColor, false, TextAnchor.MiddleCenter);
		}

		/// <summary>The part of the stage that is in the picture: lit, with a brighter edge.</summary>
		private void DrawMapPicture(in ReSekaiStageMap.View camera, Rect view, bool top)
		{
			float density = Mathf.Min(G.Scale, (Application.isMobilePlatform ? 192f : 288f) / Mathf.Max(view.width, view.height));
			int w = Mathf.Max(8, Mathf.RoundToInt(view.width * density)), h = Mathf.Max(8, Mathf.RoundToInt(view.height * density));
			if (mapViewTexture == null || mapViewTexture.width != w || mapViewTexture.height != h)
			{
				if (mapViewTexture != null) Destroy(mapViewTexture);
				mapViewTexture = new Texture2D(w, h, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
			}
			// Worked out every 5 pixels and straight in between: the edges are nearly straight, and a phone has the time for it.
			const int step = 5;
			int across = w / step + 2, up = h / step + 2;
			if (mapViewNodes.Length < across * up) mapViewNodes = new Vector2[across * up];
			float metres = 1f / (mapScale * density), flip = top ? -1f : 1f;
			for (int j = 0; j < up; j++)
			{
				float y = ((j * step + 0.5f) - h / 2f) * metres * flip;
				for (int i = 0; i < across; i++)
				{
					float x = ((i * step + 0.5f) - w / 2f) * metres * flip;
					Vector2 spot = ReSekaiStageMap.Centre + new Vector2(x, y);
					float away = (spot - camera.At).magnitude;
					mapViewNodes[j * across + i] = new Vector2(ReSekaiStageMap.Inside(camera, spot.x, spot.y) / metres, 0.2f + 0.16f * Mathf.Exp(-away / 5f));
				}
			}
			float line = Mathf.Max(1f, density);
			Unity.Collections.NativeArray<Color32> pixels = mapViewTexture.GetRawTextureData<Color32>();
			Color32 color = G.SlatePalette.Key;
			for (int y = 0; y < h; y++)
			{
				int row = y / step * across;
				float fy = y % step / (float)step;
				for (int x = 0; x < w; x++)
				{
					int n = row + x / step;
					float fx = x % step / (float)step;
					Vector2 low = mapViewNodes[n] + (mapViewNodes[n + 1] - mapViewNodes[n]) * fx;
					Vector2 high = mapViewNodes[n + across] + (mapViewNodes[n + across + 1] - mapViewNodes[n + across]) * fx;
					Vector2 at = low + (high - low) * fy;
					float edge = 0.85f * Mathf.Clamp01(1.5f - Mathf.Abs(at.x - 0.7f * line) / line);
					color.a = (byte)(255f * Mathf.Clamp01(at.x + 0.5f) * Mathf.Max(at.y, edge));
					pixels[y * w + x] = color;
				}
			}
			mapViewTexture.Apply(false);
			GUI.DrawTexture(view, mapViewTexture, ScaleMode.StretchToFill, true, 0f, G.Tint(Color.white), 0f, 0f);
		}

		/// <summary>
		/// The camera, its beak where it looks. Beyond the map's edge it stays at the edge, where its line of sight comes in,
		/// with how far it is from the middle of the stage.
		/// </summary>
		private void DrawMapCamera(in ReSekaiStageMap.View camera, Rect view, bool top)
		{
			float flip = top ? -1f : 1f, r = Mathf.Clamp(mapScale * 0.28f, 9.5f, 13f);
			bool steep = Mathf.Abs(camera.Pitch) > ReSekaiStageMap.SteepPitch;
			Vector2 from = camera.At - ReSekaiStageMap.Centre, at = new Vector2(from.x, -from.y) * (flip * mapScale);
			Vector2 room = new Vector2(view.width / 2f - r, view.height / 2f - r);
			float over = Mathf.Max(Mathf.Abs(at.x) / room.x, Mathf.Abs(at.y) / room.y);
			float angle = camera.Yaw + (top ? 180f : 0f);
			if (over > 1f)
			{
				Vector2 ahead = new Vector2(Mathf.Sin(angle * Mathf.Deg2Rad), -Mathf.Cos(angle * Mathf.Deg2Rad));
				at = !steep && Enters(at, ahead, room, out Vector2 edge) ? edge : at / over;
			}
			at += view.center;
			Color color = G.SlatePalette.Key, ink = G.SlatePalette.Ground;
			if (!steep) DrawMapBeak(at, angle, r, color, ink);
			G.Dot(at.x, at.y, r + 1.5f, ink);
			G.Dot(at.x, at.y, r, color);
			ReSekaiIcons.Draw(new Rect(at.x - r, at.y - r, r * 2f, r * 2f), ReSekaiIcon.Camera, ink, r * 1.35f);
			if (over <= 1f) return;
			string text = $"相机 {from.magnitude:0} m";
			float w = G.Measure(text, 11) + 8f;
			Rect label = new Rect(at.x + r + 4f + w <= view.xMax ? at.x + r + 4f : at.x - r - 4f - w, Mathf.Clamp(at.y - 8f, view.y, view.yMax - 16f), w, 16f);
			G.Round(label, 4f, ink);
			G.Text(label, text, 11, color, false, TextAnchor.MiddleCenter);
		}

		/// <summary>Where a line from outside comes into a rectangle around 0, 0 with these halves.</summary>
		private static bool Enters(Vector2 from, Vector2 ahead, Vector2 half, out Vector2 edge)
		{
			float first = 0f, last = float.MaxValue;
			for (int axis = 0; axis < 2; axis++)
			{
				if (Mathf.Abs(ahead[axis]) < 1e-4f)
				{
					if (Mathf.Abs(from[axis]) <= half[axis]) continue;
					edge = from;
					return false;
				}
				float a = (-half[axis] - from[axis]) / ahead[axis], b = (half[axis] - from[axis]) / ahead[axis];
				first = Mathf.Max(first, Mathf.Min(a, b));
				last = Mathf.Min(last, Mathf.Max(a, b));
			}
			edge = from + ahead * first;
			return first < last;
		}

		private void DrawMapMember(int index, Vector2 center, bool top, bool nameOnly)
		{
			MapMember m = mapMembers[index];
			Sekai.Core.CharacterModel ch = player.GetCharacterAtIndex(index);
			if (!m.OnStage || ch == null) return;
			float flip = top ? -1f : 1f;
			Vector2 at = center + new Vector2(m.At.x, -m.At.y) * (flip * mapScale);
			float dot = Mathf.Clamp(mapScale * 0.3f, 7f, 14f);
			bool chosen = index == practice.Member;
			Color color = ReSekaiStageMap.MemberColor(ch, index);
			bool dimmed = practice.Member >= 0 && !chosen;
			if (dimmed) color = Color.Lerp(color, G.SlatePalette.Ground, 0.4f);
			// The name on the side away from the audience, where the beak points least, unless it does now; and inside the map.
			string name = !nameOnly || mapScale < 30f ? null : ReSekaiStageMap.MemberName(ch);
			if (name != null)
			{
				int size = Mathf.Clamp(Mathf.RoundToInt(mapScale * 0.32f), 11, 14);
				float w = G.Measure(name, size, chosen) + 8f, h = size + 4f;
				float gap = dot + (chosen ? 6f : 4f);
				bool below = top != m.NameInFront;
				if (below ? at.y + gap + h > mapRect.yMax - 3f : at.y - gap - h < mapRect.y + 3f) below = !below;
				Rect label = new Rect(Mathf.Clamp(at.x - w / 2f, mapRect.x + 4f, mapRect.xMax - 4f - w), below ? at.y + gap : at.y - gap - h, w, h);
				G.Round(label, 4f, G.Alpha(G.SlatePalette.Ground, 0.85f));
				G.Text(label, name, size, dimmed ? G.TextDim : G.TextColor, chosen, TextAnchor.MiddleCenter);
			}
			if (nameOnly) return;
			Color rim = chosen ? Color.white : new Color(1f, 1f, 1f, dimmed ? 0.35f : 0.7f);
			if (!float.IsNaN(m.Yaw)) DrawMapBeak(at, m.Yaw + (top ? 180f : 0f), dot, chosen ? Color.white : Color.Lerp(color, Color.white, dimmed ? 0.25f : 0.5f), G.SlatePalette.Ground);
			G.Dot(at.x, at.y, dot + (chosen ? 2.5f : 1.2f), G.SlatePalette.Ground);
			G.Dot(at.x, at.y, dot + (chosen ? 2.5f : 1.2f), rim);
			G.Dot(at.x, at.y, dot, color);
			bool light = color.r * 0.299f + color.g * 0.587f + color.b * 0.114f > 0.58f;
			G.Text(new Rect(at.x - dot, at.y - dot, dot * 2f, dot * 2f), (index + 1).ToString(), Mathf.RoundToInt(dot * 1.1f), light ? G.LightPalette.Text : Color.white, true, TextAnchor.MiddleCenter);
		}

		/// <summary>The corner that sticks out of a dot where the body faces; <paramref name="angle"/> clockwise from up.</summary>
		private static void DrawMapBeak(Vector2 at, float angle, float dot, Color color, Color outline)
		{
			if (mapBeak == null) mapBeak = BeakTexture(64);
			Matrix4x4 matrix = GUI.matrix;
			GUI.matrix = matrix * Matrix4x4.TRS(at, Quaternion.Euler(0f, 0f, angle), Vector3.one);
			GUI.DrawTexture(new Rect(dot * -0.95f - 2f, dot * -2.3f - 3.5f, dot * 1.9f + 4f, dot * 2.3f + 3.5f), mapBeak, ScaleMode.StretchToFill, true, 0f, G.Tint(outline), 0f, 0f);
			GUI.DrawTexture(new Rect(dot * -0.95f, dot * -2.3f, dot * 1.9f, dot * 2.3f), mapBeak, ScaleMode.StretchToFill, true, 0f, G.Tint(color), 0f, 0f);
			GUI.matrix = matrix;
		}

		/// <summary>A triangle standing on its base.</summary>
		private static Texture2D BeakTexture(int size)
		{
			var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
			for (int y = 0; y < size; y++)
			{
				float half = (1f - (y + 0.5f) / size) * size / 2f;
				for (int x = 0; x < size; x++)
				{
					tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(half - Mathf.Abs(x + 0.5f - size / 2f) + 0.5f)));
				}
			}
			tex.Apply();
			return tex;
		}

		/// <summary>Dragging the map, after the controls have had the event.</summary>
		private void StageMapInput(Rect area)
		{
			Event e = Event.current;
			bool held = GUIUtility.hotControl == mapControlId;
			if (mapRect.width <= 0f)
			{
				if (held) GUIUtility.hotControl = 0;
				return;
			}
			switch (e.type)
			{
				case EventType.MouseDown:
					if (!GUI.enabled || e.button != 0 || !mapRect.Contains(e.mousePosition) || OverControls(e.mousePosition)) return;
					GUIUtility.hotControl = mapControlId;
					mapGrab = e.mousePosition - mapRect.position;
					e.Use();
					break;
				case EventType.MouseDrag:
					if (!held) return;
					Rect room = MapRoom(area, mapRect.width, mapRect.height);
					Vector2 to = e.mousePosition - mapGrab;
					ReSekaiStageMap.Place = new Vector2(Mathf.InverseLerp(room.x, room.xMax, to.x), Mathf.InverseLerp(room.y, room.yMax, to.y));
					e.Use();
					break;
				case EventType.MouseUp:
					if (!held) return;
					GUIUtility.hotControl = 0;
					ReSekaiStageMap.SavePlace();
					e.Use();
					break;
			}
		}
	}
}
