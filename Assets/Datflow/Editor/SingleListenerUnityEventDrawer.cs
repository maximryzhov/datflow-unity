using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

[CustomPropertyDrawer(typeof(SingleListenerUnityEvent))]
public class SingleListenerUnityEventDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        // Draw label
        position.height = EditorGUIUtility.singleLineHeight;
        EditorGUI.LabelField(position, label);

        EditorGUI.indentLevel++;

        // Access the first persistent call
        var calls = property.FindPropertyRelative("m_PersistentCalls.m_Calls");
        if (calls.arraySize == 0)
            calls.InsertArrayElementAtIndex(0);

        var firstCall = calls.GetArrayElementAtIndex(0);

        EditorGUI.BeginChangeCheck();

        // Draw target object
        var targetProp = firstCall.FindPropertyRelative("m_Target");
        position.y += EditorGUIUtility.singleLineHeight + 2;
        EditorGUI.PropertyField(position, targetProp, new GUIContent("Target"));

        // Draw method name dropdown
        var methodNameProp = firstCall.FindPropertyRelative("m_MethodName");
        if (targetProp.objectReferenceValue != null)
        {
            UnityEngine.Object targetObj = targetProp.objectReferenceValue;
            UnityEngine.Object rootObject;
            if (targetObj is Component comp)
            {
                rootObject = comp.gameObject;
            }
            else
            {
                rootObject = targetObj;
            }
            string[] methodNames = GetMethodNames(rootObject);

            string typeName = targetObj.GetType().Name;
            string methodName = methodNameProp.stringValue;
            string typeMethodName = $"{typeName}/{methodName}";

            int currentIndex = Array.IndexOf(methodNames, typeMethodName);
            if (currentIndex < 0) currentIndex = 0;

            position.y += EditorGUIUtility.singleLineHeight + 2;
            int selectedIndex = EditorGUI.Popup(position, "Method Name", currentIndex, methodNames);
            methodNameProp.stringValue = methodNames[selectedIndex].Split("/")[1];

            if (selectedIndex < 0) selectedIndex = 0;
            string selectedTypeName = methodNames[selectedIndex].Split("/")[0];

            if (selectedTypeName == typeof(GameObject).Name)
            {
                targetProp.objectReferenceValue = (GameObject)rootObject;
            }
            else
            {
                if (rootObject is GameObject go)
                {
                    Component[] components = go.GetComponents(typeof(Component));
                    foreach (Component component in components)
                    {
                        if (component.GetType().Name == selectedTypeName)
                        {
                            targetProp.objectReferenceValue = component;
                            break;
                        }
                    }
                }
            }
        }

        if (EditorGUI.EndChangeCheck() && targetProp.objectReferenceValue != null && !string.IsNullOrEmpty(methodNameProp.stringValue))
        {
            SaveMethodInfo(property, targetProp.objectReferenceValue, methodNameProp.stringValue);
        }

        if (!string.IsNullOrEmpty(methodNameProp.stringValue))
        {
            var callStateProp = firstCall.FindPropertyRelative("m_CallState");
            callStateProp.enumValueIndex = (int)UnityEventCallState.RuntimeOnly;
            // position.y += EditorGUIUtility.singleLineHeight + 2;
            // EditorGUI.PropertyField(position, callStateProp, new GUIContent("Call state"));
        }

        EditorGUI.indentLevel--;
        EditorGUI.EndProperty();
    }

    private string[] GetMethodNames(UnityEngine.Object targetObject)
    {
        if (targetObject is GameObject gameObject)
        {
            Component[] components = gameObject.GetComponents<Component>();
            var methodNames = components
                .SelectMany(component => component.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                .Where(m =>
                    {
                        // Exclude special Unity methods (e.g., lifecycle methods)
                        if (m.IsSpecialName)
                            return false;

                        // Exclude obsolete methods
                        if (m.GetCustomAttributes(typeof(ObsoleteAttribute), false).Length > 0)
                            return false;

                        // Include methods with specific parameter types
                        return m.GetParameters().All(p =>
                        {
                            var type = p.ParameterType;
                            return type == typeof(void) || type == typeof(float) || type == typeof(int) ||
                                type == typeof(string) || type == typeof(bool) ||
                                typeof(UnityEngine.Object).IsAssignableFrom(type);
                        });
                    })
                .Select(method => $"{method.DeclaringType.Name}/{method.Name}")
                .Distinct()
                .ToArray();

            return methodNames;
        }
        else if (targetObject is ScriptableObject scriptableObject)
        {
            var methodNames = scriptableObject.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Select(method => method.Name)
                .Distinct()
                .ToArray();

            return methodNames;
        }
        else if (targetObject is MonoScript monoScript)
        {
            var methodNames = monoScript.GetClass().GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Select(method => method.Name)
                .Distinct()
                .ToArray();

            return methodNames;
        }
        else
        {
            return new string[0];
        }
    }

    private void SaveMethodInfo(SerializedProperty property, object target, string methodName)
    {
        var methodInfo = target.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(m => m.Name == methodName).FirstOrDefault();

        var parameters = methodInfo.GetParameters();

        var parametersArray = property.FindPropertyRelative("parameters");
        parametersArray.arraySize = parameters.Count();

        for (int i = 0; i < parameters.Count(); i++)
        {
            var parameterElement = parametersArray.GetArrayElementAtIndex(i);
            parameterElement.stringValue = parameters[i].ParameterType.FullName;
        }
        var returnTypeProp = property.FindPropertyRelative("returnType");
        returnTypeProp.stringValue = methodInfo.ReturnType.FullName;

        Debug.Log("Method info saved");
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight * 3 + EditorGUIUtility.standardVerticalSpacing * 2;
    }
}
