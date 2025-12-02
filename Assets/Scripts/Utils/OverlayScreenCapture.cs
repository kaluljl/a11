using UnityEngine;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Diagnostics;

/// <summary>
/// 覆盖层截图 - 按F12后创建透明覆盖层选择区域
/// 不会影响其他窗口，可以截取任何内容
/// </summary>
public class OverlayScreenCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    // Windows API - 热键
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);
    
    // Windows API - 鼠标
    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);
    
    [StructLayout(LayoutKind.Sequential)]
    public struct POINT
    {
        public int X;
        public int Y;
    }
    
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
    private const int VK_LBUTTON = 0x01;
    private const int VK_ESCAPE = 0x1B;
    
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
    private string exePath;
    private Process overlayProcess;
    private int screenWidth;
    private int screenHeight;
    
    void Start()
    {
        screenWidth = Screen.currentResolution.width;
        screenHeight = Screen.currentResolution.height;
        
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        // 创建截图助手程序
        CreateScreenshotHelper();
        
        UnityEngine.Debug.Log("[覆盖层截图] 截图功能已启动");
        UnityEngine.Debug.Log("[覆盖层截图] 按 F12 开始截图（在任何地方都可以使用）");
        UnityEngine.Debug.Log($"[覆盖层截图] 屏幕分辨率: {screenWidth} x {screenHeight}");
    }
    
    void Update()
    {
        // 检查F12键
        if (Input.GetKeyDown(KeyCode.F12))
        {
            StartScreenshot();
        }
        
        // 检查是否有新的截图文件
        CheckForNewScreenshot();
    }
    
    void CreateScreenshotHelper()
    {
        // 创建一个简单的批处理文件来启动PowerShell截图脚本
        string scriptPath = Path.Combine(Application.dataPath, "..", "screenshot_helper.ps1");
        
        string psScript = @"
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$screen = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
$bitmap = New-Object System.Drawing.Bitmap($screen.Width, $screen.Height)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)

# 创建全屏窗口
$form = New-Object System.Windows.Forms.Form
$form.FormBorderStyle = 'None'
$form.WindowState = 'Maximized'
$form.TopMost = $true
$form.BackColor = [System.Drawing.Color]::Black
$form.Opacity = 0.3
$form.Cursor = [System.Windows.Forms.Cursors]::Cross

$startPoint = $null
$endPoint = $null
$selecting = $false

$form.Add_MouseDown({
    $script:startPoint = $_.Location
    $script:selecting = $true
})

$form.Add_MouseMove({
    if ($script:selecting) {
        $script:endPoint = $_.Location
        $form.Invalidate()
    }
})

$form.Add_MouseUp({
    $script:selecting = $false
    $form.Close()
})

$form.Add_KeyDown({
    if ($_.KeyCode -eq 'Escape') {
        $form.Close()
    }
})

$form.Add_Paint({
    if ($script:startPoint -and $script:endPoint) {
        $x = [Math]::Min($script:startPoint.X, $script:endPoint.X)
        $y = [Math]::Min($script:startPoint.Y, $script:endPoint.Y)
        $w = [Math]::Abs($script:endPoint.X - $script:startPoint.X)
        $h = [Math]::Abs($script:endPoint.Y - $script:startPoint.Y)
        
        $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::Lime, 2)
        $_.Graphics.DrawRectangle($pen, $x, $y, $w, $h)
    }
})

$form.ShowDialog()

if ($startPoint -and $endPoint) {
    $x = [Math]::Min($startPoint.X, $endPoint.X)
    $y = [Math]::Min($startPoint.Y, $endPoint.Y)
    $w = [Math]::Abs($endPoint.X - $startPoint.X)
    $h = [Math]::Abs($endPoint.Y - $startPoint.Y)
    
    if ($w -gt 10 -and $h -gt 10) {
        $graphics.CopyFromScreen($x, $y, 0, 0, [System.Drawing.Size]::new($w, $h))
        $timestamp = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
        $filename = ""Screenshot_$timestamp.png""
        $savePath = Join-Path $args[0] $filename
        $bitmap.Save($savePath, [System.Drawing.Imaging.ImageFormat]::Png)
        Write-Host ""Screenshot saved: $savePath""
    }
}

$graphics.Dispose()
$bitmap.Dispose()
";
        
        File.WriteAllText(scriptPath, psScript);
        exePath = scriptPath;
        
        UnityEngine.Debug.Log($"[覆盖层截图] 截图助手已创建: {scriptPath}");
    }
    
    void StartScreenshot()
    {
        try
        {
            UnityEngine.Debug.Log("[覆盖层截图] 启动截图助手...");
            
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "powershell.exe";
            startInfo.Arguments = $"-ExecutionPolicy Bypass -File \"{exePath}\" \"{savePath}\"";
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.CreateNoWindow = true;
            
            overlayProcess = Process.Start(startInfo);
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[覆盖层截图] 启动失败: {ex.Message}");
        }
    }
    
    private DateTime lastCheckTime = DateTime.MinValue;
    
    void CheckForNewScreenshot()
    {
        // 每秒检查一次
        if ((DateTime.Now - lastCheckTime).TotalSeconds < 1)
            return;
        
        lastCheckTime = DateTime.Now;
        
        if (!Directory.Exists(savePath))
            return;
        
        // 查找最新的截图文件
        DirectoryInfo dir = new DirectoryInfo(savePath);
        FileInfo[] files = dir.GetFiles("Screenshot_*.png");
        
        if (files.Length > 0)
        {
            Array.Sort(files, (a, b) => b.LastWriteTime.CompareTo(a.LastWriteTime));
            FileInfo latest = files[0];
            
            // 如果是最近5秒内创建的
            if ((DateTime.Now - latest.LastWriteTime).TotalSeconds < 5)
            {
                UnityEngine.Debug.Log($"[覆盖层截图] 截图已保存: {latest.FullName}");
            }
        }
    }
    
    void OnDestroy()
    {
        if (overlayProcess != null && !overlayProcess.HasExited)
        {
            overlayProcess.Kill();
        }
    }
    
    void OnApplicationQuit()
    {
        OnDestroy();
    }
}
