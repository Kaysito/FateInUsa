using UnityEngine;
using UnityEngine.Events;

/// <summary>Player-only trigger for future zone completion, transitions or cinematics.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class ZoneExitTrigger2D : MonoBehaviour
{
    [SerializeField] private bool activateOnlyOnce = true;
    [SerializeField] private UnityEvent onPlayerExitedZone;
    private bool activated;

    private void Reset() => GetComponent<Collider2D>().isTrigger = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated && activateOnlyOnce) return;
        if (!PlayerActor2D.IsPlayer(other)) return;
        activated = true;
        onPlayerExitedZone.Invoke();
    }
}
