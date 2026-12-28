using RangBarse.Color;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Facade unifying all existing projectile and VFX pools (pouches, water balloons,
    /// puffs, drips, and landing telegraphs) to guarantee zero per-shot Instantiate/Destroy churn.
    /// </summary>
    public class ProjectileSystem : MonoBehaviour
    {
        [SerializeField] private GulalPouchPool pouchPool;
        [SerializeField] private WaterBalloonPool balloonPool;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private DripPool dripPool;
        [SerializeField] private DripTelegraphPool telegraphPool;

        public GulalPouchPool PouchPool => pouchPool;
        public WaterBalloonPool BalloonPool => balloonPool;
        public PuffPool PuffPool => puffPool;
        public DripPool DripPool => dripPool;
        public DripTelegraphPool TelegraphPool => telegraphPool;

        /// <summary>Resets every pooled projectile, drip, telegraph, and puff back to idle.</summary>
        public void ResetAllPools()
        {
            if (pouchPool != null) pouchPool.ResetPool();
            if (balloonPool != null) balloonPool.ResetPool();
            if (puffPool != null) puffPool.ResetPool();
            if (dripPool != null) dripPool.ResetPool();
            if (telegraphPool != null) telegraphPool.ResetPool();
        }

        /// <summary>Applies the Festival drip speed multiplier to the pooled drip system.</summary>
        public void SetDripSpeedMultiplier(float multiplier)
        {
            if (dripPool != null)
            {
                dripPool.SetSpeedMultiplier(multiplier);
            }
        }

        /// <summary>Wires pool references in code.</summary>
        public void ConfigurePools(
            GulalPouchPool pouches,
            WaterBalloonPool balloons,
            PuffPool puffs,
            DripPool drips,
            DripTelegraphPool telegraphs)
        {
            pouchPool = pouches;
            balloonPool = balloons;
            puffPool = puffs;
            dripPool = drips;
            telegraphPool = telegraphs;
        }
    }
}
