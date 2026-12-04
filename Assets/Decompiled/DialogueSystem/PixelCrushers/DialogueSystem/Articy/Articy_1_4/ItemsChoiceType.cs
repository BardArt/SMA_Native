using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_1_4
{
	[Serializable]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/1.4/XmlContentExport_FullProject.xsd", IncludeInSchema = false)]
	public enum ItemsChoiceType
	{
		Asset,
		Assets,
		AssetsUserFolder,
		BooleanPropertyDefinition,
		Comment,
		Connection,
		Dialog,
		DialogFragment,
		Entities,
		EntitiesUserFolder,
		Entity,
		EnumerationPropertyDefinition,
		FeatureDefinition,
		Features,
		FeaturesUserFolder,
		FlowFragment,
		Hub,
		Journey,
		Journeys,
		JourneysUserFolder,
		Jump,
		Link,
		Location,
		Locations,
		LocationsUserFolder,
		Note,
		Notes,
		NotesUserFolder,
		NumberPropertyDefinition,
		ObjectCustomization,
		ObjectTemplateDefinition,
		ObjectTemplates,
		Path,
		Project,
		PropertyTemplates,
		ReferenceSlotPropertyDefinition,
		ReferenceStripPropertyDefinition,
		Spot,
		Stories,
		TextPropertyDefinition,
		TypedObjectTemplates,
		TypedObjectTemplatesUserFolder,
		TypedPropertyTemplates,
		TypedPropertyTemplatesUserFolder,
		Zone
	}
}
