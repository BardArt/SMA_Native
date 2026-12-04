using System;
using System.Collections.Generic;
using Assets.Base.Joints;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Puntos
{
	public sealed class PuntoGenerico : RecalculableJoint<PuntoGenerico.Configuracion>, IPhysicsHolePoint
	{
		[Serializable]
		public class Configuracion : JointConfiguracion
		{
			[SerializeField]
			private JointAnglesAdmin.Configuracion m_JointAnglesAdmin = new JointAnglesAdmin.Configuracion();

			[SerializeField]
			private JointAxisAdmin.Configuracion m_JointAxisAdmin = new JointAxisAdmin.Configuracion();

			[SerializeField]
			private JointBodyAdmin.Configuracion m_JointBodyAdmin = new JointBodyAdmin.Configuracion();

			[SerializeField]
			private JointDistancesAdmin.Configuracion m_JointDistancesAdmin = new JointDistancesAdmin.Configuracion();

			[SerializeField]
			private JointDrivesAdminV2.Configuracion m_JointDrivesAdminV2 = new JointDrivesAdminV2.Configuracion();

			[SerializeField]
			private JointMotionsAdmin.Configuracion m_JointMotionsAdmin = new JointMotionsAdmin.Configuracion();

			[SerializeField]
			private JointEmulatedContraintsV2.Configuracion m_JointEmulatedContraintsV2 = new JointEmulatedContraintsV2.Configuracion();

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

			public override JointEmulatedContraintsV2.Configuracion jointEmulatedConstraints
			{
				get
				{
					return m_JointEmulatedContraintsV2;
				}
				set
				{
					m_JointEmulatedContraintsV2 = value;
				}
			}

			public static Configuracion defaultInverted()
			{
				return new Configuracion
				{
					usarEmulatedConstraintsAdmin = false,
					m_JointAnglesAdmin = new JointAnglesAdmin.Configuracion(),
					m_JointAxisAdmin = new JointAxisAdmin.Configuracion(),
					m_JointBodyAdmin = new JointBodyAdmin.Configuracion
					{
						isInverted = true,
						useGravity = true
					},
					m_JointDistancesAdmin = new JointDistancesAdmin.Configuracion
					{
						isInverted = true,
						targetPosition = new JointDistancesAdmin.Configuracion.TargetPosition
						{
							mode = JointDistancesAdmin.TargetPositionMode.freeTrack,
							freeTrackOptions = new JointDistancesAdmin.Configuracion.TargetPosition.FreeTargetOptions
							{
								maxDistanceMod = 1.1f,
								minDistanceMod = 0.1f
							}
						}
					},
					m_JointDrivesAdminV2 = new JointDrivesAdminV2.Configuracion
					{
						isInverted = true,
						xDrive = new JointDriveConfiguration
						{
							spring = 20000f,
							addingSpringToDamperPercent = 5f
						},
						yDrive = new JointDriveConfiguration
						{
							spring = 20000f,
							addingSpringToDamperPercent = 5f
						},
						zDrive = new JointDriveConfiguration
						{
							spring = 20000f,
							addingSpringToDamperPercent = 5f
						},
						xAngularDrive = new JointDriveConfiguration
						{
							spring = 6f,
							addingSpringToDamperPercent = 0.1f
						},
						yzAngularDrive = new JointDriveConfiguration
						{
							spring = 6f,
							addingSpringToDamperPercent = 0.1f
						}
					},
					m_JointMotionsAdmin = new JointMotionsAdmin.Configuracion
					{
						angularXMotion = ConfigurableJointMotion.Free,
						angularYMotion = ConfigurableJointMotion.Free,
						angularZMotion = ConfigurableJointMotion.Limited,
						xMotion = ConfigurableJointMotion.Limited,
						yMotion = ConfigurableJointMotion.Limited,
						zMotion = ConfigurableJointMotion.Limited
					}
				};
			}

			public static Configuracion @default()
			{
				return new Configuracion
				{
					usarEmulatedConstraintsAdmin = true,
					m_JointAnglesAdmin = new JointAnglesAdmin.Configuracion
					{
						angularZLimit = 35f
					},
					m_JointAxisAdmin = new JointAxisAdmin.Configuracion(),
					m_JointBodyAdmin = new JointBodyAdmin.Configuracion
					{
						isInverted = false,
						useGravity = true
					},
					m_JointDistancesAdmin = new JointDistancesAdmin.Configuracion
					{
						isInverted = false,
						targetPosition = new JointDistancesAdmin.Configuracion.TargetPosition
						{
							mode = JointDistancesAdmin.TargetPositionMode.porcentajeZ,
							porcentajeOptions = new JointDistancesAdmin.Configuracion.TargetPosition.PorcentajeOptions
							{
								PorcentajeDistance = 100f
							}
						}
					},
					m_JointDrivesAdminV2 = new JointDrivesAdminV2.Configuracion
					{
						isInverted = false,
						xDrive = new JointDriveConfiguration
						{
							spring = 20000f,
							addingSpringToDamperPercent = 5f
						},
						yDrive = new JointDriveConfiguration
						{
							spring = 20000f,
							addingSpringToDamperPercent = 5f
						},
						zDrive = new JointDriveConfiguration
						{
							spring = 20000f,
							addingSpringToDamperPercent = 5f
						},
						xAngularDrive = new JointDriveConfiguration
						{
							spring = 6f,
							addingSpringToDamperPercent = 0.1f
						},
						yzAngularDrive = new JointDriveConfiguration
						{
							spring = 6f,
							addingSpringToDamperPercent = 0.1f
						}
					},
					m_JointMotionsAdmin = new JointMotionsAdmin.Configuracion
					{
						angularXMotion = ConfigurableJointMotion.Free,
						angularYMotion = ConfigurableJointMotion.Free,
						angularZMotion = ConfigurableJointMotion.Limited,
						xMotion = ConfigurableJointMotion.Limited,
						yMotion = ConfigurableJointMotion.Limited,
						zMotion = ConfigurableJointMotion.Limited
					},
					m_JointEmulatedContraintsV2 = new JointEmulatedContraintsV2.Configuracion
					{
						iterations = 2,
						isInverted = false,
						constraintX = true,
						constraintY = true,
						constraintZ = true,
						constraintIfLocked = false,
						linearLimitModPositivoZ = 2.5f,
						linearLimitModNegativoZ = 1.5f,
						linearLimitModPositivoY = 2.5f,
						linearLimitModNegativoY = 1.5f,
						linearLimitModPositivoX = 2.5f,
						linearLimitModNegativoX = 1.5f,
						reduccionDeDistanciaLimiteAlAplicar = 0.988f
					}
				};
			}
		}

		public bool isInverted;

		public bool usaScaleChangedBroadcaster;

		public Func<Rigidbody, float> volumeGetterDelegate;

		[SerializeField]
		private Configuracion m_configuracion = Configuracion.@default();

		[SerializeField]
		private Transform m_jointTransform;

		[SerializeField]
		private Transform m_scalerBone;

		[SerializeField]
		private Transform m_targetTransform;

		[SerializeField]
		private List<ScaleChangedBroadcaster.Target> m_ScaleChangedTargets = new List<ScaleChangedBroadcaster.Target>();

		public override Func<Rigidbody, float> volumeGetter => volumeGetterDelegate;

		public List<ScaleChangedBroadcaster.Target> scaleChangedTargets => m_ScaleChangedTargets;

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

		public override bool jointIsInverted => isInverted;

		protected override bool fixOnEnable => false;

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

		public override bool useScaleChangedBroadcaster => usaScaleChangedBroadcaster;

		protected override void AddTargetsToScaleChangedBroadcaster()
		{
			if (scalerBone != null)
			{
				m_ScaleChangedBroadcaster.AddTarget(scalerBone);
			}
			for (int i = 0; i < m_ScaleChangedTargets.Count; i++)
			{
				m_ScaleChangedBroadcaster.AddTarget(m_ScaleChangedTargets[i]);
			}
		}
	}
}
