using System;
using System.Collections.Generic;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Pooled falling pigment drip that follows an ordered <see cref="DripAnchor"/> chain,
    /// draws a falling ribbon and trail, repaints surfaces it crosses, paints each
    /// <see cref="ColorBody"/> it touches at most once, and finishes with a ground splash.
    /// </summary>
    public class Drip : MonoBehaviour
    {
        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorProperty = Shader.PropertyToID("_Color");

        private const int MaxOverlapColliders = 16;
        private const float RibbonTailFraction = 0.15f;

        private readonly List<DripAnchor> chain = new List<DripAnchor>(8);
        private readonly List<Vector3> positions = new List<Vector3>(8);
        private readonly List<float> segmentDurations = new List<float>(8);
        private readonly HashSet<ColorBody> hitBodies = new HashSet<ColorBody>();
        private readonly Collider[] overlapBuffer = new Collider[MaxOverlapColliders];

        private Transform dropHead;
        private Renderer dropRenderer;
        private LineRenderer ribbon;
        private TrailRenderer trail;
        private MaterialPropertyBlock propertyBlock;
        private PuffPool puffPool;
        private DripTelegraphPool telegraphPool;
        private DripTelegraph activeTelegraph;
        private Action<Drip> returnToPool;

        private RangColor dripColor;
        private string ownerId;
        private float hitRadius;
        private float totalPathLength;
        private float totalDuration;
        private float elapsedTotal;
        private float segmentElapsed;
        private int currentSegmentIndex;
        private int surfacesCrossed;
        private LayerMask bodyHitMask;
        private bool isActive;

        /// <summary>Raised when a drip paints a <see cref="ColorBody"/> zone (once per body per drip).</summary>
        public event Action<Drip, ColorBody, BodyZone> OnBodyPainted;

        /// <summary>Raised when a drip finishes at the ground anchor.</summary>
        public event Action<Drip, Vector3> OnLanded;

        public RangColor Color => dripColor;
        public string OwnerId => ownerId ?? string.Empty;
        public float PathLength => totalPathLength;
        public int SurfacesCrossed => surfacesCrossed;
        public float TotalDuration => totalDuration;
        public bool IsActive => isActive;

        /// <summary>
        /// Allocates child ribbon, trail, and drop head visuals once when pooled.
        /// </summary>
        public void Initialize(
            Material sharedMaterial,
            Material trailMaterial,
            float ribbonWidth,
            PuffPool sharedPuffPool,
            DripTelegraphPool sharedTelegraphPool,
            Action<Drip> onComplete)
        {
            puffPool = sharedPuffPool;
            telegraphPool = sharedTelegraphPool;
            returnToPool = onComplete;
            propertyBlock = new MaterialPropertyBlock();

            GameObject headObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            headObj.name = "DripHead";
            headObj.transform.SetParent(transform, false);
            headObj.transform.localScale = new Vector3(0.24f, 0.34f, 0.24f);
            Collider headCol = headObj.GetComponent<Collider>();
            if (headCol != null)
            {
                Destroy(headCol);
            }
            dropHead = headObj.transform;
            dropRenderer = headObj.GetComponent<Renderer>();
            dropRenderer.sharedMaterial = sharedMaterial;
            dropRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            GameObject ribbonObj = new GameObject("DripRibbon");
            ribbonObj.transform.SetParent(transform, false);
            ribbon = ribbonObj.AddComponent<LineRenderer>();
            ribbon.sharedMaterial = trailMaterial;
            ribbon.positionCount = 2;
            ribbon.startWidth = ribbonWidth * 0.35f;
            ribbon.endWidth = ribbonWidth;
            ribbon.useWorldSpace = true;
            ribbon.numCapVertices = 3;
            ribbon.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            trail = headObj.AddComponent<TrailRenderer>();
            trail.sharedMaterial = trailMaterial;
            trail.time = 0.26f;
            trail.startWidth = ribbonWidth * 0.9f;
            trail.endWidth = 0.02f;
            trail.minVertexDistance = 0.06f;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.emitting = false;

            isActive = false;
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Launches the pooled drip along the ordered chain starting at <paramref name="source"/>.
        /// </summary>
        public void Launch(
            DripAnchor source,
            RangColor color,
            string throwerOwnerId,
            float floorHeight,
            float secondsPerFloor,
            float speedMultiplier,
            float minTelegraphLeadTime,
            float bodyRadius,
            float telegraphRadius,
            LayerMask hitMask)
        {
            if (source == null)
            {
                ReturnImmediately();
                return;
            }

            source.BuildChain(chain);
            if (chain.Count == 0)
            {
                ReturnImmediately();
                return;
            }

            positions.Clear();
            for (int i = 0; i < chain.Count; i++)
            {
                positions.Add(chain[i].transform.position);
            }

            surfacesCrossed = DripPath.CountSurfacesCrossed(chain);
            DripPath.ComputeTiming(
                positions,
                floorHeight,
                secondsPerFloor,
                speedMultiplier,
                minTelegraphLeadTime,
                segmentDurations,
                out totalPathLength,
                out totalDuration);

            dripColor = color;
            ownerId = throwerOwnerId ?? string.Empty;
            hitRadius = Mathf.Max(0.15f, bodyRadius);
            bodyHitMask = hitMask;
            elapsedTotal = 0f;
            segmentElapsed = 0f;
            currentSegmentIndex = 0;
            hitBodies.Clear();

            Vector3 startPos = positions[0];
            transform.position = startPos;
            dropHead.position = startPos;

            UnityEngine.Color unityColor = RangColorPalette.ToUnityColor(color);
            propertyBlock.SetColor(BaseColorProperty, unityColor);
            propertyBlock.SetColor(LegacyColorProperty, unityColor);
            dropRenderer.SetPropertyBlock(propertyBlock);

            ribbon.startColor = new UnityEngine.Color(unityColor.r, unityColor.g, unityColor.b, 0.2f);
            ribbon.endColor = unityColor;
            ribbon.SetPosition(0, startPos);
            ribbon.SetPosition(1, startPos);

            trail.startColor = new UnityEngine.Color(unityColor.r, unityColor.g, unityColor.b, 0.78f);
            trail.endColor = new UnityEngine.Color(unityColor.r, unityColor.g, unityColor.b, 0f);
            trail.Clear();

            if (telegraphPool != null && positions.Count >= 1)
            {
                Vector3 landingPos = positions[positions.Count - 1];
                activeTelegraph = telegraphPool.Show(landingPos, color, telegraphRadius, totalDuration);
            }
            else
            {
                activeTelegraph = null;
            }

            isActive = true;
            gameObject.SetActive(true);
            trail.emitting = true;

            if (positions.Count < 2)
            {
                FinishAt(startPos);
            }
        }

        private void Update()
        {
            if (!isActive)
            {
                return;
            }

            float dt = Time.deltaTime;
            elapsedTotal += dt;
            segmentElapsed += dt;

            if (activeTelegraph != null && totalDuration > 0.001f)
            {
                activeTelegraph.SetProgress(Mathf.Clamp01(elapsedTotal / totalDuration));
            }

            while (currentSegmentIndex < segmentDurations.Count && segmentElapsed >= Mathf.Max(0.01f, segmentDurations[currentSegmentIndex]))
            {
                segmentElapsed -= Mathf.Max(0.01f, segmentDurations[currentSegmentIndex]);
                currentSegmentIndex++;

                // Arrived at anchor index = currentSegmentIndex; repaint its surface if present.
                if (currentSegmentIndex < chain.Count)
                {
                    DripAnchor crossed = chain[currentSegmentIndex];
                    if (crossed != null && crossed.Surface != null)
                    {
                        crossed.Surface.ApplyDripColor(dripColor, ownerId);
                    }
                }
            }

            if (currentSegmentIndex >= segmentDurations.Count)
            {
                Vector3 landingPos = positions[positions.Count - 1];
                CheckBodyContacts(landingPos);
                FinishAt(landingPos);
                return;
            }

            float segDuration = Mathf.Max(0.01f, segmentDurations[currentSegmentIndex]);
            float t = Mathf.Clamp01(segmentElapsed / segDuration);
            Vector3 segStart = positions[currentSegmentIndex];
            Vector3 segEnd = positions[currentSegmentIndex + 1];
            Vector3 newPos = Vector3.Lerp(segStart, segEnd, t);

            transform.position = newPos;
            if (dropHead != null)
            {
                dropHead.position = newPos;
            }

            if (ribbon != null)
            {
                Vector3 ribbonTail = Vector3.Lerp(segStart, newPos, RibbonTailFraction);
                ribbon.SetPosition(0, ribbonTail);
                ribbon.SetPosition(1, newPos);
            }

            CheckBodyContacts(newPos);
        }

        private void CheckBodyContacts(Vector3 center)
        {
            int count = Physics.OverlapSphereNonAlloc(center, hitRadius, overlapBuffer, bodyHitMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider col = overlapBuffer[i];
                if (col == null)
                {
                    continue;
                }

                ColorBody body = col.GetComponentInParent<ColorBody>();
                if (body == null || !hitBodies.Add(body))
                {
                    continue;
                }

                BodyZone zone = body.PaintAtWorldPoint(center, dripColor, ownerId);
                OnBodyPainted?.Invoke(this, body, zone);
            }
        }

        private void FinishAt(Vector3 landingPosition)
        {
            if (activeTelegraph != null)
            {
                activeTelegraph.TriggerArrivalFade();
                activeTelegraph = null;
            }

            if (puffPool != null)
            {
                puffPool.Spawn(landingPosition + Vector3.up * 0.08f, RangColorPalette.ToUnityColor(dripColor), 1.35f);
            }

            trail.emitting = false;
            isActive = false;
            OnLanded?.Invoke(this, landingPosition);
            gameObject.SetActive(false);
            returnToPool?.Invoke(this);
        }

        private void ReturnImmediately()
        {
            if (activeTelegraph != null)
            {
                activeTelegraph.TriggerArrivalFade();
                activeTelegraph = null;
            }

            isActive = false;
            gameObject.SetActive(false);
            returnToPool?.Invoke(this);
        }
    }
}
