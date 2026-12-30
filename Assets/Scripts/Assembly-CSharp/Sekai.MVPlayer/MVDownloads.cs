using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using ReSekai;
using UnityEngine;
using D = ReSekai.ReSekaiDownloads;
using P = ReSekai.ReSekaiDownloadsPage;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// What SekaiMV downloads ahead (<see cref="ReSekaiDownloads"/>): songs, with the vocal versions and the line-up asked
	/// for, and costumes, the starred ones or all of a character.
	/// </summary>
	public static class MVDownloads
	{
		/// <summary>A 3D MV; a film of the same song is an item of its own.</summary>
		private const string Song = "song", Film = "song-2d", OriginalFilm = "song-original";

		public const string Costume = "costume", Starred = "starred";

		private const string Original = "original", Mine = "mine";

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static AssetBundleManager Bundles => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;

		// ------------------------------------------------------------------ songs

		private static string ItemOf(MVKind kind) => kind == MVKind.Stage ? Song : kind == MVKind.Film ? Film : OriginalFilm;

		/// <summary>The kind of MV an item is, none for costumes.</summary>
		public static MVKind KindOf(D.Item item) => item.kind == Song ? MVKind.Stage : item.kind == Film ? MVKind.Film : item.kind == OriginalFilm ? MVKind.Original : MVKind.None;

		/// <summary>The queue's or the downloaded item of an MV, null when there is none.</summary>
		public static D.Item Find(int musicId, MVKind kind) => D.Find(ItemOf(kind), musicId.ToString());

		/// <summary>All MVs that are downloaded.</summary>
		public static HashSet<(string music, MVKind kind)> Downloaded() => new HashSet<(string, MVKind)>(D.Downloaded.Where(i => KindOf(i) != MVKind.None).Select(i => (i.key, KindOf(i))));

		/// <summary>An MV with the given vocal versions; <paramref name="original"/>: its own members, else those the player has for it.</summary>
		public static D.Item SongItem(MasterMusicAll music, MVKind kind, IEnumerable<int> vocals, bool original)
		{
			if (kind != MVKind.Stage) original = true;   // a film has no members
			int[] ids = vocals.Where(v => v > 0 && MVCatalog.Fits(music.id, v, kind)).Distinct().OrderBy(v => v).ToArray();
			int all = MVCatalog.VocalsOf(music).Length;
			MasterMusicVocal one = ids.Length == 1 ? music.musicVocals?.FirstOrDefault(v => v != null && v.id == ids[0]) : null;
			string note = one != null ? one.caption + (all > 1 ? $"（{all} 个版本中的 1 个）" : string.Empty) : ids.Length == all ? $"全部 {all} 个演唱版本" : $"{all} 个演唱版本中的 {ids.Length} 个";
			return new D.Item
			{
				kind = ItemOf(kind), key = music.id.ToString(), title = music.music.title, note = MVCatalog.NameOf(kind) + "，" + (original ? note : note + "，自选成员"),
				options = "vocals=" + string.Join(",", ids) + ";cast=" + (original ? Original : Mine)
			};
		}

		/// <summary>The same, with the versions that are downloaded already: those stay when another one is added.</summary>
		public static D.Item SongWith(MasterMusicAll music, MVKind kind, int vocal, bool original)
		{
			D.Item before = D.DownloadedOf(ItemOf(kind), music.id.ToString());
			return SongItem(music, kind, before != null ? Vocals(before).Append(vocal) : new[] { vocal }, original);
		}

		public static bool Covers(D.Item have, D.Item want) => KindOf(want) != MVKind.None && Option(have, "cast") == Option(want, "cast") && !Vocals(want).Except(Vocals(have)).Any();

		private static IEnumerable<int> Vocals(D.Item item)
		{
			return Option(item, "vocals").Split(',').Select(v => int.TryParse(v, out int id) ? id : 0).Where(id => id > 0);
		}

		private static string Option(D.Item item, string name)
		{
			return (item.options ?? string.Empty).Split(';').Where(o => o.StartsWith(name + "=", StringComparison.Ordinal)).Select(o => o.Substring(name.Length + 1)).FirstOrDefault() ?? string.Empty;
		}

		/// <summary>Whether a list made before still holds: the player's own line-up of a song changes under the same options.</summary>
		public static string ListKey(D.Item item)
		{
			if (KindOf(item) != MVKind.Stage || Option(item, "cast") != Mine || !int.TryParse(item.key, out int id)) return null;
			if (MVDeck.IsFor(id)) return JsonConvert.SerializeObject(MVDeck.Slots) + JsonConvert.SerializeObject(MVDeck.Costumes);
			return JsonConvert.SerializeObject(MVPresets.SongMembers(MVDeck.SongKey(id)));
		}

		// ------------------------------------------------------------------ costumes

		/// <summary>The starred costumes, or all of a character; the options change when there are more of them.</summary>
		public static D.Item CostumeItem(string key, bool colours = false)
		{
			int count = Costumes(key).Count;
			if (count == 0) return null;
			string title = key == Starred ? "收藏的服装" : CharacterName(int.Parse(key)) + "的全部服装";
			return new D.Item { kind = Costume, key = key, title = title, note = colours ? "服装、发型和头饰，全部配色" : "服装、发型和头饰，仅默认配色", options = (colours ? "colours=all;count=" : "colours=first;count=") + count + (key == Starred ? ";stars=" + CostumeFavorites.Version : string.Empty) };
		}

		public static string CharacterName(int id)
		{
			MasterGameCharacter c = M.GetMasterGameCharacter(id);
			return c == null ? "?" : (c.firstName ?? string.Empty) + (c.givenName ?? string.Empty);
		}

		private static List<MasterCostume3D> Costumes(string key)
		{
			long now = TimeUtility.GetCurrentTimestamp();
			IEnumerable<MasterCostume3D> all = M.GetMasterCostume3DMap().Values.Where(c => c != null && MVSelectionSettings.IsCostumePublished(c, now));
			if (key == Starred) return all.Where(c => CostumeFavorites.Has(c)).ToList();
			return int.TryParse(key, out int character) ? all.Where(c => c.characterId == character).ToList() : new List<MasterCostume3D>();
		}

		/// <summary>The models and colour textures of costumes, as LiveCharacterModelData.GetAssetBundleNames names them, for every unit's version.</summary>
		private static List<string> CostumeBundles(IEnumerable<MasterCostume3D> costumes, bool colours)
		{
			var names = new HashSet<string>();
			foreach (MasterCostume3D costume in costumes)
			{
				MasterGameCharacter character = M.GetMasterGameCharacter(costume.characterId);
				if (character == null) continue;
				foreach (MasterCostume3DModel model in M.GetMasterCostume3DModels(costume.id) ?? Array.Empty<MasterCostume3DModel>())
				{
					string bundle = model?.assetbundleName;
					if (string.IsNullOrEmpty(bundle)) continue;
					bool coloured = colours && !string.IsNullOrEmpty(model.colorAssetbundleName);
					switch (costume.CostumePartType)
					{
					case CostumePartType.body:
						names.Add(AssetBundleNames.GetLiveCharacterBodyModelName(character, bundle));
						if (coloured) names.Add(AssetBundleNames.GetLiveCharacterColorTextureName(character, bundle, model.colorAssetbundleName));
						break;
					case CostumePartType.hair:
						names.Add(AssetBundleNames.GetLiveCharacterFaceModelName(bundle));
						// The same hair under an accessory that takes its place in part.
						foreach (HeadCostume3dAssetbundleType type in new[] { HeadCostume3dAssetbundleType.head_all, HeadCostume3dAssetbundleType.head_front, HeadCostume3dAssetbundleType.head_back, HeadCostume3dAssetbundleType.head_only })
						{
							names.Add($"live_pv/model/characterv2/face/{bundle}_{type}");
							names.Add($"live_pv/model/character/face/{bundle}_{type}");
						}
						break;
					case CostumePartType.head:
						if (model.HeadCostume3dAssetbundleType == HeadCostume3dAssetbundleType.head_and_hair)
						{
							names.Add(AssetBundleNames.GetLiveCharacterFaceModelName(bundle, model.HeadCostume3dAssetbundleType));
							break;
						}
						names.Add(AssetBundleNames.GetLiveHeadOptionalModelName(bundle));
						if (coloured) names.Add(AssetBundleNames.GetLiveHeadOptionalColorTextureName(bundle, model.colorAssetbundleName));
						break;
					}
				}
			}
			return names.Where(n => !string.IsNullOrEmpty(n) && Bundles.ExistsBundleFile(n)).ToList();
		}

		// ------------------------------------------------------------------ for the queue

		public static async UniTask<List<string>> List(D.Item item, Func<List<string>, UniTask> fetch, CancellationToken ct)
		{
			if (item.kind == Costume)
			{
				List<string> names = CostumeBundles(Costumes(item.key), Option(item, "colours") == "all");
				if (names.Count == 0) throw new Exception("没有这些服装了");
				return names;
			}
			if (!int.TryParse(item.key, out int id)) throw new Exception("没有这首歌");
			int[] vocals = Vocals(item).Where(v => M.GetMasterMusicVocal(v) != null).ToArray();
			MVKind mv = KindOf(item);
			if (vocals.Length == 0) vocals = new[] { MVVocalSelection.Resolve(M.GetMasterMusicAll(id), mv) };
			return await MVDownloadList.SongAsync(id, mv, vocals, Option(item, "cast") != Mine, fetch, ct);
		}

		/// <summary>An item as the page's own buttons make it (the remote control).</summary>
		public static D.Item Make(string kind, string key)
		{
			if (kind == Costume) return key == Starred || (int.TryParse(key, out int character) && M.GetMasterGameCharacter(character) != null) ? CostumeItem(key) : null;
			MVKind mv = MVCatalog.Kinds.FirstOrDefault(k => ItemOf(k) == kind);
			MasterMusicAll music = mv != MVKind.None && int.TryParse(key, out int id) ? M.GetMasterMusicAll(id) : null;
			if (music?.musicVocals == null) return null;
			// "song" is any MV of a song without a 3D one.
			if (mv == MVKind.Stage && !MVCatalog.Has(music.id, mv)) mv = MVCatalog.FirstOf(music.id);
			return !MVCatalog.Has(music.id, mv) ? null : SongWith(music, mv, MVVocalSelection.Resolve(music, mv), MVSelectionSettings.OriginalMember);
		}

		/// <summary>MVs that were played without the queue: their first small file, or their film, is here.</summary>
		public static IEnumerable<D.Item> PlayedBefore(IEnumerable<MasterMusicAll> musics)
		{
			bool IsHere(MasterMusicAll m, MVKind kind, int vocal) => D.IsHere(kind == MVKind.Stage ? AssetBundleNames.GetMusicVideoDataBundleName(m.id) : MVCatalog.FilmBundle(m.id, vocal, kind));
			return musics.Where(m => m.musicVocals != null).SelectMany(m => MVCatalog.Kinds.Where(k => MVCatalog.Has(m.id, k)).Select(k => (music: m, kind: k, vocal: MVVocalSelection.Resolve(m, k))))
				.Where(x => x.vocal != 0 && IsHere(x.music, x.kind, x.vocal)).Select(x => SongItem(x.music, x.kind, new[] { x.vocal }, MVSelectionSettings.OriginalMember)).ToList();
		}

		/// <summary>批量下载's tabs. The list page says which songs it lists, and the kind of MV each is listed with.</summary>
		public static P.Batch[] Batches(Func<IEnumerable<MasterMusicAll>> musics, Func<IEnumerable<(MasterMusicAll music, MVKind kind)>> shown, Func<string> shownName)
		{
			var vocals = new P.Choice { Title = "演唱版本", Labels = new[] { "仅默认版本", "全部版本" } };
			var cast = new P.Choice { Title = "成员和服装", Labels = new[] { "原版", "我保存的阵容" } };
			List<D.Item> Songs(IEnumerable<(MasterMusicAll music, MVKind kind)> list) => list.Where(x => x.music.musicVocals != null && MVCatalog.Has(x.music.id, x.kind))
				.Select(x => SongItem(x.music, x.kind, vocals.Selected == 1 ? MVCatalog.VocalsOf(x.music).Select(v => v.id) : new[] { MVVocalSelection.Resolve(x.music, x.kind) }, cast.Selected == 0)).ToList();
			IEnumerable<(MasterMusicAll, MVKind)> Of(MVKind kind) => musics().Select(m => (m, kind));
			var colours = new P.Choice { Title = "配色", Labels = new[] { "仅默认配色", "全部配色" } };
			List<D.Item> One(string key) => new[] { CostumeItem(key, colours.Selected == 1) }.Where(i => i != null).ToList();
			return new[]
			{
				new P.Batch
				{
					Name = "歌曲", Unit = "首", Nothing = "这个范围里的歌曲都已下载或在队列里", Choices = new[] { vocals, cast },
					Ranges = new[]
					{
						new P.Range { Name = () => "收藏的歌曲", Empty = "还没有收藏歌曲，可在歌曲页点「收藏」", Items = () => Songs(musics().Where(m => MVFavorites.Has(m.id)).Select(m => (m, MVCatalog.FirstOf(m.id)))) },
						new P.Range { Name = () => "歌曲页当前列表" + shownName(), Items = () => Songs(shown()) },
						new P.Range { Name = () => "全部 3D MV", Items = () => Songs(Of(MVKind.Stage)) },
						new P.Range { Name = () => "全部 2D MV", Items = () => Songs(Of(MVKind.Film)) },
						new P.Range { Name = () => "全部原版 MV", Items = () => Songs(Of(MVKind.Original)) }
					}
				},
				new P.Batch
				{
					Name = "服装", Unit = "项", Go = "下载所选服装", Many = true, ManyLabel = "服装、发型和头饰，可选择多项", Choices = new[] { colours }, Nothing = "所选的服装都已下载或在队列里",
					Ranges = new[] { new P.Range { Name = () => "收藏的服装", Empty = "还没有收藏服装", Items = () => One(Starred) } }
						.Concat(Enumerable.Range(1, 26).Select(id => new P.Range { Name = () => CharacterName(id), Items = () => One(id.ToString()) })).ToArray()
				}
			};
		}
	}
}
