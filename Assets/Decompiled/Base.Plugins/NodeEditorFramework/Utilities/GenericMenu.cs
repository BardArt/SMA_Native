using UnityEngine;

namespace NodeEditorFramework.Utilities
{
	public class GenericMenu
	{
		private static PopupMenu popup;

		public GenericMenu()
		{
			popup = new PopupMenu();
		}

		public void ShowAsContext()
		{
			popup.Show(new Rect(Event.current.mousePosition.x, Event.current.mousePosition.y, 0f, 0f));
		}

		public void AddItem(GUIContent content, bool on, PopupMenu.MenuFunctionData func, object userData)
		{
			popup.AddItem(content, on, func, userData);
		}

		public void AddItem(GUIContent content, bool on, PopupMenu.MenuFunction func)
		{
			popup.AddItem(content, on, func);
		}

		public void AddSeparator(string path)
		{
			popup.AddSeparator(path);
		}
	}
}
