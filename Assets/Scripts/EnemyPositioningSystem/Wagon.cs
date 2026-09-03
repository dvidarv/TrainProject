using UnityEngine;

public class Wagon : MonoBehaviour
{
    [SerializeField] private VehicleAttackPoint[] vehicleAttackPoints;
    private void Start()
    {
        // Register all EnemyAttackPoints with the GlobalObjectManager
        foreach (var attackPoint in vehicleAttackPoints)
        {
            GlobalObjectManager.Instance.RegisterVehicleAttackPoint(attackPoint);
        }
    }
}
