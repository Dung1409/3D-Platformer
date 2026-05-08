using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class LevelButton : MonoBehaviour
{
    Button button;
    TextMeshProUGUI buttonText;
    Image buttonImage;

    [SerializeField] Sprite unlockedSprite;
    [SerializeField] Sprite CompletedSprite;

    public Level level;
    private void Awake()
    {
        button = GetComponent<Button>();
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        buttonImage = GetComponent<Image>();
    }


    public void Setup(Level level, bool isUnlocked, bool isCompleted = false)
    {
        this.level = level;
        buttonText.text = level.Id.ToString();
        button.interactable = isUnlocked;
        if (isCompleted)
        {
            buttonImage.sprite = CompletedSprite;
        }
        else if (isUnlocked)
        {
            buttonImage.sprite = unlockedSprite;
        }
        if (isUnlocked) button.onClick.AddListener(() => LoadLevel(level));
    }

    public void LoadLevel(Level level)
    {
        GameManager.Instance.currentLevelId = level.Id;
        GameManager.Instance.LoadScene(level.SceneName);
    }
}