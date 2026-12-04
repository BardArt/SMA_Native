using System;
using System.Runtime.CompilerServices;
using Assets.TValle.Tools.Runtime.Characters.Atts;
using Assets.TValle.Tools.Runtime.UI;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	[Serializable]
	public struct BuffOnPersonalityTrait : IIdentifiableBuff<(PersonalityTraits, SimpleModifier, Operation, int)>, IIdentifiableBuff, IStackableBuff<BuffOnPersonalityTrait>, IStackableBuff, IEquatable<BuffOnPersonalityTrait>, IFloatValuableBuff, IValuableBuff<float>, IEndableOnDateBuff, IPrintableBuff, IValidableBuff, IContextValidableBuff
	{
		public PersonalityTraits trait;

		public SimpleModifier modifier;

		public Operation operation;

		public int endHour;

		public float value;

		public bool isValid
		{
			get
			{
				if (trait != PersonalityTraits.None && modifier != SimpleModifier.None && operation != Operation.None)
				{
					return endHour != 0;
				}
				return false;
			}
		}

		public bool isContextValid => true;

		public DisplayableBuffCategory category => DisplayableBuffCategory.other;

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

		public (PersonalityTraits, SimpleModifier, Operation, int) valueId => (trait, modifier, operation, endHour);

		public ITuple id => valueId;

		public string stringId => valueId.ToString();

		public float buffValue => value;

		public string DebugPrint()
		{
			return trait.ToString() + "->" + modifier.ToString() + "->" + operation.ToString() + " End:" + ((endHour < 0) ? "∞" : ((object)DateTime.MinValue.AddHours(endHour)))?.ToString() + " By:" + value;
		}

		public string RichPrint(Func<string, string> characterNameGetter, float UIValue, Language language)
		{
			return TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(trait, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(modifier, language) + " " + operation.GetOperationSymbolAndValue(UIValue);
		}

		public string RichPrintStandAlone(Func<string, string> characterNameGetter, Language language)
		{
			return "Personality Trait " + RichPrint(characterNameGetter, value, language);
		}

		public bool IsStackableWith(object Other)
		{
			if (!(Other is BuffOnPersonalityTrait Other2))
			{
				return false;
			}
			return IsStackableWith(ref Other2);
		}

		public bool IsStackableWith(ref BuffOnPersonalityTrait Other)
		{
			if (Other.trait == trait && Other.modifier == modifier && Other.operation == operation)
			{
				return Other.endHour == endHour;
			}
			return false;
		}

		public void StackToSelf(ref BuffOnPersonalityTrait Other)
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
			if (Other is BuffOnPersonalityTrait Other2)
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
			return Equals((BuffOnPersonalityTrait)obj);
		}

		public bool Equals(BuffOnPersonalityTrait p)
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
				Operation.add => this.CalcAddingValuePriority(-10f, 10f), 
				Operation.mult => this.CalcMultiplyValuePriority(-100f, 100f), 
				_ => throw new ArgumentOutOfRangeException(operation.ToString()), 
			};
		}

		public static bool operator ==(BuffOnPersonalityTrait lhs, BuffOnPersonalityTrait rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(BuffOnPersonalityTrait lhs, BuffOnPersonalityTrait rhs)
		{
			return !(lhs == rhs);
		}
	}
}
