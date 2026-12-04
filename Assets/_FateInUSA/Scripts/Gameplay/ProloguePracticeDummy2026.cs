using System;
using System.Collections;
using UnityEngine;

/// <summary>Practice target with a fixed base and independently rocking padded upper section.</summary>
public sealed class ProloguePracticeDummy2026 : MonoBehaviour, IDamageable2D
{
    [SerializeField] private Transform swingingPart;
    public event Action Hit;
    public bool IsDead => false;
    private Quaternion neutral;
    private Coroutine recoil;

    public void SetSwingingPart(Transform part) { swingingPart = part; }
    private void Awake() { if (swingingPart) neutral = swingingPart.localRotation; }
    private void OnDisable() { if (swingingPart) swingingPart.localRotation = neutral; }
    public bool TryTakeDamage(DamageInfo damage)
    {
        if (damage.Source == null || !PlayerActor2D.IsPlayer(damage.Source)) return false;
        Hit?.Invoke();
        if (!swingingPart) return true;
        if (recoil != null) StopCoroutine(recoil);
        swingingPart.localRotation = neutral;
        recoil = StartCoroutine(React(damage.Knockback.x));
        return true;
    }
    private IEnumerator React(float direction)
    {
        float sign = Mathf.Abs(direction) > .01f ? Mathf.Sign(direction) : 1f;
        const float duration = .48f;
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float angle = -sign * 14f * Mathf.Sin(t * Mathf.PI * 2f) * (1f-t);
            swingingPart.localRotation = neutral * Quaternion.Euler(0, 0, angle);
            yield return null;
        }
        swingingPart.localRotation = neutral;
        recoil = null;
    }
}
