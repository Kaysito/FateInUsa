Add-Type -AssemblyName System.Drawing
$directory = $PSScriptRoot
$inputPath = Join-Path $directory 'banqueta_repetible_64.png'
$outputPath = Join-Path $directory 'banqueta_prueba_repeticion.png'
$tile = [System.Drawing.Bitmap]::new($inputPath)
try {
    $result = [System.Drawing.Bitmap]::new($tile.Width * 8, $tile.Height)
    try {
        $graphics = [System.Drawing.Graphics]::FromImage($result)
        try {
            $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
            $graphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
            for ($index = 0; $index -lt 8; $index++) {
                $graphics.DrawImageUnscaled($tile, $index * $tile.Width, 0)
            }
        } finally { $graphics.Dispose() }
        $result.Save($outputPath, [System.Drawing.Imaging.ImageFormat]::Png)
    } finally { $result.Dispose() }
} finally { $tile.Dispose() }
Write-Output "Vista de repetición: $outputPath"
