using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField]
    private Weapon equippedWeapon;

    [SerializeField]
    private InputAction fireAction;

    void OnEnable()
    {
        fireAction.Enable();
    }

    void OnDisable()
    {
        fireAction.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        bool shouldFire = equippedWeapon.IsAutomatic ? fireAction.IsPressed() : fireAction.WasPressedThisFrame();

        if (shouldFire)
        {
            equippedWeapon.Fire();
        }
    }
}
