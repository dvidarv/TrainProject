using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Rail : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player entered the rail trigger.");
            IDamageable damageable = collision.GetComponent<IDamageable>();
            damageable?.TryTakeDamage(500);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Debug.Log("Player collided with the rail.");
            IDamageable damageable = collision.collider.GetComponent<IDamageable>();
            damageable?.TryTakeDamage(500);
        }
    }
}
