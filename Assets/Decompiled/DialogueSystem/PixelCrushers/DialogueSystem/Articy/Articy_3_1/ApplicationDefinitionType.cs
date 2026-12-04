using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_3_1
{
	[Serializable]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/3.1/XmlContentExport_FullProject.xsd")]
	[GeneratedCode("xsd", "4.6.1055.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class ApplicationDefinitionType
	{
		private string nameField;

		private string commandField;

		private string workingDirectoryField;

		public string Name
		{
			get
			{
				return nameField;
			}
			set
			{
				nameField = value;
			}
		}

		public string Command
		{
			get
			{
				return commandField;
			}
			set
			{
				commandField = value;
			}
		}

		public string WorkingDirectory
		{
			get
			{
				return workingDirectoryField;
			}
			set
			{
				workingDirectoryField = value;
			}
		}
	}
}
