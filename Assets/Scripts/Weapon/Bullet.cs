using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class Bullet : MonoBehaviour
{
    private int damage;
    private Rigidbody2D rb;
    private LayerMask targetLayer;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void InitBullet(int damage, Vector2 direction, float bulletSpeed, LayerMask target)
    {
        this.damage = damage;
        rb.linearVelocity = direction.normalized * bulletSpeed;
        targetLayer = target;

        Destroy(gameObject, 3f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((targetLayer.value & (1 << collision.gameObject.layer)) != 0)
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TryTakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}
