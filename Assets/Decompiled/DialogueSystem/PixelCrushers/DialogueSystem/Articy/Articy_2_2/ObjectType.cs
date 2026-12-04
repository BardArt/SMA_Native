using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_2
{
	[Serializable]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.2/XmlContentExport_FullProject.xsd")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	public class ObjectType
	{
		private object[] itemsField;

		private int countField;

		private string typeField;

		private int allowUnsetTemplateField;

		private int allowAllTemplatesField;

		[XmlElement("AllowedCategory", typeof(AllowedCategory))]
		[XmlElement("AllowedTemplate", typeof(AllowedTemplate))]
		public object[] Items
		{
			get
			{
				return itemsField;
			}
			set
			{
				itemsField = value;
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

		[XmlAttribute]
		public string Type
		{
			get
			{
				return typeField;
			}
			set
			{
				typeField = value;
			}
		}

		[XmlAttribute]
		public int AllowUnsetTemplate
		{
			get
			{
				return allowUnsetTemplateField;
			}
			set
			{
				allowUnsetTemplateField = value;
			}
		}

		[XmlAttribute]
		public int AllowAllTemplates
		{
			get
			{
				return allowAllTemplatesField;
			}
			set
			{
				allowAllTemplatesField = value;
			}
		}
	}
}
