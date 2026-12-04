using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class AlteradorPorcentajeSingle : AlteradorPorcentaje
	{
		[Range(0f, 100f)]
		[SerializeField]
		private float m_valor = 50f;

		private Func<float> m_minValueGetter;

		private Func<float> m_maxValueGetter;

		[NonSerialized]
		private float m_lastVal;

		public float valor
		{
			get
			{
				return m_valor;
			}
			set
			{
				m_valor = Mathf.Clamp(value, 0f, 100f);
			}
		}

		public override bool isInitialState => m_valor == 50f;

		public sealed override int cantidadDeModificadores => 1;

		protected AlteradorPorcentajeSingle(string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
		}

		protected AlteradorPorcentajeSingle(string name, HolderDeAlteradores holder, Func<float> minValueGetter, Func<float> maxValueGetter)
			: base(name, holder)
		{
			m_minValueGetter = minValueGetter;
			m_maxValueGetter = maxValueGetter;
		}

		protected sealed override void Apply()
		{
			bool flag = m_minValueGetter != null;
			bool flag2 = m_maxValueGetter != null;
			float num = ((!flag && !flag2) ? m_valor : ((flag && !flag2) ? Mathf.Clamp(m_valor, m_minValueGetter(), float.MaxValue) : ((!flag2 || flag) ? Mathf.Clamp(m_valor, m_minValueGetter(), m_maxValueGetter()) : Mathf.Clamp(m_valor, float.MinValue, m_maxValueGetter()))));
			if (num == 50f)
			{
				ApplyDefault();
				return;
			}
			Apply(AlteradorPorcentaje.ConvertirPorcentageAModPolarizado(num));
			if (num < 50f)
			{
				ApplyHaciaAbajo(AlteradorPorcentaje.ConvertirPorcentageAMod(num));
			}
			else
			{
				ApplyHaciaArriba(AlteradorPorcentaje.ConvertirPorcentageAMod(num));
			}
		}

		protected abstract void ApplyDefault();

		protected abstract void Apply(float modPolarizado);

		protected abstract void ApplyHaciaAbajo(float mod);

		protected abstract void ApplyHaciaArriba(float mod);

		protected override bool IsChanged()
		{
			return AlteradorPorcentaje.Clamp100(m_valor) != m_lastVal;
		}

		protected override void SaveChanges()
		{
			m_lastVal = AlteradorPorcentaje.Clamp100(m_valor);
		}

		public override void ChangeValues(IList<float> valores)
		{
			if (valores.Count > 0)
			{
				valor = valores[0];
			}
		}

		public sealed override void ChangeValuesUnclamped(IList<float> valores)
		{
			if (valores.Count > 0)
			{
				m_valor = valores[0];
			}
		}

		public override void GetValues(IList<float> result)
		{
			result.Clear();
			result.Add(m_valor);
		}

		public override void GetModificadoresPorDefecto(IList<float> deZeroAUnoModsResult)
		{
			deZeroAUnoModsResult.Clear();
			deZeroAUnoModsResult.Add(0.5f);
		}

		public override float GetModificadorPorDefecto(int valorIndex)
		{
			if (valorIndex == 0)
			{
				return 0.5f;
			}
			throw new ArgumentOutOfRangeException(valorIndex.ToString());
		}

		public override void ChangeValues(int valorIndex, float valor)
		{
			if (valorIndex == 0)
			{
				this.valor = valor;
				return;
			}
			throw new ArgumentOutOfRangeException(valorIndex.ToString());
		}

		protected override void ResetValores()
		{
			m_valor = 50f;
		}

		public sealed override void LoadDefaultModificar(IList<float> deZeroAUnoMods, int startInclusive = 0, int endExclusive = int.MaxValue)
		{
			if (0 >= startInclusive && 0 < endExclusive)
			{
				deZeroAUnoMods[0] = 0.5f;
			}
		}
	}
}
