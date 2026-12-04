using System;
using UnityEngine;

public enum ActiveProtagonist { Carlos, Jose }

/// <summary>In-memory narrative session state. It deliberately performs no disk or scene operations.</summary>
public sealed class GameSessionState : MonoBehaviour
{
    public static GameSessionState Current { get; private set; }
    [SerializeField] private ActiveProtagonist activeProtagonist = ActiveProtagonist.Carlos;
    [SerializeField] private bool carlosPrologueCompleted;
    [SerializeField] private bool carlosEvidenceSecured;
    [SerializeField] private bool batonTransferredToJose;

    public ActiveProtagonist ActiveProtagonist => activeProtagonist;
    public bool CarlosPrologueCompleted => carlosPrologueCompleted;
    public bool CarlosEvidenceSecured => carlosEvidenceSecured;
    public bool BatonTransferredToJose => batonTransferredToJose;
    public event Action<GameSessionState> StateChanged;

    private void Awake() => Current = this;
    private void OnDestroy() { if (Current == this) Current = null; }
    public void SetActiveProtagonist(ActiveProtagonist protagonist) { activeProtagonist = protagonist; StateChanged?.Invoke(this); }
    public void SetCarlosEvidenceSecured() { carlosEvidenceSecured = true; StateChanged?.Invoke(this); }
    public void SetCarlosPrologueCompleted() { carlosPrologueCompleted = true; StateChanged?.Invoke(this); }
    public void SetBatonTransferredToJose() { batonTransferredToJose = true; StateChanged?.Invoke(this); }
}
