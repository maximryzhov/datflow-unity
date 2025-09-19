
using UnityEngine;

[System.Serializable]
public class DialogueCallback
{
    [SerializeField]
    private string[] parameters;
    [SerializeField]
    private string returnType;
    [SerializeField]
    private Object target;
    [SerializeField]
    private string methodName;

    public string[] Parameters { get => parameters; }
    public string ReturnType { get => returnType; }
    public Object Target { get => target; }
    public string MethodName { get => methodName; }
}