using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "ScriptableObjects/Weapon")]
public class Weapon_SO : ScriptableObject
{
    public string weaponName;
    public Sprite weaponSprite;
    public int damage;
    public float rateOfFire;
    public float reloadTime;
    public float bulletSpeed;
    public GameObject bulletPrefab;
}
