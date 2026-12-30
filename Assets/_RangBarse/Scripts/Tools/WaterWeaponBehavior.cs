using System;
using System.Collections.Generic;
using RangBarse.Audio;
using RangBarse.Color;
using RangBarse.Player;
using RangBarse.UI;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Executes all 10 distinct modular water-weapon behaviours using raycasts for streams
    /// and pooled rigidbody projectiles for balloons. Supports equip/unequip, primary &amp; secondary
    /// actions, resource consumption, refill, cooldown, VFX/SFX/animation/HUD hooks, and AI usage.
    /// </summary>
    public class WaterWeaponBehavior : MonoBehaviour
    {
        [Header("Owner & Wiring")]
        [SerializeField] private string ownerId = "You";
        [SerializeField] private RangColor ownerColor = RangColor.Magenta;
        [SerializeField] private Transform muzzlePoint;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private bool isPlayerControlled = true;

        [Header("Pools & Feedback")]
        [SerializeField] private WaterBalloonPool balloonPool;
        [SerializeField] private PuffPool puffPool;
        [SerializeField] private TrajectoryPreviewLine trajectoryPreview;
        [SerializeField] private WeaponVisualRig visualRig;
        [SerializeField] private ProceduralCharacterAnimator characterAnimator;
        [SerializeField] private OverTheShoulderCamera cameraController;
        [SerializeField] private AimRingView aimRingView;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private PlayerInputReader inputReader;

        private readonly Dictionary<string, WeaponResourceState> states = new Dictionary<string, WeaponResourceState>();
        private WeaponDefinition activeDefinition;
        private WeaponResourceState activeState;
        private float streamBurstVisualTimer;
        private LineRenderer streamLine;
        private ColourWeaponController cachedColourController;
        private CombatInputRouter combatRouter;

        /// <summary>Raised whenever active weapon resource state changes (for HUD bars/ammo).</summary>
        public event Action<WeaponDefinition, WeaponResourceState> OnWeaponStateChanged;

        /// <summary>Raised when any weapon executes a primary or secondary action.</summary>
        public event Action<WeaponDefinition, bool> OnWeaponFired; // bool = isSecondary

        /// <summary>Raised when a raycast stream hits a paintable target or surface.</summary>
        public event Action<Vector3, IPigmentTarget> OnStreamImpact;

        public WeaponDefinition ActiveDefinition => activeDefinition;
        public WeaponResourceState ActiveState => activeState;
        public RangColor OwnerColor => ownerColor;

        /// <summary>Updates the active pigment colour fired by streams and water balloons.</summary>
        public void SetOwnerColor(RangColor newColor)
        {
            if (newColor != RangColor.None)
            {
                ownerColor = newColor;
            }
        }

        /// <summary>Returns the current movement speed multiplier imposed by the equipped weapon (e.g. Backpack Tank).</summary>
        public float MoveSpeedMultiplier => activeDefinition != null ? activeDefinition.MoveSpeedMultiplierWhileEquipped : 1f;

        /// <summary>Wires scene pools and feedback references directly in code.</summary>
        public void ConfigureReferences(
            Transform muzzle,
            Camera cam,
            WaterBalloonPool balloons,
            PuffPool puffs,
            TrajectoryPreviewLine trajectory,
            WeaponVisualRig rig,
            ProceduralCharacterAnimator animator,
            OverTheShoulderCamera overShoulderCam,
            AimRingView aimRing,
            AudioManager audio,
            PlayerInputReader reader,
            LayerMask mask)
        {
            muzzlePoint = muzzle;
            aimCamera = cam;
            balloonPool = balloons;
            puffPool = puffs;
            trajectoryPreview = trajectory;
            visualRig = rig;
            characterAnimator = animator;
            cameraController = overShoulderCam;
            aimRingView = aimRing;
            audioManager = audio;
            inputReader = reader;
            hitMask = mask;
            if (streamLine == null) streamLine = GetComponent<LineRenderer>();
        }

        private void Awake()
        {
            if (aimCamera == null && isPlayerControlled)
            {
                aimCamera = Camera.main;
            }
            if (inputReader == null && isPlayerControlled)
            {
                inputReader = GetComponent<PlayerInputReader>();
            }
            if (characterAnimator == null)
            {
                characterAnimator = GetComponent<ProceduralCharacterAnimator>();
            }

            streamLine = GetComponent<LineRenderer>();
            if (streamLine != null)
            {
                streamLine.enabled = false;
            }
        }

        /// <summary>Equips the given <see cref="WeaponDefinition"/> and swaps visual geometry.</summary>
        public void Equip(WeaponDefinition definition)
        {
            if (activeDefinition == definition)
            {
                return;
            }

            Unequip();
            activeDefinition = definition;
            if (activeDefinition == null)
            {
                return;
            }

            activeState = GetOrCreateState(activeDefinition);
            if (visualRig != null)
            {
                visualRig.ShowWeapon(activeDefinition);
            }

            if (characterAnimator != null)
            {
                characterAnimator.TriggerPose(CharacterActionPose.Equip, 0.25f);
            }

            OnWeaponStateChanged?.Invoke(activeDefinition, activeState);
        }

        /// <summary>Unequips the current weapon and clears preview lines/streams.</summary>
        public void Unequip()
        {
            if (trajectoryPreview != null)
            {
                trajectoryPreview.Hide();
            }

            if (streamLine != null)
            {
                streamLine.enabled = false;
            }

            if (visualRig != null)
            {
                visualRig.ClearVisual();
            }

            activeDefinition = null;
            activeState = null;
        }

        /// <summary>Refills the currently equipped weapon (or all tracked weapons on rematch).</summary>
        public void RefillCurrent(float fraction = 1f)
        {
            if (activeState == null || activeDefinition == null)
            {
                return;
            }

            activeState.Refill(fraction);
            if (characterAnimator != null)
            {
                characterAnimator.TriggerPose(CharacterActionPose.Refill, 0.45f);
            }

            OnWeaponStateChanged?.Invoke(activeDefinition, activeState);
        }

        /// <summary>Resets every tracked weapon's resource state to full (rematch reset).</summary>
        public void ResetAllWeapons()
        {
            foreach (WeaponResourceState st in states.Values)
            {
                st.ResetToFull();
            }

            if (trajectoryPreview != null) trajectoryPreview.Hide();
            if (streamLine != null) streamLine.enabled = false;

            if (activeDefinition != null && activeState != null)
            {
                OnWeaponStateChanged?.Invoke(activeDefinition, activeState);
            }
        }

        /// <summary>Gets or creates the resource tracker for a specific weapon.</summary>
        public WeaponResourceState GetOrCreateState(WeaponDefinition definition)
        {
            string key = !string.IsNullOrEmpty(definition.WeaponId) ? definition.WeaponId : definition.name;
            if (!states.TryGetValue(key, out WeaponResourceState state))
            {
                state = new WeaponResourceState();
                state.Initialize(definition);
                states[key] = state;
            }

            return state;
        }

        /// <summary>AI-compatible entry point to fire the equipped weapon at a world point.</summary>
        public bool FireAtPoint(Vector3 worldTarget, float dt)
        {
            if (activeDefinition == null || activeState == null)
            {
                return false;
            }

            Vector3 origin = GetMuzzlePosition();
            Vector3 dir = (worldTarget - origin).normalized;
            return ExecutePrimary(origin, dir, dt, chargeFactor: 0.65f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0.0001f || activeDefinition == null || activeState == null)
            {
                return;
            }

            activeState.Tick(dt);

            if (streamBurstVisualTimer > 0f)
            {
                streamBurstVisualTimer -= dt;
                if (streamBurstVisualTimer <= 0f && streamLine != null)
                {
                    streamLine.enabled = false;
                }
            }

            if (!isPlayerControlled || inputReader == null)
            {
                return;
            }

            if (combatRouter == null)
            {
                combatRouter = GetComponent<CombatInputRouter>();
            }

            if (combatRouter != null && !combatRouter.CanReadFire(ActiveWeaponLayer.WaterWeapon))
            {
                if (trajectoryPreview != null) trajectoryPreview.Hide();
                return;
            }

            // Defer LMB firing to ColourWeaponController when one of Weapons 11–26 is actively equipped.
            if (cachedColourController == null)
            {
                cachedColourController = GetComponent<ColourWeaponController>();
            }
            if (cachedColourController != null && cachedColourController.IsActive)
            {
                if (trajectoryPreview != null) trajectoryPreview.Hide();
                return;
            }

            if (inputReader.ConsumeReloadPressed())
            {
                HandleReloadOrPump();
            }

            Vector3 origin = GetMuzzlePosition();
            Vector3 aimDir = GetAimDirection(origin);

            // Show trajectory preview for throwable balloons & slingshot while aiming.
            if (trajectoryPreview != null)
            {
                bool showArc = activeDefinition.ShowTrajectoryPreview && (inputReader.IsAimHeld || activeState.IsCharging);
                if (showArc)
                {
                    float speed = Mathf.Lerp(activeDefinition.LaunchSpeedMin, activeDefinition.LaunchSpeedMax,
                        activeDefinition.SupportsManualCharge ? activeState.ChargeNormalized : 0.45f);
                    trajectoryPreview.ShowArc(origin, aimDir * speed + Vector3.up * 2.2f, activeDefinition.AccentColor);
                }
                else
                {
                    trajectoryPreview.Hide();
                }
            }

            // Secondary action (RMB when appropriate for non-aim mechanics).
            if (inputReader.IsAimHeld && activeDefinition.WaterWeaponType == WaterWeaponType.PumpActionWaterGun && !activeState.IsPumped)
            {
                activeState.Pump(activeDefinition.PressurePumpGain);
                OnWeaponStateChanged?.Invoke(activeDefinition, activeState);
            }
            else if (inputReader.IsAimHeld && activeDefinition.WaterWeaponType == WaterWeaponType.ElectricMotorizedGun && !activeState.IsHighOutputActive)
            {
                activeState.TryActivateHighOutput(activeDefinition.HighOutputDurationSeconds);
                OnWeaponStateChanged?.Invoke(activeDefinition, activeState);
            }
            else if (inputReader.IsAimHeld && activeDefinition.WaterWeaponType == WaterWeaponType.PressureTankWaterGun && activeState.PressureNormalized < 0.99f)
            {
                activeState.Pump(activeDefinition.PressurePumpGain * dt * 2f);
                OnWeaponStateChanged?.Invoke(activeDefinition, activeState);
            }

            // Primary firing logic by delivery archetype.
            bool fireHeld = combatRouter != null ? combatRouter.IsFireHeld(ActiveWeaponLayer.WaterWeapon) : inputReader.IsThrowHeld;
            switch (activeDefinition.FireMode)
            {
                case WeaponFireMode.ContinuousStream:
                    if (fireHeld)
                    {
                        ExecutePrimary(origin, aimDir, dt, 0f);
                    }
                    break;

                case WeaponFireMode.AutoPulse:
                    if (fireHeld)
                    {
                        ExecutePrimary(origin, aimDir, dt, 0f);
                    }
                    break;

                case WeaponFireMode.ChargeReleaseStream:
                case WeaponFireMode.ChargedBalloonLauncher:
                    if (fireHeld)
                    {
                        activeState.AdvanceCharge(dt, activeDefinition.MaxChargeSeconds);
                        OnWeaponStateChanged?.Invoke(activeDefinition, activeState);
                    }
                    else if (activeState.IsCharging)
                    {
                        float charge = activeState.ReleaseCharge();
                        ExecutePrimary(origin, aimDir, dt, charge);
                    }
                    break;

                default:
                    bool firePressed = combatRouter != null
                        ? combatRouter.ConsumeFirePressed(ActiveWeaponLayer.WaterWeapon)
                        : inputReader.ConsumeThrowPressed();
                    if (firePressed)
                    {
                        ExecutePrimary(origin, aimDir, dt, 0f);
                    }
                    break;
            }
        }

        private void HandleReloadOrPump()
        {
            if (audioManager != null) audioManager.PlayRefill();
            switch (activeDefinition.WaterWeaponType)
            {
                case WaterWeaponType.PumpActionWaterGun:
                case WaterWeaponType.PressureTankWaterGun:
                    activeState.Pump(activeDefinition.PressurePumpGain);
                    if (characterAnimator != null) characterAnimator.TriggerPose(CharacterActionPose.Reload, 0.3f);
                    break;

                case WaterWeaponType.SyringePichkari:
                    activeState.Refill(0.5f);
                    if (characterAnimator != null) characterAnimator.TriggerPose(CharacterActionPose.Reload, 0.4f);
                    break;

                default:
                    RefillCurrent(1f);
                    break;
            }

            OnWeaponStateChanged?.Invoke(activeDefinition, activeState);
        }

        private bool ExecutePrimary(Vector3 origin, Vector3 aimDir, float dt, float chargeFactor)
        {
            float continuousDt = activeDefinition.FireMode == WeaponFireMode.ContinuousStream ? dt : 0f;
            if (!activeState.TryConsumeShot(activeDefinition, continuousDt))
            {
                return false;
            }

            bool isBalloon = activeDefinition.FireMode == WeaponFireMode.PhysicsBalloon ||
                             activeDefinition.FireMode == WeaponFireMode.RapidBalloonBunch ||
                             activeDefinition.FireMode == WeaponFireMode.ChargedBalloonLauncher;

            if (isBalloon)
            {
                LaunchBalloon(origin, aimDir, chargeFactor);
                if (characterAnimator != null) characterAnimator.TriggerPose(CharacterActionPose.Throw, 0.32f);
                if (audioManager != null) audioManager.PlayThrow();
            }
            else
            {
                int rayCount = activeDefinition.FireMode == WeaponFireMode.MultiStreamPattern
                    ? Mathf.Max(2, activeDefinition.StreamRayCount)
                    : 1;
                float spread = activeDefinition.FireMode == WeaponFireMode.MultiStreamPattern
                    ? activeDefinition.StreamPatternSpreadDegrees
                    : activeDefinition.AccuracySpreadDegrees;
                float wet = activeDefinition.WetAmountPerHit * (1f + chargeFactor * 0.9f);
                if (continuousDt > 0f)
                {
                    wet *= continuousDt * 4f;
                }

                for (int i = 0; i < rayCount; i++)
                {
                    Vector3 rayDir = ApplySpread(aimDir, spread, i, rayCount);
                    FireStreamRay(origin, rayDir, wet);
                }

                if (characterAnimator != null) characterAnimator.TriggerPose(CharacterActionPose.Shoot, 0.18f);
                if (audioManager != null && continuousDt <= 0f) audioManager.PlayBurst();
            }

            if (cameraController != null && activeDefinition.RecoilPitchDegrees > 0f && continuousDt <= 0f)
            {
                cameraController.TriggerImpulse(activeDefinition.RecoilPitchDegrees, UnityEngine.Random.Range(-0.4f, 0.4f), 0.12f);
            }

            OnWeaponFired?.Invoke(activeDefinition, false);
            OnWeaponStateChanged?.Invoke(activeDefinition, activeState);
            return true;
        }

        private void FireStreamRay(Vector3 origin, Vector3 direction, float wetAmount)
        {
            float range = activeDefinition.MaxEffectiveRange;
            Vector3 endPoint = origin + direction * range;

            if (Physics.Raycast(origin, direction, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;
                ColorBody body = hit.collider.GetComponentInParent<ColorBody>();
                if (body != null && ColorHitResolver.ActiveInstance != null)
                {
                    WeaponSaturationProfile profile = WeaponSaturationTable.ForWaterWeapon(activeDefinition.WaterWeaponType);
                    float scale = 1f;
                    if (activeDefinition.FireMode == WeaponFireMode.ContinuousStream)
                    {
                        scale = Mathf.Max(0.25f, wetAmount);
                    }
                    ColorHitResult res = ColorHitResolver.ActiveInstance.ResolveHit(new ColorHitRequest(
                        ownerId,
                        ownerColor,
                        body,
                        hit.point,
                        activeDefinition.WeaponId,
                        profile,
                        hit.distance,
                        scale));
                    OnStreamImpact?.Invoke(hit.point, body);
                    if (res.WasApplied && aimRingView != null)
                    {
                        aimRingView.TriggerHitMarker();
                    }
                }
                else if (body != null)
                {
                    body.ApplyPigment(hit.point, 0.18f, ownerColor, ownerId);
                    OnStreamImpact?.Invoke(hit.point, body);
                    if (aimRingView != null)
                    {
                        aimRingView.TriggerHitMarker();
                    }
                }

                if (puffPool != null)
                {
                    puffPool.Spawn(hit.point, RangColorPalette.ToUnityColor(ownerColor), 0.45f);
                }
            }

            if (streamLine != null)
            {
                UnityEngine.Color streamTint = RangColorPalette.ToUnityColor(ownerColor);
                streamLine.enabled = true;
                streamLine.positionCount = 2;
                streamLine.SetPosition(0, origin);
                streamLine.SetPosition(1, endPoint);
                streamLine.startColor = streamTint;
                streamLine.endColor = UnityEngine.Color.Lerp(streamTint, UnityEngine.Color.white, 0.35f);
                streamBurstVisualTimer = 0.08f;
            }
        }

        private void LaunchBalloon(Vector3 origin, Vector3 direction, float chargeFactor)
        {
            if (balloonPool == null)
            {
                return;
            }

            float speed = Mathf.Lerp(activeDefinition.LaunchSpeedMin, activeDefinition.LaunchSpeedMax, Mathf.Clamp01(chargeFactor));
            Vector3 velocity = direction * speed + Vector3.up * 2.2f;
            balloonPool.Launch(origin, velocity, ownerColor, ownerId, transform, hitMask);
        }

        private Vector3 ApplySpread(Vector3 dir, float spreadDegrees, int index, int total)
        {
            if (spreadDegrees <= 0.01f)
            {
                return dir;
            }

            if (total > 1)
            {
                float angle = (index / (float)total) * Mathf.PI * 2f;
                Vector3 right = Vector3.Cross(Vector3.up, dir);
                if (right.sqrMagnitude < 0.01f) right = Vector3.right;
                right.Normalize();
                Vector3 up = Vector3.Cross(dir, right).normalized;
                float rad = spreadDegrees * Mathf.Deg2Rad;
                return (dir + right * (Mathf.Cos(angle) * Mathf.Sin(rad)) + up * (Mathf.Sin(angle) * Mathf.Sin(rad))).normalized;
            }

            Vector2 jitter = UnityEngine.Random.insideUnitCircle * Mathf.Tan(spreadDegrees * Mathf.Deg2Rad);
            Quaternion rot = Quaternion.LookRotation(dir);
            return (rot * new Vector3(jitter.x, jitter.y, 1f)).normalized;
        }

        private Vector3 GetMuzzlePosition()
        {
            return muzzlePoint != null ? muzzlePoint.position : transform.position + Vector3.up * 1.25f + transform.forward * 0.55f;
        }

        private Vector3 GetAimDirection(Vector3 origin)
        {
            if (aimCamera == null)
            {
                return transform.forward;
            }

            Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 targetPoint = ray.origin + ray.direction * activeDefinition.MaxEffectiveRange;
            if (Physics.Raycast(ray, out RaycastHit hit, activeDefinition.MaxEffectiveRange, hitMask, QueryTriggerInteraction.Ignore))
            {
                targetPoint = hit.point;
            }

            Vector3 dir = targetPoint - origin;
            return dir.sqrMagnitude > 0.001f ? dir.normalized : aimCamera.transform.forward;
        }
    }
}
