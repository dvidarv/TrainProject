using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Rail : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Enemy"))
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();
            damageable?.TryTakeDamage(500);
            //MakeObjectChild(collision.gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") || collision.collider.CompareTag("Enemy"))
        {
            IDamageable damageable = collision.collider.GetComponent<IDamageable>();
            damageable?.TryTakeDamage(500);
            //MakeObjectChild(collision.collider.gameObject);
        }
    }

    private void MakeObjectChild(GameObject gameObject)
    {
        gameObject.transform.SetParent(transform);
    }
}
