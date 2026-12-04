using System;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Sonidos.Modificadores;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	public abstract class ModificadorDePenetrationSound : ModificadorDeRegistroDeSonido
	{
		private BoneStretchedChain m_hole;

		private ParteDelCuerpoHumano m_parte;

		public BoneStretchedChain hole => m_hole;

		public ParteDelCuerpoHumano parte => m_parte;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hole = GetComponentInParent<BoneStretchedChain>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			if (hole is AnusHole)
			{
				m_parte = ParteDelCuerpoHumano.ano;
				return;
			}
			if (hole is VagHole)
			{
				m_parte = ParteDelCuerpoHumano.vag;
				return;
			}
			if (hole is BocaHole)
			{
				m_parte = ParteDelCuerpoHumano.bocaInterno;
				return;
			}
			throw new NotSupportedException();
		}
	}
}
