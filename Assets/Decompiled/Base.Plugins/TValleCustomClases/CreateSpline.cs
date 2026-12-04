using UnityEngine;

namespace TValleCustomClases
{
	public static class CreateSpline
	{
		public static Vector3 GetPoint(Vector3[] pts, float t)
		{
			float num = 1f - t;
			float num2 = num * num;
			float num3 = t * t;
			return pts[0] * (num2 * num) + pts[1] * (3f * num2 * t) + pts[2] * (3f * num * num3) + pts[3] * (num3 * t);
		}
	}
}
