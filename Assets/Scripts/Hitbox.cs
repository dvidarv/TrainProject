using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BoxCollider2D))]
public class Hitbox : MonoBehaviour
{
    private LayerMask damageableLayer;
    private BoxCollider2D boxCollider;
    private int damage = 1;

    public UnityEvent OnHit;
    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
    }
    private void Start()
    {
        boxCollider.isTrigger = true;
    }
    public void SetDamage(int damage)
    {
        this.damage = damage;
    }
    public void SetDamageableLayer(LayerMask layer)
    {
        damageableLayer = layer;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & damageableLayer) != 0)
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();
            damageable?.TryTakeDamage(damage);
            OnHit?.Invoke();
        }
    }
}
