using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class FormattedText
	{
		public const int NoAssignedPosition = -1;

		public const int NoPicOverride = 0;

		public static readonly FormattedText empty = new FormattedText();

		public static readonly Emphasis[] noEmphases = new Emphasis[0];

		public string text { get; set; }

		public Emphasis[] emphases { get; set; }

		public bool italic { get; set; }

		public int position { get; set; }

		public bool forceMenu { get; set; }

		public int pic { get; set; }

		public int picActor { get; set; }

		public int picConversant { get; set; }

		public string variableInputPrompt { get; set; }

		public bool hasVariableInputPrompt => !string.IsNullOrEmpty(variableInputPrompt);

		public FormattedText(string text = null, Emphasis[] emphases = null, bool italic = false, int position = -1, bool forceMenu = true, int pic = 0, int picActor = 0, int picConversant = 0, string variableInputPrompt = null)
		{
			this.text = text ?? string.Empty;
			this.emphases = emphases ?? noEmphases;
			this.italic = italic;
			this.position = position;
			this.forceMenu = forceMenu;
			this.pic = pic;
			this.picActor = picActor;
			this.picConversant = picConversant;
			this.variableInputPrompt = variableInputPrompt;
		}

		public static FormattedText Parse(string rawText, EmphasisSetting[] emphasisSettings)
		{
			string text = rawText ?? string.Empty;
			ReplaceLuaTags(ref text);
			string text2 = ExtractVariableInputPrompt(ref text);
			ReplaceVarTags(ref text);
			ReplacePipes(ref text);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (text.Contains("[pic"))
			{
				num = ExtractPicTag("\\[pic=[0-9a-zA-z_]+\\]", ref text);
				num2 = ExtractPicTag("\\[pica=[0-9a-zA-z_]+\\]", ref text);
				num3 = ExtractPicTag("\\[picc=[0-9a-zA-z_]+\\]", ref text);
			}
			bool flag = ExtractTag("[a]", ref text);
			bool flag2 = ExtractTag("[f]", ref text);
			int num4 = ExtractPositionTag(ref text);
			Emphasis[] array = ((!DialogueManager.Instance.displaySettings.subtitleSettings.richTextEmphases) ? ExtractEmphasisTags(ref text, emphasisSettings) : ReplaceEmphasisTagsWithRichText(ref text, emphasisSettings));
			return new FormattedText(text, array, flag, num4, flag2, num, num2, num3, text2);
		}

		public static string ParseCode(string rawText)
		{
			string text = rawText ?? string.Empty;
			if (text.Contains("["))
			{
				ReplaceLuaTags(ref text);
				ReplaceVarTags(ref text);
			}
			return text;
		}

		private static void ReplacePipes(ref string text)
		{
			if (text.Contains("|"))
			{
				text = text.Replace("|", "\n");
			}
		}

		private static void ReplaceLuaTags(ref string text)
		{
			if (!text.Contains("[lua("))
			{
				return;
			}
			Regex regex = new Regex("\\[lua\\((?!lua).*\\)\\]");
			int num = text.Length - 1;
			int num2 = 0;
			while (num >= 0 && num2 < 100)
			{
				num2++;
				int num3 = text.LastIndexOf("[lua(", num, StringComparison.OrdinalIgnoreCase);
				num = num3 - 1;
				if (num3 < 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num3);
				string input = text.Substring(num3);
				string text3 = regex.Replace(input, delegate(Match match)
				{
					string text4 = match.Value.Substring(5, match.Value.Length - 7).Trim();
					if (!text4.StartsWith("return "))
					{
						text4 = "return " + text4;
					}
					try
					{
						return Lua.Run(text4, DialogueDebug.LogInfo).AsString;
					}
					catch (Exception)
					{
						if (DialogueDebug.LogWarnings)
						{
							Debug.LogWarning(string.Format("{0}: Lua failed: '{1}'", new object[2] { "Dialogue System", text4 }));
						}
						return string.Empty;
					}
				});
				text = text2 + text3;
			}
		}

		private static void ReplaceVarTags(ref string text)
		{
			if (!text.Contains("[var="))
			{
				return;
			}
			Regex regex = new Regex("\\[var=[^\\]]*\\]");
			int num = text.Length - 1;
			int num2 = 0;
			while (num >= 0 && num2 < 100)
			{
				num2++;
				int num3 = text.LastIndexOf("[var=", num, StringComparison.OrdinalIgnoreCase);
				num = num3 - 1;
				if (num3 < 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num3);
				string input = text.Substring(num3);
				string text3 = regex.Replace(input, delegate(Match match)
				{
					string text4 = match.Value.Substring(5, match.Value.Length - 6).Trim();
					try
					{
						return DialogueLua.GetVariable(text4).AsString;
					}
					catch (Exception)
					{
						if (DialogueDebug.LogWarnings)
						{
							Debug.LogWarning(string.Format("{0}: Failed to get variable: '{1}'", new object[2] { "Dialogue System", text4 }));
						}
						return string.Empty;
					}
				});
				text = text2 + text3;
			}
		}

		private static string ExtractVariableInputPrompt(ref string text)
		{
			string varName = string.Empty;
			if (text.Contains("[var=?"))
			{
				Regex regex = new Regex("\\[var=\\?.*\\]");
				int num = text.Length - 1;
				int num2 = 0;
				while (num >= 0 && num2 < 100)
				{
					num2++;
					int num3 = text.LastIndexOf("[var=?", num, StringComparison.OrdinalIgnoreCase);
					num = num3 - 1;
					if (num3 >= 0)
					{
						string text2 = text.Substring(0, num3);
						string input = text.Substring(num3);
						string text3 = regex.Replace(input, delegate(Match match)
						{
							varName = match.Value.Substring(6, match.Value.Length - 7).Trim();
							return string.Empty;
						});
						text = text2 + text3;
					}
				}
			}
			return varName;
		}

		private static bool ExtractTag(string tag, ref string text)
		{
			bool flag = text.Contains(tag);
			if (flag)
			{
				text = text.Replace(tag, string.Empty);
			}
			return flag;
		}

		private static int ExtractPositionTag(ref string text)
		{
			int position = -1;
			if (text.Contains("[position "))
			{
				Regex regex = new Regex("\\[position\\s+[0-9]+\\]");
				text = regex.Replace(text, delegate(Match match)
				{
					string s = match.Value.Substring(10, 1);
					int.TryParse(s, out position);
					return string.Empty;
				});
			}
			return position;
		}

		private static int ExtractPicTag(string tagRegex, ref string text)
		{
			int index = 0;
			Regex regex = new Regex(tagRegex);
			text = regex.Replace(text, delegate(Match match)
			{
				int num = match.Value.IndexOf('=') + 1;
				string text2 = match.Value.Substring(num, match.Value.Length - (num + 1));
				if (!int.TryParse(text2, out index))
				{
					index = DialogueLua.GetVariable(text2).AsInt;
				}
				return string.Empty;
			});
			return index;
		}

		private static Emphasis[] ExtractEmphasisTags(ref string text, EmphasisSetting[] emphasisSettings)
		{
			List<Emphasis> emphases = new List<Emphasis>();
			if (text.Contains("[em"))
			{
				Regex regex = new Regex("\\[\\/?em[1-4]\\]");
				text = regex.Replace(text, delegate(Match match)
				{
					string s = match.Value.Substring(match.Value.Length - 2, 1);
					int result = 1;
					int.TryParse(s, out result);
					result--;
					if (emphasisSettings != null && 0 <= result && result < emphasisSettings.Length)
					{
						Emphasis item = new Emphasis(0, int.MaxValue, emphasisSettings[result].color, emphasisSettings[result].bold, emphasisSettings[result].italic, emphasisSettings[result].underline);
						emphases.Clear();
						emphases.Add(item);
					}
					return string.Empty;
				});
			}
			return emphases.ToArray();
		}

		private static Emphasis[] ReplaceEmphasisTagsWithRichText(ref string text, EmphasisSetting[] emphasisSettings)
		{
			if (text.Contains("[em"))
			{
				for (int i = 0; i < 4; i++)
				{
					string text2 = $"[em{i + 1}]";
					string oldValue = $"[/em{i + 1}]";
					if (text.Contains(text2))
					{
						string newValue = string.Format("{0}{1}<color={2}>", new object[3]
						{
							(!emphasisSettings[i].bold) ? string.Empty : "<b>",
							(!emphasisSettings[i].italic) ? string.Empty : "<i>",
							Tools.ToWebColor(emphasisSettings[i].color)
						});
						string newValue2 = string.Format("</color>{0}{1}", new object[2]
						{
							(!emphasisSettings[i].italic) ? string.Empty : "</i>",
							(!emphasisSettings[i].bold) ? string.Empty : "</b>"
						});
						text = text.Replace(text2, newValue).Replace(oldValue, newValue2);
					}
				}
			}
			return new Emphasis[0];
		}

		public static FontStyle GetFontStyle(Emphasis emphasis)
		{
			if (emphasis.bold && emphasis.italic)
			{
				return FontStyle.BoldAndItalic;
			}
			if (emphasis.bold)
			{
				return FontStyle.Bold;
			}
			if (emphasis.italic)
			{
				return FontStyle.Italic;
			}
			return FontStyle.Normal;
		}
	}
}
