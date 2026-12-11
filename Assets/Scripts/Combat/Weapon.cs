using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    [SerializeField]
    private Rigidbody bulletPrefab;

    [SerializeField]
    private Transform firePoint;

    [SerializeField]
    private Camera aimCamera;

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

    private int enemyLayer;
    private int aimRayMask;

    private void Awake()
    {
        enemyLayer = LayerMask.NameToLayer("Enemy");
        aimRayMask = LayerMask.GetMask("Enemy", "Environment", "Default");
    }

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
        if (TryGetAimPoint(out Vector3 aimPoint))
        {
            Vector3 direction = aimPoint - firePoint.position;
            if (direction.sqrMagnitude > 0.000001f)
            {
                return direction.normalized;
            }
        }

        return firePoint.forward;
    }

    internal bool TryGetAimPoint(out Vector3 aimPoint)
    {
        Camera camera = aimCamera != null ? aimCamera : Camera.main;
        Mouse mouse = Mouse.current;
        aimPoint = default;
        if (camera == null || mouse == null || firePoint == null)
        {
            return false;
        }

        Ray ray = camera.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, aimRayMask, QueryTriggerInteraction.Ignore) &&
            hit.collider.gameObject.layer == enemyLayer)
        {
            aimPoint = hit.point;
            return true;
        }

        Plane aimPlane = new Plane(Vector3.up, firePoint.position);
        if (!aimPlane.Raycast(ray, out float distance))
        {
            return false;
        }

        aimPoint = ray.GetPoint(distance);
        return true;
    }
}
