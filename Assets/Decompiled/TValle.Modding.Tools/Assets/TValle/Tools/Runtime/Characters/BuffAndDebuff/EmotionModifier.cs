using Assets.TValle.Tools.Runtime.UI;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	[TValleDoLocalizeEnum]
	public enum EmotionModifier
	{
		None,
		[Label("default Value", Language.en)]
		defaultValue,
		[Label("min Value", Language.en)]
		minValue,
		[Label("max Value", Language.en)]
		maxValue,
		gain
	}
}
