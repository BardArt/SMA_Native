using System;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public class LabioToLabioJoint : CustomMonobehaviour
	{
		[Serializable]
		public class Configuraciones
		{
			public JointDrivesAdminV2.Configuracion jointDrivesAdmin = new JointDrivesAdminV2.Configuracion
			{
				isInverted = true,
				xDrive = new JointDriveConfiguration(1500f)
				{
					addingSpringToDamperPercent = 1f
				},
				yDrive = new JointDriveConfiguration(1500f)
				{
					addingSpringToDamperPercent = 1f
				},
				zDrive = new JointDriveConfiguration(1500f)
				{
					addingSpringToDamperPercent = 1f
				}
			};

			public JointAxisAdmin.Configuracion jointAxisAdmin = new JointAxisAdmin.Configuracion
			{
				localUpAxis = Vector3.forward
			};

			public JointDistancesAdmin.Configuracion jointDistancesAdmin = new JointDistancesAdmin.Configuracion
			{
				isInverted = true,
				targetPosition = new JointDistancesAdmin.Configuracion.TargetPosition
				{
					mode = JointDistancesAdmin.TargetPositionMode.freeTrack,
					freeTrackOptions = new JointDistancesAdmin.Configuracion.TargetPosition.FreeTargetOptions
					{
						minDistanceMod = 0.05f,
						maxDistanceMod = 5f
					}
				},
				fixigOptions = new JointDistancesAdmin.Configuracion.FixigOptions
				{
					fixOtherPosition = true,
					fixOwnPosition = true
				},
				RestoreJointPositionAndRotationAfterFix = true,
				RestoreOtherBodyPositionAndRotationAfterFix = true,
				RestoreLocalSpaceAfterFix = true
			};
		}

		[SerializeField]
		private ModificadorDeDriversDeJoint m_suavizadorPropioDePoint;

		private JointDrivesAdminV2 m_JointDrivesAdmin;

		private JointAxisAdmin m_JointAxisAdmin;

		private JointDistancesAdmin m_JointDistancesAdmin;

		private ConfigurableJoint m_joint;

		public Configuraciones configuraciones = new Configuraciones();

		[SerializeField]
		[ReadOnlyUI]
		private LabioPoint m_target;

		[SerializeField]
		[ReadOnlyUI]
		private LabioPoint m_self;

		public ModificadorDeDriversDeJoint suavizadorPropioDePoint => m_suavizadorPropioDePoint;

		public ConfigurableJoint joint => m_joint;

		public Transform jointTransform => base.transform;

		public LabioPoint target => m_target;

		public LabioPoint self => m_self;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_joint = base.gameObject.AddComponent<ConfigurableJoint>();
		}

		public void SetConnectedBody(LabioPoint other, LabioPoint Self, int index, ModificadorDeDriversDeJoint modDeSide = null)
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			if (other == null)
			{
				throw new ArgumentNullException("other", "other null reference.");
			}
			if (Self == null)
			{
				throw new ArgumentNullException("Self", "Self null reference.");
			}
			m_target = other;
			m_self = Self;
			InitJointAdmins();
			if (modDeSide != null)
			{
				m_JointDrivesAdmin.suavisable.TryAddModificador(modDeSide);
			}
			m_suavizadorPropioDePoint = m_JointDrivesAdmin.suavisable.AddModificador("mod_" + base.name);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_joint.connectedBody = m_target.targetBodyTransform.GetComponent<Rigidbody>();
			if (m_joint.connectedBody == null)
			{
				throw new ArgumentNullException("m_joint.connectedBody", "m_joint.connectedBody null reference.");
			}
			if (m_joint.connectedBody == null)
			{
				throw new ArgumentNullException("m_joint.connectedBody", "m_joint.connectedBody null reference.");
			}
			if (configuraciones == null)
			{
				configuraciones = new Configuraciones();
			}
			LoadDefaultJointConfig();
			StartJointAdmins();
			FixAdmins();
		}

		private void LoadDefaultJointConfig()
		{
			m_joint.projectionMode = JointProjectionMode.PositionAndRotation;
			m_joint.autoConfigureConnectedAnchor = false;
			m_joint.projectionDistance = 0.001f;
			m_joint.breakForce = float.PositiveInfinity;
			m_joint.breakTorque = float.PositiveInfinity;
		}

		public void FixAdmins()
		{
			m_JointDrivesAdmin.FixDrivers();
			m_JointAxisAdmin.Fix();
			m_JointDistancesAdmin.Fix();
		}

		public void SetTarget(Vector3 customWorldPoint)
		{
			m_JointAxisAdmin.RecalculeAxisTo(customWorldPoint);
			m_JointDistancesAdmin.SetJointTargetPosition(customWorldPoint);
		}

		private void InitJointAdmins()
		{
			Transform some = base.transform.CreateChild(base.transform.name + "_To_" + m_target.name);
			m_JointDrivesAdmin = some.GetComponentNotNull<JointDrivesAdminV2>();
			m_JointDrivesAdmin.customUpdatedConfig.manualStart = true;
			m_JointDrivesAdmin.SetConfigurableJoint(m_joint);
			m_JointAxisAdmin = some.GetComponentNotNull<JointAxisAdmin>();
			m_JointAxisAdmin.customUpdatedConfig.manualStart = true;
			m_JointAxisAdmin.SetConfigurableJoint(m_joint);
			m_JointDistancesAdmin = some.GetComponentNotNull<JointDistancesAdmin>();
			m_JointDistancesAdmin.customUpdatedConfig.manualStart = true;
			m_JointDistancesAdmin.SetConfigurableJoint(m_joint);
		}

		private void StartJointAdmins()
		{
			m_JointDrivesAdmin.configuracion = configuraciones.jointDrivesAdmin;
			m_JointDrivesAdmin.ManualStart();
			m_JointAxisAdmin.configuracion = configuraciones.jointAxisAdmin;
			m_JointAxisAdmin.ManualStart();
			m_JointDistancesAdmin.configuracion = configuraciones.jointDistancesAdmin;
			m_JointDistancesAdmin.ManualStart();
		}
	}
}
