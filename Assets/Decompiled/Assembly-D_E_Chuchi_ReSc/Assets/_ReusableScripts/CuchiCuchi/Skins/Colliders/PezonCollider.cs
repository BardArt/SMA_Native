using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	public class PezonCollider : BoneColliderGeneric<SphereCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRadius;

		public static T Crear<T>(HitSkin skin, Transform targetBone, Transform parent) where T : PezonCollider
		{
			T val = BoneColliderGeneric<SphereCollider>.Crear<T>(skin, targetBone, parent);
			SphereCollider sphereCollider = val.boneCollider;
			float defaultRadius = (sphereCollider.radius = 0.0075f);
			val.m_defaultRadius = defaultRadius;
			sphereCollider.center = new Vector3(0f, 0f, -0.0033f);
			return val;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.radius = m_defaultRadius * mod.x;
			base.boneCollider.center = new Vector3(0f, 0f, (0f - base.boneCollider.radius) / 2f);
		}

		public void SetRadiusAsMod(float radius)
		{
			sizeMod.x = radius / m_defaultRadius;
		}

		public void SetWorldCenter(Vector3 worldCenter)
		{
			base.boneCollider.center = base.col.transform.InverseTransformPoint(worldCenter);
		}
	}
}
