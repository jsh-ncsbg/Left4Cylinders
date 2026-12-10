using UnityEngine;

public class MenuController : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private GameObject pauseMenu;

    [SerializeField]
    private GameObject gameOverMenu;

    void Update()
    {
        pauseMenu.SetActive(
            gameManager.State == GameState.Paused
        );

        gameOverMenu.SetActive(
            gameManager.State == GameState.GameOver
        );
    }
}
