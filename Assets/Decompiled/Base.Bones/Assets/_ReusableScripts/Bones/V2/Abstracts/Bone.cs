using System;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets._ReusableScripts.Bones.V2.Abstracts
{
	public abstract class Bone : BaseBone
	{
		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_initialLocalPosition;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_initialLocalRotation;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_initialLocalScale;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_parentInitialLocalScale;

		private RootBone m_rootBone;

		public sealed override Vector3 initialLocalPosition => m_initialLocalPosition;

		public override bool isRoot => false;

		public override RootBone rootBone => m_rootBone;

		public sealed override Vector3 initialLocalScale => m_initialLocalScale;

		public sealed override Quaternion initialLocalRotation => m_initialLocalRotation;

		public override Vector3 parentInitialLocalScale => m_parentInitialLocalScale;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (base.transform.parent == null)
			{
				throw new ArgumentNullException("transform.parent", "transform.parent null reference.");
			}
			m_initialLocalPosition = base.transform.localPosition;
			m_initialLocalScale = base.transform.localScale;
			m_initialLocalRotation = base.transform.localRotation;
			m_parentInitialLocalScale = base.transform.parent.localScale;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_rootBone = GetRootBone();
			if (m_rootBone != null)
			{
				if (m_rootBone.initiated)
				{
					InitData(m_rootBone);
				}
				else
				{
					m_rootBone.onRootBoneInitiated += InitData;
				}
			}
		}

		private void InitData(RootBone rootBone)
		{
			if (!rootBone.constrainedSkeleton.TryObtenerBone(base.name, out var bone))
			{
				bone = base.transform;
			}
			Matrix4x4 bindPose;
			bool num = rootBone.constrainedSkeleton.TryObtenerBindPose(bone, out bindPose);
			if (!rootBone.constrainedSkeleton.TryObtenerBone(base.transform.parent?.name, out var bone2))
			{
				bone2 = base.transform.parent;
			}
			Matrix4x4 bindPose2;
			bool flag = rootBone.constrainedSkeleton.TryObtenerBindPose(bone2, out bindPose2);
			if (!rootBone.constrainedSkeleton.TryObtenerBone(base.transform.parent?.parent?.name, out var bone3))
			{
				bone3 = base.transform.parent?.parent;
			}
			Matrix4x4 bindPose3;
			bool flag2 = rootBone.constrainedSkeleton.TryObtenerBindPose(bone3, out bindPose3);
			if (num && flag)
			{
				Matrix4x4 mat = PosesHelper.ProducirLocalPose(bindPose, bindPose2);
				m_initialLocalPosition = mat.Posicion();
				m_initialLocalRotation = mat.Rotacion();
				m_initialLocalScale = mat.Escala();
			}
			if (flag && flag2)
			{
				Matrix4x4 mat2 = PosesHelper.ProducirLocalPose(bindPose2, bindPose3);
				m_parentInitialLocalScale = mat2.Escala();
			}
		}

		[Obsolete]
		public float GetCurrentZTwist()
		{
			throw new NotSupportedException();
		}

		protected virtual RootBone GetRootBone()
		{
			return GetComponentInParent<RootBone>();
		}

		public void ResetPosition()
		{
			base.transform.localPosition = m_initialLocalPosition;
		}

		public void ResetRotation()
		{
			base.transform.localRotation = m_initialLocalRotation;
		}

		public void ResetScale()
		{
			base.transform.localScale = m_initialLocalScale;
		}
	}
}
