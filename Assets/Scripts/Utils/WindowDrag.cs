using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class WindowDrag : MonoBehaviour
{
    [SerializeField] private bool allowDragOverUI = false;
    [SerializeField] private KeyCode modifier = KeyCode.None;

#if UNITY_STANDALONE_WIN
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    [DllImport("user32.dll")] private static extern IntPtr GetActiveWindow();

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;
#endif

    void Update()
    {
        // 兼容新旧Input System
        bool mouseDown = false;
        bool modifierPressed = modifier == KeyCode.None;
        
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        // 仅新Input System
        if (UnityEngine.InputSystem.Mouse.current != null)
        {
            mouseDown = UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame;
        }
        if (modifier != KeyCode.None && UnityEngine.InputSystem.Keyboard.current != null)
        {
            modifierPressed = UnityEngine.InputSystem.Keyboard.current[modifier].isPressed;
        }
#else
        // 旧Input Manager或Both模式
        mouseDown = Input.GetMouseButtonDown(0);
        if (modifier != KeyCode.None)
        {
            modifierPressed = Input.GetKey(modifier);
        }
#endif

        if (!mouseDown) return;
        if (!modifierPressed) return;
        if (!allowDragOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        ReleaseCapture();
        SendMessage(GetActiveWindow(), WM_NCLBUTTONDOWN, HTCAPTION, 0);
#endif
    }
}
