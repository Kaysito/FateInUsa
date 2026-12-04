using TMPro;
using UnityEngine;

/// <summary>Event-driven health label presenter; assign Health and TMP text in the Inspector.</summary>
public sealed class HealthHudPresenter : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private TMP_Text label;
    [SerializeField] private string format = "Vida: {0}/{1}";

    public void SetHealth(Health value)
    {
        if (health != null) health.HealthChanged -= Refresh;
        health = value;
        if (health != null) health.HealthChanged += Refresh;
        Refresh(health);
    }

    public void SetLabel(TMP_Text value) { label = value; Refresh(health); }
    private void OnEnable() { if (health != null) health.HealthChanged += Refresh; Refresh(health); }
    // Health initializes in Awake. A final refresh here keeps the label correct
    // when Fast Enter Play Mode changes lifecycle ordering.
    private void Start() { Refresh(health); }
    private void OnDisable() { if (health != null) health.HealthChanged -= Refresh; }
    private void Refresh(Health value)
    {
        if (label != null) label.text = value == null ? string.Empty : string.Format(format, value.Current, value.Maximum);
    }
}
