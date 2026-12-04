using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Primary mouse attack with per-swing target de-duplication.</summary>
public sealed class PlayerAttack2D : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 1;
    [SerializeField, Min(0.01f)] private float attackRadius = 0.8f;
    [SerializeField] private Vector2 attackOffset = new Vector2(0.8f, 0f);
    [SerializeField] private LayerMask damageLayers = ~0;
    [SerializeField, Min(0f)] private float horizontalKnockback = 1f;
    [SerializeField, Min(0f)] private float attackCooldown = 0.25f;
    [SerializeField] private WeaponInventory2D weaponInventory;
    [SerializeField] private UnityEvent onPrimaryAttack;
    [SerializeField] private UnityEvent onSecondaryActionRequested;

    private readonly HashSet<IDamageable2D> hitTargets = new HashSet<IDamageable2D>();
    private float nextAttackTime;
    private Animator attackAnimator;
    private bool hasAttackTrigger;
    private bool hasAirAttackTrigger;

    public bool HasValidConfiguration => attackRadius > 0f && damageLayers.value != 0;
    private void Awake()
    {
        if (weaponInventory == null) weaponInventory = GetComponent<WeaponInventory2D>();
        attackAnimator = GetComponent<Animator>();
        if (attackAnimator != null && attackAnimator.runtimeAnimatorController != null)
            foreach (AnimatorControllerParameter parameter in attackAnimator.parameters)
                if (parameter.type == AnimatorControllerParameterType.Trigger) { if (parameter.name == "Attack") hasAttackTrigger = true; if (parameter.name == "AirAttack") hasAirAttackTrigger = true; }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) TryPrimaryAttack();
        if (Input.GetMouseButtonDown(1)) onSecondaryActionRequested.Invoke();
    }

    public bool TryPrimaryAttack()
    {
        if (Time.time < nextAttackTime || !HasValidConfiguration) return false;
        CharacterMotor2D motor = GetComponent<CharacterMotor2D>();
        bool airborne = motor != null && !motor.IsGrounded;
        if (motor != null && !motor.IsAcceptingInput) return false;
        if (airborne && !hasAirAttackTrigger) return false;
        WeaponDefinition2D weapon = weaponInventory != null ? weaponInventory.EquippedWeapon : null;
        float effectiveCooldown = weapon != null ? weapon.Cooldown : attackCooldown;
        float effectiveRadius = weapon != null ? weapon.Range : attackRadius;
        int effectiveDamage = weapon != null ? weapon.Damage : damage;
        nextAttackTime = Time.time + effectiveCooldown;
        hitTargets.Clear();
        if (attackAnimator != null && attackAnimator.enabled) { if (airborne && hasAirAttackTrigger) attackAnimator.SetTrigger("AirAttack"); else if (!airborne && hasAttackTrigger) attackAnimator.SetTrigger("Attack"); }
        onPrimaryAttack.Invoke();

        float facing = transform.localScale.x < 0f ? -1f : 1f;
        Vector2 origin = (Vector2)transform.position + new Vector2(attackOffset.x * facing, attackOffset.y);
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(origin, effectiveRadius, damageLayers))
        {
            IDamageable2D target = Damageable2D.Find(hit);
            if (target == null || target.IsDead || !hitTargets.Add(target)) continue;
            if (ReferenceEquals(target, Damageable2D.Find(this))) continue;
            target.TryTakeDamage(new DamageInfo(effectiveDamage, new Vector2(facing * horizontalKnockback, 0f), gameObject));
        }
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        float facing = transform.localScale.x < 0f ? -1f : 1f;
        Vector3 origin = transform.position + new Vector3(attackOffset.x * facing, attackOffset.y);
        Gizmos.DrawWireSphere(origin, attackRadius);
    }
}


