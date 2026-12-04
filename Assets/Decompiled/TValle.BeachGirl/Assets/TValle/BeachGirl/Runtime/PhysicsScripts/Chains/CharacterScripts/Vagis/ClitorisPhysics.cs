using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Vagis
{
	public class ClitorisPhysics : RecalculableJoint<ClitorisPhysics.Configuracion>
	{
		[Serializable]
		public sealed class Configuracion : JointConfiguracion
		{
			[SerializeField]
			private LimitacionDeMotionConfig m_LimitacionDeMotionConfig = new ClitorisConfigs.LimitacionesDeMotionConfig();

			[SerializeField]
			private JointAnglesAdmin.Configuracion m_JointAnglesAdmin = new ClitorisConfigs.JointAnglesAdminConfig();

			[SerializeField]
			private JointAxisAdmin.Configuracion m_JointAxisAdmin = new ClitorisConfigs.JointAxisConfig();

			[SerializeField]
			private JointBodyAdmin.Configuracion m_JointBodyAdmin = new ClitorisConfigs.JointBodyConfig();

			[SerializeField]
			private JointDistancesAdmin.Configuracion m_JointDistancesAdmin = new ClitorisConfigs.JointDistancesConfig();

			[SerializeField]
			private JointDrivesAdminV2.Configuracion m_JointDrivesAdminV2 = new ClitorisConfigs.JointDriveConfig();

			[SerializeField]
			private JointMotionsAdmin.Configuracion m_JointMotionsAdmin = new ClitorisConfigs.JointMotionsConfig();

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

		public static class ClitorisConfigs
		{
			public class LimitacionesDeMotionConfig : LimitacionDeMotionConfig
			{
				public LimitacionesDeMotionConfig()
				{
					usar = false;
					limitaciones = new List<LimitarPolaridadDeAxis.Configuracion>
					{
						new LimitarPolaridadDeAxis.Configuracion
						{
							axisPolarizado = AxisPolarizado.yNegative,
							toleranceMod = 0f
						}
					};
				}
			}

			public class JointDriveConfig : JointDrivesAdminV2.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					yDrive = new JointDriveConfiguration(12000f)
					{
						addingSpringToDamperPercent = 5f
					};
					xDrive = new JointDriveConfiguration(6000f)
					{
						addingSpringToDamperPercent = 5f
					};
					zDrive = new JointDriveConfiguration(3000f)
					{
						addingSpringToDamperPercent = 5f
					};
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.freeTrack;
					targetPosition.freeTrackOptions.minDistanceMod = 0.1f;
					targetPosition.freeTrackOptions.maxDistanceMod = 2f;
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
					density = 0.0022f;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
					maxDepenetrationVelocity = 0.03f;
					maxVelocity = 0.1f;
					solverIterations = 12;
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
			}
		}

		[SerializeField]
		private Configuracion m_configuracion = new Configuracion();

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_jointTransform;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_targetBodyTransform;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_scalerBone;

		private ClitorisCollider m_ClitorisCollider;

		public ClitorisCollider.Configuracion colliderConfig = new ClitorisCollider.Configuracion();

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

		public override bool useScaleChangedBroadcaster => true;

		public override bool jointIsInverted => true;

		public ClitorisCollider clitorisCollider => m_ClitorisCollider;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			m_scalerBone = base.transform.FindDeepChild(instance.DEFVagClit);
			m_jointTransform = base.transform.FindDeepChild(instance.VagClitBase);
			m_targetBodyTransform = base.transform.FindDeepChild(instance.VagClitBase_001);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			Transform baseClit = base.transform.FindDeepChild(instance.VagClitBase);
			m_ClitorisCollider = targetBodyTransform.gameObject.AddComponent<ClitorisCollider>();
			colliderConfig.material = Singleton<ColecionDePhysicsMaterials>.instance.zeroFriccion;
			m_ClitorisCollider.configuracion = colliderConfig;
			m_ClitorisCollider.Init(m_scalerBone, baseClit);
		}

		protected override void AddTargetsToScaleChangedBroadcaster()
		{
			base.AddTargetsToScaleChangedBroadcaster();
			m_ScaleChangedBroadcaster.AddTarget(m_jointTransform);
		}

		protected override void OnScaleChanged(object target)
		{
			if (Application.isEditor)
			{
				Vector3 lastScale = ((ScaleChangedBroadcaster.Target)target).lastScale;
				if (!ExtendedMonoBehaviour.AlmostEqual(lastScale.x, lastScale.y, 0.01f) || !ExtendedMonoBehaviour.AlmostEqual(lastScale.x, lastScale.z, 0.01f))
				{
					Debug.LogError("Nariz physcis NO es compatible con scaler NON uniform", this);
				}
			}
			base.OnScaleChanged(target);
		}
	}
}
