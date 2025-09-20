using UnityEngine;
using UnityEditor;
using Datflow;

[CustomPropertyDrawer(typeof(SerializableVarsList))]
public class ObjectSerializableDrawer : PropertyDrawer
{
    private const float lineHeight = 20f;
    private const float indent = 10f;
    private const float padding = 2f;
    private const float deleteButtonWidth = 20f;
    private bool showVariables = true;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        position.x += indent;

        Rect foldoutRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        showVariables = EditorGUI.Foldout(foldoutRect, showVariables, " Dialogue Variables", true);

        if (showVariables)
        {
            var itemsArray = property.FindPropertyRelative("Items");
            var arraySize = itemsArray.arraySize;

            Rect keyRect;
            Rect valueRect;

            EditorGUI.indentLevel++;
            position.y += EditorGUIUtility.singleLineHeight + 2;

            float y = position.y;
            for (int i = 0; i < arraySize; i++)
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
                object realValue = SerializableVar.DeserializeField(value);

                object newValue = DrawObjectField(valueRect, realValue);
                if (newValue != realValue)
                {
                    element.FindPropertyRelative("valSerialized").stringValue = SerializableVar.SerializeField(newValue);
                }

                if (GUI.Button(deleteRect, "X"))
                {

                }
                y += EditorGUIUtility.singleLineHeight + 2;
            }
            EditorGUI.indentLevel--;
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
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = EditorGUIUtility.singleLineHeight;

        if (showVariables)
        {
            var itemsArray = property.FindPropertyRelative("Items");
            var arraySize = itemsArray.arraySize;

            // Add height for each item
            height += (EditorGUIUtility.singleLineHeight + padding) * arraySize;
        }

        return height;
    }
}
