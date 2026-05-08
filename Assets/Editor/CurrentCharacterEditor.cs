
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CurrentCharacter))]
public class CurrentCharacterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        GUI.enabled = false;
        EditorGUILayout.PropertyField(serializedObject.FindProperty("characterId"));
        GUI.enabled = true;

        serializedObject.ApplyModifiedProperties();
    }
}

#endif