using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 简单窗口拖拽
/// 兼容新旧Input System
/// </summary>
public class SimpleWindowDrag : MonoBehaviour
{
    [Header("拖拽设置")]
    [SerializeField] private KeyCode dragModifier = KeyCode.LeftAlt;
    [SerializeField] private bool allowDragOverUI = false;
    
#if UNITY_STANDALONE_WIN
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    [DllImport("user32.dll")] private static extern IntPtr GetActiveWindow();

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;
#endif

    void Update()
    {
        HandleDrag();
    }
    
    private void HandleDrag()
    {
        // 兼容新旧Input System
        bool modifierPressed = CheckModifierKey();
        bool mousePressed = CheckMouseButton();
        
        if (!modifierPressed || !mousePressed) return;
        if (!allowDragOverUI && IsPointerOverUI()) return;

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        ReleaseCapture();
        SendMessage(GetActiveWindow(), WM_NCLBUTTONDOWN, HTCAPTION, 0);
#else
        Debug.Log("🖱️ 拖拽触发（仅在Windows构建版本中生效）");
#endif
    }
    
    /// <summary>
    /// 检查修饰键
    /// </summary>
    private bool CheckModifierKey()
    {
        if (dragModifier == KeyCode.None) return true;
        
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        // 仅新Input System
        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            return UnityEngine.InputSystem.Keyboard.current[dragModifier].isPressed;
        }
        return false;
#else
        // 旧Input Manager或Both模式
        return Input.GetKey(dragModifier);
#endif
    }
    
    /// <summary>
    /// 检查鼠标按键
    /// </summary>
    private bool CheckMouseButton()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        // 仅新Input System
        if (UnityEngine.InputSystem.Mouse.current != null)
        {
            return UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame;
        }
        return false;
#else
        // 旧Input Manager或Both模式
        return Input.GetMouseButtonDown(0);
#endif
    }
    
    /// <summary>
    /// 检查是否在UI上
    /// </summary>
    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;
        
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        // 新Input System
        return EventSystem.current.IsPointerOverGameObject();
#else
        // 旧Input Manager
        return EventSystem.current.IsPointerOverGameObject();
#endif
    }
}
