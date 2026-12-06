using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public class VagLabiaPointColliders : BodyPartCollider
	{
		[Serializable]
		public class Configuracion
		{
			public PhysicsMaterial material;

			[Obsolete]
			[HideInInspector]
			public float radius = 0.0075f;

			[Obsolete]
			[HideInInspector]
			public float offset = 1f;

			public float initialRadius = 0.0075f;

			public float initialOffset = 1f;

			public float penetratedRadius = 0.0075f;

			public float penetratedOffset = 1f;

			public Configuracion Clone()
			{
				return (Configuracion)MemberwiseClone();
			}
		}

		private SphereCollider m_collider;

		private HashSet<Collider> m_misColliders;

		public Configuracion configuracion = new Configuracion();

		public Vector3? centerOffsetDirection;

		public Vector3 verticalOffsetDirection = -Vector3.forward;

		protected override HashSet<Collider> misColliders => m_misColliders;

		public override float contactOffset => 0.001f;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_collider = this.GetComponentNotNull<SphereCollider>();
			if (configuracion.material != null)
			{
				m_collider.sharedMaterial = configuracion.material;
			}
			if (centerOffsetDirection.HasValue)
			{
				centerOffsetDirection = centerOffsetDirection.Value.normalized;
			}
			UpdateCollider(0f, smooth: false);
			m_misColliders = new HashSet<Collider> { m_collider };
			initColliders();
		}

		public bool IsTouchedByAny()
		{
			throw new NotImplementedException();
		}

		public void UpdateCollider(float penetrationAnchuraW, bool smooth)
		{
			float num = Mathf.Lerp(configuracion.initialRadius, configuracion.penetratedRadius, penetrationAnchuraW);
			if (smooth)
			{
				m_collider.radius = Mathf.Lerp(m_collider.radius, num, Time.deltaTime * 5f);
			}
			else
			{
				m_collider.radius = num;
			}
			Vector3 vector = verticalOffsetDirection * m_collider.radius * 0.333f;
			if (centerOffsetDirection.HasValue)
			{
				Vector3 value = centerOffsetDirection.Value;
				Vector3 a = value * configuracion.initialRadius * configuracion.initialOffset;
				Vector3 b = value * configuracion.penetratedRadius * configuracion.penetratedOffset;
				Vector3 vector2 = Vector3.Lerp(a, b, penetrationAnchuraW) + vector;
				if (smooth)
				{
					m_collider.center = Vector3.Lerp(m_collider.center, vector2, Time.deltaTime * 5f);
				}
				else
				{
					m_collider.center = vector2;
				}
			}
			else
			{
				m_collider.center = vector;
			}
		}
	}
}
