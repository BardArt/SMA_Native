using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Genericos
{
	[Serializable]
	public sealed class AlteradorGenericoDeIndex : AlteradorPorcentajeDirectoSingle
	{
		private const int maxCount = 1000;

		private Func<int> m_indexGetter;

		private readonly Func<int> m_countGetter;

		private readonly Action<int> m_indexSetter;

		private float m_initialValor;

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

		public sealed override int indexCount
		{
			get
			{
				if (m_countGetter == null)
				{
					return 0;
				}
				return m_countGetter();
			}
		}

		public sealed override int indexMaxCount => 1000;

		public override bool isInitialState => m_initialValor == base.valor;

		public AlteradorGenericoDeIndex(string name, HolderDeAlteradores holder, Func<int> indexGetter, Func<int> countGetter, Action<int> indexSetter)
			: base(name, holder)
		{
			if (indexGetter == null)
			{
				throw new ArgumentNullException("indexGetter", "indexGetter null reference.");
			}
			if (countGetter == null || countGetter.Target == null)
			{
				throw new ArgumentNullException("countGetter", "countGetter null reference.");
			}
			if (indexSetter == null || indexSetter.Target == null)
			{
				throw new ArgumentNullException("indexSetter", "indexSetter null reference.");
			}
			m_indexGetter = indexGetter;
			m_countGetter = countGetter;
			m_indexSetter = indexSetter;
		}

		public override string GetLabelDeValorIndex(int index)
		{
			if (index == 0)
			{
				return "Index";
			}
			return index.ToString();
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
			base.valor = m_initialValor;
		}

		protected sealed override void OnStart()
		{
			float num = (float)m_indexGetter() / 10f;
			float initialValor = (base.valor = num);
			m_initialValor = initialValor;
			SaveChanges();
			m_indexGetter = null;
		}

		protected override void ApplyDefault()
		{
			m_indexSetter(0);
		}

		protected override void Apply(float mod)
		{
			int num = m_countGetter();
			int num2 = Mathf.RoundToInt(mod * 1000f);
			if (num2 >= num)
			{
				num2 = Alterador.GetIndexDeMod(mod, num);
				base.valor = (float)num2 / 10f;
			}
			m_indexSetter(num2);
		}

		protected override bool Updating()
		{
			if (m_countGetter != null && !m_countGetter.Target.Equals(null) && m_indexSetter != null)
			{
				return !m_indexSetter.Target.Equals(null);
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
