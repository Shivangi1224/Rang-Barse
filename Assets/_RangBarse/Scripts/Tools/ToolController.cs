using System;
using RangBarse.Player;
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

        private ToolType activeTool;

        /// <summary>Raised whenever the active tool slot changes.</summary>
        public event Action<ToolType> OnToolChanged;

        public ToolType ActiveTool => activeTool;

        private void Start()
        {
            SelectTool(startingTool, true);
        }

        private void Update()
        {
            if (inputReader == null)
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
                int next = ((int)activeTool + cycleDelta) % ToolCount;
                if (next < 0)
                {
                    next += ToolCount;
                }
                SelectTool((ToolType)next);
            }
        }

        /// <summary>Switches to the specified tool slot and activates only that tool.</summary>
        public void SelectTool(ToolType tool, bool forceNotify = false)
        {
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
