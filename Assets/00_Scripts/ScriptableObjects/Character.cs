using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "New Character", menuName = "ScriptableObjects/Character")]
public class Character : ScriptableObject
{
    [SerializeField] private string id = Guid.NewGuid().ToString();
    public string Id => id;
    public float speed = 5f;
    public float jumpForce = 10f;
    public GameObject characterPrefab;
}