using UnityEngine;

public class Shooter : Base_EnemyBehavior
{
    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private int projectileDamage = 1;
    [SerializeField] private Transform projectileSpawnPoint;
    protected override void Start()
    {
        base.Start();
        attackTimer = 0f;
    }
    protected override void HandleCombat()
    {
        base.HandleCombat();
        
        CheckGround();

        attackTimer += Time.deltaTime;

        if (target == null)
            CheckForTarget();
        if(target != null)
            CheckIfTargetIsInAttackRange();
    }

    protected override void PerformAttack()
    {
        base.PerformAttack();
    }
    public void Attack()
    {
        Vector2 direction = (target.transform.position + Vector3.up - projectileSpawnPoint.position).normalized;

        Bullet bullet = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity).GetComponent<Bullet>();

        bullet.InitBullet(projectileDamage, direction, projectileSpeed, playerLayer);
    }

    protected override void OnCombatStateEnter()
    {
        base.OnCombatStateEnter();
        if (onCombatStateEnterJumpToCombatDoOnce && !jumpedToCombat)
        {
            StartCoroutine(JumpToCombatCoroutine());
            jumpedToCombat = true;
        }
        else if(!onCombatStateEnterJumpToCombatDoOnce)
        {
            StartCoroutine(JumpToCombatCoroutine());
        }
    }
    protected override void OnAttackingStateEnter()
    {
        base.OnAttackingStateEnter();
        _enemyAnimationController.SetAnimatorTrigger("Attack");
    }
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
    }
}
