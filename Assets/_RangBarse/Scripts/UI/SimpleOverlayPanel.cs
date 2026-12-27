using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Simple modal overlay view for How to Play (<c>UIDesign.md §5.2</c>) and Credits
    /// (<c>UIDesign.md §5.8</c>) with automatic gamepad/keyboard focus.
    /// </summary>
    public class SimpleOverlayPanel : MonoBehaviour
    {
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private Button defaultFocusButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button secondaryActionButton;

        private System.Action onClosed;

        public bool IsOpen => panelGroup != null && panelGroup.alpha > 0.5f;

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(Close);
            }
            HideImmediate();
        }

        /// <summary>Wires overlay references in code.</summary>
        public void Configure(CanvasGroup group, Button focusBtn, Button closeBtn, Button secondBtn = null)
        {
            panelGroup = group;
            defaultFocusButton = focusBtn;
            backButton = closeBtn;
            secondaryActionButton = secondBtn;

            if (backButton != null)
            {
                backButton.onClick.RemoveListener(Close);
                backButton.onClick.AddListener(Close);
            }
        }

        /// <summary>Shows the overlay and focuses its default button for keyboard/gamepad navigation.</summary>
        public void Open(System.Action closedCallback = null)
        {
            onClosed = closedCallback;
            if (panelGroup != null)
            {
                panelGroup.alpha = 1f;
                panelGroup.blocksRaycasts = true;
                panelGroup.interactable = true;
            }

            if (defaultFocusButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(defaultFocusButton.gameObject);
            }
        }

        /// <summary>Closes the overlay and invokes the return callback.</summary>
        public void Close()
        {
            HideImmediate();
            System.Action cb = onClosed;
            onClosed = null;
            cb?.Invoke();
        }

        public void HideImmediate()
        {
            if (panelGroup != null)
            {
                panelGroup.alpha = 0f;
                panelGroup.blocksRaycasts = false;
                panelGroup.interactable = false;
            }
        }
    }
}
