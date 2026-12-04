using System;
using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	public class HandCenterCollider : BoneColliderGeneric<BoxCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_defaultSize;

		[ReadOnlyUI]
		[SerializeField]
		private int m_direction;

		public static T Crear<T>(MonoBehaviour skin, Transform targetBone, float altura, Vector3 localForward, Transform parent, Transform IndexProximalBone, Transform littleProximal) where T : HandCenterCollider
		{
			if (IndexProximalBone == null)
			{
				throw new ArgumentNullException("IndexProximalBone", "IndexProximalBone null reference.");
			}
			if (littleProximal == null)
			{
				throw new ArgumentNullException("littleProximal", "littleProximal null reference.");
			}
			T val = BoneColliderGeneric<BoxCollider>.Crear<T>(skin, targetBone, parent, crearHijoParaElCollider: true);
			Vector3 vector = targetBone.InverseTransformPoint(IndexProximalBone.position);
			Vector3 vector2 = targetBone.InverseTransformPoint(littleProximal.position);
			Vector3 vector3 = (vector + vector2) / 2f;
			float magnitude = vector3.magnitude;
			Vector3 vector4 = vector - vector2;
			float x = vector4.magnitude * 0.7f;
			vector4 = vector4.normalized;
			BoxCollider boxCollider = val.boneCollider;
			Vector3 normalized = vector3.normalized;
			Vector3 normalized2 = Vector3.Cross(normalized, vector4).normalized;
			Quaternion localRotation = Quaternion.LookRotation(normalized, normalized2);
			boxCollider.transform.localRotation = localRotation;
			Vector3 center = new Vector3(0f, 0f, magnitude * 0.5f);
			boxCollider.center = center;
			Vector3 defaultSize = (boxCollider.size = new Vector3(x, altura, magnitude));
			val.m_defaultSize = defaultSize;
			if (localForward == Vector3.forward)
			{
				val.m_direction = 2;
			}
			else if (localForward == Vector3.up)
			{
				val.m_direction = 1;
			}
			else
			{
				if (!(localForward == Vector3.right))
				{
					throw new ArgumentOutOfRangeException();
				}
				val.m_direction = 0;
			}
			return val;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			Vector3 defaultSize = m_defaultSize;
			switch (m_direction)
			{
			case 0:
				defaultSize.y *= mod.x;
				defaultSize.z *= mod.x;
				break;
			case 1:
				defaultSize.x *= mod.x;
				defaultSize.z *= mod.x;
				break;
			case 2:
				defaultSize.y *= mod.x;
				defaultSize.x *= mod.x;
				break;
			default:
				throw new ArgumentOutOfRangeException(m_direction.ToString());
			}
			base.boneCollider.size = defaultSize;
		}
	}
}
