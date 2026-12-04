using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class DialogueSystemTValleTools_Find : AplicableCustomMonobehaviour
	{
		public DialogueDatabase dialogueDatabase;

		[ConversationPopup(false)]
		public string[] conversations;

		public bool buscarEnTodasLasConversaciones;

		public bool ignoreCase;

		[TextArea]
		public string toFind;

		[Space]
		[TextArea]
		public string replaceWith;

		public bool replaceMenuOrDialogue;

		public bool replaceSequence;

		public bool replaceConditionOrScript;

		public void Find(string ToFind, string ReplaceWith, bool replace, bool buscarSoloUnaPalabra, StringBuilder hitsToPrint = null)
		{
			if (string.IsNullOrWhiteSpace(ToFind))
			{
				return;
			}
			RegexOptions options = (ignoreCase ? RegexOptions.IgnoreCase : RegexOptions.None);
			string pattern = ((!buscarSoloUnaPalabra) ? Regex.Escape(ToFind) : ("(?i)\\b" + Regex.Escape(ToFind) + "\\b"));
			Dictionary<DialogueEntry, Conversation> conversationDeEntry = new Dictionary<DialogueEntry, Conversation>();
			Dictionary<DialogueEntry, string> titleDeEntry = new Dictionary<DialogueEntry, string>();
			List<DialogueEntry> entrys = new List<DialogueEntry>();
			Dictionary<Field, DialogueEntry> entryTheField = new Dictionary<Field, DialogueEntry>();
			HashSet<(Conversation, DialogueEntry, string, string)> hashSet = new HashSet<(Conversation, DialogueEntry, string, string)>();
			if (!buscarEnTodasLasConversaciones)
			{
				string[] array = conversations;
				foreach (string conversationTitle in array)
				{
					Conversation conver = dialogueDatabase.GetConversation(conversationTitle);
					conver.dialogueEntries.ForEach(delegate(DialogueEntry e)
					{
						conversationDeEntry.Add(e, conver);
					});
					conver.dialogueEntries.ForEach(delegate(DialogueEntry e)
					{
						titleDeEntry.Add(e, e.isGroup ? e.fields.FirstOrDefault((Field f) => f.title == "Title").value : e.fields.FirstOrDefault((Field f) => f.title == "Dialogue Text").value);
					});
					conver.dialogueEntries.ForEach(delegate(DialogueEntry e)
					{
						entrys.Add(e);
					});
				}
			}
			else
			{
				foreach (Conversation conver2 in dialogueDatabase.conversations)
				{
					conver2.dialogueEntries.ForEach(delegate(DialogueEntry e)
					{
						conversationDeEntry.Add(e, conver2);
					});
					conver2.dialogueEntries.ForEach(delegate(DialogueEntry e)
					{
						titleDeEntry.Add(e, e.fields.FirstOrDefault((Field f) => f.title == "Title").value);
					});
					conver2.dialogueEntries.ForEach(delegate(DialogueEntry e)
					{
						entrys.Add(e);
					});
				}
			}
			foreach (DialogueEntry entry in entrys)
			{
				entry.fields.ForEach(delegate(Field f)
				{
					entryTheField.Add(f, entry);
				});
				foreach (Field field in entry.fields)
				{
					if (ignoreCase)
					{
						if (!string.IsNullOrEmpty(field.value) && Regex.IsMatch(field.value, pattern, options))
						{
							hashSet.Add((conversationDeEntry[entry], entry, field.title, field.value));
						}
					}
					else if (!string.IsNullOrEmpty(field.value) && Regex.IsMatch(field.value, pattern, options))
					{
						hashSet.Add((conversationDeEntry[entry], entry, field.title, field.value));
					}
				}
				if (ignoreCase)
				{
					if (entry?.conditionsString != null && Regex.IsMatch(entry.conditionsString, pattern, options))
					{
						hashSet.Add((conversationDeEntry[entry], entry, "conditionsString", entry.conditionsString));
					}
					if (entry?.userScript != null && Regex.IsMatch(entry.userScript, pattern, options))
					{
						hashSet.Add((conversationDeEntry[entry], entry, "userScript", entry.userScript));
					}
				}
				else
				{
					if (entry?.conditionsString != null && Regex.IsMatch(entry.conditionsString, pattern, options))
					{
						hashSet.Add((conversationDeEntry[entry], entry, "conditionsString", entry.conditionsString));
					}
					if (entry?.userScript != null && Regex.IsMatch(entry.userScript, pattern, options))
					{
						hashSet.Add((conversationDeEntry[entry], entry, "userScript", entry.userScript));
					}
				}
			}
			if (hashSet.Count == 0)
			{
				Debug.Log("None were found");
				return;
			}
			if (hitsToPrint != null)
			{
				foreach (var item3 in hashSet)
				{
					hitsToPrint.Append(item3.Item4);
					hitsToPrint.Append("\n");
				}
			}
			foreach (var item4 in hashSet)
			{
				DialogueEntry item = item4.Item2;
				string text = titleDeEntry[item];
				var (conversation, _, _, _) = item4;
				Debug.Log(conversation.Title + "->[" + item.id + "]" + text + "->" + item4.Item3 + " data:\n" + item4.Item4);
			}
			if (!replace)
			{
				return;
			}
			foreach (var item5 in hashSet)
			{
				DialogueEntry item2 = item5.Item2;
				_ = titleDeEntry[item2];
				if (replaceMenuOrDialogue)
				{
					string menuText = item2.MenuText;
					item2.MenuText = Regex.Replace(menuText, pattern, (Match m) => ApplyCase(m.Value, ReplaceWith), options);
					Debug.Log(menuText + "-> " + item2.MenuText);
					string dialogueText = item2.DialogueText;
					item2.DialogueText = Regex.Replace(dialogueText, pattern, (Match m) => ApplyCase(m.Value, ReplaceWith), options);
					Debug.Log(dialogueText + "-> " + item2.DialogueText);
				}
				if (replaceSequence)
				{
					string sequence = item2.Sequence;
					item2.Sequence = Regex.Replace(sequence, pattern, (Match m) => ApplyCase(m.Value, ReplaceWith), options);
					Debug.Log(sequence + "-> " + item2.Sequence);
				}
				if (replaceConditionOrScript)
				{
					string conditionsString = item2.conditionsString;
					item2.conditionsString = Regex.Replace(conditionsString, pattern, (Match m) => ApplyCase(m.Value, ReplaceWith), options);
					Debug.Log(conditionsString + "-> " + item2.conditionsString);
					string userScript = item2.userScript;
					item2.userScript = Regex.Replace(userScript, pattern, (Match m) => ApplyCase(m.Value, ReplaceWith), options);
					Debug.Log(userScript + "-> " + item2.userScript);
				}
			}
		}

		private string ApplyCase(string original, string replacement)
		{
			if (string.IsNullOrEmpty(original))
			{
				return replacement;
			}
			if (original == original.ToLower())
			{
				return replacement.ToLower();
			}
			if (original == original.ToUpper())
			{
				return replacement.ToUpper();
			}
			if (char.IsUpper(original[0]))
			{
				return char.ToUpper(replacement[0]) + replacement.Substring(1);
			}
			return replacement;
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Find"
			};
		}

		protected override void OnAplicar()
		{
			Find(toFind, replaceWith, replace: false, buscarSoloUnaPalabra: false);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Find Una Sola Palabra"
			};
		}

		protected override void OnAplicar2()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Find(toFind, replaceWith, replace: false, buscarSoloUnaPalabra: true, stringBuilder);
			HandleTextFile.WriteTextFile("DEBUG_PRINT/EncontradosEnDialogos.txt", stringBuilder.ToString());
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Find And Replace",
				confirmar = true
			};
		}

		protected override void OnAplicar3()
		{
			Find(toFind, replaceWith, replace: true, buscarSoloUnaPalabra: false);
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Find And Replace (Multiples)",
				confirmar = true
			};
		}

		protected override void OnAplicar4()
		{
			string[] array = toFind.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = replaceWith.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != array2.Length)
			{
				Debug.LogError("no se pudo");
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				string text2 = array2[i];
				Find(char.ToUpper(text[0]) + text.Substring(1), char.ToUpper(text2[0]) + text2.Substring(1), replace: true, buscarSoloUnaPalabra: true);
			}
		}
	}
}
