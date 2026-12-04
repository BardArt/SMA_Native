using System;
using UnityEngine;

namespace TValleCustomClases
{
	public static class CheckPointCrowded
	{
		private static Vector3[] raysWorldDirections = new Vector3[8];

		private static Vector3[] raysLocalDirections = new Vector3[8]
		{
			new Vector3(0f, 0f, 1f),
			-new Vector3(0f, 0f, 1f),
			new Vector3(1f, 0f, 0f),
			-new Vector3(1f, 0f, 0f),
			new Vector3(0.70710677f, 0f, 0.70710677f),
			-new Vector3(0.70710677f, 0f, 0.70710677f),
			new Vector3(-0.70710677f, 0f, 0.70710677f),
			-new Vector3(-0.70710677f, 0f, 0.70710677f)
		};

		public static bool Check(Vector3 pointPosition, Rigidbody vehicle, Vector3 checkOffSet, float rayRadius, float rayLength, int hitsToCrowed, float debugtime, bool isdebug)
		{
			Quaternion rotation = vehicle.rotation;
			Vector3 vector = ((!(checkOffSet != Vector3.zero)) ? pointPosition : (pointPosition + rotation * checkOffSet));
			int num = 0;
			if (ObstacleInPoint(vector, rayRadius, debugtime, isdebug))
			{
				num++;
			}
			Vector3[] array = GetRaysWorldDirections(rotation);
			bool flag = false;
			for (int i = 0; i < 8; i++)
			{
				if (ObstacleInRay(new Ray(vector, array[i]), rayRadius, rayLength, debugtime, isdebug))
				{
					num++;
				}
				flag = num >= hitsToCrowed;
				if (flag)
				{
					break;
				}
			}
			return flag;
		}

		private static bool ObstacleInPoint(Vector3 point, float radius, float debugtime, bool isdebug = false)
		{
			throw new NotSupportedException();
		}

		private static bool ObstacleInRay(Ray ray, float radius, float length, float debugtime, bool isdebug = false)
		{
			RaycastHit hitInfo;
			bool flag = Physics.SphereCast(ray, radius, out hitInfo, length, -1, QueryTriggerInteraction.Ignore);
			if (isdebug && flag)
			{
				Debug.DrawLine(ray.origin, hitInfo.point, Color.red, debugtime, depthTest: false);
			}
			return flag;
		}

		private static Vector3[] GetRaysWorldDirections(Quaternion rotation)
		{
			for (int i = 0; i < 8; i++)
			{
				raysWorldDirections[i] = rotation * raysLocalDirections[i];
			}
			return raysWorldDirections;
		}
	}
}
