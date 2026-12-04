using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class AlteradorPorcentajeTriple : AlteradorPorcentaje
	{
		[Range(0f, 100f)]
		[SerializeField]
		private float m_a = 50f;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_b = 50f;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_c = 50f;

		[NonSerialized]
		private float m_last_a;

		[NonSerialized]
		private float m_last_b;

		[NonSerialized]
		private float m_last_c;

		public float a
		{
			get
			{
				return m_a;
			}
			set
			{
				m_a = Mathf.Clamp(value, 0f, 100f);
			}
		}

		public float b
		{
			get
			{
				return m_b;
			}
			set
			{
				m_b = Mathf.Clamp(value, 0f, 100f);
			}
		}

		public float c
		{
			get
			{
				return m_c;
			}
			set
			{
				m_c = Mathf.Clamp(value, 0f, 100f);
			}
		}

		public override bool isInitialState
		{
			get
			{
				if (m_a == 50f && m_b == 50f)
				{
					return m_c == 50f;
				}
				return false;
			}
		}

		public sealed override int cantidadDeModificadores => 3;

		protected AlteradorPorcentajeTriple(string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
		}

		protected override void ResetValores()
		{
			m_a = 50f;
			m_b = 50f;
			m_c = 50f;
		}

		protected sealed override bool IsChanged()
		{
			if (AlteradorPorcentaje.Clamp100(m_a) == m_last_a && AlteradorPorcentaje.Clamp100(m_b) == m_last_b)
			{
				return AlteradorPorcentaje.Clamp100(m_c) != m_last_c;
			}
			return true;
		}

		protected sealed override void SaveChanges()
		{
			m_last_a = AlteradorPorcentaje.Clamp100(m_a);
			m_last_b = AlteradorPorcentaje.Clamp100(m_b);
			m_last_c = AlteradorPorcentaje.Clamp100(m_c);
		}

		protected sealed override void Apply()
		{
			if (m_a == 50f && m_b == 50f && m_c == 50f)
			{
				ApplyDefault();
			}
			else
			{
				Apply(AlteradorPorcentaje.ConvertirPorcentageAModPolarizado(m_a), AlteradorPorcentaje.ConvertirPorcentageAModPolarizado(m_b), AlteradorPorcentaje.ConvertirPorcentageAModPolarizado(m_c));
			}
		}

		protected abstract void ApplyDefault();

		protected abstract void Apply(float aModPolarizado, float bModPolarizado, float cModPolarizado);

		public sealed override void ChangeValues(IList<float> valores)
		{
			if (valores.Count > 0)
			{
				a = valores[0];
			}
			if (valores.Count > 1)
			{
				b = valores[1];
			}
			if (valores.Count > 2)
			{
				c = valores[2];
			}
		}

		public sealed override void ChangeValuesUnclamped(IList<float> valores)
		{
			if (valores.Count > 0)
			{
				m_a = valores[0];
			}
			if (valores.Count > 1)
			{
				m_b = valores[1];
			}
			if (valores.Count > 2)
			{
				m_c = valores[2];
			}
		}

		public sealed override void GetValues(IList<float> result)
		{
			result.Clear();
			result.Add(m_a);
			result.Add(m_b);
			result.Add(m_c);
		}

		public override void GetModificadoresPorDefecto(IList<float> deZeroAUnoModsResult)
		{
			deZeroAUnoModsResult.Clear();
			deZeroAUnoModsResult.Add(0.5f);
			deZeroAUnoModsResult.Add(0.5f);
			deZeroAUnoModsResult.Add(0.5f);
		}

		public override float GetModificadorPorDefecto(int valorIndex)
		{
			return valorIndex switch
			{
				0 => 0.5f, 
				1 => 0.5f, 
				2 => 0.5f, 
				_ => throw new ArgumentOutOfRangeException(valorIndex.ToString()), 
			};
		}

		public override void ChangeValues(int valorIndex, float valor)
		{
			switch (valorIndex)
			{
			case 0:
				a = valor;
				break;
			case 1:
				b = valor;
				break;
			case 2:
				c = valor;
				break;
			default:
				throw new ArgumentOutOfRangeException(valorIndex.ToString());
			}
		}

		public sealed override void LoadDefaultModificar(IList<float> deZeroAUnoMods, int startInclusive = 0, int endExclusive = int.MaxValue)
		{
			if (0 >= startInclusive && 0 < endExclusive)
			{
				deZeroAUnoMods[0] = 0.5f;
			}
			if (1 >= startInclusive && 1 < endExclusive)
			{
				deZeroAUnoMods[1] = 0.5f;
			}
			if (2 >= startInclusive && 2 < endExclusive)
			{
				deZeroAUnoMods[2] = 0.5f;
			}
		}
	}
}
