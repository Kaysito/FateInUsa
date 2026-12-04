#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Static asset readiness report; it never inspects or opens scenes.</summary>
public static class ResourceReadinessReport
{
    public static void LogReport()
    {
        string[] missing =
        {
            Missing("Carlos player", "Assets/_FateInUSA/Generated/Characters/Carlos_Player.prefab"),
            Missing("Jose player", "Assets/_FateInUSA/Generated/Characters/Jose_Player.prefab"),
            Missing("Enemy patrol", "Assets/_FateInUSA/Generated/Characters/Enemigo_Patrol.prefab"),
            Missing("Physical ground", "Assets/_FateInUSA/Generated/Environment/Ground"),
            Missing("Gameplay prefabs", "Assets/_FateInUSA/Generated/Gameplay/Evidence_Interactable.prefab"),
            Missing("Evidence definitions", "Assets/_FateInUSA/Generated/Evidence/CarlosPhone.asset"),
            Missing("Presentation prefabs", "Assets/_FateInUSA/Generated/UI/HealthHud.prefab"),
            Missing("Baton definition", "Assets/_FateInUSA/Generated/Weapons/Baton.asset")
        };

        int missingCount = 0;
        string missingList = string.Empty;
        foreach (string entry in missing)
            if (!string.IsNullOrEmpty(entry)) { missingCount++; missingList += "\n- " + entry; }

        string missingLayers = string.Empty;
        foreach (string layerName in new[] { "Ground", "Platforms", "Player", "Triggers" })
            if (LayerMask.NameToLayer(layerName) < 0) missingLayers += (missingLayers.Length == 0 ? string.Empty : ", ") + layerName;

        Debug.Log(
            "Fate in USA — Resource readiness report" +
            "\nCharacters ready: " + Ready("Assets/_FateInUSA/Generated/Characters/Carlos_Player.prefab", "Assets/_FateInUSA/Generated/Characters/Jose_Player.prefab") +
            "\nEnemies ready: " + Ready("Assets/_FateInUSA/Generated/Characters/Enemigo_Patrol.prefab") +
            "\nPhysical ground ready: " + AssetDatabase.IsValidFolder("Assets/_FateInUSA/Generated/Environment/Ground") +
            "\nGameplay ready: " + Ready("Assets/_FateInUSA/Generated/Gameplay/Evidence_Interactable.prefab", "Assets/_FateInUSA/Generated/Gameplay/Checkpoint.prefab", "Assets/_FateInUSA/Generated/Gameplay/PrologueResolutionTrigger.prefab") +
            "\nEvidence ready: " + Ready("Assets/_FateInUSA/Generated/Evidence/CarlosPhone.asset", "Assets/_FateInUSA/Generated/Evidence/StationCaseFile.asset", "Assets/_FateInUSA/Generated/Evidence/RooftopRecorder.asset") +
            "\nUI ready: " + Ready("Assets/_FateInUSA/Generated/UI/HealthHud.prefab", "Assets/_FateInUSA/Generated/UI/ObjectiveHud.prefab", "Assets/_FateInUSA/Generated/UI/InteractionPrompt.prefab", "Assets/_FateInUSA/Generated/UI/NarrativeMessage.prefab") +
            "\nWeapons ready: " + Ready("Assets/_FateInUSA/Generated/Weapons/Baton.asset", "Assets/_FateInUSA/Generated/Weapons/BaseballBat.asset", "Assets/_FateInUSA/Generated/Weapons/Pistol.asset") +
            "\nMissing layers: " + (missingLayers.Length == 0 ? "none" : missingLayers) +
            "\nMissing resources or prefabs: " + (missingCount == 0 ? "none" : missingList));
    }

    private static string Missing(string label, string path)
    {
        return AssetDatabase.LoadMainAssetAtPath(path) == null && !AssetDatabase.IsValidFolder(path) ? label + " (" + path + ")" : string.Empty;
    }

    private static bool Ready(params string[] paths)
    {
        foreach (string path in paths)
            if (AssetDatabase.LoadMainAssetAtPath(path) == null) return false;
        return true;
    }
}
#endif
