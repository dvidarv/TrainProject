using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Rail : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();
            damageable?.TryTakeDamage(500);
        }
    }
}
