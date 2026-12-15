using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The account the MV player runs with (no server): every card and every 3D costume owned.
	/// Shape follows SekaiCP's CPMock; only the fields the MV path, the MV-only deck and the costume screen read are filled.
	/// </summary>
	public static class MVMock
	{
		public const long MockUserId = 1000000000000001L;

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		/// <summary>Builds the account from the loaded master data and hands it to UserDataManager.</summary>
		public static void Use(string masterDir)
		{
			SuiteUser s = Build(masterDir);
			Normalize(s);
			Users.UpdateAll(s);
			MVWardrobe.SetDefaults(s.userCharacterCostume3ds);   // with the costumes the player chose over them
			// The game's clock is the server's (TimeUtility.GetCurrentTimestamp = last server date + time since): without one
			// it reads 1970, and lists filtered by publishedAt (the costume screen's CostumeSelectViewUseCase) come out almost empty.
			M.SaveSystemData(new SystemResponse { serverDate = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() });
		}

		private static SuiteUser Build(string masterDir)
		{
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			var s = new SuiteUser();

			// --- cards: every card, trained when it can be (the deck and cut-ins only read ownership) ---
			Dictionary<CardRarityType, MasterCardRarity> rarities = M.GetMasterCardRarityMap();
			var cards = new List<UserCard>();
			foreach (MasterCard mc in M.GetMasterCardMap().Values.OrderBy(c => c.id))
			{
				rarities.TryGetValue(mc.RarityType, out MasterCardRarity r);
				bool trainable = r != null && r.trainingMaxLevel > 0;
				cards.Add(new UserCard
				{
					userId = MockUserId,
					cardId = mc.id,
					level = r == null ? 1 : (trainable ? r.trainingMaxLevel : r.maxLevel),
					skillLevel = r == null ? 1 : Math.Max(1, r.maxSkillLevel),
					masterRank = 5,
					specialTrainingStatus = trainable ? "done" : "not_doing",
					defaultImage = trainable ? "special_training" : "original",
					createdAt = now,
					episodes = new UserCardEpisode[0]
				});
			}
			s.userCards = cards.ToArray();

			// --- account ---
			s.userRegistration = new UserRegistration { userId = MockUserId, platform = "android", registeredAt = (ulong)now };
			s.userGamedata = new UserGamedata { userId = MockUserId, name = "SekaiMV", deck = 1, rank = 1 };
			s.userProfile = new UserProfile { word = string.Empty, profileImageType = "leader", twitterId = string.Empty };
			s.userDecks = MVDecks.Initial(MockUserId);   // the ordinary decks, as the game's deck screens last saved them
			s.userGamedata.deck = MVDecks.Main;
			s.userCharacters = M.GetMasterGameCharacterList().Select(c => new UserCharacter { userId = MockUserId, characterId = c.id, characterRank = 1 }).ToArray();
			s.userMusics = M.GetMasterMusicAllMap().Keys.Select(id => new UserMusic { musicId = id }).ToArray();
			// Every vocal owned, covers (another vocal) included: MusicUtility.IsOwnedMusicVocal reads this list.
			s.userMusicVocals = (M.GetMasterMusicVocalAll() ?? new MasterMusicVocal[0])
				.Select(v => new UserMusicVocal { musicId = v.musicId, musicVocalId = v.id }).ToList();

			// --- 3D costumes: every costume available (the costume screen reads a status per costume id; a missing one is an NRE) ---
			s.userCostume3dStatuses = M.GetMasterCostume3DMap().Keys
				.Select(id => new UserCostume3DStatus { costume3dId = id, status = CostumeStatus.available.ToString(), obtainedAt = now }).ToArray();

			// --- the costume each character wears per unit: the game's default 3D model setup (character3ds master) ---
			s.userCharacterCostume3ds = ReadCharacter3ds(masterDir)
				.Where(c => c.characterType == "game_character" && c.characterId > 0 && !string.IsNullOrEmpty(c.unit))
				.GroupBy(c => (c.characterId, c.unit)).Select(g => g.OrderBy(c => c.id).First())
				.Select(c => new UserCharacterCostume3D(c.characterId, c.unit, c.headCostume3dId, c.hairCostume3dId, c.bodyCostume3dId))
				.ToArray();
			return s;
		}

		/// <summary>character3ds.json of the synced master data (MasterDataManager has no getter for the whole table).</summary>
		private static MasterCharacter3D[] ReadCharacter3ds(string masterDir)
		{
			try
			{
				string path = Path.Combine(masterDir, "character3ds.json");
				if (!File.Exists(path))
				{
					Debug.LogError("[SekaiMV] character3ds.json missing: " + path);
					return new MasterCharacter3D[0];
				}
				return CP.BinarySerializer.Deserialize<MasterCharacter3D[]>(ReSekai.ReSekaiJson.JsonToMsgpack(File.ReadAllText(path))) ?? new MasterCharacter3D[0];
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return new MasterCharacter3D[0];
			}
		}

		/// <summary>The server sends [] for an empty list, never null; some managers only build their maps from a non-null array (from SekaiCP's CPStore).</summary>
		private static void Normalize(SuiteUser s)
		{
			foreach (System.Reflection.FieldInfo field in typeof(SuiteUser).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public))
			{
				if (field.FieldType.IsArray && field.GetValue(s) == null)
				{
					field.SetValue(s, Array.CreateInstance(field.FieldType.GetElementType(), 0));
				}
			}
		}
	}
}
