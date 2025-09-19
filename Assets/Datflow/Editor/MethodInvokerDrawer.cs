using UnityEngine;
using UnityEditor;
using System.Reflection;
using System.Linq;
using System;
using Datflow;

[CustomPropertyDrawer(typeof(MethodInvoker), true)]
public class MethodInvokerDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        bool objectChanged = false;

        EditorGUI.BeginProperty(position, label, property);

        // Draw the targetObject field
        SerializedProperty targetObjectProp = property.FindPropertyRelative("targetObject");

        EditorGUI.BeginChangeCheck();
        EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), targetObjectProp, new GUIContent("Target Object"));
        if (EditorGUI.EndChangeCheck())
        {
            // Debug.Log("Object changed");
            objectChanged = true;
        }

        // Draw the methodName field
        SerializedProperty methodNameProp = property.FindPropertyRelative("methodName");
        UnityEngine.Object targetObject = targetObjectProp.objectReferenceValue;

        if (targetObject != null)
        {
            Type returnType = GetReturnType(property);
            string[] methodNames = GetMethodNames(targetObject, returnType);

            if (methodNames.Length > 0)
            {
                int currentIndex = Array.IndexOf(methodNames, methodNameProp.stringValue);
                int selectedIndex = EditorGUI.Popup(new Rect(position.x, position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing,
                    position.width, EditorGUIUtility.singleLineHeight), "Method Name", currentIndex, methodNames);

                if (selectedIndex == -1)
                    selectedIndex = 0;

                if (selectedIndex >= 0 && selectedIndex != currentIndex)
                {
                    // Debug.Log("Method changed");
                    CreateDelegate(targetObject, methodNames[selectedIndex], property);
                }
                methodNameProp.stringValue = methodNames[selectedIndex];

                if (objectChanged)
                {
                    // CreateDelegate(targetObject, methodNames[selectedIndex], property);
                }
            }
            else
            {
                EditorGUI.HelpBox(new Rect(position.x, position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing,
                    position.width, EditorGUIUtility.singleLineHeight), "No suitable methods found", MessageType.Warning);
                return;
            }
        }

        EditorGUI.EndProperty();
    }

    private string[] GetMethodNames(UnityEngine.Object targetObject, Type returnType)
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

                        // Include only methods that return void
                        if (m.ReturnType != typeof(void))
                            return false;

                        // Include methods with no parameters
                        if (m.GetParameters().Length == 0)
                            return true;

                        // if (returnType == null || m.ReturnType == returnType)
                        //     return true;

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
                .Where(method => (returnType == null || method.ReturnType == returnType) && method.GetParameters().Length == 0) // Filter methods with no parameters and specific return type
                .Select(method => method.Name)
                .Distinct()
                .ToArray();

            return methodNames;
        }
        else if (targetObject is MonoScript monoScript)
        {
            var methodNames = monoScript.GetClass().GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(method => (returnType == null || method.ReturnType == returnType) && method.GetParameters().Length == 0) // Filter methods with no parameters and specific return type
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

    private Type GetReturnType(SerializedProperty property)
    {
        var methodSelector = property.boxedValue as MethodInvoker;
        return methodSelector?.returnType;
    }

    private void CreateDelegate(UnityEngine.Object targetObject, string methodName, SerializedProperty property)
    {
        // Get the method info using reflection
        MethodInfo methodInfo;

        if (targetObject is GameObject gameObject)
        {
            // Get the component by name
            string componentName = methodName.Split("/")[0];
            string componentMethodName = methodName.Split("/")[1];
            Component component = gameObject.GetComponent(componentName);
            if (component == null)
            {
                Debug.LogError($"Component '{componentName}' not found on GameObject '{targetObject.name}'.");
            }

            // Use Reflection to get the method
            // Debug.Log("componentMethodName: " + componentMethodName);
            // Debug.Log("component: " + component.name);
            try
            {
                methodInfo = component.GetType().GetMethod(componentMethodName, BindingFlags.Instance | BindingFlags.Public);
                targetObject = component;
            }
            catch (System.Exception e)
            {
                Debug.LogError(e.ToString());
                return;
            }

        }
        else if (targetObject is ScriptableObject scriptableObject)
        {
            methodInfo = scriptableObject.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        }
        else if (targetObject is MonoScript monoScript)
        {
            methodInfo = monoScript.GetClass().GetMethod(methodName, BindingFlags.Static | BindingFlags.Public);
        }
        else
        {
            methodInfo = targetObject.GetType().GetMethod(methodName, BindingFlags.Static | BindingFlags.Public);
        }

        Delegate methodDelegate;
        if (methodInfo.ReturnType == typeof(void))
        {
            if (methodInfo.GetParameters().Length == 0)
            {
                methodDelegate = Delegate.CreateDelegate(typeof(Action), targetObject, methodInfo);
            }
            else
            {
                // Handle methods with parameters
                // You might want to create specific delegate types
                methodDelegate = null;
            }
        }
        else
        {
            // Handle methods with return values
            var delegateType = typeof(Func<>).MakeGenericType(methodInfo.ReturnType);
            methodDelegate = Delegate.CreateDelegate(delegateType, targetObject, methodInfo);
        }
        var obj = (MethodInvoker)property.boxedValue;
        // obj.methodDelegate = methodDelegate;
        // Debug.Log(obj.methodDelegate);
        // obj.methodDelegate.DynamicInvoke();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight * 3 + EditorGUIUtility.standardVerticalSpacing * 2;
    }
}
