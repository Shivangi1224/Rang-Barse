using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Pooled top-left score toast stack holding at most 2 visible stylish event chips.
    /// Cloth chip + pigment pip, no floating damage numbers (UIDesign.md §4.10).
    /// </summary>
    public class ScoreToastPool : MonoBehaviour
    {
        public const int MaxVisibleToasts = 2;

        [System.Serializable]
        public struct ToastSlot
        {
            public CanvasGroup Group;
            public Image Pip;
            public Text Label;
        }

        [SerializeField] private UITheme theme;
        [SerializeField] private float toastDuration = 2.6f;
        [SerializeField] private ToastSlot[] slots = new ToastSlot[MaxVisibleToasts];

        private readonly float[] timers = new float[MaxVisibleToasts];
        private int nextSlotIndex;

        public void Configure(UITheme uiTheme, ToastSlot[] toastSlots)
        {
            theme = uiTheme;
            slots = toastSlots;
            ClearAll();
        }

        /// <summary>Displays a pooled toast chip (replaces the oldest slot if 2 are already visible).</summary>
        public void ShowToast(string message, UnityEngine.Color pipColor)
        {
            if (slots == null || slots.Length == 0)
            {
                return;
            }

            int idx = nextSlotIndex % slots.Length;
            nextSlotIndex = (idx + 1) % slots.Length;

            ToastSlot slot = slots[idx];
            if (slot.Label != null)
            {
                slot.Label.text = message;
                if (theme != null)
                {
                    slot.Label.color = theme.Ink;
                }
            }
            if (slot.Pip != null)
            {
                slot.Pip.color = pipColor;
            }
            if (slot.Group != null)
            {
                slot.Group.alpha = 1f;
            }

            timers[idx] = toastDuration;
        }

        /// <summary>Immediately hides all pooled toast chips.</summary>
        public void ClearAll()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                timers[i] = 0f;
                if (slots[i].Group != null)
                {
                    slots[i].Group.alpha = 0f;
                }
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < slots.Length && i < timers.Length; i++)
            {
                if (timers[i] <= 0f)
                {
                    continue;
                }

                timers[i] = Mathf.Max(0f, timers[i] - dt);
                if (slots[i].Group != null)
                {
                    slots[i].Group.alpha = timers[i] < 0.4f ? timers[i] / 0.4f : 1f;
                }
            }
        }
    }
}
