using System.Collections.Generic;
using UnityEngine;

namespace InputIcons
{
	[CreateAssetMenu(menuName = "Input Icons/LocalMultiplayerTextPromptDataSO")]
	public class II_LocalMultiplayerTextPromptDataSO : ScriptableObject
	{
		public List<II_LocalMultiplayerTextPrompt.TextPromptData> textPromptDatas = new List<II_LocalMultiplayerTextPrompt.TextPromptData>();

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
				II_LocalMultiplayerTextPrompt.TextPromptData value = textPromptDatas[id];
				II_LocalMultiplayerTextPrompt.TextPromptData value2 = textPromptDatas[id - 1];
				textPromptDatas[id - 1] = value;
				textPromptDatas[id] = value2;
			}
		}

		public void MoveDataDown(int id)
		{
			if (CanMoveDown(id) && id < textPromptDatas.Count - 1 && id != -1)
			{
				II_LocalMultiplayerTextPrompt.TextPromptData value = textPromptDatas[id];
				II_LocalMultiplayerTextPrompt.TextPromptData value2 = textPromptDatas[id + 1];
				textPromptDatas[id + 1] = value;
				textPromptDatas[id] = value2;
			}
		}
	}
}
