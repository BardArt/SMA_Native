using System.Text;

namespace PixelCrushers.DialogueSystem.Articy
{
	public class ConverterPrefs
	{
		public enum FlowFragmentModes
		{
			NestedConversationGroups,
			ConversationGroups,
			Quests,
			Ignore
		}

		public enum StageDirModes
		{
			Sequences,
			NotSequences
		}

		public enum ConvertDropdownsModes
		{
			Ints,
			Strings
		}

		public enum ConvertSlotsModes
		{
			DisplayName,
			ID
		}

		public enum RecursionModes
		{
			Off,
			On
		}

		public const string DefaultFlowFragmentScript = "OnFlowFragment";

		public const string DefaultVoiceOverProperty = "VoiceOverFile";

		public string ProjectFilename { get; set; }

		public string PortraitFolder { get; set; }

		public bool StageDirectionsAreSequences { get; set; }

		public FlowFragmentModes FlowFragmentMode { get; set; }

		public string OutputFolder { get; set; }

		public bool Overwrite { get; set; }

		public ConversionSettings ConversionSettings { get; set; }

		public EncodingType EncodingType { get; set; }

		public RecursionModes RecursionMode { get; set; }

		public ConvertDropdownsModes ConvertDropdownsAs { get; set; }

		public ConvertSlotsModes ConvertSlotsAs { get; set; }

		public bool DirectConversationLinksToEntry1 { get; set; }

		public string FlowFragmentScript { get; set; }

		public string VoiceOverProperty { get; set; }

		public string LocalizationXlsx { get; set; }

		public Encoding Encoding => EncodingTypeTools.GetEncoding(EncodingType);

		public bool ConvertDropdownsAsString => ConvertDropdownsAs == ConvertDropdownsModes.Strings;

		public ConverterPrefs()
		{
			ProjectFilename = string.Empty;
			PortraitFolder = string.Empty;
			StageDirectionsAreSequences = true;
			FlowFragmentMode = FlowFragmentModes.ConversationGroups;
			OutputFolder = "Assets";
			Overwrite = false;
			ConversionSettings = new ConversionSettings();
			EncodingType = EncodingType.Default;
			RecursionMode = RecursionModes.On;
			ConvertDropdownsAs = ConvertDropdownsModes.Ints;
			ConvertSlotsAs = ConvertSlotsModes.DisplayName;
			DirectConversationLinksToEntry1 = false;
			FlowFragmentScript = "OnFlowFragment";
			VoiceOverProperty = "VoiceOverFile";
			LocalizationXlsx = string.Empty;
		}

		public void ReviewSpecialProperties(ArticyData articyData)
		{
			foreach (ArticyData.Entity value in articyData.entities.Values)
			{
				ConversionSetting conversionSetting = ConversionSettings.GetConversionSetting(value.id);
				if (conversionSetting.Include)
				{
					if (ArticyConverter.HasField(value.features, "IsNPC", mustBeTrue: false))
					{
						conversionSetting.Category = EntityCategory.NPC;
					}
					if (ArticyConverter.HasField(value.features, "IsPlayer", mustBeTrue: true))
					{
						conversionSetting.Category = EntityCategory.Player;
					}
					if (ArticyConverter.HasField(value.features, "IsItem", mustBeTrue: true))
					{
						conversionSetting.Category = EntityCategory.Item;
					}
					if (ArticyConverter.HasField(value.features, "IsQuest", mustBeTrue: true))
					{
						conversionSetting.Category = EntityCategory.Quest;
					}
				}
			}
		}
	}
}
