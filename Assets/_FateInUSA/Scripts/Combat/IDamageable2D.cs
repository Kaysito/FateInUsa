using UnityEngine;

/// <summary>Common damage contract used by attacks and contact hazards.</summary>
public interface IDamageable2D
{
    bool IsDead { get; }
    bool TryTakeDamage(DamageInfo damage);
}

public readonly struct DamageInfo
{
    public readonly int Amount;
    public readonly Vector2 Knockback;
    public readonly GameObject Source;

    public DamageInfo(int amount, Vector2 knockback, GameObject source)
    {
        Amount = amount;
        Knockback = knockback;
        Source = source;
    }
}

public static class Damageable2D
{
    public static IDamageable2D Find(Component source)
    {
        if (source == null) return null;
        MonoBehaviour[] behaviours = source.GetComponentsInParent<MonoBehaviour>();
        foreach (MonoBehaviour behaviour in behaviours)
            if (behaviour is IDamageable2D damageable) return damageable;
        return null;
    }
}
