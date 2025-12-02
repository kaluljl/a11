using System;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// VRM桌面宠物专用窗口管理器
/// 最简化配置，开箱即用
/// 兼容新旧Input System
/// </summary>
[RequireComponent(typeof(Camera))]
public class VRMDesktopWindow : MonoBehaviour
{
    [Header("基础设置")]
    [SerializeField] private Material transparentMaterial;
    
    [Header("窗口行为")]
    [Tooltip("是否允许拖拽（按住Alt+鼠标左键）")]
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    [SerializeField] private bool enableDrag = true;
#else
    // 在编辑器中不使用该变量
#pragma warning disable CS0414
    [SerializeField, HideInInspector] private bool enableDrag = true;
#pragma warning restore CS0414
#endif
    
    [Tooltip("是否始终置顶")]
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    [SerializeField] private bool alwaysOnTop = true;
#else
    // 在编辑器中不使用该变量
#pragma warning disable CS0414
    [SerializeField, HideInInspector] private bool alwaysOnTop = true;
#pragma warning restore CS0414
#endif
    
    private IntPtr hwnd;
    
    #region Win32 API
    [DllImport("user32.dll")] private static extern IntPtr GetActiveWindow();
    [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);
    [DllImport("Dwmapi.dll")] private static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    
    private struct MARGINS { public int cxLeftWidth, cxRightWidth, cyTopHeight, cyBottomHeight; }
    
    private const int GWL_STYLE = -16;
    private const uint WS_POPUP = 0x80000000;
    private const uint WS_VISIBLE = 0x10000000;
    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOSIZE = 0x0001;
    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;
    #endregion
    
    void Start()
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        hwnd = GetActiveWindow();
        
        // 无边框窗口
        SetWindowLong(hwnd, GWL_STYLE, WS_POPUP | WS_VISIBLE);
        
        // 透明背景
        var margins = new MARGINS { cxLeftWidth = -1 };
        DwmExtendFrameIntoClientArea(hwnd, ref margins);
        
        // 置顶
        if (alwaysOnTop)
        {
            SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE);
        }
        
        Debug.Log("🎭 VRM桌面窗口初始化完成");
#endif
    }
    
    void Update()
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        if (!enableDrag) return;
        
        // 检测Alt + 鼠标左键拖拽
        bool altPressed = CheckAltKey();
        bool mousePressed = CheckMouseButton();
        
        if (altPressed && mousePressed)
        {
            ReleaseCapture();
            SendMessage(hwnd, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }
#endif
    }
    
    /// <summary>
    /// 检查Alt键（兼容新旧Input System）
    /// </summary>
    private bool CheckAltKey()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        // 仅新Input System
        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            return UnityEngine.InputSystem.Keyboard.current.leftAltKey.isPressed;
        }
        return false;
#else
        // 旧Input Manager或Both模式
        return Input.GetKey(KeyCode.LeftAlt);
#endif
    }
    
    /// <summary>
    /// 检查鼠标左键（兼容新旧Input System）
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
    
    void OnRenderImage(RenderTexture from, RenderTexture to)
    {
        if (transparentMaterial != null)
        {
            Graphics.Blit(from, to, transparentMaterial);
        }
        else
        {
            Graphics.Blit(from, to);
        }
    }
}
