using Assets.TValle.Tools.Runtime.UI;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	[TValleDoLocalizeEnum]
	public enum DisplayableBuffCategory
	{
		None,
		[Label("Relationship Growth", Language.en)]
		favorability,
		[Label("Satisfaction Progress", Language.en)]
		pleasure,
		[Label("Desire & Initiative Growth", Language.en)]
		desires,
		[Label("Anger Management Evolution", Language.en)]
		rage,
		[Label("Pain Endurance Building", Language.en)]
		pain,
		[Label("Trust Level Progress", Language.en)]
		fear,
		[Label("Motivation Progress", Language.en)]
		decep,
		[Label("Additional Development", Language.en)]
		other
	}
}
