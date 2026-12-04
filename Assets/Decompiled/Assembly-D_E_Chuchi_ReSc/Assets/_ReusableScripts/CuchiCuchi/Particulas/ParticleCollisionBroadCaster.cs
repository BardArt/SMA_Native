using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas
{
	public class ParticleCollisionBroadCaster : CustomUpdatedMonobehaviourBase
	{
		private ParticulasParaHitSkin m_owner;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(ParticulasParaHitSkin owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			m_owner = owner;
			Initialize();
			ManualStart();
		}

		private void OnParticleCollision(GameObject particlesOriginales)
		{
			if (!(m_owner == null))
			{
				((ParticulasParaHitSkin.IOnCollisionListiner)m_owner).OnCollision(particlesOriginales, this);
			}
		}
	}
}
