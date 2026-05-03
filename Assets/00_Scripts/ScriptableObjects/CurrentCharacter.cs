using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "CurrentCharacter", menuName = "ScriptableObjects/CurrentCharacter", order = 1)]
public class CurrentCharacter : ScriptableObject
{
    [SerializeField] private string characterId = Constains.defaultCharacterId;
    public string CharacterId { get => characterId; set => characterId = value; }
    public Character character => GetCharacter(CharacterId);

    Character GetCharacter(string id)
    {
        Character[] characters = Resources.LoadAll<Character>(Constains.SkillPath);
        foreach (var character in characters)
        {
            if (character.Id == id)
            {
                CharacterId = id;
                return character;
            }
        }
        Debug.LogError($"Character with id {id} not found!");
        return null;
    }
}