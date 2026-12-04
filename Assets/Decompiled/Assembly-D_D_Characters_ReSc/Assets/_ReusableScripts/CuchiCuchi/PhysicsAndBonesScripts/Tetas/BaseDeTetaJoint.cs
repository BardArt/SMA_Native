using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Tetas
{
	public sealed class BaseDeTetaJoint : RecalculableJoint<BaseDeTetaJoint.Configuracion>
	{
		[Serializable]
		public sealed class Configuracion : JointConfiguracion
		{
			[SerializeField]
			private JointAnglesAdmin.Configuracion m_JointAnglesAdmin = new Configs.JointAnglesAdminConfig();

			[SerializeField]
			private JointAxisAdmin.Configuracion m_JointAxisAdmin = new Configs.JointAxisConfig();

			[SerializeField]
			private JointBodyAdmin.Configuracion m_JointBodyAdmin = new Configs.JointBodyConfig();

			[SerializeField]
			private JointDistancesAdmin.Configuracion m_JointDistancesAdmin = new Configs.JointDistancesConfig();

			[SerializeField]
			private JointDrivesAdminV2.Configuracion m_JointDrivesAdminV2 = new Configs.JointDriveConfig();

			[SerializeField]
			private JointMotionsAdmin.Configuracion m_JointMotionsAdmin = new Configs.JointMotionsConfig();

			[SerializeField]
			private JointEmulatedContraintsV2.Configuracion m_JointEmulatedContraintsV2 = new Configs.JointEmulatedContraintsV2Config();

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

			public Configuracion()
			{
				usarEmulatedConstraintsAdmin = true;
			}
		}

		public static class Configs
		{
			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
				public JointAnglesAdminConfig()
				{
					lowAngularXLimit = -25f;
					highAngularXLimit = 40f;
					angularZLimit = 40f;
					angularYLimit = 25f;
					target.angle = 2f;
					target.axis = Vector3.left;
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
					isInverted = false;
					density = 0.66f;
					locaCenterOffMass = Vector3.zero;
					collisionDetectionMode = CollisionDetectionMode.Discrete;
					useGravity = true;
					solverIterations = 21;
					solverVelocityIterations = 1;
					maxDepenetrationVelocity = 3f;
				}
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					isInverted = false;
					invertirConnectedAnchorPorAnchor = false;
					targetPosition.anchorTipo = JointDistancesAdmin.TargetPositionAnchorTipo.connectedAnchor;
					targetPosition.customTrackMod = -0.45f;
					targetPosition.mode = JointDistancesAdmin.TargetPositionMode.customTrackOnZ;
					targetPosition.offsetEnZMod = 1f;
					finalDistanceLimitMod = 1.275f;
					finalTagetPoistionMod = -0.45f;
					fixigOptions.fixOtherPosition = false;
				}
			}

			public class JointDriveConfig : JointDrivesAdminV2.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = false;
					yDrive = new JointDriveConfiguration(8000f, 0f)
					{
						massMod = 0.75f,
						addingSpringToDamperPercent = 1f
					};
					xDrive = new JointDriveConfiguration(350f, 0f)
					{
						massMod = 0.5f,
						addingSpringToDamperPercent = 1f
					};
					zDrive = new JointDriveConfiguration(335f, 0f)
					{
						massMod = 0.4f,
						addingSpringToDamperPercent = 1f
					};
					JointDriveConfiguration obj = new JointDriveConfiguration(5.4375005f, 0f)
					{
						massMod = 0.75f,
						addingSpringToDamperPercent = 1.2f
					};
					JointDriveConfiguration jointDriveConfiguration = obj;
					yzAngularDrive = obj;
					xAngularDrive = jointDriveConfiguration;
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					yMotion = ConfigurableJointMotion.Limited;
					zMotion = ConfigurableJointMotion.Limited;
					xMotion = ConfigurableJointMotion.Limited;
					angularYMotion = ConfigurableJointMotion.Limited;
					angularZMotion = ConfigurableJointMotion.Limited;
					angularXMotion = ConfigurableJointMotion.Limited;
				}
			}

			public class JointEmulatedContraintsV2Config : JointEmulatedContraintsV2.Configuracion
			{
				public JointEmulatedContraintsV2Config()
				{
					iterations = 4;
					isInverted = false;
					constraintX = true;
					constraintY = true;
					constraintZ = true;
					constraintIfLocked = true;
					linearLimitModPositivoY = 0.1f;
					linearLimitModNegativoY = 2f;
					linearLimitModPositivoZ = 2f;
					linearLimitModNegativoZ = 1.1f;
					linearLimitModPositivoZ = (linearLimitModPositivoX = 2f);
					linearLimitModNegativoZ = (linearLimitModNegativoX = 2f);
					reduccionDeDistanciaLimiteAlAplicar = 0.988f;
				}
			}
		}

		[SerializeField]
		private BaseDeTetaSkin m_skin;

		[SerializeField]
		private Configuracion m_Configuracion;

		[SerializeField]
		private Transform m_jointTransform;

		[SerializeField]
		private Transform m_targetTransform;

		[SerializeField]
		private Transform m_scalerBone;

		private bool primerFix = true;

		public override bool forzarInstanciarPropiosAdmins => true;

		public override bool alertarSiYaExistianAdmins => true;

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

		public override bool jointIsInverted => false;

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

		public override bool useScaleChangedBroadcaster => false;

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

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
		}

		public void Init(BaseDeTetaSkin skin, Configuracion config, Transform physicsBone, Rigidbody targetRigid, Transform scaler)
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
			if (skin == null)
			{
				throw new ArgumentNullException("skin", "skin null reference.");
			}
			m_Configuracion = config;
			m_skin = skin;
			m_jointTransform = physicsBone;
			m_targetTransform = targetRigid.transform;
			m_scalerBone = scaler;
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

		public void SetCenterOffMass()
		{
			base.jointRigidbody.ResetCenterOfMass();
		}

		public sealed override void FixAdmins()
		{
			if (primerFix)
			{
				primerFix = false;
				SelfFixAdmins();
			}
			else
			{
				m_skin.FixTetas();
			}
		}

		public void SelfFixAdmins()
		{
			base.FixAdmins();
			SetCenterOffMass();
		}
	}
}
