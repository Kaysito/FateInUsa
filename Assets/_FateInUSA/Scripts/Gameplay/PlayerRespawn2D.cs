using System.Collections;
using UnityEngine;

/// <summary>Respawns a player after Health death without reloading the current scene.</summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(PlayerActor2D))]
public sealed class PlayerRespawn2D : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private CheckpointRegistry checkpointRegistry;
    [SerializeField] private NarrativeMessageSystem narrativeMessages;
    [SerializeField, Min(0f)] private float respawnDelay = 1.5f;
    [SerializeField] private Vector2 initialRespawnPosition;
    [SerializeField] private bool captureInitialPositionOnAwake = true;
    [TextArea] [SerializeField] private string respawnMessage = "Has caído. Volviendo al último punto seguro…";

    private Rigidbody2D body;
    private bool respawning;
    public void SetNarrativeMessageSystem(NarrativeMessageSystem value) => narrativeMessages = value;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (health == null) health = GetComponent<Health>();
        if (captureInitialPositionOnAwake) initialRespawnPosition = transform.position;
    }

    private void OnEnable() { if (health != null) health.Died += BeginRespawn; }
    private void OnDisable() { if (health != null) health.Died -= BeginRespawn; }

    private void BeginRespawn(Health deadHealth)
    {
        if (!respawning) StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        respawning = true;
        if (narrativeMessages != null) narrativeMessages.ShowMessage(respawnMessage);
        yield return new WaitForSeconds(respawnDelay);

        CheckpointRegistry registry = checkpointRegistry != null ? checkpointRegistry : CheckpointRegistry.Current;
        Vector2 position = registry != null && registry.HasActiveCheckpoint
            ? registry.RespawnPosition
            : initialRespawnPosition;

        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.position = position;
        body.Sleep();
        health.RestoreFullHealth();
        respawning = false;
    }
}
