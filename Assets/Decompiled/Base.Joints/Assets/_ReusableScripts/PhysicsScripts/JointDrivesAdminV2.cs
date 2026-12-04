using System;
using Assets._ReusableScripts.PhysicsScripts.JointAdmins;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointDrivesAdminV2 : BaseJointAdminNoUpdateEvent<JointDrivesAdminV2.Configuracion>, IJointSuavisableV2, IFixableSuavisableJointAdmin, IFixableJointAdmin
	{
		[Serializable]
		public class Configuracion : BaseConfig
		{
			[Tooltip("joint invertidos son los que el own rigidbody es kinematico o semi statico")]
			public bool isInverted = true;

			public JointDriveConfiguration xDrive = new JointDriveConfiguration();

			public JointDriveConfiguration yDrive = new JointDriveConfiguration();

			public JointDriveConfiguration zDrive = new JointDriveConfiguration();

			public JointDriveConfiguration xAngularDrive = new JointDriveConfiguration();

			public JointDriveConfiguration yzAngularDrive = new JointDriveConfiguration();

			public float breakForce = float.PositiveInfinity;

			public override object Clone()
			{
				Configuracion obj = (Configuracion)base.Clone();
				obj.xDrive = xDrive.CopiaClonada();
				obj.yDrive = yDrive.CopiaClonada();
				obj.zDrive = zDrive.CopiaClonada();
				obj.xAngularDrive = xAngularDrive.CopiaClonada();
				obj.yzAngularDrive = yzAngularDrive.CopiaClonada();
				return obj;
			}
		}

		[Tooltip("se multiplica al recalcular los drivers")]
		[Range(0.01f, 100f)]
		public float modificador = 1f;

		public float addedMass;

		[SerializeField]
		private DriversDeJointModificable m_DriversDeJointModificable;

		private bool m_isInverted;

		public Rigidbody targetRigidbody
		{
			get
			{
				try
				{
					if (m_isInverted)
					{
						return base.joint.connectedBody;
					}
					return base.thisRigidbody;
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		public DriversDeJointModificable suavisable => m_DriversDeJointModificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DriversDeJointModificable = new DriversDeJointModificable(this);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		void IFixableSuavisableJointAdmin.FixSuavizacion()
		{
			if (!base.isDestroyed)
			{
				Fix();
			}
		}

		protected override void OnFix()
		{
			FixDrivers();
		}

		public void FixDrivers(float mass)
		{
			m_isInverted = base.configuracion.isInverted;
			ModificadorDeDriversDeJoint.Data valor = ModificadorDeDriversDeJoint.Data.TodoAValor(modificador);
			if (m_DriversDeJointModificable.Count > 0)
			{
				m_DriversDeJointModificable.ModificarValor(ref valor);
			}
			base.joint.angularXDrive = base.configuracion.xAngularDrive.ObtenerDrive(mass, valor.xAngularS, valor.xAngularD, addedMass);
			base.joint.angularYZDrive = base.configuracion.yzAngularDrive.ObtenerDrive(mass, valor.YZAngularS, valor.yZAngularD, addedMass);
			base.joint.xDrive = base.configuracion.xDrive.ObtenerDrive(mass, valor.xS, valor.xD, addedMass);
			base.joint.yDrive = base.configuracion.yDrive.ObtenerDrive(mass, valor.yS, valor.yD, addedMass);
			base.joint.zDrive = base.configuracion.zDrive.ObtenerDrive(mass, valor.zS, valor.zD, addedMass);
			if (float.IsInfinity(base.configuracion.breakForce))
			{
				base.joint.breakForce = float.PositiveInfinity;
			}
			else
			{
				base.joint.breakForce = base.configuracion.breakForce * mass;
			}
		}

		public void FixDrivers()
		{
			m_isInverted = base.configuracion.isInverted;
			Rigidbody rigidbody = targetRigidbody;
			FixDrivers(rigidbody.mass + addedMass);
		}
	}
}
