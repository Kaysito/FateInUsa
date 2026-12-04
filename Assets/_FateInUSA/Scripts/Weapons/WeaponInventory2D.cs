using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public sealed class WeaponInventory2D : MonoBehaviour
{
    [SerializeField] private WeaponDefinition2D[] knownWeapons = Array.Empty<WeaponDefinition2D>();
    [SerializeField] private UnityEvent onWeaponChanged;
    private readonly HashSet<string> ownedIds = new HashSet<string>(StringComparer.Ordinal);
    public WeaponDefinition2D EquippedWeapon { get; private set; }
    public event Action<WeaponDefinition2D> WeaponChanged;

    public bool EquipById(string weaponId)
    {
        foreach (WeaponDefinition2D weapon in knownWeapons)
            if (weapon != null && weapon.WeaponId == weaponId) return AddAndEquip(weapon);
        return false;
    }
    public bool AddAndEquip(WeaponDefinition2D weapon)
    {
        if (weapon == null || string.IsNullOrWhiteSpace(weapon.WeaponId)) return false;
        ownedIds.Add(weapon.WeaponId);
        EquippedWeapon = weapon;
        onWeaponChanged.Invoke();
        WeaponChanged?.Invoke(weapon);
        return true;
    }
}
