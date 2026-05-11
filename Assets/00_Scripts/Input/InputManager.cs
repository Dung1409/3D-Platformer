using UnityEngine;
using UnityEngine.SceneManagement;

public class InputManager : Singleton<InputManager>
{
    public IInputProvider InputProvider { get; private set; }

    [SerializeField] private KeyboardInput keyboardInput;
    [SerializeField] private MobileInput mobileInput;

    protected override void Awake()
    {
        base.Awake();
        ChoosePlatform();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void ChoosePlatform()
    {
        bool isMobile = Application.isMobilePlatform;
        keyboardInput.gameObject.SetActive(!isMobile);
        mobileInput.gameObject.SetActive(isMobile);

        InputProvider = isMobile
            ? mobileInput
            : keyboardInput;
        Debug.Log($"Using {(isMobile ? "Mobile" : "Keyboard")} Input");
        InputProvider?.Deactive();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isLevelScene = scene.name.StartsWith("Level");

        if (isLevelScene)
        {
            InputProvider?.Active();
        }
        else
        {
            InputProvider?.Deactive();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}