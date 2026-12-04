using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorGenericoSingle : AlteradorPorcentajeSingle
	{
		private float m_min;

		private float m_max;

		private float m_defValue;

		private Func<float> m_defValueGetter;

		private readonly Action<float> m_setter;

		public AlteradorGenericoSingle(string name, HolderDeAlteradores holder, Action<float> setter, Func<float> defValueGetter, float min, float max)
			: base(name, holder)
		{
			if (setter == null || setter.Target.Equals(null))
			{
				throw new ArgumentNullException("setter", "setter null reference.");
			}
			if (defValueGetter == null)
			{
				throw new ArgumentNullException("defValueGetter", "defValueGetter null reference.");
			}
			m_setter = setter;
			m_min = min;
			m_max = max;
			m_defValueGetter = defValueGetter;
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
		}

		protected sealed override void OnStart()
		{
			m_defValue = m_defValueGetter();
			m_defValueGetter = null;
		}

		protected sealed override bool Updating()
		{
			if (m_setter != null)
			{
				return !m_setter.Target.Equals(null);
			}
			return false;
		}

		protected sealed override void ApplyDefault()
		{
			m_setter(m_defValue);
		}

		protected sealed override void ApplyHaciaAbajo(float mod)
		{
			float obj = Mathf.Lerp(m_defValue, m_min, mod);
			m_setter(obj);
		}

		protected sealed override void ApplyHaciaArriba(float mod)
		{
			float obj = Mathf.Lerp(m_defValue, m_max, mod);
			m_setter(obj);
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}

		protected sealed override void Apply(float modPolarizado)
		{
		}
	}
}
