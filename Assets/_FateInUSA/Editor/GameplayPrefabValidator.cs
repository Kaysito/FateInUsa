#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Validates generic gameplay prefabs without loading a scene.</summary>
public static class GameplayPrefabValidator
{
    private const string Root = "Assets/_FateInUSA/Generated/Gameplay";

    [MenuItem("Fate in USA/Resources/Validate gameplay prefabs")]
    public static void ValidateGameplayPrefabs()
    {
        int errors = 0;
        errors += Validate("Evidence_Interactable", typeof(EvidencePickup), typeof(Interactable2D));
        errors += Validate("Checkpoint", typeof(Checkpoint2D), typeof(CheckpointRegistry));
        errors += Validate("ZoneExitTrigger", typeof(ZoneExitTrigger2D));
        errors += Validate("PrologueResolutionTrigger", typeof(PrologueResolution2D), typeof(NarrativeSequence2D), typeof(ObjectiveTracker));
        if (errors == 0) Debug.Log("Fate in USA: gameplay prefab validation passed.");
        else Debug.LogError("Fate in USA: gameplay prefab validation found " + errors + " error(s).");
    }

    private static int Validate(string prefabName, params System.Type[] requiredComponents)
    {
        string path = Root + "/" + prefabName + ".prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) return Error(path, "prefab is missing; run Build gameplay prefabs first");

        int errors = 0;
        Collider2D collider = prefab.GetComponent<Collider2D>();
        if (collider == null) errors += Error(path, "requires a Collider2D");
        else if (!collider.isTrigger) errors += Error(path, "Collider2D must be a trigger");
        foreach (System.Type type in requiredComponents)
            if (prefab.GetComponent(type) == null) errors += Error(path, "is missing " + type.Name);
        Checkpoint2D checkpoint = prefab.GetComponent<Checkpoint2D>();
        if (checkpoint != null && !checkpoint.CanRegister)
            errors += Error(path, "Checkpoint2D has no CheckpointRegistry assigned or available");
        PrologueResolution2D resolution = prefab.GetComponent<PrologueResolution2D>();
        if (resolution != null && !resolution.HasRequiredReferences)
            errors += Error(path, "PrologueResolution2D requires ObjectiveTracker and NarrativeSequence2D references");
        ObjectiveTracker tracker = prefab.GetComponent<ObjectiveTracker>();
        if (resolution != null && (tracker == null || tracker.MaximumProgress < 1))
            errors += Error(path, "PrologueResolutionTrigger requires ObjectiveTracker with at least one evidence ID");
        return errors;
    }

    private static int Error(string path, string message)
    {
        Debug.LogError("Gameplay prefab validation: " + message + " (" + path + ")");
        return 1;
    }

}
#endif
