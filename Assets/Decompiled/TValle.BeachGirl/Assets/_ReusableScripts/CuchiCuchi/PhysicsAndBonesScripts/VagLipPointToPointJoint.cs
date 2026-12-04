using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(Rigidbody))]
	public class VagLipPointToPointJoint : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Configuraciones
		{
			public JointDrivesAdminV2.Configuracion jointDrivesAdmin = new JointDrivesAdminV2.Configuracion
			{
				xDrive = new JointDriveConfiguration(4000f, 0f),
				yDrive = new JointDriveConfiguration(4000f, 0f),
				zDrive = new JointDriveConfiguration(15000f, 0f)
			};
		}

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.fixedUpdate2;

		[SerializeField]
		private ModificadorDeDriversDeJoint m_suavizadorPropioDePoint;

		private JointDrivesAdminV2 m_JointDrivesAdmin;

		private ConfigurableJoint m_joint;

		private ScaleChangedBroadcaster m_ScaleChangedBroadcaster;

		public Configuraciones configuraciones = new Configuraciones();

		public ModificadorDeDriversDeJoint suavizadorPropioDePoint => m_suavizadorPropioDePoint;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_joint = this.GetComponentNotNull<ConfigurableJoint>();
			InitJointDrivesAdmin();
		}

		public void SetConnectedBody(Rigidbody other, int index, ModificadorDeDriversDeJoint modDeSide = null)
		{
			if (m_joint == null)
			{
				throw new ArgumentNullException("m_joint", "m_joint null reference.");
			}
			m_joint.connectedBody = other;
			if (modDeSide != null)
			{
				m_JointDrivesAdmin.suavisable.TryAddModificador(modDeSide);
			}
			m_suavizadorPropioDePoint = m_JointDrivesAdmin.suavisable.AddModificador("mod_" + base.name);
			float x = Mathf.InverseLerp(0f, 6f, index);
			x = x.OutPow(2f);
			x = Mathf.Lerp(0.5f, 1f, x);
			m_suavizadorPropioDePoint.SetAllToNotAngular(x, 1f, silence: true);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_joint.connectedBody == null)
			{
				throw new ArgumentNullException("m_joint.connectedBody", "m_joint.connectedBody null reference.");
			}
			if (configuraciones == null)
			{
				configuraciones = new Configuraciones();
			}
			LoadDefaultJointConfig();
			StartJointDrivesAdmin();
			UpdateFixers();
			LoadBroadcasters();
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
			m_ScaleChangedBroadcaster.updateEvent = m_UpdateEvent;
			m_ScaleChangedBroadcaster.ScaleChanged += ScaleChanged;
		}

		public void UpdateFixers()
		{
			m_JointDrivesAdmin.FixDrivers();
		}

		private void ScaleChanged(object target)
		{
			UpdateFixers();
		}

		private void InitJointDrivesAdmin()
		{
			m_JointDrivesAdmin = this.GetComponentNotNull<JointDrivesAdminV2>();
			m_JointDrivesAdmin.customUpdatedConfig.manualStart = true;
		}

		private void StartJointDrivesAdmin()
		{
			m_JointDrivesAdmin.configuracion = configuraciones.jointDrivesAdmin;
			m_JointDrivesAdmin.ManualStart();
		}
	}
}
