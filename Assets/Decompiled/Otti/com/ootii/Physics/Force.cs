using UnityEngine;
using com.ootii.Collections;

namespace com.ootii.Physics
{
	public class Force
	{
		public ForceMode Type;

		public Vector3 Value;

		public float StartTime;

		public float Duration;

		private static ObjectPool<Force> sPool = new ObjectPool<Force>(20, 5);

		public float Magnitude => Value.magnitude;

		public Vector3 Direction => Value.normalized;

		public static int Length => sPool.Length;

		public static Force Allocate()
		{
			Force force = sPool.Allocate();
			force.Type = ForceMode.Force;
			force.Value = Vector3.zero;
			force.StartTime = 0f;
			force.Duration = 0f;
			return force;
		}

		public static Force Allocate(Vector3 rValue)
		{
			Force force = sPool.Allocate();
			force.Type = ForceMode.Force;
			force.Value = rValue;
			force.StartTime = 0f;
			force.Duration = 0f;
			return force;
		}

		public static void Release(Force rInstance)
		{
			if (rInstance != null)
			{
				sPool.Release(rInstance);
			}
		}
	}
}
