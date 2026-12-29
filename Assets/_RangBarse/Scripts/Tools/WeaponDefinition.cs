using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// ScriptableObject defining a tool, Secret Colour War weapon rule card,
    /// or one of the 10 modular water weapons with full resource, cooldown,
    /// secondary-action, accuracy, range, and movement modifier tuning.
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponDefinition", menuName = "Rang Barse/Weapon Definition")]
    public class WeaponDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string weaponId = "pouch_default";
        [SerializeField] private string displayName = "Gulal Pouch";
        [SerializeField, TextArea(2, 4)] private string ruleDescription = "Apply colour to your assigned target.";
        [SerializeField] private ToolType baseToolType = ToolType.Pouch;
        [SerializeField] private WeaponRuleType ruleType = WeaponRuleType.DryGulalCheek;
        [SerializeField] private WaterWeaponType waterWeaponType = WaterWeaponType.None;
        [SerializeField] private WeaponFireMode fireMode = WeaponFireMode.RaycastBurst;

        [Header("Timing & Ammo")]
        [SerializeField] private float cooldownSeconds = 0.45f;
        [SerializeField] private int startingCharges = -1;
        [SerializeField] private float maxEffectiveRange = 18f;
        [SerializeField] private float minRequiredRange = 0f;
        [SerializeField] private float accuracySpreadDegrees = 1.5f;
        [SerializeField] private float refillDurationSeconds = 2.0f;

        [Header("Resources (Water / Pressure / Battery / Batch)")]
        [SerializeField] private float maxWaterCapacity = 100f;
        [SerializeField] private float waterCostPerAction = 10f;
        [SerializeField] private float maxPressure = 0f;
        [SerializeField] private float pressureCostPerSecond = 0f;
        [SerializeField] private float pressurePumpGain = 35f;
        [SerializeField] private float maxBattery = 0f;
        [SerializeField] private float batteryCostPerShot = 0f;
        [SerializeField] private int maxBatchCount = 0;

        [Header("Special Mechanics")]
        [SerializeField] private bool requiresPumpBeforeShot;
        [SerializeField] private bool supportsManualCharge;
        [SerializeField] private float maxChargeSeconds = 1.2f;
        [SerializeField] private float highOutputDurationSeconds = 3.5f;
        [SerializeField] private float highOutputFireRateMultiplier = 1.8f;
        [SerializeField] private float moveSpeedMultiplierWhileEquipped = 1.0f;
        [SerializeField] private int streamRayCount = 1;
        [SerializeField] private float streamPatternSpreadDegrees = 6.5f;
        [SerializeField] private float wetAmountPerHit = 0.35f;

        [Header("Physics Projectile / Arc")]
        [SerializeField] private float launchSpeedMin = 10f;
        [SerializeField] private float launchSpeedMax = 24f;
        [SerializeField] private float splashRadius = 3.2f;
        [SerializeField] private bool showTrajectoryPreview;

        [Header("Rule Constraints")]
        [SerializeField] private bool requiresBehindTarget;
        [SerializeField] private float maxRearAngleDegrees = 70f;
        [SerializeField] private bool allowsFaceContact;
        [SerializeField] private bool allowsSplashRadius;
        [SerializeField] private bool requiresTrapOrDeception;

        [Header("Visuals & Feedback")]
        [SerializeField] private Sprite cardIcon;
        [SerializeField] private GameObject weaponPrefab;
        [SerializeField] private float recoilPitchDegrees = 1.2f;
        [SerializeField] private UnityEngine.Color accentColor = new UnityEngine.Color(0.18f, 0.56f, 0.88f, 1f);

        public string WeaponId => weaponId;
        public string DisplayName => displayName;
        public string RuleDescription => ruleDescription;
        public ToolType BaseToolType => baseToolType;
        public WeaponRuleType RuleType => ruleType;
        public WaterWeaponType WaterWeaponType => waterWeaponType;
        public WeaponFireMode FireMode => fireMode;
        public float CooldownSeconds => cooldownSeconds;
        public int StartingCharges => startingCharges;
        public float MaxEffectiveRange => maxEffectiveRange;
        public float MinRequiredRange => minRequiredRange;
        public float AccuracySpreadDegrees => accuracySpreadDegrees;
        public float RefillDurationSeconds => refillDurationSeconds;
        public float MaxWaterCapacity => maxWaterCapacity;
        public float WaterCostPerAction => waterCostPerAction;
        public float MaxPressure => maxPressure;
        public float PressureCostPerSecond => pressureCostPerSecond;
        public float PressurePumpGain => pressurePumpGain;
        public float MaxBattery => maxBattery;
        public float BatteryCostPerShot => batteryCostPerShot;
        public int MaxBatchCount => maxBatchCount;
        public bool RequiresPumpBeforeShot => requiresPumpBeforeShot;
        public bool SupportsManualCharge => supportsManualCharge;
        public float MaxChargeSeconds => maxChargeSeconds;
        public float HighOutputDurationSeconds => highOutputDurationSeconds;
        public float HighOutputFireRateMultiplier => highOutputFireRateMultiplier;
        public float MoveSpeedMultiplierWhileEquipped => moveSpeedMultiplierWhileEquipped;
        public int StreamRayCount => streamRayCount;
        public float StreamPatternSpreadDegrees => streamPatternSpreadDegrees;
        public float WetAmountPerHit => wetAmountPerHit;
        public float LaunchSpeedMin => launchSpeedMin;
        public float LaunchSpeedMax => launchSpeedMax;
        public float SplashRadius => splashRadius;
        public bool ShowTrajectoryPreview => showTrajectoryPreview;
        public bool RequiresBehindTarget => requiresBehindTarget;
        public float MaxRearAngleDegrees => maxRearAngleDegrees;
        public bool AllowsFaceContact => allowsFaceContact;
        public bool AllowsSplashRadius => allowsSplashRadius;
        public bool RequiresTrapOrDeception => requiresTrapOrDeception;
        public Sprite CardIcon => cardIcon;
        public GameObject WeaponPrefab => weaponPrefab;
        public float RecoilPitchDegrees => recoilPitchDegrees;
        public UnityEngine.Color AccentColor => accentColor;

        /// <summary>Configures weapon definition data in code (used by tests and asset builders).</summary>
        public void InitializeWaterWeaponData(
            string id,
            string title,
            WaterWeaponType type,
            WeaponFireMode mode,
            float cooldown,
            float range,
            float waterCap,
            float waterCost,
            float pressureCap = 0f,
            float batteryCap = 0f,
            int batchCap = 0,
            bool needsPump = false,
            bool manualCharge = false,
            float moveMult = 1f,
            int rays = 1,
            bool trajectory = false)
        {
            weaponId = id;
            displayName = title;
            waterWeaponType = type;
            fireMode = mode;
            cooldownSeconds = cooldown;
            maxEffectiveRange = range;
            maxWaterCapacity = waterCap;
            waterCostPerAction = waterCost;
            maxPressure = pressureCap;
            maxBattery = batteryCap;
            maxBatchCount = batchCap;
            requiresPumpBeforeShot = needsPump;
            supportsManualCharge = manualCharge;
            moveSpeedMultiplierWhileEquipped = moveMult;
            streamRayCount = Mathf.Max(1, rays);
            showTrajectoryPreview = trajectory;
        }
    }
}
