using System.Collections.Generic;
using UnityEngine;

namespace InputIcons
{
	[CreateAssetMenu(menuName = "Input Icons/TextPromptDataSO")]
	public class II_TextPromptDataSO : ScriptableObject
	{
		public List<II_TextPrompt.TextPromptData> textPromptDatas = new List<II_TextPrompt.TextPromptData>();

		public bool CanMoveUp(int id)
		{
			if (id < 0)
			{
				return false;
			}
			if (id > textPromptDatas.Count - 1)
			{
				return false;
			}
			return true;
		}

		public bool CanMoveDown(int id)
		{
			if (id < 1)
			{
				return false;
			}
			if (id > textPromptDatas.Count - 2)
			{
				return false;
			}
			return true;
		}

		public void MoveDataUp(int id)
		{
			if (CanMoveUp(id) && id > 0)
			{
				II_TextPrompt.TextPromptData value = textPromptDatas[id];
				II_TextPrompt.TextPromptData value2 = textPromptDatas[id - 1];
				textPromptDatas[id - 1] = value;
				textPromptDatas[id] = value2;
			}
		}

		public void MoveDataDown(int id)
		{
			if (CanMoveDown(id) && id < textPromptDatas.Count - 1 && id != -1)
			{
				II_TextPrompt.TextPromptData value = textPromptDatas[id];
				II_TextPrompt.TextPromptData value2 = textPromptDatas[id + 1];
				textPromptDatas[id + 1] = value;
				textPromptDatas[id] = value2;
			}
		}
	}
}
