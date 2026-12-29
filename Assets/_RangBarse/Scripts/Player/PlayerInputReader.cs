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

        private InputActionAsset runtimeActions;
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
        private InputAction sprintAction;
        private InputAction crouchAction;
        private InputAction shoulderSwapAction;
        private InputAction aimAction;
        private InputAction reloadAction;
        private InputAction interactAction;
        private InputAction emoteAction;
        private InputAction quickEquipAction;
        private InputAction inventoryAction;

        private bool jumpQueued;
        private bool throwQueued;
        private bool shoulderSwapQueued;
        private bool reloadQueued;
        private bool interactQueued;
        private bool emoteQueued;
        private bool quickEquipQueued;
        private bool inventoryQueued;
        private int queuedToolIndex = -1;
        private int queuedToolCycleDelta;
        private bool isCursorLocked;
        private bool cursorLockAllowed = true;
        private bool isPointerOverUi;

        /// <summary>Raised when Pause is pressed (Escape, P, or Gamepad Start).</summary>
        public event Action PauseRequested;

        /// <summary>Raised when Shoulder Swap is pressed (C or Gamepad Right Stick).</summary>
        public event Action ShoulderSwapRequested;

        /// <summary>Raised when Reload/Refill is pressed (R or Gamepad West).</summary>
        public event Action ReloadRequested;

        /// <summary>Raised when Interact is pressed (E).</summary>
        public event Action InteractRequested;

        /// <summary>Raised when Emote is pressed (F or Gamepad North).</summary>
        public event Action EmoteRequested;

        /// <summary>Raised when Quick Equipment is pressed (Q).</summary>
        public event Action QuickEquipRequested;

        /// <summary>Raised when Inventory is pressed (Tab).</summary>
        public event Action InventoryToggleRequested;

        public Vector2 MoveInput => IsGameplayInputActive() && moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 LookInput => IsGameplayInputActive() && lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
        public bool IsSprintHeld => IsGameplayInputActive() && sprintAction != null && sprintAction.IsPressed();
        public bool IsCrouchHeld => IsGameplayInputActive() && crouchAction != null && crouchAction.IsPressed();
        public bool IsAimHeld => IsGameplayInputActive() && aimAction != null && aimAction.IsPressed();
        public bool IsUsingGamepadLook => lookAction != null && lookAction.activeControl != null && lookAction.activeControl.device is Gamepad;
        public bool IsCursorLocked => isCursorLocked;

        /// <summary>Returns true while Throw/Fire is held with locked cursor or on gamepad and menus are closed.</summary>
        public bool IsThrowHeld
        {
            get
            {
                if (!IsGameplayInputActive() || throwAction == null || !throwAction.IsPressed())
                {
                    return false;
                }

                if (IsPointerOverUi())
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

        /// <summary>Returns true once per Shoulder Swap press and clears the queued state.</summary>
        public bool ConsumeShoulderSwapPressed()
        {
            if (!shoulderSwapQueued) return false;
            shoulderSwapQueued = false;
            return true;
        }

        /// <summary>Returns true once per Reload/Refill press and clears the queued state.</summary>
        public bool ConsumeReloadPressed()
        {
            if (!reloadQueued) return false;
            reloadQueued = false;
            return true;
        }

        /// <summary>Returns true once per Interact press and clears the queued state.</summary>
        public bool ConsumeInteractPressed()
        {
            if (!interactQueued) return false;
            interactQueued = false;
            return true;
        }

        /// <summary>Returns true once per Emote press and clears the queued state.</summary>
        public bool ConsumeEmotePressed()
        {
            if (!emoteQueued) return false;
            emoteQueued = false;
            return true;
        }

        /// <summary>Returns true once per Quick Equipment press and clears the queued state.</summary>
        public bool ConsumeQuickEquipPressed()
        {
            if (!quickEquipQueued) return false;
            quickEquipQueued = false;
            return true;
        }

        /// <summary>Returns true once per Inventory toggle press and clears the queued state.</summary>
        public bool ConsumeInventoryPressed()
        {
            if (!inventoryQueued) return false;
            inventoryQueued = false;
            return true;
        }

        /// <summary>Clears any queued button presses (used when pausing/unpausing or opening menus).</summary>
        public void ClearQueuedInputs()
        {
            jumpQueued = false;
            throwQueued = false;
            shoulderSwapQueued = false;
            reloadQueued = false;
            interactQueued = false;
            emoteQueued = false;
            quickEquipQueued = false;
            inventoryQueued = false;
            queuedToolIndex = -1;
            queuedToolCycleDelta = 0;
        }

        private void Awake()
        {
            BindActions();
        }

        private void OnEnable()
        {
            BindActions();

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
            SubscribeAction(shoulderSwapAction, OnShoulderSwapPerformed);
            SubscribeAction(reloadAction, OnReloadPerformed);
            SubscribeAction(interactAction, OnInteractPerformed);
            SubscribeAction(emoteAction, OnEmotePerformed);
            SubscribeAction(quickEquipAction, OnQuickEquipPerformed);
            SubscribeAction(inventoryAction, OnInventoryPerformed);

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
            UnsubscribeAction(shoulderSwapAction, OnShoulderSwapPerformed);
            UnsubscribeAction(reloadAction, OnReloadPerformed);
            UnsubscribeAction(interactAction, OnInteractPerformed);
            UnsubscribeAction(emoteAction, OnEmotePerformed);
            UnsubscribeAction(quickEquipAction, OnQuickEquipPerformed);
            UnsubscribeAction(inventoryAction, OnInventoryPerformed);

            if (gameplayMap != null)
            {
                gameplayMap.Disable();
            }

            ClearQueuedInputs();
            SetCursorLocked(false);
            if (runtimeActions != null)
            {
                Destroy(runtimeActions);
                runtimeActions = null;
                gameplayMap = null;
            }
        }

        private void BindActions()
        {
            if (inputActions == null)
            {
                Debug.LogError("PlayerInputReader is missing its InputActionAsset reference.", this);
                return;
            }

            if (runtimeActions == null)
            {
                runtimeActions = Instantiate(inputActions);
            }

            gameplayMap = runtimeActions.FindActionMap(actionMapName, true);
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
            sprintAction = gameplayMap.FindAction("Sprint", false);
            crouchAction = gameplayMap.FindAction("Crouch", false);
            shoulderSwapAction = gameplayMap.FindAction("ShoulderSwap", false);
            aimAction = gameplayMap.FindAction("Aim", false);
            reloadAction = gameplayMap.FindAction("Reload", false);
            interactAction = gameplayMap.FindAction("Interact", false);
            emoteAction = gameplayMap.FindAction("Emote", false);
            quickEquipAction = gameplayMap.FindAction("QuickEquip", false);
            inventoryAction = gameplayMap.FindAction("Inventory", false);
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
            if (IsGameplayInputActive())
            {
                jumpQueued = true;
            }
        }

        private void OnPausePerformed(InputAction.CallbackContext context)
        {
            ClearQueuedInputs();
            SetCursorLocked(false);
            PauseRequested?.Invoke();
        }

        /// <summary>Enables or disables cursor locking (disabled on Home, Pause, and Results).</summary>
        public void SetCursorLockAllowed(bool allowed)
        {
            cursorLockAllowed = allowed;
            if (!allowed)
            {
                ClearQueuedInputs();
                SetCursorLocked(false);
            }
        }

        private void OnLockCursorPerformed(InputAction.CallbackContext context)
        {
            if (!IsGameplayInputActive() || IsPointerOverUi())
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
            if (!IsGameplayInputActive() || IsPointerOverUi())
            {
                return;
            }

            if (isCursorLocked || (context.control != null && context.control.device is Gamepad))
            {
                throwQueued = true;
            }
        }

        private void OnSelectTool1(InputAction.CallbackContext context)
        {
            if (IsGameplayInputActive()) queuedToolIndex = 0;
        }

        private void OnSelectTool2(InputAction.CallbackContext context)
        {
            if (IsGameplayInputActive()) queuedToolIndex = 1;
        }

        private void OnSelectTool3(InputAction.CallbackContext context)
        {
            if (IsGameplayInputActive()) queuedToolIndex = 2;
        }

        private void OnSelectTool4(InputAction.CallbackContext context)
        {
            if (IsGameplayInputActive()) queuedToolIndex = 3;
        }

        private void OnCycleToolPrev(InputAction.CallbackContext context)
        {
            if (IsGameplayInputActive()) queuedToolCycleDelta = -1;
        }

        private void OnCycleToolNext(InputAction.CallbackContext context)
        {
            if (IsGameplayInputActive()) queuedToolCycleDelta = 1;
        }

        private void OnShoulderSwapPerformed(InputAction.CallbackContext context)
        {
            if (!IsGameplayInputActive()) return;
            shoulderSwapQueued = true;
            ShoulderSwapRequested?.Invoke();
        }

        private void OnReloadPerformed(InputAction.CallbackContext context)
        {
            if (!IsGameplayInputActive()) return;
            reloadQueued = true;
            ReloadRequested?.Invoke();
        }

        private void OnInteractPerformed(InputAction.CallbackContext context)
        {
            if (!IsGameplayInputActive()) return;
            interactQueued = true;
            InteractRequested?.Invoke();
        }

        private void OnEmotePerformed(InputAction.CallbackContext context)
        {
            if (!IsGameplayInputActive()) return;
            emoteQueued = true;
            EmoteRequested?.Invoke();
        }

        private void OnQuickEquipPerformed(InputAction.CallbackContext context)
        {
            if (!IsGameplayInputActive()) return;
            quickEquipQueued = true;
            QuickEquipRequested?.Invoke();
        }

        private void OnInventoryPerformed(InputAction.CallbackContext context)
        {
            if (!cursorLockAllowed || Time.timeScale <= 0f) return;
            inventoryQueued = true;
            InventoryToggleRequested?.Invoke();
        }

        private bool IsGameplayInputActive()
        {
            return cursorLockAllowed && Time.timeScale > 0f;
        }

        private void Update()
        {
            isPointerOverUi = UnityEngine.EventSystems.EventSystem.current != null &&
                              UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
        }

        private bool IsPointerOverUi()
        {
            return isPointerOverUi;
        }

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
