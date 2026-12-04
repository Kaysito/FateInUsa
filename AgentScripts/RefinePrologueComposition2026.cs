using System;using System.Linq;using UnityEngine;using UnityEngine.SceneManagement;using UnityEditor;using UnityEditor.SceneManagement;
public static class RefinePrologueComposition2026 {
 const string Scene="Assets/_FateInUSA/Scenes/Prologo_Mapa_Nuevo_2026.unity";const string Backup="Assets/_FateInUSA/Scenes/Prologo_Mapa_Nuevo_2026_antes_continuidad.unity";
 static GameObject Find(string n){var g=GameObject.Find(n);if(g==null)throw new Exception("Missing "+n);return g;}
 static void PlaceWall(Sprite s,string n,float x,float width,float height,int order,Color tint){var g=new GameObject(n,typeof(SpriteRenderer));var r=g.GetComponent<SpriteRenderer>();r.sprite=s;r.sortingOrder=order;r.color=tint;g.transform.localScale=new Vector3(width/s.bounds.size.x,height/s.bounds.size.y,1);g.transform.position=new Vector3(x,height/2,0);}
 public static string Run(){var sc=SceneManager.GetActiveScene();if(sc.path!=Scene||EditorApplication.isPlaying)throw new Exception("Expected prologue outside play mode");if(System.IO.File.Exists(Backup))throw new Exception("Backup already exists; refusing to overwrite");if(!EditorSceneManager.SaveScene(sc,Backup,true))throw new Exception("Cannot preserve current scene changes");
 var sky=Find("Cielo de atardecer");var b=sky.GetComponent<SpriteRenderer>().bounds;float bottom=b.min.y;var s=sky.transform.localScale;s.y*=1.38f;sky.transform.localScale=s;sky.transform.position=new Vector3(sky.transform.position.x,bottom+sky.GetComponent<SpriteRenderer>().bounds.size.y*.5f,0);
 var wall=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Walls/wall_alley_01.png");if(wall==null)throw new Exception("Missing brick sprite");var c=new Color(.86f,.82f,.83f,1);
 PlaceWall(wall,"Union entre casas A",-4.1f,1.44f,3.45f,-43,c);PlaceWall(wall,"Union entre casas B",.1f,1.44f,3.45f,-43,c);PlaceWall(wall,"Union casa tienda",4.25f,1.45f,3.45f,-43,c);
 PlaceWall(wall,"Muro bajo arbol de plaza",14.9f,4.3f,2.45f,-46,new Color(.75f,.74f,.76f,1));PlaceWall(wall,"Muro entre callejon y patio",24.1f,3.0f,2.45f,-46,new Color(.75f,.74f,.76f,1));
 var walls=UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(x=>x.name=="Muro patio").OrderBy(x=>x.transform.position.x).ToArray();foreach(var w in walls)w.transform.position+=Vector3.right*2.3f;
 var cap=Find("Gorra perdida");cap.transform.position=new Vector3(12.4f,.61f,0);
 var planter=Find("Jardinera callejon");planter.transform.position+=Vector3.left*.8f;
 var mailbox=Find("Buzon vecinal");mailbox.transform.position+=Vector3.left*.35f;
 EditorSceneManager.MarkSceneDirty(sc);if(!EditorSceneManager.SaveScene(sc))throw new Exception("Save failed");return "Saved scene and backup; shifted patio walls="+walls.Length;}
}
