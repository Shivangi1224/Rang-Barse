using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Hand-placed ordered node in a drip chain guiding a falling <see cref="Drip"/>
    /// downward across surfaces to the ground.
    /// </summary>
    public class DripAnchor : MonoBehaviour
    {
        [SerializeField] private List<DripAnchor> nextAnchors = new List<DripAnchor>();
        [SerializeField] private PigmentLayer surface;
        [SerializeField] private bool isGroundTerminal;

        public IReadOnlyList<DripAnchor> NextAnchors => nextAnchors;
        public PigmentLayer Surface => surface;
        public bool IsGroundTerminal => isGroundTerminal;

        /// <summary>
        /// Builds the ordered chain of anchors starting with this anchor down to a terminal.
        /// Guards against cycles and avoids allocating when the caller reuses <paramref name="destination"/>.
        /// </summary>
        public void BuildChain(List<DripAnchor> destination, int preferredBranchIndex = 0)
        {
            destination.Clear();
            DripAnchor current = this;

            while (current != null && !destination.Contains(current))
            {
                destination.Add(current);

                if (current.isGroundTerminal || current.nextAnchors == null || current.nextAnchors.Count == 0)
                {
                    break;
                }

                int index = Mathf.Clamp(preferredBranchIndex, 0, current.nextAnchors.Count - 1);
                DripAnchor next = current.nextAnchors[index];

                if (next == null)
                {
                    // Fallback to first non-null downstream anchor if preferred branch is empty.
                    for (int i = 0; i < current.nextAnchors.Count; i++)
                    {
                        if (current.nextAnchors[i] != null)
                        {
                            next = current.nextAnchors[i];
                            break;
                        }
                    }
                }

                current = next;
            }
        }

        /// <summary>
        /// Configures this anchor's links and optional surface reference.
        /// </summary>
        public void Configure(PigmentLayer ownerSurface, bool groundTerminal, params DripAnchor[] downstream)
        {
            surface = ownerSurface;
            isGroundTerminal = groundTerminal;
            nextAnchors.Clear();
            if (downstream != null)
            {
                for (int i = 0; i < downstream.Length; i++)
                {
                    if (downstream[i] != null)
                    {
                        nextAnchors.Add(downstream[i]);
                    }
                }
            }
        }

        private void OnDrawGizmos()
        {
            DrawAnchorGizmos(false);
        }

        private void OnDrawGizmosSelected()
        {
            DrawAnchorGizmos(true);
        }

        private void DrawAnchorGizmos(bool selected)
        {
            UnityEngine.Color nodeColor;
            if (isGroundTerminal)
            {
                nodeColor = new UnityEngine.Color(0.25f, 0.90f, 0.45f, 0.95f);
            }
            else if (surface != null)
            {
                nodeColor = new UnityEngine.Color(0.20f, 0.78f, 0.98f, 0.95f);
            }
            else
            {
                nodeColor = new UnityEngine.Color(0.98f, 0.72f, 0.18f, 0.95f);
            }

            Gizmos.color = nodeColor;
            Gizmos.DrawSphere(transform.position, selected ? 0.18f : 0.12f);

            if (nextAnchors == null)
            {
                return;
            }

            UnityEngine.Color lineColor = selected
                ? new UnityEngine.Color(1f, 0.92f, 0.35f, 1f)
                : new UnityEngine.Color(nodeColor.r, nodeColor.g, nodeColor.b, 0.85f);

            Gizmos.color = lineColor;
            for (int i = 0; i < nextAnchors.Count; i++)
            {
                DripAnchor next = nextAnchors[i];
                if (next == null)
                {
                    continue;
                }

                Vector3 start = transform.position;
                Vector3 end = next.transform.position;
                Gizmos.DrawLine(start, end);

                Vector3 dir = end - start;
                float len = dir.magnitude;
                if (len > 0.25f)
                {
                    Vector3 arrowTip = Vector3.Lerp(start, end, 0.65f);
                    Vector3 norm = dir / len;
                    Vector3 side = Vector3.Cross(norm, Vector3.forward);
                    if (side.sqrMagnitude < 0.001f)
                    {
                        side = Vector3.Cross(norm, Vector3.right);
                    }
                    side.Normalize();
                    Gizmos.DrawLine(arrowTip, arrowTip - norm * 0.22f + side * 0.12f);
                    Gizmos.DrawLine(arrowTip, arrowTip - norm * 0.22f - side * 0.12f);
                }
            }
        }
    }
}
