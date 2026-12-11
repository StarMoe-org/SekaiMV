using System;
using System.IO;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Writes files (the favorites, the songs' names) so that a kill in the middle of a write (Android stops an
	/// app swiped away at any moment) never leaves a half file: the text goes to a .tmp file first and then replaces the old
	/// one, which stays as .bak; reading falls back to the .bak when the file is missing or broken.
	/// </summary>
	public static class MVSafeFile
	{
		public static void Write(string path, string text)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			string tmp = path + ".tmp";
			File.WriteAllText(tmp, text);
			if (File.Exists(path))
			{
				File.Replace(tmp, path, path + ".bak");
			}
			else
			{
				File.Move(tmp, path);
			}
		}

		/// <summary>The parsed file, its .bak when it cannot be read, or null when there is neither.</summary>
		public static T Read<T>(string path, Func<string, T> parse) where T : class
		{
			foreach (string p in new[] { path, path + ".bak" })
			{
				if (!File.Exists(p)) continue;
				try
				{
					T value = parse(File.ReadAllText(p));
					if (value != null) return value;
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[SekaiMV] " + Path.GetFileName(p) + " unreadable: " + ex.Message);
				}
			}
			return null;
		}
	}
}
