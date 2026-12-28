using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// ScriptableObject defining a tool or Secret Colour War weapon rule card,
    /// including range, stealth, angle, and No-Face-Spray constraints.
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

        [Header("Timing & Ammo")]
        [SerializeField] private float cooldownSeconds = 0.45f;
        [SerializeField] private int startingCharges = -1;
        [SerializeField] private float maxEffectiveRange = 18f;
        [SerializeField] private float minRequiredRange = 0f;

        [Header("Rule Constraints")]
        [SerializeField] private bool requiresBehindTarget;
        [SerializeField] private float maxRearAngleDegrees = 70f;
        [SerializeField] private bool allowsFaceContact;
        [SerializeField] private bool allowsSplashRadius;
        [SerializeField] private bool requiresTrapOrDeception;

        [Header("Visuals")]
        [SerializeField] private Sprite cardIcon;

        public string WeaponId => weaponId;
        public string DisplayName => displayName;
        public string RuleDescription => ruleDescription;
        public ToolType BaseToolType => baseToolType;
        public WeaponRuleType RuleType => ruleType;
        public float CooldownSeconds => cooldownSeconds;
        public int StartingCharges => startingCharges;
        public float MaxEffectiveRange => maxEffectiveRange;
        public float MinRequiredRange => minRequiredRange;
        public bool RequiresBehindTarget => requiresBehindTarget;
        public float MaxRearAngleDegrees => maxRearAngleDegrees;
        public bool AllowsFaceContact => allowsFaceContact;
        public bool AllowsSplashRadius => allowsSplashRadius;
        public bool RequiresTrapOrDeception => requiresTrapOrDeception;
        public Sprite CardIcon => cardIcon;
    }
}
