using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class HeadLookAtSolver : CustomMonobehaviour
	{
		[Range(0f, 1f)]
		public float IKPositionWeight = 1f;

		public Vector3 IKPosition;

		[Range(0f, 1f)]
		public float headWeight = 1f;

		[Range(0f, 2f)]
		public int clampSmoothing = 2;

		[Range(0f, 1f)]
		public float clampWeightHead = 0.5f;

		public Transform head;

		[SerializeField]
		protected Animator m_Animator;

		private Vector3 headForward;

		private Vector3 m_initialLocalHeadForward;

		public event Action<HeadLookAtSolver> onPreSolve;

		public event Action<HeadLookAtSolver> onPostSolve;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init()
		{
			Init(GetComponentInParent<ICharacter>().bodyAnimator);
		}

		public void Init(Animator animator)
		{
			if (animator == null)
			{
				throw new ArgumentNullException("animator", "animator null reference.");
			}
			m_Animator = animator;
			head = m_Animator.GetBoneTransform(HumanBodyBones.Head);
			m_initialLocalHeadForward = head.InverseTransformDirection(m_Animator.transform.forward);
			Initialize();
			ManualStart();
		}

		public bool IsValid()
		{
			return head != null;
		}

		public void Solve()
		{
			this.onPreSolve?.Invoke(this);
			SolveHead();
			this.onPostSolve?.Invoke(this);
		}

		private void SolveHead()
		{
			if (!(IKPositionWeight * headWeight <= 0f))
			{
				Vector3 vector = head.TransformDirection(m_initialLocalHeadForward);
				Vector3 normalized = (IKPosition - head.transform.position).normalized;
				Vector3 normalized2 = Vector3.Lerp(vector, normalized, IKPositionWeight * headWeight).normalized;
				GetForward(ref headForward, vector, normalized2, clampWeightHead);
				LookAt(vector, headForward, IKPositionWeight * headWeight);
			}
		}

		private Vector3 GetForward(ref Vector3 forward, Vector3 baseForward, Vector3 targetForward, float clamp)
		{
			if (clamp >= 1f || IKPositionWeight <= 0f)
			{
				forward = baseForward;
				return forward;
			}
			float num = Vector3.Angle(baseForward, targetForward);
			float num2 = 1f - num / 180f;
			float num3 = ((clamp > 0f) ? Mathf.Clamp(1f - (clamp - num2) / (1f - num2), 0f, 1f) : 1f);
			float num4 = ((clamp > 0f) ? Mathf.Clamp(num2 / clamp, 0f, 1f) : 1f);
			for (int i = 0; i < clampSmoothing; i++)
			{
				num4 = Mathf.Sin(num4 * MathF.PI * 0.5f);
			}
			forward = Vector3.Slerp(baseForward, targetForward, num4 * num3);
			return forward;
		}

		private void LookAt(Vector3 forward, Vector3 direction, float weight)
		{
			Quaternion quaternion = Quaternion.FromToRotation(forward, direction);
			Quaternion rotation = head.rotation;
			head.rotation = Quaternion.Lerp(rotation, quaternion * rotation, weight);
		}

		private void OnDrawGizmosSelected()
		{
			Color green = Color.green;
			green.a = IKPositionWeight;
			DebugExtension.DrawPoint(IKPosition, green, 0.25f);
		}
	}
}
