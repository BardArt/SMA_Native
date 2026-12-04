using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class AlteradorPorcentajeDirectoSingle : AlteradorPorcentaje
	{
		[Range(0f, 100f)]
		[SerializeField]
		private float m_valor;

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

		public override bool isInitialState => AlteradorPorcentaje.Clamp100(m_valor) == 0f;

		public sealed override int cantidadDeModificadores => 1;

		protected AlteradorPorcentajeDirectoSingle(string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
		}

		protected sealed override void Apply()
		{
			if (AlteradorPorcentaje.Clamp100(m_valor) == 0f)
			{
				ApplyDefault();
			}
			else
			{
				Apply(Mathf.Clamp01(m_valor / 100f));
			}
		}

		protected abstract void ApplyDefault();

		protected abstract void Apply(float mod);

		protected override bool IsChanged()
		{
			return AlteradorPorcentaje.Clamp100(m_valor) != m_lastVal;
		}

		protected override void SaveChanges()
		{
			m_lastVal = AlteradorPorcentaje.Clamp100(m_valor);
		}

		public sealed override void ChangeValues(IList<float> valores)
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

		public sealed override void GetValues(IList<float> result)
		{
			result.Clear();
			result.Add(m_valor);
		}

		public override void GetModificadoresPorDefecto(IList<float> deZeroAUnoModsResult)
		{
			deZeroAUnoModsResult.Clear();
			deZeroAUnoModsResult.Add(0f);
		}

		public override float GetModificadorPorDefecto(int valorIndex)
		{
			if (valorIndex == 0)
			{
				return 0f;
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
			m_valor = 0f;
		}

		public sealed override void LoadDefaultModificar(IList<float> deZeroAUnoMods, int startInclusive = 0, int endExclusive = int.MaxValue)
		{
			if (0 >= startInclusive && 0 < endExclusive)
			{
				deZeroAUnoMods[0] = 0f;
			}
		}
	}
}
