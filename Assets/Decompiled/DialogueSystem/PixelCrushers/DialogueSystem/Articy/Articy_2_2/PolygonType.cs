using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_2
{
	[Serializable]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.2/XmlContentExport_FullProject.xsd")]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	public class PolygonType
	{
		private VerticesType verticesField;

		public VerticesType Vertices
		{
			get
			{
				return verticesField;
			}
			set
			{
				verticesField = value;
			}
		}
	}
}
