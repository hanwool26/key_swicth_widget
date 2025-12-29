$ErrorActionPreference = "Stop"

Add-Type -AssemblyName System.Drawing

$bmp = New-Object System.Drawing.Bitmap 64, 64
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.Clear([System.Drawing.Color]::Transparent)

$bg = [System.Drawing.Color]::FromArgb(17, 17, 17)
$brush = New-Object System.Drawing.SolidBrush $bg
$pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(170, 255, 255, 255)), 3

$rect = New-Object System.Drawing.Rectangle 6, 6, 52, 52
$path = New-Object System.Drawing.Drawing2D.GraphicsPath
$r = 14
$d = $r * 2

$path.AddArc($rect.Left, $rect.Top, $d, $d, 180, 90) | Out-Null
$path.AddArc($rect.Right - $d, $rect.Top, $d, $d, 270, 90) | Out-Null
$path.AddArc($rect.Right - $d, $rect.Bottom - $d, $d, $d, 0, 90) | Out-Null
$path.AddArc($rect.Left, $rect.Bottom - $d, $d, $d, 90, 90) | Out-Null
$path.CloseFigure()

$g.FillPath($brush, $path)
$g.DrawPath($pen, $path)

$font = New-Object System.Drawing.Font "Segoe UI", 18, ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
$text = ([char]0xD55C) + ([char]0x002F) + ([char]0xC601)  # "한/영"
$size = $g.MeasureString($text, $font)
$x = ($bmp.Width - $size.Width) / 2
$y = ($bmp.Height - $size.Height) / 2 - 1

$shadow = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(170, 0, 0, 0))
$fg = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
$g.DrawString($text, $font, $shadow, $x + 1, $y + 1)
$g.DrawString($text, $font, $fg, $x, $y)

$g.Dispose()

$icon = [System.Drawing.Icon]::FromHandle($bmp.GetHicon())
$ms = New-Object System.IO.MemoryStream
$icon.Save($ms)
$bytes = $ms.ToArray()
$b64 = [Convert]::ToBase64String($bytes)

$out = Join-Path $PSScriptRoot "..\\appicon.b64"
Set-Content -Encoding ASCII -NoNewline $out $b64

$ms.Dispose()
$icon.Dispose()
$bmp.Dispose()

Write-Host "Wrote: $out"


