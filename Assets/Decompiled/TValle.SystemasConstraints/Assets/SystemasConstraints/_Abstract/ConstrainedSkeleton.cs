using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.SystemasConstraints._Abstract
{
	public class ConstrainedSkeleton : MonoBehaviour
	{
		private bool m_initiated;

		[SerializeField]
		private Vector3 m_initialForward;

		[SerializeField]
		private Vector3 m_initialUp;

		[SerializeField]
		private Vector3 m_initialRight;

		private Dictionary<string, Transform> m_nombreToBone = new Dictionary<string, Transform>();

		private Dictionary<Transform, Matrix4x4> m_boneToBindPose = new Dictionary<Transform, Matrix4x4>();

		private Dictionary<Transform, Vector3> m_boneToInitialForward = new Dictionary<Transform, Vector3>();

		private Dictionary<Transform, Vector3> m_boneToInitialUp = new Dictionary<Transform, Vector3>();

		private Dictionary<Transform, Vector3> m_boneToInitialRight = new Dictionary<Transform, Vector3>();

		public bool initiated => m_initiated;

		public IReadOnlyDictionary<string, Transform> nombreToBone => m_nombreToBone;

		public IReadOnlyDictionary<Transform, Matrix4x4> boneToBindPose => m_boneToBindPose;

		public void Init(SkinnedMeshRenderer Renderer)
		{
			Init(new SkinnedMeshRenderer[1] { Renderer });
		}

		public void Init(IEnumerable<SkinnedMeshRenderer> Renderers)
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			foreach (SkinnedMeshRenderer Renderer in Renderers)
			{
				Transform[] bones = Renderer.bones;
				Matrix4x4[] bindposes = Renderer.sharedMesh.bindposes;
				for (int i = 0; i < bones.Length; i++)
				{
					Transform transform = bones[i];
					if (!m_nombreToBone.ContainsKey(transform.name))
					{
						m_nombreToBone.Add(transform.name, transform);
						m_boneToBindPose.Add(transform, bindposes[i]);
					}
				}
			}
			m_initiated = true;
		}

		public bool TryObtenerBoneInitialForward(Transform bone, out Vector3 initialForward)
		{
			if (m_boneToInitialForward.TryGetValue(bone, out initialForward))
			{
				return true;
			}
			if (!TryObtenerBindPose(bone, out var bindPose))
			{
				return false;
			}
			Matrix4x4 inverse = Matrix4x4.TRS(Vector3.zero, Quaternion.LookRotation(m_initialForward, m_initialUp), Vector3.one).inverse;
			Quaternion quaternion = PosesHelper.ProducirLocalPose(bindPose, inverse.inverse).Rotacion();
			Quaternion rotation = base.transform.rotation * quaternion;
			Vector3 vector = base.transform.TransformDirection(m_initialForward);
			initialForward = Quaternion.Inverse(rotation) * vector;
			m_boneToInitialForward.Add(bone, initialForward);
			return true;
		}

		public bool TryObtenerBoneInitialUp(Transform bone, out Vector3 initialUp)
		{
			if (m_boneToInitialUp.TryGetValue(bone, out initialUp))
			{
				return true;
			}
			if (!TryObtenerBindPose(bone, out var bindPose))
			{
				return false;
			}
			Matrix4x4 inverse = Matrix4x4.TRS(Vector3.zero, Quaternion.LookRotation(m_initialForward, m_initialUp), Vector3.one).inverse;
			Quaternion quaternion = PosesHelper.ProducirLocalPose(bindPose, inverse.inverse).Rotacion();
			Quaternion rotation = base.transform.rotation * quaternion;
			Vector3 vector = base.transform.TransformDirection(m_initialUp);
			initialUp = Quaternion.Inverse(rotation) * vector;
			m_boneToInitialUp.Add(bone, initialUp);
			return true;
		}

		public bool TryObtenerBoneInitialRight(Transform bone, out Vector3 initialRight)
		{
			if (m_boneToInitialRight.TryGetValue(bone, out initialRight))
			{
				return true;
			}
			if (!TryObtenerBindPose(bone, out var bindPose))
			{
				return false;
			}
			Matrix4x4 inverse = Matrix4x4.TRS(Vector3.zero, Quaternion.LookRotation(m_initialForward, m_initialUp), Vector3.one).inverse;
			Quaternion quaternion = PosesHelper.ProducirLocalPose(bindPose, inverse.inverse).Rotacion();
			Quaternion rotation = base.transform.rotation * quaternion;
			Vector3 vector = base.transform.TransformDirection(m_initialRight);
			initialRight = Quaternion.Inverse(rotation) * vector;
			m_boneToInitialRight.Add(bone, initialRight);
			return true;
		}

		public bool TryObtenerBone(string boneName, out Transform bone)
		{
			if (string.IsNullOrEmpty(boneName))
			{
				bone = null;
				return false;
			}
			return m_nombreToBone.TryGetValue(boneName, out bone);
		}

		public bool TryObtenerBindPose(Transform bone, out Matrix4x4 bindPose)
		{
			if (bone == null)
			{
				bindPose = Matrix4x4.identity;
				return false;
			}
			return m_boneToBindPose.TryGetValue(bone, out bindPose);
		}

		public void Reset()
		{
			Animator componentInParent = GetComponentInParent<Animator>();
			if (componentInParent != null)
			{
				m_initialForward = base.transform.InverseTransformDirection(componentInParent.transform.forward);
				m_initialUp = base.transform.InverseTransformDirection(componentInParent.transform.up);
				m_initialRight = base.transform.InverseTransformDirection(componentInParent.transform.right);
			}
			else
			{
				m_initialForward = Vector3.forward;
				m_initialUp = Vector3.up;
				m_initialRight = Vector3.right;
			}
		}
	}
}
