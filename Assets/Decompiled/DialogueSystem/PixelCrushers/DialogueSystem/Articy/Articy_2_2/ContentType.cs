using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_2
{
	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.2/XmlContentExport_FullProject.xsd")]
	public class ContentType
	{
		private object[] itemsField;

		private ItemsChoiceType[] itemsElementNameField;

		[XmlElement("Project", typeof(ProjectType))]
		[XmlElement("QueryReferenceStripPropertyDefinition", typeof(QueryReferenceStripPropertyDefinitionType))]
		[XmlElement("ReferenceSlotPropertyDefinition", typeof(ReferenceSlotPropertyDefinitionType))]
		[XmlElement("ReferenceStripPropertyDefinition", typeof(ReferenceStripPropertyDefinitionType))]
		[XmlElement("Path", typeof(PathType))]
		[XmlElement("ObjectTemplatesUserFolder", typeof(UserFolderType))]
		[XmlElement("ObjectTemplates", typeof(SystemFolderType))]
		[XmlElement("ObjectTemplateDefinition", typeof(ObjectTemplateDefinitionType))]
		[XmlElement("ObjectCustomization", typeof(SystemFolderType))]
		[XmlElement("NumberPropertyDefinition", typeof(NumberPropertyDefinitionType))]
		[XmlElement("ScriptPropertyDefinition", typeof(ScriptPropertyDefinitionType))]
		[XmlElement("Spot", typeof(SpotType))]
		[XmlElement("TextObject", typeof(TextObjectType))]
		[XmlElement("LocationsUserFolder", typeof(UserFolderType))]
		[XmlElement("TextPropertyDefinition", typeof(TextPropertyDefinitionType))]
		[XmlElement("TypedObjectTemplates", typeof(SystemFolderType))]
		[XmlElement("TypedPropertyTemplates", typeof(SystemFolderType))]
		[XmlElement("Locations", typeof(SystemFolderType))]
		[XmlElement("LocationGroup", typeof(LocationGroupType))]
		[XmlElement("Location", typeof(LocationType))]
		[XmlElement("TypedPropertyTemplatesUserFolder", typeof(UserFolderType))]
		[XmlElement("VariableSet", typeof(VariableSetType))]
		[XmlElement("Zone", typeof(ZoneType))]
		[XmlElement("Entity", typeof(EntityType))]
		[XmlElement("EntitiesUserFolder", typeof(UserFolderType))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("DocumentsUserFolder", typeof(UserFolderType))]
		[XmlElement("Link", typeof(LinkType))]
		[XmlElement("Asset", typeof(AssetType))]
		[XmlElement("Jump", typeof(JumpType))]
		[XmlElement("JourneysUserFolder", typeof(UserFolderType))]
		[XmlElement("Journeys", typeof(SystemFolderType))]
		[XmlElement("Assets", typeof(SystemFolderType))]
		[XmlElement("Entities", typeof(SystemFolderType))]
		[XmlElement("Journey", typeof(JourneyType))]
		[XmlElement("Instruction", typeof(InstructionType))]
		[XmlElement("Hub", typeof(HubType))]
		[XmlElement("AssetsUserFolder", typeof(UserFolderType))]
		[XmlElement("BooleanPropertyDefinition", typeof(BooleanPropertyDefinitionType))]
		[XmlElement("Documents", typeof(SystemFolderType))]
		[XmlElement("Comment", typeof(CommentType))]
		[XmlElement("GlobalVariables", typeof(SystemFolderType))]
		[XmlElement("EnumerationPropertyDefinition", typeof(EnumerationPropertyDefinitionType))]
		[XmlElement("Flow", typeof(SystemFolderType))]
		[XmlElement("Condition", typeof(ConditionType))]
		[XmlElement("Connection", typeof(ConnectionType))]
		[XmlElement("Document", typeof(DocumentType))]
		[XmlElement("DialogueFragment", typeof(DialogueFragmentType))]
		[XmlElement("FeaturesUserFolder", typeof(UserFolderType))]
		[XmlElement("FeatureDefinition", typeof(FeatureDefinitionType))]
		[XmlElement("Features", typeof(SystemFolderType))]
		[XmlElement("Dialogue", typeof(DialogueType))]
		[XmlElement("PropertyTemplates", typeof(SystemFolderType))]
		[XmlElement("FlowFragment", typeof(FlowFragmentType))]
		public object[] Items
		{
			get
			{
				return itemsField;
			}
			set
			{
				itemsField = value;
			}
		}

		[XmlIgnore]
		[XmlElement("ItemsElementName")]
		public ItemsChoiceType[] ItemsElementName
		{
			get
			{
				return itemsElementNameField;
			}
			set
			{
				itemsElementNameField = value;
			}
		}
	}
}
