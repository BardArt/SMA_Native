using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public sealed class AlteradorGenericoDirectoQuadrupleConInicial : AlteradorPorcentajeCuadrupleDirecto
	{
		public delegate void Setter(float a, float b, float c, float d);

		public delegate void Getter(out float a, out float b, out float c, out float d);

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

		private float m_minC;

		private float m_maxC;

		private float m_initialValueC;

		private float m_minD;

		private float m_maxD;

		private float m_initialValueD;

		private Setter m_setter;

		private Getter m_inicialGetter;

		public override bool isInitialState
		{
			get
			{
				float num = Mathf.InverseLerp(m_minA, m_maxA, m_initialValueA) * 100f;
				float num2 = Mathf.InverseLerp(m_minB, m_maxB, m_initialValueB) * 100f;
				float num3 = Mathf.InverseLerp(m_minC, m_maxC, m_initialValueC) * 100f;
				float num4 = Mathf.InverseLerp(m_minD, m_maxD, m_initialValueD) * 100f;
				if (Mathf.Approximately(base.a, num) && Mathf.Approximately(base.b, num2) && Mathf.Approximately(base.c, num3))
				{
					return Mathf.Approximately(base.d, num4);
				}
				return false;
			}
		}

		public AlteradorGenericoDirectoQuadrupleConInicial(string name, HolderDeAlteradores holder, Setter setter, Getter inicialGetter, float minA, float maxA, float minB, float maxB, float minC, float maxC, float minD, float maxD)
			: base(name, holder)
		{
			if (setter == null)
			{
				throw new ArgumentNullException("setter", "setter null reference.");
			}
			if (inicialGetter == null)
			{
				throw new ArgumentNullException("inicialGetter", "inicialGetter null reference.");
			}
			m_inicialGetter = inicialGetter;
			m_setter = setter;
			m_minA = minA;
			m_maxA = maxA;
			m_minB = minB;
			m_maxB = maxB;
			m_minC = minC;
			m_maxC = maxC;
			m_minD = minD;
			m_maxD = maxD;
		}

		protected sealed override void OnStart()
		{
			bool flag = false;
			m_inicialGetter(out m_initialValueA, out m_initialValueB, out m_initialValueC, out m_initialValueD);
			if (minValoresSonModDeInicial)
			{
				m_minA = m_initialValueA * m_minA;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxA = m_initialValueA * m_maxA;
			}
			if (minValoresSonModDeInicial)
			{
				m_minB = m_initialValueB * m_minB;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxB = m_initialValueB * m_maxB;
			}
			if (minValoresSonModDeInicial)
			{
				m_minC = m_initialValueC * m_minC;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxC = m_initialValueC * m_maxC;
			}
			if (minValoresSonModDeInicial)
			{
				m_minD = m_initialValueD * m_minD;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxD = m_initialValueD * m_maxD;
			}
			if (m_initialValueA < m_minA || m_initialValueA > m_maxA)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValueA = (m_minA + m_maxA) / 2f;
				flag = true;
			}
			if (m_initialValueB < m_minB || m_initialValueB > m_maxB)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValueB = (m_minB + m_maxB) / 2f;
				flag = true;
			}
			if (m_initialValueC < m_minC || m_initialValueC > m_maxC)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValueC = (m_minC + m_maxC) / 2f;
				flag = true;
			}
			if (m_initialValueD < m_minD || m_initialValueD > m_maxD)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValueD = (m_minD + m_maxD) / 2f;
				flag = true;
			}
			base.a = Mathf.InverseLerp(m_minA, m_maxA, m_initialValueA) * 100f;
			base.b = Mathf.InverseLerp(m_minB, m_maxB, m_initialValueB) * 100f;
			base.c = Mathf.InverseLerp(m_minC, m_maxC, m_initialValueC) * 100f;
			base.d = Mathf.InverseLerp(m_minD, m_maxD, m_initialValueD) * 100f;
			m_inicialGetter = null;
		}

		protected override void ResetValores()
		{
			base.a = Mathf.InverseLerp(m_minA, m_maxA, m_initialValueA) * 100f;
			base.b = Mathf.InverseLerp(m_minB, m_maxB, m_initialValueB) * 100f;
			base.c = Mathf.InverseLerp(m_minC, m_maxC, m_initialValueC) * 100f;
			base.d = Mathf.InverseLerp(m_minD, m_maxD, m_initialValueD) * 100f;
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
			m_setter(m_initialValueA, m_initialValueB, m_initialValueC, m_initialValueD);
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
			m_setter(m_minA, m_minB, m_minC, m_minD);
		}

		protected override void Apply(float aMod, float bMod, float cMod, float dMod)
		{
			float num = Mathf.Lerp(m_minA, m_maxA, aMod);
			float num2 = Mathf.Lerp(m_minB, m_maxB, bMod);
			float num3 = Mathf.Lerp(m_minC, m_maxC, cMod);
			float num4 = Mathf.Lerp(m_minD, m_maxD, dMod);
			m_setter(num, num2, num3, num4);
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
