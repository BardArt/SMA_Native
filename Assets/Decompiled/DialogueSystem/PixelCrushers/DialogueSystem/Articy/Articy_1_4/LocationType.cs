using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_1_4
{
	[Serializable]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/1.4/XmlContentExport_FullProject.xsd")]
	[DebuggerStepThrough]
	public class LocationType
	{
		private LocalizableTextType displayNameField;

		private LocalizableTextType textField;

		private string colorField;

		private string technicalNameField;

		private string externalIdField;

		private string shortIdField;

		private FeaturesType featuresField;

		private ReferencesType referencesField;

		private PreviewImageType previewImageField;

		private ReferenceType backgroundImageField;

		private short backgroundWidthField;

		private bool backgroundWidthFieldSpecified;

		private short backgroundHeightField;

		private bool backgroundHeightFieldSpecified;

		private string guidField;

		private string objectTemplateReferenceField;

		private string objectTemplateReferenceNameField;

		public LocalizableTextType DisplayName
		{
			get
			{
				return displayNameField;
			}
			set
			{
				displayNameField = value;
			}
		}

		public LocalizableTextType Text
		{
			get
			{
				return textField;
			}
			set
			{
				textField = value;
			}
		}

		public string Color
		{
			get
			{
				return colorField;
			}
			set
			{
				colorField = value;
			}
		}

		[XmlElement(DataType = "token")]
		public string TechnicalName
		{
			get
			{
				return technicalNameField;
			}
			set
			{
				technicalNameField = value;
			}
		}

		public string ExternalId
		{
			get
			{
				return externalIdField;
			}
			set
			{
				externalIdField = value;
			}
		}

		public string ShortId
		{
			get
			{
				return shortIdField;
			}
			set
			{
				shortIdField = value;
			}
		}

		public FeaturesType Features
		{
			get
			{
				return featuresField;
			}
			set
			{
				featuresField = value;
			}
		}

		public ReferencesType References
		{
			get
			{
				return referencesField;
			}
			set
			{
				referencesField = value;
			}
		}

		public PreviewImageType PreviewImage
		{
			get
			{
				return previewImageField;
			}
			set
			{
				previewImageField = value;
			}
		}

		public ReferenceType BackgroundImage
		{
			get
			{
				return backgroundImageField;
			}
			set
			{
				backgroundImageField = value;
			}
		}

		public short BackgroundWidth
		{
			get
			{
				return backgroundWidthField;
			}
			set
			{
				backgroundWidthField = value;
			}
		}

		[XmlIgnore]
		public bool BackgroundWidthSpecified
		{
			get
			{
				return backgroundWidthFieldSpecified;
			}
			set
			{
				backgroundWidthFieldSpecified = value;
			}
		}

		public short BackgroundHeight
		{
			get
			{
				return backgroundHeightField;
			}
			set
			{
				backgroundHeightField = value;
			}
		}

		[XmlIgnore]
		public bool BackgroundHeightSpecified
		{
			get
			{
				return backgroundHeightFieldSpecified;
			}
			set
			{
				backgroundHeightFieldSpecified = value;
			}
		}

		[XmlAttribute]
		public string Guid
		{
			get
			{
				return guidField;
			}
			set
			{
				guidField = value;
			}
		}

		[XmlAttribute]
		public string ObjectTemplateReference
		{
			get
			{
				return objectTemplateReferenceField;
			}
			set
			{
				objectTemplateReferenceField = value;
			}
		}

		[XmlAttribute]
		public string ObjectTemplateReferenceName
		{
			get
			{
				return objectTemplateReferenceNameField;
			}
			set
			{
				objectTemplateReferenceNameField = value;
			}
		}
	}
}
