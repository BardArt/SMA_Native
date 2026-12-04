using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_4
{
	[Serializable]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.4/XmlContentExport_FullProject.xsd")]
	[DebuggerStepThrough]
	public class JourneyMethodReturnValuesType
	{
		private string scriptTextField;

		private JourneyMethodReturnValueType[] methodValueField;

		private int countField;

		public string ScriptText
		{
			get
			{
				return scriptTextField;
			}
			set
			{
				scriptTextField = value;
			}
		}

		[XmlElement("MethodValue")]
		public JourneyMethodReturnValueType[] MethodValue
		{
			get
			{
				return methodValueField;
			}
			set
			{
				methodValueField = value;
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
