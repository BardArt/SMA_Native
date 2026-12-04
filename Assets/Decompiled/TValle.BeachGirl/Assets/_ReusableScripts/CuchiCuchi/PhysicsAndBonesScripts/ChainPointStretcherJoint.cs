using System;
using System.Collections.Generic;
using Assets.Base.Joints;
using Assets.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(ConfigurableJoint))]
	public class ChainPointStretcherJoint : AplicableBehaviour, IPhysicsHolePoint
	{
		[Serializable]
		public class Configuraciones
		{
			public JointDistancesAdmin.Configuracion jointDistancesAdmin = new JointDistancesAdmin.Configuracion();

			public JointDrivesAdmin.Configuracion jointDrivesAdmin = new JointDrivesAdmin.Configuracion();

			public JointAxisAdmin.Configuracion jointAxisAdmin = new JointAxisAdmin.Configuracion();

			public JointOtherbodyAdmin.Configuracion jointOtherbodyAdmin = new JointOtherbodyAdmin.Configuracion();

			public JointMotionsAdmin.Configuracion jointMotionsAdmin = new JointMotionsAdmin.Configuracion();

			public JointAnglesAdmin.Configuracion jointAnglesAdmin = new JointAnglesAdmin.Configuracion();

			public VagLipsBackConfigs.LimitarPolaridadDeAxisConfig limitarPolaridadDeAxis;

			public void Start(ConfigTipo configTipo)
			{
				switch (configTipo)
				{
				case ConfigTipo.anus:
					jointDrivesAdmin = new AnusConfigs.JointDriveConfig();
					jointDistancesAdmin = new AnusConfigs.JointDistancesConfig();
					jointAxisAdmin = new AnusConfigs.JointAxisConfig();
					jointOtherbodyAdmin = new AnusConfigs.JointOtherbodyConfig();
					jointMotionsAdmin = new AnusConfigs.JointMotionsConfig();
					jointAnglesAdmin = new AnusConfigs.JointAnglesAdminConfig();
					break;
				case ConfigTipo.vag:
					jointDrivesAdmin = new VagConfigs.JointDriveConfig();
					jointDistancesAdmin = new VagConfigs.JointDistancesConfig();
					jointAxisAdmin = new VagConfigs.JointAxisConfig();
					jointOtherbodyAdmin = new VagConfigs.JointOtherbodyConfig();
					jointMotionsAdmin = new VagConfigs.JointMotionsConfig();
					jointAnglesAdmin = new VagConfigs.JointAnglesAdminConfig();
					break;
				case ConfigTipo.vagLipsSide:
					jointDrivesAdmin = new VagLipsConfigs.JointDriveConfig();
					jointDistancesAdmin = new VagLipsConfigs.JointDistancesConfig();
					jointAxisAdmin = new VagLipsConfigs.JointAxisConfig();
					jointOtherbodyAdmin = new VagLipsConfigs.JointOtherbodyConfig();
					jointMotionsAdmin = new VagLipsConfigs.JointMotionsConfig();
					jointAnglesAdmin = new VagLipsConfigs.JointAnglesAdminConfig();
					break;
				case ConfigTipo.vagLipsBack:
					jointDrivesAdmin = new VagLipsBackConfigs.JointDriveConfig();
					jointDistancesAdmin = new VagLipsBackConfigs.JointDistancesConfig();
					jointAxisAdmin = new VagLipsBackConfigs.JointAxisConfig();
					jointOtherbodyAdmin = new VagLipsBackConfigs.JointOtherbodyConfig();
					jointMotionsAdmin = new VagLipsBackConfigs.JointMotionsConfig();
					jointAnglesAdmin = new VagLipsBackConfigs.JointAnglesAdminConfig();
					limitarPolaridadDeAxis = new VagLipsBackConfigs.LimitarPolaridadDeAxisConfig();
					break;
				case ConfigTipo.bocaHole:
					jointDrivesAdmin = new BocaConfigs.JointDriveConfig();
					jointDistancesAdmin = new BocaConfigs.JointDistancesConfig();
					jointAxisAdmin = new BocaConfigs.JointAxisConfig();
					jointOtherbodyAdmin = new BocaConfigs.JointOtherbodyConfig();
					jointMotionsAdmin = new BocaConfigs.JointMotionsConfig();
					jointAnglesAdmin = new BocaConfigs.JointAnglesAdminConfig();
					break;
				default:
					throw new ArgumentOutOfRangeException();
				case ConfigTipo.input:
					break;
				}
			}
		}

		public enum ConfigTipo
		{
			[Tooltip("carga la configuracion puesta en el editor")]
			input,
			[Tooltip("carga la configuracion del ano por defecto")]
			anus,
			[Tooltip("carga la configuracion del vag por defecto")]
			vag,
			[Obsolete("", true)]
			vagLips,
			bocaHole,
			vagLipsSide,
			vagLipsBack
		}

		public static class AnusConfigs
		{
			public class JointDriveConfig : JointDrivesAdmin.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					xSpring = 0f;
					xDamper = 0f;
					ySpring = 1000f;
					yDamper = 50f;
					zSpring = 1050f;
					zDamper = 95f;
					xAngularSpring = 0f;
					YZAngularSpring = 0f;
					xAngularDamper = 0f;
					YZAngularDamper = 0f;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.maxZLinearMovementAtInitalPoint_ConnectionAtInitialTrack;
					targetPosition.offsetEnZMod = 1f;
				}
			}

			public class JointAxisConfig : JointAxisAdmin.Configuracion
			{
				public JointAxisConfig()
				{
					localUpAxis = Vector3.forward;
				}
			}

			public class JointOtherbodyConfig : JointOtherbodyAdmin.Configuracion
			{
				public JointOtherbodyConfig()
				{
					density = 0.0009f;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
					maxDepenetrationVelocity = 0.25f;
					maxVelocity = 0.1f;
					solverIterations = 12;
					solverVelocityIterations = 1;
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					yMotion = ConfigurableJointMotion.Limited;
					zMotion = ConfigurableJointMotion.Limited;
				}
			}

			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
			}
		}

		public static class VagConfigs
		{
			public class JointDriveConfig : JointDrivesAdmin.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					xSpring = 0f;
					xDamper = 0f;
					ySpring = 3650f;
					yDamper = 125f;
					zSpring = 1050f;
					zDamper = 95f;
					xAngularSpring = 0f;
					YZAngularSpring = 0f;
					xAngularDamper = 0f;
					YZAngularDamper = 0f;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.maxZLinearMovementAtInitalPoint_ConnectionAtInitialTrack;
					targetPosition.offsetEnZMod = 1f;
				}
			}

			public class JointAxisConfig : JointAxisAdmin.Configuracion
			{
				public JointAxisConfig()
				{
					localUpAxis = Vector3.up;
				}
			}

			public class JointOtherbodyConfig : JointOtherbodyAdmin.Configuracion
			{
				public JointOtherbodyConfig()
				{
					density = 0.0009f;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
					maxDepenetrationVelocity = 0.1f;
					maxVelocity = 0.1f;
					solverIterations = 12;
					solverVelocityIterations = 1;
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					yMotion = ConfigurableJointMotion.Limited;
					zMotion = ConfigurableJointMotion.Limited;
				}
			}

			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
			}
		}

		public static class VagLipsConfigs
		{
			public class JointDriveConfig : JointDrivesAdmin.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					xSpring = 0f;
					xDamper = 0f;
					ySpring = 2000f;
					yDamper = 300f;
					zSpring = 2000f;
					zDamper = 300f;
					xAngularSpring = 0f;
					YZAngularSpring = 0f;
					xAngularDamper = 0f;
					YZAngularDamper = 0f;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.customTrackOnZ;
					targetPosition.offsetEnZMod = 1f;
					targetPosition.customTrackMod = 0.62f;
				}
			}

			public class JointAxisConfig : JointAxisAdmin.Configuracion
			{
				public JointAxisConfig()
				{
					localUpAxis = Vector3.forward;
				}
			}

			public class JointOtherbodyConfig : JointOtherbodyAdmin.Configuracion
			{
				public JointOtherbodyConfig()
				{
					density = 8E-05f;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
					maxDepenetrationVelocity = 0.3f;
					maxVelocity = 0.1f;
					solverIterations = 12;
					solverVelocityIterations = 1;
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					yMotion = ConfigurableJointMotion.Limited;
					zMotion = ConfigurableJointMotion.Limited;
				}
			}

			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
			}
		}

		public static class VagLipsBackConfigs
		{
			public class JointDriveConfig : JointDrivesAdmin.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					xSpring = 0f;
					xDamper = 0f;
					ySpring = 3000f;
					yDamper = 300f;
					xSpring = 6000f;
					xDamper = 400f;
					zSpring = 2000f;
					zDamper = 300f;
					xAngularSpring = 0f;
					YZAngularSpring = 0f;
					xAngularDamper = 0f;
					YZAngularDamper = 0f;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.freeTrack;
					targetPosition.freeTrackOptions = new TargetPosition.FreeTargetOptions
					{
						minDistanceMod = -0.5f,
						maxDistanceMod = 1.5f
					};
				}
			}

			public class JointAxisConfig : JointAxisAdmin.Configuracion
			{
				public JointAxisConfig()
				{
					localUpAxis = Vector3.forward;
				}
			}

			public class JointOtherbodyConfig : JointOtherbodyAdmin.Configuracion
			{
				public JointOtherbodyConfig()
				{
					density = 8E-05f;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
					maxDepenetrationVelocity = 0.3f;
					maxVelocity = 0.1f;
					solverIterations = 12;
					solverVelocityIterations = 1;
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					yMotion = ConfigurableJointMotion.Limited;
					zMotion = ConfigurableJointMotion.Limited;
					xMotion = ConfigurableJointMotion.Limited;
				}
			}

			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
			}

			public class LimitarPolaridadDeAxisConfig : LimitarPolaridadDeAxis.Configuracion
			{
				public bool usar;

				public LimitarPolaridadDeAxisConfig()
				{
					usar = true;
					axisPolarizado = AxisPolarizado.yPositive;
					toleranceMod = 0.1f;
				}
			}
		}

		public static class BocaConfigs
		{
			public class JointDriveConfig : JointDrivesAdmin.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					xSpring = 0f;
					xDamper = 0f;
					ySpring = 0f;
					yDamper = 0f;
					zSpring = 1050f;
					zDamper = 9.5f;
					xAngularSpring = 0f;
					YZAngularSpring = 0f;
					xAngularDamper = 0f;
					YZAngularDamper = 0f;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.maxZLinearMovementAtInitalPoint_ConnectionAtInitialTrack;
					targetPosition.offsetEnZMod = 1f;
				}
			}

			public class JointAxisConfig : JointAxisAdmin.Configuracion
			{
				public JointAxisConfig()
				{
					localUpAxis = Vector3.up;
				}
			}

			public class JointOtherbodyConfig : JointOtherbodyAdmin.Configuracion
			{
				public JointOtherbodyConfig()
				{
					density = 0.0009f;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
					maxDepenetrationVelocity = 0.09f;
					maxVelocity = 0.1f;
					solverIterations = 12;
					solverVelocityIterations = 1;
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					zMotion = ConfigurableJointMotion.Limited;
				}
			}

			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
			}
		}

		protected ConfigurableJoint m_joint;

		private Rigidbody m_Rigidbody;

		private ScaleChangedBroadcaster m_ScaleChangedBroadcaster;

		protected JointDrivesAdmin m_JointDrivesAdmin;

		protected JointDistancesAdmin m_JointDistancesAdmin;

		protected JointAxisAdmin m_JointAxisAdmin;

		protected JointOtherbodyAdmin m_JointOtherbodyAdmin;

		protected JointMotionsAdmin m_JointMotionsAdmin;

		protected JointAnglesAdmin m_JointAnglesAdmin;

		protected LimitarPolaridadDeAxis m_LimitarPolaridadDeAxis;

		[ReadOnlyUI]
		public ChainStretched parentChain;

		public ConfigTipo configTipo;

		public Configuraciones configuraciones;

		private JointDrivesAdmin.Modificador m_modificador;

		[Range(0.01f, 3f)]
		[SerializeField]
		private float m_suavidad = 1f;

		[Range(0.01f, 3f)]
		[SerializeField]
		private float m_suavidadVertical = 1f;

		[Range(0.01f, 3f)]
		[SerializeField]
		private float m_suavidadHorizontal = 1f;

		private Vector3 m_connectedBodyDefPosition;

		public ChainStretched parent => parentChain;

		public Rigidbody otherBody => m_joint.connectedBody;

		public ConfigurableJoint joint => m_joint;

		public JointDrivesAdmin.Modificador driveModificadores => m_modificador;

		public JointDistancesAdmin jointDistancesAdmin => m_JointDistancesAdmin;

		public JointDrivesAdmin jointDrivesAdmin => m_JointDrivesAdmin;

		public JointAxisAdmin jointAxisAdmin => m_JointAxisAdmin;

		public Vector3 jointLocalForward => m_JointAxisAdmin.localForward;

		public Vector3 jointWorldForward => m_JointAxisAdmin.worldForward;

		public float suavidad
		{
			get
			{
				return m_suavidad;
			}
			set
			{
				m_suavidad = value;
				OnSuavidadCambio();
			}
		}

		public float suavidadVertical
		{
			get
			{
				return m_suavidadVertical;
			}
			set
			{
				m_suavidadVertical = value;
				OnSuavidadVerticalCambio();
			}
		}

		public float suavidadHorizontal
		{
			get
			{
				return m_suavidadHorizontal;
			}
			set
			{
				m_suavidadHorizontal = value;
				OnSuavidadHorizontalCambio();
			}
		}

		public float CurrentStretchInterval
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public float CurrentLocalDistanceFormInitialPoint
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public event Action<ChainPointStretcherJoint> afterGenerateConfig;

		public static T Crear<T>(Transform kinematicTransform, Transform dynamicTransform, ConfigTipo configTipo, Configuraciones configuraciones) where T : ChainPointStretcherJoint
		{
			if (kinematicTransform == dynamicTransform)
			{
				throw new InvalidOperationException();
			}
			Rigidbody componentNotNull = kinematicTransform.GetComponentNotNull<Rigidbody>();
			Rigidbody componentNotNull2 = dynamicTransform.GetComponentNotNull<Rigidbody>();
			bool isKinematic = (componentNotNull2.isKinematic = true);
			componentNotNull.isKinematic = isKinematic;
			componentNotNull.GetComponentNotNull<ConfigurableJoint>().connectedBody = componentNotNull2;
			T componentNotNull3 = componentNotNull.GetComponentNotNull<T>();
			componentNotNull3.configuraciones = configuraciones;
			componentNotNull3.configTipo = configTipo;
			return componentNotNull3;
		}

		public static T Crear<T>(Transform kinematicTransform, Transform dynamicTransform, ConfigTipo configTipo) where T : ChainPointStretcherJoint
		{
			return Crear<T>(kinematicTransform, dynamicTransform, configTipo, new Configuraciones());
		}

		public static ChainPointStretcherJoint Crear(Transform kinematicTransform, Transform dynamicTransform, ConfigTipo configTipo, Configuraciones configuraciones)
		{
			return Crear<ChainPointStretcherJoint>(kinematicTransform, dynamicTransform, configTipo, configuraciones);
		}

		public static ChainPointStretcherJoint Crear(Transform kinematicTransform, Transform dynamicTransform, ConfigTipo configTipo)
		{
			return Crear(kinematicTransform, dynamicTransform, configTipo, new Configuraciones());
		}

		public IList<Collider> ObtenerCollidersDePunto()
		{
			return m_joint.connectedBody.GetComponentsInChildren<Collider>();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_joint = GetComponent<ConfigurableJoint>();
			m_Rigidbody = GetComponent<Rigidbody>();
			m_Rigidbody.isKinematic = true;
			InitJoinOtherbodyAdmin();
			InitJointDrivesAdmin();
			InitJointDistancesAdmin();
			InitJointAxisAdmin();
			InitJoinMotiosAdmin();
			InitJointAnglesAdmin();
			m_modificador = m_JointDrivesAdmin.AñadirModificador(GetInstanceID());
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (configuraciones == null)
			{
				configuraciones = new Configuraciones();
			}
			configuraciones.Start(configTipo);
			LoadDefaultJointConfig();
			StartJointOtherbodyAdmin();
			StartJointDistancesAdmin();
			StartJointDrivesAdmin();
			StartJointAxisAdmin();
			StartJoinMotiosAdmin();
			StartJointAnglesAdmin();
			InitJointPolaridadLimiter();
			StartJointPolaridadLimiter();
			AfterGenerateConfig();
			UpdateFixers();
			LoadBroadcasters();
			m_connectedBodyDefPosition = otherBody.transform.localPosition;
		}

		protected virtual void AfterGenerateConfig()
		{
			this.afterGenerateConfig?.Invoke(this);
		}

		public void RestaurarPosicion()
		{
			otherBody.transform.localPosition = m_connectedBodyDefPosition;
		}

		public void EliminarFuerzas()
		{
			otherBody.Sleep();
			otherBody.WakeUp();
		}

		private void InitJointDistancesAdmin()
		{
			m_JointDistancesAdmin = this.GetComponentNotNull<JointDistancesAdmin>();
			m_JointDistancesAdmin.customUpdatedConfig.manualStart = true;
		}

		private void StartJointDistancesAdmin()
		{
			m_JointDistancesAdmin.configuracion = configuraciones.jointDistancesAdmin;
			m_JointDistancesAdmin.ManualStart();
		}

		private void InitJointDrivesAdmin()
		{
			m_JointDrivesAdmin = this.GetComponentNotNull<JointDrivesAdmin>();
			m_JointDrivesAdmin.customUpdatedConfig.manualStart = true;
		}

		private void StartJointDrivesAdmin()
		{
			m_JointDrivesAdmin.configuracion = configuraciones.jointDrivesAdmin;
			m_JointDrivesAdmin.ManualStart();
		}

		private void InitJointAxisAdmin()
		{
			m_JointAxisAdmin = this.GetComponentNotNull<JointAxisAdmin>();
			m_JointAxisAdmin.customUpdatedConfig.manualStart = true;
		}

		private void StartJointAxisAdmin()
		{
			m_JointAxisAdmin.configuracion = configuraciones.jointAxisAdmin;
			m_JointAxisAdmin.ManualStart();
		}

		private void InitJoinOtherbodyAdmin()
		{
			m_JointOtherbodyAdmin = this.GetComponentNotNull<JointOtherbodyAdmin>();
			m_JointOtherbodyAdmin.customUpdatedConfig.manualStart = true;
		}

		private void StartJointOtherbodyAdmin()
		{
			m_JointOtherbodyAdmin.configuracion = configuraciones.jointOtherbodyAdmin;
			m_JointOtherbodyAdmin.ManualStart();
		}

		private void InitJoinMotiosAdmin()
		{
			m_JointMotionsAdmin = this.GetComponentNotNull<JointMotionsAdmin>();
			m_JointMotionsAdmin.customUpdatedConfig.manualStart = true;
		}

		private void StartJoinMotiosAdmin()
		{
			m_JointMotionsAdmin.configuracion = configuraciones.jointMotionsAdmin;
			m_JointMotionsAdmin.ManualStart();
		}

		private void InitJointAnglesAdmin()
		{
			m_JointAnglesAdmin = this.GetComponentNotNull<JointAnglesAdmin>();
			m_JointAnglesAdmin.customUpdatedConfig.manualStart = true;
		}

		private void StartJointAnglesAdmin()
		{
			m_JointAnglesAdmin.configuracion = configuraciones.jointAnglesAdmin;
			m_JointAnglesAdmin.ManualStart();
		}

		private void InitJointPolaridadLimiter()
		{
			if (configuraciones.limitarPolaridadDeAxis?.usar == true)
			{
				m_LimitarPolaridadDeAxis = this.GetComponentNotNull<LimitarPolaridadDeAxis>();
				m_LimitarPolaridadDeAxis.customUpdatedConfig.manualStart = true;
			}
		}

		private void StartJointPolaridadLimiter()
		{
			if (configuraciones.limitarPolaridadDeAxis?.usar == true)
			{
				m_LimitarPolaridadDeAxis.configuracion = configuraciones.limitarPolaridadDeAxis;
				m_LimitarPolaridadDeAxis.ManualStart();
			}
		}

		private void LoadDefaultJointConfig()
		{
			m_joint.projectionMode = JointProjectionMode.PositionAndRotation;
			m_joint.projectionDistance = 0.001f;
			m_joint.breakForce = float.PositiveInfinity;
			m_joint.breakTorque = float.PositiveInfinity;
		}

		private void LoadBroadcasters()
		{
			m_ScaleChangedBroadcaster = this.GetComponentNotNull<ScaleChangedBroadcaster>();
			m_ScaleChangedBroadcaster.AddTarget(base.transform);
			m_ScaleChangedBroadcaster.updateEvent = GlobalUpdater.UpdateType.fixedUpdate1;
			m_ScaleChangedBroadcaster.ScaleChanged += ScaleChanged;
		}

		private void ScaleChanged(object target)
		{
			UpdateFixers();
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			UpdateFixers();
		}

		public void UpdateFixers()
		{
			m_JointDistancesAdmin.FixDistances();
			m_JointOtherbodyAdmin.Fix();
			m_JointDrivesAdmin.FixDrivers();
			m_JointMotionsAdmin.Fix();
			m_JointAnglesAdmin.Fix();
			if (m_LimitarPolaridadDeAxis != null && m_LimitarPolaridadDeAxis.enabled != configuraciones.limitarPolaridadDeAxis.usar)
			{
				m_LimitarPolaridadDeAxis.enabled = configuraciones.limitarPolaridadDeAxis.usar;
			}
		}

		protected void OnSuavidadCambio()
		{
			m_JointDrivesAdmin.modificador = m_suavidad;
			if (m_JointDrivesAdmin.isStared)
			{
				m_JointDrivesAdmin.FixDrivers();
			}
		}

		protected void OnSuavidadVerticalCambio()
		{
			driveModificadores.y = m_suavidadVertical;
			if (m_JointDrivesAdmin.isStared)
			{
				m_JointDrivesAdmin.FixDrivers();
			}
		}

		protected void OnSuavidadHorizontalCambio()
		{
			driveModificadores.z = m_suavidadHorizontal;
			if (m_JointDrivesAdmin.isStared)
			{
				m_JointDrivesAdmin.FixDrivers();
			}
		}
	}
}
