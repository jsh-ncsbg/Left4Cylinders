using UnityEngine;

public class ZombieAttack : MonoBehaviour
{
    [SerializeField]
    private Health target;

    [SerializeField]
    private float damage = 10f;

    [SerializeField]
    private float attackRange = 1.5f;

    [SerializeField]
    private float attackRate = 1.0f;

    private float nextAttackTime;

    void Update()
    {
        if (target == null || target.IsDead)
            return;

        float distance = Vector3.Distance(
            transform.position,
            target.transform.position
        );

        if (distance > attackRange)
            return;

        if (Time.time < nextAttackTime)
            return;

        target.TakeDamage(damage);

        nextAttackTime = Time.time + 1f / attackRate;
    }

    public void SetTarget(Health target)
    {
        this.target = target;
    }
}
