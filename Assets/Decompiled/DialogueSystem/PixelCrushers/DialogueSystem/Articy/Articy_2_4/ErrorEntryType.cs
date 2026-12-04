using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_4
{
	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.4/XmlContentExport_FullProject.xsd")]
	public class ErrorEntryType
	{
		private ErrorSeverityType severityField;

		private string valueField;

		[DefaultValue(ErrorSeverityType.Soft)]
		[XmlAttribute]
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
