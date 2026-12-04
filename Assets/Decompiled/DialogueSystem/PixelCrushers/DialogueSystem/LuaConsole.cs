using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/Miscellaneous/Lua Console")]
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/lua_console.html")]
	public class LuaConsole : MonoBehaviour
	{
		[Tooltip("Hold down this key and press Second Key to open console.")]
		public KeyCode firstKey = KeyCode.BackQuote;

		[Tooltip("Hold down First Key and press this key to open console.")]
		public KeyCode secondKey = KeyCode.L;

		[Tooltip("Console is visible.")]
		public bool visible;

		[Tooltip("Minimum size of console window.")]
		public Vector2 minSize = new Vector2(256f, 256f);

		[Tooltip("Max number of previous commands to remember.")]
		public int maxHistory = 20;

		[Tooltip("While open, set Time.timeScale to 0.")]
		public bool pauseGameWhileOpen;

		private List<string> history = new List<string>();

		private int historyPosition;

		private string input = string.Empty;

		private string output = string.Empty;

		private Rect windowRect = new Rect(0f, 0f, 0f, 0f);

		private Rect closeButtonRect = new Rect(0f, 0f, 0f, 0f);

		private Vector2 scrollPosition = new Vector2(0f, 0f);

		private bool isFirstKeyDown;

		private void Start()
		{
			SetVisible(visible);
		}

		private void SetVisible(bool newValue)
		{
			visible = newValue;
			if (pauseGameWhileOpen)
			{
				Time.timeScale = ((!visible) ? 1 : 0);
			}
		}

		private void OnGUI()
		{
			if (Event.current.type == EventType.KeyDown && Event.current.keyCode == firstKey)
			{
				isFirstKeyDown = true;
			}
			else if (Event.current.type == EventType.KeyUp && Event.current.keyCode == firstKey)
			{
				isFirstKeyDown = false;
			}
			if (Event.current.type == EventType.KeyDown && Event.current.keyCode == secondKey && isFirstKeyDown)
			{
				Event.current.Use();
				SetVisible(!visible);
			}
			if (visible && pauseGameWhileOpen)
			{
				Time.timeScale = 0f;
			}
			if (visible)
			{
				DrawConsole();
			}
		}

		private void DrawConsole()
		{
			if (windowRect.width <= 0f)
			{
				windowRect = DefineWindowRect();
				closeButtonRect = new Rect(windowRect.width - 30f, 2f, 26f, 16f);
			}
			windowRect = GUI.Window(0, windowRect, DrawConsoleWindow, "Lua Console");
		}

		private Rect DefineWindowRect()
		{
			float num = Mathf.Max(minSize.x, (float)Screen.width / 4f);
			float height = Mathf.Max(minSize.y, (float)Screen.height / 4f);
			return new Rect((float)Screen.width - num, 0f, num, height);
		}

		private void DrawConsoleWindow(int id)
		{
			if (IsKeyEvent(KeyCode.Return))
			{
				RunLuaCommand();
			}
			else if (IsKeyEvent(KeyCode.UpArrow))
			{
				UseHistory(-1);
			}
			else if (IsKeyEvent(KeyCode.DownArrow))
			{
				UseHistory(1);
			}
			else if (IsKeyEvent(KeyCode.Escape) || GUI.Button(closeButtonRect, "X"))
			{
				SetVisible(newValue: false);
				return;
			}
			GUI.SetNextControlName("Input");
			GUI.FocusControl("Input");
			if (string.Equals(input, "\n"))
			{
				input = string.Empty;
			}
			input = GUILayout.TextArea(input);
			scrollPosition = GUILayout.BeginScrollView(scrollPosition);
			GUILayout.Label(output);
			GUILayout.EndScrollView();
		}

		private bool IsKeyEvent(KeyCode keyCode)
		{
			if (Event.current.type == EventType.KeyDown && Event.current.keyCode == keyCode)
			{
				Event.current.Use();
				return true;
			}
			return false;
		}

		private void RunLuaCommand()
		{
			if (!string.IsNullOrEmpty(input))
			{
				try
				{
					Lua.Result result = Lua.Run(input, DialogueDebug.LogInfo);
					output = "Output: " + GetLuaResultString(result);
				}
				catch (Exception ex)
				{
					output = "Output: [Exception] " + ex.Message;
				}
				history.Add(input);
				if (history.Count >= maxHistory)
				{
					history.RemoveAt(0);
				}
				historyPosition = history.Count;
				input = string.Empty;
			}
		}

		private string GetLuaResultString(Lua.Result result)
		{
			if (!result.HasReturnValue)
			{
				return "(no return value)";
			}
			return (!result.IsTable) ? result.AsString : FormatTableResult(result);
		}

		private string FormatTableResult(Lua.Result result)
		{
			if (!result.IsTable)
			{
				return result.AsString;
			}
			LuaTableWrapper asTable = result.AsTable;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Table:\n");
			foreach (string key in asTable.Keys)
			{
				stringBuilder.Append(string.Format("[{0}]: {1}\n", new object[2]
				{
					key.ToString(),
					asTable[key.ToString()].ToString()
				}));
			}
			return stringBuilder.ToString();
		}

		private void UseHistory(int direction)
		{
			historyPosition = Mathf.Clamp(historyPosition + direction, 0, history.Count);
			input = ((history.Count <= 0 || historyPosition >= history.Count) ? string.Empty : history[historyPosition]);
		}
	}
}
