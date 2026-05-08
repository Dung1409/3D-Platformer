using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class LevelImporter
{
    [System.Serializable]
    public class LevelJson
    {
        public int Id;
        public string LevelName;
        public string SceneName;
    }

    [System.Serializable]
    public class LevelListJson
    {
        public int total;
        public List<LevelJson> levels;
    }

    [MenuItem("Tools/Import Levels From JSON")]
    public static void ImportLevels()
    {
        // JSON path
        string jsonPath = Path.Combine(
            Application.dataPath,
            "Resources",
            "Levels",
            "levels.json"
        );

        if (!File.Exists(jsonPath))
        {
            Debug.LogError($"levels.json not found!\nPath: {jsonPath}");
            return;
        }

        // Read json
        string json = File.ReadAllText(jsonPath);

        // Parse json
        LevelListJson data = JsonUtility.FromJson<LevelListJson>(json);

        if (data == null || data.levels == null)
        {
            Debug.LogError("Invalid json!");
            return;
        }

        // Folder save ScriptableObjects
        string rootFolder = "Assets/Resources/Levels";
        string dataFolder = "Assets/Resources/Levels/Data";

        // Create Resources folder
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }

        // Create Levels folder
        if (!AssetDatabase.IsValidFolder(rootFolder))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "Levels");
        }

        // Create Data folder
        if (!AssetDatabase.IsValidFolder(dataFolder))
        {
            AssetDatabase.CreateFolder(rootFolder, "Data");
        }

        foreach (var levelData in data.levels)
        {
            string assetPath = $"{dataFolder}/Level_{levelData.Id}.asset";

            // Prevent duplicate asset
            Level existingLevel = AssetDatabase.LoadAssetAtPath<Level>(assetPath);

            if (existingLevel != null)
            {
                existingLevel.Id = levelData.Id;
                existingLevel.SceneName = levelData.SceneName;
                EditorUtility.SetDirty(existingLevel);
                Debug.Log($"Updated: {assetPath}");
            }
            else
            {
                Level level = ScriptableObject.CreateInstance<Level>();

                level.Id = levelData.Id;
                level.SceneName = levelData.SceneName;
                AssetDatabase.CreateAsset(level, assetPath);
                Debug.Log($"Created: {assetPath}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Import Levels Success!");
    }
}