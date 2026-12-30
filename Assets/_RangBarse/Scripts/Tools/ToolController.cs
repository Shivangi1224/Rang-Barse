using System;
using RangBarse.Player;
using RangBarse.UI;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Coordinates active tool selection across keys 1–4, mouse scroll wheel, and gamepad bumpers.
    /// </summary>
    public class ToolController : MonoBehaviour
    {
        private const int ToolCount = 4;

        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private GulalPouchThrower pouchThrower;
        [SerializeField] private PichkariTool pichkariTool;
        [SerializeField] private WaterBalloonTool waterBalloonTool;
        [SerializeField] private BucketDumpTool bucketDumpTool;
        [SerializeField] private ToolType startingTool = ToolType.Pouch;
        [SerializeField] private ScoreToastPool toastPool;

        private readonly bool[] unlockedTools = { true, true, true, true };
        private ToolType activeTool;
        private bool suppressedByRouter;

        /// <summary>Raised whenever the active tool slot changes.</summary>
        public event Action<ToolType> OnToolChanged;

        /// <summary>Raised when the player tries to select a tool that is still locked.</summary>
        public event Action<ToolType> OnLockedToolAttempted;

        public ToolType ActiveTool => activeTool;
        public bool IsSuppressedByRouter => suppressedByRouter;

        /// <summary>Deactivates classic tools when <see cref="CombatInputRouter"/> routes input to modular weapons.</summary>
        public void SetExternalRouterSuppressed(bool suppressed)
        {
            suppressedByRouter = suppressed;
            if (suppressed)
            {
                if (pouchThrower != null) pouchThrower.SetToolActive(false);
                if (pichkariTool != null) pichkariTool.SetToolActive(false);
                if (waterBalloonTool != null) waterBalloonTool.SetToolActive(false);
                if (bucketDumpTool != null) bucketDumpTool.SetToolActive(false);
            }
            else
            {
                SelectTool(activeTool, true);
            }
        }

        /// <summary>Returns whether the given tool slot is currently unlocked by the match phase.</summary>
        public bool IsToolUnlocked(ToolType tool)
        {
            return unlockedTools[(int)tool];
        }

        /// <summary>Locks or unlocks tool slots for the player and falls back to Pouch if active tool becomes locked.</summary>
        public void SetUnlockedTools(bool pouch, bool pichkari, bool balloon, bool bucket)
        {
            unlockedTools[(int)ToolType.Pouch] = pouch;
            unlockedTools[(int)ToolType.Pichkari] = pichkari;
            unlockedTools[(int)ToolType.WaterBalloon] = balloon;
            unlockedTools[(int)ToolType.Bucket] = bucket;

            if (!IsToolUnlocked(activeTool))
            {
                SelectTool(ToolType.Pouch, true);
            }
        }

        private void Start()
        {
            SelectTool(startingTool, true);
        }

        private void Update()
        {
            if (inputReader == null || suppressedByRouter)
            {
                return;
            }

            if (inputReader.ConsumeSelectToolIndex(out int requestedIndex))
            {
                SelectTool((ToolType)Mathf.Clamp(requestedIndex, 0, ToolCount - 1));
                return;
            }

            int cycleDelta = inputReader.ConsumeToolCycleDelta();
            if (cycleDelta != 0)
            {
                for (int step = 1; step <= ToolCount; step++)
                {
                    int next = ((int)activeTool + cycleDelta * step) % ToolCount;
                    if (next < 0)
                    {
                        next += ToolCount;
                    }
                    if (IsToolUnlocked((ToolType)next))
                    {
                        SelectTool((ToolType)next);
                        break;
                    }
                }
            }
        }

        /// <summary>Switches to the specified tool slot (if unlocked) and activates only that tool.</summary>
        public void SelectTool(ToolType tool, bool forceNotify = false)
        {
            if (!IsToolUnlocked(tool))
            {
                if (toastPool != null)
                {
                    toastPool.ShowToast("Unlocks in the next part", new UnityEngine.Color(0.949f, 0.627f, 0.027f, 1f));
                }
                OnLockedToolAttempted?.Invoke(tool);
                return;
            }

            if (!forceNotify && activeTool == tool)
            {
                return;
            }

            activeTool = tool;

            // Clear any stale press queued on the previous tool.
            if (inputReader != null)
            {
                inputReader.ConsumeThrowPressed();
            }

            if (pouchThrower != null)
            {
                pouchThrower.SetToolActive(activeTool == ToolType.Pouch);
            }

            if (pichkariTool != null)
            {
                pichkariTool.SetToolActive(activeTool == ToolType.Pichkari);
            }

            if (waterBalloonTool != null)
            {
                waterBalloonTool.SetToolActive(activeTool == ToolType.WaterBalloon);
            }

            if (bucketDumpTool != null)
            {
                bucketDumpTool.SetToolActive(activeTool == ToolType.Bucket);
            }

            OnToolChanged?.Invoke(activeTool);
        }
    }
}
