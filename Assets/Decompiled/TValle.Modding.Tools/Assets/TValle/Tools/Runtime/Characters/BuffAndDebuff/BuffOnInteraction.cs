using System;
using System.Runtime.CompilerServices;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.UI;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	[Serializable]
	public struct BuffOnInteraction : IIdentifiableBuff<(InterationReceivedType, TriggeringBodyPart, SensitiveBodyPart, Emotion, InteractionModifier, ProductOperation, int)>, IIdentifiableBuff, IStackableBuff<BuffOnInteraction>, IStackableBuff, IFloatValuableBuff, IValuableBuff<float>, IEndableOnDateBuff, IPrintableBuff, IValidableBuff, IContextValidableBuff
	{
		public InterationReceivedType interationReceivedType;

		public TriggeringBodyPart fromPart;

		public SensitiveBodyPart toPart;

		public Emotion emotion;

		public InteractionModifier modifier;

		public ProductOperation operation;

		public int endHour;

		public float value;

		public bool isValid
		{
			get
			{
				if (emotion != Emotion.None && interationReceivedType != InterationReceivedType.None && fromPart != TriggeringBodyPart.None && toPart != SensitiveBodyPart.None && modifier != InteractionModifier.None && operation != ProductOperation.None && endHour != 0)
				{
					return float.IsFinite(value);
				}
				return false;
			}
		}

		public bool isContextValid => interationReceivedType.IsContextValid(emotion);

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

		public (InterationReceivedType, TriggeringBodyPart, SensitiveBodyPart, Emotion, InteractionModifier, ProductOperation, int) valueId => (interationReceivedType, fromPart, toPart, emotion, modifier, operation, endHour);

		public ITuple id => valueId;

		public string stringId => valueId.ToString();

		public float buffValue => value;

		public string DebugPrint()
		{
			return interationReceivedType.ToString() + "->" + fromPart.ToString() + "->" + toPart.ToString() + "->" + modifier.ToString() + "->" + operation.ToString() + " End:" + ((endHour < 0) ? "∞" : ((object)DateTime.MinValue.AddHours(endHour)))?.ToString() + " By:" + value;
		}

		public string RichPrint(Func<string, string> characterNameGetter, float UIValue, Language language)
		{
			return TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(fromPart, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(interationReceivedType, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(toPart, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(emotion, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(modifier, language) + " " + operation.GetOperationSymbolAndValue(UIValue);
		}

		public string RichPrintStandAlone(Func<string, string> characterNameGetter, Language language)
		{
			return "Interaction " + RichPrint(characterNameGetter, value, language);
		}

		public bool IsStackableWith(object Other)
		{
			if (!(Other is BuffOnInteraction Other2))
			{
				return false;
			}
			return IsStackableWith(ref Other2);
		}

		public bool IsStackableWith(ref BuffOnInteraction Other)
		{
			if (Other.interationReceivedType == interationReceivedType && Other.fromPart == fromPart && Other.toPart == toPart && Other.emotion == emotion && Other.modifier == modifier && Other.operation == operation)
			{
				return Other.endHour == endHour;
			}
			return false;
		}

		public void StackToSelf(ref BuffOnInteraction Other)
		{
			if (Other.ValueIsValid())
			{
				switch (operation)
				{
				case ProductOperation.mult:
					value *= Other.value;
					break;
				default:
					throw new ArgumentOutOfRangeException(operation.ToString());
				case ProductOperation.None:
					break;
				}
			}
		}

		public void StackToSelf(object Other)
		{
			if (Other is BuffOnInteraction Other2)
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
				case ProductOperation.mult:
					value = 1f / value;
					break;
				default:
					throw new ArgumentOutOfRangeException(operation.ToString());
				case ProductOperation.None:
					break;
				}
			}
		}

		public override bool Equals(object obj)
		{
			return Equals((BuffOnInteraction)obj);
		}

		public bool Equals(BuffOnInteraction p)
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
				ProductOperation.None => true, 
				ProductOperation.mult => Mathf.Approximately(value, 1f), 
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
				ProductOperation.None => false, 
				ProductOperation.mult => Mathf.Abs(value - 1f) > 0.001f, 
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
			return operation switch
			{
				ProductOperation.None => 0, 
				ProductOperation.mult => modifier switch
				{
					InteractionModifier.None => 0, 
					InteractionModifier.damage => this.CalcMultiplyValuePriority(-33f * num, 33f * num), 
					InteractionModifier.gainIntervalExpand => this.CalcMultiplyValuePriority(-33f * num, 33f * num), 
					InteractionModifier.gainMinMaxIntervalPosition => this.CalcMultiplyValuePriority(33f * num, -33f * num), 
					InteractionModifier.gainMinIntervalPosition => this.CalcMultiplyValuePriority(33f * num, -33f * num), 
					InteractionModifier.gainMaxIntervalPosition => this.CalcMultiplyValuePriority(33f * num, -33f * num), 
					_ => throw new ArgumentOutOfRangeException(modifier.ToString()), 
				}, 
				_ => throw new ArgumentOutOfRangeException(operation.ToString()), 
			};
		}

		public static bool operator ==(BuffOnInteraction lhs, BuffOnInteraction rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(BuffOnInteraction lhs, BuffOnInteraction rhs)
		{
			return !(lhs == rhs);
		}
	}
}
