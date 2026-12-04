using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(Rigidbody))]
	public class GlutenJoint : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class JiggleConfig
		{
			[Serializable]
			public class Angular
			{
				public bool activeJiggleVertical = true;

				public bool activeJiggleHorizontal = true;

				public bool activeJiggleRoll = true;

				[Range(-177f, 0f)]
				public float minimoAnguloVertical = -60f;

				[Range(0f, 177f)]
				public float maximoAnguloVertical = 45f;

				[Range(3f, 177f)]
				public float minimoYMaximoAnguloHorizontal = 45f;

				[Range(3f, 177f)]
				public float minimoYMaximoAnguloRoll = 45f;

				[Tooltip("rotacion en local x axis desde joint, al aumentar la masa no es necesario cambiar este valor")]
				[Range(0f, 100f)]
				public float jiggleVertical = 8f;

				[Tooltip("rotacion en local yz axis desde joint, al aumentar la masa no es necesario cambiar este valor")]
				[Range(0f, 100f)]
				public float jiggleHorizontalAndRoll = 8f;

				[Tooltip("al aumentar la masa no es necesario cambiar este valor")]
				[Range(0f, 100f)]
				public float jiggleDamperVertical;

				[Tooltip("al aumentar la masa no es necesario cambiar este valor")]
				[Range(0f, 100f)]
				public float jiggleDamperHorizontalAndRoll;
			}

			public MaterialDensityMap.Material glutenMaterial = MaterialDensityMap.Material.fatMeat;

			[Tooltip("m3")]
			public float glutenVolumen = 0.011f;

			public Angular angular = new Angular();
		}

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.fixedUpdate1;

		private Rigidbody m_Rigidbody;

		private ConfigurableJoint m_joint;

		private JointDrivesAdmin m_drivesAdmin;

		private JointDistancesAdmin m_distancesAdmin;

		private DensityAdminByScaleV2 m_densityAdmin;

		private ScaleChangedBroadcaster m_rootScaledBroadcaster;

		private ScaleChangedBroadcaster m_scalerScaledBroadcaster;

		public JiggleConfig jiggleConfig = new JiggleConfig();

		public DensityAdminByScaleV2.References densityReferences = new DensityAdminByScaleV2.References();

		public GlobalUpdater.UpdateType updateEvent
		{
			get
			{
				return m_UpdateEvent;
			}
			set
			{
				m_UpdateEvent = value;
			}
		}

		public sealed override int updateEvent1Index => (int)m_UpdateEvent;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Rigidbody = GetComponent<Rigidbody>();
			m_joint = this.GetComponentNotNull<ConfigurableJoint>();
			reset();
			m_drivesAdmin = this.GetComponentNotNull<JointDrivesAdmin>();
			m_distancesAdmin = this.GetComponentNotNull<JointDistancesAdmin>();
			m_densityAdmin = this.GetComponentNotNull<DensityAdminByScaleV2>();
			m_drivesAdmin.customUpdatedConfig.manualStart = true;
			m_distancesAdmin.customUpdatedConfig.manualStart = true;
			m_densityAdmin.customUpdatedConfig.manualStart = true;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_densityAdmin.references = densityReferences;
			m_densityAdmin.config.userCalculedInitialVolumen = jiggleConfig.glutenVolumen;
			m_densityAdmin.config.material = jiggleConfig.glutenMaterial;
			m_drivesAdmin.ManualStart();
			m_distancesAdmin.ManualStart();
			m_densityAdmin.ManualStart();
			ApplyConfig();
			LoadBroadcasters();
		}

		private void LoadBroadcasters()
		{
			m_scalerScaledBroadcaster = base.gameObject.AddComponent<ScaleChangedBroadcaster>();
			m_scalerScaledBroadcaster.AddTarget(densityReferences.scaler, checkLocalScale: true);
			m_scalerScaledBroadcaster.updateEvent = m_UpdateEvent;
			m_scalerScaledBroadcaster.ScaleChanged += ScaleChanged;
			m_rootScaledBroadcaster = base.gameObject.AddComponent<ScaleChangedBroadcaster>();
			m_rootScaledBroadcaster.AddTarget(densityReferences.nonStrechedParent);
			m_rootScaledBroadcaster.updateEvent = m_UpdateEvent;
			m_rootScaledBroadcaster.ScaleChanged += ScaleChanged;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_scalerScaledBroadcaster != null)
			{
				m_scalerScaledBroadcaster.ScaleChanged -= ScaleChanged;
			}
			if (m_rootScaledBroadcaster != null)
			{
				m_rootScaledBroadcaster.ScaleChanged -= ScaleChanged;
			}
		}

		private void ScaleChanged(object target)
		{
			ApplyConfig();
		}

		private void reset()
		{
			m_Rigidbody = GetComponent<Rigidbody>();
			m_Rigidbody.isKinematic = true;
			m_joint.autoConfigureConnectedAnchor = false;
			m_joint.projectionMode = JointProjectionMode.PositionAndRotation;
			m_joint.breakForce = float.PositiveInfinity;
			m_joint.breakTorque = float.PositiveInfinity;
			m_joint.anchor = Vector3.zero;
		}

		public void ApplyConfig()
		{
			JiggleConfig.Angular angular = jiggleConfig.angular;
			if (angular.activeJiggleVertical)
			{
				m_joint.angularXMotion = ConfigurableJointMotion.Limited;
			}
			if (angular.activeJiggleHorizontal)
			{
				m_joint.angularYMotion = ConfigurableJointMotion.Limited;
			}
			if (angular.activeJiggleRoll)
			{
				m_joint.angularZMotion = ConfigurableJointMotion.Limited;
			}
			m_joint.lowAngularXLimit = GetLimit(angular.minimoAnguloVertical);
			m_joint.highAngularXLimit = GetLimit(angular.maximoAnguloVertical);
			m_joint.angularYLimit = GetLimit(angular.minimoYMaximoAnguloHorizontal);
			m_joint.angularZLimit = GetLimit(angular.minimoYMaximoAnguloRoll);
			m_densityAdmin.config.material = jiggleConfig.glutenMaterial;
			JointDrivesAdmin.Configuracion configuracion = m_drivesAdmin.configuracion;
			JiggleConfig.Angular angular2 = jiggleConfig.angular;
			configuracion.xAngularDamper = angular2.jiggleDamperVertical;
			configuracion.xAngularSpring = angular2.jiggleVertical;
			configuracion.YZAngularDamper = angular2.jiggleDamperHorizontalAndRoll;
			configuracion.YZAngularSpring = angular2.jiggleHorizontalAndRoll;
			m_densityAdmin.UpdateMass();
			m_drivesAdmin.FixDrivers(m_densityAdmin.currentNonStrechedMass);
			m_distancesAdmin.FixDistances();
		}

		private static SoftJointLimit GetLimit(float limit)
		{
			return new SoftJointLimit
			{
				limit = limit,
				contactDistance = Math.Abs(limit * 0.5f)
			};
		}
	}
}
