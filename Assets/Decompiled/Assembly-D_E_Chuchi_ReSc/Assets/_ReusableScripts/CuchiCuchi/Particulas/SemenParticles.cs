using System;
using Assets._ReusableScripts.CuchiCuchi.Particulas.Penes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas
{
	[Obsolete("", true)]
	[RequireComponent(typeof(ParticleSystem))]
	public class SemenParticles : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private ParticleSystem m_semen;

		[SerializeField]
		private ParticulasDeSemenParaPene m_peneParticles;

		private ParticleSystemUpdater m_updater;

		public ParticleSystem particulas => m_semen;

		public ParticulasDeSemenParaPene peneParticles => m_peneParticles;

		public bool esDePene => m_peneParticles != null;

		public bool flagToSkipUpdate
		{
			set
			{
				m_updater.flagToSkipUpdate = value;
			}
		}

		public void SimularPor(float time)
		{
			m_updater.SimularPor(time);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_semen == null)
			{
				m_semen = GetComponent<ParticleSystem>();
				if (m_semen == null)
				{
					throw new ArgumentNullException("m_semen", "m_semen null reference.");
				}
			}
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_peneParticles = GetComponentInParent<ParticulasDeSemenParaPene>();
			m_updater = this.GetComponentNotNull<ParticleSystemUpdater>();
			if (esDePene)
			{
				m_updater.siempreSimular = true;
			}
		}
	}
}
