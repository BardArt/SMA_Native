using System;
using UnityEngine;

public static class RigidBodyForcesExt
{
	private static RaycastHit[] m_hitsTEMP = new RaycastHit[100];

	public static bool IsPointInsideCollider(this Collider collider, Vector3 worldPoint, float epsilon = 0.0001f)
	{
		if (collider == null)
		{
			return false;
		}
		if (collider is MeshCollider { convex: false } meshCollider)
		{
			return meshCollider.IsPointInsideMeshCollider(worldPoint);
		}
		return Vector3.SqrMagnitude(collider.ClosestPoint(worldPoint) - worldPoint) < epsilon * epsilon;
	}

	public static bool IsPointInsideMeshCollider(this MeshCollider meshCollider, Vector3 worldPoint, float halfMaxDistance = 5f)
	{
		if (meshCollider == null || meshCollider.sharedMesh == null)
		{
			return false;
		}
		int layerMask = 1 << meshCollider.gameObject.layer;
		Vector3 right = Vector3.right;
		Vector3 origin = worldPoint - right * halfMaxDistance;
		Ray ray = new Ray(origin, right);
		bool queriesHitBackfaces = Physics.queriesHitBackfaces;
		Physics.queriesHitBackfaces = true;
		int num = 0;
		try
		{
			num = Physics.RaycastNonAlloc(ray, m_hitsTEMP, halfMaxDistance * 2f, layerMask, QueryTriggerInteraction.Ignore);
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				if (m_hitsTEMP[i].collider == meshCollider)
				{
					num2++;
				}
			}
			return (num2 & 1) == 1;
		}
		finally
		{
			Physics.queriesHitBackfaces = queriesHitBackfaces;
			Array.Clear(m_hitsTEMP, 0, num);
		}
	}

	public static float KineticEnergy(this Rigidbody rb)
	{
		return 0.5f * rb.mass * rb.linearVelocity.sqrMagnitude;
	}

	public static void ResetForces(this Rigidbody rb)
	{
		rb.angularVelocity = Vector3.zero;
		rb.linearVelocity = Vector3.zero;
		rb.Sleep();
	}

	public static float GetExplosiveImpulseMod(this Rigidbody rb, Vector3 ExpPosition, float sqrRange)
	{
		float sqrMagnitude = (rb.transform.position - ExpPosition).sqrMagnitude;
		if (sqrMagnitude > sqrRange)
		{
			return 0f;
		}
		return (1f - sqrMagnitude / sqrRange).InPow(2f);
	}

	public static float GetExplosiveImpulseMod(this Rigidbody rb, float sqrRange, Vector3 ExpDirection)
	{
		float sqrMagnitude = ExpDirection.sqrMagnitude;
		if (sqrMagnitude > sqrRange)
		{
			return 0f;
		}
		return (1f - sqrMagnitude / sqrRange).InPow(2f);
	}

	public static float GetExplosiveImpulseMod(this Rigidbody rb, float sqrRange, float expSqrDistance)
	{
		if (expSqrDistance > sqrRange)
		{
			return 0f;
		}
		return (1f - expSqrDistance / sqrRange).InPow(2f);
	}

	public static void AddExplosiveImpulse(this Rigidbody rb, Vector3 ExpPosition, float impulse, float sqrRange)
	{
		if (!(impulse <= 0f))
		{
			Vector3 vector = rb.transform.position - ExpPosition;
			float explosiveImpulseMod = rb.GetExplosiveImpulseMod(sqrRange, vector);
			if (!(explosiveImpulseMod <= 0f))
			{
				rb.AddForce(vector * explosiveImpulseMod * impulse, ForceMode.Impulse);
			}
		}
	}

	public static void AddExplosiveImpulse(this Rigidbody rb, float impulse, Vector3 ExpPosition, float mod)
	{
		if (!(impulse <= 0f) && !(mod <= 0f))
		{
			Vector3 vector = rb.transform.position - ExpPosition;
			rb.AddForce(vector * mod * impulse, ForceMode.Impulse);
		}
	}

	public static void AddExplosiveImpulse(this Rigidbody rb, float mod, float impulse, Vector3 ExpDirection)
	{
		if (!(impulse <= 0f) && !(mod <= 0f))
		{
			rb.AddForce(ExpDirection * mod * impulse, ForceMode.Impulse);
		}
	}
}
