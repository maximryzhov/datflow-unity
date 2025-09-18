using UnityEngine;
using Datflow;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using System.Collections;

public class DatflowTest : MonoBehaviour
{
    public TextAsset textAsset;

    public DatflowRunner datflowRunner;
    public TextMeshProUGUI dialogueText;
    public GameObject buttonPrefab;
    public GameObject OptionContainer;
    [SerializeField]
    [HideInInspector]
    private string _tableCollectionName;
    private DialogueResult dialogueResult;

    void Start()
    {
        if (textAsset != null)
        {
            var graph = DatflowParser.ParseFromYaml(textAsset.text);
            datflowRunner = new DatflowRunner(graph);
            dialogueResult = datflowRunner.GetResult();
            if (!dialogueResult.IsFinished)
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
        var dialogueString = LocalizationSettings.StringDatabase.GetLocalizedString(_tableCollectionName, dialogueResult.Text);

        dialogueText.text = dialogueString;
        for (var idx = 0; idx < dialogueResult.Options.Count; idx++)
        {
            var option = dialogueResult.Options[idx];
            var button = Instantiate(buttonPrefab);
            var textCmp = button.GetComponentInChildren<TextMeshProUGUI>();

            var optionString = LocalizationSettings.StringDatabase.GetLocalizedString(_tableCollectionName, option.Text);

            textCmp.text = optionString;
            button.transform.SetParent(OptionContainer.transform);
            var buttonCmp = button.GetComponent<Button>();
            var currentIdx = idx;
            buttonCmp.onClick.AddListener(() =>
            {
                dialogueResult = datflowRunner.ChooseOption(currentIdx);
                foreach (Transform childButton in OptionContainer.transform)
                {
                    Destroy(childButton.gameObject);
                }
                if (!dialogueResult.IsFinished)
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
