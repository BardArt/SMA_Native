using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	public class TobilloCollider : BoneColliderGeneric<SphereCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRadius;

		public static T Crear<T>(Skin skin, Transform pieBaseBone, float ancho, Transform parent) where T : TobilloCollider
		{
			T val = BoneColliderGeneric<SphereCollider>.Crear<T>(skin, pieBaseBone, parent);
			SphereCollider sphereCollider = val.boneCollider;
			float defaultRadius = (sphereCollider.radius = ancho / 2f);
			val.m_defaultRadius = defaultRadius;
			return val;
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.radius = m_defaultRadius * mod.x;
		}
	}
}
