using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Draws a soft, readable URP ground boundary ring around a Secret Colour War safe zone.
    /// Automatically dims/hides while Safe Zone Lockdown is active.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class SafeZoneBoundaryVisual : MonoBehaviour
    {
        [SerializeField] private SafeZoneManager safeZoneManager;
        [SerializeField] private float radius = 3.2f;
        [SerializeField] private int segments = 32;
        [SerializeField] private UnityEngine.Color activeColor = new UnityEngine.Color(0.20f, 0.78f, 0.45f, 0.85f);
        [SerializeField] private UnityEngine.Color lockdownColor = new UnityEngine.Color(0.92f, 0.28f, 0.36f, 0.35f);

        private LineRenderer lineRenderer;

        /// <summary>Configures radius, material, and safe-zone manager binding.</summary>
        public void Configure(SafeZoneManager manager, float zoneRadius, Material urpMat)
        {
            safeZoneManager = manager;
            radius = Mathf.Max(0.8f, zoneRadius);
            EnsureLine(urpMat);
            RebuildRing();
        }

        private void Awake()
        {
            EnsureLine(null);
            RebuildRing();
        }

        private void Update()
        {
            if (lineRenderer == null)
            {
                return;
            }

            bool lockdown = safeZoneManager != null && safeZoneManager.IsLockdownActive;
            UnityEngine.Color c = lockdown ? lockdownColor : activeColor;
            lineRenderer.startColor = c;
            lineRenderer.endColor = c;
        }

        private void EnsureLine(Material urpMat)
        {
            if (lineRenderer == null)
            {
                lineRenderer = GetComponent<LineRenderer>();
            }
            lineRenderer.useWorldSpace = false;
            lineRenderer.loop = true;
            lineRenderer.startWidth = 0.10f;
            lineRenderer.endWidth = 0.10f;
            lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lineRenderer.receiveShadows = false;
            if (urpMat != null)
            {
                lineRenderer.sharedMaterial = urpMat;
            }
        }

        private void RebuildRing()
        {
            if (lineRenderer == null)
            {
                return;
            }

            int count = Mathf.Max(12, segments);
            lineRenderer.positionCount = count;
            for (int i = 0; i < count; i++)
            {
                float angle = (i / (float)count) * Mathf.PI * 2f;
                lineRenderer.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0.06f, Mathf.Sin(angle) * radius));
            }
        }
    }
}
