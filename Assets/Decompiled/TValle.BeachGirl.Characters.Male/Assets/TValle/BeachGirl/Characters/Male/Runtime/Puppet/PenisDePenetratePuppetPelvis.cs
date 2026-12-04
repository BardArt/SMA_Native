using System.Collections;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Puppet
{
	public sealed class PenisDePenetratePuppetPelvis : CustomMonobehaviour
	{
		private Penis m_Penis;

		private PuppetCollidersToPenisAdder m_PuppetCollidersToPenisAdder;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuppetCollidersToPenisAdder = this.GetComponentEnRoot<PuppetCollidersToPenisAdder>();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			do
			{
				m_Penis = this.GetComponentEnRoot<Penis>();
				if (m_Penis == null)
				{
					yield return null;
				}
			}
			while (m_Penis == null);
			while (!m_Penis.isStared)
			{
				yield return null;
			}
			while (!m_PuppetCollidersToPenisAdder.wasAdded)
			{
				yield return null;
			}
			UpdateDePenetrate();
			m_Penis.onHiddenStateChanged += M_Penis_onHiddenStateChanged;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_Penis != null)
			{
				m_Penis.onHiddenStateChanged += M_Penis_onHiddenStateChanged;
			}
		}

		private void M_Penis_onHiddenStateChanged()
		{
			UpdateDePenetrate();
		}

		public void UpdateDePenetrate()
		{
			if (m_Penis.hidden || !base.isActiveAndEnabled)
			{
				return;
			}
			int count = m_Penis.partesEnOrden.Count;
			for (int i = 0; i < m_Penis.partesEnOrden.Count; i++)
			{
				PenisPart penisPart = m_Penis.partesEnOrden[i];
				if (!penisPart.activado)
				{
					continue;
				}
				bool ignore = penisPart != m_Penis.punta && count - 2 > i;
				for (int j = 0; j < penisPart.mainCollider.colliders.Count; j++)
				{
					Collider collider = penisPart.mainCollider.colliders[j];
					for (int k = 0; k < m_PuppetCollidersToPenisAdder.hipsCollider.colliders.Count; k++)
					{
						Collider collider2 = m_PuppetCollidersToPenisAdder.hipsCollider.colliders[k];
						Physics.IgnoreCollision(collider, collider2, ignore);
					}
					for (int l = 0; l < m_PuppetCollidersToPenisAdder.piernaL.colliders.Count; l++)
					{
						Collider collider3 = m_PuppetCollidersToPenisAdder.piernaL.colliders[l];
						Physics.IgnoreCollision(collider, collider3, ignore);
					}
					for (int m = 0; m < m_PuppetCollidersToPenisAdder.piernaR.colliders.Count; m++)
					{
						Collider collider4 = m_PuppetCollidersToPenisAdder.piernaR.colliders[m];
						Physics.IgnoreCollision(collider, collider4, ignore);
					}
				}
			}
		}
	}
}
