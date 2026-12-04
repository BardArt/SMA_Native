using System;
using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	public class TalonPieCollider : BoneColliderGeneric<SphereCollider>
	{
		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRadius;

		public static T Crear<T>(Skin skin, Transform pieBaseBone, float ancho, Transform dedosRoot, Transform parent, Mode mode = Mode.zAxis) where T : TalonPieCollider
		{
			if (dedosRoot == null)
			{
				throw new ArgumentNullException("dedosRoot", "dedosRoot null reference.");
			}
			T val = BoneColliderGeneric<SphereCollider>.Crear<T>(skin, pieBaseBone, parent);
			SphereCollider sphereCollider = val.boneCollider;
			Vector3 vector = pieBaseBone.InverseTransformPoint(dedosRoot.position);
			sphereCollider.center = mode switch
			{
				Mode.zAxis => new Vector3(0f, 0f, vector.z), 
				Mode.yAxis => new Vector3(0f, vector.y, 0f), 
				_ => throw new ArgumentOutOfRangeException(mode.ToString()), 
			};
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
