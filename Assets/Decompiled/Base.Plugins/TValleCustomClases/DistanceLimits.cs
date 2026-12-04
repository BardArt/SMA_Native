using UnityEngine;

namespace TValleCustomClases
{
	public struct DistanceLimits
	{
		public float min;

		public float max;

		public static DistanceLimits All => new DistanceLimits(0f, float.MaxValue);

		public float sqrMin => min * min;

		public float sqrMax => max * max;

		public DistanceLimits(float min, float max)
		{
			this.min = ((min < 0f) ? 0f : min);
			this.max = ((max < this.min) ? this.min : max);
		}

		public bool IsInLimits(float distance)
		{
			if (distance >= min)
			{
				return distance <= max;
			}
			return false;
		}

		public bool IsInLimits(Vector3 direction)
		{
			float sqrMagnitude = direction.sqrMagnitude;
			if (sqrMagnitude >= sqrMin)
			{
				return sqrMagnitude <= sqrMax;
			}
			return false;
		}
	}
}
