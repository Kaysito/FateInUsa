using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Reusable player-only 2D interaction activated with E while in its trigger range.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class Interactable2D : MonoBehaviour
{
    [SerializeField, Min(0f)] private float maximumInteractionDistance = 2f;
    [SerializeField] private KeyCode interactionKey = KeyCode.E;
    [SerializeField] private UnityEvent onInteracted;

    private GameObject playerInRange;

    public event Action<GameObject> Interacted;
    public event Action<Interactable2D, bool> PlayerRangeChanged;
    public bool IsPlayerInRange => playerInRange != null;
    public bool CanInteract => playerInRange != null && IsWithinInteractionDistance(playerInRange);

    private void Reset()
    {
        Collider2D trigger = GetComponent<Collider2D>();
        trigger.isTrigger = true;
    }

    private void Update()
    {
        if (playerInRange != null && !IsWithinInteractionDistance(playerInRange))
            SetPlayerInRange(null);
        if (CanInteract && Input.GetKeyDown(interactionKey))
            TryInteract(playerInRange);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject player = PlayerActor2D.GetPlayerGameObject(other);
        if (player != null && IsWithinInteractionDistance(player)) SetPlayerInRange(player);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        GameObject player = PlayerActor2D.GetPlayerGameObject(other);
        if (player != null && player == playerInRange) SetPlayerInRange(null);
    }

    public bool TryInteract(GameObject player)
    {
        if (!PlayerActor2D.IsPlayer(player)) return false;
        if (!IsWithinInteractionDistance(player))
            return false;

        onInteracted.Invoke();
        Interacted?.Invoke(player);
        return true;
    }

    private bool IsWithinInteractionDistance(GameObject player)
    {
        return player != null && (maximumInteractionDistance <= 0f ||
            Vector2.Distance(player.transform.position, transform.position) <= maximumInteractionDistance);
    }

    private void SetPlayerInRange(GameObject player)
    {
        if (playerInRange == player) return;
        playerInRange = player;
        PlayerRangeChanged?.Invoke(this, playerInRange != null && CanInteract);
    }
}
