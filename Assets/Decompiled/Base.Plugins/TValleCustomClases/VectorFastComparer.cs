using UnityEngine;

namespace TValleCustomClases
{
	public static class VectorFastComparer
	{
		public static bool AlmostEqual(this Vector3 v1, Vector3 v2, float precision = 0.003f)
		{
			if (abs(v1.x - v2.x) > precision)
			{
				return false;
			}
			if (abs(v1.y - v2.y) > precision)
			{
				return false;
			}
			if (abs(v1.z - v2.z) > precision)
			{
				return false;
			}
			return true;
		}

		private static float abs(float v)
		{
			if (v < 0f)
			{
				return v * -1f;
			}
			return v;
		}
	}
}
