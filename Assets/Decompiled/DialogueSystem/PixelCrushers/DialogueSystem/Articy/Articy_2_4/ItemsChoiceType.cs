using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_4
{
	[Serializable]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.4/XmlContentExport_FullProject.xsd", IncludeInSchema = false)]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	public enum ItemsChoiceType
	{
		Asset,
		Assets,
		AssetsUserFolder,
		BooleanPropertyDefinition,
		Comment,
		Condition,
		Connection,
		Dialogue,
		DialogueFragment,
		Document,
		Documents,
		DocumentsUserFolder,
		Entities,
		EntitiesUserFolder,
		Entity,
		EnumerationPropertyDefinition,
		FeatureDefinition,
		Features,
		FeaturesUserFolder,
		Flow,
		FlowFragment,
		GlobalVariables,
		Hub,
		Instruction,
		Journey,
		Journeys,
		JourneysUserFolder,
		Jump,
		LayerFolder,
		Link,
		Location,
		LocationImage,
		LocationText,
		Locations,
		LocationsUserFolder,
		NumberPropertyDefinition,
		ObjectCustomization,
		ObjectTemplateDefinition,
		ObjectTemplates,
		ObjectTemplatesUserFolder,
		Path,
		Project,
		ProjectSettings,
		PropertyTemplates,
		QueryReferenceStripPropertyDefinition,
		ReferenceSlotPropertyDefinition,
		ReferenceStripPropertyDefinition,
		ScriptPropertyDefinition,
		Spot,
		TextObject,
		TextPropertyDefinition,
		TypedObjectTemplates,
		TypedPropertyTemplates,
		TypedPropertyTemplatesUserFolder,
		VariableSet,
		Zone
	}
}
