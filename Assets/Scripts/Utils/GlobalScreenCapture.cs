using UnityEngine;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

/// <summary>
/// 全局屏幕截图 - 使用后台线程监听热键
/// 可以在游戏外截图
/// </summary>
public class GlobalScreenCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    [Tooltip("热键：Ctrl+Shift+F12")]
    public bool useGlobalHotkey = true;
    
    // Windows API
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);
    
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
    
    // 虚拟键码
    private const int VK_F12 = 0x7B;
    private const int VK_CONTROL = 0x11;
    private const int VK_SHIFT = 0x10;
    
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
    private bool captureRequested = false;
    private int screenWidth;
    private int screenHeight;
    
    void Start()
    {
        // 获取屏幕分辨率
        screenWidth = Screen.currentResolution.width;
        screenHeight = Screen.currentResolution.height;
        
        // 创建截图保存文件夹
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        if (useGlobalHotkey)
        {
            // 启动后台线程监听热键
            isRunning = true;
            hotkeyThread = new Thread(HotkeyListenerThread);
            hotkeyThread.IsBackground = true;
            hotkeyThread.Start();
            
            Debug.Log("[全局截图] 截图功能已启动");
            Debug.Log("[全局截图] 按 F12 截取整个屏幕（可在游戏外使用）");
            Debug.Log($"[全局截图] 屏幕分辨率: {screenWidth} x {screenHeight}");
        }
    }
    
    void Update()
    {
        // 检查是否有截图请求
        if (captureRequested)
        {
            captureRequested = false;
            CaptureFullScreen();
        }
    }
    
    /// <summary>
    /// 热键监听线程
    /// </summary>
    void HotkeyListenerThread()
    {
        bool wasPressed = false;
        
        while (isRunning)
        {
            try
            {
                // 检查 F12 键
                bool f12Pressed = (GetAsyncKeyState(VK_F12) & 0x8000) != 0;
                
                // 检测按键按下事件（边缘触发）
                if (f12Pressed && !wasPressed)
                {
                    captureRequested = true;
                    Debug.Log("[全局截图] 检测到热键 F12");
                }
                
                wasPressed = f12Pressed;
                
                // 降低CPU占用（20ms检测一次，足够快）
                Thread.Sleep(20);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[全局截图] 热键监听错误: {ex.Message}");
            }
        }
    }
    
    /// <summary>
    /// 截取整个屏幕
    /// </summary>
    void CaptureFullScreen()
    {
        try
        {
            Debug.Log("[全局截图] 开始截取整个屏幕...");
            
            // 获取屏幕DC
            IntPtr hdcScreen = GetDC(IntPtr.Zero);
            IntPtr hdcMem = CreateCompatibleDC(hdcScreen);
            IntPtr hBitmap = CreateCompatibleBitmap(hdcScreen, screenWidth, screenHeight);
            IntPtr hOld = SelectObject(hdcMem, hBitmap);
            
            // 复制整个屏幕到内存DC
            BitBlt(hdcMem, 0, 0, screenWidth, screenHeight, hdcScreen, 0, 0, SRCCOPY);
            
            // 准备BITMAPINFO结构
            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(BITMAPINFOHEADER));
            bmi.bmiHeader.biWidth = screenWidth;
            bmi.bmiHeader.biHeight = -screenHeight; // 负值表示从上到下
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 24; // RGB
            bmi.bmiHeader.biCompression = 0; // BI_RGB
            
            // 计算图像大小
            int stride = ((screenWidth * 3 + 3) / 4) * 4; // 4字节对齐
            byte[] imageData = new byte[stride * screenHeight];
            
            // 获取位图数据
            GetDIBits(hdcMem, hBitmap, 0, (uint)screenHeight, imageData, ref bmi, DIB_RGB_COLORS);
            
            // 转换为Texture2D
            Texture2D texture = new Texture2D(screenWidth, screenHeight, TextureFormat.RGB24, false);
            
            // BGR转RGB并填充纹理
            Color[] pixels = new Color[screenWidth * screenHeight];
            for (int row = 0; row < screenHeight; row++)
            {
                for (int col = 0; col < screenWidth; col++)
                {
                    int srcIndex = row * stride + col * 3;
                    int dstIndex = row * screenWidth + col;
                    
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
            
            Debug.Log($"[全局截图] 截图已保存: {fullPath}");
            Debug.Log($"[全局截图] 分辨率: {screenWidth} x {screenHeight}");
            
            // 清理资源
            Destroy(texture);
            SelectObject(hdcMem, hOld);
            DeleteObject(hBitmap);
            DeleteDC(hdcMem);
            ReleaseDC(IntPtr.Zero, hdcScreen);
        }
        catch (Exception ex)
        {
            Debug.LogError($"[全局截图] 截图失败: {ex.Message}\n{ex.StackTrace}");
        }
    }
    
    void OnDestroy()
    {
        // 停止热键监听线程
        isRunning = false;
        if (hotkeyThread != null && hotkeyThread.IsAlive)
        {
            hotkeyThread.Join(1000); // 等待最多1秒
        }
        
        Debug.Log("[全局截图] 截图功能已关闭");
    }
    
    void OnApplicationQuit()
    {
        OnDestroy();
    }
}
