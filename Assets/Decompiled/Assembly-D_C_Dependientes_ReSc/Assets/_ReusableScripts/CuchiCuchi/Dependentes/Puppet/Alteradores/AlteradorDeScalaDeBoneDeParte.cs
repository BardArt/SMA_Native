using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Alteradores.Componentes;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Alteradores
{
	[Serializable]
	public class AlteradorDeScalaDeBoneDeParte : AlteradorPorcentajeSingle
	{
		[SerializeField]
		protected Vector3 m_minima;

		[SerializeField]
		protected Vector3 m_maxima;

		private bool m_usaMuscle;

		private ScaladorLocalDeBone<AlteradorDeScalaDeBoneDeParte> m_scalador;

		public sealed override bool applyAtStart => false;

		public bool cambiarAlturaDeCollider
		{
			get
			{
				if (m_usaMuscle)
				{
					return ((ScaladorDeColliderPrincipalDeParte<AlteradorDeScalaDeBoneDeParte>)m_scalador).cambiarAlturaDeCollider;
				}
				return false;
			}
			set
			{
				if (m_usaMuscle)
				{
					((ScaladorDeColliderPrincipalDeParte<AlteradorDeScalaDeBoneDeParte>)m_scalador).cambiarAlturaDeCollider = value;
				}
			}
		}

		public AlteradorDeScalaDeBoneDeParte(string name, HolderDeAlteradores holder, Transform bone, Muscle musculo, float musculoMod, Vector3 minima, Vector3 maxima)
			: base(name, holder)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_minima = minima;
			m_maxima = maxima;
			if (musculo != null)
			{
				m_usaMuscle = true;
				m_scalador = new ScaladorDeColliderPrincipalDeParte<AlteradorDeScalaDeBoneDeParte>(this, bone, musculo, musculoMod);
			}
			else
			{
				m_usaMuscle = false;
				m_scalador = new ScaladorLocalDeBone<AlteradorDeScalaDeBoneDeParte>(this, bone);
			}
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
		}

		protected override void ApplyDefault()
		{
			m_scalador.ScalarADefault();
		}

		protected override void Apply(float modPolarizado)
		{
			m_scalador.Scalar(m_minima, m_maxima, modPolarizado);
		}

		protected sealed override void Applyed()
		{
			if (m_usaMuscle)
			{
				((ScaladorDeColliderPrincipalDeParte<AlteradorDeScalaDeBoneDeParte>)m_scalador).ScalarParte();
			}
		}

		protected sealed override void ApplyHaciaAbajo(float mod)
		{
		}

		protected sealed override void ApplyHaciaArriba(float mod)
		{
		}

		protected sealed override void OnStart()
		{
		}

		protected sealed override bool Updating()
		{
			return true;
		}

		protected sealed override void Updated()
		{
		}
	}
}
