using UnityEngine;
using UnityEngine.Events;

public class PlayerActionController : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private Transform weaponHolderPoint;
    [SerializeField] private GameObject weaponPrefab;
    private void Start()
    {
        DetectWeapon();
    }
    private void DetectWeapon()
    {
        if (weaponPrefab != null && weaponHolderPoint != null)
        {
            Instantiate(weaponPrefab, weaponHolderPoint.position, weaponHolderPoint.rotation, weaponHolderPoint);
        }
    }
    public void HandleShoot()
    {
        Weapon weapon = weaponHolderPoint.GetComponentInChildren<Weapon>();
        if (weapon != null)
        {
            weapon.Shoot();
        }
    }
}
