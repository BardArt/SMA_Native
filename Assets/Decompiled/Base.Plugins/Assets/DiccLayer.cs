using System;

namespace Assets
{
	[Serializable]
	public struct DiccLayer : IComparable, IComparable<int>, IConvertible, IEquatable<int>, IFormattable, IComparable<DiccLayer>, IEquatable<DiccLayer>
	{
		public int layer;

		public int CompareTo(object obj)
		{
			return layer.CompareTo(obj);
		}

		public int CompareTo(int other)
		{
			return layer.CompareTo(other);
		}

		public int CompareTo(DiccLayer other)
		{
			return CompareTo(other.layer);
		}

		public bool Equals(int other)
		{
			return layer.Equals(other);
		}

		public bool Equals(DiccLayer other)
		{
			return Equals(other.layer);
		}

		public override bool Equals(object obj)
		{
			return layer.Equals(obj);
		}

		public override int GetHashCode()
		{
			return layer.GetHashCode();
		}

		public static implicit operator DiccLayer(int Layer)
		{
			return new DiccLayer
			{
				layer = Layer
			};
		}

		public TypeCode GetTypeCode()
		{
			return layer.GetTypeCode();
		}

		public bool ToBoolean(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToBoolean(provider);
		}

		public byte ToByte(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToByte(provider);
		}

		public char ToChar(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToChar(provider);
		}

		public DateTime ToDateTime(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToDateTime(provider);
		}

		public decimal ToDecimal(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToDecimal(provider);
		}

		public double ToDouble(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToDouble(provider);
		}

		public short ToInt16(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToInt16(provider);
		}

		public int ToInt32(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToInt32(provider);
		}

		public long ToInt64(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToInt64(provider);
		}

		public sbyte ToSByte(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToSByte(provider);
		}

		public float ToSingle(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToSingle(provider);
		}

		public string ToString(IFormatProvider provider)
		{
			return layer.ToString(provider);
		}

		public string ToString(string format, IFormatProvider formatProvider)
		{
			return layer.ToString(format, formatProvider);
		}

		public object ToType(Type conversionType, IFormatProvider provider)
		{
			return ((IConvertible)layer).ToType(conversionType, provider);
		}

		public ushort ToUInt16(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToUInt16(provider);
		}

		public uint ToUInt32(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToUInt32(provider);
		}

		public ulong ToUInt64(IFormatProvider provider)
		{
			return ((IConvertible)layer).ToUInt64(provider);
		}
	}
}
