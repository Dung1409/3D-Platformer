using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeUI : Singleton<HomeUI>
{
    [SerializeField] Button HomeButton;


    void Start()
    {
        HomeButton.onClick.RemoveAllListeners();
        HomeButton.onClick.AddListener(OnclickHomeButton);

        SceneManager.sceneLoaded += OnSceneLoaded;

        OnSceneLoaded(
            SceneManager.GetActiveScene(),
            LoadSceneMode.Single
        );
    }

    void OnclickHomeButton()
    {
        SceneManager.LoadScene(
            Constains.HomeScene,
            LoadSceneMode.Single
        );
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isHomeScene =
            scene.name == Constains.HomeScene;

        HomeButton.gameObject.SetActive(!isHomeScene);
    }
}