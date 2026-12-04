using System;
using System.IO;
using System.Text.RegularExpressions;

namespace PixelCrushers.DialogueSystem.Articy
{
	public static class ArticyTools
	{
		private static string[] htmlTags = new string[16]
		{
			"<html>", "<head>", "<style>", "#s0", "{text-align:left;}", "#s1", "{font-size:11pt;}", "</style>", "</head>", "<body>",
			"<p id=\"s0\">", "<span id=\"s1\">", "</span>", "</p>", "</body>", "</html>"
		};

		public static bool DataContainsSchemaId(string xmlData, string schemaId)
		{
			StringReader stringReader = new StringReader(xmlData);
			if (stringReader != null)
			{
				for (int i = 0; i < 5; i++)
				{
					string text = stringReader.ReadLine();
					if (text.Contains(schemaId))
					{
						return true;
					}
				}
			}
			return false;
		}

		public static string RemoveHtml(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				string[] array = htmlTags;
				foreach (string oldValue in array)
				{
					s = s.Replace(oldValue, string.Empty);
				}
				s = s.Replace("&#39;", "'");
				s = s.Replace("&quot;", "\"");
				s = s.Replace("&amp;", "&");
				s = s.Trim();
			}
			return s;
		}

		public static bool IsQuestStateArticyPropertyName(string propertyName)
		{
			return string.Equals(propertyName, "State") || Regex.Match(propertyName, "^Entry_[0-9]+_State").Success;
		}

		public static string EnumValueToQuestState(int enumValue, string stringValue)
		{
			if (string.Equals("unassigned", stringValue, StringComparison.OrdinalIgnoreCase))
			{
				return QuestLog.StateToString(QuestState.Unassigned);
			}
			if (string.Equals("active", stringValue, StringComparison.OrdinalIgnoreCase))
			{
				return QuestLog.StateToString(QuestState.Active);
			}
			if (string.Equals("success", stringValue, StringComparison.OrdinalIgnoreCase))
			{
				return QuestLog.StateToString(QuestState.Success);
			}
			if (string.Equals("failure", stringValue, StringComparison.OrdinalIgnoreCase))
			{
				return QuestLog.StateToString(QuestState.Failure);
			}
			if (string.Equals("abandoned", stringValue, StringComparison.OrdinalIgnoreCase))
			{
				return QuestLog.StateToString(QuestState.Abandoned);
			}
			return enumValue switch
			{
				1 => QuestLog.StateToString(QuestState.Unassigned), 
				2 => QuestLog.StateToString(QuestState.Active), 
				3 => QuestLog.StateToString(QuestState.Success), 
				4 => QuestLog.StateToString(QuestState.Failure), 
				5 => QuestLog.StateToString(QuestState.Abandoned), 
				_ => QuestLog.StateToString(QuestState.Unassigned), 
			};
		}
	}
}
