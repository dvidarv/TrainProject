using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private int spawnAmount = 5;

    [Header("Spawn Area")]
    [SerializeField] private float spawnWidth = 10f;
    [SerializeField] private float spawnHeight = 5f;

    [Header("Spacing")]
    [SerializeField] private float minimumDistance = 1.5f;
    [SerializeField] private int maxAttempts = 20;

    [SerializeField] private LayerMask vehicleLayerMask;

    public void SpawnEnemies()
    {
        for (int i = 0; i < spawnAmount; i++)
        {
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 randomPosition = GetRandomPosition();

            if (IsPositionFree(new Vector2(randomPosition.x, randomPosition.y)))
            {
                GameObject prefab = GetRandomPrefab();
                if (prefab != null)
                {
                    Instantiate(prefab, randomPosition, Quaternion.identity);
                }
                return;
            }
        }
    }

    private Vector3 GetRandomPosition()
    {
        float x = Random.Range(
            -spawnWidth / 2f,
            spawnWidth / 2f
        );

        float y = Random.Range(
            -spawnHeight / 2f,
            spawnHeight / 2f
        );

        float z = y * 0.5f;

        return transform.position + new Vector3(x, y, z);
    }

    private bool IsPositionFree(Vector2 position)
    {
        Collider2D[] vehicles = Physics2D.OverlapCircleAll(
            position,
            minimumDistance, vehicleLayerMask
        );

        foreach (Collider2D enemy in vehicles)
        {
            if (enemy.CompareTag("Vehicle"))
            {
                Debug.Log($"Position {position} is too close to an existing enemy: {enemy.name}");
                return false;
            }
        }

        return true;
    }
    private GameObject GetRandomPrefab()
    {
        if (enemyPrefabs.Length == 0) return null;
        int index = Random.Range(0, enemyPrefabs.Length);
        return enemyPrefabs[index];
    }
    public void SetSpawnWidth(float width)
    {
        spawnWidth = width;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(spawnWidth, spawnHeight, 0f)
        );
    }
}