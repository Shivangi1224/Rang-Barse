using System;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Renders accumulating multi-colour Holi pigment coverage across all 6 character body regions
    /// (<c>Head</c>, <c>Torso</c>, <c>LeftArm</c>, <c>RightArm</c>, <c>LeftLeg</c>, <c>RightLeg</c>)
    /// and any attached <see cref="SkinnedMeshRenderer"/> using <see cref="MaterialPropertyBlock"/>.
    /// Drives up to 4 simultaneous object-space pigment splats on <c>RangBarse/HoliCharacterCoverage</c>
    /// so multiple colours coexist over original fabric detail and follow character animation.
    /// </summary>
    public class ColorCoverageRenderer : MonoBehaviour
    {
        private const int ZoneCount = 6;
        private const int MaxSplats = 4;

        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorProperty = Shader.PropertyToID("_Color");
        private static readonly int SmoothnessProperty = Shader.PropertyToID("_Smoothness");
        private static readonly int CoverageProperty = Shader.PropertyToID("_ColorCoverage");
        private static readonly int FoamAmountProperty = Shader.PropertyToID("_FoamAmount");
        private static readonly int SplatRadiiProperty = Shader.PropertyToID("_SplatRadii");
        private static readonly int[] PigmentColorProps =
        {
            Shader.PropertyToID("_PigmentColor0"),
            Shader.PropertyToID("_PigmentColor1"),
            Shader.PropertyToID("_PigmentColor2"),
            Shader.PropertyToID("_PigmentColor3")
        };
        private static readonly int[] SplatCenterProps =
        {
            Shader.PropertyToID("_SplatCenter0"),
            Shader.PropertyToID("_SplatCenter1"),
            Shader.PropertyToID("_SplatCenter2"),
            Shader.PropertyToID("_SplatCenter3")
        };

        private static readonly UnityEngine.Color FoamTint = new UnityEngine.Color(0.96f, 0.99f, 1.0f, 1f);

        [SerializeField] private ColorBody colorBody;
        [SerializeField] private Renderer headRenderer;
        [SerializeField] private Renderer torsoRenderer;
        [SerializeField] private Renderer leftArmRenderer;
        [SerializeField] private Renderer rightArmRenderer;
        [SerializeField] private Renderer leftLegRenderer;
        [SerializeField] private Renderer rightLegRenderer;
        [SerializeField] private SkinnedMeshRenderer[] skinnedMeshes;

        private readonly RangColor[] permanentColors = new RangColor[ZoneCount];
        private readonly float[] zoneCoverage = new float[ZoneCount];
        private readonly float[] foamTimers = new float[ZoneCount];
        private readonly float[] foamDurations = new float[ZoneCount];

        // Ring buffer of 4 simultaneous object-space splats for multi-pigment shader rendering.
        private readonly Vector4[] splatCenters = new Vector4[MaxSplats];
        private readonly UnityEngine.Color[] splatColors = new UnityEngine.Color[MaxSplats];
        private readonly float[] splatRadii = new float[MaxSplats];
        private int nextSplatSlot;
        private int activeSplatCount;

        private Renderer[] zoneRenderers;
        private MaterialPropertyBlock propertyBlock;
        private int activeFoamCount;

        public int ActiveSplatCount => activeSplatCount;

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

        /// <summary>Refreshes cached <see cref="SkinnedMeshRenderer"/> references after a runtime rig swap.</summary>
        public void RefreshSkinnedMeshes()
        {
            skinnedMeshes = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            ApplySkinnedMeshSplats();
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
            ApplyCoverageAtLocalPoint(zone, EstimateZoneLocalCenter(zone), color, coverageDelta, attackerId, isTemporaryFoam, foamDurationSeconds);
        }

        /// <summary>
        /// Applies multi-pigment coverage at a specific object-space impact position so
        /// multiple pigment colours coexist on the same character mesh and follow animation.
        /// </summary>
        public void ApplyCoverageAtLocalPoint(
            BodyZone zone,
            Vector3 localHitPoint,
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
                ApplySkinnedMeshSplats();
                return;
            }

            if (color != RangColor.None)
            {
                permanentColors[index] = color;
                zoneCoverage[index] = Mathf.Clamp01(zoneCoverage[index] + Mathf.Max(0.22f, coverageDelta));
                RecordMultiPigmentSplat(localHitPoint, RangColorPalette.ToUnityColor(color), Mathf.Lerp(0.24f, 0.48f, Mathf.Clamp01(coverageDelta)));

                if (colorBody != null)
                {
                    colorBody.PaintZone(zone, color, attackerId);
                }

                ApplyZoneVisual(index);
                ApplySkinnedMeshSplats();
            }
        }

        /// <summary>Resets all 6 zones and multi-pigment splat buffers back to clean base clothing.</summary>
        public void ResetAllCoverage()
        {
            EnsureInitialized();
            activeFoamCount = 0;
            activeSplatCount = 0;
            nextSplatSlot = 0;

            for (int i = 0; i < ZoneCount; i++)
            {
                permanentColors[i] = RangColor.None;
                zoneCoverage[i] = 0f;
                foamTimers[i] = 0f;
                foamDurations[i] = 0f;
            }

            for (int s = 0; s < MaxSplats; s++)
            {
                splatCenters[s] = Vector4.zero;
                splatColors[s] = UnityEngine.Color.white;
                splatRadii[s] = 0f;
            }

            if (colorBody != null)
            {
                colorBody.ResetAllZones();
            }

            RefreshAllZones();
            ApplySkinnedMeshSplats();
        }

        private void RecordMultiPigmentSplat(Vector3 localPos, UnityEngine.Color color, float radius)
        {
            splatCenters[nextSplatSlot] = new Vector4(localPos.x, localPos.y, localPos.z, 1f);
            splatColors[nextSplatSlot] = color;
            splatRadii[nextSplatSlot] = Mathf.Clamp(radius, 0.14f, 0.65f);
            nextSplatSlot = (nextSplatSlot + 1) % MaxSplats;
            if (activeSplatCount < MaxSplats)
            {
                activeSplatCount++;
            }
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

            ApplySkinnedMeshSplats();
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

            if (skinnedMeshes == null || skinnedMeshes.Length == 0)
            {
                skinnedMeshes = GetComponentsInChildren<SkinnedMeshRenderer>(true);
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

        private static Vector3 EstimateZoneLocalCenter(BodyZone zone)
        {
            switch (zone)
            {
                case BodyZone.Head: return new Vector3(0f, 1.56f, 0f);
                case BodyZone.LeftArm: return new Vector3(-0.32f, 1.15f, 0f);
                case BodyZone.RightArm: return new Vector3(0.32f, 1.15f, 0f);
                case BodyZone.LeftLeg: return new Vector3(-0.12f, 0.45f, 0f);
                case BodyZone.RightLeg: return new Vector3(0.12f, 0.45f, 0f);
                default: return new Vector3(0f, 1.12f, 0.08f);
            }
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
            UnityEngine.Color finalColor = UnityEngine.Color.Lerp(baseWhite, pigment, Mathf.Lerp(0.35f, 0.92f, cov) * (permanentColors[index] == RangColor.None ? 0f : 1f));

            float foamBlend = 0f;
            if (foamTimers[index] > 0f && foamDurations[index] > 0.01f)
            {
                foamBlend = Mathf.Clamp01(foamTimers[index] / foamDurations[index]) * 0.72f;
                finalColor = UnityEngine.Color.Lerp(finalColor, FoamTint, foamBlend);
            }

            r.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorProperty, finalColor);
            propertyBlock.SetColor(LegacyColorProperty, finalColor);
            propertyBlock.SetFloat(SmoothnessProperty, foamBlend > 0.05f ? 0.55f : Mathf.Lerp(0.22f, 0.06f, cov));
            propertyBlock.SetFloat(CoverageProperty, cov);
            propertyBlock.SetFloat(FoamAmountProperty, foamBlend);
            r.SetPropertyBlock(propertyBlock);
        }

        private void ApplySkinnedMeshSplats()
        {
            if (skinnedMeshes == null || skinnedMeshes.Length == 0)
            {
                return;
            }

            float maxCov = 0f;
            float maxFoam = 0f;
            for (int i = 0; i < ZoneCount; i++)
            {
                if (zoneCoverage[i] > maxCov) maxCov = zoneCoverage[i];
                if (foamTimers[i] > 0f && foamDurations[i] > 0.01f)
                {
                    float f = Mathf.Clamp01(foamTimers[i] / foamDurations[i]);
                    if (f > maxFoam) maxFoam = f;
                }
            }

            Vector4 radii = new Vector4(splatRadii[0], splatRadii[1], splatRadii[2], splatRadii[3]);
            for (int i = 0; i < skinnedMeshes.Length; i++)
            {
                SkinnedMeshRenderer smr = skinnedMeshes[i];
                if (smr == null) continue;

                smr.GetPropertyBlock(propertyBlock);
                propertyBlock.SetFloat(CoverageProperty, maxCov);
                propertyBlock.SetFloat(FoamAmountProperty, maxFoam);
                propertyBlock.SetVector(SplatRadiiProperty, radii);
                for (int s = 0; s < MaxSplats; s++)
                {
                    Vector4 c = splatCenters[s];
                    if (c.w > 0.5f)
                    {
                        // Convert root-local hit coordinate into the exact SkinnedMeshRenderer object space.
                        Vector3 worldPt = transform.TransformPoint(new Vector3(c.x, c.y, c.z));
                        Vector3 smrLocal = smr.transform.InverseTransformPoint(worldPt);
                        c = new Vector4(smrLocal.x, smrLocal.y, smrLocal.z, c.w);
                    }
                    propertyBlock.SetVector(SplatCenterProps[s], c);
                    propertyBlock.SetColor(PigmentColorProps[s], splatColors[s]);
                }
                smr.SetPropertyBlock(propertyBlock);
            }
        }
    }
}
