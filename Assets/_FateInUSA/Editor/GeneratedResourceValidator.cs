#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Validates generated prefabs without opening a scene.</summary>
public static class GeneratedResourceValidator
{
    private const string CharactersRoot = "Assets/_FateInUSA/Generated/Characters";
    private const string EnvironmentRoot = "Assets/_FateInUSA/Generated/Environment";

    [MenuItem("Fate in USA/Resources/Validate generated prefabs")]
    public static void ValidateGeneratedPrefabs()
    {
        int errors = 0;
        errors += ValidateCharacters();
        errors += ValidateGround();
        if (errors == 0)
            Debug.Log("Fate in USA: generated prefab validation passed.");
        else
            Debug.LogError("Fate in USA: generated prefab validation found " + errors + " error(s).");
    }

    private static int ValidateCharacters()
    {
        int errors = 0;
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { CharactersRoot });
        if (guids.Length == 0)
            return Error(CharactersRoot, "no generated character prefabs found; run Build character animations and prefabs first");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            bool enemy = prefab.name.EndsWith("_Patrol");
            errors += Require(prefab, path, prefab.GetComponent<Rigidbody2D>(), "Rigidbody2D");
            Collider2D collider = prefab.GetComponent<Collider2D>();
            errors += Require(prefab, path, collider, "Collider2D");
            if (enemy && collider != null && collider.isTrigger) errors += Error(path, "enemy Collider2D must be solid");
            errors += Require(prefab, path, prefab.GetComponent<Animator>(), "Animator");
            errors += Require(prefab, path, prefab.GetComponent<Health>(), "Health");
            if (enemy)
            {
                errors += Require(prefab, path, prefab.GetComponent<PatrolEnemy2D>(), "PatrolEnemy2D");
                Transform trigger = prefab.transform.Find("DamageTrigger");
                if (trigger == null || trigger.GetComponent<Collider2D>() == null || !trigger.GetComponent<Collider2D>().isTrigger ||
                    trigger.GetComponent<DamageOnTouch>() == null)
                    errors += Error(path, "enemy requires child DamageTrigger with trigger Collider2D and DamageOnTouch");
            }
            else
            {
                errors += Require(prefab, path, prefab.GetComponent<CharacterMotor2D>(), "CharacterMotor2D");
                errors += Require(prefab, path, prefab.GetComponent<PlayerActor2D>(), "PlayerActor2D");
                errors += Require(prefab, path, prefab.GetComponent<PlayerAttack2D>(), "PlayerAttack2D");
                errors += Require(prefab, path, prefab.GetComponent<PlayerRespawn2D>(), "PlayerRespawn2D");
                errors += Require(prefab, path, prefab.GetComponent<WeaponInventory2D>(), "WeaponInventory2D");
                errors += Require(prefab, path, prefab.GetComponent<WeaponVisualPresenter2D>(), "WeaponVisualPresenter2D");
                PlayerAttack2D attack = prefab.GetComponent<PlayerAttack2D>();
                if (attack != null && !attack.HasValidConfiguration)
                    errors += Error(path, "PlayerAttack2D has an invalid damage layer mask or attack radius");
            }
        }
        return errors;
    }

    private static int ValidateGround()
    {
        int errors = 0;
        int groundLayer = LayerMask.NameToLayer("Ground");
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { EnvironmentRoot });
        if (guids.Length == 0)
            return Error(EnvironmentRoot, "no generated physical ground prefabs found; run Build physical ground prefabs first");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            BoxCollider2D collider = prefab.GetComponent<BoxCollider2D>();
            errors += Require(prefab, path, collider, "BoxCollider2D");
            if (collider != null && collider.isTrigger) errors += Error(path, "ground BoxCollider2D must be solid");
            errors += Require(prefab, path, prefab.GetComponent<GroundModule2D>(), "GroundModule2D");
            if (groundLayer < 0 || prefab.layer != groundLayer) errors += Error(path, "ground prefab root must use the Ground layer");
        }
        return errors;
    }

    private static int Require(GameObject prefab, string path, Object component, string componentName)
    {
        return component == null ? Error(path, prefab.name + " is missing " + componentName) : 0;
    }

    private static int Error(string path, string message)
    {
        Debug.LogError("Generated prefab validation: " + message + " (" + path + ")");
        return 1;
    }
}
#endif
