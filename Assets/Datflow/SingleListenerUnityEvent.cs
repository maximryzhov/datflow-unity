
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class SingleListenerUnityEvent : UnityEvent
{
    [SerializeField]
    public string[] parameters;
    [SerializeField]
    public string returnType;

    public new void AddListener(UnityAction call)
    {
        if (GetPersistentEventCount() > 0)
        {
            Debug.LogWarning("SingleListenerUnityEvent can only have one listener!");
            return;
        }
        base.AddListener(call);
    }
}