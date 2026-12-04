using UnityEngine;

/// <summary>Small, stable platformer camera with horizontal look-ahead.</summary>
public class SideCameraFollow : MonoBehaviour
{
    public Transform target;
    [SerializeField] private Vector2 min = new(-2, -1);
    [SerializeField] private Vector2 max = new(52, 4);
    [SerializeField, Min(0f)] private float smooth = 7f;
    [SerializeField, Min(0f)] private float horizontalLookAhead = 1.1f;
    [SerializeField, Min(0f)] private float lookAheadResponsiveness = 10f;
    [SerializeField] private float verticalOffset = 0.9f;

    private Rigidbody2D targetBody;
    private float currentLookAhead;

    private void Awake()
    {
        if (target != null) targetBody = target.GetComponent<Rigidbody2D>();
    }

    private void LateUpdate()
    {
        if (target == null) return;
        if (targetBody == null) targetBody = target.GetComponent<Rigidbody2D>();

        float direction = targetBody != null && Mathf.Abs(targetBody.linearVelocity.x) > 0.05f
            ? Mathf.Sign(targetBody.linearVelocity.x)
            : 0f;
        float desiredLookAhead = direction * horizontalLookAhead;
        currentLookAhead = Mathf.MoveTowards(currentLookAhead, desiredLookAhead, lookAheadResponsiveness * Time.deltaTime);

        Vector3 current = transform.position;
        Vector3 desired = new Vector3(
            Mathf.Clamp(target.position.x + currentLookAhead, min.x, max.x),
            Mathf.Clamp(target.position.y + verticalOffset, min.y, max.y),
            current.z);
        transform.position = Vector3.Lerp(current, desired, 1f - Mathf.Exp(-smooth * Time.deltaTime));
    }
}
