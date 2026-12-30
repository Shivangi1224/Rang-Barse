using System;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Runs short, replayable Colour Challenges (Mode 3) with explicit objective, timer,
    /// win condition, lose condition, score calculation, and zero soft-lock guarantees.
    /// </summary>
    public class ColourChallengeDirector : MonoBehaviour
    {
        private ColourChallengeType activeChallenge = ColourChallengeType.BalloonAccuracy;
        private int targetGoal = 5;
        private int currentProgress;
        private float timeLimitSeconds = 60f;
        private float remainingSeconds;
        private bool isRunning;
        private bool isComplete;
        private bool isVictory;
        private int lastScore;

        /// <summary>Raised when a challenge starts.</summary>
        public event Action<ColourChallengeType> OnChallengeStarted;

        /// <summary>Raised whenever progress updates (current, goal).</summary>
        public event Action<int, int> OnProgressChanged;

        /// <summary>Raised when the challenge concludes (victory, score).</summary>
        public event Action<bool, int> OnChallengeCompleted;

        public ColourChallengeType ActiveChallenge => activeChallenge;
        public int CurrentProgress => currentProgress;
        public int TargetGoal => targetGoal;
        public float RemainingSeconds => remainingSeconds;
        public bool IsRunning => isRunning;
        public bool IsComplete => isComplete;
        public bool IsVictory => isVictory;
        public int LastScore => lastScore;

        /// <summary>Returns a concise player-facing title for each challenge.</summary>
        public static string GetTitle(ColourChallengeType type)
        {
            switch (type)
            {
                case ColourChallengeType.BalloonAccuracy: return "Balloon Accuracy";
                case ColourChallengeType.GulalPainting: return "Gulal Rivals";
                case ColourChallengeType.TimedTargetTagging: return "Timed Target Tagging";
                case ColourChallengeType.DripChainReaction: return "Rapid Saturation";
                case ColourChallengeType.StealthMission: return "Stealth Courtyard";
                default: return "Colour Challenge";
            }
        }

        /// <summary>Returns a concise player-facing objective description for each challenge.</summary>
        public static string GetObjectiveText(ColourChallengeType type)
        {
            switch (type)
            {
                case ColourChallengeType.BalloonAccuracy: return "Hit 5 rival competitors with Water Balloons before time runs out.";
                case ColourChallengeType.GulalPainting: return "Colour 6 rival body zones using dry gulal.";
                case ColourChallengeType.TimedTargetTagging: return "Land 3 clean rival torso tags within 45 seconds.";
                case ColourChallengeType.DripChainReaction: return "Reach 3 rival saturation eliminations before time runs out.";
                case ColourChallengeType.StealthMission: return "Complete 2 rear-approach rival tags without being spotted.";
                default: return "Colour rival competitors before time runs out.";
            }
        }

        /// <summary>Starts the requested challenge cleanly from zero progress.</summary>
        public void StartChallenge(ColourChallengeType type)
        {
            activeChallenge = type;
            currentProgress = 0;
            isRunning = true;
            isComplete = false;
            isVictory = false;
            lastScore = 0;

            switch (type)
            {
                case ColourChallengeType.BalloonAccuracy:
                    targetGoal = 5;
                    timeLimitSeconds = 60f;
                    break;
                case ColourChallengeType.GulalPainting:
                    targetGoal = 6;
                    timeLimitSeconds = 60f;
                    break;
                case ColourChallengeType.TimedTargetTagging:
                    targetGoal = 3;
                    timeLimitSeconds = 45f;
                    break;
                case ColourChallengeType.DripChainReaction:
                    targetGoal = 3;
                    timeLimitSeconds = 75f;
                    break;
                case ColourChallengeType.StealthMission:
                    targetGoal = 2;
                    timeLimitSeconds = 75f;
                    break;
            }

            remainingSeconds = timeLimitSeconds;
            OnChallengeStarted?.Invoke(activeChallenge);
            OnProgressChanged?.Invoke(currentProgress, targetGoal);
        }

        /// <summary>Advances the challenge objective by the given step count.</summary>
        public void RecordProgress(int amount = 1)
        {
            if (!isRunning || isComplete || amount <= 0)
            {
                return;
            }

            currentProgress = Mathf.Min(targetGoal, currentProgress + amount);
            OnProgressChanged?.Invoke(currentProgress, targetGoal);

            if (currentProgress >= targetGoal)
            {
                CompleteChallenge(true);
            }
        }

        /// <summary>Fails the challenge immediately (e.g. spotted in Stealth Mission).</summary>
        public void FailChallenge()
        {
            if (!isRunning || isComplete)
            {
                return;
            }

            CompleteChallenge(false);
        }

        /// <summary>Ticks the challenge countdown safely (prevents soft locks).</summary>
        public void Tick(float deltaTime)
        {
            if (!isRunning || isComplete || deltaTime <= 0f)
            {
                return;
            }

            remainingSeconds = Mathf.Max(0f, remainingSeconds - deltaTime);
            if (remainingSeconds <= 0f)
            {
                CompleteChallenge(false);
            }
        }

        private void Update()
        {
            if (Time.timeScale > 0f)
            {
                Tick(Time.deltaTime);
            }
        }

        private void CompleteChallenge(bool victory)
        {
            isRunning = false;
            isComplete = true;
            isVictory = victory;

            int timeBonus = victory ? Mathf.RoundToInt(remainingSeconds * 4f) : 0;
            lastScore = currentProgress * 50 + timeBonus;

            ProgressionStore.RecordMatchResult(
                GameModeType.ColourChallenges,
                victory,
                currentProgress,
                lastScore,
                victory ? 30 : 10,
                victory ? 25 : 10,
                targetGoal > 0 ? (currentProgress * 100f / targetGoal) : 0f);

            OnChallengeCompleted?.Invoke(victory, lastScore);
        }
    }
}
