using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public sealed class AlteradorGenericoDirectoDual : AlteradorPorcentajeDobleDirecto
	{
		public delegate void Setter(float a, float b);

		[HideInInspector]
		public bool minValoresSonModDeInicial;

		[HideInInspector]
		public bool maxValoresSonModDeInicial;

		private float m_minA;

		private float m_maxA;

		private float m_initialValueA;

		private float m_minB;

		private float m_maxB;

		private float m_initialValueB;

		private Setter m_setter;

		public override bool isInitialState
		{
			get
			{
				float num = Mathf.InverseLerp(m_minA, m_maxA, m_initialValueA) * 100f;
				float num2 = Mathf.InverseLerp(m_minB, m_maxB, m_initialValueB) * 100f;
				if (Mathf.Approximately(base.a, num))
				{
					return Mathf.Approximately(base.b, num2);
				}
				return false;
			}
		}

		public AlteradorGenericoDirectoDual(string name, HolderDeAlteradores holder, Setter setter, float minA, float maxA, float minB, float maxB)
			: base(name, holder)
		{
			if (setter == null)
			{
				throw new ArgumentNullException("setter", "setter null reference.");
			}
			m_setter = setter;
			m_minA = minA;
			m_maxA = maxA;
			m_minB = minB;
			m_maxB = maxB;
		}

		protected sealed override void OnStart()
		{
			m_initialValueA = 0f;
			m_initialValueB = 0f;
			if (minValoresSonModDeInicial)
			{
				m_minA = m_initialValueA * m_minA;
				m_minB = m_initialValueB * m_minB;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxA = m_initialValueA * m_maxA;
				m_maxB = m_initialValueB * m_maxB;
			}
			if (m_initialValueA < m_minA || m_initialValueA > m_maxA)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValueA = (m_minA + m_maxA) / 2f;
			}
			if (m_initialValueB < m_minB || m_initialValueB > m_maxB)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValueB = (m_minB + m_maxB) / 2f;
			}
			base.a = Mathf.InverseLerp(m_minA, m_maxA, m_initialValueA) * 100f;
			base.b = Mathf.InverseLerp(m_minB, m_maxB, m_initialValueB) * 100f;
		}

		protected override void ResetValores()
		{
			base.a = Mathf.InverseLerp(m_minA, m_maxA, m_initialValueA) * 100f;
			base.b = Mathf.InverseLerp(m_minB, m_maxB, m_initialValueB) * 100f;
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
			m_setter(m_initialValueA, m_initialValueB);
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
			m_setter(m_minA, m_minB);
		}

		protected override void Apply(float aMod, float bMod)
		{
			float num = Mathf.Lerp(m_minA, m_maxA, aMod);
			float num2 = Mathf.Lerp(m_minB, m_maxB, bMod);
			m_setter(num, num2);
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
