using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public class PuppetColliderToConvex : AplicableBehaviour
	{
		private GenericReconfigurableJoint m_joint;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastMuscleMass;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetMaster m_puppet;

		[SerializeField]
		[ReadOnlyUI]
		private Muscle m_muscle;

		[SerializeField]
		[ReadOnlyUI]
		private List<Collider> m_Colliders = new List<Collider>();

		private Rigidbody m_dynamic;

		public Rigidbody dynamic => m_dynamic;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
		}

		public void Init(int ownlayer, PuppetMaster puppet, Muscle muscle, GenericReconfigurableJoint.Configuracion config)
		{
			Init(ownlayer, puppet, muscle, config, (GameObject g, Collider c) => ExtendedMonoBehaviour.CopyCollider(g, c));
		}

		public void Init(int ownlayer, PuppetMaster puppet, Muscle muscle, GenericReconfigurableJoint.Configuracion config, Func<GameObject, Collider, Collider> colliderCopier)
		{
			if (colliderCopier == null)
			{
				throw new ArgumentNullException("colliderCopier", "colliderCopier null reference.");
			}
			if (puppet == null)
			{
				throw new ArgumentNullException("puppet", "puppet null reference.");
			}
			if (muscle == null)
			{
				throw new ArgumentNullException("muscle", "muscle null reference.");
			}
			Transform tDynamic = base.transform.CreateChild(base.transform.name + "_Dynamic");
			Transform transform = base.transform.CreateChild(base.transform.name + "_Kinematic");
			Vector3 position = (tDynamic.position = muscle.rigidbody.transform.position);
			transform.position = position;
			Quaternion rotation = (tDynamic.rotation = muscle.rigidbody.transform.rotation);
			transform.rotation = rotation;
			TrasnformCopier trasnformCopier = transform.gameObject.AddComponent<TrasnformCopier>();
			trasnformCopier.Init(copyScale: false, trasnformCopier.transform, muscle.rigidbody.transform);
			transform.gameObject.AddComponent<Rigidbody>().isKinematic = true;
			m_dynamic = tDynamic.gameObject.AddComponent<Rigidbody>();
			m_puppet = puppet;
			m_muscle = muscle;
			Collider[] colliders = muscle.colliders;
			foreach (Collider arg in colliders)
			{
				m_Colliders.Add(colliderCopier(tDynamic.gameObject, arg));
			}
			m_joint = transform.gameObject.AddComponent<GenericReconfigurableJoint>();
			m_joint.SetManualStart();
			m_joint.Init(transform, tDynamic, config, useScaleChangedBroadcaster: false);
			m_joint.ManualStart();
			base.transform.ExecDeepChild(delegate
			{
				tDynamic.gameObject.layer = ownlayer;
			});
			CalculeMass();
			m_joint.FixAdmins();
			puppet.OnWrite = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppet.OnWrite, new PuppetMaster.UpdateDelegate(OnPuppetMasterWrite));
			Initialize();
		}

		private void OnPuppetMasterWrite()
		{
			if (m_lastMuscleMass != m_muscle.rigidbody.mass)
			{
				OnMassChanged();
			}
		}

		public void CalculeMass()
		{
			m_lastMuscleMass = m_muscle.rigidbody.mass;
			m_joint.bodyAdmin.massAmountMod = m_lastMuscleMass / 2f;
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			m_joint.FixAdmins();
		}

		protected virtual void OnMassChanged()
		{
			CalculeMass();
			m_joint.FixAdmins();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!quitting && m_puppet != null)
			{
				PuppetMaster puppet = m_puppet;
				puppet.OnWrite = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppet.OnWrite, new PuppetMaster.UpdateDelegate(OnPuppetMasterWrite));
			}
		}
	}
}
