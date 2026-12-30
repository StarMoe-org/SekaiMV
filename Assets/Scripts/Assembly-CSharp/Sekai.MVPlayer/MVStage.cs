using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Core;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The MVs that bring everybody on stage (ペンタトニック, エメラルド): the line-up of six and the other twenty characters.
	/// The master data only names the six; the others and their order come from the MV's own data (mv_data, a few KB, read
	/// when the song is picked). Each of the 26 is a slot like any other (MVDeck), and each character is there once.
	/// </summary>
	public static class MVStage
	{
		/// <summary>The characters an MV is made for: the line-up's, then the others', in the order of their slots.</summary>
		public sealed class Cast
		{
			public int[] Mains = new int[0];
			public int[] Others = new int[0];
		}

		/// <summary>An MV with this many models has one of each character (BootAssetUtility.CreateMembersMaxCharacter).</summary>
		public const int Everybody = 26;

		private static readonly Cast None = new Cast();
		private static readonly Dictionary<int, Cast> known = new Dictionary<int, Cast>();
		private static float nextTry;

		/// <summary>Counted up when one more is known.</summary>
		public static int Version { get; private set; }

		private static bool loading;

		/// <summary>Who else is on stage; nobody in most MVs, or while it is not known yet.</summary>
		public static Cast Of(int musicId) => known.TryGetValue(musicId, out Cast cast) ? cast : None;

		/// <summary>Only an MV with six in the line-up can have more; those need their data read first.</summary>
		public static bool Knows(int musicId) => known.ContainsKey(musicId) || !MVDeck.Is6MemberMv(musicId);

		/// <summary>Called every frame until the MV is known.</summary>
		public static void Tick(int musicId, bool online)
		{
			if (loading || Time.realtimeSinceStartup < nextTry || Knows(musicId)) return;
			ReadAsync(musicId, online).Forget();
		}

		private static async UniTaskVoid ReadAsync(int musicId, bool online)
		{
			loading = true;
			nextTry = Time.realtimeSinceStartup + 5f;
			try
			{
				string bundle = AssetBundleNames.GetMusicVideoDataBundleName(musicId);
				List<string> missing = MVCdn.GetMissingBundles(new List<string> { bundle });
				if (missing.Count > 0)
				{
					if (!online) return;
					await MVCdn.DownloadBundlesAsync(missing, null, CancellationToken.None);
				}
				known[musicId] = Read(AssetBundleUtility.LoadAsset<MusicVideoData>(bundle, "data", disposeAssetBundle: true).CharacterInfos);
				Version++;
				nextTry = 0f;
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiMV] cast of {musicId}: {ex.Message}");
			}
			finally
			{
				loading = false;
			}
		}

		private static Cast Read(IList<Core.CharacterInfo> infos)
		{
			if (infos == null || infos.Count != Everybody) return None;
			return new Cast { Mains = infos.Where(x => !x.IsInsertCharacter).Select(x => x.Id).ToArray(), Others = infos.Where(x => x.IsInsertCharacter).Select(x => x.Id).ToArray() };
		}

		/// <summary>
		/// Everybody once. The line-up stays as it is; of the others, whoever is missing takes a place that is empty or whose
		/// character is there already: their own, else (the game's rule) the place of the member who took theirs.
		/// </summary>
		public static int[] Everyone(Cast cast, IList<int> now)
		{
			int first = cast.Mains.Length;
			int[] all = now.ToArray();
			var there = new HashSet<int>(all.Take(first));
			for (int i = first; i < all.Length; i++)
			{
				if (all[i] == 0 || !there.Add(all[i])) all[i] = 0;
			}
			void Take(int place, int character)
			{
				if (all[place] == 0 && character != 0 && there.Add(character)) all[place] = character;
			}
			for (int i = first; i < all.Length; i++) Take(i, cast.Others[i - first]);
			for (int slot = 0; slot < first; slot++)
			{
				int home = Array.IndexOf(cast.Others, all[slot]);
				if (home >= 0) Take(first + home, cast.Mains.Skip(slot).Take(1).Concat(cast.Mains).FirstOrDefault(id => !there.Contains(id)));
			}
			for (int i = first; i < all.Length; i++) Take(i, cast.Mains.Concat(cast.Others).FirstOrDefault(id => !there.Contains(id)));
			return all;
		}

		/// <summary>After a change that reached only some slots (a line-up of six, the game's own deck screen).</summary>
		public static void Settle(int musicId)
		{
			Cast cast = Of(musicId);
			if (cast.Others.Length == 0) return;
			int[] now = MVDeck.Characters(musicId), all = Everyone(cast, now);
			MVDeck.Fill(Enumerable.Range(0, all.Length).Where(i => all[i] != now[i]).ToDictionary(i => i, i => all[i]));
		}

		/// <summary>
		/// The loading MV's models beside the line-up, from their slots. An MV started on the game's own screens has the
		/// line-up of those; the others come from the slots only when the slots are this song's.
		/// </summary>
		public static void Arrange(int musicId, LiveCharacterModelData[] members, IList<Core.CharacterInfo> infos)
		{
			Cast cast = known[musicId] = Read(infos);
			int first = cast.Mains.Length;
			if (cast.Others.Length == 0 || members.Length != infos.Count || members.Take(first).Any(m => m?.Character == null)) return;
			if (!MVLaunch.ReturnToNative && !MVDownloadList.Listing) MVDeck.LoadSlots(musicId);
			int[] slots = MVDeck.IsFor(musicId) ? MVDeck.Characters(musicId) : new int[members.Length];
			int[] all = Everyone(cast, members.Take(first).Select(m => m.Character.id).Concat(slots.Skip(first)).ToList());
			for (int i = first; i < all.Length; i++)
			{
				members[i] = all[i] == slots[i] ? MVDeck.Model(i) : new LiveCharacterModelData(infos.First(x => x.Id == all[i]));
			}
		}
	}
}
