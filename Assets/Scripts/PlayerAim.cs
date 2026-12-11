using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerAim : MonoBehaviour
{
    [SerializeField] private Weapon weapon;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (weapon == null || !weapon.TryGetAimPoint(out Vector3 aimPoint))
        {
            return;
        }

        Vector3 direction = aimPoint - rb.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.000001f)
        {
            rb.MoveRotation(Quaternion.LookRotation(direction));
        }
    }
}
