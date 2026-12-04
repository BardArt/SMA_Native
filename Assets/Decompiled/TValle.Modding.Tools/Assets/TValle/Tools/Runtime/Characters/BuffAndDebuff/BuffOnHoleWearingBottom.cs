using System;
using System.Runtime.CompilerServices;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.UI;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	[Serializable]
	public struct BuffOnHoleWearingBottom : IIdentifiableBuff<(SensitiveFemaleHoleBottom, SimpleModifier, AddOperation, int)>, IIdentifiableBuff, IStackableBuff<BuffOnHoleWearingBottom>, IStackableBuff, IEquatable<BuffOnHoleWearingBottom>, IFloatValuableBuff, IValuableBuff<float>, IEndableOnDateBuff, IPrintableBuff, IValidableBuff, IContextValidableBuff
	{
		public SensitiveFemaleHoleBottom toPart;

		public SimpleModifier modifier;

		public AddOperation operation;

		public int endHour;

		public float value;

		public bool isValid
		{
			get
			{
				if (toPart != SensitiveFemaleHoleBottom.None && modifier != SimpleModifier.None && operation != AddOperation.None && endHour != 0)
				{
					return float.IsFinite(value);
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

		public (SensitiveFemaleHoleBottom, SimpleModifier, AddOperation, int) valueId => (toPart, modifier, operation, endHour);

		public ITuple id => valueId;

		public string stringId => valueId.ToString();

		public float buffValue => value;

		public string DebugPrint()
		{
			return toPart.ToString() + "->" + modifier.ToString() + "->" + operation.ToString() + " End:" + ((endHour < 0) ? "∞" : ((object)DateTime.MinValue.AddHours(endHour)))?.ToString() + " By:" + value;
		}

		public string RichPrint(Func<string, string> characterNameGetter, float UIValue, Language language)
		{
			return TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(toPart, language) + " " + TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(modifier, language) + " " + operation.GetOperationSymbolAndValue(UIValue);
		}

		public string RichPrintStandAlone(Func<string, string> characterNameGetter, Language language)
		{
			return "Deep-Stretched " + RichPrint(characterNameGetter, value, language);
		}

		public bool IsStackableWith(object Other)
		{
			if (!(Other is BuffOnHoleWearingBottom Other2))
			{
				return false;
			}
			return IsStackableWith(ref Other2);
		}

		public bool IsStackableWith(ref BuffOnHoleWearingBottom Other)
		{
			if (Other.toPart == toPart && Other.modifier == modifier && Other.operation == operation)
			{
				return Other.endHour == endHour;
			}
			return false;
		}

		public void StackToSelf(ref BuffOnHoleWearingBottom Other)
		{
			if (Other.ValueIsValid())
			{
				switch (operation)
				{
				case AddOperation.add:
					value += Other.value;
					break;
				default:
					throw new ArgumentOutOfRangeException(operation.ToString());
				case AddOperation.None:
					break;
				}
			}
		}

		public void StackToSelf(object Other)
		{
			if (Other is BuffOnHoleWearingBottom Other2)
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
				case AddOperation.add:
					value = 0f - value;
					break;
				default:
					throw new ArgumentOutOfRangeException(operation.ToString());
				case AddOperation.None:
					break;
				}
			}
		}

		public override bool Equals(object obj)
		{
			return Equals((BuffOnHoleWearingBottom)obj);
		}

		public bool Equals(BuffOnHoleWearingBottom p)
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
				AddOperation.None => true, 
				AddOperation.add => Mathf.Approximately(value, 0f), 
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
				AddOperation.None => false, 
				AddOperation.add => Mathf.Abs(value) > 0.01f, 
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
				AddOperation.None => 0, 
				AddOperation.add => this.CalcAddingValuePriority(33f, -33f), 
				_ => throw new ArgumentOutOfRangeException(operation.ToString()), 
			};
		}

		public static bool operator ==(BuffOnHoleWearingBottom lhs, BuffOnHoleWearingBottom rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(BuffOnHoleWearingBottom lhs, BuffOnHoleWearingBottom rhs)
		{
			return !(lhs == rhs);
		}
	}
}
