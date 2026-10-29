using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public enum EnemyState
{
    Approaching,
    Combat,
    Attacking,
    Dead
}
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(ObjectFlip))]
[RequireComponent(typeof(EnemyAnimationController))]
public class Base_EnemyBehavior : MonoBehaviour
{
    [Header("Enemy State")]
    protected EnemyState initialState = EnemyState.Approaching;
    protected EnemyState currentState;

    [Header("Player Detection")]
    [SerializeField] protected float detectionRange = 5f;
    [SerializeField] protected LayerMask playerLayer;
    protected GameObject target;

    [Header("Approaching State Settings")]
    [SerializeField] protected Vector3 localTargetPosition;
    protected Vector3 worldTargetPosition;
    [SerializeField] protected float approachMoveSpeed = 2f;

    [Header("Combat State Settings")]
    [SerializeField] protected float combatMoveSpeed = 2f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected float attackCooldown = 2f;
    [SerializeField] protected int attackDamage = 1;
    [SerializeField] protected bool onCombatStateEnterJumpToCombatDoOnce = true;
    protected bool jumpedToCombat = false;
    protected float attackTimer;

    [Header("Attack Settings")]
    [SerializeField] protected Hitbox[] hitBoxes;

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
    [SerializeField] protected float jumpForce = 2f;

    [Header("Collision Settings")]
    protected Collider2D enemyCollider;

    [Header("Animation Settings")]
    protected EnemyAnimationController _enemyAnimationController;

    [Header("Unity Events Settings")]
    public UnityEvent OnEnemyJumpedToCombat;

    protected Rigidbody2D _rigidbody2D;
    protected ObjectFlip _objectFlip;
    protected bool isFacingRight = true;

    protected virtual void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
        _enemyAnimationController = GetComponent<EnemyAnimationController>();
        _rigidbody2D.gravityScale = groundedGravityScale;
        _objectFlip = GetComponent<ObjectFlip>();
    }
    protected virtual void Start()
    {
        worldTargetPosition = transform.position + localTargetPosition;
        GlobalObjectManager.Instance.RegisterEnemy(this);
        InitHitboxes();
        ChangeState(initialState);
    }
    private void InitHitboxes()
    {
        foreach (var hitbox in hitBoxes)
        {
            hitbox.SetDamage(attackDamage);
            hitbox.SetDamageableLayer(playerLayer);
        }
    }

    protected virtual void PerformAttack()
    {
        ChangeState(EnemyState.Attacking);
    }
    public virtual void FinishAttack()
    {
        attackTimer = 0f;
        ChangeState(EnemyState.Combat);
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
            case EnemyState.Approaching:
                HandleApproaching();
                break;
            case EnemyState.Combat:
                HandleCombat();
                break;
            case EnemyState.Attacking:
                HandleAttacking();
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
            case EnemyState.Approaching:
                OnApproachingStateEnter();
                break;
            case EnemyState.Combat:
                OnCombatStateEnter();
                break;
            case EnemyState.Attacking:
                OnAttackingStateEnter();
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
            case EnemyState.Approaching:
                OnApproachingStateExit();
                break;
            case EnemyState.Combat:
                OnCombatStateExit();
                break;
            case EnemyState.Attacking:
                OnAttackingStateExit();
                break;
            case EnemyState.Dead:
                OnDeadStateExit();
                break;
        }
    }


    // Handle state-specific behavior (UPDATE)
    protected virtual void HandleApproaching()
    {
        HandleLookDirection();

        transform.position = Vector3.MoveTowards(transform.position, worldTargetPosition, approachMoveSpeed * Time.deltaTime);
        if (transform.position == worldTargetPosition && currentState == EnemyState.Approaching)
        {
            ChangeState(EnemyState.Combat);
        }
    }

    protected virtual void HandleCombat()
    {
        HandleLookDirection();
    }
    protected virtual void HandleAttacking()
    {
        // Handle attacking behavior
    }

    protected virtual void HandleDead()
    {
        // Handle dead behavior
    }



    // State transition methods (ENTER and EXIT)
    protected virtual void OnApproachingStateEnter()
    {
        // Handle entering pre-combat state
    }
    protected virtual void OnApproachingStateExit()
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
    protected virtual void OnAttackingStateEnter()
    {
        // Handle entering attacking state
    }
    protected virtual void OnAttackingStateExit()
    {
        // Handle exiting attacking state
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

    protected virtual void HandleLookDirection()
    {
        if(target != null)
        {
            if(target.transform.position.x > transform.position.x && !isFacingRight)
            {
                isFacingRight = true;
                _objectFlip.FlipObject();
            }
            else if(target.transform.position.x < transform.position.x && isFacingRight)
            {
                isFacingRight = false;
                _objectFlip.FlipObject();
            }
        }
        else
        {
            if(_rigidbody2D.linearVelocity.x > 0f && !isFacingRight)
            {
                isFacingRight = true;
                _objectFlip.FlipObject();
            }
            else if(_rigidbody2D.linearVelocity.x < 0f && isFacingRight)
            {
                isFacingRight = false;
                _objectFlip.FlipObject();
            }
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
    protected virtual void CheckForTarget()
    {
        Collider2D player = Physics2D.OverlapCircle(
            transform.position,
            detectionRange,
            playerLayer
        );
        if (player != null)
        {
            target = player.gameObject;
        }
    }
    protected virtual void CheckIfTargetIsInAttackRange()
    {
        if (target != null)
        {
            float distanceToTarget = Vector2.Distance(transform.position, target.transform.position);
            if (distanceToTarget > attackRange)
            {
                FollowTarget();
            }
            else
            {
                StopFollowingTarget();
                if (attackTimer >= attackCooldown)
                    PerformAttack();
            }
        }
    }
    protected virtual void FollowTarget()
    {
        if (target != null)
        {
            Vector2 direction = (target.transform.position - transform.position).normalized;
            _rigidbody2D.linearVelocity = new Vector2(direction.x * combatMoveSpeed, _rigidbody2D.linearVelocity.y);
        }
    }
    protected virtual void StopFollowingTarget()
    {
        _rigidbody2D.linearVelocity = new Vector2(0f, _rigidbody2D.linearVelocity.y);
    }

    protected void Jump()
    {
        _rigidbody2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
    protected void ColliderSetToTrigger(bool isTrigger)
    {
        if (enemyCollider != null)
        {
            enemyCollider.isTrigger = isTrigger;
        }
    }
    protected IEnumerator JumpToCombatCoroutine()
    {
        Jump();
        yield return new WaitForSeconds(enableGravityDelay);
        _rigidbody2D.gravityScale = airGravityScale;
        OnEnemyJumpedToCombat?.Invoke();
        yield return new WaitForSeconds(enableGravityDelay * 5);
        ColliderSetToTrigger(false);
    }

    // Debugging
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck1.position, groundCheckRadius);
        Gizmos.DrawWireSphere(groundCheck2.position, groundCheckRadius);
        Gizmos.DrawWireSphere(groundCheck3.position, groundCheckRadius);
    }
    public virtual void HandleDeath()
    {
        ChangeState(EnemyState.Dead);
    }
}