using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public sealed class AlteradorGenericoTripleConInicial : AlteradorPorcentajeTriple
	{
		public delegate void Setter(float a, float b, float c);

		public delegate void Getter(out float a, out float b, out float c);

		public readonly bool middleEsInitialValue;

		[HideInInspector]
		public bool minValoresSonModDeInicial;

		[HideInInspector]
		public bool maxValoresSonModDeInicial;

		[HideInInspector]
		public bool middleValoresSonModDeInicial;

		[SerializeField]
		[ReadOnlyUI]
		private float m_initialValueA;

		private float m_minA;

		private float m_maxA;

		private float m_middleA;

		[SerializeField]
		[ReadOnlyUI]
		private float m_initialValueB;

		private float m_minB;

		private float m_maxB;

		private float m_middleB;

		[SerializeField]
		[ReadOnlyUI]
		private float m_initialValueC;

		private float m_minC;

		private float m_maxC;

		private float m_middleC;

		private Setter m_setter;

		private Getter m_inicialGetter;

		[SerializeField]
		[ReadOnlyUI]
		private float m_setedAValueDebug;

		[SerializeField]
		[ReadOnlyUI]
		private float m_setedBValueDebug;

		[SerializeField]
		[ReadOnlyUI]
		private float m_setedCValueDebug;

		public override bool isInitialState
		{
			get
			{
				float num = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minA, m_middleA, m_maxA, m_initialValueA));
				float num2 = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minB, m_middleB, m_maxB, m_initialValueB));
				float num3 = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minC, m_middleC, m_maxC, m_initialValueC));
				if (Mathf.Approximately(base.a, num) && Mathf.Approximately(base.b, num2))
				{
					return Mathf.Approximately(base.c, num3);
				}
				return false;
			}
		}

		public AlteradorGenericoTripleConInicial(string name, HolderDeAlteradores holder, Setter setter, Getter inicialGetter, float minA, float maxA, float middleA, float minB, float maxB, float middleB, float minC, float maxC, float middleC)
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
			m_middleA = middleA;
			m_minB = minB;
			m_maxB = maxB;
			m_middleB = middleB;
			m_minC = minC;
			m_maxC = maxC;
			m_middleC = middleC;
			if (m_middleA > m_maxA || m_middleA < m_minA)
			{
				throw new InvalidOperationException();
			}
			if (m_middleB > m_maxB || m_middleB < m_minB)
			{
				throw new InvalidOperationException();
			}
			if (m_middleC > m_maxC || m_middleC < m_minC)
			{
				throw new InvalidOperationException();
			}
		}

		public AlteradorGenericoTripleConInicial(string name, HolderDeAlteradores holder, Setter setter, Getter inicialGetter, float minA, float maxA, float minB, float maxB, float minC, float maxC)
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
			middleEsInitialValue = true;
		}

		protected sealed override void OnStart()
		{
			bool flag = false;
			m_inicialGetter(out m_initialValueA, out m_initialValueB, out m_initialValueC);
			if (minValoresSonModDeInicial)
			{
				m_minA = m_initialValueA * m_minA;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxA = m_initialValueA * m_maxA;
			}
			if (middleValoresSonModDeInicial)
			{
				m_middleA = m_initialValueA * m_middleA;
			}
			if (minValoresSonModDeInicial)
			{
				m_minB = m_initialValueB * m_minB;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxB = m_initialValueB * m_maxB;
			}
			if (middleValoresSonModDeInicial)
			{
				m_middleB = m_initialValueB * m_middleB;
			}
			if (minValoresSonModDeInicial)
			{
				m_minC = m_initialValueC * m_minC;
			}
			if (maxValoresSonModDeInicial)
			{
				m_maxC = m_initialValueC * m_maxC;
			}
			if (middleValoresSonModDeInicial)
			{
				m_middleC = m_initialValueC * m_middleC;
			}
			if (middleEsInitialValue)
			{
				m_middleA = m_initialValueA;
				if (m_middleA > m_maxA)
				{
					m_maxA = m_middleA;
				}
				if (m_middleA < m_minA)
				{
					m_minA = m_middleA;
				}
				m_middleB = m_initialValueB;
				if (m_middleB > m_maxB)
				{
					m_maxB = m_middleB;
				}
				if (m_middleB < m_minB)
				{
					m_minB = m_middleB;
				}
				m_middleC = m_initialValueC;
				if (m_middleC > m_maxC)
				{
					m_maxC = m_middleC;
				}
				if (m_middleC < m_minC)
				{
					m_minC = m_middleC;
				}
			}
			if (m_initialValueA < m_minA)
			{
				Debug.LogWarning("Initial a value fuera de rango en alterador " + base.nombre + ", valor inicial=" + m_initialValueA + ", min=" + m_minA, base.owner);
				m_initialValueA = m_minA;
			}
			else if (m_initialValueA > m_maxA)
			{
				Debug.LogWarning("Initial a value fuera de rango en alterador " + base.nombre + ", valor inicial=" + m_initialValueA + ", max=" + m_maxA, base.owner);
				m_initialValueA = m_maxA;
			}
			if (m_initialValueB < m_minB)
			{
				Debug.LogWarning("Initial b value fuera de rango en alterador " + base.nombre + ", valor inicial=" + m_initialValueB + ", min=" + m_minB, base.owner);
				m_initialValueB = m_minB;
			}
			else if (m_initialValueB > m_maxB)
			{
				Debug.LogWarning("Initial b value fuera de rango en alterador " + base.nombre + ", valor inicial=" + m_initialValueB + ", max=" + m_maxB, base.owner);
				m_initialValueB = m_maxB;
			}
			if (m_initialValueC < m_minC)
			{
				Debug.LogWarning("Initial b value fuera de rango en alterador " + base.nombre + ", valor inicial=" + m_initialValueB + ", min=" + m_minC, base.owner);
				m_initialValueC = m_minC;
			}
			else if (m_initialValueC > m_maxC)
			{
				Debug.LogWarning("Initial c value fuera de rango en alterador " + base.nombre + ", valor inicial=" + m_initialValueC + ", max=" + m_maxC, base.owner);
				m_initialValueC = m_maxC;
			}
			base.a = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minA, m_middleA, m_maxA, m_initialValueA));
			base.b = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minB, m_middleB, m_maxB, m_initialValueB));
			base.c = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minC, m_middleC, m_maxC, m_initialValueC));
			m_inicialGetter = null;
		}

		protected override void ResetValores()
		{
			base.a = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minA, m_middleA, m_maxA, m_initialValueA));
			base.b = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minB, m_middleB, m_maxB, m_initialValueB));
			base.c = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minC, m_middleC, m_maxC, m_initialValueC));
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
			m_setter(m_initialValueA, m_initialValueB, m_initialValueC);
			if (Application.isEditor)
			{
				m_setedAValueDebug = m_initialValueA;
				m_setedBValueDebug = m_initialValueB;
				m_setedCValueDebug = m_initialValueC;
			}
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
			m_setter(m_middleA, m_middleB, m_middleC);
			if (Application.isEditor)
			{
				m_setedAValueDebug = m_middleA;
				m_setedBValueDebug = m_middleB;
				m_setedCValueDebug = m_middleC;
			}
		}

		protected override void Apply(float aModPolarizado, float bModPolarizado, float cModPolarizado)
		{
			float setedAValueDebug = MathfExtension.LerpPolarizado(m_minA, m_middleA, m_maxA, aModPolarizado);
			float setedBValueDebug = MathfExtension.LerpPolarizado(m_minB, m_middleB, m_maxB, bModPolarizado);
			float setedCValueDebug = MathfExtension.LerpPolarizado(m_minC, m_middleC, m_maxC, cModPolarizado);
			m_setter(setedAValueDebug, setedBValueDebug, setedCValueDebug);
			if (Application.isEditor)
			{
				m_setedAValueDebug = setedAValueDebug;
				m_setedBValueDebug = setedBValueDebug;
				m_setedCValueDebug = setedCValueDebug;
			}
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
