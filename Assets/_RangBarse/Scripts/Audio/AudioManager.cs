using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Audio
{
    /// <summary>
    /// Three-layer phase-reactive music controller and SFX player for Rang Barse.
    /// Music and Effects sliders control every source routed through this manager.
    /// Clip slots are intentionally left unassigned until user-supplied audio files are imported.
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

        private AudioSource dustSource;
        private AudioSource waterSource;
        private AudioSource festivalSource;
        private AudioSource sfxSource;
        private AudioSource streamSource;

        private float musicVolume = 0.8f;
        private float effectsVolume = 0.8f;
        private float targetDustWeight = 1f;
        private float targetWaterWeight;
        private float targetFestivalWeight;

        public float MusicVolume => musicVolume;
        public float EffectsVolume => effectsVolume;

        private void Awake()
        {
            dustSource = CreateSource("Music_Dust", dustMusicClip, true);
            waterSource = CreateSource("Music_Water", waterMusicClip, true);
            festivalSource = CreateSource("Music_Festival", festivalMusicClip, true);
            sfxSource = CreateSource("SFX_OneShot", null, false);
            streamSource = CreateSource("SFX_StreamLoop", streamLoopClip, true);

            if (dustSource.clip != null) dustSource.Play();
            if (waterSource.clip != null) waterSource.Play();
            if (festivalSource.clip != null) festivalSource.Play();

            if (gameManager != null)
            {
                gameManager.OnStateChanged += HandleStateChanged;
                HandleStateChanged(gameManager.CurrentState);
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

        public void PlayThrow() => PlaySfx(throwClip, 0.85f);
        public void PlayBurst() => PlaySfx(burstClip, 0.95f);
        public void PlayDripTick() => PlaySfx(dripTickClip, 0.70f);
        public void PlayCheer() => PlaySfx(cheerClip, 0.80f);
        public void PlayShutter() => PlaySfx(shutterClip, 1.0f);
        public void PlayDhol() => PlaySfx(dholClip, 0.95f);
        public void PlayBountyAlert() => PlaySfx(bountyAlertClip, 0.95f);
        public void PlayTagConfirmed() => PlaySfx(tagConfirmedClip, 0.90f);
        public void PlayFreeze() => PlaySfx(freezeClip, 0.85f);
        public void PlayPurgeStart() => PlaySfx(purgeStartClip, 1.0f);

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
                    targetDustWeight = 1f;
                    targetWaterWeight = 0f;
                    targetFestivalWeight = 0f;
                    break;
                case GameState.Water:
                    targetDustWeight = 0.25f;
                    targetWaterWeight = 1f;
                    targetFestivalWeight = 0f;
                    break;
                case GameState.Festival:
                    targetDustWeight = 0.15f;
                    targetWaterWeight = 0.45f;
                    targetFestivalWeight = 1f;
                    PlayDhol();
                    break;
                case GameState.Photo:
                case GameState.Results:
                    targetDustWeight = 0.35f;
                    targetWaterWeight = 0.2f;
                    targetFestivalWeight = 0.35f;
                    SetStreamLoopActive(false);
                    break;
                default:
                    targetDustWeight = 0.6f;
                    targetWaterWeight = 0f;
                    targetFestivalWeight = 0f;
                    SetStreamLoopActive(false);
                    break;
            }
        }

        private void Update()
        {
            float step = musicCrossfadeSpeed * Time.unscaledDeltaTime;
            if (dustSource != null) dustSource.volume = Mathf.MoveTowards(dustSource.volume, targetDustWeight * musicVolume, step);
            if (waterSource != null) waterSource.volume = Mathf.MoveTowards(waterSource.volume, targetWaterWeight * musicVolume, step);
            if (festivalSource != null) festivalSource.volume = Mathf.MoveTowards(festivalSource.volume, targetFestivalWeight * musicVolume, step);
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
