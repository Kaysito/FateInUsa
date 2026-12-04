#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Creates non-destructive, reusable physical ground prefabs. It never touches scenes.</summary>
public static class GroundResourceBuilder
{
    private const string StreetsRoot = "Assets/_FateInUSA/Art/Prepared/Modules/Logan/Streets";
    private const string CityStreetsRoot = "Assets/_FateInUSA/Art/Prepared/Modules/Ciudad/Streets";
    private const string RooftopRoot = "Assets/_FateInUSA/Art/Prepared/Modules/Comisaria/Rooftop";
    private const string TerrainRoot = "Assets/_FateInUSA/Art/Prepared/TerrainTiles";
    private const string GeneratedRoot = "Assets/_FateInUSA/Generated/Environment";

    [MenuItem("Fate in USA/Resources/Build physical ground prefabs")]
    public static void BuildPhysicalGroundPrefabs()
    {
        EnsureFolder(GeneratedRoot);
        BuildStreetPrefabs("road_module_", "Ground");
        BuildStreetPrefabs("sidewalk_module_", "Sidewalk");
        BuildStreetPrefabs(CityStreetsRoot, "asphalt_city_", "CityGround");
        BuildStreetPrefabs(CityStreetsRoot, "sidewalk_city_", "CitySidewalk");
        BuildTerrainPlatformPrefabs();
        BuildRooftopPlatformPrefabs();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Fate in USA: non-destructive physical ground prefabs generated. No scene was modified.");
    }

    private static void BuildStreetPrefabs(string prefix, string category)
    {
        BuildStreetPrefabs(StreetsRoot, prefix, category);
    }

    private static void BuildStreetPrefabs(string root, string prefix, string category)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { root }))
        {
            string sourcePath = AssetDatabase.GUIDToAssetPath(guid);
            if (!Path.GetFileNameWithoutExtension(sourcePath).StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                continue;
            CreateGroundPrefab(AssetDatabase.LoadAssetAtPath<Sprite>(sourcePath), category, Path.GetFileNameWithoutExtension(sourcePath));
        }
    }

    private static void BuildTerrainPlatformPrefabs()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TerrainRoot }))
        {
            string sourcePath = AssetDatabase.GUIDToAssetPath(guid);
            if (!IsPhysicalTerrainTile(sourcePath))
                continue;
            string relativeName = Path.ChangeExtension(sourcePath.Substring((TerrainRoot + "/").Length), null).Replace("/", "_");
            CreateGroundPrefab(AssetDatabase.LoadAssetAtPath<Sprite>(sourcePath), "Platform", relativeName);
        }
    }

    private static void BuildRooftopPlatformPrefabs()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { RooftopRoot }))
        {
            string sourcePath = AssetDatabase.GUIDToAssetPath(guid);
            string fileName = Path.GetFileNameWithoutExtension(sourcePath);
            if (!fileName.StartsWith("station_roof", StringComparison.OrdinalIgnoreCase)) continue;
            CreateGroundPrefab(AssetDatabase.LoadAssetAtPath<Sprite>(sourcePath), "RooftopPlatform", fileName);
        }
    }

    private static void CreateGroundPrefab(Sprite sprite, string category, string sourceName)
    {
        if (sprite == null) return;
        string categoryRoot = GeneratedRoot + "/" + category;
        EnsureFolder(categoryRoot);
        string prefabPath = categoryRoot + "/" + category + "_" + sourceName + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
        {
            Debug.Log("Fate in USA: preserving existing generated ground prefab: " + prefabPath);
            return;
        }

        GameObject root = new GameObject(category + "_" + sourceName);
        try
        {
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer < 0)
            {
                Debug.LogError("Cannot create physical ground prefab because the 'Ground' layer is missing: " + prefabPath);
                return;
            }

            root.layer = groundLayer;
            BoxCollider2D collider = root.AddComponent<BoxCollider2D>();
            collider.isTrigger = false;
            collider.size = sprite.bounds.size;
            root.AddComponent<GroundModule2D>();

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
    }

    private static bool IsPhysicalTerrainTile(string path)
    {
        string fileName = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
        return !fileName.Contains("crack") &&
               (fileName.Contains("road") || fileName.Contains("sidewalk") ||
                fileName.Contains("concrete") || fileName.Contains("floor"));
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
#endif
