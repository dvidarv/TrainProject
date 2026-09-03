using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class VehiclePositioningSystem : MonoBehaviour
{
    public static VehiclePositioningSystem Instance { get; private set; }

    private List<Base_Vehicle> vehicles;
    private List<VehicleAttackPoint> vehicleAttackPoints;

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

    public void AssignVehicleToPosition(Base_Vehicle vehicle)
    {
        vehicle.InitVehicle(GetAvailableAttackPointPosition(), VehicleState.Reaching);
    }

    private Vector2 GetAvailableAttackPointPosition()
    {
        vehicleAttackPoints = GlobalObjectManager.Instance.GetRegisteredVehicleAttackPoints();
        foreach (var attackPoint in vehicleAttackPoints)
        {
            if (attackPoint.IsAvailable)
            {
                attackPoint.IsAvailable = false; // Mark the point as occupied
                return attackPoint.transform.position;
            }
        }
        Debug.LogWarning("No available attack points!");
        return Vector2.zero; // Return a default position if none are available
    }
}
