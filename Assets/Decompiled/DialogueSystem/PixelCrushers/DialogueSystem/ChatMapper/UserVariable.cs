using System.Collections.Generic;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.ChatMapper
{
	public class UserVariable
	{
		[XmlArrayItem("Field")]
		[XmlArray("Fields")]
		public List<Field> Fields = new List<Field>();
	}
}
