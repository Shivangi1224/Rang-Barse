using RangBarse.Color;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Interactable festival prop (e.g., Thandai Cup / Gulal Bowl) for THE SABOTEUR mission card.
    /// Players coat the prop with gulal; when the target interacts/enters trigger range, it
    /// submits a trap-triggered tag evaluation to <see cref="MissionDirector"/>.
    /// </summary>
    public class SaboteurProp : MonoBehaviour
    {
        [SerializeField] private MissionDirector missionDirector;
        [SerializeField] private float interactRadius = 2.0f;
        [SerializeField] private float triggerRadius = 1.4f;

        private bool isCoated;
        private string coaterId = string.Empty;
        private Renderer propRenderer;
        private MaterialPropertyBlock propBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        public bool IsCoated => isCoated;
        public string CoaterId => coaterId;

        /// <summary>Wires the mission director and visual renderer.</summary>
        public void Configure(MissionDirector director, Renderer targetRenderer)
        {
            missionDirector = director;
            propRenderer = targetRenderer;
            ApplyVisual();
        }

        /// <summary>Coats this prop with gulal prepared by <paramref name="participantId"/>.</summary>
        public bool CoatProp(string participantId, Vector3 actorPosition)
        {
            if (isCoated || string.IsNullOrEmpty(participantId))
            {
                return false;
            }

            if ((actorPosition - transform.position).sqrMagnitude > interactRadius * interactRadius)
            {
                return false;
            }

            isCoated = true;
            coaterId = participantId;
            ApplyVisual();
            return true;
        }

        /// <summary>Attempts to trigger the coated prop when <paramref name="victimId"/> interacts nearby.</summary>
        public TagOutcome TryTrigger(string victimId, Vector3 victimPosition)
        {
            if (!isCoated || string.IsNullOrEmpty(victimId) || victimId == coaterId)
            {
                return TagOutcome.Ignored;
            }

            if ((victimPosition - transform.position).sqrMagnitude > triggerRadius * triggerRadius)
            {
                return TagOutcome.Ignored;
            }

            string owner = coaterId;
            ResetProp();

            if (missionDirector == null)
            {
                return TagOutcome.Ignored;
            }

            return missionDirector.ProcessTagAttempt(
                owner,
                victimId,
                victimPosition,
                BodyZone.Torso,
                ToolType.Pouch,
                isFromBehind: false,
                travelMetres: 1.0f,
                isTrapTriggered: true);
        }

        /// <summary>Clears any gulal coating from this prop (rematch reset).</summary>
        public void ResetProp()
        {
            isCoated = false;
            coaterId = string.Empty;
            ApplyVisual();
        }

        private void ApplyVisual()
        {
            if (propRenderer == null)
            {
                return;
            }

            if (propBlock == null)
            {
                propBlock = new MaterialPropertyBlock();
            }

            UnityEngine.Color tint = isCoated
                ? new UnityEngine.Color(0.95f, 0.25f, 0.65f, 1f)
                : new UnityEngine.Color(0.88f, 0.72f, 0.42f, 1f);
            propRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(BaseColorId, tint);
            propRenderer.SetPropertyBlock(propBlock);
        }
    }
}
