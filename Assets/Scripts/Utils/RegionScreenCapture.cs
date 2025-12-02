using UnityEngine;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

/// <summary>
/// 区域截图 - 按F12后选择区域截图（可在游戏外使用）
/// </summary>
public class RegionScreenCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    // Windows API - 热键
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);
    
    // Windows API - 窗口
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
    
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);
    
    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    
    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
    
    // Windows API - 截图
    [DllImport("user32.dll")]
    private static extern IntPtr GetDC(IntPtr hwnd);
    
    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
    
    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(IntPtr hdcDest, int xDest, int yDest, int wDest, int hDest, IntPtr hdcSource, int xSrc, int ySrc, int RasterOp);
    
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
    
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int nWidth, int nHeight);
    
    [DllImport("gdi32.dll")]
    private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hObject);
    
    [DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr hdc);
    
    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr hObject);
    
    [DllImport("gdi32.dll")]
    private static extern int GetDIBits(IntPtr hdc, IntPtr hbmp, uint uStartScan, uint cScanLines, byte[] lpvBits, ref BITMAPINFO lpbmi, uint uUsage);
    
    private const int SRCCOPY = 0x00CC0020;
    private const int DIB_RGB_COLORS = 0;
    private const int VK_F12 = 0x7B;
    private const int VK_ESCAPE = 0x1B;
    private const int SW_MAXIMIZE = 3;
    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_SHOWWINDOW = 0x0040;
    
    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFO
    {
        public BITMAPINFOHEADER bmiHeader;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
        public RGBQUAD[] bmiColors;
    }
    
    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFOHEADER
    {
        public uint biSize;
        public int biWidth;
        public int biHeight;
        public ushort biPlanes;
        public ushort biBitCount;
        public uint biCompression;
        public uint biSizeImage;
        public int biXPelsPerMeter;
        public int biYPelsPerMeter;
        public uint biClrUsed;
        public uint biClrImportant;
    }
    
    [StructLayout(LayoutKind.Sequential)]
    private struct RGBQUAD
    {
        public byte rgbBlue;
        public byte rgbGreen;
        public byte rgbRed;
        public byte rgbReserved;
    }
    
    private string savePath;
    private Thread hotkeyThread;
    private bool isRunning = false;
    private bool startSelectionRequested = false;
    private bool isSelecting = false;
    private Vector2 selectionStart;
    private Vector2 selectionEnd;
    private int screenWidth;
    private int screenHeight;
    private IntPtr unityWindow;
    
    void Start()
    {
        screenWidth = Screen.currentResolution.width;
        screenHeight = Screen.currentResolution.height;
        
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        // 获取Unity窗口句柄
        unityWindow = GetForegroundWindow();
        
        // 启动热键监听
        isRunning = true;
        hotkeyThread = new Thread(HotkeyListenerThread);
        hotkeyThread.IsBackground = true;
        hotkeyThread.Start();
        
        Debug.Log("[区域截图] 截图功能已启动");
        Debug.Log("[区域截图] 按 F12 开始选择截图区域（可在游戏外使用）");
        Debug.Log($"[区域截图] 屏幕分辨率: {screenWidth} x {screenHeight}");
    }
    
    void Update()
    {
        if (startSelectionRequested)
        {
            startSelectionRequested = false;
            StartSelection();
        }
        
        if (isSelecting)
        {
            // 鼠标左键按下
            if (Input.GetMouseButtonDown(0))
            {
                selectionStart = Input.mousePosition;
                selectionEnd = Input.mousePosition;
            }
            
            // 鼠标拖动
            if (Input.GetMouseButton(0))
            {
                selectionEnd = Input.mousePosition;
            }
            
            // 鼠标释放 - 截图
            if (Input.GetMouseButtonUp(0))
            {
                isSelecting = false;
                CaptureSelectedRegion();
            }
            
            // ESC取消
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                isSelecting = false;
                Debug.Log("[区域截图] 已取消截图");
            }
        }
    }
    
    void OnGUI()
    {
        if (isSelecting)
        {
            // 绘制半透明遮罩
            GUI.color = new Color(0, 0, 0, 0.5f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            
            // 绘制选择框
            if (selectionStart != Vector2.zero || selectionEnd != Vector2.zero)
            {
                Vector2 start = new Vector2(selectionStart.x, Screen.height - selectionStart.y);
                Vector2 end = new Vector2(selectionEnd.x, Screen.height - selectionEnd.y);
                
                float x = Mathf.Min(start.x, end.x);
                float y = Mathf.Min(start.y, end.y);
                float width = Mathf.Abs(end.x - start.x);
                float height = Mathf.Abs(end.y - start.y);
                
                Rect rect = new Rect(x, y, width, height);
                
                // 半透明绿色填充
                GUI.color = new Color(0, 1, 0, 0.3f);
                GUI.DrawTexture(rect, Texture2D.whiteTexture);
                
                // 绿色边框
                GUI.color = Color.green;
                GUI.DrawTexture(new Rect(x, y, width, 2), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(x, y + height - 2, width, 2), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(x, y, 2, height), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(x + width - 2, y, 2, height), Texture2D.whiteTexture);
                
                GUI.color = Color.white;
                
                // 显示尺寸
                GUIStyle style = new GUIStyle();
                style.normal.textColor = Color.white;
                style.fontSize = 16;
                style.fontStyle = FontStyle.Bold;
                string sizeText = $"{(int)width} x {(int)height}";
                GUI.Label(new Rect(x + width - 100, y + height + 5, 100, 30), sizeText, style);
            }
            
            // 提示文字
            GUIStyle titleStyle = new GUIStyle();
            titleStyle.normal.textColor = Color.white;
            titleStyle.fontSize = 18;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.alignment = TextAnchor.UpperCenter;
            GUI.Label(new Rect(0, 20, Screen.width, 30), "拖动鼠标选择截图区域 | ESC取消", titleStyle);
        }
    }
    
    void HotkeyListenerThread()
    {
        bool wasPressed = false;
        
        while (isRunning)
        {
            try
            {
                bool f12Pressed = (GetAsyncKeyState(VK_F12) & 0x8000) != 0;
                
                if (f12Pressed && !wasPressed)
                {
                    startSelectionRequested = true;
                    Debug.Log("[区域截图] 检测到热键 F12");
                }
                
                wasPressed = f12Pressed;
                Thread.Sleep(20);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[区域截图] 热键监听错误: {ex.Message}");
            }
        }
    }
    
    void StartSelection()
    {
        // 将Unity窗口最大化并置顶
        ShowWindow(unityWindow, SW_MAXIMIZE);
        SetWindowPos(unityWindow, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW);
        SetForegroundWindow(unityWindow);
        
        isSelecting = true;
        selectionStart = Vector2.zero;
        selectionEnd = Vector2.zero;
        
        Debug.Log("[区域截图] 开始选择截图区域");
    }
    
    void CaptureSelectedRegion()
    {
        // 计算选择区域
        float winX = Mathf.Min(selectionStart.x, selectionEnd.x);
        float winY = Mathf.Min(selectionStart.y, selectionEnd.y);
        float width = Mathf.Abs(selectionEnd.x - selectionStart.x);
        float height = Mathf.Abs(selectionEnd.y - selectionStart.y);
        
        if (width < 10 || height < 10)
        {
            Debug.LogWarning("[区域截图] 选择区域太小");
            return;
        }
        
        // 转换为屏幕坐标
        int windowX = Screen.mainWindowPosition.x;
        int windowY = Screen.mainWindowPosition.y;
        winY = Screen.height - winY - height;
        
        int screenX = windowX + (int)winX;
        int screenY = windowY + (int)winY;
        
        // 确保在屏幕范围内
        screenX = Mathf.Clamp(screenX, 0, screenWidth - (int)width);
        screenY = Mathf.Clamp(screenY, 0, screenHeight - (int)height);
        
        Debug.Log($"[区域截图] 截图区域: ({screenX}, {screenY}, {width}, {height})");
        
        CaptureScreen(screenX, screenY, (int)width, (int)height);
    }
    
    void CaptureScreen(int x, int y, int width, int height)
    {
        try
        {
            IntPtr hdcScreen = GetDC(IntPtr.Zero);
            IntPtr hdcMem = CreateCompatibleDC(hdcScreen);
            IntPtr hBitmap = CreateCompatibleBitmap(hdcScreen, width, height);
            IntPtr hOld = SelectObject(hdcMem, hBitmap);
            
            BitBlt(hdcMem, 0, 0, width, height, hdcScreen, x, y, SRCCOPY);
            
            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(BITMAPINFOHEADER));
            bmi.bmiHeader.biWidth = width;
            bmi.bmiHeader.biHeight = -height;
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 24;
            bmi.bmiHeader.biCompression = 0;
            
            int stride = ((width * 3 + 3) / 4) * 4;
            byte[] imageData = new byte[stride * height];
            
            GetDIBits(hdcMem, hBitmap, 0, (uint)height, imageData, ref bmi, DIB_RGB_COLORS);
            
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            Color[] pixels = new Color[width * height];
            
            for (int row = 0; row < height; row++)
            {
                for (int col = 0; col < width; col++)
                {
                    int srcIndex = row * stride + col * 3;
                    int dstIndex = row * width + col;
                    pixels[dstIndex] = new Color(
                        imageData[srcIndex + 2] / 255f,
                        imageData[srcIndex + 1] / 255f,
                        imageData[srcIndex] / 255f
                    );
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string filename = $"Screenshot_{timestamp}.png";
            string fullPath = Path.Combine(savePath, filename);
            
            byte[] bytes = texture.EncodeToPNG();
            File.WriteAllBytes(fullPath, bytes);
            
            Debug.Log($"[区域截图] 截图已保存: {fullPath}");
            
            Destroy(texture);
            SelectObject(hdcMem, hOld);
            DeleteObject(hBitmap);
            DeleteDC(hdcMem);
            ReleaseDC(IntPtr.Zero, hdcScreen);
        }
        catch (Exception ex)
        {
            Debug.LogError($"[区域截图] 截图失败: {ex.Message}");
        }
    }
    
    void OnDestroy()
    {
        isRunning = false;
        if (hotkeyThread != null && hotkeyThread.IsAlive)
        {
            hotkeyThread.Join(1000);
        }
    }
    
    void OnApplicationQuit()
    {
        OnDestroy();
    }
}
