using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_4
{
	[Serializable]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.4/XmlContentExport_FullProject.xsd")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	public class LinkStyleType
	{
		private LinkStyleKindType kindField;

		private SizeNamesType sizeField;

		[XmlAttribute]
		public LinkStyleKindType Kind
		{
			get
			{
				return kindField;
			}
			set
			{
				kindField = value;
			}
		}

		[XmlAttribute]
		public SizeNamesType Size
		{
			get
			{
				return sizeField;
			}
			set
			{
				sizeField = value;
			}
		}
	}
}
