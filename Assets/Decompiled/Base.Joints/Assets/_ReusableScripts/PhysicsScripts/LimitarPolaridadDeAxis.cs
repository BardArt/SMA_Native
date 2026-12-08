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

		private Transform m_ownTransform;

		private Transform m_connectedTransform;

		private AxisPolarizado m_cachedAxisPolarizado;

		private Vector3 m_cachedAxis;

		private bool m_hasCachedAxis;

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
			m_ownTransform = m_joint.transform;
			Rigidbody cb = m_joint.connectedBody;
			m_connectedTransform = ((cb != null) ? cb.transform : null);
			m_cachedAxisPolarizado = configuracion.axisPolarizado;
			m_cachedAxis = ObtenerAxis();
			m_hasCachedAxis = true;
			m_initialRelativePosition = m_ownTransform.InverseTransformPoint(m_connectedTransform.position);
			m_initialRelativePositionMag = m_initialRelativePosition.magnitude;
		}

		public override void OnUpdateEvent1()
		{
			m_limitando = estaLimitando?.Invoke(this) ?? true;
			if (m_limitando)
			{
				if (m_ownTransform == null || m_connectedTransform == null)
				{
					m_ownTransform = m_joint.transform;
					Rigidbody cb = m_joint.connectedBody;
					if (cb == null)
					{
						return;
					}
					m_connectedTransform = cb.transform;
				}
				Vector3 vector = m_ownTransform.InverseTransformPoint(m_connectedTransform.position);
				if (!m_hasCachedAxis || m_cachedAxisPolarizado != configuracion.axisPolarizado)
				{
					m_cachedAxisPolarizado = configuracion.axisPolarizado;
					m_cachedAxis = ObtenerAxis();
					m_hasCachedAxis = true;
				}
				Vector3 vector2 = m_cachedAxis;
				Vector3 vector3 = ObtenerInitialRelativePosition(vector2);
				Vector3 vector4 = vector - vector3;
				if (!(vector4 == Vector3.zero) && !(vector4.sqrMagnitude < 1E-08f) && Vector3.Dot(vector2, vector4) > 0f)
				{
					Vector3 position = Math3d.ProjectPointOnPlane(vector2, vector3, vector);
					m_connectedTransform.position = m_ownTransform.TransformPoint(position);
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
