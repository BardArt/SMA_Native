using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	public class GenericBoneCollider : BoneColliderGeneric<SphereCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRadius;

		public static T Crear<T>(HitSkin skin, Transform targetBone, Transform parent, float radius) where T : GenericBoneCollider
		{
			T val = BoneColliderGeneric<SphereCollider>.Crear<T>(skin, targetBone, parent);
			SphereCollider sphereCollider = val.boneCollider;
			float defaultRadius = (sphereCollider.radius = radius);
			val.m_defaultRadius = defaultRadius;
			return val;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.radius = m_defaultRadius * mod.x;
		}
	}
}
