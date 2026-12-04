using UnityEngine;

namespace Assets._ReusableScripts.BoneColliders
{
	public class SphereParteCollider : BoneColliderGeneric<SphereCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRadius;

		public static T Crear<T>(MonoBehaviour skin, Transform parent, Transform bone, Transform targetBone, float radius, float offsetMod = 1f) where T : SphereParteCollider
		{
			T val = BoneColliderGeneric<SphereCollider>.Crear<T>(skin, bone, parent);
			SphereCollider sphereCollider = val.boneCollider;
			Vector3 vector = targetBone.position - bone.position;
			Vector3 position = bone.position + vector.normalized * offsetMod * radius;
			Vector3 center = bone.InverseTransformPoint(position);
			float defaultRadius = (sphereCollider.radius = radius);
			val.m_defaultRadius = defaultRadius;
			sphereCollider.center = center;
			return val;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.radius = m_defaultRadius * mod.x;
		}
	}
}
