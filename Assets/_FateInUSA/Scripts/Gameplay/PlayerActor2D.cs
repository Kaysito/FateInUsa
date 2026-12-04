using UnityEngine;

/// <summary>
/// Marker for an actor controlled by the player. Resolve centralizes compatibility
/// with the project's legacy player controllers without identifying enemies as players.
/// </summary>
[DisallowMultipleComponent]
public sealed class PlayerActor2D : MonoBehaviour
{
    public void SetControlEnabled(bool enabled)
    {
        SetControlEnabled(this, enabled);
    }

    public static void SetControlEnabled(Component source, bool enabled)
    {
        if (source == null) return;
        SetControlEnabled(source.GetComponentInParent<CharacterMotor2D>(),
            source.GetComponentInParent<JosePlatformController>(),
            source.GetComponentInParent<PrologueCharacterController>(), enabled);
    }

    private static void SetControlEnabled(CharacterMotor2D motor, JosePlatformController jose,
        PrologueCharacterController prologue, bool enabled)
    {
        if (motor != null) { motor.SetInputEnabled(enabled); return; }
        if (jose != null) { jose.SetInputEnabled(enabled); return; }
        if (prologue != null) prologue.SetInputEnabled(enabled);
    }

    public static GameObject GetPlayerGameObject(Component source)
    {
        if (source == null) return null;

        PlayerActor2D marker = source.GetComponentInParent<PlayerActor2D>();
        if (marker != null) return marker.gameObject;

        // Existing scenes/prefabs using a legacy controller are recognized without
        // editing them. New instances receive this marker through RequireComponent.
        MonoBehaviour legacyController = source.GetComponentInParent<CharacterMotor2D>();
        if (legacyController == null) legacyController = source.GetComponentInParent<JosePlatformController>();
        if (legacyController == null) legacyController = source.GetComponentInParent<PrologueCharacterController>();
        return legacyController != null ? legacyController.gameObject : null;
    }

    public static bool IsPlayer(Component source)
    {
        if (source == null) return false;
        return GetPlayerGameObject(source) != null;
    }

    public static bool IsPlayer(GameObject source)
    {
        return source != null && GetPlayerGameObject(source.transform) != null;
    }
}
