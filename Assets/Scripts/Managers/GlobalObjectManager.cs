using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GlobalObjectManager : MonoBehaviour
{
    public static GlobalObjectManager Instance { get; private set; }

    private List<Base_EnemyBehavior> _enemies = new List<Base_EnemyBehavior>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void RegisterEnemy(Base_EnemyBehavior enemy)
    {
        if (!_enemies.Contains(enemy))
        {
            _enemies.Add(enemy);
        }
    }
    public void UnregisterEnemy(Base_EnemyBehavior enemy)
    {
        if (_enemies.Contains(enemy))
        {
            _enemies.Remove(enemy);
            if (RemainingEnemies() == 0)
            {
                GameplayManager.Instance.SpawnNextWave();
            }
        }
    }
    private int RemainingEnemies()
    {
        return _enemies.Count;
    }
}
