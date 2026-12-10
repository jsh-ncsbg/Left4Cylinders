using UnityEngine;
using UnityEngine.UIElements;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private float lifetime = 3.0f;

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
            health.TakeDamage(damage);
        }

        Debug.Log($"Bullet hit: {collision.gameObject.name}");
        Destroy(gameObject);
    }
}
