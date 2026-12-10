using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField]
    private float maxHealth = 100f;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public bool isDead => CurrentHealth <= 0;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0)
            return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);

        if (isDead)
            Die();
    }

    private void Die()
    {
        Destroy(gameObject);
    }

}
