#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Creates generic gameplay prefabs only under Generated/Gameplay. No scenes are touched.</summary>
public static class GameplayPrefabBuilder
{
    private const string Root = "Assets/_FateInUSA/Generated/Gameplay";

    [MenuItem("Fate in USA/Resources/Build gameplay prefabs")]
    public static void BuildGameplayPrefabs()
    {
        EnsureFolder(Root);
        CreateEvidencePrefab();
        CreateCheckpointPrefab();
        CreateZoneExitPrefab();
        CreatePrologueResolutionPrefab();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Fate in USA: generic gameplay prefabs generated. No scene was modified.");
    }

    private static void CreateEvidencePrefab()
    {
        GameObject root = new GameObject("Evidence_Interactable");
        try
        {
            CircleCollider2D trigger = root.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 1f;
            root.AddComponent<Interactable2D>();
            root.AddComponent<EvidencePickup>();
            SaveIfMissing(root);
        }
        finally { Object.DestroyImmediate(root); }
    }

    private static void CreateCheckpointPrefab()
    {
        GameObject root = new GameObject("Checkpoint");
        try
        {
            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(2f, 2f);
            CheckpointRegistry registry = root.AddComponent<CheckpointRegistry>();
            Checkpoint2D checkpoint = root.AddComponent<Checkpoint2D>();
            checkpoint.SetCheckpointRegistry(registry);
            SaveIfMissing(root);
        }
        finally { Object.DestroyImmediate(root); }
    }

    private static void CreateZoneExitPrefab()
    {
        GameObject root = new GameObject("ZoneExitTrigger");
        try
        {
            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(3f, 3f);
            root.AddComponent<ZoneExitTrigger2D>();
            SaveIfMissing(root);
        }
        finally { Object.DestroyImmediate(root); }
    }

    private static void CreatePrologueResolutionPrefab()
    {
        string prefabPath = Root + "/PrologueResolutionTrigger.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
        {
            UpgradePrologueResolutionPrefab(prefabPath);
            return;
        }

        GameObject root = new GameObject("PrologueResolutionTrigger");
        try
        {
            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(3f, 3f);
            ObjectiveTracker tracker = root.AddComponent<ObjectiveTracker>();
            tracker.ConfigureRequiredEvidenceIdsIfEmpty("carlos_phone_evidence");
            NarrativeSequence2D sequence = root.AddComponent<NarrativeSequence2D>();
            PrologueResolution2D resolution = root.AddComponent<PrologueResolution2D>();
            resolution.SetNarrativeSequence(sequence);
            resolution.SetObjectiveTracker(tracker);
            SaveIfMissing(root);
        }
        finally { Object.DestroyImmediate(root); }
    }

    private static void UpgradePrologueResolutionPrefab(string path)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            Collider2D collider = root.GetComponent<Collider2D>();
            if (collider != null) collider.isTrigger = true;

            ObjectiveTracker tracker = root.GetComponent<ObjectiveTracker>();
            if (tracker == null) tracker = root.AddComponent<ObjectiveTracker>();
            tracker.ConfigureRequiredEvidenceIdsIfEmpty("carlos_phone_evidence");

            NarrativeSequence2D sequence = root.GetComponent<NarrativeSequence2D>();
            if (sequence == null) sequence = root.AddComponent<NarrativeSequence2D>();

            PrologueResolution2D resolution = root.GetComponent<PrologueResolution2D>();
            if (resolution == null) resolution = root.AddComponent<PrologueResolution2D>();
            if (!resolution.HasRequiredReferences)
            {
                resolution.SetObjectiveTracker(tracker);
                resolution.SetNarrativeSequence(sequence);
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Debug.Log("Fate in USA: safely upgraded PrologueResolutionTrigger prefab.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void SaveIfMissing(GameObject root)
    {
        string path = Root + "/" + root.name + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
        {
            Debug.Log("Fate in USA: preserving existing generated gameplay prefab: " + path);
            return;
        }
        PrefabUtility.SaveAsPrefabAsset(root, path);
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
#endif
