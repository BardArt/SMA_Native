using System.Collections;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(ILinearChain))]
	public sealed class MantenimientoDeCadenas : CustomUpdatedMonobehaviourBase
	{
		public bool killForces = true;

		public bool fixPoints;

		public float coolDownKillForces = 60f;

		public float coolDownFixPoints = 300f;

		private ILinearChain m_chain;

		private CoroutineCapsule m_rutinaKillForces;

		private CoroutineCapsule m_rutinaFixPoints;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_chain = GetComponent<ILinearChain>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_rutinaKillForces = new CoroutineCapsule(this, new CoroutineCapsuleConfig
			{
				autoRestart = true
			});
			m_rutinaKillForces.Start(KillForces());
			m_rutinaFixPoints = new CoroutineCapsule(this, new CoroutineCapsuleConfig
			{
				autoRestart = true
			});
			m_rutinaFixPoints.Start(FixPoints());
		}

		private IEnumerator FixPoints()
		{
			WaitForSeconds w = new WaitForSeconds(coolDownFixPoints.Random(0.1f));
			while (true)
			{
				if (fixPoints && m_chain.estado == EstadoDeCadena.activa)
				{
					m_chain.FixEnOrdenAsc();
				}
				yield return w;
			}
		}

		private IEnumerator KillForces()
		{
			WaitForSeconds w = new WaitForSeconds(coolDownKillForces.Random(0.1f));
			while (true)
			{
				if (killForces && m_chain.estado == EstadoDeCadena.activa)
				{
					m_chain.KillForces();
				}
				yield return w;
			}
		}
	}
}
