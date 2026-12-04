#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Creates campaign evidence definitions only; it never creates scenes.</summary>
public static class EvidenceResourceBuilder
{
    private const string Root = "Assets/_FateInUSA/Generated/Evidence";

    [MenuItem("Fate in USA/Resources/Build evidence resources")]
    public static void BuildEvidenceResources()
    {
        EnsureFolder(Root);
        Create("CarlosPhone", "Assets/_FateInUSA/Art/Prepared/Gameplay/carlos_phone_evidence.png", "carlos_phone_evidence", "Teléfono de Carlos", "Grabación que prueba lo ocurrido en el prólogo.");
        Create("StationCaseFile", "Assets/_FateInUSA/Art/Prepared/Gameplay/station_case_file.png", "station_case_file", "Expediente de la comisaría", "Archivo sellado que conecta al villano con el encubrimiento.");
        Create("RooftopRecorder", "Assets/_FateInUSA/Art/Prepared/Gameplay/rooftop_recorder.png", "rooftop_recorder", "Grabadora del tejado", "Última prueba antes de decidir entre justicia y venganza.");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void Create(string name, string spritePath, string id, string title, string description)
    {
        string path = Root + "/" + name + ".asset";
        if (AssetDatabase.LoadAssetAtPath<EvidenceDefinition2D>(path) != null) return;
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (sprite == null) { Debug.LogError("Evidence sprite missing: " + spritePath); return; }
        EvidenceDefinition2D definition = ScriptableObject.CreateInstance<EvidenceDefinition2D>();
        definition.Configure(id, title, description, sprite);
        AssetDatabase.CreateAsset(definition, path);
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/'); string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
#endif
