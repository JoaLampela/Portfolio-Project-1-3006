using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuElement;
    [SerializeField] private GameObject _settingsElement;
    [SerializeField] private Slider _slider;
    [SerializeField] private Toggle _toggle;
    [SerializeField] private ScenePathSO _gameplayScene;

    public void Awake()
    {
        ShowMainMenu();
    }

    public void Play()
    {
        SceneManager.LoadScene(_gameplayScene.Path);
    }

    public void ShowSettings()
    {
        _settingsElement.SetActive(true);
        _mainMenuElement.SetActive(false);
    }

    public void ShowMainMenu()
    {
        _mainMenuElement.SetActive(true);
        _settingsElement.SetActive(false);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#endif

        Application.Quit();
    }
}
