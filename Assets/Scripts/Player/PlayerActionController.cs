using UnityEngine;
using UnityEngine.Events;

public class PlayerActionController : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private Transform weaponHolderPoint;
    [SerializeField] private Transform handPoint;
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
    public void HandleAim(Vector2 aimDirection)
    {
        if (handPoint != null && aimDirection != Vector2.zero)
        {
            float angle = Mathf.Atan2(
                aimDirection.y,
                Mathf.Abs(aimDirection.x)
            ) * Mathf.Rad2Deg;

            angle = Mathf.Round(angle / 45f) * 45f;

            handPoint.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
