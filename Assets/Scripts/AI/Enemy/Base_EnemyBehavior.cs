using System.Collections;
using UnityEngine;

public enum EnemyState
{
    PreCombat,
    Combat,
    Dead
}
[RequireComponent(typeof(Rigidbody2D))]
public class Base_EnemyBehavior : MonoBehaviour
{
    [Header("Enemy State")]
    [SerializeField] protected EnemyState initialState = EnemyState.PreCombat;
    protected EnemyState currentState;

    [Header("Weapon Settings")]
    [SerializeField] protected Transform weaponPoint;
    [SerializeField] protected Weapon weapon;

    [Header("Ground Check Settings")]
    [SerializeField] protected Transform groundCheck1;
    [SerializeField] protected Transform groundCheck2;
    [SerializeField] protected Transform groundCheck3;
    [SerializeField] protected float groundCheckRadius = 0.2f;
    [SerializeField] protected LayerMask groundLayer;
    protected bool IsGrounded;

    [Header("Gravity Settings")]
    [SerializeField] protected float groundedGravityScale = 0f;
    [SerializeField] protected float airGravityScale = 1f;
    [SerializeField] protected float enableGravityDelay = 0.5f;
    protected Rigidbody2D _rigidbody2D;

    [SerializeField] protected float jumpForce = 2f;

    protected virtual void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _rigidbody2D.gravityScale = groundedGravityScale;
        if (weaponPoint != null && weapon != null)
        {
            weapon = Instantiate(weapon, weaponPoint.position, weaponPoint.rotation, weaponPoint);
        }
    }
    protected virtual void Start()
    {
        GlobalObjectManager.Instance.RegisterEnemy(this);
        ChangeState(initialState);
    }

    protected void FireWeapon()
    {
        if (weapon != null)
        {
            weapon.Shoot();
        }
    }

    private void ChangeState(EnemyState state)
    {
        if (currentState != state)
        {
            OnStateExit();
            currentState = state;
            OnStateEnter();
        }
    }


    private void Update()
    {
        switch (currentState)
        {
            case EnemyState.PreCombat:
                HandlePreCombat();
                break;
            case EnemyState.Combat:
                HandleCombat();
                break;
            case EnemyState.Dead:
                HandleDead();
                break;
        }
    }

    // Handle state transitions (ENTER and EXIT)
    private void OnStateEnter()
    {
        switch (currentState)
        {
            case EnemyState.PreCombat:
                OnPreCombatStateEnter();
                break;
            case EnemyState.Combat:
                OnCombatStateEnter();
                break;
            case EnemyState.Dead:
                OnDeadStateEnter();
                break;
        }
    }
    private void OnStateExit()
    {
        switch (currentState)
        {
            case EnemyState.PreCombat:
                OnPreCombatStateExit();
                break;
            case EnemyState.Combat:
                OnCombatStateExit();
                break;
            case EnemyState.Dead:
                OnDeadStateExit();
                break;
        }
    }


    // Handle state-specific behavior (UPDATE)
    protected virtual void HandlePreCombat()
    {
        // Handle pre-combat behavior
    }

    protected virtual void HandleCombat()
    {
        // Handle combat behavior
    }

    protected virtual void HandleDead()
    {
        // Handle dead behavior
    }



    // State transition methods (ENTER and EXIT)
    protected virtual void OnPreCombatStateEnter()
    {
        // Handle entering pre-combat state
    }
    protected virtual void OnPreCombatStateExit()
    {
        // Handle exiting pre-combat state
    }
    protected virtual void OnCombatStateEnter()
    {
        // Handle entering combat state
    }
    protected virtual void OnCombatStateExit()
    {
        // Handle exiting combat state
    }
    protected virtual void OnDeadStateEnter()
    {
        GlobalObjectManager.Instance.UnregisterEnemy(this);
        Destroy(gameObject);
    }
    protected virtual void OnDeadStateExit()
    {
        // Handle exiting dead state
    }

    public void StartCombat()
    {
        ChangeState(EnemyState.Combat);
    }

    protected void AimWeaponAt(Vector2 targetPosition)
    {
        if (weapon != null && weaponPoint != null)
        {
            Vector2 direction = (targetPosition - (Vector2)weaponPoint.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            weaponPoint.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
    protected void CheckGround()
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

        Debug.Log($"IsGrounded: {IsGrounded}");

        if (IsGrounded)
        {
            _rigidbody2D.gravityScale = groundedGravityScale;

            if (_rigidbody2D.linearVelocity.y < 0f)
            {
                _rigidbody2D.linearVelocity = new Vector2(
                    _rigidbody2D.linearVelocity.x,
                    0f
                );
            }
        }
        else
        {
            _rigidbody2D.gravityScale = airGravityScale;
        }
    }

    protected void Jump()
    {
        Debug.Log("Jumping");
        _rigidbody2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
    protected IEnumerator JumpToCombatCoroutine()
    {
        Jump();
        yield return new WaitForSeconds(enableGravityDelay);
        _rigidbody2D.gravityScale = airGravityScale;
    }

    // Debugging
    protected virtual void OnDrawGizmosSelected()
    {

    }
    public virtual void HandleDeath()
    {
        ChangeState(EnemyState.Dead);
    }
}