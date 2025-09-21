using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using TMPro;
using Datflow;

namespace DatflowExample
{
    public class DialogueControllerExample : DialogueController
    {
        public TextMeshProUGUI dialogueText;
        public GameObject buttonPrefab;
        public GameObject OptionContainer;

        void Awake()
        {
            DontDestroyOnLoad(this);
        }

        public override void StartDialogue(TextAsset textAsset, string tableCollectionName)
        {
            _tableCollectionName = tableCollectionName;
            var graph = DialogueParser.ParseFromYaml(textAsset.text);
            dialogueRunner = new DialogueRunner(graph, dialogueContext.evalContext);
            dialogueResult = dialogueRunner.GetResult();
            if (!dialogueResult.IsFinished)
            {
                UpdateDialogue();
            }
        }

        public override void UpdateDialogue()
        {
            if (!string.IsNullOrEmpty(_tableCollectionName))
            {
                dialogueText.text = LocalizationSettings.StringDatabase.GetLocalizedString(_tableCollectionName, dialogueResult.Text);
            }
            else
            {
                dialogueText.text = dialogueResult.Text;
            }

            for (var idx = 0; idx < dialogueResult.Options.Count; idx++)
            {
                var option = dialogueResult.Options[idx];
                var button = Instantiate(buttonPrefab);
                var textCmp = button.GetComponentInChildren<TextMeshProUGUI>();

                if (!string.IsNullOrEmpty(_tableCollectionName))
                {
                    textCmp.text = LocalizationSettings.StringDatabase.GetLocalizedString(_tableCollectionName, option.Text);
                }
                else
                {
                    textCmp.text = option.Text;
                }

                button.transform.SetParent(OptionContainer.transform);
                var buttonCmp = button.GetComponent<Button>();
                var currentIdx = idx;
                buttonCmp.onClick.AddListener(() =>
                {
                    dialogueResult = dialogueRunner.ChooseOption(currentIdx);
                    foreach (Transform childButton in OptionContainer.transform)
                    {
                        Destroy(childButton.gameObject);
                    }
                    if (!dialogueResult.IsFinished)
                    {
                        UpdateDialogue();
                    }
                    else
                    {
                        EndDialogue();
                    }
                });

            }
        }

        public override void EndDialogue()
        {
            dialogueText.text = null;
        }
    }
}