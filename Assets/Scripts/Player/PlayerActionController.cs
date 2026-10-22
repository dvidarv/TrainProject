using UnityEngine;
using UnityEngine.Events;

public class PlayerActionController : MonoBehaviour
{
    [SerializeField] private float attackCooldown = 0.5f;
    private float attackTimer = 0f;
    [SerializeField] private int damage = 10;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private const float AIM_DEADZONE = 0.3f;
    [SerializeField] private float downAttackJumpForce = 5f;
    private float aimDirection = 0f;
    private Rigidbody2D _rigidbody2D;
    private PlayerAnimatorController _playerAnimatorController;
    [SerializeField] private Hitbox[] hitBoxes;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _playerAnimatorController = GetComponent<PlayerAnimatorController>();
    }
    private void Start()
    {
        attackTimer = attackCooldown;
        InitHitboxes();
    }
    private void InitHitboxes()
    {
        foreach (var hitbox in hitBoxes)
        {
            hitbox.SetDamage(damage);
            hitbox.SetDamageableLayer(enemyLayer);
        }
    }
    private void Update()
    {
        attackTimer += Time.deltaTime;
    }

    public void HandleAttack()
    {
        if (attackTimer < attackCooldown)
        {
            return;
        }
        
        attackTimer = 0f;

        Vector2 direction;

        if (aimDirection > AIM_DEADZONE)
        {
            direction = Vector2.up;
        }
        else if (aimDirection < -AIM_DEADZONE)
        {
            direction = Vector2.down;
        }
        else
        {
            direction = transform.localScale.x > 0
                ? Vector2.right
                : Vector2.left;
        }

        if (direction == Vector2.left || direction == Vector2.right || direction == Vector2.zero)
        {
            _playerAnimatorController.SetAnimatorTrigger("Attack");
        }
        else if (direction == Vector2.up)
        {
            _playerAnimatorController.SetAnimatorTrigger("AttackAbove");
        }
        else if (direction == Vector2.down)
        {
            _playerAnimatorController.SetAnimatorTrigger("AttackBelow");
        }

    }
    public void HandleAim(float aimValue)
    {
        aimDirection = aimValue;
    }
    public void DownAttackJump()
    {
        _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, downAttackJumpForce);
    }
}
