using System;
using UnityEngine;

namespace Assets
{
	public class PhysicsCast
	{
		private static RaycastHit[] m_temp = new RaycastHit[20];

		public static void ProyectarPunto(out Vector3 proyectedPoint, out Vector3 proyectedPointNormal, Vector3 position, Vector3 directionToProyectInto, LayerMask layer, float maxDistance, float backwardsStartDistanceMod, float backwardsDistance = 0.05f, Func<RaycastHit, bool> evaluador = null)
		{
			int num = 0;
			try
			{
				float num2 = maxDistance * backwardsStartDistanceMod;
				Vector3 vector = position - directionToProyectInto.normalized * num2;
				num = Physics.RaycastNonAlloc(new Ray(vector, directionToProyectInto), m_temp, maxDistance, layer, QueryTriggerInteraction.Ignore);
				RaycastHit? raycastHit = null;
				if (num > 0)
				{
					if (evaluador != null)
					{
						for (int i = 0; i < num; i++)
						{
							RaycastHit raycastHit2 = m_temp[i];
							if (evaluador(raycastHit2))
							{
								raycastHit = raycastHit2;
							}
						}
					}
					else
					{
						raycastHit = m_temp[0];
					}
				}
				if (!raycastHit.HasValue)
				{
					proyectedPoint = vector + directionToProyectInto.normalized * maxDistance - directionToProyectInto.normalized * backwardsDistance;
					proyectedPointNormal = -directionToProyectInto;
				}
				else
				{
					proyectedPoint = raycastHit.Value.point + raycastHit.Value.normal.normalized * backwardsDistance;
					proyectedPointNormal = raycastHit.Value.normal;
				}
			}
			finally
			{
				Array.Clear(m_temp, 0, num);
			}
		}

		public static int RaycastAllNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance = float.PositiveInfinity, int layermask = -5, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			return Physics.RaycastNonAlloc(origin, direction, results, maxDistance, layermask, queryTriggerInteraction);
		}

		public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance = float.PositiveInfinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			return Physics.SphereCastNonAlloc(origin, radius, direction, results, maxDistance, layerMask, queryTriggerInteraction);
		}

		public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, int layerMask = -1, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			return Physics.OverlapSphereNonAlloc(position, radius, results, layerMask, queryTriggerInteraction);
		}

		public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Collider[] results, int layerMask = -1, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			return Physics.OverlapCapsuleNonAlloc(point0, point1, radius, results, layerMask, queryTriggerInteraction);
		}

		public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.SphereCast(origin, radius, direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
		}

		public static bool CheckCollider(SphereCollider collider, float escala, float offsetEnMetros, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			Transform transform = collider.transform;
			Vector3 center = collider.center;
			return Physics.CheckSphere(transform.TransformPoint(center), escala * collider.radius + offsetEnMetros, layerMask, queryTriggerInteraction);
		}

		public static bool CheckCollider(CapsuleCollider collider, float escala, float offsetEnMetros, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			Vector3 vector = collider.direction switch
			{
				0 => Vector3.right, 
				1 => Vector3.up, 
				2 => Vector3.forward, 
				_ => throw new ArgumentOutOfRangeException(collider.direction.ToString()), 
			};
			float num = collider.height / 2f - collider.radius;
			Vector3 position = collider.center + vector * num;
			Vector3 position2 = collider.center - vector * num;
			return Physics.CheckCapsule(collider.transform.TransformPoint(position), collider.transform.TransformPoint(position2), escala * collider.radius + offsetEnMetros, layerMask, queryTriggerInteraction);
		}
	}
}
