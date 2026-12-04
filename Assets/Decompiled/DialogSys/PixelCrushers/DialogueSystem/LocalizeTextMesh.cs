using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/localize_text_mesh.html")]
	[RequireComponent(typeof(TextMesh))]
	[AddComponentMenu("Dialogue System/UI/Miscellaneous/Localize Text Mesh")]
	public class LocalizeTextMesh : LocalizeUIText
	{
		protected TextMesh m_textMesh;

		public override void LocalizeText()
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
			if (m_textMesh == null)
			{
				m_textMesh = GetComponent<TextMesh>();
				if (m_textMesh == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning("Dialogue System: LocalizeUILabel didn't find a TextMesh component on " + base.name + ".", this);
					}
					return;
				}
			}
			if (string.IsNullOrEmpty(fieldName))
			{
				fieldName = ((m_textMesh != null) ? m_textMesh.text : string.Empty);
			}
			if (!(m_textMesh != null))
			{
				return;
			}
			if (!localizedTextTable.ContainsField(fieldName))
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: Localized text table '" + localizedTextTable.name + "' does not have a field: " + fieldName, this);
				}
			}
			else
			{
				m_textMesh.text = localizedTextTable[fieldName];
			}
		}

		public override void UpdateFieldName(string newFieldName = "")
		{
			if (m_textMesh == null)
			{
				m_textMesh = GetComponent<TextMesh>();
			}
			fieldName = (string.IsNullOrEmpty(newFieldName) ? m_textMesh.text : newFieldName);
		}
	}
}
