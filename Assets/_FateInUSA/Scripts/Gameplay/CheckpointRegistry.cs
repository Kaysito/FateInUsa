using System;
using UnityEngine;

/// <summary>Keeps the most recently activated checkpoint in memory; no scene reload or disk save.</summary>
public sealed class CheckpointRegistry : MonoBehaviour
{
    [SerializeField] private Checkpoint2D activeCheckpoint;
    public static CheckpointRegistry Current { get; private set; }
    public Checkpoint2D ActiveCheckpoint => activeCheckpoint;
    public bool HasActiveCheckpoint => activeCheckpoint != null;
    public Vector2 RespawnPosition => activeCheckpoint != null ? activeCheckpoint.transform.position : Vector2.zero;
    public event Action<Checkpoint2D> CheckpointUpdated;

    private void Awake() => Current = this;
    private void OnDestroy() { if (Current == this) Current = null; }

    public void ActivateCheckpoint(Checkpoint2D checkpoint)
    {
        if (checkpoint == null) return;
        activeCheckpoint = checkpoint;
        Current = this;
        CheckpointUpdated?.Invoke(activeCheckpoint);
    }
}
