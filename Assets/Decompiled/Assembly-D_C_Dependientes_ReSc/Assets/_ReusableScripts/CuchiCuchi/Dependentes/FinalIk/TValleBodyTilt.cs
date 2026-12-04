using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class TValleBodyTilt : OffsetModifier
	{
		[Tooltip("Speed of tilting")]
		public float tiltSpeed = 6f;

		[Tooltip("Sensitivity of tilting")]
		public float tiltSensitivity = 0.5f;

		public float minSpeed;

		public float maxSpeed = 2f;

		[Tooltip("The OffsetPose components")]
		public TValleOffsetPose poseLeft;

		[Tooltip("The OffsetPose components")]
		public TValleOffsetPose poseRight;

		private float tiltAngle;

		private Vector3 lastForward;

		private Vector3 lastPosition;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentVelocity;

		protected override void Start()
		{
			base.Start();
			if (ik == null)
			{
				throw new ArgumentNullException("ik", "ik null reference.");
			}
			lastForward = base.transform.forward;
			lastPosition = base.transform.position;
		}

		protected override void OnModifyOffset()
		{
			Quaternion quaternion = Quaternion.FromToRotation(lastForward, base.transform.forward);
			m_currentVelocity = (base.transform.position - lastPosition).magnitude / base.deltaTime;
			quaternion.ToAngleAxis(out var angle, out var axis);
			if (axis.y > 0f)
			{
				angle = 0f - angle;
			}
			angle *= tiltSensitivity * 0.01f;
			angle *= Mathf.InverseLerp(minSpeed, maxSpeed, m_currentVelocity);
			angle /= base.deltaTime;
			angle = Mathf.Clamp(angle, -1f, 1f);
			tiltAngle = Mathf.Lerp(tiltAngle, angle, base.deltaTime * tiltSpeed);
			float num = Mathf.Abs(tiltAngle) / 1f;
			if (tiltAngle < 0f)
			{
				poseRight.Apply(ik.solver, num);
			}
			else
			{
				poseLeft.Apply(ik.solver, num);
			}
			lastForward = base.transform.forward;
			lastPosition = base.transform.position;
		}
	}
}
