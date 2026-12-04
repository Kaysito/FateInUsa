using TMPro;
using UnityEngine;

/// <summary>Event-driven evidence objective label presenter.</summary>
public sealed class ObjectiveHudPresenter : MonoBehaviour
{
    [SerializeField] private ObjectiveTracker objectiveTracker;
    [SerializeField] private TMP_Text label;
    [SerializeField] private string format = "Evidencia: {0}/{1}";

    public void SetObjectiveTracker(ObjectiveTracker value)
    {
        if (objectiveTracker != null) objectiveTracker.ProgressChanged -= Refresh;
        objectiveTracker = value;
        if (objectiveTracker != null) objectiveTracker.ProgressChanged += Refresh;
        Refresh(objectiveTracker);
    }

    public void SetLabel(TMP_Text value) { label = value; Refresh(objectiveTracker); }
    private void OnEnable() { if (objectiveTracker != null) objectiveTracker.ProgressChanged += Refresh; Refresh(objectiveTracker); }
    private void OnDisable() { if (objectiveTracker != null) objectiveTracker.ProgressChanged -= Refresh; }
    private void Refresh(ObjectiveTracker tracker)
    {
        if (label != null) label.text = tracker == null ? string.Empty : string.Format(format, tracker.CurrentProgress, tracker.MaximumProgress);
    }
}
