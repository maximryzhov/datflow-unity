using UnityEngine;

namespace DatflowExample
{
    public class DatflowMenuExample : DialogueComponent
    {
        void Start()
        {
            StartDialogue();
        }

        public void StartGame()
        {
            Debug.Log("StartGame");
        }

        public void ExitGame()
        {
            Debug.Log("ExitGame");
        }
    }
}
