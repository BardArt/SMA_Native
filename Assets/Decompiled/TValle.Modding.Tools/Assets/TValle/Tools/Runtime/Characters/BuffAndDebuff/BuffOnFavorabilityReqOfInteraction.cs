using System;
using System.Runtime.CompilerServices;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.UI;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	[Serializable]
	public struct BuffOnFavorabilityReqOfInteraction : IIdentifiableBuff<(InterationReceivedType, TriggeringBodyPart, SensitiveBodyPart, SimpleModifier, Operation, int)>, IIdentifiableBuff, IStackableBuff<BuffOnFavorabilityReqOfInteraction>, IStackableBuff, IFloatValuableBuff, IValuableBuff<float>, IEndableOnDateBuff, IPrintableBuff, IValidableBuff, IContextValidableBuff
	{
		public InterationReceivedType interationReceivedType;

		public TriggeringBodyPart fromPart;

		public SensitiveBodyPart toPart;

		public SimpleModifier modifier;

		public Operation operation;

		public int endHour;

		public float value;

		public bool isValid
		{
			get
			{
				if (interationReceivedType != InterationReceivedType.None && fromPart != TriggeringBodyPart.None && toPart != SensitiveBodyPart.None && modifier != SimpleModifier.None && operation != Operation.None && endHour != 0)
				{
					return float.IsFinite(value);
				}
				return false;
			}
		}

		public bool isContextValid => true;

		public DisplayableBuffCategory category => DisplayableBuffCategory.favorability;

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

		public (InterationReceivedType, TriggeringBodyPart, SensitiveBodyPart, SimpleModifier, Operation, int) valueId => (interationReceivedType, fromPart, toPart, modifier, operation, endHour);

		public ITuple id => valueId;

		public string stringId => valueId.ToString();

		public float buffValue => value;

		public string DebugPrint()
		{
			return interationReceivedType.ToString() + "->" + fromPart.ToString() + "->" + toPart.ToString() + "->" + modifier.ToString() + "->" + operation.ToString() + " End:" + ((endHour < 0) ? "∞" : ((object)DateTime.MinValue.AddHours(endHour)))?.ToString() + " By:" + value;
		}

		public string RichPrint(Func<string, string> characterNameGetter, float UIValue, Language language)
		{
			return TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(fromPart, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(interationReceivedType, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(toPart, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(modifier, language) + " " + operation.GetOperationSymbolAndValue(UIValue);
		}

		public string RichPrintStandAlone(Func<string, string> characterNameGetter, Language language)
		{
			return "Favorability Req.".GetLocalizedText() + " " + RichPrint(characterNameGetter, value, language);
		}

		public bool IsStackableWith(object Other)
		{
			if (!(Other is BuffOnFavorabilityReqOfInteraction Other2))
			{
				return false;
			}
			return IsStackableWith(ref Other2);
		}

		public bool IsStackableWith(ref BuffOnFavorabilityReqOfInteraction Other)
		{
			if (Other.interationReceivedType == interationReceivedType && Other.fromPart == fromPart && Other.toPart == toPart && Other.modifier == modifier && Other.operation == operation)
			{
				return Other.endHour == endHour;
			}
			return false;
		}

		public void StackToSelf(ref BuffOnFavorabilityReqOfInteraction Other)
		{
			if (Other.ValueIsValid())
			{
				switch (operation)
				{
				case Operation.mult:
					value *= Other.value;
					break;
				case Operation.add:
					value += Other.value;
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
			if (Other is BuffOnFavorabilityReqOfInteraction Other2)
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
			return Equals((BuffOnFavorabilityReqOfInteraction)obj);
		}

		public bool Equals(BuffOnFavorabilityReqOfInteraction p)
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
			return operation switch
			{
				Operation.None => 0, 
				Operation.add => this.CalcAddingValuePriority(2f, -2f), 
				Operation.mult => this.CalcMultiplyValuePriority(5f, -5f), 
				_ => throw new ArgumentOutOfRangeException(operation.ToString()), 
			};
		}

		public static bool operator ==(BuffOnFavorabilityReqOfInteraction lhs, BuffOnFavorabilityReqOfInteraction rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(BuffOnFavorabilityReqOfInteraction lhs, BuffOnFavorabilityReqOfInteraction rhs)
		{
			return !(lhs == rhs);
		}
	}
}
