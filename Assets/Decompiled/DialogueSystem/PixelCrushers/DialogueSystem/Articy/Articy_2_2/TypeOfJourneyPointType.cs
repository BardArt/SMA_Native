using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_2
{
	[Serializable]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.2/XmlContentExport_FullProject.xsd")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	public enum TypeOfJourneyPointType
	{
		FlowFragment,
		Dialogue,
		DialogueFragment,
		Connection,
		Pin,
		Hub,
		Jump,
		FlowConnectionSelection,
		DialogueConnectionSelection,
		InputPinSelection,
		OutputPinSelection,
		ConditionNode,
		OutcomeNode
	}
}
