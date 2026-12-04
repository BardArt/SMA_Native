using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public sealed class AlteradorGenericoConInicial : AlteradorPorcentajeSingle
	{
		public delegate void Setter(float a);

		public delegate float Getter();

		public readonly bool middleEsInitialValue;

		[HideInInspector]
		public bool minValoresSonModDeInicial;

		[HideInInspector]
		public bool maxValoresSonModDeInicial;

		[HideInInspector]
		public bool middleValoresSonModDeInicial;

		private float m_min;

		private float m_max;

		private float m_middle;

		[SerializeField]
		[ReadOnlyUI]
		private float m_initialValue;

		private Setter m_setter;

		private Getter m_inicialGetter;

		[SerializeField]
		[ReadOnlyUI]
		private float m_setedValueDebug;

		public override bool isInitialState
		{
			get
			{
				float b = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_min, m_middle, m_max, m_initialValue));
				return Mathf.Approximately(base.valor, b);
			}
		}

		public AlteradorGenericoConInicial(string name, HolderDeAlteradores holder, Setter setter, Getter inicialGetter, float min, float max, float middle)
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
			m_min = min;
			m_max = max;
			m_middle = middle;
			if (m_middle > m_max || m_middle < m_min)
			{
				throw new InvalidOperationException();
			}
		}

		public AlteradorGenericoConInicial(string name, HolderDeAlteradores holder, Setter setter, Getter inicialGetter, float min, float max)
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
			m_min = min;
			m_max = max;
			middleEsInitialValue = true;
		}

		protected sealed override void OnStart()
		{
			m_initialValue = m_inicialGetter();
			if (minValoresSonModDeInicial)
			{
				m_min = m_initialValue * m_min;
			}
			if (maxValoresSonModDeInicial)
			{
				m_max = m_initialValue * m_max;
			}
			if (middleValoresSonModDeInicial)
			{
				m_middle = m_initialValue * m_middle;
			}
			if (middleEsInitialValue)
			{
				m_middle = m_initialValue;
				if (m_middle > m_max || m_middle < m_min)
				{
					throw new InvalidOperationException();
				}
			}
			if (m_initialValue < m_min)
			{
				Debug.LogWarning("Initial value fuera de rango en alterador " + base.nombre + ", valor inicial=" + m_initialValue + ", min=" + m_min, base.owner);
				m_initialValue = m_min;
			}
			else if (m_initialValue > m_max)
			{
				Debug.LogWarning("Initial value fuera de rango en alterador " + base.nombre + ", valor inicial=" + m_initialValue + ", max=" + m_max, base.owner);
				m_initialValue = m_max;
			}
			base.valor = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_min, m_middle, m_max, m_initialValue));
			m_inicialGetter = null;
		}

		protected override void ResetValores()
		{
			base.valor = MathfExtension.LerpPolarizado(0f, 50f, 100f, MathfExtension.InverseLerpPolarizado(m_min, m_middle, m_max, m_initialValue));
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
			m_setter(m_initialValue);
			if (Application.isEditor)
			{
				m_setedValueDebug = m_initialValue;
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
			m_setter(m_middle);
			if (Application.isEditor)
			{
				m_setedValueDebug = m_middle;
			}
		}

		protected override void Apply(float aModPolarizado)
		{
			float num = MathfExtension.LerpPolarizado(m_min, m_middle, m_max, aModPolarizado);
			m_setter(num);
			if (Application.isEditor)
			{
				m_setedValueDebug = num;
			}
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}

		protected override void ApplyHaciaAbajo(float mod)
		{
		}

		protected override void ApplyHaciaArriba(float mod)
		{
		}
	}
}
