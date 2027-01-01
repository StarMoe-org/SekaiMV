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
	/// The region filter on the costume screen (own feature), for all three pages alike: 全部 or one of the servers that are
	/// switched on, and beside it 特供, which leaves only what not all of them have. A server that has nothing on the page
	/// shown, or whose data is still on its way, is greyed; when it was the choice, that page shows everything and the choice
	/// is back on the next page that has some. Only what the list shows is filtered: the screen's own lists stay whole, so
	/// what is worn and selected is found as before.
	/// </summary>
	public sealed class MVServerFilter
	{
		/// <summary>The app's slate: a note on the picture, no warning.</summary>
		private static readonly Color BadgeColor = new Color32(0x55, 0x53, 0x7A, 0xE0);

		private string choice;   // null: everything

		/// <summary>特供 is on; kept from one opening of the screen to the next.</summary>
		private static bool special;

		private List<CostumeSelectCell.ViewData> source, shown;

		private string shownChoice, sourceChoice;

		private bool sourceSpecial;

		private GameObject button, specialButton;

		private TMP_Text specialText;

		private Image specialFace;

		private CustomDropdown dropdown;

		private Action changed;

		private readonly List<string> keys = new List<string>();

		private readonly List<string> names = new List<string>();

		/// <summary>Whether a costume is one of the region's own; null for 「なし」, which belongs to none. Several regions can have the same one.</summary>
		private static bool? IsOf(CostumeSelectCell.ViewData x, string key)
		{
			if (x?.DefautCostume == null || x.DefautCostume.IsUnset) return null;
			return Array.Exists(MVServers.OwnersOf(x.DefautCostume.Id), s => s.Key == key);
		}

		private static bool IsSpecial(CostumeSelectCell.ViewData x) => x?.DefautCostume == null || x.DefautCostume.IsUnset || MVServers.BadgeOf(MVServers.OwnersOf(x.DefautCostume.Id)) != null;

		private static bool Has(List<CostumeSelectCell.ViewData> list, string key) => key == null || list != null && list.Exists(x => IsOf(x, key) == true);

		/// <summary>What the page shows of its sorted list; 「なし」 belongs to no region and is always there.</summary>
		public List<CostumeSelectCell.ViewData> Of(List<CostumeSelectCell.ViewData> list)
		{
			bool only = special && MVServers.Open.Length > 1;
			if (choice == null && !only || list == null) return list;
			if (ReferenceEquals(source, list) && sourceChoice == choice && sourceSpecial == only) return shown;
			source = list;
			sourceChoice = choice;
			sourceSpecial = only;
			shownChoice = Has(list, choice) ? choice : null;
			shown = list.Where(x => (shownChoice == null || IsOf(x, shownChoice) != false) && (!only || IsSpecial(x))).ToList();
			return shown;
		}

		private string ShownChoice(List<CostumeSelectCell.ViewData> list)
		{
			Of(list);
			return choice == null || list == null ? null : shownChoice;
		}

		/// <summary>
		/// Puts the dropdown left of the star button the first time, a copy of the sort dropdown, and 特供 left of it; lists
		/// the servers that are switched on. With one alone there is neither. <paramref name="page"/> is the whole list of the
		/// page shown.
		/// </summary>
		public void Setup(CostumeSelectSortDropdown template, RectTransform rightNeighbour, Func<List<CostumeSelectCell.ViewData>> page, Action onChanged)
		{
			List<ReSekai.ReSekaiServer> servers = ReSekai.ReSekaiServers.All.Where(MVServers.IsOn).ToList();
			bool several = servers.Count > 1;
			if (button == null && several && template != null && rightNeighbour != null) Create(template, rightNeighbour, page);
			if (button == null) return;
			button.SetActive(several);
			specialButton.SetActive(several);
			if (!several || servers.All(s => s.Key != choice)) choice = null;
			keys.Clear();
			names.Clear();
			keys.AddRange(new string[] { null }.Concat(servers.Select(s => s.Key)));
			names.AddRange(new[] { "全部" }.Concat(servers.Select(s => s.Name)));
			changed = onChanged;
			dropdown.Setup(names, keys.IndexOf(choice), index => Choose(keys[index]));
			ShowSpecial();
		}

		private void ShowSpecial()
		{
			bool can = MVServers.Open.Length > 1, on = special && can;
			specialFace.color = on ? new Color32(0xF6, 0x5F, 0x9F, 0xFF) : Color.white;
			specialText.color = on ? Color.white : can ? (Color)new Color32(0x44, 0x44, 0x66, 0xFF) : new Color32(0x44, 0x44, 0x66, 0x59);
			specialButton.GetComponent<CustomButton>().interactable = can;
		}

		private void ToggleSpecial()
		{
			CP.SingletonMonoBehaviour<SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			special = !special;
			ShowSpecial();
			changed?.Invoke();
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

			// 特供: the dropdown's own face, without what makes it one.
			const float specialWidth = 96f;
			specialButton = new GameObject("SpecialFilter", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			specialButton.SetActive(false);
			specialButton.layer = button.layer;
			var box = (RectTransform)specialButton.transform;
			box.SetParent(button.transform.parent, false);
			box.anchorMin = rect.anchorMin;
			box.anchorMax = rect.anchorMax;
			box.pivot = rect.pivot;
			box.sizeDelta = new Vector2(specialWidth, rect.sizeDelta.y);
			box.anchoredPosition = new Vector2(rect.anchoredPosition.x - width * 0.5f - gap - specialWidth * 0.5f, rect.anchoredPosition.y);
			specialFace = specialButton.GetComponent<Image>();
			specialFace.type = Image.Type.Sliced;
			// "Base" of the button itself; its list has one too. It is larger than the button by its shadow.
			Transform face = button.transform.Find("Base");
			if (face != null && face.TryGetComponent(out Image picture))
			{
				specialFace.sprite = picture.sprite;
				specialFace.pixelsPerUnitMultiplier = picture.pixelsPerUnitMultiplier;
				box.sizeDelta += ((RectTransform)face).rect.size - rect.rect.size;
			}
			specialText = UnityEngine.Object.Instantiate(dropdown.captionText, box);
			specialText.name = "Text";
			var label = (RectTransform)specialText.transform;
			label.anchorMin = Vector2.zero;
			label.anchorMax = Vector2.one;
			label.offsetMin = label.offsetMax = Vector2.zero;
			specialText.alignment = TextAlignmentOptions.Center;
			specialText.raycastTarget = false;
			specialText.text = "特供";
			CustomButton press = specialButton.AddComponent<CustomButton>();
			press.targetGraphic = specialFace;
			press.transition = Selectable.Transition.None;
			press.onClick.AddListener(ToggleSpecial);
			specialButton.SetActive(true);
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

		/// <param name="codes">CN, or CN TW KR (MVServers.BadgeOf); null hides it. Four are on two lines, so the picture stays free.</param>
		public static void SetBadge(TMP_Text badge, string codes)
		{
			var rect = (RectTransform)badge.transform.parent;
			rect.gameObject.SetActive(codes != null);
			if (codes == null) return;
			string[] each = codes.Split(' ');
			bool two = each.Length > 3;
			badge.text = two ? string.Join(" ", each.Take(2)) + "\n" + string.Join(" ", each.Skip(2)) : codes;
			badge.fontSize = each.Length > 2 ? 16f : 19f;
			badge.lineSpacing = two ? -30f : 0f;
			rect.sizeDelta = new Vector2(18f + badge.GetPreferredValues(badge.text).x, two ? 42f : 28f);
		}

		/// <summary>The badge at a cell's upper right: the region's name in a slate capsule. Look and font are the cell's own.</summary>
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
