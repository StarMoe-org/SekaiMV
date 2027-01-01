using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MessagePack;
using Sekai;

namespace ReSekai
{
	/// <summary>A bundle of a server besides Japan, and its whole address (no signature is needed).</summary>
	public sealed class ReSekaiServerBundle
	{
		public AssetBundleElement Element;
		public string Url;
	}

	/// <summary>
	/// The list of a server's bundles as it is kept on the disk (servers/&lt;key&gt;/manifest): what songs, films and shows are
	/// made of, for all apps alike, so that they share one file and none takes another's bundles for left-overs
	/// (ReSekaiCache.SweepOldVersions). Plain data, runs off the main thread.
	/// </summary>
	public static class ReSekaiServerList
	{
		/// <summary>Counted up when <see cref="Kept"/> or the file changes: part of the file's name.</summary>
		public const string Rules = "-5";

		private static readonly string[] Kept =
		{
			"live_pv/", "virtual_live/", "model3d/", "shader/", "music/long/", "music/short/", "music/jacket/", "music/music_score/", "live/2dmode/sekai_mv/", "live/2dmode/original_mv/"
		};

		/// <summary>Out of a mirror's index. <paramref name="root"/>: where the bundles are, by their names.</summary>
		public static List<ReSekaiServerBundle> OfIndex(AssetBundleInfo index, string server, string root, bool hasHashes)
		{
			var all = new Dictionary<string, ReSekaiServerBundle>(StringComparer.Ordinal);
			foreach (AssetBundleElement e in index.bundles.Values)
			{
				e.cacheDirectoryName = $"{ReSekaiPaths.ServerPrefix}{server}/{e.cacheDirectoryName}";
				all[e.bundleName] = new ReSekaiServerBundle { Element = e, Url = root + e.bundleName + (string.IsNullOrEmpty(e.hash) ? string.Empty : "?h=" + e.hash) };
				// The game's own list has none on the servers in China, Taiwan and Korea, and a file is named by its crc then: the same name from either source.
				if (!hasHashes && e.crc != 0u) e.hash = string.Empty;
			}
			return Choose(all);
		}

		/// <summary>Out of the game's manifest. Its elements carry a folder each (downloadPath).</summary>
		public static List<ReSekaiServerBundle> OfManifest(byte[] bytes, string server, string root)
		{
			var all = new Dictionary<string, ReSekaiServerBundle>(StringComparer.Ordinal);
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
					ReSekaiServerBundle b = ReadElement(bytes, ref at, server, root);
					all[b.Element.bundleName] = b;
				}
			}
			return Choose(all);
		}

		/// <summary>The kept ones, with what they depend on.</summary>
		private static List<ReSekaiServerBundle> Choose(Dictionary<string, ReSekaiServerBundle> all)
		{
			var result = new List<ReSekaiServerBundle>();
			var seen = new HashSet<string>(StringComparer.Ordinal);
			var next = new Stack<string>(all.Keys.Where(n => Array.Exists(Kept, k => n.StartsWith(k, StringComparison.Ordinal))));
			while (next.Count > 0)
			{
				string name = next.Pop();
				if (!seen.Add(name) || !all.TryGetValue(name, out ReSekaiServerBundle b)) continue;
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

		private static ReSekaiServerBundle ReadElement(byte[] bytes, ref int at, string server, string root)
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
			return new ReSekaiServerBundle { Element = e, Url = path.Length == 0 ? root + e.bundleName : $"{root}{path}/{e.bundleName}" };
		}

		public static byte[] Write(List<ReSekaiServerBundle> list)
		{
			using (var stream = new MemoryStream())
			using (var w = new BinaryWriter(stream))
			{
				w.Write(list.Count);
				foreach (ReSekaiServerBundle b in list)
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

		public static List<ReSekaiServerBundle> Read(BinaryReader r)
		{
			int count = r.ReadInt32();
			var list = new List<ReSekaiServerBundle>(count);
			for (int i = 0; i < count; i++)
			{
				string url = r.ReadString();
				var e = new AssetBundleElement
				{
					bundleName = r.ReadString(), cacheFileName = r.ReadString(), cacheDirectoryName = r.ReadString(), hash = r.ReadString(),
					category = r.ReadString(), crc = r.ReadUInt32(), fileSize = r.ReadInt64(), dependencies = new string[r.ReadInt32()]
				};
				for (int d = 0; d < e.dependencies.Length; d++) e.dependencies[d] = r.ReadString();
				list.Add(new ReSekaiServerBundle { Element = e, Url = url });
			}
			return list;
		}

		/// <summary>A list's file.</summary>
		public static List<ReSekaiServerBundle> Read(string file) => Read(new BinaryReader(new MemoryStream(File.ReadAllBytes(file))));
	}
}
