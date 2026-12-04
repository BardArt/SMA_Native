using System;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas
{
	[RequireComponent(typeof(ParticleSystem))]
	public sealed class ParticleSystemUpdater : CustomUpdatedMonobehaviourBase
	{
		public bool flagToSkipUpdate;

		public bool siempreSimular;

		[NonSerialized]
		private bool m_flagTurnOff;

		private CoolDown m_simularPor = new CoolDown();

		private ParticleSystem m_ParticleSystem;

		public override int updateEvent1Index => 57;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ParticleSystem = GetComponent<ParticleSystem>();
			if (m_ParticleSystem == null)
			{
				throw new ArgumentNullException("m_ParticleSystem", "m_ParticleSystem null reference.");
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_ParticleSystem != null)
			{
				m_ParticleSystem.Clear();
			}
			m_flagTurnOff = false;
			m_simularPor.ApplyNext(0f);
		}

		public void SimularPor(float time)
		{
			m_flagTurnOff = true;
			m_simularPor.ApplyNext(time);
		}

		public override void OnUpdateEvent1()
		{
			if (!m_ParticleSystem.isPaused)
			{
				m_ParticleSystem.Pause();
			}
			if (flagToSkipUpdate)
			{
				flagToSkipUpdate = false;
			}
			else if (m_ParticleSystem.IsAlive())
			{
				if (siempreSimular || m_simularPor.isOn)
				{
					m_ParticleSystem.Simulate(Time.deltaTime, withChildren: true, restart: false);
				}
				else if (m_flagTurnOff)
				{
					m_flagTurnOff = false;
					m_ParticleSystem.Clear();
				}
			}
		}
	}
}
