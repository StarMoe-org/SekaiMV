using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// Costumes starred on the costume screen (own feature, the game has no costume favorites): per character and part, by
	/// costume group (one cell with all its colours). Starred cells sort right after the worn one and its same-series parts,
	/// under every sort key and order, and carry a star. One JSON file in the app's folder, written through a temp file.
	/// </summary>
	public static class CostumeFavorites
	{
		private class Entry
		{
			public int character;
			public string part;
			public int group;
		}

		private class Store
		{
			public int version = 1;
			public List<Entry> costumes = new List<Entry>();
		}

		private static readonly Color StarOn = new Color(1f, 0.76f, 0.2f, 1f);

		private static readonly Color StarEdge = new Color(0.26666668f, 0.26666668f, 0.4f, 1f);

		private static Store store;

		private static HashSet<string> keys;

		private static Sprite filledStar;

		private static Sprite hollowStar;

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.AppData, "costume_favorites.json");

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
				store.costumes = store.costumes ?? new List<Entry>();
				store.costumes.RemoveAll(e => e == null || string.IsNullOrEmpty(e.part));
				keys = new HashSet<string>();
				foreach (Entry e in store.costumes) keys.Add(Key(e.character, e.part, e.group));
				return store;
			}
		}

		private static void Save()
		{
			try
			{
				string path = FilePath;
				string temp = path + ".tmp";
				File.WriteAllText(temp, JsonConvert.SerializeObject(Data, Formatting.Indented));
				if (File.Exists(path)) File.Delete(path);
				File.Move(temp, path);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		private static string Key(int character, string part, int group) => character + "/" + part + "/" + group;

		/// <summary>Whether a cell can be starred: any real costume, not the "no accessory" cell.</summary>
		public static bool Can(CostumeSelectCell.ViewData data)
		{
			return data?.DefautCostume != null && data.IsEnabledCallback;
		}

		public static bool Has(CostumeSelectCell.ViewData data)
		{
			if (!Can(data)) return false;
			MasterCostume3DDataModel c = data.DefautCostume;
			_ = Data;
			return keys.Contains(Key(c.CharacterId, c.CostumePartType.ToString(), c.Costume3dGroupId));
		}

		/// <summary>Counts the changes of the stars this run; with the number of them it tells one state from another.</summary>
		public static string Version => Data.costumes.Aggregate(17, (sum, e) => unchecked(sum * 31 + Key(e.character, e.part, e.group).GetHashCode())).ToString("x");

		public static bool Has(MasterCostume3D costume)
		{
			_ = Data;
			return keys.Contains(Key(costume.characterId, costume.CostumePartType.ToString(), costume.costume3dGroupId));
		}

		/// <summary>Stars or unstars a cell; returns whether it is starred now.</summary>
		public static bool Toggle(CostumeSelectCell.ViewData data)
		{
			if (!Can(data)) return false;
			MasterCostume3DDataModel c = data.DefautCostume;
			string part = c.CostumePartType.ToString();
			string key = Key(c.CharacterId, part, c.Costume3dGroupId);
			bool on = !Has(data);
			if (on)
			{
				Data.costumes.Add(new Entry { character = c.CharacterId, part = part, group = c.Costume3dGroupId });
				keys.Add(key);
			}
			else
			{
				Data.costumes.RemoveAll(e => Key(e.character, e.part, e.group) == key);
				keys.Remove(key);
			}
			Save();
			return on;
		}

		/// <summary>
		/// A five-pointed star with slightly rounded corners and a navy rim, its colours baked in (the Image stays white): ★ gold
		/// inside the rim, ☆ the rim only. Drawn here: the game's packed sprites have only four-pointed sparkles.
		/// </summary>
		private static Sprite StarSprite(bool filled)
		{
			Sprite cached = filled ? filledStar : hollowStar;
			if (cached != null) return cached;
			const int size = 128;
			Vector2[] outline = RoundedStar(size);
			float rim = size * 0.07f;
			Color fill = filled ? StarOn : new Color(StarEdge.r, StarEdge.g, StarEdge.b, 0f);
			var pixels = new Color32[size * size];
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					// Signed distance to the outline in pixels (negative inside): one pixel of soft edge outside and at the rim.
					var p = new Vector2(x + 0.5f, y + 0.5f);
					float d = EdgeDistance(outline, p);
					if (Inside(outline, p)) d = -d;
					float cover = Mathf.Clamp01(0.5f - d);
					if (cover <= 0f) continue;
					Color c = Color.Lerp(StarEdge, fill, Mathf.Clamp01(0.5f - d - rim));
					c.a *= cover;
					pixels[y * size + x] = c;
				}
			}
			var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
			texture.SetPixels32(pixels);
			texture.Apply(false, true);
			Sprite sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
			if (filled) filledStar = sprite;
			else hollowStar = sprite;
			return sprite;
		}

		/// <summary>
		/// The star's outline, fitted to the square: a plump star (inner radius half the outer) whose corners are rounded off by
		/// circle arcs, the points more than the corners between them.
		/// </summary>
		private static Vector2[] RoundedStar(int size)
		{
			const float inner = 0.5f;
			const float pointRadius = 0.2f;
			const float notchRadius = 0.06f;
			const int arc = 8;
			var corners = new Vector2[10];
			for (int i = 0; i < 10; i++)
			{
				float angle = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
				corners[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (i % 2 == 0 ? 1f : inner);
			}
			var points = new List<Vector2>(10 * (arc + 1));
			for (int i = 0; i < 10; i++)
			{
				// The circle touching both edges at this corner: its centre is on the bisector, inside at a point, outside at a notch.
				Vector2 v = corners[i];
				Vector2 a = (corners[(i + 9) % 10] - v).normalized;
				Vector2 b = (corners[(i + 1) % 10] - v).normalized;
				float half = Vector2.Angle(a, b) * 0.5f * Mathf.Deg2Rad;
				float radius = i % 2 == 0 ? pointRadius : notchRadius;
				Vector2 centre = v + (a + b).normalized * (radius / Mathf.Sin(half));
				Vector2 from = v + a * (radius / Mathf.Tan(half)) - centre;
				Vector2 to = v + b * (radius / Mathf.Tan(half)) - centre;
				float start = Mathf.Atan2(from.y, from.x);
				float sweep = Mathf.DeltaAngle(start * Mathf.Rad2Deg, Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
				for (int k = 0; k <= arc; k++)
				{
					float t = start + sweep * k / arc;
					points.Add(centre + new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * radius);
				}
			}
			Vector2 min = points[0], max = points[0];
			foreach (Vector2 p in points)
			{
				min = Vector2.Min(min, p);
				max = Vector2.Max(max, p);
			}
			float scale = (size - 6f) / Mathf.Max(max.x - min.x, max.y - min.y);
			Vector2 mid = (min + max) * 0.5f;
			var fitted = new Vector2[points.Count];
			for (int i = 0; i < fitted.Length; i++) fitted[i] = (points[i] - mid) * scale + new Vector2(size, size) * 0.5f;
			return fitted;
		}

		private static bool Inside(Vector2[] polygon, Vector2 p)
		{
			bool inside = false;
			for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
			{
				Vector2 a = polygon[i], b = polygon[j];
				if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
			}
			return inside;
		}

		private static float EdgeDistance(Vector2[] polygon, Vector2 p)
		{
			float best = float.MaxValue;
			for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
			{
				Vector2 a = polygon[j], ab = polygon[i] - a;
				float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
				best = Mathf.Min(best, (a + ab * t - p).sqrMagnitude);
			}
			return Mathf.Sqrt(best);
		}

		private static Image CreateStar(Transform parent, string name, float size)
		{
			var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			go.layer = parent.gameObject.layer;
			var rect = (RectTransform)go.transform;
			rect.SetParent(parent, false);
			rect.sizeDelta = new Vector2(size, size);
			Image image = go.GetComponent<Image>();
			image.sprite = StarSprite(true);
			image.preserveAspect = true;
			image.raycastTarget = false;
			return image;
		}

		/// <summary>The badge on a starred cell: the gold star in its navy rim, readable on light and dark thumbnails.</summary>
		public static Image CreateBadge(Transform parent)
		{
			Image star = CreateStar(parent, "FavoriteBadge", 34f);
			RectTransform rect = star.rectTransform;
			rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
			rect.anchoredPosition = new Vector2(22f, -22f);
			return star;
		}

		/// <summary>
		/// The star button on the costume screen's top bar: a copy of the sort-order button (same round look and press feel)
		/// left of the sort dropdown. It stars the costume selected on the page shown; <paramref name="current"/> gives that
		/// costume.
		/// </summary>
		public static GameObject CreateButton(UIPartsSortOrder template, RectTransform dropdown, Func<CostumeSelectCell.ViewData> current, Action<CostumeSelectCell.ViewData> onToggle)
		{
			if (template == null || dropdown == null) return null;
			GameObject go = UnityEngine.Object.Instantiate(template.gameObject, template.transform.parent);
			go.name = "FavoriteButton";
			UnityEngine.Object.DestroyImmediate(go.GetComponent<UIPartsSortOrder>());
			foreach (Transform child in go.transform)
			{
				if (child.name == "Asc" || child.name == "Desc") child.gameObject.SetActive(false);
			}
			var rect = (RectTransform)go.transform;
			rect.anchorMin = rect.anchorMax = dropdown.anchorMin;
			rect.anchoredPosition = new Vector2(dropdown.anchoredPosition.x - dropdown.sizeDelta.x * 0.5f - 16f - rect.sizeDelta.x * 0.5f, dropdown.anchoredPosition.y);
			Image star = CreateStar(go.transform, "Star", 40f);
			FavoriteButton view = go.AddComponent<FavoriteButton>();
			view.star = star;
			view.current = current;
			CustomButton button = go.GetComponent<CustomButton>();
			button.RemoveAllAndAddListener(() =>
			{
				CostumeSelectCell.ViewData data = current?.Invoke();
				if (Can(data)) onToggle?.Invoke(data);
			});
			go.SetActive(true);
			return go;
		}

		/// <summary>Keeps the button's star in step with the selected costume (selection changes in many places).</summary>
		private class FavoriteButton : MonoBehaviour
		{
			internal Image star;

			internal Func<CostumeSelectCell.ViewData> current;

			private int shown = -1;

			private void Update()
			{
				CostumeSelectCell.ViewData data = current?.Invoke();
				int state = !Can(data) ? 0 : Has(data) ? 2 : 1;
				if (state == shown) return;
				shown = state;
				star.sprite = StarSprite(state == 2);
				star.color = state == 0 ? new Color(1f, 1f, 1f, 0.2f) : Color.white;
			}
		}
	}
}
