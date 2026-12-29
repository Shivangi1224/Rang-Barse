using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using RangBarse.Tools;
using RangBarse.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RangBarse.Audio
{
    /// <summary>
    /// Automatically wires adaptive music layers, all 15 festival SFX cues, pooled
    /// <see cref="FestivalVfxPool"/> feedback, weapon recoil, camera impulse, hit confirmation,
    /// footsteps, and clean rematch resets across both <c>MainMenu</c> and <c>Courtyard</c>.
    /// </summary>
    public class FestivalAudioVfxBridge : MonoBehaviour
    {
        private AudioManager audioManager;
        private FestivalVfxPool vfxPool;
        private GameManager gameManager;
        private MissionDirector missionDirector;
        private BountySystem bountySystem;
        private ThirdPersonMotor motor;
        private OverTheShoulderCamera cameraRig;
        private AimRingView aimRing;
        private WaterWeaponBehavior waterWeapon;
        private WeaponInventorySelector waterSelector;
        private ColourWeaponController colourWeapon;
        private WearableEquipmentController wearables;
        private ToolController toolController;

        private float footstepTimer;
        private float menuHookCooldown;
        private bool wiredCourtyard;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            Install(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Install(scene);
        }

        private static void Install(Scene scene)
        {
            if (!scene.IsValid() || Object.FindAnyObjectByType<FestivalAudioVfxBridge>() != null)
            {
                return;
            }

            GameObject go = new GameObject("FestivalAudioVfxBridge");
            FestivalAudioVfxBridge bridge = go.AddComponent<FestivalAudioVfxBridge>();
            bridge.SetupForScene(scene.name);
        }

        private void SetupForScene(string sceneName)
        {
            UISettingsStore.EnsureLoaded();

            audioManager = FindAnyObjectByType<AudioManager>();
            if (audioManager == null)
            {
                GameObject audioGo = new GameObject("AudioManager_Auto");
                audioGo.transform.SetParent(transform, false);
                audioManager = audioGo.AddComponent<AudioManager>();
            }

            audioManager.SetMusicVolume(UISettingsStore.MusicVolume);
            audioManager.SetEffectsVolume(UISettingsStore.EffectsVolume);
            AudioListener.volume = UISettingsStore.MasterVolume;

            if (sceneName == "Courtyard")
            {
                vfxPool = FindAnyObjectByType<FestivalVfxPool>();
                if (vfxPool == null)
                {
                    GameObject poolGo = new GameObject("FestivalVfxPool_Auto");
                    poolGo.transform.SetParent(transform, false);
                    vfxPool = poolGo.AddComponent<FestivalVfxPool>();
                }
                vfxPool.Initialize(FindAnyUrpParticleMaterial());
                WireCourtyardEvents();
            }

            HookUiButtons();
        }

        private void Start()
        {
            if (SceneManager.GetActiveScene().name == "Courtyard" && !wiredCourtyard)
            {
                WireCourtyardEvents();
            }
            HookUiButtons();
        }

        private void WireCourtyardEvents()
        {
            gameManager = FindAnyObjectByType<GameManager>();
            missionDirector = FindAnyObjectByType<MissionDirector>();
            bountySystem = FindAnyObjectByType<BountySystem>();
            motor = FindAnyObjectByType<ThirdPersonMotor>();
            cameraRig = FindAnyObjectByType<OverTheShoulderCamera>();
            aimRing = FindAnyObjectByType<AimRingView>();

            if (motor != null)
            {
                waterWeapon = motor.GetComponent<WaterWeaponBehavior>();
                waterSelector = motor.GetComponent<WeaponInventorySelector>();
                colourWeapon = motor.GetComponent<ColourWeaponController>();
                wearables = motor.GetComponent<WearableEquipmentController>();
                toolController = motor.GetComponent<ToolController>();
            }

            if (gameManager != null)
            {
                gameManager.OnStateChanged += HandleGameStateChanged;
            }
            if (missionDirector != null)
            {
                missionDirector.OnMissionStarted += HandleMissionStarted;
                missionDirector.OnTagEvaluated += HandleTagEvaluated;
                missionDirector.OnPurgeStarted += HandlePurgeStarted;
                missionDirector.OnMissionCompleted += HandleMissionCompleted;
            }
            if (bountySystem != null)
            {
                bountySystem.OnBountyStarted += HandleBountyStarted;
            }
            if (motor != null)
            {
                motor.OnJumped += HandleJumpOrLand;
                motor.OnLanded += HandleJumpOrLand;
            }
            if (waterWeapon != null)
            {
                waterWeapon.OnWeaponFired += HandleWaterWeaponFired;
                waterWeapon.OnStreamImpact += HandleStreamImpact;
            }
            if (waterSelector != null)
            {
                waterSelector.OnSlotSelected += HandleSlotSelected;
            }
            if (colourWeapon != null)
            {
                colourWeapon.OnColourWeaponChanged += HandleColourWeaponChanged;
                colourWeapon.OnUvBonusEarned += HandleUvBonusEarned;
            }
            if (wearables != null)
            {
                wearables.OnItemEquipped += HandleWearableEquipped;
                wearables.OnWhistleSoundEmitted += HandleWhistleEmitted;
            }
            if (toolController != null)
            {
                toolController.OnToolChanged += HandleToolChanged;
            }

            wiredCourtyard = true;
        }

        private void OnDestroy()
        {
            if (gameManager != null) gameManager.OnStateChanged -= HandleGameStateChanged;
            if (missionDirector != null)
            {
                missionDirector.OnMissionStarted -= HandleMissionStarted;
                missionDirector.OnTagEvaluated -= HandleTagEvaluated;
                missionDirector.OnPurgeStarted -= HandlePurgeStarted;
                missionDirector.OnMissionCompleted -= HandleMissionCompleted;
            }
            if (bountySystem != null) bountySystem.OnBountyStarted -= HandleBountyStarted;
            if (motor != null)
            {
                motor.OnJumped -= HandleJumpOrLand;
                motor.OnLanded -= HandleJumpOrLand;
            }
            if (waterWeapon != null)
            {
                waterWeapon.OnWeaponFired -= HandleWaterWeaponFired;
                waterWeapon.OnStreamImpact -= HandleStreamImpact;
            }
            if (waterSelector != null) waterSelector.OnSlotSelected -= HandleSlotSelected;
            if (colourWeapon != null)
            {
                colourWeapon.OnColourWeaponChanged -= HandleColourWeaponChanged;
                colourWeapon.OnUvBonusEarned -= HandleUvBonusEarned;
            }
            if (wearables != null)
            {
                wearables.OnItemEquipped -= HandleWearableEquipped;
                wearables.OnWhistleSoundEmitted -= HandleWhistleEmitted;
            }
            if (toolController != null) toolController.OnToolChanged -= HandleToolChanged;
        }

        private void Update()
        {
            if (menuHookCooldown > 0f)
            {
                menuHookCooldown -= Time.unscaledDeltaTime;
            }

            if (motor == null || audioManager == null || Time.timeScale <= 0f)
            {
                return;
            }

            // Cadence-based grounded footstep SFX (zero allocations).
            if (motor.IsGrounded && motor.CurrentSpeed > 0.65f)
            {
                float interval = motor.IsSprinting ? 0.28f : (motor.IsCrouching ? 0.56f : 0.40f);
                footstepTimer += Time.deltaTime;
                if (footstepTimer >= interval)
                {
                    footstepTimer = 0f;
                    audioManager.PlayFootstep();
                }
            }
            else
            {
                footstepTimer = 0.20f;
            }
        }

        private void HookUiButtons()
        {
            Button[] buttons = FindObjectsByType<Button>();
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] == null) continue;
                buttons[i].onClick.RemoveListener(PlayMenuClickSafe);
                buttons[i].onClick.AddListener(PlayMenuClickSafe);
            }
        }

        private void PlayMenuClickSafe()
        {
            if (audioManager != null && menuHookCooldown <= 0f)
            {
                menuHookCooldown = 0.04f;
                audioManager.PlayMenuClick();
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.Dust)
            {
                if (vfxPool != null) vfxPool.ResetAll();
                if (audioManager != null) audioManager.ResetAudioState();
                return;
            }

            if (state == GameState.Photo || state == GameState.Results)
            {
                if (audioManager != null) audioManager.PlayVictory();
                if (vfxPool != null && motor != null)
                {
                    vfxPool.Spawn(FestivalVfxType.CelebrationParticles, motor.transform.position + Vector3.up * 1.4f, Vector3.up, FestivalUIPalette.Marigold, 1.25f);
                }
            }
        }

        private void HandleMissionStarted()
        {
            if (audioManager != null)
            {
                audioManager.SetIntensityState(MusicIntensityState.TargetPursuit);
                audioManager.PlayCrowdReaction();
            }
        }

        private void HandleBountyStarted(string targetId, float duration)
        {
            if (audioManager != null)
            {
                audioManager.SetIntensityState(MusicIntensityState.BountyEvent);
                audioManager.PlayBountyAlert();
            }
        }

        private void HandlePurgeStarted()
        {
            if (audioManager != null)
            {
                audioManager.SetIntensityState(MusicIntensityState.FinalDuel);
                audioManager.PlayPurgeStart();
            }
            if (vfxPool != null && motor != null)
            {
                vfxPool.Spawn(FestivalVfxType.CelebrationParticles, motor.transform.position + Vector3.up * 1.8f, Vector3.up, FestivalUIPalette.FestivalPink, 1.3f);
            }
        }

        private void HandleTagEvaluated(string attacker, string target, TagOutcome outcome)
        {
            if (outcome == TagOutcome.ConfirmedTag || outcome == TagOutcome.ConfirmedBountyTag)
            {
                if (audioManager != null)
                {
                    audioManager.SetIntensityState(MusicIntensityState.Combat, 6f);
                    audioManager.PlayTagConfirmed();
                    audioManager.PlayCrowdReaction();
                }
                if (aimRing != null) aimRing.TriggerHitMarker(0.22f);
                if (cameraRig != null && !UISettingsStore.ReducedScreenEffects) cameraRig.TriggerImpulse(1.6f, 0.4f, 0.14f);
                if (vfxPool != null && motor != null)
                {
                    vfxPool.Spawn(FestivalVfxType.ConfettiBurst, motor.transform.position + Vector3.up * 1.5f + motor.transform.forward * 2.0f, Vector3.up, FestivalUIPalette.Marigold, 1.1f);
                }
            }
            else if (outcome == TagOutcome.BlockedByShieldToken || outcome == TagOutcome.BlockedBySafeZone)
            {
                if (audioManager != null) audioManager.PlayWeaponSwitch();
            }
        }

        private void HandleMissionCompleted(string winnerId)
        {
            bool won = winnerId == "You";
            if (audioManager != null)
            {
                if (won)
                {
                    audioManager.PlayMissionComplete();
                    audioManager.PlayVictory();
                }
                else
                {
                    audioManager.PlayMissionFailure();
                    audioManager.PlayDefeat();
                }
            }
            if (vfxPool != null && motor != null && won)
            {
                vfxPool.Spawn(FestivalVfxType.CelebrationParticles, motor.transform.position + Vector3.up * 1.6f, Vector3.up, FestivalUIPalette.Marigold, 1.4f);
            }
        }

        private void HandleWaterWeaponFired(WeaponDefinition def, bool isSecondary)
        {
            if (audioManager != null)
            {
                audioManager.SetIntensityState(MusicIntensityState.Combat, 4.5f);
                if (def != null && (def.FireMode == WeaponFireMode.PhysicsBalloon ||
                                    def.FireMode == WeaponFireMode.RapidBalloonBunch ||
                                    def.FireMode == WeaponFireMode.ChargedBalloonLauncher))
                {
                    audioManager.PlayBalloonBurst();
                }
                else
                {
                    audioManager.PlayWaterShot();
                }
            }

            if (cameraRig != null && def != null && !UISettingsStore.ReducedScreenEffects)
            {
                cameraRig.TriggerImpulse(def.RecoilPitchDegrees, UnityEngine.Random.Range(-0.25f, 0.25f), 0.10f);
            }

            if (vfxPool != null && motor != null)
            {
                Vector3 muzzle = motor.transform.position + Vector3.up * 1.25f + motor.transform.forward * 0.65f;
                UnityEngine.Color tint = def != null ? def.AccentColor : FestivalUIPalette.VibrantCyan;
                FestivalVfxType fx = def != null && def.FireMode == WeaponFireMode.PhysicsBalloon
                    ? FestivalVfxType.BalloonExplosion
                    : FestivalVfxType.WaterStream;
                vfxPool.Spawn(fx, muzzle, motor.transform.forward, tint, 0.85f);
            }
        }

        private void HandleStreamImpact(Vector3 point, IPigmentTarget target)
        {
            if (audioManager != null) audioManager.PlayWaterSplash();
            if (aimRing != null && target != null) aimRing.TriggerHitMarker(0.14f);
            if (vfxPool != null)
            {
                UnityEngine.Color splashCol = waterWeapon != null
                    ? RangColorPalette.ToUnityColor(waterWeapon.OwnerColor)
                    : FestivalUIPalette.VibrantCyan;
                vfxPool.Spawn(FestivalVfxType.WaterDroplets, point, Vector3.up, FestivalUIPalette.VibrantCyan, 0.9f);
                if (target != null)
                {
                    vfxPool.Spawn(FestivalVfxType.PaintSplash, point, Vector3.up, splashCol, 0.95f);
                }
            }
        }

        private void HandleSlotSelected(int idx, WeaponDefinition def)
        {
            if (audioManager != null) audioManager.PlayWeaponSwitch();
        }

        private void HandleColourWeaponChanged(int idx, ColourWeaponDefinition def)
        {
            if (audioManager != null) audioManager.PlayWeaponSwitch();
        }

        private void HandleUvBonusEarned(int count)
        {
            if (audioManager != null) audioManager.PlayCrowdReaction();
            if (vfxPool != null && motor != null)
            {
                vfxPool.Spawn(FestivalVfxType.NeonGlow, motor.transform.position + Vector3.up * 1.2f, Vector3.up, FestivalUIPalette.RichViolet, 1.2f);
            }
        }

        private void HandleWearableEquipped(WearableSlot slot, WearableItemDefinition def)
        {
            if (audioManager != null) audioManager.PlayWeaponSwitch();
        }

        private void HandleWhistleEmitted(Vector3 origin, float radius)
        {
            if (audioManager != null) audioManager.PlayCrowdReaction();
            if (vfxPool != null)
            {
                vfxPool.Spawn(FestivalVfxType.CelebrationParticles, origin + Vector3.up * 1.4f, Vector3.up, FestivalUIPalette.Marigold, 0.9f);
            }
        }

        private void HandleToolChanged(ToolType tool)
        {
            if (audioManager != null) audioManager.PlayWeaponSwitch();
        }

        private void HandleJumpOrLand()
        {
            if (audioManager != null) audioManager.PlayFootstep();
        }

        private static Material FindAnyUrpParticleMaterial()
        {
            ParticleSystem[] existing = FindObjectsByType<ParticleSystem>();
            for (int i = 0; i < existing.Length; i++)
            {
                ParticleSystemRenderer r = existing[i].GetComponent<ParticleSystemRenderer>();
                if (r != null && r.sharedMaterial != null)
                {
                    return r.sharedMaterial;
                }
            }

            Renderer any = FindAnyObjectByType<Renderer>();
            return any != null ? any.sharedMaterial : null;
        }
    }
}
