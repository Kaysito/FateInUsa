using UnityEngine;
using UnityEngine.Events;

public sealed class Health : MonoBehaviour, IDamageable2D
{
    [SerializeField, Min(1)] private int maximumHealth = 3;
    [SerializeField, Min(0f)] private float invulnerabilityDuration = 0.2f;
    [SerializeField, Min(0f)] private float horizontalKnockback = 4f;
    [SerializeField] private UnityEvent onDeath;
    [SerializeField] private UnityEvent<int> onHealthChanged;
    public int Current { get; private set; }
    public int Maximum => maximumHealth;
    public bool IsDead => Current <= 0;
    public bool IsInvulnerable => Time.time < invulnerableUntil;
    public event System.Action<Health> Died;
    public event System.Action<Health> HealthChanged;
    private Rigidbody2D body;
    private float invulnerableUntil;

    private void Awake()
    {
        Current = maximumHealth;
        body = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int amount)
    {
        TryTakeDamage(new DamageInfo(amount, Vector2.zero, null));
    }

    public bool TryTakeDamage(DamageInfo damage)
    {
        if (IsDead || IsInvulnerable || damage.Amount <= 0) return false;
        Vector2 knockback = damage.Knockback;
        if (Mathf.Abs(knockback.x) > 0.01f)
            knockback.x = Mathf.Sign(knockback.x) * horizontalKnockback;
        if (body != null && knockback != Vector2.zero)
            body.AddForce(knockback, ForceMode2D.Impulse);

        Current = Mathf.Max(0, Current - damage.Amount);
        onHealthChanged.Invoke(Current);
        HealthChanged?.Invoke(this);
        if (Current > 0) invulnerableUntil = Time.time + invulnerabilityDuration;
        if (Current == 0)
        {
            onDeath.Invoke();
            Died?.Invoke(this);
        }
        return true;
    }

    public int Heal(int amount)
    {
        if (IsDead || amount <= 0) return 0;
        int previous = Current;
        Current = Mathf.Min(maximumHealth, Current + amount);
        int healed = Current - previous;
        if (healed > 0)
        {
            onHealthChanged.Invoke(Current);
            HealthChanged?.Invoke(this);
        }
        return healed;
    }

    public void RestoreFullHealth()
    {
        Current = maximumHealth;
        invulnerableUntil = 0f;
        onHealthChanged.Invoke(Current);
        HealthChanged?.Invoke(this);
    }
}
