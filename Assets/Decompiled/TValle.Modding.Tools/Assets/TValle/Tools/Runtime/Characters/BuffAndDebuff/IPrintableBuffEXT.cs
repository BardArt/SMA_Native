using System;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	public static class IPrintableBuffEXT
	{
		public static DisplayableBuffCategory ParseToCategory(this Emotion emo)
		{
			switch (emo)
			{
			case Emotion.enjoyment:
			case Emotion.relief:
			case Emotion.pleasure:
			case Emotion.arousal:
			case Emotion.disgust:
				return DisplayableBuffCategory.pleasure;
			case Emotion.favorability:
				return DisplayableBuffCategory.favorability;
			case Emotion.disappointment:
				return DisplayableBuffCategory.decep;
			case Emotion.rage:
				return DisplayableBuffCategory.rage;
			case Emotion.pain:
				return DisplayableBuffCategory.pain;
			case Emotion.fear:
				return DisplayableBuffCategory.fear;
			default:
				return DisplayableBuffCategory.None;
			}
		}

		public static string GetOperationSymbolAndValue(this Operation op, float value)
		{
			return op switch
			{
				Operation.None => "error", 
				Operation.add => ((value < 0f) ? string.Empty : "+") + value.ToString("0.00"), 
				Operation.mult => (value * 100f - 100f).ToString("0.00") + "%", 
				_ => throw new ArgumentOutOfRangeException(op.ToString()), 
			};
		}

		public static string GetOperationSymbolAndValue(this AddOperation op, float value)
		{
			return op switch
			{
				AddOperation.None => "error", 
				AddOperation.add => ((value < 0f) ? string.Empty : "+") + value.ToString("0.00"), 
				_ => throw new ArgumentOutOfRangeException(op.ToString()), 
			};
		}

		public static string GetOperationSymbolAndValue(this ProductOperation op, float value)
		{
			return op switch
			{
				ProductOperation.None => "error", 
				ProductOperation.mult => (value * 100f - 100f).ToString("0.00") + "%", 
				_ => throw new ArgumentOutOfRangeException(op.ToString()), 
			};
		}

		public static string GetOperationSymbol(this Operation op, float value)
		{
			switch (op)
			{
			case Operation.None:
				return "error";
			case Operation.add:
				if (!(value < 0f))
				{
					return "+";
				}
				return string.Empty;
			case Operation.mult:
				return "×";
			default:
				throw new ArgumentOutOfRangeException(op.ToString());
			}
		}

		public static string GetOperationSymbol(this AddOperation op, float value)
		{
			switch (op)
			{
			case AddOperation.None:
				return "error";
			case AddOperation.add:
				if (!(value < 0f))
				{
					return "+";
				}
				return string.Empty;
			default:
				throw new ArgumentOutOfRangeException(op.ToString());
			}
		}

		public static string GetOperationSymbol(this ProductOperation op, float value)
		{
			return op switch
			{
				ProductOperation.None => "error", 
				ProductOperation.mult => "×", 
				_ => throw new ArgumentOutOfRangeException(op.ToString()), 
			};
		}
	}
}
