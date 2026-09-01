using UnityEngine;

public class HorseShooter : Base_EnemyBehavior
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
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
