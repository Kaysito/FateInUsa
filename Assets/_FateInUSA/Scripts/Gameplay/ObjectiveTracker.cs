using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Tracks a configured set of evidence IDs and signals when all are collected.</summary>
public sealed class ObjectiveTracker : MonoBehaviour
{
    [SerializeField] private string[] requiredEvidenceIds = Array.Empty<string>();
    [SerializeField] private UnityEvent onAllObjectivesCompleted;

    private readonly HashSet<string> collectedEvidenceIds = new HashSet<string>(StringComparer.Ordinal);
    private bool completionInvoked;

    public int CurrentProgress => collectedEvidenceIds.Count;
    public int MaximumProgress => requiredEvidenceIds.Length;
    public bool IsComplete => MaximumProgress > 0 && CurrentProgress >= MaximumProgress;
    public event Action<ObjectiveTracker> ProgressChanged;
    public event Action<ObjectiveTracker> ObjectivesCompleted;

    public void ConfigureRequiredEvidenceIdsIfEmpty(params string[] evidenceIds)
    {
        if (requiredEvidenceIds.Length != 0 || evidenceIds == null || evidenceIds.Length == 0) return;
        requiredEvidenceIds = evidenceIds;
    }

    public bool RegisterEvidence(string evidenceId)
    {
        if (string.IsNullOrWhiteSpace(evidenceId))
        {
            Debug.LogError("ObjectiveTracker cannot register an empty evidence ID.", this);
            return false;
        }
        if (Array.IndexOf(requiredEvidenceIds, evidenceId) < 0)
        {
            Debug.LogWarning("Evidence ID is not required by this ObjectiveTracker: " + evidenceId, this);
            return false;
        }
        if (!collectedEvidenceIds.Add(evidenceId)) return false;
        ProgressChanged?.Invoke(this);

        if (IsComplete && !completionInvoked)
        {
            completionInvoked = true;
            onAllObjectivesCompleted.Invoke();
            ObjectivesCompleted?.Invoke(this);
        }
        return true;
    }
}
