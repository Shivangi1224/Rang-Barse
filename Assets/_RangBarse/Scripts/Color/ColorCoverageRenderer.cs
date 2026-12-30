using System;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Renders accumulating Holi colour coverage across all 6 character body regions
    /// (<c>Head</c>, <c>Torso</c>, <c>LeftArm</c>, <c>RightArm</c>, <c>LeftLeg</c>, <c>RightLeg</c>)
    /// using <see cref="MaterialPropertyBlock"/> (zero material allocations, zero <c>Shader.Find</c>).
    /// Permanent colour remains visible for the entire match; Snow Foam applies a temporary
    /// white-frost overlay that fades back to the underlying permanent colour.
    /// </summary>
    public class ColorCoverageRenderer : MonoBehaviour
    {
        private const int ZoneCount = 6;
        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorProperty = Shader.PropertyToID("_Color");
        private static readonly int SmoothnessProperty = Shader.PropertyToID("_Smoothness");
        private static readonly int CoverageProperty = Shader.PropertyToID("_ColorCoverage");
        private static readonly UnityEngine.Color FoamTint = new UnityEngine.Color(0.96f, 0.99f, 1.0f, 1f);

        [SerializeField] private ColorBody colorBody;
        [SerializeField] private Renderer headRenderer;
        [SerializeField] private Renderer torsoRenderer;
        [SerializeField] private Renderer leftArmRenderer;
        [SerializeField] private Renderer rightArmRenderer;
        [SerializeField] private Renderer leftLegRenderer;
        [SerializeField] private Renderer rightLegRenderer;

        private readonly RangColor[] permanentColors = new RangColor[ZoneCount];
        private readonly float[] zoneCoverage = new float[ZoneCount];
        private readonly float[] foamTimers = new float[ZoneCount];
        private readonly float[] foamDurations = new float[ZoneCount];

        private Renderer[] zoneRenderers;
        private MaterialPropertyBlock propertyBlock;
        private int activeFoamCount;

        private void Awake()
        {
            EnsureInitialized();
        }

        /// <summary>Wires the <see cref="ColorBody"/> and six region renderers in code.</summary>
        public void Configure(
            ColorBody body,
            Renderer head,
            Renderer torso,
            Renderer leftArm,
            Renderer rightArm,
            Renderer leftLeg,
            Renderer rightLeg)
        {
            colorBody = body;
            headRenderer = head;
            torsoRenderer = torso;
            leftArmRenderer = leftArm;
            rightArmRenderer = rightArm;
            leftLegRenderer = leftLeg;
            rightLegRenderer = rightLeg;
            zoneRenderers = null;
            EnsureInitialized();
            RefreshAllZones();
        }

        /// <summary>Returns the current visual coverage (0..1) on the specified body region.</summary>
        public float GetZoneCoverage(BodyZone zone)
        {
            return zoneCoverage[(int)zone];
        }

        /// <summary>Returns true if temporary Snow Foam is currently visible on the specified region.</summary>
        public bool HasActiveFoam(BodyZone zone)
        {
            return foamTimers[(int)zone] > 0f;
        }

        /// <summary>Returns how many of the 6 body zones have permanent colour applied.</summary>
        public int CountCoveredZones()
        {
            int count = 0;
            for (int i = 0; i < ZoneCount; i++)
            {
                if (zoneCoverage[i] > 0.01f && permanentColors[i] != RangColor.None)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>Applies permanent colour (or temporary foam overlay) to the specified region.</summary>
        public void ApplyCoverage(
            BodyZone zone,
            RangColor color,
            float coverageDelta,
            string attackerId,
            bool isTemporaryFoam,
            float foamDurationSeconds)
        {
            EnsureInitialized();
            int index = (int)zone;

            if (isTemporaryFoam && foamDurationSeconds > 0f)
            {
                if (foamTimers[index] <= 0f)
                {
                    activeFoamCount++;
                }
                foamTimers[index] = Mathf.Max(foamTimers[index], foamDurationSeconds);
                foamDurations[index] = Mathf.Max(foamDurations[index], foamDurationSeconds);
                zoneCoverage[index] = Mathf.Clamp01(zoneCoverage[index] + Mathf.Max(0.08f, coverageDelta * 0.45f));
                if (color != RangColor.None && permanentColors[index] == RangColor.None)
                {
                    permanentColors[index] = color;
                    if (colorBody != null)
                    {
                        colorBody.PaintZone(zone, color, attackerId);
                    }
                }
                ApplyZoneVisual(index);
                return;
            }

            if (color != RangColor.None)
            {
                permanentColors[index] = color;
                zoneCoverage[index] = Mathf.Clamp01(zoneCoverage[index] + Mathf.Max(0.22f, coverageDelta));
                if (colorBody != null)
                {
                    colorBody.PaintZone(zone, color, attackerId);
                }
                ApplyZoneVisual(index);
            }
        }

        /// <summary>Resets all 6 zones back to clean white kurta with zero foam or coverage.</summary>
        public void ResetAllCoverage()
        {
            EnsureInitialized();
            activeFoamCount = 0;
            for (int i = 0; i < ZoneCount; i++)
            {
                permanentColors[i] = RangColor.None;
                zoneCoverage[i] = 0f;
                foamTimers[i] = 0f;
                foamDurations[i] = 0f;
            }

            if (colorBody != null)
            {
                colorBody.ResetAllZones();
            }

            RefreshAllZones();
        }

        private void Update()
        {
            if (activeFoamCount <= 0)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            for (int i = 0; i < ZoneCount; i++)
            {
                if (foamTimers[i] <= 0f)
                {
                    continue;
                }

                foamTimers[i] -= dt;
                if (foamTimers[i] <= 0f)
                {
                    foamTimers[i] = 0f;
                    foamDurations[i] = 0f;
                    activeFoamCount = Mathf.Max(0, activeFoamCount - 1);
                }

                ApplyZoneVisual(i);
            }
        }

        private void EnsureInitialized()
        {
            if (propertyBlock == null)
            {
                propertyBlock = new MaterialPropertyBlock();
            }

            if (colorBody == null)
            {
                colorBody = GetComponent<ColorBody>();
            }

            if (zoneRenderers == null)
            {
                zoneRenderers = new[]
                {
                    headRenderer,
                    torsoRenderer,
                    leftArmRenderer,
                    rightArmRenderer,
                    leftLegRenderer,
                    rightLegRenderer
                };

                // Fallback discovery by zone object name if not explicitly assigned.
                if (AreAllNull(zoneRenderers))
                {
                    DiscoverZoneRenderers();
                }
            }
        }

        private void DiscoverZoneRenderers()
        {
            Renderer[] all = GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < all.Length; i++)
            {
                Renderer r = all[i];
                if (r == null) continue;
                string n = r.name;
                if (zoneRenderers[(int)BodyZone.Head] == null && n.IndexOf("Zone_Head", StringComparison.OrdinalIgnoreCase) >= 0)
                    zoneRenderers[(int)BodyZone.Head] = r;
                else if (zoneRenderers[(int)BodyZone.Torso] == null && n.IndexOf("Zone_Torso", StringComparison.OrdinalIgnoreCase) >= 0)
                    zoneRenderers[(int)BodyZone.Torso] = r;
                else if (zoneRenderers[(int)BodyZone.LeftArm] == null && n.IndexOf("Zone_LeftArm", StringComparison.OrdinalIgnoreCase) >= 0)
                    zoneRenderers[(int)BodyZone.LeftArm] = r;
                else if (zoneRenderers[(int)BodyZone.RightArm] == null && n.IndexOf("Zone_RightArm", StringComparison.OrdinalIgnoreCase) >= 0)
                    zoneRenderers[(int)BodyZone.RightArm] = r;
                else if (zoneRenderers[(int)BodyZone.LeftLeg] == null && n.IndexOf("Zone_LeftLeg", StringComparison.OrdinalIgnoreCase) >= 0)
                    zoneRenderers[(int)BodyZone.LeftLeg] = r;
                else if (zoneRenderers[(int)BodyZone.RightLeg] == null && n.IndexOf("Zone_RightLeg", StringComparison.OrdinalIgnoreCase) >= 0)
                    zoneRenderers[(int)BodyZone.RightLeg] = r;
            }
        }

        private static bool AreAllNull(Renderer[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != null) return false;
            }
            return true;
        }

        private void RefreshAllZones()
        {
            for (int i = 0; i < ZoneCount; i++)
            {
                ApplyZoneVisual(i);
            }
        }

        private void ApplyZoneVisual(int index)
        {
            if (zoneRenderers == null || index < 0 || index >= zoneRenderers.Length)
            {
                return;
            }

            Renderer r = zoneRenderers[index];
            if (r == null)
            {
                return;
            }

            UnityEngine.Color baseWhite = RangColorPalette.ToUnityColor(RangColor.None);
            UnityEngine.Color pigment = RangColorPalette.ToUnityColor(permanentColors[index]);
            float cov = Mathf.Clamp01(zoneCoverage[index]);
            UnityEngine.Color finalColor = UnityEngine.Color.Lerp(baseWhite, pigment, Mathf.Lerp(0.35f, 1.0f, cov) * (permanentColors[index] == RangColor.None ? 0f : 1f));

            float foamBlend = 0f;
            if (foamTimers[index] > 0f && foamDurations[index] > 0.01f)
            {
                foamBlend = Mathf.Clamp01(foamTimers[index] / foamDurations[index]) * 0.72f;
                finalColor = UnityEngine.Color.Lerp(finalColor, FoamTint, foamBlend);
            }

            r.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorProperty, finalColor);
            propertyBlock.SetColor(LegacyColorProperty, finalColor);
            propertyBlock.SetFloat(SmoothnessProperty, foamBlend > 0.05f ? 0.55f : Mathf.Lerp(0.18f, 0.04f, cov));
            propertyBlock.SetFloat(CoverageProperty, cov);
            r.SetPropertyBlock(propertyBlock);
        }
    }
}
