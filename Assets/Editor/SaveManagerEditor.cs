using UnityEditor;
using UnityEngine;
using MonopolyGO.Core;

[CustomEditor(typeof(SaveManager))]
public class SaveManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(8);

        if (GUILayout.Button("ClearData"))
        {
            ((SaveManager)target).ResetSave();
        }
    }
}
