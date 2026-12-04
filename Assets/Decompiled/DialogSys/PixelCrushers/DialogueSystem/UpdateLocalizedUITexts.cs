using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/unity_u_i_dialogue_u_i.html#unityUILocalization")]
	[AddComponentMenu("Dialogue System/UI/Unity UI/Effects/Update Localized UI Texts")]
	public class UpdateLocalizedUITexts : MonoBehaviour
	{
		public string languagePlayerPrefsKey = "Language";

		private IEnumerator Start()
		{
			yield return null;
			string text = string.Empty;
			if (!string.IsNullOrEmpty(languagePlayerPrefsKey) && PlayerPrefs.HasKey(languagePlayerPrefsKey))
			{
				text = PlayerPrefs.GetString(languagePlayerPrefsKey);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = DialogueManager.DisplaySettings.localizationSettings.language;
			}
			UpdateTexts(text);
		}

		public void UpdateTexts(string languageCode)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log("Dialogue System: Setting language to '" + languageCode + "'.", this);
			}
			DialogueManager.DisplaySettings.localizationSettings.useSystemLanguage = false;
			DialogueManager.DisplaySettings.localizationSettings.language = languageCode;
			Localization.Language = languageCode;
			if (!string.IsNullOrEmpty(languagePlayerPrefsKey))
			{
				PlayerPrefs.SetString(languagePlayerPrefsKey, languageCode);
			}
			LocalizeUIText[] array = Object.FindObjectsOfType<LocalizeUIText>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].LocalizeText();
			}
		}
	}
}
