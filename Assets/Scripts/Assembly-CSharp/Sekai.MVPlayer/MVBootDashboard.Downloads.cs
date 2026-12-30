using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using UnityEngine;
using D = ReSekai.ReSekaiDownloads;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	/// <summary>The song page's part of 下载: the button beside 播放, and 播放 waiting for a song's files.</summary>
	public partial class MVBootDashboard
	{
		private ReSekaiDownloadButton download;

		/// <summary>After a sync and on every return: what is here, and once what was played before there was a queue.</summary>
		private async UniTaskVoid CheckDownloadsAsync()
		{
			await D.CheckAsync();
			await D.AdoptAsync(() => MVDownloads.PlayedBefore(musics));
			if (this == null || launcher.Downloads == null || Current == null) return;
			// A song started from the game's own list or by the remote control was downloaded by the game's loading screen.
			foreach (D.Item item in MVDownloads.PlayedBefore(new[] { Current }))
			{
				if (D.Find(item.kind, item.key) != null) continue;
				await D.ListAsync(item, CancellationToken.None);
				if (this == null) return;
				D.Adopt(item);
			}
		}

		/// <summary>播放 was pressed and waits for the files.</summary>
		private bool Waiting => download != null && download.Waiting;

		/// <summary>Another song was chosen, or 取消播放: the download goes on, and nothing starts by itself.</summary>
		private static void StopWaiting()
		{
			foreach (D.Item item in D.Queue.Where(i => i.Waiting).ToList()) D.StopWaiting(item);
		}

		/// <summary>From Layout: what the button shows.</summary>
		private void RefreshDownload(MasterMusicAll music)
		{
			if (launcher.Downloads == null) return;
			download = download ?? new ReSekaiDownloadButton(launcher);
			// Offline the small files that say what the rest is may be missing: then the button has no size.
			bool look = !launcher.Busy && !MVCdn.Closed && (Online || IsFilm || D.IsHere(AssetBundleNames.GetMusicVideoDataBundleName(musicId)));
			download.Refresh(musicId + "|" + (int)mvKind + "|" + vocalId + "|" + originalMember, () => !ready || vocalId == 0 || music.musicVocals == null ? null : MVDownloads.SongItem(music, mvKind, new[] { vocalId }, originalMember), ready && look);
		}

		/// <summary>播放: at once when the files are here (or cannot be asked for), else after they are downloaded. Why not, or null.</summary>
		private string PlayWhenHere()
		{
			bool playable = ready && !launcher.Busy && musicId != 0 && vocalId != 0 && (IsFilm || MVDeck.IsComplete(musicId));
			if (launcher.Downloads == null || !playable || !Online) return Play();
			D.Item item = MVDownloads.SongItem(Current, mvKind, new[] { vocalId }, originalMember);
			List<string> names = D.KnownList(item);
			if (names != null && D.MissingBytes(names) == 0L)
			{
				D.Adopt(item);
				return Play();
			}
			int id = musicId;
			MVKind kind = mvKind;
			D.Add(MVDownloads.SongWith(Current, kind, vocalId, originalMember), true, () =>
			{
				if (this == null || musicId != id || mvKind != kind) return;
				string error = Play();
				if (error != null) Notice(error, ReSekaiToastKind.Warn);
			});
			return null;
		}

		/// <summary>播放 on the downloads page: that song, with its last version.</summary>
		private void PlayDownloaded(D.Item item)
		{
			if (!int.TryParse(item.key, out int id) || !HasMusic(id) || launcher.Busy) return;
			launcher.Page = 0;
			MVKind kind = MVDownloads.KindOf(item);
			if (id != musicId) SelectMusic(id, kind);
			else if (kind != mvKind) PickKind(kind);
			locateSong = true;
			PlayFromPage();
		}

		private void DrawDownloadPicture(Rect r, D.Item item)
		{
			if (MVDownloads.KindOf(item) != MVKind.None && int.TryParse(item.key, out int id))
			{
				DrawJacket(r, ready ? Master.GetMasterMusicAll(id) : null, false, 10f);
				return;
			}
			if (Event.current.type != EventType.Repaint) return;
			if (item.key == MVDownloads.Starred || !int.TryParse(item.key, out int character) || !ready)
			{
				G.Round(r, 10f, G.PanelColor);
				ReSekaiIcons.Draw(r, ReSekaiIcon.StarFilled, G.KeyColor, 24f);
				return;
			}
			// A character: the colour and the first letter of the given name.
			Color color = CharacterColor(character);
			G.Round(r, 10f, color);
			string name = Master.GetMasterGameCharacter(character)?.givenName ?? "?";
			G.Text(r, name.Substring(0, 1), 20, color.grayscale > 0.62f ? G.Hex(0x2A2940) : Color.white, true, TextAnchor.MiddleCenter, false, ReSekaiFont.Game);
		}

		private static readonly Dictionary<int, Color> characterColors = new Dictionary<int, Color>();

		private static Color CharacterColor(int character)
		{
			if (characterColors.TryGetValue(character, out Color known)) return known;
			string code = Master.GetAllMasterGameCharacterUnit()?.FirstOrDefault(u => u.gameCharacterId == character)?.colorCode;
			Color color = !string.IsNullOrEmpty(code) && UnityEngine.ColorUtility.TryParseHtmlString(code, out Color parsed) ? parsed : G.AccentFill;
			return characterColors[character] = color;
		}
	}
}
