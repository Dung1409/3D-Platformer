using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuScene : MonoBehaviour
{

    [SerializeField] private Button playButton;

    [SerializeField] private Button skillButton;

    [SerializeField] private CurrentCharacter currentCharacter;
    Dictionary<string, int> characterIndexMap = new Dictionary<string, int>();

    private string selectedCharacterId { get; set; }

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
        skillButton.onClick.AddListener(OnSkillButtonClicked);
    }

    private void OnSkillButtonClicked()
    {
        // skillPanel.SetActive(!skillPanel.activeSelf);
    }

    public void OnPlayButtonClicked()
    {
        GameManager.Instance.LoadScene("Level Scene");
    }

    void SwitchSkill()
    {
        //button right -> next character
        //button left -> previous character
        //update current character
    }
}