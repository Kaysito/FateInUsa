using UnityEngine;

public enum WeaponAttackType2D { Melee, Ranged }

[CreateAssetMenu(menuName = "Fate in USA/Weapons/Weapon Definition 2D", fileName = "WeaponDefinition")]
public sealed class WeaponDefinition2D : ScriptableObject
{
    [SerializeField] private string weaponId;
    [SerializeField] private string displayName;
    [TextArea] [SerializeField] private string description;
    [SerializeField] private Sprite sprite;
    [SerializeField, Min(1)] private int damage = 1;
    [SerializeField, Min(0.01f)] private float range = 0.8f;
    [SerializeField, Min(0f)] private float cooldown = 0.25f;
    [SerializeField] private WeaponAttackType2D attackType = WeaponAttackType2D.Melee;
    [SerializeField] private bool lethal;
    public string WeaponId => weaponId;
    public string DisplayName => displayName;
    public string Description => description;
    public Sprite Sprite => sprite;
    public int Damage => damage;
    public float Range => range;
    public float Cooldown => cooldown;
    public WeaponAttackType2D AttackType => attackType;
    public bool IsLethal => lethal;
    public void Configure(string id, string title, string text, Sprite icon, int value, float weaponRange, float weaponCooldown,
        WeaponAttackType2D type = WeaponAttackType2D.Melee, bool canKill = false)
    {
        weaponId = id; displayName = title; description = text; sprite = icon;
        damage = value; range = weaponRange; cooldown = weaponCooldown; attackType = type; lethal = canKill;
    }
}
