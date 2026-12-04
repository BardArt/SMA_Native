using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Semens;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Semen.Adders
{
	[RequireComponent(typeof(SemenChain))]
	public sealed class SemenPuntoCollisionContraSkinAdder : BehaviourAdder
	{
		private List<SemenPuntoCollisionContraSkin> m_added;

		private SemenChain m_SemenChain;

		public bool addImpulse;

		public Vector3 impulse;

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SemenChain = GetComponent<SemenChain>();
			m_SemenChain.stared += M_SemenChain_stared;
		}

		private void M_SemenChain_stared(object sender)
		{
			OnAddBehaviour();
		}

		protected override void AddBehaviour()
		{
			m_added = new List<SemenPuntoCollisionContraSkin>();
			for (int i = 0; i < m_SemenChain.semenPuntos.Count; i++)
			{
				SemenPuntoCollisionContraSkin componentNotNull = m_SemenChain.semenPuntos[i].GetComponentNotNull<SemenPuntoCollisionContraSkin>();
				m_added.Add(componentNotNull);
				if (addImpulse)
				{
					StartCoroutine(WaitToAddForceRutine(componentNotNull.semenPunto));
				}
			}
		}

		private IEnumerator WaitToAddForceRutine(SemenPunto punto)
		{
			while (!punto.isInitiated)
			{
				yield return null;
			}
			punto.body.AddRelativeForce(impulse, ForceMode.Impulse);
		}
	}
}
