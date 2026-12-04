using System;
using Assets.SystemasConstraints._Abstract;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.Bones.V2
{
	public sealed class RootBone : Bone
	{
		public enum ForwardAxis
		{
			z,
			y,
			x,
			indefinido
		}

		[SerializeField]
		private ConstrainedSkeleton m_ConstrainedSkeleton;

		[SerializeField]
		private Animator m_animator;

		[SerializeField]
		private Vector3 m_boneLocalForward;

		[SerializeField]
		private Vector3 m_boneLocalUp;

		public Func<bool> isVisibleHandler;

		private ForwardAxis m_ForwardAxis;

		public ConstrainedSkeleton constrainedSkeleton => m_ConstrainedSkeleton;

		public Animator animator => m_animator;

		public Vector3 boneLocalForward => m_boneLocalForward;

		public Vector3 boneLocalUp => m_boneLocalUp;

		public bool isVisible
		{
			get
			{
				if (isVisibleHandler != null)
				{
					return isVisibleHandler();
				}
				return true;
			}
		}

		public override bool isRoot => true;

		public ForwardAxis forwardAxis => m_ForwardAxis;

		public bool initiated { get; private set; }

		public event Action<RootBone> onRootBoneInitiated;

		protected override RootBone GetRootBone()
		{
			return this;
		}

		public void Init(ConstrainedSkeleton constrainedSkeleton, Animator anim, Vector3 BoneForward, Vector3 BoneUp)
		{
			if (initiated)
			{
				throw new InvalidOperationException();
			}
			m_ConstrainedSkeleton = constrainedSkeleton;
			m_boneLocalForward = BoneForward;
			m_boneLocalUp = BoneUp;
			m_animator = anim;
			initiated = true;
			this.onRootBoneInitiated?.Invoke(this);
			this.onRootBoneInitiated = null;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_boneLocalForward == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			if (m_boneLocalUp == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			if (!ExtendedMonoBehaviour.AlmostEqual(Vector3.Dot(m_boneLocalForward, m_boneLocalUp), 0f))
			{
				throw new InvalidOperationException();
			}
			m_boneLocalForward = m_boneLocalForward.normalized;
			m_boneLocalUp = m_boneLocalUp.normalized;
			if (m_boneLocalForward.z > m_boneLocalForward.y && m_boneLocalForward.z > m_boneLocalForward.x)
			{
				m_ForwardAxis = ForwardAxis.z;
			}
			else if (m_boneLocalForward.y > m_boneLocalForward.z && m_boneLocalForward.y > m_boneLocalForward.x)
			{
				m_ForwardAxis = ForwardAxis.y;
			}
			else if (m_boneLocalForward.x > m_boneLocalForward.y && m_boneLocalForward.x > m_boneLocalForward.z)
			{
				m_ForwardAxis = ForwardAxis.x;
			}
			else
			{
				m_ForwardAxis = ForwardAxis.indefinido;
			}
		}
	}
}
