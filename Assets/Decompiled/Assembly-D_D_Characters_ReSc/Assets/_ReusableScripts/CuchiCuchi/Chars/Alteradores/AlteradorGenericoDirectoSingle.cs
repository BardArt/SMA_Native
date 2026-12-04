using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorGenericoDirectoSingle : AlteradorPorcentajeDirectoSingle
	{
		[HideInInspector]
		public float outPower = 1f;

		private float m_max;

		private float m_defValue;

		private Action<float> m_setter;

		public AlteradorGenericoDirectoSingle(string name, HolderDeAlteradores holder, Action<float> setter, float defValue, float max)
			: base(name, holder)
		{
			if (setter == null)
			{
				throw new ArgumentNullException("setter", "setter null reference.");
			}
			m_setter = setter;
			m_max = max;
			m_defValue = defValue;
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
			m_setter(m_defValue);
		}

		protected sealed override void Apply(float mod)
		{
			float obj = ((outPower != 1f) ? Mathf.Lerp(m_defValue, m_max, mod.OutPow(outPower)) : Mathf.Lerp(m_defValue, m_max, mod));
			m_setter(obj);
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
