using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(VagHole))]
	public class VagHoleJoint : CustomUpdatedMonobehaviourBase
	{
		public delegate void UpdateEventHandler(VagHoleJoint sender, UpdatingArg args);

		[Serializable]
		public class Configuracion
		{
			public Vector3 movementAxis = Vector3.up;

			public float density = 10f;

			public JointDriveConfiguration jointDriveConfig = new JointDriveConfiguration(2200f, 200f);

			public Vector3 vagRootProyectionNormal = Vector3.forward;

			public float reserveMod = 1.5f;

			public float overDistanceMod = 1f;

			public float effectiveMaxDistance = 0.85f;
		}

		public class UpdatingArg
		{
			public float distanciaGlobalAgregada;
		}

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent1 = GlobalUpdater.UpdateType.fixedUpdate2;

		public Configuracion configuracion = new Configuracion();

		private ConfigurableJoint m_ConfigurableJoint;

		private Rigidbody m_Rigidbody;

		private VagHole m_vagHole;

		private JointDrivesAdminV2 m_JointDrivesAdmin;

		private JointConnectorAnchorAdmin m_JointConnectorAnchorAdmin;

		private UpdatingArg m_UpdatingArg = new UpdatingArg();

		private Vector3 m_posicionlocalInicial;

		[SerializeField]
		private Vector3 m_RelativeProyectedInicialBackHole;

		[SerializeField]
		private Vector3 m_RelativeProyectedInicialBackLabia;

		[SerializeField]
		private Vector3 m_RelativeProyectedInicialClit;

		[SerializeField]
		private Vector3 m_RelativeProyectedInicialHole;

		[SerializeField]
		[ReadOnlyUI]
		private float m_maxDistance;

		[SerializeField]
		[ReadOnlyUI]
		private float m_cDistance;

		[SerializeField]
		[ReadOnlyUI]
		private float m_cOverDistance;

		[SerializeField]
		[ReadOnlyUI]
		private float m_cFinalDistance;

		public new GlobalUpdater.UpdateType updateEvent1
		{
			get
			{
				return m_UpdateEvent1;
			}
			set
			{
				m_UpdateEvent1 = value;
			}
		}

		public sealed override int updateEvent1Index => (int)m_UpdateEvent1;

		public Vector3 posicionGlobalInicial => m_vagHole.vagRoot.TransformPoint(m_posicionlocalInicial);

		public event UpdateEventHandler updating;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Rigidbody = this.GetComponentNotNull<Rigidbody>();
			m_vagHole = GetComponent<VagHole>();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_posicionlocalInicial = m_vagHole.vagRoot.InverseTransformPoint(base.transform.position);
			SetInitialRelativesToRoot();
			UpdateMass();
			LoadDefConfig();
			UpdateMaxDistance();
			m_vagHole.scaleChangedBroadcaster.ScaleChanged += ScaleChangedBroadcaster_ScaleChanged;
			m_JointConnectorAnchorAdmin = this.GetComponentNotNull<JointConnectorAnchorAdmin>();
			m_JointConnectorAnchorAdmin.customUpdatedConfig.manualStart = true;
			m_JointDrivesAdmin = this.GetComponentNotNull<JointDrivesAdminV2>();
			m_JointDrivesAdmin.customUpdatedConfig.manualStart = true;
			m_JointConnectorAnchorAdmin.ManualStart();
			m_JointConnectorAnchorAdmin.Fix();
			m_JointDrivesAdmin.configuracion = new JointDrivesAdminV2.Configuracion
			{
				yDrive = configuracion.jointDriveConfig
			};
			m_JointDrivesAdmin.ManualStart();
			m_JointDrivesAdmin.FixDrivers();
			if (this.GetComponentEnRoot<AnusHole>() != null)
			{
				this.GetComponentNotNull<VagHoleJointAnusStateMover>();
			}
		}

		private void SetInitialRelativesToRoot()
		{
			Transform vagRoot = m_vagHole.vagRoot;
			Vector3 planeNormal = vagRoot.transform.TransformDirection(configuracion.vagRootProyectionNormal);
			Vector3 position = Math3d.ProjectPointOnPlane(planeNormal, vagRoot.position, m_vagHole._6.otherBody.transform.position);
			Vector3 position2 = Math3d.ProjectPointOnPlane(planeNormal, vagRoot.position, m_vagHole.backLabiaPointIn.position);
			m_RelativeProyectedInicialBackHole = vagRoot.InverseTransformPoint(position);
			m_RelativeProyectedInicialBackLabia = vagRoot.InverseTransformPoint(position2);
			Vector3 position3 = Math3d.ProjectPointOnPlane(planeNormal, vagRoot.position, m_vagHole.clitBaseTransform.position);
			Vector3 position4 = Math3d.ProjectPointOnPlane(planeNormal, vagRoot.position, base.transform.position);
			m_RelativeProyectedInicialClit = vagRoot.InverseTransformPoint(position3);
			m_RelativeProyectedInicialHole = vagRoot.InverseTransformPoint(position4);
		}

		private float GetWorldDistanceBetRealtivePoints()
		{
			Transform vagRoot = m_vagHole.vagRoot;
			return configuracion.reserveMod * Vector3.Distance(vagRoot.TransformPoint(m_RelativeProyectedInicialBackHole), vagRoot.TransformPoint(m_RelativeProyectedInicialBackLabia));
		}

		private void ScaleChangedBroadcaster_ScaleChanged(object target)
		{
			UpdateMass();
			UpdateMaxDistance();
			m_JointConnectorAnchorAdmin.Fix();
			m_JointDrivesAdmin.FixDrivers();
		}

		private void UpdateMass()
		{
			m_Rigidbody.mass = configuracion.density * JointOtherbodyAdmin.GetVol(base.transform.lossyScale);
		}

		private void UpdateMaxDistance()
		{
			Transform vagRoot = m_vagHole.vagRoot;
			Vector3 a = vagRoot.TransformPoint(m_RelativeProyectedInicialClit);
			Vector3 b = vagRoot.TransformPoint(m_RelativeProyectedInicialHole);
			m_maxDistance = Vector3.Distance(a, b) * configuracion.effectiveMaxDistance;
			m_ConfigurableJoint.linearLimit = new SoftJointLimit
			{
				limit = m_maxDistance * 0.5f,
				contactDistance = m_maxDistance * 0.25f
			};
		}

		private void LoadDefConfig()
		{
			m_Rigidbody.useGravity = false;
			Rigidbody componentNotNull = m_vagHole.vagRoot.GetComponentNotNull<Rigidbody>();
			componentNotNull.isKinematic = true;
			m_ConfigurableJoint = this.GetComponentNotNull<ConfigurableJoint>();
			m_ConfigurableJoint.connectedBody = componentNotNull;
			m_ConfigurableJoint.xMotion = ConfigurableJointMotion.Locked;
			m_ConfigurableJoint.yMotion = ConfigurableJointMotion.Limited;
			m_ConfigurableJoint.zMotion = ConfigurableJointMotion.Locked;
			m_ConfigurableJoint.angularXMotion = ConfigurableJointMotion.Locked;
			m_ConfigurableJoint.angularYMotion = ConfigurableJointMotion.Locked;
			m_ConfigurableJoint.angularZMotion = ConfigurableJointMotion.Locked;
			m_ConfigurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
			m_ConfigurableJoint.projectionDistance = 0.001f;
			m_ConfigurableJoint.breakForce = float.PositiveInfinity;
			m_ConfigurableJoint.breakTorque = float.PositiveInfinity;
		}

		public sealed override void OnUpdateEvent1()
		{
			m_cDistance = 0f;
			m_cFinalDistance = 0f;
			m_cOverDistance = 0f;
			m_UpdatingArg.distanciaGlobalAgregada = 0f;
			if (this.updating != null)
			{
				this.updating(this, m_UpdatingArg);
			}
			if (m_vagHole.estadoDePuntos.actualLocal.maxLimpiaLocalHole <= 0f && m_UpdatingArg.distanciaGlobalAgregada <= 0f)
			{
				m_ConfigurableJoint.targetPosition = Vector3.zero;
				return;
			}
			float worldDistanceBetRealtivePoints = GetWorldDistanceBetRealtivePoints();
			float maxValue = m_vagHole.estadoDePuntos.globalActual.maxValue;
			if (maxValue * 0.5f <= worldDistanceBetRealtivePoints && m_UpdatingArg.distanciaGlobalAgregada <= 0f)
			{
				m_ConfigurableJoint.targetPosition = Vector3.zero;
				return;
			}
			m_cDistance = maxValue;
			m_cOverDistance = ((m_cDistance > m_maxDistance) ? (m_cDistance - m_maxDistance) : 0f);
			m_cFinalDistance = m_UpdatingArg.distanciaGlobalAgregada + Mathf.Clamp(m_cDistance * 0.5f - worldDistanceBetRealtivePoints, 0f, float.MaxValue) - m_cOverDistance * 0.5f * configuracion.overDistanceMod;
			m_ConfigurableJoint.targetPosition = configuracion.movementAxis.normalized * m_cFinalDistance;
		}
	}
}
