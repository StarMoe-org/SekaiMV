using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MessagePack;
using Newtonsoft.Json;
using ReSekai;
using Sekai.ApiData;

namespace Sekai.MVPlayer
{
	public sealed class MVServerBundle
	{
		public AssetBundleElement Element;
		public string Url;
	}

	/// <summary>
	/// What another region has, worked out from its tables and Japan's: what Japan has not, whole, and which of Japan's
	/// costumes and songs it has too, with its names and dates. A costume counts as Japan's when Japan has the same model in
	/// the same colour for the same character and unit. Model numbers are the same in all
	/// regions, costume ids are not, so the ids are made anew from the model number (<see cref="NewId"/>): they stay the
	/// same whatever either region adds later. Plain data and files, runs off the main thread.
	/// </summary>
	public sealed class MVServerCostumes
	{
		/// <summary>Counted up when the rules below change: saved results are made again.</summary>
		public const string Rules = "6";

		public static readonly string[] Tables =
		{
			"costume3ds", "costume3dGroups", "costume3dColors", "compactCostume3dModels", "costume3dModelDefaultHairs", "costume3dModelNotAvailablePatterns"
		};

		/// <summary>The global version's tables have Japan's columns: names, characters and colours are in the costume's own row.</summary>
		public static readonly string[] GlobalTables = { "costume3ds", "costume3dModels", "costume3dModelDefaultHairs", "costume3dModelNotAvailablePatterns" };

		/// <summary>Between the region and the name of a picture: the regions and Japan use some of the same names for different ones.</summary>
		public const char PictureMark = ':';

		private const string ModelRoot = "live_pv/model/character";
		public const string LiveShaders = "shader/live";
		public const int FirstId = 1_000_000_000;

		public MasterCostume3D[] Costumes;
		public MasterCostume3DModel[] Models;
		public MasterCostume3dModelDefaultHair[] DefaultHairs;
		public MasterCostume3dModelNotAvailablePattern[] NotAvailable;
		public List<MVServerBundle> Bundles;

		/// <summary>Japan's costumes this region has too, by Japan's id.</summary>
		public Dictionary<int, SharedCostume> Shared;

		public struct SharedCostume
		{
			public string Name;
			public long Published;
		}

		public MasterMusicAll[] Songs;
		public MasterMusicCategory[] SongCategories;
		public MasterOutsideCharacter[] Singers;

		/// <summary>Every song of the region, Japan's or not.</summary>
		public Dictionary<int, MVServerSongs.Song> AllSongs;

		/// <summary>Versions sung only here, of songs Japan has.</summary>
		public MasterMusicVocal[] Vocals;

		/// <summary>The sound files of all versions it has.</summary>
		public HashSet<string> VocalNames;

		/// <summary>The versions it was made from.</summary>
		public string Key;

		public static int NewId(int number, int characterId, int colorId, int part) => FirstId + number * 10_000 + characterId * 100 + colorId * 10 + part;

		/// <summary>The last three digits are the character, as in the game's own group ids.</summary>
		public static int NewGroupId(int number, int characterId) => FirstId + number * 1000 + characterId;

		// ---------------------------------------------------------------- the other region's bundle list

		/// <summary>The same out of a mirror's index: everything is at one place there.</summary>
		public static List<MVServerBundle> Choose(AssetBundleInfo index, string server, string root, bool hasHashes)
		{
			var all = new Dictionary<string, MVServerBundle>(StringComparer.Ordinal);
			foreach (AssetBundleElement e in index.bundles.Values)
			{
				e.cacheDirectoryName = $"{ReSekaiPaths.ServerPrefix}{server}/{e.cacheDirectoryName}";
				all[e.bundleName] = new MVServerBundle { Element = e, Url = root + e.bundleName + (string.IsNullOrEmpty(e.hash) ? string.Empty : "?h=" + e.hash) };
				// The game's own list has none on the servers in China, Taiwan and Korea, and a file is named by its crc then: the same name from either source.
				if (!hasHashes && e.crc != 0u) e.hash = string.Empty;
			}
			return Choose(all);
		}

		/// <summary>The character models and song bundles of the game's manifest, with what they depend on. Its elements carry a folder each (downloadPath).</summary>
		public static List<MVServerBundle> ReadManifest(byte[] bytes, string server, string root)
		{
			var all = new Dictionary<string, MVServerBundle>(StringComparer.Ordinal);
			int at = 0;
			int fields = MessagePackBinary.ReadMapHeader(bytes, at, out int size);
			at += size;
			for (int f = 0; f < fields; f++)
			{
				string field = MessagePackBinary.ReadString(bytes, at, out size);
				at += size;
				if (field != "bundles")
				{
					at += MessagePackBinary.ReadNextBlock(bytes, at);
					continue;
				}
				int count = MessagePackBinary.ReadMapHeader(bytes, at, out size);
				at += size;
				for (int i = 0; i < count; i++)
				{
					at += MessagePackBinary.ReadNextBlock(bytes, at);
					MVServerBundle b = ReadElement(bytes, ref at, server, root);
					all[b.Element.bundleName] = b;
				}
			}
			return Choose(all);
		}

		private static List<MVServerBundle> Choose(Dictionary<string, MVServerBundle> all)
		{
			var result = new List<MVServerBundle>();
			var seen = new HashSet<string>(StringComparer.Ordinal);
			var next = new Stack<string>(all.Keys.Where(n => n.StartsWith(ModelRoot, StringComparison.Ordinal) || MVServerSongs.IsSongBundle(n)));
			while (next.Count > 0)
			{
				string name = next.Pop();
				if (!seen.Add(name) || !all.TryGetValue(name, out MVServerBundle b)) continue;
				result.Add(b);
				foreach (string d in b.Element.dependencies ?? Array.Empty<string>()) next.Push(d);
			}
			return result;
		}

		/// <summary>The part of the global version's host names that changes, from its answer about an app version.</summary>
		public static string ReadHost(byte[] bytes)
		{
			int at = 0, fields = MessagePackBinary.ReadMapHeader(bytes, at, out int size);
			at += size;
			for (int f = 0; f < fields; f++)
			{
				string field = MessagePackBinary.ReadString(bytes, at, out size);
				at += size;
				if (field == "assetbundleHostHash")
				{
					string host = MessagePackBinary.ReadString(bytes, at, out size);
					// It becomes part of an address.
					if (!string.IsNullOrEmpty(host) && host.All(c => c >= '0' && c <= '9' || c >= 'a' && c <= 'z')) return host;
					break;
				}
				at += MessagePackBinary.ReadNextBlock(bytes, at);
			}
			throw new InvalidDataException("no host name");
		}

		private static MVServerBundle ReadElement(byte[] bytes, ref int at, string server, string root)
		{
			var e = new AssetBundleElement();
			string path = string.Empty;
			int fields = MessagePackBinary.ReadMapHeader(bytes, at, out int size);
			at += size;
			for (int f = 0; f < fields; f++)
			{
				string field = MessagePackBinary.ReadString(bytes, at, out size);
				at += size;
				if (MessagePackBinary.IsNil(bytes, at))
				{
					at++;
					continue;
				}
				size = 0;
				switch (field)
				{
				case "bundleName": e.bundleName = MessagePackBinary.ReadString(bytes, at, out size); break;
				case "cacheFileName": e.cacheFileName = MessagePackBinary.ReadString(bytes, at, out size); break;
				// In the folder of this region (ReSekaiPaths.BundleFolder).
				case "cacheDirectoryName": e.cacheDirectoryName = $"{ReSekaiPaths.ServerPrefix}{server}/{MessagePackBinary.ReadString(bytes, at, out size)}"; break;
				case "hash": e.hash = MessagePackBinary.ReadString(bytes, at, out size); break;
				case "category": e.category = MessagePackBinary.ReadString(bytes, at, out size); break;
				case "downloadPath": path = MessagePackBinary.ReadString(bytes, at, out size); break;
				case "crc": e.crc = MessagePackBinary.ReadUInt32(bytes, at, out size); break;
				case "fileSize": e.fileSize = MessagePackBinary.ReadInt64(bytes, at, out size); break;
				case "dependencies":
					e.dependencies = new string[MessagePackBinary.ReadArrayHeader(bytes, at, out size)];
					at += size;
					for (int i = 0; i < e.dependencies.Length; i++)
					{
						e.dependencies[i] = MessagePackBinary.ReadString(bytes, at, out size);
						at += size;
					}
					size = 0;
					break;
				default: size = MessagePackBinary.ReadNextBlock(bytes, at); break;
				}
				at += size;
			}
			// Part of the other region's app package or not, here it is always a download.
			return new MVServerBundle { Element = e, Url = path.Length == 0 ? root + e.bundleName : $"{root}{path}/{e.bundleName}" };
		}

		public static byte[] WriteBundles(List<MVServerBundle> list)
		{
			using (var stream = new MemoryStream())
			using (var w = new BinaryWriter(stream))
			{
				w.Write(list.Count);
				foreach (MVServerBundle b in list)
				{
					AssetBundleElement e = b.Element;
					w.Write(b.Url);
					w.Write(e.bundleName);
					w.Write(e.cacheFileName ?? string.Empty);
					w.Write(e.cacheDirectoryName ?? string.Empty);
					w.Write(e.hash ?? string.Empty);
					w.Write(e.category ?? string.Empty);
					w.Write(e.crc);
					w.Write(e.fileSize);
					w.Write(e.dependencies?.Length ?? 0);
					foreach (string d in e.dependencies ?? Array.Empty<string>()) w.Write(d);
				}
				w.Flush();
				return stream.ToArray();
			}
		}

		private static List<MVServerBundle> ReadBundles(BinaryReader r)
		{
			int count = r.ReadInt32();
			var list = new List<MVServerBundle>(count);
			for (int i = 0; i < count; i++)
			{
				string url = r.ReadString();
				var e = new AssetBundleElement
				{
					bundleName = r.ReadString(), cacheFileName = r.ReadString(), cacheDirectoryName = r.ReadString(), hash = r.ReadString(),
					category = r.ReadString(), crc = r.ReadUInt32(), fileSize = r.ReadInt64(), dependencies = new string[r.ReadInt32()]
				};
				for (int d = 0; d < e.dependencies.Length; d++) e.dependencies[d] = r.ReadString();
				list.Add(new MVServerBundle { Element = e, Url = url });
			}
			return list;
		}

		// ---------------------------------------------------------------- the result on disk

		public byte[] Save(string key)
		{
			using (var stream = new MemoryStream())
			using (var w = new BinaryWriter(stream))
			{
				w.Write(key);
				void Block(byte[] data)
				{
					w.Write(data.Length);
					w.Write(data);
				}
				Block(CP.BinarySerializer.Serialize(Costumes));
				Block(CP.BinarySerializer.Serialize(Models));
				Block(CP.BinarySerializer.Serialize(DefaultHairs));
				Block(CP.BinarySerializer.Serialize(NotAvailable));
				Block(WriteBundles(Bundles));
				w.Write(Songs.Length);
				foreach (MasterMusicAll song in Songs) Block(CP.BinarySerializer.Serialize(song));   // no formatter for a list of them
				Block(CP.BinarySerializer.Serialize(SongCategories));
				Block(CP.BinarySerializer.Serialize(Singers));
				Block(CP.BinarySerializer.Serialize(Vocals));
				w.Write(Shared.Count);
				foreach (KeyValuePair<int, SharedCostume> c in Shared)
				{
					w.Write(c.Key);
					w.Write(c.Value.Name ?? string.Empty);
					w.Write(c.Value.Published);
				}
				w.Write(AllSongs.Count);
				foreach (KeyValuePair<int, MVServerSongs.Song> s in AllSongs)
				{
					w.Write(s.Key);
					w.Write(s.Value.Title ?? string.Empty);
					w.Write(s.Value.Published);
					w.Write((byte)s.Value.Kinds);
				}
				w.Write(VocalNames.Count);
				foreach (string name in VocalNames) w.Write(name);
				w.Flush();
				return stream.ToArray();
			}
		}

		/// <summary>The saved result, null when it was made from other versions or cannot be read.</summary>
		public static MVServerCostumes Load(string file, string key)
		{
			if (!File.Exists(file)) return null;
			try
			{
				using (var r = new BinaryReader(new MemoryStream(File.ReadAllBytes(file))))
				{
					if (r.ReadString() != key) return null;
					byte[] Block() => r.ReadBytes(r.ReadInt32());
					var set = new MVServerCostumes
					{
						Costumes = CP.BinarySerializer.Deserialize<MasterCostume3D[]>(Block()),
						Models = CP.BinarySerializer.Deserialize<MasterCostume3DModel[]>(Block()),
						DefaultHairs = CP.BinarySerializer.Deserialize<MasterCostume3dModelDefaultHair[]>(Block()),
						NotAvailable = CP.BinarySerializer.Deserialize<MasterCostume3dModelNotAvailablePattern[]>(Block()),
						Bundles = ReadBundles(new BinaryReader(new MemoryStream(Block()))),
						Songs = Enumerable.Range(0, r.ReadInt32()).Select(_ => CP.BinarySerializer.Deserialize<MasterMusicAll>(Block())).ToArray(),
						SongCategories = CP.BinarySerializer.Deserialize<MasterMusicCategory[]>(Block()),
						Singers = CP.BinarySerializer.Deserialize<MasterOutsideCharacter[]>(Block()),
						Vocals = CP.BinarySerializer.Deserialize<MasterMusicVocal[]>(Block()),
						Shared = new Dictionary<int, SharedCostume>(), AllSongs = new Dictionary<int, MVServerSongs.Song>(), VocalNames = new HashSet<string>(StringComparer.Ordinal)
					};
					for (int n = r.ReadInt32(); n > 0; n--) set.Shared[r.ReadInt32()] = new SharedCostume { Name = r.ReadString(), Published = r.ReadInt64() };
					for (int n = r.ReadInt32(); n > 0; n--) set.AllSongs[r.ReadInt32()] = new MVServerSongs.Song { Title = r.ReadString(), Published = r.ReadInt64(), Kinds = (MVKind)r.ReadByte() };
					for (int n = r.ReadInt32(); n > 0; n--) set.VocalNames.Add(r.ReadString());
					return set;
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[MVServers] saved costumes unreadable: " + ex.Message);
				return null;
			}
		}

		// ---------------------------------------------------------------- reading the tables

		/// <summary>One row at a time, as a map that is used again for the next: the tables have over 100,000 rows.</summary>
		private static IEnumerable<Dictionary<string, object>> Rows(string folder, string table)
		{
			using (JsonTextReader r = Open(folder, table))
			{
				var row = new Dictionary<string, object>();
				string name = null;
				while (r.Read())
				{
					switch (r.TokenType)
					{
					case JsonToken.StartObject: row.Clear(); break;
					case JsonToken.PropertyName: name = (string)r.Value; break;
					case JsonToken.EndObject: yield return row; break;
					case JsonToken.StartArray: case JsonToken.EndArray: case JsonToken.Null: break;
					default: row[name] = r.Value; break;
					}
				}
			}
		}

		internal static JsonTextReader Open(string folder, string table) =>
			new JsonTextReader(new StreamReader(ReSekaiTables.Open(folder, table))) { DateParseHandling = DateParseHandling.None };

		private static int Int(Dictionary<string, object> row, string name) => row.TryGetValue(name, out object v) ? Convert.ToInt32(v) : 0;

		private static long Long(Dictionary<string, object> row, string name) => row.TryGetValue(name, out object v) ? Convert.ToInt64(v) : 0L;

		private static string Text(Dictionary<string, object> row, string name) => row.TryGetValue(name, out object v) ? v as string : null;

		private struct Model
		{
			public int CostumeId;
			public string Unit, Name, Color, Head, Part, Thumbnail;
		}

		/// <summary>The model table as a plain list.</summary>
		private static Model[] ReadPlainModels(string folder) => Rows(folder, "costume3dModels").Select(r => new Model
		{
			CostumeId = Int(r, "costume3dId"), Unit = Text(r, "unit"), Name = Text(r, "assetbundleName"), Color = Text(r, "colorAssetbundleName"),
			Head = Text(r, "headCostume3dAssetbundleType"), Part = Text(r, "part"), Thumbnail = Text(r, "thumbnailAssetbundleName")
		}).ToArray();

		/// <summary>The model table comes as one list per column; words that repeat are numbers into __ENUM__.</summary>
		private static Model[] ReadModels(string folder)
		{
			var words = new Dictionary<string, List<string>>();
			var texts = new Dictionary<string, List<string>>();
			var numbers = new Dictionary<string, List<int>>();
			var same = new Dictionary<string, string>(StringComparer.Ordinal);
			using (JsonTextReader r = Open(folder, "compactCostume3dModels"))
			{
				r.Read();
				while (r.Read() && r.TokenType == JsonToken.PropertyName)
				{
					string column = (string)r.Value;
					r.Read();
					if (r.TokenType == JsonToken.StartObject)
					{
						while (r.Read() && r.TokenType == JsonToken.PropertyName)
						{
							var list = words[(string)r.Value] = new List<string>();
							r.Read();
							while (r.Read() && r.TokenType != JsonToken.EndArray) list.Add(r.Value as string);
						}
						continue;
					}
					var text = new List<string>();
					var number = new List<int>();
					while (r.Read() && r.TokenType != JsonToken.EndArray)
					{
						if (r.TokenType == JsonToken.Integer)
						{
							number.Add(Convert.ToInt32(r.Value));
							text.Add(null);
							continue;
						}
						string s = r.Value as string;
						if (s != null && !same.TryGetValue(s, out string known)) same[s] = known = s;
						else known = s == null ? null : same[s];
						number.Add(-1);
						text.Add(known);
					}
					texts[column] = text;
					numbers[column] = number;
				}
			}
			string Word(string column, int i)
			{
				if (!texts.TryGetValue(column, out List<string> t)) return null;
				int n = numbers[column][i];
				return n >= 0 && words.TryGetValue(column, out List<string> list) && n < list.Count ? list[n] : t[i];
			}
			List<int> ids = numbers["costume3dId"];
			var result = new Model[ids.Count];
			for (int i = 0; i < result.Length; i++)
			{
				result[i] = new Model
				{
					CostumeId = ids[i], Unit = Word("unit", i), Name = Word("assetbundleName", i), Color = Word("colorAssetbundleName", i),
					Head = Word("headCostume3dAssetbundleType", i), Part = Word("part", i), Thumbnail = Word("thumbnailAssetbundleName", i)
				};
			}
			return result;
		}

		// ---------------------------------------------------------------- the rule

		private struct Row
		{
			public int Id, Seq, Group, Color, Character;
			public string Part, Name, HowToObtain;

			// Only in the global version's row; elsewhere they are the group's.
			public string Title, ColorName, Rarity, Designer, ArchiveDisplay;
			public long Published, ArchivePublished;
		}

		private static string KeyOf(string part, int character, string unit, string model, string color, string head) =>
			string.Join("|", part, character.ToString(), unit, model, string.IsNullOrEmpty(color) ? string.Empty : color, string.IsNullOrEmpty(head) ? string.Empty : head);

		/// <param name="figures">Character id to the name of its body's build in bundle names (ladies_m).</param>
		public static MVServerCostumes Build(MVServer server, string folder, string listFile, Dictionary<int, MVServerSongs.JapanSong> japanSongs, Dictionary<int, MasterCostume3D> japan, Dictionary<int, MasterCostume3DModel[]> japanModels, Dictionary<int, string> figures)
		{
			// Japan's models: whose they are, and the hair costume each hair model has (the other region may number it differently).
			var known = new Dictionary<string, List<int>>(StringComparer.Ordinal);
			var japanHairs = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (KeyValuePair<int, MasterCostume3DModel[]> pair in japanModels)
			{
				if (pair.Key >= FirstId || !japan.TryGetValue(pair.Key, out MasterCostume3D c)) continue;
				foreach (MasterCostume3DModel m in pair.Value)
				{
					string key = KeyOf(c.partType, c.characterId, m.unit, m.assetbundleName, m.colorAssetbundleName, m.headCostume3dAssetbundleType);
					if (!known.TryGetValue(key, out List<int> same)) known[key] = same = new List<int>(1);
					if (!same.Contains(c.id)) same.Add(c.id);
					if (c.CostumePartType == CostumePartType.hair) japanHairs[key] = c.id;
				}
			}

			var rows = new Dictionary<int, Row>();
			foreach (Dictionary<string, object> r in Rows(folder, "costume3ds"))
			{
				rows[Int(r, "id")] = new Row
				{
					Id = Int(r, "id"), Seq = Int(r, "seq"), Group = Int(r, "costume3dGroupId"), Color = Int(r, "colorId"),
					Part = Text(r, "partType"), Name = Text(r, "assetbundleName"), HowToObtain = Text(r, "howToObtain"),
					Character = Int(r, "characterId"), Title = Text(r, "name"), ColorName = Text(r, "colorName"), Rarity = Text(r, "costume3dRarity"),
					Designer = Text(r, "designer"), ArchiveDisplay = Text(r, "archiveDisplayType"), Published = Long(r, "publishedAt"), ArchivePublished = Long(r, "archivePublishedAt")
				};
			}
			if (!server.IsGlobal) FillFromGroups(folder, rows);

			Dictionary<string, MVServerBundle> bundles;
			using (var r = new BinaryReader(new MemoryStream(File.ReadAllBytes(listFile)))) bundles = ReadBundles(r).ToDictionary(b => b.Element.bundleName, StringComparer.Ordinal);
			Model[] allModels = server.IsGlobal ? ReadPlainModels(folder) : ReadModels(folder);
			// A damaged file can still read as an empty one; that is not a region without costumes.
			if (rows.Count == 0 || allModels.Length == 0 || bundles.Count == 0)
			{
				throw new InvalidDataException($"empty: {rows.Count} costumes, {allModels.Length} models, {bundles.Count} bundles");
			}
			List<string> faces = bundles.Keys.Where(n => n.Contains("/face/")).ToList();

			var shared = new Dictionary<int, SharedCostume>();
			var chosen = new Dictionary<int, List<Model>>();
			var hairIds = new Dictionary<int, int>();   // the other region's hair costume to Japan's, or to the new one
			var used = new HashSet<string>(StringComparer.Ordinal);
			var needed = new List<string>();
			foreach (Model m in allModels)
			{
				if (!rows.TryGetValue(m.CostumeId, out Row row)) continue;
				int character = row.Character;
				string key = KeyOf(row.Part, character, m.Unit, m.Name, m.Color, m.Head);
				if (known.TryGetValue(key, out List<int> japans))
				{
					foreach (int id in japans)
					{
						// Several of the region's rows for one of Japan's: the first that is out.
						if (!shared.TryGetValue(id, out SharedCostume have) || row.Published < have.Published) shared[id] = new SharedCostume { Name = row.Title?.Trim(), Published = row.Published };
					}
					if (japanHairs.TryGetValue(key, out int hair)) hairIds[m.CostumeId] = hair;
					continue;
				}
				needed.Clear();
				if (string.IsNullOrEmpty(m.Name) || !figures.TryGetValue(character, out string figure) || !FindBundles(row.Part, m, figure, bundles, faces, needed)) continue;
				if (!chosen.TryGetValue(m.CostumeId, out List<Model> list)) chosen[m.CostumeId] = list = new List<Model>();
				list.Add(m);
				used.UnionWith(needed);
			}

			// New ids. Two costumes that would get the same one: only the first is taken.
			var newIds = new Dictionary<int, int>();
			var numbers = new Dictionary<int, int>();
			var taken = new HashSet<int>();
			foreach (int id in chosen.Keys.OrderBy(i => i))
			{
				Row row = rows[id];
				int number = chosen[id].Min(m => NumberOf(m.Name)), part = PartOf(row.Part);
				int made = number > 0 && number < 100_000 && part > 0 && row.Color < 10 ? NewId(number, row.Character, row.Color, part) : 0;
				if (made == 0 || !taken.Add(made))
				{
					UnityEngine.Debug.LogWarning($"[MVServers] costume {id} ({chosen[id][0].Name}) left out: {(made == 0 ? "no number" : "id taken")}");
					continue;
				}
				newIds[id] = made;
				numbers[id] = number;
				if (part == 3) hairIds[id] = made;
			}

			var costumes = new List<MasterCostume3D>();
			var models = new List<MasterCostume3DModel>();
			foreach (KeyValuePair<int, int> pair in newIds)
			{
				Row row = rows[pair.Key];
				string thumbnail = server.IsGlobal ? row.Name : ThumbnailOf(row);
				string Picture(Model m) => server.Key + PictureMark + (m.Thumbnail ?? thumbnail);
				var costume = new MasterCostume3D
				{
					id = pair.Value, seq = row.Seq, costume3dGroupId = NewGroupId(numbers[pair.Key], row.Character), costume3dType = "normal",
					name = row.Title?.Trim(), partType = row.Part, colorId = row.Color, colorName = row.ColorName ?? string.Empty,
					characterId = row.Character, costume3dRarity = row.Rarity, howToObtain = row.HowToObtain,
					assetbundleName = Picture(chosen[pair.Key][0]), designer = row.Designer, publishedAt = row.Published,
					archivePublishedAt = row.ArchivePublished, archiveDisplayType = row.ArchiveDisplay
				};
				((IMessagePackSerializationCallbackReceiver)costume).OnAfterDeserialize();
				costumes.Add(costume);
				foreach (Model m in chosen[pair.Key])
				{
					var model = new MasterCostume3DModel
					{
						id = pair.Value, costume3dId = pair.Value, unit = m.Unit, assetbundleName = m.Name, headCostume3dAssetbundleType = m.Head,
						colorAssetbundleName = m.Color, thumbnailAssetbundleName = Picture(m), part = m.Part
					};
					model.OnAfterDeserialize();
					models.Add(model);
				}
			}

			// What goes with which hair: rows about a new headgear or hair, in ids of this app.
			(int head, int hair) Map(Dictionary<string, object> r)
			{
				int head = Int(r, "headCostume3dId"), hair = Int(r, "hairCostume3dId");
				bool isNew = newIds.TryGetValue(head, out int newHead) | newIds.ContainsKey(hair);
				return isNew && hairIds.TryGetValue(hair, out int newHair) ? (newHead != 0 ? newHead : head, newHair) : (0, 0);
			}
			var defaults = new List<MasterCostume3dModelDefaultHair>();
			foreach (Dictionary<string, object> r in Rows(folder, "costume3dModelDefaultHairs"))
			{
				(int head, int hair) = Map(r);
				if (head == 0) continue;
				var row = new MasterCostume3dModelDefaultHair { id = FirstId + Int(r, "id") % FirstId, headCostume3dId = head, hairCostume3dId = hair, unit = Text(r, "unit") };
				row.OnAfterDeserialize();
				defaults.Add(row);
			}
			var notAvailable = new List<MasterCostume3dModelNotAvailablePattern>();
			foreach (Dictionary<string, object> r in Rows(folder, "costume3dModelNotAvailablePatterns"))
			{
				(int head, int hair) = Map(r);
				if (head == 0) continue;
				var row = new MasterCostume3dModelNotAvailablePattern { id = FirstId + Int(r, "id") % FirstId, headCostume3dId = head, hairCostume3dId = hair, unit = Text(r, "unit") };
				row.OnAfterDeserialize();
				notAvailable.Add(row);
			}

			var result = new MVServerCostumes { Costumes = costumes.ToArray(), Models = models.ToArray(), DefaultHairs = defaults.ToArray(), NotAvailable = notAvailable.ToArray(), Shared = shared };
			MVServerSongs.Build(Array.IndexOf(MVServers.Others, server), folder, japanSongs, bundles, used, result);

			// The bundles with everything they depend on; what Japan has too is Japan's when they are added.
			var list2 = new List<MVServerBundle>();
			var seen = new HashSet<string>(StringComparer.Ordinal);
			var next = new Stack<string>(used);
			while (next.Count > 0)
			{
				string name = next.Pop();
				if (!seen.Add(name) || !bundles.TryGetValue(name, out MVServerBundle b)) continue;
				list2.Add(b);
				foreach (string d in b.Element.dependencies) next.Push(d);
				// A model with a copy of the live shader in it is given Japan's (MVServers.UseLiveShaders), so it has to hold that bundle.
				if (name.StartsWith(ModelRoot, StringComparison.Ordinal) && !name.Contains("/color_variation/") && !b.Element.dependencies.Contains(LiveShaders))
				{
					b.Element.dependencies = b.Element.dependencies.Append(LiveShaders).ToArray();
				}
			}
			result.Bundles = list2;
			return result;
		}

		/// <summary>Names, characters, rarity and dates are the group's, colour names in a table of their own. Rows without a group go.</summary>
		private static void FillFromGroups(string folder, Dictionary<int, Row> rows)
		{
			var colors = Rows(folder, "costume3dColors").ToDictionary(r => Int(r, "id"), r => Text(r, "name"));
			var groups = new Dictionary<int, List<int>>();
			foreach (Row row in rows.Values)
			{
				if (!groups.TryGetValue(row.Group, out List<int> list)) groups[row.Group] = list = new List<int>();
				list.Add(row.Id);
			}
			foreach (Dictionary<string, object> g in Rows(folder, "costume3dGroups"))
			{
				if (!groups.TryGetValue(Int(g, "groupId"), out List<int> ids)) continue;
				groups.Remove(Int(g, "groupId"));
				foreach (int id in ids)
				{
					Row row = rows[id];
					row.Character = Int(g, "characterId");
					row.Title = Text(g, "name");
					row.ColorName = colors.TryGetValue(row.Color, out string color) ? color : null;
					row.Rarity = Text(g, "rarity");
					row.HowToObtain = row.HowToObtain ?? Text(g, "howToObtain");
					row.Designer = Text(g, "designer");
					row.Published = Long(g, "publishedAt");
					row.ArchivePublished = Long(g, "archivePublishedAt");
					row.ArchiveDisplay = Text(g, "archiveDisplayType");
					rows[id] = row;
				}
			}
			foreach (int id in groups.Values.SelectMany(x => x)) rows.Remove(id);
		}

		/// <summary>
		/// Japan's costume for an id made here, 0 if it has none: what was another region's own when it was saved may have
		/// come out in Japan since. The colour that was worn, else the first there is.
		/// </summary>
		public static int JapanOf(int id, Dictionary<int, MasterCostume3D> costumes, Dictionary<int, MasterCostume3DModel[]> models)
		{
			int rest = id - FirstId, number = rest / 10_000, character = rest / 100 % 100, color = rest / 10 % 10, part = rest % 10;
			MasterCostume3D found = null;
			foreach (MasterCostume3D c in costumes.Values)
			{
				if (c.characterId != character || c.id >= FirstId || PartOf(c.partType) != part || !models.TryGetValue(c.id, out MasterCostume3DModel[] list)) continue;
				if (!list.Any(m => !string.IsNullOrEmpty(m.assetbundleName) && NumberOf(m.assetbundleName) == number)) continue;
				if (c.colorId == color) return c.id;
				if (found == null || c.colorId < found.colorId) found = c;
			}
			return found?.id ?? 0;
		}

		private static int PartOf(string part) => part == "head" ? 1 : part == "body" ? 2 : part == "hair" ? 3 : 0;

		/// <summary>The number of a model: 1003 of "99/1003", 1012 of "1012/a05", 1049 of "99/1049a", 128 of "21/0128_x"; 0 without one.</summary>
		private static int NumberOf(string model)
		{
			string[] parts = model.Split('/');
			string s = parts.Length > 1 && parts[0].Length <= 2 ? parts[1] : parts[0];
			int n = 0;
			while (n < s.Length && s[n] >= '0' && s[n] <= '9') n++;
			return int.TryParse(s.Substring(0, n), out int number) ? number : 0;
		}

		/// <summary>The picture's name as the other region's app makes it from the row (its table leaves it out).</summary>
		private static string ThumbnailOf(Row row)
		{
			if (row.Name != null && row.Name.Contains("_")) return row.Name;
			string number = string.IsNullOrEmpty(row.Name) ? (row.Id / 1000).ToString("0000") : row.Name;
			return $"cos{number}_{row.Part}" + (row.Color > 1 ? "_" + (row.Color - 1).ToString("00") : string.Empty);
		}

		/// <summary>The bundles the game would load for a model; false when the region has not published them (yet).</summary>
		private static bool FindBundles(string part, Model m, string figure, Dictionary<string, MVServerBundle> bundles, List<string> faces, List<string> found)
		{
			bool Take(string path)
			{
				string name = ModelRoot + "v2" + path;
				if (!bundles.ContainsKey(name)) name = ModelRoot + path;
				if (!bundles.ContainsKey(name)) return false;
				found.Add(name);
				return true;
			}
			bool color = !string.IsNullOrEmpty(m.Color);
			// A colour without its textures is drawn in the model's own, as in the game (AssetBundleNames.GetLiveCharacterColorTextureName).
			if (part == "body")
			{
				if (color) Take($"/color_variation/body/{m.Name}/{figure}/{m.Color}");
				return Take($"/body/{m.Name}/{figure}");
			}
			if (part == "head" && m.Head != nameof(HeadCostume3dAssetbundleType.head_and_hair))
			{
				if (color) Take($"/color_variation/head_optional/{m.Name}/{m.Color}");
				return Take($"/head_optional/{m.Name}");
			}
			// A face with its hair; its variants (…_head_all, …_sweat) belong to it.
			string end = "/face/" + m.Name;
			foreach (string n in faces)
			{
				int i = n.IndexOf(end, StringComparison.Ordinal);
				if (i >= 0 && (i + end.Length == n.Length || n[i + end.Length] == '_')) found.Add(n);
			}
			return found.Count > 0;
		}
	}
}
