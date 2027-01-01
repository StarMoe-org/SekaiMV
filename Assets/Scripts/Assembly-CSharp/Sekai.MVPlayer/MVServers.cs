using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;
using Debug = UnityEngine.Debug;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The five servers, all alike: the songs, MVs and costumes of those that are switched on are shown together, and what
	/// not all of them have says which do. Japan's tables are always loaded, the game's code runs on them; the others' are
	/// compared with them whenever one side changes (<see cref="MVServerCostumes"/>, <see cref="MVServerSongs"/>), what only
	/// they have is added, and Japan switched off hides what only Japan has. Which costumes and songs these are is nowhere
	/// in the app. Whatever goes wrong with another server leaves the rest as it is. The switches and the sync itself are
	/// the same for all apps (<see cref="ReSekaiServers"/>).
	/// </summary>
	public static class MVServers
	{
		/// <summary>The servers besides Japan.</summary>
		public static ReSekaiOtherServer[] Others => ReSekaiServers.Others;

		public static ReSekaiServer Japan => ReSekaiServer.Japan;

		private const int PictureTimeout = 30;
		private const float SlowPicture = 3f;

		static MVServers()
		{
			ReSekaiServers.Use(server => (server.IsGlobal ? MVServerCostumes.GlobalTables : MVServerCostumes.Tables).Concat(MVServerSongs.Tables).ToArray(), _ => updated = true);
		}

		/// <summary>One picture a costume, at the same places for every region.</summary>
		private static string[] ThumbnailUrls(ReSekaiServer server) => new[] { $"https://storage.exmeaning.com/sekai-{server.Key}-assets/thumbnail/costume/", $"https://storage.pjsk.moe/sekai-{server.Key}-assets/thumbnail/costume/" };

		/// <summary>What each region's last sync left, for the regions that are on.</summary>
		private static readonly Dictionary<ReSekaiOtherServer, MVServerCostumes> sets = new Dictionary<ReSekaiOtherServer, MVServerCostumes>();

		private static readonly Dictionary<string, string> urls = new Dictionary<string, string>(StringComparer.Ordinal);
		private static bool fontsAdded;

		public static bool IsOn(ReSekaiServer server) => ReSekaiServers.IsOn(server);

		/// <summary>
		/// Off: what only this server has goes at once and nothing is asked of it; who wears one of its costumes is in the
		/// default until it is on again, what is saved stays. On: it comes back from the disk and is updated.
		/// </summary>
		public static void Switch(ReSekaiServer server, bool on, bool online)
		{
			if (!ReSekaiServers.Set(server, on)) return;
			if (server is ReSekaiOtherServer other)
			{
				if (on)
				{
					updated = true;
					if (online) ReSekaiServers.Update(other);
				}
				else sets.Remove(other);
			}
			AddAll();
			MVWardrobe.Apply();
		}

		/// <summary>The servers whose content is on the page now: switched on, and their data is here.</summary>
		public static ReSekaiServer[] Open { get; private set; } = { ReSekaiServer.Japan };

		/// <summary>Counted up whenever <see cref="Open"/> or what they have changes.</summary>
		public static int Version { get; private set; }

		/// <summary>主区服: names and dates are this one's where it has a thing. The first open one while the chosen one is not open.</summary>
		public static ReSekaiServer Main
		{
			get
			{
				string key = ReSekaiServers.MainKey;
				return Open.FirstOrDefault(s => s.Key == key) ?? Open.FirstOrDefault() ?? Japan;
			}
			set
			{
				ReSekaiServers.MainKey = value.Key;
				AddAll();
			}
		}

		/// <summary>显示未上线内容 was switched: which songs are there depends on it.</summary>
		public static void Refresh() => AddAll();

		/// <summary>The set of an open server besides Japan, null for Japan.</summary>
		internal static MVServerCostumes SetOf(ReSekaiServer server) => server is ReSekaiOtherServer other && sets.TryGetValue(other, out MVServerCostumes set) ? set : null;

		private static readonly ReSekaiServer[] None = new ReSekaiServer[0];

		private static readonly Dictionary<int, ReSekaiServer[]> costumes = new Dictionary<int, ReSekaiServer[]>();

		/// <summary>The open servers a costume is out in.</summary>
		public static ReSekaiServer[] OwnersOf(int costume3dId) => costumes.TryGetValue(costume3dId, out ReSekaiServer[] owners) ? owners : None;

		/// <summary>What a badge says: the servers that have it, when not all open ones do; null when there is nothing to say.</summary>
		public static string BadgeOf(ReSekaiServer[] owners) => owners.Length == 0 || owners.Length >= Open.Length ? null : string.Join(" ", owners.Select(o => o.Code));

		/// <summary>The full address of another region's bundle (no signature needed), null for Japan's.</summary>
		public static string UrlOf(string bundleName) => bundleName != null && urls.TryGetValue(bundleName, out string url) ? url : null;

		/// <summary>The region a costume picture's name belongs to, null for Japan's.</summary>
		public static ReSekaiOtherServer ThumbnailOf(string name)
		{
			int end = name == null ? -1 : name.IndexOf(MVServerCostumes.PictureMark);
			return end <= 0 ? null : Array.Find(Others, s => s.Key.Length == end && name.StartsWith(s.Key, StringComparison.Ordinal));
		}

		/// <summary>
		/// Another region's model may bring its own copy of the shader Japan keeps in shader/live. The live one is used
		/// instead, as for every other model: its variants are warmed up and what the app corrects in it holds here too.
		/// A shader shader/live does not have (a costume's own) stays.
		/// </summary>
		public static void UseLiveShaders(string bundleName, GameObject prefab)
		{
			if (prefab == null || UrlOf(bundleName) == null) return;
			AssetManager assets = CP.SingletonMonoBehaviour<AssetManager>.Instance;
			try
			{
				AssetBundle bundle = assets.LoadAssetBundle(MVServerCostumes.LiveShaders).AB;
				if (bundle == null) return;
				var shaders = new Dictionary<string, Shader>();
				foreach (Shader s in bundle.LoadAllAssets<Shader>()) shaders[s.name] = s;
				foreach (Material m in prefab.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Where(m => m != null && m.shader != null).Distinct())
				{
					if (!shaders.TryGetValue(m.shader.name, out Shader shader) || shader == m.shader) continue;
					int queue = m.renderQueue;
					m.shader = shader;
					m.renderQueue = queue;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[MVServers] shaders of {bundleName}: {ex.Message}");
			}
			finally
			{
				assets.Dispose(MVServerCostumes.LiveShaders); // counted: the model's bundle holds it too (MVServerCostumes makes it depend on it)
			}
		}

		// ---------------------------------------------------------------- pictures

		private static readonly Dictionary<string, WeakReference<Texture2D>> pictures = new Dictionary<string, WeakReference<Texture2D>>(StringComparer.Ordinal);
		private static readonly SemaphoreSlim pictureGate = new SemaphoreSlim(6);

		/// <summary>
		/// A costume's picture, downloaded once and then read from the disk; null when it cannot be had. Nothing holds the
		/// textures here: Unity frees those no cell shows when it clears unused assets, as with a bundle's.
		/// </summary>
		public static async UniTask<Texture2D> LoadThumbnailAsync(string name)
		{
			ReSekaiOtherServer server = ThumbnailOf(name);
			if (server == null) return null;
			if (pictures.TryGetValue(name, out WeakReference<Texture2D> kept) && kept.TryGetTarget(out Texture2D have) && have != null) return have;
			string own = name.Substring(server.Key.Length + 1);
			if (!ReSekaiPaths.IsSafe(own)) return null;
			string file = Path.Combine(ReSekaiPaths.Folder(server.Key, "thumbnail"), own + ".png");
			try
			{
				byte[] data = File.Exists(file) ? File.ReadAllBytes(file) : null;
				if (data == null)
				{
					await pictureGate.WaitAsync();
					try
					{
						data = await ReSekaiServers.GetAnyAsync(ThumbnailUrls(server), own + ".png", SlowPicture, PictureTimeout, b => b.Length > 8 && b[0] == 0x89 && b[1] == 'P', CancellationToken.None);
					}
					finally
					{
						pictureGate.Release();
					}
					ReSekaiCache.WriteAllBytes(file, data);
				}
				var picture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = name, wrapMode = TextureWrapMode.Clamp };
				if (!picture.LoadImage(data, true))
				{
					UnityEngine.Object.Destroy(picture);
					ReSekaiCache.TryDelete(file);
					return null;
				}
				pictures[name] = new WeakReference<Texture2D>(picture);
				return picture;
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[MVServers] picture {name}: {ex.Message}");
				return null;
			}
		}

		// ---------------------------------------------------------------- sync

		/// <summary>There is something new on the disk, or a server was switched on.</summary>
		private static bool updated;

		/// <summary>The master data was read anew (not by every sync): nothing of the others is in it, and Japan's names and dates are its own.</summary>
		internal static void Forget()
		{
			sets.Clear();
			costumes.Clear();
			urls.Clear();
			added.Clear();
			japanCostumes.Clear();
			MVCatalog.Forget();
		}

		/// <summary>
		/// After Japan's sync, before the mock user is made: adds the other regions' songs and costumes to the loaded master
		/// data and bundle list as their last sync left them. The start never waits for another region's servers: what is new
		/// there is downloaded behind the page and added when it is complete (<see cref="Tick"/>).
		/// </summary>
		public static async UniTask ApplyAsync(bool online, Action<string> onStatus, CancellationToken ct)
		{
			if (!ReSekaiWeb.Active)
			{
				foreach (ReSekaiOtherServer server in Others)
				{
					if (IsOn(server)) await LoadSetAsync(server, onStatus, ct);
					else ReSekaiServers.DropClosed(server);
				}
			}
			AddAll();
			if (online) ReSekaiServers.Update();
		}

		/// <summary>Every frame of the start page while it is idle: adds what the update behind it brought.</summary>
		public static void Tick(Func<bool> stillIdle, Action<string> onAdded)
		{
			if (!updated || !Others.Any(IsOn)) return;
			updated = false;
			AddUpdatesAsync(stillIdle, onAdded).Forget();
		}

		/// <summary>What a sync brought is being read, for the page to get.</summary>
		private static bool reading;

		private static async UniTaskVoid AddUpdatesAsync(Func<bool> stillIdle, Action<string> onAdded)
		{
			var read = new List<ReSekaiOtherServer>();
			reading = true;
			try
			{
				foreach (ReSekaiOtherServer server in Others)
				{
					if (IsOn(server) && await LoadSetAsync(server, null, CancellationToken.None)) read.Add(server);
				}
			}
			finally
			{
				reading = false;
			}
			waiting.UnionWith(read);
			if (waiting.Count == 0) return;
			if (!stillIdle())
			{
				updated = true;   // the page was left meanwhile, and the game's screens may be going through the costumes: next time it is back
				return;
			}
			string names = string.Join("、", Others.Where(s => waiting.Contains(s) && sets.ContainsKey(s)).Select(s => s.Name));
			waiting.Clear();
			AddAll();
			MVWardrobe.Apply();   // a saved costume may have become wearable
			if (names.Length > 0) onAdded?.Invoke(names);
		}

		/// <summary>Regions whose set was read again but is not on the page yet.</summary>
		private static readonly HashSet<ReSekaiOtherServer> waiting = new HashSet<ReSekaiOtherServer>();

		/// <summary>How the others' syncs go, for the header.</summary>
		public static (bool running, float progress, bool failed) Progress
		{
			get
			{
				(bool running, float progress, bool failed) sync = ReSekaiServers.Progress;
				return !sync.running && (reading || updated && Others.Any(IsOn)) ? (true, -1f, false) : sync;
			}
		}

		// ---------------------------------------------------------------- merge

		/// <summary>Reads what the region's last sync left, true when that is new. Trouble with a region leaves the others and Japan's data as they are.</summary>
		private static async UniTask<bool> LoadSetAsync(ReSekaiOtherServer server, Action<string> onStatus, CancellationToken ct)
		{
			try
			{
				return await LoadSetCoreAsync(server, onStatus, ct);
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				Debug.LogException(ex);
				ReSekaiServers.DropFiles(server, MVServerCostumes.Rules);
				return false;
			}
		}

		/// <summary>The costumes that are in the master data and not Japan's.</summary>
		private static readonly HashSet<int> added = new HashSet<int>();

		/// <summary>Japan's own names and dates of the costumes that show another region's now.</summary>
		private static readonly Dictionary<int, (string name, long published)> japanCostumes = new Dictionary<int, (string, long)>();

		/// <summary>Later than anything that comes out, and more than 显示未上线内容 shows.</summary>
		internal const long Never = 4102412399000L;

		/// <summary>
		/// Puts the loaded sets into the master data and the bundle list, in place of what was there. A costume several regions
		/// have is taken from the first one it is out in, so that its bundles belong together; its name and its date are those
		/// of 主区服 where that has it, else the first open server's.
		/// </summary>
		private static void AddAll()
		{
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			Dictionary<int, MasterCostume3D> all = master.GetMasterCostume3DMap();
			if (all == null) return;   // before the first sync
			if (added.Count > 0) master.RemoveServerCostumes(added);
			foreach (var pair in japanCostumes)
			{
				if (!all.TryGetValue(pair.Key, out MasterCostume3D c)) continue;
				c.name = pair.Value.name;
				c.publishedAt = pair.Value.published;
			}
			added.Clear();
			japanCostumes.Clear();
			costumes.Clear();
			urls.Clear();
			Open = ReSekaiServers.All.Where(s => IsOn(s) && (s == Japan || s is ReSekaiOtherServer other && sets.ContainsKey(other))).ToArray();
			ReSekaiServer main = Main;
			// Not TimeUtility: at the start the game's clock is set (MVMock) only after this.
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			List<ReSekaiOtherServer> others = Others.Where(s => IsOn(s) && sets.ContainsKey(s)).ToList();

			// Japan's costumes: who else has them.
			bool japan = Open.Contains(Japan);
			var owners = new List<ReSekaiServer>(ReSekaiServers.All.Length);
			foreach (MasterCostume3D c in all.Values)
			{
				owners.Clear();
				string name = null;
				long first = Never;
				bool isMain = false;
				void Own(ReSekaiServer server, string called, long published)
				{
					owners.Add(server);
					if (server == main)
					{
						isMain = true;
						name = string.IsNullOrEmpty(called) ? c.name : called;
						first = published;
					}
					else if (!isMain)
					{
						name = name ?? called;
						first = Math.Min(first, published);
					}
				}
				if (japan && c.publishedAt <= now) Own(Japan, c.name, c.publishedAt);
				foreach (ReSekaiOtherServer server in others)
				{
					if (sets[server].Shared.TryGetValue(c.id, out MVServerCostumes.SharedCostume there) && there.Published <= now) Own(server, there.Name, there.Published);
				}
				if (owners.Count == 0 && japan) Own(Japan, c.name, c.publishedAt);   // not out yet: 显示未上线内容
				if (string.IsNullOrEmpty(name)) name = c.name;
				costumes[c.id] = owners.ToArray();
				if (first == c.publishedAt && name == c.name) continue;
				japanCostumes[c.id] = (c.name, c.publishedAt);
				c.name = name;
				c.publishedAt = first;
			}

			// The others' own.
			var from = new Dictionary<int, (ReSekaiOtherServer server, MasterCostume3D costume)>();
			var having = new Dictionary<int, List<ReSekaiServer>>();
			foreach (ReSekaiOtherServer server in others)
			{
				foreach (MasterCostume3D c in sets[server].Costumes)
				{
					bool isOut = c.publishedAt <= now;
					if (isOut)
					{
						if (!having.TryGetValue(c.id, out List<ReSekaiServer> list)) having[c.id] = list = new List<ReSekaiServer>();
						list.Add(server);
					}
					if (!from.TryGetValue(c.id, out var have) || isOut && (have.costume.publishedAt > now || server == main)) from[c.id] = (server, c);
				}
			}
			foreach (var pair in from) costumes[pair.Key] = having.TryGetValue(pair.Key, out List<ReSekaiServer> list) ? list.ToArray() : new ReSekaiServer[] { pair.Value.server };
			AssetBundleManager manager = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			foreach (ReSekaiOtherServer server in others)
			{
				MVServerCostumes set = sets[server];
				bool IsFrom(int id) => from.TryGetValue(id, out var x) && x.server == server;
				// A row about a headgear and a hair belongs to the region of the one that is not Japan's.
				bool IsPairFrom(int head, int hair) => IsFrom(head >= MVServerCostumes.FirstId ? head : hair);
				MasterCostume3D[] own = set.Costumes.Where(c => IsFrom(c.id)).ToArray();
				master.AddServerCostumes(own, set.Models.Where(m => IsFrom(m.costume3dId)).ToArray(),
					set.DefaultHairs.Where(h => IsPairFrom(h.headCostume3dId, h.hairCostume3dId)).ToArray(), set.NotAvailable.Where(h => IsPairFrom(h.headCostume3dId, h.hairCostume3dId)).ToArray());
				added.UnionWith(own.Select(c => c.id));
				CP.SingletonMonoBehaviour<UserDataManager>.Instance.AddCostume3DStatuses(own.Select(c => c.id));
				foreach (ReSekaiServerBundle b in set.Bundles)
				{
					if (!urls.ContainsKey(b.Element.bundleName) && manager.AddServerBundle(b.Element)) urls[b.Element.bundleName] = b.Url;
				}
				Debug.Log($"[MVServers] {server.Key}: {own.Length} of {set.Costumes.Length} costumes, {set.Songs.Length} songs, {urls.Count} bundles so far");
			}
			MVCatalog.Build(others, main, now);
			Version++;
			if (sets.Count > 0) AddFonts();
		}

		/// <summary>
		/// The game's fonts lack part of the names of the other regions: the app's own come after them, one for Chinese and
		/// one with the whole of Hangul.
		/// </summary>
		private static void AddFonts()
		{
			if (fontsAdded) return;
			fontsAdded = true;
			AddFont("ReSekaiCJK-Bold");
			AddFont("ReSekaiKR-Bold");
		}

		private static void AddFont(string name)
		{
			Font font = Resources.Load<Font>("resekai/" + name);
			TMP_FontAsset asset = font != null ? TMP_FontAsset.CreateFontAsset(font, 48, 5, GlyphRenderMode.SDFAA, 1024, 1024) : null;
			if (asset == null)
			{
				Debug.LogWarning($"[MVServers] no font {name} for costume names");
				return;
			}
			asset.name = name + " SDF";
			// The line of the game's font, whose names would otherwise shrink to fit a higher one, and as heavy as it.
			TMP_FontAsset game = Resources.Load<TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Base");
			if (game != null)
			{
				FaceInfo line = asset.faceInfo;
				float scale = (float)line.pointSize / game.faceInfo.pointSize;
				line.ascentLine = game.faceInfo.ascentLine * scale;
				line.descentLine = game.faceInfo.descentLine * scale;
				line.lineHeight = game.faceInfo.lineHeight * scale;
				asset.faceInfo = line;
			}
			asset.material.SetFloat(ShaderUtilities.ID_WeightNormal, 0.76f);
			asset.hideFlags = asset.material.hideFlags = HideFlags.DontUnloadUnusedAsset;
			TMP_Settings.fallbackFontAssets.Add(asset);
		}

		private static async UniTask<bool> LoadSetCoreAsync(ReSekaiOtherServer server, Action<string> onStatus, CancellationToken ct)
		{
			if (!ReSekaiServers.Current(server, out string folder, out string listFile)) return false;
			string data = Path.GetFileName(folder), build = ReSekaiServers.VersionOfList(listFile);
			MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			string key = string.Join("|", MVServerCostumes.Rules, folder, listFile, File.GetLastWriteTimeUtc(listFile).Ticks, ReSekaiSync.MasterDir(EnvironmentConfig.VersionData.DataVersion));
			if (sets.TryGetValue(server, out MVServerCostumes loaded) && loaded.Key == key) return false;
			string file = Path.Combine(ReSekaiPaths.Folder(server.Key, "cache"), "content" + ReSekaiSourcePlatform.CacheTag + ".bin");
			var watch = Stopwatch.StartNew();
			MVServerCostumes set = await ReSekaiServers.WithFiles(() => MVServerCostumes.Load(file, key));
			bool made = set == null;
			if (made)
			{
				onStatus?.Invoke($"整理{server.Name}的歌曲和服装…");
				var bodies = master.GetMasterGameCharacterList().ToDictionary(c => c.id, c => c.breastSize == "none" ? c.figure : c.figure + "_" + c.breastSize);
				// Copies: the page may add another region's while this one is compared.
				var costume3ds = new Dictionary<int, MasterCostume3D>(master.GetMasterCostume3DMap());
				var models = new Dictionary<int, MasterCostume3DModel[]>(master.GetMasterCostume3DModelMap());
				Dictionary<int, MVServerSongs.JapanSong> japanSongs = MVCatalog.JapanSongs();
				set = await ReSekaiServers.WithFiles(() =>
				{
					MVServerCostumes result = MVServerCostumes.Build(server, folder, listFile, japanSongs, costume3ds, models, bodies);
					try
					{
						ReSekaiCache.WriteAllBytes(file, result.Save(key), replace: true);
					}
					catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
					{
						Debug.LogWarning($"[MVServers] {server.Key}: not kept: {ex.Message}");   // a full disk: worked out again at the next start
					}
					return result;
				});
			}
			ct.ThrowIfCancellationRequested();
			if (!IsOn(server)) return false;   // switched off meanwhile
			ReSekaiCache.SetUsed(Path.GetDirectoryName(folder));
			ReSekaiCache.SetUsed(Path.GetDirectoryName(listFile));
			set.Key = key;
			sets[server] = set;
			ReSekaiServers.Sweep(server, listFile);
			if (!server.State.Running)
			{
				server.State.Tables.Version = data;
				server.State.List.Version = build;
			}
			Debug.Log($"[MVServers] {server.Key} {data} / {build}: {set.Costumes.Length} costumes, {set.Bundles.Count} bundles "
				+ $"{(made ? "worked out" : "loaded")} in {watch.ElapsedMilliseconds} ms");
			return true;
		}
	}
}
