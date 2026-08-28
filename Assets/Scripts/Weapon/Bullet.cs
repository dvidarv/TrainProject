using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class Bullet : MonoBehaviour
{
    private int damage;
    private Rigidbody2D rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void InitBullet(int damage, Vector2 direction, float bulletSpeed)
    {
        this.damage = damage;
        rb.linearVelocity = direction.normalized * bulletSpeed;

        Destroy(gameObject, 3f);
    }
}
