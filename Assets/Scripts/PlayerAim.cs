using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerAim : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    private Rigidbody rb;
    private Vector3 aimPoint;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);

        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            aimPoint = ray.GetPoint(distance);
        }
    }

    void FixedUpdate()
    {
        Vector3 direction = aimPoint - rb.position;
        direction.y = 0f;

        if (direction.magnitude > 0.001f)
        {
            rb.MoveRotation(Quaternion.LookRotation(direction));
        }
    }
}
