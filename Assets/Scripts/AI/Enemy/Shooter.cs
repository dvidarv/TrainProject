using UnityEngine;

public class Shooter : Base_EnemyBehavior
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Shooting")]
    private float shootCooldown;

    private float shootTimer;
    protected override void Start()
    {
        base.Start();
        shootCooldown = weapon.weaponData.rateOfFire;
        shootTimer = 0f;
    }
    protected override void HandleCombat()
    {
        base.HandleCombat();
        
        CheckGround();

        shootTimer -= Time.deltaTime;

        Collider2D player = Physics2D.OverlapCircle(
            transform.position,
            detectionRange,
            playerLayer
        );

        if (player != null && shootTimer <= 0f)
        {
            AimWeaponAt(player.transform.position);
            FireWeapon();
            shootTimer = shootCooldown;
        }
    }
    protected override void OnCombatStateEnter()
    {
        base.OnCombatStateEnter();
        StartCoroutine(JumpToCombatCoroutine());
    }
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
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
