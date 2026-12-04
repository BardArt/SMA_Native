using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises
{
	public sealed class PenisPoint : RecalculableJoint<PenisPoint.Configuracion>
	{
		[Serializable]
		public class Configuracion : JointConfiguracion
		{
			[SerializeField]
			protected LimitacionDeMotionConfig m_LimitacionDeMotionConfig;

			[SerializeField]
			protected JointAnglesAdmin.Configuracion m_JointAnglesAdmin;

			[SerializeField]
			protected JointAxisAdmin.Configuracion m_JointAxisAdmin;

			[SerializeField]
			protected JointBodyAdmin.Configuracion m_JointBodyAdmin;

			[SerializeField]
			protected JointDistancesAdmin.Configuracion m_JointDistancesAdmin;

			[SerializeField]
			protected JointDrivesAdminV2.Configuracion m_JointDrivesAdminV2;

			[SerializeField]
			protected JointMotionsAdmin.Configuracion m_JointMotionsAdmin;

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

		[Serializable]
		public sealed class PenisConfiguracion : Configuracion
		{
			public PenisConfiguracion()
			{
				m_LimitacionDeMotionConfig = new PenisConfigs.LimitacionesDeMotionConfig();
				m_JointAnglesAdmin = new PenisConfigs.JointAnglesAdminConfig();
				m_JointAxisAdmin = new PenisConfigs.JointAxisConfig();
				m_JointBodyAdmin = new PenisConfigs.JointBodyConfig();
				m_JointDistancesAdmin = new PenisConfigs.JointDistancesConfig();
				m_JointDrivesAdminV2 = new PenisConfigs.JointDriveConfig();
				m_JointMotionsAdmin = new PenisConfigs.JointMotionsConfig();
			}
		}

		[Serializable]
		public sealed class FingerPenisConfiguracion : Configuracion
		{
			public FingerPenisConfiguracion()
			{
				m_LimitacionDeMotionConfig = new FingerPenisConfigs.LimitacionesDeMotionConfig();
				m_JointAnglesAdmin = new FingerPenisConfigs.JointAnglesAdminConfig();
				m_JointAxisAdmin = new FingerPenisConfigs.JointAxisConfig();
				m_JointBodyAdmin = new FingerPenisConfigs.JointBodyConfig();
				m_JointDistancesAdmin = new FingerPenisConfigs.JointDistancesConfig();
				m_JointDrivesAdminV2 = new FingerPenisConfigs.JointDriveConfig();
				m_JointMotionsAdmin = new FingerPenisConfigs.JointMotionsConfig();
			}
		}

		public static class PenisConfigs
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
							axisPolarizado = AxisPolarizado.zPositive,
							toleranceMod = 0f
						}
					};
				}
			}

			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
				public JointAnglesAdminConfig()
				{
					lowAngularXLimit = -90f;
					highAngularXLimit = 90f;
					angularYLimit = 90f;
					angularZLimit = 0f;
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
					density = 0.1f;
					massScale = 1f;
					ownRigidIsKinematic = false;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
					useGravity = true;
					solverIterations = 25;
					solverVelocityIterations = 1;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					worldLinearLimit = 0f;
					invertirConnectedAnchorPorAnchor = true;
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.porcentajeZ;
					targetPosition.porcentajeOptions.PorcentajeDistance = 200f;
					fixigOptions.fixOtherPosition = true;
					fixigOptions.fixOwnPosition = false;
					RestoreJointPositionAndRotationAfterFix = false;
					RestoreOtherBodyPositionAndRotationAfterFix = true;
				}
			}

			public class JointDriveConfig : JointDrivesAdminV2.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					xDrive = new JointDriveConfiguration(120000f)
					{
						addingSpringToDamperPercent = 0.01f
					};
					yDrive = new JointDriveConfiguration(120000f)
					{
						addingSpringToDamperPercent = 0.01f
					};
					zDrive = new JointDriveConfiguration(1050000f)
					{
						addingSpringToDamperPercent = 1.33f,
						addedMassMod = 1f
					};
					xAngularDrive = new JointDriveConfiguration(8f, 0f)
					{
						addingSpringToDamperPercent = 0.75f
					};
					yzAngularDrive = new JointDriveConfiguration(8f, 0f)
					{
						addingSpringToDamperPercent = 0.75f
					};
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					xMotion = ConfigurableJointMotion.Limited;
					yMotion = ConfigurableJointMotion.Limited;
					zMotion = ConfigurableJointMotion.Limited;
					angularXMotion = ConfigurableJointMotion.Limited;
					angularYMotion = ConfigurableJointMotion.Limited;
					angularZMotion = ConfigurableJointMotion.Free;
				}
			}
		}

		public static class FingerPenisConfigs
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
							axisPolarizado = AxisPolarizado.xPositive,
							toleranceMod = 0f
						},
						new LimitarPolaridadDeAxis.Configuracion
						{
							axisPolarizado = AxisPolarizado.yPositive,
							toleranceMod = 0f
						},
						new LimitarPolaridadDeAxis.Configuracion
						{
							axisPolarizado = AxisPolarizado.zPositive,
							toleranceMod = 0f
						},
						new LimitarPolaridadDeAxis.Configuracion
						{
							axisPolarizado = AxisPolarizado.xNegative,
							toleranceMod = 0f
						},
						new LimitarPolaridadDeAxis.Configuracion
						{
							axisPolarizado = AxisPolarizado.yNegative,
							toleranceMod = 0f
						},
						new LimitarPolaridadDeAxis.Configuracion
						{
							axisPolarizado = AxisPolarizado.zNegative,
							toleranceMod = 0f
						}
					};
				}
			}

			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
				public JointAnglesAdminConfig()
				{
					lowAngularXLimit = -15f;
					highAngularXLimit = 100f;
					angularYLimit = 5f;
					angularZLimit = 5f;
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
					density = 0.01f;
					massScale = 1f;
					ownRigidIsKinematic = false;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
					useGravity = false;
					solverIterations = 100;
					solverVelocityIterations = 1;
					maxDepenetrationVelocity = 10f;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					worldLinearLimit = 0f;
					invertirConnectedAnchorPorAnchor = true;
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.freeTrack;
					targetPosition.freeTrackOptions.maxDistanceMod = 1f;
					targetPosition.freeTrackOptions.minDistanceMod = 1f;
					fixigOptions.fixOtherPosition = true;
					fixigOptions.fixOwnPosition = false;
					RestoreJointPositionAndRotationAfterFix = false;
					RestoreOtherBodyPositionAndRotationAfterFix = true;
				}
			}

			public class JointDriveConfig : JointDrivesAdminV2.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = true;
					xDrive = new JointDriveConfiguration(1E+17f)
					{
						addingSpringToDamperPercent = 0f,
						massMod = 0f
					};
					yDrive = new JointDriveConfiguration(1E+17f)
					{
						addingSpringToDamperPercent = 0f,
						massMod = 0f
					};
					zDrive = new JointDriveConfiguration(1E+17f)
					{
						addingSpringToDamperPercent = 0f,
						massMod = 0f,
						addedMassMod = 1f
					};
					xAngularDrive = new JointDriveConfiguration(800f, 0f)
					{
						addingSpringToDamperPercent = 1f
					};
					yzAngularDrive = new JointDriveConfiguration(3200f, 0f)
					{
						addingSpringToDamperPercent = 1f
					};
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					xMotion = ConfigurableJointMotion.Locked;
					yMotion = ConfigurableJointMotion.Locked;
					zMotion = ConfigurableJointMotion.Locked;
					angularXMotion = ConfigurableJointMotion.Limited;
					angularYMotion = ConfigurableJointMotion.Limited;
					angularZMotion = ConfigurableJointMotion.Free;
				}
			}
		}

		public PenisPointColliderSizeGetterHandler colliderSizeGetter;

		[Obsolete("", true)]
		private PenisPointCollider m_penisCollider;

		private PenisPointCollider m_mainCollider;

		private PenisPointCollider m_complementoCollider;

		[SerializeField]
		private Vector3 m_connectedDefautLocalPosition;

		[NonSerialized]
		private Configuracion m_Configuracion;

		[SerializeField]
		private Transform m_jointTransform;

		[SerializeField]
		private Transform m_targetTransform;

		[SerializeField]
		private Transform m_targetBoneTransform;

		[ReadOnlyUI]
		[SerializeField]
		private PenisLinearChain m_chain;

		[ReadOnlyUI]
		[SerializeField]
		private int m_index = int.MinValue;

		public TrasnformCopier trasnformCopier;

		[SerializeField]
		private ModificadorDeDriversDeJoint m_modificadorDeDrivers;

		[Obsolete("", true)]
		public PenisPointCollider pointCollider
		{
			get
			{
				return m_penisCollider;
			}
			set
			{
				m_penisCollider = value;
			}
		}

		public PenisPointCollider mainCollider => m_mainCollider;

		public PenisPointCollider complementoCollider => m_complementoCollider;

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

		public override Transform scalerBone
		{
			get
			{
				return m_targetBoneTransform;
			}
			set
			{
				m_targetBoneTransform = value;
			}
		}

		public override Transform scaleProxy => m_targetTransform;

		public override bool jointIsInverted => true;

		public override bool useScaleChangedBroadcaster => false;

		protected override bool fixOnEnable => false;

		public PenisLinearChain chain
		{
			get
			{
				return m_chain;
			}
			set
			{
				m_chain = value;
			}
		}

		public bool isLast => chain.cantidadDePuntos == index + 1;

		public bool isRoot => index == -1;

		public int index
		{
			get
			{
				return m_index;
			}
			set
			{
				m_index = value;
			}
		}

		public Vector3 connectedDefautLocalPosition
		{
			get
			{
				return m_connectedDefautLocalPosition;
			}
			set
			{
				m_connectedDefautLocalPosition = value;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!isRoot)
			{
				AddCollider();
			}
			m_modificadorDeDrivers = m_JointDrivesAdmin.suavisable.ObtenerModificadorNotNull(this);
			m_modificadorDeDrivers.spring.z = Mathf.Lerp(0.05f, 1f, Mathf.InverseLerp(-1f, m_chain.cantidadDePuntos - 1, index).InPow(2f));
		}

		public bool ContainsCollider(Collider col)
		{
			if (!m_mainCollider.collidersSet.Contains(col))
			{
				return m_complementoCollider.collidersSet.Contains(col);
			}
			return true;
		}

		public bool ContainsRigidbody(Rigidbody rigid)
		{
			return base.principal == rigid;
		}

		public bool ContainsTransform(Transform trans)
		{
			return trans.IsChildOf(base.principal.transform);
		}

		private void AddCollider()
		{
			m_mainCollider = this.GetComponentNotNull<PenisPointCollider>();
			m_mainCollider.gameObject.layer = MapaSingleton<ConfiguracionGlobal>.instance.layers.penes;
			Transform transform = base.transform.CreateChild(base.name + "_Complementario", heredarLayer: false);
			transform.gameObject.layer = MapaSingleton<ConfiguracionGlobal>.instance.layers.penesComplemento;
			m_complementoCollider = transform.GetComponentNotNull<PenisPointCollider>();
			int capsuleDirection = ExtendedMonoBehaviour.GetCapsuleDirection(configuracion.jointAxisAdmin.localUpAxis, configuracion.jointAxisAdmin.localRightAxis);
			PenisPoint penisPoint = m_chain[m_index + 1];
			if (penisPoint == null)
			{
				if (colliderSizeGetter != null)
				{
					colliderSizeGetter(this, m_index, m_mainCollider.transform, m_chain.punta.transform, out var localLargo, out var localRadius);
					m_mainCollider.Crear(m_chain, localLargo, localRadius, capsuleDirection);
				}
				else
				{
					m_mainCollider.Crear(m_chain, m_chain.punta.transform, capsuleDirection);
				}
			}
			else if (colliderSizeGetter != null)
			{
				colliderSizeGetter(this, m_index, m_mainCollider.transform, penisPoint.transform, out var localLargo2, out var localRadius2);
				m_mainCollider.Crear(m_chain, localLargo2, localRadius2, capsuleDirection);
			}
			else
			{
				m_mainCollider.Crear(m_chain, penisPoint.transform, capsuleDirection);
			}
			m_complementoCollider.CrearCopiando(m_chain, m_mainCollider);
		}

		public float UpdateMass()
		{
			try
			{
				if (m_chain.redistribuirMasa)
				{
					PenisPoint penisPoint = m_chain.Next(this);
					float massAmountMod = 0f;
					if (penisPoint != null)
					{
						massAmountMod = penisPoint.UpdateMass();
					}
					JointBodyAdmin jointBodyAdmin = m_JointBodyAdmin;
					jointBodyAdmin.densityMod = Mathf.Lerp(0.5f, 1f, Mathf.InverseLerp(m_chain.cantidadDePuntos - 1, -1f, index));
					jointBodyAdmin.massAmountMod = massAmountMod;
					return jointBodyAdmin.UpdateMass() * 0.666f;
				}
				JointBodyAdmin jointBodyAdmin2 = m_JointBodyAdmin;
				jointBodyAdmin2.densityMod = 1f;
				jointBodyAdmin2.massAmountMod = 0f;
				return jointBodyAdmin2.UpdateMass();
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Exception calculando massas de puntos de pene ", base.gameObject);
				throw ex;
			}
			finally
			{
				MassUpdated();
			}
		}

		private void MassUpdated()
		{
			if (chain.redistribuirMasa)
			{
				float num = 0f;
				for (int i = index; i < m_chain.cantidadDePuntos - 1; i++)
				{
					PenisPoint current = m_chain[i];
					PenisPoint penisPoint = m_chain.Next(current);
					num += penisPoint.m_JointBodyAdmin.body.mass;
				}
				m_JointDrivesAdmin.addedMass = num;
			}
		}
	}
}
