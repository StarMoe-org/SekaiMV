using System.Collections.Generic;
using System.Linq;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// What each character wears when nothing else is chosen: the game's own setting, one costume per character and unit
	/// version (UserCharacterCostume3D; the game's costume screen changes it and every 3D screen reads it). There is no
	/// server here, so the costumes the player chose are kept in <see cref="MVPresets"/> (the same list a costume picked
	/// for an MV slot goes to) and laid over the game's defaults in UserDataManager.
	/// </summary>
	public static class MVWardrobe
	{
		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		/// <summary>The game's default 3D model setup (character3ds master), as MVMock built it.</summary>
		private static UserCharacterCostume3D[] defaults = new UserCharacterCostume3D[0];

		public static void SetDefaults(UserCharacterCostume3D[] fromMaster)
		{
			defaults = fromMaster ?? new UserCharacterCostume3D[0];
			Apply();
		}

		/// <summary>Puts the kept costumes over the defaults and hands the list to the game (it replaces its whole list).</summary>
		public static void Apply()
		{
			if (defaults.Length == 0 || Users == null) return;
			var list = new List<UserCharacterCostume3D>(defaults.Length);
			foreach (UserCharacterCostume3D d in defaults)
			{
				MVPresets.Costume kept = MVPresets.WornBy(d.characterId, d.unit);
				list.Add(kept == null ? d : new UserCharacterCostume3D(d.characterId, d.unit, kept.head, kept.hair, kept.body));
			}
			Users.UpdateAll(new SuiteUser { userCharacterCostume3ds = list.ToArray() });
		}

		/// <summary>
		/// The game's costume screen confirmed a costume for a character (its UserCharacterCostume3DRequest, answered here
		/// instead of by the server): this is the character's own costume, what the ordinary decks show and what an MV slot
		/// gets when a character is put into it. The costumes of the MV-only deck are a separate setting (as in the game) and
		/// are not touched.
		/// </summary>
		public static void Change(int characterId, UnitType unit, int head, int hair, int body)
		{
			string name = unit.ToString();
			MVPresets.RememberWorn(characterId, name, new MVPresets.Costume { head = head, hair = hair, body = body, unit = name });
			Apply();
		}

		/// <summary>Back to the game's default costume for that character and unit version.</summary>
		public static void Reset(int characterId, UnitType unit)
		{
			MVPresets.ForgetWorn(characterId, unit.ToString());
			Apply();
		}

		public static bool IsChanged(int characterId, UnitType unit)
		{
			return MVPresets.WornBy(characterId, unit.ToString()) != null;
		}

		/// <summary>The body costume the character wears now in that unit version (0 when the game has none).</summary>
		public static int WornBody(int characterId, UnitType unit)
		{
			return Users?.GetCharacterCostume3D(characterId, unit)?.bodyCostume3dId ?? 0;
		}
	}
}
