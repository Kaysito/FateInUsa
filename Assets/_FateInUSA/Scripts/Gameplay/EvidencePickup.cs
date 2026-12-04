using UnityEngine;

/// <summary>One-time evidence collected through an Interactable2D.</summary>
[RequireComponent(typeof(Interactable2D))]
public sealed class EvidencePickup : MonoBehaviour
{
    [SerializeField] private string evidenceId = "evidence_id";
    [SerializeField] private string displayName = "Evidence";
    [TextArea(1, 3)] [SerializeField] private string shortDescription;
    [SerializeField] private ObjectiveTracker objectiveTracker;

    private bool collected;

    public string EvidenceId => evidenceId;
    public string DisplayName => displayName;
    public string ShortDescription => shortDescription;
    public bool IsCollected => collected;
    public void Configure(string id, string title, string description, ObjectiveTracker tracker)
    {
        evidenceId = id; displayName = title; shortDescription = description; objectiveTracker = tracker;
    }

    private void Awake() => GetComponent<Interactable2D>().Interacted += Collect;

    private void OnDestroy()
    {
        Interactable2D interactable = GetComponent<Interactable2D>();
        if (interactable != null) interactable.Interacted -= Collect;
    }

    private void Collect(GameObject player)
    {
        if (collected) return;
        if (!PlayerActor2D.IsPlayer(player)) return;
        if (string.IsNullOrWhiteSpace(evidenceId))
        {
            Debug.LogError("EvidencePickup requires a non-empty evidence ID.", this);
            return;
        }

        collected = true;
        if (objectiveTracker == null)
            Debug.LogWarning("Evidence collected without an ObjectiveTracker: " + evidenceId, this);
        else
            objectiveTracker.RegisterEvidence(evidenceId);

        gameObject.SetActive(false);
    }
}
