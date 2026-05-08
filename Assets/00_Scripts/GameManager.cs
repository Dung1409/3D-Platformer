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

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        levels = LevelSystem.Instance.Levels.ToDictionary(l => l.Id, l => l);
        currentProcess = LevelSystem.Instance.Process;
        lastUnlockedLevelId = currentProcess.current_level;
    }

    public void CompleteLevel()
    {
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
        SceneManager.LoadScene(sceneName);
    }

    public void LoadNextLevel()
    {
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

}
