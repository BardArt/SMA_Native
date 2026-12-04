using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_1_4
{
	[Serializable]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/1.4/XmlContentExport_FullProject.xsd")]
	public class ObjectType
	{
		private object[] itemsField;

		private int countField;

		private string typeField;

		private int allowUnsetTemplateField;

		private int allowAllTemplatesField;

		[XmlElement("AllowedTemplate", typeof(AllowedTemplate))]
		[XmlElement("AllowedCategory", typeof(AllowedCategory))]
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
