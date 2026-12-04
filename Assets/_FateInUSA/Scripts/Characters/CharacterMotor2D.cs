using UnityEngine;

/// <summary>
/// Base controller for every playable character. It owns movement, jumping,
/// grounding and the animator parameters: Speed, VerticalSpeed and Grounded.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
[RequireComponent(typeof(PlayerActor2D))]
public class CharacterMotor2D : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 5.5f;
    [SerializeField, Min(0f)] private float jumpImpulse = 11.5f;
    [SerializeField, Range(0f, 1f)] private float airControl = 0.8f;
    [SerializeField, Min(0f)] private float groundAcceleration = 55f;
    [SerializeField, Min(0f)] private float groundDeceleration = 70f;
    [SerializeField, Min(0f)] private float airAcceleration = 32f;

    [Header("Jump feel")]
    [SerializeField, Min(0f)] private float coyoteTime = 0.1f;
    [SerializeField, Min(0f)] private float jumpBufferTime = 0.12f;
    [SerializeField, Range(0.1f, 1f)] private float jumpReleaseMultiplier = 0.55f;

    [Header("Ground detection")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField, Min(0.01f)] private float groundProbeDistance = 0.08f;
    [SerializeField, Range(0f, 1f)] private float minimumGroundNormalY = 0.65f;

    protected Rigidbody2D Body { get; private set; }
    protected Animator Animator { get; private set; }
    private Collider2D bodyCollider;
    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[8];
    private ContactFilter2D groundFilter;
    private float horizontalInput;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool acceptingInput = true;

    public bool IsAcceptingInput => acceptingInput;
    public bool IsGrounded { get; private set; }

    protected virtual void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
        bodyCollider = GetComponent<Collider2D>();
        if (groundMask.value == 0) groundMask = LayerMask.GetMask("Ground", "Platforms");
        groundFilter = new ContactFilter2D();
        groundFilter.SetLayerMask(groundMask);
        groundFilter.useTriggers = false;
    }

    protected virtual void Update()
    {
        if (acceptingInput)
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
            if (Input.GetButtonDown("Jump")) jumpBufferTimer = jumpBufferTime;
            if (Input.GetButtonUp("Jump") && Body.linearVelocity.y > 0f)
                Body.linearVelocity = new Vector2(Body.linearVelocity.x, Body.linearVelocity.y * jumpReleaseMultiplier);
        }
        IsGrounded = CheckGrounded();
        coyoteTimer = IsGrounded ? coyoteTime : Mathf.Max(0f, coyoteTimer - Time.deltaTime);
        jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer - Time.deltaTime);
        Animator.SetFloat("Speed", Mathf.Abs(Body.linearVelocity.x));
        Animator.SetFloat("VerticalSpeed", Body.linearVelocity.y);
        Animator.SetBool("Grounded", IsGrounded);
    }

    protected virtual void FixedUpdate()
    {
        float targetSpeed = horizontalInput * moveSpeed;
        float acceleration = IsGrounded
            ? (Mathf.Abs(horizontalInput) > 0.01f ? groundAcceleration : groundDeceleration)
            : airAcceleration * airControl;
        float x = Mathf.MoveTowards(Body.linearVelocity.x, targetSpeed, acceleration * Time.fixedDeltaTime);
        Body.linearVelocity = new Vector2(x, Body.linearVelocity.y);
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            Body.linearVelocity = new Vector2(Body.linearVelocity.x, jumpImpulse);
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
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
        acceptingInput = enabled;
        if (!enabled) { horizontalInput = 0f; jumpBufferTimer = 0f; }
    }
    public void SetMovementInput(float input) { acceptingInput = false; horizontalInput = Mathf.Clamp(input, -1f, 1f); }
    public void QueueJump() => jumpBufferTimer = jumpBufferTime;

    private bool CheckGrounded()
    {
        if (bodyCollider == null || groundMask.value == 0) return false;
        groundFilter.SetLayerMask(groundMask);
        int count = bodyCollider.Cast(Vector2.down, groundFilter, groundHits, groundProbeDistance);
        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = groundHits[i];
            if (hit.collider != null && !hit.collider.isTrigger && hit.normal.y >= minimumGroundNormalY) return true;
        }
        return false;
    }
}
