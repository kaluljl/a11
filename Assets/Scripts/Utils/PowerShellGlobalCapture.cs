using UnityEngine;
using System;
using System.IO;
using System.Diagnostics;

/// <summary>
/// PowerShell全局截图 - 使用PowerShell脚本实现真正的全局热键
/// </summary>
public class PowerShellGlobalCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    private string savePath;
    private string scriptPath;
    private Process hotkeyProcess;
    
    void Start()
    {
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        // 创建PowerShell全局热键脚本
        CreatePowerShellScript();
        
        // 启动PowerShell监听程序
        StartPowerShellListener();
        
        UnityEngine.Debug.Log("[PowerShell全局截图] 截图功能已启动");
        UnityEngine.Debug.Log("[PowerShell全局截图] 按 F12 截图（在任何地方都可用）");
        UnityEngine.Debug.Log($"[PowerShell全局截图] 截图保存到: {savePath}");
    }
    
    void CreatePowerShellScript()
    {
        scriptPath = Path.Combine(Application.dataPath, "..", "GlobalHotkeyCapture.ps1");
        
        string psScript = @"
param($SavePath)

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

# 全局热键注册
Add-Type @""
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class GlobalHotkey {
    [DllImport(""user32.dll"")]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    
    [DllImport(""user32.dll"")]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    
    [DllImport(""user32.dll"")]
    public static extern bool GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);
    
    [StructLayout(LayoutKind.Sequential)]
    public struct MSG {
        public IntPtr hwnd;
        public uint message;
        public IntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public POINT pt;
    }
    
    [StructLayout(LayoutKind.Sequential)]
    public struct POINT {
        public int x;
        public int y;
    }
    
    public const int WM_HOTKEY = 0x0312;
    public const uint MOD_NONE = 0x0000;
    public const uint VK_F12 = 0x7B;
    public const int HOTKEY_ID = 1;
}
""@

Write-Host ""Global hotkey listener started. Save path: $SavePath""
Write-Host ""Press F12 anywhere to take screenshot. Press Ctrl+C to exit.""

# 注册F12热键
if ([GlobalHotkey]::RegisterHotKey([IntPtr]::Zero, [GlobalHotkey]::HOTKEY_ID, [GlobalHotkey]::MOD_NONE, [GlobalHotkey]::VK_F12)) {
    Write-Host ""F12 hotkey registered successfully.""
    
    # 消息循环
    try {
        while ($true) {
            $msg = New-Object GlobalHotkey+MSG
            if ([GlobalHotkey]::GetMessage([ref]$msg, [IntPtr]::Zero, 0, 0)) {
                if ($msg.message -eq [GlobalHotkey]::WM_HOTKEY -and $msg.wParam.ToInt32() -eq [GlobalHotkey]::HOTKEY_ID) {
                    Write-Host ""F12 pressed! Starting screenshot...""
                    Start-Screenshot $SavePath
                }
            }
        }
    }
    finally {
        [GlobalHotkey]::UnregisterHotKey([IntPtr]::Zero, [GlobalHotkey]::HOTKEY_ID)
        Write-Host ""Hotkey unregistered.""
    }
} else {
    Write-Host ""Failed to register F12 hotkey. Using polling method...""
    # 备用方案：轮询检测F12
    Start-PollingMethod $SavePath
}

function Start-Screenshot($SavePath) {
    # 创建截图窗体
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
            Capture-Region $SavePath $script:startPoint $script:endPoint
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
    
    $form.ShowDialog() | Out-Null
}

function Capture-Region($SavePath, $StartPoint, $EndPoint) {
    if (-not $StartPoint -or -not $EndPoint) { return }
    
    $x = [Math]::Min($StartPoint.X, $EndPoint.X)
    $y = [Math]::Min($StartPoint.Y, $EndPoint.Y)
    $w = [Math]::Abs($EndPoint.X - $StartPoint.X)
    $h = [Math]::Abs($EndPoint.Y - $StartPoint.Y)
    
    if ($w -lt 10 -or $h -lt 10) { return }
    
    try {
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
    } catch {
        Write-Host ""Capture error: $($_.Exception.Message)""
    }
}

function Start-PollingMethod($SavePath) {
    Write-Host ""Using polling method to detect F12...""
    
    Add-Type @""
    using System;
    using System.Runtime.InteropServices;
    
    public class KeyState {
        [DllImport(""user32.dll"")]
        public static extern short GetAsyncKeyState(int vKey);
        
        public const int VK_F12 = 0x7B;
    }
""@
    
    $lastState = $false
    
    while ($true) {
        try {
            $currentState = ([KeyState]::GetAsyncKeyState([KeyState]::VK_F12) -band 0x8000) -ne 0
            
            if ($currentState -and -not $lastState) {
                Write-Host ""F12 detected! Starting screenshot...""
                Start-Screenshot $SavePath
            }
            
            $lastState = $currentState
            Start-Sleep -Milliseconds 50
        } catch {
            Write-Host ""Polling error: $($_.Exception.Message)""
            Start-Sleep -Seconds 1
        }
    }
}
";
        
        File.WriteAllText(scriptPath, psScript);
        UnityEngine.Debug.Log($"[PowerShell全局截图] PowerShell脚本已创建: {scriptPath}");
    }
    
    void StartPowerShellListener()
    {
        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "powershell.exe";
            startInfo.Arguments = $"-ExecutionPolicy Bypass -WindowStyle Hidden -File \"{scriptPath}\" \"{savePath}\"";
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.CreateNoWindow = true;
            startInfo.UseShellExecute = false;
            
            hotkeyProcess = Process.Start(startInfo);
            UnityEngine.Debug.Log("[PowerShell全局截图] PowerShell监听程序已启动");
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[PowerShell全局截图] 启动失败: {ex.Message}");
        }
    }
    
    void OnDestroy()
    {
        if (hotkeyProcess != null && !hotkeyProcess.HasExited)
        {
            hotkeyProcess.Kill();
            UnityEngine.Debug.Log("[PowerShell全局截图] PowerShell程序已停止");
        }
    }
    
    void OnApplicationQuit()
    {
        OnDestroy();
    }
}
