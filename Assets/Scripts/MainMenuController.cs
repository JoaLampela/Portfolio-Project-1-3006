using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private ScenePathSO _gameplayScene;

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
