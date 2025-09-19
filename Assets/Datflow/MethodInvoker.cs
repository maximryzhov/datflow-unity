using UnityEngine;
using System;
using System.Reflection;
using UnityEngine.Events;

[Serializable]
public class MethodInvoker
{
    public UnityEngine.Object targetObject; // Can be GameObject, ScriptableObject, or any other UnityEngine.Object
    public string methodName;
    public Type returnType; // Optional return type
    [SerializeField] public UnityEvent methodDelegate;

    public object Invoke()
    {
        if (targetObject != null && !string.IsNullOrEmpty(methodName))
        {
            // Get the method info using reflection
            MethodInfo methodInfo = null;

            if (targetObject is GameObject gameObject)
            {
                // Get the component by name
                string componentName = methodName.Split("/")[0];
                string componentMethodName = methodName.Split("/")[1];
                Component component = gameObject.GetComponent(componentName);
                if (component == null)
                {
                    Debug.LogError($"Component '{componentName}' not found on GameObject '{targetObject.name}'.");
                    return null;
                }

                // Use Reflection to invoke the method
                methodInfo = component.GetType().GetMethod(componentMethodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                targetObject = component;
            }
            else if (targetObject is ScriptableObject scriptableObject)
            {
                methodInfo = scriptableObject.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            }
            // else if (targetObject is MonoScript monoScript)
            // {
            //     methodInfo = monoScript.GetClass().GetMethod(methodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            // }
            else
            {
                methodInfo = targetObject.GetType().GetMethod(methodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            }

            if (methodInfo != null)
            {
                // Invoke the method dynamically
                return methodInfo.Invoke(targetObject, null);
            }
            else
            {
                Debug.LogError("Method not found!");
                return null;
            }
        }
        return null;
    }
}


[Serializable]
public class MethodInvoker<T> : MethodInvoker
{
    public MethodInvoker()
    {
        returnType = typeof(T);
    }
}