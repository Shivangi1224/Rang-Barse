using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RangBarse.Player
{
    /// <summary>
    /// Reads player input from the New Input System action asset and manages cursor locking.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string actionMapName = "Gameplay";

        private InputActionMap gameplayMap;
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction jumpAction;
        private InputAction pauseAction;
        private InputAction lockCursorAction;
        private InputAction throwAction;
        private InputAction selectTool1Action;
        private InputAction selectTool2Action;
        private InputAction selectTool3Action;
        private InputAction selectTool4Action;
        private InputAction cycleToolPrevAction;
        private InputAction cycleToolNextAction;
        private InputAction scrollToolAction;

        private bool jumpQueued;
        private bool throwQueued;
        private int queuedToolIndex = -1;
        private int queuedToolCycleDelta;
        private bool isCursorLocked;
        private bool cursorLockAllowed = true;

        /// <summary>Raised when Pause is pressed (Escape, P, or Gamepad Start).</summary>
        public event Action PauseRequested;

        public Vector2 MoveInput => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 LookInput => lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
        public bool IsUsingGamepadLook => lookAction != null && lookAction.activeControl != null && lookAction.activeControl.device is Gamepad;
        public bool IsCursorLocked => isCursorLocked;

        /// <summary>Returns true while Throw/Fire is held with locked cursor or on gamepad.</summary>
        public bool IsThrowHeld
        {
            get
            {
                if (throwAction == null || !throwAction.IsPressed())
                {
                    return false;
                }

                return isCursorLocked || (throwAction.activeControl != null && throwAction.activeControl.device is Gamepad);
            }
        }

        /// <summary>Returns true once per Jump press and clears the queued state.</summary>
        public bool ConsumeJumpPressed()
        {
            if (!jumpQueued)
            {
                return false;
            }

            jumpQueued = false;
            return true;
        }

        /// <summary>Returns true once per Throw press and clears the queued state.</summary>
        public bool ConsumeThrowPressed()
        {
            if (!throwQueued)
            {
                return false;
            }

            throwQueued = false;
            return true;
        }

        /// <summary>Returns true once if tool key 1–4 was pressed and outputs its 0-based index.</summary>
        public bool ConsumeSelectToolIndex(out int toolIndex)
        {
            if (queuedToolIndex < 0)
            {
                toolIndex = -1;
                return false;
            }

            toolIndex = queuedToolIndex;
            queuedToolIndex = -1;
            return true;
        }

        /// <summary>Returns accumulated tool cycle delta (-1 or +1) from scroll wheel or bumpers.</summary>
        public int ConsumeToolCycleDelta()
        {
            int delta = queuedToolCycleDelta;
            queuedToolCycleDelta = 0;

            if (delta == 0 && scrollToolAction != null)
            {
                float scrollY = scrollToolAction.ReadValue<float>();
                if (scrollY > 0.1f)
                {
                    delta = -1;
                }
                else if (scrollY < -0.1f)
                {
                    delta = 1;
                }
            }

            return delta;
        }

        private void Awake()
        {
            BindActions();
        }

        private void OnEnable()
        {
            if (gameplayMap != null)
            {
                gameplayMap.Enable();
            }

            SubscribeAction(jumpAction, OnJumpPerformed);
            SubscribeAction(pauseAction, OnPausePerformed);
            SubscribeAction(lockCursorAction, OnLockCursorPerformed);
            SubscribeAction(throwAction, OnThrowPerformed);
            SubscribeAction(selectTool1Action, OnSelectTool1);
            SubscribeAction(selectTool2Action, OnSelectTool2);
            SubscribeAction(selectTool3Action, OnSelectTool3);
            SubscribeAction(selectTool4Action, OnSelectTool4);
            SubscribeAction(cycleToolPrevAction, OnCycleToolPrev);
            SubscribeAction(cycleToolNextAction, OnCycleToolNext);

            SetCursorLocked(false);
        }

        private void OnDisable()
        {
            UnsubscribeAction(jumpAction, OnJumpPerformed);
            UnsubscribeAction(pauseAction, OnPausePerformed);
            UnsubscribeAction(lockCursorAction, OnLockCursorPerformed);
            UnsubscribeAction(throwAction, OnThrowPerformed);
            UnsubscribeAction(selectTool1Action, OnSelectTool1);
            UnsubscribeAction(selectTool2Action, OnSelectTool2);
            UnsubscribeAction(selectTool3Action, OnSelectTool3);
            UnsubscribeAction(selectTool4Action, OnSelectTool4);
            UnsubscribeAction(cycleToolPrevAction, OnCycleToolPrev);
            UnsubscribeAction(cycleToolNextAction, OnCycleToolNext);

            if (gameplayMap != null)
            {
                gameplayMap.Disable();
            }

            SetCursorLocked(false);
        }

        private void BindActions()
        {
            if (inputActions == null)
            {
                Debug.LogError("PlayerInputReader is missing its InputActionAsset reference.", this);
                return;
            }

            gameplayMap = inputActions.FindActionMap(actionMapName, true);
            moveAction = gameplayMap.FindAction("Move", true);
            lookAction = gameplayMap.FindAction("Look", true);
            jumpAction = gameplayMap.FindAction("Jump", true);
            pauseAction = gameplayMap.FindAction("Pause", true);
            lockCursorAction = gameplayMap.FindAction("LockCursor", true);
            throwAction = gameplayMap.FindAction("Throw", true);
            selectTool1Action = gameplayMap.FindAction("SelectTool1", false);
            selectTool2Action = gameplayMap.FindAction("SelectTool2", false);
            selectTool3Action = gameplayMap.FindAction("SelectTool3", false);
            selectTool4Action = gameplayMap.FindAction("SelectTool4", false);
            cycleToolPrevAction = gameplayMap.FindAction("CycleToolPrev", false);
            cycleToolNextAction = gameplayMap.FindAction("CycleToolNext", false);
            scrollToolAction = gameplayMap.FindAction("ScrollTool", false);
        }

        private static void SubscribeAction(InputAction action, Action<InputAction.CallbackContext> callback)
        {
            if (action != null)
            {
                action.performed += callback;
            }
        }

        private static void UnsubscribeAction(InputAction action, Action<InputAction.CallbackContext> callback)
        {
            if (action != null)
            {
                action.performed -= callback;
            }
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            jumpQueued = true;
        }

        private void OnPausePerformed(InputAction.CallbackContext context)
        {
            SetCursorLocked(false);
            PauseRequested?.Invoke();
        }

        /// <summary>Enables or disables cursor locking (disabled on Home, Pause, and Results).</summary>
        public void SetCursorLockAllowed(bool allowed)
        {
            cursorLockAllowed = allowed;
            if (!allowed)
            {
                SetCursorLocked(false);
            }
        }

        private void OnLockCursorPerformed(InputAction.CallbackContext context)
        {
            if (!cursorLockAllowed || Time.timeScale <= 0f)
            {
                return;
            }

            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (!isCursorLocked)
            {
                SetCursorLocked(true);
            }
        }

        private void OnThrowPerformed(InputAction.CallbackContext context)
        {
            if (isCursorLocked || (context.control != null && context.control.device is Gamepad))
            {
                throwQueued = true;
            }
        }

        private void OnSelectTool1(InputAction.CallbackContext context) => queuedToolIndex = 0;
        private void OnSelectTool2(InputAction.CallbackContext context) => queuedToolIndex = 1;
        private void OnSelectTool3(InputAction.CallbackContext context) => queuedToolIndex = 2;
        private void OnSelectTool4(InputAction.CallbackContext context) => queuedToolIndex = 3;
        private void OnCycleToolPrev(InputAction.CallbackContext context) => queuedToolCycleDelta = -1;
        private void OnCycleToolNext(InputAction.CallbackContext context) => queuedToolCycleDelta = 1;

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                SetCursorLocked(false);
            }
        }

        private void SetCursorLocked(bool locked)
        {
            isCursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
