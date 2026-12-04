using Assets._ReusableScripts.Miscellaneous.Activables;
using UnityEngine;

namespace Assets._ReusableScripts.Activables
{
	public abstract class ConeActivator : ActivadorDeActivable
	{
		public bool debugDrawRadius;

		public bool debugDrawAnglePosition;

		public bool debugDrawAngleLookAt;

		public float checkRadius = 10f;

		[Range(0f, 360f)]
		public float activacionPositionCheckAngle = 45f;

		[Range(0f, 360f)]
		public float activacionLookCheckAngle = 360f;

		[Range(0f, 360f)]
		public float desactivacionPositionCheckAngle = 60f;

		[Range(0f, 360f)]
		public float desactivacionLookCheckAngle = 360f;

		public Vector3 localDirection = Vector3.forward;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			localDirection = localDirection.normalized;
		}

		protected abstract Transform GetTarget();

		protected abstract float GetRadiusMod();

		protected override bool Check()
		{
			float radiusMod = GetRadiusMod();
			float num = checkRadius * radiusMod;
			float num2;
			float num3;
			if (!base.activado)
			{
				num2 = activacionPositionCheckAngle;
				num3 = activacionLookCheckAngle;
			}
			else
			{
				num2 = desactivacionPositionCheckAngle;
				num3 = desactivacionLookCheckAngle;
			}
			Transform target = GetTarget();
			if (target == null)
			{
				return false;
			}
			Vector3 vector = target.position - base.transform.position;
			bool num4 = vector.magnitude <= num;
			_ = debugDrawRadius;
			if (!num4)
			{
				return false;
			}
			if (num2 < 360f)
			{
				bool num5 = Vector3.Angle(vector, base.transform.forward) <= num2;
				_ = debugDrawAnglePosition;
				if (!num5)
				{
					return false;
				}
			}
			if (num3 < 360f)
			{
				Vector3 vector2 = base.transform.TransformDirection(localDirection);
				bool num6 = Vector3.Angle(to: target.TransformDirection(localDirection), from: -vector2) <= num3;
				_ = debugDrawAngleLookAt;
				if (!num6)
				{
					return false;
				}
			}
			return true;
		}
	}
}
