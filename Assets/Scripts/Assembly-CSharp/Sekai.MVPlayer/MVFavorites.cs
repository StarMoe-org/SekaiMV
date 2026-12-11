using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>The songs marked 收藏 on this device (user/favorites.json, song ids).</summary>
	public static class MVFavorites
	{
		private static HashSet<int> ids;

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.User, "favorites.json");

		private static HashSet<int> Ids
		{
			get
			{
				if (ids != null) return ids;
				try
				{
					ids = MVSafeFile.Read(FilePath, JsonConvert.DeserializeObject<HashSet<int>>);
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
				return ids ?? (ids = new HashSet<int>());
			}
		}

		public static int Count => Ids.Count;

		/// <summary>Bumped on every change, for lists filtered by it.</summary>
		public static int Version { get; private set; }

		public static bool Has(int musicId) => Ids.Contains(musicId);

		public static void Toggle(int musicId)
		{
			if (!Ids.Remove(musicId)) Ids.Add(musicId);
			Version++;
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
				MVSafeFile.Write(FilePath, JsonConvert.SerializeObject(Ids));
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}
	}
}
