using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	[RequireComponent(typeof(LabioPointCollider))]
	public sealed class LabioPointColliderOverStretchFixer : CustomUpdatedMonobehaviourBase
	{
		private LabioPointCollider m_LabioPointCollider;

		private Boca m_boca;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.fixedUpdate1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LabioPointCollider = GetComponent<LabioPointCollider>();
			m_boca = GetComponentInParent<Boca>();
			if (m_boca == null)
			{
				throw new ArgumentNullException("m_boca", "m_boca null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			if (GlobalUpdater.instancia.currentFixedUpdateIndex > 0 || !m_boca.hole.isPenetrated)
			{
				return;
			}
			SphereCollider main = m_LabioPointCollider.main;
			Transform transform = main.attachedRigidbody.transform;
			float num = main.radius * m_LabioPointCollider.escala;
			LabioPoint punto = m_LabioPointCollider.punto;
			int layerDeteccionDePenes = Singleton<ConfiguracionGeneral>.instance.layers.layerDeteccionDePenes;
			Vector3 vector = main.transform.TransformPoint(main.center);
			Vector3 vector2 = vector - transform.position;
			Vector3 vector3 = punto.jointTransform.position + vector2;
			Vector3 direction = vector - vector3;
			if (direction.sqrMagnitude == 0f)
			{
				return;
			}
			vector3 += -direction.normalized * num;
			if (Physics.SphereCast(vector3, num * 0.75f, direction, out var hitInfo, direction.magnitude, layerDeteccionDePenes, QueryTriggerInteraction.Ignore))
			{
				Vector3 vector4 = hitInfo.point;
				if (hitInfo.distance == 0f)
				{
					vector4 = punto.jointTransform.position + vector2;
				}
				else
				{
					vector4 -= vector2;
				}
				transform.position = vector4 + -direction.normalized * num;
			}
		}
	}
}
