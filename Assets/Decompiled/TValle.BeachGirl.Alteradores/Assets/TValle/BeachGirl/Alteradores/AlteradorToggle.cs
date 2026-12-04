using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Alteradores
{
	[Serializable]
	public sealed class AlteradorToggle : AlteradorPorcentajeDirectoSingle
	{
		public delegate void Setter(bool val);

		public delegate bool Getter();

		private bool m_initialValue;

		private Setter m_setter;

		private Getter m_inicialGetter;

		private float m_valorToTrue;

		public override bool isInitialState => base.valor >= m_valorToTrue == m_initialValue;

		public AlteradorToggle(string name, HolderDeAlteradores holder, Setter setter, Getter inicialGetter, float valorToTrue)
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
			m_valorToTrue = Mathf.Clamp(valorToTrue, 0f, 100f);
		}

		protected override void OnStart()
		{
			m_initialValue = m_inicialGetter();
			base.valor = (m_initialValue ? m_valorToTrue : 0f);
			m_inicialGetter = null;
		}

		protected override void ResetValores()
		{
			base.valor = (m_initialValue ? m_valorToTrue : 0f);
		}

		protected override void ResetToStart()
		{
			ResetValores();
			m_setter(m_initialValue);
		}

		protected override bool Updating()
		{
			if (m_setter != null)
			{
				return !m_setter.Target.Equals(null);
			}
			return false;
		}

		protected override void ApplyDefault()
		{
			m_setter(m_valorToTrue == 0f);
		}

		protected override void Apply(float mod)
		{
			m_setter(mod * 100f >= m_valorToTrue);
		}

		protected override void Applyed()
		{
		}

		protected override void Updated()
		{
		}
	}
}
