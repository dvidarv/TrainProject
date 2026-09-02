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
        if (handPoint == null)
            return;

        float angle;

        if (aimDirection.magnitude > 0.1f)
        {
            angle = Mathf.Atan2(
                aimDirection.y,
                Mathf.Abs(aimDirection.x)
            ) * Mathf.Rad2Deg;

            angle = Mathf.Round(angle / 45f) * 45f;
        }
        else
        {
            // No aim input = neutral/horizontal aim
            angle = 0f;
        }

        handPoint.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
