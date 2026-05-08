using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class LevelPage : MonoBehaviour
{
    [SerializeField] GameObject levelButtonPrefab;

    internal void CreateLevelButtons(List<(Level level, bool isUnlocked, bool isCompleted)> levels)
    {
        foreach (var (level, isUnlocked, isCompleted) in levels)
        {
            GameObject buttonObj = Instantiate(levelButtonPrefab, transform);
            LevelButton levelButton = buttonObj.GetComponent<LevelButton>();
            levelButton.Setup(level, isUnlocked, isCompleted);
            // levelButtons.Add(levelButton.GetComponent<Button>());
        }
    }


}