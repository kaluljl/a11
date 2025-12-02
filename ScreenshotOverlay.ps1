
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

Write-Host "Starting screenshot overlay..."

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

Write-Host "Form created, setting up events..."

$startPoint = $null
$endPoint = $null
$selecting = $false

# 鼠标按下事件
$mouseDownHandler = {
    Write-Host "Mouse down: $($_.Button) at $($_.Location)"
    if ($_.Button -eq [System.Windows.Forms.MouseButtons]::Left) {
        $script:startPoint = $_.Location
        $script:selecting = $true
        Write-Host "Selection started at: $($script:startPoint)"
    }
}
$form.Add_MouseDown($mouseDownHandler)

# 鼠标移动事件
$mouseMoveHandler = {
    if ($script:selecting) {
        $script:endPoint = $_.Location
        $form.Invalidate()
    }
}
$form.Add_MouseMove($mouseMoveHandler)

# 鼠标释放事件
$mouseUpHandler = {
    Write-Host "Mouse up: $($_.Button) at $($_.Location)"
    if ($_.Button -eq [System.Windows.Forms.MouseButtons]::Left -and $script:selecting) {
        $script:selecting = $false
        
        # 计算截图区域
        $x = [Math]::Min($script:startPoint.X, $script:endPoint.X)
        $y = [Math]::Min($script:startPoint.Y, $script:endPoint.Y)
        $w = [Math]::Abs($script:endPoint.X - $script:startPoint.X)
        $h = [Math]::Abs($script:endPoint.Y - $script:startPoint.Y)
        
        Write-Host "Capture region: $x, $y, $w, $h"
        
        if ($w -gt 10 -and $h -gt 10) {
            Write-Host "Starting capture..."
            Capture-ScreenRegion $x $y $w $h 'E:/a11/Assets\\..\\Screenshots'
        } else {
            Write-Host "Region too small, skipping capture"
        }
        
        # 通知Unity截图完成（创建标志文件）
        $flagFile = Join-Path 'E:/a11/Assets\\..\\Screenshots' 'capture_done.flag'
        'done' | Out-File -FilePath $flagFile -Encoding UTF8
        
        $form.Close()
        [System.Windows.Forms.Application]::Exit()
    }
}
$form.Add_MouseUp($mouseUpHandler)

# 键盘事件
$keyDownHandler = {
    Write-Host "Key pressed: $($_.KeyCode)"
    if ($_.KeyCode -eq [System.Windows.Forms.Keys]::Escape) {
        Write-Host "ESC pressed, closing form"
        
        # 通知Unity截图取消（创建标志文件）
        $flagFile = Join-Path 'E:/a11/Assets\\..\\Screenshots' 'capture_done.flag'
        'cancelled' | Out-File -FilePath $flagFile -Encoding UTF8
        
        $form.Close()
        [System.Windows.Forms.Application]::Exit()
    }
}
$form.Add_KeyDown($keyDownHandler)

$form.Add_Paint({
    # 绘制提示
    $hint = "拖动鼠标选择截图区域，ESC取消 | 自动保存文件并复制到剪贴板"
    $font = New-Object System.Drawing.Font('Microsoft YaHei', 16, [System.Drawing.FontStyle]::Bold)
    $brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
    $shadowBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::Black)
    
    $textSize = $_.Graphics.MeasureString($hint, $font)
    $x = ($form.Width - $textSize.Width) / 2
    $y = 40
    
    $_.Graphics.DrawString($hint, $font, $shadowBrush, $x + 1, $y + 1)
    $_.Graphics.DrawString($hint, $font, $brush, $x, $y)
    
    # 绘制选择框
    if ($script:selecting -and $script:startPoint -and $script:endPoint) {
        $sx = [Math]::Min($script:startPoint.X, $script:endPoint.X)
        $sy = [Math]::Min($script:startPoint.Y, $script:endPoint.Y)
        $sw = [Math]::Abs($script:endPoint.X - $script:startPoint.X)
        $sh = [Math]::Abs($script:endPoint.Y - $script:startPoint.Y)
        
        # 红色选择框（QQ风格）
        $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::Red, 2)
        $_.Graphics.DrawRectangle($pen, $sx, $sy, $sw, $sh)
        $pen.Dispose()
        
        # 尺寸显示
        $sizeText = "$sw × $sh"
        $sizeFont = New-Object System.Drawing.Font('Arial', 12, [System.Drawing.FontStyle]::Bold)
        $sizeBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::Yellow)
        $_.Graphics.DrawString($sizeText, $sizeFont, $sizeBrush, $sx + $sw - 80, $sy + $sh + 5)
        $sizeFont.Dispose()
        $sizeBrush.Dispose()
    }
    
    $font.Dispose()
    $brush.Dispose()
    $shadowBrush.Dispose()
})

# 截图保存函数
function Capture-ScreenRegion($x, $y, $w, $h, $SavePath) {
    Write-Host "Capture-ScreenRegion called with: $x, $y, $w, $h, $SavePath"
    
    try {
        # 确保保存目录存在
        if (-not (Test-Path $SavePath)) {
            New-Item -ItemType Directory -Path $SavePath -Force
            Write-Host "Created directory: $SavePath"
        }
        
        # 使用.NET的Graphics.CopyFromScreen方法（基于Windows API）
        $bitmap = New-Object System.Drawing.Bitmap($w, $h)
        $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
        $graphics.CopyFromScreen($x, $y, 0, 0, [System.Drawing.Size]::new($w, $h))
        
        # 生成文件名
        $timestamp = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
        $filename = "Screenshot_$timestamp.png"
        $fullPath = Join-Path $SavePath $filename
        
        Write-Host "Saving to: $fullPath"
        
        # 保存截图
        $bitmap.Save($fullPath, [System.Drawing.Imaging.ImageFormat]::Png)
        
        Write-Host "Screenshot saved successfully: $fullPath"
        
        # 复制到剪贴板
        try {
            [System.Windows.Forms.Clipboard]::SetImage($bitmap)
            Write-Host "Screenshot copied to clipboard"
            $clipboardMsg = "`n`n✅ 已复制到剪贴板"
        } catch {
            Write-Host "Failed to copy to clipboard: $($_.Exception.Message)"
            $clipboardMsg = "`n`n❌ 复制到剪贴板失败"
        }
        
        # 显示成功提示并询问是否发送给虚拟AI人物
        $result = [System.Windows.Forms.MessageBox]::Show(
            "截图已保存并复制到剪贴板！`n`n🤖 是否发送给虚拟AI人物分析？", 
            "截图成功", 
            [System.Windows.Forms.MessageBoxButtons]::YesNo, 
            [System.Windows.Forms.MessageBoxIcon]::Information
        )
        
        # 如果用户选择是，创建虚拟AI人物分析标志文件
        if ($result -eq [System.Windows.Forms.DialogResult]::Yes) {
            $aiFlagFile = Join-Path 'E:/a11/Assets\\..\\Screenshots' 'doubao_analyze.flag'
            $fullPath | Out-File -FilePath $aiFlagFile -Encoding UTF8
            Write-Host "User requested virtual AI character analysis"
        }
        
        $graphics.Dispose()
        $bitmap.Dispose()
    } catch {
        $errorMsg = $_.Exception.Message
        Write-Host "Capture error: $errorMsg"
        [System.Windows.Forms.MessageBox]::Show("截图失败: $errorMsg", "错误", [System.Windows.Forms.MessageBoxButtons]::OK, [System.Windows.Forms.MessageBoxIcon]::Error)
    }
}

Write-Host "Showing form..."

# 显示窗体并确保获得焦点
try {
    $form.Show()
    $form.Activate()
    $form.Focus()
    $form.BringToFront()
    
    # 使用Application.Run来保持窗体运行
    [System.Windows.Forms.Application]::Run($form)
} catch {
    Write-Host "Form show error: $($_.Exception.Message)"
}