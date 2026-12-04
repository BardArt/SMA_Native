using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_1_4
{
	[Serializable]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/1.4/XmlContentExport_FullProject.xsd")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	public enum TypeOfJourneyPointType
	{
		FlowFragment,
		Dialog,
		DialogFragment,
		Connection,
		Pin,
		Hub,
		Jump,
		FlowConnectionSelection,
		DialogConnectionSelection,
		InputPinSelection,
		OutputPinSelection
	}
}
