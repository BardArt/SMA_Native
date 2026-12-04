using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Abstracts
{
	public abstract class AlteradorDeEnumValueBasePara100Max : AlteradorPorcentajeDirectoSingle
	{
		public sealed override bool esSensible
		{
			get
			{
				return true;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public sealed override int indexMaxCount => 100;

		protected AlteradorDeEnumValueBasePara100Max(string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
		}

		public static int ModToIndex(float mod, int count)
		{
			int num = Mathf.RoundToInt(mod * 100f);
			if (num >= count)
			{
				num = Alterador.GetIndexDeMod(mod, count);
			}
			return num;
		}
	}
	public abstract class AlteradorDeEnumValueBasePara100Max<T_Enum> : AlteradorDeEnumValueBasePara100Max where T_Enum : struct, IConvertible
	{
		public static Dictionary<int, int> alteradorIndexToEnumValue;

		[ReadOnlyUI]
		[SerializeField]
		private float m_initialValor;

		private Func<T_Enum> m_enumGetter;

		private readonly Action<T_Enum> m_enumSetter;

		[ReadOnlyUI]
		[SerializeField]
		protected T_Enum m_current;

		public abstract int cantidadDeValores { get; }

		public abstract T_Enum minimo { get; }

		public sealed override int indexCount => cantidadDeValores;

		public override bool isInitialState => m_initialValor == base.valor;

		public abstract T_Enum IndexAEnum(int index);

		public abstract int EnumAIndex(T_Enum e);

		public abstract int EnumAValor(T_Enum e);

		public abstract T_Enum valorAEnum(int valor);

		public AlteradorDeEnumValueBasePara100Max(string name, HolderDeAlteradores holder, Func<T_Enum> enumGetter, Action<T_Enum> enumSetter)
			: base(name, holder)
		{
			if (enumGetter == null)
			{
				throw new ArgumentNullException("enumGetter", "enumGetter null reference.");
			}
			if (enumSetter == null || enumSetter.Target == null)
			{
				throw new ArgumentNullException("enumSetter", "enumSetter null reference.");
			}
			m_enumSetter = enumSetter;
			m_enumGetter = enumGetter;
		}

		protected sealed override void OnStart()
		{
			T_Enum e = m_enumGetter();
			float num = EnumAIndex(e);
			float initialValor = (base.valor = num);
			m_initialValor = initialValor;
			SaveChanges();
			if (!Application.isEditor)
			{
				m_enumGetter = null;
			}
		}

		protected sealed override void ResetToStart()
		{
			base.valor = m_initialValor;
		}

		protected override void ApplyDefault()
		{
			m_current = minimo;
			m_enumSetter(minimo);
		}

		protected override void Apply(float mod)
		{
			int num = cantidadDeValores;
			int num2 = Mathf.RoundToInt(mod * 100f);
			if (num2 >= num)
			{
				num2 = GetIndexDeModMapping(mod, num);
				base.valor = num2;
			}
			T_Enum obj = (m_current = IndexAEnum(num2));
			m_enumSetter(obj);
		}

		public static int GetIndexDeModMapping(float mod, int count)
		{
			int num = Alterador.GetIndexDeMod(mod, count);
			if (alteradorIndexToEnumValue != null)
			{
				try
				{
					num = alteradorIndexToEnumValue[num];
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
					throw ex;
				}
			}
			return num;
		}

		protected override bool Updating()
		{
			if (m_enumSetter != null)
			{
				return !m_enumSetter.Target.Equals(null);
			}
			return false;
		}

		protected override void Updated()
		{
		}

		protected override void Applyed()
		{
		}
	}
}
