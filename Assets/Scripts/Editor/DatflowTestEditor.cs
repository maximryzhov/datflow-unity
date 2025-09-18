// Assets/Editor/DatflowTestEditor.cs
using UnityEditor;
using UnityEngine;
using UnityEditor.Localization;

[CustomEditor(typeof(DatflowTest))]
public class DatflowTestEditor : Editor
{
    private SerializedProperty tableNameProperty;

    void OnEnable()
    {
        tableNameProperty = serializedObject.FindProperty("_tableCollectionName");
    }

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
            EditorGUILayout.HelpBox("No table selected", MessageType.Warning);
        }

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(target);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }
    }
}