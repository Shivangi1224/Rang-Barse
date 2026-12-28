using System;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Serializable player preferences and best-match records saved via <see cref="PlayerPrefs"/>
    /// for full WebGL compatibility (no <c>System.IO</c> file access).
    /// </summary>
    [Serializable]
    public struct SaveData
    {
        public float MusicVolume;
        public float EffectsVolume;
        public int PreferredMode;
        public int BestRangScore;
        public int BestStyleScore;
        public int BestConfirmedTags;
        public int ClassicMatchesPlayed;
        public int SecretWarMatchesPlayed;

        /// <summary>Returns default initial save values.</summary>
        public static SaveData CreateDefault()
        {
            return new SaveData
            {
                MusicVolume = 0.8f,
                EffectsVolume = 0.8f,
                PreferredMode = (int)GameModeType.ClassicFestival,
                BestRangScore = 0,
                BestStyleScore = 0,
                BestConfirmedTags = 0,
                ClassicMatchesPlayed = 0,
                SecretWarMatchesPlayed = 0
            };
        }
    }

    /// <summary>
    /// WebGL-safe persistence layer storing audio levels, preferred mode, and personal bests
    /// using <see cref="JsonUtility"/> and <see cref="PlayerPrefs"/>.
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        private const string SaveKey = "RangBarse_SaveData_v1";

        private SaveData cachedData = SaveData.CreateDefault();
        private bool isLoaded;

        public SaveData Data
        {
            get
            {
                EnsureLoaded();
                return cachedData;
            }
        }

        private void Awake()
        {
            EnsureLoaded();
        }

        /// <summary>Loads persisted data from PlayerPrefs or initializes defaults.</summary>
        public SaveData Load()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                string json = PlayerPrefs.GetString(SaveKey, string.Empty);
                if (!string.IsNullOrEmpty(json))
                {
                    try
                    {
                        cachedData = JsonUtility.FromJson<SaveData>(json);
                        isLoaded = true;
                        return cachedData;
                    }
                    catch (Exception)
                    {
                        cachedData = SaveData.CreateDefault();
                    }
                }
            }
            else
            {
                cachedData = SaveData.CreateDefault();
            }

            isLoaded = true;
            return cachedData;
        }

        /// <summary>Writes the current save data snapshot to PlayerPrefs.</summary>
        public void Save()
        {
            EnsureLoaded();
            string json = JsonUtility.ToJson(cachedData);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        /// <summary>Updates and persists music/effects audio volumes.</summary>
        public void SaveAudioVolumes(float musicVolume, float effectsVolume)
        {
            EnsureLoaded();
            cachedData.MusicVolume = Mathf.Clamp01(musicVolume);
            cachedData.EffectsVolume = Mathf.Clamp01(effectsVolume);
            Save();
        }

        /// <summary>Updates and persists the player's last selected game mode.</summary>
        public void SavePreferredMode(GameModeType mode)
        {
            EnsureLoaded();
            cachedData.PreferredMode = (int)mode;
            Save();
        }

        /// <summary>Records match results if they beat existing personal bests.</summary>
        public void RecordMatchResult(GameModeType mode, int rangScore, int styleScore, int confirmedTags)
        {
            EnsureLoaded();

            if (mode == GameModeType.ClassicFestival)
            {
                cachedData.ClassicMatchesPlayed++;
            }
            else
            {
                cachedData.SecretWarMatchesPlayed++;
            }

            if (rangScore > cachedData.BestRangScore) cachedData.BestRangScore = rangScore;
            if (styleScore > cachedData.BestStyleScore) cachedData.BestStyleScore = styleScore;
            if (confirmedTags > cachedData.BestConfirmedTags) cachedData.BestConfirmedTags = confirmedTags;

            Save();
        }

        /// <summary>Resets all stored progress back to defaults.</summary>
        public void ResetAll()
        {
            cachedData = SaveData.CreateDefault();
            isLoaded = true;
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }

        private void EnsureLoaded()
        {
            if (!isLoaded)
            {
                Load();
            }
        }
    }
}
