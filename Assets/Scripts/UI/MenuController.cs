using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private GameObject pauseMenu;

    [SerializeField]
    private GameObject gameOverMenu;

    [SerializeField]
    private SettingsMenuController settingsMenu;

    [SerializeField]
    private Button resumeButton;

    void Update()
    {
        bool isPaused = gameManager.State == GameState.Paused;

        if (!isPaused && settingsMenu != null && settingsMenu.IsOpen)
            settingsMenu.gameObject.SetActive(false);

        bool showPauseMenu = isPaused && (settingsMenu == null || !settingsMenu.IsOpen);
        bool selectResume = showPauseMenu && !pauseMenu.activeSelf;
        pauseMenu.SetActive(showPauseMenu);

        if (selectResume && resumeButton != null)
            resumeButton.Select();

        gameOverMenu.SetActive(
            gameManager.State == GameState.GameOver
        );
    }
}
