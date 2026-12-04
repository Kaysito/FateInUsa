$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$sourcePath='C:\Users\crepe\.codex\generated_images\01a232e9-a252-75d3-b3ee-9a12142fffe8\exec-d2e0c667-56a2-4ea7-bf5b-fe5bf922d409.png'
$target=Join-Path $PSScriptRoot 'Ethan_Frames_Revision\ethan_r03_c04.png'
$backup=Join-Path $PSScriptRoot 'Ethan_Frames_Revision\ethan_r03_c04_antes.backup'
Copy-Item -LiteralPath $target -Destination $backup
function Bounds($img){$minX=$img.Width;$minY=$img.Height;$maxX=-1;$maxY=-1;for($y=0;$y -lt $img.Height;$y++){for($x=0;$x -lt $img.Width;$x++){if($img.GetPixel($x,$y).A -ge 224){$minX=[Math]::Min($minX,$x);$minY=[Math]::Min($minY,$y);$maxX=[Math]::Max($maxX,$x);$maxY=[Math]::Max($maxY,$y)}}};if($maxX -lt 0){throw 'Imagen sin contenido opaco'};return [System.Drawing.Rectangle]::new($minX,$minY,$maxX-$minX+1,$maxY-$minY+1)}
$src=[System.Drawing.Bitmap]::new($sourcePath);$original=[System.Drawing.Bitmap]::new($target)
try{$sourceBounds=Bounds $src;$targetBounds=Bounds $original;$canvas=[System.Drawing.Bitmap]::new($original.Width,$original.Height,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb);try{$g=[System.Drawing.Graphics]::FromImage($canvas);try{$g.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor;$g.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half;$g.DrawImage($src,$targetBounds,$sourceBounds,[System.Drawing.GraphicsUnit]::Pixel)}finally{$g.Dispose()};for($y=0;$y -lt $canvas.Height;$y++){for($x=0;$x -lt $canvas.Width;$x++){$p=$canvas.GetPixel($x,$y);if($p.A -lt 224){$canvas.SetPixel($x,$y,[System.Drawing.Color]::Transparent)}else{$canvas.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(255,$p.R,$p.G,$p.B))}}};$candidate=Join-Path $PSScriptRoot 'ethan_aterrizaje_candidato.png';$canvas.Save($candidate,[System.Drawing.Imaging.ImageFormat]::Png)}finally{$canvas.Dispose()}}finally{$src.Dispose();$original.Dispose()}
Write-Output "Candidato: $candidate"
