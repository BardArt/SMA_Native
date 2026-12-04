using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class ToDoList : MonoBehaviour
{
	[Serializable]
	public class TextObject
	{
		public enum State
		{
			Default,
			Bug,
			Active,
			Finished
		}

		public string s = "empty content item";

		public State state;

		public bool show = true;

		public bool deleteQuestion;
	}

	public string title = "LIST TITLE";

	public List<TextObject> textList = new List<TextObject>();

	private void Awake()
	{
		if (textList.Count == 0)
		{
			TextObject item = new TextObject();
			textList.Add(item);
		}
	}

	public void CreateNewText()
	{
		textList.Add(new TextObject());
	}

	public void RequestDelete(int id)
	{
		textList[id].deleteQuestion = true;
	}

	public void DeleteText(int id)
	{
		textList.Remove(textList[id]);
	}

	public void SortText()
	{
		for (int i = 0; i < textList.Count - 1; i++)
		{
			for (int j = 0; j < textList.Count - 1; j++)
			{
				TextObject textObject = null;
				if (textList[j].state > textList[j + 1].state)
				{
					textObject = textList[j];
					textList[j] = textList[j + 1];
					textList[j + 1] = textObject;
				}
			}
		}
	}

	public void MoveUp(int id)
	{
		TextObject value = textList[id];
		textList[id] = textList[id - 1];
		textList[id - 1] = value;
	}

	public void MoveDown(int id)
	{
		TextObject value = textList[id];
		textList[id] = textList[id + 1];
		textList[id + 1] = value;
	}
}
