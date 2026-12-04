using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class LimitarPolaridadDeAxis : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Configuracion
		{
			public AxisPolarizado axisPolarizado;

			public float toleranceMod;

			public Configuracion()
			{
			}

			public Configuracion(AxisPolarizado axisPolarizado)
			{
				this.axisPolarizado = axisPolarizado;
			}

			public Configuracion(AxisPolarizado axisPolarizado, float toleranceMod)
			{
				this.axisPolarizado = axisPolarizado;
				this.toleranceMod = toleranceMod;
			}

			public Configuracion Copia()
			{
				return (Configuracion)MemberwiseClone();
			}
		}

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.yieldFixedUpdate1;

		private ConfigurableJoint m_joint;

		public Configuracion configuracion = new Configuracion();

		private Vector3 m_initialRelativePosition;

		private float m_initialRelativePositionMag;

		public Predicate<LimitarPolaridadDeAxis> estaLimitando;

		[SerializeField]
		private bool m_limitando;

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

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_joint = GetComponent<ConfigurableJoint>();
			if (m_joint == null)
			{
				throw new ArgumentNullException("m_joint", "m_joint null reference.");
			}
			ReInit();
		}

		public void ReInit()
		{
			m_initialRelativePosition = m_joint.transform.InverseTransformPoint(m_joint.connectedBody.transform.position);
			m_initialRelativePositionMag = m_initialRelativePosition.magnitude;
		}

		public override void OnUpdateEvent1()
		{
			m_limitando = estaLimitando?.Invoke(this) ?? true;
			if (m_limitando)
			{
				Vector3 vector = m_joint.transform.InverseTransformPoint(m_joint.connectedBody.transform.position);
				Vector3 vector2 = ObtenerAxis();
				Vector3 vector3 = ObtenerInitialRelativePosition(vector2);
				Vector3 vector4 = vector - vector3;
				if (!(vector4 == Vector3.zero) && !(vector4.sqrMagnitude < 1E-08f) && Vector3.Dot(vector2, vector4) > 0f)
				{
					Vector3 position = Math3d.ProjectPointOnPlane(vector2, vector3, vector);
					m_joint.connectedBody.transform.position = m_joint.transform.TransformPoint(position);
				}
			}
		}

		private Vector3 ObtenerInitialRelativePosition(Vector3 axis)
		{
			if (configuracion.toleranceMod == 0f || m_initialRelativePositionMag == 0f)
			{
				return m_initialRelativePosition;
			}
			return m_initialRelativePosition + axis * (m_initialRelativePositionMag * configuracion.toleranceMod);
		}

		private Vector3 ObtenerAxis()
		{
			return configuracion.axisPolarizado switch
			{
				AxisPolarizado.xPositive => m_joint.axis, 
				AxisPolarizado.yPositive => m_joint.secondaryAxis, 
				AxisPolarizado.zPositive => Vector3.Cross(m_joint.axis, m_joint.secondaryAxis).normalized, 
				AxisPolarizado.xNegative => -m_joint.axis, 
				AxisPolarizado.yNegative => -m_joint.secondaryAxis, 
				AxisPolarizado.zNegative => -Vector3.Cross(m_joint.axis, m_joint.secondaryAxis).normalized, 
				_ => throw new ArgumentOutOfRangeException(configuracion.axisPolarizado.ToString()), 
			};
		}
	}
}
