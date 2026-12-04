using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kalagaan
{
	public class VertExmotionColliderBase : MonoBehaviour
	{
		[Serializable]
		public class CollisionZone
		{
			public Vector3 positionOffset = Vector3.zero;

			public float radius = 1f;

			[HideInInspector]
			public Vector3 collisionVector = Vector3.zero;

			[HideInInspector]
			public RaycastHit[] hits;
		}

		[HideInInspector]
		public string className = "VertExmotionCollider";

		public LayerMask m_layerMask = -1;

		public float m_smooth = 1f;

		public bool m_disableBackwardCollisions = true;

		public bool m_wobble;

		public float m_damping = 1f;

		public float m_bouncing = 1f;

		public float m_limit = 1f;

		public float m_friction = 0.1f;

		private bool m_collided;

		public List<CollisionZone> m_collisionZones = new List<CollisionZone>();

		public List<Collider> m_ignoreColliders = new List<Collider>();

		public bool m_maximizeSphereCollision = true;

		private VertExmotionSensorBase m_sensor;

		private Collider[] m_hitColliders = new Collider[100];

		private RaycastHit[] m_hitResult = new RaycastHit[100];

		public PID_V3 m_pid = new PID_V3();

		private Vector3 m_smoothTarget;

		protected float m_smoothDamping = 1f;

		protected float m_smoothBouncing = 1f;

		private void Start()
		{
			m_sensor = GetComponentInParent<VertExmotionSensorBase>();
			if (m_sensor == null)
			{
				base.enabled = false;
				Debug.LogError("VertExmotion collider must be a child of a sensor");
			}
			m_pid.Init();
		}

		public void IgnoreCollision(Collider collider, bool ignore)
		{
			if (ignore && !m_ignoreColliders.Contains(collider))
			{
				m_ignoreColliders.Add(collider);
			}
			if (!ignore && m_ignoreColliders.Contains(collider))
			{
				m_ignoreColliders.Remove(collider);
			}
		}

		private void FixedUpdate()
		{
			Vector3 vector = Vector3.zero;
			float num = 0f;
			for (int i = 0; i < m_collisionZones.Count; i++)
			{
				UpdateCollisionZone(m_collisionZones[i]);
				if (m_collisionZones[i].collisionVector != Vector3.zero)
				{
					vector = ((!(vector == Vector3.zero)) ? Vector3.Lerp(m_collisionZones[i].collisionVector, vector, vector.magnitude / (vector.magnitude + m_collisionZones[i].collisionVector.magnitude)) : m_collisionZones[i].collisionVector);
					num += 1f;
				}
			}
			if (num > 1f)
			{
				vector /= num;
			}
			m_smoothTarget = Vector3.Lerp(m_smoothTarget, vector, m_sensor.deltaTime * 100f);
			m_smooth = Mathf.Clamp(m_smooth, 0f, 10f);
			if (m_wobble)
			{
				if (m_collided)
				{
					m_friction = Mathf.Clamp01(m_friction);
					m_smoothDamping = Mathf.Lerp(m_smoothDamping, Mathf.Lerp(1f, 100f, m_friction), Time.deltaTime * 10f);
					m_smoothBouncing = Mathf.Lerp(m_smoothBouncing, Mathf.Lerp(1f, 0.001f, m_friction), Time.deltaTime * 10f);
					m_pid.m_params.limits.x = float.MinValue;
					m_pid.m_params.limits.y = float.MaxValue;
				}
				else
				{
					m_smoothDamping = Mathf.Lerp(m_smoothDamping, 1f, Time.deltaTime * 10f);
					m_smoothBouncing = Mathf.Lerp(m_smoothBouncing, 1f, Time.deltaTime * 10f);
					m_pid.m_params.limits.x = 0f - m_limit;
					m_pid.m_params.limits.y = m_limit;
				}
				m_pid.m_target = m_smoothTarget;
				m_pid.m_params.kp = m_damping * m_smoothDamping;
				m_pid.m_params.ki = m_bouncing * m_smoothBouncing;
				m_sensor.m_collision = m_pid.Compute(m_sensor.m_collision);
			}
			else if (m_smooth > 0f)
			{
				m_sensor.m_collision = Vector3.Lerp(m_sensor.m_collision, m_smoothTarget, m_sensor.deltaTime * (10f / m_smooth));
			}
			else
			{
				m_sensor.m_collision = m_smoothTarget;
			}
		}

		public void UpdateCollisionZone(CollisionZone cz)
		{
			Vector3 vector = base.transform.TransformPoint(cz.positionOffset);
			float num = cz.radius * VertExmotionBase.GetScaleFactor(base.transform);
			int num2 = Physics.OverlapSphereNonAlloc(vector, num, m_hitColliders, m_layerMask);
			int num3 = 0;
			Vector3 vector2 = Vector3.zero;
			int num4 = 0;
			while (num3 < num2)
			{
				if (m_ignoreColliders.Contains(m_hitColliders[num3]))
				{
					num3++;
					continue;
				}
				Vector3 vector3 = m_hitColliders[num3].ClosestPointOnBounds(vector);
				vector3 = (vector3 + m_hitColliders[num3].transform.position) * 0.5f;
				Vector3 vector4 = Vector3.zero;
				Vector3 normalized = (vector3 - vector).normalized;
				int num5 = Physics.SphereCastNonAlloc(vector - normalized * num * 2f, num, normalized, m_hitResult);
				for (int i = 0; i < num5; i++)
				{
					if (!(m_hitResult[i].collider != m_hitColliders[num3]))
					{
						num4++;
						vector3 = m_hitResult[i].point;
						if (Vector3.Dot((vector3 - vector).normalized, m_hitResult[i].normal) < 0f || m_maximizeSphereCollision)
						{
							vector4 = (num - Vector3.Dot(vector - vector3, m_hitResult[i].normal)) * m_hitResult[i].normal;
						}
						vector4 = Vector3.ClampMagnitude(vector4, num);
						if (m_disableBackwardCollisions && Vector3.Dot(vector4.normalized, base.transform.forward) > 0f)
						{
							vector4 -= base.transform.forward * Vector3.Dot(vector4, base.transform.forward);
						}
						if (vector2.sqrMagnitude > 0f)
						{
							float num6 = Vector3.Dot(vector2.normalized, vector4);
							Vector3 zero = Vector3.zero;
							zero = ((!(num6 > 0f)) ? (vector2 + vector2.normalized * num6) : ((!(num6 * num6 > vector2.sqrMagnitude)) ? vector2 : (vector2.normalized * num6)));
							float num7 = Vector3.Dot(vector2, vector4.normalized);
							Vector3 zero2 = Vector3.zero;
							zero2 = ((!(num7 > 0f)) ? (vector4 + vector4.normalized * num7) : ((!(num7 * num7 > vector4.sqrMagnitude)) ? vector4 : (vector4.normalized * num7)));
							Vector3 vector5 = Vector3.Dot(zero.normalized, zero2) * zero.normalized;
							vector2 = zero + zero2 - vector5;
						}
						else
						{
							vector2 = vector4;
						}
					}
				}
				num3++;
			}
			if (num4 > 0)
			{
				if (vector2.sqrMagnitude > 0f)
				{
					cz.collisionVector = Vector3.Lerp(cz.collisionVector, vector2, Time.deltaTime * 100f);
					m_collided = Vector3.Dot(m_sensor.m_collision.normalized, vector2) > m_sensor.m_collision.magnitude;
				}
				else
				{
					m_collided = true;
				}
			}
			else
			{
				cz.collisionVector = Vector3.Lerp(cz.collisionVector, vector2, Time.deltaTime * 100f);
				m_collided = false;
			}
		}
	}
}
