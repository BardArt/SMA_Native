using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_3_1
{
	[Serializable]
	[GeneratedCode("xsd", "4.6.1055.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/3.1/XmlContentExport_FullProject.xsd")]
	public class ErrorEntryType
	{
		private ErrorSeverityType severityField;

		private string valueField;

		[XmlAttribute]
		[DefaultValue(ErrorSeverityType.Soft)]
		public ErrorSeverityType Severity
		{
			get
			{
				return severityField;
			}
			set
			{
				severityField = value;
			}
		}

		[XmlText]
		public string Value
		{
			get
			{
				return valueField;
			}
			set
			{
				valueField = value;
			}
		}

		public ErrorEntryType()
		{
			severityField = ErrorSeverityType.Soft;
		}
	}
}
