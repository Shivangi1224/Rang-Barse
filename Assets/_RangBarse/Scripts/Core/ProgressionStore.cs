using System;
using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Tracks mastery uses and personal bests for a single equipment item or challenge.
    /// </summary>
    [Serializable]
    public struct MasteryEntry
    {
        public int ItemId;
        public int Uses;
    }

    /// <summary>
    /// Complete WebGL-safe local save payload storing statistics, achievements, cosmetic unlocks,
    /// weapon mastery, personal bests, and tutorial completion status.
    /// </summary>
    [Serializable]
    public class ProgressionSaveData
    {
        public int SaveVersion = 2;
        public int TotalMatchesPlayed;
        public int TotalVictories;
        public int TotalConfirmedTags;
        public int TotalChallengesCompleted;
        public int BestRangScore;
        public int BestStyleScore;
        public int BestJoyScore;
        public int BestChallengeScore;
        public float BestAccuracyPercent;
        public bool TutorialCompleted;
        public int SelectedMode;
        public int SelectedChallenge;
        public List<string> UnlockedAchievements = new List<string>();
        public List<string> UnlockedCosmetics = new List<string>();
        public List<MasteryEntry> WeaponMastery = new List<MasteryEntry>();

        /// <summary>Creates a fresh default progression save payload.</summary>
        public static ProgressionSaveData CreateDefault()
        {
            return new ProgressionSaveData
            {
                SaveVersion = 2,
                UnlockedAchievements = new List<string>(),
                UnlockedCosmetics = new List<string> { "DefaultFestiveTrim" },
                WeaponMastery = new List<MasteryEntry>()
            };
        }
    }

    /// <summary>
    /// Reliable, WebGL-safe local save manager using <see cref="JsonUtility"/> and <see cref="PlayerPrefs"/>.
    /// Recovers gracefully from missing or corrupted save data. Essential weapons are never locked.
    /// </summary>
    public static class ProgressionStore
    {
        private const string SaveKey = "RangBarse_Progression_v2";

        /// <summary>Raised whenever progression data changes.</summary>
        public static event Action OnProgressionChanged;

        private static ProgressionSaveData cached;
        private static bool loaded;

        public static ProgressionSaveData Data
        {
            get
            {
                EnsureLoaded();
                return cached;
            }
        }

        /// <summary>Loads save data safely, recovering cleanly if missing or corrupted.</summary>
        public static ProgressionSaveData EnsureLoaded()
        {
            if (loaded && cached != null)
            {
                return cached;
            }

            loaded = true;
            cached = TryParseOrRecover(PlayerPrefs.GetString(SaveKey, string.Empty));
            return cached;
        }

        /// <summary>Parses raw JSON safely and returns defaults on empty or malformed payloads.</summary>
        public static ProgressionSaveData TryParseOrRecover(string rawJson)
        {
            if (string.IsNullOrWhiteSpace(rawJson))
            {
                return ProgressionSaveData.CreateDefault();
            }

            try
            {
                ProgressionSaveData parsed = JsonUtility.FromJson<ProgressionSaveData>(rawJson);
                if (parsed == null)
                {
                    return ProgressionSaveData.CreateDefault();
                }

                if (parsed.UnlockedAchievements == null) parsed.UnlockedAchievements = new List<string>();
                if (parsed.UnlockedCosmetics == null) parsed.UnlockedCosmetics = new List<string>();
                if (parsed.WeaponMastery == null) parsed.WeaponMastery = new List<MasteryEntry>();
                if (parsed.UnlockedCosmetics.Count == 0) parsed.UnlockedCosmetics.Add("DefaultFestiveTrim");
                return parsed;
            }
            catch (Exception)
            {
                return ProgressionSaveData.CreateDefault();
            }
        }

        public static void SetSelectedMode(GameModeType mode)
        {
            EnsureLoaded();
            cached.SelectedMode = (int)mode;
            Save();
        }

        public static GameModeType GetSelectedMode()
        {
            EnsureLoaded();
            return Enum.IsDefined(typeof(GameModeType), cached.SelectedMode)
                ? (GameModeType)cached.SelectedMode
                : GameModeType.SecretColourWar;
        }

        public static void SetSelectedChallenge(int challengeIndex)
        {
            EnsureLoaded();
            cached.SelectedChallenge = Mathf.Max(0, challengeIndex);
            Save();
        }

        public static int GetSelectedChallenge()
        {
            EnsureLoaded();
            return Mathf.Max(0, cached.SelectedChallenge);
        }

        /// <summary>Records a completed match, updating personal bests, achievements, and cosmetics.</summary>
        public static void RecordMatchResult(
            GameModeType mode,
            bool isVictory,
            int confirmedTags,
            int rangScore,
            int styleScore,
            int joyScore,
            float accuracyPercent)
        {
            EnsureLoaded();
            cached.TotalMatchesPlayed++;
            if (isVictory) cached.TotalVictories++;
            cached.TotalConfirmedTags += Mathf.Max(0, confirmedTags);

            if (mode == GameModeType.ColourChallenges && isVictory)
            {
                cached.TotalChallengesCompleted++;
                if (rangScore > cached.BestChallengeScore) cached.BestChallengeScore = rangScore;
            }

            if (rangScore > cached.BestRangScore) cached.BestRangScore = rangScore;
            if (styleScore > cached.BestStyleScore) cached.BestStyleScore = styleScore;
            if (joyScore > cached.BestJoyScore) cached.BestJoyScore = joyScore;
            if (accuracyPercent > cached.BestAccuracyPercent) cached.BestAccuracyPercent = Mathf.Clamp(accuracyPercent, 0f, 100f);

            UnlockAchievement("FirstSplash");
            if (isVictory) UnlockAchievement("FestivalChampion");
            if (styleScore >= 40)
            {
                UnlockAchievement("StyleIcon");
                UnlockCosmetic("MarigoldCrownTrim");
            }
            if (joyScore >= 25)
            {
                UnlockAchievement("FestivalSpirit");
                UnlockCosmetic("LotusGlowAccent");
            }
            if (confirmedTags >= 2)
            {
                UnlockAchievement("SharpTactician");
                UnlockCosmetic("IndigoBannerTrim");
            }
            if (cached.TotalChallengesCompleted >= 3)
            {
                UnlockAchievement("ChallengeMaster");
                UnlockCosmetic("PrismaticRibbon");
            }

            Save();
        }

        /// <summary>Marks the interactive tutorial complete and grants a commemorative badge.</summary>
        public static void MarkTutorialCompleted()
        {
            EnsureLoaded();
            cached.TutorialCompleted = true;
            UnlockAchievement("CourtyardGraduate");
            UnlockCosmetic("GulalTrailBadge");
            Save();
        }

        /// <summary>Increments mastery count for the given equipment item number (1..33).</summary>
        public static void RecordWeaponUse(int itemNumber)
        {
            if (itemNumber <= 0)
            {
                return;
            }

            EnsureLoaded();
            for (int i = 0; i < cached.WeaponMastery.Count; i++)
            {
                if (cached.WeaponMastery[i].ItemId == itemNumber)
                {
                    MasteryEntry entry = cached.WeaponMastery[i];
                    entry.Uses++;
                    cached.WeaponMastery[i] = entry;
                    if (entry.Uses >= 10) UnlockAchievement("WeaponSpecialist");
                    Save();
                    return;
                }
            }

            cached.WeaponMastery.Add(new MasteryEntry { ItemId = itemNumber, Uses = 1 });
            Save();
        }

        /// <summary>Returns recorded usage count for an equipment item.</summary>
        public static int GetWeaponUses(int itemNumber)
        {
            EnsureLoaded();
            for (int i = 0; i < cached.WeaponMastery.Count; i++)
            {
                if (cached.WeaponMastery[i].ItemId == itemNumber)
                {
                    return cached.WeaponMastery[i].Uses;
                }
            }
            return 0;
        }

        public static bool HasAchievement(string id)
        {
            EnsureLoaded();
            return cached.UnlockedAchievements.Contains(id);
        }

        public static bool HasCosmetic(string id)
        {
            EnsureLoaded();
            return cached.UnlockedCosmetics.Contains(id);
        }

        public static void Save()
        {
            if (cached == null)
            {
                cached = ProgressionSaveData.CreateDefault();
            }

            string json = JsonUtility.ToJson(cached);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
            OnProgressionChanged?.Invoke();
        }

        /// <summary>Clears saved progression back to clean defaults.</summary>
        public static void ResetAll()
        {
            cached = ProgressionSaveData.CreateDefault();
            loaded = true;
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
            OnProgressionChanged?.Invoke();
        }

        private static void UnlockAchievement(string id)
        {
            if (!cached.UnlockedAchievements.Contains(id))
            {
                cached.UnlockedAchievements.Add(id);
            }
        }

        private static void UnlockCosmetic(string id)
        {
            if (!cached.UnlockedCosmetics.Contains(id))
            {
                cached.UnlockedCosmetics.Add(id);
            }
        }
    }
}
