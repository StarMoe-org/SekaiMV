using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai.MVPlayer.Mmd
{
	/// <summary>
	/// Which stage position an MMD model stands in for (own feature). One setting for every MV, kept in the app's folder;
	/// the MV applies it when it starts (<see cref="Apply"/>). The app ships no models: users load their own files.
	/// </summary>
	public static class MmdStandIns
	{
		private class Entry
		{
			public int slot;
			public string path;
		}

		/// <summary>A model the user brought in: where its file is and what was read from it.</summary>
		public class LibraryItem
		{
			public string path;
			/// <summary>The name and the author's note written in the file.</summary>
			public string name;
			public string comment;
			public int vertices;
			public int bodies;
			/// <summary>Why it cannot be used, or null.</summary>
			public string problem;
			public DateTime time;
			/// <summary>The credit as the user wrote it; null takes what is found (<see cref="MmdCredits"/>).</summary>
			public string credit;

			[JsonIgnore] public bool Missing;
			[JsonIgnore] public string FileName => Path.GetFileName(path);
			[JsonIgnore] public string Title => string.IsNullOrWhiteSpace(name) ? Path.GetFileNameWithoutExtension(path) : name.Trim();
			[JsonIgnore] public string Trouble => Missing ? "找不到文件，可能移走或改名了" : problem;
		}

		private class Store
		{
			public int version = 1;
			public List<Entry> slots = new List<Entry>();
			public List<LibraryItem> library = new List<LibraryItem>();
		}

		private static Store store;
		private static string cachedPath;
		private static DateTime cachedTime;
		private static PmxModel cachedModel;

		/// <summary>The last problems met while loading (missing textures, unreadable files), for status and toasts.</summary>
		public static readonly List<string> Problems = new List<string>();

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.AppData, "mmd_standins.json");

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
				store = store ?? new Store();
				store.slots = store.slots ?? new List<Entry>();
				store.slots.RemoveAll(e => e == null || e.slot < 0 || string.IsNullOrEmpty(e.path));
				store.library = store.library ?? new List<LibraryItem>();
				store.library.RemoveAll(m => m == null || string.IsNullOrEmpty(m.path));
				// Models set before there was a list are in it from the start; RefreshLibrary reads them.
				foreach (Entry e in store.slots)
				{
					if (!store.library.Exists(m => SamePath(m.path, e.path))) store.library.Add(new LibraryItem { path = e.path });
				}
				return store;
			}
		}

		/// <summary>The model file for a stage position (0-based), or null.</summary>
		public static string PathFor(int slot) => Data.slots.Find(e => e.slot == slot)?.path;

		public static IEnumerable<(int slot, string path)> Assigned
		{
			get
			{
				foreach (Entry e in Data.slots) yield return (e.slot, e.path);
			}
		}

		/// <summary>Sets (or with null clears) the model of a stage position and saves.</summary>
		public static void Set(int slot, string path)
		{
			Data.slots.RemoveAll(e => e.slot == slot);
			if (!string.IsNullOrEmpty(path)) Data.slots.Add(new Entry { slot = slot, path = path });
			Data.slots.Sort((a, b) => a.slot.CompareTo(b.slot));
			Save();
		}

		/// <summary>The models brought in so far, in the order they came; see <see cref="RefreshLibrary"/>.</summary>
		public static IReadOnlyList<LibraryItem> Library => Data.library;

		public static LibraryItem Find(string path) => path == null ? null : Data.library.Find(m => SamePath(m.path, path));

		private static bool SamePath(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

		/// <summary>Reads a model file and keeps it in the list (once per file); one that cannot be used says why.</summary>
		public static LibraryItem Import(string path)
		{
			LibraryItem item = Find(path);
			if (item == null) Data.library.Add(item = new LibraryItem { path = path });
			Describe(item);
			Save();
			return item;
		}

		/// <summary>Takes a model off the list and off every position (returns how many); the file stays where it is.</summary>
		public static int Forget(string path)
		{
			Data.library.RemoveAll(m => SamePath(m.path, path));
			int positions = Data.slots.RemoveAll(e => SamePath(e.path, path));
			Save();
			return positions;
		}

		/// <summary>Looks at the files again: gone, back, or changed since they were read.</summary>
		public static void RefreshLibrary()
		{
			bool changed = false;
			foreach (LibraryItem item in Data.library)
			{
				item.Missing = !File.Exists(item.path);
				if (item.Missing || File.GetLastWriteTimeUtc(item.path) == item.time) continue;
				Describe(item);
				changed = true;
			}
			if (changed) Save();
		}

		/// <summary>Keeps the user's wording of a model's credit; null goes back to what is found.</summary>
		public static void SetCredit(LibraryItem item, string credit)
		{
			if (item.credit == credit) return;
			item.credit = credit;
			Save();
		}

		private static void Describe(LibraryItem item)
		{
			item.Missing = !File.Exists(item.path);
			if (item.Missing) return;
			item.time = File.GetLastWriteTimeUtc(item.path);
			try
			{
				PmxModel model = Load(item.path);
				item.name = model.name;
				item.comment = model.comment;
				item.vertices = model.positions.Length;
				item.bodies = model.bodies.Length;
				item.problem = MmdStandIn.Unusable(model);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				item.problem = ex.Message;
			}
		}

		private static void Save()
		{
			try
			{
				string temp = FilePath + ".tmp";
				File.WriteAllText(temp, JsonConvert.SerializeObject(Data, Formatting.Indented));
				if (File.Exists(FilePath)) File.Delete(FilePath);
				File.Move(temp, FilePath);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		/// <summary>The model's display name: its PMX name, else the file name.</summary>
		public static string DisplayName(string path) => string.IsNullOrEmpty(path) ? null : Find(path)?.Title ?? Path.GetFileNameWithoutExtension(path);

		/// <summary>
		/// Puts the assigned models on the MV's characters, removes the ones no longer assigned. <paramref name="cast"/> has
		/// for each stage position the member's models: the member, the doubles some MVs keep on other sets (the MEIKO with
		/// the shaker at the start of クローバー♧クラブ) and the models of the cut-ins that show the member, who all get the
		/// position's model. Returns how many positions have stand-ins; problems go to <see cref="Problems"/>. With
		/// <paramref name="rebuild"/> the ones already there are built again (after the physics settings changed). With
		/// <paramref name="originalMembers"/> the MV plays with its own cast, so no model is used.
		/// </summary>
		public static int Apply(IReadOnlyList<Sekai.Core.CharacterModel[]> cast, bool originalMembers, bool rebuild = false)
		{
			Problems.Clear();
			var keep = new HashSet<MmdStandIn>();
			int positions = 0;
			for (int slot = 0; slot < cast.Count; slot++)
			{
				string path = originalMembers ? null : PathFor(slot);
				int before = keep.Count, built = 0;
				var watch = System.Diagnostics.Stopwatch.StartNew();
				foreach (Sekai.Core.CharacterModel character in cast[slot])
				{
					if (character == null) continue;
					MmdStandIn current = MmdStandIn.All.Find(s => s != null && s.Character == character);
					if (current != null && current.Source == path && !rebuild)
					{
						keep.Add(current);
						continue;
					}
					if (current != null) current.Retire();
					if (path == null) continue;
					try
					{
						PmxModel pmx = Load(path);
						MmdStandIn standIn = MmdStandIn.Attach(character, pmx, Path.GetDirectoryName(path), path);
						keep.Add(standIn);
						built++;
						foreach (string p in standIn.Model.problems) Report($"{slot + 1} 号位：{p}");
					}
					catch (Exception ex)
					{
						Debug.LogException(ex);
						Report($"{slot + 1} 号位的 MMD 模型没加载上：{ex.Message}");
					}
				}
				if (built > 0) Debug.Log($"[MmdStandIns] position {slot + 1}: {built} of {Path.GetFileName(path)} in {watch.ElapsedMilliseconds} ms");
				if (keep.Count > before) positions++;
			}
			foreach (MmdStandIn s in MmdStandIn.All.ToArray())
			{
				if (s != null && !keep.Contains(s)) s.Retire();
			}
			return positions;
		}

		/// <summary>Once, though a member's doubles have the same problem.</summary>
		private static void Report(string problem)
		{
			if (!Problems.Contains(problem)) Problems.Add(problem);
		}

		/// <summary>The parsed file, kept while it is unchanged (each MV start would read it again).</summary>
		private static PmxModel Load(string path)
		{
			if (!File.Exists(path)) throw new FileNotFoundException("找不到模型文件 " + path);
			DateTime time = File.GetLastWriteTimeUtc(path);
			if (cachedModel != null && cachedPath == path && cachedTime == time) return cachedModel;
			cachedModel = null;
			PmxModel model = PmxModel.Load(path);
			cachedPath = path;
			cachedTime = time;
			cachedModel = model;
			return model;
		}
	}

	/// <summary>The system's open-file dialog for .pmx files (Windows: comdlg32; elsewhere unsupported for now).</summary>
	public static class MmdFileDialog
	{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct OpenFileName
		{
			public int lStructSize;
			public IntPtr hwndOwner;
			public IntPtr hInstance;
			public string lpstrFilter;
			public string lpstrCustomFilter;
			public int nMaxCustFilter;
			public int nFilterIndex;
			public IntPtr lpstrFile;
			public int nMaxFile;
			public string lpstrFileTitle;
			public int nMaxFileTitle;
			public string lpstrInitialDir;
			public string lpstrTitle;
			public int Flags;
			public short nFileOffset;
			public short nFileExtension;
			public string lpstrDefExt;
			public IntPtr lCustData;
			public IntPtr lpfnHook;
			public string lpTemplateName;
			public IntPtr pvReserved;
			public int dwReserved;
			public int FlagsEx;
		}

		[DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern bool GetOpenFileNameW(ref OpenFileName ofn);

		[DllImport("user32.dll")]
		private static extern IntPtr GetActiveWindow();

		private const int OFN_NOCHANGEDIR = 0x8, OFN_PATHMUSTEXIST = 0x800, OFN_FILEMUSTEXIST = 0x1000, OFN_EXPLORER = 0x80000;

		public static bool Supported => true;

		/// <summary>A .pmx file chosen by the user, or null when cancelled. Modal: the app waits until it closes.</summary>
		public static string OpenPmx(string initialDir)
		{
			const int max = 4096;
			IntPtr buffer = Marshal.AllocHGlobal(max * 2);
			try
			{
				Marshal.Copy(new char[max], 0, buffer, max);
				var ofn = new OpenFileName
				{
					lStructSize = Marshal.SizeOf(typeof(OpenFileName)),
					hwndOwner = GetActiveWindow(),
					lpstrFilter = "MMD 模型（*.pmx）\0*.pmx\0\0",
					lpstrFile = buffer,
					nMaxFile = max,
					lpstrInitialDir = initialDir,
					lpstrTitle = "选择 MMD 模型（解压后的 .pmx 文件）",
					lpstrDefExt = "pmx",
					Flags = OFN_EXPLORER | OFN_NOCHANGEDIR | OFN_PATHMUSTEXIST | OFN_FILEMUSTEXIST
				};
				return GetOpenFileNameW(ref ofn) ? Marshal.PtrToStringUni(buffer) : null;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return null;
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}
		}
#else
		public static bool Supported => false;

		public static string OpenPmx(string initialDir) => null;
#endif
	}
}
