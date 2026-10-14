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

        Vector2 direction = (target.transform.position + Vector3.up - projectileSpawnPoint.position).normalized;

        Bullet bullet = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity).GetComponent<Bullet>();

        bullet.InitBullet(projectileDamage, direction, projectileSpeed, playerLayer);

        attackTimer = 0f;
    }

    protected override void OnCombatStateEnter()
    {
        base.OnCombatStateEnter();
        StartCoroutine(JumpToCombatCoroutine());
    }
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
    }
}
