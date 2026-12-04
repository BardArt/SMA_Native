using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[Obsolete]
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(ConfigurableJoint))]
	public class InvertedJiggleAdmin : CustomUpdatedMonobehaviourBase
	{
		private class RigidbodyChangesSeeker
		{
			private readonly Callbacks callbacks;

			private readonly Rigidbody rigidbody;

			private float m_lastMass;

			public RigidbodyChangesSeeker(Rigidbody rigidbody, Callbacks callbacks)
			{
				this.rigidbody = rigidbody;
				this.callbacks = callbacks;
				m_lastMass = rigidbody.mass;
			}

			public void Update123()
			{
				float mass = rigidbody.mass;
				if (m_lastMass != mass)
				{
					float lastMass = m_lastMass;
					m_lastMass = mass;
					callbacks.OnMassChaged(rigidbody, lastMass, mass);
				}
			}
		}

		private class Callbacks
		{
			public Action<Rigidbody, float, float> OnMassChaged;
		}

		[Serializable]
		public class Config
		{
			public JiggleConfig angular;
		}

		[Serializable]
		public class JiggleConfig
		{
			public bool activeJiggleVertical = true;

			public bool activeJiggleHorizontal = true;

			public bool activeJiggleRoll = true;

			[Range(-177f, 0f)]
			public float minimoAnguloVertical = -45f;

			[Range(0f, 177f)]
			public float maximoAnguloVertical = 45f;

			[Range(3f, 177f)]
			public float minimoYMaximoAnguloHorizontal = 45f;

			[Range(3f, 177f)]
			public float minimoYMaximoAnguloRoll = 45f;

			[Tooltip("rotacion en local x axis desde joint, al aumentar la masa no es necesario cambiar este valor")]
			[Range(0f, 100f)]
			public float jiggleVertical = 1f;

			[Tooltip("rotacion en local yz axis desde joint, al aumentar la masa no es necesario cambiar este valor")]
			[Range(0f, 100f)]
			public float jiggleHorizontalAndRoll = 1f;

			[Tooltip("al aumentar la masa no es necesario cambiar este valor")]
			[Range(0f, 100f)]
			public float jiggleDamperVertical;

			[Tooltip("al aumentar la masa no es necesario cambiar este valor")]
			[Range(0f, 100f)]
			public float jiggleDamperHorizontalAndRoll;
		}

		private ConfigurableJoint m_ConfigurableJoint;

		private Rigidbody m_Rigidbody;

		[SerializeField]
		private Rigidbody m_dynamicBone;

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.fixedUpdate3;

		private RigidbodyChangesSeeker m_dynamicBoneChangesSeeker;

		private Callbacks dynamicBoneChangesSeekerCallbacks;

		public Config config;

		public GlobalUpdater.UpdateType updateEvent
		{
			get
			{
				return m_UpdateEvent;
			}
			set
			{
				m_UpdateEvent = value;
			}
		}

		public sealed override int updateEvent1Index => (int)m_UpdateEvent;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			reset();
			dynamicBoneChangesSeekerCallbacks = new Callbacks
			{
				OnMassChaged = OnMassChaged
			};
			m_dynamicBoneChangesSeeker = new RigidbodyChangesSeeker(m_dynamicBone, dynamicBoneChangesSeekerCallbacks);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ApplyConfig();
		}

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			if (Application.isPlaying && m_ConfigurableJoint != null && m_Rigidbody != null && m_dynamicBone != null)
			{
				OnConfigChaged();
				m_dynamicBone.WakeUp();
			}
		}

		private void reset()
		{
			m_Rigidbody = GetComponent<Rigidbody>();
			m_Rigidbody.isKinematic = true;
			m_ConfigurableJoint = GetComponent<ConfigurableJoint>();
			m_ConfigurableJoint.autoConfigureConnectedAnchor = false;
			m_ConfigurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
			m_ConfigurableJoint.breakForce = float.PositiveInfinity;
			m_ConfigurableJoint.breakTorque = float.PositiveInfinity;
			m_ConfigurableJoint.anchor = Vector3.zero;
			m_ConfigurableJoint.connectedAnchor = m_dynamicBone.transform.InverseTransformPoint(m_Rigidbody.transform.position);
		}

		public void ApplyConfig()
		{
			float mass = m_dynamicBone.mass;
			JiggleConfig angular = config.angular;
			if (angular.activeJiggleVertical)
			{
				m_ConfigurableJoint.angularXMotion = ConfigurableJointMotion.Limited;
			}
			if (angular.activeJiggleHorizontal)
			{
				m_ConfigurableJoint.angularYMotion = ConfigurableJointMotion.Limited;
			}
			if (angular.activeJiggleRoll)
			{
				m_ConfigurableJoint.angularZMotion = ConfigurableJointMotion.Limited;
			}
			float spring = mass * angular.jiggleVertical;
			float spring2 = mass * angular.jiggleHorizontalAndRoll;
			float damper = mass * angular.jiggleDamperVertical;
			float damper2 = mass * angular.jiggleDamperHorizontalAndRoll;
			m_ConfigurableJoint.angularXDrive = GetDrive(spring, damper);
			m_ConfigurableJoint.angularYZDrive = GetDrive(spring2, damper2);
			m_ConfigurableJoint.lowAngularXLimit = GetLimit(angular.minimoAnguloVertical);
			m_ConfigurableJoint.highAngularXLimit = GetLimit(angular.maximoAnguloVertical);
			m_ConfigurableJoint.angularYLimit = GetLimit(angular.minimoYMaximoAnguloHorizontal);
			m_ConfigurableJoint.angularZLimit = GetLimit(angular.minimoYMaximoAnguloRoll);
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			m_dynamicBoneChangesSeeker.Update123();
		}

		private static JointDrive GetDrive(float spring, float damper = 0f)
		{
			return new JointDrive
			{
				maximumForce = 3.402823E+38f,
				positionDamper = damper,
				positionSpring = spring
			};
		}

		private static SoftJointLimit GetLimit(float limit)
		{
			return new SoftJointLimit
			{
				limit = limit,
				contactDistance = Math.Abs(limit * 0.5f)
			};
		}

		protected void OnMassChaged(Rigidbody changed, float last, float current)
		{
			ApplyConfig();
		}

		protected void OnConfigChaged()
		{
			ApplyConfig();
		}
	}
}
