$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
public static class SpriteCleanup {
  public static void Process(string input, string output, string preview) {
    using (var source = new Bitmap(input)) {
      var minX=source.Width; var minY=source.Height; var maxX=-1; var maxY=-1;
      using (var cleaned = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb)) {
        for (int y=0; y<source.Height; y++) for (int x=0; x<source.Width; x++) {
          var p=source.GetPixel(x,y);
          if (p.A < 224) { cleaned.SetPixel(x,y,Color.Transparent); continue; }
          cleaned.SetPixel(x,y,Color.FromArgb(255,p.R,p.G,p.B));
          minX=Math.Min(minX,x); minY=Math.Min(minY,y); maxX=Math.Max(maxX,x); maxY=Math.Max(maxY,y);
        }
        if (maxX<minX) throw new Exception("No opaque pixels found: " + input);
        var rect=new Rectangle(minX,minY,maxX-minX+1,maxY-minY+1);
        using (var crop=cleaned.Clone(rect,PixelFormat.Format32bppArgb)) {
          crop.Save(output,ImageFormat.Png);
          const int h=400; int w=Math.Max(1,(int)Math.Round((double)crop.Width*h/crop.Height));
          using(var canvas=new Bitmap(w*2,h,PixelFormat.Format32bppArgb)) {
            using(var g=Graphics.FromImage(canvas)) {
              g.Clear(Color.FromArgb(240,231,206));
              using(var brush=new SolidBrush(Color.FromArgb(48,62,88))) g.FillRectangle(brush,w,0,w,h);
              g.InterpolationMode=InterpolationMode.NearestNeighbor;
              g.PixelOffsetMode=PixelOffsetMode.Half;
              g.DrawImage(crop,new Rectangle(0,0,w,h)); g.DrawImage(crop,new Rectangle(w,0,w,h));
            }
            canvas.Save(preview,ImageFormat.Png);
          }
        }
      }
    }
  }
}
'@ -ReferencedAssemblies @([System.Drawing.Bitmap].Assembly.Location, [System.Drawing.Color].Assembly.Location, [System.Runtime.GCSettings].Assembly.Location, (Join-Path $PSHOME 'System.Private.Windows.GdiPlus.dll'), (Join-Path $PSHOME 'System.Private.Windows.Core.dll'))
$files = @('carlos_herido_bala')
foreach ($name in $files) {
  [SpriteCleanup]::Process((Join-Path $PSScriptRoot "$name.png"), (Join-Path $PSScriptRoot "${name}_limpio.png"), (Join-Path $PSScriptRoot "${name}_comparacion.png"))
  Write-Output "Procesado: $name"
}
