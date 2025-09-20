using UnityEngine;
using UnityEditor;
using Datflow;

[CustomPropertyDrawer(typeof(SerializableVar))]
public class ObjectSerializableDrawer : PropertyDrawer
{
    private const float lineHeight = 20f;
    private const float padding = 2f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        float y = position.y + lineHeight + padding;

        Rect keyRect = new Rect(position.x, y, position.width * 0.4f, lineHeight);
        Rect valueRect = new Rect(position.x + position.width * 0.4f + padding, y, position.width * 0.6f - padding, lineHeight);

        // Display key (readonly)
        EditorGUI.LabelField(keyRect, property.FindPropertyRelative("Key").stringValue);

        // Display value - handle different types appropriately
        string value = property.FindPropertyRelative("valSerialized").stringValue;
        object realValue = SerializableVar.DeserializeField(value);

        object newValue = DrawObjectField(valueRect, realValue);
        if (newValue != realValue)
        {
            property.FindPropertyRelative("valSerialized").stringValue = SerializableVar.SerializeField(newValue);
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
        return EditorGUIUtility.singleLineHeight * 3;
    }
}
