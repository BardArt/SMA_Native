using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandTextInput : SequencerCommand
	{
		private ITextFieldUI textFieldUI;

		private string variableName = string.Empty;

		private bool acceptedText;

		public void Start()
		{
			Transform subject = GetSubject(0);
			if (subject != null)
			{
				bool activeSelf = subject.gameObject.activeSelf;
				if (!activeSelf)
				{
					subject.gameObject.SetActive(value: true);
				}
				textFieldUI = subject.GetComponent(typeof(ITextFieldUI)) as ITextFieldUI;
				if (!activeSelf)
				{
					subject.gameObject.SetActive(value: false);
				}
			}
			string text = GetParameter(1);
			variableName = GetParameter(2);
			int parameterAsInt = GetParameterAsInt(3);
			bool flag = string.Equals(GetParameter(4), "clear");
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: TextInput({1}, {2}, {3}, {4})", "Dialogue System", Tools.GetObjectName(subject), text, variableName, parameterAsInt));
			}
			if (textFieldUI != null)
			{
				if (text.StartsWith("var="))
				{
					text = DialogueLua.GetVariable(text.Substring(4)).AsString;
				}
				string text2 = ((!flag) ? DialogueLua.GetVariable(variableName).AsString : string.Empty);
				textFieldUI.StartTextInput(text, text2, parameterAsInt, OnAcceptedText);
				return;
			}
			if (DialogueDebug.LogWarnings)
			{
				Debug.Log(string.Format("{0}: Sequencer: TextInput(): Text Field UI not found on a GameObject '{1}'. Did you specify the correct GameObject name?", new object[2]
				{
					"Dialogue System",
					GetParameter(0)
				}));
			}
			Stop();
		}

		public void OnAcceptedText(string text)
		{
			if (!acceptedText)
			{
				Variable variable = DialogueManager.MasterDatabase.GetVariable(variableName);
				if (variable != null && variable.Type == FieldType.Number)
				{
					float num = Tools.StringToFloat(text);
					DialogueLua.SetVariable(variableName, num);
				}
				else
				{
					DialogueLua.SetVariable(variableName, text);
				}
			}
			acceptedText = true;
			Stop();
		}

		public void OnDestroy()
		{
			if (!acceptedText && textFieldUI != null)
			{
				textFieldUI.CancelTextInput();
			}
		}
	}
}
