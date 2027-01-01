using System;
using System.Collections.Generic;
using RangBarse.Audio;
using RangBarse.Color;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Executes all 16 Holi colour weapons (items 11–26) with distinct gameplay mechanics,
    /// resource/pressure/fill rules, smoke AI occlusion, foam coverage, reusable ball retrieval,
    /// UV glow bonuses, and full Dust → Wet → Drip integration via <see cref="IPigmentTarget"/>.
    /// </summary>
    public class ColourWeaponController : MonoBehaviour
    {
        [SerializeField] private string ownerId = "You";
        [SerializeField] private RangColor ownerColor = RangColor.Magenta;
        [SerializeField] private Transform muzzlePoint;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private ColourWeaponEffects effects;
        [SerializeField] private ColourWeaponVisualRig visualRig;
        private FestivalVfxPool festivalVfx;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private ProceduralCharacterAnimator characterAnimator;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private WaterWeaponBehavior waterWeaponBehavior;

        private readonly Dictionary<string, float> chargesByWeapon = new Dictionary<string, float>();
        private readonly Dictionary<string, float> pressureByWeapon = new Dictionary<string, float>();
        private readonly List<ColourWeaponDefinition> slots = new List<ColourWeaponDefinition>(16);

        private int selectedIndex = -1;
        private ColourWeaponDefinition activeDef;
        private float cooldownRemaining;
        private float fillProgress;
        private bool isReusableBallOut;
        private bool isUvZoneActive;
        private int uvBonusCount;
        private CombatInputRouter combatRouter;

        /// <summary>Raised when the active colour weapon changes.</summary>
        public event Action<int, ColourWeaponDefinition> OnColourWeaponChanged;

        /// <summary>Raised when a UV glow bonus is scored inside a UV-lit area.</summary>
        public event Action<int> OnUvBonusEarned;

        public string OwnerId => ownerId;
        public RangColor OwnerColor => ownerColor;
        public ColourWeaponDefinition ActiveDefinition => activeDef;
        public bool IsActive => activeDef != null;
        public int SelectedIndex => selectedIndex;
        public int SlotCount => slots.Count;
        public float FillProgress => fillProgress;
        public bool IsReusableBallOut => isReusableBallOut;
        public int UvBonusCount => uvBonusCount;
        public bool IsUvZoneActive => isUvZoneActive;

        /// <summary>Wires scene references directly in code.</summary>
        public void ConfigureReferences(
            ColourWeaponEffects fx,
            ColourWeaponVisualRig rig,
            PlayerInputReader reader,
            ProceduralCharacterAnimator anim,
            AudioManager audio,
            WaterWeaponBehavior waterBehavior,
            LayerMask mask,
            Transform muzzle = null,
            Camera cam = null)
        {
            effects = fx;
            visualRig = rig;
            inputReader = reader;
            characterAnimator = anim;
            audioManager = audio;
            waterWeaponBehavior = waterBehavior;
            hitMask = mask;
            muzzlePoint = muzzle;
            aimCamera = cam != null ? cam : Camera.main;
        }

        /// <summary>Loads the 16 colour weapon slots.</summary>
        public void SetSlots(List<ColourWeaponDefinition> definitions)
        {
            slots.Clear();
            chargesByWeapon.Clear();
            pressureByWeapon.Clear();
            if (definitions == null)
            {
                return;
            }

            for (int i = 0; i < definitions.Count; i++)
            {
                ColourWeaponDefinition def = definitions[i];
                if (def == null) continue;
                slots.Add(def);
                chargesByWeapon[def.WeaponId] = def.MaxCapacity;
                pressureByWeapon[def.WeaponId] = def.MaxPressure;
            }
        }

        /// <summary>Deselects any active colour weapon so Water Weapons (1-10) can fire again.</summary>
        public void ClearActiveSlot()
        {
            if (selectedIndex == -1 && activeDef == null)
            {
                return;
            }

            selectedIndex = -1;
            activeDef = null;
            fillProgress = 0f;
            if (visualRig != null)
            {
                visualRig.ClearVisual();
            }

            OnColourWeaponChanged?.Invoke(-1, null);
        }

        /// <summary>Updates the active pigment colour applied by colour weapons (11–26).</summary>
        public void SetOwnerColor(RangColor newColor)
        {
            if (newColor != RangColor.None)
            {
                ownerColor = newColor;
            }
        }

        /// <summary>Selects a colour weapon slot by 0-based index.</summary>
        public void SelectSlot(int index)
        {
            if (slots.Count == 0 || index < 0 || index >= slots.Count)
            {
                return;
            }

            selectedIndex = index;
            activeDef = slots[index];
            fillProgress = 0f;
            if (visualRig != null)
            {
                visualRig.ShowWeapon(activeDef);
            }

            if (combatRouter == null)
            {
                combatRouter = GetComponent<CombatInputRouter>();
            }
            if (combatRouter != null)
            {
                combatRouter.SetActiveLayer(ActiveWeaponLayer.ColourWeapon);
            }

            OnColourWeaponChanged?.Invoke(selectedIndex, activeDef);
        }

        /// <summary>Cycles forward or backward through the 16 colour weapons.</summary>
        public void Cycle(int delta)
        {
            if (slots.Count == 0) return;
            int next = (selectedIndex + delta) % slots.Count;
            if (next < 0) next += slots.Count;
            SelectSlot(next);
        }

        /// <summary>Sets whether the player is currently inside a designated UV-lit area.</summary>
        public void SetUvZoneActive(bool active)
        {
            isUvZoneActive = active;
        }

        /// <summary>Returns the remaining capacity for the given weapon definition.</summary>
        public float GetCharge(ColourWeaponDefinition def)
        {
            if (def == null) return 0f;
            return chargesByWeapon.TryGetValue(def.WeaponId, out float val) ? val : def.MaxCapacity;
        }

        /// <summary>Returns remaining pressure for pressure-based weapons (e.g. Gulal Cylinder).</summary>
        public float GetPressure(ColourWeaponDefinition def)
        {
            if (def == null) return 0f;
            return pressureByWeapon.TryGetValue(def.WeaponId, out float val) ? val : def.MaxPressure;
        }

        /// <summary>Resets all 16 weapon capacities, pressures, smoke clouds, and UV counters.</summary>
        public void ResetAll()
        {
            cooldownRemaining = 0f;
            fillProgress = 0f;
            isReusableBallOut = false;
            uvBonusCount = 0;

            for (int i = 0; i < slots.Count; i++)
            {
                ColourWeaponDefinition def = slots[i];
                chargesByWeapon[def.WeaponId] = def.MaxCapacity;
                pressureByWeapon[def.WeaponId] = def.MaxPressure;
            }

            if (effects != null)
            {
                effects.ResetAll();
            }
        }

        /// <summary>Refills the active weapon back to full capacity and pressure.</summary>
        public void RefillActive()
        {
            if (activeDef == null) return;
            chargesByWeapon[activeDef.WeaponId] = activeDef.MaxCapacity;
            pressureByWeapon[activeDef.WeaponId] = activeDef.MaxPressure;
            fillProgress = 0f;
        }

        /// <summary>Executes the active weapon's unique primary behaviour (usable by Player, AI, and tests).</summary>
        public bool TriggerPrimary(Vector3 origin, Vector3 forward, float dt = 0.016f)
        {
            if (activeDef == null || cooldownRemaining > 0.001f)
            {
                return false;
            }

            // Weapon 18: Reusable Gulal Ball — retrieve if already thrown, else throw.
            if (activeDef.DeliveryMode == ColourDeliveryMode.ReusableBall && isReusableBallOut)
            {
                ReusableGulalBall ball = effects != null ? effects.GetOrCreateReusableBall() : null;
                if (ball != null && ball.TryCollect(transform.position))
                {
                    isReusableBallOut = false;
                    return true;
                }
                return false;
            }

            // Weapon 11: Water Balloon Pump / Filler — progresses fill bar and refills water weapons.
            if (activeDef.DeliveryMode == ColourDeliveryMode.BalloonFiller)
            {
                float charge = GetCharge(activeDef);
                if (charge <= 0f) return false;

                fillProgress = Mathf.Clamp01(fillProgress + dt / Mathf.Max(0.2f, activeDef.FillDurationSeconds));
                chargesByWeapon[activeDef.WeaponId] = Mathf.Max(0f, charge - activeDef.CostPerUse * dt);
                if (fillProgress >= 1f)
                {
                    fillProgress = 0f;
                    if (waterWeaponBehavior != null)
                    {
                        waterWeaponBehavior.RefillCurrent(1f);
                    }
                    if (audioManager != null) audioManager.PlayRefill();
                    cooldownRemaining = activeDef.CooldownSeconds;
                    return true;
                }
                return false;
            }

            float currentCharge = GetCharge(activeDef);
            float currentPressure = GetPressure(activeDef);
            if (activeDef.MaxCapacity > 0f && currentCharge + 0.001f < activeDef.CostPerUse)
            {
                return false;
            }
            if (activeDef.MaxPressure > 0f && currentPressure + 0.001f < activeDef.PressureCostPerUse)
            {
                return false;
            }

            if (activeDef.MaxCapacity > 0f)
            {
                chargesByWeapon[activeDef.WeaponId] = Mathf.Max(0f, currentCharge - activeDef.CostPerUse);
            }
            if (activeDef.MaxPressure > 0f)
            {
                pressureByWeapon[activeDef.WeaponId] = Mathf.Max(0f, currentPressure - activeDef.PressureCostPerUse);
            }

            cooldownRemaining = activeDef.CooldownSeconds;
            ExecuteDelivery(origin, forward.normalized);
            return true;
        }

        private void ExecuteDelivery(Vector3 origin, Vector3 dir)
        {
            if (effects == null)
            {
                return;
            }

            // Spawn from the active hand/nozzle tip with a small forward offset along aim direction.
            Vector3 nozzleOrigin = origin + dir * 0.42f;
            UnityEngine.Color tint = activeDef.AccentColor;
            RangColor pigmentColor = ownerColor != RangColor.None ? ownerColor : ResolveNearestRangColor(tint);
            WeaponSaturationProfile profile = WeaponSaturationTable.ForColourWeapon(activeDef.WeaponType);

            switch (activeDef.DeliveryMode)
            {
                case ColourDeliveryMode.WidePowderCone:
                case ColourDeliveryMode.DirectionalBurst:
                    effects.ApplyAreaPigment(nozzleOrigin, dir, activeDef.MaxRange, activeDef.ConeHalfAngleDegrees, activeDef.DustAmount, activeDef.WetnessAmount, pigmentColor, ownerId, hitMask, activeDef.WeaponId, profile);
                    effects.SpawnPuff(nozzleOrigin + dir * 1.1f, tint, activeDef.DeliveryMode == ColourDeliveryMode.WidePowderCone ? 1.25f : 0.9f);
                    SpawnFestivalVfx(FestivalVfxType.PowderCloud, nozzleOrigin + dir * 0.9f, dir, tint, 1.1f);
                    if (audioManager != null) audioManager.PlayGulalCloud();
                    break;

                case ColourDeliveryMode.ConfettiSpread:
                    effects.ApplyAreaPigment(nozzleOrigin, dir, activeDef.MaxRange, activeDef.ConeHalfAngleDegrees, activeDef.DustAmount, activeDef.WetnessAmount, pigmentColor, ownerId, hitMask, activeDef.WeaponId, profile);
                    effects.SpawnPuff(nozzleOrigin + dir * 1.0f, tint, 1.0f);
                    SpawnFestivalVfx(FestivalVfxType.ConfettiBurst, nozzleOrigin + dir * 0.7f, dir, tint, 1.2f);
                    if (audioManager != null) audioManager.PlayColourBomb();
                    break;

                case ColourDeliveryMode.CloseMist:
                case ColourDeliveryMode.PreciseLiquidSpray:
                case ColourDeliveryMode.PasteHandApplication:
                    effects.ApplyAreaPigment(nozzleOrigin + dir * 0.9f, dir, activeDef.EffectRadius, 180f, activeDef.DustAmount, activeDef.WetnessAmount, pigmentColor, ownerId, hitMask, activeDef.WeaponId, profile);
                    effects.SpawnPuff(nozzleOrigin + dir * 0.6f, tint, 0.55f);
                    SpawnFestivalVfx(FestivalVfxType.PaintSplash, nozzleOrigin + dir * 0.6f, dir, tint, 0.95f);
                    if (audioManager != null) audioManager.PlayWaterSplash();
                    break;

                case ColourDeliveryMode.SnowFoamCoat:
                    effects.ApplyAreaPigment(nozzleOrigin + dir * 0.9f, dir, activeDef.EffectRadius, 180f, activeDef.DustAmount, activeDef.WetnessAmount, pigmentColor, ownerId, hitMask, activeDef.WeaponId, profile);
                    effects.SpawnPuff(nozzleOrigin + dir * 0.6f, UnityEngine.Color.white, 0.65f);
                    SpawnFestivalVfx(FestivalVfxType.FoamParticles, nozzleOrigin + dir * 0.6f, dir, UnityEngine.Color.white, 1.1f);
                    if (audioManager != null) audioManager.PlayGulalCloud();
                    break;

                case ColourDeliveryMode.DryPowderHandful:
                    effects.ApplyAreaPigment(nozzleOrigin + dir * 0.9f, dir, activeDef.EffectRadius, 180f, activeDef.DustAmount, activeDef.WetnessAmount, pigmentColor, ownerId, hitMask, activeDef.WeaponId, profile);
                    effects.SpawnPuff(nozzleOrigin + dir * 0.6f, tint, 0.6f);
                    SpawnFestivalVfx(FestivalVfxType.PowderCloud, nozzleOrigin + dir * 0.5f, dir, tint, 0.9f);
                    if (audioManager != null) audioManager.PlayGulalCloud();
                    break;

                case ColourDeliveryMode.AirBlasterProjectile:
                    Vector3 blastPoint = nozzleOrigin + dir * Mathf.Min(activeDef.MaxRange, 8f);
                    effects.ApplyAreaPigment(blastPoint, dir, activeDef.EffectRadius, 180f, activeDef.DustAmount, activeDef.WetnessAmount, pigmentColor, ownerId, hitMask, activeDef.WeaponId, profile);
                    effects.SpawnPuff(blastPoint, tint, 0.8f);
                    SpawnFestivalVfx(FestivalVfxType.PowderCloud, blastPoint, Vector3.up, tint, 1.15f);
                    if (audioManager != null) audioManager.PlayColourBomb();
                    break;

                case ColourDeliveryMode.ThrowableCloudPod:
                case ColourDeliveryMode.ThrowableSmokeVolume:
                case ColourDeliveryMode.SmokeStickTrail:
                case ColourDeliveryMode.DirectionalFogStream:
                    Vector3 cloudPos = nozzleOrigin + dir * (activeDef.DeliveryMode == ColourDeliveryMode.SmokeStickTrail ? 0.5f : 5.0f);
                    effects.SpawnSmokeVolume(cloudPos, activeDef.EffectRadius, activeDef.PersistenceSeconds, tint);
                    if (activeDef.DustAmount > 0f || profile.SaturationAmount > 0f)
                    {
                        effects.ApplyAreaPigment(cloudPos, dir, activeDef.EffectRadius, 180f, activeDef.DustAmount, 0f, pigmentColor, ownerId, hitMask, activeDef.WeaponId, profile);
                    }
                    SpawnFestivalVfx(FestivalVfxType.ColourSmoke, cloudPos, Vector3.up, tint, 1.25f);
                    if (audioManager != null) audioManager.PlaySmokeDeploy();
                    break;

                case ColourDeliveryMode.ReusableBall:
                    ReusableGulalBall ball = effects.GetOrCreateReusableBall();
                    ball.OnCollected -= HandleBallCollected;
                    ball.OnCollected += HandleBallCollected;
                    ball.Throw(nozzleOrigin, dir * 12f + Vector3.up * 3.0f, pigmentColor, ownerId);
                    isReusableBallOut = true;
                    SpawnFestivalVfx(FestivalVfxType.PowderCloud, nozzleOrigin, dir, tint, 0.7f);
                    if (audioManager != null) audioManager.PlayGulalCloud();
                    break;

                case ColourDeliveryMode.UvNeonPaint:
                    effects.ApplyAreaPigment(nozzleOrigin + dir * 0.8f, dir, activeDef.EffectRadius, 180f, activeDef.DustAmount, 0f, pigmentColor, ownerId, hitMask, activeDef.WeaponId, profile);
                    effects.SpawnPuff(nozzleOrigin + dir * 0.7f, tint, 0.7f);
                    SpawnFestivalVfx(FestivalVfxType.NeonGlow, nozzleOrigin + dir * 0.7f, dir, tint, 1.15f);
                    if (isUvZoneActive)
                    {
                        uvBonusCount++;
                        OnUvBonusEarned?.Invoke(uvBonusCount);
                    }
                    if (audioManager != null) audioManager.PlayCheer();
                    break;
            }

            if (characterAnimator != null)
            {
                characterAnimator.TriggerPose(
                    activeDef.DeliveryMode == ColourDeliveryMode.PasteHandApplication
                        ? CharacterActionPose.Interact
                        : CharacterActionPose.Throw,
                    0.28f);
            }
        }

        private void SpawnFestivalVfx(FestivalVfxType type, Vector3 pos, Vector3 dir, UnityEngine.Color tint, float scale)
        {
            if (festivalVfx == null)
            {
                festivalVfx = FindAnyObjectByType<FestivalVfxPool>();
            }
            if (festivalVfx != null)
            {
                festivalVfx.Spawn(type, pos, dir, tint, scale);
            }
        }

        private void HandleBallCollected(ReusableGulalBall ball)
        {
            isReusableBallOut = false;
        }

        private void Awake()
        {
            if (inputReader == null) inputReader = GetComponent<PlayerInputReader>();
            if (aimCamera == null) aimCamera = Camera.main;
            if (combatRouter == null) combatRouter = GetComponent<CombatInputRouter>();
            if (effects == null) effects = GetComponent<ColourWeaponEffects>();
            if (visualRig == null) visualRig = GetComponent<ColourWeaponVisualRig>();
            if (waterWeaponBehavior == null) waterWeaponBehavior = GetComponent<WaterWeaponBehavior>();
            if (characterAnimator == null) characterAnimator = GetComponent<ProceduralCharacterAnimator>();
            if (hitMask.value == 0) hitMask = ~0;
        }

        private void Start()
        {
            if (aimCamera == null) aimCamera = Camera.main;
            if (inputReader == null) inputReader = GetComponent<PlayerInputReader>();
            if (combatRouter == null) combatRouter = GetComponent<CombatInputRouter>();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (cooldownRemaining > 0f)
            {
                cooldownRemaining = Mathf.Max(0f, cooldownRemaining - dt);
            }

            if (inputReader == null)
            {
                return;
            }

            // Use [ and ] keys to cycle Weapons 11–26 cleanly without conflicting with Q (Weapons 1–10).
            UnityEngine.InputSystem.Keyboard kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null)
            {
                if (kb.rightBracketKey.wasPressedThisFrame) Cycle(1);
                if (kb.leftBracketKey.wasPressedThisFrame) Cycle(-1);
                if (kb.rKey.wasPressedThisFrame && WellRefillZone.TryInstantRefillFor(gameObject))
                {
                    if (audioManager != null) audioManager.PlayRefill();
                    if (characterAnimator != null) characterAnimator.TriggerPose(CharacterActionPose.Refill, 0.45f);
                }
                if (kb.eKey.wasPressedThisFrame && activeDef != null && activeDef.DeliveryMode == ColourDeliveryMode.ReusableBall && isReusableBallOut)
                {
                    TriggerPrimary(GetNozzleOrigin(), GetAimForward(), dt);
                    return;
                }
            }

            if (combatRouter == null)
            {
                combatRouter = GetComponent<CombatInputRouter>();
            }

            // Route LMB firing (both click and hold-to-spray!) exclusively through CombatInputRouter when present.
            bool fireRequested = activeDef != null && (combatRouter != null
                ? (combatRouter.ConsumeFirePressed(ActiveWeaponLayer.ColourWeapon) || combatRouter.IsFireHeld(ActiveWeaponLayer.ColourWeapon))
                : (inputReader.ConsumeThrowPressed() || inputReader.IsThrowHeld));
            if (fireRequested)
            {
                bool fired = TriggerPrimary(GetNozzleOrigin(), GetAimForward(), dt);
                if (fired)
                {
                    Debug.Log($"[ColourShot] Fired {activeDef.DisplayName} (mode={activeDef.DeliveryMode})");
                }
            }
        }

        private Vector3 GetNozzleOrigin()
        {
            if (muzzlePoint != null && muzzlePoint.gameObject.activeInHierarchy)
            {
                return muzzlePoint.position;
            }

            return transform.position + Vector3.up * 1.15f + transform.forward * 0.45f;
        }

        private Vector3 GetAimForward()
        {
            if (aimCamera == null) aimCamera = Camera.main;
            if (aimCamera != null)
            {
                Vector3 origin = GetNozzleOrigin();
                float range = activeDef != null ? Mathf.Max(6f, activeDef.MaxRange) : 16f;
                Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                Vector3 targetPt = ray.origin + ray.direction * range;
                RaycastHit[] hits = Physics.RaycastAll(ray.origin, ray.direction, range, hitMask, QueryTriggerInteraction.Ignore);
                float best = float.MaxValue;
                for (int i = 0; i < hits.Length; i++)
                {
                    if (hits[i].collider == null || hits[i].collider.transform.IsChildOf(transform) || hits[i].collider.transform == transform) continue;
                    if (hits[i].distance < best)
                    {
                        best = hits[i].distance;
                        targetPt = hits[i].point;
                    }
                }
                Vector3 dir = targetPt - origin;
                if (dir.sqrMagnitude > 0.001f) return dir.normalized;
                return aimCamera.transform.forward;
            }

            return transform.forward;
        }

        private static RangColor ResolveNearestRangColor(UnityEngine.Color c)
        {
            RangColor[] palette = { RangColor.Magenta, RangColor.Yellow, RangColor.Blue, RangColor.Green };
            RangColor best = RangColor.Magenta;
            float bestDistSq = float.MaxValue;
            for (int i = 0; i < palette.Length; i++)
            {
                UnityEngine.Color pc = RangColorPalette.ToUnityColor(palette[i]);
                float dr = c.r - pc.r;
                float dg = c.g - pc.g;
                float db = c.b - pc.b;
                float distSq = dr * dr + dg * dg + db * db;
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = palette[i];
                }
            }
            return best;
        }
    }
}
