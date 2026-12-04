#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>Validates generated presentation prefabs without scene references.</summary>
public static class PresentationPrefabValidator
{
    private const string Root = "Assets/_FateInUSA/Generated/UI";

    [MenuItem("Fate in USA/Resources/Validate presentation prefabs")]
    public static void ValidatePresentationPrefabs()
    {
        int errors = 0;
        errors += Validate("HealthHud", typeof(HealthHudPresenter));
        errors += Validate("ObjectiveHud", typeof(ObjectiveHudPresenter));
        errors += Validate("InteractionPrompt", typeof(InteractionPromptPresenter));
        errors += Validate("NarrativeMessage", typeof(NarrativeMessageSystem));
        if (errors == 0) Debug.Log("Fate in USA: presentation prefab validation passed.");
        else Debug.LogError("Fate in USA: presentation prefab validation found " + errors + " error(s).");
    }

    private static int Validate(string prefabName, System.Type presenter)
    {
        string path = Root + "/" + prefabName + ".prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) return Error(path, "prefab is missing; run Build presentation prefabs first");
        int errors = 0;
        if (prefab.GetComponent<Canvas>() != null) errors += Error(path, "must not contain its own Canvas; the scene provides one shared Canvas");
        if (prefab.GetComponent(presenter) == null) errors += Error(path, "is missing " + presenter.Name);
        if (prefab.GetComponentInChildren<TMP_Text>(true) == null) errors += Error(path, "requires a TextMeshPro TMP_Text label");
        return errors;
    }

    private static int Error(string path, string message)
    {
        Debug.LogError("Presentation prefab validation: " + message + " (" + path + ")");
        return 1;
    }
}
#endif
