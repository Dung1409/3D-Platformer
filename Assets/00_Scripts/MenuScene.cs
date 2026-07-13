using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuScene : MonoBehaviour
{

    [SerializeField] private Button playButton;
    [SerializeField] private CurrentCharacter currentCharacter;
    Dictionary<string, int> characterIndexMap = new Dictionary<string, int>();

    private List<Character> characters;
    void Awake()
    {
        characters = new List<Character>(Resources.LoadAll<Character>(Constains.SkillPath));
        for (int i = 0; i < characters.Count; i++)
        {
            characterIndexMap[characters[i].Id] = i;
        }
    }
    void Start()
    {
        playButton.onClick.AddListener(OnPlayButtonClicked);
    }

    public void OnPlayButtonClicked()
    {
        GameManager.Instance.LoadScene("Level Scene");
    }

}