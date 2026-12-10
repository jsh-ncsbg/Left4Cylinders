using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayHUD : MonoBehaviour
{
    [SerializeField]
    private Health player;

    [SerializeField]
    private WaveManager waveManager;

    [SerializeField]
    private Slider healthBar;

    [SerializeField]
    private TMP_Text healthText;

    [SerializeField]
    private TMP_Text waveText;

    void Start()
    {
        healthBar.maxValue = player.MaxHealth;
    }

    void Update()
    {
        float health = player != null ? player.CurrentHealth : 0f;

        // set slider value
        healthBar.value = health;

        // set health amount (xx/xxx)
        healthText.text = $"{health}/{healthBar.maxValue}";

        // set wave number
        waveText.text = $"Wave {waveManager.CurrentWave}";
    }
}
