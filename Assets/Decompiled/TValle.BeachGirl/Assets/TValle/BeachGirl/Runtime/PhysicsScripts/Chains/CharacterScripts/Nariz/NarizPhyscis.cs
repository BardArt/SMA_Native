using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Nariz
{
	public class NarizPhyscis : RecalculableJoint<NarizPhyscis.Configuracion>
	{
		[Serializable]
		public sealed class Configuracion : JointConfiguracion
		{
			[SerializeField]
			private LimitacionDeMotionConfig m_LimitacionDeMotionConfig = new NarizConfigs.LimitacionesDeMotionConfig();

			[SerializeField]
			private JointAnglesAdmin.Configuracion m_JointAnglesAdmin = new NarizConfigs.JointAnglesAdminConfig();

			[SerializeField]
			private JointAxisAdmin.Configuracion m_JointAxisAdmin = new NarizConfigs.JointAxisConfig();

			[SerializeField]
			private JointBodyAdmin.Configuracion m_JointBodyAdmin = new NarizConfigs.JointBodyConfig();

			[SerializeField]
			private JointDistancesAdmin.Configuracion m_JointDistancesAdmin = new NarizConfigs.JointDistancesConfig();

			[SerializeField]
			private JointDrivesAdminV2.Configuracion m_JointDrivesAdminV2 = new NarizConfigs.JointDriveConfig();

			[SerializeField]
			private JointMotionsAdmin.Configuracion m_JointMotionsAdmin = new NarizConfigs.JointMotionsConfig();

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

		public static class NarizConfigs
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
							toleranceMod = 1f
						}
					};
				}
			}

			public class JointDriveConfig : JointDrivesAdminV2.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					zDrive = new JointDriveConfiguration(20000f)
					{
						addingSpringToDamperPercent = 2f
					};
					JointDriveConfiguration obj = new JointDriveConfiguration(20000f)
					{
						addingSpringToDamperPercent = 2f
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
					targetPosition.freeTrackOptions.minDistanceMod = 0.3f;
					targetPosition.freeTrackOptions.maxDistanceMod = 1.33f;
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
					density = 0.15f;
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
		private Configuracion m_configuracion;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_jointTransform;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_targetBodyTransform;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_scalerBone;

		[SerializeField]
		private NarizPointCollider.Configuracion m_colliderConfig = new NarizPointCollider.Configuracion();

		private NarizPointCollider m_NarizPointCollider;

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

		public NarizPointCollider narizCollider => m_NarizPointCollider;

		protected override void AwakeUnityEvent()
		{
			int m_layer = Singleton<ConfiguracionGeneral>.instance.layers.convexSkins;
			base.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = m_layer;
			});
			base.AwakeUnityEvent();
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			m_scalerBone = base.transform.FindDeepChild(instance.TavoNarizSkinScaler);
			jointTransform = base.transform.FindDeepChild(instance.TavoNarizSkinPoint);
			targetBodyTransform = base.transform.FindDeepChild(instance.TavoNarizSkinTip);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_NarizPointCollider = targetBodyTransform.gameObject.AddComponent<NarizPointCollider>();
			m_colliderConfig.material = Singleton<ColecionDePhysicsMaterials>.instance.skinNoBounce;
			m_NarizPointCollider.configuracion = m_colliderConfig;
			m_NarizPointCollider.ManualStart();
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
