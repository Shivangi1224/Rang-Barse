using System;
using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Persists player UI, audio, display, input sensitivity, and accessibility settings
    /// using <see cref="PlayerPrefs"/> and broadcasts changes to active UI and gameplay systems.
    /// </summary>
    public static class UISettingsStore
    {
        private const string KeyMasterVol = "rb_ui_master_vol";
        private const string KeyMusicVol = "rb_ui_music_vol";
        private const string KeySfxVol = "rb_ui_sfx_vol";
        private const string KeySensitivity = "rb_ui_sensitivity";
        private const string KeyQuality = "rb_ui_quality";
        private const string KeyFullscreen = "rb_ui_fullscreen";
        private const string KeyUiScale = "rb_ui_scale";
        private const string KeyReducedEffects = "rb_ui_reduced_fx";

        /// <summary>Raised whenever any setting is updated.</summary>
        public static event Action OnSettingsChanged;

        public static float MasterVolume { get; private set; } = 0.9f;
        public static float MusicVolume { get; private set; } = 0.75f;
        public static float EffectsVolume { get; private set; } = 0.85f;
        public static float MouseSensitivity { get; private set; } = 1.0f;
        public static int GraphicsQuality { get; private set; } = 2;
        public static bool IsFullscreen { get; private set; } = true;
        public static float UiScale { get; private set; } = 1.0f;
        public static bool ReducedScreenEffects { get; private set; }

        private static bool loaded;

        /// <summary>Loads persisted settings once and applies audio/display state.</summary>
        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            MasterVolume = PlayerPrefs.GetFloat(KeyMasterVol, 0.9f);
            MusicVolume = PlayerPrefs.GetFloat(KeyMusicVol, 0.75f);
            EffectsVolume = PlayerPrefs.GetFloat(KeySfxVol, 0.85f);
            MouseSensitivity = PlayerPrefs.GetFloat(KeySensitivity, 1.0f);
            GraphicsQuality = Mathf.Clamp(
                PlayerPrefs.GetInt(KeyQuality, Mathf.Max(0, QualitySettings.GetQualityLevel())),
                0,
                Mathf.Max(0, QualitySettings.names.Length - 1));
            IsFullscreen = PlayerPrefs.GetInt(KeyFullscreen, Screen.fullScreen ? 1 : 0) == 1;
            UiScale = Mathf.Clamp(PlayerPrefs.GetFloat(KeyUiScale, 1.0f), 0.85f, 1.25f);
            ReducedScreenEffects = PlayerPrefs.GetInt(KeyReducedEffects, 0) == 1;
            ApplyAudio();
        }

        public static void SetMasterVolume(float value)
        {
            EnsureLoaded();
            MasterVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeyMasterVol, MasterVolume);
            ApplyAudio();
            Notify();
        }

        public static void SetMusicVolume(float value)
        {
            EnsureLoaded();
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeyMusicVol, MusicVolume);
            Notify();
        }

        public static void SetEffectsVolume(float value)
        {
            EnsureLoaded();
            EffectsVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeySfxVol, EffectsVolume);
            Notify();
        }

        public static void SetMouseSensitivity(float value)
        {
            EnsureLoaded();
            MouseSensitivity = Mathf.Clamp(value, 0.35f, 2.5f);
            PlayerPrefs.SetFloat(KeySensitivity, MouseSensitivity);
            Notify();
        }

        public static void SetGraphicsQuality(int levelIndex)
        {
            EnsureLoaded();
            int maxIndex = Mathf.Max(0, QualitySettings.names.Length - 1);
            GraphicsQuality = Mathf.Clamp(levelIndex, 0, maxIndex);
            QualitySettings.SetQualityLevel(GraphicsQuality, true);
            PlayerPrefs.SetInt(KeyQuality, GraphicsQuality);
            Notify();
        }

        public static void SetFullscreen(bool fullscreen)
        {
            EnsureLoaded();
            IsFullscreen = fullscreen;
            Screen.fullScreen = fullscreen;
            PlayerPrefs.SetInt(KeyFullscreen, fullscreen ? 1 : 0);
            Notify();
        }

        public static void SetUiScale(float value)
        {
            EnsureLoaded();
            UiScale = Mathf.Clamp(value, 0.85f, 1.25f);
            PlayerPrefs.SetFloat(KeyUiScale, UiScale);
            Notify();
        }

        public static void SetReducedScreenEffects(bool reduced)
        {
            EnsureLoaded();
            ReducedScreenEffects = reduced;
            PlayerPrefs.SetInt(KeyReducedEffects, reduced ? 1 : 0);
            Notify();
        }

        /// <summary>Restores default accessibility, audio, sensitivity, and visual settings.</summary>
        public static void ResetDefaults()
        {
            MasterVolume = 0.9f;
            MusicVolume = 0.75f;
            EffectsVolume = 0.85f;
            MouseSensitivity = 1.0f;
            GraphicsQuality = Mathf.Max(0, QualitySettings.names.Length - 1);
            IsFullscreen = true;
            UiScale = 1.0f;
            ReducedScreenEffects = false;

            PlayerPrefs.SetFloat(KeyMasterVol, MasterVolume);
            PlayerPrefs.SetFloat(KeyMusicVol, MusicVolume);
            PlayerPrefs.SetFloat(KeySfxVol, EffectsVolume);
            PlayerPrefs.SetFloat(KeySensitivity, MouseSensitivity);
            PlayerPrefs.SetInt(KeyQuality, GraphicsQuality);
            PlayerPrefs.SetInt(KeyFullscreen, 1);
            PlayerPrefs.SetFloat(KeyUiScale, UiScale);
            PlayerPrefs.SetInt(KeyReducedEffects, 0);
            PlayerPrefs.Save();

            ApplyAudio();
            QualitySettings.SetQualityLevel(GraphicsQuality, true);
            Notify();
        }

        private static void ApplyAudio()
        {
            AudioListener.volume = MasterVolume;
        }

        private static void Notify()
        {
            PlayerPrefs.Save();
            OnSettingsChanged?.Invoke();
        }
    }
}
