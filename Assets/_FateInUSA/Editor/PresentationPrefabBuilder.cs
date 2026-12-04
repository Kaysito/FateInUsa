#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>Creates reusable presentation prefabs only under Generated/UI.</summary>
public static class PresentationPrefabBuilder
{
    private const string Root = "Assets/_FateInUSA/Generated/UI";

    [MenuItem("Fate in USA/Resources/Build presentation prefabs")]
    public static void BuildPresentationPrefabs()
    {
        EnsureFolder(Root);
        Create<HealthHudPresenter>("HealthHud", "Vida: 3/3");
        Create<ObjectiveHudPresenter>("ObjectiveHud", "Evidencia: 0/0");
        Create<InteractionPromptPresenter>("InteractionPrompt", "E — Interactuar");
        Create<NarrativeMessageSystem>("NarrativeMessage", "Mensaje narrativo");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void Create<T>(string prefabName, string initialText) where T : Component
    {
        string path = Root + "/" + prefabName + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
        {
            UpgradePresentationPrefab(path);
            Debug.Log("Fate in USA: safely upgraded generated UI prefab: " + path);
            return;
        }

        GameObject root = new GameObject(prefabName, typeof(RectTransform));
        try
        {
            root.AddComponent<T>();
            GameObject textObject = new GameObject("Text", typeof(RectTransform));
            textObject.transform.SetParent(root.transform, false);
            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            text.text = initialText;
            text.fontSize = 28f;
            text.alignment = TextAlignmentOptions.Center;
            T presenter = root.GetComponent<T>();
            if (presenter is HealthHudPresenter health) health.SetLabel(text);
            else if (presenter is ObjectiveHudPresenter objective) objective.SetLabel(text);
            else if (presenter is InteractionPromptPresenter prompt) prompt.SetLabel(text);
            else if (presenter is NarrativeMessageSystem narrative) narrative.SetLabel(text);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { Object.DestroyImmediate(root); }
    }

    private static void UpgradePresentationPrefab(string path)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            Canvas canvas = root.GetComponent<Canvas>();
            if (canvas != null) Object.DestroyImmediate(canvas);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            if (rootRect != null)
            {
                rootRect.localScale = Vector3.one;
                rootRect.localRotation = Quaternion.identity;
                rootRect.anchoredPosition3D = Vector3.zero;
            }
            foreach (RectTransform rect in root.GetComponentsInChildren<RectTransform>(true))
                rect.localScale = Vector3.one;
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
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
