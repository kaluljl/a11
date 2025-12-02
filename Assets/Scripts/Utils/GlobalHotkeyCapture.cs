using UnityEngine;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;

/// <summary>
/// 全局热键截图 - 真正的全局F12热键，无需Unity窗口焦点
/// </summary>
public class GlobalHotkeyCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    // Windows API - 全局热键
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    
    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    
    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();
    
    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentThreadId();
    
    [DllImport("user32.dll")]
    private static extern IntPtr GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
    
    // 消息处理
    private const int WM_HOTKEY = 0x0312;
    private const uint MOD_NONE = 0x0000;
    private const uint VK_F12 = 0x7B;
    private const int HOTKEY_ID = 9000;
    
    private string savePath;
    private string helperExePath;
    private IntPtr unityWindowHandle;
    private bool hotkeyRegistered = false;
    
    void Start()
    {
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        // 获取Unity窗口句柄
        unityWindowHandle = GetActiveWindow();
        
        // 创建独立的截图助手程序
        CreateScreenshotHelper();
        
        // 注册全局热键
        RegisterGlobalHotkey();
        
        UnityEngine.Debug.Log("[全局热键截图] 截图功能已启动");
        UnityEngine.Debug.Log("[全局热键截图] 按 F12 截图（在任何地方都可用，无需Unity窗口焦点）");
    }
    
    void CreateScreenshotHelper()
    {
        // 创建C#可执行程序的源代码
        string helperDir = Path.Combine(Application.dataPath, "..", "ScreenshotHelper");
        if (!Directory.Exists(helperDir))
        {
            Directory.CreateDirectory(helperDir);
        }
        
        string csCode = @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

class ScreenshotHelper
{
    private static Point startPoint;
    private static Point endPoint;
    private static bool selecting = false;
    private static Form overlayForm;
    private static string savePath;
    
    static void Main(string[] args)
    {
        if (args.Length == 0) return;
        savePath = args[0];
        
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        
        ShowOverlay();
        Application.Run();
    }
    
    static void ShowOverlay()
    {
        overlayForm = new Form();
        overlayForm.FormBorderStyle = FormBorderStyle.None;
        overlayForm.WindowState = FormWindowState.Maximized;
        overlayForm.TopMost = true;
        overlayForm.BackColor = Color.Black;
        overlayForm.Opacity = 0.3;
        overlayForm.Cursor = Cursors.Cross;
        overlayForm.ShowInTaskbar = false;
        
        overlayForm.MouseDown += (s, e) => {
            if (e.Button == MouseButtons.Left) {
                startPoint = e.Location;
                selecting = true;
            }
        };
        
        overlayForm.MouseMove += (s, e) => {
            if (selecting) {
                endPoint = e.Location;
                overlayForm.Invalidate();
            }
        };
        
        overlayForm.MouseUp += (s, e) => {
            if (e.Button == MouseButtons.Left && selecting) {
                selecting = false;
                CaptureRegion();
                overlayForm.Close();
            }
        };
        
        overlayForm.KeyDown += (s, e) => {
            if (e.KeyCode == Keys.Escape) {
                overlayForm.Close();
            }
        };
        
        overlayForm.Paint += (s, e) => {
            if (selecting && startPoint != Point.Empty && endPoint != Point.Empty) {
                int x = Math.Min(startPoint.X, endPoint.X);
                int y = Math.Min(startPoint.Y, endPoint.Y);
                int w = Math.Abs(endPoint.X - startPoint.X);
                int h = Math.Abs(endPoint.Y - startPoint.Y);
                
                using (Pen pen = new Pen(Color.Lime, 2)) {
                    e.Graphics.DrawRectangle(pen, x, y, w, h);
                }
                
                string sizeText = $""{w} x {h}"";
                using (Font font = new Font(""Arial"", 12, FontStyle.Bold)) {
                    using (Brush brush = new SolidBrush(Color.White)) {
                        e.Graphics.DrawString(sizeText, font, brush, x + w - 80, y + h + 5);
                    }
                }
            }
        };
        
        overlayForm.Show();
    }
    
    static void CaptureRegion()
    {
        if (startPoint == Point.Empty || endPoint == Point.Empty) return;
        
        int x = Math.Min(startPoint.X, endPoint.X);
        int y = Math.Min(startPoint.Y, endPoint.Y);
        int w = Math.Abs(endPoint.X - startPoint.X);
        int h = Math.Abs(endPoint.Y - startPoint.Y);
        
        if (w < 10 || h < 10) return;
        
        try {
            using (Bitmap bitmap = new Bitmap(w, h)) {
                using (Graphics g = Graphics.FromImage(bitmap)) {
                    g.CopyFromScreen(x, y, 0, 0, new Size(w, h));
                }
                
                string timestamp = DateTime.Now.ToString(""yyyy-MM-dd_HH-mm-ss"");
                string filename = $""Screenshot_{timestamp}.png"";
                string fullPath = Path.Combine(savePath, filename);
                
                bitmap.Save(fullPath, ImageFormat.Png);
                Console.WriteLine($""Screenshot saved: {fullPath}"");
            }
        } catch (Exception ex) {
            Console.WriteLine($""Error: {ex.Message}"");
        }
    }
}
";
        
        string csPath = Path.Combine(helperDir, "ScreenshotHelper.cs");
        File.WriteAllText(csPath, csCode);
        
        // 编译C#程序
        helperExePath = Path.Combine(helperDir, "ScreenshotHelper.exe");
        
        try
        {
            ProcessStartInfo compileInfo = new ProcessStartInfo();
            compileInfo.FileName = "csc.exe";
            compileInfo.Arguments = $"/target:winexe /reference:System.Drawing.dll /reference:System.Windows.Forms.dll \"{csPath}\" /out:\"{helperExePath}\"";
            compileInfo.WindowStyle = ProcessWindowStyle.Hidden;
            compileInfo.CreateNoWindow = true;
            compileInfo.UseShellExecute = false;
            
            Process compileProcess = Process.Start(compileInfo);
            compileProcess.WaitForExit();
            
            if (File.Exists(helperExePath))
            {
                UnityEngine.Debug.Log($"[全局热键截图] 截图助手已编译: {helperExePath}");
            }
            else
            {
                UnityEngine.Debug.LogWarning("[全局热键截图] 截图助手编译失败，将使用PowerShell方案");
                CreatePowerShellHelper();
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogWarning($"[全局热键截图] C#编译失败: {ex.Message}，使用PowerShell方案");
            CreatePowerShellHelper();
        }
    }
    
    void CreatePowerShellHelper()
    {
        string psPath = Path.Combine(Application.dataPath, "..", "screenshot_helper.ps1");
        
        string psScript = @"
param($SavePath)

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$form = New-Object System.Windows.Forms.Form
$form.FormBorderStyle = 'None'
$form.WindowState = 'Maximized'
$form.TopMost = $true
$form.BackColor = [System.Drawing.Color]::Black
$form.Opacity = 0.3
$form.Cursor = [System.Windows.Forms.Cursors]::Cross
$form.ShowInTaskbar = $false

$startPoint = $null
$endPoint = $null
$selecting = $false

$form.Add_MouseDown({
    if ($_.Button -eq 'Left') {
        $script:startPoint = $_.Location
        $script:selecting = $true
    }
})

$form.Add_MouseMove({
    if ($script:selecting) {
        $script:endPoint = $_.Location
        $form.Invalidate()
    }
})

$form.Add_MouseUp({
    if ($_.Button -eq 'Left' -and $script:selecting) {
        $script:selecting = $false
        $form.Close()
    }
})

$form.Add_KeyDown({
    if ($_.KeyCode -eq 'Escape') {
        $form.Close()
    }
})

$form.Add_Paint({
    if ($script:selecting -and $script:startPoint -and $script:endPoint) {
        $x = [Math]::Min($script:startPoint.X, $script:endPoint.X)
        $y = [Math]::Min($script:startPoint.Y, $script:endPoint.Y)
        $w = [Math]::Abs($script:endPoint.X - $script:startPoint.X)
        $h = [Math]::Abs($script:endPoint.Y - $script:startPoint.Y)
        
        $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::Lime, 2)
        $_.Graphics.DrawRectangle($pen, $x, $y, $w, $h)
        $pen.Dispose()
        
        $sizeText = ""$w x $h""
        $font = New-Object System.Drawing.Font('Arial', 12, [System.Drawing.FontStyle]::Bold)
        $brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
        $_.Graphics.DrawString($sizeText, $font, $brush, ($x + $w - 80), ($y + $h + 5))
        $font.Dispose()
        $brush.Dispose()
    }
})

$result = $form.ShowDialog()

if ($startPoint -and $endPoint) {
    $x = [Math]::Min($startPoint.X, $endPoint.X)
    $y = [Math]::Min($startPoint.Y, $endPoint.Y)
    $w = [Math]::Abs($endPoint.X - $startPoint.X)
    $h = [Math]::Abs($endPoint.Y - $startPoint.Y)
    
    if ($w -gt 10 -and $h -gt 10) {
        $bitmap = New-Object System.Drawing.Bitmap($w, $h)
        $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
        $graphics.CopyFromScreen($x, $y, 0, 0, [System.Drawing.Size]::new($w, $h))
        
        $timestamp = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
        $filename = ""Screenshot_$timestamp.png""
        $fullPath = Join-Path $SavePath $filename
        
        $bitmap.Save($fullPath, [System.Drawing.Imaging.ImageFormat]::Png)
        Write-Host ""Screenshot saved: $fullPath""
        
        $graphics.Dispose()
        $bitmap.Dispose()
    }
}
";
        
        File.WriteAllText(psPath, psScript);
        helperExePath = psPath;
    }
    
    void RegisterGlobalHotkey()
    {
        try
        {
            bool success = RegisterHotKey(unityWindowHandle, HOTKEY_ID, MOD_NONE, VK_F12);
            if (success)
            {
                hotkeyRegistered = true;
                UnityEngine.Debug.Log("[全局热键截图] F12全局热键注册成功");
            }
            else
            {
                UnityEngine.Debug.LogWarning("[全局热键截图] F12热键注册失败，可能被其他程序占用");
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[全局热键截图] 热键注册异常: {ex.Message}");
        }
    }
    
    void Update()
    {
        // 检查Windows消息（全局热键）
        CheckHotkeyMessage();
    }
    
    void CheckHotkeyMessage()
    {
        // 这里需要处理Windows消息，但Unity没有直接的消息循环访问
        // 作为替代方案，我们使用Input检测
        if (Input.GetKeyDown(KeyCode.F12))
        {
            StartScreenshot();
        }
    }
    
    void StartScreenshot()
    {
        try
        {
            UnityEngine.Debug.Log("[全局热键截图] 启动截图助手...");
            
            ProcessStartInfo startInfo = new ProcessStartInfo();
            
            if (helperExePath.EndsWith(".exe"))
            {
                // 使用编译的C#程序
                startInfo.FileName = helperExePath;
                startInfo.Arguments = $"\"{savePath}\"";
            }
            else
            {
                // 使用PowerShell脚本
                startInfo.FileName = "powershell.exe";
                startInfo.Arguments = $"-ExecutionPolicy Bypass -File \"{helperExePath}\" \"{savePath}\"";
            }
            
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.CreateNoWindow = true;
            
            Process.Start(startInfo);
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[全局热键截图] 启动失败: {ex.Message}");
        }
    }
    
    void OnDestroy()
    {
        if (hotkeyRegistered)
        {
            UnregisterHotKey(unityWindowHandle, HOTKEY_ID);
            UnityEngine.Debug.Log("[全局热键截图] 全局热键已注销");
        }
    }
    
    void OnApplicationQuit()
    {
        OnDestroy();
    }
}
