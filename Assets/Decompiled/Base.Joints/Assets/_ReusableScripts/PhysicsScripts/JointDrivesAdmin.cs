using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointDrivesAdmin : BaseJointAdminNoUpdateEvent<JointDrivesAdmin.Configuracion>, IJointSuavisable
	{
		[Serializable]
		public class Configuracion : BaseConfig
		{
			[Tooltip("joint invertidos son los que el own rigidbody es kinematico o semi statico")]
			public bool isInverted;

			public float xSpring;

			public float xDamper;

			public float ySpring;

			public float yDamper;

			public float zSpring;

			public float zDamper;

			public float xAngularSpring;

			public float xAngularDamper;

			public float YZAngularSpring;

			public float YZAngularDamper;
		}

		[Serializable]
		public class Modificador
		{
			private float m_x = 1f;

			private float m_y = 1f;

			private float m_z = 1f;

			private float m_xAngular = 1f;

			private float m_YZAngular = 1f;

			public JointDrivesAdmin owner { get; private set; }

			public float x
			{
				get
				{
					return m_x;
				}
				set
				{
					m_x = value;
					owner.Fix();
				}
			}

			public float y
			{
				get
				{
					return m_y;
				}
				set
				{
					m_y = value;
					owner.Fix();
				}
			}

			public float z
			{
				get
				{
					return m_z;
				}
				set
				{
					m_z = value;
					owner.Fix();
				}
			}

			public float xAngular
			{
				get
				{
					return m_xAngular;
				}
				set
				{
					m_xAngular = value;
					owner.Fix();
				}
			}

			public float YZAngular
			{
				get
				{
					return m_YZAngular;
				}
				set
				{
					m_YZAngular = value;
					owner.Fix();
				}
			}

			public Modificador(JointDrivesAdmin owner)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner", "owner null reference.");
				}
				this.owner = owner;
			}

			public void SetAllTo(float value)
			{
				m_x = value;
				m_y = value;
				m_z = value;
				m_xAngular = value;
				m_YZAngular = value;
				owner.Fix();
			}
		}

		[Tooltip("se multiplica al recalcular los drivers")]
		[Range(0.01f, 100f)]
		public float modificador = 1f;

		private Dictionary<(EntityId Entity, int Id), Modificador> m_modificadores = new Dictionary<(EntityId, int), Modificador>();

		private bool m_isInverted;

		public Rigidbody targetRigidbody
		{
			get
			{
				if (m_isInverted)
				{
					return base.joint.connectedBody;
				}
				return base.thisRigidbody;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		public Modificador AñadirModificador(string id)
		{
			return AñadirModificador(id.GetHashCode());
		}

		public Modificador AñadirModificador(int id)
		{
			return AñadirModificador((EntityId.None, id));
		}

		public Modificador AñadirModificador(EntityId Id)
		{
			return AñadirModificador((Id, 0));
		}

		private Modificador AñadirModificador((EntityId Entity, int Id) Key)
		{
			try
			{
				Modificador modificador = new Modificador(this);
				m_modificadores.Add(Key, modificador);
				Fix();
				return modificador;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Exepcion: " + ex.Message);
				throw ex;
			}
		}

		public void RemoverModificador(int id)
		{
			m_modificadores.Remove((EntityId.None, id));
			Fix();
		}

		public Modificador ObtenerModificador(int id)
		{
			return m_modificadores[(EntityId.None, id)];
		}

		protected override void OnFix()
		{
			FixDrivers();
		}

		public void FixDrivers(float mass)
		{
			m_isInverted = base.configuracion.isInverted;
			float num = mass * base.configuracion.xAngularSpring * modificador;
			float num2 = mass * base.configuracion.xAngularDamper * modificador;
			float num3 = mass * base.configuracion.YZAngularSpring * modificador;
			float num4 = mass * base.configuracion.YZAngularDamper * modificador;
			float num5 = mass * base.configuracion.xSpring * modificador;
			float num6 = mass * base.configuracion.xDamper * modificador;
			float num7 = mass * base.configuracion.ySpring * modificador;
			float num8 = mass * base.configuracion.yDamper * modificador;
			float num9 = mass * base.configuracion.zSpring * modificador;
			float num10 = mass * base.configuracion.zDamper * modificador;
			foreach (Modificador value in m_modificadores.Values)
			{
				num *= value.xAngular;
				num2 *= value.xAngular;
				num3 *= value.YZAngular;
				num4 *= value.YZAngular;
				num5 *= value.x;
				num6 *= value.x;
				num7 *= value.y;
				num8 *= value.y;
				num9 *= value.z;
				num10 *= value.z;
			}
			base.joint.angularXDrive = GetDrive(num, num2);
			base.joint.angularYZDrive = GetDrive(num3, num4);
			base.joint.xDrive = GetDrive(num5, num6);
			base.joint.yDrive = GetDrive(num7, num8);
			base.joint.zDrive = GetDrive(num9, num10);
		}

		public void FixDrivers()
		{
			if (base.isActiveAndEnabled)
			{
				m_isInverted = base.configuracion.isInverted;
				Rigidbody rigidbody = targetRigidbody;
				FixDrivers(rigidbody.mass);
			}
		}

		private static JointDrive GetDrive(float spring, float damper = 0f)
		{
			return new JointDrive
			{
				maximumForce = 3.402823E+38f,
				positionDamper = damper,
				positionSpring = spring
			};
		}
	}
}
