using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_3_1
{
	[Serializable]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/3.1/XmlContentExport_FullProject.xsd")]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.1055.0")]
	public class ContentType
	{
		private object[] itemsField;

		private ItemsChoiceType[] itemsElementNameField;

		[XmlElement("QueryReferenceStripPropertyDefinition", typeof(QueryReferenceStripPropertyDefinitionType))]
		[XmlElement("ReferenceSlotPropertyDefinition", typeof(ReferenceSlotPropertyDefinitionType))]
		[XmlElement("ReferenceStripPropertyDefinition", typeof(ReferenceStripPropertyDefinitionType))]
		[XmlElement("Journeys", typeof(SystemFolderType))]
		[XmlElement("LayerFolder", typeof(LayerFolderType))]
		[XmlElement("PropertyTemplates", typeof(SystemFolderType))]
		[XmlElement("Link", typeof(LinkType))]
		[XmlElement("ProjectSettings", typeof(ProjectSettingsType))]
		[XmlElement("ScriptPropertyDefinition", typeof(ScriptPropertyDefinitionType))]
		[XmlElement("Project", typeof(ProjectType))]
		[XmlElement("Journey", typeof(JourneyType))]
		[XmlElement("Connection", typeof(ConnectionType))]
		[XmlElement("Spot", typeof(SpotType))]
		[XmlElement("TextObject", typeof(TextObjectType))]
		[XmlElement("Location", typeof(LocationType))]
		[XmlElement("TextPropertyDefinition", typeof(TextPropertyDefinitionType))]
		[XmlElement("TypedObjectTemplates", typeof(SystemFolderType))]
		[XmlElement("TypedPropertyTemplates", typeof(SystemFolderType))]
		[XmlElement("TypedPropertyTemplatesUserFolder", typeof(UserFolderType))]
		[XmlElement("LocationImage", typeof(LocationImageType))]
		[XmlElement("Jump", typeof(JumpType))]
		[XmlElement("Hub", typeof(HubType))]
		[XmlElement("GlobalVariables", typeof(SystemFolderType))]
		[XmlElement("VariableSet", typeof(VariableSetType))]
		[XmlElement("Zone", typeof(ZoneType))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("FlowFragment", typeof(FlowFragmentType))]
		[XmlElement("LocationText", typeof(LocationTextType))]
		[XmlElement("Path", typeof(PathType))]
		[XmlElement("DialogueFragment", typeof(DialogueFragmentType))]
		[XmlElement("Flow", typeof(SystemFolderType))]
		[XmlElement("FeaturesUserFolder", typeof(UserFolderType))]
		[XmlElement("Features", typeof(SystemFolderType))]
		[XmlElement("Locations", typeof(SystemFolderType))]
		[XmlElement("FeatureDefinition", typeof(FeatureDefinitionType))]
		[XmlElement("JourneysUserFolder", typeof(UserFolderType))]
		[XmlElement("Comment", typeof(CommentType))]
		[XmlElement("BooleanPropertyDefinition", typeof(BooleanPropertyDefinitionType))]
		[XmlElement("AssetsUserFolder", typeof(UserFolderType))]
		[XmlElement("Assets", typeof(SystemFolderType))]
		[XmlElement("Asset", typeof(AssetType))]
		[XmlElement("LocationsUserFolder", typeof(UserFolderType))]
		[XmlElement("Instruction", typeof(InstructionType))]
		[XmlElement("Condition", typeof(ConditionType))]
		[XmlElement("Document", typeof(DocumentType))]
		[XmlElement("Documents", typeof(SystemFolderType))]
		[XmlElement("ObjectTemplatesUserFolder", typeof(UserFolderType))]
		[XmlElement("ObjectTemplates", typeof(SystemFolderType))]
		[XmlElement("ObjectTemplateDefinition", typeof(ObjectTemplateDefinitionType))]
		[XmlElement("ObjectCustomization", typeof(SystemFolderType))]
		[XmlElement("Dialogue", typeof(DialogueType))]
		[XmlElement("DocumentsUserFolder", typeof(UserFolderType))]
		[XmlElement("EnumerationPropertyDefinition", typeof(EnumerationPropertyDefinitionType))]
		[XmlElement("Entities", typeof(SystemFolderType))]
		[XmlElement("EntitiesUserFolder", typeof(UserFolderType))]
		[XmlElement("Entity", typeof(EntityType))]
		[XmlElement("NumberPropertyDefinition", typeof(NumberPropertyDefinitionType))]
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

		[XmlElement("ItemsElementName")]
		[XmlIgnore]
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
