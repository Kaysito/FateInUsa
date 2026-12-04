using TMPro;
using UnityEngine;

/// <summary>Shows a configurable prompt only while its Interactable2D can be used.</summary>
public sealed class InteractionPromptPresenter : MonoBehaviour
{
    [SerializeField] private Interactable2D interactable;
    [SerializeField] private TMP_Text label;
    [SerializeField] private string promptText = "E — Interactuar";

    public void SetInteractable(Interactable2D value)
    {
        Unsubscribe();
        interactable = value;
        Subscribe();
        Refresh();
    }

    public void SetLabel(TMP_Text value) { label = value; Refresh(); }
    private void OnEnable() { Subscribe(); Refresh(); }
    private void OnDisable() { Unsubscribe(); }
    private void Subscribe()
    {
        if (interactable == null) return;
        interactable.PlayerRangeChanged -= HandleRangeChanged;
        interactable.PlayerRangeChanged += HandleRangeChanged;
    }
    private void Unsubscribe() { if (interactable != null) interactable.PlayerRangeChanged -= HandleRangeChanged; }
    private void HandleRangeChanged(Interactable2D source, bool inRange) => Refresh();
    private void Refresh()
    {
        bool visible = interactable != null && interactable.CanInteract;
        if (label != null) { label.gameObject.SetActive(visible); if (visible) label.text = promptText; }
    }
}
