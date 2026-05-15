using UnityEngine;
using UnityEngine.InputSystem;

namespace NerdingRoom.Scripts.Core.NRCustomDebug
{
    public class DebugTools : MonoBehaviour
    {
#if DEBUG
        public enum DebugDisplayTimescaleMode
        {
            Never,
            Always,
            IfChanged
        }

        public bool ShowAnimationDebug;

        public DebugDisplayTimescaleMode displayTimeScaleMode;
        private float storedTimeScale = 1f;
        
        private bool _hideDebug = false;

        private void Start()
        {
            storedTimeScale = Time.timeScale;
        }

        void DrawGui()
        {
            if (displayTimeScaleMode == DebugDisplayTimescaleMode.Always ||
                (displayTimeScaleMode == DebugDisplayTimescaleMode.IfChanged && !Mathf.Approximately(storedTimeScale, 1)))
            {
                GUI.Label(new Rect(10, 5, 100, 20), $"timescale: {storedTimeScale:0.00}");
                GUI.Label(new Rect(10, 20, 110, 20), $"'[', ']', '\\' to change");
            }

            
            GUI.Label(new Rect(10, 50, 110, 20), $"L to toggle cursor lock");
            
        }

        void Update()
        {
            if (!Mathf.Approximately(storedTimeScale, Time.timeScale))
            {
                storedTimeScale = Time.timeScale;
            }
            if (Keyboard.current.leftBracketKey.wasPressedThisFrame)
            {
                storedTimeScale -= 0.1f;
                if (storedTimeScale <= 0)
                {
                    storedTimeScale = 0;
                }
            }
            if (Keyboard.current.rightBracketKey.wasPressedThisFrame)
            {
                storedTimeScale += 0.1f;
            }
            if (Keyboard.current.backslashKey.wasPressedThisFrame)
            {
                storedTimeScale = 1;
            }
            if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
            }
            if (Keyboard.current.hKey.wasPressedThisFrame)
            {
                _hideDebug = !_hideDebug;
            }
            Time.timeScale = storedTimeScale;
        }

        void OnGUI()
        {
            if (_hideDebug)
            {
                return;
            }
            DrawGui();
        }
#endif
    }
}