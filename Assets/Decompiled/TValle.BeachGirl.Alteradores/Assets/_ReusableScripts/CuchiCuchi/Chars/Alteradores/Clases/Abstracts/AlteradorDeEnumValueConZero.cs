using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Abstracts
{
	public abstract class AlteradorDeEnumValueConZero<T_Enum> : AlteradorDeEnumValueBasePara100Max<T_Enum> where T_Enum : struct, IConvertible
	{
		public static readonly Dictionary<int, int> enumAIndex;

		public static readonly Dictionary<int, int> indexAEnum;

		public static readonly Type type;

		public static readonly TypeCode typeCode;

		public static readonly int count;

		public static readonly int maxValue;

		public static readonly int minValue;

		public static readonly T_Enum max;

		public static readonly T_Enum min;

		public sealed override T_Enum minimo => min;

		public sealed override int cantidadDeValores => count;

		static AlteradorDeEnumValueConZero()
		{
			enumAIndex = new Dictionary<int, int>();
			indexAEnum = new Dictionary<int, int>();
			type = typeof(T_Enum);
			count = type.GetEnumCount();
			typeCode = Type.GetTypeCode(type);
			maxValue = type.MaxEnumValue();
			minValue = type.MinEnumValue();
			max = (T_Enum)(object)maxValue;
			min = (T_Enum)(object)minValue;
			IReadOnlyList<int> enumValoresInt = type.GetEnumValoresInt();
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				int num = enumValoresInt[i];
				enumAIndex.Add(num, i);
				indexAEnum.Add(i, num);
			}
		}

		public AlteradorDeEnumValueConZero(string name, HolderDeAlteradores holder, Func<T_Enum> enumGetter, Action<T_Enum> enumSetter)
			: base(name, holder, enumGetter, enumSetter)
		{
		}

		public sealed override int EnumAIndex(T_Enum e)
		{
			return enumAIndex[EnumAValor(e)];
		}

		public sealed override T_Enum IndexAEnum(int index)
		{
			return valorAEnum(indexAEnum[index]);
		}

		public static float EnumToMod(T_Enum @enum, int count)
		{
			int key = Convert.ToInt32(@enum);
			return Alterador.GetValorDeIndex(enumAIndex[key], count) / 100f;
		}

		public static float EnumToValor(T_Enum @enum, int count)
		{
			float num = EnumToMod(@enum, count);
			int num2 = Mathf.RoundToInt(num * 100f);
			if (num2 >= count)
			{
				num2 = AlteradorDeEnumValueBasePara100Max<T_Enum>.GetIndexDeModMapping(num, count);
			}
			return num2;
		}
	}
}
