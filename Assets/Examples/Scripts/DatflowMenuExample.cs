using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Settings;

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
            Debug.Log("Start new game");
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
