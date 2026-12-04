using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
public sealed class PatrolEnemy2D : MonoBehaviour
{
    [SerializeField] private Transform leftLimit;
    [SerializeField] private Transform rightLimit;
    [SerializeField, Min(0f)] private float speed = 2f;
    [SerializeField, Min(0f)] private float pauseAtTurn = 0.35f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField, Min(0.01f)] private float groundProbeDistance = 0.08f;
    [SerializeField] private UnityEvent onPatrolDeath;
    private Rigidbody2D body;
    private Animator animator;
    private Collider2D bodyCollider;
    private ContactFilter2D groundFilter;
    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[8];
    private Health health;
    private DamageOnTouch damageOnTouch;
    private Collider2D damageTriggerCollider;
    private bool isDead;
    private int direction = -1;
    private float pauseUntil;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        bodyCollider = GetComponent<Collider2D>();
        health = GetComponent<Health>();
        damageOnTouch = GetComponentInChildren<DamageOnTouch>(true);
        damageTriggerCollider = damageOnTouch != null ? damageOnTouch.GetComponent<Collider2D>() : null;
        body.freezeRotation = true;
        if (groundMask.value == 0) groundMask = LayerMask.GetMask("Ground", "Platforms");
        groundFilter.SetLayerMask(groundMask);
        groundFilter.useTriggers = false;
    }

    private void OnEnable()
    {
        if (health != null) health.Died += HandleDeath;
    }

    private void OnDisable()
    {
        if (health != null) health.Died -= HandleDeath;
    }

    private void Update()
    {
        if (isDead) return;
        animator.SetBool("Grounded", CheckGrounded());
        animator.SetFloat("VerticalSpeed", body.linearVelocity.y);
    }

    private void FixedUpdate()
    {
        if (isDead)
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            return;
        }
        if (Time.time < pauseUntil) { body.linearVelocity = new Vector2(0f, body.linearVelocity.y); animator.SetFloat("Speed", 0f); return; }
        if ((direction < 0 && leftLimit != null && transform.position.x <= leftLimit.position.x) || (direction > 0 && rightLimit != null && transform.position.x >= rightLimit.position.x)) { direction *= -1; pauseUntil = Time.time + pauseAtTurn; }
        body.linearVelocity = new Vector2(direction * speed, body.linearVelocity.y);
        animator.SetFloat("Speed", speed);
        Vector3 scale = transform.localScale; scale.x = Mathf.Abs(scale.x) * direction; transform.localScale = scale;
    }

    private bool CheckGrounded()
    {
        if (bodyCollider == null || groundMask.value == 0) return false;
        int count = bodyCollider.Cast(Vector2.down, groundFilter, groundHits, groundProbeDistance);
        for (int i = 0; i < count; i++)
            if (groundHits[i].collider != null && groundHits[i].normal.y >= 0.65f)
                return true;
        return false;
    }

    private void HandleDeath(Health deadHealth)
    {
        isDead = true;
        if (damageOnTouch != null) damageOnTouch.enabled = false;
        if (damageTriggerCollider != null) damageTriggerCollider.enabled = false;
        body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        onPatrolDeath.Invoke();
    }
}
