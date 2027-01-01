using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace ReSekai
{
	/// <summary>
	/// Downloads ahead of playing: a queue of songs, shows or stories, each a list of bundles the app works out, fetched a
	/// few files at a time beside whatever the page does. The game's own downloader keeps one list only (a new one drops
	/// the running one), so the queue has its own requests; files end up in the shared cache under the same names, where the
	/// game finds them. What was downloaded is kept per app in Shared/downloads/&lt;product&gt;.json, by bundle names: a game
	/// update changes the files behind the names and shows as "needs an update", and deleting leaves what other downloads
	/// (also of the other apps) still use. Main thread only.
	/// </summary>
	public static class ReSekaiDownloads
	{
		public enum State
		{
			None,
			Queued,
			/// <summary>Its list of files is being worked out.</summary>
			Listing,
			Downloading,
			Converting,
			Failed,
			Done,
			/// <summary>Downloaded before, but files are missing now: the game replaced them, or they were deleted.</summary>
			Stale
		}

		/// <summary>Why nothing new starts.</summary>
		public enum Hold
		{
			None,
			Paused,
			/// <summary>The start screen is not up: a song plays.</summary>
			Playing,
			/// <summary>On a phone without Wi-Fi.</summary>
			Mobile,
			/// <summary>No manifest yet, or a sync runs.</summary>
			NotReady,
			/// <summary>The connection failed; tried again at <see cref="RetryIn"/>.</summary>
			Network
		}

		/// <summary>One thing to download. The app makes it with kind, key, title, note and options.</summary>
		[JsonObject(MemberSerialization.OptIn)]
		public sealed class Item
		{
			[JsonProperty] public string kind = string.Empty;
			[JsonProperty] public string key = string.Empty;
			[JsonProperty] public string title = string.Empty;
			/// <summary>What of it: a vocal version, a line-up. Shown under the title.</summary>
			[JsonProperty] public string note = string.Empty;
			/// <summary>The app's own words for what to download, read by <see cref="Host.List"/>.</summary>
			[JsonProperty] public string options = string.Empty;
			/// <summary>Its bundles with their dependencies.</summary>
			[JsonProperty] public List<string> bundles;
			/// <summary>Size of all of them by the manifest.</summary>
			[JsonProperty] public long bytes;
			/// <summary>The game's asset version they were last complete for.</summary>
			[JsonProperty] public string asset;
			[JsonProperty] public long time;
			[JsonProperty] public string error;
			/// <summary>Files the server did not give out for <see cref="asset"/>, though it gave others: asked for again with the game's next version.</summary>
			[JsonProperty] public List<string> refused;

			public string Id => kind + ":" + key;

			public State State { get; internal set; }

			/// <summary>Files of a downloaded one that are not there (any more).</summary>
			public List<string> Missing { get; internal set; }

			/// <summary>What it still had to fetch when its download began, and how much of that is there.</summary>
			public long Total { get; internal set; }
			public int Files { get; internal set; }
			public int FilesDone { get; internal set; }

			/// <summary>Converted and to convert.</summary>
			public int Converted { get; internal set; }
			public int ToConvert { get; internal set; }

			internal long doneBytes;
			internal List<string> pending;
			/// <summary>Its files by a list made ahead of its turn; holds while <see cref="namesAge"/> is the lists' age.</summary>
			internal List<string> names;
			internal int namesAge = -1;
			/// <summary>Only the sure ones (<see cref="Host.Rough"/>).</summary>
			internal bool rough;
			internal long toGet = -1L;
			/// <summary>The asset version its files were listed for.</summary>
			internal string listed;
			internal int rounds;
			internal bool now;
			internal bool probing, probed;
			/// <summary>Run once when its files are there (播放 waits for it).</summary>
			internal Action then;

			public bool Waiting => then != null;

			internal Item Copy() => (Item)MemberwiseClone();

			public long DoneBytes => Math.Min(Total, doneBytes + running.Where(t => t.Item == this).Sum(t => t.Got));

			/// <summary>0..1 of the stage it is in.</summary>
			public float Progress => State == State.Converting ? (ToConvert > 0 ? Converted / (float)ToConvert : 0f) : Total > 0 ? Mathf.Clamp01(DoneBytes / (float)Total) : 0f;
		}

		/// <summary>What the app brings along.</summary>
		public sealed class Host
		{
			/// <summary>
			/// The bundles of an item (dependencies are added here). The second argument downloads small files that are
			/// needed to know the rest. Throws an exception whose message the user can read when there is no such item.
			/// </summary>
			public Func<Item, Func<List<string>, UniTask>, CancellationToken, UniTask<List<string>>> List;
			/// <summary>
			/// For an item whose files cannot be told without downloading much: those that are sure. Null: <see cref="List"/> is cheap.
			/// Sizes are then shown as 至少, and List runs only when its download begins.
			/// </summary>
			public Func<Item, List<string>> Rough;
			/// <summary>What the list depends on beyond the options (a line-up saved by the user); null: nothing.</summary>
			public Func<Item, string> ListKey;
			/// <summary>Bundles the app itself needs at every start: never deleted with a download.</summary>
			public Func<string, bool> Keep;
			/// <summary>Converts the textures of an item's bundles; null: as every app does.</summary>
			public Func<List<string>, Action<int, int>, CancellationToken, UniTask> Convert;
			/// <summary>A download is complete; the item knows what it was.</summary>
			public Action<Item> Finished;
			public Action<Item> Failed;
			/// <summary>The queue stopped by itself; the text says why.</summary>
			public Action<string> Stopped;
			/// <summary>True while the page syncs or loads: the manifest may be replaced.</summary>
			public Func<bool> Busy;
			/// <summary>The asset version an item's files are of, in an app whose items come from several servers; null: Japan's.</summary>
			public Func<Item, string> Version;
			/// <summary>The item's files are those of a server it is not played from any more (that one was switched off); null: never.</summary>
			public Func<Item, bool> Elsewhere;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class Store
		{
			[JsonProperty] public int version = 1;
			[JsonProperty] public string product;
			[JsonProperty] public bool paused;
			/// <summary>What was played before there was a queue has been looked for.</summary>
			[JsonProperty] public bool adopted;
			[JsonProperty] public List<Item> done = new List<Item>();
			[JsonProperty] public List<Item> queue = new List<Item>();
		}

		private sealed class Transfer
		{
			public Item Item;
			public string Name, Path;
			public Part Part;
			public UnityWebRequest Request;
			public long From;
			public float LastMove;
			public long LastGot;
			/// <summary>Counted for the speed already.</summary>
			public long Counted;

			public long Got => From + (Request != null ? (long)Request.downloadedBytes : 0L);
		}

		/// <summary>A file that is not whole yet: kept while the app runs, so a pause or a lost connection goes on from there.</summary>
		private sealed class Part
		{
			public string Temp;
			public int Attempts;
			public int Refusals;
			/// <summary>Came complete but was not the file.</summary>
			public int Wrong;
			public bool NoRange;
			public int FinishedAtFirstTry = -1;
		}

		private static Host host;
		private static Store store;
		private static readonly List<Transfer> running = new List<Transfer>();
		private static readonly Dictionary<string, Part> parts = new Dictionary<string, Part>();
		private static readonly Dictionary<string, List<string>> lists = new Dictionary<string, List<string>>();
		private static readonly HashSet<string> here = new HashSet<string>();
		private static readonly Dictionary<string, Item> byId = new Dictionary<string, Item>();
		private static int listsAge;
		private static bool ahead;
		private static CancellationTokenSource listing;
		private static Item listingItem;
		private static Item converting;
		private static bool loop, dirty, renewing, checkedOnce, triedOther, deleting;
		/// <summary>The asset version of the last <see cref="CheckAsync"/>: what every list and look at the disk since then is about.</summary>
		private static string checkedVersion = string.Empty;
		/// <summary>Counts what makes a look at the disk that is under way worthless.</summary>
		private static int hereAge;
		private static float saveAt, retryAt, waitFor;
		private static int netFailures, finishedFiles, refusedInARow;
		private static bool startShown = true;

		/// <summary>Counts every change of the queue, the downloaded ones or their state, for what a page derives from them.</summary>
		public static int Version { get; private set; }

		/// <summary>The page in a browser keeps no files.</summary>
		public static bool Supported => !ReSekaiWeb.Active && host != null;

		public static IReadOnlyList<Item> Queue => Data.queue;

		public static IReadOnlyList<Item> Downloaded => Data.done;

		public static int FailedCount => Data.queue.Count(i => i.State == State.Failed);

		/// <summary>In the queue and not failed.</summary>
		public static int ActiveCount => Data.queue.Count(i => i.State != State.Failed);

		public static bool Paused => Data.paused;

		/// <summary>The manifest is there and the disk was looked at: only then is it known which file belongs to what.</summary>
		public static bool Ready => host != null && ReSekaiSync.IsReady && checkedOnce && !deleting && Bundles != null && Bundles.HasServerBundles && !(startShown && host.Busy != null && host.Busy());

		/// <summary>Only what the user waits for goes on: the queue is paused, or this is a mobile connection it may not use.</summary>
		private static bool OnlyAsked => Data.paused || MobileHeld;

		private static bool MobileHeld => Application.isMobilePlatform && !OnMobileData && Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork;

		private static global::Sekai.AssetBundleManager Bundles => CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;

		private static string VersionOf(Item item) => host?.Version != null ? host.Version(item) : checkedVersion;

		private static string AssetVersion => global::Sekai.EnvironmentConfig.VersionData?.AssetVersion ?? string.Empty;

		// ------------------------------------------------------------------ settings

		private const string PrefParallel = "RESEKAI_DL_PARALLEL", PrefPlaying = "RESEKAI_DL_WHILE_PLAYING", PrefConvert = "RESEKAI_DL_CONVERT",
			PrefMobile = "RESEKAI_DL_MOBILE", PrefAuto = "RESEKAI_DL_AUTO";

		public static readonly int[] ParallelChoices = { 2, 4, 8 };

		/// <summary>Files at once.</summary>
		public static int Parallel
		{
			get => Mathf.Clamp(PlayerPrefs.GetInt(PrefParallel, 4), 1, 8);
			set => PlayerPrefs.SetInt(PrefParallel, value);
		}

		public static bool WhilePlaying
		{
			get => PlayerPrefs.GetInt(PrefPlaying, 0) != 0;
			set => PlayerPrefs.SetInt(PrefPlaying, value ? 1 : 0);
		}

		/// <summary>Only a computer keeps converted copies of textures.</summary>
		public static bool Converts => !Application.isMobilePlatform && !ReSekaiWeb.Active;

		public static bool ConvertAtOnce
		{
			get => Converts && PlayerPrefs.GetInt(PrefConvert, 1) != 0;
			set => PlayerPrefs.SetInt(PrefConvert, value ? 1 : 0);
		}

		public static bool OnMobileData
		{
			get => PlayerPrefs.GetInt(PrefMobile, 0) != 0;
			set => PlayerPrefs.SetInt(PrefMobile, value ? 1 : 0);
		}

		public static bool AutoUpdate
		{
			get => PlayerPrefs.GetInt(PrefAuto, 1) != 0;
			set => PlayerPrefs.SetInt(PrefAuto, value ? 1 : 0);
		}

		// ------------------------------------------------------------------ the app's side

		/// <summary>From the dashboard's Awake (every time: the callbacks belong to the page that is up).</summary>
		public static void Attach(Host app)
		{
			host = app;
			startShown = true;
			if (ReSekaiWeb.Active || loop) return;
			loop = true;
			Application.quitting += SaveNow;
			// A phone may end the app without a word once it is in the background.
			Application.focusChanged += shown =>
			{
				if (!shown && Application.isMobilePlatform) SaveNow();
			};
			Loop().Forget();
		}

		/// <summary>From the dashboard's OnDestroy: a song or the game's own screens come up.</summary>
		public static void Detach(Host app)
		{
			if (host != app) return;   // the next page is up already
			startShown = false;
			if (dirty) Save();
		}

		/// <summary>After every sync: the manifest may name new versions of the files. Looks what is there and queues what the update replaced.</summary>
		public static async UniTask CheckAsync()
		{
			if (!Supported || Bundles == null) return;
			ForgetLists();
			triedOther = false;
			checkedVersion = AssetVersion;
			listing?.Cancel();
			// The queue rests meanwhile (Holding); what it has under way goes on and counts as well.
			checkedOnce = false;
			try
			{
				await LookAgainAsync();
			}
			finally
			{
				checkedOnce = true;
				Version++;
			}
		}

		private static async UniTask LookAgainAsync()
		{
			Item[] items = Data.done.ToArray();
			var files = new Dictionary<string, string>();
			foreach (string name in items.Concat(Data.queue).SelectMany(i => (i.bundles ?? new List<string>()).Concat(i.refused ?? new List<string>())))
			{
				if (files.ContainsKey(name)) continue;
				string path = Bundles.GetServerBundlePath(name);
				if (path != null) files.Add(name, path);
			}
			HashSet<string> found;
			long emptied = 0L;
			int age;
			do
			{
				age = hereAge;
				found = await UniTask.RunOnThreadPool(() =>
				{
					emptied = EmptiedAt();
					return new HashSet<string>(files.Where(f => ReSekaiCache.IsComplete(f.Value, 0L)).Select(f => f.Key));
				});
			}
			while (age != hereAge);
			var before = new HashSet<string>(files.Where(f => here.Contains(f.Key) && !found.Contains(f.Key)).Select(f => f.Key));
			here.Clear();
			here.UnionWith(found);
			// Finished between the look and now.
			here.UnionWith(before.Where(n => File.Exists(files[n])));
			foreach (Item item in Data.queue.Where(i => i.State != State.Failed && i.listed != null && i.listed != VersionOf(i)).ToList())
			{
				// Listed for the version before: from the list on again.
				foreach (Transfer t in running.Where(t => t.Item == item).ToList()) Abort(t, keepPart: false);
				item.pending = null;
				item.listed = null;
				item.rounds = 0;
				item.State = State.Queued;
			}
			int queued = 0;
			foreach (Item item in items)
			{
				if (!Data.done.Contains(item)) continue;
				string version = VersionOf(item);
				bool updated = item.asset != version;
				item.Missing = item.bundles.Concat(updated && item.refused != null ? item.refused : new List<string>()).Where(b => files.ContainsKey(b) && !found.Contains(b)).Distinct().ToList();
				if (item.Missing.Count > 0 && item.time <= emptied)
				{
					// The whole cache was emptied since, by this or another app: deleted, not out of date.
					Data.done.Remove(item);
					Touch();
					continue;
				}
				if (IsElsewhere(item))
				{
					// Not by itself: it would all be downloaded once more.
					item.Missing = item.bundles.ToList();
					item.State = State.Stale;
					continue;
				}
				item.State = item.Missing.Count > 0 ? State.Stale : State.Done;
				if (item.State == State.Done && updated)
				{
					item.asset = version;
					Touch();
				}
				if (item.State == State.Stale && updated && AutoUpdate && Update(item)) queued++;
			}
			Index();
			if (queued > 0) Debug.Log($"[ReSekaiDownloads] {queued} items to update for {checkedVersion}");
		}

		/// <summary>Its files are of a server that is switched off.</summary>
		public static bool IsElsewhere(Item item) => host?.Elsewhere?.Invoke(item) == true;

		/// <summary>
		/// Once: what was played before there was a queue counts as downloaded when all its files are here.
		/// </summary>
		public static async UniTask AdoptAsync(Func<IEnumerable<Item>> items)
		{
			if (!Supported || !checkedOnce || Data.adopted) return;
			Host app = host;
			int count = 0;
			foreach (Item item in items())
			{
				if (Find(item.kind, item.key) != null) continue;
				try
				{
					await ListAsync(item, CancellationToken.None);
				}
				catch (Exception ex)
				{
					Debug.LogWarning($"[ReSekaiDownloads] adopt {item.Id}: {ex.Message}");
				}
				if (!startShown || host != app) return;   // goes on the next time
				if (Adopt(item)) count++;
				await UniTask.Yield();
			}
			Data.adopted = true;
			Touch();
			if (count > 0) Debug.Log($"[ReSekaiDownloads] {count} items were here already");
		}

		/// <summary>The app fetched all of an item by itself (what it needed to start it): counts as downloaded.</summary>
		public static void Record(Item item, IEnumerable<string> bundles)
		{
			if (!Supported) return;
			var all = new HashSet<string>(bundles.Where(n => !string.IsNullOrEmpty(n) && Bundles.ExistsBundleFile(n)));
			foreach (string name in all.ToList()) all.UnionWith((Bundles.GetDependencies(name) ?? Array.Empty<string>()).Where(Bundles.ExistsBundleFile));
			Adopt(item, all.ToList());
		}

		/// <summary>Counts an item as downloaded when its list is known, all of it is here and there is no entry yet.</summary>
		public static bool Adopt(Item item) => Adopt(item, KnownList(item));

		private static bool Adopt(Item item, List<string> names)
		{
			if (names == null || Find(item.kind, item.key) != null || !names.All(IsHere)) return false;
			item.bundles = names.ToList();
			item.bytes = SizeOf(names);
			item.asset = VersionOf(item);
			item.time = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			item.State = State.Done;
			gone.Remove(item.Id);
			Data.done.Add(item);
			Index();
			Touch();
			return true;
		}

		/// <summary>The item in the queue, else the downloaded one, else null.</summary>
		public static Item Find(string kind, string key)
		{
			string id = kind + ":" + key;
			if (byId.Count == 0 && (Data.queue.Count > 0 || Data.done.Count > 0)) Index();
			return byId.TryGetValue(id, out Item item) ? item : null;
		}

		public static State StateOf(string kind, string key) => Find(kind, key)?.State ?? State.None;

		public static Item DownloadedOf(string kind, string key) => Data.done.FirstOrDefault(i => i.kind == kind && i.key == key);

		/// <summary>Its place among those not finished, from 1; 0 when it is not in the queue.</summary>
		public static int PlaceOf(Item item) => Data.queue.Where(i => i.State != State.Failed && i.State != State.Converting).ToList().IndexOf(item) + 1;

		/// <summary>
		/// Puts an item in the queue; one that is there already with the same options stays where it is. With
		/// <paramref name="then"/> the user waits for it: it goes first, also on mobile data and while the queue is paused.
		/// </summary>
		public static Item Add(Item item, bool first = false, Action then = null)
		{
			Item now = Data.queue.FirstOrDefault(i => i.Id == item.Id);
			if (now != null && (now.options != item.options || now.State == State.Failed))
			{
				Drop(now);
				now = null;
			}
			if (now == null)
			{
				now = item;
				now.State = State.Queued;
				now.pending = null;
				now.error = null;
				now.rounds = 0;
				now.refused = null;
				Append(now);
			}
			if (then != null)
			{
				foreach (Item other in Data.queue) other.then = null;
				now.then = then;
				now.now = true;
				retryAt = 0f;
			}
			if (first || then != null) First(now);
			// A download asked for by hand ends a stop of the queue.
			if (then == null && ActiveCount == 1 && Data.paused) Pause(false);
			Index();
			Touch();
			return now;
		}

		/// <summary>Adds many; returns how many are new to the queue.</summary>
		public static int AddAll(IEnumerable<Item> items)
		{
			int count = 0;
			var queued = new HashSet<string>(Data.queue.Where(i => i.State != State.Failed).Select(i => i.Id));
			foreach (Item item in items)
			{
				if (!queued.Add(item.Id)) continue;
				Item failed = Data.queue.FirstOrDefault(i => i.Id == item.Id);
				if (failed != null) Data.queue.Remove(failed);
				item.State = State.Queued;
				Append(item);
				count++;
			}
			if (count > 0 && ActiveCount == count && Data.paused) Pause(false);
			Index();
			Touch();
			return count;
		}

		/// <summary>At the end of the queue, before those that failed.</summary>
		private static void Append(Item item)
		{
			gone.Remove(item.Id);
			int failed = Data.queue.FindIndex(i => i.State == State.Failed);
			Data.queue.Insert(failed < 0 ? Data.queue.Count : failed, item);
		}

		/// <summary>Something happens for it now; false for one whose turn comes later, begun or not.</summary>
		public static bool UnderWay(Item item)
		{
			switch (item.State)
			{
			case State.Listing:
				return true;
			case State.Downloading:
				return running.Any(t => t.Item == item) || PlaceOf(item) == 1;
			case State.Converting:
				return converting == item;
			default:
				return false;
			}
		}

		/// <summary>What a queued item has to fetch as things are now; -1 while its files are not known, <paramref name="atLeast"/> when only some are.</summary>
		public static long ToGet(Item item, out bool atLeast)
		{
			atLeast = item.rough && item.namesAge == listsAge;
			_ = Left;   // worked out with it
			return item.toGet;
		}

		/// <summary>The size of each downloaded item without the files another one uses too: they add up to what <see cref="Usage"/> counts.</summary>
		public static Dictionary<string, long> OwnSizes()
		{
			var uses = new Dictionary<string, int>();
			foreach (string name in Data.done.SelectMany(i => i.bundles)) uses[name] = (uses.TryGetValue(name, out int n) ? n : 0) + 1;
			return Data.done.ToDictionary(i => i.Id, i => SizeOf(i.bundles.Where(n => uses[n] == 1 && here.Contains(n))));
		}

		/// <summary>Queues the files of a downloaded item that are missing. False when it is in the queue already.</summary>
		public static bool Update(Item done)
		{
			if (Data.queue.Any(i => i.Id == done.Id && i.State != State.Failed)) return false;
			Add(new Item { kind = done.kind, key = done.key, title = done.title, note = done.note, options = done.options });
			return true;
		}

		public static void First(Item item)
		{
			if (!Data.queue.Remove(item)) return;
			Data.queue.Insert(0, item);
			// What it takes the turn from goes on later; its files under way are finished.
			Touch();
		}

		/// <summary>The user no longer waits for it; the download goes on.</summary>
		public static void StopWaiting(Item item)
		{
			item.then = null;
			Version++;
		}

		/// <summary>Takes an item out of the queue; complete files stay.</summary>
		public static void Cancel(Item item)
		{
			Drop(item);
			// Nothing left to hold back: the next one starts by itself again.
			if (ActiveCount == 0) Data.paused = false;
			Index();
			Touch();
		}

		private static void Drop(Item item)
		{
			foreach (Transfer t in running.Where(t => t.Item == item).ToList()) Abort(t, keepPart: false);
			if (listingItem == item) listing?.Cancel();
			item.then = null;
			item.State = State.None;
			Data.queue.Remove(item);
			if (Data.done.All(i => i.Id != item.Id)) gone.Add(item.Id);
			// What a pause left half done goes with it, unless another one needs the file as well.
			if (parts.Count == running.Count) return;
			var wanted = new HashSet<string>(Data.queue.Where(i => i.pending != null).SelectMany(i => i.pending).Select(PathOf).Where(p => p != null).Concat(running.Select(t => t.Path)));
			foreach (string path in parts.Keys.Where(p => !wanted.Contains(p)).ToList())
			{
				ReSekaiCache.TryDelete(parts[path].Temp);
				parts.Remove(path);
			}
		}

		public static void Pause(bool on)
		{
			if (Data.paused == on) return;
			Data.paused = on;
			if (on)
			{
				foreach (Transfer t in running.Where(t => !t.Item.now).ToList())
				{
					t.Part.Attempts = 0;
					Abort(t, keepPart: true);
				}
			}
			else
			{
				netFailures = 0;
				retryAt = 0f;
			}
			Touch();
		}

		public static Hold Holding
		{
			get
			{
				bool ready = Ready;
				if (!ready && !Data.paused) return Hold.NotReady;
				if (!startShown && !WhilePlaying) return Hold.Playing;
				Item first = Data.queue.FirstOrDefault(i => i.State != State.Failed && i.State != State.Converting);
				bool asked = first != null && first.now;
				if (Data.paused && !asked) return Hold.Paused;
				if (!ready) return Hold.NotReady;
				if (!asked && MobileHeld) return Hold.Mobile;
				if (Time.realtimeSinceStartup < retryAt) return Hold.Network;
				return Hold.None;
			}
		}

		/// <summary>Files are on their way, also while the app syncs: those that were begun go on.</summary>
		public static bool Transferring => running.Count > 0;

		/// <summary>Seconds until a lost connection is tried again.</summary>
		public static int RetryIn => Mathf.Max(0, Mathf.CeilToInt(retryAt - Time.realtimeSinceStartup));

		/// <summary>Why the last connection failed, for <see cref="Hold.Network"/>.</summary>
		public static string LastError { get; private set; }

		public static void RetryNow()
		{
			retryAt = 0f;
			Version++;
		}

		// ------------------------------------------------------------------ what a list costs

		/// <summary>
		/// The bundles of an item with their dependencies, worked out once per sync. Downloads the small files it takes to
		/// know them.
		/// </summary>
		public static async UniTask<List<string>> ListAsync(Item item, CancellationToken ct)
		{
			string id = item.Id + "\n" + item.options + "\n" + host.ListKey?.Invoke(item);
			if (lists.TryGetValue(id, out List<string> known)) return known;
			int age = listsAge;
			List<string> names = await host.List(item, names2 => FetchSmall(names2, ct), ct);
			ct.ThrowIfCancellationRequested();
			var all = new HashSet<string>(names.Where(n => !string.IsNullOrEmpty(n) && Bundles.ExistsBundleFile(n)));
			foreach (string name in all.ToList())
			{
				foreach (string dependency in Bundles.GetDependencies(name) ?? Array.Empty<string>())
				{
					if (Bundles.ExistsBundleFile(dependency)) all.Add(dependency);
				}
			}
			known = all.ToList();
			if (known.Count == 0) throw new Exception("清单里没有它的文件");
			await LookAsync(known);
			ct.ThrowIfCancellationRequested();
			// Worked out from tables or a line-up that are no longer the current ones.
			if (age != listsAge) throw new OperationCanceledException();
			lists[id] = known;
			return known;
		}

		/// <summary>The sure files of an item that is dear to list (<see cref="Host.Rough"/>); null when its list is known or cheap.</summary>
		public static List<string> RoughList(Item item) => host?.Rough == null || KnownList(item) != null ? null : host.Rough(item);

		/// <summary>The list if it is known already, else null.</summary>
		public static List<string> KnownList(Item item)
		{
			return host != null && lists.TryGetValue(item.Id + "\n" + item.options + "\n" + host.ListKey?.Invoke(item), out List<string> known) ? known : null;
		}

		/// <summary>What the options stand for changed (a line-up was edited).</summary>
		public static void ForgetLists()
		{
			lists.Clear();
			paths.Clear();
			listsAge++;
		}

		/// <summary>Whether the current version of a bundle is on disk (true for one that is part of the app).</summary>
		public static bool IsHere(string name)
		{
			if (here.Contains(name)) return true;
			string path = Bundles.GetServerBundlePath(name);
			if (path != null ? !ReSekaiCache.IsComplete(path, 0L) : !Bundles.ExistsBundleFile(name)) return false;
			here.Add(name);
			return true;
		}

		/// <summary>The same as of the last look at the disk (a list's files were looked for when it was made).</summary>
		public static bool WasHere(string name) => here.Contains(name);

		/// <summary>Looks for files off the main thread: a character's costumes are thousands.</summary>
		private static async UniTask LookAsync(IEnumerable<string> names)
		{
			List<string> all = names.ToList();
			while (true)
			{
				int age = hereAge;
				var paths = new List<(string name, string path)>();
				foreach (string name in all)
				{
					if (here.Contains(name)) continue;
					string path = Bundles.GetServerBundlePath(name);
					if (path != null) paths.Add((name, path));
					else if (Bundles.ExistsBundleFile(name)) here.Add(name);   // part of the app
				}
				if (paths.Count == 0) return;
				List<string> found = await UniTask.RunOnThreadPool(() => paths.Where(p => ReSekaiCache.IsComplete(p.path, 0L)).Select(p => p.name).ToList());
				if (age != hereAge) continue;   // files were deleted meanwhile
				here.UnionWith(found);
				return;
			}
		}

		public static long SizeOf(IEnumerable<string> names) => names.Sum(n => Bundles.GetServerBundleFileSize(n));

		/// <summary>Bytes the names still have to be fetched for.</summary>
		public static long MissingBytes(IEnumerable<string> names) => SizeOf(names.Where(n => !IsHere(n)));

		/// <summary>The same for an item: without the files the server is known not to give out.</summary>
		public static long MissingBytes(Item item, IEnumerable<string> names)
		{
			List<string> refused = DownloadedOf(item.kind, item.key)?.refused;
			return MissingBytes(refused == null ? names : names.Except(refused));
		}

		private static async UniTask FetchSmall(List<string> names, CancellationToken ct)
		{
			var wanted = new HashSet<string>(names.Where(n => !string.IsNullOrEmpty(n) && Bundles.ExistsBundleFile(n)));
			foreach (string name in wanted.ToList()) wanted.UnionWith((Bundles.GetDependencies(name) ?? Array.Empty<string>()).Where(Bundles.ExistsBundleFile));
			var next = new Queue<string>(wanted.Where(n => !IsHere(n)));
			await UniTask.WhenAll(Enumerable.Range(0, Math.Min(Parallel, next.Count)).Select(_ => FetchSome(next, ct)).ToList());
			// The game's list of what it has takes the files over here.
			foreach (string name in wanted) Bundles.CheckNeedsDownload(name);
		}

		private static async UniTask FetchSome(Queue<string> next, CancellationToken ct)
		{
			while (next.Count > 0)
			{
				string name = next.Dequeue();
				for (int attempt = 1; ; attempt++)
				{
					await CookieAsync(false, ct);
					string path = Bundles.GetServerBundlePath(name), url = Bundles.GetDownloadRequest(name, out string cookie);
					long code;
					string error;
					using (UnityWebRequest request = UnityWebRequest.Get(url))
					{
						if (!string.IsNullOrEmpty(cookie)) request.SetRequestHeader("Cookie", cookie);
						// Its own time limit counts from the start, however well a slow connection does: here it is 30 s without a byte.
						UnityWebRequestAsyncOperation sent = request.SendWebRequest();
						float moved = Time.realtimeSinceStartup;
						ulong got = 0UL;
						while (!sent.isDone)
						{
							if (request.downloadedBytes != got)
							{
								got = request.downloadedBytes;
								moved = Time.realtimeSinceStartup;
							}
							else if (Time.realtimeSinceStartup - moved > 30f) request.Abort();
							await UniTask.Yield(ct);
						}
						// Broken off half way, it still has the good status it began with.
						code = request.result == UnityWebRequest.Result.ConnectionError ? 0L : request.responseCode;
						error = request.error;
						if (request.result == UnityWebRequest.Result.Success)
						{
							ReSekaiCache.WriteAllBytes(path, request.downloadHandler.data);
							Bundles.ForgetMissingBundle(name);
							here.Add(name);
							break;
						}
					}
					if (attempt >= 3 || code == 404) throw new ReSekaiSync.HttpStatusException(code, ReSekaiErrors.Describe(code, error));
					if (code == 403) await CookieAsync(true, ct);
					await UniTask.Delay(700 * attempt, DelayType.Realtime, cancellationToken: ct);
				}
			}
		}

		private static async UniTask CookieAsync(bool renew, CancellationToken ct)
		{
			if (ReSekaiSource.Mirror) return;
			await ReSekaiSync.EnsureCookieAsync(renew, ct);
			Bundles.RefreshSignedCookie();
		}

		// ------------------------------------------------------------------ the queue at work

		private static async UniTaskVoid Loop()
		{
			while (true)
			{
				try
				{
					Tick();
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
					await UniTask.Delay(1000, DelayType.Realtime);
				}
				await UniTask.Yield(PlayerLoopTiming.Update);
			}
		}

		private static void Tick()
		{
			// One that fails takes others of its item with it.
			foreach (Transfer t in running.ToArray())
			{
				if (running.Contains(t)) Watch(t);
			}
			Measure();
			if (dirty && Time.realtimeSinceStartup > saveAt) Save();
			if (Data.queue.Count == 0) return;
			Hold hold = Holding;
			if (hold == Hold.Playing && converting != null) convertStop.Cancel();   // goes on afterwards
			if (hold == Hold.Playing || !Ready) return;
			// Somebody waits for it: played with what is converted, the rest is done on the way.
			Item wanted = Data.queue.FirstOrDefault(i => i.State == State.Converting && i.then != null);
			if (wanted != null)
			{
				if (converting == wanted) convertStop.Cancel();
				Complete(wanted);
				return;
			}
			if (MobileHeld)
			{
				foreach (Transfer t in running.Where(t => !t.Item.now).ToList()) Abort(t, keepPart: true);
			}
			if (converting == null)
			{
				converting = Data.queue.FirstOrDefault(i => i.State == State.Converting);
				if (converting != null) ConvertAsync(converting).Forget();
			}
			if (hold != Hold.None || renewing) return;
			for (int started = 0; started < 4 && Load < Parallel && StartNext(); started++)
			{
			}
			if (!ahead && listingItem == null && !OnlyAsked) LookAheadAsync().Forget();
		}

		/// <summary>How much of <see cref="Parallel"/> is in use. A small file is mostly waiting for the server's answer: four of them count as one.</summary>
		private static float Load => running.Sum(t => Bundles.GetServerBundleFileSize(t.Name) < 1L << 20 ? 0.25f : 1f);

		/// <summary>The files of the next queued item that has no list yet, for the sizes the page shows.</summary>
		private static async UniTaskVoid LookAheadAsync()
		{
			Item item = Data.queue.FirstOrDefault(i => i.State == State.Queued && i.namesAge != listsAge);
			if (item == null) return;
			ahead = true;
			item.namesAge = listsAge;   // once, also when it fails: its turn tells why
			item.names = null;
			item.toGet = -1L;
			try
			{
				item.names = RoughList(item);
				item.rough = item.names != null;
				if (!item.rough) item.names = await ListAsync(item, CancellationToken.None);
				await UniTask.Delay(50, DelayType.Realtime);
			}
			catch (Exception ex)
			{
				if (!(ex is OperationCanceledException)) Debug.LogWarning($"[ReSekaiDownloads] files of {item.Id}: {ex.Message}");
			}
			finally
			{
				ahead = false;
			}
		}

		/// <summary>The next file of the first item that has one to give; an item whose files are not known yet gets its list made.</summary>
		private static bool StartNext()
		{
			bool onlyAsked = OnlyAsked;
			foreach (Item item in Data.queue)
			{
				if (item.State == State.Failed || item.State == State.Converting || item.probing || (onlyAsked && !item.now)) continue;
				if (item.pending == null)
				{
					if (listingItem == null) MakeList(item).Forget();
					// One list at a time, and nobody behind it goes first.
					return false;
				}
				for (int i = 0; i < item.pending.Count; i++)
				{
					string name = item.pending[i];
					if (running.Any(t => t.Name == name)) continue;   // another item fetches it already
					item.pending.RemoveAt(i--);
					if (here.Contains(name))
					{
						item.doneBytes += Bundles.GetServerBundleFileSize(name);
						item.FilesDone++;
						continue;
					}
					if (Bundles.GetServerBundlePath(name) == null)
					{
						// No longer in the manifest.
						item.bundles = item.bundles.Where(n => n != name).ToList();
						continue;
					}
					try
					{
						Begin(item, name);
					}
					catch (Exception ex)
					{
						// The file cannot be opened for writing.
						Debug.LogException(ex);
						item.pending.Insert(0, name);
						Stop("无法写入缓存：" + ReSekaiErrors.Describe(ex));
						return false;
					}
					return true;
				}
				if (item.pending.Count == 0 && running.All(t => t.Item != item))
				{
					FilesDone(item);
					return true;   // the queue changed under this loop: look again
				}
			}
			return false;
		}

		private static async UniTaskVoid MakeList(Item item)
		{
			int age = listsAge;
			listingItem = item;
			listing = new CancellationTokenSource();
			CancellationToken ct = listing.Token;
			item.State = State.Listing;
			try
			{
				try
				{
					await CookieAsync(false, ct);
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					// Nothing about this item: the connection.
					throw new ReSekaiSync.HttpStatusException(0L, ReSekaiErrors.Describe(ex));
				}
				List<string> names = await ListAsync(item, ct);
				await LookAsync(names);
				ct.ThrowIfCancellationRequested();
				if (age != listsAge) throw new OperationCanceledException();
				if (!Data.queue.Contains(item)) return;
				// An update, or another vocal version of the same song: what was downloaded before stays with it.
				Item before = Data.done.FirstOrDefault(i => i.Id == item.Id);
				if (before != null) names = names.Union(before.bundles.Concat(before.refused ?? new List<string>()).Where(Bundles.ExistsBundleFile)).ToList();
				item.refused = null;
				item.probed = item.probing = false;
				item.bundles = names.ToList();
				item.bytes = SizeOf(names);
				item.pending = names.Where(n => !here.Contains(n)).OrderByDescending(n => Bundles.GetServerBundleFileSize(n)).ToList();
				item.Files = item.pending.Count;
				item.FilesDone = 0;
				item.doneBytes = 0L;
				item.Total = SizeOf(item.pending);
				item.listed = VersionOf(item);
				item.State = State.Downloading;
				netFailures = 0;
				Touch();
			}
			catch (OperationCanceledException)
			{
				if (item.State == State.Listing) item.State = State.Queued;
			}
			catch (Exception ex)
			{
				if (!Data.queue.Contains(item)) return;
				item.State = State.Queued;
				if (age != listsAge || !Ready) return;   // a sync came between: again after it
				long code = ex is ReSekaiSync.HttpStatusException http ? http.Code : -1L;
				Debug.LogWarning($"[ReSekaiDownloads] {item.Id}: {ex}");
				if (code == 0L || code >= 500L || Application.internetReachability == NetworkReachability.NotReachable) Lost(ReSekaiErrors.Describe(ex));
				else Fail(item, ReSekaiErrors.Describe(ex));
			}
			finally
			{
				listingItem = null;
				listing.Dispose();
				listing = null;
			}
		}

		private static void Begin(Item item, string name)
		{
			string path = Bundles.GetServerBundlePath(name);
			if (!parts.TryGetValue(path, out Part part)) parts.Add(path, part = new Part { Temp = ReSekaiCache.TempFor(path) });
			if (part.FinishedAtFirstTry < 0) part.FinishedAtFirstTry = finishedFiles;
			part.Attempts++;
			string url = Bundles.GetDownloadRequest(name, out string cookie);
			var file = new FileInfo(part.Temp);
			long from = file.Exists && !part.NoRange ? file.Length : 0L;
			var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbGET, new DownloadHandlerFile(part.Temp, from > 0L), null);
			if (!string.IsNullOrEmpty(cookie)) request.SetRequestHeader("Cookie", cookie);
			if (from > 0L) request.SetRequestHeader("Range", $"bytes={from}-");
			running.Add(new Transfer { Item = item, Name = name, Path = path, Part = part, Request = request, From = from, Counted = from, LastMove = Time.realtimeSinceStartup });
			request.SendWebRequest();
		}

		private static void Watch(Transfer t)
		{
			if (!t.Request.isDone)
			{
				float time = Time.realtimeSinceStartup;
				if (t.Got != t.LastGot)
				{
					t.LastGot = t.Got;
					t.LastMove = time;
				}
				else if (time - t.LastMove > 30f)
				{
					Abort(t, keepPart: true);
					Lost("服务器没有响应");
				}
				return;
			}
			long code = t.Request.responseCode;
			bool ok = t.Request.result == UnityWebRequest.Result.Success;
			bool disk = t.Request.result == UnityWebRequest.Result.DataProcessingError;
			string error = t.Request.error, range = t.Request.GetResponseHeader("Content-Range"), said = t.Request.GetResponseHeader("Content-Length");
			Count(t);
			running.Remove(t);
			t.Request.Dispose();   // lets go of the file
			if (ok && Whole(t, code, range, said))
			{
				ReSekaiCache.Commit(t.Part.Temp, t.Path);
				parts.Remove(t.Path);
				here.Add(t.Name);
				Bundles.ForgetMissingBundle(t.Name);
				t.Item.doneBytes += Bundles.GetServerBundleFileSize(t.Name);
				t.Item.FilesDone++;
				finishedFiles++;
				netFailures = refusedInARow = 0;
				return;
			}
			t.Item.pending?.Insert(0, t.Name);
			// It came further: not one that never comes.
			if (t.LastGot > t.From) t.Part.Attempts = 1;
			// A full disk is not always reported as one.
			long free = code < 400L ? FreeSpace(ReSekaiPaths.Cache) : -1L;
			bool full = free >= 0L && free < Math.Max(4L << 20, Bundles.GetServerBundleFileSize(t.Name) - t.LastGot);
			if (full || (disk && code < 400L))
			{
				ReSekaiCache.TryDelete(t.Part.Temp);
				Stop(full ? "磁盘空间不足，下载已暂停" : "无法写入缓存，下载已暂停：" + error);
				return;
			}
			if (code == 416L || ok)
			{
				// Not what was asked for: from the start again, without asking for the rest of it.
				ReSekaiCache.TryDelete(t.Part.Temp);
				t.Part.NoRange = true;
				Debug.LogWarning($"[ReSekaiDownloads] {t.Name}: {code}, length {said}, range {range}: not the file");
				if (++t.Part.Wrong > 3) LeaveOut(t, "下载到的文件不完整");
				return;
			}
			// An error page's text went into the file.
			if (code >= 400L) ReSekaiCache.TryDelete(t.Part.Temp);
			if (code == 403L || code == 404L || code == 410L)
			{
				Refused(t, code, error);
				return;
			}
			if (t.Part.Attempts > 6 && finishedFiles > t.Part.FinishedAtFirstTry)
			{
				// Others come through, this one does not.
				Fail(t.Item, Why(code, error));
				return;
			}
			Debug.LogWarning($"[ReSekaiDownloads] {t.Name}: {code} {error}");
			Lost(Why(code, error));
		}

		/// <summary>The sentence for a transfer that broke off: with a good status it is the connection, not the server's answer.</summary>
		private static string Why(long code, string error)
		{
			if (code >= 300L) return ReSekaiErrors.Describe(code, error);
			string said = ReSekaiErrors.Describe(0L, error);
			return said.StartsWith("出现", StringComparison.Ordinal) ? "连接中断" : said;
		}

		/// <summary>The file is all of it: a range that fits, and not a page of some other server in its place.</summary>
		private static bool Whole(Transfer t, long code, string range, string said)
		{
			var file = new FileInfo(t.Part.Temp);
			long length = file.Exists ? file.Length : 0L;
			if (length == 0L) return false;
			// The manifest's size is no measure: some files are listed with that of an older version.
			if (t.From == 0L)
			{
				if (long.TryParse(said, out long whole) && whole > 0L && whole != length) return false;
				using (FileStream stream = file.OpenRead())
				{
					int first = stream.ReadByte();
					return first != '<' && first != '{' && first != '\n' && first != '\r' && first != ' ';
				}
			}
			int slash = range?.IndexOf('/') ?? -1;
			return code == 206L && slash > 0 && long.TryParse(range.Substring(slash + 1), out long total) && total == length;
		}

		/// <summary>
		/// The server does not give the file out: after a new signature it is left out (the manifest lists a few such files);
		/// one refusal after the other is the connection being refused.
		/// </summary>
		private static void Refused(Transfer t, long code, string error)
		{
			if (code == 403L && !ReSekaiSource.Mirror && t.Part.Refusals++ == 0)
			{
				RenewAsync().Forget();
				return;
			}
			if (ReSekaiSource.Mirror && !triedOther)
			{
				// It may not have the newest files yet; the official servers do.
				if (startShown) SwitchAsync().Forget();
				else Lost(ReSekaiErrors.Describe(code, error));
				return;
			}
			LeaveOut(t, ReSekaiErrors.Describe(code, error));
		}

		private static void LeaveOut(Transfer t, string why)
		{
			t.Item.pending?.Remove(t.Name);
			parts.Remove(t.Path);
			(t.Item.refused ?? (t.Item.refused = new List<string>())).Add(t.Name);
			refusedInARow++;
			Debug.LogWarning($"[ReSekaiDownloads] {t.Name} left out: {why}");
			if (refusedInARow >= 5)
			{
				refusedInARow = 0;
				Fail(t.Item, why);
				Stop("下载已暂停：" + why);
			}
		}

		private static async UniTaskVoid RenewAsync()
		{
			if (renewing) return;
			renewing = true;
			try
			{
				await CookieAsync(true, CancellationToken.None);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[ReSekaiDownloads] signature: " + ex.Message);
				Lost(ReSekaiErrors.Describe(ex));
			}
			finally
			{
				renewing = false;
			}
		}

		/// <summary>No connection: everything waits a little, longer each time. The mirror has the official servers behind it.</summary>
		private static void Lost(string why)
		{
			if (Time.realtimeSinceStartup < retryAt) return;   // the others that were under way fail with it
			LastError = why;
			Version++;
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				// No network at all says nothing about the server.
				retryAt = Time.realtimeSinceStartup + 5f;
				return;
			}
			netFailures++;
			waitFor = netFailures <= 1 ? 2f : netFailures == 2 ? 5f : netFailures == 3 ? 15f : netFailures == 4 ? 30f : 60f;
			retryAt = Time.realtimeSinceStartup + waitFor;
			// The mirror has the official servers behind it, and the other way round when those are not reached either.
			if (netFailures % 4 == 0 && startShown && (ReSekaiSource.Mirror || ReSekaiSource.FellBack)) SwitchAsync().Forget();
		}

		/// <summary>From the mirror to the official servers, or back.</summary>
		private static async UniTaskVoid SwitchAsync()
		{
			if (renewing) return;
			renewing = true;
			triedOther = true;
			try
			{
				if (ReSekaiSource.Mirror ? await ReSekaiSync.UseOfficialAsync("downloads fail", CancellationToken.None) : ReSekaiSync.UseMirror())
				{
					retryAt = 0f;
					// The two differ in the first bytes of a file: none is put together from both.
					foreach (Transfer t in running.ToList()) Abort(t, keepPart: true);
					foreach (Part part in parts.Values) ReSekaiCache.TryDelete(part.Temp);
					parts.Clear();
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[ReSekaiDownloads] other source: " + ex.Message);
			}
			finally
			{
				renewing = false;
			}
		}

		private static void Fail(Item item, string why)
		{
			foreach (Transfer t in running.Where(t => t.Item == item).ToList()) Abort(t, keepPart: true);
			// Tried again by hand, it gets all its chances again.
			foreach (string name in item.pending ?? new List<string>())
			{
				if (Bundles.GetServerBundlePath(name) is string path && parts.TryGetValue(path, out Part part))
				{
					part.Attempts = part.Wrong = part.Refusals = 0;
					part.FinishedAtFirstTry = -1;
				}
			}
			item.State = State.Failed;
			item.error = why;
			item.then = null;
			item.now = false;
			item.pending = null;
			item.listed = null;
			// Behind those still to do.
			Data.queue.Remove(item);
			Data.queue.Add(item);
			Touch();
			host?.Failed?.Invoke(item);
		}

		private static void Stop(string why)
		{
			foreach (Item item in Data.queue) item.now = false;
			Pause(true);
			host?.Stopped?.Invoke(why);
		}

		private static void Abort(Transfer t, bool keepPart)
		{
			running.Remove(t);
			t.Request.Abort();
			t.Request.Dispose();
			if (keepPart)
			{
				t.Item.pending?.Insert(0, t.Name);
				return;
			}
			ReSekaiCache.TryDelete(t.Part.Temp);
			parts.Remove(t.Path);
		}

		private static void FilesDone(Item item)
		{
			List<string> left = item.bundles.Where(n => !here.Contains(n)).ToList(), open = left.Where(n => item.refused?.Contains(n) != true).ToList();
			if (open.Count > 0)
			{
				if (item.rounds++ >= 2)
				{
					Fail(item, $"有 {open.Count} 个文件没有下载成功");
					return;
				}
				item.pending = open;
				item.Files = open.Count;
				item.FilesDone = 0;
				item.doneBytes = 0L;
				item.Total = SizeOf(open);
				return;
			}
			if (left.Count == item.bundles.Count)
			{
				Fail(item, "服务器没有提供这些文件");
				return;
			}
			if (left.Count > 0 && !item.probed)
			{
				ProbeAsync(item).Forget();
				return;
			}
			if (ConvertAtOnce && item.then == null)
			{
				item.State = State.Converting;
				Touch();
				return;
			}
			Complete(item);
		}

		/// <summary>
		/// Files were refused: does the server give out one that is known to be there? If so, those are left out (the
		/// manifest lists a few such files); if not, it refuses this connection, and nothing is known about the files.
		/// </summary>
		private static async UniTaskVoid ProbeAsync(Item item)
		{
			item.probing = true;
			long code = 0L;
			string error = null;
			try
			{
				string name = item.bundles.Where(n => here.Contains(n) && Bundles.GetServerBundlePath(n) != null).OrderBy(n => Bundles.GetServerBundleFileSize(n)).FirstOrDefault();
				if (name != null)
				{
					string url = Bundles.GetDownloadRequest(name, out string cookie);
					using (UnityWebRequest request = UnityWebRequest.Get(url))
					{
						request.timeout = 30;
						request.SetRequestHeader("Range", "bytes=0-0");
						if (!string.IsNullOrEmpty(cookie)) request.SetRequestHeader("Cookie", cookie);
						try
						{
							await request.SendWebRequest().ToUniTask();
						}
						catch (UnityWebRequestException)
						{
						}
						code = request.responseCode;
						error = request.error;
					}
				}
			}
			catch (Exception ex)
			{
				error = ex.Message;
			}
			finally
			{
				item.probing = false;
			}
			if (!Data.queue.Contains(item) || item.State != State.Downloading) return;
			if (code >= 200L && code < 300L) item.probed = true;
			else Fail(item, "服务器拒绝了下载：" + ReSekaiErrors.Describe(code, error));
		}

		private static CancellationTokenSource convertStop;

		private static async UniTaskVoid ConvertAsync(Item item)
		{
			var stop = convertStop = new CancellationTokenSource();
			try
			{
				List<string> names = item.bundles.Where(here.Contains).ToList();
				void Progress(int done, int total)
				{
					item.Converted = done;
					item.ToConvert = total;
				}
				if (host?.Convert != null) await host.Convert(names, Progress, stop.Token);
				else await ReSekaiBundlePatcher.PrepareAsync(names.Select(Bundles.GetServerBundlePath).Where(p => p != null).ToList(), Progress, stop.Token);
			}
			catch (OperationCanceledException)
			{
				return;   // a song comes up: again when it is over
			}
			catch (Exception ex)
			{
				// It is converted when it plays, as without this.
				Debug.LogWarning("[ReSekaiDownloads] convert: " + ex.Message);
			}
			finally
			{
				converting = null;
			}
			if (Data.queue.Contains(item) && item.State == State.Converting) Complete(item);
		}

		private static void Complete(Item item)
		{
			Data.queue.Remove(item);
			Item before = Data.done.FirstOrDefault(i => i.Id == item.Id);
			if (before != null) Data.done.Remove(before);
			Action then = item.then;
			item.then = null;
			item.State = State.Done;
			item.asset = item.listed ?? VersionOf(item);
			item.time = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			item.error = null;
			item.pending = null;
			item.now = false;
			// Files the server does not give out are no reason to call it incomplete again and again: only with the next version.
			item.refused = item.refused?.Where(n => !here.Contains(n)).ToList();
			if (item.refused?.Count == 0) item.refused = null;
			item.bundles = item.bundles.Where(n => item.refused?.Contains(n) != true).ToList();
			item.Missing = null;
			gone.Remove(item.Id);
			Data.done.Add(item);
			Index();
			Touch();
			host?.Finished?.Invoke(item);
			then?.Invoke();
		}

		// ------------------------------------------------------------------ speed and what is left

		private static readonly Queue<(float time, long bytes)> samples = new Queue<(float, long)>();
		private static long received;
		private static float sampleAt;

		/// <summary>Bytes a second over the last seconds.</summary>
		public static float Speed { get; private set; }

		/// <summary>Measured long enough to tell a time from it.</summary>
		public static bool Steady { get; private set; }

		/// <summary>Also at its end: a small file comes and goes between two measurements.</summary>
		private static void Count(Transfer t)
		{
			long got = t.Got;
			if (got > t.Counted) received += got - t.Counted;
			t.Counted = Math.Max(got, t.Counted);
		}

		private static void Measure()
		{
			float time = Time.realtimeSinceStartup;
			if (time < sampleAt) return;
			sampleAt = time + 0.5f;
			foreach (Transfer t in running) Count(t);
			// Nothing under way: the next measurement begins with the next file, not with the wait before it.
			if (running.Count == 0) samples.Clear();
			samples.Enqueue((time, received));
			while (samples.Count > 20) samples.Dequeue();
			(float time, long bytes) first = samples.Peek();
			Speed = time > first.time ? (received - first.bytes) / (time - first.time) : 0f;
			Steady = time - first.time >= 3f && Speed > 1024f;
		}

		private static int leftVersion = -1;
		private static long left;
		private static float leftAt;

		/// <summary>Bytes the queue still has to fetch; a file two items share counts once. Items without a list count as they were last known.</summary>
		public static long Left
		{
			get
			{
				float time = Time.realtimeSinceStartup;
				if (leftVersion != Version || time > leftAt)
				{
					leftVersion = Version;
					leftAt = time + 1f;
					// What an earlier item brings along is not to be fetched again for a later one: the rows add up to the whole.
					var names = new HashSet<string>(running.Select(t => t.Name));
					left = running.Sum(t => Math.Max(0L, Bundles.GetServerBundleFileSize(t.Name) - t.Got));
					foreach (Item item in Data.queue)
					{
						if (item.State == State.Failed || item.State == State.Converting) continue;
						IEnumerable<string> own = item.pending ?? (item.namesAge == listsAge ? item.names : null);
						// Not looked up on disk again: a list's names were, when it was made.
						item.toGet = own != null ? SizeOf(own.Where(n => !here.Contains(n) && names.Add(n))) : item.bytes > 0L ? item.bytes : -1L;
						left += Math.Max(0L, item.toGet);
					}
				}
				return left;
			}
		}

		// ------------------------------------------------------------------ space

		public sealed class Usage
		{
			/// <summary>Files of this app's downloads; the part of them more than one uses.</summary>
			public long Mine, MineShared;
			/// <summary>What of <see cref="Mine"/> belongs to the queue only.</summary>
			public long Arriving;
			/// <summary>How many downloads there were when the sizes were taken.</summary>
			public int Count;
			public long Converted;
			/// <summary>Tables, manifests and the bundles the app keeps for itself.</summary>
			public long Data;
			/// <summary>Files no download lists: played or listened to once, or from an app that keeps no list.</summary>
			public long Loose;
			/// <summary>Files only other apps' downloads list.</summary>
			public long Other;
			public string[] OtherApps = Array.Empty<string>();
			/// <summary>-1 when it cannot be told.</summary>
			public long Free = -1L;
			public long Total => Mine + Converted + Data + Loose + Other;
			internal Dictionary<string, long> Copies = new Dictionary<string, long>();
		}

		private static Usage usage;
		private static bool measuring;
		private static int usageVersion = -1;
		private static float usageAt, spaceAsked = -10f;
		private static readonly Dictionary<string, string> paths = new Dictionary<string, string>();
		private static HashSet<string> stems;
		private static int stemsAge = -1;

		/// <summary>The file of a bundle, remembered until the lists change: asked for all of them every few seconds.</summary>
		private static string PathOf(string name)
		{
			if (!paths.TryGetValue(name, out string path)) paths.Add(name, path = Bundles.GetServerBundlePath(name));
			return path;
		}

		/// <summary>A bundle's file without the version at its end.</summary>
		private static string Stem(string path)
		{
			int dot = path.LastIndexOf('.');
			return dot > path.LastIndexOf('/') ? path.Substring(0, dot) : path;
		}

		/// <summary>
		/// Every file of this app's manifest, whatever its version. Only of these it can be told whether a download lists
		/// them: another app may be on a newer manifest or have files of another region.
		/// </summary>
		private static async UniTask<HashSet<string>> StemsAsync()
		{
			if (stems != null && stemsAge == listsAge) return stems;
			int age = listsAge;
			IEnumerable<global::Sekai.AssetBundleElement> bundles = Bundles.ServerBundles.bundles.Values;
			// A hundred thousand names. Should a sync change the list meanwhile, this throws, and is done again the next time.
			HashSet<string> all = await UniTask.RunOnThreadPool(() => new HashSet<string>(bundles.Where(b => !b.isBuiltin).Select(b => Stem(ReSekaiPaths.BundleFile(b.cacheDirectoryName, b.cacheFileName, b.hash, b.crc))), StringComparer.OrdinalIgnoreCase));
			stemsAge = age;
			return stems = all;
		}
		private static HashSet<string> kept;
		private static int keptAge = -1;

		/// <summary>The files the app keeps for itself (<see cref="Host.Keep"/>).</summary>
		private static HashSet<string> Kept()
		{
			if (kept != null && keptAge == listsAge) return kept;
			keptAge = listsAge;
			return kept = new HashSet<string>(host.Keep == null ? Enumerable.Empty<string>() : Bundles.GetServerBundleNames().Where(host.Keep).Select(Bundles.GetServerBundlePath).Where(p => p != null), StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>The last count; a new one is made in the background when something changed (every few seconds at most).</summary>
		public static Usage Space
		{
			get
			{
				float time = Time.realtimeSinceStartup;
				// Asked for while it is drawn: on coming back to it, when something changed, and now and then for what others write.
				bool shown = time - spaceAsked < 1.5f;
				spaceAsked = time;
				if (!measuring && Supported && ReSekaiSync.IsReady && (usage == null || !shown || (time > usageAt && (usageVersion != Version || running.Count > 0 || converting != null || time > usageAt + 15f)))) MeasureSpace().Forget();
				return usage;
			}
		}

		private static async UniTaskVoid MeasureSpace()
		{
			measuring = true;
			usageVersion = Version;
			try
			{
				usage = await SpaceAsync();
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[ReSekaiDownloads] space: " + ex.Message);
				usage = usage ?? new Usage();
			}
			finally
			{
				usageAt = Time.realtimeSinceStartup + 5f;
				measuring = false;
			}
		}

		private static async UniTask<Usage> SpaceAsync()
		{
			int number = Data.done.Count;
			var uses = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			foreach (string name in Data.done.SelectMany(i => i.bundles)) Count(uses, name);
			HashSet<string> own = Kept();
			var coming = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string name in Data.queue.Where(i => i.bundles != null).SelectMany(i => i.bundles))
			{
				string path = PathOf(name);
				if (path != null) coming.Add(path);
			}
			var working = new HashSet<string>(parts.Values.Select(p => p.Temp), StringComparer.OrdinalIgnoreCase);
			Dictionary<string, HashSet<string>> apps = await UniTask.RunOnThreadPool(OtherApps);
			var theirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string name in apps.Values.SelectMany(n => n))
			{
				string path = PathOf(name);
				if (path != null) theirs.Add(path);
			}
			HashSet<string> known = await StemsAsync();
			var listed = new HashSet<string>(uses.Keys.Concat(coming).Concat(theirs).Select(Stem), StringComparer.OrdinalIgnoreCase);
			string remoteRoot = ReSekaiPaths.RemoteCache, remoteProduct = ReSekaiApp.Product;
			long free = FreeSpace(ReSekaiPaths.Cache);
			return await UniTask.RunOnThreadPool(() =>
			{
				var u = new Usage { Free = free, Count = number, OtherApps = apps.Where(a => a.Value.Count > 0).Select(a => a.Key).ToArray() };
				foreach ((string path, long size) in ServerFiles("bundles"))
				{
					if (uses.TryGetValue(path, out int count))
					{
						u.Mine += size;
						if (count > 1) u.MineShared += size;
					}
					else if (own.Contains(path)) u.Data += size;
					else if (coming.Contains(path) || working.Contains(path))
					{
						u.Mine += size;
						u.Arriving += size;
					}
					else if (path.EndsWith(".part", StringComparison.Ordinal)) continue;   // another app's, or left by a crash: gone within a day
					// Another version of a listed file, or one this manifest does not know: another app's, or an old one that goes by itself after two weeks.
					else if (theirs.Contains(path) || !known.Contains(Stem(path)) || listed.Contains(Stem(path))) u.Other += size;
					else u.Loose += size;
				}
				foreach ((string path, long size) in ServerFiles("patched"))
				{
					string file = path.Substring(path.LastIndexOf('/') + 1);
					u.Converted += size;
					if (file.Length > 16)
					{
						string prefix = file.Substring(0, 16);
						u.Copies[prefix] = (u.Copies.TryGetValue(prefix, out long have) ? have : 0L) + size;
					}
				}
				u.Data += ServerFiles("master", "manifest", "thumbnail", "cache").Sum(f => f.size);
				if (Directory.Exists(remoteRoot))
				{
					try
					{
						foreach (string sub in Directory.EnumerateDirectories(remoteRoot))
						{
							long bytes = FilesOf(sub).Sum(f => f.size);
							if (string.Equals(Path.GetFileName(sub), remoteProduct, StringComparison.OrdinalIgnoreCase)) u.Loose += bytes;
							else u.Other += bytes;
						}
						foreach (FileInfo file in new DirectoryInfo(remoteRoot).EnumerateFiles("*", SearchOption.TopDirectoryOnly))
						{
							try { u.Other += file.Length; } catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
						}
					}
					catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
				}
				return u;
			});

			void Count(Dictionary<string, int> counts, string name)
			{
				string path = PathOf(name);
				if (path != null) counts[path] = (counts.TryGetValue(path, out int n) ? n : 0) + 1;
			}
		}

		/// <summary>The files in these folders of every server.</summary>
		private static IEnumerable<(string path, long size)> ServerFiles(params string[] kinds)
		{
			return ReSekaiPaths.KnownServers().SelectMany(server => kinds.SelectMany(kind => FilesOf(ReSekaiPaths.Folder(server, kind))));
		}

		/// <summary>The files of a folder as ReSekaiPaths names them ("/" inside), with their sizes.</summary>
		private static List<(string path, long size)> FilesOf(string folder)
		{
			var files = new List<(string, long)>();
			if (!Directory.Exists(folder)) return files;
			var dir = new DirectoryInfo(folder);
			string full = dir.FullName.TrimEnd('/', '\\');
			foreach (FileInfo file in dir.EnumerateFiles("*", SearchOption.AllDirectories))
			{
				try
				{
					files.Add((folder + "/" + file.FullName.Substring(full.Length + 1).Replace('\\', '/'), file.Length));
				}
				catch (IOException)
				{
					// Gone meanwhile.
				}
			}
			return files;
		}

		/// <summary>Free bytes where the cache is; -1 when the system does not say.</summary>
		private static long FreeSpace(string folder)
		{
			try
			{
#if UNITY_ANDROID && !UNITY_EDITOR
				using (var stat = new AndroidJavaObject("android.os.StatFs", folder)) return stat.Call<long>("getAvailableBytes");
#else
				string full = Path.GetFullPath(folder);
				DriveInfo best = null;
				foreach (DriveInfo drive in DriveInfo.GetDrives())
				{
					if (full.StartsWith(drive.Name, StringComparison.OrdinalIgnoreCase) && (best == null || drive.Name.Length > best.Name.Length)) best = drive;
				}
				return best != null ? best.AvailableFreeSpace : -1L;
#endif
			}
			catch (Exception)
			{
				return -1L;
			}
		}

		/// <summary>The bundles the other apps' downloads list, by app.</summary>
		private static Dictionary<string, HashSet<string>> OtherApps()
		{
			var apps = new Dictionary<string, HashSet<string>>();
			string folder = Path.GetDirectoryName(FilePath);
			if (!Directory.Exists(folder)) return apps;
			foreach (string file in Directory.GetFiles(folder).Select(f => f.EndsWith(Backup, StringComparison.Ordinal) ? f.Substring(0, f.Length - Backup.Length) : f).Where(f => f.EndsWith(".json", StringComparison.Ordinal)).Distinct().ToList())
			{
				if (string.Equals(Path.GetFullPath(file), Path.GetFullPath(FilePath), StringComparison.OrdinalIgnoreCase)) continue;
				var names = new HashSet<string>();
				Store other = Read(file, repair: false);   // unreadable: better no deletion than a wrong one
				if (other == null) throw new IOException("无法读取其他程序的下载记录");
				foreach (Item item in (other.done ?? new List<Item>()).Concat(other.queue ?? new List<Item>())) names.UnionWith(item.bundles ?? new List<string>());
				apps[other.product ?? Path.GetFileNameWithoutExtension(file)] = names;
			}
			return apps;
		}

		/// <summary>What deleting would free by the last count: files (with converted copies) nothing else of this app uses.</summary>
		public static long Frees(ICollection<Item> items, out bool keepsShared)
		{
			var names = new HashSet<string>(items.SelectMany(i => i.bundles));
			int before = names.Count;
			names.ExceptWith(Data.done.Where(i => !items.Contains(i)).SelectMany(i => i.bundles));
			keepsShared = names.Count < before;
			long sum = 0L;
			foreach (string name in names)
			{
				if (host.Keep != null && host.Keep(name) || !IsHere(name)) continue;
				string path = PathOf(name);
				if (path == null) continue;
				sum += Bundles.GetServerBundleFileSize(name);
				if (usage != null && usage.Copies.TryGetValue(ReSekaiBundlePatcher.PatchedPrefix(path), out long copy)) sum += copy;
			}
			return sum;
		}

		/// <summary>Deletes downloads: their files go unless another download, here or in another app, lists them. Returns the bytes freed and the files that stayed because they are open.</summary>
		public static async UniTask<(long freed, int kept)> DeleteAsync(IReadOnlyCollection<Item> items)
		{
			NeedReady();
			Dictionary<string, HashSet<string>> apps = await UniTask.RunOnThreadPool(OtherApps);
			NeedReady();
			var names = new HashSet<string>(items.SelectMany(i => i.bundles));
			foreach (Item item in items)
			{
				Data.done.Remove(item);
				if (Data.queue.All(i => i.Id != item.Id)) gone.Add(item.Id);
			}
			names.ExceptWith(Data.done.Concat(Data.queue).Where(i => i.bundles != null).SelectMany(i => i.bundles));
			foreach (HashSet<string> theirs in apps.Values) names.ExceptWith(theirs);
			if (host.Keep != null) names.RemoveWhere(n => host.Keep(n));
			string[] files = names.Select(Bundles.GetServerBundlePath).Where(p => p != null).ToArray();
			Index();
			Save();
			return await Deleting(async () =>
			{
				here.ExceptWith(names);
				(long, int) result = await UniTask.RunOnThreadPool(() =>
				{
					var prefixes = new HashSet<string>(files.Select(ReSekaiBundlePatcher.PatchedPrefix));
					return Remove(files.Concat(ServerFiles("patched").Select(f => f.path).Where(p => IsCopyOf(p, prefixes))));
				});
				here.ExceptWith(names);
				return result;
			});
		}

		/// <summary>Which file belongs to what is only known with the manifest and after a look at the disk.</summary>
		private static void NeedReady()
		{
			if (!Ready) throw new InvalidOperationException("需要先完成同步");
		}

		/// <summary>No list is made and nothing is looked for on disk while files go.</summary>
		private static async UniTask<(long, int)> Deleting(Func<UniTask<(long, int)>> job)
		{
			deleting = true;
			hereAge++;
			listing?.Cancel();
			try
			{
				return await job();
			}
			finally
			{
				hereAge++;
				deleting = false;
				Version++;
			}
		}

		private static bool IsCopyOf(string path, HashSet<string> prefixes)
		{
			int at = path.LastIndexOf('/') + 1;
			return path.Length - at > 16 && prefixes.Contains(path.Substring(at, 16));
		}

		/// <summary>The converted copies: made again when they are needed.</summary>
		public static async UniTask<(long freed, int kept)> DeleteCopiesAsync()
		{
			(long, int) result = await UniTask.RunOnThreadPool(() => Remove(ServerFiles("patched").Select(f => f.path)));
			Version++;
			return result;
		}

		/// <summary>Files no download lists (see <see cref="Usage.Loose"/>), with their converted copies.</summary>
		public static async UniTask<(long freed, int kept)> DeleteLooseAsync()
		{
			NeedReady();
			Dictionary<string, HashSet<string>> apps = await UniTask.RunOnThreadPool(OtherApps);
			HashSet<string> known = await StemsAsync();
			NeedReady();
			// By name without the version: an app on another version of the game has another file of the same bundle.
			var listed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string name in Data.done.Concat(Data.queue).Where(i => i.bundles != null).SelectMany(i => i.bundles).Concat(apps.Values.SelectMany(n => n)))
			{
				string path = PathOf(name);
				if (path != null) listed.Add(Stem(path));
			}
			listed.UnionWith(Kept().Select(Stem));
			string remoteMine = Path.Combine(ReSekaiPaths.RemoteCache, ReSekaiApp.Product);
			return await Deleting(async () =>
			{
				var gone = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				(long, int) result = await UniTask.RunOnThreadPool(() =>
				{
					string[] loose = ServerFiles("bundles").Select(f => f.path).Where(p => !p.EndsWith(".part", StringComparison.Ordinal) && known.Contains(Stem(p)) && !listed.Contains(Stem(p))).ToArray();
					gone.UnionWith(loose);
					var prefixes = new HashSet<string>(loose.Select(ReSekaiBundlePatcher.PatchedPrefix));
					(long, int) removed = Remove(loose.Concat(ServerFiles("patched").Select(f => f.path).Where(p => IsCopyOf(p, prefixes))).Concat(FilesOf(remoteMine).Select(f => f.path)));
					if (Directory.Exists(remoteMine))
					{
						try
						{
							foreach (DirectoryInfo sub in new DirectoryInfo(remoteMine).GetDirectories("*", SearchOption.AllDirectories).OrderByDescending(d => d.FullName.Length))
							{
								try { if (!sub.EnumerateFileSystemInfos().Any()) sub.Delete(); }
								catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
							}
							if (!Directory.EnumerateFileSystemEntries(remoteMine).Any()) Directory.Delete(remoteMine);
						}
						catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
					}
					gone.RemoveWhere(File.Exists);
					return removed;
				});
				here.RemoveWhere(n => PathOf(n) is string path && gone.Contains(path));
				return result;
			});
		}

		/// <summary>The whole cache was emptied: nothing is downloaded any more, and the queue starts its files again.</summary>
		public static void CacheEmptied()
		{
			here.Clear();
			hereAge++;
			ForgetLists();
			gone.UnionWith(Data.done.Select(i => i.Id));
			Data.done.Clear();
			foreach (Item item in Data.queue.Where(i => i.State != State.Failed))
			{
				foreach (Transfer t in running.Where(t => t.Item == item).ToList()) Abort(t, keepPart: false);
				item.pending = null;
				item.listed = null;
				item.State = State.Queued;
			}
			parts.Clear();
			convertStop?.Cancel();
			usage = null;
			try
			{
				// For the other apps: what they had downloaded was deleted, not replaced by an update.
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
				File.WriteAllText(EmptiedPath, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				Debug.LogWarning("[ReSekaiDownloads] " + ex.Message);
			}
			Index();
			Touch();
		}

		private static string EmptiedPath => Path.Combine(Path.GetDirectoryName(FilePath), "emptied");

		/// <summary>When the whole cache was emptied last (Unix seconds); 0: never.</summary>
		private static long EmptiedAt()
		{
			try
			{
				return File.Exists(EmptiedPath) && long.TryParse(File.ReadAllText(EmptiedPath), out long at) ? at : 0L;
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				return 0L;
			}
		}

		private static (long, int) Remove(IEnumerable<string> paths)
		{
			long freed = 0L;
			int kept = 0;
			foreach (string path in paths)
			{
				var file = new FileInfo(path);
				if (!file.Exists) continue;
				long size = file.Length;
				// Some systems accept it for an open file, which then stays until it is closed.
				if (ReSekaiCache.TryDelete(path) && !File.Exists(path)) freed += size;
				else kept++;
			}
			return (freed, kept);
		}

		// ------------------------------------------------------------------ the file

		private static string FilePath => Path.Combine(ReSekaiPaths.Shared, "downloads", ReSekaiApp.Product + ".json");

		private const string Backup = ".bak";

		/// <summary>Guards the file and the three below; another window of the same app is not kept out by it.</summary>
		private static readonly object fileLock = new object();
		/// <summary>The file as this run read or wrote it last, and what was in it: tells what another window changed.</summary>
		private static DateTime fileTime;
		private static HashSet<string> fileDone = new HashSet<string>();
		/// <summary>Taken out here (cancelled, deleted): not to be taken over from the file again.</summary>
		private static readonly HashSet<string> gone = new HashSet<string>();
		private static bool saving;
		private static float savedAt = -10f;

		private static Store Data
		{
			get
			{
				if (store != null) return store;
				for (int attempt = 0; store == null && attempt < 4; attempt++)
				{
					try
					{
						lock (fileLock)
						{
							store = Read(FilePath, repair: true) ?? new Store();
							fileTime = TimeOf(FilePath);
							fileDone = new HashSet<string>(store.done.Select(i => i.Id));
						}
					}
					catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
					{
						// Another window is writing it. If it stays so, the first save takes over what is in it.
						Debug.LogWarning("[ReSekaiDownloads] " + ex.Message);
						Thread.Sleep(40);
					}
				}
				store = store ?? new Store();
				foreach (Item item in store.done) item.State = State.Done;
				foreach (Item item in store.queue) item.State = item.error != null ? State.Failed : State.Queued;
				return store;
			}
		}

		private static DateTime TimeOf(string path) => File.Exists(path) ? File.GetLastWriteTimeUtc(path) : default;

		/// <summary>
		/// A record file, else the one before it (left when an app was stopped in the middle of saving); null when there is
		/// none that can be read. Throws when it is there but cannot be opened. <paramref name="repair"/> puts a broken one
		/// aside.
		/// </summary>
		private static Store Read(string path, bool repair)
		{
			foreach (string file in new[] { path, path + Backup })
			{
				if (!File.Exists(file)) continue;
				string text = File.ReadAllText(file);
				try
				{
					Store read = JsonConvert.DeserializeObject<Store>(text);
					if (read != null)
					{
						read.done = (read.done ?? new List<Item>()).Where(i => i?.bundles != null && !string.IsNullOrEmpty(i.key)).ToList();
						read.queue = (read.queue ?? new List<Item>()).Where(i => i != null && !string.IsNullOrEmpty(i.key)).ToList();
						return read;
					}
				}
				catch (JsonException ex)
				{
					Debug.LogWarning($"[ReSekaiDownloads] {file}: {ex.Message}");
				}
				if (repair && file == path) File.Copy(file, path + ".bad", true);   // for a look
			}
			return null;
		}

		/// <summary>Writes the records, with what another window of this app wrote meanwhile. Returns what it had downloaded and what it deleted.</summary>
		private static (List<Item> more, HashSet<string> less) Write(Store mine, HashSet<string> without)
		{
			var more = new List<Item>();
			var less = new HashSet<string>();
			lock (fileLock)
			{
				if (TimeOf(FilePath) != fileTime && Read(FilePath, repair: true) is Store other)
				{
					var theirs = new HashSet<string>(other.done.Select(i => i.Id));
					less.UnionWith(mine.done.Select(i => i.Id).Where(id => fileDone.Contains(id) && !theirs.Contains(id)));
					mine.done.RemoveAll(i => less.Contains(i.Id));
					var ids = new HashSet<string>(mine.done.Select(i => i.Id));
					more.AddRange(other.done.Where(i => !ids.Contains(i.Id) && !without.Contains(i.Id)));
					mine.done.AddRange(more);
					ids.UnionWith(more.Select(i => i.Id));
					ids.UnionWith(mine.queue.Select(i => i.Id));
					mine.queue.AddRange(other.queue.Where(i => !ids.Contains(i.Id) && !without.Contains(i.Id)));
					mine.adopted |= other.adopted;
				}
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
				string temp = ReSekaiCache.TempFor(FilePath);
				try
				{
					File.WriteAllText(temp, JsonConvert.SerializeObject(mine), new UTF8Encoding(false));
					if (File.Exists(FilePath))
					{
						// At every moment one whole file is there under one of the two names.
						if (File.Exists(FilePath + Backup)) File.Delete(FilePath + Backup);
						File.Move(FilePath, FilePath + Backup);
					}
					File.Move(temp, FilePath);
				}
				finally
				{
					ReSekaiCache.TryDelete(temp);
				}
				fileTime = TimeOf(FilePath);
				fileDone = new HashSet<string>(mine.done.Select(i => i.Id));
			}
			return (more, less);
		}

		private static void Index()
		{
			byId.Clear();
			foreach (Item item in Data.done) byId[item.Id] = item;
			foreach (Item item in Data.queue) byId[item.Id] = item;
		}

		private static void Touch()
		{
			Version++;
			if (dirty) return;
			dirty = true;
			// All names of all downloads are a few MB of text: not after every song of a long queue.
			saveAt = Math.Max(Time.realtimeSinceStartup + 1f, savedAt + 5f);
		}

		private static Store Snapshot()
		{
			Store data = Data;
			return new Store
			{
				product = ReSekaiApp.Product, paused = data.paused, adopted = data.adopted,
				done = data.done.Select(i => i.Copy()).ToList(), queue = data.queue.Select(i => i.Copy()).ToList()
			};
		}

		private static void Save()
		{
			if (saving)
			{
				dirty = true;
				return;
			}
			SaveAsync().Forget();
		}

		private static async UniTaskVoid SaveAsync()
		{
			saving = true;
			dirty = false;
			Store copy = Snapshot();
			var without = new HashSet<string>(gone);
			try
			{
				(List<Item> more, HashSet<string> less) = await UniTask.RunOnThreadPool(() => Write(copy, without));
				savedAt = Time.realtimeSinceStartup;
				if (more.Count + less.Count > 0) TakeOver(more, less);
			}
			catch (Exception ex)
			{
				// Open in another program for a moment, or no space: tried again.
				Debug.LogWarning("[ReSekaiDownloads] save: " + ex.Message);
				dirty = true;
				saveAt = Time.realtimeSinceStartup + 5f;
			}
			finally
			{
				saving = false;
			}
		}

		/// <summary>What another window of this app downloaded or deleted.</summary>
		private static void TakeOver(List<Item> more, HashSet<string> less)
		{
			Data.done.RemoveAll(i => less.Contains(i.Id));
			foreach (Item item in more)
			{
				if (Data.done.Any(i => i.Id == item.Id)) continue;
				item.State = State.Done;
				Data.done.Add(item);
			}
			Index();
			Version++;
			LookAsync(more.SelectMany(i => i.bundles).Where(Bundles.ExistsBundleFile)).Forget();
		}

		/// <summary>The app ends or goes to the background: at once.</summary>
		private static void SaveNow()
		{
			if (store == null || !(dirty || saving)) return;
			try
			{
				Write(Snapshot(), new HashSet<string>(gone));
				dirty = false;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[ReSekaiDownloads] save: " + ex.Message);
			}
		}
	}
}
