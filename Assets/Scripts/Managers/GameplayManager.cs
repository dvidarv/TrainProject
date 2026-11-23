using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance { get; private set; }
    [SerializeField] private EnemySpawner[] enemySpawners;

    [Header("Wave Settings")]
    [SerializeField] private float firstWaveDelay = 5f; // Delay before the first wave starts
    [SerializeField] private float waveInterval = 10f; // Time between waves
    [SerializeField] private int totalWaves = 5; // Total number of waves to spawn
    private int currentWave = 0; // Track the current wave number

    public UnityEvent OnLevelCompleted;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    private void Start()
    {
        StartCoroutine(SpawnWavesCoroutine(firstWaveDelay));
    }
    private void SpawnWave()
    {
        foreach (var spawner in enemySpawners)
        {
            spawner.SpawnEnemies();
        }
        currentWave++;
    }
    private IEnumerator SpawnWavesCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (currentWave < totalWaves)
        {
            SpawnWave();
        }
        else
        {
            Debug.Log("All waves completed!");
            OnLevelCompleted.Invoke();
        }
    }
    public void SpawnNextWave()
    {
        StartCoroutine(SpawnWavesCoroutine(waveInterval));
    }
}
