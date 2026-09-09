using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerMovementController : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;

    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float movementDeathZone = 0.3f;
    private float originalMovementSpeed;
    private bool isFacingRight = true;
    private float movementInput = 0f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 10f;

    /*[Header("Dash Settings")]
    [SerializeField] private float dashForce = 15f;*/

    [Header("Gravity Settings")]
    [SerializeField] private float groundedGravityScale = 0f;
    [SerializeField] private float airGravityScale = 1f;

    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheck1;
    [SerializeField] private Transform groundCheck2;
    [SerializeField] private Transform groundCheck3;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    private bool IsGrounded;

    [Header("Death Settings")]
    private bool isDead = false;

    [Header("Unity Events")]
    public UnityEvent OnDirectionChanged;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }
    private void Start()
    {
        originalMovementSpeed = movementSpeed;
    }
    private void Update()
    {
        if (isDead) return;

        HandleMovement();
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        CheckGround();
    }
    public void HandleMovementInput(float input)
    {
        movementInput = input;
    }

    public void HandleMovement()
    {
        float movementDirection = 0f;

        if (movementInput > movementDeathZone)
            movementDirection = 1f;
        else if (movementInput < -movementDeathZone)
            movementDirection = -1f;

        _rigidbody2D.linearVelocity = new Vector2(
            movementDirection * movementSpeed,
            _rigidbody2D.linearVelocity.y
        );

        // Only change facing when there is a meaningful input
        if (movementDirection > 0 && !isFacingRight)
        {
            OnDirectionChanged?.Invoke();
            isFacingRight = true;
        }
        else if (movementDirection < 0 && isFacingRight)
        {
            OnDirectionChanged?.Invoke();
            isFacingRight = false;
        }
    }

    public void HandleJump()
    {
        if (IsGrounded)
        {
            _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, jumpForce);
        }
    }

    public void HandleDash()
    {
        
    }
    private void HoldMovement(bool hold)
    {
        if (hold)
        {
            movementSpeed = 0;
        }
        else
        {
            movementSpeed = originalMovementSpeed;
        }
    }
    public void HandleHoldMovement()
    {
        HoldMovement(true);
    }
    public void HandleReleaseMovement()
    {
        HoldMovement(false);
    }
    public void StopMotion()
    {
        HandleMovementInput(0f);
    }
    private void CheckGround()
    {
        IsGrounded = Physics2D.OverlapCircle(
            groundCheck1.position,
            groundCheckRadius,
            groundLayer
        ) || Physics2D.OverlapCircle(
            groundCheck2.position,
            groundCheckRadius,
            groundLayer
        ) || Physics2D.OverlapCircle(
            groundCheck3.position,
            groundCheckRadius,
            groundLayer
        );


        if (IsGrounded)
        {
            _rigidbody2D.gravityScale = groundedGravityScale;

            if (_rigidbody2D.linearVelocity.y <= 0f)
            {
                _rigidbody2D.linearVelocity = new Vector2(
                    _rigidbody2D.linearVelocity.x,
                    0f
                );
            }
        }
        else
        {
            Debug.Log("Player is in the air");
            _rigidbody2D.gravityScale = airGravityScale;
        }
    }
    public void HandleDeath()
    {
        isDead = true;
        _rigidbody2D.gravityScale = groundedGravityScale;
        _rigidbody2D.linearVelocity = Vector2.zero;
        StopMotion();
    }

    // =========================================================
    // DEBUG
    // =========================================================

    private void OnDrawGizmosSelected()
    {
        if (groundCheck1 == null || groundCheck2 == null || groundCheck3 == null)
            return;

        Gizmos.DrawWireSphere(
            groundCheck1.position,
            groundCheckRadius
        );
        Gizmos.DrawWireSphere(
            groundCheck2.position,
            groundCheckRadius
        );
        Gizmos.DrawWireSphere(
            groundCheck3.position,
            groundCheckRadius
        );
    }
}