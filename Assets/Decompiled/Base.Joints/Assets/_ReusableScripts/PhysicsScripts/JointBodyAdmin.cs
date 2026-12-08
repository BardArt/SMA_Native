using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointBodyAdmin : BaseJointAdminOneUpdateEvent<JointBodyAdmin.Configuracion>
	{
		[Serializable]
		public class Configuracion : BaseConfig
		{
			[Tooltip("si es invertido, estas configuraciones tendran efecto en el Joint.connectedBody, si no, tendran efecto en GetComponent<Rigidbody>()")]
			public bool isInverted = true;

			[Tooltip("la masa sera modificada por la densidad al reclacular")]
			public float density = 1f;

			public float massScale = 1f;

			public CollisionDetectionMode collisionDetectionMode;

			public Vector3 locaCenterOffMass = Vector3.zero;

			[Tooltip("solo tiene efecto si isInverted es true")]
			public bool ownRigidIsKinematic = true;

			public float maxDepenetrationVelocity = 1000f;

			public float sleepThreshold = 0.005f;

			public bool useGravity;

			public bool useSetDensity;

			public bool killForcesOnFix;

			public float maxVelocity = 1E+32f;

			public int solverIterations = 12;

			public int solverVelocityIterations = 1;

			public float angularDrag = 0.05f;

			public float drag;

			public float maxAngularVelocity = 7f;

			public float sqrMaxVelocity => maxVelocity * maxVelocity;
		}

		[SerializeField]
		private GlobalUpdater.UpdateType m_UpdateEvent1 = GlobalUpdater.UpdateType.yieldFixedUpdate1;

		public float densityMod = 1f;

		public float massAmountMod;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_scaleProxy;

		private Func<Rigidbody, float> m_volumenGetter;

		private Tuple<Rigidbody, float> m_bodyInitialDensityMod;

		private Rigidbody m_cachedBody;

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

		public Func<Rigidbody, float> volumenGetter
		{
			get
			{
				return m_volumenGetter;
			}
			set
			{
				m_volumenGetter = value;
			}
		}

		public Rigidbody body
		{
			get
			{
				if (base.configuracion.isInverted)
				{
					return base.joint.connectedBody;
				}
				return base.thisRigidbody;
			}
		}

		public Transform scaleProxy
		{
			get
			{
				if (m_scaleProxy == null)
				{
					return body.transform;
				}
				return m_scaleProxy;
			}
			set
			{
				m_scaleProxy = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_cachedBody = body;
		}

		public float UpdateMass()
		{
			Rigidbody rigidbody = body;
			if (m_bodyInitialDensityMod == null)
			{
				m_bodyInitialDensityMod = new Tuple<Rigidbody, float>(rigidbody, rigidbody.mass);
			}
			if (m_bodyInitialDensityMod.Item1 != rigidbody)
			{
				throw new InvalidOperationException();
			}
			if (!base.configuracion.useSetDensity)
			{
				float num = ((m_volumenGetter != null) ? m_volumenGetter(rigidbody) : GetVol(scaleProxy.lossyScale));
				rigidbody.mass = base.configuracion.density * densityMod * num * m_bodyInitialDensityMod.Item2 + massAmountMod;
			}
			else
			{
				rigidbody.SetDensity(base.configuracion.density * densityMod * m_bodyInitialDensityMod.Item2);
				rigidbody.mass += massAmountMod;
			}
			if (base.joint != null)
			{
				base.joint.massScale = base.configuracion.massScale;
			}
			return rigidbody.mass;
		}

		protected override void OnFix()
		{
			m_cachedBody = body;
			body.centerOfMass = base.configuracion.locaCenterOffMass;
			UpdateMass();
			if (body.collisionDetectionMode != base.configuracion.collisionDetectionMode)
			{
				body.collisionDetectionMode = base.configuracion.collisionDetectionMode;
			}
			base.thisRigidbody.isKinematic = base.configuracion.ownRigidIsKinematic;
			body.isKinematic = false;
			body.maxDepenetrationVelocity = base.configuracion.maxDepenetrationVelocity;
			body.useGravity = base.configuracion.useGravity;
			body.solverIterations = base.configuracion.solverIterations;
			body.solverVelocityIterations = base.configuracion.solverVelocityIterations;
			body.sleepThreshold = base.configuracion.sleepThreshold;
			body.linearDamping = base.configuracion.drag;
			body.angularDamping = base.configuracion.angularDrag;
			if (base.configuracion.maxAngularVelocity > 0f)
			{
				body.maxAngularVelocity = base.configuracion.maxAngularVelocity;
			}
			if (base.configuracion.killForcesOnFix)
			{
				KillForces();
			}
		}

		public void KillForces()
		{
			bool isKinematic = body.isKinematic;
			Rigidbody rigidbody = body;
			rigidbody.linearVelocity = Vector3.zero;
			rigidbody.angularVelocity = Vector3.zero;
			rigidbody.ResetInertiaTensor();
			rigidbody.isKinematic = true;
			rigidbody.isKinematic = isKinematic;
			rigidbody.Sleep();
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
			Rigidbody rb = m_cachedBody;
			if (rb == null)
			{
				rb = (m_cachedBody = body);
				if (rb == null)
				{
					return;
				}
			}
			Vector3 vel = rb.linearVelocity;
			if (vel.sqrMagnitude > maxVel * maxVel)
			{
				rb.linearVelocity = vel.normalized * maxVel;
			}
		}
	}
}
