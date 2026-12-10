using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField]
    private Rigidbody bulletPrefab;

    [SerializeField]
    private Transform firePoint;

    [SerializeField]
    private float bulletSpeed = 20.0f;

    [SerializeField]
    private bool isAutomatic = false;

    [SerializeField]
    private float fireRate = 4.0f;

    private float nextFireTime;

    public bool IsAutomatic => isAutomatic;

    [SerializeField]
    private float damage = 25f;

    [SerializeField]
    private MuzzleFlash muzzleFlash;

    public void Fire()
    {
        if (Time.time < nextFireTime)
        {
            return;
        }

        nextFireTime = Time.time + 1f / fireRate;

        Rigidbody bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation
        );

        // trigger muzzle flash
        muzzleFlash?.Flash();

        bullet.GetComponent<Projectile>().Initialize(damage);

        bullet.linearVelocity = firePoint.forward * bulletSpeed;
    }
}
