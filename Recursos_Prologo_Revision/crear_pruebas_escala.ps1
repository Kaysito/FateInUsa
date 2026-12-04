$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$folder = $PSScriptRoot
$background = [System.Drawing.Color]::FromArgb(67, 94, 130)
function Draw-Sprite($graphics, $path, $x, $floor, $height) {
    $img = [System.Drawing.Bitmap]::new($path)
    try {
        $left=$img.Width; $top=$img.Height; $right=-1; $bottom=-1
        for($y=0;$y -lt $img.Height;$y+=2){for($xx=0;$xx -lt $img.Width;$xx+=2){if($img.GetPixel($xx,$y).A -gt 224){$left=[Math]::Min($left,$xx);$top=[Math]::Min($top,$y);$right=[Math]::Max($right,$xx);$bottom=[Math]::Max($bottom,$y)}}}
        if($right -lt 0){throw "Sin píxeles visibles: $path"}
        $w=$right-$left+1;$h=$bottom-$top+1;$drawW=[int][Math]::Round($height*$w/$h)
        $graphics.DrawImage($img,[System.Drawing.Rectangle]::new($x-[int]($drawW/2),$floor-$height,$drawW,$height),[System.Drawing.Rectangle]::new($left,$top,$w,$h),[System.Drawing.GraphicsUnit]::Pixel)
    } finally {$img.Dispose()}
}
$canvas=[System.Drawing.Bitmap]::new(1600,900)
try{$g=[System.Drawing.Graphics]::FromImage($canvas);try{
    $g.Clear($background);$g.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor;$g.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half
    $font=[System.Drawing.Font]::new('Arial',20);$brush=[System.Drawing.Brushes]::White;$ground=[System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(175,160,150))
    try{$g.FillRectangle($ground,0,760,1600,140);$g.DrawString('Prueba de proporciones propuestas: no es una captura del juego',$font,$brush,20,20)
        $c='C:\Users\crepe\Documents\Proyectos\FateInUSA\Assets\_FateInUSA\Art\Prepared\Characters\Carlos\frame_r01_c01.png'
        $items=@(@($c,120,250,'Carlos'),@((Join-Path $folder 'arquitectura_casa_limpio.png'),430,625,'Casa'),@((Join-Path $folder 'calle_farola_limpio.png'),780,500,'Farola'),@((Join-Path $folder 'plazoleta_banco_limpio.png'),1030,150,'Banco'),@((Join-Path $folder 'maniqui_individual_limpio.png'),1330,240,'Maniquí'))
        foreach($item in $items){Draw-Sprite $g $item[0] $item[1] 760 $item[2];$g.DrawString($item[3],$font,$brush,$item[1]-60,800)}
    }finally{$ground.Dispose();$font.Dispose()}
}finally{$g.Dispose()};$canvas.Save((Join-Path $folder 'prueba_escala_propuesta.png'),[System.Drawing.Imaging.ImageFormat]::Png)}finally{$canvas.Dispose()}

$canvas=[System.Drawing.Bitmap]::new(1280,720)
try{$g=[System.Drawing.Graphics]::FromImage($canvas);try{
    $g.Clear($background);$g.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $panel=[System.Drawing.Bitmap]::new((Join-Path $folder 'dialogo_panel_propuesta.png'));try{$g.DrawImage($panel,20,440,1240,270)}finally{$panel.Dispose()}
    $portraits=@('retrato_carlos_limpio.png','retrato_jose_limpio.png','retrato_ethan_con_gorra_limpio.png')
    for($i=0;$i -lt 3;$i++){ $img=[System.Drawing.Bitmap]::new((Join-Path $folder $portraits[$i]));try{$g.DrawImage($img,40+$i*380,80,300,300)}finally{$img.Dispose()} }
    $font=[System.Drawing.Font]::new('Arial',24);try{$g.DrawString('Prueba de encuadre: Carlos, José y Ethan',$font,[System.Drawing.Brushes]::White,40,390);$g.DrawString('Aquí aparecerá el diálogo del personaje.',$font,[System.Drawing.Brushes]::White,130,545)}finally{$font.Dispose()}
}finally{$g.Dispose()};$canvas.Save((Join-Path $folder 'prueba_retratos_dialogo.png'),[System.Drawing.Imaging.ImageFormat]::Png)}finally{$canvas.Dispose()}
Write-Output 'Pruebas visuales creadas.'
