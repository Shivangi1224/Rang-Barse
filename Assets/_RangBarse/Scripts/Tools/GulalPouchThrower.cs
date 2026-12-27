using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Handles gulal pouch throwing with cooldown from <see cref="GameTuning"/>
    /// and immediate puff VFX feedback within 100 ms of input.
    /// </summary>
    public class GulalPouchThrower : MonoBehaviour
    {
        [SerializeField] private GameTuning tuning;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private GulalPouchPool pouchPool;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private string ownerId = "You";
        [SerializeField] private RangColor pouchColor = RangColor.Magenta;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private Vector3 throwOriginOffset = new Vector3(0.32f, 1.32f, 0.35f);

        private float cooldownRemaining;

        public float CooldownRemaining => cooldownRemaining;

        private void Update()
        {
            if (cooldownRemaining > 0f)
            {
                cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);
            }

            if (tuning == null || inputReader == null || pouchPool == null)
            {
                return;
            }

            if (inputReader.ConsumeThrowPressed() && cooldownRemaining <= 0f)
            {
                ThrowPouch();
            }
        }

        /// <summary>
        /// Immediately spawns a release puff VFX and launches one arcing pooled gulal pouch.
        /// </summary>
        public void ThrowPouch()
        {
            cooldownRemaining = tuning.PouchCooldown;

            Vector3 origin = transform.TransformPoint(throwOriginOffset);
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            forward.Normalize();

            Vector3 initialVelocity = forward * tuning.PouchSpeed + Vector3.up * tuning.PouchUpwardBoost;

            if (puffPool != null)
            {
                puffPool.Spawn(origin, RangColorPalette.ToUnityColor(pouchColor), 0.72f);
            }

            pouchPool.Launch(origin, initialVelocity, pouchColor, ownerId, transform, hitMask);
        }
    }
}
