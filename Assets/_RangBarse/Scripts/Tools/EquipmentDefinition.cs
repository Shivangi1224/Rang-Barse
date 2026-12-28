using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Categories of equippable Secret Colour War items and special tokens.
    /// </summary>
    public enum EquipmentType
    {
        ShieldToken = 0,
        CoatedPalm = 1,
        SaboteurCup = 2,
        PocketSprayer = 3,
        HerbalPouchPack = 4
    }

    /// <summary>
    /// ScriptableObject defining an equippable Secret Colour War item or modifier token.
    /// </summary>
    [CreateAssetMenu(fileName = "EquipmentDefinition", menuName = "Rang Barse/Equipment Definition")]
    public class EquipmentDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string equipmentId = "shield_token";
        [SerializeField] private string displayName = "Shield Token";
        [SerializeField, TextArea(2, 3)] private string description = "Blocks one incoming tag attempt.";
        [SerializeField] private EquipmentType equipmentType = EquipmentType.ShieldToken;

        [Header("Modifiers")]
        [SerializeField] private int startingCharges = 1;
        [SerializeField] private float durationSeconds = 0f;
        [SerializeField] private bool consumedOnTrigger = true;
        [SerializeField] private Sprite icon;

        public string EquipmentId => equipmentId;
        public string DisplayName => displayName;
        public string Description => description;
        public EquipmentType EquipmentType => equipmentType;
        public int StartingCharges => startingCharges;
        public float DurationSeconds => durationSeconds;
        public bool ConsumedOnTrigger => consumedOnTrigger;
        public Sprite Icon => icon;
    }
}
