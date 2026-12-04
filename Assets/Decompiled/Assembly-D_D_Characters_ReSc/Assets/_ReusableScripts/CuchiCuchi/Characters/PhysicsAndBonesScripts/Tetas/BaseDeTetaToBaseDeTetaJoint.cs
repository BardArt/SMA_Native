using System;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.PhysicsAndBonesScripts.Tetas
{
	public sealed class BaseDeTetaToBaseDeTetaJoint : RecalculableJoint<BaseDeTetaToBaseDeTetaJoint.Configuracion>
	{
		[Serializable]
		public sealed class Configuracion : JointConfiguracion
		{
			[SerializeField]
			private JointAnglesAdmin.Configuracion m_JointAnglesAdmin = new Configs.JointAnglesAdminConfig();

			[SerializeField]
			private JointAxisAdmin.Configuracion m_JointAxisAdmin = new Configs.JointAxisConfig();

			[SerializeField]
			private JointBodyAdmin.Configuracion m_JointBodyAdmin;

			[SerializeField]
			private JointDistancesAdmin.Configuracion m_JointDistancesAdmin = new Configs.JointDistancesConfig();

			[SerializeField]
			private JointDrivesAdminV2.Configuracion m_JointDrivesAdminV2 = new Configs.JointDriveConfig();

			[SerializeField]
			private JointMotionsAdmin.Configuracion m_JointMotionsAdmin = new Configs.JointMotionsConfig();

			[SerializeField]
			private JointEmulatedContraintsV2.Configuracion m_JointEmulatedContraintsV2;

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
			}

			public class JointAxisConfig : JointAxisAdmin.Configuracion
			{
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
				public JointDistancesConfig()
				{
					isInverted = false;
					targetPosition = new TargetPosition
					{
						mode = JointDistancesAdmin.TargetPositionMode.freeTrack,
						freeTrackOptions = new TargetPosition.FreeTargetOptions
						{
							maxDistanceMod = 1f,
							minDistanceMod = -0.3f
						}
					};
					applyConnectedAnchor = true;
					fixigOptions.fixOtherPosition = false;
					fixigOptions.fixOwnPosition = false;
					RestoreLocalSpaceAfterFix = false;
					RestoreWithRigidbodiesAfterFix = false;
					RestoreJointPositionAndRotationAfterFix = false;
					RestoreOtherBodyPositionAndRotationAfterFix = false;
				}
			}

			public class JointDriveConfig : JointDrivesAdminV2.Configuracion
			{
				public JointDriveConfig()
				{
					isInverted = false;
				}
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
				public JointMotionsConfig()
				{
					yMotion = ConfigurableJointMotion.Limited;
					zMotion = ConfigurableJointMotion.Locked;
					xMotion = ConfigurableJointMotion.Free;
					angularYMotion = ConfigurableJointMotion.Free;
					angularZMotion = ConfigurableJointMotion.Free;
					angularXMotion = ConfigurableJointMotion.Free;
				}
			}
		}

		private FemaleSkins m_FemaleSkins;

		[SerializeField]
		private BaseDeTetaSkin m_skin;

		[SerializeField]
		private BaseDeTetaSkin m_otherSkin;

		[SerializeField]
		private Configuracion m_Configuracion;

		[SerializeField]
		private Transform m_jointTransform;

		[SerializeField]
		private Transform m_targetTransform;

		private bool primerFix = true;

		public override bool forzarInstanciarPropiosAdmins => true;

		public override bool usaBodyAdmin => false;

		public override bool destruirJointOnDestroy => true;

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
				return null;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		protected override bool fixOnEnable => true;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(BaseDeTetaSkin skinOwn, BaseDeTetaSkin skinOther, Configuracion config, Rigidbody physicsBone, Rigidbody targetRigid)
		{
			m_FemaleSkins = this.GetComponentEnRoot<FemaleSkins>();
			if (m_FemaleSkins == null)
			{
				throw new ArgumentNullException("m_FemaleSkins", "m_FemaleSkins null reference.");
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
			if (skinOwn == null)
			{
				throw new ArgumentNullException("skinOwn", "skinOwn null reference.");
			}
			if (skinOther == null)
			{
				throw new ArgumentNullException("skinOther", "skinOther null reference.");
			}
			m_Configuracion = config;
			m_skin = skinOwn;
			m_otherSkin = skinOther;
			m_jointTransform = physicsBone.transform;
			m_targetTransform = targetRigid.transform;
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
			m_FemaleSkins.ignoreCollisionBetweenBreast = true;
			m_FemaleSkins.ReIgnoreSkinSelfCollisions();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_FemaleSkins != null && !quitting)
			{
				m_FemaleSkins.ignoreCollisionBetweenBreast = false;
				m_FemaleSkins.ReIgnoreSkinSelfCollisions();
			}
		}

		private void char_loadingApareienciaFisica(ICharacter obj)
		{
			if (!base.isStared)
			{
				ManualStart();
			}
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
				m_otherSkin.FixTetas();
				m_skin.FixTetas();
			}
		}

		public void SelfFixAdmins()
		{
			base.FixAdmins();
		}
	}
}
