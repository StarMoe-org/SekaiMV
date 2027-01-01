using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MVPlayer
{
	/// <summary>The song list, as SekaiSL's: search, the units' tabs, filter and orders (the game's song select), 随机.</summary>
	public partial class MVBootDashboard
	{
		private const string PrefListUnit = "MV_LIST_UNIT";
		private const string PrefListKinds = "MV_LIST_KINDS", PrefListHeads = "MV_LIST_HEADS", PrefListServer = "MV_LIST_SERVER", PrefListScope = "MV_LIST_SCOPE", PrefListNew = "MV_LIST_NEW";
		private const string PrefListOrder = "MV_LIST_ORDER", PrefListBackwards = "MV_LIST_BACKWARDS";

		/// <summary>The game's unit tabs (CategoryTabType), with 收藏 where it has the player's own lists.</summary>
		private static readonly string[] UnitLabels = { "全部", "★", "VS", "LN", "MMJ", "VBS", "WS", "25", "其他" };

		private static readonly string[] UnitTips =
		{
			null, "已收藏的歌曲", "VIRTUAL SINGER", "Leo/need", "MORE MORE JUMP!", "Vivid BAD SQUAD", "Wonderlands×Showtime", "25时，Nightcord见。", null
		};

		private static readonly MusicTag[] UnitTags =
		{
			MusicTag.all, MusicTag.all, MusicTag.vocaloid, MusicTag.light_music_club, MusicTag.idol, MusicTag.street, MusicTag.theme_park, MusicTag.school_refusal, MusicTag.other
		};

		private const int UnitFavorites = 1;

		private static readonly string[] SortLabels = { "上线时间", "歌名", "编号" };
		private const int SortDate = 0, SortTitle = 1, SortId = 2;

		/// <summary>The two directions of each order.</summary>
		private static readonly string[][] SortWays = { new[] { "从新到旧", "从旧到新" }, new[] { "正序", "倒序" }, new[] { "从小到大", "从大到小" } };

		private static readonly string[] ScopeLabels = { "全部", "共有", "特供" };
		private const int ScopeShared = 1, ScopeSpecial = 2;

		private static readonly string[] NewLabels = { "全部", "书下曲" };

		/// <summary>人数 of a 3D MV; the first is any.</summary>
		private static readonly int[] Heads = { 0, 1, 2, 3, 4, 5, 6, MVStage.Everybody };
		private static readonly string[] HeadLabels = Heads.Select(n => n == 0 ? "全部" : n.ToString()).ToArray();

		private const string PrefListSaved = "MV_LIST_SAVED";

		/// <summary>下载状态 of the filter.</summary>
		private static readonly string[] SavedLabels = { "全部", "已下载", "未下载" };

		private int listUnit, listSaved, listScope, listNew;

		/// <summary>人数: 1–6, 26, or 0 for any.</summary>
		private int listHeads;

		/// <summary>The kinds of MV listed, at least one.</summary>
		private MVKind listKinds = MVKind.Stage;

		/// <summary>The server of the filter 区服 (its key), empty for all. Without effect while that one is not open.</summary>
		private string listServer = string.Empty;
		private int listSort = -1;
		private bool listBackwards;

		/// <summary>The kind each listed song is shown and played with: the first of its MVs the filters let through.</summary>
		private readonly Dictionary<int, MVKind> shownKinds = new Dictionary<int, MVKind>();
		private static string search = string.Empty;   // static: kept over a play, which makes the page anew
		private string shownFor;
		private readonly List<MasterMusicAll> shown = new List<MasterMusicAll>();
		/// <summary>How the listed songs answer the search (MVNames.Find); empty without a search.</summary>
		private readonly Dictionary<int, MVNames.Hit> hits = new Dictionary<int, MVNames.Hit>();
		private readonly MVJackets jackets = new MVJackets();
		private Vector2 listScroll;
		private float listHeight;
		/// <summary>Scroll the list to the picked song.</summary>
		private bool locateSong;

		private bool filterOpen;
		private Vector2 filterScroll;
		private float filterHeight = 220f, filterTall;   // the second: in one column

		private ReSekaiServer ListServer => MVServers.Open.Length < 2 ? null : MVServers.Open.FirstOrDefault(s => s.Key == listServer);

		private int ListScope => MVServers.Open.Length < 2 ? 0 : listScope;

		private int ListHeads => (listKinds & MVKind.Stage) == 0 ? 0 : listHeads;

		private bool ListFiltered => listKinds != MVKind.Stage || ListHeads != 0 || ListServer != null || ListScope != 0 || listNew != 0 || listSaved != 0;

		private void ResetFilters()
		{
			listKinds = MVKind.Stage;
			listHeads = listScope = listNew = listSaved = 0;
			listServer = string.Empty;
		}

		private void LoadListPicks()
		{
			if (listSort >= 0) return;
			int Pick(string key, int count) => Mathf.Clamp(PlayerPrefs.GetInt(key, 0), 0, count - 1);
			listUnit = Pick(PrefListUnit, UnitLabels.Length);
			listKinds = (MVKind)PlayerPrefs.GetInt(PrefListKinds, 0) & MVKind.All;
			if (listKinds == MVKind.None) listKinds = MVKind.Stage;
			listHeads = PlayerPrefs.GetInt(PrefListHeads, 0);
			if (Array.IndexOf(Heads, listHeads) < 0) listHeads = 0;
			listServer = PlayerPrefs.GetString(PrefListServer, string.Empty);
			listScope = Pick(PrefListScope, ScopeLabels.Length);
			listNew = Pick(PrefListNew, NewLabels.Length);
			listSaved = launcher.Downloads != null ? Pick(PrefListSaved, SavedLabels.Length) : 0;
			listSort = Pick(PrefListOrder, SortLabels.Length);
			listBackwards = PlayerPrefs.GetInt(PrefListBackwards, 0) != 0;
		}

		private void SaveListPicks()
		{
			PlayerPrefs.SetInt(PrefListUnit, listUnit);
			PlayerPrefs.SetInt(PrefListKinds, (int)listKinds);
			PlayerPrefs.SetInt(PrefListHeads, listHeads);
			PlayerPrefs.SetString(PrefListServer, listServer);
			PlayerPrefs.SetInt(PrefListScope, listScope);
			PlayerPrefs.SetInt(PrefListNew, listNew);
			PlayerPrefs.SetInt(PrefListSaved, listSaved);
			PlayerPrefs.SetInt(PrefListOrder, listSort);
			PlayerPrefs.SetInt(PrefListBackwards, listBackwards ? 1 : 0);
			PlayerPrefs.Save();
		}

		private void DrawList(Rect rect)
		{
			LoadListPicks();
			G.Panel(rect);
			bool compact = launcher.Compact;
			float pad = compact ? 12f : 20f;
			var col = new G.Column(rect.x + pad, rect.y + pad, rect.width - pad * 2f);
			bool was = GUI.enabled;
			GUI.enabled = was && ready;

			SearchKeys();
			float toolHeight = compact ? G.ControlHeight : G.LargeControlHeight;
			var tools = new G.Row(col.Take(toolHeight, compact ? 8f : 10f), 8f);
			Rect random = tools.FromRight(Mathf.Max(56f, G.ButtonWidth("随机", ReSekaiIcon.None, 14, tools.H, null, ReSekaiIcon.None, null, false, 14f)));
			ReSekaiIcon filterIcon = compact ? ReSekaiIcon.None : ReSekaiIcon.List;
			Rect filter = tools.FromRight(Mathf.Max(56f, G.ButtonWidth("筛选", filterIcon, 14, tools.H)));
			Rect field = tools.Rest();
			// The longest hint that fits (the field is narrower on a small window).
			const string longHint = "搜索歌名、译名、别名、作者、编号", shortHint = "歌名、别名、作者、编号";
			float room = field.width - 56f;
			string hint = G.Measure(longHint, 14) <= room ? longHint : G.Measure(shortHint, 14) <= room ? shortHint : "搜索";
			search = G.TextField(field, SearchField, search, 40, hint, ReSekaiIcon.Search);
			if (G.Button(filter, "筛选", filterIcon, ListFiltered ? G.Look.Tinted : G.Look.Panel, false, ListFiltered ? "筛选和排序（已筛选）" : "筛选和排序", null, 14))
			{
				filterOpen = true;
				filterScroll = Vector2.zero;
			}
			if (G.Button(random, "随机", ReSekaiIcon.None, G.Look.Panel, false, "从当前列表中随机选择一首", null, 14) && !launcher.Busy) PickRandom();
			int unit = G.Segmented(col.Take(G.SegmentedHeight, compact ? 8f : 10f), UnitLabels, listUnit, 12, -1, UnitTips);
			if (unit >= 0 && unit != listUnit)
			{
				listUnit = unit;
				SaveListPicks();
			}

			string picks = string.Join("|", search, listUnit, (int)listKinds, ListHeads, ListServer?.Key, ListScope, listNew, listSort, listBackwards, listSaved) + "|";
			string key = picks + string.Join("|", listSaved != 0 ? ReSekaiDownloads.Version : 0, ListHeads != 0 ? MVStage.Version : 0, MVFavorites.Version, MVNames.Version, MVServers.Version, musics.Count);
			if (shownFor != key)
			{
				bool same = shownFor != null && shownFor.StartsWith(picks);
				if (shownFor == null)
				{
					// A new panel: stay with the picked song.
					locateSong = true;
				}
				else if (!same)
				{
					// A new search shows its best matches from the top; another tab, filter or order (or the search cleared)
					// keeps the chosen song in sight when it is still listed.
					if (search != shownSearch && search.Length > 0) listScroll = Vector2.zero;
					else locateSong = true;
				}
				shownFor = key;
				shownSearch = search;
				hits.Clear();
				List<(MasterMusicAll music, MVKind kind)> list = FilterAndSort(FindMusics(search, hits));
				// Found by a name before found by a person, in whatever order is picked.
				if (hits.Count > 0) list = list.OrderBy(x => hits[x.music.id].Match).ToList();
				shown.Clear();
				shownKinds.Clear();
				foreach ((MasterMusicAll music, MVKind kind) in list)
				{
					shown.Add(music);
					shownKinds[music.id] = kind;
				}
				if (musicId != 0 && ready) RefreshKind();
				if (spinId != 0 && shown.All(m => m.id != spinId)) spinId = 0;
			}

			Rect view = new Rect(col.X, col.Y, rect.xMax - col.X - 6f, rect.yMax - col.Y - (compact ? 8f : 14f));
			listHeight = view.height;
			if (shown.Count == 0)
			{
				if (Event.current.type == EventType.Repaint) FollowRing(0);
				DrawEmptyList(new Rect(view.x, view.y, col.W, view.height));
			}
			else if (spinId != 0)
			{
				if (Event.current.type == EventType.Repaint) FollowRing(0);
				DrawSpin(view, Mathf.Min(view.width - 12f, col.W));
			}
			else
			{
				DrawSongs(view, col.W);
			}
			GUI.enabled = was;
		}

		private const string SearchField = "mv-search";

		/// <summary>The search the shown list was made for (a new one starts the list at the top).</summary>
		private string shownSearch = string.Empty;

		private int searchKeyFrame = -1;

		/// <summary>
		/// ↓ in the search field: leave the field, choose the first song found and put the ring on it (the arrows then
		/// move on through the list, Return plays). Return stays with the field: it may be committing an input method's
		/// text. Not while an input method is composing, nor under a dialog.
		/// </summary>
		private void SearchKeys()
		{
			if (Event.current.type != EventType.Layout || searchKeyFrame == Time.frameCount || !ready || launcher.Busy || spinId != 0) return;
			if (filterOpen || pickSlot >= 0 || wardrobeOpen || specialCutsOpen || lineupsOpen || creditsOpen || launcher.Asking || launcher.Page != 0) return;
			if (GUI.GetNameOfFocusedControl() != SearchField || !string.IsNullOrEmpty(Input.compositionString)) return;
			if (!ReSekaiInput.PressedOnKeyboard(ReSekaiAction.Down)) return;
			searchKeyFrame = Time.frameCount;
			if (shown.Count == 0) return;
			ReSekaiInput.LeaveField();
			G.NavClear();
			if (shown[0].id != musicId) SelectMusic(shown[0].id);
			locateSong = true;
			ringStartFrame = Time.frameCount;
		}

		/// <summary>The song the focus ring rests on in the list: the choice follows it (from Update, see <see cref="TickListKeys"/>).</summary>
		private int followId;
		private float followSince;

		/// <summary>The frame the ring was asked onto the chosen song (shown from the next one, when that row is drawn); -1 for none.</summary>
		private int ringStartFrame = -1;

		/// <summary>
		/// From Update. The arrows (and a pad) move the kit's focus ring through the list; the chosen song follows the ring
		/// once it rests (a held arrow repeats every 0.09 s: the 试听, the saved choice and the deck change only when it
		/// stops), so the detail pane shows the song under the ring and Return plays it.
		/// </summary>
		private void TickListKeys()
		{
			if (ringStartFrame >= 0 && Time.frameCount > ringStartFrame)
			{
				ringStartFrame = -1;
				G.NavStart();
			}
			if (launcher.Asking) return;
			if (followId == 0) return;
			bool held = ReSekaiInput.Held(ReSekaiAction.Up) || ReSekaiInput.Held(ReSekaiAction.Down);
			if (held && Time.unscaledTime - followSince < 0.25f) return;
			int id = followId;
			followId = 0;
			if (id != musicId && ready && !launcher.Busy && spinId == 0 && launcher.Page == 0 && shown.Any(m => m.id == id)) SelectMusic(id);
		}

		/// <summary>No song to list: why, and what to change.</summary>
		private void DrawEmptyList(Rect view)
		{
			if (!ready)
			{
				G.Text(view, launcher.Busy ? "正在同步…" : "尚无歌曲数据：请点击右上角的同步状态重试", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				return;
			}
			bool narrowed = search.Length > 0 || listUnit != 0 || ListFiltered;
			if (listUnit == UnitFavorites && search.Length == 0 && !ListFiltered)
			{
				G.Text(view, MVFavorites.Count > 0 ? "收藏的歌曲均未被已开启的区服收录" : "暂无收藏：选择一首歌曲后点击「收藏」", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				return;
			}
			if (!narrowed)
			{
				G.Text(view, "当前数据中没有 MV", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				return;
			}
			var parts = new List<string>(3);
			if (search.Length > 0) parts.Add("搜索「" + search.Trim() + "」");
			if (listUnit != 0) parts.Add("分类「" + (UnitTips[listUnit] ?? UnitLabels[listUnit]) + "」");
			if (listKinds != MVKind.Stage) parts.Add("MV 类型「" + string.Join("、", MVCatalog.Kinds.Where(k => (listKinds & k) != 0).Select(MVCatalog.NameOf)) + "」");
			if (ListHeads != 0) parts.Add("人数「" + ListHeads + " 人」");
			if (ListServer != null) parts.Add("区服「" + ListServer.Name + "」");
			if (ListScope != 0) parts.Add("收录范围「" + ScopeLabels[ListScope] + "」");
			if (listNew != 0) parts.Add("曲目「" + NewLabels[listNew] + "」");
			if (listSaved != 0) parts.Add("下载状态「" + SavedLabels[listSaved] + "」");
			string clearLabel = "清除搜索和筛选";
			float bw = Mathf.Min(view.width, G.ButtonWidth(clearLabel, ReSekaiIcon.Close, 14, G.LargeControlHeight, null, ReSekaiIcon.None, null, false, 18f));
			float noteHeight = G.ParagraphHeight("当前条件：" + string.Join("、", parts), 12, Mathf.Max(40f, view.width - 24f));
			float h = 26f + 6f + noteHeight + 16f + G.LargeControlHeight;
			float y = view.y + Mathf.Max(0f, (view.height - h) / 2f);
			G.Line(new Rect(view.x, y, view.width, 26f), "没有符合条件的歌曲", 14, G.TextDim, true, TextAnchor.MiddleCenter);
			G.Paragraph(new Rect(view.x + 12f, y + 32f, view.width - 24f, noteHeight), "当前条件：" + string.Join("、", parts), 12, G.TextFaint, false, TextAnchor.UpperCenter);
			if (G.Button(new Rect(view.center.x - bw / 2f, y + 32f + noteHeight + 16f, bw, G.LargeControlHeight), clearLabel, ReSekaiIcon.Close, G.Look.Panel, false,
				"恢复为默认的 3D MV 列表（排序不变）", null, 14))
			{
				search = string.Empty;
				listUnit = 0;
				ResetFilters();
				SaveListPicks();
				GUIUtility.keyboardControl = 0;
				locateSong = true;
			}
		}

		private void DrawSongs(Rect view, float width)
		{
			if (locateSong)
			{
				locateSong = false;
				int at = shown.FindIndex(m => m.id == musicId);
				if (at < 0) listScroll = Vector2.zero;
				else ScrollTo(ref listScroll, at, shown.Count, RowHeight, view.height);
			}
			width = Mathf.Min(G.BeginScroll(10, view, ref listScroll, shown.Count * RowHeight), width);
			int ringRow = 0;
			int first = Mathf.Max(0, Mathf.FloorToInt(listScroll.y / RowHeight));
			int lastRow = Mathf.Min(shown.Count - 1, Mathf.CeilToInt((listScroll.y + view.height) / RowHeight));
			for (int i = first; i <= lastRow; i++)
			{
				MasterMusicAll m = shown[i];
				bool on = m.id == musicId;
				Rect row = new Rect(0f, i * RowHeight, width, RowHeight - 4f);
				// A click chooses the song; Return / gamepad A on the chosen one plays it (no double-click play to avoid mis-taps).
				bool picked = G.ListRow(row, on, m.id);
				if (on && GUI.enabled) G.NavPrefer();   // the ring first shows on the chosen song
				if (Event.current.type == EventType.Repaint && G.LastControlFocused) ringRow = m.id;
				if (picked && !launcher.Busy)
				{
					if (!on) SelectMusic(m.id);
					else if (G.LastControlConfirmed) PlayFromPage();
				}
				DrawSongRow(row, m, on, true);
			}
			G.EndScroll();
			if (Event.current.type == EventType.Repaint) FollowRing(ringRow);
		}

		/// <summary>The row the ring was on in the last frame's repaint (0: not on a row).</summary>
		private int ringRowBefore;

		/// <summary>
		/// The choice follows the ring only when it moves from one row to another (↑/↓ in the list): the ring arriving
		/// from a button or the tabs leaves the chosen song as it is. Back on the chosen song before it followed: nothing
		/// to follow.
		/// </summary>
		private void FollowRing(int row)
		{
			if (row != 0 && row != ringRowBefore)
			{
				if (row == musicId) followId = 0;
				else if (ringRowBefore != 0)
				{
					followId = row;
					followSince = Time.unscaledTime;
				}
			}
			ringRowBefore = row;
		}

		/// <summary>One song of the list: number, jacket and titles.</summary>
		private void DrawSongRow(Rect row, MasterMusicAll m, bool on, bool jacket)
		{
			if (Event.current.type != EventType.Repaint) return;
			G.Text(new Rect(row.x + 2f, row.y, 44f, row.height), m.id.ToString(), m.id > 9999 ? 10 : 12, on ? G.AccentInk : G.TextFaint, false, TextAnchor.MiddleRight);
			DrawJacket(new Rect(row.x + 54f, row.center.y - 23f, 46f, 46f), jacket ? m : null, false, 10f);

			// The download's mark over the star, in a column that is kept free for them: neither moves the other nor the text.
			float marks = row.xMax - 10f - 18f, end = marks - 8f;
			MVKind kind = shownKinds.TryGetValue(m.id, out MVKind listed) ? listed : MVCatalog.FirstOf(m.id);
			if (launcher.Downloads != null) ReSekaiDownloadsPage.Mark(new Rect(marks, row.y + 10f, 18f, 18f), MVDownloads.Find(m.id, kind));
			if (MVFavorites.Has(m.id)) ReSekaiIcons.Draw(new Rect(marks, row.y + 34f, 18f, 18f), ReSekaiIcon.StarFilled, G.KeyColor, 16f);

			// Under the title: what the search found, when that is not a name shown here; else the Chinese title.
			string under = hits.TryGetValue(m.id, out MVNames.Hit hit) && hit.Why != null ? hit.Why : MVNames.Chinese(m);
			Rect text = new Rect(row.x + 114f, row.y, end - row.x - 114f, row.height);
			string codes = MVServers.BadgeOf(MVCatalog.OwnersOf(m.id, kind));
			bool named = listKinds != MVKind.Stage;   // the kind is said once others than 3D are listed
			if (under == null && codes == null && !named)
			{
				G.Line(text, m.music.title, 14, G.TextColor, on, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				return;
			}
			G.Line(new Rect(text.x, text.y + 7f, text.width, 24f), m.music.title, 14, G.TextColor, on, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			Rect line = new Rect(text.x, text.y + 32f, text.width, 22f);
			if (named) line.xMin += DrawCodes(new Rect(line.x, line.y + 1f, CodesWidth(MVCatalog.KindShort[MVCatalog.IndexOf(kind)]), 18f), MVCatalog.KindShort[MVCatalog.IndexOf(kind)]) + 6f;
			if (codes != null) line.xMin += DrawCodes(new Rect(line.x, line.y + 1f, CodesWidth(codes), 18f), codes) + 6f;
			if (under != null) G.Line(line, under, 12, G.TextFaint);
		}

		/// <summary>So small, one space between the codes is hardly seen.</summary>
		private static string Spaced(string codes) => codes.Replace(" ", "  ");

		private static float CodesWidth(string codes) => G.TagWidth(Spaced(codes), 11);

		/// <summary>CN TW, or 2D: the tag of an MV or a version; returns its width.</summary>
		private static float DrawCodes(Rect r, string codes)
		{
			G.Tag(r, Spaced(codes), G.TextColor, G.Alpha(G.TextDim, 0.14f), 11);
			return r.width;
		}

		/// <summary>A song's jacket, or a plain tile while there is none (<paramref name="music"/> null: always).</summary>
		private void DrawJacket(Rect r, MasterMusicAll music, bool big, float radius)
		{
			if (Event.current.type != EventType.Repaint) return;
			Texture t = music == null ? null : jackets.Get(music, big);
			if (t != null)
			{
				GUI.DrawTexture(r, t, UnityEngine.ScaleMode.StretchToFill, true, 0f, G.Tint(Color.white), 0f, radius);
				return;
			}
			G.Round(r, radius, G.Raised);
			ReSekaiIcons.Draw(r, ReSekaiIcon.Music, G.Alpha(G.TextFaint, 0.6f), r.width * 0.42f);
		}

		/// <summary>Brings a list's row to the middle of its view; a row that is not there (-1) moves nothing.</summary>
		private static void ScrollTo(ref Vector2 scroll, int row, int rows, float rowHeight, float viewHeight)
		{
			if (row < 0) return;
			scroll.y = Mathf.Clamp((row + 0.5f) * rowHeight - viewHeight / 2f, 0f, Mathf.Max(0f, rows * rowHeight - viewHeight));
		}

		// ------------------------------------------------------------------ filters and orders

		/// <summary>
		/// The songs left by the unit, the filters and the order (<paramref name="found"/> is the newest first). A row is a
		/// song, what is asked of it is asked of each of its MVs: the first one that has all of it is the one listed.
		/// </summary>
		private List<(MasterMusicAll music, MVKind kind)> FilterAndSort(List<MasterMusicAll> found)
		{
			IEnumerable<MasterMusicAll> list = found;
			if (listUnit == UnitFavorites) list = list.Where(m => MVFavorites.Has(m.id));
			else if (listUnit > 0) list = list.Where(m => HasTag(m.id, UnitTags[listUnit]));
			if (listNew != 0) list = list.Where(m => m.music.isNewlyWrittenMusic);

			ReSekaiServer server = ListServer;
			int heads = ListHeads, scope = ListScope, open = MVServers.Open.Length;
			HashSet<(string, MVKind)> saved = listSaved != 0 ? MVDownloads.Downloaded() : null;
			bool Passes(MasterMusicAll m, MVKind kind)
			{
				if ((listKinds & kind) == 0) return false;
				ReSekaiServer[] owners = MVCatalog.OwnersOf(m.id, kind);
				if (owners.Length == 0 || server != null && !owners.Contains(server)) return false;
				if (scope != 0 && owners.Length == open != (scope == ScopeShared)) return false;
				if (heads != 0 && (kind != MVKind.Stage || MVDeck.Headcount(m.id) != heads)) return false;
				return saved == null || saved.Contains((m.id.ToString(), kind)) == (listSaved == 1);
			}
			IEnumerable<(MasterMusicAll music, MVKind kind)> all = list.Select(m => (music: m, kind: MVCatalog.Kinds.FirstOrDefault(k => Passes(m, k)))).Where(x => x.kind != MVKind.None);
			if (listSort == SortTitle) all = all.OrderBy(x => Reading(x.music), StringComparer.Ordinal);
			else if (listSort == SortId) all = all.OrderBy(x => x.music.id);
			return (listBackwards ? all.Reverse() : all).ToList();
		}

		/// <summary>What a title is sorted by: the reading of the Japanese one; another server's title by itself (the reading in China's table is something else).</summary>
		private static string Reading(MasterMusicAll m)
		{
			return string.IsNullOrEmpty(m.music.pronunciation) || !MVCatalog.IsJapans(m.id) || m.music.title != MVCatalog.JapanTitle(m) ? m.music.title : m.music.pronunciation;
		}

		/// <summary>What 批量下载 takes as the list shown.</summary>
		private IEnumerable<(MasterMusicAll, MVKind)> ListedMVs()
		{
			LoadListPicks();
			return shown.Count > 0 ? shown.Select(m => (m, shownKinds[m.id])).ToList() : FilterAndSort(musics);
		}

		/// <summary>
		/// From Update, while 人数 is asked for: which of the MVs with six in the line-up have everybody on stage is in their
		/// own data (a few KB each), read one after the other.
		/// </summary>
		private void TickHeads(bool online)
		{
			if (!filterOpen && listHeads != 6 && listHeads != MVStage.Everybody) return;
			List<int> unknown = musics.Where(m => MVCatalog.Has(m.id, MVKind.Stage) && !MVStage.Knows(m.id)).Select(m => m.id).ToList();
			if (unknown.Count > 0) MVStage.Tick(unknown[(int)(Time.unscaledTime / 5f) % unknown.Count], online);
		}

		private bool HasTag(int id, MusicTag tag) => musicTags.TryGetValue(id, out HashSet<MusicTag> set) && set.Contains(tag);

		/// <summary>筛选和排序, over the darkened page; what is picked shows at once.</summary>
		private void DrawFilterDialog()
		{
			const float pad = 24f;
			bool compact = launcher.Compact;
			float head = compact ? 50f : 60f, foot = compact ? 60f : 72f;
			Rect full = G.Area;
			// Low (a phone, a small window): two columns, so that all of it is in sight.
			bool two = full.width >= 720f && (compact || filterTall > full.height - 16f - head - foot);
			float w = Mathf.Min(two ? 760f : 580f, full.width - 32f);
			float h = Mathf.Min(head + filterHeight + foot, full.height - 16f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			Event e = Event.current;
			if (e.type == EventType.MouseDown && !panel.Contains(e.mousePosition))
			{
				filterOpen = false;
				e.Use();
				return;
			}
			G.FloatingPanel(panel, 20f);
			G.Text(new Rect(panel.x + pad, panel.y, panel.width - 100f, head), "筛选和排序", 17, G.TextColor, true);
			if (G.Button(new Rect(panel.xMax - 56f, panel.y + (head - 40f) / 2f, 40f, 40f), null, ReSekaiIcon.Close, G.Look.Ghost, false, "关闭")) filterOpen = false;

			Rect view = new Rect(panel.x + pad, panel.y + head, panel.width - pad - 12f, panel.height - head - foot);
			float width = Mathf.Min(G.BeginScroll(32, view, ref filterScroll, filterHeight), panel.width - pad * 2f);
			bool changed = false, was = GUI.enabled;
			float half = two ? (width - 24f) / 2f : width;
			var col = new G.Column(0f, 2f, half);
			changed |= DrawSort(ref col, compact);
			int picked = Chips(ref col, compact, "MV 类型", "可多选", MVCatalog.KindNames, i => (listKinds & MVCatalog.Kinds[i]) != 0);
			if (picked >= 0 && (listKinds ^ MVCatalog.Kinds[picked]) != MVKind.None)
			{
				listKinds ^= MVCatalog.Kinds[picked];
				changed = true;
			}
			picked = Chips(ref col, compact, "人数", compact ? null : "3D MV 的舞台成员", HeadLabels, i => Heads[i] == ListHeads, i => (listKinds & MVKind.Stage) == 0);
			if (picked >= 0)
			{
				listHeads = Heads[picked];
				changed = true;
			}
			float left = 0f;
			if (two)
			{
				left = col.Y;
				col = new G.Column(half + 24f, 2f, half);
			}
			ReSekaiServer[] open = MVServers.Open;
			bool one = open.Length < 2;
			picked = Chips(ref col, compact, "区服", compact ? null : "只能选择已开启的区服", ServerFilterNames, i => i == 0 ? ListServer == null : ListServer == ReSekaiServers.All[i - 1], i => i > 0 && (one || !open.Contains(ReSekaiServers.All[i - 1])));
			if (picked >= 0)
			{
				listServer = picked == 0 ? string.Empty : ReSekaiServers.All[picked - 1].Key;
				changed = true;
			}
			picked = Chips(ref col, compact, "收录范围", "特供：仅部分区服收录", ScopeLabels, i => i == ListScope, i => i > 0 && one);
			if (picked >= 0)
			{
				listScope = picked;
				changed = true;
			}
			// Two short ones side by side.
			var side = new G.Column(col.X, col.Y, 170f);
			picked = Chips(ref side, compact, "曲目", null, NewLabels, i => i == listNew);
			if (picked >= 0)
			{
				listNew = picked;
				changed = true;
			}
			var other = new G.Column(col.X + 170f, col.Y, col.W - 170f);
			picked = launcher.Downloads == null ? -1 : Chips(ref other, compact, "下载状态", null, SavedLabels, i => i == listSaved);
			if (picked >= 0)
			{
				listSaved = picked;
				changed = true;
			}
			G.EndScroll();
			if (Event.current.type == EventType.Repaint) 
			{
				filterHeight = Mathf.Max(left, side.Y, other.Y);
				if (!two) filterTall = filterHeight;
			}

			Rect bar = new Rect(panel.x + pad, panel.yMax - foot, panel.width - pad * 2f, foot);
			G.Fill(new Rect(panel.x + 1f, bar.y, panel.width - 2f, 1f), G.Hairline);
			var row = new G.Row(bar, 10f);
			float doneWidth = Mathf.Max(96f, G.ButtonWidth("完成", ReSekaiIcon.None, 14, G.LargeControlHeight, null, ReSekaiIcon.None, null, true, 24f));
			float resetWidth = Mathf.Max(80f, G.ButtonWidth("重置", ReSekaiIcon.None, 14, G.LargeControlHeight, null, ReSekaiIcon.None, null, false, 20f));
			if (G.Button(row.FromRight(doneWidth, G.LargeControlHeight), "完成", ReSekaiIcon.None, G.Look.Accent, false, null, null, 14)) filterOpen = false;
			GUI.enabled = was && (ListFiltered || listSort != 0 || listBackwards);
			if (G.Button(row.FromRight(resetWidth, G.LargeControlHeight), "重置", ReSekaiIcon.None, G.Look.Line, false, "排序和筛选恢复为默认", null, 14))
			{
				ResetFilters();
				listSort = SortDate;
				listBackwards = false;
				changed = true;
			}
			GUI.enabled = was;
			G.Text(row.Rest(), "共 " + shown.Count + " 首", 13, G.TextDim);
			if (changed) SaveListPicks();
		}

		private static readonly string[] ServerFilterNames = new[] { "全部" }.Concat(ReSekaiServers.All.Select(s => s.Name)).ToArray();

		/// <summary>排序: what by, and at the right (on a narrow column below) which way, always as wide.</summary>
		private bool DrawSort(ref G.Column col, bool compact)
		{
			const float wayWidth = 232f;
			float gap = compact ? 6f : 8f, x = 0f;
			bool changed = false;
			Heading(col.Take(compact ? 24f : 26f, gap), "排序", null);
			Rect line = col.Take(G.ControlHeight, gap);
			for (int i = 0; i < SortLabels.Length; i++)
			{
				float w = PillWidth(SortLabels[i]);
				if (G.Button(new Rect(line.x + x, line.y, w, line.height), SortLabels[i], ReSekaiIcon.None, G.Look.Line, i == listSort, null, null, 13, ReSekaiIcon.None, null, null, line.height / 2f, 0x50E0 + i) && i != listSort)
				{
					listSort = i;
					listBackwards = false;
					changed = true;
				}
				x += w + gap;
			}
			if (x + wayWidth > line.width) line = col.Take(G.ControlHeight, gap);
			int way = G.Segmented(new Rect(line.xMax - Mathf.Min(wayWidth, line.width), line.y, Mathf.Min(wayWidth, line.width), line.height), SortWays[listSort], listBackwards ? 1 : 0, 13);
			if (way >= 0 && way == 1 != listBackwards)
			{
				listBackwards = way == 1;
				changed = true;
			}
			col.Space(compact ? 6f : 12f);
			return changed;
		}

		private static float PillWidth(string label) => Mathf.Max(56f, G.ChipWidth(label, null) + 4f);

		/// <summary>A heading and its choices as pills, as many to a line as fit; the one clicked, or -1. <paramref name="off"/>: greyed, in its place.</summary>
		private static int Chips(ref G.Column col, bool compact, string title, string note, string[] labels, Func<int, bool> on, Func<int, bool> off = null)
		{
			bool was = GUI.enabled;
			float height = G.ControlHeight, gap = compact ? 6f : 8f;
			Heading(col.Take(compact ? 24f : 26f, gap), title, note);
			int result = -1;
			float x = 0f;
			Rect line = col.Take(height, gap);
			for (int i = 0; i < labels.Length; i++)
			{
				float w = PillWidth(labels[i]);
				if (x > 0f && x + w > col.W)
				{
					x = 0f;
					line = col.Take(height, gap);
				}
				GUI.enabled = was && off?.Invoke(i) != true;
				if (G.Button(new Rect(line.x + x, line.y, w, height), labels[i], ReSekaiIcon.None, G.Look.Line, on(i), null, null, 13, ReSekaiIcon.None, null, null, height / 2f, title.GetHashCode() + i)) result = i;
				GUI.enabled = was;
				x += w + gap;
			}
			col.Space(compact ? 6f : 12f);
			return result;
		}

		// ------------------------------------------------------------------ 随机

		// The game's 随机 (ScreenLayerSoloLiveMusicSelectBase.ExecuteShuffle, MusicSelectListView.ExecuteShuffleAsync): the song
		// is drawn first; the endless list shoots off at ShuffleSpeed, slows to ShuffleStopSpeed, and keeps that speed until
		// the drawn song comes by (or ShuffleTimeout passes); then it snaps to the song. No jackets and no taps meanwhile.
		// The speeds are in the game list's units, whose cells are 144 high.
		private const float SpinUnit = RowHeight / 144f;
		private const float SpinDeceleration = 0.08f; // the list's ScrollRect.decelerationRate
		private const float SpinSnapSpeed = 2000f * SpinUnit; // its snapSelectedCellSpd

		/// <summary>The drawn song while the list spins, else 0.</summary>
		private int spinId;

		/// <summary>Where the spinning list is: it goes round and round, this only grows.</summary>
		private float spinPos;
		private float spinSpeed, spinLeft;

		/// <summary>The row that is caught (counted through the rounds) and where the list stops on it; -1 while it runs.</summary>
		private int spinRow = -1;
		private float spinStop;

		/// <summary>One of the listed songs; another one than now when there is one.</summary>
		private void PickRandom()
		{
			List<MasterMusicAll> from = shown.ToList();
			if (from.Count > 1) from.RemoveAll(m => m.id == musicId);
			if (from.Count == 0)
			{
				Notice("当前列表中没有歌曲", ReSekaiToastKind.Warn);
				return;
			}
			spinId = from[UnityEngine.Random.Range(0, from.Count)].id;
			spinPos = listScroll.y;
			spinSpeed = ClientConfig.SoloLive.ShuffleSpeed * SpinUnit;
			spinLeft = ClientConfig.SoloLive.ShuffleTimeout;
			spinRow = -1;
			GUIUtility.keyboardControl = 0;
		}

		private void TickSpin()
		{
			if (spinId == 0) return;
			if (launcher.Busy || launcher.Page != 0 || pickSlot >= 0 || wardrobeOpen || specialCutsOpen || lineupsOpen || creditsOpen || listHeight <= 0f)
			{
				spinId = 0;
				return;
			}
			float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			if (spinRow >= 0)
			{
				spinPos = Mathf.MoveTowards(spinPos, spinStop, SpinSnapSpeed * dt);
				if (Mathf.Approximately(spinPos, spinStop)) EndSpin();
				return;
			}
			float stop = ClientConfig.SoloLive.ShuffleStopSpeed * SpinUnit;
			if (spinSpeed > stop)
			{
				spinSpeed = Mathf.Max(stop, spinSpeed * Mathf.Pow(SpinDeceleration, dt));
			}
			else
			{
				int n = shown.Count, at = shown.FindIndex(m => m.id == spinId);
				// The game's list also has a cell above and one below what shows.
				int first = Mathf.FloorToInt(spinPos / RowHeight) - 1, end = Mathf.FloorToInt((spinPos + listHeight) / RowHeight) + 1;
				for (int row = first; row <= end; row++)
				{
					if ((row % n + n) % n != at) continue;
					// To where the list itself shows the song: nothing jumps when it takes over again.
					Vector2 rest = Vector2.zero;
					ScrollTo(ref rest, at, n, RowHeight, listHeight);
					spinRow = row;
					spinStop = (row - at) * RowHeight + rest.y;
					return;
				}
				spinLeft -= dt;
				if (spinLeft < 0f)
				{
					EndSpin();
					return;
				}
			}
			spinPos += spinSpeed * dt;
		}

		private void EndSpin()
		{
			int id = spinId;
			spinId = 0;
			if (id != musicId) SelectMusic(id);
			locateSong = true;
		}

		private void DrawSpin(Rect view, float width)
		{
			if (Event.current.type != EventType.Repaint) return;
			GUI.BeginGroup(view);
			int n = shown.Count, first = Mathf.FloorToInt(spinPos / RowHeight);
			for (int row = first; row * RowHeight < spinPos + view.height; row++)
			{
				Rect r = new Rect(0f, row * RowHeight - spinPos, width, RowHeight - 4f);
				bool caught = row == spinRow;
				if (caught) G.Round(r, 14f, G.Accent(0.16f));
				DrawSongRow(r, shown[(row % n + n) % n], caught, caught);
			}
			GUI.EndGroup();
		}

		/// <summary>The song's page while the list spins (the game's shuffle view in place of the song).</summary>
		private void DrawShuffle(Rect rect)
		{
			G.Panel(rect);
			float side = Mathf.Min(140f, rect.height * 0.36f);
			Rect tile = new Rect(rect.center.x - side / 2f, rect.center.y - side * 0.5f - 26f, side, side);
			G.Round(tile, 20f, G.Raised);
			G.RoundOutline(tile, 20f, 2f, G.AccentLight);
			G.Text(tile, "?", Mathf.RoundToInt(side * 0.42f), G.AccentInk, false, TextAnchor.MiddleCenter, false, ReSekaiFont.Display);
			G.Text(new Rect(rect.x, tile.yMax + 14f, rect.width, 26f), "随机选曲", 15, G.TextDim, false, TextAnchor.MiddleCenter);
		}
	}
}
