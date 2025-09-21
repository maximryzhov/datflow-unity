using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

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
            SceneManager.LoadScene("Level_1");
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        public void SetLanguage(string localeIdentifier)
        {

            var targetLocale = LocalizationSettings.AvailableLocales.Locales.Find(
                locale => locale.Identifier.Code == localeIdentifier
            );

            if (targetLocale != null)
            {
                LocalizationSettings.SelectedLocale = targetLocale;
                Debug.Log($"Language changed to: {targetLocale.name}");
            }
            else
            {
                Debug.LogWarning($"Locale with identifier '{localeIdentifier}' not found.");
            }
        }
    }
}
