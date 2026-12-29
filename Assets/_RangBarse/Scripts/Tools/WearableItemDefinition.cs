using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// ScriptableObject defining stats, tooltips, disguise modifiers, audio radii,
    /// and cosmetic tinting for one of the 7 wearable Holi items (27–33).
    /// </summary>
    [CreateAssetMenu(fileName = "WearableItemDefinition", menuName = "Rang Barse/Wearable Item Definition")]
    public class WearableItemDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string itemId = "wearable_item";
        [SerializeField] private string displayName = "Holi Item";
        [SerializeField, TextArea(2, 3)] private string tooltip = "Festival wearable item.";
        [SerializeField] private WearableItemType itemType = WearableItemType.HoliHatCap;
        [SerializeField] private WearableSlot slot = WearableSlot.Head;
        [SerializeField] private Sprite icon;

        [Header("Gameplay Modifiers")]
        [SerializeField] private int styleBonus;
        [SerializeField, Range(0f, 0.7f)] private float disguiseSightReduction;
        [SerializeField] private float minAiRecognitionDistance = 4.0f;
        [SerializeField] private float soundPropagationRadius;
        [SerializeField, Range(0f, 0.8f)] private float screenSplatterReduction;
        [SerializeField, Range(0f, 0.6f)] private float fogVisibilityBonus;
        [SerializeField] private RangColor waterTintColor = RangColor.Blue;
        [SerializeField] private bool persistsBetweenMatches = true;

        [Header("Visuals")]
        [SerializeField] private UnityEngine.Color accentColor = new UnityEngine.Color(0.95f, 0.63f, 0.03f, 1f);
        [SerializeField] private GameObject attachmentPrefab;

        public string ItemId => itemId;
        public string DisplayName => displayName;
        public string Tooltip => tooltip;
        public WearableItemType ItemType => itemType;
        public WearableSlot Slot => slot;
        public Sprite Icon => icon;
        public int StyleBonus => styleBonus;
        public float DisguiseSightReduction => disguiseSightReduction;
        public float MinAiRecognitionDistance => minAiRecognitionDistance;
        public float SoundPropagationRadius => soundPropagationRadius;
        public float ScreenSplatterReduction => screenSplatterReduction;
        public float FogVisibilityBonus => fogVisibilityBonus;
        public RangColor WaterTintColor => waterTintColor;
        public bool PersistsBetweenMatches => persistsBetweenMatches;
        public UnityEngine.Color AccentColor => accentColor;
        public GameObject AttachmentPrefab => attachmentPrefab;

        /// <summary>Configures data programmatically for tests and runtime fallback.</summary>
        public void InitializeData(
            string id,
            string title,
            string tip,
            WearableItemType type,
            WearableSlot itemSlot,
            int style,
            float disguiseReduction,
            float minRecogDist,
            float soundRadius,
            float splatterReduction,
            float fogBonus,
            RangColor tintColor,
            UnityEngine.Color accent,
            bool persists = true)
        {
            itemId = id;
            displayName = title;
            tooltip = tip;
            itemType = type;
            slot = itemSlot;
            styleBonus = style;
            disguiseSightReduction = Mathf.Clamp(disguiseReduction, 0f, 0.7f);
            minAiRecognitionDistance = Mathf.Max(1.5f, minRecogDist);
            soundPropagationRadius = Mathf.Max(0f, soundRadius);
            screenSplatterReduction = Mathf.Clamp(splatterReduction, 0f, 0.8f);
            fogVisibilityBonus = Mathf.Clamp(fogBonus, 0f, 0.6f);
            waterTintColor = tintColor;
            accentColor = accent;
            persistsBetweenMatches = persists;
        }
    }
}
