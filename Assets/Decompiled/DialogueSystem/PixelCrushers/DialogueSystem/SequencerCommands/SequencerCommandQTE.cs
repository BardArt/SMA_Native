using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandQTE : SequencerCommand
	{
		private int index;

		private float stopTime;

		private string button;

		private string variableName;

		private string variableQTEValue;

		private FieldType variableType;

		public void Start()
		{
			index = GetParameterAsInt(0);
			DialogueManager.DialogueUI.ShowQTEIndicator(index);
			button = ((index >= DialogueManager.DisplaySettings.inputSettings.qteButtons.Length) ? null : DialogueManager.DisplaySettings.inputSettings.qteButtons[index]);
			float parameterAsFloat = GetParameterAsFloat(1, 0f);
			stopTime = DialogueTime.time + parameterAsFloat;
			variableName = GetParameter(2);
			variableQTEValue = GetParameter(3);
			variableType = GetVariableType();
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: QTE(index={1}, {2}sec, {3}, {4})", "Dialogue System", index, parameterAsFloat, variableName, variableQTEValue));
			}
			Lua.Run($"Variable[\"{variableName}\"] = \"\"", DialogueDebug.LogInfo);
		}

		private FieldType GetVariableType()
		{
			if (string.Compare(variableQTEValue, "true", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(variableQTEValue, "false", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return FieldType.Boolean;
			}
			if (float.TryParse(variableQTEValue, out var _))
			{
				return FieldType.Number;
			}
			return FieldType.Text;
		}

		public void Update()
		{
			if (!string.IsNullOrEmpty(button) && DialogueManager.GetInputButtonDown(button))
			{
				Lua.Run(string.Format("Variable[\"{0}\"] = {1}", new object[2]
				{
					variableName,
					DialogueLua.ValueAsString(variableType, variableQTEValue)
				}), DialogueDebug.LogInfo);
				DialogueManager.Instance.SendMessage("OnConversationContinueAll", SendMessageOptions.DontRequireReceiver);
				Stop();
			}
			else if (DialogueTime.time >= stopTime)
			{
				Stop();
			}
		}

		public void OnDestroy()
		{
			DialogueManager.DialogueUI.HideQTEIndicator(index);
		}
	}
}
