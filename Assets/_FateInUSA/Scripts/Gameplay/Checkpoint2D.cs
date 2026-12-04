using UnityEngine;
using UnityEngine.Events;

/// <summary>Player-only trigger intended for future save/checkpoint wiring.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class Checkpoint2D : MonoBehaviour
{
    [SerializeField] private bool activateOnlyOnce = true;
    [SerializeField] private CheckpointRegistry checkpointRegistry;
    [SerializeField] private UnityEvent onPlayerReached;
    private bool activated;

    private void Reset() => GetComponent<Collider2D>().isTrigger = true;
    public bool CanRegister => checkpointRegistry != null || CheckpointRegistry.Current != null;
    public void SetCheckpointRegistry(CheckpointRegistry value) => checkpointRegistry = value;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated && activateOnlyOnce) return;
        if (!PlayerActor2D.IsPlayer(other)) return;
        activated = true;
        CheckpointRegistry registry = checkpointRegistry != null ? checkpointRegistry : CheckpointRegistry.Current;
        if (registry == null)
            Debug.LogWarning("Checkpoint2D activated without a CheckpointRegistry.", this);
        else
            registry.ActivateCheckpoint(this);
        onPlayerReached.Invoke();
    }
}
