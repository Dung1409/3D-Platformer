using UnityEditor;
using UnityEngine;
[CustomEditor(typeof(Level))]
public class LevelEdtior : Editor
{
    public override void OnInspectorGUI()
    {
        GUI.enabled = false;
        DrawDefaultInspector();
        GUI.enabled = true;
    }
}