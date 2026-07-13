using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
public class LevelController : MonoBehaviour
{
    Dictionary<int, UnlockedLevel> unlockedLevels = new Dictionary<int, UnlockedLevel>();
    public List<Level> levels;
    [SerializeField] GameObject levelPage;


    private void Start()
    {
        unlockedLevels = GameManager.Instance.currentProcess.unlocked_levels.ToDictionary(l => l.id, l => l);
        levels = GameManager.Instance.levels.Values.ToList();
        CreateLevelPage();
    }

    void CreateLevelPage()
    {
        int levelCount = levels.Count;
        if (levelCount == 0) return;
        int pageCount = Mathf.CeilToInt((float)levelCount / 20);
        for (int i = 0; i < pageCount; i++)
        {
            GameObject pageObj = Instantiate(levelPage, transform);
            LevelPage page = pageObj.GetComponent<LevelPage>();
            List<(Level level, bool isUnlocked, bool isCompleted)> pageLevels = levels.Skip(i * 20).Take(20).Select(l => (l, unlockedLevels.ContainsKey(l.Id),
                                                                    unlockedLevels.GetValueOrDefault(l.Id)?.completed ?? false)).ToList();
            page.CreateLevelButtons(pageLevels);
        }
    }
}
