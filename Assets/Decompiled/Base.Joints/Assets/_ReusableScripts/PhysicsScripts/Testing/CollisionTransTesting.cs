using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Testing
{
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(Collider))]
	public class CollisionTransTesting : MonoBehaviour
	{
		private Rigidbody own;

		private Collider ownCollider;

		public Rigidbody target;

		public float impulseFactor = 1f;

		public float maxMassImpulse = 5f;

		public float maxMassForce = 5f;

		public bool debugDrawCollisionDirection;

		public bool debugDrawCollisionImpulse;

		public bool debugDrawPenetrationRayCast;

		public bool debugDrawCenterOfMassToEdge;

		private void Awake()
		{
			own = GetComponent<Rigidbody>();
			ownCollider = GetComponent<Collider>();
		}

		private void Start()
		{
			own.ResetCenterOfMass();
		}

		private void OnCollisionEnter(Collision collision)
		{
			Vector3 vector = collision.impulse;
			if (vector.sqrMagnitude > 0f)
			{
				if (vector.sqrMagnitude > maxMassImpulse * own.mass * (maxMassImpulse * own.mass))
				{
					vector = vector.normalized * (maxMassImpulse * own.mass);
				}
				target.AddForce(-vector * impulseFactor, ForceMode.Impulse);
				Vector3 vector2 = vector;
				MonoBehaviour.print("OnCollisionEnter " + vector2.ToString());
				if (debugDrawCollisionImpulse)
				{
					GetPosition(collision, out var position, out var _);
					Debug.DrawLine(position, vector, Color.black, Time.fixedDeltaTime * 10f, depthTest: false);
				}
			}
			else
			{
				GetPosition(collision, out var position2, out var normal2);
				if (debugDrawCollisionDirection)
				{
					Debug.DrawLine(position2, normal2 + position2, Color.black, Time.fixedDeltaTime, depthTest: false);
				}
				MonoBehaviour.print("OnCollisionEnter no impulse ");
				float colliderRadius;
				float penetration = GetPenetration(collision, position2, normal2, out colliderRadius);
				MonoBehaviour.print("penetration " + penetration + " col. radius " + colliderRadius);
				target.AddForce(GetForce(colliderRadius, penetration, normal2));
			}
		}

		private void OnCollisionStay(Collision collision)
		{
			MonoBehaviour.print("OnCollisionStay " + collision.impulse.ToString());
		}

		private Vector3 GetForce(float colliderRadius, float penetration, Vector3 normal)
		{
			if (maxMassForce < 1f)
			{
				maxMassForce = 1f;
			}
			if (penetration == 0f)
			{
				return normal * target.mass;
			}
			if (penetration > colliderRadius)
			{
				penetration = colliderRadius;
			}
			float num = penetration / colliderRadius;
			if (num == 0f || float.IsInfinity(num) || float.IsNaN(num))
			{
				return normal * (target.mass * maxMassForce);
			}
			return normal * (target.mass * maxMassForce * num);
		}

		private float GetPenetration(Collision collision, Vector3 position, Vector3 normal, out float colliderRadius)
		{
			_ = collision.collider;
			Vector3 vector = normal * 50f;
			Vector3 vector2 = position - vector;
			Ray ray = new Ray(vector2, vector);
			RaycastHit hitInfo;
			bool flag = ownCollider.Raycast(ray, out hitInfo, 100f);
			if (debugDrawPenetrationRayCast)
			{
				if (flag)
				{
					Debug.DrawLine(ray.origin, hitInfo.point, Color.green, Time.fixedDeltaTime, depthTest: false);
				}
				else
				{
					Debug.DrawRay(ray.origin, vector, Color.red, Time.fixedDeltaTime, depthTest: false);
				}
			}
			if (flag)
			{
				float num = Vector3.Distance(vector2, position);
				float num2 = Vector3.Distance(vector2, hitInfo.point);
				bool num3 = num < num2;
				Vector3 center = ownCollider.bounds.center;
				if (debugDrawCenterOfMassToEdge)
				{
					Debug.DrawLine(center, hitInfo.point, Color.magenta, Time.fixedDeltaTime, depthTest: false);
				}
				colliderRadius = Vector3.Distance(center, hitInfo.point);
				if (num3)
				{
					return 0f;
				}
				return Vector3.Distance(position, hitInfo.point);
			}
			colliderRadius = 0f;
			return 0f;
		}

		private void GetPosition(Collision collision, out Vector3 position, out Vector3 normal)
		{
			position = Vector3.zero;
			normal = Vector3.zero;
			for (int i = 0; i < collision.contactCount; i++)
			{
				ContactPoint contact = collision.GetContact(i);
				position += contact.point;
				normal += contact.normal;
			}
			position /= (float)collision.contactCount;
			normal /= (float)collision.contactCount;
		}
	}
}
