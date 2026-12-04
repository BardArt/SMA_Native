using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.TValle.Tools.Runtime.Characters.Atts.Emotions
{
	public static class EmotionExt
	{
		public static readonly Emotion[] emotionsWithDefaultValueBuff;

		public static readonly Emotion[] femaleEmotions;

		public static readonly HashSet<int> femaleEmotionsSet;

		public static readonly Emotion[] maleEmotions;

		public static readonly HashSet<int> maleEmotionsSet;

		static EmotionExt()
		{
			emotionsWithDefaultValueBuff = new Emotion[6]
			{
				Emotion.pleasure,
				Emotion.enjoyment,
				Emotion.disappointment,
				Emotion.rage,
				Emotion.pain,
				Emotion.fear
			};
			femaleEmotions = new Emotion[9]
			{
				Emotion.arousal,
				Emotion.pleasure,
				Emotion.favorability,
				Emotion.relief,
				Emotion.enjoyment,
				Emotion.disappointment,
				Emotion.rage,
				Emotion.pain,
				Emotion.fear
			};
			femaleEmotionsSet = femaleEmotions.Cast<int>().ToHashSet();
			maleEmotions = new Emotion[2]
			{
				Emotion.pleasure,
				Emotion.disgust
			};
			maleEmotionsSet = maleEmotions.Cast<int>().ToHashSet();
		}

		public static bool IsFemale(this Emotion emo)
		{
			return femaleEmotionsSet.Contains((int)emo);
		}

		public static bool IsMale(this Emotion emo)
		{
			return maleEmotionsSet.Contains((int)emo);
		}

		public static bool IsGood(this Emotion emo)
		{
			switch (emo)
			{
			case Emotion.enjoyment:
			case Emotion.relief:
			case Emotion.favorability:
			case Emotion.pleasure:
			case Emotion.arousal:
				return true;
			case Emotion.disappointment:
			case Emotion.rage:
			case Emotion.pain:
			case Emotion.fear:
			case Emotion.disgust:
				return false;
			default:
				throw new ArgumentOutOfRangeException(emo.ToString());
			}
		}
	}
}
