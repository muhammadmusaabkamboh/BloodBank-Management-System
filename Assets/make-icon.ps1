Add-Type -AssemblyName System.Drawing

$outDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$icoPath = Join-Path $outDir 'app.ico'
$pngPath = Join-Path $outDir 'logo-256.png'

function New-LogoBitmap([int]$size) {
    $bmp = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.Clear([System.Drawing.Color]::Transparent)

    $pad = [int]($size * 0.035)
    $rect = New-Object System.Drawing.Rectangle($pad, $pad, ($size - 2 * $pad), ($size - 2 * $pad))
    $radius = [int]($size * 0.24)

    # rounded square path
    $d = $radius * 2
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $p.AddArc($rect.X, $rect.Y, $d, $d, 180, 90)
    $p.AddArc($rect.Right - $d, $rect.Y, $d, $d, 270, 90)
    $p.AddArc($rect.Right - $d, $rect.Bottom - $d, $d, $d, 0, 90)
    $p.AddArc($rect.X, $rect.Bottom - $d, $d, $d, 90, 90)
    $p.CloseFigure()

    $brush = New-Object System.Drawing.Drawing2D.LinearGradientBrush($rect, ([System.Drawing.Color]::FromArgb(232, 55, 72)), ([System.Drawing.Color]::FromArgb(126, 12, 32)), 60.0)
    $g.FillPath($brush, $p)

    # soft highlight circle
    $soft = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(24, 255, 255, 255))
    $g.FillEllipse($soft, ($size * 0.38), (-$size * 0.12), ($size * 0.9), ($size * 0.9))

    # white blood drop
    $cx = $size / 2.0
    $dw = $size * 0.36
    $dh = $size * 0.46
    $x = $cx - $dw / 2.0
    $y = $size * 0.245
    $drop = New-Object System.Drawing.Drawing2D.GraphicsPath
    $drop.AddBezier([float]$cx, [float]$y, [float]($cx + $dw * 0.10), [float]($y + $dh * 0.20), [float]($x + $dw), [float]($y + $dh * 0.42), [float]($x + $dw), [float]($y + $dh * 0.62))
    $drop.AddArc([float]$x, [float]($y + $dh * 0.40), [float]$dw, [float]($dh * 0.60), 0, 180)
    $drop.AddBezier([float]$x, [float]($y + $dh * 0.62), [float]$x, [float]($y + $dh * 0.42), [float]($cx - $dw * 0.10), [float]($y + $dh * 0.20), [float]$cx, [float]$y)
    $drop.CloseFigure()

    $white = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
    $g.FillPath($white, $drop)

    # small glossy dot
    $dot = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(90, 255, 255, 255))
    $g.FillEllipse($dot, ($size * 0.44), ($size * 0.50), ($size * 0.12), ($size * 0.12))

    $drop.Dispose(); $white.Dispose(); $dot.Dispose(); $soft.Dispose(); $brush.Dispose(); $p.Dispose(); $g.Dispose()
    return $bmp
}

function Get-PngBytes([System.Drawing.Bitmap]$bmp) {
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $bytes = $ms.ToArray()
    $ms.Dispose()
    Write-Output -NoEnumerate $bytes
}

$sizes = @(16, 24, 32, 48, 64, 128, 256)
$images = @()
foreach ($s in $sizes) {
    $bmp = New-LogoBitmap $s
    $images += ,@($s, (Get-PngBytes $bmp))
    if ($s -eq 256) { $bmp.Save($pngPath, [System.Drawing.Imaging.ImageFormat]::Png) }
    $bmp.Dispose()
}

$fs = [System.IO.File]::Create($icoPath)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([UInt16]0); $bw.Write([UInt16]1); $bw.Write([UInt16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
foreach ($img in $images) {
    $s = $img[0]; $data = $img[1]
    $bw.Write([byte]$(if ($s -ge 256) { 0 } else { $s }))
    $bw.Write([byte]$(if ($s -ge 256) { 0 } else { $s }))
    $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([UInt16]1); $bw.Write([UInt16]32)
    $bw.Write([UInt32]$data.Length)
    $bw.Write([UInt32]$offset)
    $offset += $data.Length
}
foreach ($img in $images) { $bw.Write($img[1]) }
$bw.Flush(); $bw.Close(); $fs.Close()
Write-Host "Created $icoPath ($((Get-Item $icoPath).Length) bytes) and $pngPath"
