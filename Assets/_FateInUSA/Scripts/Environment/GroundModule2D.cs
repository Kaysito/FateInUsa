using UnityEngine;

/// <summary>Marks a visible terrain module as solid ground and keeps its collider on the Ground layer.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class GroundModule2D : MonoBehaviour
{
    private void Reset() => ApplyGroundSettings();
    private void Awake() => ApplyGroundSettings();
    private void ApplyGroundSettings()
    {
        int layer = LayerMask.NameToLayer("Ground");
        if (layer < 0)
        {
            Debug.LogError("GroundModule2D requires a project layer named 'Ground'.", this);
            return;
        }

        gameObject.layer = layer;
        GetComponent<Collider2D>().isTrigger = false;
    }
}
