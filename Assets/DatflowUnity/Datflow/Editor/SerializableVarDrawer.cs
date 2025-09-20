using UnityEngine;
using UnityEditor;
using Datflow;

[CustomPropertyDrawer(typeof(DialogueVariablesList))]
public class ObjectSerializableDrawer : PropertyDrawer
{
    private const float lineHeight = 20f;
    private const float indent = 10f;
    private const float padding = 2f;
    private const float deleteButtonWidth = 20f;
    private object newEntryValue = null;
    private string newEntryKey = null;
    private int deleteEntryIdx = -1;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        position.x += indent;

        Rect foldoutRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, " Dialogue Variables", true);

        if (property.isExpanded)
        {
            property.serializedObject.Update();

            var itemsArray = property.FindPropertyRelative("Items");

            Rect keyRect;
            Rect valueRect;

            EditorGUI.indentLevel++;
            position.y += EditorGUIUtility.singleLineHeight + 2;

            float y = position.y;
            for (int i = 0; i < itemsArray.arraySize; i++)
            {
                float fieldWidth = (position.width - deleteButtonWidth - padding - indent) / 2f;
                keyRect = new Rect(position.x, y, fieldWidth, lineHeight);
                valueRect = new Rect(position.x + fieldWidth + padding, y, fieldWidth, lineHeight);
                Rect deleteRect = new Rect(position.x + position.width - deleteButtonWidth - indent, y, deleteButtonWidth, lineHeight);

                var element = itemsArray.GetArrayElementAtIndex(i);
                // Display key (readonly)
                EditorGUI.LabelField(keyRect, element.FindPropertyRelative("Key").stringValue);

                // Display value - handle different types appropriately
                string value = element.FindPropertyRelative("valSerialized").stringValue;
                object realValue = DialogueVariable.DeserializeField(value);

                object newValue = DrawObjectField(valueRect, realValue);
                if (newValue != realValue)
                {
                    element.FindPropertyRelative("valSerialized").stringValue = DialogueVariable.SerializeField(newValue);
                }

                if (GUI.Button(deleteRect, "X"))
                {
                    deleteEntryIdx = i;
                }
                y += EditorGUIUtility.singleLineHeight + 2;
            }

            Rect buttonsRect = new Rect(position.x, y, position.width, lineHeight);
            if (newEntryValue == null)
            {
                DrawAddButtons(buttonsRect, property);
            }
            else
            {
                DrawNewEntry(buttonsRect, property);
            }

            EditorGUI.indentLevel--;

            if (deleteEntryIdx >= 0)
            {
                itemsArray.DeleteArrayElementAtIndex(deleteEntryIdx);
                property.serializedObject.ApplyModifiedProperties();
                deleteEntryIdx = -1;
            }

        }

        EditorGUI.EndProperty();
    }
    private object DrawObjectField(Rect position, object value)
    {
        object newValue = null;
        if (value == null)
        {
            EditorGUI.LabelField(position, "null");
            return newValue;
        }

        switch (value)
        {
            case string str:
                newValue = EditorGUI.TextField(position, str);
                break;
            case int i:
                newValue = EditorGUI.IntField(position, i);
                break;
            case float f:
                newValue = EditorGUI.FloatField(position, f);
                break;
            case double d:
                newValue = EditorGUI.DoubleField(position, d);
                break;
            case bool b:
                newValue = EditorGUI.Toggle(position, b);
                break;
            default:
                EditorGUI.LabelField(position, value.ToString());
                break;
        }
        return newValue;
    }

    private void DrawAddButtons(Rect position, SerializedProperty property)
    {
        float buttonSpacing = 5f;
        float buttonWidth = (position.width - indent - buttonSpacing * 2) / 3f;

        Rect stringButtonRect = new Rect(position.x, position.y, buttonWidth, lineHeight);
        Rect intButtonRect = new Rect(position.x + buttonWidth + buttonSpacing, position.y, buttonWidth, lineHeight);
        Rect boolButtonRect = new Rect(position.x + (buttonWidth + buttonSpacing) * 2, position.y, buttonWidth, lineHeight);

        if (GUI.Button(stringButtonRect, "Add String"))
        {
            newEntryValue = "";
        }
        if (GUI.Button(intButtonRect, "Add Number"))
        {
            newEntryValue = 0.0;
        }
        if (GUI.Button(boolButtonRect, "Add Bool"))
        {
            newEntryValue = false;
        }
    }

    private void DrawNewEntry(Rect position, SerializedProperty property)
    {
        float buttonSpacing = 5f;
        float buttonWidth = (position.width - indent - buttonSpacing * 2) / 3f;

        Rect inputRect = new Rect(position.x, position.y, buttonWidth, lineHeight);
        Rect okButtonRect = new Rect(position.x + buttonWidth + buttonSpacing, position.y, buttonWidth, lineHeight);
        Rect cancelButtonRect = new Rect(position.x + (buttonWidth + buttonSpacing) * 2, position.y, buttonWidth, lineHeight);

        newEntryKey = EditorGUI.TextField(inputRect, newEntryKey);

        if (GUI.Button(okButtonRect, "OK"))
        {
            if (string.IsNullOrEmpty(newEntryKey) || string.IsNullOrWhiteSpace(newEntryKey))
            {
                Debug.LogError("Key can't be empty");
                return;
            }
            var itemsArray = property.FindPropertyRelative("Items");
            for (int i = 0; i < itemsArray.arraySize; i++)
            {
                var existing = itemsArray.GetArrayElementAtIndex(i);
                if (existing.FindPropertyRelative("Key").stringValue == newEntryKey)
                {
                    Debug.LogError($"Duplicate key \"{newEntryKey}\"");
                    return;
                }
            }

            itemsArray.arraySize += 1;
            var element = itemsArray.GetArrayElementAtIndex(itemsArray.arraySize - 1);
            element.FindPropertyRelative("Key").stringValue = newEntryKey;
            element.FindPropertyRelative("valSerialized").stringValue = DialogueVariable.SerializeField(newEntryValue);
            newEntryValue = null;
            newEntryKey = "";
        }

        if (GUI.Button(cancelButtonRect, "Cancel"))
        {
            newEntryValue = null;
            newEntryKey = "";
        }

    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = EditorGUIUtility.singleLineHeight * 2 + padding * 1;

        if (property.isExpanded)
        {
            var itemsArray = property.FindPropertyRelative("Items");
            var arraySize = itemsArray.arraySize;

            // Add height for each item
            height += (EditorGUIUtility.singleLineHeight + padding) * arraySize;
        }

        return height;
    }
}
