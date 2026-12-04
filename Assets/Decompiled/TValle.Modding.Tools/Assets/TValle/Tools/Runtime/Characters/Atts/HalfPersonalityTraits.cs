using Assets.TValle.Tools.Runtime.UI;

namespace Assets.TValle.Tools.Runtime.Characters.Atts
{
	[TValleDoLocalizeEnum]
	public enum HalfPersonalityTraits
	{
		abstraction = 1,
		concern = 2,
		dominance = 4,
		[Label("emotional stability", Language.en)]
		emotionalstability = 8,
		liveliness = 0x10,
		[Label("openness To Change", Language.en)]
		opennessToChange = 0x20,
		perfectionism = 0x40,
		privacy = 0x80,
		reasoning = 0x100,
		[Label("normative Consciousness", Language.en)]
		normativeConsciousness = 0x200,
		[Label("self Confidence", Language.en)]
		selfConfidence = 0x400,
		sensitivity = 0x800,
		socialdaring = 0x1000,
		tension = 0x2000,
		alertness = 0x4000,
		warmth = 0x8000,
		resilience = 0x10000
	}
}
