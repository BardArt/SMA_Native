using UnityEngine;

namespace TValleCustomClases
{
	public static class AngularSpeedConvertion
	{
		public static class YAxis
		{
			public static float DegreesPerSecond(Vector3 angularVelocity)
			{
				return Mathf.Abs(AngularSpeedConvertion.DegreesPerSecond(angularVelocity.y));
			}

			public static Vector3 DegreesToAngularVelocity(float yAngle, float mod = 1f)
			{
				float y = (float)RadiansPerSecond(yAngle * mod);
				return new Vector3(0f, y, 0f);
			}
		}

		public static class XAxis
		{
			public static float DegreesPerSecond(Vector3 angularVelocity)
			{
				return Mathf.Abs(AngularSpeedConvertion.DegreesPerSecond(angularVelocity.x));
			}
		}

		public static class ZAxis
		{
			public static float DegreesPerSecond(Vector3 angularVelocity)
			{
				return Mathf.Abs(AngularSpeedConvertion.DegreesPerSecond(angularVelocity.z));
			}
		}

		public static Vector3 DegreesPerSecond(Vector3 radiansPerSecond)
		{
			return radiansPerSecond * 0.1591549f * 360f;
		}

		public static float DegreesPerSecond(float radiansPerSecond)
		{
			return radiansPerSecond * 0.1591549f * 360f;
		}

		public static double RadiansPerSecond(float degreesPerSecond)
		{
			return (double)degreesPerSecond / 360.0 / 0.1591549;
		}

		public static Vector3 GetLocalAngularVelocity(Rigidbody rigidbody, Transform transform)
		{
			return transform.InverseTransformDirection(rigidbody.angularVelocity);
		}
	}
}
