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

        private bool jumpQueued;
        private bool throwQueued;
        private bool isCursorLocked;

        /// <summary>Raised when Pause is pressed (Escape, P, or Gamepad Start).</summary>
        public event Action PauseRequested;

        public Vector2 MoveInput => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 LookInput => lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
        public bool IsUsingGamepadLook => lookAction != null && lookAction.activeControl != null && lookAction.activeControl.device is Gamepad;
        public bool IsCursorLocked => isCursorLocked;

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

            if (jumpAction != null)
            {
                jumpAction.performed += OnJumpPerformed;
            }

            if (pauseAction != null)
            {
                pauseAction.performed += OnPausePerformed;
            }

            if (lockCursorAction != null)
            {
                lockCursorAction.performed += OnLockCursorPerformed;
            }

            if (throwAction != null)
            {
                throwAction.performed += OnThrowPerformed;
            }

            SetCursorLocked(false);
        }

        private void OnDisable()
        {
            if (jumpAction != null)
            {
                jumpAction.performed -= OnJumpPerformed;
            }

            if (pauseAction != null)
            {
                pauseAction.performed -= OnPausePerformed;
            }

            if (lockCursorAction != null)
            {
                lockCursorAction.performed -= OnLockCursorPerformed;
            }

            if (throwAction != null)
            {
                throwAction.performed -= OnThrowPerformed;
            }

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

        private void OnLockCursorPerformed(InputAction.CallbackContext context)
        {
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
