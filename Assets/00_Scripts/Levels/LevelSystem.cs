using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class LevelSystem : Singleton<LevelSystem>
{

    public List<Level> Levels { get; private set; }
    public LevelProcess Process { get; private set; }
    public Dictionary<int, UnlockedLevel> unlockedLevels = new Dictionary<int, UnlockedLevel>();
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this.gameObject);
        LoadLevels();
        LoadLevelProcess();
    }

    private void LoadLevelProcess()
    {
        Process = LevelProcessStorage.Load();
    }

    private void LoadLevels()
    {
        Levels = LevelProcessStorage.LoadLevels();
    }


    public bool IsLevelUnlocked(int levelId)
    {
        return unlockedLevels.ContainsKey(levelId) && unlockedLevels[levelId].completed;
    }

    public bool IsLevelCompleted(int levelId)
    {
        return unlockedLevels.ContainsKey(levelId) && unlockedLevels[levelId].completed;
    }

    public void CompleteLevel(int currentLevelId)
    {
        if (unlockedLevels.TryGetValue(currentLevelId, out var current))
        {
            current.completed = true;
        }

        int nextLevel = currentLevelId + 1;

        if (!unlockedLevels.ContainsKey(nextLevel))
        {
            unlockedLevels[nextLevel] =
                new UnlockedLevel
                {
                    id = nextLevel,
                    completed = false
                };
        }

        Process.current_level = nextLevel;

        Process.unlocked_levels =
            unlockedLevels.Values.ToArray();

        Save();
    }

    public void Save()
    {
        LevelProcessStorage.Save(Process);
    }
}
