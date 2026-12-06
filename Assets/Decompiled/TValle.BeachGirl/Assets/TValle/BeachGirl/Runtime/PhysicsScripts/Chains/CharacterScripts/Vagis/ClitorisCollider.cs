using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Vagis
{
	public class ClitorisCollider : BodyPartCollider
	{
		[Serializable]
		public class Configuracion
		{
			public PhysicsMaterial material;

			public Vector3 boneForward = Vector3.forward;

			public float initialRadius = 0.0032f;

			public float virtualTipDistance = 0.0031f;

			public float initialRadiusBase = 0.005f;
		}

		private SphereCollider m_baseCollider;

		private SphereCollider m_collider;

		private HashSet<Collider> m_misColliders;

		public Configuracion configuracion = new Configuracion();

		private Transform m_punta;

		private Transform m_baseClit;

		protected override HashSet<Collider> misColliders => m_misColliders;

		public override float contactOffset => 0.001f;

		public SphereCollider punta => m_collider;

		public SphereCollider @base => m_baseCollider;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
			SetInicializable();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_collider = m_punta.GetComponentNotNull<SphereCollider>();
			m_baseCollider = m_collider.transform.gameObject.AddComponent<SphereCollider>();
			if (configuracion.material != null)
			{
				SphereCollider baseCollider = m_baseCollider;
				PhysicsMaterial sharedMaterial = (m_collider.sharedMaterial = configuracion.material);
				baseCollider.sharedMaterial = sharedMaterial;
			}
			m_collider.center = configuracion.boneForward.normalized * (configuracion.virtualTipDistance * 0.5f);
			m_collider.radius = configuracion.initialRadius;
			Vector3 vector = m_baseClit.position - m_baseCollider.transform.position;
			m_baseCollider.radius = configuracion.initialRadiusBase;
			m_baseCollider.center = m_baseCollider.transform.InverseTransformPoint(m_baseCollider.transform.position + vector.normalized * m_baseCollider.radius);
			m_misColliders = new HashSet<Collider> { m_collider };
			initColliders();
		}

		public void Init(Transform punta, Transform baseClit)
		{
			m_punta = punta;
			m_baseClit = baseClit;
			Initialize();
			ManualStart();
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying && m_punta != null)
			{
				Vector3 to = m_punta.TransformPoint(new Vector3(0f, 0f, configuracion.virtualTipDistance));
				Gizmos.DrawLine(m_punta.position, to);
			}
		}
	}
}
