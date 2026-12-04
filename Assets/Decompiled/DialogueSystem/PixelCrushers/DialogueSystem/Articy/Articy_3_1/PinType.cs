using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_3_1
{
	[Serializable]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/3.1/XmlContentExport_FullProject.xsd")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.1055.0")]
	public class PinType
	{
		private string expressionField;

		private string idField;

		private int indexField;

		private SemanticType semanticField;

		public string Expression
		{
			get
			{
				return expressionField;
			}
			set
			{
				expressionField = value;
			}
		}

		[XmlAttribute]
		public string Id
		{
			get
			{
				return idField;
			}
			set
			{
				idField = value;
			}
		}

		[XmlAttribute]
		public int Index
		{
			get
			{
				return indexField;
			}
			set
			{
				indexField = value;
			}
		}

		[XmlAttribute]
		public SemanticType Semantic
		{
			get
			{
				return semanticField;
			}
			set
			{
				semanticField = value;
			}
		}
	}
}
