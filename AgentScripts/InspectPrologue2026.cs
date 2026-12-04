using System.IO;
using UnityEngine;
public static class InspectPrologue2026 {
 public static string Run(){var c=Camera.main;var original=c.transform.position; var rt=new RenderTexture(1280,720,24);c.targetTexture=rt;var tex=new Texture2D(1280,720,TextureFormat.RGB24,false); foreach(var x in new[]{6f,13f,20f,27f,34f,41f,46f}){c.transform.position=new Vector3(x,original.y,original.z);c.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();File.WriteAllBytes("Screenshots/prologo_zona_"+x+".png",tex.EncodeToPNG());}c.transform.position=original;c.targetTexture=null;RenderTexture.active=null;Object.DestroyImmediate(tex);Object.DestroyImmediate(rt);return "captured";}
}
