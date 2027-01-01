using System;
using UnityEngine;
using G = global::ReSekai.ReSekaiGui;

namespace ReSekai
{
	/// <summary>
	/// The two panels that float on the picture, the stage map and the small window: dragged anywhere with one set of rules,
	/// each keeping its own place. They lie under the bars and the drawer, stay while the controls fade out or are hidden,
	/// and are never part of a recording.
	/// </summary>
	public partial class ReSekaiPlayerHud
	{
		private const float PanelGap = 8f;
		private const float PanelRadius = 16f;
		/// <summary>A press that moves less than this is a click.</summary>
		private const float PanelDragStart = 4f;

		private sealed class FloatingPanel
		{
			/// <summary>Where it is, zero while it is not shown; the camera leaves touches there alone.</summary>
			public Rect Rect;
			public int ControlId;
			/// <summary>The place it was dragged to, 0..1 of the room it has each way; negative: where it starts out.</summary>
			public Func<Vector2> Place;
			public Action<Vector2> Move;
			public Action Save;
			/// <summary>Its own button at a point, 0 for none, and what that does.</summary>
			public Func<Vector2, int> ButtonAt;
			public Action<int> Press;

			public Vector2 Grab, From;
			public bool Moved;
			public int Pressed;
		}

		private FloatingPanel mapPanel, windowPanel;
		/// <summary>The one touched last lies over the other.</summary>
		private bool windowOnTop = true;

		private void SetUpPanels()
		{
			mapPanel = new FloatingPanel { Place = () => ReSekaiStageMap.Place, Move = p => ReSekaiStageMap.Place = p, Save = ReSekaiStageMap.SavePlace };
			windowPanel = new FloatingPanel
			{
				Place = () => ReSekaiSmallWindow.Place, Move = p => ReSekaiSmallWindow.Place = p, Save = ReSekaiSmallWindow.SavePlace,
				ButtonAt = WindowButtonAt, Press = PressWindowButton
			};
		}

		/// <summary>Before the controls, which lie over them.</summary>
		private void DrawPanels(Rect area)
		{
			if (windowOnTop) DrawStageMap(area);
			DrawSmallWindow(area);
			if (!windowOnTop) DrawStageMap(area);
		}

		/// <summary>After the controls have had the event; the panel on top first.</summary>
		private void PanelsInput(Rect area)
		{
			PanelInput(area, windowOnTop ? windowPanel : mapPanel);
			PanelInput(area, windowOnTop ? mapPanel : windowPanel);
		}

		/// <summary>Where a panel's top left corner may go.</summary>
		private static Rect PanelRoom(Rect area, float w, float h)
		{
			return new Rect(area.x + PanelGap, area.y + PanelGap, Mathf.Max(0f, area.width - PanelGap * 2f - w), Mathf.Max(0f, area.height - PanelGap * 2f - h));
		}

		/// <summary>
		/// The panel at its place, or at <paramref name="start"/> while it was never dragged. An open drawer that would cover
		/// it pushes it to the left as long as it is open; the place itself stays.
		/// </summary>
		private Rect LayOutPanel(Rect area, FloatingPanel panel, Vector2 start, float w, float h)
		{
			Rect room = PanelRoom(area, w, h);
			Vector2 place = panel.Place();
			float x = place.x >= 0f ? room.x + room.width * place.x : Mathf.Min(start.x, room.xMax);
			float y = place.x >= 0f ? room.y + room.height * place.y : Mathf.Min(start.y, room.yMax);
			if (hudVisible && drawer != Drawer.None && !player.IsRecorderBusy)
			{
				Rect box = DrawerRect(area);
				float beside = box.x - PanelGap - w;
				// On a narrow screen there is no room beside it.
				if (beside >= room.x && y < box.yMax && y + h > box.y) x = Mathf.Min(x, beside);
			}
			return new Rect(x, y, w, h);
		}

		private void PanelInput(Rect area, FloatingPanel panel)
		{
			Event e = Event.current;
			bool held = GUIUtility.hotControl == panel.ControlId;
			if (panel.Rect.width <= 0f)
			{
				if (held) GUIUtility.hotControl = 0;
				return;
			}
			switch (e.type)
			{
				case EventType.MouseDown:
					if (!GUI.enabled || e.button != 0 || !panel.Rect.Contains(e.mousePosition) || OverControls(e.mousePosition)) return;
					GUIUtility.hotControl = panel.ControlId;
					panel.From = e.mousePosition;
					panel.Grab = e.mousePosition - panel.Rect.position;
					panel.Moved = false;
					panel.Pressed = panel.ButtonAt != null ? panel.ButtonAt(e.mousePosition) : 0;
					windowOnTop = panel == windowPanel;
					e.Use();
					break;
				case EventType.MouseDrag:
					if (!held) return;
					e.Use();
					if (panel.Pressed != 0) return;
					if (!panel.Moved && (e.mousePosition - panel.From).sqrMagnitude < PanelDragStart * PanelDragStart) return;
					panel.Moved = true;
					Rect room = PanelRoom(area, panel.Rect.width, panel.Rect.height);
					Vector2 to = e.mousePosition - panel.Grab;
					panel.Move(new Vector2(Mathf.InverseLerp(room.x, room.xMax, to.x), Mathf.InverseLerp(room.y, room.yMax, to.y)));
					break;
				case EventType.MouseUp:
					if (!held) return;
					GUIUtility.hotControl = 0;
					e.Use();
					if (panel.Moved) panel.Save();
					else if (panel.Pressed != 0 && panel.ButtonAt(e.mousePosition) == panel.Pressed) panel.Press(panel.Pressed);
					panel.Pressed = 0;
					break;
			}
		}
	}
}
