using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class ImprovePrologue2026 {
 const string scene="Assets/_FateInUSA/Scenes/Prologo_Mapa_Nuevo_2026.unity";
 const string backup="Assets/_FateInUSA/Scenes/Prologo_Mapa_Nuevo_2026_antes_pulido.unity";
 const string output="Assets/_FateInUSA/Art/ProloguePreview2026/";
 static Sprite ImportTrim(string name){string dest=output+name+".png";if(!File.Exists(dest)){var raw=new Texture2D(2,2,TextureFormat.RGBA32,false);raw.LoadImage(File.ReadAllBytes("Recursos_Prologo_Revision/"+name+".png"));var pixels=raw.GetPixels32();int minx=raw.width,miny=raw.height,maxx=-1,maxy=-1;for(int y=0;y<raw.height;y++)for(int x=0;x<raw.width;x++)if(pixels[y*raw.width+x].a>20){minx=Math.Min(minx,x);miny=Math.Min(miny,y);maxx=Math.Max(maxx,x);maxy=Math.Max(maxy,y);}if(maxx<minx)throw new Exception("Transparent image: "+name);var t=new Texture2D(maxx-minx+1,maxy-miny+1,TextureFormat.RGBA32,false);t.SetPixels(raw.GetPixels(minx,miny,t.width,t.height));t.Apply();File.WriteAllBytes(dest,t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);UnityEngine.Object.DestroyImmediate(raw);}AssetDatabase.ImportAsset(dest,ImportAssetOptions.ForceSynchronousImport);var imp=(TextureImporter)AssetImporter.GetAtPath(dest);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=100;imp.filterMode=FilterMode.Point;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.maxTextureSize=4096;imp.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(dest);}
 static GameObject Place(string n,Sprite s,float x,float bottom,float height,int order){var o=new GameObject(n,typeof(SpriteRenderer));var r=o.GetComponent<SpriteRenderer>();r.sprite=s;r.sortingOrder=order;var k=height/s.bounds.size.y;o.transform.localScale=Vector3.one*k;o.transform.position=new Vector3(x,bottom+height/2,0);return o;}
 static void Shift(string n,float x,float y){var o=GameObject.Find(n);if(o==null)throw new Exception("Missing "+n);o.transform.position=new Vector3(x,y,o.transform.position.z);}
 public static string Run(){if(SceneManager.GetActiveScene().path!=scene||SceneManager.GetActiveScene().isDirty||EditorApplication.isPlaying)throw new Exception("Expected saved prologue scene, outside play mode");if(!File.Exists(backup)&&!AssetDatabase.CopyAsset(scene,backup))throw new Exception("Could not make backup");
 var asphalt=ImportTrim("suelo_asfalto");var planter=ImportTrim("plazoleta_jardinera_limpio");var hydrant=ImportTrim("calle_hidrante_limpio");var mailbox=ImportTrim("calle_buzon_limpio");var target=ImportTrim("patio_blanco_limpio");
 var tile=GameObject.Find("Banqueta 0");float w=tile.GetComponent<SpriteRenderer>().bounds.size.x;for(int i=0;i<17;i++){var n=UnityEngine.Object.Instantiate(tile);n.name="Banqueta final "+i;n.transform.position=new Vector3(-4+(i+Mathf.CeilToInt(50f/w)+.5f)*w,tile.transform.position.y,0);}
 var ground=GameObject.Find("Suelo fisico continuo");ground.transform.position=new Vector3(22,-.35f,0);ground.GetComponent<BoxCollider2D>().size=new Vector2(64,.7f);
 float roadH=1.5f;float roadW=asphalt.bounds.size.x*roadH/asphalt.bounds.size.y;for(float x=-14+roadW/2;x<58;x+=roadW)Place("Calle inferior",asphalt,x,-2.05f,roadH,-2);
 var house=GameObject.Find("Casa 1");var clone=UnityEngine.Object.Instantiate(house);clone.name="Casa lateral";clone.transform.position=new Vector3(-6.2f,house.transform.position.y,0);clone.GetComponent<SpriteRenderer>().sortingOrder=-45;
 var store=GameObject.Find("Tienda");store.transform.position+=Vector3.left*.25f;var bin=GameObject.Find("Papelera");bin.transform.position+=Vector3.right*.65f;
 Shift("Gorra perdida",12.4f,.61f);Shift("Farola 2",24.4f,GameObject.Find("Farola 2").transform.position.y);Shift("Farola 3",40.8f,GameObject.Find("Farola 3").transform.position.y);
 Place("Jardinera plaza",planter,15.9f,0,.72f,-3);Place("Jardinera callejon",planter,24.7f,0,.68f,-3);Place("Jardinera encuentro",planter,47.1f,0,.7f,-3);Place("Buzon vecinal",mailbox,4.55f,0,1.25f,-3);Place("Hidrante",hydrant,9.8f,0,.72f,2);Place("Blanco de entrenamiento",target,36.1f,1.2f,.64f,-9);
 var wall=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Walls/wall_alley_01.png");if(wall==null)throw new Exception("Missing wall sprite");float wallh=3.15f;float wallw=wall.bounds.size.x*wallh/wall.bounds.size.y;for(float x=30.8f;x<40.4f;x+=wallw*.98f){var o=Place("Muro patio",wall,x,0,wallh,-40);o.GetComponent<SpriteRenderer>().color=new Color(.78f,.77f,.80f,1f);}
 EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();return "Improved layout; backup="+backup;}
}
