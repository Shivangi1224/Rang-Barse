using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Desktop-only Quit confirmation dialog (<c>UIDesign.md §5.9</c>):
    /// "Leave the courtyard?" with Stay (primary) and Quit (ghost).
    /// Hidden automatically on WebGL builds.
    /// </summary>
    public class QuitConfirmView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private Button stayButton;
        [SerializeField] private Button quitButton;

        private System.Action onStay;

        public bool IsOpen => panelGroup != null && panelGroup.alpha > 0.5f;

        /// <summary>Returns false on WebGL where there is no window to close.</summary>
        public static bool IsQuitSupported
        {
            get
            {
#if UNITY_WEBGL
                return false;
#else
                return true;
#endif
            }
        }

        private void Awake()
        {
            if (stayButton != null) stayButton.onClick.AddListener(Close);
            if (quitButton != null) quitButton.onClick.AddListener(ConfirmQuit);
            HideImmediate();
        }

        public void Configure(CanvasGroup group, Button stay, Button quit)
        {
            panelGroup = group;
            stayButton = stay;
            quitButton = quit;

            if (stayButton != null)
            {
                stayButton.onClick.RemoveListener(Close);
                stayButton.onClick.AddListener(Close);
            }
            if (quitButton != null)
            {
                quitButton.onClick.RemoveListener(ConfirmQuit);
                quitButton.onClick.AddListener(ConfirmQuit);
            }
        }

        public void Open(System.Action stayCallback = null)
        {
            if (!IsQuitSupported)
            {
                return;
            }

            onStay = stayCallback;
            if (panelGroup != null)
            {
                panelGroup.alpha = 1f;
                panelGroup.blocksRaycasts = true;
                panelGroup.interactable = true;
            }

            if (stayButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(stayButton.gameObject);
            }
        }

        public void Close()
        {
            HideImmediate();
            System.Action cb = onStay;
            onStay = null;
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

        private void ConfirmQuit()
        {
#if !UNITY_WEBGL
            Application.Quit();
#endif
        }
    }
}
