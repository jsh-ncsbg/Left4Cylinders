using UnityEngine;

public class Projectile : MonoBehaviour
{
    private const float BloodSurfaceOffset = 0.05f;

    [SerializeField]
    private float lifetime = 3.0f;

    [SerializeField]
    private BloodImpact bloodImpactPrefab;

    private float damage;

    public void Initialize(float damage)
    {
        this.damage = damage;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.GetComponentInParent<Health>() is Health health)
        {
            if (bloodImpactPrefab != null &&
                health.gameObject.layer == LayerMask.NameToLayer("Enemy") &&
                collision.contactCount > 0)
            {
                ContactPoint contact = collision.GetContact(0);
                BloodImpact impact = Instantiate(
                    bloodImpactPrefab,
                    contact.point + contact.normal * BloodSurfaceOffset,
                    Quaternion.LookRotation(contact.normal)
                );
                impact.Follow(collision.collider.transform);
            }

            health.TakeDamage(damage);
        }

        Debug.Log($"Bullet hit: {collision.gameObject.name}");
        Destroy(gameObject);
    }
}
