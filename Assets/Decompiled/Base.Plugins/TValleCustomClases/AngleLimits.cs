using UnityEngine;

namespace TValleCustomClases
{
	public struct AngleLimits
	{
		public float lowVertical;

		public float highVertical;

		public float horizontal;

		public static AngleLimits All => new AngleLimits(-180f, 180f, 180f);

		public AngleLimits(float lowVertical, float highVertical, float horizontal)
		{
			this.lowVertical = Mathf.Clamp(lowVertical, -180f, 180f);
			this.highVertical = Mathf.Clamp(highVertical, -180f, 180f);
			this.horizontal = Mathf.Clamp(horizontal, 0f, 180f);
		}

		public bool IsInLimits(float Vertical, float Horizontal)
		{
			if (Vertical >= lowVertical && Vertical <= highVertical)
			{
				return Horizontal <= horizontal;
			}
			return false;
		}

		public bool IsInLimits(Vector3 localDirection)
		{
			GetAngles(localDirection, out var vertical, out var num);
			if (vertical >= lowVertical && vertical <= highVertical)
			{
				return num <= horizontal;
			}
			return false;
		}

		public static void GetAngles(Vector3 localDirection, out float vertical, out float horizontal)
		{
			vertical = CalculeAimAngleLimits.LocalVerticalAngle(localDirection);
			horizontal = CalculeAimAngleLimits.LocalHorizontalAngle(localDirection);
		}
	}
}
