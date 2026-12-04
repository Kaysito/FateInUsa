$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
public static class DummyFrames {
  public static void Make(string[] inputs, string folder) {
    const int width = 1024, height = 1280, targetWidth = 840, floor = 1230;
    using (var contact = new Bitmap(width * inputs.Length, height, PixelFormat.Format32bppArgb)) {
      using (var sheet = Graphics.FromImage(contact)) {
        sheet.Clear(Color.FromArgb(49, 65, 91));
        for (int i=0;i<inputs.Length;i++) {
          using (var src = new Bitmap(inputs[i])) {
            int minX=src.Width, minY=src.Height, maxX=-1, maxY=-1;
            using (var clean = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb)) {
              for (int y=0;y<src.Height;y++) for (int x=0;x<src.Width;x++) {
                var p=src.GetPixel(x,y); if(p.A<224) continue;
                clean.SetPixel(x,y,Color.FromArgb(255,p.R,p.G,p.B));
                minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);
              }
              if(maxX<0) throw new Exception("Frame vacío: "+inputs[i]);
              int sw=maxX-minX+1, sh=maxY-minY+1;
              float scale=Math.Min((float)targetWidth/sw, (float)(floor-30)/sh);
              int dw=(int)Math.Round(sw*scale), dh=(int)Math.Round(sh*scale);
              using(var frame=new Bitmap(width,height,PixelFormat.Format32bppArgb)) {
                using(var g=Graphics.FromImage(frame)) {
                  g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
                  g.DrawImage(clean,new Rectangle((width-dw)/2,floor-dh,dw,dh),new Rectangle(minX,minY,sw,sh),GraphicsUnit.Pixel);
                }
                frame.Save(System.IO.Path.Combine(folder,"maniqui_frame_0"+i+".png"),ImageFormat.Png);
                sheet.DrawImageUnscaled(frame,i*width,0);
              }
            }
          }
        }
      }
      contact.Save(System.IO.Path.Combine(folder,"maniqui_comparacion_frames.png"),ImageFormat.Png);
    }
  }
}
'@ -ReferencedAssemblies @([System.Drawing.Bitmap].Assembly.Location, [System.Drawing.Color].Assembly.Location, [System.Runtime.GCSettings].Assembly.Location, (Join-Path $PSHOME 'System.Private.Windows.GdiPlus.dll'), (Join-Path $PSHOME 'System.Private.Windows.Core.dll'))
$names=@('maniqui_individual_limpio.png','maniqui_reposo_inclinado.png','maniqui_reaccion_golpe.png')
$paths=@($names | ForEach-Object { Join-Path $PSScriptRoot $_ })
[DummyFrames]::Make($paths,$PSScriptRoot)
Write-Output 'Tres cuadros alineados y vista comparativa creados.'
