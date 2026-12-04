using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class AlteradorPorcentajeSeptupleDirecto : AlteradorPorcentaje
	{
		[Range(0f, 100f)]
		[SerializeField]
		private float m_a;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_b;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_c;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_d;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_e;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_f;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_g;

		[NonSerialized]
		private float m_last_a;

		[NonSerialized]
		private float m_last_b;

		[NonSerialized]
		private float m_last_c;

		[NonSerialized]
		private float m_last_d;

		[NonSerialized]
		private float m_last_e;

		[NonSerialized]
		private float m_last_f;

		[NonSerialized]
		private float m_last_g;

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

		public float d
		{
			get
			{
				return m_d;
			}
			set
			{
				m_d = Mathf.Clamp(value, 0f, 100f);
			}
		}

		public float e
		{
			get
			{
				return m_e;
			}
			set
			{
				m_e = Mathf.Clamp(value, 0f, 100f);
			}
		}

		public float f
		{
			get
			{
				return m_f;
			}
			set
			{
				m_f = Mathf.Clamp(value, 0f, 100f);
			}
		}

		public float g
		{
			get
			{
				return m_g;
			}
			set
			{
				m_g = Mathf.Clamp(value, 0f, 100f);
			}
		}

		public override bool isInitialState
		{
			get
			{
				if (AlteradorPorcentaje.Clamp100(m_a) == 0f && AlteradorPorcentaje.Clamp100(m_b) == 0f && AlteradorPorcentaje.Clamp100(m_c) == 0f && AlteradorPorcentaje.Clamp100(m_d) == 0f && AlteradorPorcentaje.Clamp100(m_e) == 0f && AlteradorPorcentaje.Clamp100(m_f) == 0f)
				{
					return AlteradorPorcentaje.Clamp100(m_g) == 0f;
				}
				return false;
			}
		}

		public sealed override int cantidadDeModificadores => 7;

		protected AlteradorPorcentajeSeptupleDirecto(string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
		}

		protected override void ResetValores()
		{
			m_a = 0f;
			m_b = 0f;
			m_c = 0f;
			m_d = 0f;
			m_e = 0f;
			m_f = 0f;
			m_g = 0f;
		}

		protected sealed override bool IsChanged()
		{
			if (AlteradorPorcentaje.Clamp100(m_a) == m_last_a && AlteradorPorcentaje.Clamp100(m_b) == m_last_b && AlteradorPorcentaje.Clamp100(m_c) == m_last_c && AlteradorPorcentaje.Clamp100(m_d) == m_last_d && AlteradorPorcentaje.Clamp100(m_e) == m_last_e && AlteradorPorcentaje.Clamp100(m_f) == m_last_f)
			{
				return AlteradorPorcentaje.Clamp100(m_g) != m_last_g;
			}
			return true;
		}

		protected sealed override void SaveChanges()
		{
			m_last_a = AlteradorPorcentaje.Clamp100(m_a);
			m_last_b = AlteradorPorcentaje.Clamp100(m_b);
			m_last_c = AlteradorPorcentaje.Clamp100(m_c);
			m_last_d = AlteradorPorcentaje.Clamp100(m_d);
			m_last_e = AlteradorPorcentaje.Clamp100(m_e);
			m_last_f = AlteradorPorcentaje.Clamp100(m_f);
			m_last_g = AlteradorPorcentaje.Clamp100(m_g);
		}

		protected sealed override void Apply()
		{
			if (AlteradorPorcentaje.Clamp100(m_a) == 0f && AlteradorPorcentaje.Clamp100(m_b) == 0f && AlteradorPorcentaje.Clamp100(m_c) == 0f && AlteradorPorcentaje.Clamp100(m_d) == 0f && AlteradorPorcentaje.Clamp100(m_e) == 0f && AlteradorPorcentaje.Clamp100(m_f) == 0f && AlteradorPorcentaje.Clamp100(m_g) == 0f)
			{
				ApplyDefault();
			}
			else
			{
				Apply(Mathf.Clamp01(m_a / 100f), Mathf.Clamp01(m_b / 100f), Mathf.Clamp01(m_c / 100f), Mathf.Clamp01(m_d / 100f), Mathf.Clamp01(m_e / 100f), Mathf.Clamp01(m_f / 100f), Mathf.Clamp01(m_g / 100f));
			}
		}

		protected abstract void ApplyDefault();

		protected abstract void Apply(float aMod, float bMod, float cMod, float dMod, float eMod, float fMod, float gMod);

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
			if (valores.Count > 3)
			{
				d = valores[3];
			}
			if (valores.Count > 4)
			{
				e = valores[4];
			}
			if (valores.Count > 5)
			{
				f = valores[5];
			}
			if (valores.Count > 6)
			{
				g = valores[6];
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
			if (valores.Count > 3)
			{
				m_d = valores[3];
			}
			if (valores.Count > 4)
			{
				m_e = valores[4];
			}
			if (valores.Count > 5)
			{
				m_f = valores[5];
			}
			if (valores.Count > 6)
			{
				m_g = valores[6];
			}
		}

		public sealed override void GetValues(IList<float> result)
		{
			result.Clear();
			result.Add(m_a);
			result.Add(m_b);
			result.Add(m_c);
			result.Add(m_d);
			result.Add(m_e);
			result.Add(m_f);
			result.Add(m_g);
		}

		public override void GetModificadoresPorDefecto(IList<float> deZeroAUnoModsResult)
		{
			deZeroAUnoModsResult.Clear();
			deZeroAUnoModsResult.Add(0f);
			deZeroAUnoModsResult.Add(0f);
			deZeroAUnoModsResult.Add(0f);
			deZeroAUnoModsResult.Add(0f);
			deZeroAUnoModsResult.Add(0f);
			deZeroAUnoModsResult.Add(0f);
			deZeroAUnoModsResult.Add(0f);
		}

		public override float GetModificadorPorDefecto(int valorIndex)
		{
			return valorIndex switch
			{
				0 => 0f, 
				1 => 0f, 
				2 => 0f, 
				3 => 0f, 
				4 => 0f, 
				5 => 0f, 
				6 => 0f, 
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
			case 3:
				d = valor;
				break;
			case 4:
				e = valor;
				break;
			case 5:
				f = valor;
				break;
			case 6:
				g = valor;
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
			if (2 >= startInclusive && 2 < endExclusive)
			{
				deZeroAUnoMods[2] = 0f;
			}
			if (3 >= startInclusive && 3 < endExclusive)
			{
				deZeroAUnoMods[3] = 0f;
			}
			if (4 >= startInclusive && 4 < endExclusive)
			{
				deZeroAUnoMods[4] = 0f;
			}
			if (5 >= startInclusive && 5 < endExclusive)
			{
				deZeroAUnoMods[5] = 0f;
			}
			if (6 >= startInclusive && 6 < endExclusive)
			{
				deZeroAUnoMods[6] = 0f;
			}
		}
	}
}
