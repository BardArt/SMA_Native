using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public sealed class AlteradorGenericoDirectoSeptuple : AlteradorPorcentajeSeptupleDirecto
	{
		public delegate void Setter(float a, float b, float c, float d, float e, float f, float g);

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

		private float m_minE;

		private float m_maxE;

		private float m_initialValueE;

		private float m_minF;

		private float m_maxF;

		private float m_initialValueF;

		private float m_minG;

		private float m_maxG;

		private float m_initialValueG;

		private Setter m_setter;

		public override bool isInitialState
		{
			get
			{
				float num = Mathf.InverseLerp(m_minA, m_maxA, m_initialValueA) * 100f;
				float num2 = Mathf.InverseLerp(m_minB, m_maxB, m_initialValueB) * 100f;
				float num3 = Mathf.InverseLerp(m_minC, m_maxC, m_initialValueC) * 100f;
				float num4 = Mathf.InverseLerp(m_minD, m_maxD, m_initialValueD) * 100f;
				float num5 = Mathf.InverseLerp(m_minE, m_maxE, m_initialValueE) * 100f;
				float num6 = Mathf.InverseLerp(m_minF, m_maxF, m_initialValueF) * 100f;
				float num7 = Mathf.InverseLerp(m_minG, m_maxG, m_initialValueG) * 100f;
				if (Mathf.Approximately(base.a, num) && Mathf.Approximately(base.b, num2) && Mathf.Approximately(base.c, num3) && Mathf.Approximately(base.d, num4) && Mathf.Approximately(base.e, num5) && Mathf.Approximately(base.f, num6))
				{
					return Mathf.Approximately(base.g, num7);
				}
				return false;
			}
		}

		public AlteradorGenericoDirectoSeptuple(string name, HolderDeAlteradores holder, Setter setter, float minA, float maxA, float minB, float maxB, float minC, float maxC, float minD, float maxD, float minE, float maxE, float minF, float maxF, float minG, float maxG)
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
			m_minC = minC;
			m_maxC = maxC;
			m_minD = minD;
			m_maxD = maxD;
			m_minE = minE;
			m_maxE = maxE;
			m_minF = minF;
			m_maxF = maxF;
			m_minG = minG;
			m_maxG = maxG;
		}

		protected sealed override void OnStart()
		{
			bool flag = false;
			m_initialValueA = 0f;
			m_initialValueB = 0f;
			m_initialValueC = 0f;
			m_initialValueD = 0f;
			m_initialValueE = 0f;
			m_initialValueF = 0f;
			m_initialValueG = 0f;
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
			if (minValoresSonModDeInicial)
			{
				m_minE = m_initialValueE * m_minE;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxE = m_initialValueE * m_maxE;
			}
			if (minValoresSonModDeInicial)
			{
				m_minF = m_initialValueF * m_minF;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxF = m_initialValueF * m_maxF;
			}
			if (minValoresSonModDeInicial)
			{
				m_minG = m_initialValueG * m_minG;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxG = m_initialValueG * m_maxG;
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
			if (m_initialValueE < m_minE || m_initialValueE > m_maxE)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValueE = (m_minE + m_maxE) / 2f;
				flag = true;
			}
			if (m_initialValueF < m_minF || m_initialValueF > m_maxF)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValueF = (m_minF + m_maxF) / 2f;
				flag = true;
			}
			if (m_initialValueG < m_minG || m_initialValueG > m_maxG)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValueG = (m_minG + m_maxG) / 2f;
				flag = true;
			}
			base.a = Mathf.InverseLerp(m_minA, m_maxA, m_initialValueA) * 100f;
			base.b = Mathf.InverseLerp(m_minB, m_maxB, m_initialValueB) * 100f;
			base.c = Mathf.InverseLerp(m_minC, m_maxC, m_initialValueC) * 100f;
			base.d = Mathf.InverseLerp(m_minD, m_maxD, m_initialValueD) * 100f;
			base.e = Mathf.InverseLerp(m_minE, m_maxE, m_initialValueE) * 100f;
			base.f = Mathf.InverseLerp(m_minF, m_maxF, m_initialValueF) * 100f;
			base.g = Mathf.InverseLerp(m_minG, m_maxG, m_initialValueG) * 100f;
		}

		protected override void ResetValores()
		{
			base.a = Mathf.InverseLerp(m_minA, m_maxA, m_initialValueA) * 100f;
			base.b = Mathf.InverseLerp(m_minB, m_maxB, m_initialValueB) * 100f;
			base.c = Mathf.InverseLerp(m_minC, m_maxC, m_initialValueC) * 100f;
			base.d = Mathf.InverseLerp(m_minD, m_maxD, m_initialValueD) * 100f;
			base.e = Mathf.InverseLerp(m_minE, m_maxE, m_initialValueE) * 100f;
			base.f = Mathf.InverseLerp(m_minF, m_maxF, m_initialValueF) * 100f;
			base.g = Mathf.InverseLerp(m_minG, m_maxG, m_initialValueG) * 100f;
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
			m_setter(m_initialValueA, m_initialValueB, m_initialValueC, m_initialValueD, m_initialValueE, m_initialValueF, m_initialValueG);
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
			m_setter(m_minA, m_minB, m_minC, m_minD, m_minE, m_minF, m_minG);
		}

		protected override void Apply(float aMod, float bMod, float cMod, float dMod, float eMod, float fMod, float gMod)
		{
			float num = Mathf.Lerp(m_minA, m_maxA, aMod);
			float num2 = Mathf.Lerp(m_minB, m_maxB, bMod);
			float num3 = Mathf.Lerp(m_minC, m_maxC, cMod);
			float num4 = Mathf.Lerp(m_minD, m_maxD, dMod);
			float num5 = Mathf.Lerp(m_minE, m_maxE, eMod);
			float num6 = Mathf.Lerp(m_minF, m_maxF, fMod);
			float num7 = Mathf.Lerp(m_minG, m_maxG, gMod);
			m_setter(num, num2, num3, num4, num5, num6, num7);
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
