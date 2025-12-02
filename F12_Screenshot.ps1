
# F12全局截图脚本
param($SavePath = 'E:/a11/Assets\\..\\Screenshots')

Write-Host "F12 Global Screenshot Service Started"
Write-Host "Save Path: $SavePath"
Write-Host "Press F12 anywhere to take screenshot"
Write-Host "Press Ctrl+C to exit"

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

# 全局热键检测
Add-Type @"
using System;
using System.Runtime.InteropServices;

public class GlobalHotkey {
    [DllImport("user32.dll")]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    
    [DllImport("user32.dll")]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    
    [DllImport("user32.dll")]
    public static extern short GetAsyncKeyState(int vKey);
    
    public const int VK_F12 = 0x7B;
    public const uint MOD_NONE = 0x0000;
    public const int HOTKEY_ID = 1;
}
"@

# 尝试注册全局热键
$hotkeyRegistered = $false
try {
    $hotkeyRegistered = [GlobalHotkey]::RegisterHotKey([IntPtr]::Zero, [GlobalHotkey]::HOTKEY_ID, [GlobalHotkey]::MOD_NONE, [GlobalHotkey]::VK_F12)
    if ($hotkeyRegistered) {
        Write-Host "F12 global hotkey registered successfully"
    } else {
        Write-Host "Failed to register F12 hotkey, using polling method"
    }
} catch {
    Write-Host "Hotkey registration failed, using polling method: $($_.Exception.Message)"
}

# 轮询检测F12（备用方案）
$lastF12State = $false

try {
    while ($true) {
        $f12Pressed = $false
        
        try {
            # 检测F12按键状态
            $keyState = [GlobalHotkey]::GetAsyncKeyState([GlobalHotkey]::VK_F12)
            $f12Pressed = ($keyState -band 0x8000) -ne 0
        } catch {
            # 如果API调用失败，短暂停顿后继续
            Start-Sleep -Milliseconds 10
            continue
        }
        
        # 检测按键按下事件（边缘触发）
        if ($f12Pressed -and -not $lastF12State) {
            Write-Host "F12 detected! Starting screenshot..."
            Start-Screenshot $SavePath
        }
        
        $lastF12State = $f12Pressed
        # 减少轮询间隔以提高响应速度
        Start-Sleep -Milliseconds 10
    }
} finally {
    if ($hotkeyRegistered) {
        [GlobalHotkey]::UnregisterHotKey([IntPtr]::Zero, [GlobalHotkey]::HOTKEY_ID)
        Write-Host "Hotkey unregistered"
    }
}

function Start-Screenshot($SavePath) {
    try {
        # 创建截图窗体
        $form = New-Object System.Windows.Forms.Form
        $form.FormBorderStyle = 'None'
        $form.WindowState = 'Maximized'
        $form.TopMost = $true
        $form.BackColor = [System.Drawing.Color]::Black
        $form.Opacity = 0.3
        $form.Cursor = [System.Windows.Forms.Cursors]::Cross
        $form.ShowInTaskbar = $false
        $form.KeyPreview = $true
        
        $startPoint = $null
        $endPoint = $null
        $selecting = $false
        
        # 鼠标事件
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
        
        # 键盘事件
        $form.Add_KeyDown({
            if ($_.KeyCode -eq 'Escape') {
                $form.Close()
            }
        })
        
        # 绘制事件
        $form.Add_Paint({
            # 绘制提示文字
            $hint = "拖动鼠标选择截图区域 | ESC或右键取消"
            $font = New-Object System.Drawing.Font('Microsoft YaHei', 14, [System.Drawing.FontStyle]::Bold)
            $brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
            $shadowBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::Black)
            
            $textSize = $_.Graphics.MeasureString($hint, $font)
            $x = ($form.Width - $textSize.Width) / 2
            $y = 30
            
            # 绘制阴影
            $_.Graphics.DrawString($hint, $font, $shadowBrush, $x + 1, $y + 1)
            # 绘制文字
            $_.Graphics.DrawString($hint, $font, $brush, $x, $y)
            
            # 绘制选择框
            if ($script:selecting -and $script:startPoint -and $script:endPoint) {
                $sx = [Math]::Min($script:startPoint.X, $script:endPoint.X)
                $sy = [Math]::Min($script:startPoint.Y, $script:endPoint.Y)
                $sw = [Math]::Abs($script:endPoint.X - $script:startPoint.X)
                $sh = [Math]::Abs($script:endPoint.Y - $script:startPoint.Y)
                
                # 绿色选择框
                $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::Lime, 2)
                $_.Graphics.DrawRectangle($pen, $sx, $sy, $sw, $sh)
                $pen.Dispose()
                
                # 显示尺寸
                $sizeText = "$sw × $sh"
                $sizeFont = New-Object System.Drawing.Font('Arial', 12, [System.Drawing.FontStyle]::Bold)
                $sizeBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
                $sizeShadowBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::Black)
                
                # 尺寸文字阴影
                $_.Graphics.DrawString($sizeText, $sizeFont, $sizeShadowBrush, $sx + $sw - 79, $sy + $sh + 6)
                # 尺寸文字
                $_.Graphics.DrawString($sizeText, $sizeFont, $sizeBrush, $sx + $sw - 80, $sy + $sh + 5)
                
                $sizeFont.Dispose()
                $sizeBrush.Dispose()
                $sizeShadowBrush.Dispose()
            }
            
            $font.Dispose()
            $brush.Dispose()
            $shadowBrush.Dispose()
        })
        
        # 显示窗体
        $form.ShowDialog() | Out-Null
        
    } catch {
        Write-Host "Screenshot UI error: $($_.Exception.Message)"
    }
}

function Capture-Region($SavePath, $StartPoint, $EndPoint) {
    if (-not $StartPoint -or -not $EndPoint) { return }
    
    $x = [Math]::Min($StartPoint.X, $EndPoint.X)
    $y = [Math]::Min($StartPoint.Y, $EndPoint.Y)
    $w = [Math]::Abs($EndPoint.X - $StartPoint.X)
    $h = [Math]::Abs($EndPoint.Y - $StartPoint.Y)
    
    if ($w -lt 10 -or $h -lt 10) { 
        Write-Host "Selected area too small"
        return 
    }
    
    try {
        $bitmap = New-Object System.Drawing.Bitmap($w, $h)
        $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
        $graphics.CopyFromScreen($x, $y, 0, 0, [System.Drawing.Size]::new($w, $h))
        
        $timestamp = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
        $filename = "Screenshot_$timestamp.png"
        $fullPath = Join-Path $SavePath $filename
        
        $bitmap.Save($fullPath, [System.Drawing.Imaging.ImageFormat]::Png)
        Write-Host "Screenshot saved: $fullPath"
        
        # 显示成功提示
        [System.Windows.Forms.MessageBox]::Show("截图已保存到:`n$fullPath", "截图成功", 'OK', 'Information')
        
        $graphics.Dispose()
        $bitmap.Dispose()
    } catch {
        Write-Host "Capture error: $($_.Exception.Message)"
        [System.Windows.Forms.MessageBox]::Show("截图失败: $($_.Exception.Message)", "错误", 'OK', 'Error')
    }
}
