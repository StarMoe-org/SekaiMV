using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.MVPlayer
{
	/// <summary>
	/// The region filter on the costume screen (own feature): 全部, 日服 and every other region whose costumes are loaded, for
	/// all three pages alike. A region that has nothing on the page shown is greyed out there; when it was the choice, that
	/// page shows everything and the choice is back on the next page that has some. Only what the list shows is filtered: the
	/// screen's own lists stay whole, so what is worn and selected is found as before.
	/// </summary>
	public sealed class MVServerFilter
	{
		private const string Japan = "jp";

		public static readonly Color BadgeColor = new Color32(0xD9, 0x36, 0x4A, 0xF0);

		private string choice;   // null: everything

		private List<CostumeSelectCell.ViewData> source, shown;

		private string shownChoice, sourceChoice;

		private GameObject button;

		private CustomDropdown dropdown;

		private Action changed;

		private readonly List<string> keys = new List<string>();

		private readonly List<string> names = new List<string>();

		/// <summary>Whether a costume is one of the region's own; null for 「なし」, which belongs to none. Several regions can have the same one.</summary>
		private static bool? IsOf(CostumeSelectCell.ViewData x, string key)
		{
			if (x?.DefautCostume == null || x.DefautCostume.IsUnset) return null;
			MVServer[] owners = MVServers.OwnersOf(x.DefautCostume.Id);
			return owners.Length == 0 ? key == Japan : Array.Exists(owners, s => s.Key == key);
		}

		private static bool Has(List<CostumeSelectCell.ViewData> list, string key) => key == null || list != null && list.Exists(x => IsOf(x, key) == true);

		/// <summary>What the page shows of its sorted list; 「なし」 belongs to no region and is always there.</summary>
		public List<CostumeSelectCell.ViewData> Of(List<CostumeSelectCell.ViewData> list)
		{
			if (choice == null || list == null) return list;
			if (ReferenceEquals(source, list) && sourceChoice == choice) return shown;
			source = list;
			sourceChoice = choice;
			shownChoice = Has(list, choice) ? choice : null;
			shown = shownChoice == null ? list : list.Where(x => IsOf(x, choice) != false).ToList();
			return shown;
		}

		private string ShownChoice(List<CostumeSelectCell.ViewData> list)
		{
			Of(list);
			return choice == null || list == null ? null : shownChoice;
		}

		/// <summary>
		/// Puts the dropdown left of the star button the first time, a copy of the sort dropdown, and lists the regions there
		/// are now; without another region there is none. <paramref name="page"/> is the whole list of the page shown.
		/// </summary>
		public void Setup(CostumeSelectSortDropdown template, RectTransform rightNeighbour, Func<List<CostumeSelectCell.ViewData>> page, Action onChanged)
		{
			List<MVServer> servers = MVServers.Loaded.ToList();
			if (button == null && servers.Count > 0 && template != null && rightNeighbour != null) Create(template, rightNeighbour, page);
			if (button == null) return;
			button.SetActive(servers.Count > 0);
			if (servers.All(s => s.Key != choice) && choice != Japan) choice = null;
			keys.Clear();
			names.Clear();
			keys.AddRange(new[] { null, Japan }.Concat(servers.Select(s => s.Key)));
			names.AddRange(new[] { "全部", "日服" }.Concat(servers.Select(s => s.Name)));
			changed = onChanged;
			dropdown.Setup(names, keys.IndexOf(choice), index => Choose(keys[index]));
		}

		private void Choose(string key)
		{
			if (choice == key) return;
			CP.SingletonMonoBehaviour<SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			choice = key;
			changed?.Invoke();
		}

		private void Create(CostumeSelectSortDropdown template, RectTransform rightNeighbour, Func<List<CostumeSelectCell.ViewData>> page)
		{
			const float width = 230f, gap = 16f;
			button = UnityEngine.Object.Instantiate(template.gameObject, template.transform.parent);
			button.name = "ServerFilter";
			UnityEngine.Object.DestroyImmediate(button.GetComponent<CostumeSelectSortDropdown>());
			dropdown = button.GetComponent<CustomDropdown>();
			var rect = (RectTransform)button.transform;
			rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
			rect.anchoredPosition = new Vector2(rightNeighbour.anchoredPosition.x - rightNeighbour.sizeDelta.x * 0.5f - gap - width * 0.5f, rect.anchoredPosition.y);
			View view = button.AddComponent<View>();
			view.filter = this;
			view.page = page;
			dropdown.SetOnPointerClick(() => GreyOut(page()));
		}

		/// <summary>The open list's items are made anew each time it opens, in the order of the options.</summary>
		private void GreyOut(List<CostumeSelectCell.ViewData> list)
		{
			Toggle[] items = button.GetComponentsInChildren<Toggle>();
			for (int i = 0; i < items.Length && i < keys.Count; i++)
			{
				// 全部 is already marked on a page that has nothing of the choice, so choosing it is no change to the dropdown.
				if (keys[i] == null) items[i].onValueChanged.AddListener(_ => Choose(null));
				if (Has(list, keys[i])) continue;
				items[i].interactable = false;
				foreach (TMP_Text text in items[i].GetComponentsInChildren<TMP_Text>()) text.alpha = 0.3f;
			}
		}

		/// <summary>Keeps the button in step with the page shown.</summary>
		private class View : MonoBehaviour
		{
			internal MVServerFilter filter;

			internal Func<List<CostumeSelectCell.ViewData>> page;

			private void LateUpdate()
			{
				int index = Mathf.Max(0, filter.keys.IndexOf(filter.ShownChoice(page())));
				if (index >= filter.names.Count) return;
				if (filter.dropdown.value != index) filter.dropdown.SetValueWithoutNotify(index);
				string caption = index == 0 ? "区服：" + filter.names[0] : filter.names[index];
				if (filter.dropdown.captionText.text != caption) filter.dropdown.captionText.text = caption;
			}
		}

		/// <summary>CN for one region, CN TW KR for several (国服 and 国际服 begin alike); Japan's own, most of the list, have none.</summary>
		public static string BadgeText(MVServer[] owners) => string.Join(" ", owners.Select(o => o.Short));

		public static void SetBadge(TMP_Text badge, MVServer[] owners)
		{
			var rect = (RectTransform)badge.transform.parent;
			rect.gameObject.SetActive(owners.Length > 0);
			if (owners.Length == 0) return;
			badge.text = BadgeText(owners);
			badge.fontSize = owners.Length > 2 ? 16f : 19f;
			rect.sizeDelta = new Vector2(18f + badge.GetPreferredValues(badge.text).x, rect.sizeDelta.y);
		}

		/// <summary>The badge at a cell's upper right: the region's name in a red capsule. Look and font are the cell's own.</summary>
		public static TMP_Text CreateBadge(Transform parent, Sprite capsule, TMP_Text font)
		{
			var go = new GameObject("ServerBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			go.layer = parent.gameObject.layer;
			var rect = (RectTransform)go.transform;
			rect.SetParent(parent, false);
			rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 1f);
			rect.anchoredPosition = new Vector2(-5f, -5f);
			rect.sizeDelta = new Vector2(58f, 28f);
			Image image = go.GetComponent<Image>();
			image.sprite = capsule;
			image.type = Image.Type.Sliced;
			image.color = BadgeColor;
			image.raycastTarget = false;
			var label = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
			label.layer = go.layer;
			var labelRect = (RectTransform)label.transform;
			labelRect.SetParent(rect, false);
			labelRect.anchorMin = Vector2.zero;
			labelRect.anchorMax = Vector2.one;
			labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
			TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
			if (font != null)
			{
				text.font = font.font;
				text.fontSharedMaterial = font.fontSharedMaterial;
			}
			text.fontSize = 19f;
			text.color = Color.white;
			text.alignment = TextAlignmentOptions.Center;
			text.enableWordWrapping = false;
			text.raycastTarget = false;
			return text;
		}
	}
}
