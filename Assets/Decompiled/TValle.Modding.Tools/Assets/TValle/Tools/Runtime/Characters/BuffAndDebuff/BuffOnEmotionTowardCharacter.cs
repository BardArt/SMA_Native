using System;
using System.Runtime.CompilerServices;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.UI;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	[Serializable]
	public struct BuffOnEmotionTowardCharacter : IIdentifiableBuff<(string, Emotion, EmotionModifier, Operation, int)>, IIdentifiableBuff, IStackableBuff<BuffOnEmotionTowardCharacter>, IStackableBuff, IFloatValuableBuff, IValuableBuff<float>, IEndableOnDateBuff, IPrintableBuff, IValidableBuff, IContextValidableBuff
	{
		public string towardID;

		public Emotion emotion;

		public EmotionModifier modifier;

		public Operation operation;

		public int endHour;

		public float value;

		public bool isValid
		{
			get
			{
				if (!string.IsNullOrWhiteSpace(towardID) && emotion != Emotion.None && modifier != EmotionModifier.None && operation != Operation.None && endHour != 0)
				{
					return float.IsFinite(value);
				}
				return false;
			}
		}

		public bool isContextValid => true;

		public DisplayableBuffCategory category => emotion.ParseToCategory();

		public bool infinite => endHour < 0;

		public DateTime endTime
		{
			get
			{
				if (!infinite)
				{
					return DateTime.MinValue.AddHours(endHour);
				}
				return DateTime.MaxValue;
			}
		}

		public (string, Emotion, EmotionModifier, Operation, int) valueId => (towardID, emotion, modifier, operation, endHour);

		public ITuple id => valueId;

		public string stringId => valueId.ToString();

		public float buffValue => value;

		public string DebugPrint()
		{
			return towardID.ToString() + "->" + emotion.ToString() + "->" + modifier.ToString() + "->" + operation.ToString() + " End:" + ((endHour < 0) ? "∞" : ((object)DateTime.MinValue.AddHours(endHour)))?.ToString() + " By:" + value;
		}

		public string RichPrint(Func<string, string> characterNameGetter, float UIValue, Language language)
		{
			return characterNameGetter(towardID) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(emotion, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(modifier, language) + " " + operation.GetOperationSymbolAndValue(UIValue);
		}

		public string RichPrintStandAlone(Func<string, string> characterNameGetter, Language language)
		{
			return "Feelings Towards " + RichPrint(characterNameGetter, value, language);
		}

		public bool IsStackableWith(object Other)
		{
			if (!(Other is BuffOnEmotionTowardCharacter Other2))
			{
				return false;
			}
			return IsStackableWith(ref Other2);
		}

		public bool IsStackableWith(ref BuffOnEmotionTowardCharacter Other)
		{
			if (Other.towardID == towardID && Other.emotion == emotion && Other.modifier == modifier && Other.operation == operation)
			{
				return Other.endHour == endHour;
			}
			return false;
		}

		public void StackToSelf(ref BuffOnEmotionTowardCharacter Other)
		{
			if (Other.ValueIsValid())
			{
				switch (operation)
				{
				case Operation.add:
					value += Other.value;
					break;
				case Operation.mult:
					value *= Other.value;
					break;
				default:
					throw new ArgumentOutOfRangeException(operation.ToString());
				case Operation.None:
					break;
				}
			}
		}

		public void StackToSelf(object Other)
		{
			if (Other is BuffOnEmotionTowardCharacter Other2)
			{
				StackToSelf(ref Other2);
			}
		}

		public void InverseValue()
		{
			if (value != 0f)
			{
				switch (operation)
				{
				case Operation.add:
					value = 0f - value;
					break;
				case Operation.mult:
					value = 1f / value;
					break;
				default:
					throw new ArgumentOutOfRangeException(operation.ToString());
				case Operation.None:
					break;
				}
			}
		}

		public override bool Equals(object obj)
		{
			return Equals((BuffOnEmotionTowardCharacter)obj);
		}

		public bool Equals(BuffOnEmotionTowardCharacter p)
		{
			return IsStackableWith(ref p);
		}

		public override int GetHashCode()
		{
			return valueId.GetHashCode();
		}

		public bool ValueIsEmpty()
		{
			return operation switch
			{
				Operation.None => true, 
				Operation.add => Mathf.Approximately(value, 0f), 
				Operation.mult => Mathf.Approximately(value, 1f), 
				_ => throw new ArgumentOutOfRangeException(operation.ToString()), 
			};
		}

		public bool ValueIsDisplayable()
		{
			if (ValueIsEmpty())
			{
				return false;
			}
			return operation switch
			{
				Operation.None => false, 
				Operation.add => Mathf.Abs(value) > 0.01f, 
				Operation.mult => Mathf.Abs(value - 1f) > 0.001f, 
				_ => throw new ArgumentOutOfRangeException(operation.ToString()), 
			};
		}

		public int ValuePriorty()
		{
			if (ValueIsEmpty())
			{
				return 0;
			}
			float num = (emotion.IsGood() ? 1f : (-1f));
			switch (operation)
			{
			case Operation.None:
				return 0;
			case Operation.add:
				if (emotion != Emotion.arousal)
				{
					return this.CalcAddingValuePriority(-10f * num, 10f * num);
				}
				return this.CalcAddingValuePriority(-3f, 3f);
			case Operation.mult:
				if (emotion != Emotion.arousal)
				{
					return this.CalcMultiplyValuePriority(-50f * num, 50f * num);
				}
				return this.CalcAddingValuePriority(-20f, 20f);
			default:
				throw new ArgumentOutOfRangeException(operation.ToString());
			}
		}

		public static bool operator ==(BuffOnEmotionTowardCharacter lhs, BuffOnEmotionTowardCharacter rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(BuffOnEmotionTowardCharacter lhs, BuffOnEmotionTowardCharacter rhs)
		{
			return !(lhs == rhs);
		}
	}
}
