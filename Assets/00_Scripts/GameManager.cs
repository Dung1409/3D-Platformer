using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    public int currentLevelId = 1;
    public int lastUnlockedLevelId = 1;
    public Dictionary<int, Level> levels = new Dictionary<int, Level>();
    public LevelProcess currentProcess;
    public EventDispatcher eventDispatcher;
    [SerializeField] private CurrentCharacter currentCharacter;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        levels = LevelSystem.Instance.Levels.ToDictionary(l => l.Id, l => l);
        currentProcess = LevelSystem.Instance.Process;
        lastUnlockedLevelId = currentProcess.current_level;
    }

    public void CompleteLevel()
    {
        int lastLevelId = levels.Keys.Max();
        if (currentLevelId >= lastLevelId)
        {
            return;
        }
        if (currentLevelId + 1 <= lastUnlockedLevelId) return;
        var currentUnlocked = currentProcess.unlocked_levels.FirstOrDefault(l => l.id == currentLevelId);
        if (currentUnlocked != null)
        {
            currentUnlocked.completed = true;
        }
        int nextLevelId = currentLevelId + 1;
        if (!currentProcess.unlocked_levels.Any(l => l.id == nextLevelId) && levels.ContainsKey(nextLevelId))
        {
            var list = currentProcess.unlocked_levels.ToList();
            list.Add(new UnlockedLevel { id = nextLevelId, completed = false });
            currentProcess.unlocked_levels = list.ToArray();
        }
        currentProcess.current_level = nextLevelId;
        LevelProcessStorage.Save(currentProcess);
    }

    public void LoadScene(string sceneName)
    {
        if (SceneManager.GetSceneByName(sceneName) != null)
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene(Constains.HomeScene);
            Debug.LogError($"Scene '{sceneName}' not found in build settings!");
        }
    }

    public void LoadNextLevel()
    {
        int lastLevelId = levels.Keys.Max();
        if (currentLevelId >= lastLevelId)
        {
            Debug.LogWarning("Already at the last level!");
            SceneManager.LoadScene(Constains.HomeScene);
            return;
        }
        currentLevelId++;
        if (levels.TryGetValue(currentLevelId, out Level nextLevel))
        {
            LoadScene(nextLevel.SceneName);
        }
        else
        {
            Debug.LogWarning("No more levels to load!");
        }
    }

    public string GetCurrentLevelSceneName()
    {
        if (levels.TryGetValue(currentLevelId, out Level currentLevel))
        {
            return currentLevel.SceneName;
        }
        Debug.LogWarning("Current level not found!");
        return null;
    }

    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isLevelScene = levels.Values.Any(
            l => l.SceneName == scene.name
        );

        if (!isLevelScene) return;

        if (currentCharacter == null) return;

        GameObject obj = Instantiate(
            currentCharacter.character.characterPrefab,
            Vector3.zero,
            Quaternion.identity
        );
        obj.tag = "Player";
        var playerController = obj.GetOrAddComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.enabled = true;
        }

    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
