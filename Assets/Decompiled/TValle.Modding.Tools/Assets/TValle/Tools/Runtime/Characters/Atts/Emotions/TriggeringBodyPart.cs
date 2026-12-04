using Assets.TValle.Tools.Runtime.UI;

namespace Assets.TValle.Tools.Runtime.Characters.Atts.Emotions
{
	[TValleDoLocalizeEnum]
	public enum TriggeringBodyPart
	{
		All = -1,
		None,
		[Label("not Specified", Language.en)]
		notSpecified,
		eyes,
		mouth,
		torso,
		hand,
		finger,
		leg,
		tongue,
		penis,
		[Label("toy", Language.en)]
		toy,
		semen,
		vagina,
		anus,
		water,
		lubricant,
		orine,
		[Label("applicator", Language.en)]
		toyApplicator,
		[Label("tool", Language.en)]
		tool
	}
}
