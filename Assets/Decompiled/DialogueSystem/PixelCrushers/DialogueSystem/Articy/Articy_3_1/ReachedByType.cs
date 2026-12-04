using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_3_1
{
	[Serializable]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/3.1/XmlContentExport_FullProject.xsd")]
	[GeneratedCode("xsd", "4.6.1055.0")]
	public enum ReachedByType
	{
		Invalid,
		JourneyStart,
		Skip,
		Next,
		Submerge,
		Emerge,
		Branch,
		EndPoint
	}
}
