using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_4
{
	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.4/XmlContentExport_FullProject.xsd")]
	public class JourneyPointType
	{
		private JourneyRefType targetField;

		private LocalizableTextType textField;

		private string externalIdField;

		private string shortIdField;

		private JourneyPointSettingsType settingsField;

		private VariableValuesListType changedVariableValuesField;

		private JourneyMethodReturnValuesType methodReturnValuesField;

		private TypeOfJourneyPointType typeField;

		private ReachedByType reachedByField;

		public JourneyRefType Target
		{
			get
			{
				return targetField;
			}
			set
			{
				targetField = value;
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

		public JourneyPointSettingsType Settings
		{
			get
			{
				return settingsField;
			}
			set
			{
				settingsField = value;
			}
		}

		public VariableValuesListType ChangedVariableValues
		{
			get
			{
				return changedVariableValuesField;
			}
			set
			{
				changedVariableValuesField = value;
			}
		}

		public JourneyMethodReturnValuesType MethodReturnValues
		{
			get
			{
				return methodReturnValuesField;
			}
			set
			{
				methodReturnValuesField = value;
			}
		}

		[XmlAttribute]
		public TypeOfJourneyPointType Type
		{
			get
			{
				return typeField;
			}
			set
			{
				typeField = value;
			}
		}

		[XmlAttribute]
		public ReachedByType ReachedBy
		{
			get
			{
				return reachedByField;
			}
			set
			{
				reachedByField = value;
			}
		}
	}
}
