using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsMenuController : MonoBehaviour
{
    [SerializeField]
    private Toggle fullscreenToggle;

    [SerializeField]
    private GameObject parentMenu;

    [SerializeField]
    private Button settingsButton;

    [SerializeField]
    private bool closeOnEscape = true;

    public bool IsOpen => gameObject.activeSelf;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeDisplay()
    {
        ApplyResolution(Screen.fullScreen);
    }

    private void OnEnable()
    {
        if (fullscreenToggle == null)
            return;

        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }

    private void OnDisable()
    {
        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.RemoveListener(SetFullscreen);
    }

    private void Update()
    {
        // Gameplay routes Escape through PauseController to keep the game paused.
        if (closeOnEscape && Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Hide();
        }
    }

    public void Show()
    {
        if (parentMenu != null)
            parentMenu.SetActive(false);

        gameObject.SetActive(true);

        if (fullscreenToggle != null)
            fullscreenToggle.Select();
    }

    public void Hide()
    {
        gameObject.SetActive(false);

        if (parentMenu != null)
            parentMenu.SetActive(true);

        if (settingsButton != null)
            settingsButton.Select();
    }

    public void SetFullscreen(bool enabled)
    {
        ApplyResolution(enabled);
    }

    private static void ApplyResolution(bool fullscreen)
    {
        if (fullscreen)
            Screen.SetResolution(1920, 1080, FullScreenMode.FullScreenWindow);
        else
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
    }
}
