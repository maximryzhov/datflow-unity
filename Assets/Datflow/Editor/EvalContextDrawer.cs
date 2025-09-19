using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Reflection;
using DatExpr;


[CustomPropertyDrawer(typeof(EvalContext))]
public class EvalContextDrawer : PropertyDrawer
{
    private const float lineHeight = 20f;
    private const float padding = 2f;
    
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var dict = GetDictionary(property);
        if (dict == null) return lineHeight;
        
        // Height for foldout + each entry
        return lineHeight + (dict.Count * (lineHeight + padding));
    }
    
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        position.x += 10;
        EditorGUI.BeginProperty(position, label, property);
        
        var dict = GetDictionary(property);
        if (dict == null)
        {
            EditorGUI.LabelField(position, "Dictionary is null");
            EditorGUI.EndProperty();
            return;
        }
        
        // Foldout for the dictionary
        Rect foldoutRect = new Rect(position.x, position.y, position.width, lineHeight);
        property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, label, true);
        
        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;
            
            float y = position.y + lineHeight + padding;
            
            foreach (var kvp in dict)
            {
                Rect keyRect = new Rect(position.x, y, position.width * 0.4f, lineHeight);
                Rect valueRect = new Rect(position.x + position.width * 0.4f + padding, y, position.width * 0.6f - padding, lineHeight);
                
                // Display key (readonly)
                EditorGUI.LabelField(keyRect, kvp.Key);
                
                // Display value - handle different types appropriately
                DrawObjectField(valueRect, kvp.Value, kvp.Key);
                
                y += lineHeight + padding;
            }
            EditorGUI.indentLevel--;
        }
        
        EditorGUI.EndProperty();
    }
    
    private void DrawObjectField(Rect position, object value, string key)
    {
        if (value == null)
        {
            EditorGUI.LabelField(position, "null");
            return;
        }
        
        switch (value)
        {
            case string str:
                EditorGUI.TextField(position, str);
                break;
            case int i:
                EditorGUI.IntField(position, i);
                break;
            case float f:
                EditorGUI.FloatField(position, f);
                break;
            case bool b:
                EditorGUI.Toggle(position, b);
                break;
            case UnityEngine.Object unityObj:
                EditorGUI.ObjectField(position, unityObj, unityObj.GetType(), false);
                break;
            default:
                EditorGUI.LabelField(position, value.ToString());
                break;
        }
    }
    
    private Dictionary<string, object> GetDictionary(SerializedProperty property)
    {
        // Use reflection to get the actual dictionary instance
        var targetObject = property.serializedObject.targetObject;
        var fieldInfo = targetObject.GetType().GetField(property.name, 
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        
        if (fieldInfo != null)
        {
            var evalContext = fieldInfo.GetValue(targetObject) as EvalContext;
            return evalContext?.GetVars();
        }
        
        return null;
    }
}
