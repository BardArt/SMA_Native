using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointOtherbodyAdmin : BaseJointAdminOneUpdateEvent<JointOtherbodyAdmin.Configuracion>
	{
		[Serializable]
		public class Configuracion : BaseConfig
		{
			[Tooltip("la masa sera modificada por la densidad al reclacular")]
			public float density = 1f;

			public CollisionDetectionMode collisionDetectionMode;

			public Vector3 locaCenterOffMass = Vector3.zero;

			public bool ownRigidIsKinematic = true;

			public float maxDepenetrationVelocity = 1000f;

			public bool useGravity;

			public float maxVelocity = 1E+32f;

			public int solverIterations = 12;

			public int solverVelocityIterations = 2;

			public float sqrMaxVelocity => maxVelocity * maxVelocity;
		}

		[SerializeField]
		private GlobalUpdater.UpdateType m_UpdateEvent1 = GlobalUpdater.UpdateType.yieldFixedUpdate1;

		public float densityMod = 1f;

		private Rigidbody m_cachedConnectedBody;

		public override GlobalUpdater.UpdateType updateEvent1
		{
			get
			{
				return m_UpdateEvent1;
			}
			set
			{
				m_UpdateEvent1 = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_cachedConnectedBody = base.joint.connectedBody;
		}

		protected override void OnFix()
		{
			Rigidbody rigidbody = (m_cachedConnectedBody = base.joint.connectedBody);
			if (!(rigidbody == null))
			{
				rigidbody.centerOfMass = base.configuracion.locaCenterOffMass;
				float vol = GetVol(rigidbody.transform.lossyScale);
				rigidbody.mass = base.configuracion.density * densityMod * vol;
				if (!base.thisRigidbody.isKinematic && rigidbody.collisionDetectionMode != base.configuracion.collisionDetectionMode)
				{
					rigidbody.collisionDetectionMode = base.configuracion.collisionDetectionMode;
				}
				base.thisRigidbody.isKinematic = base.configuracion.ownRigidIsKinematic;
				rigidbody.isKinematic = false;
				rigidbody.maxDepenetrationVelocity = base.configuracion.maxDepenetrationVelocity;
				rigidbody.useGravity = false;
				rigidbody.solverIterations = base.configuracion.solverIterations;
				rigidbody.solverVelocityIterations = base.configuracion.solverVelocityIterations;
			}
		}

		public static float GetVol(Vector3 lossyScale)
		{
			return Mathf.Max(lossyScale.x * lossyScale.y * lossyScale.z, 0.0001f);
		}

		public override void OnUpdateEvent1()
		{
			float maxVel = base.configuracion.maxVelocity;
			if (maxVel <= 0f || maxVel >= 1E+10f)
			{
				return;
			}
			Rigidbody rigidbody = m_cachedConnectedBody;
			if (rigidbody == null)
			{
				rigidbody = (m_cachedConnectedBody = base.joint.connectedBody);
				if (rigidbody == null)
				{
					return;
				}
			}
			Vector3 velocity = rigidbody.linearVelocity;
			if (velocity.sqrMagnitude > maxVel * maxVel)
			{
				rigidbody.linearVelocity = velocity.normalized * maxVel;
			}
		}
	}
}
