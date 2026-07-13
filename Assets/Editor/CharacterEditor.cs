#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Character))]
public class CharacterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        GUI.enabled = false;
        EditorGUILayout.PropertyField(serializedObject.FindProperty("id"));
        GUI.enabled = true;
        DrawPropertiesExcluding(serializedObject, "m_Script", "id");

        serializedObject.ApplyModifiedProperties();
    }
}
#endif