using System;
using System.Collections.Generic;
using Assets.Base.Behaviours.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	[RequireComponent(typeof(IIKUpdater))]
	public sealed class DeteccionDePuntosDeApoyoDePuppet : DeteccionDePuntosDeApoyoBase
	{
		public class PuppetMasterRagdoll : IRagdoll
		{
			private readonly PuppetMaster puppet;

			public PuppetMasterRagdoll(PuppetMaster Puppet)
			{
				if (Puppet == null)
				{
					throw new ArgumentNullException("Puppet", "Puppet null reference.");
				}
				puppet = Puppet;
			}

			public IReadOnlyList<Collider> GetCollidersDeMuscle(Transform bone)
			{
				return puppet.GetMuscle(bone)?.colliders;
			}
		}

		private IIKUpdater m_IIKUpdater;

		private PuppetMaster m_puppetMaster;

		public PuppetMaster puppetMaster => m_puppetMaster;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IIKUpdater = GetComponent<IIKUpdater>();
			m_puppetMaster = GetComponentInChildren<PuppetMaster>();
			if (m_puppetMaster == null)
			{
				throw new ArgumentNullException("m_puppetMaster", "m_puppetMaster null reference.");
			}
		}

		protected override IRagdoll InstanciarWraper()
		{
			return new PuppetMasterRagdoll(m_puppetMaster);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_IIKUpdater.onAllIKsUpdated += M_IKBeforePhysicsV2_iKsUpdated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_IIKUpdater.onAllIKsUpdated -= M_IKBeforePhysicsV2_iKsUpdated;
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_puppetMaster.initiated)
			{
				puppetMaster_OnPostInitiate();
				return;
			}
			PuppetMaster obj = m_puppetMaster;
			obj.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(obj.OnPostInitiate, new PuppetMaster.UpdateDelegate(puppetMaster_OnPostInitiate));
		}

		private void puppetMaster_OnPostInitiate()
		{
			PuppetMaster obj = m_puppetMaster;
			obj.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(obj.OnPostInitiate, new PuppetMaster.UpdateDelegate(puppetMaster_OnPostInitiate));
			InstanciarCadenas();
		}

		private void M_IKBeforePhysicsV2_iKsUpdated(IIKUpdater obj)
		{
			if (!(m_puppetMaster == null) && m_puppetMaster.initiated)
			{
				UpdateCadenas(ignoreCoolDown: false);
			}
		}

		protected override bool ColliderEsHitValido(Collider self, Collider other, out bool esHitContraPropioCuerpo)
		{
			esHitContraPropioCuerpo = false;
			if (other.gameObject.layer != Singleton<ConfiguracionGeneral>.instance.layers.ragdoll || self.gameObject.layer != Singleton<ConfiguracionGeneral>.instance.layers.ragdoll)
			{
				return true;
			}
			if (!other.transform.IsChildOf(m_puppetMaster.transform))
			{
				return false;
			}
			if (!self.transform.IsChildOf(m_puppetMaster.transform))
			{
				return false;
			}
			esHitContraPropioCuerpo = true;
			Muscle muscle = m_puppetMaster.GetMuscle(self.attachedRigidbody);
			Muscle muscle2 = m_puppetMaster.GetMuscle(other.attachedRigidbody);
			if (muscle == null || muscle2 == null || muscle == muscle2)
			{
				return false;
			}
			if (muscle.props.group != Muscle.Group.Hand)
			{
				return false;
			}
			Muscle.Group obj = muscle2.props.group;
			if (obj != Muscle.Group.Head && (uint)(obj - 5) > 3u)
			{
				return false;
			}
			return true;
		}
	}
}
