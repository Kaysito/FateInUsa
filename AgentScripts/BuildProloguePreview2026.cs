using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class BuildProloguePreview2026 {
 const string Out="Assets/_FateInUSA/Art/ProloguePreview2026";
 const string ScenePath="Assets/_FateInUSA/Scenes/Prologo_Mapa_Nuevo_2026.unity";
 static string src=Path.GetFullPath("Recursos_Prologo_Revision");
 static Sprite Load(string name) {
  string dest=Out+"/"+name+".png";
  if (!File.Exists(dest)) {
   var t=new Texture2D(2,2,TextureFormat.RGBA32,false); if(!t.LoadImage(File.ReadAllBytes(Path.Combine(src,name+".png")))) throw new Exception(name);
   var p=t.GetPixels32(); int minX=t.width,minY=t.height,maxX=-1,maxY=-1;
   for(int y=0;y<t.height;y++) for(int x=0;x<t.width;x++) if(p[y*t.width+x].a>20){minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);}
   if(maxX<minX) throw new Exception("Empty image "+name);
   var crop=new Texture2D(maxX-minX+1,maxY-minY+1,TextureFormat.RGBA32,false); crop.SetPixels32(t.GetPixels32Block(minX,minY,crop.width,crop.height)); crop.Apply(); File.WriteAllBytes(dest,crop.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(t); UnityEngine.Object.DestroyImmediate(crop);
  }
  AssetDatabase.ImportAsset(dest,ImportAssetOptions.ForceSynchronousImport); var imp=(TextureImporter)AssetImporter.GetAtPath(dest); imp.textureType=TextureImporterType.Sprite; imp.spriteImportMode=SpriteImportMode.Single; imp.spritePixelsPerUnit=100; imp.filterMode=FilterMode.Point; imp.mipmapEnabled=false; imp.textureCompression=TextureImporterCompression.Uncompressed; imp.maxTextureSize=4096; imp.SaveAndReimport();
  return AssetDatabase.LoadAssetAtPath<Sprite>(dest);
 }
 static Color32[] GetPixels32Block(this Texture2D t,int x,int y,int w,int h){var a=t.GetPixels(x,y,w,h);var b=new Color32[a.Length];for(int i=0;i<a.Length;i++)b[i]=a[i];return b;}
 static GameObject Art(string n,Sprite s,float x,float y,float h,int order){var o=new GameObject(n,typeof(SpriteRenderer));var r=o.GetComponent<SpriteRenderer>();r.sprite=s;r.sortingOrder=order;float scale=h/s.bounds.size.y;o.transform.localScale=Vector3.one*scale;o.transform.position=new Vector3(x,y+h*.5f,0);return o;}
 public static string Run(){
  if(File.Exists(ScenePath)) throw new Exception("Scene already exists; refusing overwrite.");
  if(EditorApplication.isPlaying) throw new Exception("Stop Play Mode first.");
  if(SceneManager.GetActiveScene().isDirty) throw new Exception("Current scene has unsaved changes; refusing to close it.");
  if(LayerMask.NameToLayer("Ground")<0) throw new Exception("Missing Ground layer");
  Directory.CreateDirectory(Out); AssetDatabase.Refresh();
  string[] names={"arquitectura_casa_limpio","arquitectura_tienda_limpio","arquitectura_muro_porton_limpio","plazoleta_arbol_limpio","plazoleta_banco_limpio","calle_farola_limpio","calle_bote_limpio","plataforma_caja_limpio","patio_cerca_limpio","patio_porton_limpio","patio_equipo_limpio","maniqui_individual_limpio","objeto_gorra_limpio","objeto_llaves_limpio","objeto_mochila_limpio","banqueta_repetible_64","fondo_atardecer"};
  var sp=new System.Collections.Generic.Dictionary<string,Sprite>(); foreach(var n in names) sp[n]=Load(n);
  var old=SceneManager.GetActiveScene(); var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive); SceneManager.SetActiveScene(scene);
  var sky=Art("Cielo de atardecer",sp["fondo_atardecer"],22f,-1.1f,12f,-100); sky.transform.localScale=new Vector3(55f/sp["fondo_atardecer"].bounds.size.x,sky.transform.localScale.y,1);
  var floorSprite=sp["banqueta_repetible_64"]; float h=.65f; float width=floorSprite.bounds.size.x*h/floorSprite.bounds.size.y; int count=Mathf.CeilToInt(50f/width); for(int i=0;i<count;i++)Art("Banqueta "+i,floorSprite,-4f+(i+.5f)*width,-h,h,0);
  var ground=new GameObject("Suelo fisico continuo",typeof(BoxCollider2D),typeof(GroundModule2D));ground.layer=LayerMask.NameToLayer("Ground");ground.transform.position=new Vector3(21f,-.35f,0);ground.GetComponent<BoxCollider2D>().size=new Vector2(50,.7f);
  Art("Casa 1",sp["arquitectura_casa_limpio"],-2,0,4.25f,-40);Art("Casa 2",sp["arquitectura_casa_limpio"],2.2f,0,4.25f,-40);Art("Tienda",sp["arquitectura_tienda_limpio"],6.5f,0,4.0f,-40);
  Art("Arbol plaza",sp["plazoleta_arbol_limpio"],12,0,5.2f,-35);Art("Banco plaza",sp["plazoleta_banco_limpio"],12.4f,0,.95f,3);Art("Gorra perdida",sp["objeto_gorra_limpio"],13.3f,.85f,.24f,6);
  Art("Muro callejon",sp["arquitectura_muro_porton_limpio"],20,0,3.2f,-38);Art("Caja de salto",sp["plataforma_caja_limpio"],21,0,.7f,3);Art("Llaves perdidas",sp["objeto_llaves_limpio"],23,.02f,.2f,7);
  Art("Cerca patio izquierda",sp["patio_cerca_limpio"],27,0,2.5f,-25);Art("Porton patio",sp["patio_porton_limpio"],30,0,2.5f,-25);Art("Cerca patio derecha",sp["patio_cerca_limpio"],39,0,2.5f,-25);Art("Equipo de practica",sp["patio_equipo_limpio"],37,0,1.5f,-15);Art("Maniqui",sp["maniqui_individual_limpio"],34,0,1.55f,3);Art("Mochila perdida",sp["objeto_mochila_limpio"],38,0,.45f,6);
  Art("Arbol encuentro",sp["plazoleta_arbol_limpio"],44,0,5.2f,-35);Art("Banco encuentro",sp["plazoleta_banco_limpio"],44,0,.95f,3);
  for(int i=0;i<5;i++)Art("Farola "+i,sp["calle_farola_limpio"],-3+i*11.5f,0,3.5f,-5);Art("Papelera",sp["calle_bote_limpio"],8.4f,0,1f,2);
  var pref=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_FateInUSA/Generated/Characters/Carlos_Player.prefab");if(pref==null)throw new Exception("Carlos prefab missing");var player=(GameObject)PrefabUtility.InstantiatePrefab(pref,scene);player.name="Carlos - controlable";player.transform.localScale=Vector3.one*.7f; var col=player.GetComponent<Collider2D>();player.transform.position=new Vector3(0,-col.bounds.min.y+.02f,0);
  var cam=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener),typeof(SideCameraFollow));cam.tag="MainCamera";cam.transform.position=new Vector3(0,1.6f,-10);var c=cam.GetComponent<Camera>();c.orthographic=true;c.orthographicSize=3.8f;c.backgroundColor=new Color(.72f,.6f,.64f);cam.GetComponent<SideCameraFollow>().target=player.transform;
  if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new Exception("Scene save failed");EditorSceneManager.CloseScene(old,true);AssetDatabase.SaveAssets();return "Created "+ScenePath+"; scene is visual layout, interactions pending.";
 }
}

