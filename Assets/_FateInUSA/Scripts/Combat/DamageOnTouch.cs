using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider2D))]
public sealed class DamageOnTouch : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 1;
    [SerializeField, Min(0.05f)] private float repeatDelay = 1f;
    private readonly Dictionary<int, float> nextDamageTimes = new Dictionary<int, float>();

    private void OnTriggerEnter2D(Collider2D other) => TryDamage(other);
    private void OnTriggerStay2D(Collider2D other) => TryDamage(other);

    private void TryDamage(Collider2D other)
    {
        if (other.transform.root == transform.root) return;
        IDamageable2D damageable = Damageable2D.Find(other);
        if (damageable == null || damageable.IsDead) return;
        Object damageableObject = damageable as Object;
        if (damageableObject == null) return;
        int healthId = damageableObject.GetInstanceID();
        if (nextDamageTimes.TryGetValue(healthId, out float nextDamageTime) && Time.time < nextDamageTime) return;
        float direction = Mathf.Sign(other.transform.position.x - transform.position.x);
        damageable.TryTakeDamage(new DamageInfo(damage, new Vector2(direction, 0f), gameObject));
        nextDamageTimes[healthId] = Time.time + repeatDelay;
    }
}
