using UnityEngine;
using UnityEngine.InputSystem;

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

        Vector3 fireDirection = GetFireDirection();

        Rigidbody bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.LookRotation(fireDirection)
        );

        // trigger muzzle flash
        muzzleFlash?.Flash();

        bullet.GetComponent<Projectile>().Initialize(damage);

        bullet.linearVelocity = fireDirection * bulletSpeed;
    }

    private Vector3 GetFireDirection()
    {
        Camera aimCamera = Camera.main;
        Mouse mouse = Mouse.current;

        if (aimCamera == null || mouse == null)
        {
            return firePoint.forward;
        }

        Ray ray = aimCamera.ScreenPointToRay(mouse.position.ReadValue());
        Plane aimPlane = new Plane(Vector3.up, firePoint.position);

        if (aimPlane.Raycast(ray, out float distance))
        {
            Vector3 direction = ray.GetPoint(distance) - firePoint.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.000001f)
            {
                return direction.normalized;
            }
        }

        return firePoint.forward;
    }
}
