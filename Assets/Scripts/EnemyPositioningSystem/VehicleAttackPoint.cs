using UnityEngine;

public class VehicleAttackPoint : MonoBehaviour
{
    private bool isAvailable = true;
    public bool IsAvailable
    {
        get { return isAvailable; }
        set { isAvailable = value; }
    }
}
