#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class WeaponResourceValidator
{
    private const string Root = "Assets/_FateInUSA/Generated/Weapons";
    [MenuItem("Fate in USA/Resources/Validate weapon resources")]
    public static void ValidateWeaponResources()
    {
        int errors = 0;
        WeaponDefinition2D baton = AssetDatabase.LoadAssetAtPath<WeaponDefinition2D>(Root + "/Baton.asset");
        if (baton == null || string.IsNullOrWhiteSpace(baton.WeaponId) || baton.Sprite == null) errors += Error(Root + "/Baton.asset", "baton definition requires ID and sprite");
        errors += ValidateDefinition("BaseballBat.asset", "baseball_bat", false);
        errors += ValidateDefinition("Pistol.asset", "pistol", true);
        errors += ValidatePickup("WeaponPickup", false);
        errors += ValidatePickup("BatonPickup", true);
        errors += ValidatePickup("BaseballBatPickup", true);
        errors += ValidatePickup("PistolPickup", true);
        if (errors == 0) Debug.Log("Fate in USA: weapon resource validation passed.");
        else Debug.LogError("Fate in USA: weapon resource validation found " + errors + " error(s).");
    }
    private static int ValidateDefinition(string fileName, string id, bool lethal)
    {
        string path = Root + "/" + fileName;
        WeaponDefinition2D definition = AssetDatabase.LoadAssetAtPath<WeaponDefinition2D>(path);
        if (definition == null || definition.WeaponId != id || definition.Sprite == null)
            return Error(path, "requires expected ID and sprite");
        if (definition.IsLethal != lethal) return Error(path, "lethal flag does not match campaign design");
        return 0;
    }
    private static int ValidatePickup(string name, bool requiresWeapon)
    {
        string path = Root + "/" + name + ".prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) return Error(path, "pickup prefab is missing");
        int errors = 0;
        Collider2D collider = prefab.GetComponent<Collider2D>();
        if (collider == null || !collider.isTrigger) errors += Error(path, "requires trigger Collider2D");
        if (prefab.GetComponent<Interactable2D>() == null) errors += Error(path, "requires Interactable2D");
        WeaponPickup2D pickup = prefab.GetComponent<WeaponPickup2D>();
        if (pickup == null) errors += Error(path, "requires WeaponPickup2D");
        else if (requiresWeapon && pickup.Weapon == null) errors += Error(path, "requires a weapon definition");
        return errors;
    }
    private static int Error(string path, string message) { Debug.LogError("Weapon validation: " + message + " (" + path + ")"); return 1; }
}
#endif
