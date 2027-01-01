using System;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Held-stream water tool (4 s tank) that continuously wets <see cref="IPigmentTarget"/>
    /// surfaces and direct-hits characters along the stream.
    /// </summary>
    public class PichkariTool : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private Material streamMaterial;
        [SerializeField] private string ownerId = "You";
        [SerializeField] private RangColor streamColor = RangColor.Magenta;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private Vector3 nozzleOffset = new Vector3(0.32f, 1.32f, 0.42f);

        private LineRenderer streamLine;
        private Material runtimeStreamMaterial;
        private float tankRemaining;
        private float splashTimer;
        private float paintTimer;
        private bool isToolActive;
        private bool isSpraying;
        private bool hasAimOverride;
        private Vector3 aimOverridePoint;

        /// <summary>Updates owner identity and stream colour (e.g. for cloned AI competitors).</summary>
        public void SetOwner(string id, RangColor color)
        {
            if (!string.IsNullOrEmpty(id)) ownerId = id;
            streamColor = color != RangColor.None ? color : RangColor.Magenta;
            if (streamLine != null)
            {
                UnityEngine.Color startTint = new UnityEngine.Color(0.42f, 0.90f, 1.0f, 0.92f);
                streamLine.startColor = startTint;
                streamLine.endColor = UnityEngine.Color.Lerp(startTint, RangColorPalette.ToUnityColor(streamColor), 0.35f);
            }
        }

        /// <summary>Sets a world-space aim override for AI bots; cleared with <see cref="ClearAimOverride"/>.</summary>
        public void SetAimOverride(Vector3 worldPoint)
        {
            hasAimOverride = true;
            aimOverridePoint = worldPoint;
        }

        /// <summary>Clears any AI aim override.</summary>
        public void ClearAimOverride()
        {
            hasAimOverride = false;
        }

        /// <summary>
        /// Fires the pichkari stream toward <paramref name="worldTargetPoint"/> for one step
        /// using the exact same tank and wetting logic as the player.
        /// </summary>
        public bool SprayAtPoint(Vector3 worldTargetPoint, float dt)
        {
            if (tuning == null || tankRemaining <= 0f)
            {
                StopSpray();
                return false;
            }

            isSpraying = true;
            tankRemaining = Mathf.Max(0f, tankRemaining - dt);
            OnTankChanged?.Invoke(tankRemaining, TankCapacity);

            if (splashTimer > 0f) splashTimer -= dt;
            if (paintTimer > 0f) paintTimer -= dt;

            Vector3 origin = transform.TransformPoint(nozzleOffset);
            Vector3 toTarget = worldTargetPoint - origin;
            Vector3 direction = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : transform.forward;
            float range = tuning.PichkariRange;
            Vector3 endPoint = origin + direction * range;

            if (Physics.SphereCast(origin, tuning.PichkariHitRadius, direction, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                if (!hit.collider.transform.IsChildOf(transform))
                {
                    endPoint = hit.point;
                    HandleHit(hit, dt);
                }
            }

            UpdateStreamVisual(origin, endPoint);
            return true;
        }

        /// <summary>Stops spraying (for AI bots or switching away).</summary>
        public void StopSpraying()
        {
            StopSpray();
        }

        /// <summary>Raised when tank level changes (currentSeconds, maxSeconds).</summary>
        public event Action<float, float> OnTankChanged;

        public float TankRemaining => tankRemaining;
        public float TankCapacity => tuning != null ? tuning.PichkariTankSeconds : 4.0f;
        public float TankNormalized => TankCapacity > 0.001f ? Mathf.Clamp01(tankRemaining / TankCapacity) : 0f;
        public bool IsSpraying => isSpraying;
        public bool IsToolActive => isToolActive;

        private void Awake()
        {
            tankRemaining = TankCapacity;
            CreateStreamVisual();
        }

        private void OnDestroy()
        {
            if (runtimeStreamMaterial != null)
            {
                Destroy(runtimeStreamMaterial);
            }
        }

        /// <summary>Enables or disables firing for this tool slot.</summary>
        public void SetToolActive(bool active)
        {
            isToolActive = active;
            if (!active)
            {
                StopSpray();
            }
        }

        /// <summary>Adds water seconds to the tank, clamped to capacity.</summary>
        public void Refill(float seconds)
        {
            if (seconds <= 0f)
            {
                return;
            }

            float prev = tankRemaining;
            tankRemaining = Mathf.Min(TankCapacity, tankRemaining + seconds);
            if (Mathf.Abs(tankRemaining - prev) > 0.0001f)
            {
                OnTankChanged?.Invoke(tankRemaining, TankCapacity);
            }
        }

        /// <summary>Instantly fills the tank to capacity.</summary>
        public void RefillFull()
        {
            tankRemaining = TankCapacity;
            OnTankChanged?.Invoke(tankRemaining, TankCapacity);
        }

        private void Update()
        {
            if (tuning == null || inputReader == null || !isToolActive)
            {
                StopSpray();
                return;
            }

            bool wantsSpray = inputReader.IsThrowHeld && tankRemaining > 0f;
            if (!wantsSpray)
            {
                StopSpray();
                return;
            }

            float dt = Time.deltaTime;
            isSpraying = true;
            tankRemaining = Mathf.Max(0f, tankRemaining - dt);
            OnTankChanged?.Invoke(tankRemaining, TankCapacity);

            if (splashTimer > 0f)
            {
                splashTimer -= dt;
            }

            if (paintTimer > 0f)
            {
                paintTimer -= dt;
            }

            Vector3 origin = transform.TransformPoint(nozzleOffset);
            Vector3 direction = ResolveStreamDirection(origin);
            float range = tuning.PichkariRange;
            float hitRadius = tuning.PichkariHitRadius;

            Vector3 endPoint = origin + direction * range;
            if (Physics.SphereCast(
                origin,
                hitRadius,
                direction,
                out RaycastHit hit,
                range,
                hitMask,
                QueryTriggerInteraction.Ignore))
            {
                if (!hit.collider.transform.IsChildOf(transform))
                {
                    endPoint = hit.point;
                    HandleHit(hit, dt);
                }
            }

            UpdateStreamVisual(origin, endPoint);
        }

        private Vector3 ResolveStreamDirection(Vector3 origin)
        {
            if (hasAimOverride)
            {
                Vector3 overrideVec = aimOverridePoint - origin;
                return overrideVec.sqrMagnitude > 0.0001f ? overrideVec.normalized : transform.forward.normalized;
            }

            if (cameraTransform == null)
            {
                return transform.forward.normalized;
            }

            Vector3 camOrigin = cameraTransform.position;
            Vector3 camForward = cameraTransform.forward;
            Vector3 aimPoint = camOrigin + camForward * tuning.PichkariRange;

            if (Physics.Raycast(camOrigin, camForward, out RaycastHit hit, tuning.PichkariRange, hitMask, QueryTriggerInteraction.Ignore))
            {
                if (!hit.collider.transform.IsChildOf(transform))
                {
                    aimPoint = hit.point;
                }
            }

            Vector3 toTarget = aimPoint - origin;
            return toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : camForward;
        }

        private void HandleHit(RaycastHit hit, float dt)
        {
            ColorBody body = hit.collider.GetComponentInParent<ColorBody>();
            if (body != null && paintTimer <= 0f)
            {
                if (ColorHitResolver.ActiveInstance != null)
                {
                    ColorHitResolver.ActiveInstance.ResolveHit(new ColorHitRequest(
                        ownerId,
                        streamColor,
                        body,
                        hit.point,
                        "pichkari_stream",
                        WeaponSaturationTable.ForTool(ToolType.Pichkari)));
                }
                else
                {
                    body.ApplyPigment(hit.point, 0f, streamColor, ownerId);
                }
                paintTimer = tuning.PichkariCharacterPaintInterval;
            }

            if (puffPool != null && splashTimer <= 0f)
            {
                UnityEngine.Color splashColor = UnityEngine.Color.Lerp(
                    new UnityEngine.Color(0.35f, 0.85f, 0.98f, 1f),
                    RangColorPalette.ToUnityColor(streamColor),
                    0.35f);
                puffPool.Spawn(hit.point, splashColor, 0.52f);
                splashTimer = 0.09f;
            }
        }

        private void CreateStreamVisual()
        {
            GameObject lineObj = new GameObject("PichkariStream");
            lineObj.transform.SetParent(transform, false);
            streamLine = lineObj.AddComponent<LineRenderer>();

            if (streamMaterial != null)
            {
                streamLine.sharedMaterial = streamMaterial;
            }
            else
            {
                Debug.LogWarning("[PichkariTool] Missing streamMaterial asset; assign a URP Unlit material.", this);
                streamLine.enabled = false;
            }

            float width = tuning != null ? tuning.PichkariStreamWidth : 0.08f;
            streamLine.positionCount = 2;
            streamLine.startWidth = width;
            streamLine.endWidth = width * 0.55f;
            streamLine.useWorldSpace = true;
            streamLine.numCapVertices = 3;
            streamLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            UnityEngine.Color startTint = new UnityEngine.Color(0.42f, 0.90f, 1.0f, 0.92f);
            UnityEngine.Color endTint = UnityEngine.Color.Lerp(startTint, RangColorPalette.ToUnityColor(streamColor), 0.3f);
            streamLine.startColor = startTint;
            streamLine.endColor = endTint;
            streamLine.enabled = false;
        }

        private void UpdateStreamVisual(Vector3 start, Vector3 end)
        {
            if (streamLine == null)
            {
                return;
            }

            streamLine.enabled = true;
            streamLine.SetPosition(0, start);
            streamLine.SetPosition(1, end);
        }

        private void StopSpray()
        {
            isSpraying = false;
            if (streamLine != null && streamLine.enabled)
            {
                streamLine.enabled = false;
            }
        }
    }
}
