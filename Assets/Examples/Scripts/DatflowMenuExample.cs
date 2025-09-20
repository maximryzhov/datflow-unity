using System.Collections;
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
            Debug.Log("StartGame");
        }

        public void ExitGame()
        {
            Debug.Log("ExitGame");
        }

        public void SetLanguage(string localeIdentifier)
        {
            StartCoroutine(SetLocale(localeIdentifier));
        }

        IEnumerator SetLocale(string localeIdentifier)
        {
            yield return LocalizationSettings.InitializationOperation;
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
