using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_3_1
{
	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.1055.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/3.1/XmlContentExport_FullProject.xsd")]
	public class PropertyDefinitionsType
	{
		private PropertyDefinitionRefType[] propertyDefinitionRefField;

		private int countField;

		[XmlElement("PropertyDefinitionRef")]
		public PropertyDefinitionRefType[] PropertyDefinitionRef
		{
			get
			{
				return propertyDefinitionRefField;
			}
			set
			{
				propertyDefinitionRefField = value;
			}
		}

		[XmlAttribute]
		public int Count
		{
			get
			{
				return countField;
			}
			set
			{
				countField = value;
			}
		}
	}
}
