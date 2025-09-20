// Assets/Editor/DatflowTestEditor.cs
using UnityEditor;
using UnityEngine;
using UnityEditor.Localization;

[CustomEditor(typeof(DialogueComponent), true)]
public class DialogueComponentEditor : Editor
{
    // private SerializedProperty tableNameProperty;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawDefaultInspector();

        var collections = LocalizationEditorSettings.GetStringTableCollections();
        string[] collectionNames = new string[collections.Count + 1];
        for (int i = 0; i < collections.Count; i++)
        {
            collectionNames[i + 1] = collections[i].TableCollectionName;
        }
        collectionNames[0] = "None";

        var tableNameProperty = serializedObject.FindProperty("_tableCollectionName");

        int selectedIndex = Mathf.Max(0, System.Array.IndexOf(collectionNames, tableNameProperty.stringValue));

        selectedIndex = EditorGUILayout.Popup("String Table Collection", selectedIndex, collectionNames);

        if (selectedIndex != System.Array.IndexOf(collectionNames, tableNameProperty.stringValue))
        {
            tableNameProperty.stringValue = collectionNames[selectedIndex];
        }
        // "None" value
        if (selectedIndex == 0)
        {
            tableNameProperty.stringValue = null;
        }
        if (string.IsNullOrEmpty(tableNameProperty.stringValue))
        {
            EditorGUILayout.HelpBox("No string table selected", MessageType.Warning);
        }

        var dialogueUIControllerProperty = serializedObject.FindProperty("_dialogueUIController");
        if (dialogueUIControllerProperty.objectReferenceValue is null)
        {
            EditorGUILayout.HelpBox("DialogueUIController is missing", MessageType.Error);
        }

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(target);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }
    }
}