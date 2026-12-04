using System;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting
{
	[RequireComponent(typeof(IToColliderSurfaceCastPositionGetter))]
	[RequireComponent(typeof(IToColliderSurfaceCastDirectionGetter))]
	[RequireComponent(typeof(IToColliderSurfaceCastDistanceGetter))]
	[RequireComponent(typeof(IToColliderSurfaceFinalPositionRotationGetter))]
	[RequireComponent(typeof(IToColliderSurfaceFinalPositionRotationSetter))]
	public sealed class ToColliderSurface : CustomUpdatedMonobehaviourBase
	{
		public bool debugDraw;

		public GlobalUpdater.UpdateType updaterEvent;

		public LayerMask layers;

		public float coolDownTime = 0.33f;

		private IToColliderSurfaceCastPositionGetter m_positionCastGetter;

		private IToColliderSurfaceCastDirectionGetter m_directionCastGetter;

		private IToColliderSurfaceCastDistanceGetter m_distanceCastGetter;

		private IToColliderSurfaceFinalPositionRotationGetter m_positionAndRotationGetter;

		private IToColliderSurfaceFinalPositionRotationSetter m_positionAndRotationSetter;

		private CoolDown m_CoolDown = new CoolDown();

		public override int updateEvent1Index => (int)updaterEvent;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_positionCastGetter = GetComponent<IToColliderSurfaceCastPositionGetter>();
			m_directionCastGetter = GetComponent<IToColliderSurfaceCastDirectionGetter>();
			m_distanceCastGetter = GetComponent<IToColliderSurfaceCastDistanceGetter>();
			m_positionAndRotationGetter = GetComponent<IToColliderSurfaceFinalPositionRotationGetter>();
			m_positionAndRotationSetter = GetComponent<IToColliderSurfaceFinalPositionRotationSetter>();
			if (m_directionCastGetter == null)
			{
				throw new ArgumentNullException("m_directionGetter", "m_directionGetter null reference.");
			}
			if (m_positionCastGetter == null)
			{
				throw new ArgumentNullException("m_positionGetter", "m_positionGetter null reference.");
			}
			if (m_positionAndRotationSetter == null)
			{
				throw new ArgumentNullException("m_positionAndRotationSetter", "m_positionAndRotationSetter null reference.");
			}
			if (m_positionAndRotationGetter == null)
			{
				throw new ArgumentNullException("m_positionAndRotationGetter", "m_positionAndRotationGetter null reference.");
			}
			if (m_distanceCastGetter == null)
			{
				throw new ArgumentNullException("m_distanceCastGetter", "m_distanceCastGetter null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_positionCastGetter.TCSInicializar();
			m_directionCastGetter.TCSInicializar();
			m_distanceCastGetter.TCSInicializar();
			m_positionAndRotationGetter.TCSInicializar();
			m_positionAndRotationSetter.TCSInicializar();
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			try
			{
				if (m_CoolDown.isOn)
				{
					return;
				}
				try
				{
					Vector3 vector = m_positionCastGetter.ObtenerCastPosition();
					Vector3 normalized = m_directionCastGetter.ObtenerCastDirection(vector).normalized;
					float negativeCastDirectionOffset;
					float num = m_distanceCastGetter.ObtenerCastDistance(vector, normalized, out negativeCastDirectionOffset);
					if (negativeCastDirectionOffset != 0f)
					{
						vector += -normalized * negativeCastDirectionOffset;
					}
					Vector3 position;
					Quaternion rotation;
					if (!Physics.Raycast(vector, normalized, out var hitInfo, num, layers, QueryTriggerInteraction.Ignore) || !(hitInfo.distance > 0f))
					{
						m_positionAndRotationGetter.ObtenerOnFail(out position, out rotation, vector, normalized, num);
					}
					else
					{
						m_positionAndRotationGetter.Obtener(out position, out rotation, hitInfo, vector, normalized, num);
					}
					if (debugDraw)
					{
					}
					m_positionAndRotationSetter.Registrar(position, rotation);
				}
				finally
				{
					m_CoolDown.ApplyNext(coolDownTime);
				}
			}
			finally
			{
				m_positionAndRotationSetter.Actualizar();
			}
		}
	}
}
