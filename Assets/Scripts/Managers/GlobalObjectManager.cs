using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GlobalObjectManager : MonoBehaviour
{
    public static GlobalObjectManager Instance { get; private set; }

    private List<Base_Vehicle> registeredVehicles = new List<Base_Vehicle>();
    private List<Base_EnemyBehavior> registeredEnemies = new List<Base_EnemyBehavior>();
    private List<VehicleAttackPoint> registeredEnemyAttackPoints = new List<VehicleAttackPoint>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Add methods to register and unregister VEHICLES
    public void RegisterVehicle(Base_Vehicle vehicle)
    {
        registeredVehicles.Add(vehicle);
    }
    public void UnregisterVehicle(Base_Vehicle vehicle)
    {
        registeredVehicles.Remove(vehicle);
    }
    public List<Base_Vehicle> GetRegisteredVehicles()
    {
        return registeredVehicles;
    }

    // Add methods to register and unregister ENEMIES
    public void RegisterEnemy(Base_EnemyBehavior enemy)
    {
        registeredEnemies.Add(enemy);
    }
    public void UnregisterEnemy(Base_EnemyBehavior enemy)
    {
        registeredEnemies.Remove(enemy);
    }
    public List<Base_EnemyBehavior> GetRegisteredEnemies()
    {
        return registeredEnemies;
    }

    // Add methods to register and unregister ENEMY ATTACK POINTS
    public void RegisterVehicleAttackPoint(VehicleAttackPoint attackPoint)
    {
        registeredEnemyAttackPoints.Add(attackPoint);
    }
    public void UnregisterVehicleAttackPoint(VehicleAttackPoint attackPoint)
    {
        registeredEnemyAttackPoints.Remove(attackPoint);
    }
    public List<VehicleAttackPoint> GetRegisteredVehicleAttackPoints()
    {
        return registeredEnemyAttackPoints;
    }
}
