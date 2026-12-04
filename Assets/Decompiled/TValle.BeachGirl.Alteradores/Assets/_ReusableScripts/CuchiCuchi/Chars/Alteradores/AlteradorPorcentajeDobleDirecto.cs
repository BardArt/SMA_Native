using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class AlteradorPorcentajeDobleDirecto : AlteradorPorcentaje
	{
		[Range(0f, 100f)]
		[SerializeField]
		private float m_a;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_b;

		[NonSerialized]
		private float m_last_a;

		[NonSerialized]
		private float m_last_b;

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

		public override bool isInitialState
		{
			get
			{
				if (AlteradorPorcentaje.Clamp100(m_a) == 0f)
				{
					return AlteradorPorcentaje.Clamp100(m_b) == 0f;
				}
				return false;
			}
		}

		public sealed override int cantidadDeModificadores => 2;

		protected AlteradorPorcentajeDobleDirecto(string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
		}

		protected override void ResetValores()
		{
			m_a = 0f;
			m_b = 0f;
		}

		protected sealed override bool IsChanged()
		{
			if (AlteradorPorcentaje.Clamp100(m_a) == m_last_a)
			{
				return AlteradorPorcentaje.Clamp100(m_b) != m_last_b;
			}
			return true;
		}

		protected sealed override void SaveChanges()
		{
			m_last_a = AlteradorPorcentaje.Clamp100(m_a);
			m_last_b = AlteradorPorcentaje.Clamp100(m_b);
		}

		protected sealed override void Apply()
		{
			if (AlteradorPorcentaje.Clamp100(m_a) == 0f && AlteradorPorcentaje.Clamp100(m_b) == 0f)
			{
				ApplyDefault();
			}
			else
			{
				Apply(Mathf.Clamp01(m_a / 100f), Mathf.Clamp01(m_b / 100f));
			}
		}

		protected abstract void ApplyDefault();

		protected abstract void Apply(float aMod, float bMod);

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
		}

		public sealed override void GetValues(IList<float> result)
		{
			result.Clear();
			result.Add(m_a);
			result.Add(m_b);
		}

		public override void GetModificadoresPorDefecto(IList<float> deZeroAUnoModsResult)
		{
			deZeroAUnoModsResult.Clear();
			deZeroAUnoModsResult.Add(0f);
			deZeroAUnoModsResult.Add(0f);
		}

		public override float GetModificadorPorDefecto(int valorIndex)
		{
			return valorIndex switch
			{
				0 => 0f, 
				1 => 0f, 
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
			default:
				throw new ArgumentOutOfRangeException(valorIndex.ToString());
			}
		}

		public sealed override void LoadDefaultModificar(IList<float> deZeroAUnoMods, int startInclusive = 0, int endExclusive = int.MaxValue)
		{
			if (0 >= startInclusive && 0 < endExclusive)
			{
				deZeroAUnoMods[0] = 0f;
			}
			if (1 >= startInclusive && 1 < endExclusive)
			{
				deZeroAUnoMods[1] = 0f;
			}
		}
	}
}
