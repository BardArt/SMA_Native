using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/unity_u_i_dialogue_u_i.html#unityUILocalization")]
	[AddComponentMenu("Dialogue System/UI/Unity UI/Effects/Localize UI Text")]
	public class LocalizeUIText : MonoBehaviour
	{
		[Tooltip("Optional; overrides the Dialogue Manager's table.")]
		public LocalizedTextTable localizedTextTable;

		[Tooltip("Optional; if assigned, use this instead of the Text field's value as the field lookup value.")]
		public string fieldName = string.Empty;

		protected Text text;

		protected List<string> fieldNames = new List<string>();

		protected bool started;

		protected Dropdown dropdown;

		protected virtual void Start()
		{
			started = true;
			LocalizeText();
		}

		protected virtual void OnEnable()
		{
			LocalizeText();
		}

		public virtual void LocalizeText()
		{
			if (!started || string.IsNullOrEmpty(Localization.Language))
			{
				return;
			}
			if (localizedTextTable == null)
			{
				localizedTextTable = DialogueManager.DisplaySettings.localizationSettings.localizedText;
				if (localizedTextTable == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning("Dialogue System: No localized text table is assigned to " + base.name + " or the Dialogue Manager.", this);
					}
					return;
				}
			}
			if (!HasCurrentLanguage())
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue SystemLocalized text table '" + localizedTextTable?.ToString() + "' does not have a language '" + Localization.Language + "'", this);
				}
				return;
			}
			if (text == null && dropdown == null)
			{
				text = GetComponent<Text>();
				dropdown = GetComponent<Dropdown>();
				if (text == null && dropdown == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning("Dialogue System: LocalizeUIText didn't find a Text or Dropdown component on " + base.name + ".", this);
					}
					return;
				}
			}
			if (string.IsNullOrEmpty(fieldName))
			{
				fieldName = ((text != null) ? text.text : string.Empty);
			}
			if (fieldNames.Count == 0 && dropdown != null)
			{
				dropdown.options.ForEach(delegate(Dropdown.OptionData opt)
				{
					fieldNames.Add(opt.text);
				});
			}
			if (text != null)
			{
				if (!localizedTextTable.ContainsField(fieldName))
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning("Dialogue System: Localized text table '" + localizedTextTable.name + "' does not have a field: " + fieldName, this);
					}
				}
				else
				{
					text.text = localizedTextTable[fieldName];
				}
			}
			if (!(dropdown != null))
			{
				return;
			}
			for (int num = 0; num < dropdown.options.Count; num++)
			{
				if (num < fieldNames.Count)
				{
					dropdown.options[num].text = localizedTextTable[fieldNames[num]];
				}
			}
			dropdown.captionText.text = localizedTextTable[fieldNames[dropdown.value]];
		}

		protected virtual bool HasCurrentLanguage()
		{
			if (localizedTextTable == null)
			{
				return false;
			}
			foreach (string language in localizedTextTable.languages)
			{
				if (string.Equals(language, Localization.Language))
				{
					return true;
				}
			}
			return false;
		}

		public virtual void UpdateFieldName(string newFieldName = "")
		{
			if (text == null)
			{
				text = GetComponent<Text>();
			}
			fieldName = (string.IsNullOrEmpty(newFieldName) ? text.text : newFieldName);
		}

		public virtual void UpdateOptions()
		{
			fieldNames.Clear();
			LocalizeText();
		}
	}
}
