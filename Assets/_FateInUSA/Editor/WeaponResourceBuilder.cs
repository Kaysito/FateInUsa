#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Creates non-destructive weapon resources only under Generated/Weapons.</summary>
public static class WeaponResourceBuilder
{
    private const string Root = "Assets/_FateInUSA/Generated/Weapons";
    private const string BatonSpritePath = "Assets/_FateInUSA/Art/Prepared/Weapons/baton.png";
    private const string BaseballBatSpritePath = "Assets/_FateInUSA/Art/Prepared/Weapons/baseball_bat.png";
    private const string PistolSpritePath = "Assets/_FateInUSA/Art/Prepared/Weapons/pistol.png";

    [MenuItem("Fate in USA/Resources/Build weapon resources")]
    public static void BuildWeaponResources()
    {
        EnsureFolder(Root);
        WeaponDefinition2D baton = CreateBatonDefinition();
        WeaponDefinition2D baseballBat = CreateDefinition("BaseballBat", BaseballBatSpritePath, "baseball_bat", "Bate", "Bate encontrado durante la búsqueda.", 2, 1.05f, 0.32f, WeaponAttackType2D.Melee, false);
        WeaponDefinition2D pistol = CreateDefinition("Pistol", PistolSpritePath, "pistol", "Pistola", "Arma letal. Usarla para matar activa el final de venganza.", 4, 5.5f, 0.55f, WeaponAttackType2D.Ranged, true);
        CreatePickup("WeaponPickup", null);
        CreatePickup("BatonPickup", baton);
        CreatePickup("BaseballBatPickup", baseballBat);
        CreatePickup("PistolPickup", pistol);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static WeaponDefinition2D CreateBatonDefinition()
    {
        string path = Root + "/Baton.asset";
        WeaponDefinition2D existing = AssetDatabase.LoadAssetAtPath<WeaponDefinition2D>(path);
        if (existing != null) return existing;
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BatonSpritePath);
        if (sprite == null) { Debug.LogError("Baton sprite missing: " + BatonSpritePath); return null; }
        WeaponDefinition2D baton = ScriptableObject.CreateInstance<WeaponDefinition2D>();
        baton.Configure("baton", "Batuta", "Batuta transferida de Carlos a José.", sprite, 1, 0.9f, 0.25f);
        AssetDatabase.CreateAsset(baton, path);
        return baton;
    }

    private static WeaponDefinition2D CreateDefinition(string assetName, string spritePath, string id, string title, string description,
        int damage, float range, float cooldown, WeaponAttackType2D type, bool lethal)
    {
        string path = Root + "/" + assetName + ".asset";
        WeaponDefinition2D existing = AssetDatabase.LoadAssetAtPath<WeaponDefinition2D>(path);
        if (existing != null) return existing;
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (sprite == null) { Debug.LogError("Weapon sprite missing: " + spritePath); return null; }
        WeaponDefinition2D definition = ScriptableObject.CreateInstance<WeaponDefinition2D>();
        definition.Configure(id, title, description, sprite, damage, range, cooldown, type, lethal);
        AssetDatabase.CreateAsset(definition, path);
        return definition;
    }

    private static void CreatePickup(string name, WeaponDefinition2D weapon)
    {
        string path = Root + "/" + name + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return;
        GameObject root = new GameObject(name);
        try
        {
            CircleCollider2D collider = root.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 1f;
            root.AddComponent<Interactable2D>();
            WeaponPickup2D pickup = root.AddComponent<WeaponPickup2D>();
            pickup.SetWeapon(weapon);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { Object.DestroyImmediate(root); }
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/'); string current = parts[0];
        for (int i = 1; i < parts.Length; i++) { string next = current + "/" + parts[i]; if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]); current = next; }
    }
}
#endif
