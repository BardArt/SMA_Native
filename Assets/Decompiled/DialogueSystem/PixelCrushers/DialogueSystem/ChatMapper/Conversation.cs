using System.Collections.Generic;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.ChatMapper
{
	public class Conversation
	{
		[XmlAttribute("ID")]
		public int ID;

		[XmlAttribute("NodeColor")]
		public string NodeColor;

		[XmlAttribute("LockedMode")]
		public string LockedMode;

		[XmlArrayItem("Field")]
		[XmlArray("Fields")]
		public List<Field> Fields = new List<Field>();

		[XmlArrayItem("DialogEntry")]
		[XmlArray("DialogEntries")]
		public List<DialogEntry> DialogEntries = new List<DialogEntry>();
	}
}
