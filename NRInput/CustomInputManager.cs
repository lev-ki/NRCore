using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NerdingRoom.Scripts.Core.NRInput
{
    public class CustomInputManager : Utility.Singleton<CustomInputManager>
    {
        protected CustomInputManager() {}
        
        /*
        public InputAction ZoomDeltaAction;
        public InputAction CursorDeltaXAction;
        public InputAction CursorDeltaYAction;

        public InputAction MainAxisHorizontal;
        public InputAction MainAxisVertical;

        public InputAction PrimaryFire;
        public InputAction SecondaryFire;

        public InputAction PrimaryAction;
        public InputAction SecondaryAction;

        public InputAction PauseAction;

        public InputAction JumpAction;


        */
        public InputAction Click;
        public InputAction CursorPositionAction;
        
        public Dictionary<string, InputAction> InputActions;

        public Vector2 CursorPosition;

        public bool IsKeyboardAndMouse = true;

        public InputSystem_Actions MainInputActions;

        private void Awake()
        {
            Setup();
        }

        [ContextMenu("Setup")]
        void Setup()
        {
            InputActions = new Dictionary<string, InputAction>()
            {
                // { "ZoomDelta", ZoomDeltaAction },
                // { "CursorDeltaX", CursorDeltaXAction },
                // { "CursorDeltaY", CursorDeltaYAction },
                // { "MainAxisX", MainAxisHorizontal },
                // { "MainAxisY", MainAxisVertical },
                // { "PrimaryFire", PrimaryFire },
                // { "SecondaryFire", SecondaryFire },
                // { "PrimaryAction", PrimaryAction },
                // { "SecondaryAction", SecondaryAction },
                // { "PauseAction", PauseAction },
                // { "JumpAction", JumpAction },
                { "Click", Click },
                { "CursorPosition", CursorPositionAction },
            };
            /*
            ZoomDeltaAction.Enable();
            CursorDeltaXAction.Enable();
            CursorDeltaYAction.Enable();
            MainAxisHorizontal.Enable();
            MainAxisVertical.Enable();
            PrimaryFire.Enable();
            SecondaryFire.Enable();
            PrimaryAction.Enable();
            SecondaryAction.Enable();
            PauseAction.Enable();
            JumpAction.Enable();
            */
            CursorPositionAction.Enable();
            MainInputActions = new InputSystem_Actions();

            InputSystem.onActionChange += InputActionChangeCallback;
        }

        void OnEnable()
        {
            MainInputActions.Enable();
        }
        void OnDisable()
        {
            MainInputActions.Disable();
        }

        void Update()
        {
            CursorPosition = MainInputActions.MainActionMap.CursorPosition.ReadValue<Vector2>();
        }

        private void InputActionChangeCallback(object obj, InputActionChange change)
        {
            if (change == InputActionChange.ActionPerformed)
            {
                InputAction receivedInputAction = (InputAction) obj;
                InputDevice lastDevice = receivedInputAction.activeControl.device;

                bool newValue = lastDevice.name.Equals("Keyboard") || lastDevice.name.Equals("Mouse");
                if (newValue != IsKeyboardAndMouse)
                {
                    IsKeyboardAndMouse = newValue;

                    // UIManager.Instance.UpdateInputHints(IsKeyboardAndMouse);
                }
                //If needed we could check for "XInputControllerWindows" or "DualShock4GamepadHID"
                //Maybe if it Contains "controller" could be xbox layout and "gamepad" sony? More investigation needed
            }
        }
    }
}