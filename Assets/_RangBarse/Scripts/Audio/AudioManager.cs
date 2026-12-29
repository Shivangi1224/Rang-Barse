using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Audio
{
    /// <summary>
    /// Adaptive multi-layer festival music controller and SFX player for Rang Barse.
    /// Preserves all user-supplied clip slots while automatically filling unassigned slots with
    /// original, royalty-free procedural festival stems and SFX from <see cref="ProceduralFestivalAudioLibrary"/>.
    /// Responds to both Classic match phases and Secret Colour War intensity states.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private float musicCrossfadeSpeed = 1.6f;

        [Header("Three Music Layers (Assign User-Supplied Clips)")]
        [SerializeField] private AudioClip dustMusicClip;
        [SerializeField] private AudioClip waterMusicClip;
        [SerializeField] private AudioClip festivalMusicClip;

        [Header("Extended Adaptive Music Layers (Optional Overrides)")]
        [SerializeField] private AudioClip crowdAmbienceClip;
        [SerializeField] private AudioClip intensityPulseClip;

        [Header("Sound Effects (Assign User-Supplied Clips)")]
        [SerializeField] private AudioClip throwClip;
        [SerializeField] private AudioClip streamLoopClip;
        [SerializeField] private AudioClip burstClip;
        [SerializeField] private AudioClip dripTickClip;
        [SerializeField] private AudioClip cheerClip;
        [SerializeField] private AudioClip shutterClip;
        [SerializeField] private AudioClip dholClip;

        [Header("Secret Colour War Stingers (Optional)")]
        [SerializeField] private AudioClip bountyAlertClip;
        [SerializeField] private AudioClip tagConfirmedClip;
        [SerializeField] private AudioClip freezeClip;
        [SerializeField] private AudioClip purgeStartClip;

        [Header("Extended Festival SFX (Optional Overrides)")]
        [SerializeField] private AudioClip waterShotClip;
        [SerializeField] private AudioClip waterSplashClip;
        [SerializeField] private AudioClip balloonBurstClip;
        [SerializeField] private AudioClip gulalCloudClip;
        [SerializeField] private AudioClip colourBombClip;
        [SerializeField] private AudioClip smokeDeployClip;
        [SerializeField] private AudioClip weaponSwitchClip;
        [SerializeField] private AudioClip refillClip;
        [SerializeField] private AudioClip footstepClip;
        [SerializeField] private AudioClip crowdReactionClip;
        [SerializeField] private AudioClip missionCompleteClip;
        [SerializeField] private AudioClip missionFailureClip;
        [SerializeField] private AudioClip menuClickClip;
        [SerializeField] private AudioClip victoryClip;
        [SerializeField] private AudioClip defeatClip;

        private readonly ProceduralFestivalAudioLibrary proceduralLibrary = new ProceduralFestivalAudioLibrary();

        private AudioSource dustSource;
        private AudioSource waterSource;
        private AudioSource festivalSource;
        private AudioSource crowdSource;
        private AudioSource intensitySource;
        private AudioSource sfxSource;
        private AudioSource streamSource;

        private float musicVolume = 0.8f;
        private float effectsVolume = 0.8f;
        private float targetDustWeight = 0.8f;
        private float targetWaterWeight;
        private float targetFestivalWeight;
        private float targetCrowdWeight = 0.25f;
        private float targetIntensityWeight;
        private MusicIntensityState intensityState = MusicIntensityState.Exploration;
        private float combatDecayTimer;

        public float MusicVolume => musicVolume;
        public float EffectsVolume => effectsVolume;
        public MusicIntensityState IntensityState => intensityState;

        private void Awake()
        {
            proceduralLibrary.EnsureGenerated();

            // Fill only unassigned slots with royalty-free procedural audio so user clips always win.
            if (dustMusicClip == null) dustMusicClip = proceduralLibrary.DholLoop;
            if (waterMusicClip == null) waterMusicClip = proceduralLibrary.PercussionLoop;
            if (festivalMusicClip == null) festivalMusicClip = proceduralLibrary.MelodyLoop;
            if (crowdAmbienceClip == null) crowdAmbienceClip = proceduralLibrary.CrowdAmbienceLoop;
            if (intensityPulseClip == null) intensityPulseClip = proceduralLibrary.IntensityPulseLoop;

            if (throwClip == null) throwClip = proceduralLibrary.WaterShot;
            if (streamLoopClip == null) streamLoopClip = proceduralLibrary.StreamLoop;
            if (burstClip == null) burstClip = proceduralLibrary.BalloonBurst;
            if (dripTickClip == null) dripTickClip = proceduralLibrary.WaterSplash;
            if (cheerClip == null) cheerClip = proceduralLibrary.CrowdReaction;
            if (shutterClip == null) shutterClip = proceduralLibrary.Shutter;
            if (dholClip == null) dholClip = proceduralLibrary.ColourBomb;

            if (bountyAlertClip == null) bountyAlertClip = proceduralLibrary.MissionComplete;
            if (tagConfirmedClip == null) tagConfirmedClip = proceduralLibrary.MissionComplete;
            if (freezeClip == null) freezeClip = proceduralLibrary.MissionFailure;
            if (purgeStartClip == null) purgeStartClip = proceduralLibrary.Victory;

            if (waterShotClip == null) waterShotClip = proceduralLibrary.WaterShot;
            if (waterSplashClip == null) waterSplashClip = proceduralLibrary.WaterSplash;
            if (balloonBurstClip == null) balloonBurstClip = proceduralLibrary.BalloonBurst;
            if (gulalCloudClip == null) gulalCloudClip = proceduralLibrary.GulalCloud;
            if (colourBombClip == null) colourBombClip = proceduralLibrary.ColourBomb;
            if (smokeDeployClip == null) smokeDeployClip = proceduralLibrary.SmokeDeploy;
            if (weaponSwitchClip == null) weaponSwitchClip = proceduralLibrary.WeaponSwitch;
            if (refillClip == null) refillClip = proceduralLibrary.Refill;
            if (footstepClip == null) footstepClip = proceduralLibrary.Footstep;
            if (crowdReactionClip == null) crowdReactionClip = proceduralLibrary.CrowdReaction;
            if (missionCompleteClip == null) missionCompleteClip = proceduralLibrary.MissionComplete;
            if (missionFailureClip == null) missionFailureClip = proceduralLibrary.MissionFailure;
            if (menuClickClip == null) menuClickClip = proceduralLibrary.MenuClick;
            if (victoryClip == null) victoryClip = proceduralLibrary.Victory;
            if (defeatClip == null) defeatClip = proceduralLibrary.Defeat;

            dustSource = CreateSource("Music_Dhol", dustMusicClip, true);
            waterSource = CreateSource("Music_Percussion", waterMusicClip, true);
            festivalSource = CreateSource("Music_Melody", festivalMusicClip, true);
            crowdSource = CreateSource("Music_CrowdAmbience", crowdAmbienceClip, true);
            intensitySource = CreateSource("Music_IntensityPulse", intensityPulseClip, true);
            sfxSource = CreateSource("SFX_OneShot", null, false);
            streamSource = CreateSource("SFX_StreamLoop", streamLoopClip, true);

            if (dustSource.clip != null) dustSource.Play();
            if (waterSource.clip != null) waterSource.Play();
            if (festivalSource.clip != null) festivalSource.Play();
            if (crowdSource.clip != null) crowdSource.Play();
            if (intensitySource.clip != null) intensitySource.Play();

            if (gameManager != null)
            {
                gameManager.OnStateChanged += HandleStateChanged;
                HandleStateChanged(gameManager.CurrentState);
            }
            else
            {
                ApplyIntensityMix();
            }
        }

        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= HandleStateChanged;
            }
        }

        /// <summary>Sets Music volume (0..1) controlling all three music layers.</summary>
        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
        }

        /// <summary>Sets Effects volume (0..1) controlling all SFX and looping stream audio.</summary>
        public void SetEffectsVolume(float value)
        {
            effectsVolume = Mathf.Clamp01(value);
            if (streamSource != null)
            {
                streamSource.volume = effectsVolume;
            }
        }

        public void PlayThrow() => PlaySfx(throwClip, 0.78f);
        public void PlayBurst() => PlaySfx(burstClip, 0.85f);
        public void PlayDripTick() => PlaySfx(dripTickClip, 0.65f);
        public void PlayCheer() => PlaySfx(cheerClip, 0.75f);
        public void PlayShutter() => PlaySfx(shutterClip, 0.90f);
        public void PlayDhol() => PlaySfx(dholClip, 0.82f);
        public void PlayBountyAlert() => PlaySfx(bountyAlertClip, 0.88f);
        public void PlayTagConfirmed() => PlaySfx(tagConfirmedClip, 0.88f);
        public void PlayFreeze() => PlaySfx(freezeClip, 0.80f);
        public void PlayPurgeStart() => PlaySfx(purgeStartClip, 0.92f);

        public void PlayWaterShot() => PlaySfx(waterShotClip, 0.72f);
        public void PlayWaterSplash() => PlaySfx(waterSplashClip, 0.70f);
        public void PlayBalloonBurst() => PlaySfx(balloonBurstClip, 0.86f);
        public void PlayGulalCloud() => PlaySfx(gulalCloudClip, 0.76f);
        public void PlayColourBomb() => PlaySfx(colourBombClip, 0.86f);
        public void PlaySmokeDeploy() => PlaySfx(smokeDeployClip, 0.74f);
        public void PlayWeaponSwitch() => PlaySfx(weaponSwitchClip, 0.55f);
        public void PlayRefill() => PlaySfx(refillClip, 0.72f);
        public void PlayFootstep() => PlaySfx(footstepClip, 0.36f);
        public void PlayCrowdReaction() => PlaySfx(crowdReactionClip, 0.72f);
        public void PlayMissionComplete() => PlaySfx(missionCompleteClip, 0.85f);
        public void PlayMissionFailure() => PlaySfx(missionFailureClip, 0.78f);
        public void PlayMenuClick() => PlaySfx(menuClickClip, 0.55f);
        public void PlayVictory() => PlaySfx(victoryClip, 0.90f);
        public void PlayDefeat() => PlaySfx(defeatClip, 0.78f);

        /// <summary>Updates the adaptive music intensity state (Exploration, Pursuit, Combat, Bounty, Final Duel).</summary>
        public void SetIntensityState(MusicIntensityState state, float holdSeconds = 0f)
        {
            intensityState = state;
            if (state == MusicIntensityState.Combat && holdSeconds > 0f)
            {
                combatDecayTimer = Mathf.Max(combatDecayTimer, holdSeconds);
            }
            ApplyIntensityMix();
        }

        /// <summary>Stops looping streams and restores baseline Exploration mix between matches.</summary>
        public void ResetAudioState()
        {
            SetStreamLoopActive(false);
            combatDecayTimer = 0f;
            intensityState = MusicIntensityState.Exploration;
            ApplyIntensityMix();
        }

        /// <summary>Starts or stops the looping pichkari stream SFX.</summary>
        public void SetStreamLoopActive(bool active)
        {
            if (streamSource == null || streamLoopClip == null)
            {
                return;
            }

            streamSource.volume = effectsVolume;
            if (active && !streamSource.isPlaying)
            {
                streamSource.Play();
            }
            else if (!active && streamSource.isPlaying)
            {
                streamSource.Stop();
            }
        }

        /// <summary>Wires the GameManager reference in code.</summary>
        public void Configure(GameManager gm)
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= HandleStateChanged;
            }
            gameManager = gm;
            if (gameManager != null && isActiveAndEnabled)
            {
                gameManager.OnStateChanged += HandleStateChanged;
                HandleStateChanged(gameManager.CurrentState);
            }
        }

        private void HandleStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Dust:
                    intensityState = MusicIntensityState.Exploration;
                    combatDecayTimer = 0f;
                    targetDustWeight = 0.85f;
                    targetWaterWeight = 0.25f;
                    targetFestivalWeight = 0.15f;
                    targetCrowdWeight = 0.25f;
                    targetIntensityWeight = 0f;
                    break;
                case GameState.Water:
                    targetDustWeight = 0.70f;
                    targetWaterWeight = 0.65f;
                    targetFestivalWeight = 0.45f;
                    targetCrowdWeight = 0.35f;
                    targetIntensityWeight = 0.25f;
                    break;
                case GameState.Festival:
                    targetDustWeight = 0.85f;
                    targetWaterWeight = 0.80f;
                    targetFestivalWeight = 0.85f;
                    targetCrowdWeight = 0.55f;
                    targetIntensityWeight = 0.55f;
                    PlayDhol();
                    break;
                case GameState.Photo:
                case GameState.Results:
                    targetDustWeight = 0.35f;
                    targetWaterWeight = 0.20f;
                    targetFestivalWeight = 0.55f;
                    targetCrowdWeight = 0.50f;
                    targetIntensityWeight = 0f;
                    SetStreamLoopActive(false);
                    break;
                default:
                    targetDustWeight = 0.55f;
                    targetWaterWeight = 0.20f;
                    targetFestivalWeight = 0.40f;
                    targetCrowdWeight = 0.18f;
                    targetIntensityWeight = 0f;
                    SetStreamLoopActive(false);
                    break;
            }
        }

        private void ApplyIntensityMix()
        {
            switch (intensityState)
            {
                case MusicIntensityState.Exploration:
                    targetDustWeight = 0.65f;
                    targetWaterWeight = 0.25f;
                    targetFestivalWeight = 0.35f;
                    targetCrowdWeight = 0.22f;
                    targetIntensityWeight = 0f;
                    break;
                case MusicIntensityState.TargetPursuit:
                    targetDustWeight = 0.80f;
                    targetWaterWeight = 0.55f;
                    targetFestivalWeight = 0.50f;
                    targetCrowdWeight = 0.32f;
                    targetIntensityWeight = 0.38f;
                    break;
                case MusicIntensityState.Combat:
                    targetDustWeight = 0.90f;
                    targetWaterWeight = 0.78f;
                    targetFestivalWeight = 0.70f;
                    targetCrowdWeight = 0.45f;
                    targetIntensityWeight = 0.72f;
                    break;
                case MusicIntensityState.BountyEvent:
                    targetDustWeight = 0.95f;
                    targetWaterWeight = 0.85f;
                    targetFestivalWeight = 0.85f;
                    targetCrowdWeight = 0.60f;
                    targetIntensityWeight = 0.85f;
                    break;
                case MusicIntensityState.FinalDuel:
                    targetDustWeight = 1.0f;
                    targetWaterWeight = 0.95f;
                    targetFestivalWeight = 0.95f;
                    targetCrowdWeight = 0.70f;
                    targetIntensityWeight = 1.0f;
                    break;
            }
        }

        private void Update()
        {
            if (combatDecayTimer > 0f && Time.timeScale > 0f)
            {
                combatDecayTimer -= Time.deltaTime;
                if (combatDecayTimer <= 0f && intensityState == MusicIntensityState.Combat)
                {
                    intensityState = MusicIntensityState.TargetPursuit;
                    ApplyIntensityMix();
                }
            }

            bool paused = Time.timeScale <= 0f;
            float pauseDuck = paused ? 0.32f : 1.0f;
            float step = musicCrossfadeSpeed * Time.unscaledDeltaTime;

            if (paused && streamSource != null && streamSource.isPlaying)
            {
                streamSource.Pause();
            }

            if (dustSource != null) dustSource.volume = Mathf.MoveTowards(dustSource.volume, targetDustWeight * musicVolume * pauseDuck, step);
            if (waterSource != null) waterSource.volume = Mathf.MoveTowards(waterSource.volume, targetWaterWeight * musicVolume * pauseDuck, step);
            if (festivalSource != null) festivalSource.volume = Mathf.MoveTowards(festivalSource.volume, targetFestivalWeight * musicVolume * pauseDuck, step);
            if (crowdSource != null) crowdSource.volume = Mathf.MoveTowards(crowdSource.volume, targetCrowdWeight * musicVolume * pauseDuck, step);
            if (intensitySource != null) intensitySource.volume = Mathf.MoveTowards(intensitySource.volume, targetIntensityWeight * musicVolume * pauseDuck, step);
        }

        private void PlaySfx(AudioClip clip, float gain)
        {
            if (sfxSource == null || clip == null || effectsVolume <= 0.001f)
            {
                return;
            }

            sfxSource.PlayOneShot(clip, effectsVolume * gain);
        }

        private AudioSource CreateSource(string childName, AudioClip clip, bool loop)
        {
            GameObject go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            AudioSource src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 0f;
            src.clip = clip;
            src.volume = 0f;
            return src;
        }
    }
}
