using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Renders a reusable parabolic arc preview for throwable water balloons and the slingshot.
    /// Allocates zero objects per frame.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class TrajectoryPreviewLine : MonoBehaviour
    {
        [SerializeField, Range(8, 40)] private int segmentCount = 22;
        [SerializeField] private float timeStepSeconds = 0.08f;
        [SerializeField] private float lineWidth = 0.055f;

        private LineRenderer lineRenderer;
        private Vector3[] points;

        private void Awake()
        {
            lineRenderer = GetComponent<LineRenderer>();
            lineRenderer.useWorldSpace = true;
            lineRenderer.startWidth = lineWidth;
            lineRenderer.endWidth = lineWidth * 0.35f;
            lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lineRenderer.receiveShadows = false;
            points = new Vector3[segmentCount];
            Hide();
        }

        /// <summary>Updates the preview arc from a launch origin and initial velocity.</summary>
        public void ShowArc(Vector3 startPosition, Vector3 initialVelocity, UnityEngine.Color tint)
        {
            if (lineRenderer == null || points == null)
            {
                return;
            }

            lineRenderer.enabled = true;
            lineRenderer.positionCount = segmentCount;
            lineRenderer.startColor = tint;
            lineRenderer.endColor = new UnityEngine.Color(tint.r, tint.g, tint.b, 0.1f);

            Vector3 gravity = Physics.gravity;
            for (int i = 0; i < segmentCount; i++)
            {
                float t = i * timeStepSeconds;
                points[i] = startPosition + initialVelocity * t + 0.5f * gravity * (t * t);
            }

            lineRenderer.SetPositions(points);
        }

        /// <summary>Hides the trajectory preview line.</summary>
        public void Hide()
        {
            if (lineRenderer != null)
            {
                lineRenderer.enabled = false;
            }
        }
    }
}
