using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public class LabioPoint : RecalculableJoint<LabioPoint.Configuracion>
	{
		[Serializable]
		public sealed class Configuracion : JointConfiguracion
		{
			[SerializeField]
			private LimitacionDeMotionConfig m_LimitacionDeMotionConfig = new LabiosConfigs.LimitacionesDeMotionConfig();

			[SerializeField]
			private JointAnglesAdmin.Configuracion m_JointAnglesAdmin = new LabiosConfigs.JointAnglesAdminConfig();

			[SerializeField]
			private JointAxisAdmin.Configuracion m_JointAxisAdmin = new LabiosConfigs.JointAxisConfig();

			[SerializeField]
			private JointBodyAdmin.Configuracion m_JointBodyAdmin = new LabiosConfigs.JointBodyConfig();

			[SerializeField]
			private JointDistancesAdmin.Configuracion m_JointDistancesAdmin = new LabiosConfigs.JointDistancesConfig();

			[SerializeField]
			private JointDrivesAdminV2.Configuracion m_JointDrivesAdminV2 = new LabiosConfigs.JointDriveConfig();

			[SerializeField]
			private JointMotionsAdmin.Configuracion m_JointMotionsAdmin = new LabiosConfigs.JointMotionsConfig();

			public override LimitacionDeMotionConfig limitacionDeMotionConfig
			{
				get
				{
					return m_LimitacionDeMotionConfig;
				}
				set
				{
					m_LimitacionDeMotionConfig = value;
				}
			}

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

		public static class LabiosConfigs
		{
			public class LimitacionesDeMotionConfig : LimitacionDeMotionConfig
			{
				public LimitacionesDeMotionConfig()
				{
					usar = true;
					limitaciones = new List<LimitarPolaridadDeAxis.Configuracion>
					{
						new LimitarPolaridadDeAxis.Configuracion
						{
							axisPolarizado = AxisPolarizado.yNegative,
							toleranceMod = 1f
						},
						new LimitarPolaridadDeAxis.Configuracion
						{
							axisPolarizado = AxisPolarizado.xPositive,
							toleranceMod = 0.5f
						},
						new LimitarPolaridadDeAxis.Configuracion
						{
							axisPolarizado = AxisPolarizado.xNegative,
							toleranceMod = 0.5f
						}
					};
				}
			}

			public class JointDriveConfig : JointDrivesAdminV2.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					zDrive = new JointDriveConfiguration(3000f)
					{
						addingSpringToDamperPercent = 1f
					};
					JointDriveConfiguration obj = new JointDriveConfiguration(7500f)
					{
						addingSpringToDamperPercent = 1f
					};
					JointDriveConfiguration jointDriveConfiguration = obj;
					yDrive = obj;
					xDrive = jointDriveConfiguration;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.freeTrack;
					targetPosition.freeTrackOptions.minDistanceMod = 0.05f;
					targetPosition.freeTrackOptions.maxDistanceMod = 1.1f;
				}
			}

			public class JointAxisConfig : JointAxisAdmin.Configuracion
			{
				public JointAxisConfig()
				{
					localUpAxis = Vector3.forward;
				}
			}

			public class JointBodyConfig : JointBodyAdmin.Configuracion
			{
				public JointBodyConfig()
				{
					density = 0.0033f;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
					maxDepenetrationVelocity = 0.25f;
					maxVelocity = 0.1f;
					solverIterations = 24;
					solverVelocityIterations = 1;
					angularDrag = 0.1f;
					drag = 0.1f;
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					xMotion = ConfigurableJointMotion.Limited;
					yMotion = ConfigurableJointMotion.Limited;
					zMotion = ConfigurableJointMotion.Limited;
					angularXMotion = ConfigurableJointMotion.Locked;
					angularYMotion = ConfigurableJointMotion.Locked;
					angularZMotion = ConfigurableJointMotion.Locked;
				}
			}

			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
				public JointAnglesAdminConfig()
				{
					lowAngularXLimit = -65f;
					highAngularXLimit = 65f;
				}
			}
		}

		private Configuracion m_configuracion;

		private Transform m_jointTransform;

		private Transform m_targetBodyTransform;

		private Transform m_scalerBone;

		private LabioPointCollider m_LabioPointCollider;

		public LabioPointCollider.Configuracion colliderConfig;

		public override Configuracion configuracion
		{
			get
			{
				return m_configuracion;
			}
			set
			{
				m_configuracion = value;
			}
		}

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
				return m_targetBodyTransform;
			}
			set
			{
				m_targetBodyTransform = value;
			}
		}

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

		public override bool useScaleChangedBroadcaster => false;

		public override bool jointIsInverted => true;

		public LabioPointCollider puntoCollider => m_LabioPointCollider;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		public void InitCollider(string boneGuiaName, string guiaNameForward, string guiaNameEdge)
		{
			m_LabioPointCollider = base.bodyAdmin.body.gameObject.AddComponent<LabioPointCollider>();
			m_LabioPointCollider.configuracion = colliderConfig;
			m_LabioPointCollider.Init(boneGuiaName, guiaNameForward, guiaNameEdge, this);
		}
	}
}
