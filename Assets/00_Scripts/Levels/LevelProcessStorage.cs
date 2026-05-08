using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LevelProcessStorage
{
    const string SaveFileName = "Process.json";

    // Resources/Levels/Data
    const string LevelsResourcePath = "Levels/Data";

    // =========================
    // LOAD PROCESS
    // =========================
    public static LevelProcess Load()
    {
        string savePath = GetSavePath();

        // Chưa có save -> tạo default
        if (!File.Exists(savePath))
        {
            LevelProcess defaultProcess = CreateDefault();

            Save(defaultProcess);

            return defaultProcess;
        }

        string json = File.ReadAllText(savePath);

        return JsonUtility.FromJson<LevelProcess>(json);
    }

    // =========================
    // SAVE PROCESS
    // =========================
    public static void Save(LevelProcess process)
    {
        string json = JsonUtility.ToJson(process, true);

        File.WriteAllText(GetSavePath(), json);
    }

    // =========================
    // RESET PROCESS
    // =========================
    public static void ResetProgress()
    {
        Save(CreateDefault());

        Debug.Log("Progress reset!");
    }

    // =========================
    // LOAD LEVEL CONFIGS
    // =========================
    public static List<Level> LoadLevels()
    {
        return Resources
            .LoadAll<Level>(LevelsResourcePath)
            .OrderBy(l => l.Id)
            .ToList();
    }

    // =========================
    // SAVE PATH
    // =========================
    static string GetSavePath()
    {
        return Path.Combine(
            Application.persistentDataPath,
            SaveFileName
        );
    }

    // =========================
    // DEFAULT PROCESS
    // =========================
    static LevelProcess CreateDefault()
    {
        return new LevelProcess
        {
            current_level = 1,

            unlocked_levels = new[]
            {
                new UnlockedLevel
                {
                    id = 1,
                    completed = false
                }
            }
        };
    }

#if UNITY_EDITOR

    [UnityEditor.MenuItem("Tools/Reset Progress")]
    static void ResetProgressMenu()
    {
        ResetProgress();
    }

#endif
}