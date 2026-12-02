using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
//[RequireComponent(typeof(BoxCollider2D))]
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
    [SerializeField] private float jumpSpeed = 10f;
    [SerializeField] private float jumpGravity = 25f;
    [SerializeField] private float jumpCutGravity = 45f;
    [SerializeField] private float fallSpeed = 8f;
    private bool jumpHeld = false;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 0.7f;

    private bool isDashing = false;
    private float dashTimeRemaining = 0f;
    private float dashCooldownRemaining = 0f;
    private float dashDirection = 1f;
    private bool hasUsedAirDash = false;

    [Header("Ground Check Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Vector2 boxSize = new Vector2(1f, 0.1f);
    [SerializeField] private float castDistance = 0.1f;
    private bool IsGrounded;

    [Header("Death Settings")]
    private bool isDead = false;

    [Header("Unity Events")]
    public UnityEvent OnDirectionChanged;

    [Header("Animations")]
    private PlayerAnimatorController _playerAnimatorController;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _playerAnimatorController = GetComponent<PlayerAnimatorController>();

        // We completely control vertical movement ourselves.
        _rigidbody2D.gravityScale = 0f;
    }

    private void Start()
    {
        originalMovementSpeed = movementSpeed;
    }
    private void FixedUpdate()
    {
        if (isDead)
            return;

        UpdateDashCooldown();

        CheckGround();

        if (isDashing)
        {
            HandleDashMovement();
            return;
        }

        HandleVerticalMovement();
        HandleMovement();
    }

    // =========================================================
    // MOVEMENT
    // =========================================================

    public void HandleMovementInput(float input)
    {
        movementInput = input;
        _playerAnimatorController.SetAnimatorBool("IsRunning", Mathf.Abs(movementInput) > movementDeathZone);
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

    // =========================================================
    // JUMP
    // =========================================================

    public void HandleJump()
    {
        if (!IsGrounded)
            return;

        _rigidbody2D.linearVelocity = new Vector2(
            _rigidbody2D.linearVelocity.x,
            jumpSpeed
        );

        jumpHeld = true;
    }

    public void HandleJumpRelease()
    {
        jumpHeld = false;

        if (_rigidbody2D.linearVelocity.y > 0f)
        {
            _rigidbody2D.linearVelocity = new Vector2(
                _rigidbody2D.linearVelocity.x,
                _rigidbody2D.linearVelocity.y * 0.35f
            );
        }
    }


    private void HandleVerticalMovement()
    {
        float velocityY = _rigidbody2D.linearVelocity.y;

        // Grounded
        if (IsGrounded)
        {
            if (velocityY < 0f)
                velocityY = 0f;

            _rigidbody2D.linearVelocity = new Vector2(
                _rigidbody2D.linearVelocity.x,
                velocityY
            );

            return;
        }

        // Rising: gravity slows the jump.
        // Falling: gravity accelerates the descent.
        float gravity = velocityY > 0f && jumpHeld
            ? jumpGravity
            : jumpCutGravity;

        velocityY -= gravity * Time.fixedDeltaTime;

        // Clamp only the maximum falling speed.
        velocityY = Mathf.Max(velocityY, -fallSpeed);

        _rigidbody2D.linearVelocity = new Vector2(
            _rigidbody2D.linearVelocity.x,
            velocityY
        );
    }


    // =========================================================
    // DASH
    // =========================================================

    public void HandleDash()
    {
        if (isDead || isDashing || dashCooldownRemaining > 0f)
            return;

        // Allow unlimited dashes while grounded.
        if (!IsGrounded && hasUsedAirDash)
            return;

        // Consume the air dash only when airborne.
        if (!IsGrounded)
            hasUsedAirDash = true;

        dashDirection = isFacingRight ? 1f : -1f;

        isDashing = true;
        dashTimeRemaining = dashDuration;
        dashCooldownRemaining = dashCooldown;

        _rigidbody2D.linearVelocity = new Vector2(
            dashDirection * dashSpeed,
            0f
        );

        jumpHeld = false;
    }

    private void HandleDashMovement()
    {
        if (!isDashing)
            return;

        dashTimeRemaining -= Time.fixedDeltaTime;

        if (dashTimeRemaining <= 0f)
        {
            isDashing = false;
            return;
        }

        _rigidbody2D.linearVelocity = new Vector2(
            dashDirection * dashSpeed,
            0f
        );
    }

    private void UpdateDashCooldown()
    {
        if (dashCooldownRemaining > 0f)
        {
            dashCooldownRemaining -= Time.fixedDeltaTime;
        }
    }

    public void ResetDash()
    {
        hasUsedAirDash = false;
    }

    // =========================================================
    // STOP MOTION
    // =========================================================

    public void StopMotion()
    {
        HandleMovementInput(0f);
    }

    // =========================================================
    // GROUND CHECK
    // =========================================================

    private void CheckGround()
    {
        IsGrounded = Physics2D.BoxCast(transform.position, boxSize, 0f, -transform.up, castDistance, groundLayer);
        
        if (IsGrounded)
        {
            ResetDash();
        }
        
        _playerAnimatorController.SetAnimatorBool("IsJumping", !IsGrounded);
    }

    // =========================================================
    // DEATH
    // =========================================================

    public void HandleDeath()
    {
        isDead = true;

        _rigidbody2D.linearVelocity = Vector2.zero;

        StopMotion();
    }

    // =========================================================
    // DEBUG
    // =========================================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(transform.position - transform.up * castDistance,boxSize);
    }
}