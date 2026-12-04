using System;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public sealed class GenericReconfigurableJoint : RecalculableJoint<GenericReconfigurableJoint.Configuracion>
	{
		[Serializable]
		public sealed class Configuracion : JointConfiguracion
		{
			[SerializeField]
			private JointAnglesAdmin.Configuracion m_JointAnglesAdmin = new GenericConfigs.JointAnglesAdminConfig();

			[SerializeField]
			private JointAxisAdmin.Configuracion m_JointAxisAdmin = new GenericConfigs.JointAxisConfig();

			[SerializeField]
			private JointBodyAdmin.Configuracion m_JointBodyAdmin = new GenericConfigs.JointBodyConfig();

			[SerializeField]
			private JointDistancesAdmin.Configuracion m_JointDistancesAdmin = new GenericConfigs.JointDistancesConfig();

			[SerializeField]
			private JointDrivesAdminV2.Configuracion m_JointDrivesAdminV2 = new GenericConfigs.JointDriveConfig();

			[SerializeField]
			private JointMotionsAdmin.Configuracion m_JointMotionsAdmin = new GenericConfigs.JointMotionsConfig();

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

		public static class GenericConfigs
		{
			public class JointAnglesAdminConfig : JointAnglesAdmin.Configuracion
			{
			}

			public class JointAxisConfig : JointAxisAdmin.Configuracion
			{
			}

			public class JointBodyConfig : JointBodyAdmin.Configuracion
			{
			}

			public class JointDistancesConfig : JointDistancesAdmin.Configuracion
			{
			}

			public class JointDriveConfig : JointDrivesAdminV2.Configuracion
			{
			}

			public class JointMotionsConfig : JointMotionsAdmin.Configuracion
			{
			}
		}

		[SerializeField]
		[ReadOnlyUI]
		private Configuracion m_configuracion = new Configuracion();

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_jointTransform;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_targetTransform;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_scalerBone;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_useScaleChangedBroadcaster = true;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_jointIsInverted = true;

		public override Configuracion configuracion
		{
			get
			{
				return m_configuracion;
			}
			set
			{
				m_configuracion = value;
				FixAdmins();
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
				throw new NotImplementedException();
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
				throw new NotImplementedException();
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
				throw new NotImplementedException();
			}
		}

		public override bool useScaleChangedBroadcaster => m_useScaleChangedBroadcaster;

		public override bool jointIsInverted => m_jointIsInverted;

		protected override bool fixOnEnable => true;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
		}

		public void Init(Transform jointTransform, Transform targetTransform, Transform scalerBone, bool useScaleChangedBroadcaster = true, bool jointIsInverted = true)
		{
			if (scalerBone == null)
			{
				throw new ArgumentNullException("scalerBone", "scalerBone null reference.");
			}
			m_scalerBone = scalerBone;
			Init(jointTransform, targetTransform, useScaleChangedBroadcaster, jointIsInverted);
		}

		public void Init(Transform jointTransform, Transform targetTransform, Configuracion configuracion, Transform scalerBone, bool useScaleChangedBroadcaster = true, bool jointIsInverted = true)
		{
			if (scalerBone == null)
			{
				throw new ArgumentNullException("scalerBone", "scalerBone null reference.");
			}
			m_scalerBone = scalerBone;
			Init(jointTransform, targetTransform, configuracion, useScaleChangedBroadcaster, jointIsInverted);
		}

		public void Init(Transform jointTransform, Transform targetTransform, Configuracion configuracion, bool useScaleChangedBroadcaster = true, bool jointIsInverted = true)
		{
			if (configuracion == null)
			{
				throw new ArgumentNullException("configuracion", "configuracion null reference.");
			}
			m_configuracion = configuracion;
			Init(jointTransform, targetTransform, useScaleChangedBroadcaster, jointIsInverted);
		}

		public void Init(Transform jointTransform, Transform targetTransform, bool useScaleChangedBroadcaster = true, bool jointIsInverted = true)
		{
			if (jointTransform == null)
			{
				throw new ArgumentNullException("jointTransform", "jointTransform null reference.");
			}
			if (targetTransform == null)
			{
				throw new ArgumentNullException("targetTransform", "targetTransform null reference.");
			}
			m_jointTransform = jointTransform;
			m_targetTransform = targetTransform;
			m_useScaleChangedBroadcaster = useScaleChangedBroadcaster;
			m_jointIsInverted = jointIsInverted;
			Initialize();
		}
	}
}
