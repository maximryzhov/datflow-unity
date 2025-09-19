using UnityEngine;
using Datflow;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;

public class DatflowTest : MonoBehaviour
{
    public TextAsset textAsset;

    public DialogueRunner datflowRunner;
    public TextMeshProUGUI dialogueText;
    public GameObject buttonPrefab;
    public GameObject OptionContainer;
    public DialogueContext dialogueContext;

    [SerializeField]
    [HideInInspector]
    private string _tableCollectionName;
    private DialogueResult dialogueResult;

    void Start()
    {
        if (textAsset != null)
        {
            var graph = DialogueParser.ParseFromYaml(textAsset.text);
            datflowRunner = new DialogueRunner(graph, dialogueContext.evalContext);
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

    public void HelloWorld()
    {
        Debug.Log("Hello, world");
    }

    public int Add(int a, int b)
    {
        return a + b;
    }

    public void Log(string msg)
    {
        Debug.Log(msg);
    }
}
