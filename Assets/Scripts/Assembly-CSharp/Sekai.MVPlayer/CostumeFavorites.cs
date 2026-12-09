using System;
using System.Collections.Generic;
using System.IO;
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

		private static readonly Color StarOff = new Color(0.26666668f, 0.26666668f, 0.4f, 1f);

		private static readonly Color StarEdge = new Color(0.26666668f, 0.26666668f, 0.4f, 0.9f);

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
		/// A white five-pointed star, filled or as an outline (☆ off, ★ on). Drawn here: the game's packed sprites have only
		/// four-pointed sparkles.
		/// </summary>
		private static Sprite StarSprite(bool filled)
		{
			Sprite cached = filled ? filledStar : hollowStar;
			if (cached != null) return cached;
			const int size = 64;
			const int samples = 4;
			var points = new Vector2[10];
			for (int i = 0; i < 10; i++)
			{
				float angle = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
				float radius = (i % 2 == 0 ? 0.5f : 0.21f) * size;
				points[i] = new Vector2(size * 0.5f + Mathf.Cos(angle) * radius, size * 0.53f + Mathf.Sin(angle) * radius);
			}
			float rim = size * 0.085f;
			var pixels = new Color32[size * size];
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					int hit = 0;
					for (int sy = 0; sy < samples; sy++)
					{
						for (int sx = 0; sx < samples; sx++)
						{
							var p = new Vector2(x + (sx + 0.5f) / samples, y + (sy + 0.5f) / samples);
							if (Inside(points, p) && (filled || EdgeDistance(points, p) <= rim)) hit++;
						}
					}
					pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * hit / (samples * samples)));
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
				best = Mathf.Min(best, (a + ab * t - p).magnitude);
			}
			return best;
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

		/// <summary>The badge on a starred cell: a gold star with a dark rim, readable on light and dark thumbnails.</summary>
		public static Image CreateBadge(Transform parent)
		{
			Image star = CreateStar(parent, "FavoriteBadge", 34f);
			star.color = StarOn;
			Outline edge = star.gameObject.AddComponent<Outline>();
			edge.effectColor = StarEdge;
			edge.effectDistance = new Vector2(2f, -2f);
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
				star.color = state == 2 ? StarOn : state == 1 ? StarOff : new Color(StarOff.r, StarOff.g, StarOff.b, 0.2f);
			}
		}
	}
}
