using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
[RequireComponent(typeof(PlayerActor2D))]
public sealed class PrologueCharacterController : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField, Min(0f)] private float jumpImpulse = 10f;
    [SerializeField] private LayerMask groundMask = (1 << 6) | (1 << 7);
    [SerializeField, Min(0.01f)] private float groundProbeDistance = 0.08f;

    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[6];
    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private ContactFilter2D groundFilter;
    private float horizontalInput;
    private bool jumpQueued;
    private bool inputEnabled = true;

    public bool InputEnabled => inputEnabled;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        groundFilter = new ContactFilter2D();
        groundFilter.SetLayerMask(groundMask);
        groundFilter.useTriggers = false;
    }

    private void Update()
    {
        if (!inputEnabled) return;
        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetButtonDown("Jump") && IsGrounded()) jumpQueued = true;
    }

    private void FixedUpdate()
    {
        if (!inputEnabled)
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            return;
        }

        body.linearVelocity = new Vector2(horizontalInput * moveSpeed, body.linearVelocity.y);
        if (jumpQueued)
        {
            jumpQueued = false;
            if (IsGrounded()) body.linearVelocity = new Vector2(body.linearVelocity.x, jumpImpulse);
        }

        if (Mathf.Abs(horizontalInput) > 0.01f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(horizontalInput);
            transform.localScale = scale;
        }
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
        horizontalInput = 0f;
        jumpQueued = false;
    }

    public bool IsGrounded()
    {
        if (bodyCollider == null) return false;
        int count = bodyCollider.Cast(Vector2.down, groundFilter, groundHits, groundProbeDistance);
        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = groundHits[i];
            if (hit.collider != null && hit.collider != bodyCollider && !hit.collider.isTrigger && hit.normal.y > 0.6f)
                return true;
        }
        return false;
    }
}
