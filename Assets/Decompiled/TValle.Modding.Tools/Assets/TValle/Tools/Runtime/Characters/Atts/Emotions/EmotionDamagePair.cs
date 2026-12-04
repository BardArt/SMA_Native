using System;
using System.Runtime.CompilerServices;

namespace Assets.TValle.Tools.Runtime.Characters.Atts.Emotions
{
	[Serializable]
	public struct EmotionDamagePair
	{
		public Emotion main;

		public EmotionPercentageRange mainRange;

		public Emotion secondary;

		public EmotionPercentageRange secondaryRange;

		public int times;

		public float damagePercentageTotal;

		public float damageScoreTotal;

		public bool isValid
		{
			get
			{
				if (main != Emotion.None)
				{
					return secondary != Emotion.None;
				}
				return false;
			}
		}

		public (Emotion, EmotionPercentageRange, Emotion, EmotionPercentageRange) valueId => (main, mainRange, secondary, secondaryRange);

		public ITuple id => valueId;

		public float damageScore => damageScoreTotal / (float)times;

		public void StackToSelf(ref EmotionDamagePair Other)
		{
			times += Other.times;
			damagePercentageTotal += Other.damagePercentageTotal;
			damageScoreTotal += Other.damageScoreTotal;
		}
	}
}
