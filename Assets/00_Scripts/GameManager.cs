using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    int levelIndex = 0;
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this.gameObject);
    }
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadNextLevel()
    {
        levelIndex++;
        if (levelIndex >= SceneManager.sceneCountInBuildSettings)
        {
            levelIndex = 0;
        }
        SceneManager.LoadScene(levelIndex);
    }
}
