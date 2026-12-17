using System;
using System.Collections.Generic;
using System.Linq;

namespace Sekai.MVPlayer
{
	/// <summary>Built once per costume screen. Group by the character's own unit, then offer its distinct forms.</summary>
	internal sealed class MVPreviewMotionCatalog
	{
		private static readonly UnitType[] FormOrder =
		{
			UnitType.piapro, UnitType.light_sound, UnitType.idol, UnitType.street, UnitType.theme_park, UnitType.school_refusal
		};

		private static readonly string[] FormLabels = { "原始 VS", "L/n", "MMJ", "VBS", "W×S", "25时" };

		internal sealed class Group
		{
			public readonly string Name;
			public readonly List<Character> Characters = new List<Character>();

			public Group(UnitType unit)
			{
				Name = MVBootDashboard.UnitName(unit);
			}
		}

		internal sealed class Character
		{
			public readonly int Id;
			public readonly string Name;
			public readonly List<Form> Costume = new List<Form>();
			public readonly List<Form> Result = new List<Form>();

			public Character(MasterGameCharacter character)
			{
				Id = character.id;
				Name = character.FullName;
			}

			public List<Form> Forms(Model3dMotionType type) => type == Model3dMotionType.Costume ? Costume : Result;
		}

		internal sealed class Form
		{
			public readonly string Label;
			public readonly List<MVPreviewMotionSelection> Motions = new List<MVPreviewMotionSelection>();

			public Form(string label)
			{
				Label = label;
			}
		}

		public readonly List<Group> Groups = new List<Group>();

		public MVPreviewMotionCatalog(MasterDataManager master)
		{
			var units = (master.GetAllMasterGameCharacterUnit() ?? Enumerable.Empty<MasterGameCharacterUnit>())
				.ToLookup(unit => unit.gameCharacterId);
			foreach (var members in master.GetMasterGameCharacterList().OrderBy(c => c.id).GroupBy(c => c.UnitType))
			{
				if (Array.IndexOf(FormOrder, members.Key) < 0) continue;
				Group group = new Group(members.Key);
				Groups.Add(group);
				foreach (MasterGameCharacter member in members)
				{
					Character character = new Character(member);
					group.Characters.Add(character);
					foreach (MasterGameCharacterUnit characterUnit in units[member.id].OrderBy(u => Array.IndexOf(FormOrder, u.UnitType)))
					{
						int index = Array.IndexOf(FormOrder, characterUnit.UnitType);
						if (index < 0) continue;
						string label = FormLabels[index];
						string name = character.Name;
						if (member.UnitType == UnitType.piapro)
						{
							name += " · " + (characterUnit.UnitType == UnitType.piapro ? label : MVBootDashboard.UnitName(characterUnit.UnitType));
						}

						// Result bundles use the unit id, including all six forms of each virtual singer.
						Form result = new Form(label);
						result.Motions.Add(new MVPreviewMotionSelection(Model3dMotionType.Result, character.Id,
							$"model3d/motion/result/{characterUnit.id:00}", name + " · 演出结算"));
						character.Result.Add(result);

						// No borrowed/default rows: only forms with their own costume_setting entries are selectable.
						var rows = master.GetMasterGameCharacterUnit3DMotions(characterUnit.id, CharacterMotionType.costume_setting);
						if (rows.Count == 0) continue;
						Form costume = new Form(label);
						for (int i = 0; i < rows.Count; i++)
						{
							costume.Motions.Add(new MVPreviewMotionSelection(Model3dMotionType.Costume, character.Id,
								"character/motion/costume_setting/" + rows[i].assetbundleName, name + " · 服装预览", rows.Count > 1 ? i + 1 : 0));
						}
						character.Costume.Add(costume);
					}
				}
			}
		}
	}
}
