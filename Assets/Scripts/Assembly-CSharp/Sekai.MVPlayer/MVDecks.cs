using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The player's ordinary decks (the tabs 01-05 of the game's deck screens; the MV-only deck is MVOnlyDeckCacheData and
	/// separate). The game keeps them on the server: its deck screens send a PutUserDeckRequest when they are left and
	/// take the decks back from the answer. Here that request is answered from a file beside the presets.
	/// </summary>
	public static class MVDecks
	{
		private class Store
		{
			public int main = 1;
			public List<UserDeck> decks = new List<UserDeck>();
		}

		private static Store store;

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.AppData, "mv_decks.json");

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		private static Store Data
		{
			get
			{
				if (store != null) return store;
				try
				{
					if (File.Exists(FilePath)) store = JsonConvert.DeserializeObject<Store>(File.ReadAllText(FilePath));
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
				return store ?? (store = new Store());
			}
		}

		/// <summary>The decks the account starts with: the saved ones, or one deck of Leo/need's four and Hatsune Miku.</summary>
		public static UserDeck[] Initial(long userId)
		{
			if (Data.decks.Count == 0)
			{
				var cards = new List<int>();
				foreach (int id in new[] { 1, 2, 3, 4, 21 })
				{
					MasterGameCharacter character = M.GetMasterGameCharacter(id);
					MasterCard card = character != null ? MVDeck.PickCard(character, character.UnitType) : null;
					if (card != null) cards.Add(card.id);
				}
				Data.decks.Add(cards.Count == 5 ? new UserDeck(userId, 1, "1", cards.ToArray()) : new UserDeck { userId = userId, deckId = 1, name = "1" });
			}
			foreach (UserDeck d in Data.decks) d.userId = userId;
			return Data.decks.OrderBy(d => d.deckId).ToArray();
		}

		public static int Main => Data.decks.Any(d => d.deckId == Data.main) ? Data.main : Data.decks.Count > 0 ? Data.decks.Min(d => d.deckId) : 1;

		/// <summary>The game's deck save, answered here: the changed decks replace the kept ones and go back to UserDataManager.</summary>
		public static void Answer(PutUserDeckRequest request)
		{
			if (request == null) return;
			foreach (UserDeckUpdate update in request.userDeckUpdates ?? new UserDeckUpdate[0])
			{
				if (update?.userDeck == null) continue;
				Data.decks.RemoveAll(d => d.deckId == update.userDeck.deckId);
				if (!update.isDeleted) Data.decks.Add(update.userDeck);
			}
			if (request.mainDeckId.HasValue && Data.decks.Any(d => d.deckId == request.mainDeckId.Value)) Data.main = request.mainDeckId.Value;
			UserDeck[] decks = Data.decks.OrderBy(d => d.deckId).ToArray();
			Users.UpdateAll(new SuiteUser { userDecks = decks });
			if (Users.Information?.userGamedata != null) Users.Information.userGamedata.deck = Main;
			try
			{
				string path = FilePath;
				File.WriteAllText(path + ".tmp", JsonConvert.SerializeObject(Data, Formatting.Indented));
				if (File.Exists(path)) File.Delete(path);
				File.Move(path + ".tmp", path);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}
	}
}
