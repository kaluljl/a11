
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
        
        $sizeText = "$w x $h"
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
        $filename = "Screenshot_$timestamp.png"
        $fullPath = Join-Path $SavePath $filename
        
        $bitmap.Save($fullPath, [System.Drawing.Imaging.ImageFormat]::Png)
        Write-Host "Screenshot saved: $fullPath"
        
        $graphics.Dispose()
        $bitmap.Dispose()
    }
}
