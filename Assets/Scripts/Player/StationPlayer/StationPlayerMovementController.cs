using UnityEngine;
using UnityEngine.Events;

public class StationPlayerMovementController : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;

    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float movementDeathZone = 0.3f;
    private bool isFacingRight = true;
    private Vector2 movementInput = Vector2.zero;

    [Header("Unity Events")]
    public UnityEvent OnDirectionChanged;

    [Header("Animations")]
    private PlayerAnimatorController _playerAnimatorController;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _playerAnimatorController = GetComponent<PlayerAnimatorController>();
    }
    private void FixedUpdate()
    {
        HandleMovement();
    }

    // =========================================================
    // MOVEMENT
    // =========================================================

    public void HandleMovementInput(Vector2 input)
    {
        movementInput = input;

        bool isMoving = movementInput.magnitude > movementDeathZone;

        _playerAnimatorController.SetAnimatorBool("IsRunning", isMoving);
    }

    public void HandleMovement()
    {
        Vector2 movementDirection = Vector2.zero;

        if (movementInput.magnitude > movementDeathZone)
        {
            movementDirection = movementInput.normalized;
        }

        _rigidbody2D.linearVelocity = movementDirection * movementSpeed;

        // Only change facing direction when moving horizontally
        if (movementDirection.x > 0 && !isFacingRight)
        {
            OnDirectionChanged?.Invoke();
            isFacingRight = true;
        }
        else if (movementDirection.x < 0 && isFacingRight)
        {
            OnDirectionChanged?.Invoke();
            isFacingRight = false;
        }
    }

    // =========================================================
    // STOP MOTION
    // =========================================================

    public void StopMotion()
    {
        HandleMovementInput(Vector2.zero);
    }
}
