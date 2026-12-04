#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

/// <summary>Non-destructive editor-only resource preparation and validation pipeline.</summary>
public static class FateResourcePipeline
{
    [MenuItem("Fate in USA/Resources/Prepare all resources")]
    public static void PrepareAllResources()
    {
        RunStage("art import settings", FatePreparedArtImporter.PrepareArt);
        RunStage("character resources", CharacterResourceBuilder.BuildCharacters);
        RunStage("physical ground resources", GroundResourceBuilder.BuildPhysicalGroundPrefabs);
        RunStage("gameplay prefabs", GameplayPrefabBuilder.BuildGameplayPrefabs);
        RunStage("evidence resources", EvidenceResourceBuilder.BuildEvidenceResources);
        RunStage("presentation prefabs", PresentationPrefabBuilder.BuildPresentationPrefabs);
        RunStage("weapon resources", WeaponResourceBuilder.BuildWeaponResources);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Fate in USA: all resource preparation stages completed. No scene was modified.");
        ResourceReadinessReport.LogReport();
    }

    [MenuItem("Fate in USA/Resources/Validate all generated resources")]
    public static void ValidateAllGeneratedResources()
    {
        GeneratedResourceValidator.ValidateGeneratedPrefabs();
        GameplayPrefabValidator.ValidateGameplayPrefabs();
        PresentationPrefabValidator.ValidatePresentationPrefabs();
        WeaponResourceValidator.ValidateWeaponResources();
        ValidateRequiredLayers();
        ResourceReadinessReport.LogReport();
    }

    private static void RunStage(string name, Action stage)
    {
        try
        {
            stage.Invoke();
        }
        catch (Exception exception)
        {
            Debug.LogError("Fate resource pipeline stopped during " + name + ": " + exception.Message);
            throw;
        }
    }

    internal static int ValidateRequiredLayers()
    {
        int errors = 0;
        foreach (string layerName in new[] { "Ground", "Platforms", "Player", "Triggers" })
        {
            if (LayerMask.NameToLayer(layerName) >= 0) continue;
            Debug.LogError("Fate resource validation: required layer is missing: " + layerName);
            errors++;
        }
        if (errors == 0) Debug.Log("Fate resource validation: required layers are present.");
        return errors;
    }
}
#endif
