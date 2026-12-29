using System;
using System.Collections.Generic;
using RangBarse.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Categorized equipment and loadout interface covering all 33 Rang Barse items across
    /// Water Weapons, Balloon Weapons, Gulal Weapons, Smoke &amp; Fog, Paint &amp; Foam,
    /// Wearables, and Utility Equipment.
    /// </summary>
    public class InventoryLoadoutView : MonoBehaviour
    {
        private sealed class TabButtonEntry
        {
            public EquipmentCategory Category;
            public UnityEngine.UI.Button Button;
            public UnityEngine.UI.Image Background;
            public TextMeshProUGUI Label;
        }

        private readonly List<TabButtonEntry> tabButtons = new List<TabButtonEntry>(7);
        private readonly List<EquipmentCatalogEntry> categoryItems = new List<EquipmentCatalogEntry>(12);
        private readonly List<GameObject> spawnedCards = new List<GameObject>(12);

        private CanvasGroup rootGroup;
        private Transform gridContent;
        private TextMeshProUGUI categoryHeaderText;
        private TextMeshProUGUI summaryText;
        private UnityEngine.UI.Button closeButton;

        private const string PrefKeyWater = "rb_loadout_water_num";
        private const string PrefKeyColour = "rb_loadout_colour_num";

        private WaterWeaponBehavior waterWeapon;
        private WeaponInventorySelector waterSelector;
        private ColourWeaponController colourWeapon;
        private WearableEquipmentController wearables;

        private EquipmentCategory activeCategory = EquipmentCategory.WaterWeapons;
        private int selectedWaterNumber = 1;
        private int selectedColourNumber = 12;
        private readonly HashSet<int> equippedWearableNumbers = new HashSet<int>();
        private Action onClosed;
        private bool built;

        public bool IsOpen => rootGroup != null && rootGroup.alpha > 0.5f;

        /// <summary>Builds the full-screen categorized inventory panel under the supplied canvas root.</summary>
        public void Build(
            Transform parent,
            WaterWeaponBehavior water,
            WeaponInventorySelector selector,
            ColourWeaponController colour,
            WearableEquipmentController wearableController)
        {
            if (built)
            {
                return;
            }

            built = true;
            waterWeapon = water;
            waterSelector = selector;
            colourWeapon = colour;
            wearables = wearableController;
            selectedWaterNumber = PlayerPrefs.GetInt(PrefKeyWater, 1);
            selectedColourNumber = PlayerPrefs.GetInt(PrefKeyColour, 12);
            SyncEquippedWearablesFromController();

            GameObject go = new GameObject("Overlay_InventoryLoadout", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(parent, false);
            FestivalUIBuilder.Stretch(go.GetComponent<RectTransform>());
            UnityEngine.UI.Image scrim = go.GetComponent<UnityEngine.UI.Image>();
            scrim.color = FestivalUIPalette.DeepIndigoScrim;
            scrim.raycastTarget = true;

            rootGroup = go.GetComponent<CanvasGroup>();

            RectTransform window = FestivalUIBuilder.CreatePanel(go.transform, "LoadoutWindow", FestivalUIPalette.DeepIndigoPanel, true, true);
            window.anchorMin = new Vector2(0.06f, 0.06f);
            window.anchorMax = new Vector2(0.94f, 0.94f);
            window.offsetMin = Vector2.zero;
            window.offsetMax = Vector2.zero;
            FestivalUIBuilder.AddBorder(window.gameObject, FestivalUIPalette.WithAlpha(FestivalUIPalette.VibrantCyan, 0.55f), 2f);

            // Header
            TextMeshProUGUI title = FestivalUIBuilder.CreateText(window, "Title", "LOADOUT & EQUIPMENT", 38f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(0.65f, 1f);
            title.rectTransform.pivot = new Vector2(0f, 1f);
            title.rectTransform.anchoredPosition = new Vector2(36f, -22f);
            title.rectTransform.sizeDelta = new Vector2(0f, 52f);

            summaryText = FestivalUIBuilder.CreateText(window, "Summary", "33 Festival Items  |  7 Categories", 20f, FestivalUIPalette.Marigold, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            summaryText.rectTransform.anchorMin = new Vector2(0.55f, 1f);
            summaryText.rectTransform.anchorMax = new Vector2(1f, 1f);
            summaryText.rectTransform.pivot = new Vector2(1f, 1f);
            summaryText.rectTransform.anchoredPosition = new Vector2(-190f, -28f);
            summaryText.rectTransform.sizeDelta = new Vector2(0f, 40f);

            closeButton = FestivalUIBuilder.CreateButton(window, "CloseBtn", "CLOSE", FestivalUIPalette.Marigold, FestivalUIPalette.DarkInk, 20f, new Vector2(140f, 48f), Close, true);
            FestivalUIBuilder.Place(closeButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-32f, -24f), new Vector2(140f, 48f));

            // Left category sidebar
            RectTransform sidebar = FestivalUIBuilder.CreatePanel(window, "Categories", FestivalUIPalette.DeepIndigo, true, false);
            sidebar.anchorMin = new Vector2(0f, 0f);
            sidebar.anchorMax = new Vector2(0f, 1f);
            sidebar.pivot = new Vector2(0f, 0.5f);
            sidebar.offsetMin = new Vector2(28f, 28f);
            sidebar.offsetMax = new Vector2(320f, -92f);

            VerticalLayoutGroup vlg = sidebar.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 16, 16);
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            for (int i = 0; i < EquipmentCatalog.CategoryCount; i++)
            {
                EquipmentCategory cat = (EquipmentCategory)i;
                string label = EquipmentCatalog.GetCategoryLabel(cat);
                UnityEngine.UI.Button tabBtn = FestivalUIBuilder.CreateButton(
                    sidebar,
                    "Tab_" + cat,
                    label,
                    FestivalUIPalette.DeepIndigoCard,
                    FestivalUIPalette.WarmCream,
                    20f,
                    new Vector2(0f, 58f),
                    () => SelectCategory(cat),
                    false);

                LayoutElement le = tabBtn.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = 58f;

                tabButtons.Add(new TabButtonEntry
                {
                    Category = cat,
                    Button = tabBtn,
                    Background = tabBtn.GetComponent<UnityEngine.UI.Image>(),
                    Label = tabBtn.GetComponentInChildren<TextMeshProUGUI>()
                });
            }

            // Right content area
            RectTransform contentPane = FestivalUIBuilder.CreatePanel(window, "ContentPane", FestivalUIPalette.WithAlpha(FestivalUIPalette.DeepIndigo, 0.55f), true, false);
            contentPane.anchorMin = new Vector2(0f, 0f);
            contentPane.anchorMax = new Vector2(1f, 1f);
            contentPane.offsetMin = new Vector2(342f, 28f);
            contentPane.offsetMax = new Vector2(-28f, -92f);

            categoryHeaderText = FestivalUIBuilder.CreateText(contentPane, "CategoryHeader", "Water Weapons", 26f, FestivalUIPalette.VibrantCyan, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            categoryHeaderText.rectTransform.anchorMin = new Vector2(0f, 1f);
            categoryHeaderText.rectTransform.anchorMax = new Vector2(1f, 1f);
            categoryHeaderText.rectTransform.pivot = new Vector2(0.5f, 1f);
            categoryHeaderText.rectTransform.anchoredPosition = new Vector2(0f, -12f);
            categoryHeaderText.rectTransform.sizeDelta = new Vector2(-40f, 40f);

            // ScrollRect + Grid
            GameObject scrollGo = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(UnityEngine.UI.Image), typeof(RectMask2D));
            scrollGo.transform.SetParent(contentPane, false);
            RectTransform scrollRt = scrollGo.GetComponent<RectTransform>();
            FestivalUIBuilder.Stretch(scrollRt, 16f, 16f, 16f, 60f);
            UnityEngine.UI.Image scrollBg = scrollGo.GetComponent<UnityEngine.UI.Image>();
            scrollBg.color = new UnityEngine.Color(0f, 0f, 0f, 0.01f);
            scrollBg.raycastTarget = true;

            GameObject contentGo = new GameObject("GridContent", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(scrollGo.transform, false);
            RectTransform contentRt = contentGo.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = Vector2.zero;

            GridLayoutGroup glg = contentGo.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(405f, 198f);
            glg.spacing = new Vector2(18f, 18f);
            glg.padding = new RectOffset(8, 8, 8, 16);
            glg.constraint = GridLayoutGroup.Constraint.Flexible;
            glg.childAlignment = TextAnchor.UpperLeft;

            ContentSizeFitter fitter = contentGo.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            ScrollRect scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.viewport = scrollRt;
            scroll.content = contentRt;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.scrollSensitivity = 36f;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            gridContent = contentGo.transform;

            SelectCategory(EquipmentCategory.WaterWeapons);
            FestivalUIBuilder.SetVisible(rootGroup, false);
        }

        public void Open(Action onCloseCallback = null)
        {
            onClosed = onCloseCallback;
            SelectCategory(activeCategory);
            FestivalUIBuilder.SetVisible(rootGroup, true);
            if (rootGroup != null)
            {
                rootGroup.transform.SetAsLastSibling();
            }

            if (closeButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(closeButton.gameObject);
            }
        }

        public void Close()
        {
            FestivalUIBuilder.SetVisible(rootGroup, false);
            Action cb = onClosed;
            onClosed = null;
            cb?.Invoke();
        }

        /// <summary>Switches the displayed category tab and rebuilds item cards.</summary>
        public void SelectCategory(EquipmentCategory category)
        {
            activeCategory = category;
            EquipmentCatalog.FillCategory(category, categoryItems);

            if (categoryHeaderText != null)
            {
                categoryHeaderText.text = $"{EquipmentCatalog.GetCategoryLabel(category)}  ({categoryItems.Count} items)";
            }

            for (int i = 0; i < tabButtons.Count; i++)
            {
                bool active = tabButtons[i].Category == category;
                tabButtons[i].Background.color = active ? FestivalUIPalette.FestivalPink : FestivalUIPalette.DeepIndigoCard;
                tabButtons[i].Label.color = active ? FestivalUIPalette.WarmCream : FestivalUIPalette.WarmCreamMuted;
            }

            RebuildCards();
        }

        private void RebuildCards()
        {
            for (int i = 0; i < spawnedCards.Count; i++)
            {
                if (spawnedCards[i] != null)
                {
                    Destroy(spawnedCards[i]);
                }
            }
            spawnedCards.Clear();

            for (int i = 0; i < categoryItems.Count; i++)
            {
                EquipmentCatalogEntry entry = categoryItems[i];
                bool isEquipped = IsEntryEquipped(entry);

                RectTransform card = FestivalUIBuilder.CreatePanel(gridContent, "Item_" + entry.ItemNumber, FestivalUIPalette.DeepIndigoCard, true, false);
                FestivalUIBuilder.AddBorder(
                    card.gameObject,
                    isEquipped ? FestivalUIPalette.EmeraldStatus : FestivalUIPalette.WithAlpha(entry.AccentColor, 0.55f),
                    isEquipped ? 2.5f : 1.5f);

                // Icon badge
                RectTransform iconBg = FestivalUIBuilder.CreatePanel(card, "IconBadge", entry.AccentColor, true, false);
                FestivalUIBuilder.Place(iconBg, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -18f), new Vector2(54f, 54f));
                TextMeshProUGUI iconTxt = FestivalUIBuilder.CreateText(iconBg, "Code", entry.ShortCode, 20f, FestivalUIPalette.DarkInk, FontStyles.Bold, TextAlignmentOptions.Center);
                FestivalUIBuilder.Stretch(iconTxt.rectTransform);

                // Item name + number
                TextMeshProUGUI nameTxt = FestivalUIBuilder.CreateText(card, "Name", $"#{entry.ItemNumber:00}  {entry.Name}", 20f, FestivalUIPalette.WarmCream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
                nameTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
                nameTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
                nameTxt.rectTransform.pivot = new Vector2(0f, 1f);
                nameTxt.rectTransform.offsetMin = new Vector2(86f, -52f);
                nameTxt.rectTransform.offsetMax = new Vector2(-16f, -16f);

                // Current status pill
                TextMeshProUGUI statusTxt = FestivalUIBuilder.CreateText(
                    card,
                    "Status",
                    isEquipped ? "ACTIVE  [EQUIPPED]" : "READY",
                    14f,
                    isEquipped ? FestivalUIPalette.EmeraldStatus : FestivalUIPalette.WarmCreamMuted,
                    FontStyles.Bold,
                    TextAlignmentOptions.MidlineLeft);
                statusTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
                statusTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
                statusTxt.rectTransform.pivot = new Vector2(0f, 1f);
                statusTxt.rectTransform.offsetMin = new Vector2(86f, -74f);
                statusTxt.rectTransform.offsetMax = new Vector2(-16f, -52f);

                // Description
                TextMeshProUGUI descTxt = FestivalUIBuilder.CreateText(card, "Desc", entry.Description, 16f, FestivalUIPalette.WarmCreamMuted, FontStyles.Normal, TextAlignmentOptions.TopLeft);
                descTxt.textWrappingMode = TextWrappingModes.Normal;
                descTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
                descTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
                descTxt.rectTransform.offsetMin = new Vector2(18f, 54f);
                descTxt.rectTransform.offsetMax = new Vector2(-18f, -84f);

                // Resource line
                TextMeshProUGUI resTxt = FestivalUIBuilder.CreateText(card, "Resource", entry.ResourceInfo, 14f, entry.AccentColor, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
                resTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
                resTxt.rectTransform.anchorMax = new Vector2(0.66f, 0f);
                resTxt.rectTransform.pivot = new Vector2(0f, 0f);
                resTxt.rectTransform.offsetMin = new Vector2(18f, 16f);
                resTxt.rectTransform.offsetMax = new Vector2(0f, 46f);

                // Equip button
                EquipmentCatalogEntry captured = entry;
                UnityEngine.UI.Button equipBtn = FestivalUIBuilder.CreateButton(
                    card,
                    "EquipBtn",
                    isEquipped ? "EQUIPPED" : "EQUIP",
                    isEquipped ? FestivalUIPalette.EmeraldStatus : FestivalUIPalette.Marigold,
                    FestivalUIPalette.DarkInk,
                    16f,
                    new Vector2(116f, 36f),
                    () => EquipEntry(captured),
                    true);
                FestivalUIBuilder.Place(equipBtn.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-14f, 14f), new Vector2(116f, 36f));

                spawnedCards.Add(card.gameObject);
            }
        }

        private bool IsEntryEquipped(EquipmentCatalogEntry entry)
        {
            if (entry.WaterType != WaterWeaponType.None)
            {
                return selectedWaterNumber == entry.ItemNumber;
            }

            if (entry.ColourType != ColourWeaponType.None)
            {
                return selectedColourNumber == entry.ItemNumber;
            }

            if (entry.WearableType != WearableItemType.None)
            {
                return equippedWearableNumbers.Contains(entry.ItemNumber);
            }

            return false;
        }

        /// <summary>Applies persisted Water/Colour loadout selections to live gameplay controllers.</summary>
        public void ApplyPersistedToGameplay(WeaponInventorySelector selector, ColourWeaponController colour)
        {
            waterSelector = selector != null ? selector : waterSelector;
            colourWeapon = colour != null ? colour : colourWeapon;
            selectedWaterNumber = PlayerPrefs.GetInt(PrefKeyWater, 1);
            selectedColourNumber = PlayerPrefs.GetInt(PrefKeyColour, 12);

            if (waterSelector != null)
            {
                int slotIdx = selectedWaterNumber - 1;
                if (slotIdx >= 0 && slotIdx < waterSelector.SlotCount)
                {
                    waterSelector.SelectSlot(slotIdx);
                }
            }
        }

        private void SyncEquippedWearablesFromController()
        {
            equippedWearableNumbers.Clear();
            if (wearables == null)
            {
                return;
            }

            foreach (EquipmentCatalogEntry entry in EquipmentCatalog.Entries)
            {
                if (entry.WearableType == WearableItemType.None)
                {
                    continue;
                }

                for (int s = 0; s < 5; s++)
                {
                    WearableItemDefinition eq = wearables.GetEquipped((WearableSlot)s);
                    if (eq != null && eq.ItemType == entry.WearableType)
                    {
                        equippedWearableNumbers.Add(entry.ItemNumber);
                        break;
                    }
                }
            }
        }

        private void EquipEntry(EquipmentCatalogEntry entry)
        {
            if (entry.WaterType != WaterWeaponType.None)
            {
                selectedWaterNumber = entry.ItemNumber;
                PlayerPrefs.SetInt(PrefKeyWater, selectedWaterNumber);
                PlayerPrefs.Save();

                if (waterSelector != null)
                {
                    for (int i = 0; i < waterSelector.Slots.Count; i++)
                    {
                        if (waterSelector.Slots[i] != null && waterSelector.Slots[i].WaterWeaponType == entry.WaterType)
                        {
                            waterSelector.SelectSlot(i);
                            break;
                        }
                    }
                }
            }
            else if (entry.ColourType != ColourWeaponType.None)
            {
                selectedColourNumber = entry.ItemNumber;
                PlayerPrefs.SetInt(PrefKeyColour, selectedColourNumber);
                PlayerPrefs.Save();

                if (colourWeapon != null)
                {
                    int targetIndex = entry.ItemNumber - 11;
                    if (targetIndex >= 0 && targetIndex < colourWeapon.SlotCount)
                    {
                        colourWeapon.SelectSlot(targetIndex);
                    }
                }
            }
            else if (entry.WearableType != WearableItemType.None)
            {
                if (!equippedWearableNumbers.Add(entry.ItemNumber))
                {
                    equippedWearableNumbers.Remove(entry.ItemNumber);
                }

                if (wearables != null)
                {
                    WearableItemDefinition found = null;
                    for (int i = 0; i < wearables.Catalog.Count; i++)
                    {
                        if (wearables.Catalog[i] != null && wearables.Catalog[i].ItemType == entry.WearableType)
                        {
                            found = wearables.Catalog[i];
                            break;
                        }
                    }

                    if (found != null)
                    {
                        if (equippedWearableNumbers.Contains(entry.ItemNumber))
                        {
                            wearables.Equip(found);
                        }
                        else
                        {
                            wearables.Unequip(found.Slot);
                        }
                    }
                }
            }

            RebuildCards();
        }
    }
}
