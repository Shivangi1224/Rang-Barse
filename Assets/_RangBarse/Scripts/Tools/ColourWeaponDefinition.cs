using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// ScriptableObject defining one of the 16 Holi colour weapons (11–26), including
    /// range, cone angle, dust/wetness amounts, persistence duration, smoke occlusion radius,
    /// capacity, cooldown, and URP accent colour.
    /// </summary>
    [CreateAssetMenu(fileName = "ColourWeaponDefinition", menuName = "Rang Barse/Colour Weapon Definition")]
    public class ColourWeaponDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string weaponId = "gulal_weapon";
        [SerializeField] private string displayName = "Gulal Weapon";
        [SerializeField, TextArea(2, 3)] private string description = "Playful Holi colour item.";
        [SerializeField] private ColourWeaponType weaponType = ColourWeaponType.HerbalGulalDryColor;
        [SerializeField] private ColourDeliveryMode deliveryMode = ColourDeliveryMode.DryPowderHandful;

        [Header("Timing & Resources")]
        [SerializeField] private float cooldownSeconds = 0.5f;
        [SerializeField] private float maxCapacity = 100f;
        [SerializeField] private float costPerUse = 15f;
        [SerializeField] private float maxPressure = 0f;
        [SerializeField] private float pressureCostPerUse = 0f;
        [SerializeField] private float fillDurationSeconds = 1.6f;

        [Header("Spatial & Impact")]
        [SerializeField] private float maxRange = 10f;
        [SerializeField] private float coneHalfAngleDegrees = 18f;
        [SerializeField] private float effectRadius = 2.8f;
        [SerializeField] private float dustAmount = 0.34f;
        [SerializeField] private float wetnessAmount = 0f;
        [SerializeField] private float persistenceSeconds = 8.0f;
        [SerializeField] private bool obscuresAiVision;
        [SerializeField] private bool isUvReactive;
        [SerializeField] private bool coversExistingColorTemporarily;

        [Header("Visuals")]
        [SerializeField] private UnityEngine.Color accentColor = new UnityEngine.Color(0.92f, 0.28f, 0.56f, 1f);
        [SerializeField] private GameObject weaponPrefab;

        public string WeaponId => weaponId;
        public string DisplayName => displayName;
        public string Description => description;
        public ColourWeaponType WeaponType => weaponType;
        public ColourDeliveryMode DeliveryMode => deliveryMode;
        public float CooldownSeconds => cooldownSeconds;
        public float MaxCapacity => maxCapacity;
        public float CostPerUse => costPerUse;
        public float MaxPressure => maxPressure;
        public float PressureCostPerUse => pressureCostPerUse;
        public float FillDurationSeconds => fillDurationSeconds;
        public float MaxRange => maxRange;
        public float ConeHalfAngleDegrees => coneHalfAngleDegrees;
        public float EffectRadius => effectRadius;
        public float DustAmount => dustAmount;
        public float WetnessAmount => wetnessAmount;
        public float PersistenceSeconds => persistenceSeconds;
        public bool ObscuresAiVision => obscuresAiVision;
        public bool IsUvReactive => isUvReactive;
        public bool CoversExistingColorTemporarily => coversExistingColorTemporarily;
        public UnityEngine.Color AccentColor => accentColor;
        public GameObject WeaponPrefab => weaponPrefab;

        /// <summary>Configures data programmatically for tests and runtime fallback.</summary>
        public void InitializeData(
            string id,
            string title,
            ColourWeaponType type,
            ColourDeliveryMode mode,
            float cooldown,
            float maxCap,
            float cost,
            float range,
            float radius,
            float dust,
            float wet,
            float persistence,
            bool obscuresAi = false,
            bool uvReactive = false,
            bool coversColor = false,
            float pressureMax = 0f,
            float pressureCost = 0f,
            float coneHalfDeg = 18f,
            float fillSec = 1.6f)
        {
            weaponId = id;
            displayName = title;
            weaponType = type;
            deliveryMode = mode;
            cooldownSeconds = cooldown;
            maxCapacity = maxCap;
            costPerUse = cost;
            maxRange = range;
            effectRadius = radius;
            dustAmount = dust;
            wetnessAmount = wet;
            persistenceSeconds = persistence;
            obscuresAiVision = obscuresAi;
            isUvReactive = uvReactive;
            coversExistingColorTemporarily = coversColor;
            maxPressure = pressureMax;
            pressureCostPerUse = pressureCost;
            coneHalfAngleDegrees = coneHalfDeg;
            fillDurationSeconds = fillSec;
        }
    }
}
