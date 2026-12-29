using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Single place that loads scenes. Scene names are set in the inspector (no names in code)
/// and must be present in the Build Profiles scene list.
/// </summary>
public class SceneNavigator : MonoBehaviour
{
    [SerializeField] private string mainMenuScene;
    [SerializeField] private string gameScene;

    public void LoadMainMenu()
    {
        Load(mainMenuScene);
    }

    public void LoadGame()
    {
        Load(gameScene);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void Load(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"SceneNavigator: scene '{sceneName}' is empty or missing from the Build Profiles scene list.", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
