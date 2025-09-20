using Datflow;
using UnityEngine;

public class DialogueComponent : MonoBehaviour
{
    [SerializeField]
    internal DialogueController _dialogueUIController;
    public TextAsset textAsset;
    [SerializeField]
    [HideInInspector]
    private string _tableCollectionName;

    void Reset()
    {
        if (_dialogueUIController is null)
        {
            _dialogueUIController = FindFirstObjectByType<DialogueController>();
            if (_dialogueUIController is null)
            {
                Debug.LogWarning("DialogueUIController for DialogueComponent is missing");
            }
        }
    }

    public void StartDialogue()
    {
        if (textAsset != null)
        {
            _dialogueUIController.StartDialogue(textAsset, _tableCollectionName);

        }
        else
        {
            Debug.LogError("Text asset is required");
        }
    }
}
