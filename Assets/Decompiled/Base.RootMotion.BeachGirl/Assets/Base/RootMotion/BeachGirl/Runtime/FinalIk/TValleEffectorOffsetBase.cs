using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	public abstract class TValleEffectorOffsetBase : TValleOffsetModifier
	{
		public bool debugDraw;

		public float velocity = 1.25f;

		private UpdateAutoId m_id;

		[SerializeField]
		protected Vector3 m_bodyOffset;

		[SerializeField]
		protected Vector3 m_leftShoulderOffset;

		[SerializeField]
		protected Vector3 m_rightShoulderOffset;

		[SerializeField]
		protected Vector3 m_leftThighOffset;

		[SerializeField]
		protected Vector3 m_rightThighOffset;

		[SerializeField]
		protected Vector3 m_leftHandOffset;

		[SerializeField]
		protected Vector3 m_rightHandOffset;

		[SerializeField]
		protected Vector3 m_leftFootOffset;

		[SerializeField]
		protected Vector3 m_rightFootOffset;

		protected IEffectorIsLooked m_IEffectorIsLooked;

		public bool usaBodyOffset = true;

		public bool usaLeftShoulderOffset = true;

		public bool usaRightShoulderOffset = true;

		public bool usaLeftThighOffset = true;

		public bool usaRightThighOffset = true;

		public bool usaLeftHandOffset = true;

		public bool usaRightHandOffset = true;

		public bool usaLeftFootOffset = true;

		public bool usaRightFootOffset = true;

		public Vector3 bodyOffset;

		public Vector3 leftShoulderOffset;

		public Vector3 rightShoulderOffset;

		public Vector3 leftThighOffset;

		public Vector3 rightThighOffset;

		public Vector3 leftHandOffset;

		public Vector3 rightHandOffset;

		public Vector3 leftFootOffset;

		public Vector3 rightFootOffset;

		public Vector3 currentBodyOffset => m_bodyOffset;

		public Vector3 currentLeftShoulderOffset => m_leftShoulderOffset;

		public Vector3 currentRightShoulderOffset => m_rightShoulderOffset;

		public Vector3 currentLeftThighOffset => m_leftThighOffset;

		public Vector3 currentRightThighOffset => m_rightThighOffset;

		public Vector3 currentLeftHandOffset => m_leftHandOffset;

		public Vector3 currentRightHandOffset => m_rightHandOffset;

		public Vector3 currentLeftFootOffset => m_leftFootOffset;

		public Vector3 currentRightFootOffset => m_rightFootOffset;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IEffectorIsLooked = this.GetComponentEnRoot<IEffectorIsLooked>();
		}

		protected sealed override void OnModifyOffset(FullBodyBipedIK ik)
		{
			if (!m_id.IsCurrent())
			{
				if (usaBodyOffset)
				{
					Smooth(weight, ref m_bodyOffset, bodyOffset, ik.solver.GetEffector(FullBodyBipedEffector.Body).bone.position, velocity);
				}
				if (usaLeftShoulderOffset)
				{
					Smooth(weight, ref m_leftShoulderOffset, leftShoulderOffset, ik.solver.GetEffector(FullBodyBipedEffector.LeftShoulder).bone.position, velocity);
				}
				if (usaRightShoulderOffset)
				{
					Smooth(weight, ref m_rightShoulderOffset, rightShoulderOffset, ik.solver.GetEffector(FullBodyBipedEffector.RightShoulder).bone.position, velocity);
				}
				if (usaLeftThighOffset)
				{
					Smooth(weight, ref m_leftThighOffset, leftThighOffset, ik.solver.GetEffector(FullBodyBipedEffector.LeftThigh).bone.position, velocity);
				}
				if (usaRightThighOffset)
				{
					Smooth(weight, ref m_rightThighOffset, rightThighOffset, ik.solver.GetEffector(FullBodyBipedEffector.RightThigh).bone.position, velocity);
				}
				if (usaLeftHandOffset)
				{
					Smooth(weight, ref m_leftHandOffset, leftHandOffset, ik.solver.GetEffector(FullBodyBipedEffector.LeftHand).bone.position, velocity);
				}
				if (usaRightHandOffset)
				{
					Smooth(weight, ref m_rightHandOffset, rightHandOffset, ik.solver.GetEffector(FullBodyBipedEffector.RightHand).bone.position, velocity);
				}
				if (usaLeftFootOffset)
				{
					Smooth(weight, ref m_leftFootOffset, leftFootOffset, ik.solver.GetEffector(FullBodyBipedEffector.LeftFoot).bone.position, velocity);
				}
				if (usaRightFootOffset)
				{
					Smooth(weight, ref m_rightFootOffset, rightFootOffset, ik.solver.GetEffector(FullBodyBipedEffector.RightFoot).bone.position, velocity);
				}
				m_id = UpdateAutoId.current;
			}
			ModifyOffset(ik);
		}

		protected abstract void ModifyOffset(FullBodyBipedIK ik);

		private static void Smooth(float w, ref Vector3 offset, Vector3 newOfsset, Vector3 position, float maxSpeed)
		{
			if (w != 1f)
			{
				newOfsset = Vector3.Lerp(Vector3.zero, newOfsset, w);
			}
			offset = Vector3.MoveTowards(position + offset, position + newOfsset, maxSpeed * Time.deltaTime) - position;
		}
	}
}
