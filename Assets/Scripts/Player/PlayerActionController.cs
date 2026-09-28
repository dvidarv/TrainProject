using UnityEngine;
using UnityEngine.Events;

public class PlayerActionController : MonoBehaviour
{
    /*[Header("Weapon Settings")]
    [SerializeField] private Transform weaponHolderPoint;
    [SerializeField] private Transform handPoint;
    [SerializeField] private GameObject weaponPrefab;*/

    [SerializeField] private Vector2 boxSize = new Vector2(1.5f, 1f);
    [SerializeField] private Vector2 boxOffset = new Vector2(0f, 0f);
    [SerializeField] private float attackDistance = 1f;
    [SerializeField] private int damage = 10;
    [SerializeField] private LayerMask enemyLayer;
    private void Start()
    {
        //DetectWeapon();
    }
    /*private void DetectWeapon()
    {
        if (weaponPrefab != null && weaponHolderPoint != null)
        {
            Instantiate(weaponPrefab, weaponHolderPoint.position, weaponHolderPoint.rotation, weaponHolderPoint);
        }
    }*/
    public void HandleAttack()
    {
        /*Weapon weapon = weaponHolderPoint.GetComponentInChildren<Weapon>();
        if (weapon != null)
        {
            weapon.Shoot();
        }*/

        Vector2 direction = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
        Vector2 origin = (Vector2)transform.position + direction * attackDistance + boxOffset;

        RaycastHit2D[] hits = Physics2D.BoxCastAll(
            origin,
            boxSize,
            0f,
            direction,
            0f,
            enemyLayer
        );

        foreach (RaycastHit2D hit in hits)
        {
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TryTakeDamage(damage);
            }
        }
    }
    public void HandleAim(Vector2 aimDirection)
    {
        /*if (handPoint == null)
            return;

        float angle;

        if (aimDirection.magnitude > 0.1f)
        {
            angle = Mathf.Atan2(
                aimDirection.y,
                Mathf.Abs(aimDirection.x)
            ) * Mathf.Rad2Deg;

            angle = Mathf.Round(angle / 45f) * 45f;
        }
        else
        {
            // No aim input = neutral/horizontal aim
            angle = 0f;
        }

        handPoint.localRotation = Quaternion.Euler(0f, 0f, angle);
        */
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
