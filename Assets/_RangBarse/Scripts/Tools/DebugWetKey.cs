using RangBarse.Color;
using RangBarse.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RangBarse.Tools
{
    /// <summary>
    /// Temporary debug helper that wets whatever <see cref="PigmentLayer"/> surface the camera
    /// is looking at when the debug key (<c>F</c> by default) is pressed.
    /// </summary>
    public class DebugWetKey : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Key wetKey = Key.F;
        [SerializeField] private float maxDistance = 45f;
        [SerializeField] private LayerMask surfaceMask = ~0;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard[wetKey].wasPressedThisFrame)
            {
                return;
            }

            if (cameraTransform == null)
            {
                Camera main = Camera.main;
                if (main == null)
                {
                    return;
                }
                cameraTransform = main.transform;
            }

            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, surfaceMask, QueryTriggerInteraction.Ignore))
            {
                return;
            }

            PigmentLayer layer = hit.collider.GetComponentInParent<PigmentLayer>();
            if (layer == null)
            {
                Debug.Log($"[DebugWetKey] No PigmentLayer on {hit.collider.name}.");
                return;
            }

            float amount = tuning != null ? tuning.DebugWetAmount : 0.6f;
            bool woke = layer.Wet(amount);
            Debug.Log($"[DebugWetKey] Wet {layer.SurfaceId} by {amount:0.00} (woke={woke}).");
        }
    }
}
