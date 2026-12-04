using System;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Nalgas
{
	public sealed class NalgaJoint : RecalculableJoint<NalgaJoint.Configuracion>
	{
		[Serializable]
		public sealed class Configuracion : JointConfiguracion
		{
			public float initialXAngleToAdd = 12f;

			[SerializeField]
			private JointAnglesAdmin.Configuracion m_JointAnglesAdmin = new NalgasConfigs.JointAnglesAdminConfig();

			[SerializeField]
			private JointAxisAdmin.Configuracion m_JointAxisAdmin = new NalgasConfigs.JointAxisConfig();

			[SerializeField]
			private JointBodyAdmin.Configuracion m_JointBodyAdmin = new NalgasConfigs.JointBodyConfig();

			[SerializeField]
			private JointDistancesAdmin.Configuracion m_JointDistancesAdmin = new NalgasConfigs.JointDistancesConfig();

			[SerializeField]
			private JointDrivesAdminV2.Configuracion m_JointDrivesAdminV2 = new NalgasConfigs.JointDriveConfig();

			[SerializeField]
			private JointMotionsAdmin.Configuracion m_JointMotionsAdmin = new NalgasConfigs.JointMotionsConfig();

			public override JointAnglesAdmin.Configuracion jointAnglesAdmin
			{
				get
				{
					return m_JointAnglesAdmin;
				}
				set
				{
					m_JointAnglesAdmin = value;
				}
			}

			public override JointAxisAdmin.Configuracion jointAxisAdmin
			{
				get
				{
					return m_JointAxisAdmin;
				}
				set
				{
					m_JointAxisAdmin = value;
				}
			}

			public override JointBodyAdmin.Configuracion jointBodyAdmin
			{
				get
				{
					return m_JointBodyAdmin;
				}
				set
				{
					m_JointBodyAdmin = value;
				}
			}

			public override JointDistancesAdmin.Configuracion jointDistancesAdmin
			{
				get
				{
					return m_JointDistancesAdmin;
				}
				set
				{
					m_JointDistancesAdmin = value;
				}
			}

			public override JointDrivesAdminV2.Configuracion jointDrivesAdminV2
			{
				get
				{
					return m_JointDrivesAdminV2;
				}
				set
				{
					m_JointDrivesAdminV2 = value;
				}
			}

			public override JointMotionsAdmin.Configuracion jointMotionsAdmin
			{
				get
				{
					return m_JointMotionsAdmin;
				}
				set
				{
					m_JointMotionsAdmin = value;
				}
			}
		}

		public static class NalgasConfigs
		{
			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
				public JointAnglesAdminConfig()
				{
					lowAngularXLimit = -27.5f;
					highAngularXLimit = 45f;
					angularYLimit = 23f;
					angularZLimit = 9f;
				}
			}

			public class JointAxisConfig : JointAxisAdmin.Configuracion
			{
				public JointAxisConfig()
				{
					localUpAxis = Vector3.up;
				}
			}

			public class JointBodyConfig : JointBodyAdmin.Configuracion
			{
				public JointBodyConfig()
				{
					isInverted = true;
					density = 4.5f;
					ownRigidIsKinematic = true;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.Discrete;
					useGravity = true;
					solverIterations = 21;
					solverVelocityIterations = 1;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					worldLinearLimit = 0f;
					invertirConnectedAnchorPorAnchor = false;
				}
			}

			public class JointDriveConfig : JointDrivesAdminV2.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					xDrive = new JointDriveConfiguration(0f, 0f);
					yDrive = new JointDriveConfiguration(0f, 0f);
					zDrive = new JointDriveConfiguration(0f, 0f);
					xAngularDrive = new JointDriveConfiguration(2.6f, 0f)
					{
						massMod = 0.9f,
						addingSpringToDamperPercent = 0.075f
					};
					yzAngularDrive = new JointDriveConfiguration(2.9f, 0f)
					{
						massMod = 0.9f,
						addingSpringToDamperPercent = 0.075f
					};
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					yMotion = ConfigurableJointMotion.Locked;
					zMotion = ConfigurableJointMotion.Locked;
					xMotion = ConfigurableJointMotion.Locked;
					angularYMotion = ConfigurableJointMotion.Limited;
					angularZMotion = ConfigurableJointMotion.Limited;
					angularXMotion = ConfigurableJointMotion.Limited;
				}
			}
		}

		[SerializeField]
		private UnityEngine.Object m_nalgaSkin;

		[SerializeField]
		private Configuracion m_Configuracion;

		[SerializeField]
		private Transform m_jointTransform;

		[SerializeField]
		private Transform m_targetTransform;

		[SerializeField]
		private Transform m_scalerBone;

		[SerializeField]
		private Transform m_damperTrack;

		public override Configuracion configuracion
		{
			get
			{
				return m_Configuracion;
			}
			set
			{
				m_Configuracion = value;
			}
		}

		public override bool jointIsInverted => true;

		public override Transform jointTransform
		{
			get
			{
				return m_jointTransform;
			}
			set
			{
				m_jointTransform = value;
			}
		}

		public override Transform targetBodyTransform
		{
			get
			{
				return m_targetTransform;
			}
			set
			{
				m_targetTransform = value;
			}
		}

		public override bool useScaleChangedBroadcaster => true;

		public override Transform scalerBone
		{
			get
			{
				return m_scalerBone;
			}
			set
			{
				m_scalerBone = value;
			}
		}

		protected override bool fixOnEnable => true;

		public UnityEngine.Object nalgaSkin => m_nalgaSkin;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
		}

		public void Init(UnityEngine.Object nalgaSkin, Configuracion config, Transform physicsBone, Rigidbody targetRigid, Transform scaler, Transform damper, Transform centerOfMass)
		{
			if (scaler == null)
			{
				throw new ArgumentNullException("scaler", "scaler null reference.");
			}
			if (targetRigid == null)
			{
				throw new ArgumentNullException("targetRigid", "targetRigid null reference.");
			}
			if (physicsBone == null)
			{
				throw new ArgumentNullException("physicsBone", "physicsBone null reference.");
			}
			if (config == null)
			{
				throw new ArgumentNullException("config", "config null reference.");
			}
			if (nalgaSkin == null)
			{
				throw new ArgumentNullException("nalgaSkin", "nalgaSkin null reference.");
			}
			if (damper == null)
			{
				throw new ArgumentNullException("damper", "damper null reference.");
			}
			if (centerOfMass == null)
			{
				throw new ArgumentNullException("centerOfMass", "centerOfMass null reference.");
			}
			m_Configuracion = config;
			m_nalgaSkin = nalgaSkin;
			m_jointTransform = physicsBone;
			m_targetTransform = targetRigid.transform;
			m_scalerBone = scaler;
			m_damperTrack = damper;
			float initialXAngleToAdd = config.initialXAngleToAdd;
			Vector3 position = physicsBone.InverseTransformPoint(centerOfMass.position);
			Quaternion quaternion = physicsBone.rotation * Quaternion.Inverse(centerOfMass.rotation);
			physicsBone.rotation *= Quaternion.AngleAxis(initialXAngleToAdd, Vector3.left);
			centerOfMass.position = physicsBone.TransformPoint(position);
			centerOfMass.rotation = physicsBone.rotation * quaternion;
			Initialize();
			Character componentEnRoot = this.GetComponentEnRoot<Character>();
			if (componentEnRoot.isStared)
			{
				ManualStart();
			}
			else
			{
				componentEnRoot.loadingApareienciaFisica += char_loadingApareienciaFisica;
			}
		}

		private void char_loadingApareienciaFisica(ICharacter obj)
		{
			if (!base.isStared)
			{
				ManualStart();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_JointBodyAdmin.volumenGetter = delegate
			{
				Vector3 lossyScale = m_damperTrack.parent.lossyScale;
				Vector3 localScale = m_scalerBone.localScale;
				return JointBodyAdmin.GetVol(new Vector3(lossyScale.x * localScale.x, lossyScale.y * localScale.y, lossyScale.z * localScale.z));
			};
		}

		protected override void AddTargetsToScaleChangedBroadcaster()
		{
			m_ScaleChangedBroadcaster.AddTarget(m_scalerBone, checkLocalScale: true);
			m_ScaleChangedBroadcaster.AddTarget(m_damperTrack.parent);
		}
	}
}
