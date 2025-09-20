using UnityEngine;

namespace Datflow
{
    public abstract class DialogueController : MonoBehaviour
    {
        public DialogueRunner dialogueRunner;
        public DialogueContext dialogueContext;
        [SerializeField]
        [HideInInspector]
        protected string _tableCollectionName;
        protected DialogueResult dialogueResult;

        public abstract void StartDialogue(TextAsset textAsset, string tableCollectionName);
        public abstract void UpdateDialogue();
        public abstract void EndDialogue();
    }
}