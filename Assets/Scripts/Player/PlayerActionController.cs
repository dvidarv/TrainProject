using UnityEngine;
using UnityEngine.Events;

public class PlayerActionController : MonoBehaviour
{
    [SerializeField] private Vector2 boxSize = new Vector2(1.5f, 1f);
    [SerializeField] private Vector2 boxOffset = new Vector2(0f, 0f);
    [SerializeField] private float attackDistance = 1f;
    [SerializeField] private float attackCooldown = 0.5f;
    private float attackTimer = 0f;
    [SerializeField] private int damage = 10;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private const float AIM_DEADZONE = 0.3f;
    [SerializeField] private float downAttackJumpForce = 5f;
    private float aimDirection = 0f;
    private Rigidbody2D _rigidbody2D;
    private PlayerAnimatorController _playerAnimatorController;

    [Header("Attack Visual")]
    [SerializeField] private float visualDuration = 0.1f;
    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _playerAnimatorController = GetComponent<PlayerAnimatorController>();
    }
    private void Start()
    {
        attackTimer = attackCooldown;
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

        Vector2 origin = (Vector2)transform.position + direction * attackDistance + boxOffset;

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
        RaycastHit2D[] hits = Physics2D.BoxCastAll(origin, boxSize, 0f, direction, 0f, enemyLayer);

        foreach (RaycastHit2D hit in hits)
        {
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TryTakeDamage(damage);
                if (direction == Vector2.down)
                    DownAttackJump();
            }
        }

        //ShowAttackBox(origin, direction);
    }
    public void HandleAim(float aimValue)
    {
        aimDirection = aimValue;
    }
    private void DownAttackJump()
    {
        _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, downAttackJumpForce);
    }
    private void ShowAttackBox(Vector2 position, Vector2 direction)
    {
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Quad);

        visual.transform.position = position;

        visual.transform.localScale = new Vector3(
            boxSize.x,
            boxSize.y,
            1f
        );

        if (direction == Vector2.up || direction == Vector2.down)
        {
            visual.transform.Rotate(0f, 0f, 90f);
        }

        Destroy(visual.GetComponent<Collider>());

        Destroy(visual, visualDuration);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(
            transform.position +
            (Vector3)(transform.localScale.x > 0
                ? Vector2.right
                : Vector2.left) * attackDistance + (Vector3)boxOffset,
            boxSize
        );
    }
}
