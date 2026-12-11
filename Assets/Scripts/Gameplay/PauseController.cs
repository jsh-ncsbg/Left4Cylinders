using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private InputAction pauseAction;

    [SerializeField]
    private ExitConfirmation exitConfirmation;

    [SerializeField]
    private SettingsMenuController settingsMenu;

    void OnEnable()
    {
        pauseAction.Enable();
    }

    void OnDisable()
    {
        pauseAction.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        if (!pauseAction.WasPressedThisFrame())
            return;

        if (exitConfirmation != null && exitConfirmation.gameObject.activeSelf)
        {
            exitConfirmation.Hide();
            return;
        }

        if (settingsMenu != null && settingsMenu.IsOpen)
        {
            settingsMenu.Hide();
            return;
        }

        switch (gameManager.State)
        {
            case GameState.Playing:
                gameManager.Pause();
                Debug.Log("Paused game");
                break;

            case GameState.Paused:
                gameManager.Resume();
                Debug.Log("Game resumed");
                break;
        }
    }
}
