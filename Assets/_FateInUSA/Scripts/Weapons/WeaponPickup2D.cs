using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Interactable2D))]
public sealed class WeaponPickup2D : MonoBehaviour
{
    [SerializeField] private WeaponDefinition2D weapon;
    [SerializeField] private UnityEvent onWeaponCollected;
    private bool collected;
    public WeaponDefinition2D Weapon => weapon;
    public bool IsCollected => collected;
    public void SetWeapon(WeaponDefinition2D value) => weapon = value;
    private void Awake() => GetComponent<Interactable2D>().Interacted += Collect;
    private void OnDestroy() { Interactable2D interactable = GetComponent<Interactable2D>(); if (interactable != null) interactable.Interacted -= Collect; }
    private void Collect(GameObject player)
    {
        if (collected || weapon == null || !PlayerActor2D.IsPlayer(player)) return;
        WeaponInventory2D inventory = player.GetComponent<WeaponInventory2D>();
        if (inventory == null || !inventory.AddAndEquip(weapon)) return;
        collected = true;
        onWeaponCollected.Invoke();
        gameObject.SetActive(false);
    }
}
