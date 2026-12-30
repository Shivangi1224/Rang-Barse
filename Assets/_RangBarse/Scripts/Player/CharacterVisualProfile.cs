using System;
using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Player
{
    /// <summary>
    /// Movement and silhouette personality traits distinguishing each competitor on the arena.
    /// </summary>
    public enum MovementStyleArchetype
    {
        Balanced = 0,
        AgileDasher = 1,
        SteadyBrawler = 2,
        TacticalStrafe = 3,
        PlayfulHopper = 4
    }

    /// <summary>
    /// Data-driven visual and behavioural profile describing one human festival competitor
    /// (player or AI opponent). Ready to bind to any imported semi-realistic humanoid FBX prefab.
    /// </summary>
    [Serializable]
    public sealed class CharacterVisualProfile
    {
        [SerializeField] private string competitorId;
        [SerializeField] private string displayName;
        [SerializeField] private string outfitDescription;
        [SerializeField] private string hairStyle;
        [SerializeField] private string accessory;
        [SerializeField] private string footwear;
        [SerializeField] private RangColor primaryPigment;
        [SerializeField] private UnityEngine.Color headbandTint;
        [SerializeField] private Vector3 silhouetteScale = Vector3.one;
        [SerializeField] private float moveSpeedMultiplier = 1.0f;
        [SerializeField] private MovementStyleArchetype movementStyle;
        [SerializeField] private string combatPersonality;
        [SerializeField] private GameObject humanoidPrefab;

        public string CompetitorId => competitorId;
        public string DisplayName => displayName;
        public string OutfitDescription => outfitDescription;
        public string HairStyle => hairStyle;
        public string Accessory => accessory;
        public string Footwear => footwear;
        public RangColor PrimaryPigment => primaryPigment;
        public UnityEngine.Color HeadbandTint => headbandTint;
        public Vector3 SilhouetteScale => silhouetteScale;
        public float MoveSpeedMultiplier => moveSpeedMultiplier;
        public MovementStyleArchetype MovementStyle => movementStyle;
        public string CombatPersonality => combatPersonality;
        public GameObject HumanoidPrefab => humanoidPrefab;

        public CharacterVisualProfile(
            string id,
            string name,
            string outfit,
            string hair,
            string acc,
            string shoes,
            RangColor pigment,
            UnityEngine.Color bandTint,
            Vector3 scale,
            float speedMult,
            MovementStyleArchetype style,
            string personality)
        {
            competitorId = id;
            displayName = name;
            outfitDescription = outfit;
            hairStyle = hair;
            accessory = acc;
            footwear = shoes;
            primaryPigment = pigment;
            headbandTint = bandTint;
            silhouetteScale = scale;
            moveSpeedMultiplier = speedMult;
            movementStyle = style;
            combatPersonality = personality;
        }
    }
}
