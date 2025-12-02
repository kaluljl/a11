using UnityEngine;
using System;
using System.IO;
using System.Diagnostics;

/// <summary>
/// 直接热键截图 - 最简单的方案，创建批处理文件
/// </summary>
public class DirectHotkeyCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    private string savePath;
    private string batPath;
    
    void Start()
    {
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        // 创建简单的批处理文件
        CreateBatchFile();
        
        UnityEngine.Debug.Log("[直接热键截图] 截图功能已启动");
        UnityEngine.Debug.Log("[直接热键截图] 双击桌面上的 'F12截图.bat' 开始截图");
        UnityEngine.Debug.Log($"[直接热键截图] 截图保存到: {savePath}");
        
        // 提示用户
        ShowInstructions();
    }
    
    void CreateBatchFile()
    {
        // 创建到桌面的批处理文件
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        batPath = Path.Combine(desktopPath, "F12截图.bat");
        
        string batContent = $@"@echo off
echo 截图工具已启动！
echo 按任意键开始选择截图区域...
pause >nul

powershell -ExecutionPolicy Bypass -Command ""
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

$form.Add_MouseDown({{
    if ($_.Button -eq 'Left') {{
        $script:startPoint = $_.Location
        $script:selecting = $true
    }}
}})

$form.Add_MouseMove({{
    if ($script:selecting) {{
        $script:endPoint = $_.Location
        $form.Invalidate()
    }}
}})

$form.Add_MouseUp({{
    if ($_.Button -eq 'Left' -and $script:selecting) {{
        $script:selecting = $false
        $form.Close()
    }}
}})

$form.Add_KeyDown({{
    if ($_.KeyCode -eq 'Escape') {{
        $form.Close()
    }}
}})

$form.Add_Paint({{
    if ($script:selecting -and $script:startPoint -and $script:endPoint) {{
        $x = [Math]::Min($script:startPoint.X, $script:endPoint.X)
        $y = [Math]::Min($script:startPoint.Y, $script:endPoint.Y)
        $w = [Math]::Abs($script:endPoint.X - $script:startPoint.X)
        $h = [Math]::Abs($script:endPoint.Y - $script:startPoint.Y)
        
        $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::Lime, 2)
        $_.Graphics.DrawRectangle($pen, $x, $y, $w, $h)
        $pen.Dispose()
        
        $sizeText = \""$w x $h\""
        $font = New-Object System.Drawing.Font('Arial', 12, [System.Drawing.FontStyle]::Bold)
        $brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
        $_.Graphics.DrawString($sizeText, $font, $brush, ($x + $w - 80), ($y + $h + 5))
        $font.Dispose()
        $brush.Dispose()
    }}
}})

$result = $form.ShowDialog()

if ($startPoint -and $endPoint) {{
    $x = [Math]::Min($startPoint.X, $endPoint.X)
    $y = [Math]::Min($startPoint.Y, $endPoint.Y)
    $w = [Math]::Abs($endPoint.X - $startPoint.X)
    $h = [Math]::Abs($endPoint.Y - $startPoint.Y)
    
    if ($w -gt 10 -and $h -gt 10) {{
        $bitmap = New-Object System.Drawing.Bitmap($w, $h)
        $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
        $graphics.CopyFromScreen($x, $y, 0, 0, [System.Drawing.Size]::new($w, $h))
        
        $timestamp = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
        $filename = \""Screenshot_$timestamp.png\""
        $fullPath = Join-Path '{savePath.Replace("\\", "\\\\")}' $filename
        
        $bitmap.Save($fullPath, [System.Drawing.Imaging.ImageFormat]::Png)
        Write-Host \""截图已保存: $fullPath\""
        
        $graphics.Dispose()
        $bitmap.Dispose()
        
        # 显示成功消息
        [System.Windows.Forms.MessageBox]::Show(\""截图已保存到:`n$fullPath\"", \""截图成功\"", 'OK', 'Information')
    }}
}}
""

echo 截图完成！
pause
";
        
        File.WriteAllText(batPath, batContent, System.Text.Encoding.Default);
        UnityEngine.Debug.Log($"[直接热键截图] 批处理文件已创建: {batPath}");
    }
    
    void ShowInstructions()
    {
        // 在Unity中显示说明窗口
        string message = $@"截图功能设置完成！

使用方法：
1. 在桌面上找到 'F12截图.bat' 文件
2. 双击运行该文件
3. 按任意键开始截图
4. 拖动鼠标选择区域
5. 释放鼠标完成截图

截图保存位置：
{savePath}

注意：这是临时方案，避免了复杂的全局热键设置。";
        
        UnityEngine.Debug.Log($"[直接热键截图] 使用说明:\n{message}");
    }
    
    void Update()
    {
        // 检查F12键（在Unity窗口内）
        if (Input.GetKeyDown(KeyCode.F12))
        {
            StartScreenshotBatch();
        }
    }
    
    void StartScreenshotBatch()
    {
        try
        {
            if (File.Exists(batPath))
            {
                Process.Start(batPath);
                UnityEngine.Debug.Log("[直接热键截图] 已启动截图工具");
            }
            else
            {
                UnityEngine.Debug.LogError("[直接热键截图] 批处理文件不存在");
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[直接热键截图] 启动失败: {ex.Message}");
        }
    }
}
