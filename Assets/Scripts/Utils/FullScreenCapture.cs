using UnityEngine;
using System;
using System.IO;
using System.Runtime.InteropServices;

/// <summary>
/// 全屏截图功能 - 截取整个电脑屏幕（所有显示器）
/// 支持F12快捷键和自定义区域选择
/// </summary>
public class FullScreenCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    [Tooltip("是否启用F12快捷键")]
    public bool enableF12Hotkey = true;
    
    [Header("区域选择UI")]
    [Tooltip("选择框的颜色")]
    public Color selectionBoxColor = new Color(0, 1, 0, 0.3f);
    
    [Tooltip("选择框边框颜色")]
    public Color selectionBorderColor = Color.green;
    
    [Tooltip("选择框边框宽度")]
    public float borderWidth = 3f;
    
    // Windows API - 热键相关
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    
    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    
    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();
    
    private const int WM_HOTKEY = 0x0312;
    private const uint MOD_NONE = 0x0000;
    private const uint VK_F12 = 0x7B;
    private const int HOTKEY_ID = 9000;
    
    // Windows API - 截图相关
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
    
    // 私有变量
    private bool isSelecting = false;
    private Vector2 selectionStart;
    private Vector2 selectionEnd;
    private string savePath;
    private Texture2D overlayTexture;
    private int screenWidth;
    private int screenHeight;
    
    void Start()
    {
        // 获取主显示器分辨率
        screenWidth = Screen.currentResolution.width;
        screenHeight = Screen.currentResolution.height;
        
        // 创建截图保存文件夹
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
            Debug.Log($"[全屏截图] 创建截图文件夹: {savePath}");
        }
        
        Debug.Log($"[全屏截图] 截图功能已启动 - 按F12截取整个电脑屏幕");
        Debug.Log($"[全屏截图] 屏幕分辨率: {screenWidth} x {screenHeight}");
    }
    
    void Update()
    {
        // F12快捷键
        if (enableF12Hotkey && Input.GetKeyDown(KeyCode.F12))
        {
            if (!isSelecting)
            {
                StartSelection();
            }
        }
        
        // 区域选择逻辑
        if (isSelecting)
        {
            // 鼠标左键按下 - 开始选择
            if (Input.GetMouseButtonDown(0))
            {
                selectionStart = Input.mousePosition;
                selectionEnd = Input.mousePosition;
            }
            
            // 鼠标拖动 - 更新选择区域
            if (Input.GetMouseButton(0))
            {
                selectionEnd = Input.mousePosition;
            }
            
            // 鼠标左键释放 - 完成选择并截图
            if (Input.GetMouseButtonUp(0))
            {
                isSelecting = false;
                CaptureSelectedArea();
            }
            
            // ESC取消
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CancelSelection();
            }
        }
    }
    
    void OnGUI()
    {
        if (isSelecting)
        {
            // 绘制半透明遮罩
            DrawScreenOverlay();
            
            // 绘制选择框
            DrawSelectionBox();
            
            // 绘制提示文字
            DrawInstructions();
        }
    }
    
    /// <summary>
    /// 开始区域选择
    /// </summary>
    public void StartSelection()
    {
        isSelecting = true;
        selectionStart = Vector2.zero;
        selectionEnd = Vector2.zero;
        Debug.Log("[全屏截图] 开始选择截图区域 - 拖动鼠标选择区域，ESC取消");
    }
    
    /// <summary>
    /// 取消选择
    /// </summary>
    void CancelSelection()
    {
        isSelecting = false;
        Debug.Log("[全屏截图] 已取消截图");
    }
    
    /// <summary>
    /// 截取选中区域
    /// </summary>
    void CaptureSelectedArea()
    {
        // 计算选择区域（Unity窗口坐标）
        float winX = Mathf.Min(selectionStart.x, selectionEnd.x);
        float winY = Mathf.Min(selectionStart.y, selectionEnd.y);
        float width = Mathf.Abs(selectionEnd.x - selectionStart.x);
        float height = Mathf.Abs(selectionEnd.y - selectionStart.y);
        
        // 检查区域大小
        if (width < 10 || height < 10)
        {
            Debug.LogWarning("[全屏截图] 选择区域太小，已取消");
            return;
        }
        
        // 转换为屏幕坐标（从左上角开始）
        // Unity窗口位置
        int windowX = Screen.mainWindowPosition.x;
        int windowY = Screen.mainWindowPosition.y;
        
        // Unity坐标系是从左下角开始，需要转换
        winY = Screen.height - winY - height;
        
        // 转换为屏幕绝对坐标
        int screenX = windowX + (int)winX;
        int screenY = windowY + (int)winY;
        
        Debug.Log($"[全屏截图] Unity窗口位置: ({windowX}, {windowY})");
        Debug.Log($"[全屏截图] 选择区域（窗口坐标）: ({winX}, {winY}, {width}, {height})");
        Debug.Log($"[全屏截图] 截图区域（屏幕坐标）: ({screenX}, {screenY}, {width}, {height})");
        
        // 截取屏幕区域
        CaptureScreen(screenX, screenY, (int)width, (int)height);
    }
    
    /// <summary>
    /// 使用Windows API截取屏幕
    /// </summary>
    void CaptureScreen(int x, int y, int width, int height)
    {
        try
        {
            // 确保区域在屏幕范围内
            x = Mathf.Clamp(x, 0, screenWidth - width);
            y = Mathf.Clamp(y, 0, screenHeight - height);
            width = Mathf.Clamp(width, 1, screenWidth - x);
            height = Mathf.Clamp(height, 1, screenHeight - y);
            
            // 获取屏幕DC
            IntPtr hdcScreen = GetDC(IntPtr.Zero);
            IntPtr hdcMem = CreateCompatibleDC(hdcScreen);
            IntPtr hBitmap = CreateCompatibleBitmap(hdcScreen, width, height);
            IntPtr hOld = SelectObject(hdcMem, hBitmap);
            
            // 复制屏幕内容到内存DC
            BitBlt(hdcMem, 0, 0, width, height, hdcScreen, x, y, SRCCOPY);
            
            // 准备BITMAPINFO结构
            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(BITMAPINFOHEADER));
            bmi.bmiHeader.biWidth = width;
            bmi.bmiHeader.biHeight = -height; // 负值表示从上到下
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 24; // RGB
            bmi.bmiHeader.biCompression = 0; // BI_RGB
            
            // 计算图像大小
            int stride = ((width * 3 + 3) / 4) * 4; // 4字节对齐
            byte[] imageData = new byte[stride * height];
            
            // 获取位图数据
            GetDIBits(hdcMem, hBitmap, 0, (uint)height, imageData, ref bmi, DIB_RGB_COLORS);
            
            // 转换为Texture2D
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            
            // BGR转RGB并填充纹理
            Color[] pixels = new Color[width * height];
            for (int row = 0; row < height; row++)
            {
                for (int col = 0; col < width; col++)
                {
                    int srcIndex = row * stride + col * 3;
                    int dstIndex = row * width + col;
                    
                    // BGR -> RGB
                    pixels[dstIndex] = new Color(
                        imageData[srcIndex + 2] / 255f,
                        imageData[srcIndex + 1] / 255f,
                        imageData[srcIndex] / 255f
                    );
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            
            // 保存文件
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string filename = $"Screenshot_{timestamp}.png";
            string fullPath = Path.Combine(savePath, filename);
            
            byte[] bytes = texture.EncodeToPNG();
            File.WriteAllBytes(fullPath, bytes);
            
            Debug.Log($"[全屏截图] 截图已保存: {fullPath}");
            
            // 清理资源
            Destroy(texture);
            SelectObject(hdcMem, hOld);
            DeleteObject(hBitmap);
            DeleteDC(hdcMem);
            ReleaseDC(IntPtr.Zero, hdcScreen);
        }
        catch (Exception ex)
        {
            Debug.LogError($"[全屏截图] 截图失败: {ex.Message}\n{ex.StackTrace}");
        }
    }
    
    /// <summary>
    /// 绘制屏幕遮罩
    /// </summary>
    void DrawScreenOverlay()
    {
        Color overlayColor = new Color(0, 0, 0, 0.5f);
        
        if (overlayTexture == null)
        {
            overlayTexture = new Texture2D(1, 1);
            overlayTexture.SetPixel(0, 0, overlayColor);
            overlayTexture.Apply();
        }
        
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), overlayTexture);
    }
    
    /// <summary>
    /// 绘制选择框
    /// </summary>
    void DrawSelectionBox()
    {
        if (selectionStart == Vector2.zero && selectionEnd == Vector2.zero)
            return;
        
        // 转换坐标
        Vector2 guiStart = new Vector2(selectionStart.x, Screen.height - selectionStart.y);
        Vector2 guiEnd = new Vector2(selectionEnd.x, Screen.height - selectionEnd.y);
        
        float x = Mathf.Min(guiStart.x, guiEnd.x);
        float y = Mathf.Min(guiStart.y, guiEnd.y);
        float width = Mathf.Abs(guiEnd.x - guiStart.x);
        float height = Mathf.Abs(guiEnd.y - guiStart.y);
        
        Rect selectionRect = new Rect(x, y, width, height);
        
        // 绘制半透明填充
        Texture2D fillTexture = new Texture2D(1, 1);
        fillTexture.SetPixel(0, 0, selectionBoxColor);
        fillTexture.Apply();
        GUI.DrawTexture(selectionRect, fillTexture);
        Destroy(fillTexture);
        
        // 绘制边框
        Texture2D borderTexture = new Texture2D(1, 1);
        borderTexture.SetPixel(0, 0, selectionBorderColor);
        borderTexture.Apply();
        
        // 上下左右边框
        GUI.DrawTexture(new Rect(x, y, width, borderWidth), borderTexture);
        GUI.DrawTexture(new Rect(x, y + height - borderWidth, width, borderWidth), borderTexture);
        GUI.DrawTexture(new Rect(x, y, borderWidth, height), borderTexture);
        GUI.DrawTexture(new Rect(x + width - borderWidth, y, borderWidth, height), borderTexture);
        
        Destroy(borderTexture);
        
        // 显示尺寸信息
        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.white;
        style.fontSize = 16;
        style.fontStyle = FontStyle.Bold;
        
        string sizeText = $"{(int)width} x {(int)height}";
        Vector2 textSize = style.CalcSize(new GUIContent(sizeText));
        
        // 绘制文字阴影
        GUI.color = Color.black;
        GUI.Label(new Rect(x + width - textSize.x - 4, y + height + 6, textSize.x, textSize.y), sizeText, style);
        
        // 绘制文字
        GUI.color = Color.white;
        GUI.Label(new Rect(x + width - textSize.x - 5, y + height + 5, textSize.x, textSize.y), sizeText, style);
        GUI.color = Color.white;
    }
    
    /// <summary>
    /// 绘制操作提示
    /// </summary>
    void DrawInstructions()
    {
        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.white;
        style.fontSize = 18;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.UpperCenter;
        
        string instructions = "拖动鼠标选择截图区域（截取整个电脑屏幕） | ESC取消";
        
        // 绘制阴影
        GUI.color = Color.black;
        GUI.Label(new Rect(1, 21, Screen.width, 30), instructions, style);
        
        // 绘制文字
        GUI.color = Color.white;
        GUI.Label(new Rect(0, 20, Screen.width, 30), instructions, style);
        GUI.color = Color.white;
    }
    
    void OnDestroy()
    {
        if (overlayTexture != null)
            Destroy(overlayTexture);
    }
}
