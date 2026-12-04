using System;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public sealed class AlteradorGenericoDual : AlteradorPorcentajeDoble
	{
		private float m_minA;

		private float m_maxA;

		private float m_defValueA;

		private float m_minB;

		private float m_maxB;

		private float m_defValueB;

		private Action<float, float> m_setter;

		public bool invertirValoresA;

		public bool invertirValoresB;

		public AlteradorGenericoDual(string name, HolderDeAlteradores holder, Action<float, float> setter, float defValueA, float minA, float maxA, float defValueB, float minB, float maxB)
			: base(name, holder)
		{
			if (setter == null)
			{
				throw new ArgumentNullException("setter", "setter null reference.");
			}
			m_setter = setter;
			m_minA = minA;
			m_maxA = maxA;
			m_defValueA = defValueA;
			m_minB = minB;
			m_maxB = maxB;
			m_defValueB = defValueB;
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
		}

		protected sealed override void OnStart()
		{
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
			m_setter(m_defValueA, m_defValueB);
		}

		protected sealed override void Apply(float aModPolarizado, float bModPolarizado)
		{
			float arg = MathfExtension.LerpPolarizado(m_minA, m_defValueA, m_maxA, aModPolarizado, invertirValoresA);
			float arg2 = MathfExtension.LerpPolarizado(m_minB, m_defValueB, m_maxB, bModPolarizado, invertirValoresB);
			m_setter(arg, arg2);
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
