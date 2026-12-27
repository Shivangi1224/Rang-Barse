using RangBarse.Color;
using UnityEngine;

namespace RangBarse.AI
{
    /// <summary>
    /// Data-driven personality asset configuring a bot's role, colour, movement feel,
    /// aim error, reaction delay, chase cap, stuck repath timer, and celebration dance.
    /// </summary>
    [CreateAssetMenu(fileName = "BotPersonality", menuName = "Rang Barse/Bot Personality")]
    public class BotPersonality : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string botName = "Cousin";
        [SerializeField] private RangColor botColor = RangColor.Yellow;
        [SerializeField] private BotRole role = BotRole.BalloonKiter;

        [Header("Movement & Pacing")]
        [SerializeField] private float moveSpeed = 5.0f;
        [SerializeField] private float preferredRange = 9.5f;
        [SerializeField] private float minSafeRange = 5.5f;
        [SerializeField] private float roamRadius = 11.5f;

        [Header("Rules & Human Feel")]
        [SerializeField] private float aimErrorDegrees = 5.0f;
        [SerializeField] private float telegraphReactionDelay = 0.3f;
        [SerializeField] private float maxChaseSeconds = 4.0f;
        [SerializeField] private float stuckRepathSeconds = 2.0f;
        [SerializeField] private float stuckDistanceThreshold = 0.25f;
        [SerializeField] private float danceDuration = 0.75f;
        [SerializeField] private float clothWatchTriggerRadius = 3.2f;
        [SerializeField] private float wellRefillTankThreshold = 0.25f;

        public string BotName => botName;
        public RangColor BotColor => botColor;
        public BotRole Role => role;

        public float MoveSpeed => moveSpeed;
        public float PreferredRange => preferredRange;
        public float MinSafeRange => minSafeRange;
        public float RoamRadius => roamRadius;

        public float AimErrorDegrees => aimErrorDegrees;
        public float TelegraphReactionDelay => telegraphReactionDelay;
        public float MaxChaseSeconds => maxChaseSeconds;
        public float StuckRepathSeconds => stuckRepathSeconds;
        public float StuckDistanceThreshold => stuckDistanceThreshold;
        public float DanceDuration => danceDuration;
        public float ClothWatchTriggerRadius => clothWatchTriggerRadius;
        public float WellRefillTankThreshold => wellRefillTankThreshold;
    }
}
