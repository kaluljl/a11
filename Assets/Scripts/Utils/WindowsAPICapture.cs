using UnityEngine;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;

/// <summary>
/// Windows API截图 - 使用专业的Windows API实现QQ级别的全局截图
/// 基于GetDC、BitBlt、SetWindowsHookEx等核心API
/// </summary>
public class WindowsAPICapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    [Tooltip("禁用全局钩子，只使用Unity Input（推荐，避免键盘失效）")]
    public bool disableGlobalHook = true;
    
    [Tooltip("截图快捷键")]
    public KeyCode screenshotKey = KeyCode.F12;
    
    [Tooltip("备用快捷键（Ctrl+Shift+S）")]
    public bool enableCtrlShiftS = true;
    
    // Windows API - 屏幕捕获
    [DllImport("user32.dll")]
    private static extern IntPtr GetDC(IntPtr hwnd);
    
    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
    
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
    
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int nWidth, int nHeight);
    
    [DllImport("gdi32.dll")]
    private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hObject);
    
    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(IntPtr hdcDest, int xDest, int yDest, int wDest, int hDest, IntPtr hdcSource, int xSrc, int ySrc, int RasterOp);
    
    [DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr hdc);
    
    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr hObject);
    
    [DllImport("gdi32.dll")]
    private static extern int GetDIBits(IntPtr hdc, IntPtr hbmp, uint uStartScan, uint cScanLines, byte[] lpvBits, ref BITMAPINFO lpbmi, uint uUsage);
    
    // Windows API - 全局钩子
    [DllImport("user32.dll")]
    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
    
    [DllImport("user32.dll")]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);
    
    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
    
    [DllImport("kernel32.dll")]
    private static extern IntPtr GetModuleHandle(string lpModuleName);
    
    // 常量定义
    private const int WH_KEYBOARD_LL = 13;
    private const int WM_KEYDOWN = 0x0100;
    private const int VK_F12 = 0x7B;
    private const int SRCCOPY = 0x00CC0020;
    private const int DIB_RGB_COLORS = 0;
    
    // 结构体定义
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
    
    // 钩子委托
    private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
    
    // 私有变量
    private string savePath;
    private IntPtr hookId = IntPtr.Zero;
    private LowLevelKeyboardProc hookProc; // 保持引用防止GC回收
    private Process overlayProcess;
    private bool isCapturing = false;
    private DateTime lastCaptureTime = DateTime.MinValue;
    private float hookCheckTimer = 0f;
    private const float HOOK_CHECK_INTERVAL = 5f; // 每5秒检查一次钩子状态
    
    void Start()
    {
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        // 安装全局键盘钩子（可选）
        if (!disableGlobalHook)
        {
            InstallKeyboardHook();
        }
        else
        {
            UnityEngine.Debug.Log("[Windows API截图] 已禁用全局钩子，使用Unity Input（避免键盘失效）");
        }
        
        UnityEngine.Debug.Log("[Windows API截图] ========== 截图功能已启动 ==========");
        UnityEngine.Debug.Log("[Windows API截图] 使用专业Windows API实现");
        
        // 显示可用的快捷键
        if (disableGlobalHook)
        {
            UnityEngine.Debug.Log($"[Windows API截图] 📸 快捷键1: {screenshotKey}（需要Unity窗口有焦点）");
            if (enableCtrlShiftS)
            {
                UnityEngine.Debug.Log("[Windows API截图] 📸 快捷键2: Ctrl+Shift+S");
            }
            UnityEngine.Debug.Log("[Windows API截图] 💬 语音命令: 说\"截图\"或\"截屏\"");
        }
        else
        {
            UnityEngine.Debug.Log($"[Windows API截图] 📸 全局快捷键: {screenshotKey}（任何时候都可用）");
        }
        
        UnityEngine.Debug.Log($"[Windows API截图] 💾 截图保存到: {savePath}");
        UnityEngine.Debug.Log("[Windows API截图] 📋 截图将自动复制到剪贴板");
        UnityEngine.Debug.Log("[Windows API截图] ========================================");
    }
    
    void Update()
    {
        // 定期检查钩子是否有效（仅当启用全局钩子时）
        if (!disableGlobalHook)
        {
            hookCheckTimer += Time.deltaTime;
            if (hookCheckTimer >= HOOK_CHECK_INTERVAL)
            {
                hookCheckTimer = 0f;
                CheckAndRestoreHook();
            }
        }
        
        // Unity键盘监听（主要方式）
        bool shouldCapture = false;
        
        // 主快捷键
        if (Input.GetKeyDown(screenshotKey))
        {
            UnityEngine.Debug.Log($"[Windows API截图] 检测到{screenshotKey}按键");
            shouldCapture = true;
        }
        
        // 备用快捷键 Ctrl+Shift+S
        if (enableCtrlShiftS && 
            (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) &&
            (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) &&
            Input.GetKeyDown(KeyCode.S))
        {
            UnityEngine.Debug.Log("[Windows API截图] 检测到Ctrl+Shift+S快捷键");
            shouldCapture = true;
        }
        
        if (shouldCapture && !isCapturing)
        {
            StartScreenCapture();
        }
        
        // 检查截图完成标志文件
        if (isCapturing)
        {
            string flagFile = Path.Combine(savePath, "capture_done.flag");
            if (File.Exists(flagFile))
            {
                try
                {
                    string result = File.ReadAllText(flagFile).Trim();
                    if (result == "done")
                    {
                        UnityEngine.Debug.Log("[Windows API截图] 截图已完成");
                    }
                    else if (result == "cancelled")
                    {
                        UnityEngine.Debug.Log("[Windows API截图] 截图已取消");
                    }
                    
                    // 重置状态
                    isCapturing = false;
                    
                    // 删除标志文件
                    File.Delete(flagFile);
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogWarning($"[Windows API截图] 读取标志文件失败: {ex.Message}");
                }
            }
        }
        
        // 检查虚拟AI人物分析请求标志文件
        string doubaoFlagFile = Path.Combine(savePath, "doubao_analyze.flag");
        if (File.Exists(doubaoFlagFile))
        {
            try
            {
                string imagePath = File.ReadAllText(doubaoFlagFile).Trim();
                UnityEngine.Debug.Log($"[Windows API截图] 用户请求虚拟AI人物分析: {imagePath}");
                
                // 查找虚拟AI人物分析器并开始分析
                DoubaoImageAnalyzer analyzer = FindObjectOfType<DoubaoImageAnalyzer>();
                if (analyzer != null)
                {
                    analyzer.AnalyzeImage(imagePath, "我给你发了一个图片请分析图片具体内容");
                }
                else
                {
                    UnityEngine.Debug.LogWarning("[Windows API截图] 未找到虚拟AI人物分析器组件");
                }
                
                // 删除标志文件
                File.Delete(doubaoFlagFile);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning($"[Windows API截图] 处理虚拟AI人物分析请求失败: {ex.Message}");
            }
        }
    }
    
    void InstallKeyboardHook()
    {
        try
        {
            // 先卸载旧钩子
            if (hookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(hookId);
                hookId = IntPtr.Zero;
            }
            
            // 重新创建委托并安装钩子
            hookProc = HookCallback;
            IntPtr moduleHandle = GetModuleHandle(null); // 使用null获取当前进程模块
            hookId = SetWindowsHookEx(WH_KEYBOARD_LL, hookProc, moduleHandle, 0);
            
            if (hookId != IntPtr.Zero)
            {
                UnityEngine.Debug.Log($"[Windows API截图] 全局键盘钩子安装成功 (HookID: {hookId})");
            }
            else
            {
                int error = Marshal.GetLastWin32Error();
                UnityEngine.Debug.LogError($"[Windows API截图] 全局键盘钩子安装失败 (Error Code: {error})");
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[Windows API截图] 钩子安装异常: {ex.Message}\n{ex.StackTrace}");
        }
    }
    
    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN)
        {
            int vkCode = Marshal.ReadInt32(lParam);
            
            if (vkCode == VK_F12)
            {
                // 防重复触发：检查是否正在截图或距离上次截图时间太短
                DateTime now = DateTime.Now;
                if (!isCapturing && (now - lastCaptureTime).TotalMilliseconds > 500)
                {
                    UnityEngine.Debug.Log("[Windows API截图] 检测到F12按键");
                    lastCaptureTime = now;
                    StartScreenCapture();
                }
                else
                {
                    UnityEngine.Debug.Log("[Windows API截图] F12重复触发已忽略");
                }
            }
        }
        
        return CallNextHookEx(hookId, nCode, wParam, lParam);
    }
    
    public void StartScreenCapture()
    {
        // 设置正在截图标志
        isCapturing = true;
        
        // 创建截图选择界面
        CreateScreenshotOverlay();
    }
    
    /// <summary>
    /// 语音触发截图方法
    /// </summary>
    public void TriggerScreenshotByVoice()
    {
        if (isCapturing)
        {
            UnityEngine.Debug.Log("[Windows API截图] 正在截图中，忽略语音触发");
            return;
        }
        
        UnityEngine.Debug.Log("[Windows API截图] 语音触发截图");
        StartScreenCapture();
    }
    
    void CreateScreenshotOverlay()
    {
        string overlayScript = Path.Combine(Application.dataPath, "..", "ScreenshotOverlay.ps1");
        
        string psScript = $@"
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

Write-Host ""Starting screenshot overlay...""

# 创建全屏覆盖窗体
$form = New-Object System.Windows.Forms.Form
$form.FormBorderStyle = [System.Windows.Forms.FormBorderStyle]::None
$form.WindowState = [System.Windows.Forms.FormWindowState]::Maximized
$form.TopMost = $true
$form.BackColor = [System.Drawing.Color]::Black
$form.Opacity = 0.3
$form.Cursor = [System.Windows.Forms.Cursors]::Cross
$form.ShowInTaskbar = $false
$form.KeyPreview = $true
$form.TabStop = $true
$form.CanFocus = $true

Write-Host ""Form created, setting up events...""

$startPoint = $null
$endPoint = $null
$selecting = $false

# 鼠标按下事件
$mouseDownHandler = {{
    Write-Host ""Mouse down: $($_.Button) at $($_.Location)""
    if ($_.Button -eq [System.Windows.Forms.MouseButtons]::Left) {{
        $script:startPoint = $_.Location
        $script:selecting = $true
        Write-Host ""Selection started at: $($script:startPoint)""
    }}
}}
$form.Add_MouseDown($mouseDownHandler)

# 鼠标移动事件
$mouseMoveHandler = {{
    if ($script:selecting) {{
        $script:endPoint = $_.Location
        $form.Invalidate()
    }}
}}
$form.Add_MouseMove($mouseMoveHandler)

# 鼠标释放事件
$mouseUpHandler = {{
    Write-Host ""Mouse up: $($_.Button) at $($_.Location)""
    if ($_.Button -eq [System.Windows.Forms.MouseButtons]::Left -and $script:selecting) {{
        $script:selecting = $false
        
        # 计算截图区域
        $x = [Math]::Min($script:startPoint.X, $script:endPoint.X)
        $y = [Math]::Min($script:startPoint.Y, $script:endPoint.Y)
        $w = [Math]::Abs($script:endPoint.X - $script:startPoint.X)
        $h = [Math]::Abs($script:endPoint.Y - $script:startPoint.Y)
        
        Write-Host ""Capture region: $x, $y, $w, $h""
        
        if ($w -gt 10 -and $h -gt 10) {{
            Write-Host ""Starting capture...""
            Capture-ScreenRegion $x $y $w $h '{savePath.Replace("\\", "\\\\")}'
        }} else {{
            Write-Host ""Region too small, skipping capture""
        }}
        
        # 通知Unity截图完成（创建标志文件）
        $flagFile = Join-Path '{savePath.Replace("\\", "\\\\")}' 'capture_done.flag'
        'done' | Out-File -FilePath $flagFile -Encoding UTF8
        
        $form.Close()
        [System.Windows.Forms.Application]::Exit()
    }}
}}
$form.Add_MouseUp($mouseUpHandler)

# 键盘事件
$keyDownHandler = {{
    Write-Host ""Key pressed: $($_.KeyCode)""
    if ($_.KeyCode -eq [System.Windows.Forms.Keys]::Escape) {{
        Write-Host ""ESC pressed, closing form""
        
        # 通知Unity截图取消（创建标志文件）
        $flagFile = Join-Path '{savePath.Replace("\\", "\\\\")}' 'capture_done.flag'
        'cancelled' | Out-File -FilePath $flagFile -Encoding UTF8
        
        $form.Close()
        [System.Windows.Forms.Application]::Exit()
    }}
}}
$form.Add_KeyDown($keyDownHandler)

$form.Add_Paint({{
    # 绘制提示
    $hint = ""拖动鼠标选择截图区域，ESC取消 | 自动保存文件并复制到剪贴板""
    $font = New-Object System.Drawing.Font('Microsoft YaHei', 16, [System.Drawing.FontStyle]::Bold)
    $brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
    $shadowBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::Black)
    
    $textSize = $_.Graphics.MeasureString($hint, $font)
    $x = ($form.Width - $textSize.Width) / 2
    $y = 40
    
    $_.Graphics.DrawString($hint, $font, $shadowBrush, $x + 1, $y + 1)
    $_.Graphics.DrawString($hint, $font, $brush, $x, $y)
    
    # 绘制选择框
    if ($script:selecting -and $script:startPoint -and $script:endPoint) {{
        $sx = [Math]::Min($script:startPoint.X, $script:endPoint.X)
        $sy = [Math]::Min($script:startPoint.Y, $script:endPoint.Y)
        $sw = [Math]::Abs($script:endPoint.X - $script:startPoint.X)
        $sh = [Math]::Abs($script:endPoint.Y - $script:startPoint.Y)
        
        # 红色选择框（QQ风格）
        $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::Red, 2)
        $_.Graphics.DrawRectangle($pen, $sx, $sy, $sw, $sh)
        $pen.Dispose()
        
        # 尺寸显示
        $sizeText = ""$sw × $sh""
        $sizeFont = New-Object System.Drawing.Font('Arial', 12, [System.Drawing.FontStyle]::Bold)
        $sizeBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::Yellow)
        $_.Graphics.DrawString($sizeText, $sizeFont, $sizeBrush, $sx + $sw - 80, $sy + $sh + 5)
        $sizeFont.Dispose()
        $sizeBrush.Dispose()
    }}
    
    $font.Dispose()
    $brush.Dispose()
    $shadowBrush.Dispose()
}})

# 截图保存函数
function Capture-ScreenRegion($x, $y, $w, $h, $SavePath) {{
    Write-Host ""Capture-ScreenRegion called with: $x, $y, $w, $h, $SavePath""
    
    try {{
        # 确保保存目录存在
        if (-not (Test-Path $SavePath)) {{
            New-Item -ItemType Directory -Path $SavePath -Force
            Write-Host ""Created directory: $SavePath""
        }}
        
        # 使用.NET的Graphics.CopyFromScreen方法（基于Windows API）
        $bitmap = New-Object System.Drawing.Bitmap($w, $h)
        $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
        $graphics.CopyFromScreen($x, $y, 0, 0, [System.Drawing.Size]::new($w, $h))
        
        # 生成文件名
        $timestamp = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
        $filename = ""Screenshot_$timestamp.png""
        $fullPath = Join-Path $SavePath $filename
        
        Write-Host ""Saving to: $fullPath""
        
        # 保存截图
        $bitmap.Save($fullPath, [System.Drawing.Imaging.ImageFormat]::Png)
        
        Write-Host ""Screenshot saved successfully: $fullPath""
        
        # 复制到剪贴板
        try {{
            [System.Windows.Forms.Clipboard]::SetImage($bitmap)
            Write-Host ""Screenshot copied to clipboard""
            $clipboardMsg = ""`n`n✅ 已复制到剪贴板""
        }} catch {{
            Write-Host ""Failed to copy to clipboard: $($_.Exception.Message)""
            $clipboardMsg = ""`n`n❌ 复制到剪贴板失败""
        }}
        
        # 显示成功提示并询问是否发送给虚拟AI人物
        $result = [System.Windows.Forms.MessageBox]::Show(
            ""截图已保存并复制到剪贴板！`n`n🤖 是否发送给虚拟AI人物分析？"", 
            ""截图成功"", 
            [System.Windows.Forms.MessageBoxButtons]::YesNo, 
            [System.Windows.Forms.MessageBoxIcon]::Information
        )
        
        # 如果用户选择是，创建虚拟AI人物分析标志文件
        if ($result -eq [System.Windows.Forms.DialogResult]::Yes) {{
            $aiFlagFile = Join-Path '{savePath.Replace("\\", "\\\\")}' 'doubao_analyze.flag'
            $fullPath | Out-File -FilePath $aiFlagFile -Encoding UTF8
            Write-Host ""User requested virtual AI character analysis""
        }}
        
        $graphics.Dispose()
        $bitmap.Dispose()
    }} catch {{
        $errorMsg = $_.Exception.Message
        Write-Host ""Capture error: $errorMsg""
        [System.Windows.Forms.MessageBox]::Show(""截图失败: $errorMsg"", ""错误"", [System.Windows.Forms.MessageBoxButtons]::OK, [System.Windows.Forms.MessageBoxIcon]::Error)
    }}
}}

Write-Host ""Showing form...""

# 显示窗体并确保获得焦点
try {{
    $form.Show()
    $form.Activate()
    $form.Focus()
    $form.BringToFront()
    
    # 使用Application.Run来保持窗体运行
    [System.Windows.Forms.Application]::Run($form)
}} catch {{
    Write-Host ""Form show error: $($_.Exception.Message)""
}}";
        
        File.WriteAllText(overlayScript, psScript, System.Text.Encoding.UTF8);
        
        // 启动覆盖层
        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "powershell.exe";
            startInfo.Arguments = $"-ExecutionPolicy Bypass -WindowStyle Hidden -File \"{overlayScript}\"";
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.CreateNoWindow = true;
            startInfo.UseShellExecute = false;
            
            overlayProcess = Process.Start(startInfo);
            UnityEngine.Debug.Log("[Windows API截图] 覆盖层已启动");
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[Windows API截图] 覆盖层启动失败: {ex.Message}");
        }
    }
    
    /// <summary>
    /// 检查并恢复钩子
    /// </summary>
    void CheckAndRestoreHook()
    {
        if (hookId == IntPtr.Zero)
        {
            UnityEngine.Debug.LogWarning("[Windows API截图] 检测到钩子失效，尝试重新安装");
            InstallKeyboardHook();
        }
    }
    
    void OnDestroy()
    {
        // 卸载钩子
        if (hookId != IntPtr.Zero)
        {
            UnhookWindowsHookEx(hookId);
            hookId = IntPtr.Zero;
            UnityEngine.Debug.Log("[Windows API截图] 全局键盘钩子已卸载");
        }
        
        // 停止覆盖层进程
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
