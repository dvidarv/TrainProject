using UnityEngine;
using UnityEngine.Events;

public class PlayerActionController : MonoBehaviour
{
    [SerializeField] private Vector2 boxSize = new Vector2(1.5f, 1f);
    [SerializeField] private Vector2 boxOffset = new Vector2(0f, 0f);
    [SerializeField] private float attackDistance = 1f;
    [SerializeField] private int damage = 10;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Attack Visual")]
    [SerializeField] private float visualDuration = 0.1f;
    private void Start()
    {
        
    }
    public void HandleAttack()
    {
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
        ShowAttackBox(origin);
    }
    private void ShowAttackBox(Vector2 position)
    {
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Quad);

        visual.transform.position = position;
        visual.transform.localScale = new Vector3(
            boxSize.x,
            boxSize.y,
            1f
        );

        // Prevent the visual from interfering with gameplay
        Destroy(visual.GetComponent<Collider>());

        Destroy(visual, visualDuration);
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
