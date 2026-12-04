using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public sealed class AlteradorGenericoDualConInicial : AlteradorPorcentajeDoble
	{
		public delegate void Setter(float a, float b);

		public delegate void Getter(out float a, out float b);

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

		private Setter m_setter;

		private Getter m_inicialGetter;

		[SerializeField]
		[ReadOnlyUI]
		private float m_setedAValueDebug;

		[SerializeField]
		[ReadOnlyUI]
		private float m_setedBValueDebug;

		public override bool isInitialState
		{
			get
			{
				float num = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minA, m_middleA, m_maxA, m_initialValueA));
				float num2 = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minB, m_middleB, m_maxB, m_initialValueB));
				if (Mathf.Approximately(base.a, num))
				{
					return Mathf.Approximately(base.b, num2);
				}
				return false;
			}
		}

		public AlteradorGenericoDualConInicial(string name, HolderDeAlteradores holder, Setter setter, Getter inicialGetter, float minA, float maxA, float middleA, float minB, float maxB, float middleB)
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
			if (m_middleA > m_maxA || m_middleA < m_minA)
			{
				throw new InvalidOperationException();
			}
			if (m_middleB > m_maxB || m_middleB < m_minB)
			{
				throw new InvalidOperationException();
			}
		}

		public AlteradorGenericoDualConInicial(string name, HolderDeAlteradores holder, Setter setter, Getter inicialGetter, float minA, float maxA, float minB, float maxB)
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
			middleEsInitialValue = true;
		}

		protected sealed override void OnStart()
		{
			bool flag = false;
			m_inicialGetter(out m_initialValueA, out m_initialValueB);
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
			if (middleEsInitialValue)
			{
				m_middleA = m_initialValueA;
				if (m_middleA > m_maxA || m_middleA < m_minA)
				{
					throw new InvalidOperationException();
				}
				m_middleB = m_initialValueB;
				if (m_middleB > m_maxB || m_middleB < m_minB)
				{
					throw new InvalidOperationException();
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
			base.a = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minA, m_middleA, m_maxA, m_initialValueA));
			base.b = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minB, m_middleB, m_maxB, m_initialValueB));
			m_inicialGetter = null;
		}

		protected override void ResetValores()
		{
			base.a = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minA, m_middleA, m_maxA, m_initialValueA));
			base.b = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_minB, m_middleB, m_maxB, m_initialValueB));
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
			m_setter(m_initialValueA, m_initialValueB);
			if (Application.isEditor)
			{
				m_setedAValueDebug = m_initialValueA;
				m_setedBValueDebug = m_initialValueB;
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
			m_setter(m_middleA, m_middleB);
			if (Application.isEditor)
			{
				m_setedAValueDebug = m_middleA;
				m_setedBValueDebug = m_middleB;
			}
		}

		protected override void Apply(float aModPolarizado, float bModPolarizado)
		{
			float setedAValueDebug = MathfExtension.LerpPolarizado(m_minA, m_middleA, m_maxA, aModPolarizado);
			float setedBValueDebug = MathfExtension.LerpPolarizado(m_minB, m_middleB, m_maxB, bModPolarizado);
			m_setter(setedAValueDebug, setedBValueDebug);
			if (Application.isEditor)
			{
				m_setedAValueDebug = setedAValueDebug;
				m_setedBValueDebug = setedBValueDebug;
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
