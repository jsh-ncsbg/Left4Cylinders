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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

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

        bullet.linearVelocity = firePoint.forward * bulletSpeed;

        Destroy(bullet.gameObject, 3.0f);
    }
}
