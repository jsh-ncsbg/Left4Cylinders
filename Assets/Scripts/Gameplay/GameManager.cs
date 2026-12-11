using System.Xml;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Paused,
    GameOver
}

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private Health player;

    [SerializeField]
    private PlayerCombat playerCombat;

    public GameState State { get; private set; }

    private void Awake()
    {
        State = GameState.Playing;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (State == GameState.Playing &&
            (player == null || player.IsDead))
        {
            // transition from playing to game over
            GameOver();
        }
    }

    public void Pause()
    {
        if (State != GameState.Playing)
            return;

        playerCombat.enabled = false;

        State = GameState.Paused;
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (State != GameState.Paused)
            return;

        playerCombat.enabled = true;

        State = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (playerCombat != null)
        {
            playerCombat.enabled = false;
        }

        State = GameState.GameOver;
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        Application.Quit();
    }
}