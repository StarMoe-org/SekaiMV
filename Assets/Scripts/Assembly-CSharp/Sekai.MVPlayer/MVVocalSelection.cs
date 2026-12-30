using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai.MVPlayer
{
	/// <summary>Choose a vocal on entering a song, never when simply refreshing its view.</summary>
	public static class MVVocalSelection
	{
		private const string PrefDefaultVocal = "MV_DEFAULT_VOCAL_TYPE";

		public enum DefaultVocalPreference
		{
			Sekai,
			VirtualSinger
		}

		public static DefaultVocalPreference DefaultVocal
		{
			get => PlayerPrefs.GetString(PrefDefaultVocal, "sekai") == "virtual_singer"
				? DefaultVocalPreference.VirtualSinger : DefaultVocalPreference.Sekai;
			set
			{
				string stored = value == DefaultVocalPreference.VirtualSinger ? "virtual_singer" : "sekai";
				if (PlayerPrefs.GetString(PrefDefaultVocal) == stored) return;
				PlayerPrefs.SetString(PrefDefaultVocal, stored);
				PlayerPrefs.Save();
			}
		}

		internal static bool IsValid(MasterMusicAll music, int vocalId)
		{
			return vocalId > 0 && music?.musicVocals?.Any(v => v != null && v.id == vocalId && v.musicId == music.id) == true;
		}

		/// <summary>The version to begin with for a kind of MV: of those the open servers have and that go with it.</summary>
		public static int Resolve(MasterMusicAll music, MVKind kind)
		{
			return music == null ? 0 : Resolve(music, MVCatalog.VocalsOf(music).Where(v => MVCatalog.Fits(music.id, v.id, kind)));
		}

		public static int Resolve(MasterMusicAll music, IEnumerable<MasterMusicVocal> candidates = null)
		{
			if (music == null) return 0;
			var source = candidates ?? music.musicVocals;
			if (source == null) return 0;
			var vocals = source.Where(v => v != null && v.id > 0 && v.musicId == music.id)
				.OrderBy(v => v.seq).ThenBy(v => v.id).ToList();
			if (vocals.Count == 0) return 0;

			int? played = MVPresets.LastPlayedVocal(music.id);
			if (played.HasValue && vocals.Any(v => v.id == played.Value)) return played.Value;

			// Both master types use the official バーチャル・シンガーver. caption.
			bool sekai = DefaultVocal == DefaultVocalPreference.Sekai;
			MasterMusicVocal preferred = vocals.FirstOrDefault(v => sekai
				? v.MusicVocalType == MusicVocalType.sekai
				: v.MusicVocalType == MusicVocalType.original_song || v.MusicVocalType == MusicVocalType.virtual_singer);
			if (preferred != null) return preferred.id;

			if (music.musicVocals != null && !music.musicVocals.Contains(null))
			{
				MasterMusicVocalModel fallback = MusicUtility.GetMasterMusicVocal(new MasterMusicAllModel(music),
					ApplicationLocalSettings.LoadFromStorage().DefaultMusicType);
				if (fallback != null && vocals.Any(v => v.id == fallback.Id)) return fallback.Id;
			}
			return vocals[0].id;
		}
	}
}
