using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace ReSekai
{
	/// <summary>
	/// The download cache shared by all ReSekai apps (the servers' folders under <see cref="Root"/>, see ReSekaiPaths).
	/// Several apps, and several versions of one app, read and write it at the same time:
	/// - files are written under a temporary name and then moved into place; when the file is already there, another app
	///   stored the same content (bundle files carry their version in the name) and it is kept;
	/// - while apps run nothing is deleted that another app may still need, except by <see cref="Clean"/> and the
	///   cleanup of old versions, which skip files that are open. An app downloads again what it finds missing.
	/// </summary>
	public static class ReSekaiCache
	{
		[Serializable]
		private sealed class Settings
		{
			public string cacheRoot = string.Empty;
		}

		private static string root;
		private static int tempCounter;
		private static readonly string TempTag = Guid.NewGuid().ToString("N").Substring(0, 8);

		/// <summary>Settings of all ReSekai apps on this computer.</summary>
		public static string SettingsFile => Path.Combine(ReSekaiPaths.Shared, "settings.json");

		public static string DefaultRoot => ReSekaiPaths.Shared;

		/// <summary>
		/// Where the cache is for this run. Read at startup; a new location takes effect at the next start. A test run can
		/// start with <c>-cache-root &lt;folder&gt;</c> to use another folder without changing the setting.
		/// </summary>
		public static string Root => root ?? (root = CommandLineRoot() ?? (string.IsNullOrWhiteSpace(ConfiguredRoot) ? DefaultRoot : ConfiguredRoot));

		private static string CommandLineRoot()
		{
			string[] args = Environment.GetCommandLineArgs();
			for (int i = 0; i + 1 < args.Length; i++)
			{
				if (args[i] == "-cache-root" && !string.IsNullOrWhiteSpace(args[i + 1]))
				{
					return Path.GetFullPath(args[i + 1]);
				}
			}
			return null;
		}

		/// <summary>The location in the settings (empty = default); may differ from <see cref="Root"/> until the next start.</summary>
		public static string ConfiguredRoot => ReadSettings().cacheRoot ?? string.Empty;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			root = null;
			_ = Root;
			try
			{
				Tidy();
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[ReSekaiCache] tidy: " + ex.Message);
			}
		}

		// ---------------------------------------------------------------- the structure of the folder

		/// <summary>
		/// The number of the structure ReSekaiPaths describes. Count it up whenever that changes: what is there is then
		/// deleted at the start and downloaded again when it is needed. No code reads or moves an older structure.
		/// </summary>
		private const int Layout = 2;

		private const string LayoutFile = "layout.txt", Trash = "old-";

		/// <summary>What versions up to 2.6.0 made in the root.</summary>
		private static readonly string[] OldFolders = { "master", "bundles", "patched", "manifest" };

		/// <summary>
		/// At the start, before anything is read: deletes what is not of the present structure, tables that were never
		/// completed, and sources and versions nobody uses any more. What has to be out of the way is only renamed here; the
		/// deleting itself (it can be many GB) goes on in the background.
		/// </summary>
		private static void Tidy()
		{
			string at = Root;
			Directory.CreateDirectory(at);   // marked from the first start on: what this run downloads is of the present structure
			string mark = Path.Combine(at, LayoutFile);
			var old = new List<string>();
			bool same = File.Exists(mark) && File.ReadAllText(mark).Trim() == Layout.ToString();
			// A folder the user chose may have others of these names in it: they are ours when they have in them what we put there.
			bool isDefault = string.Equals(Path.GetFullPath(at), Path.GetFullPath(DefaultRoot), StringComparison.OrdinalIgnoreCase);
			if (!same) old.AddRange(ReSekaiPaths.AllServers.Select(k => Path.Combine("servers", k)).Where(f => isDefault || IsServer(Path.Combine(at, f))));
			if (isDefault || HasLists(Path.Combine(at, "manifest"))) old.AddRange(OldFolders);
			string trash = Path.Combine(at, Trash + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + TempTag);
			var stayed = new List<string>();
			foreach (string name in old)
			{
				string from = Path.Combine(at, name);
				if (!Directory.Exists(from)) continue;
				try
				{
					Directory.CreateDirectory(trash);
					Directory.Move(from, Path.Combine(trash, name.Replace(Path.DirectorySeparatorChar, '-')));
				}
				catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
				{
					stayed.Add(from);   // something of it is open: file by file, but not where the new structure goes
				}
			}
			foreach (string folder in stayed.Where(f => f.Contains("servers")).ToList())
			{
				DeleteTree(folder);
				stayed.Remove(folder);
			}
			if (!same) WriteAllBytes(mark, Encoding.UTF8.GetBytes(Layout.ToString()), replace: true);
			InBackground(() =>
			{
				foreach (string folder in stayed) DeleteTree(folder);
				foreach (string folder in Directory.GetDirectories(at, Trash + "*").Where(IsTrash)) DeleteTree(folder);
				foreach (string server in ReSekaiPaths.KnownServers()) TidyServer(server);
			});
		}

		private static bool IsServer(string folder)
		{
			return File.Exists(Path.Combine(folder, "bundles.bin")) || File.Exists(Path.Combine(folder, "data.txt")) || Directory.Exists(Path.Combine(folder, "manifest"));
		}

		private static bool HasLists(string manifest)
		{
			return Directory.Exists(manifest) && (File.Exists(Path.Combine(manifest, "appinfo.json")) || File.Exists(Path.Combine(manifest, "mirror-android.json")) || Directory.EnumerateFiles(manifest, "*.bin").Any());
		}

		private static bool IsTrash(string folder) => Path.GetFileName(folder).Length == Trash.Length + 14 + TempTag.Length && Path.GetFileName(folder).Skip(Trash.Length).Take(14).All(char.IsDigit);

		private static void InBackground(Action work)
		{
			void Try()
			{
				try
				{
					work();
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[ReSekaiCache] tidy: " + ex.Message);
				}
			}
			if (ReSekaiWeb.Active) Try();
			else Task.Run((Action)Try);
		}

		/// <summary>Deletes a folder; files another app has open stay, with the folders they are in.</summary>
		public static void DeleteTree(string folder)
		{
			if (!Directory.Exists(folder)) return;
			foreach (string file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)) TryDelete(file);
			DeleteEmpty(folder);
		}

		private static void DeleteEmpty(string folder)
		{
			foreach (string sub in Directory.GetDirectories(folder)) DeleteEmpty(sub);
			try
			{
				if (!Directory.EnumerateFileSystemEntries(folder).Any()) Directory.Delete(folder);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
			}
		}

		/// <summary>In a folder of tables: the apps that have all of theirs, a line each.</summary>
		public const string DoneFile = "_done.txt";

		public static bool IsDone(string folder, string app)
		{
			try
			{
				string file = Path.Combine(folder, DoneFile);
				return File.Exists(file) && File.ReadAllLines(file).Contains(app);
			}
			catch (IOException)
			{
				return false;
			}
		}

		public static void SetDone(string folder, string app)
		{
			if (IsDone(folder, app)) return;
			string file = Path.Combine(folder, DoneFile);
			string before = File.Exists(file) ? File.ReadAllText(file).TrimEnd() + "\n" : string.Empty;
			WriteAllBytes(file, Encoding.UTF8.GetBytes(before + app), replace: true);
		}

		/// <summary>Tables no app has completed (cut off; another app may be at them right now), and custom sources nobody has used for some days.</summary>
		private static void TidyServer(string server)
		{
			DateTime now = DateTime.UtcNow;
			foreach (string kind in new[] { "master", "manifest" })
			{
				string folder = ReSekaiPaths.Folder(server, kind);
				if (!Directory.Exists(folder)) continue;
				// By the last use of any source, not by today: whoever comes back after a month finds the one in use.
				string[] customs = Directory.GetDirectories(folder, ReSekaiPaths.CustomPrefix + "*");
				DateTime last = customs.Append(folder).Max(UsedAt);
				foreach (string custom in customs)
				{
					if (UsedAt(custom) < last.AddDays(-KeepDays)) DeleteTree(custom);
				}
				if (kind != "master" || ReSekaiWeb.Active) continue;
				foreach (string version in Directory.GetDirectories(folder).Where(d => !IsCustom(d)).Concat(Directory.GetDirectories(folder).Where(IsCustom).SelectMany(Directory.GetDirectories)))
				{
					if (!File.Exists(Path.Combine(version, DoneFile)) && Newest(version) < now.AddHours(-1)) DeleteTree(version);
				}
			}
		}

		private static bool IsCustom(string folder) => Path.GetFileName(folder).StartsWith(ReSekaiPaths.CustomPrefix, StringComparison.Ordinal);

		private const string UsedFile = "_used.txt";

		/// <summary>
		/// The folder of a source (its tables, or its lists) is in use now. One of an address of the user's own is deleted
		/// <see cref="KeepDays"/> days after the last use when another source has been used since.
		/// </summary>
		public static void SetUsed(string folder)
		{
			if (ReSekaiWeb.Active || !Directory.Exists(folder)) return;
			try
			{
				string file = Path.Combine(folder, UsedFile);
				if (File.Exists(file)) File.SetLastWriteTimeUtc(file, DateTime.UtcNow);
				else WriteAllBytes(file, new byte[0]);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
			}
		}

		private static DateTime UsedAt(string folder)
		{
			string file = Path.Combine(folder, UsedFile);
			return File.Exists(file) ? File.GetLastWriteTimeUtc(file) : IsCustom(folder) ? Directory.GetLastWriteTimeUtc(folder) : DateTime.MinValue.AddYears(1);
		}

		/// <summary>When a file in the folder, or in one of its folders, was written last.</summary>
		private static DateTime Newest(string folder)
		{
			return new DirectoryInfo(folder).EnumerateFiles("*", SearchOption.AllDirectories).Select(f => f.LastWriteTimeUtc).Append(Directory.GetLastWriteTimeUtc(folder)).Max();
		}

		/// <summary>The newest versions of the tables stay, and the one in use.</summary>
		public const int KeepVersions = 2;

		/// <summary>After a sync: older versions go.</summary>
		public static void KeepTables(string version)
		{
			string folder = Path.GetDirectoryName(version);
			KeepNewest(folder, KeepVersions, version, folders: true);
			SetUsed(folder);
		}

		private static Settings ReadSettings()
		{
			try
			{
				if (File.Exists(SettingsFile))
				{
					return JsonUtility.FromJson<Settings>(File.ReadAllText(SettingsFile)) ?? new Settings();
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[ReSekaiCache] settings: " + ex.Message);
			}
			return new Settings();
		}

		/// <summary>Moves the cache of all apps from their next start (empty = default). Files at the old place stay.</summary>
		public static void SetRoot(string folder)
		{
			Settings settings = ReadSettings();
			settings.cacheRoot = string.IsNullOrWhiteSpace(folder) ? string.Empty : Path.GetFullPath(folder.Trim());
			if (!string.IsNullOrEmpty(settings.cacheRoot))
			{
				Directory.CreateDirectory(settings.cacheRoot);
			}
			ReSekaiShared.Put("cacheRoot", settings.cacheRoot);   // the other keys in the file stay
		}

		// ---------------------------------------------------------------- writing

		/// <summary>A temporary name next to the file, unique for this process and call.</summary>
		public static string TempFor(string path)
		{
			return $"{path}.{TempTag}{Interlocked.Increment(ref tempCounter)}.part";
		}

		/// <summary>
		/// Puts a finished temporary file in place. If the file is there already it is kept and the temporary file is
		/// dropped, unless <paramref name="replace"/>; a file another app has open is kept either way.
		/// </summary>
		public static void Commit(string temp, string path, bool replace = false)
		{
			if (File.Exists(path))
			{
				if (!replace || !TryDelete(path))
				{
					TryDelete(temp);
					return;
				}
			}
			try
			{
				File.Move(temp, path);
			}
			catch (IOException) when (File.Exists(path))
			{
				TryDelete(temp);
			}
		}

		public static void WriteAllBytes(string path, byte[] data, bool replace = false)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			string temp = TempFor(path);
			try
			{
				File.WriteAllBytes(temp, data);
			}
			catch
			{
				TryDelete(temp);
				throw;
			}
			Commit(temp, path, replace);
		}

		public static bool TryDelete(string path)
		{
			try
			{
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				return true;
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				return false;
			}
		}

		/// <summary>A complete bundle file of the given size is on disk (stored by this or another app).</summary>
		public static bool IsComplete(string path, long size)
		{
			try
			{
				var info = new FileInfo(path);
				return info.Exists && (size <= 0 || info.Length == size);
			}
			catch (Exception)
			{
				return false;
			}
		}

		// ---------------------------------------------------------------- old versions

		/// <summary>
		/// Keeps <paramref name="current"/> and the newest <paramref name="keep"/> entries of a folder (files or folders,
		/// by last write time) and deletes the rest; entries another app has open stay.
		/// </summary>
		public static void KeepNewest(string folder, int keep, string current = null, bool folders = false, string pattern = "*")
		{
			try
			{
				if (!Directory.Exists(folder))
				{
					return;
				}
				var dir = new DirectoryInfo(folder);
				FileSystemInfo[] items = folders ? (FileSystemInfo[])dir.GetDirectories(pattern).Where(d => !IsCustom(d.Name)).ToArray() : dir.GetFiles(pattern);
				string currentFull = current != null ? Path.GetFullPath(current).TrimEnd('/', '\\') : null;
				int kept = 0;
				foreach (FileSystemInfo item in items.OrderByDescending(i => i.LastWriteTimeUtc))
				{
					bool isCurrent = currentFull != null && string.Equals(item.FullName.TrimEnd('/', '\\'), currentFull, StringComparison.OrdinalIgnoreCase);
					if (isCurrent || kept++ < keep)
					{
						continue;
					}
					try
					{
						if (item is DirectoryInfo d)
						{
							d.Delete(true);
						}
						else
						{
							item.Delete();
						}
					}
					catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
					{
					}
				}
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				Debug.LogWarning("[ReSekaiCache] " + ex.Message);
			}
		}

		private static readonly HashSet<string> swept = new HashSet<string>();

		/// <summary>
		/// Once per run and server, after its list of bundles is loaded: deletes bundle files that are not in it and were not
		/// written for <see cref="KeepDays"/> days (another app on an older version downloads them again if it needs them),
		/// converted copies whose downloaded file is gone, and temporary files left by crashed runs.
		/// </summary>
		public static void SweepOldVersions(IEnumerable<string> currentBundleFiles, string server = ReSekaiPaths.Japan)
		{
			// The page's bundles only live for the session.
			if (ReSekaiWeb.Active) return;
			lock (swept)
			{
				if (!swept.Add(server)) return;
			}
			var current = new HashSet<string>(currentBundleFiles, StringComparer.OrdinalIgnoreCase);
			string bundles = ReSekaiPaths.Folder(server, "bundles");
			string patched = ReSekaiPaths.Folder(server, "patched");
			Task.Run(() =>
			{
				try
				{
					DateTime old = DateTime.UtcNow.AddDays(-KeepDays);
					DateTime stale = DateTime.UtcNow.AddDays(-1);
					var prefixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					int deleted = 0;
					if (Directory.Exists(bundles))
					{
						string bundlesFull = new DirectoryInfo(bundles).FullName.TrimEnd('/', '\\');
						foreach (FileInfo file in new DirectoryInfo(bundles).EnumerateFiles("*", SearchOption.AllDirectories))
						{
							// The same string ReSekaiPaths.BundleFile builds: the patcher's file names hash it.
							string relative = file.FullName.Substring(bundlesFull.Length + 1).Replace('\\', '/');
							string path = bundles + "/" + relative;
							bool isTemp = file.Name.EndsWith(".part", StringComparison.Ordinal);
							if ((isTemp && file.LastWriteTimeUtc < stale) || (!isTemp && !current.Contains(path) && file.LastWriteTimeUtc < old))
							{
								if (TryDelete(file.FullName)) deleted++;
								continue;
							}
							if (!isTemp)
							{
								prefixes.Add(ReSekaiBundlePatcher.PatchedPrefix(path));
							}
						}
					}
					if (Directory.Exists(patched))
					{
						foreach (FileInfo file in new DirectoryInfo(patched).EnumerateFiles())
						{
							bool isTemp = file.Name.EndsWith(".part", StringComparison.Ordinal);
							bool orphan = !isTemp && file.Name.Length > 16 && !prefixes.Contains(file.Name.Substring(0, 16)) && file.LastWriteTimeUtc < stale;
							if ((isTemp && file.LastWriteTimeUtc < stale) || orphan)
							{
								if (TryDelete(file.FullName)) deleted++;
							}
						}
					}
					if (deleted > 0)
					{
						Debug.Log($"[ReSekaiCache] removed {deleted} old files");
					}
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[ReSekaiCache] sweep: " + ex.Message);
				}
			});
		}

		public const int KeepDays = 14;

		// ---------------------------------------------------------------- whole cache

		/// <summary>Size of the whole cache in bytes (walks the folders: call off the main thread).</summary>
		public static long Size()
		{
			long total = 0;
			foreach (string dir in CacheFolders())
			{
				try
				{
					if (Directory.Exists(dir))
					{
						total += new DirectoryInfo(dir).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
					}
				}
				catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
				{
				}
			}
			return total;
		}

		/// <summary>
		/// Deletes the cache of all apps. Files another app has open stay. Every app downloads again what it needs.
		/// Returns the bytes freed and the number of files that stayed.
		/// </summary>
		public static (long freed, int kept) Clean()
		{
			long freed = 0;
			int kept = 0;
			foreach (string dir in CacheFolders())
			{
				if (!Directory.Exists(dir))
				{
					continue;
				}
				foreach (FileInfo file in new DirectoryInfo(dir).GetFiles("*", SearchOption.AllDirectories))
				{
					long length = file.Length;
					// Some systems accept it for an open file, which then stays until it is closed.
					if (TryDelete(file.FullName) && !File.Exists(file.FullName))
					{
						freed += length;
					}
					else
					{
						kept++;
					}
				}
				foreach (DirectoryInfo sub in new DirectoryInfo(dir).GetDirectories("*", SearchOption.AllDirectories).OrderByDescending(d => d.FullName.Length))
				{
					try
					{
						if (!sub.EnumerateFileSystemInfos().Any())
						{
							sub.Delete();
						}
					}
					catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
					{
					}
				}
			}
			return (freed, kept);
		}

		private static IEnumerable<string> CacheFolders()
		{
			yield return ReSekaiPaths.Servers;
			yield return ReSekaiPaths.RemoteCache;
			if (!ReSekaiWeb.Active) yield break;
			yield return ReSekaiPaths.Bundles;   // the page's are elsewhere, for the session only
			yield return ReSekaiPaths.Patched;
		}
	}
}
