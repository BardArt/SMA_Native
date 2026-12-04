using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Abstracts
{
	public abstract class AlteradorDeEnumValueSinZero<T_Enum> : AlteradorDeEnumValueBasePara100Max<T_Enum> where T_Enum : struct, IConvertible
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

		static AlteradorDeEnumValueSinZero()
		{
			enumAIndex = new Dictionary<int, int>();
			indexAEnum = new Dictionary<int, int>();
			type = typeof(T_Enum);
			typeCode = Type.GetTypeCode(type);
			maxValue = type.MaxEnumValue();
			IReadOnlyList<int> enumValoresInt = type.GetEnumValoresInt();
			List<int> list = new List<int>();
			foreach (int item in enumValoresInt)
			{
				list.Add(item);
			}
			list.RemoveAll((int n) => n == 0);
			minValue = list.Min();
			max = (T_Enum)(object)maxValue;
			min = (T_Enum)(object)minValue;
			count = list.Count;
			for (int num = 0; num < list.Count; num++)
			{
				int num2 = list[num];
				enumAIndex.Add(num2, num);
				indexAEnum.Add(num, num2);
			}
		}

		public AlteradorDeEnumValueSinZero(string name, HolderDeAlteradores holder, Func<T_Enum> enumGetter, Action<T_Enum> enumSetter)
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
