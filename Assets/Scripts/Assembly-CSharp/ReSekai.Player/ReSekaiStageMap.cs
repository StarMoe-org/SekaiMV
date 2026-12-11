using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ReSekai
{
	/// <summary>
	/// The stage seen from above, for learning a formation: where each member stands and which way the body faces
	/// (the head mostly keeps to the audience, so it would hide the turns). The HUD draws it (ReSekaiStageMapHud.cs).
	/// Stage coordinates here are the audience's: x to their right, y away from them, in metres.
	/// </summary>
	public static class ReSekaiStageMap
	{
		/// <summary>Where the audience is on the map.</summary>
		public enum Side { Auto, Top, Bottom }

		public static readonly string[] SizeNames = { "小", "中", "大" };
		public static readonly string[] SideNames = { "自动", "观众在上", "观众在下" };

		/// <summary>Farther out than this a member is parked off the stage, not dancing.</summary>
		public const float MaxHalfX = 9f, MaxHalfY = 7f;

		private const string ShownPref = "PRACTICE_MAP";
		private const string SizePref = "PRACTICE_MAP_SIZE";
		private const string SidePref = "PRACTICE_MAP_SIDE";
		private const string PlaceXPref = "PRACTICE_MAP_X";
		private const string PlaceYPref = "PRACTICE_MAP_Y";

		private static bool loaded;
		private static bool shown;
		private static int size;
		private static Side side;
		private static Vector2 place;

		private static void Load()
		{
			if (loaded) return;
			loaded = true;
			shown = PlayerPrefs.GetInt(ShownPref, 0) != 0;
			size = Mathf.Clamp(PlayerPrefs.GetInt(SizePref, 1), 0, SizeNames.Length - 1);
			side = (Side)Mathf.Clamp(PlayerPrefs.GetInt(SidePref, 0), 0, SideNames.Length - 1);
			place = new Vector2(PlayerPrefs.GetFloat(PlaceXPref, -1f), PlayerPrefs.GetFloat(PlaceYPref, -1f));
		}

		public static bool Shown
		{
			get { Load(); return shown; }
			set { Load(); shown = value; PlayerPrefs.SetInt(ShownPref, value ? 1 : 0); }
		}

		/// <summary>Index into <see cref="SizeNames"/>.</summary>
		public static int Size
		{
			get { Load(); return size; }
			set { Load(); size = Mathf.Clamp(value, 0, SizeNames.Length - 1); PlayerPrefs.SetInt(SizePref, size); }
		}

		public static Side AudienceSide
		{
			get { Load(); return side; }
			set { Load(); side = value; PlayerPrefs.SetInt(SidePref, (int)value); }
		}

		/// <summary>Where the map was dragged to, 0..1 of the room it has each way; negative: where it starts out.</summary>
		public static Vector2 Place
		{
			get { Load(); return place; }
			set { Load(); place = value; }
		}

		public static void SavePlace()
		{
			PlayerPrefs.SetFloat(PlaceXPref, place.x);
			PlayerPrefs.SetFloat(PlaceYPref, place.y);
		}

		/// <summary>
		/// On its own the map keeps left and right as they are on screen: the plain picture is the audience's view (they
		/// are at the bottom), the mirrored one the dancer's (they are at the top).
		/// </summary>
		public static bool AudienceAtTop(bool mirrored) => AudienceSide == Side.Auto ? mirrored : AudienceSide == Side.Top;

		private static Vector2 ToStage(Vector3 world)
		{
			Vector3 p = Quaternion.Euler(0f, -ReSekaiPlayerApp.FrontYaw, 0f) * world;
			return new Vector2(p.x, p.z);
		}

		/// <summary>
		/// A member's place and the way the body faces (zero while it points at the floor or the ceiling). False when the
		/// member is not on the stage.
		/// </summary>
		public static bool TryRead(IReSekaiPlayer player, int index, out Vector2 at, out Vector2 facing)
		{
			at = facing = Vector2.zero;
			Sekai.Core.CharacterModel ch = player.GetCharacterAtIndex(index);
			if (ch == null || !ch.gameObject.activeInHierarchy) return false;
			Transform body = ch.Hip != null ? ch.Hip.transform : ch.transform;
			at = ToStage(body.position);
			Vector2 f = ToStage(body.forward);
			if (f.sqrMagnitude > 0.06f) facing = f.normalized;
			return Mathf.Abs(at.x) <= MaxHalfX && Mathf.Abs(at.y) <= MaxHalfY;
		}

		// ------------------------------------------------------------------ looks

		private static readonly Dictionary<int, Color> colors = new Dictionary<int, Color>();
		private static readonly Dictionary<int, string> names = new Dictionary<int, string>();
		/// <summary>For members without a colour in the game's tables.</summary>
		private static readonly Color[] spare =
			{ ReSekaiGui.Hex(0x4E9BFF), ReSekaiGui.Hex(0xFF8A4E), ReSekaiGui.Hex(0x6FD66B), ReSekaiGui.Hex(0xE86BC4), ReSekaiGui.Hex(0xF2D04A), ReSekaiGui.Hex(0xA98BFF) };

		private static Sekai.MasterDataManager Master => CP.SingletonMonoBehaviour<Sekai.MasterDataManager>.Instance;

		/// <summary>The character's own colour in the game.</summary>
		public static Color MemberColor(Sekai.Core.CharacterModel ch, int index)
		{
			if (colors.TryGetValue(ch.CharacterDataId, out Color known)) return known;
			Color color = spare[index % spare.Length];
			try
			{
				Sekai.MasterGameCharacterUnit unit = Master?.GetAllMasterGameCharacterUnit()
					?.FirstOrDefault(u => u.gameCharacterId == ch.CharacterDataId && !string.IsNullOrEmpty(u.colorCode));
				if (unit == null) return color;
				color = ReSekaiGui.Alpha(unit.Color, 1f);
			}
			catch (Exception)
			{
				return color;
			}
			return colors[ch.CharacterDataId] = color;
		}

		/// <summary>The given name (咲希), short enough for a dot; null when the game's table is not loaded.</summary>
		public static string MemberName(Sekai.Core.CharacterModel ch)
		{
			if (names.TryGetValue(ch.CharacterDataId, out string known)) return known;
			try
			{
				Sekai.MasterGameCharacter m = Master?.GetMasterGameCharacter(ch.CharacterDataId);
				string name = m == null ? null : !string.IsNullOrEmpty(m.givenName) ? m.givenName : m.firstName;
				if (string.IsNullOrEmpty(name)) return null;
				return names[ch.CharacterDataId] = name;
			}
			catch (Exception)
			{
				return null;
			}
		}
	}
}
