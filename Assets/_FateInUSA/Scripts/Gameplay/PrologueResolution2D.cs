using UnityEngine;
using UnityEngine.Events;

/// <summary>Completes Carlos' objective flow and hands off in-memory control to Jose without loading a scene.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class PrologueResolution2D : MonoBehaviour
{
    [SerializeField] private ObjectiveTracker objectiveTracker;
    [SerializeField] private NarrativeSequence2D narrativeSequence;
    [SerializeField] private GameSessionState sessionState;
    [SerializeField] private UnityEvent onHandoffToJose;
    private bool activated;

    public bool HasRequiredReferences => objectiveTracker != null && narrativeSequence != null;
    public void SetNarrativeSequence(NarrativeSequence2D value) => narrativeSequence = value;
    public void SetObjectiveTracker(ObjectiveTracker value) => objectiveTracker = value;
    public void SetSessionState(GameSessionState value) => sessionState = value;

    private void Reset() => GetComponent<Collider2D>().isTrigger = true;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !PlayerActor2D.IsPlayer(other) || !objectiveTracker || !objectiveTracker.IsComplete) return;
        activated = true;
        GameSessionState state = sessionState != null ? sessionState : GameSessionState.Current;
        if (state != null) state.SetCarlosEvidenceSecured();
        narrativeSequence.Completed += HandleSequenceCompleted;
        narrativeSequence.StartSequence(other);
    }

    private void HandleSequenceCompleted(NarrativeSequence2D sequence)
    {
        sequence.Completed -= HandleSequenceCompleted;
        GameSessionState state = sessionState != null ? sessionState : GameSessionState.Current;
        if (state != null)
        {
            state.SetCarlosPrologueCompleted();
            state.SetBatonTransferredToJose();
            state.SetActiveProtagonist(ActiveProtagonist.Jose);
        }
        onHandoffToJose.Invoke();
    }
}
