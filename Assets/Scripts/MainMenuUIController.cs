using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuUIController : MonoBehaviour
{
    [SerializeField] private ScenePathSO _gameplayScene;
    private PanelRenderer _panelRenderer;

    private Button _playButton;
    private Button _settingsButton;
    private Button _quitButton;

    private void OnEnable()
    {
        _panelRenderer = GetComponent<PanelRenderer>();
        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root)
    {
        UnsubscribeButtons();

        _playButton = root.Q<Button>("PlayButton");
        _settingsButton = root.Q<Button>("SettingsButton");
        _quitButton = root.Q<Button>("QuitButton");

        _playButton.clicked += Play;
        _settingsButton.clicked += Settings;
        _quitButton.clicked += Quit;
    }

    private void OnDisable()
    {
        _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        UnsubscribeButtons();
    }

    private void UnsubscribeButtons()
    {
        if (_playButton != null)
            _playButton.clicked -= Play;

        if (_settingsButton != null)
            _settingsButton.clicked -= Settings;

        if (_quitButton != null)
            _quitButton.clicked -= Quit;
    }

    public void Play()
    {
        SceneManager.LoadScene(_gameplayScene.Path);
    }

    public void Settings()
    {
        Debug.LogWarning("Not yet implemented...");
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#endif

        Application.Quit();
    }
}
