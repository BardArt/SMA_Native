using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Alteradores
{
	[Serializable]
	public sealed class AlteradorGenericoDirectoSingleConInicial : AlteradorPorcentajeDirectoSingle
	{
		public delegate void Setter(float val);

		public delegate float Getter();

		[HideInInspector]
		public bool minValoresSonModDeInicial;

		[HideInInspector]
		public bool maxValoresSonModDeInicial;

		private float m_min;

		private float m_max;

		private float m_initialValue;

		private Setter m_setter;

		private Getter m_inicialGetter;

		public override bool isInitialState
		{
			get
			{
				float b = Mathf.InverseLerp(m_min, m_max, m_initialValue) * 100f;
				return Mathf.Approximately(base.valor, b);
			}
		}

		public AlteradorGenericoDirectoSingleConInicial(string name, HolderDeAlteradores holder, Setter setter, Getter inicialGetter, float min, float max)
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
		}

		protected sealed override void OnStart()
		{
			bool flag = false;
			m_initialValue = m_inicialGetter();
			if (minValoresSonModDeInicial)
			{
				m_min = m_initialValue * m_min;
			}
			if (maxValoresSonModDeInicial)
			{
				m_max = m_initialValue * m_max;
			}
			if (m_initialValue < m_min || m_initialValue > m_max)
			{
				Debug.LogWarning("Initial  value fuera de rango en alterador " + base.nombre, base.owner);
				m_initialValue = (m_min + m_max) / 2f;
				flag = true;
			}
			base.valor = Mathf.InverseLerp(m_min, m_max, m_initialValue) * 100f;
			m_inicialGetter = null;
		}

		protected override void ResetValores()
		{
			base.valor = Mathf.InverseLerp(m_min, m_max, m_initialValue) * 100f;
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
			m_setter(m_initialValue);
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
			m_setter(m_min);
		}

		protected override void Apply(float aMod)
		{
			float val = Mathf.Lerp(m_min, m_max, aMod);
			m_setter(val);
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
