using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Delegados;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Delegados
{
	[RequireComponent(typeof(AlteradorDelegadoDePivotDePiernas))]
	public sealed class AlteradorDelegadoDePivotDePiernasPuppet : CustomUpdatedMonobehaviourBase
	{
		public float mod = 0.1f;

		private AlteradorDelegadoDePivotDePiernas m_delegado;

		private IIKUpdater m_IIKUpdater;

		private PuppetMaster m_PuppetMaster;

		private Muscle l;

		private Muscle r;

		private Vector3 m_InicialCenterDeColliderL;

		private Vector3 m_InicialCenterDeColliderR;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_delegado = GetComponent<AlteradorDelegadoDePivotDePiernas>();
			m_IIKUpdater = this.GetComponentEnRoot<IIKUpdater>();
			m_PuppetMaster = this.GetComponentEnRoot<PuppetMaster>();
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPostInitiate));
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_delegado.updatedL += M_delegado_updatedL;
			m_delegado.updatedR += M_delegado_updatedR;
			m_IIKUpdater.onFixedTransforms += M_IIKUpdater_iKsFixedTransforms;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_IIKUpdater != null)
			{
				m_IIKUpdater.onFixedTransforms -= M_IIKUpdater_iKsFixedTransforms;
			}
			if (m_delegado != null)
			{
				m_delegado.updatedL -= M_delegado_updatedL;
				m_delegado.updatedR -= M_delegado_updatedR;
			}
			if ((bool)m_PuppetMaster)
			{
				M_IIKUpdater_iKsFixedTransforms(m_IIKUpdater);
			}
		}

		private void OnPostInitiate()
		{
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPostInitiate));
			l = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftUpperLeg);
			r = m_PuppetMaster.GetMuscle(HumanBodyBones.RightUpperLeg);
			if (r == null)
			{
				throw new ArgumentNullException("r muscle", "r muscle null reference.");
			}
			if (l == null)
			{
				throw new ArgumentNullException("l muscle", "l muscle null reference.");
			}
			m_InicialCenterDeColliderL = ((CapsuleCollider)l.colliders[0]).center;
			m_InicialCenterDeColliderR = ((CapsuleCollider)r.colliders[0]).center;
		}

		private void M_IIKUpdater_iKsFixedTransforms(IIKUpdater obj)
		{
			((CapsuleCollider)l.colliders[0]).center = m_InicialCenterDeColliderL;
			((CapsuleCollider)r.colliders[0]).center = m_InicialCenterDeColliderR;
		}

		private void M_delegado_updatedR(AlteradorDelegadoDePivotDePiernas obj, Vector3 offset)
		{
			((CapsuleCollider)r.colliders[0]).center = m_InicialCenterDeColliderR + offset * mod;
		}

		private void M_delegado_updatedL(AlteradorDelegadoDePivotDePiernas obj, Vector3 offset)
		{
			((CapsuleCollider)l.colliders[0]).center = m_InicialCenterDeColliderL + offset * mod;
		}
	}
}
