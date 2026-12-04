$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$sourcePath=Join-Path $PSScriptRoot 'ethan_hoja_movimiento_concepto.png'
$dest=Join-Path $PSScriptRoot 'Ethan_Frames_Revision'
New-Item -ItemType Directory -Force -Path $dest | Out-Null
$source=[System.Drawing.Bitmap]::new($sourcePath)
try {
  if($source.Width -lt 4 -or $source.Height -lt 4){throw 'La hoja no tiene dimensiones válidas.'}
  $frameWidth=[int][Math]::Ceiling($source.Width/4.0)
  $frameHeight=[int][Math]::Ceiling($source.Height/4.0)
  for($row=0;$row -lt 4;$row++) { for($col=0;$col -lt 4;$col++) {
    if($row -eq 2 -and $col -eq 3 -and (Test-Path -LiteralPath (Join-Path $dest 'ethan_r03_c04_antes.backup'))) { continue }
    $x0=[int][Math]::Floor($col*$source.Width/4.0); $x1=[int][Math]::Floor(($col+1)*$source.Width/4.0)
    $y0=[int][Math]::Floor($row*$source.Height/4.0); $y1=[int][Math]::Floor(($row+1)*$source.Height/4.0)
    $frame=[System.Drawing.Bitmap]::new($frameWidth,$frameHeight,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    try {
      for($y=$y0;$y -lt $y1;$y++) { for($x=$x0;$x -lt $x1;$x++) {
        $p=$source.GetPixel($x,$y)
        if($p.A -ge 224){$frame.SetPixel($x-$x0,$y-$y0,[System.Drawing.Color]::FromArgb(255,$p.R,$p.G,$p.B))}
      }}
      $name='ethan_r{0:00}_c{1:00}.png' -f ($row+1),($col+1)
      $frame.Save((Join-Path $dest $name),[System.Drawing.Imaging.ImageFormat]::Png)
    } finally {$frame.Dispose()}
  }}
  Write-Output "Guardados 16 cuadros de ${frameWidth}x${frameHeight}."
} finally {$source.Dispose()}
$cell=314
$preview=[System.Drawing.Bitmap]::new($cell*8,$cell*4)
try {
  $g=[System.Drawing.Graphics]::FromImage($preview)
  try {
    $g.Clear([System.Drawing.Color]::FromArgb(238,231,210))
    $dark=[System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(45,61,87))
    try {$g.FillRectangle($dark,$cell*4,0,$cell*4,$cell*4)} finally {$dark.Dispose()}
    for($row=0;$row -lt 4;$row++) { for($col=0;$col -lt 4;$col++) {
      $name='ethan_r{0:00}_c{1:00}.png' -f ($row+1),($col+1)
      $image=[System.Drawing.Bitmap]::new((Join-Path $dest $name))
      try {$g.DrawImageUnscaled($image,$col*$cell,$row*$cell);$g.DrawImageUnscaled($image,($col+4)*$cell,$row*$cell)} finally {$image.Dispose()}
    }}
  } finally {$g.Dispose()}
  $preview.Save((Join-Path $PSScriptRoot 'ethan_comparacion_fondos.png'),[System.Drawing.Imaging.ImageFormat]::Png)
} finally {$preview.Dispose()}
