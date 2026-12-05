using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private float jumpImpulse = 11f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.14f;
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField] private float interactionRadius = 1.6f;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private int jumpsUsed;
    private bool doubleJumpAvailable = true;
    private float horizontalInput;
    private bool sprintingInput;
    private static readonly int MoveSpeedParameter = Animator.StringToHash("MoveSpeed");
    private static readonly int VerticalSpeedParameter = Animator.StringToHash("VerticalSpeed");
    private static readonly int GroundedParameter = Animator.StringToHash("Grounded");
    private static readonly int SprintingParameter = Animator.StringToHash("Sprinting");
    private static readonly int PaintingParameter = Animator.StringToHash("Painting");

    public bool HasDoubleJump => doubleJumpAvailable;
    public PaintableObject NearbyObject { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.SetBool(GroundedParameter, true);
        }
        GameRunState.EnsureStarted();
        if (GameRunState.DoubleJumpLost) doubleJumpAvailable = false;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            horizontalInput = 0f;
            sprintingInput = false;
            return;
        }

        float horizontal = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) horizontal -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) horizontal += 1f;
        bool sprinting = horizontal != 0f && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);
        horizontalInput = horizontal;
        sprintingInput = sprinting;
        if (spriteRenderer != null && horizontal != 0f)
            spriteRenderer.flipX = horizontal < 0f;

        bool grounded = IsGrounded();
        if (grounded && body.linearVelocity.y <= 0.05f) jumpsUsed = 0;

        if (keyboard.spaceKey.wasPressedThisFrame && (grounded || jumpsUsed == 1 && doubleJumpAvailable))
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
            body.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
            jumpsUsed++;
        }

        NearbyObject = FindNearbyObject();
        if (animator != null)
        {
            animator.SetFloat(MoveSpeedParameter, Mathf.Abs(horizontal));
            animator.SetFloat(VerticalSpeedParameter, body.linearVelocity.y);
            animator.SetBool(GroundedParameter, grounded);
            animator.SetBool(SprintingParameter, sprinting);
            animator.SetBool(PaintingParameter, NearbyObject != null && NearbyObject.IsPreviewing);
        }
        if (NearbyObject != null)
        {
            if (keyboard.eKey.wasPressedThisFrame) NearbyObject.Interact();
            if (keyboard.qKey.wasPressedThisFrame) NearbyObject.CancelPreview();
        }
    }

    private void FixedUpdate()
    {
        if (body == null) return;
        float speed = moveSpeed * (sprintingInput ? sprintMultiplier : 1f);
        body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);
    }

    private PaintableObject FindNearbyObject()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRadius);
        PaintableObject closest = null;
        float closestDistance = float.MaxValue;
        foreach (Collider2D hit in hits)
        {
            PaintableObject candidate = hit.GetComponent<PaintableObject>();
            if (candidate == null || candidate.IsPainted) continue;
            float distance = (candidate.transform.position - transform.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closest = candidate;
                closestDistance = distance;
            }
        }
        return closest;
    }

    private bool IsGrounded()
    {
        if (groundCheck == null) return false;
        Collider2D[] hits = Physics2D.OverlapCircleAll(groundCheck.position, groundCheckRadius, groundLayers);
        foreach (Collider2D hit in hits)
        {
            if (hit.attachedRigidbody != body && hit.GetComponent<PaintableObject>() == null)
                return true;
        }
        return false;
    }

    public void LoseDoubleJump()
    {
        doubleJumpAvailable = false;
        jumpsUsed = 0;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
