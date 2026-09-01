using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Data")]
    public Weapon_SO weaponData;

    [Header("Weapon Properties")]
    private int damage;
    private float reloadTime;
    private float rateOfFire;
    private float bulletSpeed;
    private Sprite weaponSprite;
    [SerializeField] private Transform weaponShootPoint;
    private float shootTimer;

    [Header("Sprite Renderer")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private LayerMask whatIsTarget;

    private void Start()
    {
        if (weaponData != null)
        {
            ChangeWeapon(weaponData);
            shootTimer = rateOfFire; // Initialize shootTimer to allow immediate shooting
        }
    }
    private void Update()
    {
        if (weaponData != null)
        {
            shootTimer += Time.deltaTime;
        }
    }
    private void ChangeWeapon(Weapon_SO weaponData)
    {
        if (weaponData == null)
        {
            return;
        }

        this.weaponData = weaponData;
        damage = weaponData.damage;
        reloadTime = weaponData.reloadTime;
        rateOfFire = weaponData.rateOfFire;
        bulletSpeed = weaponData.bulletSpeed;
        weaponSprite = weaponData.weaponSprite;

        spriteRenderer.sprite = weaponSprite;
    }
    public void Shoot()
    {
        if (weaponData != null) 
        {
            if (weaponData.bulletPrefab != null && weaponShootPoint != null)
            {
                if(shootTimer >= rateOfFire)
                {
                    GameObject bulletInstance = Instantiate(weaponData.bulletPrefab, weaponShootPoint.position, weaponShootPoint.rotation);
                    Bullet bullet = bulletInstance.GetComponent<Bullet>();
                    if (bullet != null)
                    {
                        bullet.InitBullet(damage, weaponShootPoint.right * weaponShootPoint.transform.lossyScale.x, bulletSpeed, whatIsTarget);
                    }
                    shootTimer = 0f;
                }
            }
        }
    }
}
