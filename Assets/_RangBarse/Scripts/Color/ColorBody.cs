using System;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Tracks six paintable body zones (each starting white) and tints their kurta shell renderers.
    /// </summary>
    public class ColorBody : MonoBehaviour, IPigmentTarget
    {
        private const int ZoneCount = 6;
        private const float HeadThresholdY = 1.42f;
        private const float LegThresholdY = 0.78f;
        private const float ArmThresholdX = 0.24f;

        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorProperty = Shader.PropertyToID("_Color");

        [SerializeField] private string characterId = "Character";
        [SerializeField] private Renderer headRenderer;
        [SerializeField] private Renderer torsoRenderer;
        [SerializeField] private Renderer leftArmRenderer;
        [SerializeField] private Renderer rightArmRenderer;
        [SerializeField] private Renderer leftLegRenderer;
        [SerializeField] private Renderer rightLegRenderer;

        private readonly RangColor[] zoneColors = new RangColor[ZoneCount];
        private readonly string[] zoneOwners = new string[ZoneCount];
        private Renderer[] renderersByZone;
        private MaterialPropertyBlock propertyBlock;

        /// <summary>Raised whenever a zone is painted or repainted.</summary>
        public event Action<ZonePaintEvent> OnZonePainted;

        public string CharacterId => characterId;

        private void Awake()
        {
            EnsureInitialized();
            ApplyAllZoneVisuals();
        }

        /// <summary>
        /// Returns the current colour assigned to the given zone.
        /// </summary>
        public RangColor GetZoneColor(BodyZone zone)
        {
            return zoneColors[(int)zone];
        }

        /// <summary>
        /// Returns the owner id of the last thrower who painted the given zone.
        /// </summary>
        public string GetZoneOwner(BodyZone zone)
        {
            return zoneOwners[(int)zone] ?? string.Empty;
        }

        /// <summary>
        /// Maps a character-local hit point (feet at y = 0, facing +Z) to one of the six body zones.
        /// </summary>
        public static BodyZone SelectZone(Vector3 localHitPoint)
        {
            if (localHitPoint.y >= HeadThresholdY)
            {
                return BodyZone.Head;
            }

            if (localHitPoint.y < LegThresholdY)
            {
                return localHitPoint.x < 0f ? BodyZone.LeftLeg : BodyZone.RightLeg;
            }

            if (localHitPoint.x < -ArmThresholdX)
            {
                return BodyZone.LeftArm;
            }

            if (localHitPoint.x > ArmThresholdX)
            {
                return BodyZone.RightArm;
            }

            return BodyZone.Torso;
        }

        /// <summary>
        /// Selects a body zone from a world-space hit point and paints it.
        /// </summary>
        public BodyZone PaintAtWorldPoint(Vector3 worldHitPoint, RangColor color, string ownerId)
        {
            Vector3 localHit = transform.InverseTransformPoint(worldHitPoint);
            BodyZone zone = SelectZone(localHit);
            PaintZone(zone, color, ownerId);
            return zone;
        }

        /// <inheritdoc />
        public void ApplyPigment(Vector3 worldHitPoint, float dustAmount, RangColor color, string ownerId)
        {
            PaintAtWorldPoint(worldHitPoint, color, ownerId);
        }

        /// <inheritdoc />
        public bool ApplyWet(float amount)
        {
            // Water does not wash colour off and does not wake characters.
            return false;
        }

        /// <summary>
        /// Paints the specified body zone with the given colour and owner, raising <see cref="OnZonePainted"/>.
        /// </summary>
        public void PaintZone(BodyZone zone, RangColor color, string ownerId)
        {
            EnsureInitialized();

            int index = (int)zone;
            RangColor previousColor = zoneColors[index];
            string previousOwner = zoneOwners[index] ?? string.Empty;
            bool wasRepaint = previousColor != RangColor.None;

            zoneColors[index] = color;
            zoneOwners[index] = ownerId ?? string.Empty;

            ApplyZoneVisual(index, color);

            OnZonePainted?.Invoke(new ZonePaintEvent(
                zone,
                color,
                previousColor,
                zoneOwners[index],
                previousOwner,
                wasRepaint));
        }

        /// <summary>
        /// Resets all six body zones back to white with no owner.
        /// </summary>
        public void ResetAllZones()
        {
            EnsureInitialized();

            for (int i = 0; i < ZoneCount; i++)
            {
                zoneColors[i] = RangColor.None;
                zoneOwners[i] = string.Empty;
            }

            ApplyAllZoneVisuals();
        }

        /// <summary>
        /// Assigns the six kurta shell renderers in code (useful for scene setup and editor tools).
        /// </summary>
        public void SetZoneRenderers(
            Renderer head,
            Renderer torso,
            Renderer leftArm,
            Renderer rightArm,
            Renderer leftLeg,
            Renderer rightLeg)
        {
            headRenderer = head;
            torsoRenderer = torso;
            leftArmRenderer = leftArm;
            rightArmRenderer = rightArm;
            leftLegRenderer = leftLeg;
            rightLegRenderer = rightLeg;
            renderersByZone = null;
            EnsureInitialized();
            ApplyAllZoneVisuals();
        }

        private void EnsureInitialized()
        {
            if (propertyBlock == null)
            {
                propertyBlock = new MaterialPropertyBlock();
            }

            if (renderersByZone == null)
            {
                renderersByZone = new[]
                {
                    headRenderer,
                    torsoRenderer,
                    leftArmRenderer,
                    rightArmRenderer,
                    leftLegRenderer,
                    rightLegRenderer
                };
            }
        }

        private void ApplyAllZoneVisuals()
        {
            for (int i = 0; i < ZoneCount; i++)
            {
                ApplyZoneVisual(i, zoneColors[i]);
            }
        }

        private void ApplyZoneVisual(int index, RangColor color)
        {
            if (renderersByZone == null || index < 0 || index >= renderersByZone.Length)
            {
                return;
            }

            Renderer targetRenderer = renderersByZone[index];
            if (targetRenderer == null)
            {
                return;
            }

            UnityEngine.Color unityColor = RangColorPalette.ToUnityColor(color);
            targetRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorProperty, unityColor);
            propertyBlock.SetColor(LegacyColorProperty, unityColor);
            targetRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
