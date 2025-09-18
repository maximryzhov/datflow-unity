using UnityEngine;
using Datflow;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using UnityEditor.Localization;

public class DatflowTest : MonoBehaviour
{
    public TextAsset textAsset;
    public StringTableCollection stringTableCollection;

    public DatflowRunner datflowRunner;
    public TextMeshProUGUI dialogueText;
    public GameObject buttonPrefab;
    public GameObject OptionContainer;

    private DialogueNode currentNode;

    void Start()
    {
        if (textAsset != null)
        {
            var graph = DatflowParser.ParseFromYaml(textAsset.text);
            datflowRunner = new DatflowRunner(graph);
            currentNode = datflowRunner.GetCurrentNode();
            if (currentNode != null)
            {
                SetupDialogue();
            }
        }
        else
        {
            Debug.LogError("Text asset is required");
        }
    }

    void SetupDialogue()
    {
        var dialogueString = LocalizationSettings.StringDatabase.GetLocalizedString(stringTableCollection.name, currentNode.Text);

        dialogueText.text = dialogueString;
        for (var idx = 0; idx < currentNode.Options.Count; idx++)
        {
            var option = currentNode.Options[idx];
            var button = Instantiate(buttonPrefab);
            var textCmp = button.GetComponentInChildren<TextMeshProUGUI>();

            var optionString = LocalizationSettings.StringDatabase.GetLocalizedString(stringTableCollection.name, option.Text);

            textCmp.text = optionString;
            button.transform.SetParent(OptionContainer.transform);
            var buttonCmp = button.GetComponent<Button>();
            var currentIdx = idx;
            buttonCmp.onClick.AddListener(() =>
            {
                currentNode = datflowRunner.ChooseOption(currentIdx);
                foreach (Transform childButton in OptionContainer.transform)
                {
                    Destroy(childButton.gameObject);
                }
                if (currentNode != null)
                {
                    SetupDialogue();
                }
                else
                {
                    dialogueText.text = null;
                }
            });

        }
    }
}
