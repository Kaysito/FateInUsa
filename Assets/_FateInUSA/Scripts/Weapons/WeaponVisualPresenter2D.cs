using UnityEngine;

public sealed class WeaponVisualPresenter2D : MonoBehaviour
{
    [SerializeField] private WeaponInventory2D inventory;
    [SerializeField] private SpriteRenderer weaponRenderer;
    public void SetWeaponRenderer(SpriteRenderer value) { weaponRenderer = value; Refresh(inventory != null ? inventory.EquippedWeapon : null); }
    private void Awake() { if (inventory == null) inventory = GetComponent<WeaponInventory2D>(); }
    private void OnEnable() { if (inventory != null) inventory.WeaponChanged += Refresh; Refresh(inventory != null ? inventory.EquippedWeapon : null); }
    private void OnDisable() { if (inventory != null) inventory.WeaponChanged -= Refresh; }
    private void LateUpdate()
    {
        if (weaponRenderer == null) return;
        Vector3 scale = weaponRenderer.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (transform.localScale.x < 0f ? -1f : 1f);
        weaponRenderer.transform.localScale = scale;
    }
    private void Refresh(WeaponDefinition2D weapon)
    {
        if (weaponRenderer == null) return;
        weaponRenderer.sprite = weapon != null ? weapon.Sprite : null;
        weaponRenderer.enabled = weapon != null && weapon.Sprite != null;
    }
}
