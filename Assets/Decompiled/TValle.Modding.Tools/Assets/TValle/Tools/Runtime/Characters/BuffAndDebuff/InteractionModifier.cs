using Assets.TValle.Tools.Runtime.UI;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	[TValleDoLocalizeEnum]
	public enum InteractionModifier
	{
		None,
		damage,
		[Label("gain Interval Expand", Language.en)]
		gainIntervalExpand,
		[Label("gain Interval Position", Language.en)]
		gainMinMaxIntervalPosition,
		[Label("gain Min Interval Position", Language.en)]
		gainMinIntervalPosition,
		[Label("gain Max Interval Position", Language.en)]
		gainMaxIntervalPosition
	}
}
