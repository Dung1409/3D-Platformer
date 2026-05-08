using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class WinLoseUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI resultText;
    [Header("Win UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private Button winRetryButton;
    [SerializeField] private Button nextLevelButton;

    [Header("Lose UI")]
    [SerializeField] private GameObject losePanel;
    [SerializeField] private Button loseRetryButton;

    private void Start()
    {
        winRetryButton.onClick.AddListener(OnClickWinRetry);
        nextLevelButton.onClick.AddListener(OnClickNextLevel);
        loseRetryButton.onClick.AddListener(OnClickLoseRetry);

        ActionBus.Register("Game Result", OnGameResult);
    }

    private void OnGameResult(object data)
    {
        (string result, int level) = (ValueTuple<string, int>)data;

        levelText.text = $"Level {level}";
        if (result == "Win")
        {
            resultText.text = "You Win!";
            winPanel.SetActive(true);
            losePanel.SetActive(false);
        }
        else
        {
            resultText.text = "You Lose!";
            winPanel.SetActive(false);
            losePanel.SetActive(true);
        }
    }
    void OnClickWinRetry()
    {
        GameManager.Instance.LoadScene(GameManager.Instance.GetCurrentLevelSceneName());
    }

    void OnClickNextLevel()
    {
        GameManager.Instance.LoadNextLevel();
    }

    void OnClickLoseRetry()
    {
        GameManager.Instance.LoadScene(GameManager.Instance.GetCurrentLevelSceneName());
    }
}
