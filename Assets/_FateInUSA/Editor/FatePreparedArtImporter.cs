#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class FatePreparedArtImporter
{
    private const string Root = "Assets/_FateInUSA/Art/Prepared";
    private const string TileFolder = "Assets/_FateInUSA/Generated/Environment/Tiles";

    [MenuItem("Fate in USA/Assets/Prepare Art Import Settings and Tiles")]
    public static void PrepareArt()
    {
        if (!AssetDatabase.IsValidFolder(Root))
        {
            Debug.LogError("Fate asset folder missing: " + Root);
            return;
        }

        int examined = 0;
        int changed = 0;
        string[] ids = AssetDatabase.FindAssets("t:Texture2D", new[] { Root });
        foreach (string id in ids)
        {
            string path = AssetDatabase.GUIDToAssetPath(id);
            if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
            if (path.Contains("/Source/")) continue; // Archived source images remain untouched.

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;
            examined++;

            bool isTerrain = path.Contains("/TerrainTiles/");
            bool isCharacter = path.Contains("/Characters/");
            int ppu = isCharacter || path.Contains("/Weapons/") ? 128 : 64;

            bool differs =
                importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single ||
                importer.spritePixelsPerUnit != ppu ||
                importer.mipmapEnabled ||
                importer.filterMode != FilterMode.Point ||
                importer.textureCompression != TextureImporterCompression.Uncompressed ||
                !importer.alphaIsTransparency ||
                importer.wrapMode != (isTerrain ? TextureWrapMode.Repeat : TextureWrapMode.Clamp);

            if (!differs) continue;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = ppu;
            // Unity 6 removed TextureImporter.spriteAlignment and spritePivot.
            // Character frames remain individual sprites; their consistent visual
            // placement is handled by the generated character prefab instead.
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.wrapMode = isTerrain ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            changed++;
        }

        EnsureFolder("Assets/_FateInUSA", "Generated");
        EnsureFolder("Assets/_FateInUSA/Generated", "Environment");
        EnsureFolder("Assets/_FateInUSA/Generated/Environment", "Tiles");

        int created = 0;
        int updated = 0;
        string terrainRoot = Root + "/TerrainTiles";
        foreach (string id in AssetDatabase.FindAssets("t:Texture2D", new[] { terrainRoot }))
        {
            string path = AssetDatabase.GUIDToAssetPath(id);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) continue;

            string relative = path.Substring((terrainRoot + "/").Length);
            string assetName = Path.ChangeExtension(relative.Replace("/", "__"), null);
            string tilePath = TileFolder + "/" + assetName + ".asset";
            Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);

            Tile.ColliderType colliderType = IsPhysicalTerrainTile(path) ? Tile.ColliderType.Grid : Tile.ColliderType.None;
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = sprite;
                tile.colliderType = colliderType;
                AssetDatabase.CreateAsset(tile, tilePath);
                created++;
            }
            else if (tile.sprite != sprite || tile.colliderType != colliderType)
            {
                tile.sprite = sprite;
                tile.colliderType = colliderType;
                EditorUtility.SetDirty(tile);
                updated++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Fate art prepared. PNGs checked: " + examined +
                  "; imports updated: " + changed +
                  "; terrain Tile assets created: " + created +
                  "; updated: " + updated +
                  ". Physical terrain tiles use Grid colliders; decorative tiles use None.");
    }

    private static bool IsPhysicalTerrainTile(string path)
    {
        string fileName = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
        return !fileName.Contains("crack") &&
               (fileName.Contains("road") || fileName.Contains("sidewalk") ||
                fileName.Contains("concrete") || fileName.Contains("floor"));
    }

    private static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }
}
#endif
